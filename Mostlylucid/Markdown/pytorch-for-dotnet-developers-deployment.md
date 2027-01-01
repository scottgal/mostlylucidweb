# PyTorch for .NET Developers (Part 6) - Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Compare the first three attempts and try swapping the network's suggestions for two jobs with exactly the same area.*

<hidden/>

<datetime class="hidden">2027-01-06T17:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

Would you add ONNX Runtime to an ASP.NET Core application to save 53 calls to a C# method?

It depends what that method costs. In Printer Packer it tries to arrange sixteen parts on a 3D printer. A PyTorch model can predict which layout strategy is likely to work first. Running the prediction also takes time.

| Planning 900 jobs in C# | First attempt worked | Elapsed |
|---|---:|---:|
| Try the most successful routines first | 482 | 59.11 ms |
| Ask the neural network first | 512 | 66.75 ms |

On 900 previously unseen jobs the network found 30 more complete layouts on the first attempt. The application still took longer. We'll run the trained model in .NET, verify its predictions against Python and account for the difference.

Try the two approaches on Northbridge, a validation example separate from the test jobs. Choose **Outline · 90°**, the first choice on the fixed list. Then press **Replay ★**.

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

The network found a complete layout immediately. The fixed list found one after trying more strategies. Both would have sent the printer one job.

That distinction matters when choosing what to measure. Do you need a good first answer, a faster search or fewer print runs?

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [5.5. Turn It Around Again. Why Can More Rotation Options Make a 3D Packer Worse?](/blog/pytorch-for-dotnet-developers-rotation)
- **6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?**

</details>

[TOC]

## Run the model in ASP.NET Core

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v2/printer-packer.zip). The ZIP contains the C# geometry, the Python training code, two exported models and the expected scores for a set of reference jobs. You can run this part without installing Python.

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

The network chooses between twelve routines. The same C# that generated the training labels checks the suggested layout. Once you've exported the model, neither component needs a Python process.

## Where did the Python go?

PyTorch trained the function. The ONNX file describes its calculation and weights. ONNX Runtime executes it inside the .NET process.

```python
import torch
from train import context, fit, ids

model = fit("network")
torch.onnx.export(
    model, (ids[:1], context[:1]), "example.onnx",
    input_names=["ids", "plate"], output_names=["scores"],
    opset_version=18, dynamo=False
)
```

This export accepts one job at a time. `[:1]` keeps the outer batch dimension. If you already have a suitable ONNX model, you can start here. PyTorch was needed earlier to change how the model represented the inputs and learnt from examples.

### The most dangerous bug in this application

Sort `parts.json` alphabetically and the model will still load. The shapes will match. Without a catalogue check the endpoint could return 200. But the index for the station will have changed, and the weights at that index were trained for another part.

The **model contract** includes quite a bit of information that isn't apparent from the signature of `Run`.

| Value | What has to agree |
|---|---|
| `ids` | Sixteen distinct, sorted catalogue indices, Int64, shape 1 × 16 |
| `plate` | Two Float32 values, shape 1 × 2 |
| First feature | Sum of enclosing rectangle areas in cells, subtract 130, divide by ten |
| Second feature | Usable width in cells minus thirteen |
| `scores` | Twelve floats, four sorting rules with three starting angles each |
| Geometry | Same masks, catalogue order, tie breaking, orientation and scan order |

The exporter saves each name and layer mask in catalogue order in `standard.json` and `compact.json`. Before the endpoint starts, `Contract.Load` compares the current catalogue with the saved sequence. Swap two entries in a copy of `parts.json` and try `serve`. The application refuses to start. Restore the original order before continuing.

Keep `parts.json`, the ONNX files and the reference cases together. Add an end-to-end test using a named request and known positions. Numeric score checks alone can miss a catalogue reordered independently of the model.

## One session per model

Here are the session and inference methods from `Bench.cs`. The sample also includes a method for checking the reference scores.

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
        // Copy the scores while the native result is still alive.
        var scores = result.Single().AsTensor<float>();
        if (scores.Rank != 2 || scores.Dimensions[0] != 1 ||
            scores.Dimensions[1] != Plate.Plans || scores.Any(v => !float.IsFinite(v)))
            throw new InvalidDataException("Expected one finite score per strategy.");
        return scores.ToArray();
    }

    public void Dispose() => session.Dispose();
}
```

Register the planner with `builder.Services.AddSingleton(_ => new Planner("standard"))`. The container owns the session. Each request owns the result and copies the twelve floats before disposing it. Loading the model per request would add startup work to every prediction.

## Does .NET produce the same scores as Python?

`train.py` saves twelve PyTorch scores for each of 32 validation jobs per width. Before timing anything, the benchmark compares each result with ONNX Runtime, checks its length and rejects non-finite values. All 64 cases passed with an absolute tolerance of 0.0001.

That verifies the calculation on the reference cases. Whether the calculation is worth running takes a different test.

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

If none of the routines can place all sixteen parts, the endpoint returns 422. That tells the caller exactly which search failed. It doesn't prove that the parts can't fit.

## Why didn't it save time?

The final 900 selections were held out of training and validation. The benchmark runs each on both widths. For each printer, the fixed list uses the number of successful layouts across all 3,600 training jobs at that width. That's a strong competitor on the smaller plate, where the fine-tuning pool contained only 512 distinct jobs.

The timer includes inference when used, sorting the results, searching and checking layouts. It excludes HTTP, model loading, file I/O and startup checks. After a warm-up pass the benchmark alternates the execution order and reports the median of seven passes. These are local timings.

| Plate and strategy | First try | Complete after search | Attempts | ms |
|---|---:|---:|---:|---:|
| 65 mm, fixed list | 482 | 709 | 3,476 | 59.11 |
| 65 mm, model | 512 | 709 | 3,423 | 66.75 |
| 60 mm, fixed list | 141 | 303 | 7,846 | 116.72 |
| 60 mm, model | 151 | 303 | 7,873 | 125.65 |

A clean run from the downloaded ZIP took 58.06 ms for the fixed list and 65.77 ms for the model on the standard plate. Retraining and exporting fresh models gave 61.51 and 68.52 ms respectively. The attempt counts agreed across all three runs.

Those thirty extra first attempts are a net gain. On 72 jobs the network found a first answer the list missed. On 42 it lost a first answer the list got right. That's the same regression check as [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks).

On the standard printer 191 jobs exhausted all twelve strategies in both searches. That's **2,292 calls** whose cost a better first guess can't remove.

On the remaining 709 jobs the model reduced attempts from 1,184 to 1,131. That's 53 saved calls to `Pack` in exchange for 900 calls to ONNX Runtime. On the smaller plate the model got ten more first choices right and made **27 more attempts** overall. Where did those extra attempts come from?

## What did we ask the model to optimise?

The loss in Part 2 scores twelve yes or no predictions. Each strategy gets credit for predicting whether it will complete the layout. The loss never sees how long the C# spent trying the earlier strategies.

Suppose a job used to succeed on the second attempt and now succeeds on the first. That's one extra first-choice success and one call saved. On another job the first working strategy moves from second to sixth. The first-choice score doesn't change at all. The application has just spent four extra calls.

Here's the actual breakdown for the 60 mm plate, comparing the model with the fixed list on each job.

| Effect of using the model | Jobs | Change in calls to `Pack` |
|---|---:|---:|
| Found a layout sooner | 82 | −138 |
| Same number of attempts | 736 | 0 |
| Found a layout later | 82 | +165 |
| **Total** | **900** | **+27** |

Three quantities are easy to confuse here. The **training loss** measures the errors in the predicted outcomes. **First-choice accuracy** only looks at the strategy with the highest score. The **operational cost** includes inference and every attempt up to the first success or the end of the list.

Even the number of calls is an approximation. A routine that fails after placing three parts might be cheaper than one that fails on the sixteenth. If latency is the goal, measure elapsed time on complete requests before choosing what to deploy.

For this geometry the fixed list is the better deployment choice. For a more expensive mesh check, measure again. The useful comparison is the cost of all the predictions against the cost of the work they actually avoid.

## What about the linear model?

The [linear model won on validation](/blog/pytorch-for-dotnet-developers-custom-networks#count-the-regressions-as-well-as-the-wins). The original deployment benchmark used the hidden layer because that was the model we fine-tuned. Does the simpler version change the decision?

**This follow-up is exploratory.** The original test results were already known when we added this comparison. These are the same 900 jobs, not a fresh holdout. The 65 mm version uses the Part 3 embeddings and linear layer. For 60 mm the same replay procedure from Part 5 was applied to that simpler network.

| Plate | ONNX model | First try | Attempts | Model search | Fixed list in the same run |
|---|---|---:|---:|---:|---:|
| 65 mm | Linear | 496 | 3,426 | 68.49 ms | 62.06 ms |
| 65 mm | Hidden layer | 512 | 3,423 | 69.42 ms | 59.80 ms |
| 60 mm | Linear with replay | 143 | 7,887 | 124.69 ms | 116.82 ms |
| 60 mm | Hidden layer with replay | 151 | 7,873 | 124.96 ms | 116.30 ms |

On the wider plate the hidden layer got sixteen more first attempts right than the linear model. Across all 900 jobs it saved just **three calls**. The timings for the two networks are closer than the variation between runs of the fixed list. Neither beat the list on elapsed time.

The download includes `compare.py` alongside `train.py`. With the [Python environment from Part 1](/blog/pytorch-for-dotnet-developers) active, run `python compare.py` after `generate` and `python train.py`. The script exports the linear models to a temporary directory, checks their scores against Python and runs the same C# benchmark. The original files stay in place.

## Can failed suggestions become training data?

Riverside supplies two labels. **Outline · 0° failed. Volume · 0° worked.** Log those outcomes with the parts, usable plate dimensions and version of the placement code.

The other ten labels are unknown because the search stopped. Writing ten zeroes into the next training set would teach the model that every strategy it didn't try had failed.

One option is to run a complete search on a sample of jobs offline. Keep a later batch separate so you can check whether retraining improves future suggestions.

## What can we teach it next?

Suppose the first fifteen parts are already in place. Which one would you move to make room for the sixteenth?

That's a different prediction from the one we've trained. Try it on Haymarket. All twelve upright routines got stuck. The one below left the clock out.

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

All sixteen fit. We've just produced a training example for a second function.

```csharp
Part SuggestMove(Layout current, Part waiting);
```

For this layout, with the clock waiting, we know the lamp is a good answer. We can ask the C# code to pick up each of the other fourteen parts in turn and check whether moving it would also work. That's [multi-label classification again](/blog/pytorch-for-dotnet-developers-classification).

This time the input needs to include where the parts are. Move the lamp back and the list of catalogue IDs is identical. The answer to “can I put the clock here?” has changed.

## So what did we teach the first function?

In [Learning to Guess](/blog/pytorch-for-dotnet-developers) we started with code that could check an answer and asked whether we could learn which answer to try.

Here are two of the validation jobs from [Part 2](/blog/pytorch-for-dotnet-developers-classification). Both have sixteen parts, **141 squares** of enclosing rectangles and a 65 × 50 mm plate. I've picked this pair because you can see exactly where a rule based on area runs out of information.

Start with **Northbridge**. The network picked **Volume · 180°**. Try **Outline · 90°** instead. Now switch to **Slateford** in the view menu. It opens on the network's choice for that job. Try **Volume · 180°** there.

```boba
model "Two jobs with 141 squares"
display {"view":"Northbridge"}
p0:Part "Station" {"layers": "####/####/####|####/####/####|####/####/####|..../####/...."}
p1:Part "Signal" {"layers": "##../##..|.#../.#..|.#../.#..|####/####"}
p2:Part "Footbridge" {"layers": "#...#/#...#|#...#/#...#|#####/#####|#####/#####"}
p3:Part "Kiosk" {"layers": "###/###/###|###/###/###|###/###/###"}
p5:Part "Platform" {"layers": "######/######"}
p6:Part "Locomotive" {"layers": "#####/#####|#####/#####|##..#/##..#"}
p7:Part "Coach" {"layers": "#####/#####|#####/#####|#####/#####"}
p8:Part "Wagon" {"layers": "####/####|####/####"}
p9:Part "Bench" {"layers": "#..#/#..#|####/####|..../####"}
p10:Part "Clock" {"layers": "##/##|##/##|#./#.|##/##"}
p11:Part "Lamp" {"layers": "#../#..|#../#..|#../#..|###/###"}
p12:Part "Shelter" {"layers": "###/..#/..#|###/..#/..#|###/###/###"}
p13:Part "Buffet" {"layers": "####/####|####/####|####/####|.##./.##."}
p14:Part "Tree" {"layers": ".#./.#./...|###/###/###|###/###/###|.../.#./..."}
p16:Part "Fence" {"layers": "#####|#####"}
p17:Part "Steps" {"layers": "###/###/###|###/###/...|###/.../..."}
p18:Part "Van" {"layers": "####/####|####/####|.###/.###"}
p20:Part "Gantry" {"layers": "#.....#/#.....#|#.....#/#.....#|#.....#/#.....#|#######/#######"}
p22:Part "Hut" {"layers": "###/###/###|###/###/###|.../###/..."}
plot printer "Northbridge" {"width": 13, "depth": 10, "plan": 2, "queue": "p0 p1 p2 p3 p7 p8 p9 p10 p11 p12 p13 p14 p17 p18 p20 p22"}
plot printer "Slateford" {"width": 13, "depth": 10, "plan": 4, "queue": "p0 p1 p2 p3 p5 p6 p9 p10 p11 p12 p13 p16 p17 p18 p20 p22"}
```

| First strategy | Northbridge | Slateford |
|---|---:|---:|
| Volume · 180° | **16** | 13 |
| Outline · 90° | 13 | **16** |

Try the other ten if you like. **There isn't a single starting strategy that works for both jobs.** Slateford has exactly one successful routine. It's the one the network chose.

The area classifier had to give both jobs the same twelve scores. The embeddings let the network distinguish the two collections of parts. The training examples gave it a reason to prefer a different routine for each. Nobody wrote an `if` for Slateford.

How often is that distinction useful? Give the application a limit on the number of attempts and count complete layouts on the 900 standard test jobs.

| Attempts allowed per job | Fixed list | Neural network |
|---|---:|---:|
| One | 482 | **512** |
| Two | 602 | **603** |
| Three | 653 | 653 |
| All twelve | 709 | 709 |

The fixed list catches up almost immediately. For this printer I'd run the list. If each attempt meant running an expensive simulation, I'd want to know what those **30 extra first answers** were worth before making that decision.

There's a useful division of work here. The C# code that checks a layout gave us the examples to train the network. The same code checks its suggestions in the running application. When a suggestion fails, the next attempt can give us another example.

And now we can use that same checker to teach a different function. **Which part would you move?**

For Haymarket, you've already supplied the first answer.
