# PyTorch for .NET Developers (Part 5.5) - Turn It Around Again. Why Can More Rotation Options Make a 3D Packer Worse?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Try all 24 orientations and inspect the first placement that changes.*

<hidden/>

<datetime class="hidden">2027-01-05T19:00</datetime>

<!--category-- PyTorch, .NET, C#, Machine Learning, 3D Printing, Boba, ONNX -->

A 3D printer has room for all sixteen parts of Northbridge station. The C# packer can prove it. It puts them all on the plate.

Give it permission to turn the parts on their sides as well and it can only fit thirteen.

**Which of the original sixteen placements has become illegal?**

Choose **Outline · 0°** in the menu. Check the count, then press **Try all 24 orientations**. Same parts, same plate, same order.

```boba
model "Northbridge · turn it around again"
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
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 2, "tumble": true}
```

Press **First two parts**. Switch between **Try upright only** and **Try all 24 orientations**. Watch the station building beside the signal gantry.

The gantry goes down first. Its beam starts 15 mm above the plate. The station is 20 mm tall. Standing up, it has to go to the right of the gantry, at X 8, Y 1.

Turn the station onto its front and it's 15 mm tall. It fits underneath at X 2, Y 1. Pick **1–25** to see what's between the feet. At **76–100** there's just the beam. Go back to **3D** and press **Finish layout**.

The van is the first part the packer can't place. It stops there, with the lamp and the clock still to go.

All sixteen original placements are still legal. **The packer stopped looking as soon as it found somewhere to put the station.**

## What does rotating a part cost?

[Printer Packer](/blog/pytorch-for-dotnet-developers-playing-tetris) already turns a part through 0°, 90°, 180° and 270° on the plate. All four leave the same face underneath.

Press **Clear plate** and pick **Station**. **Rotate** spins it around the vertical axis. Watch the last of the three dimensions. It stays at four cells. After four spins, press **Tip X** once. The station goes from four cells wide, three deep and four high to four wide, four deep and three high. **Tip Y** turns it about the other horizontal axis. You can also use **R**, **X** and **Y**.

Each cell is a 5 mm cube. Here's the quarter turn about X in C#.

```csharp
var turned = new Cell(x, height - 1 - z, y);
```

The old depth becomes the new height. The old height runs along the new depth, backwards. For a part four cells high, layer zero moves to row three and layer three moves to row zero. Simply swapping Y and Z would give us a mirror image.

There are six choices of face to put down and four ways to turn it once it's there. That's **24 orientations** on this grid. A solid cube occupies exactly the same cells in all 24. An asymmetric part can give us 24 different shapes to check.

The C# code builds those shapes once when it reads the catalogue. The collision check from [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks) still works. The extra work comes from trying up to six times as many orientations at each position.

This is a geometry experiment. On a real printer I'd give each part a list of approved orientations. Printing the gantry upside down changes where it needs support. A collision check knows nothing about that.

## One loop makes the difference

Here's the search in outline. The strategy decides which part comes next and which quarter turn to try first.

```csharp
foreach (var position in ScanPlate())
    foreach (var face in AllowedBases())
        foreach (var turn in QuarterTurns(startAngle))
            if (Fits(part, position, face, turn))
                return Place(part, position, face, turn);
```

At X 2 the packer tries every upright angle before tipping the station. It would have to get as far as X 8 to find the old answer.

Move the loop over faces **outside** the loop over positions and you get a different rule. Look everywhere for an upright placement before tipping the part. That preserves every successful upright run. Until the old routine gets stuck, the new one takes exactly the same decisions.

There's a cheaper change to the code if you've already got a working packer. Keep the old routine and call the more adventurous one only when it fails. That can mean doing the same work twice. We can measure how often we'd need it.

## Has the neural network learnt anything?

The network from [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks) picked its first strategy for each of the same 900 validation jobs on the 65 mm plate. I ran that choice twice. Once with the original four orientations, once with all 24. I kept the original sort keys, including the upright base area, so the parts arrived in the same order.

| First choice | Upright | All 24 | Gained | Lost |
|---|---:|---:|---:|---:|
| Always Outline · 90° | 450 | 701 | 292 | 41 |
| Neural network | 459 | 739 | 309 | 29 |

That's **280 more successful predictions without changing a single weight**. The fixed rule picked up 251 as well. If we'd changed the C# and retrained the model together, how much credit would we have given PyTorch?

The network made the same suggestion both times. We changed what happened when the application followed it.

In [Part 2](/blog/pytorch-for-dotnet-developers-classification) we generated twelve training answers per job by running the twelve routines. Of the 10,800 answers on these validation jobs, **4,755 changed**. There are 4,476 new successes and 279 lost ones. If we want to teach the network which routines work with the new packer, we need to run that packer over the training jobs again.

## What if we keep both?

Try all twelve upright strategies and 683 jobs fit. Retry the 217 failures with all 24 orientations and we recover 209 of them. **892 out of 900** fit.

Here's the surprise. Run the 24 orientations alone and we get exactly the same 892. All 29 jobs where the network's first choice stopped working still had a solution somewhere else in the list. For Northbridge, change **Outline · 0°** to **Volume · 180°** and watch all sixteen parts go back on the plate.

So on this sample we could retire the upright search without losing a job. We still haven't established which approach is faster, or whether those last eight jobs are physically impossible.

[Get the C# sample with the rotation experiment](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v2/printer-packer.zip). From the extracted directory run the following with .NET 10. The first command generates the original jobs. The second checks each placement independently with a set of occupied coordinates. The third compares the two searches.

```bash
dotnet run -c Release -- generate
dotnet run -c Release -- verify
dotnet run -c Release -- rotate
```

These are exploratory results on the validation set. That's deliberate. We've been using Northbridge to decide what to change.

For [Part 6](/blog/pytorch-for-dotnet-developers-deployment) we'll keep the original upright rules on both printers. We want to measure what the neural network contributes to the application. As we've just seen, it's quite easy to give it credit for a change to a C# loop.
