using System.Text.Json;

namespace PrinterPacker;

// Coordinates inside a part are local. Placement X and Y locate its origin on the plate.
public record Cell(int X, int Y, int Z);
public record Pose(int Width, int Depth, Cell[] Cells);
public record Placement(int Id, int X, int Y, int Turn)
{
    // Each group of four turns has a different face touching the plate.
    public int Face => Turn / 4;
    public int Degrees => 90 * (Turn % 4);
}

public sealed class Plate
{
    public const int Depth = 10;
    public const int Plans = 12;
    public const int JobSize = 16;
    public readonly Dictionary<string, string> Parts =
        JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText("parts.json"))
        ?? throw new InvalidDataException("Missing parts catalogue.");
    public readonly Pose[][] Shapes;
    public readonly int[][] Keys;

    public Plate()
    {
        if (Parts.Count != 24)
            throw new InvalidDataException("The trained model expects 24 catalogue entries.");

        // Catalogue position is the embedding ID. Never sort the names here.
        Shapes = Parts.Values.Select(Read).ToArray();
        Keys = Shapes.Select(turns =>
        {
            // Keep these keys fixed when comparing rotation policies. Otherwise
            // we would change which part gets placed first as well as how it fits.
            var p = turns[0];
            return new[] { p.Cells.Length, p.Width * p.Depth, p.Cells.Count(c => c.Z == 0),
                           Math.Max(p.Width, p.Depth) };
        }).ToArray();
    }

    private static Pose[] Read(string mask)
    {
        var slices = mask.Split('|').Select(s => s.Split('/')).ToArray();
        var width = slices[0][0].Length;
        var depth = slices[0].Length;
        var height = slices.Length;

        // Any axis can become vertical. Each column below has 32 available bits.
        if (Math.Max(width, Math.Max(depth, height)) > 32 ||
            slices.Any(slice => slice.Length != depth || !slice.Any(row => row.Contains('#')) ||
                slice.Any(row => row.Length != width || row.Any(c => c != '#' && c != '.'))))
            throw new InvalidDataException($"Invalid grid in parts.json: {mask}");

        var cells = (from z in Enumerable.Range(0, height)
                     from y in Enumerable.Range(0, depth)
                     from x in Enumerable.Range(0, width)
                     where slices[z][y][x] == '#'
                     select new Cell(x, y, z)).ToArray();

        // Pick the face underneath, then spin about Z. The first four entries
        // are exactly the upright rotations used to produce the training labels.
        (int X, int Y)[] bases = { (0, 0), (1, 0), (2, 0), (3, 0), (0, 1), (0, 3) };
        var turns = new Pose[24];
        for (var face = 0; face < bases.Length; face++)
        {
            var (w, d, h) = (width, depth, height);
            var pose = cells;
            // Reverse one coordinate on every quarter turn to avoid reflection.
            for (var i = 0; i < bases[face].X; i++)
            {
                pose = pose.Select(p => new Cell(p.X, h - 1 - p.Z, p.Y)).ToArray();
                (d, h) = (h, d);
            }
            for (var i = 0; i < bases[face].Y; i++)
            {
                pose = pose.Select(p => new Cell(p.Z, p.Y, w - 1 - p.X)).ToArray();
                (w, h) = (h, w);
            }
            for (var spin = 0; spin < 4; spin++)
            {
                turns[4 * face + spin] = new Pose(w, d, pose);
                pose = pose.Select(p => new Cell(d - 1 - p.Y, p.X, p.Z)).ToArray();
                (w, d) = (d, w);
            }
        }
        return turns;
    }

    public List<Placement> Pack(int[] ids, int width, int plan, bool tumble = false)
    {
        if ((uint)plan >= Plans) throw new ArgumentOutOfRangeException(nameof(plan));
        // Each bit reserves 25 identical print layers. Each attempt owns its board.
        var occupied = new int[Depth, width];
        var path = new List<Placement>(ids.Length);
        var sortKey = plan / 3;
        var firstAngle = plan % 3;
        foreach (var id in ids.OrderByDescending(i => Keys[i][sortKey]).ThenBy(i => i))
        {
            var move = FirstFit(id, occupied, firstAngle, tumble);
            if (move is null) break; // A partial path shows where this strategy got stuck.

            // Commit exactly once, after leaving ALL position and rotation loops.
            foreach (var cell in Shapes[id][move.Turn].Cells)
                occupied[move.Y + cell.Y, move.X + cell.X] |= 1 << cell.Z;
            path.Add(move);
        }
        return path;
    }

    private Placement? FirstFit(int id, int[,] occupied, int firstAngle, bool tumble)
    {
        var width = occupied.GetLength(1);
        // Position before face is deliberate. A tipped part here beats an
        // upright placement further along the row. Part 5.5 explores the cost.
        for (var y = 0; y < Depth; y++)
        for (var x = 0; x < width; x++)
        for (var face = 0; face < (tumble ? 6 : 1); face++)
        for (var spin = 0; spin < 4; spin++)
        {
            var turn = 4 * face + (spin + firstAngle) % 4;
            var pose = Shapes[id][turn];
            if (x + pose.Width > width || y + pose.Depth > Depth) continue;
            if (Fits(pose, occupied, x, y)) return new Placement(id, x, y, turn);
        }
        return null;
    }

    private static bool Fits(Pose pose, int[,] occupied, int x, int y)
    {
        // Two parts may share a column provided they occupy different heights.
        foreach (var cell in pose.Cells)
            if ((occupied[y + cell.Y, x + cell.X] & (1 << cell.Z)) != 0)
                return false;
        return true;
    }
}
