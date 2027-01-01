# PyTorch for .NET Developers (Part 5) - Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Added a control that uses exactly the same new jobs with and without replay.*

<hidden/>

<datetime class="hidden">2027-01-05T16:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

A model trained on a 65 mm build plate now has to work on a 60 mm plate as well. The C# change is a single number. **How much of the neural network needs to change?**

The Westbank print has sixteen parts. Choose **Clip fitted** above the diagram to reserve a 5 mm strip along the edge of the plate. The application passes the reduced width to the original model and runs the placement check again.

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

The original suggestion now leaves the clock off the plate. Choose **Fine-tuned**. The usable width stays at 60 mm and all sixteen parts fit.

All three start with the water tower at the same angle. On the smaller plate the original model picked **Outline · 90°**. After a little more training it picked **Volume · 90°**. That changed the order of the remaining parts.

Does that mean the update worked? There are three different questions here.

* **Adaptation.** Does the new model make better suggestions for the smaller plate than the original model did?
* **Retention.** How many successful first attempts does it keep or lose on the original plate?
* **Generalisation.** Do those results hold for combinations of parts the model has never trained on, at both widths?

That's why the same held-out jobs run on both printers. A single overall score could hide a loss on one printer behind a gain on the other.

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- **5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate**
- [5.5. Turn It Around Again. Why Can More Rotation Options Make a 3D Packer Worse?](/blog/pytorch-for-dotnet-developers-rotation)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## What has to change immediately?

There's a very short answer for the C#.

```csharp
if (x + pose.Width > width || y + pose.Depth > Plate.Depth)
    continue;
```

Reduce `width` by one column and placements crossing the new edge become illegal. You can still use the old weights safely with respect to that boundary because the C# checks every proposed position.

The example reserves a strip the full depth of the plate. For a clip in one corner you could instead mark the relevant cells as occupied before placing the first part.

The [Part 4 model](/blog/pytorch-for-dotnet-developers-custom-networks) predicts which of twelve routines should run first. Its 3,600 training jobs all used the wider plate.

Look at how `train.py` encodes width. It subtracts thirteen. For every standard job the result was zero. The gradient of a weight multiplying that input was therefore zero too. Now that same weight is being multiplied by minus one.

Having a field in your training data called `width` isn't much use if you've only ever had one width.

## What does fine-tuning reuse?

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v2/printer-packer.zip). In `train.py` the model contains three sets of numbers.

| Where | Calculation | Parameters |
|---|---:|---:|
| Part embeddings | 24 × 8 | 192 |
| First linear layer | 10 × 48 + 48 biases | 528 |
| Output layer | 48 × 12 + 12 biases | 588 |
| Total | | 1,308 |

Training from scratch starts with random values for all 1,308 parameters. **Fine-tuning** starts with the values learnt on the original task and continues training with new examples.

```python
import copy
import torch
from train import fit

original = fit("network")
smaller = copy.deepcopy(original)
smaller.table.requires_grad_(False)
optimiser = torch.optim.Adam(smaller.parameters(), lr=0.006)
```

`smaller = original` would copy a reference, just as it would for a C# class. Training one would change both. `deepcopy` gives the two models independent tensors. The new optimiser starts with no history of the old gradients.

The trailing underscore in `requires_grad_` indicates a change in place. This call freezes the embedding table. The model can still read the eight numbers for a station, but only the 1,116 parameters in the two linear layers can change.

## Try it four ways

The experiment uses the first 512 training selections at the narrower width. Both printers use the same 900 validation selections. The test jobs stay separate.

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

Here are the results for seed 71. Each column counts complete plates on the **first** attempt, out of 900.

| Starting point | Original printer | Smaller printer |
|---|---:|---:|
| Leave it alone | 459 | 130 |
| Start again | 417 | 105 |
| Freeze the table | 395 | 123 |
| Fine-tune everything | 405 | 129 |
| Fine-tune with replay | 472 | 133 |

Full fine-tuning lost 54 first-attempt successes on the original printer and one on the smaller one. Looking only at the Westbank diagram would have hidden both results.

A model can lose performance on a previous task as it learns another one. A severe loss is called **catastrophic forgetting**. The old printer and its jobs haven't changed. The weights used to make those suggestions have.

## How sensitive is the result to initialisation?

Each row below starts with a different seed. Within a row, each fine-tuning run starts with a copy of the same trained model.

| Seed | Original before | Original after full | Original after replay | Smaller before | Smaller after full | Smaller after replay |
|---|---:|---:|---:|---:|---:|---:|
| 71 | 459 | 405 | 472 | 130 | 129 | 133 |
| 72 | 442 | 416 | 461 | 115 | 115 | 124 |
| 73 | 459 | 438 | 451 | 120 | 122 | 117 |

On the smaller printer replay averages 124.7 first hits against 121.7 before adaptation. With seed 73 it loses three. Three runs give little reason to expect a reliable improvement of that size.

### Was it just seeing fewer new examples?

Keeping the batch size constant means replay sees half as many new examples. Could the original model retain its performance simply by seeing less of the new data?

The sample includes a control so you can run the comparison without editing the training loop.

```python
from train import fit, metrics, validation

for seed in (71, 72, 73):
    base = fit("network", seed)
    for mode in ("control", "replay"):
        model = fit("network", seed, mode, base)
        print(seed, mode, metrics(model, validation)[0],
              metrics(model, validation + 1)[0])
```

In `batch_rows` both runs draw the old examples. The control then discards them with `rows[64:]`. Why bother drawing them? So the random number generator advances by the same amount. Both runs get exactly the same 64 new examples on every update.

| Seed | Original, new examples only | Original, with replay | Smaller, new examples only | Smaller, with replay |
|---|---:|---:|---:|---:|
| 71 | 419 | 472 | 122 | 133 |
| 72 | 435 | 461 | 121 | 124 |
| 73 | 437 | 451 | 130 | 117 |

Keeping old jobs in the batch helped on the original printer in all three runs. On the smaller printer the average gain over the control was **less than one job in 900**. The clearest benefit of replay here is retention. These runs test new combinations of familiar parts at two known widths. They tell us very little about a third printer with a different width.

<details>
<summary>One more dimension. What if the printed case changes size over time?</summary>

Suppose the printed parts form a telescopic instrument case. There's room for a stack 40 mm high while it's open and 35 mm when the lid is closed. A 38 mm assembly fits during assembly but prevents the lid from closing.

If everything stays inside, check against the closed size from the outset.

Now add a 5 mm alignment jig on top of a 34 mm assembly. The jig comes out before the lid closes. Checking the closed size throughout would reject a usable arrangement.

For a print, check where the outlines change with **height**. For the case, check when the space or contents change with **time**. The test now includes the temporary jig, its removal and the lid's travel. If the lid moves through occupied space, the path matters too.

A tensor for that experiment could have shape `[stage, height, depth, width]`. A fifth axis could hold alternative case designs. Unlike physical axes, stage and design don't represent directions in which you can rotate a part.

</details>

## When is it simpler to keep two models?

When the application already knows which printer will handle a job, it can choose the model before inference.

The two ONNX files are about 6 KB each. For the final experiment we'll use the original network for the 65 mm plate and the seed 71 replay model for the 60 mm one. Both will compete against a fixed list on previously unseen jobs.

Before timing them, what happens if we let the packer turn parts on their sides? Try [Part 5.5, Turn It Around Again](/blog/pytorch-for-dotnet-developers-rotation).

Next up is [Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment).
