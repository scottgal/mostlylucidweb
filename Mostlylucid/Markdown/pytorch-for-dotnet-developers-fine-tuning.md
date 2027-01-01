# PyTorch for .NET Developers (Part 5) - Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. I’ve repeated the replay experiment with a control for the number of new orders.*

<hidden/>

<datetime class="hidden">2027-01-05T16:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, Packing, ONNX -->

**THIS WAY UP.**

Three words on the side of a box and I've just lost the only way my C# packer could get Maya's five toys into one crate. [I'd only just taught a neural network to find it.](/blog/pytorch-for-dotnet-developers-custom-networks)

The jigsaw had to lie flat across the puzzle cube and the dominoes. The train set had to stand four units high. Our new supplier wants every product to keep its catalogue height. I can still turn a box round on the floor. I can't tip it over.

I've run the C# placer again. All 120 sequences fail for Maya under that rule. There is nothing I can do to my neural network to make one of those answers right.

I've got a warehouse full of the old stock as well. If I fine-tune the model on the new boxes, will it still know what to do with the old ones?

First though, could I have saved myself all 120 attempts?

<details>
<summary>PyTorch for .NET Developers · All seven articles</summary>

- [1. C# Can Check a Packing Plan. Can a Model Learn to Pick One?](/blog/pytorch-for-dotnet-developers)
- [2. Five Toys, 120 Packing Orders. Can I Pick One by Volume?](/blog/pytorch-for-dotnet-developers-classification)
- [3. Learning to Pack Toys From Product IDs and Past Mistakes](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. How a Hidden Layer Finds the One Packing Order That Works](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Crate Drop. Beat My Neural Network at a 3D Falling Block Game](/blog/pytorch-for-dotnet-developers-playing-tetris)
- **5. Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?**
- [6. I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## How much floor do I need?

```boba
model "Same toys, same sequence, different rule"
display {"view":"Packing bench"}
jigsaw:Toy "Jigsaw" {"w":1,"d":4,"h":3}
dominoes:Toy "Dominoes" {"w":2,"d":3,"h":3}
cube:Toy "Puzzle cube" {"w":3,"d":3,"h":3}
train:Toy "Train set" {"w":3,"d":4,"h":3}
tower:Toy "Dice tower" {"w":2,"d":2,"h":4}
plot packing "Packing bench" {"width":6,"depth":5,"height":4,"order":"cube tower train dominoes jigsaw","compare":"cube tower train dominoes jigsaw","compareUpright":true,"left":"Free rotation","right":"Upright","mode":"2d"}
```

Look at the train set in the left tote. At **Z = 0** it takes up nine squares. Switch to **Z = 3** and it's still there. I stood it on end. On the right I need twelve squares for it and the placer has already given up.

That rules out one sequence. How do I know the other 119 will fail?

| Upright toy | Floor squares | Height |
|---|---:|---:|
| Jigsaw | 1 × 4 = 4 | 3 |
| Dominoes | 2 × 3 = 6 | 3 |
| Puzzle cube | 3 × 3 = 9 | 3 |
| Train set | 3 × 4 = 12 | 3 |
| Dice tower | 2 × 2 = 4 | 4 |
| **Total** | **35** | |

Imagine two boxes sharing even one square when you look down from above. One has to go over the other. The shortest pair would need six units of height. I've got four.

So every one of those 35 squares has to be different. The floor has **6 × 5 = 30**. You can spend all afternoon moving the boxes about by hand if you like. You're five squares short.

Remember my lovely passing unit test? I've still got eleven cubic units to spare.

What about everybody else?

## Which way up is a train set?

This is the filter on orientations in `Warehouse.cs`.

```csharp
BoxGeometry.Orientations(p)
    .Where(s => !upright || s.Height == p.Height)
```

I apply it when generating examples, when trying a proposal and when checking the finished layout. If a customer marks an order upright, compliance doesn't depend on whether a model has seen the label before.

From the original thousand validation orders, 780 had a working sequence. Now 387 do. My [Part 4 network](/blog/pytorch-for-dotnet-developers-custom-networks) still picks a working sequence first on 232 of those thousand. How much can I recover with **512** examples of the new rule?

[Download the packing lab (ZIP)](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-lab.zip). In the [Part 2 environment](/blog/pytorch-for-dotnet-developers-classification) run `python train.py` and then `python compare.py`. The first script saves `base.pt` before trying the upgrade. The second repeats the experiment with five initialisations.

## What am I buying with a checkpoint?

```python
import torch
from train import Ranker, load, adapt, measure, ranks

base = Ranker()
base.load_state_dict(torch.load("base.pt", weights_only=True))
base.eval()
print(list(base.state_dict()))
```

You'll see the toy lookup table and both sets of weights and biases. You've got the numbers the optimiser learnt. You still need the Python class to describe the operations, the catalogue to interpret the IDs and the list of permutations to interpret the scores.

There's a little trap here. I made room for the upright flag in the original 43 inputs. Every original training example supplied zero. Multiply a weight by zero and the answer tells you very little about whether that's the right weight. The new rule fits the method signature perfectly. I haven't taught the network what to do with it.

**Fine-tuning** means starting from learnt weights and continuing training on another set of examples. The [PyTorch transfer learning tutorial](https://docs.pytorch.org/tutorials/beginner/transfer_learning_tutorial.html) does this with images. I can do exactly the same experiment here and print what happened to one particular customer's order.

## Which numbers do I let it change?

```python
from copy import deepcopy

model = deepcopy(base)
model.lookup.requires_grad_(False)
print(sum(p.numel() for p in model.parameters() if p.requires_grad))
```

I get 10,616. `deepcopy` gives me an independent model so I can go back to the original after making a complete mess of this one. `numel()` counts individual values. Read the expression as `parameters.Where(p => p.RequiresGrad).Sum(p => p.ElementCount)`.

`eval()` affects how layers such as dropout behave. To freeze the embedding I used `requires_grad_(False)`. The trailing underscore is a PyTorch convention for changing something in place. I do that before creating the optimiser.

| Experiment | Adjustable values | Examples per update |
|---|---:|---|
| Keep the original | 0 | None |
| Start from scratch | 10,808 | 512 upright |
| Freeze the toy table | 10,616 | 512 upright |
| Update everything | 10,808 | 512 upright |
| Replay old examples | 10,808 | 256 original and 256 upright |

“Freeze the table” sounds like a substantial saving. I froze less than two per cent of the model. It's an experiment in retaining what the model knew about the toys.

Each training run gets 60 Adam updates at 0.01. I use the same validation shipments in both orientations. Replay gets fewer distinct new examples to keep the work per step the same. I'll come back to that when we've seen what happened to Finn.

## Finn didn't change his order

Finn wants a yo-yo, dominoes, a rocket, a doll and a puzzle cube. His order is still allowed to rotate freely. We used to start with the doll and the cube. That worked.

Now I train every parameter on upright orders. What happens when I put Finn's original order back through the model?

```boba
model "What changed on the original orders?"
display {"view":"Scores","focus":"o3","seconds":1,"labels":false}
o3:Order "Finn" {"Fit":-0.884,"Miss":-2.286,"Gap":1.402,"Pick":95}
o294:Order "Maya" {"Fit":-1.013,"Miss":-2.096,"Gap":1.082,"Pick":71}
o0:Order "Alfie" {"Fit":-3.901,"Miss":-2.414,"Gap":-1.488,"Pick":44}
o1:Order "Amy" {"Fit":-0.713,"Miss":-0.818,"Gap":0.105,"Pick":38}
o2:Order "Ben" {"Fit":5.794,"Miss":2.527,"Gap":3.266,"Pick":64}
o4:Order "Cara" {"Fit":2.611,"Miss":1.393,"Gap":1.217,"Pick":87}
o5:Order "Beth" {"Fit":-2.818,"Miss":-0.479,"Gap":-2.339,"Pick":83}
o6:Order "Cam" {"Fit":1.585,"Miss":1.067,"Gap":0.518,"Pick":113}
o8:Order "Dan" {"Fit":-1.197,"Miss":-1.082,"Gap":-0.115,"Pick":55}
o9:Order "Dina" {"Fit":2.068,"Miss":2.588,"Gap":-0.52,"Pick":8}
o11:Order "Eve" {"Fit":3.851,"Miss":3.129,"Gap":0.722,"Pick":111}
o12:Order "Flo" {"Fit":-0.187,"Miss":-0.451,"Gap":0.263,"Pick":113}
o13:Order "Fred" {"Fit":0.932,"Miss":0.558,"Gap":0.374,"Pick":83}
o14:Order "Gloria" {"Fit":5.036,"Miss":1.709,"Gap":3.328,"Pick":112}
o18:Order "Isla" {"Fit":5.123,"Miss":1.549,"Gap":3.574,"Pick":119}
o20:Order "Jay" {"Fit":2.225,"Miss":0.514,"Gap":1.711,"Pick":77}
o21:Order "Jin" {"Fit":6.338,"Miss":2.224,"Gap":4.114,"Pick":113}
o22:Order "Jen" {"Fit":3.556,"Miss":1.386,"Gap":2.169,"Pick":33}
o23:Order "Jess" {"Fit":0.442,"Miss":0.179,"Gap":0.263,"Pick":45}
o25:Order "Kim" {"Fit":-0.899,"Miss":-1.284,"Gap":0.386,"Pick":36}
view * "Scores" Fit Miss Gap
view * "Choice" Fit Miss Pick
at 2026-12-31T13:30:21.133+00:00
caption "Update 0 · Negative gap means a failed plan wins"
at 2026-12-31T13:30:21.134+00:00
caption "Update 1 · Negative gap means a failed plan wins"
o3 {"Fit":-3.885,"Miss":-5.28,"Gap":1.396,"Pick":95}
o294 {"Fit":-3.037,"Miss":-4.079,"Gap":1.043,"Pick":71}
o0 {"Fit":-5.415,"Miss":-3.768,"Gap":-1.647,"Pick":44}
o1 {"Fit":-2.115,"Miss":-2.085,"Gap":-0.031,"Pick":55}
o2 {"Fit":3.66,"Miss":0.271,"Gap":3.389,"Pick":64}
o4 {"Fit":-0.249,"Miss":-1.368,"Gap":1.119,"Pick":87}
o5 {"Fit":-5.429,"Miss":-3.377,"Gap":-2.052,"Pick":83}
o6 {"Fit":-1.907,"Miss":-2.298,"Gap":0.391,"Pick":89}
o8 {"Fit":-2.794,"Miss":-2.43,"Gap":-0.364,"Pick":55}
o9 {"Fit":-0.678,"Miss":0.001,"Gap":-0.679,"Pick":8}
o11 {"Fit":1.864,"Miss":1.223,"Gap":0.641,"Pick":111}
o12 {"Fit":-3.47,"Miss":-3.809,"Gap":0.338,"Pick":113}
o13 {"Fit":-0.867,"Miss":-1.251,"Gap":0.384,"Pick":83}
o14 {"Fit":3.068,"Miss":-0.563,"Gap":3.631,"Pick":112}
o18 {"Fit":0.475,"Miss":-3.229,"Gap":3.704,"Pick":119}
o20 {"Fit":0.056,"Miss":-1.817,"Gap":1.873,"Pick":77}
o21 {"Fit":3.213,"Miss":-0.632,"Gap":3.846,"Pick":113}
o22 {"Fit":1.59,"Miss":-0.969,"Gap":2.56,"Pick":105}
o23 {"Fit":-2.431,"Miss":-2.984,"Gap":0.552,"Pick":45}
o25 {"Fit":-3.212,"Miss":-3.734,"Gap":0.523,"Pick":36}
at 2026-12-31T13:30:21.136+00:00
caption "Update 5 · Negative gap means a failed plan wins"
o3 {"Fit":-3.776,"Miss":-4.796,"Gap":1.02,"Pick":95}
o294 {"Fit":-4.641,"Miss":-5.462,"Gap":0.821,"Pick":71}
o0 {"Fit":-6.307,"Miss":-3.721,"Gap":-2.586,"Pick":44}
o1 {"Fit":-1.052,"Miss":-1.319,"Gap":0.267,"Pick":62}
o2 {"Fit":3.096,"Miss":-0.15,"Gap":3.246,"Pick":64}
o4 {"Fit":1.772,"Miss":1.081,"Gap":0.691,"Pick":87}
o5 {"Fit":-1.657,"Miss":-0.449,"Gap":-1.209,"Pick":83}
o6 {"Fit":2.141,"Miss":1.667,"Gap":0.474,"Pick":89}
o8 {"Fit":-2.025,"Miss":-1.715,"Gap":-0.31,"Pick":68}
o9 {"Fit":-3.013,"Miss":-2.142,"Gap":-0.871,"Pick":8}
o11 {"Fit":0.244,"Miss":-0.672,"Gap":0.917,"Pick":111}
o12 {"Fit":-1.694,"Miss":-1.963,"Gap":0.269,"Pick":113}
o13 {"Fit":1.518,"Miss":1.249,"Gap":0.269,"Pick":83}
o14 {"Fit":4.443,"Miss":1.234,"Gap":3.209,"Pick":112}
o18 {"Fit":-1.746,"Miss":-5.071,"Gap":3.325,"Pick":119}
o20 {"Fit":2.116,"Miss":0.9,"Gap":1.216,"Pick":77}
o21 {"Fit":7.967,"Miss":4.189,"Gap":3.778,"Pick":113}
o22 {"Fit":4.458,"Miss":2.645,"Gap":1.812,"Pick":99}
o23 {"Fit":-0.813,"Miss":-1.364,"Gap":0.551,"Pick":45}
o25 {"Fit":-1.829,"Miss":-2.196,"Gap":0.367,"Pick":36}
at 2026-12-31T13:30:21.138+00:00
caption "Update 10 · Negative gap means a failed plan wins"
o3 {"Fit":-5.375,"Miss":-5.415,"Gap":0.04,"Pick":95}
o294 {"Fit":-4.42,"Miss":-5.32,"Gap":0.901,"Pick":71}
o0 {"Fit":-6.266,"Miss":-3.284,"Gap":-2.982,"Pick":44}
o1 {"Fit":-2.673,"Miss":-2.999,"Gap":0.325,"Pick":24}
o2 {"Fit":1.656,"Miss":-2.265,"Gap":3.921,"Pick":64}
o4 {"Fit":-0.592,"Miss":-0.994,"Gap":0.403,"Pick":26}
o5 {"Fit":-2.862,"Miss":-2.094,"Gap":-0.769,"Pick":79}
o6 {"Fit":-1.364,"Miss":-1.811,"Gap":0.447,"Pick":89}
o8 {"Fit":-2.802,"Miss":-2.201,"Gap":-0.601,"Pick":68}
o9 {"Fit":-2.411,"Miss":-1.731,"Gap":-0.68,"Pick":8}
o11 {"Fit":0.128,"Miss":-0.997,"Gap":1.125,"Pick":111}
o12 {"Fit":-3.009,"Miss":-3.118,"Gap":0.108,"Pick":113}
o13 {"Fit":-1.193,"Miss":-1.46,"Gap":0.266,"Pick":83}
o14 {"Fit":3.096,"Miss":-0.25,"Gap":3.346,"Pick":112}
o18 {"Fit":-3.526,"Miss":-6.226,"Gap":2.7,"Pick":119}
o20 {"Fit":-0.123,"Miss":-1.076,"Gap":0.952,"Pick":77}
o21 {"Fit":5.687,"Miss":2.144,"Gap":3.542,"Pick":113}
o22 {"Fit":2.541,"Miss":0.411,"Gap":2.13,"Pick":105}
o23 {"Fit":-1.806,"Miss":-2.604,"Gap":0.798,"Pick":44}
o25 {"Fit":-1.892,"Miss":-2.092,"Gap":0.201,"Pick":78}
at 2026-12-31T13:30:21.143+00:00
caption "Update 20 · Negative gap means a failed plan wins"
o3 {"Fit":-5.313,"Miss":-5.214,"Gap":-0.1,"Pick":69}
o294 {"Fit":-5.805,"Miss":-6.852,"Gap":1.047,"Pick":71}
o0 {"Fit":-7.39,"Miss":-4.546,"Gap":-2.844,"Pick":44}
o1 {"Fit":-2.318,"Miss":-3.096,"Gap":0.777,"Pick":62}
o2 {"Fit":3.629,"Miss":-1.408,"Gap":5.037,"Pick":64}
o4 {"Fit":-0.48,"Miss":-0.552,"Gap":0.072,"Pick":31}
o5 {"Fit":-2.768,"Miss":-1.834,"Gap":-0.934,"Pick":77}
o6 {"Fit":-0.904,"Miss":-1.184,"Gap":0.279,"Pick":89}
o8 {"Fit":-2.381,"Miss":-1.976,"Gap":-0.405,"Pick":72}
o9 {"Fit":-2.678,"Miss":-2.93,"Gap":0.252,"Pick":95}
o11 {"Fit":-1.443,"Miss":-2.149,"Gap":0.706,"Pick":111}
o12 {"Fit":-4.424,"Miss":-4.327,"Gap":-0.097,"Pick":95}
o13 {"Fit":-0.653,"Miss":-1.199,"Gap":0.546,"Pick":83}
o14 {"Fit":3.56,"Miss":-0.167,"Gap":3.727,"Pick":112}
o18 {"Fit":-2.377,"Miss":-5.751,"Gap":3.374,"Pick":95}
o20 {"Fit":1.293,"Miss":0.396,"Gap":0.897,"Pick":41}
o21 {"Fit":5.911,"Miss":2.441,"Gap":3.47,"Pick":119}
o22 {"Fit":1.916,"Miss":-0.59,"Gap":2.506,"Pick":105}
o23 {"Fit":-1.251,"Miss":-1.624,"Gap":0.373,"Pick":44}
o25 {"Fit":-2.931,"Miss":-2.787,"Gap":-0.144,"Pick":50}
at 2026-12-31T13:30:21.152+00:00
caption "Update 40 · Negative gap means a failed plan wins"
o3 {"Fit":-4.423,"Miss":-4.596,"Gap":0.174,"Pick":95}
o294 {"Fit":-6.098,"Miss":-5.366,"Gap":-0.732,"Pick":87}
o0 {"Fit":-9.043,"Miss":-5.936,"Gap":-3.107,"Pick":28}
o1 {"Fit":-1.924,"Miss":-2.667,"Gap":0.743,"Pick":42}
o2 {"Fit":4.654,"Miss":0.252,"Gap":4.402,"Pick":64}
o4 {"Fit":-1.113,"Miss":-0.857,"Gap":-0.256,"Pick":63}
o5 {"Fit":-2.489,"Miss":-1.54,"Gap":-0.95,"Pick":76}
o6 {"Fit":0.183,"Miss":0.12,"Gap":0.063,"Pick":89}
o8 {"Fit":-1.844,"Miss":-1.188,"Gap":-0.656,"Pick":72}
o9 {"Fit":-2.086,"Miss":-3.511,"Gap":1.425,"Pick":69}
o11 {"Fit":-2.296,"Miss":-2.82,"Gap":0.524,"Pick":10}
o12 {"Fit":-4.433,"Miss":-3.575,"Gap":-0.858,"Pick":95}
o13 {"Fit":-0.48,"Miss":-1.011,"Gap":0.531,"Pick":83}
o14 {"Fit":3.759,"Miss":-0.543,"Gap":4.303,"Pick":109}
o18 {"Fit":-1.962,"Miss":-6.407,"Gap":4.445,"Pick":95}
o20 {"Fit":2.182,"Miss":0.225,"Gap":1.957,"Pick":100}
o21 {"Fit":6.468,"Miss":2.947,"Gap":3.522,"Pick":111}
o22 {"Fit":2.635,"Miss":-0.381,"Gap":3.016,"Pick":109}
o23 {"Fit":-0.824,"Miss":-0.624,"Gap":-0.2,"Pick":41}
o25 {"Fit":-3.005,"Miss":-2.543,"Gap":-0.462,"Pick":50}
at 2026-12-31T13:30:21.160+00:00
caption "Update 60 · Negative gap means a failed plan wins"
o3 {"Fit":-4.344,"Miss":-4.032,"Gap":-0.312,"Pick":29}
o294 {"Fit":-6.449,"Miss":-4.942,"Gap":-1.507,"Pick":87}
o0 {"Fit":-10.984,"Miss":-6.282,"Gap":-4.703,"Pick":46}
o1 {"Fit":-1.748,"Miss":-2.362,"Gap":0.614,"Pick":42}
o2 {"Fit":5.813,"Miss":1.693,"Gap":4.121,"Pick":64}
o4 {"Fit":-0.958,"Miss":-0.637,"Gap":-0.321,"Pick":54}
o5 {"Fit":-2.881,"Miss":-1.51,"Gap":-1.371,"Pick":92}
o6 {"Fit":1.004,"Miss":0.97,"Gap":0.034,"Pick":89}
o8 {"Fit":-1.218,"Miss":-1.055,"Gap":-0.163,"Pick":72}
o9 {"Fit":-1.93,"Miss":-3.696,"Gap":1.766,"Pick":28}
o11 {"Fit":-2.75,"Miss":-2.605,"Gap":-0.145,"Pick":20}
o12 {"Fit":-4.082,"Miss":-3.27,"Gap":-0.813,"Pick":95}
o13 {"Fit":-0.139,"Miss":-0.482,"Gap":0.342,"Pick":40}
o14 {"Fit":3.453,"Miss":-1.033,"Gap":4.485,"Pick":112}
o18 {"Fit":-1.71,"Miss":-6.48,"Gap":4.77,"Pick":95}
o20 {"Fit":2.972,"Miss":0.776,"Gap":2.196,"Pick":107}
o21 {"Fit":7.08,"Miss":3.063,"Gap":4.017,"Pick":44}
o22 {"Fit":3.197,"Miss":-0.519,"Gap":3.716,"Pick":109}
o23 {"Fit":-0.7,"Miss":-0.539,"Gap":-0.161,"Pick":41}
o25 {"Fit":-2.53,"Miss":-2.291,"Gap":-0.239,"Pick":65}
```

Press **Play**. The points are twenty original validation orders with both successful and unsuccessful sequences. For each one I took the largest score among the sequences the packer completed, `Fit`, and the largest among the ones that failed, `Miss`. The gap is `Fit - Miss`. I can calculate that because I've tried all the alternatives offline.

| Update | Finn's gap | First two toys | Worked? |
|---:|---:|---|---|
| 0 | 1.402 | Doll, puzzle cube | Yes |
| 10 | 0.040 | Doll, puzzle cube | Yes |
| 20 | −0.100 | Rocket, puzzle cube | No |
| 40 | 0.174 | Doll, puzzle cube | Yes |
| 60 | −0.312 | Dominoes, yo-yo | No |

It got worse, recovered and got worse again. If I'd saved the weights at update 40 I'd have told you Finn was fine. The trail connects recorded checkpoints. I don't know on which intervening update he first lost his working suggestion.

Performance on a previously learnt task can deteriorate when we train on another. You'll encounter the term **catastrophic forgetting**. Finn probably has his own name for it.

## Was I just lucky with the starting weights?

```python
old = load("validation")
new = load("validation", upright=True)
candidate = adapt(base, "head")
for sample in (old, new):
    print(measure(sample, ranks(candidate, sample)))
```

With seed 7 I get 461 original first hits and 263 upright. Here are the means and ranges for seeds 7 to 11. Each column is out of 1,000. I'm repeating the training on the same data, so the range measures sensitivity to initialisation.

| Strategy | Original | Upright |
|---|---:|---:|
| No update | 620 (609–629) | 242.8 (232–250) |
| Scratch | 456.8 (440–491) | 247.6 (237–270) |
| Frozen table | 495.4 (461–525) | 265 (260–276) |
| Update everything | 496.2 (473–517) | 267.4 (259–281) |
| Replay | 554.8 (541–563) | 248.2 (245–251) |

Fine-tuning all the weights gained about 25 upright first hits over leaving things alone. Replace the old model with that version and I'd lose about 124 original first hits. How much of my business is upright?

Replay helped the old orders but I gave up much of the improvement on the new ones. And across five seeds I wouldn't make much of the difference between 265 and 267.4.

### Was replay getting the credit for seeing fewer new orders?

I took the same 256 upright orders replay saw. Where I'd put 256 original orders in the batch, I put a second copy of the upright ones instead. Same starting weights, 512 rows, 60 updates. Here's the extra run to put inside the seed loop in `compare.py`, after training `base`.

```python
from copy import deepcopy
from train import Orders, fit

half = load("train", upright=True).take(slice(256))
twice = Orders(*(torch.cat([column, column]) for column in half))
control = fit(deepcopy(base), twice, 60, 0.01)
print(seed, *(measure(d, ranks(control, d))[0] for d in (old, new)))
```

`Orders` holds three tensors. I'm doubling each along its batch axis. The star unpacks the results into the constructor, just as if I'd written `Orders(ids, context, labels)`. With the mean loss, duplicating every row gives the same average gradient as using those 256 examples once.

| What filled the other half of the batch? | Original first hits | Upright first hits |
|---|---:|---:|
| Same upright orders again | 491 (473–517) | 253.6 (229–272) |
| Original orders | 554.8 (541–563) | 248.2 (245–251) |

Replay kept more original first hits on **all five seeds**. On average I kept about 64 more and gave up about five upright hits. On one seed I actually gained upright hits too. If those were the only numbers I had, I'd be tempted to spend another afternoon fiddling with the mix.

Then I looked at the size of the files.

## What if I just keep both 45 KB models?

Keep both.

I know which rule applies before I run inference. I can route original orders to `packing.onnx` and upright ones to `upright.onnx`. For the new one I've taken the frozen-table run. It improved on scratch at the same update budget on average and lets me reuse the original product vectors unchanged. Both exported files are about 45 KB each.

With a large language model I might have strong reasons to share most of the weights. Here my two files together are smaller than quite a few of the pictures on this blog.

We'll take seed 7 for both, keep the original packer as our fallback and finally open the test set.

Next up is [I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?](/blog/pytorch-for-dotnet-developers-deployment).
