# PyTorch for .NET Developers (Part 4.5) - Crate Drop. Beat My Neural Network at a 3D Falling Block Game

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. Crate Drop is playable in 3D. Added an untimed practice mode and a replay you can try yourself.*

<hidden/>

<datetime class="hidden">2027-01-04T19:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, Packing, Boba -->

I wanted to play a 3D falling block game against a neural network I'd trained in PyTorch.

In [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks) my network picked the order and my code decided where the toys went. I've swapped the jobs round. The duck always comes first. You and the network each decide where to drop it.

It's called **Crate Drop**. You've got the crate on the left. My network's got the one on the right. Same awkward floor, same six wooden toys, same order. Whoever gets more of them below the rim wins.

Press **Play**. The duck's about to fall. Use the arrows to steer it across the floor, **Q**, **W** and **E** to turn it about three different axes and **Space** to drop it. On a phone use the buttons below the crates. The faint outline shows where it'll land. Red means it'll stick out.

```boba
model "Crate Drop · six toys"
display {"view":"Loading bay"}
duck:Toy "Duck" {"mask":".##/.#./###|.../.#./###"}
bridge:Toy "Bridge" {"mask":"####/#..#|####/#..#"}
step:Toy "Step" {"mask":"##./###|##./###|.../###"}
chair:Toy "Chair" {"mask":"#../#../###/#.#|#../#../###/#.#"}
hammer:Toy "Hammer" {"mask":"###/.#./.#./.#.|###/.#./.#./.#."}
train:Toy "Train" {"mask":"#..#/####|#..#/####"}
plot bay "Loading bay" {"floor":"10002/00001/00000/10000","height":5}
```

You can drag either crate round or look straight down from above. **Practice** stops gravity until you press **Drop** and lets you undo a move. The network makes the same decisions either way.

<details>
<summary>I've had a go. How do I get all six in?</summary>

Start **Practice**. Each toy starts at the front left. Do the rotations in order, then move right and towards the back by the number of squares shown. Press **Drop** each time.

| Toy | Rotations | Right | Back |
|---|---|---:|---:|
| Duck | None | 1 | 0 |
| Bridge | Tip twice | 1 | 2 |
| Step | Turn, then Tip three times | 2 | 0 |
| Chair | None | 0 | 2 |
| Hammer | None | 2 | 2 |
| Train | Roll | 0 | 0 |

Six to five. I had as many goes as I liked and I wrote the game. I'm counting it.

</details>

<details>
<summary>PyTorch for .NET Developers · All seven articles</summary>

- [1. C# Can Check a Packing Plan. Can a Model Learn to Pick One?](/blog/pytorch-for-dotnet-developers)
- [2. Five Toys, 120 Packing Orders. Can I Pick One by Volume?](/blog/pytorch-for-dotnet-developers-classification)
- [3. Learning to Pack Toys From Product IDs and Past Mistakes](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. How a Hidden Layer Finds the One Packing Order That Works](/blog/pytorch-for-dotnet-developers-custom-networks)
- **4.5. Crate Drop. Beat My Neural Network at a 3D Falling Block Game**
- [5. Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?](/blog/pytorch-for-dotnet-developers-fine-tuning)
- [6. I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?](/blog/pytorch-for-dotnet-developers-deployment)

</details>

[TOC]

## How does a neural network decide where to drop a duck?

In [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks) I trained a network to put five boxes in order. I can't ask it where to drop a duck. There's nowhere in any of its 120 answers to tell me to move it one square to the right.

So I trained a second network. I let the code from the end of Part 4 try every way of dropping the duck. For each resulting pile I ask one question.

**Could I still get the bridge in and then the step?**

I can work out the answer when I'm generating training data. Try each legal landing for the bridge. From there, see if there's anywhere for the step. As soon as I find one, that's a yes. I got 1,157 yeses from 2,875 positions on randomly stepped floors. I kept the two game boards out of that training run.

For the game I wanted to see how well I could guess the answer with eight numbers.

* How much headroom have I got on average, at the tightest spot and at the clearest spot?
* How uneven is the surface? I add up the differences in height between neighbouring columns and divide by the crate volume.
* For each of the next two toys, what fraction of its possible placements still fit, and what fraction of the crate's volume does it occupy?

There's a lovely little cheat in there. I try the bridge on the pile. Then I take it **off** and try the step on the same pile. They might both fit beautifully in exactly the same hole. That's why I need the more expensive check to mark the homework.

```python
model = nn.Sequential(nn.Linear(8, 12), nn.ReLU(), nn.Linear(12, 1))
```

That's 121 weights and biases. [Here's the Python I used to train it](/downloads/packing-bay.py). Run `python packing-bay.py` with NumPy and PyTorch installed. It writes the weights to `bay-weights.json` and prints the moves for both crates. [Boba](/blog/dimensional-entities) has a copy of the weights and does the arithmetic in your browser.

It picks the highest scoring landing and starts again from the resulting pile. That's a **closed-loop policy**. By the time it drops the hammer it can see the train coming. A fat lot of good that does if it needed to leave room for it four moves ago.

## Extra time with the original network

Fancy swapping jobs? This time you pick the order and my code does all the turning and placing. You'll be playing against the original five-box network. There's a useful thing I can do with just five boxes. I can tell you exactly which move lost you the game, even if everything still appears to fit.

## Molly's order

Molly wants a yo-yo, a kite, a robot, a train set and a dice tower. The tote is six squares across, five deep and four high.

You choose which box goes in next. My C# packing rule decides where it goes. It looks for the first space it'll fit, starting on the floor, and tries turning the box round and tipping it over. Once it's in, it's staying there.

You get a point if you pack all five on your first attempt. The network gets exactly the same deal. You can both score. I'll trust you with the **Back** button.

```boba
model "Round one · Molly’s order"
display {"view":"Packing bench"}
yoyo:Toy "Yo-yo" {"w":1,"d":3,"h":2}
kite:Toy "Kite" {"w":1,"d":5,"h":2}
robot:Toy "Robot" {"w":2,"d":4,"h":3}
train:Toy "Train set" {"w":3,"d":4,"h":3}
tower:Toy "Dice tower" {"w":2,"d":2,"h":4}
plot packing "Packing bench" {"winningSequences":true,"width":6,"depth":5,"height":4}
```

How did you get on? Once you've won or got stuck, tick **Show remaining winning sequences** and press **Empty**. You start with 22. Pick a toy and watch how many ways you’ve left yourself to finish.

The [Part 4 network](/blog/pytorch-for-dotnet-developers-custom-networks) went **train set, dice tower, robot, kite, yo-yo**. One point to the machine.

Try that order and switch to **2D layers**. Look at the floor. The train set takes up three columns. The tower and the robot share the next two. I've got a gap one square wide running the entire depth of the tote. Fortunately Molly's just bought a kite.

## Oscar would like a small change

Same tote. Same yo-yo, robot, train set and dice tower. Oscar would like a doll instead of the kite.

Have a look at the sizes before you commit yourself. You can drag the tote round in **3D** between moves. If you get stuck, make a mental note of which toy you're holding.

```boba
model "Round two · Oscar’s order"
display {"view":"Packing bench"}
yoyo:Toy "Yo-yo" {"w":1,"d":3,"h":2}
robot:Toy "Robot" {"w":2,"d":4,"h":3}
doll:Toy "Doll" {"w":3,"d":4,"h":2}
train:Toy "Train set" {"w":3,"d":4,"h":3}
tower:Toy "Dice tower" {"w":2,"d":2,"h":4}
plot packing "Packing bench" {"winningSequences":true,"width":6,"depth":5,"height":4}
```

Right. That's your two goes. Here's what happened to my model.

It put the train set in first again. In went the dice tower. In went the doll. It couldn't get the robot in.

**Which move would you undo?**

```boba
model "Oscar · the network’s first and second choices"
display {"view":"Packing bench"}
yoyo:Toy "Yo-yo" {"w":1,"d":3,"h":2}
robot:Toy "Robot" {"w":2,"d":4,"h":3}
doll:Toy "Doll" {"w":3,"d":4,"h":2}
train:Toy "Train set" {"w":3,"d":4,"h":3}
tower:Toy "Dice tower" {"w":2,"d":2,"h":4}
plot packing "Packing bench" {"winningSequences":true,"width":6,"depth":5,"height":4,"order":"train tower doll robot yoyo","compare":"doll tower train robot yoyo","left":"First choice","right":"Second choice","start":1,"mode":"2d"}
```

The two pictures start after the first move. Look at the floor. Both boxes occupy **exactly the same twelve squares**.

Tick **Show remaining winning sequences**. On the left, **zero**. On the right, **two**. Press **Back** and both counts go back to two. Press **Next** and I've lost the game on the left again.

Now switch from **Z = 0** to **Z = 2**. On the left there's still a train set. On the right I've run out of doll.

Press **Next** three times, keeping an eye on that layer. On the right the robot tips onto its side and fits across the top of the doll. Two units of doll plus two units of robot. The train set would have left me one.

Press **Show both**, switch to **3D** and turn the totes round. The second choice worked. No point for the network though. I did say first attempt.

In [Part 2](/blog/pytorch-for-dotnet-developers-classification) I added up the volumes and lost the shapes of the boxes. Here I've kept the shape of every occupied square on the floor and lost the height. Both times I've managed to give the same input to a function I want two different answers from.

If you got both orders in, you've beaten a neural network with 10,808 adjustable parameters. I picked these two orders after looking at the results.

## How do I know when it lost?

Perhaps I could have rescued the train set opening by putting the robot in second. I can actually settle that argument.

Five choices for the first box. Four factorial, or 24, ways to arrange the rest. I've already paid for the C# code to try every one of them in [Part 2](/blog/pytorch-for-dotnet-developers-classification).

| First box | Ways to finish Molly's order | Ways to finish Oscar's order |
|---|---:|---:|
| Yo-yo | 3 | 0 |
| Kite | 3 | |
| Robot | 4 | 0 |
| Train set | 6 | 0 |
| Dice tower | 6 | 0 |
| Doll | | 2 |
| **Total** | **22** | **2** |

Molly would have let you start with anything. For Oscar **every single sequence starting with the train set fails**. The robot was just the messenger.

Try **doll, dice tower, train set** on Oscar's bench. The counter stays at two through all three moves. You can finish with the robot and yo-yo in either order. Give yourself the freedom to move an earlier box and you're playing a different game.

## Did the network see what I'd done?

In Crate Drop the network gets a fresh look at the pile after each toy lands. The Part 4 network gets to see all five boxes in advance. It never sees the board.

I asked it once for 120 scores and committed to a sequence before placing a single box. That's **open-loop planning**. [Boba](/blog/dimensional-entities) replays the choices using the C# placement rule. When you press **Back**, the network doesn't get another think.

If you saw the gap alongside Molly's robot and picked the kite, you used feedback. A model choosing its next move from the resulting board would be using a **closed-loop policy**. My placer is deterministic and I know exactly what's coming. Asking again after every move would only help if I could make better use of that information.

Here's how to check my scorekeeping. Use the [packing lab](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-lab.zip) and the [Python setup from Part 1](/blog/pytorch-for-dotnet-developers). Run this alongside `train.py`.

```python
import torch
from names import describe
from train import frequency, load, permutations, train

orders = load("validation")
model = train("network")

with torch.no_grad():
    scores = model(orders.ids, orders.context)

for name, row in [("Molly", 380), ("Oscar", 813)]:
    ids = orders.ids[row]
    print(name, describe(ids))
    print(orders.labels[row].reshape(5, 24).sum(dim=1).tolist())

    values, plans = scores[row].topk(2)
    print(values.tolist(), "gap", float(values[0] - values[1]))
    for plan in plans:
        slots = list(permutations[int(plan)])
        print(describe(ids[slots]), bool(orders.labels[row, plan]))
```

That `reshape` is taking a liberty with the way I wrote the permutation generator. The first 24 sequences all start with the first product in catalogue order. The next 24 start with the second product and so on. I can lay the 120 success bits out in five rows and add across each row. In C# I'd use `success.Chunk(24).Select(chunk => chunk.Count(bit => bit))` for a `bool[]`.

One small gotcha. The kite comes before the robot in the catalogue. The doll comes after it. Print the product names or you'll compare Molly's kite with Oscar's robot.

In fact the network picked **plan 95 both times**. That means fourth, fifth, third, second, first in catalogue order. On move three that instruction handed me Molly's robot in one game and Oscar's doll in the other.

Was it a close call?

| Order | Best logit | Runner-up | Gap | Which worked? |
|---|---:|---:|---:|---|
| Molly | 1.3564 | 1.2119 | 0.1445 | Both |
| Oscar | 0.5759 | 0.3547 | 0.2213 | Only the runner-up |

The model gave its **wrong** answer a bigger lead. Oscar's winning sequence was one place away. A gap of 0.2213 is a difference between two logits. To put odds on the first choice working, I'd have to measure how often it worked on other orders with similar gaps.

## What if I only asked it for the first move?

I know how often the network can get a whole sequence right. I'd quite like to know how often it leaves me a winnable position. I can take the first move it suggested and let somebody with the answer sheet play the other four. Then I can commit to its first two moves and ask again.

```python
plans = torch.tensor(permutations)
best = scores.argmax(dim=1)
fixed = frequency(load())[0].expand_as(best)

def still_winnable(picks, moves):
    chosen = plans[picks, :moves]
    same = (chosen[:, None, :] == plans[None, :, :moves]).all(dim=2)
    alive = (same & orders.labels.bool()).any(dim=1)
    return int(alive.sum())

for n in range(6):
    print(n, still_winnable(best, n), still_winnable(fixed, n))

openings = orders.labels.reshape(-1, 5, 24).bool().any(dim=2)
print(int(openings.all(dim=1).sum()))
```

That line with the two `None`s is where I'd normally start looking for the C# version. For one shipment and one candidate it's just this.

```csharp
bool SameStart(int[] chosen, int[] candidate, int moves) =>
    chosen.Take(moves).SequenceEqual(candidate.Take(moves));
```

The extra axes let PyTorch compare each of a thousand suggestions with all 120 possible sequences in one go. That's **broadcasting**. `all` means every move so far agrees. `any` means at least one of the matching sequences worked.

`fixed` gives every order the sequence that worked most often in training. That's [Part 2's frequency list](/blog/pytorch-for-dotnet-developers-classification), starting with the last toy in catalogue order. Both columns get the same answer sheet for the remaining moves.

| Moves played | Winnable after model’s moves | Lost on move | % of 780 left | Winnable after fixed moves |
|---|---:|---:|---:|---:|
| 0 | 780 | | 100% | 780 |
| 1 | 730 | 50 | 93.6% | 660 |
| 2 | 673 | 57 | 86.3% | 546 |
| 3 | 638 | 35 | 81.8% | 501 |
| 4 | 624 | 14 | 80.0% | 494 |
| 5 | 624 | 0 | 80.0% | 494 |

I rather like that last zero. Once I've picked four boxes the fifth is hardly a difficult decision.

Of a thousand validation orders, 220 were unwinnable for this placer from the start. On the other 780 the network picked a viable opening **93.6%** of the time. I never explicitly trained it to choose an opening. The frequency list managed **84.6%**.

How many were like Molly's? That last line of Python gives me **474** where I could have started with anything. On the 306 where the choice mattered, the network kept 256 alive and the fixed list kept 186.

Now look at the 156 winnable orders the network lost. **107 of them (68.6%) were gone by move two.** If I've got time to explore a few alternatives, I'd try branching near the start and measure what that buys me. Rearranging the last three boxes couldn't rescue a single one of those 107.

If I were training a player to choose one box at a time, I'd start with a unit test.

Give it the two pictures of Oscar's floor after the first move. Hide the labels. Ask it which one leaves room for the robot on top.

I think I'd better give it the height.

Next up is [Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?](/blog/pytorch-for-dotnet-developers-fine-tuning).
