# PyTorch for .NET Developers (Part 2) - Choosing a 3D Printer Layout With a PyTorch Classifier

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. I counted how many first attempts even a perfect guesser could get right using area alone.*

<hidden/>

<datetime class="hidden">2027-01-02T13:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

I've just given my neural network 47 different jobs for a 3D printer. It's made exactly the same suggestion 47 times.

I was about to start debugging the Python. Then I looked at the arguments I'd passed in from C#.

Each pearl below represents a print job, or several if the values coincide. Two axes count how many parts I got on the plate using two different routines. The third counts how many of my twelve routines managed all sixteen. Pick **What the model saw**.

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
j314:Job "Crane / Hut / Barrier" {"Area": 141, "Width": 13, "Depth": 10, "Volume": 12, "Outline": 16, "Solutions": 3}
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

One point. In that view I've plotted width, depth and the sum of the areas of the rectangles around the parts. The depth never changes, so I only pass the other two numbers to the model. Even those are identical for all 47 jobs.

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- **2. Choosing a 3D Printer Layout With a PyTorch Classifier**
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## What do I want PyTorch to tell me?

I'm printing a miniature railway. I've got sixteen parts from a catalogue of 24. My C# tries to place each part on a grid, turning it through four orientations as it goes. [Part 1](/blog/pytorch-for-dotnet-developers) taught me how often one routine worked. I want to pick a routine for the job in front of me.

The interface I'd like looks something like this.

```csharp
float[] Score(int totalArea, int usableWidth);
```

Each of the twelve floats answers a different yes or no question. If I start with the most plastic, facing forwards, will I fit all sixteen? What if I start at 90°? What if I pick the biggest base first?

That's **multi-label classification**. One print job can have several correct answers. Thank goodness. I'd hate to have to explain to a perfectly functional neural network why it was wrong to suggest a layout which worked.

## The training data is a loop I can write in C#

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip) and run `dotnet run -c Release -- generate`. Open `Program.cs`. With a little formatting, this is where my labels come from.

```csharp
var counts = Enumerable.Range(0, Plate.Plans)
    .Select(plan => plate.Pack(ids, width, plan).Count)
    .ToArray();
```

`Plate.Plans` is twelve. For each part, the C# checks the occupied cells at every height before committing a position. I'll take that check apart in [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks). I keep the count because there's a difference between getting stuck on part three and leaving a single lamp on the bench. For this experiment I give the model one mark for getting all sixteen on. No half marks.

```python
labels = torch.tensor([j['counts'] for j in jobs]).eq(16).float()
```

The bit inside square brackets is a Python list comprehension. In LINQ I'd write `jobs.Select(j => j.Counts).ToArray()`. Once PyTorch has a rectangular table of counts, `eq(16)` compares every cell with sixteen. `float()` gives me ones and zeroes.

For Northbridge the row reads like this. Each group of three is a different sorting rule. The columns are starting angles.

| First part chosen by | 0° | 90° | 180° |
|---|---:|---:|---:|
| Volume | 13 | 13 | **16** |
| Outline | **16** | 13 | **16** |
| Base | 13 | 13 | 13 |
| Length | 13 | 12 | 14 |

Notice Outline. The first and third answers work. The one between them leaves three parts behind. All three try exactly the same angles. They just try them in a different order and stop at the first legal position.

## Somewhere to keep my hands off

I've generated 5,400 distinct selections of sixteen parts. I run each selection twice because I'm going to change the available width later. Both versions of a selection stay together.

| Set | Selections | What I use them for |
|---|---:|---|
| Training | 3,600 | Fit the weights and count how often each strategy works |
| Validation | 900 | Make mistakes in public, change the model and try again |
| Test | 900 | Compare the finished choices in .NET |

If I keep changing things because I've seen the test score, I've acquired another validation set.

There's a rather good competitor hiding in that first row. **Outline · 90°** worked on 1,917 training jobs. More than any other strategy. If I always try it first, I get 450 of the 900 validation jobs right. That's what I have to beat.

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

I subtract 130 from the total area and divide by ten. I subtract thirteen from the width. Northbridge goes in as `[1.1, 0]`. Every standard plate is thirteen cells wide so the second number contributes precisely nothing on this run.

Each raw score is a **logit**. I train it against its own label using `binary_cross_entropy_with_logits`. It penalises a large positive score on a failure and a large negative score on a success. I can reward all three of Northbridge's good answers in one go.

```python
scores = model(ids[rows], context[rows])
loss = nn.functional.binary_cross_entropy_with_logits(scores, labels[rows])
opt.zero_grad()
loss.backward()
opt.step()
```

`rows` is a list of indices in tensor form. Indexing the table with it fetches 128 jobs at a time. That's a **batch**. I get a 128 by 12 table of scores. The loss function averages the errors into one number so I can call the same `backward()` you saw in Part 1.

I use Adam here. It's an optimiser which keeps some history of each parameter's gradients to adjust its steps. It still changes the weights on `step()`.

## Which layout did I actually get?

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

The star's on **Volume · 0°**. Select **Volume · 180°**. I've just got the bench, clock and lamp on the plate by changing my mind about which way round to try things first.

On the 900 validation jobs I got 450 right first time, 629 within three attempts and made 3,781 attempts in all. The fixed list managed 450, 633 and 3,774. I could have saved myself the trouble.

Look at just three of those 47 identical inputs.

| Job | Total rectangle area | Successful routines |
|---|---:|---:|
| Portobello | 141 | 12 |
| Northbridge | 141 | 3 |
| Meadowbank | 141 | 0 |

That's 141 grid squares on a plate with room for 130. The rectangles can overlap because a railway bridge has a rather useful hole underneath it.

There's a distinction I want to hang onto here. A model that hasn't learnt a relationship it could see might be **underfitting**. Here I've given my function identical arguments and asked it for different return values.

> **No amount of training can recover information you've already discarded.**

How much is that costing me? I cheated. For each area I looked at the validation answers and picked the routine that worked most often for that area.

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

`areas == area` makes a Boolean mask. It's the tensor equivalent of a `Where` clause. The sum runs down the rows so I get twelve totals, one per routine.

Even with the answers in front of me I can only get **483** first attempts right if I have to make the same suggestion for each area. On **683** of those 900 jobs at least one routine works. Two hundred potentially good first answers are out of reach before I've written a line of training code.

I do actually have the list of parts. It's sitting in the very same JSON record.

Next up is [Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings).
