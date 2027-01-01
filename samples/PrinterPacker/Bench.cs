using System.Diagnostics;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace PrinterPacker;

public record Job(int[] ids, int width, int area, int[] counts);
public record Reference(int row, float[] scores);
public record Contract(int[] frequency, Reference[] cases);

public sealed class Planner : IDisposable
{
    private readonly InferenceSession session;
    public Planner(string name)
    {
        using var options = new SessionOptions { IntraOpNumThreads=1, InterOpNumThreads=1 };
        session = new InferenceSession(name+".onnx",options);
    }

    public float[] Score(int[] ids, int area, int width)
    {
        var products = new DenseTensor<long>(Array.ConvertAll(ids,i=>(long)i), new[]{1,16});
        var plate = new DenseTensor<float>(new float[]{(area-130)/10f,width-13}, new[]{1,2});
        using var result = session.Run(new[] {
            NamedOnnxValue.CreateFromTensor("ids",products),
            NamedOnnxValue.CreateFromTensor("plate",plate)
        });
        return result.Single().AsEnumerable<float>().ToArray();
    }

    public void Dispose() => session.Dispose();
}

public static class Bench
{
    public static void Run(Plate plate)
    {
        var jobs = File.ReadLines("jobs.jsonl").Select(s=>JsonSerializer.Deserialize<Job>(s)!).ToArray();
        foreach (var width in new[]{13,12})
        {
            var name = width==13 ? "standard" : "compact";
            var contract = JsonSerializer.Deserialize<Contract>(File.ReadAllText(name+".json"))!;
            using var model = new Planner(name);
            foreach(var reference in contract.cases)
            {
                var job=jobs[reference.row];
                var actual=model.Score(job.ids,job.area,width);
                if(actual.Length!=12 || actual.Where((v,i)=>!float.IsFinite(v)||Math.Abs(v-reference.scores[i])>0.0001).Any())
                    throw new InvalidDataException($"Score mismatch at {reference.row}");
            }
            Console.WriteLine($"{name}: {contract.cases.Length} parity cases passed");
            var test=jobs.Skip(9000).Where(j=>j.width==width).ToArray();
            var times=new[]{new List<double>(),new List<double>()};
            for(var pass=0;pass<8;pass++)
            for(var k=0;k<2;k++)
            {
                var policy=(pass+k)%2;
                int attempts=0,first=0,wins=0;
                var timer=Stopwatch.StartNew();
                foreach(var job in test)
                {
                    var order=contract.frequency;
                    if(policy==1)
                    {
                        var scores=model.Score(job.ids,job.area,width);
                        order=Enumerable.Range(0,12).OrderByDescending(i=>scores[i]).ToArray();
                    }
                    foreach(var plan in order)
                    {
                        attempts++;
                        if(plate.Pack(job.ids,width,plan).Count!=16)continue;
                        if(plan==order[0]) first++;
                        wins++;
                        break;
                    }
                }
                timer.Stop();
                if(wins!=test.Count(j=>j.counts.Contains(16)))throw new InvalidDataException("Lost a job");
                if(pass>0)times[policy].Add(timer.Elapsed.TotalMilliseconds);
                if(pass==7)Console.WriteLine($"{(policy==0?"Frequency":"Learned")}: {first} first, {wins} total, {attempts} attempts, {times[policy].Order().ElementAt(3):F2} ms");
            }
        }
    }
}
