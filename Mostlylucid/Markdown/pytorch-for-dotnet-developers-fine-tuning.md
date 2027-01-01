# PyTorch for .NET Developers (Part 5) - Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. I repeated the experiment with exactly the same new jobs to check what replay bought me.*

<hidden/>

<datetime class="hidden">2027-01-05T16:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

I've put a clip on my 3D printer. I've lost five millimetres of usable width and the station clock.

Here's Westbank. Sixteen parts, all quite happily arranged on a 65 × 50 mm build plate. Change **Build plate** to **Clip fitted** at the top of the figure. I've kept the same sixteen parts and the same trained weights. My C# has lost the strip down the right.

```boba
model "Westbank · five millimetres less"
display {"view":"Build plate"}
p1:Part "Signal" {"layers": "##../##..|.#../.#..|.#../.#..|####/####"}
p3:Part "Kiosk" {"layers": "###/###/###|###/###/###|###/###/###"}
p4:Part "Water tower" {"layers": "..##./..##./.....|..##./..##./.....|.###./.###./.###.|#####/#####/#####"}
p7:Part "Coach" {"layers": "#####/#####|#####/#####|#####/#####"}
p9:Part "Bench" {"layers": "#..#/#..#|####/####|..../####"}
p10:Part "Clock" {"layers": "##/##|##/##|#./#.|##/##"}
p12:Part "Shelter" {"layers": "###/..#/..#|###/..#/..#|###/###/###"}
p14:Part "Tree" {"layers": ".#./.#./...|###/###/###|###/###/###|.../.#./..."}
p15:Part "Tunnel" {"layers": "#..#/#..#/#..#|#..#/#..#/#..#|####/####/####"}
p16:Part "Fence" {"layers": "#####|#####"}
p18:Part "Van" {"layers": "####/####|####/####|.###/.###"}
p19:Part "Taxi" {"layers": "###/###|.#./.#."}
p20:Part "Gantry" {"layers": "#.....#/#.....#|#.....#/#.....#|#.....#/#.....#|#######/#######"}
p21:Part "Crane" {"layers": "##.../##...|##.../##...|##.../##...|#####/#####"}
p22:Part "Hut" {"layers": "###/###/###|###/###/###|.../###/..."}
p23:Part "Barrier" {"layers": "##../##..|####/####"}
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 4}
plot printer "Clip fitted" {"width": 12, "depth": 10, "plan": 4}
plot printer "Fine-tuned" {"width": 12, "depth": 10, "plan": 1}
```

Now choose **Fine-tuned**. Look at the width. Still 60 mm. The clock's back.

All three start with the water tower at the same angle. On the smaller plate the original model picked **Outline · 90°**. After a little more training it picked **Volume · 90°**. That changed the order of the remaining parts.

Did I need to train another model to do that? You can select **Volume · 90°** yourself. The interesting question is whether I can teach it to make a better first suggestion across hundreds of different jobs without spoiling the suggestions on my other printer.

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- **5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate**
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## What has to change immediately?

There's a very short answer for the C#.

```csharp
if (x + pose.Width > width || y + pose.Depth > Plate.Depth)
    continue;
```

Take one column off `width` and a whole set of placements becomes illegal. The trained model doesn't get a vote. I can carry on using yesterday's weights and still keep every part off the clip.

I've simplified the clip to a strip the full depth of the plate. For a clip in one corner I'd mark the actual occupied cells before placing the first part. Otherwise I've thrown away quite a lot of useful space.

The model's job is to suggest which of twelve ways of filling the remaining space to try first. The model I trained in [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks) has seen 3,600 jobs, all of them on the wider plate.

There's a small trap in the input I gave it. I subtracted thirteen from the plate width. On every one of those jobs the result was zero. Multiply any weight by zero and you get zero. The weights connected to that input have had no useful gradient from it. On the smaller printer I've just started multiplying them by minus one.

Having a field in your training data called `width` isn't much use if you've only ever had one width.

## What do I actually keep when I fine-tune?

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip). In `train.py` the model contains three sets of numbers.

| Where | Calculation | Parameters |
|---|---:|---:|
| Part embeddings | 24 × 8 | 192 |
| First linear layer | 10 × 48 + 48 biases | 528 |
| Output layer | 48 × 12 + 12 biases | 588 |
| Total | | 1,308 |

I could initialise those 1,308 numbers randomly and start again. Or I could start with the values from the first printer. Continuing training from those learnt values is **fine-tuning**.

```python
import copy
import torch
from train import fit

original = fit("network")
smaller = copy.deepcopy(original)
smaller.table.requires_grad_(False)
optimiser = torch.optim.Adam(smaller.parameters(), lr=0.006)
```

`smaller = original` would have been the Python equivalent of assigning one C# class reference to another. I'd have fine-tuned my comparison model as well. `deepcopy` gives me independent tensors. I also start a fresh optimiser.

That last underscore in `requires_grad_` matters. PyTorch uses it on methods which change the object in place. I've frozen the table. I can still read the eight numbers for a station. The 1,116 numbers in the two linear layers can change.

## Try it four ways

I used the first 512 training selections at the narrower width. The 900 validation selections are identical between printers. The test jobs stay shut away.

```python
from train import fit, validation, metrics

base = fit("network")
for mode in ["scratch", "freeze", "full", "replay"]:
    start = None if mode == "scratch" else base
    model = fit("network", 71, mode, start)
    print(mode, metrics(model, validation)[0],
                metrics(model, validation + 1)[0])
```

Why add one? The generator writes a wide job followed by its narrow counterpart. `validation` contains the even row indices. Add one to each to select the same shopping lists on the smaller plate.

Each run gets 60 batches of 128. Scratch starts with random weights at a learning rate of 0.02. The other three start from the trained model at 0.006. Freeze keeps the embedding table. Full lets everything change. Replay replaces half of every batch with original jobs.

Here's my run with seed 71. I've counted complete plates on the **first** attempt, out of 900.

| Starting point | Original printer | Smaller printer |
|---|---:|---:|
| Leave it alone | 459 | 130 |
| Start again | 417 | 105 |
| Freeze the table | 395 | 123 |
| Fine-tune everything | 405 | 129 |
| Fine-tune with replay | 472 | 133 |

I managed to lose 54 successful first suggestions on the original printer and one on the smaller one by fine-tuning everything. Excellent use of an afternoon.

People call the loss of performance on a previous task **catastrophic forgetting**. The old printer hasn't changed. My answers to its questions have.

## Was I lucky?

I repeated the experiment with three seeds. Each row below is a separate initial training run followed by adaptation. Within a row the fine-tuning runs start with copies of the same model.

| Seed | Original before | Original after full | Original after replay | Smaller before | Smaller after full | Smaller after replay |
|---|---:|---:|---:|---:|---:|---:|
| 71 | 459 | 405 | 472 | 130 | 129 | 133 |
| 72 | 442 | 416 | 461 | 115 | 115 | 124 |
| 73 | 459 | 438 | 451 | 120 | 122 | 117 |

On the smaller printer replay averages 124.7 first hits against 121.7 before adaptation. With seed 73 it loses three. I wouldn't promise a customer an improvement on the strength of that.

### Was it just seeing fewer new examples?

I've kept the batch size constant. That means replay sees half as many new jobs. Perhaps I'd get the benefit just by showing it less of the new data.

I ran it again. In `fit` in `train.py`, just after the line which replaces half the batch with old examples, add this line at the same indentation inside the replay branch.

```python
        if mode == 'replay':
            rows[:64] = train[torch.randint(len(train), (64,))]
            rows = rows[64:]  # control run only
```

Why draw the old examples and throw them away? So the random number generator advances by the same amount. The two runs get exactly the same 64 new examples on each update. Save a copy of the file before doing this. Restore it before exporting the models for Part 6.

| Seed | Original, new examples only | Original, with replay | Smaller, new examples only | Smaller, with replay |
|---|---:|---:|---:|---:|
| 71 | 419 | 472 | 122 | 133 |
| 72 | 435 | 461 | 121 | 124 |
| 73 | 437 | 451 | 130 | 117 |

Keeping the old jobs in the batch helped on the original printer in all three runs. On the small one the average gain over that control was **less than one job in 900**. What I bought with replay was mostly the ability to keep using the first printer.

<details>
<summary>One more dimension. What if the printed case changes size over time?</summary>

Suppose I'm printing parts for a telescopic instrument case. It can hold a stack 40 mm high while it's open. Push the lid home and I've got 35 mm. My 38 mm assembly fits beautifully until I try to post it.

If everything stays inside, check against the closed size from the outset. I don't need to learn anything about lids.

Now add a 5 mm alignment jig that sits on top of a 34 mm assembly while I fit it. The jig comes out before I close the case. Checking the closed size throughout would reject a perfectly usable arrangement.

That's the same trick as the printer layers. For the print I ask where the outline changes with **height**. For the case I ask when the available space or the contents change with **time**. I'd check the assembly with the jig in, take the jig out and check the lid travel. If the lid sweeps through space occupied by a part I'd have to check the path too.

I can represent that as `[stage, height, depth, width]`. A fifth axis might enumerate alternative case designs. Those are separate scenarios. I can't rotate an awkward part into next Tuesday.

</details>

## The cheapest way I know to avoid forgetting

Keep both files.

They're about 6 KB each. I know which printer I've selected before I run inference. I'll use the original network for the 65 mm plate and the seed 71 replay model for the 60 mm one. I'll compare both against the cheap fixed list on orders we haven't used to choose the weights.

Next up is [Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment).
