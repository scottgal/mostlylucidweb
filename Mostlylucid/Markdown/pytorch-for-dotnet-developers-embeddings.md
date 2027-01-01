# PyTorch for .NET Developers (Part 3) - Teaching PyTorch About 3D Printer Parts With Embeddings

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. You can inspect what the model learnt about all 24 railway parts.*

<hidden/>

<datetime class="hidden">2027-01-03T14:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, 3D Printing, Boba, ONNX -->

Which takes up more room on a 3D printer, a railway station or a bench?

According to my catalogue the station is zero and the bench is nine. I could give PyTorch those two numbers. I'd then have to explain why the station disappeared when it multiplied by zero.

I want to give the network the identities of the sixteen parts I'm printing without suggesting that a coach is seven times as much something as a signal.

Here's what it did with the 24 parts in my catalogue. Select the **Footbridge** and look at its nearest neighbour. Then change **Latent space** to **Weights**.

```boba
model "The railway catalogue"
display {"view":"Latent space","focus":"p2"}
p0:Part "Station" {"a1":-0.765071,"a2":-0.770664,"a3":0.934161,"a4":-1.170241,"a5":2.585033,"a6":0.902241,"a7":1.607218,"a8":-0.614491,"b1":-1.754722,"b2":-1.085927,"b3":0.894464,"b4":-1.042528,"b5":2.494932,"b6":0.188707,"b7":0.970901,"b8":-0.82076}
p1:Part "Signal" {"a1":-0.911182,"a2":0.470263,"a3":-2.470282,"a4":-1.276243,"a5":-0.216586,"a6":-0.774666,"a7":-1.202028,"a8":0.801212,"b1":-0.740374,"b2":0.495162,"b3":-1.625425,"b4":-0.887041,"b5":-0.69203,"b6":-0.459705,"b7":-0.828455,"b8":0.913319}
p2:Part "Footbridge" {"a1":-0.470866,"a2":-0.804519,"a3":-1.355034,"a4":-1.497159,"a5":0.924819,"a6":-0.000752,"a7":0.284537,"a8":-0.650949,"b1":-0.143128,"b2":-0.359788,"b3":-1.883579,"b4":-1.464286,"b5":0.687209,"b6":0.154462,"b7":-0.203274,"b8":-0.468973}
p3:Part "Kiosk" {"a1":0.922762,"a2":-2.030549,"a3":-1.324955,"a4":-0.136529,"a5":-0.830363,"a6":-1.54753,"a7":1.079839,"a8":-0.459484,"b1":0.200733,"b2":-1.31447,"b3":-0.757822,"b4":-0.355053,"b5":-0.289048,"b6":-1.261146,"b7":1.095915,"b8":-0.518629}
p4:Part "Water tower" {"a1":1.11006,"a2":0.228655,"a3":0.330842,"a4":0.637854,"a5":0.205638,"a6":1.626379,"a7":-0.391309,"a8":-1.389872,"b1":0.268112,"b2":0.482167,"b3":1.958416,"b4":0.715951,"b5":0.079512,"b6":1.253698,"b7":0.543467,"b8":-1.606881}
p5:Part "Platform" {"a1":2.527712,"a2":-0.995387,"a3":0.384581,"a4":0.496378,"a5":-1.788999,"a6":0.661363,"a7":-0.348035,"a8":-0.442662,"b1":2.649961,"b2":-1.99126,"b3":-0.241936,"b4":0.699631,"b5":-1.429184,"b6":0.735181,"b7":-0.584937,"b8":-1.132987}
p6:Part "Locomotive" {"a1":-0.169758,"a2":0.177485,"a3":-0.675145,"a4":-0.924597,"a5":-0.604774,"a6":-1.176218,"a7":2.584755,"a8":-0.99061,"b1":-0.424806,"b2":-0.590369,"b3":-0.46511,"b4":-0.647788,"b5":-0.615118,"b6":-1.590585,"b7":2.306713,"b8":-1.348337}
p7:Part "Coach" {"a1":0.013375,"a2":-0.493326,"a3":-0.172507,"a4":-0.680803,"a5":1.212432,"a6":0.05605,"a7":-0.167164,"a8":0.270895,"b1":-0.170226,"b2":-0.932269,"b3":0.429163,"b4":-0.378917,"b5":1.07357,"b6":0.199872,"b7":0.567581,"b8":-0.408225}
p8:Part "Wagon" {"a1":-1.530817,"a2":-0.455867,"a3":-1.255109,"a4":0.310395,"a5":0.812713,"a6":1.512886,"a7":-0.515468,"a8":0.273417,"b1":-1.232984,"b2":-0.131345,"b3":-0.483754,"b4":0.623587,"b5":0.354269,"b6":0.895268,"b7":-0.533863,"b8":0.362617}
p9:Part "Bench" {"a1":0.255093,"a2":0.084568,"a3":2.023087,"a4":-0.969284,"a5":0.83883,"a6":0.404711,"a7":-0.969054,"a8":-2.011323,"b1":0.019406,"b2":-0.01845,"b3":1.885263,"b4":-0.675931,"b5":0.452683,"b6":-0.116258,"b7":-1.226384,"b8":-1.592125}
p10:Part "Clock" {"a1":0.132346,"a2":0.808908,"a3":-1.094844,"a4":0.923396,"a5":-0.545339,"a6":1.208166,"a7":-1.817557,"a8":-0.07745,"b1":0.377083,"b2":1.197734,"b3":-0.443345,"b4":0.944668,"b5":-0.878398,"b6":1.271809,"b7":-1.380438,"b8":0.134278}
p11:Part "Lamp" {"a1":0.316938,"a2":0.309087,"a3":-1.027205,"a4":0.252254,"a5":0.661614,"a6":0.846874,"a7":-1.315815,"a8":0.567195,"b1":0.276433,"b2":1.533531,"b3":-0.580404,"b4":0.450403,"b5":-0.129253,"b6":-0.133023,"b7":-2.410649,"b8":1.807841}
p12:Part "Shelter" {"a1":0.282529,"a2":-0.347935,"a3":-1.035425,"a4":-0.48807,"a5":-0.572259,"a6":-3.262315,"a7":2.058494,"a8":-0.412784,"b1":0.002526,"b2":-0.360812,"b3":-1.071347,"b4":-0.353325,"b5":-0.487265,"b6":-2.912221,"b7":1.775811,"b8":-0.659975}
p13:Part "Buffet" {"a1":-1.251614,"a2":1.247441,"a3":-0.175718,"a4":1.532518,"a5":0.192023,"a6":0.191798,"a7":-0.969576,"a8":1.707497,"b1":-1.585464,"b2":-0.01728,"b3":-0.206952,"b4":1.309987,"b5":0.87007,"b6":0.894654,"b7":0.170479,"b8":0.393789}
p14:Part "Tree" {"a1":-0.027946,"a2":-0.398445,"a3":1.620988,"a4":0.236117,"a5":1.795054,"a6":1.03625,"a7":-0.046982,"a8":-1.080379,"b1":0.524276,"b2":-0.25844,"b3":-0.009146,"b4":0.076165,"b5":1.78592,"b6":1.368924,"b7":-0.749975,"b8":-1.487341}
p15:Part "Tunnel" {"a1":0.836668,"a2":-0.196749,"a3":1.026575,"a4":-1.558475,"a5":-0.278897,"a6":2.002848,"a7":-1.671245,"a8":1.95746,"b1":-0.22663,"b2":-1.105534,"b3":1.105007,"b4":-1.476496,"b5":0.284663,"b6":1.651348,"b7":-1.342239,"b8":0.998689}
p16:Part "Fence" {"a1":-0.29187,"a2":1.517302,"a3":-1.582871,"a4":0.305195,"a5":-1.985707,"a6":0.133092,"a7":-0.951423,"a8":0.108888,"b1":-0.746978,"b2":1.248376,"b3":-1.113623,"b4":0.389114,"b5":-1.677427,"b6":-0.042416,"b7":-1.475432,"b8":0.539534}
p17:Part "Steps" {"a1":0.134878,"a2":-0.324556,"a3":0.49973,"a4":0.793247,"a5":1.245538,"a6":-0.057764,"a7":0.435049,"a8":-0.605329,"b1":-0.140756,"b2":-0.161648,"b3":0.056913,"b4":0.691071,"b5":1.263245,"b6":-0.33238,"b7":0.044568,"b8":-0.579062}
p18:Part "Van" {"a1":-1.500423,"a2":-0.889778,"a3":0.190803,"a4":-0.574073,"a5":0.402105,"a6":-0.327526,"a7":0.298221,"a8":-1.642013,"b1":-0.854948,"b2":0.024148,"b3":0.220541,"b4":-0.505232,"b5":-0.072902,"b6":-0.624978,"b7":0.146582,"b8":-1.105448}
p19:Part "Taxi" {"a1":0.89415,"a2":0.99332,"a3":1.153087,"a4":0.747653,"a5":0.103595,"a6":0.430959,"a7":-0.815619,"a8":0.613276,"b1":0.954631,"b2":1.776809,"b3":0.20278,"b4":0.719297,"b5":-0.210313,"b6":0.036652,"b7":-1.874537,"b8":1.458599}
p20:Part "Gantry" {"a1":0.17068,"a2":-0.098389,"a3":-1.013044,"a4":-1.416463,"a5":0.672286,"a6":0.051867,"a7":1.429314,"a8":-0.275545,"b1":0.846658,"b2":0.801262,"b3":-1.38741,"b4":-1.466217,"b5":0.301319,"b6":0.735943,"b7":1.471588,"b8":-0.092708}
p21:Part "Crane" {"a1":-1.10878,"a2":0.476375,"a3":0.740215,"a4":-0.257026,"a5":-0.309252,"a6":0.366707,"a7":1.43641,"a8":0.865806,"b1":-0.754571,"b2":0.735032,"b3":-0.050363,"b4":-0.074742,"b5":-0.586646,"b6":-0.263997,"b7":0.427925,"b8":1.40837}
p22:Part "Hut" {"a1":-0.678426,"a2":-0.064478,"a3":-0.475654,"a4":-0.078493,"a5":0.287164,"a6":0.001627,"a7":-0.150863,"a8":-0.443808,"b1":-1.29206,"b2":-0.775959,"b3":-0.003877,"b4":0.15436,"b5":0.371855,"b6":-0.388548,"b7":0.064744,"b8":-0.921527}
p23:Part "Barrier" {"a1":0.590117,"a2":0.685985,"a3":-0.774285,"a4":1.839266,"a5":1.492032,"a6":-0.300715,"a7":0.32838,"a8":1.267102,"b1":0.402509,"b2":0.495692,"b3":-0.539006,"b4":2.009103,"b5":1.047026,"b6":-0.722475,"b7":0.090982,"b8":1.514126}
plot embedding "Latent space" {"before":"a","after":"b","columns":8}
plot matrix "Weights" {"before":"a","after":"b","columns":8,"label":"Part","left":"Initial","right":"Trained"}
```

<details>
<summary>PyTorch for .NET Developers · Printer Packer</summary>

- [1. Learning to Guess](/blog/pytorch-for-dotnet-developers)
- [2. Choosing a 3D Printer Layout With a PyTorch Classifier](/blog/pytorch-for-dotnet-developers-classification)
- **3. Teaching PyTorch About 3D Printer Parts With Embeddings**
- [4. Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Printer Packer. Can You Fit More Parts on a Build Plate Than My Neural Network?](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Neural Network for a Smaller 3D Printer Build Plate](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. Running a PyTorch Model in ASP.NET Core. Does It Save Time Planning 3D Prints?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## A lookup table with a rather unusual setter

In [Part 2](/blog/pytorch-for-dotnet-developers-classification) I added up the rectangle areas for a job and lost the distinction between 47 different sets of parts. This time I'm giving the model the shopping list as well. For every list I still want the same twelve answers. Which of my twelve ways of laying out the plate will get the whole job on?

```python
self.table = nn.Embedding(24, 8)
```

An **embedding** is a list of numbers representing something. Mine has eight numbers per part. The closest C# equivalent for reading one is a jagged array.

```csharp
float[] footbridge = weights[(int)Part.Footbridge];
```

What goes in the array? To start with, random numbers. I haven't entered the height of the bridge anywhere. I haven't told the table it has legs. I haven't even told it what a bridge is.

When I train the network I let PyTorch change the contents of the table along with the rest of the weights. That's the interesting bit.

## How do sixteen parts become one print job?

[Download Printer Packer](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-printer-packer-v1/printer-packer.zip) and open `train.py`. Here's the entire journey from catalogue IDs to the input of the final linear layer.

```python
basket = self.table(products).sum(dim=1)
features = torch.cat([basket, plate], dim=1)
```

I found the word `dim` considerably less mysterious once I wrote out the sizes.

| Expression | Shape for a batch of 128 | What one job contains |
|---|---|---|
| `products` | 128 × 16 | Sixteen IDs |
| `self.table(products)` | 128 × 16 × 8 | Sixteen rows of eight floats |
| `.sum(dim=1)` | 128 × 8 | Eight column totals |
| `torch.cat(...)` | 128 × 10 | Those totals, area and width |

Dimensions start at zero. I'm adding along the second axis, the one with sixteen things on it. For one job I could write that bit in C# like this.

```csharp
var basket = new float[8];
foreach (var id in products)
    for (var column = 0; column < basket.Length; column++)
        basket[column] += weights[id][column];
```

Scan the signal before the station or the station before the signal and I want the same recommendation. The sum gives me that property, apart from the usual floating point rounding. I've made an assumption about which information I can afford to lose.

The last line sticks two more columns on the end. `plate` contains the same scaled area and width I used last time. I can still use those perfectly good measurements.

## Who updates the footbridge?

Try this after generating the jobs and setting up Python as described in [Part 1](/blog/pytorch-for-dotnet-developers).

```python
from train import Ranker, ids, context, labels, validation
import torch

model = Ranker("linear")
row = validation[11:12]  # Northbridge, keep the batch dimension
scores = model(ids[row], context[row])
loss = torch.nn.functional.binary_cross_entropy_with_logits(scores, labels[row])
loss.backward()
print(model.table.weight.grad.abs().sum(dim=1))
```

`11:12` starts at eleven and stops before twelve. A slice gives me a batch containing one job. `[11]` would remove the batch dimension.

The printout has 24 entries. Each is the sum of the absolute gradients for one part. Northbridge has a footbridge and no water tower. The loss has a route back to the footbridge row. There's no route to the water tower row from this job.

In an ordinary batch the same bridge turns up on several plates. The contributions add up. Over many updates a row becomes useful to the extent that changing it helps predict which packing routines will work.

## Does it know a footbridge looks like a gantry?

The trained footbridge's nearest neighbour by cosine similarity is the gantry. Two tall structures with a beam across the top. I'm delighted with that. What an excellent example of a neural network discovering something about the world.

Now look at the initial weights.

**It was the gantry then too.**

The cosine was about 0.788 before training and 0.599 afterwards. I've just told you a rather convincing story about an accident of initialisation.

The **latent space** is the space of those learnt coordinates. It's useful for looking for relationships. What the network gets rewarded for is predicting the outcomes of twelve particular bits of C#. Geometric proximity doesn't give me a guarantee that two parts are interchangeable.

Try the signal. In eight dimensions its nearest neighbour after training is the fence. In the three-dimensional projection it's the crane. Only **12 of the 24** parts keep their closest neighbour when I project them down to three dimensions. Rotating the picture won't get the other five dimensions back.

Nor can I reliably tell you that column three means height. If I swapped two columns throughout the table and swapped the corresponding weights in the next layer, I'd get the same scores.

## Would I use this for a brand new part?

Suppose I add a signal box to the catalogue tomorrow. My C# can use its shape immediately. `nn.Embedding(24, 8)` doesn't even have a row for a twenty-fifth part.

I could add a row and train it, keep a fallback for unfamiliar parts, or supply explicit measurements alongside the learnt values. If the catalogue changed every day I'd be very interested in that last option. The current experiment tests new **combinations** of known parts.

## What did those 192 numbers buy me?

```python
from train import fit, metrics, validation
print(metrics(fit("linear"), validation))  # [467, 621, 3753]
```

467 complete plates on the first attempt, up from 450. That's still below the 483 I could get by cheating with the areas. I've removed a restriction on what the model *can* learn. I haven't proved it learnt everything available to it.

And Northbridge?

```boba
model "Northbridge · product embeddings"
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
plot printer "Build plate" {"width": 13, "depth": 10, "plan": 4}
```

**Outline · 90°**. The van, clock and lamp are still sitting beside the printer.

Here's the snag. Take one output score. Each of the bridge's eight numbers gets multiplied by a weight and added to the total. The bridge contributes exactly the same amount to that score whether I've got a low wagon to go under it or a tall building that wants the same space.

I'd quite like to let the model change its opinion of the bridge depending on what else I'm printing.

Next up is [Teaching a Neural Network to Manage 3D Printer Layouts](/blog/pytorch-for-dotnet-developers-custom-networks).
