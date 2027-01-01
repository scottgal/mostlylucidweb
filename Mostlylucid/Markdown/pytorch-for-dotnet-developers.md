# PyTorch for .NET Developers - Learning to Guess

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Added the fully rotated Leith layout and the commented C# and Python sample with reproducible checks.*

<hidden/>

<datetime class="hidden">2027-01-01T12:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

We're very good at writing code that follows instructions. **How do we write code that guesses?**

In C# you normally write down the rules that turn an input into an answer. With a neural network you can give it examples of the inputs and the answers, then train it to discover the patterns that connect them.

**A guess is what you get when you apply those learnt patterns to a new input.**

Take a 3D printer. Given a set of parts and their positions, you can write a C# function to check whether they fit on the build plate. Check the edges. Check for collisions. Return `true` or `false`.

Now take away the positions.

The check still works. It just can't tell you which arrangement to try first. Could a function learn to make that choice from the results of a few thousand previous attempts?

Here's the finished example, **Printer Packer**. The neural network chose a strategy for printing sixteen parts of Leith station. C# decided where each part went. Six ended up on a different face. Look straight down and the parts cover 126 of the 130 squares on the plate.

```boba
model "Leith · sixteen parts on one plate"
display {"view":"Build plate"}
p0:Part "Station" {"layers": "####/####/####|####/####/####|####/####/####|..../####/...."}
p1:Part "Signal" {"layers": "##../##..|.#../.#..|.#../.#..|####/####"}
p2:Part "Footbridge" {"layers": "#...#/#...#|#...#/#...#|#####/#####|#####/#####"}
p3:Part "Kiosk" {"layers": "###/###/###|###/###/###|###/###/###"}
p5:Part "Platform" {"layers": "######/######"}
p6:Part "Locomotive" {"layers": "#####/#####|#####/#####|##..#/##..#"}
p7:Part "Coach" {"layers": "#####/#####|#####/#####|#####/#####"}
p10:Part "Clock" {"layers": "##/##|##/##|#./#.|##/##"}
p13:Part "Buffet" {"layers": "####/####|####/####|####/####|.##./.##."}
p15:Part "Tunnel" {"layers": "#..#/#..#/#..#|#..#/#..#/#..#|####/####/####"}
p16:Part "Fence" {"layers": "#####|#####"}
p18:Part "Van" {"layers": "####/####|####/####|.###/.###"}
p19:Part "Taxi" {"layers": "###/###|.#./.#."}
p21:Part "Crane" {"layers": "##.../##...|##.../##...|##.../##...|#####/#####"}
p22:Part "Hut" {"layers": "###/###/###|###/###/###|.../###/..."}
p23:Part "Barrier" {"layers": "##../##..|####/####"}
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 5, "tumble": true, "full": true}
```

Drag the plate round. Choose **1–25** to see what touches it. Only 120 squares are occupied down there. What's covering the other six? Switch back to **3D** and look under the overhangs.

Press **Try upright only**. The same suggestion still works, but the layout changes. We'll start with that simpler version and add the extra rotations in [Turn It Around Again](/blog/pytorch-for-dotnet-developers-rotation).

> **What is PyTorch?** PyTorch is an open source library for building and training machine learning models. You define a function with adjustable parameters and a way to measure its errors. PyTorch calculates how each parameter affects the error. An optimiser uses that information to update the parameters.

Learning from the examples is **training**. Using the trained function to make a prediction is **inference**. A guess can be deterministic. You can get exactly the same suggestion every time you call the function and still have to check whether it works.

We'll start with one adjustable number, train a neural network to choose between twelve strategies and run it in ASP.NET Core. At the end we'll measure two things separately. How often does the first guess work? How much time does it save once you include the cost of making it?

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- **1. Learning to Guess**
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [5.5. Turn It Around Again. Why Can More Rotation Options Make a 3D Packer Worse?](/blog/pytorch-for-dotnet-developers-rotation)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## Where does a prediction belong in a C# application?

Suppose the application already knows how to try twelve different layouts. The simplest implementation runs them in a fixed order until one works.

A model can change the order without changing any of the checks.

```csharp
foreach (var strategy in SuggestOrder(parts, plate))
{
    var layout = TryPlace(parts, plate, strategy);
    if (layout.IsComplete) return layout;
}
```

Start with the biggest part? The signal gantry has a long beam but only two narrow feet. The wagon takes up more space on the plate but might fit under the beam. Even defining *biggest* involves a choice.

When the rules are easy to express, write them. A specialised model is worth investigating when the choice depends on many interacting inputs, you can get enough examples cheaply, and a good suggestion saves work. Here the existing placement code can generate and mark its own training examples.

There's a useful pattern here for other AI applications. You can let a model propose the next step and keep the decision about whether to accept it in code you can test. A poor suggestion costs an extra attempt. It can't authorise two parts to occupy the same space.

## What does the model predict?

The model returns twelve numbers. Each is a score for one way of filling the plate.

Choose a rule for deciding which part comes next and an angle to try first. For each part the code scans the plate from the front row to the back, moving left to right. At each position it tries up to four quarter turns. The first legal placement stays put. If there's no room for a part, that attempt ends.

| Order the parts by | What comes first? |
|---|---|
| Volume | Most occupied cells |
| Outline | Biggest rectangle enclosing the part when viewed from above |
| Base | Most cells touching the plate |
| Length | Longest horizontal side |

Each rule has three starting angles, 0°, 90° and 180°. A strategy starting at 180° tries 180°, 270°, 0° and 90° in that order. Four rules times three starting angles give twelve strategies. That's a deliberately small search space so we can test every suggestion.

For Leith, the model gave **Outline · 180°** the highest score. [Boba](/blog/dimensional-entities) uses that recorded prediction and recalculates the positions when you change the strategy.

The example uses a synthetic catalogue of 24 parts. Each reserved cell measures 5 mm on each side, including any clearance allowed for in the design. The plate is 13 by 10 cells, or 65 × 50 mm. Parts can rotate on the plate but must stay upright.

In these simplified shapes the outline stays constant for 25 consecutive print layers at 0.2 mm each. Four bands take us up to 20 mm. This lets us study placement without needing a slicer. The example doesn't generate toolpaths or check whether a real part needs supports.

## What does learning a rule look like?

Take one part, the footbridge. Here are the results of actually running two strategies on the 3,600 training jobs.

| Parts in the job | Volume · 0° worked | Outline · 90° worked |
|---|---:|---:|
| Includes a footbridge | 1,110 of 2,328 | **1,296 of 2,328** |
| No footbridge | **642 of 1,272** | 621 of 1,272 |

You could turn that observation into a rule in C#.

```csharp
return parts.Contains(Part.Footbridge)
    ? Strategy.Outline90
    : Strategy.Volume0;
```

That's a testable guess. What if the job includes a footbridge **and** a gantry? Does it make a difference if there's a wagon that fits under the bridge? How many combinations would you need to check before you could write the next branch?

With a neural network you still write the code that decides whether a layout is legal. You also choose what information goes in and how to measure a wrong prediction. **The network learns how to combine the evidence.** Nobody gives it that `if` statement.

The learnt relationship usually ends up distributed across many weights. You might never get a readable rule back. The footbridge could even be a clue about the other parts that tend to appear alongside it. The way to check whether a pattern is useful is to make predictions on jobs the network hasn't trained on.

We'll come back to this exact rule in [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks) and see how the network compares.

## Why would a .NET developer use PyTorch when there's ONNX?

If you already have a trained ONNX model that solves your problem, you can run it directly from C# with ONNX Runtime. Try that first with the supplied model.

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v2/printer-packer.zip), unpack it and open a terminal in the folder with `Plate.csproj`. You'll need the .NET 10 SDK.

```sh
dotnet run -c Release -- generate
dotnet run -c Release -- bench
```

The first command generates the example jobs. The second compares the supplied models with a fixed list of the most successful strategies. The `serve` command starts the ASP.NET Core version. Neither inference nor benchmarking requires Python.

Where does the trained model come from? An existing model would need to understand this catalogue and predict the behaviour of these particular twelve C# routines. PyTorch lets us train one for that purpose.

| Starting point | Approach to try |
|---|---|
| A handful of quick checks | Run them all in C# and time it |
| A table of measurements and known outcomes | Try an ML.NET classifier as a baseline |
| A trained ONNX model | Run it with Microsoft.ML.OnnxRuntime |
| Custom part representations or fine-tuning | PyTorch, or TorchSharp to keep the training code in C# |

The engineering question is whether training and maintaining a small model costs less than designing and maintaining a set of special cases. Start with a simple baseline. If sorting by past success already gets you the result cheaply enough, a more accurate model still has to justify its cost.

We'll use the Python API for training and export the result to ONNX. You can do the whole exercise on a CPU.

## Where's the line that teaches it anything?

Start with one question about a single strategy. If the placement code always tries **Volume · 0°**, what fraction of jobs will it complete?

The first twenty standard jobs include eleven successes. You can check that with Python 3.11 before installing PyTorch. Run this in the sample folder after `generate`.

```python
import json

with open("jobs.jsonl") as source:
    jobs = [json.loads(line) for line in source]

first_twenty = jobs[:40:2]
print(sum(job["counts"][0] == 16 for job in first_twenty))
```

Each selection has two rows, one for each plate width. `[:40:2]` starts at the beginning, stops before row 40 and takes every second row. In C# that's `jobs.Take(40).Where((job, i) => i % 2 == 0)`. Python counts `True` as one when adding the comparison results.

Start with a guess of 25%. That predicts five successes. The observed result is eleven. How do we get from the difference of six to a better guess?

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

A **tensor** holds numbers and has a shape. This one holds a single number. Later we'll use tensors for tables of parts and batches of jobs. `requires_grad=True` tells PyTorch to track the operations on this value so it can calculate a derivative.

`[rate]` is a list containing the tensor itself. Think `new[] { rate }` where `rate` is an object. The optimiser gets a reference to the object it will change. `.item()` extracts the value for printing. `** 2` squares it. The indentation does the job of the braces.

**Training** repeats three steps. Make a prediction, measure the error and adjust the parameters. The quantity to minimise is called the **loss**. Squaring the error gives six too many and six too few the same cost of 36.

### How does a gradient improve the guess?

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

## What did the function learn?

For this example you already know the answer. It's `11f / 20`. That makes it easy to check whether the optimiser found the right value. This first model can only learn a single rate. To learn a rule that depends on the parts in a job, the model needs inputs and weights that connect those inputs to its prediction.

But did it learn a good prediction for future jobs? Across all 3,600 training jobs the routine worked 1,752 times, about 48.7%. On the next 900 it worked 432 times, exactly 48%. The optimiser got very close to the best answer for those first twenty examples. Those examples were a poor estimate of the long-run rate.

There's a second limitation. This function gives every job the same answer. To choose a strategy for a particular set of parts, the next function needs to take those parts into account.

Next up is [Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification).
