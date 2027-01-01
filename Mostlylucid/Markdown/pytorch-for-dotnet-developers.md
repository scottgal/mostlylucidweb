# PyTorch for .NET Developers - Learning to Guess

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Try fitting sixteen parts of a model railway on a single build plate.*

<hidden/>

<datetime class="hidden">2027-01-01T12:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

I'd quite like to go to bed.

I've got a station, a footbridge, a coach, a signal gantry and another twelve bits of a model railway to print. If I can get the lot onto one build plate I've got one print job. If I can't, I'm coming back to set up an entire second run for a lamp post.

Here's the layout my neural network suggested for Northbridge. Drag it round. Pick **1–25** to see what touches the plate, then **76–100** to see what's up in the air.

```boba
model "Northbridge · the overnight print"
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

Now change **Volume · 180°** to **Outline · 90°**. Same printer. Same parts. I've got a van, a clock and a lamp left over. Press **Replay ★** to get them back in.

I've called this little game **Printer Packer**. By the end of the series you'll have trained the model behind the star, run it from C# and had a go at beating it.

There are two bets here. Can I teach a model to find a layout faster than my existing C# search? And if I do, will I actually save myself a second print? I've got a stopwatch for the first question. Keep an eye on the lamp for the second.

> **What's PyTorch?** It's an open source library for building and training machine learning models. I use its Python API to write a function with some adjustable numbers in it. I give it examples, measure how far out its answers are and use PyTorch to work out how to adjust those numbers. Calling the trained function to make a prediction is **inference**.

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- **1. Learning to Guess**
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## I can write the check. Where do I get the guess?

Give me the positions of sixteen parts and I can tell you whether any two of them want the same bit of plastic in the same place. If I ask the same question tomorrow I'll get the same answer.

What I'd struggle to write is the line just before the check.

```csharp
var firstThingToTry = SuggestLayout(parts, plate);
```

Start with the biggest piece? Biggest how? The gantry takes up very little space on the plate. There's a great long beam at the top of it. Do I put it in early while I've got plenty of room, or see if it'll straddle something I've already placed?

I could write rules for every combination I run into. I've also got a perfectly good source of examples. Let the code try different ways of arranging parts, keep the results and see if I can **learn which one to try first**.

A trained model can be perfectly deterministic too. The difference is that I know how to check its answer and I don't know how to guarantee it'll give me a good one.

## What exactly did the network do up there?

The neural network has never drawn a railway station. All it gave me was twelve numbers.

I've written twelve ways of filling the plate. Pick a rule for deciding which part goes next and an angle to try first. For each part I walk along the front of the plate, then the next row back, trying four quarter turns wherever there's room. As soon as it fits, it stays there. If I can't place a part I stop that attempt.

| Order the parts by | What comes first? |
|---|---|
| Volume | Most occupied cells |
| Outline | Biggest rectangle enclosing the part when viewed from above |
| Base | Most cells touching the plate |
| Length | Longest horizontal side |

Each rule can start at 0°, 90° or 180°. The other three angles still get a go. That's four times three possible suggestions. I could add a fourth starting angle. I stopped at twelve strategies so I could afford to try every one on every example.

The model gave **Volume · 180°** the highest score for Northbridge. My C# worked out where each part went. [Boba](/blog/dimensional-entities) replays that algorithm in the browser using the recorded choice. You can change its mind.

### A small printer and a fairly large simplification

I made up 24 miniature parts. Each reserved cell is five millimetres across. The plate has 13 by 10 cells, so I've got 65 × 50 mm to play with. A cell includes whatever clearance I've allowed for. I'm assuming fixed upright parts that can turn on the plate.

I use the same outline for 25 consecutive layers at 0.2 mm each. Four different outlines get me to 20 mm. A real slicer has actual meshes, supports, tolerances and toolpaths to worry about. This is a placement experiment. Please don't order a model railway on the strength of it.

There's an interesting trap in **1–25**. Empty space there might have a gantry across it higher up. We'll come back to that.

## Why would a .NET developer use PyTorch when there's ONNX?

If somebody sent me a trained network which already did this, I'd start with ONNX Runtime in C#. There's one in the download. You can run it now.

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip), unpack it and open a terminal in the folder with `Plate.csproj`. You'll need the .NET 10 SDK.

```sh
dotnet run -c Release -- generate
dotnet run -c Release -- bench
```

The first command makes my examples. The second compares the supplied models against a fixed list of the most successful strategies. `serve` starts the ASP.NET Core version. There's no Python process to keep alive in production.

My problem was getting hold of a model trained on *my* 24 parts, *my* twelve routines and all the peculiar decisions I'd made writing them. That's where I used PyTorch.

| What I've got | What I'd try |
|---|---|
| A handful of quick checks | Run them all in C# and time it |
| A table of measurements and known outcomes | Try an ML.NET classifier as a baseline |
| A trained ONNX model | Run it with Microsoft.ML.OnnxRuntime |
| A need to experiment with what a product ID means and which weights to retrain | PyTorch, or TorchSharp if I want to stay in C# |

If modelling this took me a month and I could write a good enough rule by lunchtime, I'd have my answer. The reason it's worth a go here is that I've already got the expensive bit of the training setup. My own code can mark every attempt, including the failures.

I'm using Python because I can change the training code, inspect the numbers and export the result without rewriting the C# that places the parts. You can do the whole thing on a CPU.

## Where's the line that teaches it anything?

Start with a considerably less ambitious question. If I always put the most plastic on the plate first, starting at zero degrees, how often do I get all sixteen parts in?

In the first twenty jobs I tried, eleven worked. With Python 3.11 you can check that before installing PyTorch. Run this in the sample folder after `generate`.

```python
import json

with open("jobs.jsonl") as source:
    jobs = [json.loads(line) for line in source]

first_twenty = jobs[:40:2]
print(sum(job["counts"][0] == 16 for job in first_twenty))
```

Each job has two rows, one for each plate width. `[:40:2]` means start at the beginning, stop before row 40 and take every second row. In C# I'd write `jobs.Take(40).Where((job, i) => i % 2 == 0)`. The comparison gives me a Boolean. Python counts `True` as one when I add them up.

I'll start by guessing a quarter. That means I expect five successes. I'm out by six.

With Python 3.11 installed, create a virtual environment in the same directory as before.

```sh
python -m venv .venv
```

In PowerShell run `.venv\Scripts\Activate.ps1`. On macOS or Linux use `source .venv/bin/activate`. Then `python -m pip install -r requirements.txt`. Use `python3` to create the environment if that's what your machine calls it.

Save this as `first.py` and run `python first.py`.

```python
import torch

rate = torch.tensor(0.25, requires_grad=True)
optimiser = torch.optim.SGD([rate], lr=0.001)

for step in range(4):
    optimiser.zero_grad()
    expected = 20 * rate
    loss = (expected - 11) ** 2
    loss.backward()
    print(step, rate.item(), loss.item(), rate.grad.item())
    optimiser.step()
```

A **tensor** is a collection of numbers with a shape. That one's a single number. Later I'll have a table of parts and a batch of print jobs. `requires_grad=True` asks PyTorch to keep track of what I do to the number so it can calculate a derivative.

`[rate]` is a list containing the tensor itself. Think `new[] { rate }` where `rate` is an object. I've given the optimiser a reference to the very thing I want it to change. `.item()` gets the value out for printing. `** 2` squares it. The indentation does the job of the braces.

**Training** is the repeated exercise of making a prediction, scoring the mistake and changing something. The score I'm trying to minimise is the **loss**. I've squared the error so six too many and six too few both cost me 36.

### Gradients tell me which way to move

Change the rate a tiny bit. What happens to the loss? The slope here is `2 × (20 × rate - 11) × 20`. At a quarter that's **−240**. Increase the rate a little and the loss goes down.

`loss.backward()` works backwards through the calculation and leaves that number in `rate.grad`. It hasn't changed the guess. **`optimiser.step()` is the line that does that.**

```csharp
rate -= 0.001f * gradient;  // 0.25 - 0.001 × -240 = 0.49
```

| Guess | Expected successes | Loss | Gradient |
|---:|---:|---:|---:|
| 0.25 | 5 | 36 | −240 |
| 0.49 | 9.8 | 1.44 | −48 |
| 0.538 | 10.76 | 0.0576 | −9.6 |
| 0.5476 | 10.952 | 0.002304 | −1.92 |

```boba
model "Eleven complete plates out of twenty"
small:Step "Converge" {"lr":0.001}
edge:Step "Oscillate" {"lr":0.0025}
large:Step "Diverge" {"lr":0.003}
plot quadratic "Squared error" {"minimum":0.55,"scale":400,"start":0.25}
display {"view":"Squared error"}
```

Wind the update back to zero and try 0.0025. The rate bounces between 0.25 and 0.85. At 0.003 each correction makes things worse. The **learning rate** controls how big a step you take. A perfectly correct gradient won't save you from taking too big a one.

Try leaving out `zero_grad()`. PyTorch adds gradients together. On the second pass you'll be using the first −240 as well as the new −48.

## I've trained a division

`11f / 20`. I'd have saved you quite a bit of typing.

There's a more interesting problem. Across all 3,600 training jobs that same routine worked 1,752 times. On the next 900 it worked 432 times. My beautifully learnt 55% was a very good answer to a question about twenty jobs.

And even if I knew the exact percentage, I've still got a lamp on the bench. I'd like to give my function the contents of **this** print job and have it suggest what I should try.

Next up is [Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification).
