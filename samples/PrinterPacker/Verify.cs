namespace PrinterPacker;

// An independent, deliberately simple check. Use a set of XYZ coordinates
// instead of the packer's bit masks so the two checks can disagree.
public static class Verify
{
    public static void Run(Plate plate)
    {
        var jobs = Job.Load();
        var rotations = 0;
        foreach (var job in jobs.Skip(7200).Take(1800).Where(j => j.width == 13))
        for (var plan = 0; plan < Plate.Plans; plan++)
        {
            var upright = plate.Pack(job.ids, job.width, plan);
            if (upright.Count != job.counts[plan]) throw new InvalidDataException("Changed upright result.");
            Check(plate, job, upright);
            var rotated = plate.Pack(job.ids, job.width, plan, tumble: true);
            Check(plate, job, rotated);
            rotations++;
        }
        Console.WriteLine($"Verified {rotations} upright and {rotations} rotated paths.");
    }

    private static void Check(Plate plate, Job job, List<Placement> path)
    {
        var remaining = job.ids.ToHashSet();
        var occupied = new HashSet<Cell>();
        foreach (var move in path)
        {
            if (!remaining.Remove(move.Id))
                throw new InvalidDataException($"Duplicate or unexpected part {move.Id}.");
            foreach (var local in plate.Shapes[move.Id][move.Turn].Cells)
            {
                var cell = new Cell(move.X + local.X, move.Y + local.Y, local.Z);
                if (cell.X < 0 || cell.X >= job.width || cell.Y < 0 || cell.Y >= Plate.Depth ||
                    cell.Z < 0 || cell.Z >= 32 || !occupied.Add(cell))
                    throw new InvalidDataException($"Collision or out of bounds at {cell}.");
            }
        }
    }
}
