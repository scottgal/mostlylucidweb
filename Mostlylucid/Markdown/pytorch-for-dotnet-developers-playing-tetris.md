# PyTorch for .NET Developers (Part 4.5) - Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Try a repair that moves just one part on the plate.*

<hidden/>

<datetime class="hidden">2027-01-04T19:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

**Can you fit the clock on this 3D printer by moving just one part?**

The neural network's first suggestion fitted fifteen of the sixteen parts for Riverside station. Its next option is to clear the plate and try another layout.

You can do something the model can't. Keep fourteen parts exactly where they are, move the fifteenth and find room for the clock. Pick **Clock** to start.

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

The arrows move the selected part across the plate. **Rotate** turns it through 90° and **Place** commits it. On a keyboard use the arrows, **R** and **Space**. Select a part with a tick to pick it up. **Set aside** takes it off the plate.

You can drag the 3D view round. The numbered buttons show horizontal slices. Red means two parts want the same cell. The message underneath tells you the first group of layers where that happens. You might have to change layers to see why a move's illegal.

**Replay ★** restores the network's first suggestion. Leave the strategy menu alone for now if you want to solve it yourself.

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
- **4.5. Printer Packer. Can You Improve a Neural Network’s 3D Print Layout?**
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [5.5. Turn It Around Again. Why Can More Rotation Options Make a 3D Packer Worse?](/blog/pytorch-for-dotnet-developers-rotation)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## What did the network actually decide?

Try **Volume · 0°** from the menu. It gets all sixteen in too. That's the network's second choice.

The difference is the information available at the point of decision.

You could inspect the gap and decide what to move. The model picked a C# routine before anything went on the plate. It never saw where the fence ended up. That's **open-loop planning**. A model that looks at the resulting layout before choosing its next action would be using feedback, a **closed-loop policy**.

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip). To reproduce the suggestions, run this in the sample directory after [setting up Python and generating the training data](/blog/pytorch-for-dotnet-developers).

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

The C# fallback starts again. A local repair changes less of the layout. How much work would it take to find one automatically?

Pick up each of the fifteen parts in turn. Try it in all 130 squares at four angles. For every legal move try all 520 positions and angles for the clock. That's up to `15 × 520 × 520` pairs of placements before considering a second move.

You can cut that down. Start by finding the positions where the clock only clashes with a single part. That tells you which parts are worth moving.

A successful repair gives you a useful training example. Keep the stuck layout, the part that wouldn't fit, what moved and whether that solved it. A model trained to choose the next move would need to see the current plate. The list of catalogue IDs is identical before and after the repair.

At Riverside the second routine got the clock in anyway. Keep the single-part repair in mind for the last article. There's another station where every one of the twelve routines fails.

What if the parts stay the same but the printer changes? A clip on the edge of the plate is enough to invalidate a layout.

Next up is [Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning).
