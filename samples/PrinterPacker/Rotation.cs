using System.Text.Json;

namespace PrinterPacker;

public static class Rotation
{
    public static void Run(Plate plate)
    {
        using var model = new Planner("standard");
        var validation = File.ReadLines("jobs.jsonl").Skip(7200).Take(1800)
            .Select(line => JsonSerializer.Deserialize<Job>(line)!).Where(j => j.width == 13);
        var changes = new int[4, 4];
        var fixedPlan = JsonSerializer.Deserialize<Contract>(File.ReadAllText("standard.json"))!.frequency[0];
        foreach (var job in validation)
        {
            int[] Evaluate(bool tumble) => Enumerable.Range(0, Plate.Plans)
                .Select(plan => plate.Pack(job.ids, job.width, plan, tumble).Count).ToArray();
            var upright = Evaluate(false);
            if (!upright.SequenceEqual(job.counts)) throw new InvalidDataException("Changed upright results");
            var free = Evaluate(true);
            var scores = model.Score(job.ids, job.area, job.width);
            var first = Array.IndexOf(scores, scores.Max());
            // Neither succeeds, new win, lost win, both succeed.
            void Record(int row, int before, int after) =>
                changes[row, (before == 16 ? 2 : 0) + (after == 16 ? 1 : 0)]++;
            for (var i = 0; i < Plate.Plans; i++) Record(0, upright[i], free[i]);
            Record(1, upright[first], free[first]);
            Record(2, upright.Max(), free.Max());
            Record(3, upright[fixedPlan], free[fixedPlan]);
        }
        for (var row = 0; row < 4; row++)
        {
            var label = new[] { "All job/strategy pairs", "Model first", "Any strategy", "Fixed first" }[row];
            Console.WriteLine($"{label}: neither {changes[row,0]}, gained {changes[row,1]}, lost {changes[row,2]}, both {changes[row,3]}");
        }
    }
}
