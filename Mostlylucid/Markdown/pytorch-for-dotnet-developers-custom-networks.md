# PyTorch for .NET Developers (Part 4) - Teaching a Neural Network to Manage 3D Printer Layouts

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Compare the neural network with the footbridge rule from Part 1.*

<hidden/>

<datetime class="hidden">2027-01-04T15:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

Is a railway footbridge an awkward part to fit on a 3D printer? It depends what you're printing with it.

A low wagon can sit under the span. A tall building can collide with it. A model that gives the bridge a fixed contribution to each score misses that interaction. We'll add a **hidden layer** so that the effect of one part can depend on the others.

First, see what the C# placement code can do with the right suggestion. In the Northbridge layout, count eight squares from the left and seven from the front, starting at one. Keep an eye on that square as you switch between the four groups of layers.

```boba
model "Northbridge · three parts in one column"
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

| Print layers | What's at X 8, Y 7? |
|---|---|
| 1–25 | Wagon |
| 26–50 | Still the wagon |
| 51–75 | Roof of the shelter |
| 76–100 | Beam of the gantry |

The wagon's under the shelter and the gantry spans both. They're in the same place in two dimensions. In three they don't touch the same reserved cell.

There are two technical problems here. How do you check a layout like that efficiently? And how do you train a network to suggest a strategy likely to find it?

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- **4. Teaching a Neural Network to Manage 3D Printer Layouts**
- [4.5. Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [5.5. Turn It Around Again. Why Can More Rotation Options Make a 3D Packer Worse?](/blog/pytorch-for-dotnet-developers-rotation)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## Start with a sheet of squared paper

Choose **1–25**. The first layer uses 102 of the 130 squares. If a placement check only looked at that layer, it would report 28 free squares.

Here's the same gantry on a strip of plate exactly as wide as the beam. Choose **Clock** and **Wagon** in turn. The packer tries to put each part between the feet.

```boba
model "What fits underneath the gantry?"
display {"view":"Clock"}
p8:Part "Wagon" {"layers": "####/####|####/####"}
p10:Part "Clock" {"layers": "##/##|##/##|#./#.|##/##"}
p20:Part "Gantry" {"layers": "#.....#/#.....#|#.....#/#.....#|#.....#/#.....#|#######/#######"}
plot printer "Clock" {"width": 7, "depth": 2, "plan": 3, "queue": "p20 p10"}
plot printer "Wagon" {"width": 7, "depth": 2, "plan": 3, "queue": "p20 p8"}
```

In **Clock**, pick the unplaced clock below the plate and move it two squares right. Look at **1–25** and then **76–100**. Its top sticks through the beam. **Place** checks every layer, whichever one you're looking at.

Switch to **Wagon**. The wagon is twice as long as the clock, but only half as tall. It fits.

Drawing a rectangle around each part as seen from above would keep the clock out. It would also keep the wagon out. Northbridge has 141 squares of enclosing rectangles and only 130 squares of plate.

The missing information is which heights each part occupies above a given square.

### A hundred layers. Four checks.

Here's the gantry in `parts.json`, split into horizontal slices. Each hash marks an occupied cell.

```text
  1–25     26–50     51–75     76–100
#.....#   #.....#   #.....#   #######
#.....#   #.....#   #.....#   #######
```

Each cube is 5 mm high. At a print layer height of 0.2 mm that's 25 consecutive layers with identical geometry. The same collision test would give the same answer on every one of them.

The gantry itself only changes shape once. For two sliced meshes, collect the heights at which **either** outline changes. Between consecutive changes you can check once, provided the outlines really are identical throughout. Checking every twenty-fifth layer of an arbitrary print could miss a thin flange entirely.

In C# we can store an integer per square and use one bit per band of identical layers. Read these from the right, starting at the bottom.

```text
Wagon           0011
Shelter roof    0100
Gantry beam     1000
Together        1111
```

```csharp
var mask = 1 << cell.Z;
if ((occupied[y, x] & mask) != 0) return false;
```

Check every cell before committing any of them. Once they've all passed, use `occupied[y, x] |= mask` for each one. See [Geometry.cs](https://github.com/scottgal/mostlylucidweb/blob/main/samples/PrinterPacker/Geometry.cs) for the complete loop.

These are simplified masks. Parts stay upright on a common build plate. A slicer still has to deal with overhangs, supports, clearance and how to remove a part afterwards.

## Which combinations are worth trying?

The C# checker sees every layer. The neural network gets a list of catalogue IDs, the sum of the enclosing areas and the plate width.

The [previous model](/blog/pytorch-for-dotnet-developers-embeddings) gave each part eight learnt numbers, added them up and passed the totals to a linear layer. For a particular output, adding a wagon always contributed the same amount.

You could encode the relationship by hand.

```csharp
if (parts.Contains(Wagon) && parts.Contains(Shelter))
    TryPuttingTheShelterInFirst();
```

How many combinations would you need to maintain? Which rules would change if the wagon were a little higher?

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v2/printer-packer.zip). Here's the change to `Ranker` in `train.py`.

```python
self.head = nn.Sequential(
    nn.Linear(10, 48),
    nn.ReLU(),
    nn.Linear(48, 12)
)
```

`Sequential` passes the return value of one function into the next. Each of those 48 intermediate values is a weighted sum plus a bias. `ReLU` is `Math.Max(0f, value)`.

Suppose a hidden unit gets −0.7 from a job without the wagon. Adding the wagon contributes 0.5. The answer after ReLU is still zero. Now suppose the shelter was there too and had already brought the total to −0.1. Adding the same wagon now gives 0.4.

The wagon hasn't changed. Its effect on the answer has. That's what a **hidden layer** with a nonlinear activation allows. These numbers illustrate the calculation. They don't establish that any particular neuron has learnt the rule about the wagon.

Think back to the wagon under the gantry. The network gets the catalogue IDs, looks up the sixteen embeddings, adds them and uses the area and width as two more inputs. Only the C# packer gets the shapes. The network finds out whether they fitted through the training labels.

## What happened to Northbridge?

```python
from train import fit, metrics, rank, validation

model = fit("network")
print(rank(model, validation[11:12]))
print(metrics(model, validation))
```

The first three strategy indices are 2, 0 and 5. Divide by three to get the sorting rule. The remainder gives the starting angle in quarter turns. Two means **Volume · 180°**.

Press **Replay ★** on the first plate, then try the other two models' suggestions.

| Input and model | First suggestion | Parts placed |
|---|---|---:|
| Area and width | Volume · 0° | 13 |
| Embeddings with a linear layer | Outline · 90° | 13 |
| Embeddings with a hidden layer | Volume · 180° | 16 |

The hidden layer solved Northbridge on the first attempt. Would you replace the previous model on that evidence?

### Count the regressions as well as the wins

Here's how the approaches compare on the same 900 validation jobs. Each gets one attempt per job.

| How the strategy was chosen | Complete plates |
|---|---:|
| Most successful routine in training | 450 |
| Area and width classifier | 450 |
| Hand-written footbridge rule from Part 1 | 461 |
| Embeddings and a linear layer | **467** |
| Embeddings and a hidden layer | 459 |

Eight fewer successes makes it sound as though eight jobs went wrong. Compare the models job by job.

```python
from train import fit, labels, rank, validation

model = fit("network")

def first_hits(model):
    first = rank(model, validation)[:, 0]
    return labels[validation, first].bool()

old = first_hits(fit("linear"))
new = first_hits(model)
print((new & ~old).sum(), (old & ~new).sum())
```

`[:, 0]` means the first column of every row. `labels[validation, first]` pairs each job with its own first choice, just like indexing `labels[job, choice]` in a loop. The `&` and `~` operate on every Boolean in those tensors.

The hidden layer solved 50 first attempts the old model missed and lost 58 the old model got right. Northbridge is one of the 50. Both models trained from scratch with the same seed and number of updates.

### Did it learn the footbridge rule?

In [Part 1](/blog/pytorch-for-dotnet-developers) we wrote a rule based on the training results. Try Outline at 90° if the job includes a footbridge. Otherwise try Volume at 0°. Let's check what the network actually does on the 900 validation jobs.

```python
import torch
from train import fit, ids, labels, parts, rank, validation

model = fit("network")
bridge = parts.index("Footbridge")
present = (ids[validation] == bridge).any(dim=1)
choice = rank(model, validation)[:, 0]
print((choice[present] == 4).sum())   # Outline at 90 degrees
print((choice[~present] == 4).sum())

rule = torch.where(present, 4, 0)
print(labels[validation, rule].sum())  # 461
```

The network preferred **Outline · 90°** on 355 of the 607 jobs with a footbridge (58%) and 117 of the 293 without one (40%). The predictions follow a similar pattern, with plenty of exceptions. We can't tell from those counts alone whether the footbridge caused the difference.

`torch.where` selects strategy 4 or 0 for each job, just like the C# conditional operator. The hand-written rule got **461** first choices right. The hidden layer got **459**. That gives you a useful test of an ML proposal. Before you maintain a network with 1,308 adjustable numbers, see how close you can get with one `if`.

The linear model wins this comparison. We'll keep the hidden layer for Part 5 so we can experiment with freezing the embedding table while adapting the rest. [Part 6](/blog/pytorch-for-dotnet-developers-deployment#what-about-the-linear-model) times both in .NET.

Neither model can change a placement once the code has made it. In the next exercise you can. See if moving a single part is enough to complete a print.

[Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?](/blog/pytorch-for-dotnet-developers-playing-tetris)

Or go straight to [Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning).
