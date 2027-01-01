using System.Text.Json;

namespace PrinterPacker;

public record Cell(int X, int Y, int Z);
public record Pose(int Width, int Depth, Cell[] Cells);
public record Placement(int Id, int X, int Y, int Turn);

public class Plate
{
    public const int Depth = 10;
    public const int Plans = 12;
    public readonly Dictionary<string,string> Parts =
        JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText("parts.json"))!;
    public readonly Pose[][] Shapes;
    public readonly int[][] Keys;

    public Plate()
    {
        Shapes = Parts.Values.Select(Read).ToArray();
        Keys = Shapes.Select(turns =>
        {
            var p = turns[0];
            return new[] { p.Cells.Length, p.Width*p.Depth, p.Cells.Count(c=>c.Z==0), Math.Max(p.Width,p.Depth) };
        }).ToArray();
    }

    static Pose[] Read(string mask)
    {
        var slices = mask.Split('|').Select(s=>s.Split('/')).ToArray();
        var cells = (from z in Enumerable.Range(0,slices.Length)
                     from y in Enumerable.Range(0,slices[z].Length)
                     from x in Enumerable.Range(0,slices[z][y].Length)
                     where slices[z][y][x]=='#' select new Cell(x,y,z)).ToArray();
        var turns = new Pose[4];
        var w = slices[0][0].Length;
        var d = slices[0].Length;
        for (var r=0; r<4; r++)
        {
            turns[r]=new(w,d,cells);
            cells=cells.Select(c=>new Cell(d-1-c.Y,c.X,c.Z)).ToArray();
            (w,d)=(d,w);
        }
        return turns;
    }

    // Each bit is one vertical band of 25 identical print layers.
    public List<Placement> Pack(int[] ids, int width, int plan)
    {
        var occupied = new int[Depth,width];
        var path = new List<Placement>();
        foreach (var id in ids.OrderByDescending(i=>Keys[i][plan/3]).ThenBy(i=>i))
        {
            var turnOrder=plan%3;
            var placed=false;
            for(var y=0;y<Depth && !placed;y++)
            for(var x=0;x<width && !placed;x++)
            for(var r=0;r<4;r++)
            {
                var turn=(r+turnOrder)%4;
                var pose=Shapes[id][turn];
                if(x+pose.Width>width || y+pose.Depth>Depth) continue;
                var collision=false;
                foreach(var c in pose.Cells)
                    if ((occupied[y+c.Y,x+c.X] & (1<<c.Z))!=0) { collision=true; break; }
                if(collision) continue;
                foreach(var c in pose.Cells) occupied[y+c.Y,x+c.X] |= 1<<c.Z;
                path.Add(new(id,x,y,turn));
                placed=true;
                break;
            }
            if(!placed) break;
        }
        return path;
    }
}
