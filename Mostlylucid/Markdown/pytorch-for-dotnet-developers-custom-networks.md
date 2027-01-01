# PyTorch for .NET Developers (Part 4) - Teaching a Neural Network to Manage 3D Printer Layouts

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Follow the signal and the gantry through a hundred layers of the same print.*

<hidden/>

<datetime class="hidden">2027-01-04T15:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

I've managed to put a railway wagon, a passenger shelter and a signal gantry in exactly the same place on a 3D printer.

Rather pleased with that.

Here's Northbridge. The plate's thirteen squares across and ten deep. Count eight squares from the left and seven from the front, starting at one. Switch between the four sets of layers and keep an eye on that square.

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

I've got sixteen parts to arrange and I'd like the printer to do them in one run. Today I'm going to teach a neural network to choose how my C# lays them out. I'll show you exactly which bit each of them did.

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- **4. Teaching a Neural Network to Manage 3D Printer Layouts**
- [4.5. Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## Start with a sheet of squared paper

Choose **1–25**. I've used 102 of the 130 squares. If all I had to do was print the first layer I'd have quite a bit of space left.

Try this. Press **Clear plate**, pick **Gantry** and press **Place**. Pick **Clock** and move it two squares right. You're looking at the clock standing between the feet of the gantry. There's plenty of room on the first layer.

Now pick **76–100**. The top of the clock is sticking through the beam. The red cells show the collision. **Place** checks every layer, whichever one you're looking at.

I could get round that by drawing a rectangle round each part as seen from above. That would keep the clock out. It would also keep the wagon out. I've got 141 squares of enclosing rectangles and only 130 squares of plate.

So what information do I actually need?

### A hundred layers. Four checks.

A square on my sheet of paper used to have a yes or no answer. Now it has a little history. Here's the gantry in `parts.json`, split out for legibility.

```text
  1–25     26–50     51–75     76–100
#.....#   #.....#   #.....#   #######
#.....#   #.....#   #.....#   #######
```

Each reserved cube in the example is 5 mm high. I've chosen a print layer height of 0.2 mm. That gives me 25 consecutive layers with identical geometry. Checking the other 24 would tell me precisely nothing.

In fact the gantry on its own only changes shape once. If I were comparing two sliced meshes I'd take the union of the heights where **either** outline changed. Between consecutive changes I can check once, provided the outlines really are identical throughout. Checking every twenty-fifth layer of an arbitrary print could miss a thin flange entirely.

My C# gives each square an integer. I use one bit per band of identical layers. Four bits happen to be enough here. For a detailed mesh with hundreds of changes I'd use a bitset or a list of occupied intervals. Read these from the right, starting at the bottom.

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

Check every cell before committing any of them. Once they've all passed I can do `occupied[y, x] |= mask` for each. That's the interesting bit of `Geometry.cs` in the [Printer Packer source](https://github.com/scottgal/mostlylucidweb/tree/main/samples/PrinterPacker).

The parts are deliberately simplified masks. I've assumed a common build plate and fixed upright orientations. A slicer still has to deal with overhangs, supports, clearance and how to get the thing off the plate afterwards.

## Where would I put the if statement?

My C# knows about every layer. My neural network sees a list of catalogue IDs, the sum of the enclosing areas and the width of the plate.

The [previous model](/blog/pytorch-for-dotnet-developers-embeddings) gave each part eight learnt numbers. I added those up and passed them to a linear layer. For a particular output, the wagon always contributed the same amount. I'd quite like the wagon's contribution to depend on whether I've got a shelter.

I could write something like this.

```csharp
if (parts.Contains(Wagon) && parts.Contains(Shelter))
    TryPuttingTheShelterInFirst();
```

How many of those am I prepared to maintain? What happens when I replace the wagon with one a little higher?

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip). In `train.py` I've changed the last part of `Ranker`.

```python
self.head = nn.Sequential(
    nn.Linear(10, 48),
    nn.ReLU(),
    nn.Linear(48, 12)
)
```

`Sequential` passes the return value of one function into the next. Each of those 48 intermediate values is a weighted sum plus a bias. `ReLU` is `Math.Max(0f, value)`.

Suppose one of them gets −0.7 from a job without the wagon. Adding the wagon contributes 0.5. The answer after ReLU is still zero. Now suppose the shelter was there too and had already brought the total to −0.1. Adding the same wagon now gives me 0.4.

The wagon hasn't changed. Its effect on the answer has. That's what a **hidden layer** with a nonlinear activation buys me. Those numbers are an illustration. I haven't found a neuron with ‘wagon under shelter’ written on it.

```boba
model "Who decides where the wagon goes?"
display {"view":"Decisions"}
ids:Input "16 catalogue IDs"
table:Input "24 × 8 weights"
sum:Operation "Sum 16 embeddings"
plate:Input "Area and width"
join:Operation "10 inputs"
hidden:Operation "48 values and ReLU"
scores:Output "12 strategy scores"
geometry:Input "Actual part shapes"
scan:Operation "C# tries a layout"
check:Output "16 parts or retry"
ids --> sum : lookup
table --> sum : read
sum --> join : combine
plate --> join : combine
join --> hidden : linear
hidden --> scores : linear
scores --> scan : choose
geometry --> scan : check
scan --> check : result
plot dag "Decisions" {"direction":"inputs"}
```

Follow the actual shapes through that diagram. They never go into the network. Their effect gets back to it through the training labels, the results of running all twelve routines in C#.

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

I've got my overnight print. If I stopped writing here you might reasonably think I'd improved the model.

### I can show you 58 reasons to keep the old one

On the same 900 validation jobs the linear model got **467** complete layouts on the first attempt. The new one got **459**.

```python
from train import labels

def first_hits(model):
    first = rank(model, validation)[:, 0]
    return labels[validation, first].bool()

old = first_hits(fit("linear"))
new = first_hits(model)
print((new & ~old).sum(), (old & ~new).sum())
```

`[:, 0]` means the first column of every row. `labels[validation, first]` pairs each job with its own first choice, just as I'd write `labels[job, choice]` in a loop. The `&` and `~` operate on every Boolean in those tensors.

Fifty wins I didn't have before. Fifty-eight I've lost. Northbridge is one of the fifty. I picked it because you could see what had happened on the plate. I trained both models from scratch with the same seed, batches and training budget.

I'm keeping the hidden layer for the next experiment because I want to try adapting it. If I were choosing a model on this validation result alone I'd keep the linear one.

I can change the order I try my twelve routines in. I haven't given the model a way to move a single part once it's down. That's an interesting restriction. Let's give **you** that ability and see how much difference it makes.

[Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?](/blog/pytorch-for-dotnet-developers-playing-tetris)

Or go straight to [Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning).
