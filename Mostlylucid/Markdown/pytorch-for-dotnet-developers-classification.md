# PyTorch for .NET Developers (Part 2) - Five Toys, 120 Packing Orders. Can I Pick One by Volume?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. I’ve worked out the best possible first guess if all you know is volume and fill.*

<hidden/>

<datetime class="hidden">2027-01-02T13:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, Packing, ONNX -->

I've got five toys to pack into a single crate. That's 120 different orders I could hand them to my C# packer. [Last time](/blog/pytorch-for-dotnet-developers) I taught PyTorch to guess how often the catalogue order would work. That doesn't help me choose between the other 119.

Maya's train set is the biggest box on the bench. If you're the one emptying the tote every time I get this wrong, I can guess what you're thinking.

**Why don't you just put the big one in first?**

That's going in the benchmark. I've also got a distinctly low-tech way to learn from the warehouse. Count how often each of our 120 packing sequences worked last week. Try the most successful one first.

I'll give PyTorch two numbers, the volume of the toys and the fraction of the crate they'd fill. I want 120 scores back. Let's see if knowing how much space I need buys me anything over last week's list.

<details>
<summary>PyTorch for .NET Developers · All seven articles</summary>

- [1. C# Can Check a Packing Plan. Can a Model Learn to Pick One?](/blog/pytorch-for-dotnet-developers)
- **2. Five Toys, 120 Packing Orders. Can I Pick One by Volume?**
- [3. Learning to Pack Toys From Product IDs and Past Mistakes](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. How a Hidden Layer Finds the One Packing Order That Works](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Crate Drop. Beat My Neural Network at a 3D Falling Block Game](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## What would I ask a model for?

I want a suggestion before I start searching. Here's the C# interface I'd sketch on the whiteboard.

```csharp
public interface IPlanRanker
{
    float[] Score(int[] sortedProductIds, int tote, bool upright);
}
```

A plan is an order in which to place the five products. If I sort their catalogue IDs first I can refer to their positions as A, B, C, D and E. Plan zero means ABCDE. Plan 119 means EDCBA. The same numbers mean the same operations on every shipment. Two copies of one product can make different plans physically identical.

For Maya, ABCDE means jigsaw, dominoes, puzzle cube, train set, dice tower. Reading the same order backwards starts with the dice tower. The API looks up the names in `catalog.json` and sorts the IDs before it calls the model.

The model gives me a score for each plan. I'll try the highest first. I can check a guess with a few calls to `BoxGeometry.CanPlace`. Finding a good guess in the first place can take considerably longer.

If I'd seen this exact order before, I'd look for a saved layout. There are **98,280** ways to pick five products from 24 when repeats are allowed and basket order doesn't matter. Even that might be small enough to precompute. Add more products, variable quantities and changing dimensions and I'd do that sum again before allocating the cache.

## Get some answers out of C#

[Download the packing lab (ZIP)](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-lab.zip). If you've already got the [Part 1 environment](/blog/pytorch-for-dotnet-developers), keep using it. Otherwise unzip the project and run the following from its directory.

```bash
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements.txt
python train.py
```

On Windows use `py -3.11 -m venv .venv` and `.\.venv\Scripts\Activate.ps1`. The last command runs all three models we'll compare over the next few articles.

I've included `search.csv`. To recreate it with the .NET 10 SDK run `dotnet run -c Release -- generate`. That overwrites the file. The orders are synthetic. Every success bit comes from running the C# placer against those products.

`Warehouse.cs` defines 24 rectangular products. I use the smallest of four totes whose volume can accommodate the contents.

| Tote | Internal dimensions | Capacity |
|---|---|---:|
| 0 | 5 × 4 × 4 | 80 |
| 1 | 6 × 5 × 4 | 120 |
| 2 | 7 × 6 × 4 | 168 |
| 3 | 9 × 7 × 5 | 315 |

`Challenge.cs` gives each order a go in all 120 sequences. For each product I try integer positions in increasing Z, then Y, then X, with X changing fastest. At each position I try the allowed rotations in [mostlylucid.packing](https://github.com/scottgal/mostlylucid.packing)'s enumeration order. As soon as the product goes in I move on. I never move an earlier box within that attempt.

```csharp
var order = Challenge.Sequence(ids, p);
var layout = Warehouse.TryPack(order, tote, upright);
labels[p] = layout is null ? '0' : '1';
if (layout is not null)
    Warehouse.Verify(order, tote, upright, layout);
```

Verification checks the item dimensions, allowed orientation, bounds and overlaps again. There's no weight, load-bearing or stability model. If every attempt fails, another placer could still find a layout. We've exhausted **our 120 sequences for that tote**. A warehouse could then try a larger tote or a more expensive solver.

Each CSV row has the product IDs, their total volume, the chosen tote and 120 ones and zeroes. I generate the same order under two rotation rules. Leave `upright` at zero for now.

| Rows per rule | Job |
|---:|---|
| 6,000 training | Change the model weights and calculate the fixed priority list. |
| 1,000 validation | Try ideas, inspect mistakes and select a model. |
| 2,000 test | Measure the policies we settled on in Part 6. |

I split by sorted basket. I don't want Tuesday's five products turning up on Friday in a different order and congratulating myself on recognising them.

## Last week's winner

```python
from train import load, frequency, measure

history = load()
validation = load("validation")
fixed = frequency(history)
print(fixed[:5].tolist())
print(measure(validation, fixed))
```

`frequency` sums the columns of the label table and sorts their indices by decreasing count. In LINQ I'd start with `Enumerable.Range(0, 120).OrderByDescending(p => rows.Count(r => r.Success[p]))`. I keep the plan numbers because I'll need them to do the packing.

Plans 119, 95, 65, 89 and 113 come out on top. Plan 119 worked on 2,991 training orders. Apparently reading my catalogue backwards is a fairly respectable optimisation.

On the validation orders I packed **494 on my first attempt**. Trying the rest in frequency order gets me to 638 within five attempts. Eventually I manage 780. Including the 220 searches that run to the end, I make 30,748 attempts.

This is the number to beat if I care about the cost of searching. If I care about how often I avoid a second attempt, it's 494. Keep an eye on both.

### How am I counting attempts?

I found the Python in `measure` rather more alarming than the neural network.

```python
ordered = data.labels.gather(1, order.expand_as(data.labels))
found = ordered.any(1)
calls = torch.where(found, ordered.argmax(1) + 1, 120)
```

`expand_as` lets me use one fixed priority list for every shipment. With a model I can supply a different list on every row. `gather` reads the success bits in that order. If they start `[0, 0, 1]` I needed three attempts.

`argmax` gives me the **index** of the first largest value. Add one to turn it into a count. There's a particularly nasty little bug waiting for me if the whole row is zero. The first zero wins and I'd count a complete failure as a first-time success. Hence `any` and `where`.

Here's the same decision for one shipment in C#.

```csharp
var first = Array.FindIndex(priority, plan => success[plan]);
var attempts = first < 0 ? priority.Length : first + 1;
```

## Teach PyTorch to make a suggestion

For the first model I use two numbers. How much stuff have I got, and what fraction of the tote does it fill?

```python
volume = torch.tensor([int(r[7]) for r in rows])
tote = torch.tensor([int(r[8]) for r in rows])
context = torch.stack([volume / 100, volume / capacities[tote],
                       torch.full_like(volume, int(upright))], 1)
```

These lines are from `load` in `train.py`. `rows` holds the CSV rows for one split and one rotation rule. Read `[int(r[7]) for r in rows]` as `rows.Select(r => int.Parse(r[7])).ToArray()`. That's the volume column. `capacities[tote]` looks up a capacity for every row in one go.

`full_like` makes a column the same shape and type as `volume`, filled with zeroes for ordinary orders or ones for upright ones. `stack` puts the three columns side by side. Here's one row in C#.

```csharp
float[] Features(int volume, int tote, bool upright) =>
    [volume / 100f, volume / (float)capacities[tote], upright ? 1f : 0f];
```

`Volume` ignores the product IDs and the last column. I'll use them later.

```python
class Volume(nn.Module):
    def __init__(self):
        super().__init__()
        self.head = nn.Linear(2, 120)

    def forward(self, ids, context):
        return self.head(context[:, :2])
```

`self` does the job of `this`. `__init__` is where I construct the layers and `forward` runs when I call `model(ids, context)`. `super().__init__()` sets up the base module so PyTorch can find the parameters I assign to it.

Each of the 120 outputs gets two weights and a bias. That's 360 adjustable numbers. For one plan I'm doing `a * volume / 100 + b * fill + c`. It produces a raw score called a **logit**.

## What if more than one answer is right?

I'd normally reach for a classifier that picks one class. This time Jo's kite, flute, drum, toy farmyard and puppet have **52** right answers. Kit's kite, sketchbook, dominoes, drum and train set have none. I'd be teaching the model something quite peculiar if I awarded plan 5 a mark and penalised it for picking an equally good plan 12.

This is **multi-label classification**. For each plan, did it work? Each answer is a separate yes or no. The answers can be related. Two plans that differ only in the last two positions often get stuck in precisely the same place.

```python
opt = torch.optim.Adam(model.parameters(), lr=0.03)
loss_fn = nn.BCEWithLogitsLoss()
for step in range(180):
    opt.zero_grad()
    scores = model(data.ids, data.context)
    loss = loss_fn(scores, data.labels)
    loss.backward()
    opt.step()
```

`BCEWithLogitsLoss` combines a sigmoid with binary cross entropy. A sigmoid turns a raw score into a number between zero and one. Give a working plan a probability of 0.8 and the loss for that cell is about 0.22. Give it 0.2 and it's about 1.61. For a failed plan those costs reverse. PyTorch averages across the table.

Adam keeps some history of the gradients and scales the updates per parameter. The four lines that mattered in Part 1 are still there. I pass the raw scores to the loss. When I want to pick a winner I can sort the scores directly.

## Twelve orders, one prediction

```python
from train import train, ranks
model = train("volume")
print(measure(validation, ranks(model, validation)))
```

**476** on the first try. I've lost eighteen to a list I could have stuck on the wall. I get 653 within five and 30,409 attempts overall.

Here's what bothers me about those 476 successes. Take four of the twelve orders which come to 109 cubic units. They all go into the same size of tote.

| Shipment | Volume | Successful sequences | Does plan 71 work? |
|---|---:|---:|---|
| Jo | 109 | 52 | Yes |
| Maya | 109 | 1 | Yes |
| Kit | 109 | 0 | No |
| Dee | 109 | 2 | No |

Jo gives me 52 ways to get away with a guess. With Maya I've got precisely one. How would you tell the two apart if I passed you the same arguments both times?

I've plotted 84 validation shipments, including all twelve with volume 109. Start on **Shipments**. A, C and E are catalogue IDs at those positions. You can choose B and D as axes too. They're identifiers. Being one number away doesn't make two products similar.

```boba
model "Can volume tell the orders apart?"
display {"view":"Shipments","focus":"o294","labels":false}
o294:Fits "Maya" {"A":4,"B":10,"C":16,"D":17,"E":23,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":1,"Best":95,"Works71":1}
o309:Miss "Kit" {"A":3,"B":5,"C":10,"D":15,"E":17,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o84:Fits "Jo" {"A":3,"B":9,"C":15,"D":19,"E":20,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":52,"Best":95,"Works71":1}
o346:Fits "Dee" {"A":4,"B":7,"C":13,"D":16,"E":19,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":2,"Best":95,"Works71":0}
o130:Fits "Ellis" {"A":2,"B":9,"C":11,"D":15,"E":16,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":18,"Best":95,"Works71":0}
o215:Fits "Rose" {"A":4,"B":11,"C":14,"D":19,"E":20,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":14,"Best":95,"Works71":1}
o436:Miss "Jules" {"A":5,"B":6,"C":15,"D":17,"E":22,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o452:Fits "Lou" {"A":0,"B":5,"C":15,"D":19,"E":22,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":51,"Best":95,"Works71":1}
o474:Fits "Meg" {"A":4,"B":17,"C":17,"D":20,"E":23,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":4,"Best":95,"Works71":0}
o653:Fits "Adam" {"A":4,"B":18,"C":19,"D":20,"E":23,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":34,"Best":95,"Works71":1}
o732:Fits "Nina" {"A":5,"B":11,"C":14,"D":15,"E":23,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":43,"Best":95,"Works71":1}
o838:Miss "Ravi" {"A":5,"B":6,"C":10,"D":17,"E":18,"Volume":109,"Fill":0.908,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o0:Fits "Alfie" {"A":11,"B":14,"C":17,"D":23,"E":23,"Volume":116,"Fill":0.967,"Capacity":120,"Wins":4,"Best":95,"Works71":0}
o1:Fits "Amy" {"A":12,"B":14,"C":15,"D":20,"E":20,"Volume":102,"Fill":0.85,"Capacity":120,"Wins":32,"Best":119,"Works71":1}
o2:Fits "Ben" {"A":1,"B":1,"C":4,"D":10,"E":19,"Volume":82,"Fill":0.683,"Capacity":120,"Wins":90,"Best":89,"Works71":1}
o3:Fits "Finn" {"A":1,"B":10,"C":12,"D":14,"E":16,"Volume":105,"Fill":0.875,"Capacity":120,"Wins":6,"Best":95,"Works71":0}
o4:Fits "Cara" {"A":1,"B":9,"C":10,"D":18,"E":20,"Volume":85,"Fill":0.708,"Capacity":120,"Wins":71,"Best":89,"Works71":0}
o5:Fits "Beth" {"A":7,"B":9,"C":15,"D":17,"E":19,"Volume":138,"Fill":0.821,"Capacity":168,"Wins":2,"Best":119,"Works71":0}
o6:Fits "Cam" {"A":2,"B":3,"C":14,"D":18,"E":18,"Volume":106,"Fill":0.883,"Capacity":120,"Wins":34,"Best":95,"Works71":0}
o7:Miss "Cody" {"A":2,"B":2,"C":5,"D":14,"E":14,"Volume":79,"Fill":0.988,"Capacity":80,"Wins":0,"Best":95,"Works71":0}
o8:Fits "Dan" {"A":13,"B":14,"C":19,"D":20,"E":21,"Volume":107,"Fill":0.892,"Capacity":120,"Wins":17,"Best":95,"Works71":0}
o9:Fits "Dina" {"A":10,"B":11,"C":13,"D":21,"E":23,"Volume":92,"Fill":0.767,"Capacity":120,"Wins":58,"Best":89,"Works71":1}
o10:Fits "Ed" {"A":1,"B":2,"C":2,"D":8,"E":15,"Volume":68,"Fill":0.85,"Capacity":80,"Wins":120,"Best":119,"Works71":1}
o11:Fits "Eve" {"A":4,"B":14,"C":16,"D":21,"E":23,"Volume":95,"Fill":0.792,"Capacity":120,"Wins":36,"Best":89,"Works71":1}
o12:Fits "Flo" {"A":2,"B":7,"C":9,"D":10,"E":23,"Volume":74,"Fill":0.925,"Capacity":80,"Wins":6,"Best":95,"Works71":1}
o13:Fits "Fred" {"A":4,"B":6,"C":8,"D":9,"E":20,"Volume":65,"Fill":0.812,"Capacity":80,"Wins":24,"Best":113,"Works71":0}
o14:Fits "Gloria" {"A":0,"B":1,"C":10,"D":20,"E":22,"Volume":57,"Fill":0.712,"Capacity":80,"Wins":117,"Best":63,"Works71":1}
o15:Miss "Hal" {"A":0,"B":11,"C":12,"D":20,"E":20,"Volume":76,"Fill":0.95,"Capacity":80,"Wins":0,"Best":95,"Works71":0}
o16:Miss "Hugo" {"A":4,"B":8,"C":17,"D":18,"E":21,"Volume":112,"Fill":0.933,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o17:Fits "Ida" {"A":0,"B":1,"C":3,"D":3,"E":6,"Volume":38,"Fill":0.475,"Capacity":80,"Wins":120,"Best":63,"Works71":1}
o18:Fits "Isla" {"A":3,"B":5,"C":10,"D":10,"E":16,"Volume":88,"Fill":0.733,"Capacity":120,"Wins":40,"Best":89,"Works71":1}
o19:Miss "Ian" {"A":8,"B":9,"C":11,"D":12,"E":12,"Volume":120,"Fill":1.0,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o20:Fits "Jay" {"A":2,"B":2,"C":3,"D":9,"E":14,"Volume":70,"Fill":0.875,"Capacity":80,"Wins":102,"Best":95,"Works71":0}
o21:Fits "Jin" {"A":1,"B":6,"C":9,"D":14,"E":15,"Volume":88,"Fill":0.733,"Capacity":120,"Wins":119,"Best":89,"Works71":1}
o22:Fits "Jen" {"A":2,"B":3,"C":7,"D":7,"E":10,"Volume":60,"Fill":0.75,"Capacity":80,"Wins":116,"Best":63,"Works71":1}
o23:Fits "Jess" {"A":3,"B":5,"C":7,"D":8,"E":13,"Volume":71,"Fill":0.887,"Capacity":80,"Wins":21,"Best":95,"Works71":0}
o24:Miss "Kai" {"A":3,"B":6,"C":8,"D":14,"E":22,"Volume":78,"Fill":0.975,"Capacity":80,"Wins":0,"Best":95,"Works71":0}
o25:Fits "Kim" {"A":9,"B":9,"C":13,"D":19,"E":23,"Volume":114,"Fill":0.95,"Capacity":120,"Wins":50,"Best":95,"Works71":0}
o26:Fits "Leo" {"A":1,"B":7,"C":15,"D":17,"E":23,"Volume":100,"Fill":0.833,"Capacity":120,"Wins":4,"Best":119,"Works71":1}
o27:Fits "Lucy" {"A":2,"B":6,"C":11,"D":15,"E":21,"Volume":86,"Fill":0.717,"Capacity":120,"Wins":79,"Best":89,"Works71":1}
o28:Fits "Max" {"A":1,"B":10,"C":12,"D":21,"E":22,"Volume":90,"Fill":0.75,"Capacity":120,"Wins":56,"Best":89,"Works71":1}
o29:Fits "Mel" {"A":2,"B":2,"C":3,"D":6,"E":21,"Volume":50,"Fill":0.625,"Capacity":80,"Wins":38,"Best":63,"Works71":1}
o30:Fits "Milo" {"A":2,"B":4,"C":9,"D":11,"E":19,"Volume":104,"Fill":0.867,"Capacity":120,"Wins":31,"Best":95,"Works71":0}
o31:Fits "Mina" {"A":0,"B":11,"C":12,"D":18,"E":21,"Volume":106,"Fill":0.883,"Capacity":120,"Wins":10,"Best":95,"Works71":0}
o32:Fits "Nell" {"A":1,"B":9,"C":13,"D":15,"E":21,"Volume":90,"Fill":0.75,"Capacity":120,"Wins":69,"Best":89,"Works71":1}
o33:Fits "Nick" {"A":1,"B":2,"C":9,"D":13,"E":19,"Volume":92,"Fill":0.767,"Capacity":120,"Wins":115,"Best":89,"Works71":1}
o34:Fits "Noor" {"A":1,"B":2,"C":5,"D":16,"E":21,"Volume":72,"Fill":0.9,"Capacity":80,"Wins":30,"Best":95,"Works71":0}
o35:Fits "Ollie" {"A":0,"B":1,"C":9,"D":12,"E":17,"Volume":96,"Fill":0.8,"Capacity":120,"Wins":20,"Best":119,"Works71":0}
o36:Fits "Pam" {"A":2,"B":6,"C":10,"D":21,"E":21,"Volume":66,"Fill":0.825,"Capacity":80,"Wins":30,"Best":113,"Works71":0}
o37:Fits "Pat" {"A":3,"B":13,"C":13,"D":19,"E":20,"Volume":95,"Fill":0.792,"Capacity":120,"Wins":40,"Best":89,"Works71":1}
o38:Fits "Quin" {"A":0,"B":3,"C":10,"D":12,"E":15,"Volume":92,"Fill":0.767,"Capacity":120,"Wins":64,"Best":89,"Works71":1}
o39:Fits "Rob" {"A":7,"B":11,"C":13,"D":18,"E":22,"Volume":106,"Fill":0.883,"Capacity":120,"Wins":19,"Best":95,"Works71":1}
o40:Fits "Rosa" {"A":1,"B":7,"C":13,"D":18,"E":20,"Volume":77,"Fill":0.962,"Capacity":80,"Wins":7,"Best":95,"Works71":0}
o41:Fits "Roy" {"A":4,"B":7,"C":9,"D":10,"E":17,"Volume":98,"Fill":0.817,"Capacity":120,"Wins":2,"Best":119,"Works71":0}
o42:Fits "Sam" {"A":4,"B":8,"C":10,"D":22,"E":23,"Volume":82,"Fill":0.683,"Capacity":120,"Wins":118,"Best":89,"Works71":1}
o43:Miss "Sal" {"A":12,"B":14,"C":15,"D":15,"E":18,"Volume":146,"Fill":0.869,"Capacity":168,"Wins":0,"Best":95,"Works71":0}
o44:Fits "Sid" {"A":13,"B":13,"C":16,"D":17,"E":19,"Volume":139,"Fill":0.827,"Capacity":168,"Wins":8,"Best":119,"Works71":1}
o45:Miss "Sue" {"A":2,"B":4,"C":5,"D":17,"E":20,"Volume":80,"Fill":1.0,"Capacity":80,"Wins":0,"Best":95,"Works71":0}
o46:Fits "Tess" {"A":1,"B":2,"C":5,"D":16,"E":19,"Volume":96,"Fill":0.8,"Capacity":120,"Wins":21,"Best":119,"Works71":0}
o47:Fits "Tim" {"A":2,"B":2,"C":9,"D":15,"E":19,"Volume":106,"Fill":0.883,"Capacity":120,"Wins":120,"Best":95,"Works71":1}
o48:Fits "Theo" {"A":3,"B":3,"C":5,"D":9,"E":12,"Volume":85,"Fill":0.708,"Capacity":120,"Wins":116,"Best":89,"Works71":1}
o49:Fits "Uma" {"A":0,"B":9,"C":15,"D":21,"E":23,"Volume":86,"Fill":0.717,"Capacity":120,"Wins":86,"Best":89,"Works71":1}
o50:Miss "Val" {"A":1,"B":7,"C":12,"D":15,"E":19,"Volume":118,"Fill":0.983,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o51:Fits "Will" {"A":3,"B":3,"C":17,"D":20,"E":23,"Volume":81,"Fill":0.675,"Capacity":120,"Wins":74,"Best":89,"Works71":1}
o52:Fits "Wes" {"A":7,"B":12,"C":16,"D":19,"E":22,"Volume":129,"Fill":0.768,"Capacity":168,"Wins":27,"Best":89,"Works71":0}
o53:Miss "Xia" {"A":1,"B":3,"C":9,"D":16,"E":20,"Volume":72,"Fill":0.9,"Capacity":80,"Wins":0,"Best":95,"Works71":0}
o54:Fits "Yas" {"A":1,"B":3,"C":6,"D":10,"E":18,"Volume":74,"Fill":0.925,"Capacity":80,"Wins":26,"Best":95,"Works71":0}
o55:Miss "Zac" {"A":1,"B":8,"C":13,"D":17,"E":19,"Volume":116,"Fill":0.967,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o56:Fits "Zoe" {"A":4,"B":5,"C":7,"D":19,"E":20,"Volume":88,"Fill":0.733,"Capacity":120,"Wins":74,"Best":89,"Works71":1}
o57:Miss "Yara" {"A":8,"B":9,"C":15,"D":17,"E":23,"Volume":118,"Fill":0.983,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o58:Fits "Alice" {"A":8,"B":10,"C":14,"D":20,"E":21,"Volume":83,"Fill":0.692,"Capacity":120,"Wins":93,"Best":89,"Works71":1}
o59:Fits "Bea" {"A":0,"B":2,"C":5,"D":8,"E":14,"Volume":67,"Fill":0.837,"Capacity":80,"Wins":16,"Best":113,"Works71":1}
o60:Fits "Charles" {"A":0,"B":1,"C":5,"D":10,"E":16,"Volume":70,"Fill":0.875,"Capacity":80,"Wins":20,"Best":95,"Works71":1}
o61:Miss "Dev" {"A":5,"B":11,"C":14,"D":14,"E":16,"Volume":114,"Fill":0.95,"Capacity":120,"Wins":0,"Best":95,"Works71":0}
o62:Fits "Ella" {"A":4,"B":7,"C":8,"D":18,"E":18,"Volume":104,"Fill":0.867,"Capacity":120,"Wins":68,"Best":95,"Works71":1}
o63:Fits "Fay" {"A":1,"B":2,"C":5,"D":8,"E":8,"Volume":61,"Fill":0.762,"Capacity":80,"Wins":48,"Best":63,"Works71":1}
o64:Fits "Guy" {"A":5,"B":11,"C":18,"D":22,"E":23,"Volume":107,"Fill":0.892,"Capacity":120,"Wins":36,"Best":95,"Works71":0}
o65:Fits "Hope" {"A":2,"B":4,"C":19,"D":19,"E":19,"Volume":140,"Fill":0.833,"Capacity":168,"Wins":84,"Best":119,"Works71":1}
o66:Fits "Ivy" {"A":3,"B":4,"C":15,"D":16,"E":22,"Volume":99,"Fill":0.825,"Capacity":120,"Wins":10,"Best":119,"Works71":0}
o67:Fits "Jon" {"A":0,"B":3,"C":9,"D":9,"E":11,"Volume":78,"Fill":0.975,"Capacity":80,"Wins":26,"Best":95,"Works71":1}
o68:Fits "Keira" {"A":1,"B":7,"C":9,"D":14,"E":15,"Volume":92,"Fill":0.767,"Capacity":120,"Wins":119,"Best":89,"Works71":1}
o69:Fits "Logan" {"A":8,"B":17,"C":19,"D":20,"E":22,"Volume":121,"Fill":0.72,"Capacity":168,"Wins":58,"Best":89,"Works71":0}
o70:Fits "Matt" {"A":2,"B":11,"C":11,"D":14,"E":16,"Volume":107,"Fill":0.892,"Capacity":120,"Wins":8,"Best":95,"Works71":0}
o71:Fits "Neil" {"A":0,"B":10,"C":11,"D":12,"E":22,"Volume":96,"Fill":0.8,"Capacity":120,"Wins":33,"Best":119,"Works71":0}
view * "Shipments" A C E
view * "Volume only" Volume Fill Capacity
view * "Results" Volume Wins Works71
```

Switch to **Volume only**. Maya starts selected. Her order is now in the stack at 109. All twelve shipments fill 109/120 of tote 1. I've given my function identical arguments and asked it for different return values.

Choose **Results**. The height now tells you whether plan 71 works. `Wins` is the number of sequences the C# code managed to pack. These are answers we collected afterwards. For Maya, plan 71 is one particular ordering of her five toys. Giving the results to the predictor would make for a remarkably successful fraud.

The volume model suggests the same sequence for all four, starting with the fourth toy followed by the fifth. For Maya that's the train set and the dice tower. It fails on all four. This is a rather carefully chosen group of disasters. The 476 above counts everybody.

> **No amount of training can recover information you've already discarded.**

## What if I cheated?

Give me the answer sheet. For every volume I'll try all 120 columns and pick the one that worked most often **on the very orders I'm about to mark myself on**.

```python
from collections import defaultdict

groups = defaultdict(list)
for i, row in enumerate(validation.context):
    groups[tuple(row[:2].tolist())].append(i)

ceiling = 0
for indices in groups.values():
    wins = validation.labels[indices].sum(dim=0)
    ceiling += int(wins.max())
print(len(groups), ceiling)
```

Think `GroupBy` on the two arguments to the model. Each group gets one vote per successful shipment in each column. At 109 the best column is plan 71. It gets **six of the twelve** right first time. Nine of the twelve have a solution somewhere.

Across the thousand validation shipments there are 112 distinct inputs. Even with the answers in front of me I get **615** first hits. I know the packer can do 780. That's 165 orders beyond the reach of any function that always returns the same first choice for the same two numbers.

The gap from 476 to 615 is room I might be able to use. I've cheated to get that upper bound, so I can't claim a trained model will get there.

If my model hasn't learnt a relationship that's there, it may be underfitting. Here I can prove the model couldn't possibly know which set of products I meant. I left them out of the argument list. Another hundred layers would still give Jo and Maya identical scores.

That's what I mean by **resolution**. Project five boxes down to a total volume and I can still tell you when an order is too big. I've lost the distinction between a long thin box and a short fat one of the same volume. Let's give the model the names of the toys and see what it can learn about them.

Next up is [Learning to Pack Toys From Product IDs and Past Mistakes](/blog/pytorch-for-dotnet-developers-embeddings).
