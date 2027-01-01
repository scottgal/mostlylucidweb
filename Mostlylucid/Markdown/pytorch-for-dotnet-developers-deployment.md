# PyTorch for .NET Developers (Part 6) - I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?

**NEW SERIES - DRAFTS IN PROGRESS**

*Updated 1 January 2027. You can now step through Dee’s failed suggestion and the layout that rescued it.*

<hidden/>

<datetime class="hidden">2027-01-06T17:00</datetime>

<!--category-- PyTorch, .NET, C#, Python, Machine Learning, Packing, ONNX -->

I've got two neural networks on disk, each about 45 KB. One learnt to pack toy boxes any way up. [The other learnt to keep them upright.](/blog/pytorch-for-dotnet-developers-fine-tuning) Both tell my C# code which packing order to try first.

I took 2,000 orders for boxes I could turn any way up. Trying last week's most successful packing plans first took 64,192 attempts. Trying them in the order the network suggested took 60,681. Then I looked at the stopwatch.

519.4 milliseconds before. **520.9 after.**

I'd quite like to know where my 3,511 saved calls went. I'll show you how I wired the models into ASP.NET Core with ONNX Runtime, then we'll time the packing code on its own and find out which orders we're spending all that time on. I kept these 2,000 shipments out of every decision about the weights.

<details>
<summary>PyTorch for .NET Developers · All seven articles</summary>

- [1. C# Can Check a Packing Plan. Can a Model Learn to Pick One?](/blog/pytorch-for-dotnet-developers)
- [2. Five Toys, 120 Packing Orders. Can I Pick One by Volume?](/blog/pytorch-for-dotnet-developers-classification)
- [3. Learning to Pack Toys From Product IDs and Past Mistakes](/blog/pytorch-for-dotnet-developers-embeddings)
- [4. How a Hidden Layer Finds the One Packing Order That Works](/blog/pytorch-for-dotnet-developers-custom-networks)
- [4.5. Crate Drop. Beat My Neural Network at a 3D Falling Block Game](/blog/pytorch-for-dotnet-developers-playing-tetris)
- [5. Fine-Tuning a Packing Model for ‘This Way Up’. What Does It Forget?](/blog/pytorch-for-dotnet-developers-fine-tuning)
- **6. I Saved 3,511 Packing Attempts. Why Isn't My .NET App Any Faster?**

</details>

[TOC]

## Send Maya's order to the warehouse

[Download the .NET application (ZIP)](https://github.com/scottgal/mostlylucidweb/releases/download/pytorch-packing-v2/pytorch-packing-dotnet.zip). Extract it and run this with the .NET 10 SDK. The first restore needs NuGet access. The packing library is bundled in the local `packages` directory.

```bash
dotnet run -c Release --urls http://127.0.0.1:5179
```

In a second terminal try this.

```bash
curl -H 'Content-Type: application/json' -d '{"items":["Jigsaw","Dominoes","Puzzle cube","Train set","Dice tower"],"upright":false}' http://127.0.0.1:5179/pack
```

Or in PowerShell.

```powershell
$body = @{
    items = @('Jigsaw','Dominoes','Puzzle cube','Train set','Dice tower')
    upright = $false
} | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri http://127.0.0.1:5179/pack -ContentType application/json -Body $body
```

Read `packFirstToLast`. Cube, tower, train, dominoes, jigsaw. One attempt. The response includes the actual sizes and positions we drew in [Part 4](/blog/pytorch-for-dotnet-developers-custom-networks).

Now set `upright` to true. Same contents. 120 attempts and no winner. That's a valid search result. Send `"Unicorn"` in place of `"Jigsaw"` and you get a 400. I still don't sell unicorns.

## What do I need from Python?

Nothing at request time. [ONNX Runtime for C#](https://onnxruntime.ai/docs/get-started/with-csharp.html) runs the exported calculation in the same process. If you're using the full lab instead, `python export.py` trains the original network, fine-tunes the upright version and exports both. The two downloads use the same C#.

```boba
model "From shopping basket to checked layout"
names:Input "Toy names"
catalog:Data "Ordered catalogue"
indices:Operation "Sort IDs"
rule:Input "Upright?"
engine:Operation "Select ONNX model"
context:Operation "Volume and fill"
scores:Operation "120 scores"
proposal:Operation "First proposal"
fallback:Data "Fixed priority list"
search:Operation "Try until success"
geometry:Data "Physical dimensions"
verify:Operation "Verify layout"
names --> indices : lookup
catalog --> indices : map
rule --> engine : select
indices --> context : measure
indices --> scores : IDs
context --> scores : features
engine --> scores : run
scores --> proposal : maximum
fallback --> search : remaining
proposal --> search : first
geometry --> search : place
rule --> search : restrict
search --> verify : check
geometry --> verify : bounds
plot dag "Request" {"direction":"inputs"}
display {"view":"Request","focus":"verify"}
```

Trace **120 scores**, then **Verify layout**. The second needs information absent from the model. The C# program owns the catalogue dimensions, the orientation rules and the search.

I learnt this the hard way with embeddings. A perfectly good array of floats is absolutely useless to me if we've disagreed about which thing each row represents.

| File | Agreement |
|---|---|
| `catalog.json` | Toy names in the order used for training. Names are case sensitive. |
| `packing.onnx` and `upright.onnx` | Two sets of weights with the same input and output shapes. |
| `contract.json` | All 120 permutations, both fallback lists and 128 reference cases. |
| `manifest.json` | Bundle version and SHA-256 hashes of those files. |

The dimensions and placement code travel with the application. If I change these I'd version the application and bundle together. The hashes catch an accidental mixture of files. They don't authenticate the publisher or detect every change in my C#.

## How many times should ASP.NET Core load a 45 KB model?

```csharp
builder.Services.AddSingleton<Adviser>();
var app = builder.Build();
app.Services.GetRequiredService<Adviser>().Verify();
```

The class in `Program.cs` owns both sessions.

```csharp
sealed class Adviser : IDisposable
{
    private readonly Contract contract;
    private readonly InferenceSession standard;
    private readonly InferenceSession upright;

    // Constructor, Scores, Search and Verify in Program.cs
    public void Dispose()
    {
        standard.Dispose();
        upright.Dispose();
    }
}
```

The container disposes the singleton when the host stops. I resolve it explicitly because I want to discover a mismatched catalogue before the first customer asks for a train set.

A single request contains five signed 64-bit IDs and three single-precision floats. The batch dimension is one.

```csharp
float[] context = [total / 100f, total / (float)capacity, vertical ? 1f : 0f];
using var products = OrtValue.CreateTensorValueFromMemory(
    Array.ConvertAll(ids, i => (long)i), [1L, 5L]);
using var features = OrtValue.CreateTensorValueFromMemory(context, [1L, 3L]);
using var options = new RunOptions();
var session = vertical ? upright : standard;
using var output = session.Run(options,
    new Dictionary<string, OrtValue> { ["ids"] = products, ["context"] = features },
    ["scores"]);
var scores = output[0].GetTensorDataAsSpan<float>().ToArray();
```

Take the cast off `capacity` and C# does integer division. Maya's 109/120 becomes zero. The tensor shape is perfect. The model loads. The recommendation is now based on an empty tote's worth of toys.

Try that edit in a copy and restart. `Verify` checks all 120 scores against Python within 0.0001 and compares the winning plan. It also checks the permutation table. Both models have 64 cases. Revert the edit before benchmarking.

## What happens when the suggestion fails?

Try Dee's basket from Part 1.

```json
{"items":["Jigsaw","Cards","Marbles","Puzzle cube","Farmyard"],"upright":false}
```

The suggestion starts with the puzzle cube and the cards. It fails. The fourth attempt starts with the marbles and the puzzle cube. That one works.

Both times the jigsaw goes in last. So why am I standing here holding it on the first attempt?

```boba
model "Dee’s jigsaw · same five boxes"
display {"view":"Packing bench"}
jigsaw:Toy "Jigsaw" {"w":1,"d":4,"h":3}
cards:Toy "Cards" {"w":2,"d":3,"h":2}
marbles:Toy "Marbles" {"w":3,"d":3,"h":2}
cube:Toy "Puzzle cube" {"w":3,"d":3,"h":3}
farm:Toy "Farmyard" {"w":4,"d":5,"h":2}
plot packing "Packing bench" {"width":6,"depth":5,"height":4,"mode":"2d","order":"cube cards farm marbles jigsaw","compare":"marbles cube farm cards jigsaw","left":"First suggestion","right":"Fourth attempt"}
```

Press **Back** once and look at **Z = 3**, the top layer. On the right there's a clear rectangle four squares across and three deep. On the left the marbles are in the way. Press **Next**. There's the jigsaw. Switch to **3D** and turn the two totes round together.

The model suggested plan 83. The fallback tried 119, 95 and finally 65. I can save that last sequence for Dee. What should I teach the model about the other 116?

Here's the important bit of the candidate list.

```csharp
int best = Array.IndexOf(scores, scores.Max());
var candidates = fixedOrder.Where(i => i != best).Prepend(best);
```

I've moved one sequence to the front. Every sequence I could try before is still available exactly once. The verifier checks every layout I return. If we run to the end we report no layout for this search. The caller decides whether to investigate a different tote.

A real Bloom filter can tell me a key is definitely absent. A learned negative here could hide the only valid sequence. If I'd let the model discard candidates, this would be a rather different experiment.

## Can ONNX beat a list I sorted last week?

Stop the server. First try `dotnet run -c Release -- lookup`. I get **5.71 microseconds per ordinary basket** and **5.36 microseconds upright**. That's the median of seven warmed passes of 2,000 baskets each, divided by 2,000. I include choosing the tote, constructing the tensors, calling ONNX Runtime and finding the largest score. The baskets are already sorted. I haven't tried placing a single toy yet.

Now run `dotnet run -c Release -- bench`. That calls the same C# search in process, including inference when used, placement, fallback and verification. It checks results against the saved test labels. HTTP, loading the models, startup checks and writing the feedback file are outside the timer.

I warm each policy with 100 orders and rotate the order of the five policies. Times are medians of five passes on my machine. The unit is milliseconds **per 2,000 shipments**. They're a local measurement. Please run it on your own hardware.

| Ordinary boxes | First attempt | Placement attempts | Milliseconds |
|---|---:|---:|---:|
| Catalogue order, then the remaining permutations | 509 | 78,760 | 630.7 |
| Historical frequency | 987 | 64,192 | 519.4 |
| Largest volume first, then frequency | 1,031 | 63,469 | 558.0 |
| One learned suggestion, then frequency | **1,240** | 62,445 | 528.9 |
| Try all plans in predicted order | **1,240** | **60,681** | 520.9 |

I got another 253 orders packed on the first attempt compared with the frequency list. I've saved 1,747 calls by asking for one suggestion. And I've taken an extra 9.5 milliseconds to do it. Sorting all the scores saved more attempts but the elapsed times are close enough that I wouldn't call a speed win.

I ran it again from the extracted download. The frequency list took 536.2 ms and the model took 532.2 ms. They swapped places. The number of attempts was identical to the first run for each policy. I'd trust those counts a great deal more than a few milliseconds on a busy laptop.

Where did all the work go? Every policy found a layout for 1,525 orders. The other 475 each consumed 120 attempts. That's **57,000** of the 62,445 calls for the single-suggestion policy. Even a perfect first guess on every solvable shipment would leave me with 58,525 calls if I keep that search guarantee.

## How did 475 orders eat 57,000 attempts?

Subtract those 57,000 attempts from each row and divide what's left by the 1,525 shipments my placer could pack.

| Strategy | Attempts on those shipments | Attempts per shipment |
|---|---:|---:|
| Catalogue order | 21,760 | 14.27 |
| Historical frequency | 7,192 | 4.72 |
| Largest first | 6,469 | 4.24 |
| One learned suggestion | 5,445 | 3.57 |
| Full learned ranking | 3,681 | 2.41 |

I've nearly halved the search on those orders. The full ranking saves **49%** of the attempts compared with historical frequency. Put the other 475 orders back in and the same 3,511 saved calls amount to **5.5%**.

That's the idea behind **Amdahl's law**. However good I get at picking the winner, I can't speed up the part where I try every sequence because there isn't a winner. An attempt can fail on the second box or get all the way to the fifth, so I can't turn those percentages into milliseconds. I've also got to pay for inference and sorting. That's why I timed the whole thing.

```boba
model "What happened after the suggestion?"
display {"view":"Search","labels":false}
o0:First "Alfie" {"A":0,"B":4,"C":9,"D":12,"E":21,"Tote":1,"Proposal":65,"Tries":1}
o1:Fallback "Amy" {"A":0,"B":3,"C":13,"D":14,"E":23,"Tote":0,"Proposal":81,"Tries":2}
o2:First "Ben" {"A":11,"B":11,"C":15,"D":16,"E":20,"Tote":1,"Proposal":62,"Tries":1}
o3:First "Bo" {"A":8,"B":9,"C":17,"D":17,"E":21,"Tote":2,"Proposal":62,"Tries":1}
o4:First "Cara" {"A":7,"B":11,"C":18,"D":21,"E":23,"Tote":1,"Proposal":53,"Tries":1}
o5:Miss "Beth" {"A":0,"B":4,"C":16,"D":16,"E":20,"Tote":0,"Proposal":63,"Tries":120}
o6:Fallback "Cam" {"A":6,"B":12,"C":14,"D":21,"E":21,"Tote":1,"Proposal":55,"Tries":8}
o7:First "Cody" {"A":8,"B":10,"C":15,"D":15,"E":16,"Tote":2,"Proposal":95,"Tries":1}
o8:First "Dan" {"A":2,"B":11,"C":11,"D":12,"E":21,"Tote":1,"Proposal":57,"Tries":1}
o9:First "Dina" {"A":14,"B":17,"C":18,"D":19,"E":20,"Tote":2,"Proposal":38,"Tries":1}
o10:First "Ed" {"A":3,"B":9,"C":21,"D":22,"E":23,"Tote":1,"Proposal":47,"Tries":1}
o11:Fallback "Eve" {"A":3,"B":3,"C":5,"D":8,"E":9,"Tote":0,"Proposal":119,"Tries":5}
o12:First "Flo" {"A":6,"B":8,"C":8,"D":12,"E":22,"Tote":1,"Proposal":49,"Tries":1}
o13:First "Fred" {"A":5,"B":6,"C":13,"D":19,"E":22,"Tote":1,"Proposal":113,"Tries":1}
o14:First "Gloria" {"A":1,"B":1,"C":13,"D":17,"E":21,"Tote":1,"Proposal":87,"Tries":1}
o15:Miss "Hal" {"A":0,"B":9,"C":9,"D":21,"E":23,"Tote":0,"Proposal":86,"Tries":120}
o16:First "Hugo" {"A":5,"B":7,"C":14,"D":17,"E":22,"Tote":1,"Proposal":62,"Tries":1}
o17:Fallback "Ida" {"A":3,"B":4,"C":5,"D":6,"E":7,"Tote":0,"Proposal":65,"Tries":4}
o18:First "Isla" {"A":3,"B":5,"C":7,"D":12,"E":13,"Tote":1,"Proposal":89,"Tries":1}
o19:First "Ian" {"A":5,"B":9,"C":14,"D":16,"E":20,"Tote":1,"Proposal":81,"Tries":1}
o20:Miss "Jay" {"A":0,"B":5,"C":9,"D":13,"E":20,"Tote":0,"Proposal":65,"Tries":120}
o21:First "Jin" {"A":3,"B":8,"C":12,"D":18,"E":19,"Tote":2,"Proposal":119,"Tries":1}
o22:First "Jen" {"A":0,"B":4,"C":6,"D":9,"E":21,"Tote":0,"Proposal":89,"Tries":1}
o23:First "Jess" {"A":1,"B":7,"C":19,"D":20,"E":23,"Tote":1,"Proposal":113,"Tries":1}
o24:First "Kai" {"A":8,"B":13,"C":15,"D":18,"E":18,"Tote":2,"Proposal":65,"Tries":1}
o25:First "Kim" {"A":3,"B":13,"C":19,"D":20,"E":21,"Tote":1,"Proposal":111,"Tries":1}
o26:First "Leo" {"A":0,"B":6,"C":9,"D":11,"E":15,"Tote":1,"Proposal":105,"Tries":1}
o27:First "Lucy" {"A":11,"B":14,"C":16,"D":20,"E":23,"Tote":1,"Proposal":111,"Tries":1}
o28:First "Max" {"A":0,"B":9,"C":18,"D":20,"E":23,"Tote":1,"Proposal":57,"Tries":1}
o29:Miss "Mel" {"A":0,"B":10,"C":12,"D":15,"E":17,"Tote":1,"Proposal":117,"Tries":120}
o30:First "Milo" {"A":9,"B":9,"C":12,"D":13,"E":21,"Tote":1,"Proposal":38,"Tries":1}
o31:Miss "Mina" {"A":0,"B":22,"C":22,"D":22,"E":23,"Tote":0,"Proposal":93,"Tries":120}
o32:First "Nell" {"A":2,"B":6,"C":9,"D":12,"E":13,"Tote":1,"Proposal":44,"Tries":1}
o33:First "Nick" {"A":4,"B":5,"C":14,"D":17,"E":20,"Tote":1,"Proposal":87,"Tries":1}
o34:First "Noor" {"A":3,"B":3,"C":3,"D":8,"E":14,"Tote":0,"Proposal":117,"Tries":1}
o35:Fallback "Ollie" {"A":6,"B":6,"C":8,"D":14,"E":20,"Tote":0,"Proposal":57,"Tries":2}
o36:First "Pam" {"A":0,"B":0,"C":10,"D":13,"E":19,"Tote":1,"Proposal":95,"Tries":1}
o37:First "Pat" {"A":5,"B":6,"C":11,"D":14,"E":22,"Tote":1,"Proposal":107,"Tries":1}
o38:Fallback "Quin" {"A":8,"B":12,"C":19,"D":19,"E":20,"Tote":2,"Proposal":63,"Tries":49}
o39:Fallback "Rob" {"A":7,"B":8,"C":17,"D":21,"E":23,"Tote":1,"Proposal":110,"Tries":12}
o40:Miss "Rosa" {"A":2,"B":10,"C":15,"D":18,"E":18,"Tote":1,"Proposal":65,"Tries":120}
o41:First "Roy" {"A":3,"B":4,"C":6,"D":15,"E":18,"Tote":1,"Proposal":99,"Tries":1}
o42:Fallback "Sam" {"A":4,"B":4,"C":10,"D":19,"E":20,"Tote":1,"Proposal":65,"Tries":3}
o43:First "Sal" {"A":9,"B":12,"C":19,"D":21,"E":21,"Tote":2,"Proposal":49,"Tries":1}
o44:Fallback "Sid" {"A":1,"B":9,"C":10,"D":11,"E":12,"Tote":1,"Proposal":105,"Tries":85}
o45:Fallback "Sue" {"A":0,"B":14,"C":19,"D":22,"E":22,"Tote":1,"Proposal":81,"Tries":2}
o46:Fallback "Tess" {"A":1,"B":3,"C":5,"D":18,"E":20,"Tote":0,"Proposal":41,"Tries":2}
o47:Miss "Tim" {"A":8,"B":11,"C":15,"D":15,"E":17,"Tote":2,"Proposal":113,"Tries":120}
o48:First "Theo" {"A":13,"B":13,"C":13,"D":19,"E":20,"Tote":1,"Proposal":63,"Tries":1}
o49:First "Uma" {"A":5,"B":14,"C":15,"D":20,"E":21,"Tote":1,"Proposal":31,"Tries":1}
o50:First "Val" {"A":3,"B":6,"C":13,"D":18,"E":19,"Tote":1,"Proposal":113,"Tries":1}
o51:First "Will" {"A":3,"B":9,"C":13,"D":21,"E":22,"Tote":1,"Proposal":117,"Tries":1}
o52:First "Wes" {"A":4,"B":4,"C":17,"D":20,"E":21,"Tote":1,"Proposal":65,"Tries":1}
o53:Miss "Xia" {"A":10,"B":15,"C":16,"D":18,"E":20,"Tote":1,"Proposal":32,"Tries":120}
o54:Fallback "Yas" {"A":1,"B":8,"C":19,"D":19,"E":20,"Tote":1,"Proposal":63,"Tries":3}
o55:First "Zac" {"A":3,"B":3,"C":8,"D":11,"E":22,"Tote":0,"Proposal":35,"Tries":1}
o56:Fallback "Zoe" {"A":4,"B":7,"C":8,"D":13,"E":23,"Tote":0,"Proposal":57,"Tries":2}
o57:Fallback "Yara" {"A":9,"B":9,"C":14,"D":15,"E":21,"Tote":1,"Proposal":102,"Tries":8}
o58:Miss "Alice" {"A":3,"B":6,"C":10,"D":11,"E":13,"Tote":0,"Proposal":45,"Tries":120}
o59:First "Bea" {"A":0,"B":3,"C":4,"D":13,"E":13,"Tote":0,"Proposal":93,"Tries":1}
o60:First "Charles" {"A":0,"B":5,"C":10,"D":15,"E":22,"Tote":1,"Proposal":113,"Tries":1}
o61:Miss "Dev" {"A":12,"B":12,"C":18,"D":20,"E":23,"Tote":1,"Proposal":69,"Tries":120}
o62:First "Ella" {"A":0,"B":0,"C":1,"D":9,"E":22,"Tote":0,"Proposal":95,"Tries":1}
o63:First "Fay" {"A":4,"B":8,"C":11,"D":13,"E":22,"Tote":1,"Proposal":107,"Tries":1}
o64:Miss "Guy" {"A":5,"B":6,"C":12,"D":18,"E":23,"Tote":1,"Proposal":81,"Tries":120}
o65:First "Hope" {"A":2,"B":3,"C":18,"D":18,"E":23,"Tote":1,"Proposal":89,"Tries":1}
o66:First "Ivy" {"A":10,"B":11,"C":11,"D":19,"E":22,"Tote":2,"Proposal":117,"Tries":1}
o67:Miss "Jon" {"A":1,"B":2,"C":4,"D":13,"E":17,"Tote":0,"Proposal":115,"Tries":120}
o68:First "Keira" {"A":11,"B":16,"C":18,"D":19,"E":23,"Tote":2,"Proposal":47,"Tries":1}
o69:Fallback "Logan" {"A":3,"B":17,"C":17,"D":20,"E":23,"Tote":1,"Proposal":31,"Tries":40}
o70:Miss "Matt" {"A":0,"B":0,"C":12,"D":21,"E":23,"Tote":0,"Proposal":59,"Tries":120}
o71:First "Neil" {"A":2,"B":6,"C":16,"D":20,"E":20,"Tote":0,"Proposal":57,"Tries":1}
o72:First "Ora" {"A":3,"B":11,"C":13,"D":16,"E":21,"Tote":1,"Proposal":119,"Tries":1}
o73:First "Pip" {"A":1,"B":2,"C":10,"D":14,"E":17,"Tote":1,"Proposal":119,"Tries":1}
o74:Fallback "Ray" {"A":2,"B":3,"C":10,"D":10,"E":21,"Tote":0,"Proposal":65,"Tries":8}
o75:Fallback "Tom" {"A":0,"B":15,"C":15,"D":18,"E":22,"Tote":1,"Proposal":57,"Tries":4}
o76:First "Abe" {"A":1,"B":1,"C":5,"D":11,"E":23,"Tote":0,"Proposal":65,"Tries":1}
o77:Fallback "Danica" {"A":1,"B":9,"C":13,"D":15,"E":18,"Tote":1,"Proposal":119,"Tries":3}
o78:First "Erin" {"A":3,"B":5,"C":7,"D":9,"E":18,"Tote":1,"Proposal":44,"Tries":1}
o79:Miss "Gus" {"A":9,"B":12,"C":13,"D":18,"E":21,"Tote":1,"Proposal":51,"Tries":120}
o80:Miss "Hart" {"A":6,"B":9,"C":15,"D":19,"E":23,"Tote":1,"Proposal":86,"Tries":120}
o81:First "Iris" {"A":12,"B":13,"C":17,"D":18,"E":21,"Tote":2,"Proposal":8,"Tries":1}
o82:Fallback "Jim" {"A":4,"B":7,"C":11,"D":15,"E":18,"Tote":1,"Proposal":119,"Tries":24}
o83:First "Kara" {"A":1,"B":3,"C":15,"D":16,"E":16,"Tote":1,"Proposal":95,"Tries":1}
o84:First "Larry" {"A":8,"B":8,"C":21,"D":22,"E":23,"Tote":1,"Proposal":87,"Tries":1}
o85:Miss "Mo" {"A":7,"B":11,"C":15,"D":19,"E":20,"Tote":1,"Proposal":84,"Tries":120}
o86:Miss "Noah" {"A":3,"B":5,"C":5,"D":10,"E":20,"Tote":0,"Proposal":63,"Tries":120}
o87:First "Oz" {"A":10,"B":10,"C":11,"D":15,"E":17,"Tote":2,"Proposal":107,"Tries":1}
o88:First "Pete" {"A":5,"B":12,"C":15,"D":18,"E":21,"Tote":2,"Proposal":81,"Tries":1}
o89:First "Rue" {"A":0,"B":6,"C":8,"D":10,"E":21,"Tote":0,"Proposal":93,"Tries":1}
o90:First "Suki" {"A":3,"B":5,"C":9,"D":12,"E":19,"Tote":1,"Proposal":44,"Tries":1}
o91:First "Troy" {"A":7,"B":11,"C":15,"D":18,"E":19,"Tote":2,"Proposal":88,"Tries":1}
o92:First "Uri" {"A":1,"B":5,"C":12,"D":21,"E":22,"Tote":1,"Proposal":93,"Tries":1}
o93:Miss "Vera" {"A":2,"B":5,"C":8,"D":11,"E":21,"Tote":0,"Proposal":45,"Tries":120}
o94:First "Wendy" {"A":4,"B":5,"C":9,"D":10,"E":13,"Tote":1,"Proposal":113,"Tries":1}
o95:First "Xena" {"A":0,"B":5,"C":10,"D":13,"E":21,"Tote":0,"Proposal":33,"Tries":1}
o96:First "Yoel" {"A":0,"B":14,"C":17,"D":20,"E":22,"Tote":1,"Proposal":31,"Tries":1}
o97:Fallback "Zane" {"A":6,"B":9,"C":14,"D":14,"E":23,"Tote":1,"Proposal":39,"Tries":2}
o98:First "Arlo" {"A":5,"B":13,"C":16,"D":16,"E":17,"Tote":2,"Proposal":9,"Tries":1}
o99:Miss "Beau" {"A":6,"B":8,"C":22,"D":23,"E":23,"Tote":0,"Proposal":47,"Tries":120}
view * "Search" Proposal Tries Tote
view * "Products" A C E
```

These are the first hundred ordinary test shipments from `feedback.jsonl`. In **Search**, Y counts attempts. Pick a pearl at 120. Compare that with the row at one. A fixed priority list and a wonderful neural network both have to count to 120 when none of the sequences works. Switch to **Products** to inspect the baskets.

| Upright boxes | First attempt | Placement attempts | Milliseconds |
|---|---:|---:|---:|
| Catalogue order | 201 | 163,708 | 558.4 |
| Frequency from the 512 new examples | 465 | 154,264 | 530.9 |
| Largest first | 486 | 153,818 | 527.8 |
| One fine-tuned suggestion | **516** | 153,864 | 543.6 |
| Full fine-tuned ranking | **516** | **153,342** | 554.1 |

Here only 746 shipments have a solution under our rules. The other 1,254 account for 150,480 attempts. How often could I use [Maya's floor test](/blog/pytorch-for-dotnet-developers-fine-tuning)?

I can ignore the shorter boxes. Just take the upright ones taller than half the tote. No two of those can share a floor square.

```csharp
var requiredArea = boxes
    .Where(box => 2 * box.Height > tote.Height)
    .Sum(box => box.Width * box.Depth);

if (requiredArea > tote.Width * tote.Depth)
    return false;
```

I checked the 2,000 upright test orders afterwards. **65** fail that check. All 65 exhausted the search. That's **7,800 attempts** I could have skipped before loading either model. The timings above include all of them. Passing the check still tells me absolutely nothing about which toy goes in first.

## What would I pay to build this?

I spent about 13 seconds generating 2.16 million labelled attempts on this machine. I could do that because I already had a cheap way to check a placement. If I had to pay warehouse staff to try the sequences, my enthusiasm for this particular dataset would evaporate.

For this catalogue I'd keep the frequency list as the starting point for a batch service. If I had to return **one** suggestion to a person, or each attempt involved a much costlier simulation, I'd trial the learned ranking. The 253 extra first hits are worth measuring in that workflow. I'd also price an exact cache for repeat orders.

Here's the calculation I'd take to whoever pays for it. Multiply the saving per order by the number of orders between model updates. Compare it with collecting labels, building the alternative rules, training, integration, monitoring and maintenance. Include the cost of the remaining verification code on both sides. These timings tell me about one of those costs. They can't tell me how long somebody else would have spent writing a better heuristic.

## The file I'd keep

`bench` writes one record per test order and rotation rule for the single-suggestion policy. Dee's a validation example, so you won't find her in that file. Here are the corresponding fields from her search.

```json
{"version":"placement-1","upright":false,"tote":1,"proposal":83,
 "firstWorked":false,"attempts":4,"winner":65}
```

I know the first arrangement failed. I know what succeeded. I don't know about the sequences I didn't try unless I go back and run them. For a future training run I could replay the logged candidate list up to the winner and mask the unknown columns out of the loss. If I fill the untried columns with zeroes I'll train the next model to agree with the limitations of the last one.

I can actually catch myself doing that here. Open `search.csv`, find Dee's ordinary row with IDs `4,7,13,16,19` and count the ones. There are **two**. Plan 88 works too. We stopped at 65 and never tried it.

| What I know after four attempts | Plans | Training label |
|---|---|---|
| Tried and failed | 83, 119, 95 | 0 |
| Tried and succeeded | 65 | 1 |
| Never tried | 116 others, including 88 | Unknown |

That's the luxury of running this against a toy shop I made up. I've got the complete answer sheet to check what I would have learnt from a real log.

That's a future experiment. I'd collect fresh outcomes with their catalogue and rule versions, replay a sample of both successes and failures, and keep a later period aside. The test rows in this download have already done their job.

The bit I want to investigate next is what I can learn from the orders where the packer had to rescue my suggestion. Maya makes for a lovely demonstration. **Dee left me a correction.**
