# PyTorch for .NET Developers (Part 4.5) - Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Try the same sixteen parts as the network. One move can rescue the print.*

<hidden/>

<datetime class="hidden">2027-01-04T19:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

My neural network has done a lovely job of arranging the parts for Riverside station on a 3D printer. It's found room for the water tower, the footbridge, a taxi and another twelve parts.

I've still got the station clock in my hand.

**Can you get all sixteen on the plate without starting again?** You only need to move one of the fifteen parts I've already put down.

```boba
model "Riverside · find room for the clock"
display {"view":"Build plate"}
p0:Part "Station" {"layers": "####/####/####|####/####/####|####/####/####|..../####/...."}
p2:Part "Footbridge" {"layers": "#...#/#...#|#...#/#...#|#####/#####|#####/#####"}
p3:Part "Kiosk" {"layers": "###/###/###|###/###/###|###/###/###"}
p4:Part "Water tower" {"layers": "..##./..##./.....|..##./..##./.....|.###./.###./.###.|#####/#####/#####"}
p8:Part "Wagon" {"layers": "####/####|####/####"}
p9:Part "Bench" {"layers": "#..#/#..#|####/####|..../####"}
p10:Part "Clock" {"layers": "##/##|##/##|#./#.|##/##"}
p11:Part "Lamp" {"layers": "#../#..|#../#..|#../#..|###/###"}
p12:Part "Shelter" {"layers": "###/..#/..#|###/..#/..#|###/###/###"}
p15:Part "Tunnel" {"layers": "#..#/#..#/#..#|#..#/#..#/#..#|####/####/####"}
p16:Part "Fence" {"layers": "#####|#####"}
p18:Part "Van" {"layers": "####/####|####/####|.###/.###"}
p19:Part "Taxi" {"layers": "###/###|.#./.#."}
p21:Part "Crane" {"layers": "##.../##...|##.../##...|##.../##...|#####/#####"}
p22:Part "Hut" {"layers": "###/###/###|###/###/###|.../###/..."}
p23:Part "Barrier" {"layers": "##../##..|####/####"}
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 3}
```

Pick **Clock**. The arrows move it across the plate, **Rotate** turns it through 90° and **Place** commits it. On a keyboard use the arrows, **R** and **Space**. If you've picked up the wrong part you can put it back with **Place** or leave it off the plate with **Set aside**.

You can drag the 3D view round. The numbered buttons show horizontal slices. Red means two parts want the same cell. The message underneath tells you the first group of layers where that happens. You might have to change layers to see why a move's illegal.

**Replay ★** puts the network's suggestion back. I'll trust you to leave the menu of alternative layouts alone for a minute.

<details>
<summary>Give me a hint</summary>

Look at **1–25**. The clock needs a two by two square. There's something five squares long near the back which would be just as useful a little further to the left.

</details>

<details>
<summary>Show me the two moves</summary>

Press **Replay ★**. Pick **Fence**. Move it left three times and towards the back once. Press **Place**. Its new position is X 3, Y 10.

Pick **Clock**. Move right seven and back eight to X 8, Y 9. Press **Place**.

Sixteen to fifteen. The people of Riverside can now find out exactly how late their train is.

</details>

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- [3. Teaching PyTorch About 3D Printer Parts With Embeddings](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- **4.5. Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?**
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## Did I just beat the neural network?

You beat its first suggestion. Now try **Volume · 0°** from the menu. It gets all sixteen in too. That's the network's second choice.

Here's the rather important difference between what you just did and what I taught it to do.

You looked at a particular half-finished job and decided what to move. My model decided which bit of C# should have a go before anything went on the plate. It never saw that the fence was in the way. By the time the clock turned up, PyTorch had finished work and gone home.

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip). Here's how I checked the score. Run this in the sample directory after [setting up Python and generating the training data](/blog/pytorch-for-dotnet-developers).

```python
from train import fit, validation, rank, jobs

row = validation[6:7]
order = rank(fit("network"), row)[0]
counts = jobs[row.item()]["counts"]
for plan in order[:3].tolist():
    print(plan, counts[plan])
```

| Strategy | Parts placed |
|---|---:|
| Outline · 0° | 15 |
| Volume · 0° | 16 |
| Outline · 180° | 15 |

There are eight successful routines for Riverside. The star marks the first suggestion from the trained network. The browser has that choice recorded in the article. It calculates every position again when you choose a routine and checks every edit you make.

## The rather expensive way to move a fence

My C# would throw away the entire layout and start again. You've just demonstrated a cheaper *kind* of repair. Whether it's cheaper to find it is another matter.

Suppose I pick up each of the fifteen parts in turn. Try it in all 130 squares at four angles. For every legal move try all 520 positions and angles for the clock. I'm already entertaining up to `15 × 520 × 520` pairs of placements. That's before I've considered moving two parts.

I can cut that down. The clock's four starting orientations have the same square base. A position which takes it over the edge is no use. And if I know which parts obstruct each possible clock position I can start with the positions where there's only one obstruction.

There's a nice future training example hiding in your move. Keep the stuck layout, the part that wouldn't fit, what you moved and the successful repair. To learn from that I'd need a model which actually sees the current plate. A list of sixteen catalogue IDs is identical before and after you move the fence.

At Riverside my second routine got the clock in anyway. Keep that trick of moving a single part in mind for the last article. I've got another station where I'll need it.

First I've got to fit a clip to the printer. There goes the strip down the right of the plate.

Next up is [Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning).
