# PyTorch for .NET Developers (Part 3) - Learning to Pack Toys From Product IDs and Past Mistakes

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. I swapped the jigsaw for its nearest neighbours and ran the C# packer another 34,080 times.*

<hidden/>

<datetime class="hidden">2027-01-03T14:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, Packing, ONNX -->

I gave [my first ranking model](/blog/pytorch-for-dotnet-developers-classification) twelve different orders and got the same answer twelve times. Fair enough. I'd added up the volume of the boxes and thrown away the shopping list.

This time I'm keeping the list.

Maya's puzzle cube measures 3 × 3 × 3. Her train set is a little longer along one axis. I know that because I've got the catalogue open.

Can a model discover anything useful about those two products if I never show it their individual dimensions?

I'm going to give it their IDs and the results of a few thousand packing attempts. The test is whether it can beat the 494 first attempts I got right with a fixed list. We'll also find out whether the cube ends up anywhere near the train set.

> An **embedding** is a list of numbers representing something. The `float[]` I get from a text embedding model for [semantic search on this blog](/blog/semantic-search-with-onnx-and-qdrant) is one. Today I'll train my own little table of them.

<details>
<summary>PyTorch for .NET Developers · All seven articles</summary>

- [1. C# Can Check a Packing Plan. Can a Model Learn to Pick One?](/blog/pytorch-for-dotnet-developers)
- [2. Five Toys, 120 Packing Orders. Can I Pick One by Volume?](/blog/pytorch-for-dotnet-developers-classification)
- **3. Learning to Pack Toys From Product IDs and Past Mistakes**
- [4. How a Hidden Layer Finds the One Packing Order That Works](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Crate Drop. Beat My Neural Network at a 3D Falling Block Game](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

[Download the packing lab (ZIP)](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-lab.zip). Activate the [Part 2 Python environment](/blog/pytorch-for-dotnet-developers-classification). These snippets run from the directory containing `train.py`.

## My enum has acquired a rather unfortunate property

The crayons happen to be number 8 in my catalogue and the puzzle cube is number 16. If I multiply the ID by a weight, I've just decided that a cube is worth two boxes of crayons. I can change what the model sees by sorting the catalogue alphabetically.

I'd like to use the ID as an array index. In C# the lookup for a shipment would be something like this.

```csharp
static float[][] Lookup(int[] ids, float[][] weights) =>
    ids.Select(id => weights[id]).ToArray();
```

PyTorch gives me [`nn.Embedding`](https://docs.pytorch.org/docs/stable/generated/torch.nn.Embedding.html). I supply the number of rows and how many floats I'd like per row. It initialises those floats and registers them as trainable parameters.

```python
from train import load, train, ranks, measure
from names import products, describe
import torch

orders = load("validation")
model = train("embedding")
print(measure(orders, ranks(model, orders)))
maya = 294  # row in the validation set
print(describe(orders.ids[maya]))
print(model.lookup.weight[products.index('Puzzle cube')])
```

**606 first attempts.** The same packer, same orders, same loss and 112 more immediate successes than the frequency list. We needed 28,716 attempts in total. For Maya we picked the cube followed by the train set. I still have one box on the floor.

## Follow the cube

Here are the relevant bits of `Ranker` with the linear head selected. The head is just the last bit of the model that produces the scores.

```python
self.lookup = nn.Embedding(24, 8)
self.head = nn.Linear(43, 120)

def forward(self, ids, context):
    items = self.lookup(ids).flatten(1)
    return self.head(torch.cat([items, context], dim=1))
```

| Operation | One shipment | Whole training batch |
|---|---|---|
| Product IDs | 1 × 5 | 6,000 × 5 |
| Look up each row | 1 × 5 × 8 | 6,000 × 5 × 8 |
| Flatten after the batch axis | 1 × 40 | 6,000 × 40 |
| Append volume, fill and upright | 1 × 43 | 6,000 × 43 |
| Score each plan | 1 × 120 | 6,000 × 120 |

`flatten(1)` keeps dimension zero, the shipment number. Everything from dimension one onwards becomes a single row. `torch.cat` joins arrays along an existing axis. For one shipment the equivalent of both operations is roughly `float[] input = [.. vectors.SelectMany(row => row), .. context];`.

In catalogue order the jigsaw, dominoes, cube, train and tower have IDs `[4, 10, 16, 17, 23]`. Columns 16 to 23 of those forty numbers come from the cube. A different shipment can have the cube in any of the five positions. All those lookups point back to row 16.

To see how the optimiser gets at it, try this after the previous snippet.

```python
cube = products.index("Puzzle cube")
jigsaw = products.index("Jigsaw")
train_set = products.index("Train set")
model.zero_grad()
ids = torch.tensor([[cube, cube, jigsaw, products.index("Dominoes"),
                     products.index("Dice tower")]])
model.lookup(ids).sum().backward()
print(model.lookup.weight.grad[[cube, jigsaw, train_set], 0])
```

I get `[2., 1., 0.]`. I've chosen a deliberately silly loss, the sum of every float I fetched. Two copies of the cube contribute twice. The train set contributes nothing to that calculation. `backward()` leaves the weights alone until an optimiser changes them.

In training, the gradients come from the 120 success bits. Nobody told the network which products ought to resemble each other.

## What did it put in the table?

[Boba](/blog/dimensional-entities) starts on the puzzle cube. Switch between **Before training** and **After training**. The nearest neighbour in eight dimensions changes from the dice tower to the train set. The cube's new neighbour measures 3 × 4 × 3. That's rather pleasing.

```boba
model "24 products, eight weights each"
p0:Product "Chalk" {"a1":-0.8201,"a2":0.3956,"a3":0.8989,"a4":-1.3884,"a5":-0.167,"a6":0.2851,"a7":-0.6411,"a8":-0.8937,"b1":-0.6631,"b2":-0.001,"b3":-0.5376,"b4":-2.1272,"b5":-0.0442,"b6":1.4489,"b7":0.7411,"b8":-1.2638}
p1:Product "Yo-yo" {"a1":0.9265,"a2":-0.5355,"a3":-1.1597,"a4":-0.4602,"a5":0.7085,"a6":1.0128,"a7":0.2304,"a8":1.0902,"b1":-1.2742,"b2":-0.4786,"b3":-0.7363,"b4":-1.5157,"b5":-0.3565,"b6":2.2318,"b7":0.9054,"b8":-0.2289}
p2:Product "Pencils" {"a1":-1.5827,"a2":-0.3246,"a3":1.9264,"a4":-0.33,"a5":0.1984,"a6":0.7821,"a7":1.0391,"a8":-0.7245,"b1":-1.9177,"b2":-0.3839,"b3":0.2899,"b4":-1.1969,"b5":-0.9848,"b6":0.9294,"b7":0.8523,"b8":-0.6992}
p3:Product "Kite" {"a1":-0.2093,"a2":-0.2153,"a3":-1.8157,"a4":-0.3452,"a5":-2.0615,"a6":0.6741,"a7":-1.3233,"a8":-1.3598,"b1":-1.386,"b2":0.1045,"b3":-1.0367,"b4":-0.4383,"b5":-1.9581,"b6":0.4433,"b7":0.1661,"b8":-1.1367}
p4:Product "Jigsaw" {"a1":-0.0835,"a2":-0.0235,"a3":0.1744,"a4":2.2983,"a5":0.9571,"a6":-0.6619,"a7":-0.8285,"a8":-0.6057,"b1":-1.1335,"b2":0.4345,"b3":-0.2071,"b4":1.5822,"b5":-0.6209,"b6":0.5702,"b7":0.4043,"b8":-1.6191}
p5:Product "Sketchbook" {"a1":-1.4013,"a2":1.2973,"a3":1.6409,"a4":-1.0567,"a5":-0.2616,"a6":-0.2501,"a7":0.5011,"a8":0.26,"b1":-0.7046,"b2":0.8342,"b3":1.8902,"b4":-0.4236,"b5":0.969,"b6":0.5033,"b7":0.3792,"b8":-1.3216}
p6:Product "Ball" {"a1":-0.1782,"a2":-0.2595,"a3":-0.0145,"a4":-0.3839,"a5":-2.9662,"a6":-1.0606,"a7":-0.309,"a8":0.9343,"b1":-0.0776,"b2":0.3982,"b3":-0.8879,"b4":-1.2609,"b5":-2.2455,"b6":0.009,"b7":0.4098,"b8":-0.1295}
p7:Product "Cards" {"a1":1.6243,"a2":0.0016,"a3":-0.4375,"a4":-2.1085,"a5":1.145,"a6":-0.3822,"a7":-0.3553,"a8":0.7542,"b1":-0.0943,"b2":0.1048,"b3":-0.5877,"b4":-0.7817,"b5":-0.7221,"b6":-0.0212,"b7":0.8729,"b8":-0.2977}
p8:Product "Crayons" {"a1":0.1332,"a2":0.1825,"a3":-0.5146,"a4":0.8005,"a5":-1.2432,"a6":-1.7178,"a7":-0.5824,"a8":-0.6153,"b1":-1.301,"b2":-0.2445,"b3":-0.6427,"b4":-0.1718,"b5":-0.2689,"b6":-0.8448,"b7":0.579,"b8":-1.1111}
p9:Product "Flute" {"a1":-0.8858,"a2":1.197,"a3":0.4675,"a4":-0.1439,"a5":-0.812,"a6":-0.3866,"a7":-1.037,"a8":0.592,"b1":-0.2291,"b2":-0.3951,"b3":-0.2241,"b4":-1.2421,"b5":0.907,"b6":-0.3371,"b7":0.3591,"b8":-0.44}
p10:Product "Dominoes" {"a1":-2.2578,"a2":0.4043,"a3":0.5722,"a4":0.3078,"a5":-0.1259,"a6":-0.9578,"a7":1.7518,"a8":0.9796,"b1":-1.458,"b2":-0.2096,"b3":0.3799,"b4":-0.0493,"b5":-0.6971,"b6":-1.449,"b7":0.8884,"b8":1.1133}
p11:Product "Robot" {"a1":-0.3985,"a2":-0.1732,"a3":0.7569,"a4":0.9862,"a5":-0.8253,"a6":0.1633,"a7":0.5013,"a8":1.4206,"b1":-1.1798,"b2":0.201,"b3":0.2818,"b4":1.2723,"b5":-0.5933,"b6":-0.0514,"b7":0.89,"b8":1.1221}
p12:Product "Rocket" {"a1":-0.5368,"a2":0.8289,"a3":1.0571,"a4":-1.1047,"a5":0.1274,"a6":-0.0189,"a7":-0.4073,"a8":0.5317,"b1":-0.571,"b2":0.067,"b3":1.0139,"b4":-0.4153,"b5":0.0249,"b6":0.0903,"b7":0.5521,"b8":1.3303}
p13:Product "Marbles" {"a1":0.3836,"a2":1.9126,"a3":-1.2145,"a4":1.7711,"a5":0.5071,"a6":-0.1576,"a7":0.4603,"a8":-1.1532,"b1":-0.3781,"b2":1.3386,"b3":-1.2257,"b4":0.1648,"b5":0.7249,"b6":0.1566,"b7":0.0062,"b8":-0.7413}
p14:Product "Doll" {"a1":-1.1247,"a2":-0.3144,"a3":0.626,"a4":0.0908,"a5":-0.586,"a6":-0.4896,"a7":0.6398,"a8":0.6094,"b1":-0.8423,"b2":0.3789,"b3":-1.7785,"b4":0.1054,"b5":0.3257,"b6":0.1165,"b7":0.3674,"b8":-0.3024}
p15:Product "Drum" {"a1":-0.816,"a2":1.1565,"a3":-1.2107,"a4":0.5071,"a5":-0.4311,"a6":0.6133,"a7":0.283,"a8":1.1855,"b1":-0.595,"b2":0.7869,"b3":-1.2331,"b4":-0.7704,"b5":-0.2526,"b6":0.2692,"b7":-0.015,"b8":0.3247}
p16:Product "Puzzle cube" {"a1":0.5689,"a2":0.1333,"a3":0.56,"a4":-0.7351,"a5":-0.224,"a6":-0.7955,"a7":-2.1339,"a8":-0.7493,"b1":0.9545,"b2":0.7155,"b3":0.3827,"b4":-1.3868,"b5":0.5424,"b6":-1.8527,"b7":-3.49,"b8":0.3687}
p17:Product "Train set" {"a1":1.4535,"a2":-1.5414,"a3":-0.3315,"a4":0.5505,"a5":0.1268,"a6":-1.5152,"a7":-0.9127,"a8":1.2716,"b1":1.8971,"b2":-1.908,"b3":-0.0536,"b4":-1.0623,"b5":0.5716,"b6":-1.7676,"b7":-1.1804,"b8":1.1412}
p18:Product "Chess" {"a1":0.2615,"a2":-0.1494,"a3":1.1523,"a4":-1.1309,"a5":2.0875,"a6":-0.5307,"a7":0.8043,"a8":0.0739,"b1":0.0273,"b2":1.1063,"b3":0.4593,"b4":-1.7149,"b5":1.7467,"b6":-0.3973,"b7":0.6324,"b8":0.115}
p19:Product "Farmyard" {"a1":0.0676,"a2":-0.5489,"a3":-0.412,"a4":0.0539,"a5":0.7235,"a6":-1.0836,"a7":-0.5302,"a8":0.1326,"b1":-0.7188,"b2":0.8291,"b3":0.2679,"b4":-1.3343,"b5":0.3414,"b6":-0.7939,"b7":0.5873,"b8":0.2297}
p20:Product "Puppet" {"a1":0.6821,"a2":-1.0268,"a3":-0.079,"a4":0.1438,"a5":1.4025,"a6":-0.4167,"a7":0.1655,"a8":-0.7157,"b1":-0.1617,"b2":-0.6954,"b3":-0.5894,"b4":0.6732,"b5":0.2492,"b6":0.1615,"b7":0.8179,"b8":-0.9869}
p21:Product "Maze" {"a1":-0.6735,"a2":-0.7125,"a3":-0.691,"a4":0.2311,"a5":-0.7556,"a6":-0.1198,"a7":0.9545,"a8":0.1492,"b1":-1.0438,"b2":-0.8256,"b3":0.2622,"b4":-0.2274,"b5":0.4337,"b6":-0.1732,"b7":0.9702,"b8":0.235}
p22:Product "Easel" {"a1":-0.4703,"a2":-0.8482,"a3":0.8185,"a4":0.2061,"a5":0.7011,"a6":-0.691,"a7":0.2922,"a8":1.4613,"b1":-1.2297,"b2":-0.5706,"b3":-0.127,"b4":-0.737,"b5":-0.456,"b6":0.2956,"b7":0.4821,"b8":0.6768}
p23:Product "Dice tower" {"a1":0.3073,"a2":0.7593,"a3":1.5333,"a4":-0.7755,"a5":-2.151,"a6":-1.2796,"a7":-0.9891,"a8":-0.0044,"b1":-0.4721,"b2":0.5503,"b3":0.8224,"b4":-0.1658,"b5":-2.2475,"b6":-0.3779,"b7":0.1047,"b8":-0.3561}
plot matrix "Weights" {"before":"a","after":"b","columns":8,"dimensions":"D1 D2 D3 D4 D5 D6 D7 D8"}
plot embedding "Latent space" {"before":"a","after":"b","columns":8,"dimensions":"D1 D2 D3 D4 D5 D6 D7 D8"}
view * "Coordinates" b1 b2 b3
display {"view":"Latent space","focus":"p16"}
```

Now try the jigsaw. In the three-dimensional picture its closest neighbour after training is the kite. The line points to the puppet. Have I got a bug?

I'm comparing the directions of two eight-dimensional vectors using cosine similarity. I scale the rows to unit length. I then need to draw those points on your screen. Principal component analysis, PCA, finds axes that capture a lot of the variation. I've used a common projection for the before and after tables so the camera doesn't quietly change halfway through the experiment.

Those first three components retain about 56% of the variation in the combined normalised table. Only **8 of 24** products keep a nearest neighbour when I use the three displayed coordinates after training. Move **How many dimensions do I need?** to six. Now it's 16. At eight it's all 24.

### Would you pack the kite where the jigsaw went?

I've got a rather handy way of asking what 'close' means here. Take every ordinary validation order containing exactly one jigsaw. There are 142. Try all 120 sequences again with a kite in the jigsaw's place, then a puppet. Keep the tote and the other four positions exactly as they were. Sorting the IDs again would rather spoil the experiment.

| Box in the jigsaw's place | Size | Sequences that worked | Previously working sequences I broke |
|---|---|---:|---:|
| Jigsaw | 1 × 4 × 3 | 5,410 | 0 |
| Kite, nearest on screen | 1 × 5 × 2 | 7,077 | 604 |
| Puppet, nearest in eight dimensions | 1 × 3 × 3 | 6,377 | 43 |

Hang on. The kite fits *more often* and breaks *more* of my working layouts?

Take the order with crayons, a puzzle cube, a chess set, a dice tower and a jigsaw. Four sequences worked. Swap in the kite and **none** work. With the puppet I get 26. The kite takes up two fewer cubic units than the jigsaw and it's a unit longer.

Here's the loop for one of those orders in the C# project. Try `int[] ids = [4, 8, 16, 18, 23];` and `var tote = 1;` for the order with the chess set.

```csharp
var jigsaw = Array.IndexOf(Warehouse.Names, "Jigsaw");
for (var plan = 0; plan < 120; plan++)
{
    var order = Challenge.Sequence(ids, plan);
    var slot = Array.IndexOf(order, jigsaw);
    bool Fits() => Warehouse.TryPack(order, tote, false) is not null;

    var worked = Fits();
    foreach (var name in new[] { "Kite", "Puppet" })
    {
        order[slot] = Array.IndexOf(Warehouse.Names, name);
        var fits = Fits();
        if (worked && !fits) Console.WriteLine($"{name} broke plan {plan}");
    }
}
```

If I'm starting from scratch I might fancy my chances with the kite. If I've already got a sequence that works I'd sooner try the puppet. That's one toy and two neighbours. I'd want to repeat this for the rest of the catalogue before I trusted embedding distance to pick substitutes.

### Is column three the height?

Switch to **Weights**. Read across the puzzle cube's row. I could swap columns three and seven throughout this table, swap the corresponding input weights for all five positions in the linear layer and get the same scores. I'd be a bit wary of naming one of those columns “height”.

In a vector database I'd ask a similar question. What did the person who trained the model reward it for doing? My cube and the train set might play similar roles in successful sequences. That doesn't entitle me to put one on a customer's invoice in place of the other.

### How did it get there?

I've recorded nine snapshots while training the same table. This replay follows fourteen products, including all five from Maya's order. Select **Other weights** and follow the cube. Its sixth component goes from about −0.80 to −1.85. Try putting `Δ D6` on an axis to see the change between observations.

```boba
model "Training the product table"
display {"view":"Weights","focus":"p16","seconds":1,"labels":false}
p0:Product "Chalk" {"D1":-0.8201,"D2":0.3956,"D3":0.8989,"D4":-1.3884,"D5":-0.167,"D6":0.2851,"D7":-0.6411,"D8":-0.8937}
p1:Product "Yo-yo" {"D1":0.9265,"D2":-0.5355,"D3":-1.1597,"D4":-0.4602,"D5":0.7085,"D6":1.0128,"D7":0.2304,"D8":1.0902}
p2:Product "Pencils" {"D1":-1.5827,"D2":-0.3246,"D3":1.9264,"D4":-0.33,"D5":0.1984,"D6":0.7821,"D7":1.0391,"D8":-0.7245}
p3:Product "Kite" {"D1":-0.2093,"D2":-0.2153,"D3":-1.8157,"D4":-0.3452,"D5":-2.0615,"D6":0.6741,"D7":-1.3233,"D8":-1.3598}
p4:Product "Jigsaw" {"D1":-0.0835,"D2":-0.0235,"D3":0.1744,"D4":2.2983,"D5":0.9571,"D6":-0.6619,"D7":-0.8285,"D8":-0.6057}
p5:Product "Sketchbook" {"D1":-1.4013,"D2":1.2973,"D3":1.6409,"D4":-1.0567,"D5":-0.2616,"D6":-0.2501,"D7":0.5011,"D8":0.26}
p6:Product "Ball" {"D1":-0.1782,"D2":-0.2595,"D3":-0.0145,"D4":-0.3839,"D5":-2.9662,"D6":-1.0606,"D7":-0.309,"D8":0.9343}
p7:Product "Cards" {"D1":1.6243,"D2":0.0016,"D3":-0.4375,"D4":-2.1085,"D5":1.145,"D6":-0.3822,"D7":-0.3553,"D8":0.7542}
p8:Product "Crayons" {"D1":0.1332,"D2":0.1825,"D3":-0.5146,"D4":0.8005,"D5":-1.2432,"D6":-1.7178,"D7":-0.5824,"D8":-0.6153}
p9:Product "Flute" {"D1":-0.8858,"D2":1.197,"D3":0.4675,"D4":-0.1439,"D5":-0.812,"D6":-0.3866,"D7":-1.037,"D8":0.592}
p10:Product "Dominoes" {"D1":-2.2578,"D2":0.4043,"D3":0.5722,"D4":0.3078,"D5":-0.1259,"D6":-0.9578,"D7":1.7518,"D8":0.9796}
p16:Product "Puzzle cube" {"D1":0.5689,"D2":0.1333,"D3":0.56,"D4":-0.7351,"D5":-0.224,"D6":-0.7955,"D7":-2.1339,"D8":-0.7493}
p17:Product "Train set" {"D1":1.4535,"D2":-1.5414,"D3":-0.3315,"D4":0.5505,"D5":0.1268,"D6":-1.5152,"D7":-0.9127,"D8":1.2716}
p23:Product "Dice tower" {"D1":0.3073,"D2":0.7593,"D3":1.5333,"D4":-0.7755,"D5":-2.151,"D6":-1.2796,"D7":-0.9891,"D8":-0.0044}
view * "Weights" D1 D2 D3
view * "Other weights" D4 D5 D6
at 2026-12-31T13:30:19.605+00:00
caption "Adam update 0 of 180"
at 2026-12-31T13:30:19.612+00:00
caption "Adam update 1 of 180"
p0 {"D1":-0.7901,"D2":0.4256,"D3":0.8689,"D4":-1.3584,"D5":-0.137,"D6":0.2552,"D7":-0.6111,"D8":-0.8637}
p1 {"D1":0.8965,"D2":-0.5055,"D3":-1.1297,"D4":-0.4902,"D5":0.6785,"D6":0.9828,"D7":0.2004,"D8":1.0602}
p2 {"D1":-1.5527,"D2":-0.2946,"D3":1.8964,"D4":-0.36,"D5":0.2284,"D6":0.7521,"D7":1.0091,"D8":-0.6945}
p3 {"D1":-0.1793,"D2":-0.1853,"D3":-1.7857,"D4":-0.3752,"D5":-2.0315,"D6":0.6441,"D7":-1.2933,"D8":-1.3298}
p4 {"D1":-0.0535,"D2":0.0065,"D3":0.1444,"D4":2.2683,"D5":0.9271,"D6":-0.6919,"D7":-0.7985,"D8":-0.5757}
p5 {"D1":-1.3713,"D2":1.2673,"D3":1.6109,"D4":-1.0267,"D5":-0.2316,"D6":-0.2801,"D7":0.4711,"D8":0.29}
p6 {"D1":-0.1482,"D2":-0.2295,"D3":-0.0445,"D4":-0.4139,"D5":-2.9362,"D6":-1.0306,"D7":-0.339,"D8":0.9043}
p7 {"D1":1.5943,"D2":0.0316,"D3":-0.4075,"D4":-2.0785,"D5":1.115,"D6":-0.4122,"D7":-0.3853,"D8":0.7242}
p8 {"D1":0.1632,"D2":0.2125,"D3":-0.4846,"D4":0.7705,"D5":-1.2132,"D6":-1.6878,"D7":-0.5524,"D8":-0.5853}
p9 {"D1":-0.8558,"D2":1.167,"D3":0.4375,"D4":-0.1739,"D5":-0.782,"D6":-0.4166,"D7":-1.007,"D8":0.562}
p10 {"D1":-2.2278,"D2":0.3743,"D3":0.5422,"D4":0.2778,"D5":-0.0959,"D6":-0.9878,"D7":1.7218,"D8":0.9496}
p16 {"D1":0.5389,"D2":0.1033,"D3":0.53,"D4":-0.7051,"D5":-0.194,"D6":-0.8255,"D7":-2.1039,"D8":-0.7193}
p17 {"D1":1.4235,"D2":-1.5114,"D3":-0.3615,"D4":0.5805,"D5":0.0968,"D6":-1.4852,"D7":-0.8827,"D8":1.2416}
p23 {"D1":0.2773,"D2":0.7293,"D3":1.5033,"D4":-0.7455,"D5":-2.121,"D6":-1.2496,"D7":-0.9591,"D8":0.0256}
at 2026-12-31T13:30:19.626+00:00
caption "Adam update 5 of 180"
p0 {"D1":-0.7148,"D2":0.4063,"D3":0.7596,"D4":-1.3215,"D5":-0.0315,"D6":0.345,"D7":-0.5021,"D8":-0.8611}
p1 {"D1":0.7851,"D2":-0.4077,"D3":-1.0246,"D4":-0.6081,"D5":0.5905,"D6":0.988,"D7":0.0925,"D8":0.9451}
p2 {"D1":-1.4518,"D2":-0.2462,"D3":1.7852,"D4":-0.476,"D5":0.2664,"D6":0.7638,"D7":0.9387,"D8":-0.6963}
p3 {"D1":-0.1505,"D2":-0.1437,"D3":-1.6884,"D4":-0.4834,"D5":-1.9295,"D6":0.6128,"D7":-1.2198,"D8":-1.2675}
p4 {"D1":-0.1484,"D2":0.1179,"D3":0.2336,"D4":2.1527,"D5":0.8164,"D6":-0.7165,"D7":-0.8572,"D8":-0.5297}
p5 {"D1":-1.3026,"D2":1.2676,"D3":1.5272,"D4":-1.0603,"D5":-0.1846,"D6":-0.3157,"D7":0.4099,"D8":0.298}
p6 {"D1":-0.1843,"D2":-0.1557,"D3":-0.0535,"D4":-0.525,"D5":-2.8316,"D6":-0.9267,"D7":-0.3887,"D8":0.7963}
p7 {"D1":1.4768,"D2":0.1441,"D3":-0.2978,"D4":-1.9733,"D5":0.9991,"D6":-0.4866,"D7":-0.4606,"D8":0.6787}
p8 {"D1":0.0706,"D2":0.288,"D3":-0.4158,"D4":0.6579,"D5":-1.1627,"D6":-1.5813,"D7":-0.5729,"D8":-0.5281}
p9 {"D1":-0.8668,"D2":1.1599,"D3":0.4367,"D4":-0.2924,"D5":-0.7649,"D6":-0.4804,"D7":-1.02,"D8":0.5801}
p10 {"D1":-2.2244,"D2":0.4695,"D3":0.6151,"D4":0.2232,"D5":-0.1688,"D6":-1.0891,"D7":1.6055,"D8":1.0093}
p16 {"D1":0.5512,"D2":-0.0156,"D3":0.6023,"D4":-0.6033,"D5":-0.0772,"D6":-0.9304,"D7":-2.1509,"D8":-0.6074}
p17 {"D1":1.4388,"D2":-1.598,"D3":-0.2726,"D4":0.5123,"D5":0.1969,"D6":-1.5818,"D7":-0.9657,"D8":1.337}
p23 {"D1":0.2845,"D2":0.6564,"D3":1.4109,"D4":-0.6693,"D5":-2.0576,"D6":-1.1438,"D7":-0.8627,"D8":0.1091}
at 2026-12-31T13:30:19.644+00:00
caption "Adam update 10 of 180"
p0 {"D1":-0.5784,"D2":0.2752,"D3":0.6159,"D4":-1.2205,"D5":0.1068,"D6":0.4857,"D7":-0.3603,"D8":-0.9771}
p1 {"D1":0.7431,"D2":-0.4544,"D3":-1.0062,"D4":-0.7547,"D5":0.6296,"D6":1.1159,"D7":0.1072,"D8":0.7944}
p2 {"D1":-1.3124,"D2":-0.3465,"D3":1.6375,"D4":-0.5987,"D5":0.3817,"D6":0.8833,"D7":1.0084,"D8":-0.8096}
p3 {"D1":-0.0376,"D2":-0.2284,"D3":-1.6575,"D4":-0.4895,"D5":-1.8109,"D6":0.6968,"D7":-1.0834,"D8":-1.2916}
p4 {"D1":-0.2443,"D2":0.1324,"D3":0.2203,"D4":2.0193,"D5":0.7099,"D6":-0.5885,"D7":-0.7531,"D8":-0.6421}
p5 {"D1":-1.1715,"D2":1.1409,"D3":1.3894,"D4":-1.1902,"D5":-0.0629,"D6":-0.1952,"D7":0.5047,"D8":0.1693}
p6 {"D1":-0.0873,"D2":-0.2532,"D3":-0.1838,"D4":-0.6691,"D5":-2.6998,"D6":-0.7859,"D7":-0.2726,"D8":0.6542}
p7 {"D1":1.3273,"D2":0.2868,"D3":-0.2357,"D4":-1.8625,"D5":0.8517,"D6":-0.3892,"D7":-0.359,"D8":0.5529}
p8 {"D1":0.0381,"D2":0.1982,"D3":-0.5113,"D4":0.5095,"D5":-1.0931,"D6":-1.4395,"D7":-0.4474,"D8":-0.6406}
p9 {"D1":-0.7724,"D2":1.0451,"D3":0.3133,"D4":-0.4396,"D5":-0.7291,"D6":-0.3757,"D7":-0.8989,"D8":0.4549}
p10 {"D1":-2.1685,"D2":0.5161,"D3":0.6946,"D4":0.2027,"D5":-0.1964,"D6":-1.1588,"D7":1.4763,"D8":1.0898}
p16 {"D1":0.6816,"D2":-0.1508,"D3":0.7204,"D4":-0.511,"D5":0.0747,"D6":-1.0768,"D7":-2.2872,"D8":-0.4641}
p17 {"D1":1.5656,"D2":-1.7357,"D3":-0.1564,"D4":0.3904,"D5":0.341,"D6":-1.7219,"D7":-1.1077,"D8":1.467}
p23 {"D1":0.1578,"D2":0.7524,"D3":1.286,"D4":-0.5674,"D5":-2.1476,"D6":-0.9987,"D7":-0.7211,"D8":0.0303}
at 2026-12-31T13:30:19.680+00:00
caption "Adam update 20 of 180"
p0 {"D1":-0.4243,"D2":0.111,"D3":0.3872,"D4":-1.0444,"D5":0.3069,"D6":0.626,"D7":-0.1926,"D8":-1.0727}
p1 {"D1":0.6339,"D2":-0.6078,"D3":-0.9863,"D4":-0.9527,"D5":0.5781,"D6":1.348,"D7":0.2738,"D8":0.5263}
p2 {"D1":-1.2501,"D2":-0.3588,"D3":1.387,"D4":-0.5982,"D5":0.4408,"D6":0.8363,"D7":0.988,"D8":-0.7819}
p3 {"D1":-0.0977,"D2":-0.0633,"D3":-1.4761,"D4":-0.2267,"D5":-1.5916,"D6":0.5122,"D7":-0.9148,"D8":-1.065}
p4 {"D1":-0.4647,"D2":-0.0004,"D3":0.0649,"D4":1.7814,"D5":0.492,"D6":-0.2973,"D7":-0.4631,"D8":-0.923}
p5 {"D1":-0.9685,"D2":0.9384,"D3":1.2403,"D4":-1.1887,"D5":0.2105,"D6":-0.0396,"D7":0.5117,"D8":0.0104}
p6 {"D1":0.0234,"D2":-0.4607,"D3":-0.4034,"D4":-0.9191,"D5":-2.4689,"D6":-0.5295,"D7":-0.0409,"D8":0.4051}
p7 {"D1":1.0286,"D2":0.5337,"D3":-0.1528,"D4":-1.5762,"D5":0.5828,"D6":-0.1282,"D7":-0.0611,"D8":0.3689}
p8 {"D1":-0.1431,"D2":-0.0168,"D3":-0.696,"D4":0.2334,"D5":-1.0835,"D6":-1.1612,"D7":-0.1593,"D8":-0.8986}
p9 {"D1":-0.5542,"D2":0.8124,"D3":0.0593,"D4":-0.7374,"D5":-0.6976,"D6":-0.2092,"D7":-0.6784,"D8":0.2198}
p10 {"D1":-1.8842,"D2":0.4063,"D3":0.934,"D4":0.3937,"D5":0.0274,"D6":-1.4293,"D7":1.1671,"D8":1.3657}
p16 {"D1":0.9736,"D2":-0.1994,"D3":0.9129,"D4":-0.3815,"D5":0.3772,"D6":-1.3698,"D7":-2.5939,"D8":-0.1883}
p17 {"D1":1.8428,"D2":-1.9002,"D3":0.0039,"D4":0.1625,"D5":0.6014,"D6":-1.9863,"D7":-1.3975,"D8":1.6974}
p23 {"D1":-0.0752,"D2":0.8958,"D3":1.0696,"D4":-0.388,"D5":-2.2921,"D6":-0.7598,"D7":-0.4554,"D8":-0.1691}
at 2026-12-31T13:30:19.749+00:00
caption "Adam update 40 of 180"
p0 {"D1":-0.3746,"D2":-0.0492,"D3":0.0768,"D4":-1.232,"D5":0.3383,"D6":0.8518,"D7":0.0938,"D8":-1.289}
p1 {"D1":0.3842,"D2":-0.694,"D3":-1.0007,"D4":-1.1668,"D5":0.2597,"D6":1.631,"D7":0.6129,"D8":0.1805}
p2 {"D1":-1.3378,"D2":-0.2954,"D3":1.0655,"D4":-0.9169,"D5":0.2038,"D6":0.7036,"D7":0.8988,"D8":-0.7791}
p3 {"D1":-0.4345,"D2":0.0347,"D3":-1.3479,"D4":0.0697,"D5":-1.4397,"D6":0.4997,"D7":-0.5088,"D8":-0.9769}
p4 {"D1":-0.7932,"D2":-0.0054,"D3":-0.0229,"D4":1.6689,"D5":0.1509,"D6":0.0316,"D7":-0.0748,"D8":-1.1978}
p5 {"D1":-0.7104,"D2":0.7005,"D3":1.3787,"D4":-0.7264,"D5":0.561,"D6":0.1152,"D7":0.2867,"D8":-0.1234}
p6 {"D1":-0.0606,"D2":-0.434,"D3":-0.5013,"D4":-0.9457,"D5":-2.2029,"D6":-0.3825,"D7":0.0066,"D8":0.3218}
p7 {"D1":0.647,"D2":0.6446,"D3":0.0716,"D4":-0.9915,"D5":0.2453,"D6":0.2929,"D7":0.4566,"D8":0.1082}
p8 {"D1":-0.3771,"D2":-0.1737,"D3":-0.5925,"D4":0.1723,"D5":-0.7913,"D6":-0.944,"D7":0.0647,"D8":-1.0337}
p9 {"D1":-0.2648,"D2":0.3893,"D3":-0.1725,"D4":-1.1058,"D5":-0.4049,"D6":-0.2435,"D7":-0.6204,"D8":0.0155}
p10 {"D1":-1.5043,"D2":0.0809,"D3":0.9375,"D4":0.0182,"D5":0.1756,"D6":-1.625,"D7":0.8724,"D8":1.4184}
p16 {"D1":1.2967,"D2":0.2018,"D3":0.9552,"D4":-0.855,"D5":0.8109,"D6":-1.77,"D7":-3.0717,"D8":0.1786}
p17 {"D1":1.9931,"D2":-1.8814,"D3":-0.0119,"D4":-0.4372,"D5":0.7415,"D6":-2.1476,"D7":-1.5847,"D8":1.7528}
p23 {"D1":-0.242,"D2":0.8408,"D3":0.8442,"D4":-0.2124,"D5":-2.4371,"D6":-0.5444,"D7":-0.1923,"D8":-0.3691}
at 2026-12-31T13:30:19.884+00:00
caption "Adam update 80 of 180"
p0 {"D1":-0.5514,"D2":-0.0536,"D3":-0.2962,"D4":-1.6461,"D5":0.2011,"D6":1.1625,"D7":0.5163,"D8":-1.5758}
p1 {"D1":-0.2508,"D2":-0.6581,"D3":-0.9445,"D4":-1.3067,"D5":0.0097,"D6":1.9365,"D7":0.9007,"D8":0.0013}
p2 {"D1":-1.5272,"D2":-0.4839,"D3":0.8085,"D4":-1.2772,"D5":-0.1806,"D6":0.7346,"D7":0.9516,"D8":-0.8037}
p3 {"D1":-0.8825,"D2":-0.0015,"D3":-1.3174,"D4":0.0014,"D5":-1.7178,"D6":0.6487,"D7":-0.2646,"D8":-0.9964}
p4 {"D1":-0.7501,"D2":0.2081,"D3":0.0571,"D4":1.8374,"D5":-0.11,"D6":0.1844,"D7":0.2669,"D8":-1.3589}
p5 {"D1":-0.6521,"D2":0.7701,"D3":1.6649,"D4":-0.3616,"D5":0.5081,"D6":0.4766,"D7":0.3065,"D8":-0.5211}
p6 {"D1":-0.2144,"D2":0.0364,"D3":-0.5981,"D4":-0.8832,"D5":-2.333,"D6":-0.2392,"D7":0.1502,"D8":0.1828}
p7 {"D1":0.5174,"D2":0.5329,"D3":-0.0405,"D4":-0.7659,"D5":-0.0316,"D6":0.1769,"D7":0.7354,"D8":-0.08}
p8 {"D1":-0.7642,"D2":-0.3379,"D3":-0.5105,"D4":-0.0093,"D5":-0.631,"D6":-0.883,"D7":0.2808,"D8":-1.0902}
p9 {"D1":-0.1359,"D2":-0.1413,"D3":-0.1335,"D4":-1.0965,"D5":0.303,"D6":-0.2939,"D7":-0.1641,"D8":-0.1315}
p10 {"D1":-1.3008,"D2":-0.0277,"D3":0.8019,"D4":0.0511,"D5":-0.1765,"D6":-1.5477,"D7":0.9478,"D8":1.2759}
p16 {"D1":1.3473,"D2":0.5061,"D3":0.763,"D4":-1.169,"D5":0.9574,"D6":-1.9463,"D7":-3.3988,"D8":0.3603}
p17 {"D1":1.9652,"D2":-2.0884,"D3":0.0015,"D4":-0.5109,"D5":0.5264,"D6":-1.9522,"D7":-1.3854,"D8":1.5004}
p23 {"D1":-0.2948,"D2":0.741,"D3":0.8493,"D4":-0.1524,"D5":-2.3834,"D6":-0.5547,"D7":-0.1211,"D8":-0.3469}
at 2026-12-31T13:30:20.023+00:00
caption "Adam update 120 of 180"
p0 {"D1":-0.6351,"D2":-0.0054,"D3":-0.4253,"D4":-1.874,"D5":0.0735,"D6":1.3036,"D7":0.6463,"D8":-1.5399}
p1 {"D1":-0.7094,"D2":-0.6102,"D3":-0.8633,"D4":-1.4431,"D5":-0.1845,"D6":2.1309,"D7":0.9756,"D8":-0.1109}
p2 {"D1":-1.7324,"D2":-0.5113,"D3":0.6536,"D4":-1.2489,"D5":-0.5943,"D6":0.8266,"D7":0.9767,"D8":-0.7196}
p3 {"D1":-1.1507,"D2":0.0322,"D3":-1.349,"D4":-0.1538,"D5":-1.8734,"D6":0.5996,"D7":-0.0705,"D8":-1.0292}
p4 {"D1":-0.8658,"D2":0.277,"D3":-0.0636,"D4":1.7644,"D5":-0.3085,"D6":0.3458,"D7":0.3541,"D8":-1.5}
p5 {"D1":-0.5716,"D2":0.8725,"D3":1.759,"D4":-0.4374,"D5":0.6183,"D6":0.5364,"D7":0.3222,"D8":-0.9137}
p6 {"D1":-0.2648,"D2":0.2923,"D3":-0.7395,"D4":-1.1058,"D5":-2.3913,"D6":-0.116,"D7":0.2439,"D8":0.0139}
p7 {"D1":0.3179,"D2":0.295,"D3":-0.3086,"D4":-0.7731,"D5":-0.3029,"D6":0.1247,"D7":0.8392,"D8":-0.2157}
p8 {"D1":-1.1252,"D2":-0.3608,"D3":-0.4623,"D4":-0.1284,"D5":-0.5248,"D6":-0.8967,"D7":0.4281,"D8":-1.1077}
p9 {"D1":-0.1064,"D2":-0.3598,"D3":-0.1739,"D4":-1.1153,"D5":0.7962,"D6":-0.3834,"D7":0.2055,"D8":-0.2854}
p10 {"D1":-1.3246,"D2":-0.0884,"D3":0.5882,"D4":0.0303,"D5":-0.4016,"D6":-1.4849,"D7":0.9116,"D8":1.1756}
p16 {"D1":1.2153,"D2":0.5458,"D3":0.6229,"D4":-1.2739,"D5":0.7735,"D6":-1.9011,"D7":-3.4555,"D8":0.3617}
p17 {"D1":1.9479,"D2":-2.0161,"D3":-0.0311,"D4":-0.7086,"D5":0.5121,"D6":-1.8763,"D7":-1.3083,"D8":1.3611}
p23 {"D1":-0.3439,"D2":0.6237,"D3":0.9008,"D4":-0.0948,"D5":-2.3365,"D6":-0.507,"D7":-0.0383,"D8":-0.3261}
at 2026-12-31T13:30:20.228+00:00
caption "Adam update 180 of 180"
p0 {"D1":-0.6631,"D2":-0.001,"D3":-0.5376,"D4":-2.1272,"D5":-0.0442,"D6":1.4489,"D7":0.7411,"D8":-1.2638}
p1 {"D1":-1.2742,"D2":-0.4786,"D3":-0.7363,"D4":-1.5157,"D5":-0.3565,"D6":2.2318,"D7":0.9054,"D8":-0.2289}
p2 {"D1":-1.9177,"D2":-0.3839,"D3":0.2899,"D4":-1.1969,"D5":-0.9848,"D6":0.9294,"D7":0.8523,"D8":-0.6992}
p3 {"D1":-1.386,"D2":0.1045,"D3":-1.0367,"D4":-0.4383,"D5":-1.9581,"D6":0.4433,"D7":0.1661,"D8":-1.1367}
p4 {"D1":-1.1335,"D2":0.4345,"D3":-0.2071,"D4":1.5822,"D5":-0.6209,"D6":0.5702,"D7":0.4043,"D8":-1.6191}
p5 {"D1":-0.7046,"D2":0.8342,"D3":1.8902,"D4":-0.4236,"D5":0.969,"D6":0.5033,"D7":0.3792,"D8":-1.3216}
p6 {"D1":-0.0776,"D2":0.3982,"D3":-0.8879,"D4":-1.2609,"D5":-2.2455,"D6":0.009,"D7":0.4098,"D8":-0.1295}
p7 {"D1":-0.0943,"D2":0.1048,"D3":-0.5877,"D4":-0.7817,"D5":-0.7221,"D6":-0.0212,"D7":0.8729,"D8":-0.2977}
p8 {"D1":-1.301,"D2":-0.2445,"D3":-0.6427,"D4":-0.1718,"D5":-0.2689,"D6":-0.8448,"D7":0.579,"D8":-1.1111}
p9 {"D1":-0.2291,"D2":-0.3951,"D3":-0.2241,"D4":-1.2421,"D5":0.907,"D6":-0.3371,"D7":0.3591,"D8":-0.44}
p10 {"D1":-1.458,"D2":-0.2096,"D3":0.3799,"D4":-0.0493,"D5":-0.6971,"D6":-1.449,"D7":0.8884,"D8":1.1133}
p16 {"D1":0.9545,"D2":0.7155,"D3":0.3827,"D4":-1.3868,"D5":0.5424,"D6":-1.8527,"D7":-3.49,"D8":0.3687}
p17 {"D1":1.8971,"D2":-1.908,"D3":-0.0536,"D4":-1.0623,"D5":0.5716,"D6":-1.7676,"D7":-1.1804,"D8":1.1412}
p23 {"D1":-0.4721,"D2":0.5503,"D3":0.8224,"D4":-0.1658,"D5":-2.2475,"D6":-0.3779,"D7":0.1047,"D8":-0.3561}
```

Each point on the trail is a value I read from PyTorch. The caption counts optimiser updates. The timestamps are when the script sampled them. They aren't delivery dates.

## What happens when I start selling a boxed unicorn?

I can measure the box this morning and have the C# placer try it this afternoon. Which row do I look up in my embedding table?

There isn't one. Adding `Unicorn` to my enum gives me an index past the end of the table. Extending the table gives me eight random numbers. I've yet to teach it anything about unicorns.

I'd send that order straight to the ordinary search. In a warehouse where the catalogue changes every week I'd try training on width, depth and height. I could also give the network both the measurements and a learnt product vector, with an ‘unknown’ row I'd practised using during training.

I'd change the test too. Leave a whole toy out of training and see how well I pack orders containing it. Maya's order was new to the network. Every toy in it was an old friend.

## How close did we get to packing Maya’s order?

```python
plans = ranks(model, orders)
print(plans[maya, :5])
print(orders.labels[maya].nonzero())
```

The only plan that works has moved from fifth place in Part 2 to **second**. I'd have found it on the next attempt if I'd used the full ranking.

What can my current scoring function do with the cube? For any given plan, it multiplies the cube's eight numbers by eight weights for that position and adds the result. In the same position its contribution is identical whether the next product is a little flat box or another enormous cube.

What I'd like to know is whether the cube makes a useful shelf for the jigsaw **given that I've also got a box of dominoes**. Where in that sum can I put the words ‘given that’?

Next up is [How a Hidden Layer Finds the One Packing Order That Works](/blog/pytorch-for-dotnet-developers-custom-networks).
