using PrinterPacker;
using System.Text.Json;

var plate=new Plate();
if(args.FirstOrDefault()=="serve"){ Api.Run(plate); return; }
if(args.FirstOrDefault()=="bench"){ Bench.Run(plate); return; }
if(args.FirstOrDefault()=="rotate"){ Rotation.Run(plate); return; }
var rng=new Random(71);
var unique=new HashSet<string>();
using var output=File.CreateText("jobs.jsonl");
while(unique.Count<5400)
{
    var ids=Enumerable.Range(0,plate.Shapes.Length).OrderBy(_=>rng.Next()).Take(16).Order().ToArray();
    if(!unique.Add(string.Join(",",ids))) continue;
    foreach(var width in new[]{13,12})
    {
        var counts=Enumerable.Range(0,Plate.Plans).Select(plan=>plate.Pack(ids,width,plan).Count).ToArray();
        var area=ids.Sum(i=>plate.Keys[i][1]);
        output.WriteLine(JsonSerializer.Serialize(new{ids,width,area,counts}));
    }
}
