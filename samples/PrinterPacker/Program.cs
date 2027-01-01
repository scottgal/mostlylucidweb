using PrinterPacker;
using System.Text.Json;

var plate = new Plate();
switch (args.FirstOrDefault())
{
    case "serve": Api.Run(plate); break;
    case "bench": Bench.Run(plate); break;
    case "rotate": Rotation.Run(plate); break;
    case "verify": Verify.Run(plate); break;
    case "generate": Generate(plate); break;
    default:
        Console.Error.WriteLine("Choose generate, verify, bench, rotate or serve.");
        Environment.ExitCode = 2;
        break;
}

static void Generate(Plate plate)
{
    var rng = new Random(71);
    var unique = new HashSet<string>();
    using var output = File.CreateText("jobs.jsonl");
    while (unique.Count < 5400)
    {
        // Choose without replacement, then canonicalise so a shuffle of the
        // same job cannot sneak into both the training and validation sets.
        var ids = Enumerable.Range(0, plate.Shapes.Length).OrderBy(_ => rng.Next())
            .Take(Plate.JobSize).Order().ToArray();
        if (!unique.Add(string.Join(",", ids))) continue;

        // train.py relies on each standard job being followed by its compact twin.
        foreach (var width in new[] { 13, 12 })
        {
            var counts = Enumerable.Range(0, Plate.Plans)
                .Select(plan => plate.Pack(ids, width, plan).Count).ToArray();
            var area = ids.Sum(i => plate.Keys[i][1]);
            output.WriteLine(JsonSerializer.Serialize(new Job(ids, width, area, counts)));
        }
    }
}
