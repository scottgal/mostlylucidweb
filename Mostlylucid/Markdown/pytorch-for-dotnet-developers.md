# PyTorch for .NET Developers - C# Can Check a Packing Plan. Can a Model Learn to Pick One?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. I’ve counted how far you get with each of Maya’s 120 sequences. You can still beat the packer before I tell you the answer.*

<hidden/>

<datetime class="hidden">2027-01-01T12:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, Packing, ONNX -->

Maya's ordered a jigsaw, a box of dominoes, a puzzle cube, a train set and a dice tower from my little toy shop.

I've got them on the packing bench. Between them they take up 109 cubic units. The plastic tote holds 120.

Give me a packing order and my C# can tell you whether it works. There's a line missing just before that call.

**Which order do I try first?**

Here's the bit I've already written.

```csharp
var enoughRoom = boxes.Sum(Volume) <= Volume(tote);
```

I've got a lovely unit test for that. It passes. I've still got a box on the floor.

If the total were 121 I could turn the whole order down for this tote without moving a muscle. At 109 all I've established is that it's worth trying.

Here, have a go. You're looking down into a tote six units across, five deep and four high. You can turn the boxes on their sides.

| Product | Dimensions | Volume |
|---|---|---:|
| Jigsaw | 1 × 4 × 3 | 12 |
| Dominoes | 2 × 3 × 3 | 18 |
| Puzzle cube | 3 × 3 × 3 | 27 |
| Train set | 3 × 4 × 3 | 36 |
| Dice tower | 2 × 2 × 4 | 16 |

```boba
model "Can you pack Maya’s order?"
display {"view":"Packing bench"}
jigsaw:Toy "Jigsaw" {"w":1,"d":4,"h":3}
dominoes:Toy "Dominoes" {"w":2,"d":3,"h":3}
cube:Toy "Puzzle cube" {"w":3,"d":3,"h":3}
train:Toy "Train set" {"w":3,"d":4,"h":3}
tower:Toy "Dice tower" {"w":2,"d":2,"h":4}
plot packing "Packing bench" {"width":6,"depth":5,"height":4}
```

This is [Boba](/blog/dimensional-entities), the visualiser I built for these articles. You pick the next toy. My packing algorithm decides where it goes. Pick another, or press **Finish** to try the rest in catalogue order. Drag the tote round in **3D** or choose **2D layers** to look at one slice at a time, starting at the floor.

Try **Catalogue order**. I've got the jigsaw, the dominoes and the puzzle cube in. Where am I going to put the train set? I haven't even got to the dice tower yet.

Press **Empty** and see if you can beat it.

I've already written [the C# that checks whether I can put a box somewhere](/blog/packing-algorithms-in-csharp). In this example I start at the bottom, scan across each row and put each box in the first position and orientation that works. If I get stuck I empty the tote and try the boxes in a different order.

Five boxes give me 5 × 4 × 3 × 2 × 1 possible orders. I ran all 120. I got as far as the last box 45 times. Here's where the failures happened.

| Where I got stuck | Sequences |
|---|---:|
| Couldn't fit the third toy | 24 |
| Couldn't fit the fourth | 51 |
| Couldn't fit the fifth | 44 |

That accounts for 119.

**One worked.**

The neural network we're going to build picked it first.

It had never seen Maya's order. It had seen plenty of other orders containing her toys.

I went looking through the validation results for a particularly good puzzle. I'll give you the answer in Part 4. I've kept another 2,000 shipments aside so you can see how often I get away with that trick.

## What are we building?

An ASP.NET Core endpoint called `POST /pack`. Give it the names of five toys. A little model running inside the .NET process suggests which product to put in first, second and so on. C# tries the suggestion. If all five go in, we can return the checked positions immediately. Otherwise we carry on searching.

Here's the bit I want to learn how to write.

```csharp
public interface IPlanRanker
{
    float[] Score(int[] sortedProductIds, int tote, bool upright);
}
```

One score for each of the 120 ways I could feed the boxes to the packer. Sort the scores, try the favourite and see if it works. Tomorrow I'll show you how I get the right answers for training when an order has fifty-two of them.

It's the bit **before** the search that interests me. I might use a Bloom filter before an expensive index lookup because sometimes a cheap operation saves me doing the expensive one. Here the useful shortcut is a successful proposal. A Bloom filter can give me a definite negative. My model can be spectacularly wrong in either direction. Only the geometry check lets me stop.

> **What is PyTorch?**
>
> [PyTorch](https://pytorch.org/) is an open-source framework for building, training and running machine learning models. I write a function containing adjustable numbers, give it examples and measure its mistakes. PyTorch works out how those numbers affect the error. An optimiser changes them. That's **training**.
>
> Calling the resulting function on an order it hasn't seen before is **inference**. Our model can produce exactly the same scores every time we call it and still make a lousy guess.

## Could I teach it more cheaply than I could write it?

I can write `Overlaps`. I know the rule. Where I come unstuck is writing `WhichBoxFirst`. Largest first sounds reasonable. What if I've got two long thin boxes, a cube and something that only fits lying down? How many exceptions am I prepared to maintain when the catalogue changes?

I could spend a week improving my rules. I could also let the existing code try lots of arrangements overnight, keep a record of what worked and train a function to imitate the useful choices. If the warehouse already records successful layouts I've got another source of examples, although I won't know which alternatives would have worked.

This is where the [Relevance](/blog/show-me-what-you-got-streaming-recommendations) and [Packing](/blog/packing-algorithms-in-csharp-part-4) ideas meet. Relevance asks which candidate deserves a look first. Packing can tell me whether it works. I'm trying a trained model in the first job and keeping the existing checks in the second.

That's the bet. We might save the work of designing a clever search strategy. We still have to pay for examples, training, deployment and checking the answers. I'll count attempts and time the whole operation in C#. I can't get a figure for a week of development out of a stopwatch on my laptop.

| What have I got? | Where I'd start |
|---|---|
| Exactly the same order keeps coming in | Cache the verified layout with the dimensions and rules that produced it. |
| A handful of orders a day | Try a sensible fixed sequence and measure it. |
| A ready-trained model that solves my problem | Load it with ONNX Runtime in C#. |
| A table of measurements and one outcome per row | Try a simple regression or an ML.NET classifier. |
| Thousands of different combinations, several right answers per shipment and a cheap way to check each one | Try learning which candidates deserve a look first. That's our experiment. |

Why use PyTorch for that last one? I'd like to change how we represent a product, what we count as a mistake and which parts of the network we're allowed to retrain. I'd also like to see what changed afterwards. ONNX is how I'll get the resulting calculation into .NET. [ONNX Runtime](https://onnxruntime.ai/docs/get-started/with-csharp.html) can execute it there without installing Python.

We'll meet embeddings, ranking and fine-tuning along the way. If you've ever wondered what a model learns about a word, we'll be able to print every number ours learnt about a cube. We can even watch it forget something.

<details>
<summary>PyTorch for .NET Developers · All seven articles</summary>

- **1. C# Can Check a Packing Plan. Can a Model Learn to Pick One?**
- [2. Five Toys, 120 Packing Orders. Can I Pick One by Volume?](/blog/pytorch-for-dotnet-developers-classification)
- [3. Learning to Pack Toys From Product IDs and Past Mistakes](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. How a Hidden Layer Finds the One Packing Order That Works](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Crate Drop. Beat My Neural Network at a 3D Falling Block Game](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## Try the finished thing first

[Download the .NET application (ZIP)](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-dotnet.zip). Unzip it and run the following with the .NET 10 SDK. The first restore needs access to NuGet.

```bash
dotnet run -c Release --urls http://127.0.0.1:5179
```

In another terminal try Dee’s order of a jigsaw, cards, marbles, a puzzle cube and a toy farmyard so I don't spoil the puzzle.

```bash
curl -H 'Content-Type: application/json' -d '{"items":["Jigsaw","Cards","Marbles","Puzzle cube","Farmyard"],"upright":false}' http://127.0.0.1:5179/pack
```

In PowerShell use `Invoke-RestMethod -Method Post -Uri http://127.0.0.1:5179/pack -ContentType application/json -Body '{"items":["Jigsaw","Cards","Marbles","Puzzle cube","Farmyard"],"upright":false}'`.

Look at `proposal`, `attempts` and `winner`. I suggested starting with the puzzle cube and the cards. It took four attempts. Starting with the marbles and the cube worked. Congratulations, you've just caught my AI getting the answer wrong.

## Where's the line that changes the next answer?

[Download the packing lab (ZIP)](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-lab.zip). This includes the same .NET app, the data, the Python files and the C# that generated the examples. Use Python 3.11 on the CPU. No GPU or API key required.

```bash
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements.txt
python step.py
```

On Windows use `py -3.11 -m venv .venv` and `.\.venv\Scripts\Activate.ps1` in PowerShell for the first two lines.

Before trying to choose between 120 plans I'd like to answer something considerably easier. If I always put the products in catalogue order, how many shipments will I pack on my first attempt?

Take the first twenty training shipments. I guessed half. The packer managed **two**. Here's the whole of `step.py`.

```python
import torch
from train import load

first = load().labels[:20, 0]
orders = torch.tensor(float(len(first)))
actual = first.sum()
rate = torch.tensor(0.5, requires_grad=True)
optimiser = torch.optim.SGD([rate], lr=0.001)
for _ in range(5):
    optimiser.zero_grad()
    prediction = rate * orders
    loss = (prediction - actual) ** 2
    loss.backward()
    print(rate.item(), prediction.item(), loss.item(), rate.grad.item())
    optimiser.step()
```

`load().labels` is a rectangular table. Each row is a shipment, each column a plan. A one means the packer succeeded. `[:20, 0]` takes the first twenty rows of column zero. Here's roughly what I mean in C#.

```csharp
var first = Enumerable.Range(0, 20).Select(i => labels[i, 0]).ToArray();
var orders = first.Length;
var actual = first.Sum();
```

A **tensor** holds numbers. We've just used a two-dimensional table, a one-dimensional column and a value with no axes at all. I can ask each for its `shape`. The last one is a scalar, rather like a single `float`.

`torch.tensor(0.5, requires_grad=True)` is my guess. The named argument is like `requiresGrad: true` in C#. I'm asking PyTorch to remember how the result depends on this particular number.

The square brackets in `SGD([rate], lr=0.001)` make a list of parameters. Think `new[] { rate }`. SGD stands for stochastic gradient descent. For now it has exactly one number to look after. `lr` is the learning rate.

Python uses indentation to delimit the loop. `range(5)` gives me 0 through 4. And please don't translate `** 2` into `^ 2` in C#. That's exclusive OR. I'd write `error * error`.

| Rate | Predicted successes | Squared error | Gradient |
|---:|---:|---:|---:|
| 0.5 | 10 | 64 | 320 |
| 0.18 | 3.6 | 2.56 | 64 |
| 0.116 | 2.32 | 0.1024 | 12.8 |

We call the number we'd like to minimise the **loss**. On the first go I'm eight shipments out. Eight squared gives me 64. How did I get from there to 0.18?

## How does a gradient tell me which way to turn the knob?

Suppose I tell you the loss is four. Did I predict four successes or none? Both are two out. I'd like to know which direction to move.

> A **gradient** tells me how sensitive the loss is to a small change in each adjustable number. With one parameter it's the slope of a curve.

Here's how I'd check it in C#.

```csharp
static double Loss(double rate) => Math.Pow(20 * rate - 2, 2);
const double delta = 0.001;
var slope = (Loss(0.5 + delta) - Loss(0.5 - delta)) / (2 * delta);
Console.WriteLine(slope); // about 320
```

I've nudged the rate in each direction and divided the change in loss by the distance between my guesses. Try it at 0.1. The slope there is zero.

For a million weights that would be an awful lot of function calls. PyTorch records the operations as I do them. Its automatic differentiation machinery, **autograd**, works backwards from one scalar loss to all the weights.

```boba
model "Where did 320 come from?"
rate:Parameter "Rate" {"shape":"0.5","gradient":320}
count:Input "Shipments" {"shape":"20"}
estimate:Operation "Multiply" {"shape":"10","gradient":16}
actual:Input "Actual" {"shape":"2"}
error:Operation "Subtract" {"shape":"8","gradient":16}
loss:Operation "Loss" {"shape":"64","gradient":1}
rate --> estimate : multiply
count --> estimate : multiply
estimate --> error : subtract
actual --> error : subtract
error --> loss : square
plot dag "First pass" {"direction":"inputs"}
display {"view":"First pass","focus":"loss"}
```

Select **Loss** and trace its inputs. Change **Show** to **Gradients** and work backwards. Squaring the error gives me a slope of twice eight, or sixteen. Subtracting a constant passes that through. Moving the rate by one moves the prediction by twenty. Multiply sixteen by twenty and there's my 320. That's the chain rule.

`loss.backward()` puts 320 in `rate.grad`. At this point the rate is still 0.5. It's `optimiser.step()` that does this.

```csharp
rate -= 0.001f * 320f;
```

There's the line I was looking for.

## What happens if I'm impatient?

```boba
model "Two successes in twenty shipments"
small:Step "Converge" {"lr":0.001}
edge:Step "Oscillate" {"lr":0.0025}
large:Step "Diverge" {"lr":0.003}
plot quadratic "Squared error" {"minimum":0.1,"scale":400,"start":0.5}
display {"view":"Squared error"}
```

Wind **Update** back to zero. Step through the first three guesses. Now pick 0.0025. My first update takes me from 0.5 to −0.3. My second takes me straight back. I've invented a negative success rate. I gave the optimiser a float and never told it about probabilities.

For this example the loss is `400 * (rate - 0.1) ** 2`. Each step multiplies my signed distance from the bottom by `1 - 800 * lr`. At 0.0025 that's −1. Any larger and I get further away with every update.

Try commenting out `zero_grad()`. Gradients accumulate. The second gradient will be 384 because I've still got the first 320 lying around. There are good reasons to accumulate gradients across batches. This isn't one of them.

## I've trained a division

I could have written `2f / 20`. It gets worse. Across all 6,000 training shipments, catalogue order worked 1,592 times. That's 26.5%. On the next thousand orders I held back for validation it worked 270 times. My ten per cent fitted those first twenty beautifully.

There are two different problems here. Did the optimiser find the best answer for the examples I gave it? And were those twenty examples any use for predicting the next order?

I can answer both because I've got a working packer. Now I'd like a function that takes the contents of **this** shipment and tells me which of the 120 columns to try. That's considerably harder to write as a division.

Next up is [Five Toys, 120 Packing Orders. Can I Pick One by Volume?](/blog/pytorch-for-dotnet-developers-classification).
