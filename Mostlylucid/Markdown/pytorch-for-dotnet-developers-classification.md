# PyTorch for .NET Developers (Part 2) - Choosing a 3D Printer Layout With a PyTorch Classifier

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Added a way to calculate the best possible first guess using area alone.*

<hidden/>

<datetime class="hidden">2027-01-02T13:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

There are twelve ways to arrange the parts for a 3D print in this example. For one job, three of them work. **Which answer do you give PyTorch when you're training it?**

All three. A classifier can learn to answer twelve separate yes or no questions in one call. That lets you teach it which strategies work without arbitrarily picking a favourite.

How much information does the classifier need? Switch between **Portobello**, **Northbridge** and **Meadowbank**. Each job has sixteen parts. We're placing the largest volumes first and starting at 0°.

```boba
model "Three jobs with 141 squares each"
display {"view":"Portobello"}
p0:Part "Station" {"layers": "####/####/####|####/####/####|####/####/####|..../####/...."}
p1:Part "Signal" {"layers": "##../##..|.#../.#..|.#../.#..|####/####"}
p2:Part "Footbridge" {"layers": "#...#/#...#|#...#/#...#|#####/#####|#####/#####"}
p3:Part "Kiosk" {"layers": "###/###/###|###/###/###|###/###/###"}
p4:Part "Water tower" {"layers": "..##./..##./.....|..##./..##./.....|.###./.###./.###.|#####/#####/#####"}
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
p15:Part "Tunnel" {"layers": "#..#/#..#/#..#|#..#/#..#/#..#|####/####/####"}
p16:Part "Fence" {"layers": "#####|#####"}
p17:Part "Steps" {"layers": "###/###/###|###/###/...|###/.../..."}
p18:Part "Van" {"layers": "####/####|####/####|.###/.###"}
p19:Part "Taxi" {"layers": "###/###|.#./.#."}
p20:Part "Gantry" {"layers": "#.....#/#.....#|#.....#/#.....#|#.....#/#.....#|#######/#######"}
p21:Part "Crane" {"layers": "##.../##...|##.../##...|##.../##...|#####/#####"}
p22:Part "Hut" {"layers": "###/###/###|###/###/###|.../###/..."}
p23:Part "Barrier" {"layers": "##../##..|####/####"}
plot printer "Portobello" {"width": 13, "depth": 10, "plan": 0, "queue": "p1 p4 p5 p6 p7 p8 p10 p11 p12 p15 p16 p17 p19 p21 p22 p23"}
plot printer "Northbridge" {"width": 13, "depth": 10, "plan": 0, "queue": "p0 p1 p2 p3 p7 p8 p9 p10 p11 p12 p13 p14 p17 p18 p20 p22"}
plot printer "Meadowbank" {"width": 13, "depth": 10, "plan": 0, "queue": "p0 p1 p2 p3 p5 p6 p7 p9 p10 p11 p12 p13 p15 p18 p19 p22"}
```

Portobello fits. Northbridge and Meadowbank both stop at thirteen. Now try **Volume · 180°** on each of those two. Northbridge fits all sixteen. Meadowbank still stops at thirteen.

Add up the areas of the rectangles enclosing each part and you get 141 squares for all three jobs. Give the model just that total and the plate width and you've asked the same function call to produce three different sets of answers.

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- **2. Choosing a 3D Printer Layout With a PyTorch Classifier**
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [5.5. Turn It Around Again. Why Can More Rotation Options Make a 3D Packer Worse?](/blog/pytorch-for-dotnet-developers-rotation)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## From one prediction to twelve

[Part 1](/blog/pytorch-for-dotnet-developers) estimated how often one placement routine worked. Now each job contains sixteen parts from a catalogue of 24. We want the model to suggest which routine to run first for that particular job.

Here's the C# signature for the first version.

```csharp
float[] Score(int totalArea, int usableWidth);
```

The first score is for trying the largest volume first, starting at 0°. The second is for the same rule starting at 90°. Each of the twelve outputs has its own correct answer for each job.

That's **multi-label classification**. A job can belong to several categories at once. If you stored only the first successful routine, you'd turn other perfectly good solutions into apparent failures.

## Generate training labels in C#

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v2/printer-packer.zip) and run `dotnet run -c Release -- generate`. Open `Program.cs`. This loop produces the labels.

```csharp
var counts = Enumerable.Range(0, Plate.Plans)
    .Select(plan => plate.Pack(ids, width, plan).Count)
    .ToArray();
```

`Plate.Plans` is twelve. The C# checks the occupied cells at every height before committing a position. [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks) covers the geometry. The generator saves the number of parts placed. For training, a routine gets a one if it places all sixteen parts and a zero otherwise.

```python
import torch
from train import jobs

# One Boolean per strategy. Convert to 0.0 or 1.0 for the loss function.
labels = torch.tensor([j['counts'] for j in jobs]).eq(16).float()
```

The bit inside square brackets is a Python list comprehension. The LINQ equivalent is `jobs.Select(j => j.Counts).ToArray()`. Once PyTorch has a rectangular table of counts, `eq(16)` compares every cell with sixteen. `float()` gives us ones and zeroes.

For Northbridge the row reads like this. Each group of three is a different sorting rule. The columns are starting angles.

| First part chosen by | 0° | 90° | 180° |
|---|---:|---:|---:|
| Volume | 13 | 13 | **16** |
| Outline | **16** | 13 | **16** |
| Base | 13 | 13 | 13 |
| Length | 13 | 12 | 14 |

Notice Outline. The first and third answers work. The one between them leaves three parts behind. All three try exactly the same angles. They just try them in a different order and stop at the first legal position.

## Training, validation and test data

The generator creates 5,400 distinct selections of sixteen parts. It runs each selection on two plate widths for the fine-tuning experiment later in the series. Both versions stay in the same set.

| Set | Selections | Purpose |
|---|---:|---|
| Training | 3,600 | Fit the weights and count how often each strategy works |
| Validation | 900 | Inspect errors and compare design choices |
| Test | 900 | Compare the finished choices in .NET |

Every time you change the model because of a test result, you use that result to make a design decision. Do it often enough and your test set has become another validation set.

The training results also give us a cheap baseline. **Outline · 90°** worked on 1,917 training jobs, more than any other strategy. Always trying it first solves 450 of the 900 validation jobs on the first attempt.

## Teach twelve little functions at once

Run `python train.py` after the [setup in Part 1](/blog/pytorch-for-dotnet-developers). It trains all the examples and exports the models, so it'll also print the ending of the series if you let it. To try just today's model, save this beside `train.py` and run it instead.

```python
from train import fit, validation, metrics

model = fit("area")
print(metrics(model, validation))  # [450, 629, 3781]
```

Inside `Ranker` the bit doing the work is `nn.Linear(2, 12)`. Twelve versions of the same little function, each with its own three adjustable numbers.

```csharp
scores[i] = areaWeight[i] * area + widthWeight[i] * width + bias[i];
```

The code subtracts 130 from the area and divides by ten. It subtracts thirteen from the width. Northbridge goes in as `[1.1, 0]`. Every standard plate is thirteen cells wide so the second number contributes nothing on this run.

Each raw score is a **logit**. `binary_cross_entropy_with_logits` compares each score with its own label. It penalises a large positive score on a failure and a large negative score on a success. All three of Northbridge's working strategies get credit.

```python
from torch import nn
from train import batch_rows, context, ids, labels
import torch

# One update on the area model from the previous example.
optimiser = torch.optim.Adam(model.parameters(), lr=0.02)
rows = batch_rows("base")
optimiser.zero_grad()
scores = model(ids[rows], context[rows])
loss = nn.functional.binary_cross_entropy_with_logits(scores, labels[rows])
loss.backward()
optimiser.step()
```

`rows` is a list of indices in tensor form. Indexing the table with it fetches 128 jobs at a time. That's a **batch**. The model returns a 128 by 12 table of scores. The loss function averages the errors into one number for the same `backward()` call you saw in Part 1.

Adam is an optimiser that keeps a history of each parameter's gradients to adjust its steps. As in Part 1, `step()` changes the weights.

## Does the classifier beat the fixed list?

```boba
model "Northbridge · area alone"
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
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 0}
```

The star marks **Volume · 0°**. Select **Volume · 180°**. The bench, clock and lamp now fit. The original suggestion left all three off the plate.

The classifier solved 450 of the 900 validation jobs on the first attempt and 629 within three attempts. The fixed list managed 450 and 633. Across the whole set the classifier needed 3,781 attempts against 3,774 for the fixed list.

These 47 jobs all have the same total area. The first two axes show how many of the sixteen parts fitted using two different strategies. The third shows how many strategies completed the job. Switch to **What the model saw**.

```boba
model "47 print jobs with the same bounding area"
display {"view":"What fitted","focus":"j11","labels":false}
j11:Job "Northbridge" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 13, "Outline": 13, "Solutions": 3}
j62:Job "Portobello" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 12}
j65:Job "Meadowbank" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 13, "Outline": 12, "Solutions": 0}
j71:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 7}
j80:Job "Gantry / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 9}
j96:Job "Taxi / Gantry / Crane" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 6}
j114:Job "Taxi / Crane / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 7}
j167:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 10}
j179:Job "Taxi / Crane / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 12}
j203:Job "Gantry / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 14, "Outline": 16, "Solutions": 5}
j208:Job "Van / Taxi / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 8}
j212:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 9}
j225:Job "Taxi / Gantry / Crane" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 6}
j267:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 15, "Outline": 13, "Solutions": 1}
j291:Job "Van / Taxi / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 10}
j314:Job "Leith" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 12, "Outline": 16, "Solutions": 3}
j316:Job "Taxi / Gantry / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 8}
j368:Job "Taxi / Gantry / Crane" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 7}
j384:Job "Gantry / Crane / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 9}
j403:Job "Gantry / Crane / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 15, "Solutions": 2}
j408:Job "Taxi / Crane / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 8}
j425:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 10, "Outline": 16, "Solutions": 5}
j442:Job "Taxi / Gantry / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 15, "Solutions": 3}
j443:Job "Taxi / Crane / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 4}
j445:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 12}
j504:Job "Gantry / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 15, "Solutions": 3}
j542:Job "Gantry / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 13, "Outline": 15, "Solutions": 1}
j584:Job "Van / Taxi / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 13, "Outline": 16, "Solutions": 4}
j589:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 15, "Outline": 16, "Solutions": 10}
j626:Job "Taxi / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 15, "Outline": 11, "Solutions": 0}
j632:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 8}
j634:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 9}
j637:Job "Van / Gantry / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 15, "Outline": 16, "Solutions": 1}
j662:Job "Gantry / Crane / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 8}
j693:Job "Gantry / Crane / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 9}
j705:Job "Gantry / Crane / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 15, "Solutions": 9}
j774:Job "Gantry / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 5}
j782:Job "Gantry / Crane / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 9}
j792:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 14, "Outline": 16, "Solutions": 3}
j798:Job "Van / Gantry / Crane" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 6}
j824:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 4}
j851:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 12, "Outline": 16, "Solutions": 4}
j869:Job "Gantry / Crane / Hut" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 13, "Outline": 15, "Solutions": 2}
j881:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 15, "Outline": 16, "Solutions": 4}
j883:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 13, "Outline": 14, "Solutions": 0}
j884:Job "Gantry / Crane / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 6}
j885:Job "Gantry / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 16, "Outline": 16, "Solutions": 8}
view * "What fitted" Volume Outline Solutions
view * "What the model saw" Area Width Depth
```

All 47 jobs collapse into one point. The view shows plate width, depth and total area of the rectangles enclosing the parts. Depth is constant, so the classifier only takes the other two values. Even those are identical for all 47 jobs.

Here are the three plates from the start.

| Job | Total rectangle area | Successful routines |
|---|---:|---:|
| Portobello | 141 | 12 |
| Northbridge | 141 | 3 |
| Meadowbank | 141 | 0 |

That's 141 grid squares on a plate with room for 130. The rectangles can overlap because a railway bridge has a rather useful hole underneath it.

A model that hasn't learnt an available relationship may be **underfitting**. This is a different problem. A deterministic function given identical arguments must return the same scores, even when the correct labels differ.

> **No amount of training can recover information you've already discarded.**

We can put a number on that limitation. For each area, look at the validation answers and choose the routine that worked most often for that area. This uses information the model wouldn't have in production, so it gives us an upper bound.

```python
from train import context, labels, validation

areas = context[validation, 0]
best = 0
for area in areas.unique():
    rows = validation[areas == area]
    successes = labels[rows].sum(dim=0)
    best += int(successes.max())
print(best)  # 483
```

`areas == area` makes a Boolean mask. It's the tensor equivalent of a `Where` clause. Summing down the rows gives twelve totals, one per routine.

On these 900 validation jobs, **483** is the most first attempts any deterministic function of area and plate width could get right. That's a ceiling for this sample and these inputs. A different set of jobs could give a different ceiling. On **683** of the 900 jobs at least one strategy works. That leaves 200 potentially successful first attempts out of reach before training even starts.

The JSON record already contains the information we threw away. How do you give a neural network a list of catalogue IDs?

Next up is [Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings).
