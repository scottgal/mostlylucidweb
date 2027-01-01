using System.Diagnostics;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace PrinterPacker;

// Lowercase names match the Python JSON files and the article snippets.
public record Job(int[] ids, int width, int area, int[] counts)
{
    public static Job[] Load()
    {
        var rows = File.ReadLines("jobs.jsonl").Select(line =>
            JsonSerializer.Deserialize<Job>(line) ?? throw new InvalidDataException("Empty job.")).ToArray();
        if (rows.Length != 10800 || rows.Where((j, i) => j.width != 13 - i % 2 ||
            j.ids.Length != Plate.JobSize || j.counts.Length != Plate.Plans ||
            i % 2 == 1 && !j.ids.SequenceEqual(rows[i - 1].ids)).Any())
            throw new InvalidDataException("Expected 5,400 standard/compact pairs. Run generate.");
        return rows;
    }
}

public record Reference(int row, float[] scores);
public record CatalogueEntry(string name, string layers);
public record Contract(int[] frequency, Reference[] cases, CatalogueEntry[] catalogue)
{
    public static Contract Load(string name, Plate plate)
    {
        var contract = JsonSerializer.Deserialize<Contract>(File.ReadAllText(name + ".json"));
        var current = plate.Parts.Select(p => new CatalogueEntry(p.Key, p.Value));
        if (contract?.catalogue is null || !contract.catalogue.SequenceEqual(current))
            throw new InvalidDataException($"Catalogue order or shapes differ from {name} training data.");
        if (contract.frequency is null || !contract.frequency.Order().SequenceEqual(Enumerable.Range(0, Plate.Plans)) ||
            contract.cases is not { Length: 32 })
            throw new InvalidDataException($"Incomplete {name} reference file.");
        return contract;
    }
}

public sealed class Planner : IDisposable
{
    private readonly InferenceSession session;

    public Planner(string name)
    {
        // A single tiny job per call. Keep thread counts fixed across benchmarks.
        using var options = new SessionOptions { IntraOpNumThreads = 1, InterOpNumThreads = 1 };
        session = new InferenceSession(name + ".onnx", options);
    }

    public float[] Score(int[] ids, int area, int width)
    {
        // Match train.py exactly, including the leading batch dimension.
        var products = new DenseTensor<long>(Array.ConvertAll(ids, i => (long)i), new[] { 1, 16 });
        var plate = new DenseTensor<float>(new float[] { (area - 130) / 10f, width - 13 }, new[] { 1, 2 });
        using var result = session.Run(new[] {
            NamedOnnxValue.CreateFromTensor("ids", products),
            NamedOnnxValue.CreateFromTensor("plate", plate)
        });
        // Copy the output before disposing the native result.
        var scores = result.Single().AsTensor<float>();
        if (scores.Rank != 2 || scores.Dimensions[0] != 1 || scores.Dimensions[1] != Plate.Plans ||
            scores.Any(value => !float.IsFinite(value)))
            throw new InvalidDataException("Expected one finite score per strategy.");
        return scores.ToArray();
    }

    public void Dispose() => session.Dispose();

    public Contract CheckReferences(string name, Job[] jobs, int width, Plate plate)
    {
        var contract = Contract.Load(name, plate);
        if (!contract.cases.Select(c => c.row).SequenceEqual(
                Enumerable.Range(0, 32).Select(i => 7200 + (13 - width) + 2 * i)))
            throw new InvalidDataException($"Unexpected reference rows for {name}.");

        foreach (var reference in contract.cases)
        {
            var job = jobs[reference.row];
            var actual = Score(job.ids, job.area, width);
            if (job.width != width || reference.scores.Length != Plate.Plans ||
                reference.scores.Where((v, i) => !float.IsFinite(v) || Math.Abs(v - actual[i]) > 0.0001).Any())
                throw new InvalidDataException($"Score mismatch at row {reference.row}.");
        }
        return contract;
    }
}

public static class Bench
{
    public static void Run(Plate plate)
    {
        var jobs = Job.Load();
        foreach (var width in new[] { 13, 12 })
        {
            var name = width == 13 ? "standard" : "compact";
            using var model = new Planner(name);
            var contract = model.CheckReferences(name, jobs, width, plate);
            Console.WriteLine($"{name}: {contract.cases.Length} parity cases passed");

            // Reserve the final 900 pairs for the operational comparison.
            var test = jobs.Skip(9000).Where(j => j.width == width).ToArray();
            var expected = test.Count(j => j.counts.Contains(Plate.JobSize));
            var times = new[] { new List<double>(), new List<double>() };

            // Warm up both paths once. Alternate who goes first on successive passes.
            for (var pass = 0; pass < 8; pass++)
            for (var k = 0; k < 2; k++)
            {
                var policy = (pass + k) % 2;
                int attempts = 0, first = 0, wins = 0;
                var timer = Stopwatch.StartNew();
                foreach (var job in test)
                {
                    var order = contract.frequency;
                    if (policy == 1)
                    {
                        var scores = model.Score(job.ids, job.area, width);
                        // Stable sorting breaks ties by strategy ID, as in train.py.
                        order = Enumerable.Range(0, Plate.Plans).OrderByDescending(i => scores[i]).ToArray();
                    }
                    foreach (var plan in order)
                    {
                        attempts++;
                        if (plate.Pack(job.ids, width, plan).Count != Plate.JobSize) continue;
                        if (plan == order[0]) first++;
                        wins++;
                        break;
                    }
                }
                timer.Stop();
                if (wins != expected) throw new InvalidDataException("Search disagrees with generated labels.");
                if (pass > 0) times[policy].Add(timer.Elapsed.TotalMilliseconds);
                if (pass != 7) continue;
                var median = times[policy].Order().ElementAt(3);
                var label = policy == 0 ? "Frequency" : "Learned";
                Console.WriteLine($"{label}: {first} first, {wins} total, {attempts} attempts, {median:F2} ms");
            }
        }
    }
}
