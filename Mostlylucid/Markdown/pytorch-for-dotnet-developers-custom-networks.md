# PyTorch for .NET Developers (Part 4) - How a Hidden Layer Finds the One Packing Order That Works

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Try packing the loose toys in 3D after we’ve found somewhere for Maya’s jigsaw.*

<hidden/>

<datetime class="hidden">2027-01-04T15:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, Packing, ONNX -->

I've written a bit of C# to pack five toys into a box. It works perfectly provided you hand it the toys in exactly the right order.

I've handed it Maya's jigsaw, dominoes, puzzle cube, train set and dice tower in all 120 possible orders. **It fails on 119 of them.**

My code takes the next toy, turns it until it finds a space and leaves it there. Once the train's in, the train's staying in.

**Can I teach a neural network to pick the one order that works on its first go?**

The [model I trained last time](/blog/pytorch-for-dotnet-developers-embeddings) starts with the puzzle cube. So far so good. Then it puts the train set in beside it, finds a space for the dominoes and gets stuck on the dice tower. I haven't even got to the jigsaw yet.

Here's what I'd like it to spot. The top of the cube makes a perfectly good shelf for part of the jigsaw. Whether that's any use to me depends on what I put alongside it.

I'm going to add a **hidden layer** so the network can learn which toys work well together. I'll leave the C# alone. If this works, the only thing that'll change on the packing bench is the order I hand over the toys.

<details>
<summary>PyTorch for .NET Developers · All seven articles</summary>

- [1. C# Can Check a Packing Plan. Can a Model Learn to Pick One?](/blog/pytorch-for-dotnet-developers)
- [2. Five Toys, 120 Packing Orders. Can I Pick One by Volume?](/blog/pytorch-for-dotnet-developers-classification)
- [3. Learning to Pack Toys From Product IDs and Past Mistakes](/blog/pytorch-for-dotnet-developers-embeddings)
- **4. How a Hidden Layer Finds the One Packing Order That Works**
- [4.5. Crate Drop. Beat My Neural Network at a 3D Falling Block Game](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## Where do I put the if statement?

Suppose I wrote this in C#.

```csharp
if (hasCube && hasTower && fill > 0.9f)
    TryTheTowerBeforeTheTrain();
```

How many of those would I need? And which would I have to change when we start selling a slightly wider train set?

I'd like PyTorch to have a go at finding useful conditions from the results of previous searches. Here's the change to `Ranker` in `train.py`.

```python
self.head = nn.Sequential(
    nn.Linear(43, 64),
    nn.ReLU(),
    nn.Linear(64, 120)
)
```

`nn.Sequential` passes the output of one operation into the next. Each of the 64 intermediate values gets to look at all five toys and all three context numbers. Take a weighted sum, add a bias, keep it if it's positive. Otherwise return zero. That last operation is a **rectified linear unit**, usually written ReLU.

```csharp
static float Activate(float[] input, float[] weights, float bias)
{
    var total = bias;
    for (var i = 0; i < input.Length; i++)
        total += input[i] * weights[i];
    return Math.Max(0f, total);
}
```

If the sum is just below zero, changing one toy might take it over the threshold. Put the same toy in a different basket and that unit might stay at zero. Now the effect of the toy can depend on its companions. One unit can contribute to the scores of all 120 sequences.

Take out the `ReLU`. Multiplying by one matrix and then another is equivalent to multiplying by their product. Even the two biases can be combined. I'd have found a more expensive way of writing the linear layer from Part 3.

```boba
model "From Maya's basket to a suggestion"
ids:Input "Five toys" {"shape":"1 × 5"}
weights:Weights "Toy table" {"shape":"24 × 8"}
vectors:Operation "Look up and flatten" {"shape":"1 × 40"}
context:Input "Volume, fill, upright" {"shape":"1 × 3"}
all:Operation "Join" {"shape":"1 × 43"}
hidden:Operation "Linear then ReLU" {"shape":"1 × 64"}
scores:Output "Plan scores" {"shape":"1 × 120"}
pick:Output "Try first" {"shape":"1 plan"}
ids --> vectors : index
weights --> vectors : rows
vectors --> all : flatten
context --> all : append
all --> hidden : combine
hidden --> scores : linear
scores --> pick : maximum
plot dag "Dependencies" {"direction":"inputs"}
display {"view":"Dependencies","focus":"scores"}
```

Trace **Plan scores** back to the inputs. Where are the coordinates of the placed boxes? Where's the collision detector? Neither appears in the graph. The geometry code supplied the labels during training. It gets another job in a minute.

## There's a catch with the shopping basket

If I scan the jigsaw first and you scan it last we should still get the same recommendation. But `flatten` makes the first eight numbers special. Plan zero has a meaning only if we agree which toy is first.

I sort the five IDs on both sides of the Python/C# boundary. Two scans of the same contents then produce the same input. Repeated IDs stay in the basket. This gives me invariance to scan order for a fixed catalogue, at the price of tying the model to that catalogue's numbering.

I could add the five vectors instead. That would also ignore scan order, but I'd still need a convention for turning a predicted permutation back into the right five toys. For a varying number of products I'd reconsider the whole output. Six toys already means 720 columns.

## Can I get the jigsaw in on the first attempt?

[Download the packing lab (ZIP)](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-lab.zip). Activate the [Python environment from Part 2](/blog/pytorch-for-dotnet-developers-classification). Try this in the extracted directory.

```python
from train import load, train, ranks, measure, permutations
from names import describe

orders = load("validation")
model = train("network")
ranking = ranks(model, orders)
print(measure(orders, ranking))

maya = 294
best = int(ranking[maya, 0])
print(describe(orders.ids[maya, list(permutations[best])]))
print(bool(orders.labels[maya, best]))
```

I get **Puzzle cube, Dice tower, Train set, Dominoes, Jigsaw**. And `True`.

The table contains 192 weights. The first linear layer has 43 × 64 weights and 64 biases. The second has 64 × 120 weights and 120 biases. That's **10,808** adjustable numbers. I changed the architecture and trained it afresh with the same data, loss, seed and number of updates. The embedding table got to learn again too.

| Approach | First attempt | Within five | Total attempts |
|---|---:|---:|---:|
| Fixed priority from previous shipments | 494 | 638 | 30,748 |
| Volume and fill | 476 | 653 | 30,409 |
| Toy embeddings and a linear layer | 606 | 712 | 28,716 |
| Embeddings and a hidden layer | 624 | 729 | 28,469 |

I've gained eighteen first hits. Which eighteen?

```python
linear = train("embedding")

def first_hits(candidate):
    first = ranks(candidate, orders)[:, 0]
    return orders.labels[range(len(first)), first].bool()

old = first_hits(linear)
new = first_hits(model)
print(int((new & ~old).sum()), int((old & ~new).sum()))
```

I get **67 and 49**. I've asked for the label at each shipment's own first choice, much as I'd write `success[i, first[i]]` in C#. The `&` and `~` work on each entry in the two Boolean arrays.

| First guess | Hidden layer worked | Hidden layer failed |
|---|---:|---:|
| Linear model worked | 557 | 49 |
| Linear model failed | 67 | 327 |

Maya is one of the 67. I could just as easily have opened this article with one of the 49 and spent the afternoon explaining how I'd broken a perfectly good model.

Here's a number from [Part 2](/blog/pytorch-for-dotnet-developers-classification) I particularly like. With the answer sheet and just volume and fill I could get 615. I've just got **624** using the toys as well, before checking the answers. There's information in which toys you bought that I couldn't get out of their total volume.

## Watch the winning sequence move up the list

Every pearl below is one of the 120 sequences for Maya. The three axes are the scores from the three trained models. The ring is round the **only** sequence our placer completed. Select another pearl to read the proposed order.

```boba
model "All 120 proposals for Maya"
display {"view":"Scores","focus":"s71","labels":false}
s0:Failed "Jigsaw Dominoes Puzzle cube Train set Dice tower" {"A":0,"B":1,"C":2,"Volume":-1.442,"Linear":-4.391,"Network":-7.267}
s1:Failed "Jigsaw Dominoes Puzzle cube Dice tower Train set" {"A":0,"B":1,"C":2,"Volume":-1.362,"Linear":-4.684,"Network":-6.752}
s2:Failed "Jigsaw Dominoes Train set Puzzle cube Dice tower" {"A":0,"B":1,"C":3,"Volume":-1.608,"Linear":-4.847,"Network":-10.071}
s3:Failed "Jigsaw Dominoes Train set Dice tower Puzzle cube" {"A":0,"B":1,"C":3,"Volume":-1.568,"Linear":-6.666,"Network":-10.783}
s4:Failed "Jigsaw Dominoes Dice tower Puzzle cube Train set" {"A":0,"B":1,"C":4,"Volume":-1.578,"Linear":-5.967,"Network":-7.536}
s5:Failed "Jigsaw Dominoes Dice tower Train set Puzzle cube" {"A":0,"B":1,"C":4,"Volume":-1.282,"Linear":-7.408,"Network":-10.799}
s6:Failed "Jigsaw Puzzle cube Dominoes Train set Dice tower" {"A":0,"B":2,"C":1,"Volume":-1.65,"Linear":-3.307,"Network":-6.489}
s7:Failed "Jigsaw Puzzle cube Dominoes Dice tower Train set" {"A":0,"B":2,"C":1,"Volume":-1.616,"Linear":-4.026,"Network":-6.127}
s8:Failed "Jigsaw Puzzle cube Train set Dominoes Dice tower" {"A":0,"B":2,"C":3,"Volume":-1.206,"Linear":-2.591,"Network":-6.41}
s9:Failed "Jigsaw Puzzle cube Train set Dice tower Dominoes" {"A":0,"B":2,"C":3,"Volume":-0.959,"Linear":-3.115,"Network":-6.346}
s10:Failed "Jigsaw Puzzle cube Dice tower Dominoes Train set" {"A":0,"B":2,"C":4,"Volume":-1.291,"Linear":-4.513,"Network":-5.368}
s11:Failed "Jigsaw Puzzle cube Dice tower Train set Dominoes" {"A":0,"B":2,"C":4,"Volume":-0.972,"Linear":-4.128,"Network":-4.776}
s12:Failed "Jigsaw Train set Dominoes Puzzle cube Dice tower" {"A":0,"B":3,"C":1,"Volume":-1.229,"Linear":-4.696,"Network":-10.504}
s13:Failed "Jigsaw Train set Dominoes Dice tower Puzzle cube" {"A":0,"B":3,"C":1,"Volume":-1.291,"Linear":-6.492,"Network":-13.085}
s14:Failed "Jigsaw Train set Puzzle cube Dominoes Dice tower" {"A":0,"B":3,"C":2,"Volume":-1.352,"Linear":-3.22,"Network":-7.257}
s15:Failed "Jigsaw Train set Puzzle cube Dice tower Dominoes" {"A":0,"B":3,"C":2,"Volume":-0.899,"Linear":-3.453,"Network":-6.752}
s16:Failed "Jigsaw Train set Dice tower Dominoes Puzzle cube" {"A":0,"B":3,"C":4,"Volume":-1.202,"Linear":-6.692,"Network":-11.76}
s17:Failed "Jigsaw Train set Dice tower Puzzle cube Dominoes" {"A":0,"B":3,"C":4,"Volume":-0.946,"Linear":-4.876,"Network":-8.642}
s18:Failed "Jigsaw Dice tower Dominoes Puzzle cube Train set" {"A":0,"B":4,"C":1,"Volume":-1.844,"Linear":-5.505,"Network":-8.881}
s19:Failed "Jigsaw Dice tower Dominoes Train set Puzzle cube" {"A":0,"B":4,"C":1,"Volume":-1.743,"Linear":-6.482,"Network":-10.191}
s20:Failed "Jigsaw Dice tower Puzzle cube Dominoes Train set" {"A":0,"B":4,"C":2,"Volume":-1.464,"Linear":-5.039,"Network":-6.943}
s21:Failed "Jigsaw Dice tower Puzzle cube Train set Dominoes" {"A":0,"B":4,"C":2,"Volume":-1.141,"Linear":-4.917,"Network":-6.18}
s22:Failed "Jigsaw Dice tower Train set Dominoes Puzzle cube" {"A":0,"B":4,"C":3,"Volume":-1.2,"Linear":-7.215,"Network":-11.174}
s23:Failed "Jigsaw Dice tower Train set Puzzle cube Dominoes" {"A":0,"B":4,"C":3,"Volume":-1.465,"Linear":-5.398,"Network":-8.509}
s24:Failed "Dominoes Jigsaw Puzzle cube Train set Dice tower" {"A":1,"B":0,"C":2,"Volume":-1.288,"Linear":-4.586,"Network":-7.394}
s25:Failed "Dominoes Jigsaw Puzzle cube Dice tower Train set" {"A":1,"B":0,"C":2,"Volume":-1.345,"Linear":-4.863,"Network":-6.719}
s26:Failed "Dominoes Jigsaw Train set Puzzle cube Dice tower" {"A":1,"B":0,"C":3,"Volume":-1.113,"Linear":-4.796,"Network":-8.976}
s27:Failed "Dominoes Jigsaw Train set Dice tower Puzzle cube" {"A":1,"B":0,"C":3,"Volume":-1.67,"Linear":-6.779,"Network":-10.899}
s28:Failed "Dominoes Jigsaw Dice tower Puzzle cube Train set" {"A":1,"B":0,"C":4,"Volume":-1.784,"Linear":-5.54,"Network":-7.345}
s29:Failed "Dominoes Jigsaw Dice tower Train set Puzzle cube" {"A":1,"B":0,"C":4,"Volume":-1.255,"Linear":-6.886,"Network":-10.073}
s30:Failed "Dominoes Puzzle cube Jigsaw Train set Dice tower" {"A":1,"B":2,"C":0,"Volume":-1.36,"Linear":-4.002,"Network":-6.512}
s31:Failed "Dominoes Puzzle cube Jigsaw Dice tower Train set" {"A":1,"B":2,"C":0,"Volume":-1.346,"Linear":-4.149,"Network":-5.138}
s32:Failed "Dominoes Puzzle cube Train set Jigsaw Dice tower" {"A":1,"B":2,"C":3,"Volume":-1.079,"Linear":-2.77,"Network":-5.22}
s33:Failed "Dominoes Puzzle cube Train set Dice tower Jigsaw" {"A":1,"B":2,"C":3,"Volume":-0.914,"Linear":-2.047,"Network":-4.016}
s34:Failed "Dominoes Puzzle cube Dice tower Jigsaw Train set" {"A":1,"B":2,"C":4,"Volume":-1.094,"Linear":-3.931,"Network":-4.745}
s35:Failed "Dominoes Puzzle cube Dice tower Train set Jigsaw" {"A":1,"B":2,"C":4,"Volume":-1.039,"Linear":-2.525,"Network":-3.377}
s36:Failed "Dominoes Train set Jigsaw Puzzle cube Dice tower" {"A":1,"B":3,"C":0,"Volume":-1.271,"Linear":-4.579,"Network":-10.51}
s37:Failed "Dominoes Train set Jigsaw Dice tower Puzzle cube" {"A":1,"B":3,"C":0,"Volume":-1.297,"Linear":-6.393,"Network":-12.943}
s38:Failed "Dominoes Train set Puzzle cube Jigsaw Dice tower" {"A":1,"B":3,"C":2,"Volume":-0.912,"Linear":-3.164,"Network":-7.716}
s39:Failed "Dominoes Train set Puzzle cube Dice tower Jigsaw" {"A":1,"B":3,"C":2,"Volume":-0.629,"Linear":-2.846,"Network":-7.275}
s40:Failed "Dominoes Train set Dice tower Jigsaw Puzzle cube" {"A":1,"B":3,"C":4,"Volume":-0.967,"Linear":-6.306,"Network":-11.852}
s41:Failed "Dominoes Train set Dice tower Puzzle cube Jigsaw" {"A":1,"B":3,"C":4,"Volume":-0.666,"Linear":-3.934,"Network":-9.694}
s42:Failed "Dominoes Dice tower Jigsaw Puzzle cube Train set" {"A":1,"B":4,"C":0,"Volume":-1.787,"Linear":-6.502,"Network":-9.031}
s43:Failed "Dominoes Dice tower Jigsaw Train set Puzzle cube" {"A":1,"B":4,"C":0,"Volume":-1.396,"Linear":-7.533,"Network":-11.552}
s44:Failed "Dominoes Dice tower Puzzle cube Jigsaw Train set" {"A":1,"B":4,"C":2,"Volume":-1.249,"Linear":-4.909,"Network":-7.297}
s45:Failed "Dominoes Dice tower Puzzle cube Train set Jigsaw" {"A":1,"B":4,"C":2,"Volume":-1.271,"Linear":-4.174,"Network":-5.694}
s46:Failed "Dominoes Dice tower Train set Jigsaw Puzzle cube" {"A":1,"B":4,"C":3,"Volume":-1.191,"Linear":-6.993,"Network":-11.386}
s47:Failed "Dominoes Dice tower Train set Puzzle cube Jigsaw" {"A":1,"B":4,"C":3,"Volume":-0.692,"Linear":-5.495,"Network":-8.995}
s48:Failed "Puzzle cube Jigsaw Dominoes Train set Dice tower" {"A":2,"B":0,"C":1,"Volume":-1.212,"Linear":-3.056,"Network":-5.803}
s49:Failed "Puzzle cube Jigsaw Dominoes Dice tower Train set" {"A":2,"B":0,"C":1,"Volume":-1.198,"Linear":-3.791,"Network":-4.835}
s50:Failed "Puzzle cube Jigsaw Train set Dominoes Dice tower" {"A":2,"B":0,"C":3,"Volume":-1.374,"Linear":-2.58,"Network":-5.603}
s51:Failed "Puzzle cube Jigsaw Train set Dice tower Dominoes" {"A":2,"B":0,"C":3,"Volume":-1.289,"Linear":-2.768,"Network":-5.465}
s52:Failed "Puzzle cube Jigsaw Dice tower Dominoes Train set" {"A":2,"B":0,"C":4,"Volume":-1.757,"Linear":-4.39,"Network":-5.455}
s53:Failed "Puzzle cube Jigsaw Dice tower Train set Dominoes" {"A":2,"B":0,"C":4,"Volume":-0.991,"Linear":-3.725,"Network":-4.321}
s54:Failed "Puzzle cube Dominoes Jigsaw Train set Dice tower" {"A":2,"B":1,"C":0,"Volume":-1.247,"Linear":-3.275,"Network":-5.767}
s55:Failed "Puzzle cube Dominoes Jigsaw Dice tower Train set" {"A":2,"B":1,"C":0,"Volume":-1.295,"Linear":-3.409,"Network":-4.084}
s56:Failed "Puzzle cube Dominoes Train set Jigsaw Dice tower" {"A":2,"B":1,"C":3,"Volume":-0.999,"Linear":-2.095,"Network":-4.607}
s57:Failed "Puzzle cube Dominoes Train set Dice tower Jigsaw" {"A":2,"B":1,"C":3,"Volume":-0.683,"Linear":-1.588,"Network":-3.278}
s58:Failed "Puzzle cube Dominoes Dice tower Jigsaw Train set" {"A":2,"B":1,"C":4,"Volume":-1.556,"Linear":-3.094,"Network":-4.041}
s59:Failed "Puzzle cube Dominoes Dice tower Train set Jigsaw" {"A":2,"B":1,"C":4,"Volume":-0.827,"Linear":-2.353,"Network":-3.084}
s60:Failed "Puzzle cube Train set Jigsaw Dominoes Dice tower" {"A":2,"B":3,"C":0,"Volume":-0.948,"Linear":-1.853,"Network":-5.147}
s61:Failed "Puzzle cube Train set Jigsaw Dice tower Dominoes" {"A":2,"B":3,"C":0,"Volume":-0.941,"Linear":-2.171,"Network":-4.7}
s62:Failed "Puzzle cube Train set Dominoes Jigsaw Dice tower" {"A":2,"B":3,"C":1,"Volume":-1.019,"Linear":-1.3,"Network":-3.574}
s63:Failed "Puzzle cube Train set Dominoes Dice tower Jigsaw" {"A":2,"B":3,"C":1,"Volume":-0.895,"Linear":-0.791,"Network":-2.48}
s64:Failed "Puzzle cube Train set Dice tower Jigsaw Dominoes" {"A":2,"B":3,"C":4,"Volume":-0.619,"Linear":-1.986,"Network":-3.925}
s65:Failed "Puzzle cube Train set Dice tower Dominoes Jigsaw" {"A":2,"B":3,"C":4,"Volume":-0.386,"Linear":-1.35,"Network":-3.046}
s66:Failed "Puzzle cube Dice tower Jigsaw Dominoes Train set" {"A":2,"B":4,"C":0,"Volume":-1.541,"Linear":-4.531,"Network":-6.538}
s67:Failed "Puzzle cube Dice tower Jigsaw Train set Dominoes" {"A":2,"B":4,"C":0,"Volume":-0.988,"Linear":-4.169,"Network":-5.829}
s68:Failed "Puzzle cube Dice tower Dominoes Jigsaw Train set" {"A":2,"B":4,"C":1,"Volume":-1.348,"Linear":-4.36,"Network":-6.343}
s69:Failed "Puzzle cube Dice tower Dominoes Train set Jigsaw" {"A":2,"B":4,"C":1,"Volume":-0.952,"Linear":-3.469,"Network":-5.145}
s70:Failed "Puzzle cube Dice tower Train set Jigsaw Dominoes" {"A":2,"B":4,"C":3,"Volume":-0.666,"Linear":-1.847,"Network":-2.096}
s71:Fit "Puzzle cube Dice tower Train set Dominoes Jigsaw" {"A":2,"B":4,"C":3,"Volume":-0.502,"Linear":-1.232,"Network":-1.013}
s72:Failed "Train set Jigsaw Dominoes Puzzle cube Dice tower" {"A":3,"B":0,"C":1,"Volume":-1.218,"Linear":-4.571,"Network":-9.888}
s73:Failed "Train set Jigsaw Dominoes Dice tower Puzzle cube" {"A":3,"B":0,"C":1,"Volume":-1.193,"Linear":-6.112,"Network":-12.456}
s74:Failed "Train set Jigsaw Puzzle cube Dominoes Dice tower" {"A":3,"B":0,"C":2,"Volume":-0.871,"Linear":-3.123,"Network":-6.989}
s75:Failed "Train set Jigsaw Puzzle cube Dice tower Dominoes" {"A":3,"B":0,"C":2,"Volume":-1.037,"Linear":-3.283,"Network":-6.427}
s76:Failed "Train set Jigsaw Dice tower Dominoes Puzzle cube" {"A":3,"B":0,"C":4,"Volume":-1.529,"Linear":-6.067,"Network":-11.328}
s77:Failed "Train set Jigsaw Dice tower Puzzle cube Dominoes" {"A":3,"B":0,"C":4,"Volume":-0.856,"Linear":-4.719,"Network":-8.706}
s78:Failed "Train set Dominoes Jigsaw Puzzle cube Dice tower" {"A":3,"B":1,"C":0,"Volume":-1.169,"Linear":-4.319,"Network":-10.032}
s79:Failed "Train set Dominoes Jigsaw Dice tower Puzzle cube" {"A":3,"B":1,"C":0,"Volume":-1.284,"Linear":-5.489,"Network":-11.772}
s80:Failed "Train set Dominoes Puzzle cube Jigsaw Dice tower" {"A":3,"B":1,"C":2,"Volume":-0.943,"Linear":-2.714,"Network":-7.588}
s81:Failed "Train set Dominoes Puzzle cube Dice tower Jigsaw" {"A":3,"B":1,"C":2,"Volume":-0.627,"Linear":-2.246,"Network":-6.937}
s82:Failed "Train set Dominoes Dice tower Jigsaw Puzzle cube" {"A":3,"B":1,"C":4,"Volume":-1.019,"Linear":-5.885,"Network":-11.439}
s83:Failed "Train set Dominoes Dice tower Puzzle cube Jigsaw" {"A":3,"B":1,"C":4,"Volume":-0.538,"Linear":-3.563,"Network":-8.711}
s84:Failed "Train set Puzzle cube Jigsaw Dominoes Dice tower" {"A":3,"B":2,"C":0,"Volume":-0.847,"Linear":-2.506,"Network":-4.929}
s85:Failed "Train set Puzzle cube Jigsaw Dice tower Dominoes" {"A":3,"B":2,"C":0,"Volume":-1.137,"Linear":-2.403,"Network":-4.857}
s86:Failed "Train set Puzzle cube Dominoes Jigsaw Dice tower" {"A":3,"B":2,"C":1,"Volume":-0.697,"Linear":-1.588,"Network":-3.318}
s87:Failed "Train set Puzzle cube Dominoes Dice tower Jigsaw" {"A":3,"B":2,"C":1,"Volume":-0.739,"Linear":-1.322,"Network":-2.739}
s88:Failed "Train set Puzzle cube Dice tower Jigsaw Dominoes" {"A":3,"B":2,"C":4,"Volume":-0.892,"Linear":-1.902,"Network":-4.061}
s89:Failed "Train set Puzzle cube Dice tower Dominoes Jigsaw" {"A":3,"B":2,"C":4,"Volume":-0.608,"Linear":-1.272,"Network":-2.499}
s90:Failed "Train set Dice tower Jigsaw Dominoes Puzzle cube" {"A":3,"B":4,"C":0,"Volume":-0.932,"Linear":-5.586,"Network":-9.216}
s91:Failed "Train set Dice tower Jigsaw Puzzle cube Dominoes" {"A":3,"B":4,"C":0,"Volume":-0.795,"Linear":-4.181,"Network":-6.883}
s92:Failed "Train set Dice tower Dominoes Jigsaw Puzzle cube" {"A":3,"B":4,"C":1,"Volume":-1.087,"Linear":-5.957,"Network":-10.574}
s93:Failed "Train set Dice tower Dominoes Puzzle cube Jigsaw" {"A":3,"B":4,"C":1,"Volume":-0.574,"Linear":-4.375,"Network":-8.781}
s94:Failed "Train set Dice tower Puzzle cube Jigsaw Dominoes" {"A":3,"B":4,"C":2,"Volume":-0.546,"Linear":-2.689,"Network":-5.58}
s95:Failed "Train set Dice tower Puzzle cube Dominoes Jigsaw" {"A":3,"B":4,"C":2,"Volume":-0.232,"Linear":-2.221,"Network":-4.41}
s96:Failed "Dice tower Jigsaw Dominoes Puzzle cube Train set" {"A":4,"B":0,"C":1,"Volume":-1.439,"Linear":-5.916,"Network":-8.646}
s97:Failed "Dice tower Jigsaw Dominoes Train set Puzzle cube" {"A":4,"B":0,"C":1,"Volume":-1.194,"Linear":-7.2,"Network":-9.908}
s98:Failed "Dice tower Jigsaw Puzzle cube Dominoes Train set" {"A":4,"B":0,"C":2,"Volume":-1.202,"Linear":-5.059,"Network":-6.135}
s99:Failed "Dice tower Jigsaw Puzzle cube Train set Dominoes" {"A":4,"B":0,"C":2,"Volume":-1.242,"Linear":-4.889,"Network":-6.807}
s100:Failed "Dice tower Jigsaw Train set Dominoes Puzzle cube" {"A":4,"B":0,"C":3,"Volume":-1.05,"Linear":-6.813,"Network":-10.269}
s101:Failed "Dice tower Jigsaw Train set Puzzle cube Dominoes" {"A":4,"B":0,"C":3,"Volume":-1.099,"Linear":-5.541,"Network":-8.015}
s102:Failed "Dice tower Dominoes Jigsaw Puzzle cube Train set" {"A":4,"B":1,"C":0,"Volume":-1.412,"Linear":-7.182,"Network":-8.883}
s103:Failed "Dice tower Dominoes Jigsaw Train set Puzzle cube" {"A":4,"B":1,"C":0,"Volume":-1.246,"Linear":-8.3,"Network":-11.362}
s104:Failed "Dice tower Dominoes Puzzle cube Jigsaw Train set" {"A":4,"B":1,"C":2,"Volume":-1.05,"Linear":-5.031,"Network":-7.193}
s105:Failed "Dice tower Dominoes Puzzle cube Train set Jigsaw" {"A":4,"B":1,"C":2,"Volume":-0.795,"Linear":-4.218,"Network":-6.271}
s106:Failed "Dice tower Dominoes Train set Jigsaw Puzzle cube" {"A":4,"B":1,"C":3,"Volume":-0.996,"Linear":-6.742,"Network":-10.244}
s107:Failed "Dice tower Dominoes Train set Puzzle cube Jigsaw" {"A":4,"B":1,"C":3,"Volume":-0.66,"Linear":-4.739,"Network":-8.198}
s108:Failed "Dice tower Puzzle cube Jigsaw Dominoes Train set" {"A":4,"B":2,"C":0,"Volume":-1.106,"Linear":-4.646,"Network":-5.516}
s109:Failed "Dice tower Puzzle cube Jigsaw Train set Dominoes" {"A":4,"B":2,"C":0,"Volume":-0.871,"Linear":-4.895,"Network":-7.02}
s110:Failed "Dice tower Puzzle cube Dominoes Jigsaw Train set" {"A":4,"B":2,"C":1,"Volume":-1.093,"Linear":-4.259,"Network":-4.732}
s111:Failed "Dice tower Puzzle cube Dominoes Train set Jigsaw" {"A":4,"B":2,"C":1,"Volume":-0.934,"Linear":-3.164,"Network":-4.351}
s112:Failed "Dice tower Puzzle cube Train set Jigsaw Dominoes" {"A":4,"B":2,"C":3,"Volume":-0.915,"Linear":-2.779,"Network":-4.342}
s113:Failed "Dice tower Puzzle cube Train set Dominoes Jigsaw" {"A":4,"B":2,"C":3,"Volume":-0.525,"Linear":-2.153,"Network":-3.266}
s114:Failed "Dice tower Train set Jigsaw Dominoes Puzzle cube" {"A":4,"B":3,"C":0,"Volume":-1.103,"Linear":-6.745,"Network":-10.341}
s115:Failed "Dice tower Train set Jigsaw Puzzle cube Dominoes" {"A":4,"B":3,"C":0,"Volume":-0.985,"Linear":-4.711,"Network":-7.071}
s116:Failed "Dice tower Train set Dominoes Jigsaw Puzzle cube" {"A":4,"B":3,"C":1,"Volume":-0.748,"Linear":-6.672,"Network":-11.001}
s117:Failed "Dice tower Train set Dominoes Puzzle cube Jigsaw" {"A":4,"B":3,"C":1,"Volume":-0.389,"Linear":-4.892,"Network":-9.156}
s118:Failed "Dice tower Train set Puzzle cube Jigsaw Dominoes" {"A":4,"B":3,"C":2,"Volume":-0.67,"Linear":-3.176,"Network":-5.769}
s119:Failed "Dice tower Train set Puzzle cube Dominoes Jigsaw" {"A":4,"B":3,"C":2,"Volume":-0.299,"Linear":-2.563,"Network":-5.245}
view * "Scores" Volume Linear Network
view * "First three positions" A B C
```

| Model | Score for the successful sequence | Its rank |
|---|---:|---:|
| Volume | −0.502 | 5 |
| Linear with embeddings | −1.232 | 2 |
| Hidden layer | −1.013 | 1 |

The score went **down** between the first and second models while the rank improved. Each model is competing against its own other 119 answers. With the final model even the best logit is negative. Apply a sigmoid and it's about 0.27. If I'd insisted on a score above 50% before trying anything I'd still be looking at an empty tote.

That's a useful distinction when you're using a model to rerank search results. “Which would you try first?” and “Is this good enough to use without checking?” are very different questions.

## Where does the other end of the jigsaw sit?

```boba
model "Where does the dice tower go?"
display {"view":"Packing bench"}
jigsaw:Toy "Jigsaw" {"w":1,"d":4,"h":3}
dominoes:Toy "Dominoes" {"w":2,"d":3,"h":3}
cube:Toy "Puzzle cube" {"w":3,"d":3,"h":3}
train:Toy "Train set" {"w":3,"d":4,"h":3}
tower:Toy "Dice tower" {"w":2,"d":2,"h":4}
plot packing "Packing bench" {"width":6,"depth":5,"height":4,"order":"cube train dominoes tower jigsaw","compare":"cube tower train dominoes jigsaw","left":"Linear model","right":"Hidden layer"}
```

Press **Empty**, then **Next** twice. Both models started with the puzzle cube. The linear model put the train set in next. The other one got the dice tower in while there was still somewhere to stand it.

Advance to the fourth box. On the left I'm stuck with the dice tower in my hand. On the right I've got the dominoes in. Press **Show both**, switch to **2D layers** and compare **Z = 2** with **Z = 3**. See what the jigsaw is resting on?

There's only one sequence **my placer** can finish. Move an earlier box by hand and you might find all sorts of other layouts. Change the order in which my C# loops visit positions and I might have to teach the network all over again.

C# takes the suggested sequence and finds the following positions. The origin is the bottom corner. Sizes are **after** rotation.

| Toy | Position (X, Y, Z) | Size |
|---|---|---|
| Puzzle cube | 0, 0, 0 | 3 × 3 × 3 |
| Dice tower | 3, 0, 0 | 2 × 2 × 4 |
| Train set | 3, 2, 0 | 3 × 3 × 4 |
| Dominoes | 0, 3, 0 | 3 × 2 × 3 |
| Jigsaw | 0, 0, 3 | 3 × 4 × 1 |

I rather like the last one. The cube and the dominoes are both three units high. Put the jigsaw flat across the top of them.

```boba
model "Maya and the five toys"
display {"view":"Packed","focus":"c0_0_3","labels":false}
c0_0_0:Puzzlecube "Puzzle cube" {"X":0,"Y":0,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_0_1:Puzzlecube "Puzzle cube" {"X":0,"Y":0,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_0_2:Puzzlecube "Puzzle cube" {"X":0,"Y":0,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_1_0:Puzzlecube "Puzzle cube" {"X":0,"Y":1,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_1_1:Puzzlecube "Puzzle cube" {"X":0,"Y":1,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_1_2:Puzzlecube "Puzzle cube" {"X":0,"Y":1,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_2_0:Puzzlecube "Puzzle cube" {"X":0,"Y":2,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_2_1:Puzzlecube "Puzzle cube" {"X":0,"Y":2,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c0_2_2:Puzzlecube "Puzzle cube" {"X":0,"Y":2,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_0_0:Puzzlecube "Puzzle cube" {"X":1,"Y":0,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_0_1:Puzzlecube "Puzzle cube" {"X":1,"Y":0,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_0_2:Puzzlecube "Puzzle cube" {"X":1,"Y":0,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_1_0:Puzzlecube "Puzzle cube" {"X":1,"Y":1,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_1_1:Puzzlecube "Puzzle cube" {"X":1,"Y":1,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_1_2:Puzzlecube "Puzzle cube" {"X":1,"Y":1,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_2_0:Puzzlecube "Puzzle cube" {"X":1,"Y":2,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_2_1:Puzzlecube "Puzzle cube" {"X":1,"Y":2,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c1_2_2:Puzzlecube "Puzzle cube" {"X":1,"Y":2,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_0_0:Puzzlecube "Puzzle cube" {"X":2,"Y":0,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_0_1:Puzzlecube "Puzzle cube" {"X":2,"Y":0,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_0_2:Puzzlecube "Puzzle cube" {"X":2,"Y":0,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_1_0:Puzzlecube "Puzzle cube" {"X":2,"Y":1,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_1_1:Puzzlecube "Puzzle cube" {"X":2,"Y":1,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_1_2:Puzzlecube "Puzzle cube" {"X":2,"Y":1,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_2_0:Puzzlecube "Puzzle cube" {"X":2,"Y":2,"Z":0,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_2_1:Puzzlecube "Puzzle cube" {"X":2,"Y":2,"Z":1,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c2_2_2:Puzzlecube "Puzzle cube" {"X":2,"Y":2,"Z":2,"Step":1,"Width":3,"Depth":3,"Height":3,"Volume":27}
c3_0_0:Dicetower "Dice tower" {"X":3,"Y":0,"Z":0,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_0_1:Dicetower "Dice tower" {"X":3,"Y":0,"Z":1,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_0_2:Dicetower "Dice tower" {"X":3,"Y":0,"Z":2,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_0_3:Dicetower "Dice tower" {"X":3,"Y":0,"Z":3,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_1_0:Dicetower "Dice tower" {"X":3,"Y":1,"Z":0,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_1_1:Dicetower "Dice tower" {"X":3,"Y":1,"Z":1,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_1_2:Dicetower "Dice tower" {"X":3,"Y":1,"Z":2,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_1_3:Dicetower "Dice tower" {"X":3,"Y":1,"Z":3,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_0_0:Dicetower "Dice tower" {"X":4,"Y":0,"Z":0,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_0_1:Dicetower "Dice tower" {"X":4,"Y":0,"Z":1,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_0_2:Dicetower "Dice tower" {"X":4,"Y":0,"Z":2,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_0_3:Dicetower "Dice tower" {"X":4,"Y":0,"Z":3,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_1_0:Dicetower "Dice tower" {"X":4,"Y":1,"Z":0,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_1_1:Dicetower "Dice tower" {"X":4,"Y":1,"Z":1,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_1_2:Dicetower "Dice tower" {"X":4,"Y":1,"Z":2,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c4_1_3:Dicetower "Dice tower" {"X":4,"Y":1,"Z":3,"Step":2,"Width":2,"Depth":2,"Height":4,"Volume":16}
c3_2_0:Trainset "Train set" {"X":3,"Y":2,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_2_1:Trainset "Train set" {"X":3,"Y":2,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_2_2:Trainset "Train set" {"X":3,"Y":2,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_2_3:Trainset "Train set" {"X":3,"Y":2,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_3_0:Trainset "Train set" {"X":3,"Y":3,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_3_1:Trainset "Train set" {"X":3,"Y":3,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_3_2:Trainset "Train set" {"X":3,"Y":3,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_3_3:Trainset "Train set" {"X":3,"Y":3,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_4_0:Trainset "Train set" {"X":3,"Y":4,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_4_1:Trainset "Train set" {"X":3,"Y":4,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_4_2:Trainset "Train set" {"X":3,"Y":4,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c3_4_3:Trainset "Train set" {"X":3,"Y":4,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_2_0:Trainset "Train set" {"X":4,"Y":2,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_2_1:Trainset "Train set" {"X":4,"Y":2,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_2_2:Trainset "Train set" {"X":4,"Y":2,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_2_3:Trainset "Train set" {"X":4,"Y":2,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_3_0:Trainset "Train set" {"X":4,"Y":3,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_3_1:Trainset "Train set" {"X":4,"Y":3,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_3_2:Trainset "Train set" {"X":4,"Y":3,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_3_3:Trainset "Train set" {"X":4,"Y":3,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_4_0:Trainset "Train set" {"X":4,"Y":4,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_4_1:Trainset "Train set" {"X":4,"Y":4,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_4_2:Trainset "Train set" {"X":4,"Y":4,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c4_4_3:Trainset "Train set" {"X":4,"Y":4,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_2_0:Trainset "Train set" {"X":5,"Y":2,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_2_1:Trainset "Train set" {"X":5,"Y":2,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_2_2:Trainset "Train set" {"X":5,"Y":2,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_2_3:Trainset "Train set" {"X":5,"Y":2,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_3_0:Trainset "Train set" {"X":5,"Y":3,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_3_1:Trainset "Train set" {"X":5,"Y":3,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_3_2:Trainset "Train set" {"X":5,"Y":3,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_3_3:Trainset "Train set" {"X":5,"Y":3,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_4_0:Trainset "Train set" {"X":5,"Y":4,"Z":0,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_4_1:Trainset "Train set" {"X":5,"Y":4,"Z":1,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_4_2:Trainset "Train set" {"X":5,"Y":4,"Z":2,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c5_4_3:Trainset "Train set" {"X":5,"Y":4,"Z":3,"Step":3,"Width":3,"Depth":3,"Height":4,"Volume":36}
c0_3_0:Dominoes "Dominoes" {"X":0,"Y":3,"Z":0,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c0_3_1:Dominoes "Dominoes" {"X":0,"Y":3,"Z":1,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c0_3_2:Dominoes "Dominoes" {"X":0,"Y":3,"Z":2,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c0_4_0:Dominoes "Dominoes" {"X":0,"Y":4,"Z":0,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c0_4_1:Dominoes "Dominoes" {"X":0,"Y":4,"Z":1,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c0_4_2:Dominoes "Dominoes" {"X":0,"Y":4,"Z":2,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c1_3_0:Dominoes "Dominoes" {"X":1,"Y":3,"Z":0,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c1_3_1:Dominoes "Dominoes" {"X":1,"Y":3,"Z":1,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c1_3_2:Dominoes "Dominoes" {"X":1,"Y":3,"Z":2,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c1_4_0:Dominoes "Dominoes" {"X":1,"Y":4,"Z":0,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c1_4_1:Dominoes "Dominoes" {"X":1,"Y":4,"Z":1,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c1_4_2:Dominoes "Dominoes" {"X":1,"Y":4,"Z":2,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c2_3_0:Dominoes "Dominoes" {"X":2,"Y":3,"Z":0,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c2_3_1:Dominoes "Dominoes" {"X":2,"Y":3,"Z":1,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c2_3_2:Dominoes "Dominoes" {"X":2,"Y":3,"Z":2,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c2_4_0:Dominoes "Dominoes" {"X":2,"Y":4,"Z":0,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c2_4_1:Dominoes "Dominoes" {"X":2,"Y":4,"Z":1,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c2_4_2:Dominoes "Dominoes" {"X":2,"Y":4,"Z":2,"Step":4,"Width":3,"Depth":2,"Height":3,"Volume":18}
c0_0_3:Jigsaw "Jigsaw" {"X":0,"Y":0,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c0_1_3:Jigsaw "Jigsaw" {"X":0,"Y":1,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c0_2_3:Jigsaw "Jigsaw" {"X":0,"Y":2,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c0_3_3:Jigsaw "Jigsaw" {"X":0,"Y":3,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c1_0_3:Jigsaw "Jigsaw" {"X":1,"Y":0,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c1_1_3:Jigsaw "Jigsaw" {"X":1,"Y":1,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c1_2_3:Jigsaw "Jigsaw" {"X":1,"Y":2,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c1_3_3:Jigsaw "Jigsaw" {"X":1,"Y":3,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c2_0_3:Jigsaw "Jigsaw" {"X":2,"Y":0,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c2_1_3:Jigsaw "Jigsaw" {"X":2,"Y":1,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c2_2_3:Jigsaw "Jigsaw" {"X":2,"Y":2,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
c2_3_3:Jigsaw "Jigsaw" {"X":2,"Y":3,"Z":3,"Step":5,"Width":3,"Depth":4,"Height":1,"Volume":12}
view * "Packed" X Y Z
view * "By placement" X Y Step
view * "Dimensions" Width Depth Height
```

Each pearl is one occupied unit cell from the actual API response. Rotate **Packed** to see the jigsaw across the top. Change to **By placement**. Z now tells you when I put each toy in. The 109 cells collapse into 40 positions because cells stacked vertically inside one toy share its placement step. Switch to **Dimensions** and the 109 cells collapse into five groups. Every cell in the jigsaw has the same parent dimensions.

Here's a way to check it with a pencil. Read across the four layers from the bottom up. C is the cube, W the tower, T the train, D the dominoes and J the jigsaw.

```text
Z = 0     Z = 1     Z = 2     Z = 3
CCCWW.    CCCWW.    CCCWW.    JJJWW.
CCCWW.    CCCWW.    CCCWW.    JJJWW.
CCCTTT    CCCTTT    CCCTTT    JJJTTT
DDDTTT    DDDTTT    DDDTTT    JJJTTT
DDDTTT    DDDTTT    DDDTTT    ...TTT
```

Eleven dots. We knew there'd be eleven empty cells before we started. Finding somewhere useful to leave them was the difficult bit.

## With knobs on. What if I take the toys out of their boxes?

My train set is a rectangular box. Which is all very well until somebody takes the train out of it.

Suppose I've got a wooden bridge. Look at it end on. The hashes are wood.

```text
####
#..#
```

It's two blocks deep, so imagine two of those stuck together. The smallest box I could put it in takes up sixteen little cubes. The bridge takes up twelve. I can get a raised bit of the floor between its feet. Try that with the box.

I've made a bigger crate, six across, four deep and five high, with moulded steps in the base. Press **Practice**. Move the hammer towards the back, tip it onto its side and drop it. Now turn the bridge over. Watch what happens to the faint outline showing where it'll land. Drag the crate round to see underneath the arch.

```boba
model "Crate Drop · the workshop"
display {"view":"Loading bay"}
hammer:Toy "Hammer" {"mask":"###/.#./.#./.#.|###/.#./.#./.#."}
bridge:Toy "Bridge" {"mask":"####/#..#|####/#..#"}
boat:Toy "Boat" {"mask":"..../####/.##.|.##./####/.##.|..../####/.##."}
train:Toy "Train" {"mask":"#..#/####|#..#/####"}
duck:Toy "Duck" {"mask":".##/.#./###|.../.#./###"}
castle:Toy "Castle" {"mask":"#.#.#/#####|...../#####"}
step:Toy "Step" {"mask":"##./###|##./###|.../###"}
plot bay "Loading bay" {"floor":"110000/000000/000001/000012","height":5}
```

For each square on the floor I keep the height of the pile above it. For each little cube in the toy I know how far up it is from the bottom of the toy. So how far up do I have to put the whole thing?

```csharp
int LandingHeight(int[,] pile, IEnumerable<(int X, int Y, int Z)> toy,
                  int x, int y)
    => toy.Max(c => pile[x + c.X, y + c.Y] - c.Z);
```

Put a foot over a step one unit high and I have to lift the bridge by one. Put the arch over the same step and I subtract one. The feet can sit on the floor. The largest of those answers wins because every cube has to clear what's underneath it.

That's enough for a straight drop. If I wanted to slide a train in through the arch afterwards I'd need to remember which cells were empty underneath. I've also cheerfully assumed a toy balanced on one corner will stay there.

There's a snag with my 120 outputs. Seven toys would give me 5,040 possible orders. And now I can choose **where** to put each one, with up to 24 ways of turning it round.

So I've fixed the order and changed the question. Give me a possible landing and I'll ask a little network for a single score. I can call the same function for every legal landing, however many there are. The other crate shows you what happens when I let it pick the highest score each time.

Fancy a game? [Play Crate Drop against my neural network](/blog/pytorch-for-dotnet-developers-playing-tetris)

Back in the warehouse, I've just had a delivery of boxes with arrows on them. [What happens when I fine-tune the model to keep them upright?](/blog/pytorch-for-dotnet-developers-fine-tuning).
