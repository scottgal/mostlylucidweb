# PyTorch for .NET Developers (Part 6) - Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. I reran the benchmark from the download and added a final print you can rescue by hand.*

<hidden/>

<datetime class="hidden">2027-01-06T17:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

I gave my neural network 900 jobs for a 3D printer. It fitted an extra thirty of them onto the build plate at the first attempt.

Then I looked at the stopwatch.

| Planning 900 jobs in C# | First attempt worked | Elapsed |
|---|---:|---:|
| Try the most successful routines first | 482 | 59.11 ms |
| Ask the neural network first | 512 | 66.75 ms |

I'd managed to make my software better at guessing and slower at getting the answer.

Here's what a first-attempt win looks like on Northbridge, the validation example from Part 1. It isn't one of the 900 test jobs. Try **Outline · 90°**, the first choice on the fixed list. Then **Replay ★**.

```boba
model "Northbridge · fixed list versus learned suggestion"
display {"view":"Build plate"}
p0:Part "Station" {"layers": "####/####/####|####/####/####|####/####/####|..../####/...."}
p1:Part "Signal" {"layers": "##../##..|.#../.#..|.#../.#..|####/####"}
p2:Part "Footbridge" {"layers": "#...#/#...#|#...#/#...#|#####/#####|#####/#####"}
p3:Part "Kiosk" {"layers": "###/###/###|###/###/###|###/###/###"}
p7:Part "Coach" {"layers": "#####/#####|#####/#####|#####/#####"}
p8:Part "Wagon" {"layers": "####/####|####/####"}
p9:Part "Bench" {"layers": "#..#/#..#|####/####|..../####"}
p10:Part "Clock" {"layers": "##/##|##/##|#./#.|##/##"}
p11:Part "Lamp" {"layers": "#../#..|#../#..|#../#..|###/###"}
p12:Part "Shelter" {"layers": "###/..#/..#|###/..#/..#|###/###/###"}
p13:Part "Buffet" {"layers": "####/####|####/####|####/####|.##./.##."}
p14:Part "Tree" {"layers": ".#./.#./...|###/###/###|###/###/###|.../.#./..."}
p17:Part "Steps" {"layers": "###/###/###|###/###/...|###/.../..."}
p18:Part "Van" {"layers": "####/####|####/####|.###/.###"}
p20:Part "Gantry" {"layers": "#.....#/#.....#|#.....#/#.....#|#.....#/#.....#|#######/#######"}
p22:Part "Hut" {"layers": "###/###/###|###/###/###|.../###/..."}
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 2}
```

The model got the whole of Northbridge on one plate. So did the fixed list once I let it have a few more goes. Both would have sent the printer one job.

What did I actually buy with those extra milliseconds?

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- **6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?**

</details>

[TOC]

## What I put in the .NET application

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip). The ZIP contains the C# geometry, the Python training code, two exported models and the expected scores for a set of reference jobs. You can run this part without installing Python.

```sh
dotnet run -c Release -- generate
dotnet run -c Release -- bench
dotnet run -c Release -- serve
```

Run those in the extracted folder with the .NET 10 SDK. The last command starts a small ASP.NET Core application on localhost. In another terminal in the same directory try the two example requests.

```sh
curl -H "Content-Type: application/json" --data @northbridge.json http://127.0.0.1:5087/layout
curl -H "Content-Type: application/json" --data @riverside.json http://127.0.0.1:5087/layout
```

Northbridge comes back with `plan: 2` and `attempts: 1`. Riverside needs a second go. You get sixteen part names, their one-based X and Y positions and the angle for each. The service uses the standard plate. The benchmark exercises both widths.

The training problem was to choose between twelve layout routines. The code putting things on the plate is the same code I used to generate the training labels. I can take PyTorch out of this process entirely.

## Where did the Python go?

PyTorch trained the function. ONNX gives me a way to describe the calculation and its weights. ONNX Runtime executes it inside my .NET process.

```python
torch.onnx.export(
    model, (ids[:1], context[:1]), "standard.onnx",
    input_names=["ids", "plate"], output_names=["scores"],
    opset_version=18, dynamo=False
)
```

I'm exporting the model for one job at a time. `[:1]` keeps the outer batch dimension. If you've got a suitable ONNX model already you can start here. I needed PyTorch because I wanted to change what the function learnt from and how it learnt it.

### The most dangerous bug in this application

I could sort `parts.json` alphabetically. The model would load, the tensors would have the right shapes and the service could return 200. I'd just asked for a railway station using the weights for a barrier.

The **model contract** includes quite a bit of information that isn't apparent from the signature of `Run`.

| Value | What has to agree |
|---|---|
| `ids` | Sixteen distinct, sorted catalogue indices, Int64, shape 1 × 16 |
| `plate` | Two Float32 values, shape 1 × 2 |
| First feature | Sum of enclosing rectangle areas in cells, subtract 130, divide by ten |
| Second feature | Usable width in cells minus thirteen |
| `scores` | Twelve floats, four sorting rules with three starting angles each |
| Geometry | Same masks, catalogue order, tie breaking, orientation and scan order |

The sample ships `parts.json` alongside the ONNX files and reference cases. I'd version them together. For an additional end-to-end check I'd keep a named request with known positions. The score checks use numeric IDs. Those alone won't catch a catalogue somebody reordered independently of the model.

## One session per model

Here's the class doing inference in `Bench.cs`.

```csharp
public sealed class Planner : IDisposable
{
    private readonly InferenceSession session;

    public Planner(string name)
    {
        using var options = new SessionOptions {
            IntraOpNumThreads = 1, InterOpNumThreads = 1
        };
        session = new InferenceSession(name + ".onnx", options);
    }

    public float[] Score(int[] ids, int area, int width)
    {
        var products = new DenseTensor<long>(
            Array.ConvertAll(ids, i => (long)i), new[] { 1, 16 });
        var plate = new DenseTensor<float>(
            new float[] { (area - 130) / 10f, width - 13 }, new[] { 1, 2 });
        using var result = session.Run(new[] {
            NamedOnnxValue.CreateFromTensor("ids", products),
            NamedOnnxValue.CreateFromTensor("plate", plate)
        });
        return result.Single().AsEnumerable<float>().ToArray();
    }

    public void Dispose() => session.Dispose();
}
```

I register it with `builder.Services.AddSingleton(_ => new Planner("standard"))`. The container owns the session. Each call owns the result and copies the twelve floats before disposing it. Loading the model for every print job would make this a rather different benchmark.

## How do I know it survived the trip?

`train.py` saves the twelve PyTorch scores for 32 validation jobs for each width. Before I start the timer I compare every result with ONNX Runtime. I check the length, reject non-finite numbers and allow an absolute difference of 0.0001. All 64 cases passed on my machine.

That tells me whether the calculation travelled. It tells me absolutely nothing about whether I should call it.

## What happens when it gets one wrong?

The star is a suggestion. The fallback is a loop. Here's the important bit of `Api.cs`, leaving out the response formatting.

```csharp
var scores = model.Score(ids, area, 13);
foreach (var plan in Enumerable.Range(0, 12)
                               .OrderByDescending(i => scores[i]))
{
    var layout = plate.Pack(ids, 13, plan);
    if (layout.Count == 16) return Results.Ok(layout);
}
return Results.UnprocessableEntity();
```

The [Printer Packer game](/blog/pytorch-for-dotnet-developers-playing-tetris) starts with the first choice for Riverside. That's **Outline · 0°**. It leaves the clock out. The next choice is **Volume · 0°**. That works.

Nobody sends fifteen parts to a printer because a model liked the look of them. If all twelve attempts fail, I know my twelve routines failed. A human might find a layout tomorrow.

## Why didn't it save time?

I kept the final 900 part selections out of training and validation. I tried each on both widths. For each printer the fixed list is sorted by the number of successful layouts in all 3,600 training jobs of that width. That's a strong competitor, especially on the smaller plate where the fine-tuning pool contained only 512 distinct new jobs.

The timer includes inference when used, sorting the results, searching and checking the layouts. It excludes HTTP, model loading, file I/O and startup checks. I alternate the order, warm up once and take the median of seven passes. The timings are local measurements.

| Plate and strategy | First try | Complete after search | Attempts | ms |
|---|---:|---:|---:|---:|
| 65 mm, fixed list | 482 | 709 | 3,476 | 59.11 |
| 65 mm, model | 512 | 709 | 3,423 | 66.75 |
| 60 mm, fixed list | 141 | 303 | 7,846 | 116.72 |
| 60 mm, model | 151 | 303 | 7,873 | 125.65 |

I repeated the benchmark after downloading and unpacking the ZIP, then again after training and exporting fresh models. On the standard plate the fixed list took 58.06 and 61.51 ms. The model took 65.77 and 68.52 ms. All three runs agreed on the counts, right down to the last placement attempt.

The headline thirty is a net gain. On 72 jobs the network found a first answer the list missed. On 42 it spoiled a perfectly good first answer. I ran the same comparison as [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks), this time against the fixed list.

On the standard printer 191 jobs cost me twelve attempts whatever order I tried them in. That's **2,292 calls** before I get to the jobs I can do anything about.

On the other 709 jobs the model got me from 1,184 attempts to 1,131. I've saved 53 fairly cheap calls to `Pack` and paid for 900 calls to ONNX Runtime. On the smaller plate I got ten more first choices right and still made **27 more attempts**. A few good answers pushed further down the list can cost me more than I save at the top.

So would I deploy it? For this geometry I'd keep the fixed list. I wouldn't infer much about a mesh collision check that takes several seconds from a benchmark where I can plan 900 jobs in a fraction of a second. I'd run the experiment with that check.

## What can I learn from the failures?

Riverside gives me two very useful observations. **Outline · 0° failed. Volume · 0° worked.** I also know the parts, the usable plate and which version of my layout code produced those answers.

What do I know about the other ten choices? Nothing from that request. I stopped searching. Writing ten zeroes into my next set of training data would teach the model that everything I hadn't tried had failed.

For a real installation I'd log the attempted routines and their outcomes, leave the rest unknown and occasionally run a complete search offline. I'd keep a later batch of jobs aside to see if the next model improved anything.

## Did I save myself a second print?

On the standard plate both approaches solved exactly the same 709 jobs. They could put the parts in different places. Trying all twelve routines in a different order can't change which jobs have an answer.

**My neural network saved me precisely zero second print runs over the full search.** I'd have had to stop early for its choice of what to try first to change that outcome.

There's one last job I'd like you to try. This is Haymarket, from the validation set. All twelve routines failed. Have a look at the clock.

```boba
model "Haymarket · twelve failed layouts"
display {"view":"Build plate"}
p0:Part "Station" {"layers": "####/####/####|####/####/####|####/####/####|..../####/...."}
p1:Part "Signal" {"layers": "##../##..|.#../.#..|.#../.#..|####/####"}
p2:Part "Footbridge" {"layers": "#...#/#...#|#...#/#...#|#####/#####|#####/#####"}
p3:Part "Kiosk" {"layers": "###/###/###|###/###/###|###/###/###"}
p4:Part "Water tower" {"layers": "..##./..##./.....|..##./..##./.....|.###./.###./.###.|#####/#####/#####"}
p5:Part "Platform" {"layers": "######/######"}
p8:Part "Wagon" {"layers": "####/####|####/####"}
p10:Part "Clock" {"layers": "##/##|##/##|#./#.|##/##"}
p11:Part "Lamp" {"layers": "#../#..|#../#..|#../#..|###/###"}
p12:Part "Shelter" {"layers": "###/..#/..#|###/..#/..#|###/###/###"}
p14:Part "Tree" {"layers": ".#./.#./...|###/###/###|###/###/###|.../.#./..."}
p15:Part "Tunnel" {"layers": "#..#/#..#/#..#|#..#/#..#/#..#|####/####/####"}
p16:Part "Fence" {"layers": "#####|#####"}
p17:Part "Steps" {"layers": "###/###/###|###/###/...|###/.../..."}
p20:Part "Gantry" {"layers": "#.....#/#.....#|#.....#/#.....#|#.....#/#.....#|#######/#######"}
p21:Part "Crane" {"layers": "##.../##...|##.../##...|##.../##...|#####/#####"}
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 4}
```

In [Printer Packer](/blog/pytorch-for-dotnet-developers-playing-tetris) you moved a fence and rescued Riverside. This time leave the fence alone. Can you find a home for the clock by moving the lamp?

<details>
<summary>Show me where to put them</summary>

Press **Replay ★**. Pick **Lamp**, press **Rotate** once and move it eight squares right. You should be at X 10, Y 8, facing 270°. Press **Place**.

Pick **Clock**. Move it three squares right and seven towards the back to X 4, Y 8. Press **Place**.

</details>

That's sixteen. Haymarket’s row in the validation labels contains twelve zeroes and every single one of them is correct. I'd asked whether each routine worked. I'd never asked whether the parts fitted.

If I were spending another afternoon on this, I'd give the C# a thirteenth option. When it gets fifteen parts on the plate, try moving one. I'd collect those repairs and see whether I could teach a model which part to pick up first.

I started this because I didn't want to get out of bed to print a lamp post.

Turns out I only had to move it.
