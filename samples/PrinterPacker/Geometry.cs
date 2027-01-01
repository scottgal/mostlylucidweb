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
        var turns = new Pose[24];
        var w = slices[0][0].Length;
        var d = slices[0].Length;
        var h = slices.Length;
        (int X, int Y)[] bases = { (0,0), (1,0), (2,0), (3,0), (0,1), (0,3) };
        for (var face=0; face<bases.Length; face++)
        {
            var (a,b,c) = (w,d,h);
            var pose = cells;
            for (var i=0; i<bases[face].X; i++)
            {
                pose = pose.Select(p=>new Cell(p.X,c-1-p.Z,p.Y)).ToArray();
                (b,c)=(c,b);
            }
            for (var i=0; i<bases[face].Y; i++)
            {
                pose = pose.Select(p=>new Cell(p.Z,p.Y,a-1-p.X)).ToArray();
                (a,c)=(c,a);
            }
            for (var r=0; r<4; r++)
            {
                turns[4*face+r]=new(a,b,pose);
                pose=pose.Select(p=>new Cell(b-1-p.Y,p.X,p.Z)).ToArray();
                (a,b)=(b,a);
            }
        }
        return turns;
    }

    // Each bit is one vertical band of 25 identical print layers.
    public List<Placement> Pack(int[] ids, int width, int plan, bool tumble=false)
    {
        var occupied = new int[Depth,width];
        var path = new List<Placement>();
        foreach (var id in ids.OrderByDescending(i=>Keys[i][plan/3]).ThenBy(i=>i))
        {
            var turnOrder=plan%3;
            var placed=false;
            for(var y=0;y<Depth && !placed;y++)
            for(var x=0;x<width && !placed;x++)
            for(var face=0;face<(tumble ? 6 : 1) && !placed;face++)
            for(var r=0;r<4;r++)
            {
                var turn=4*face+(r+turnOrder)%4;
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
