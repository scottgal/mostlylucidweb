# Visualising dimensional entities with Boba

<hidden/>

<datetime class="hidden">2026-12-30T12:30</datetime>

<!--category-- Boba, Visualisation, Dimensional Entities, Architecture, AI, Behavioural Inference -->

I've got this slightly mad idea I keep coming back to when I'm writing software. I call it **dimensional entities**. Or, somewhat less grandly, **stuff with dimensions**.

I've been writing about [retrieving documents](/blog/self-hosted-vector-databases-qdrant), [spotting bots](/blog/stylobot-fingerprint) and [working out what you might like to buy next](/blog/show-me-what-you-got-streaming-recommendations). I keep finding I've written much the same bit of code.

Keep hold of the identity of a thing. Accumulate observations about it. Pick the ones I care about for the question I'm asking. Find other things related to it. Do it again tomorrow and see what's changed.

Which got me wondering. **How much of the architecture of a system could I describe if I told you what exists, what I know about it, how it's related to other things and which dimensions matter to me right now?**

I can draw you a perfectly respectable architecture diagram for a bookshop. It'll tell you where I keep the customers and how a sale gets from the till to the stock system.

Now meet **Jo** and **Finn**. Jo's bought 25 books and Finn's bought 22. Of those 47 purchases they haven't a single title in common.

How do I draw you a diagram which shows that, of all the people who shop here, **Finn is the closest match I can find for Jo**?

I'm particularly poor at visualising twelve dimensions before my second cup of coffee.

So I built **Boba**, a visual language for exploring that idea in these articles. Have a play. Drag the picture round, pick a pearl and follow one of the lines. The buttons below the map let you hop from reader to reader.

```boba
model "96 readers · 12 genres"
display {"view":"Similarity","focus":"R16","labels":false}
R01:Nature "Eva" {"v1":1,"v2":3,"v3":1,"v4":0,"v5":3,"v6":3,"v7":12,"v8":0,"v9":3,"v10":2,"v11":0,"v12":2}
R02:SF "Tom" {"v1":2,"v2":1,"v3":7,"v4":1,"v5":5,"v6":2,"v7":0,"v8":0,"v9":1,"v10":0,"v11":2,"v12":0}
R03:SF "Lea" {"v1":3,"v2":1,"v3":9,"v4":1,"v5":2,"v6":4,"v7":3,"v8":0,"v9":2,"v10":1,"v11":2,"v12":2}
R04:Travel "Raj" {"v1":1,"v2":0,"v3":3,"v4":8,"v5":0,"v6":0,"v7":2,"v8":1,"v9":0,"v10":1,"v11":0,"v12":3}
R05:Science "Nia" {"v1":3,"v2":4,"v3":0,"v4":2,"v5":2,"v6":8,"v7":2,"v8":1,"v9":15,"v10":2,"v11":1,"v12":0}
R06:History "Leo" {"v1":0,"v2":9,"v3":1,"v4":3,"v5":0,"v6":1,"v7":1,"v8":2,"v9":4,"v10":1,"v11":2,"v12":3}
R07:Poetry "Mei" {"v1":2,"v2":2,"v3":0,"v4":0,"v5":0,"v6":3,"v7":0,"v8":0,"v9":0,"v10":9,"v11":3,"v12":0}
R08:SF "Sam" {"v1":2,"v2":2,"v3":12,"v4":1,"v5":2,"v6":3,"v7":1,"v8":1,"v9":2,"v10":3,"v11":2,"v12":0}
R09:History "Isla" {"v1":4,"v2":19,"v3":3,"v4":1,"v5":1,"v6":1,"v7":1,"v8":2,"v9":1,"v10":1,"v11":10,"v12":0}
R10:History "Ben" {"v1":4,"v2":9,"v3":1,"v4":2,"v5":0,"v6":4,"v7":2,"v8":2,"v9":2,"v10":0,"v11":2,"v12":1}
R11:Sport "Amy" {"v1":3,"v2":1,"v3":2,"v4":0,"v5":1,"v6":0,"v7":2,"v8":13,"v9":2,"v10":2,"v11":5,"v12":2}
R12:SF "Dan" {"v1":2,"v2":1,"v3":6,"v4":4,"v5":3,"v6":1,"v7":1,"v8":3,"v9":1,"v10":1,"v11":3,"v12":2}
R13:Science "Liv" {"v1":5,"v2":2,"v3":3,"v4":1,"v5":3,"v6":1,"v7":3,"v8":7,"v9":9,"v10":6,"v11":1,"v12":3}
R14:Science "Gus" {"v1":2,"v2":4,"v3":1,"v4":1,"v5":1,"v6":6,"v7":4,"v8":2,"v9":10,"v10":2,"v11":0,"v12":3}
R15:SF "Ivy" {"v1":2,"v2":1,"v3":9,"v4":1,"v5":1,"v6":2,"v7":9,"v8":1,"v9":3,"v10":3,"v11":2,"v12":2}
R16:Food "Jo" {"v1":2,"v2":2,"v3":2,"v4":1,"v5":6,"v6":2,"v7":1,"v8":1,"v9":4,"v10":2,"v11":2,"v12":0}
R17:Fantasy "Cal" {"v1":1,"v2":2,"v3":2,"v4":1,"v5":6,"v6":4,"v7":2,"v8":1,"v9":3,"v10":1,"v11":14,"v12":1}
R18:History "Ann" {"v1":1,"v2":6,"v3":2,"v4":2,"v5":0,"v6":2,"v7":1,"v8":0,"v9":2,"v10":1,"v11":0,"v12":0}
R19:Fantasy "Kit" {"v1":1,"v2":2,"v3":1,"v4":3,"v5":0,"v6":2,"v7":1,"v8":0,"v9":0,"v10":2,"v11":5,"v12":1}
R20:Nature "Zara" {"v1":2,"v2":1,"v3":1,"v4":2,"v5":1,"v6":6,"v7":22,"v8":3,"v9":3,"v10":2,"v11":0,"v12":3}
R21:History "Ada" {"v1":2,"v2":11,"v3":4,"v4":2,"v5":1,"v6":2,"v7":4,"v8":2,"v9":1,"v10":2,"v11":4,"v12":4}
R22:Fantasy "Ian" {"v1":0,"v2":1,"v3":0,"v4":0,"v5":0,"v6":2,"v7":1,"v8":4,"v9":0,"v10":1,"v11":6,"v12":0}
R23:Food "Ali" {"v1":0,"v2":2,"v3":2,"v4":0,"v5":6,"v6":1,"v7":1,"v8":0,"v9":0,"v10":3,"v11":3,"v12":1}
R24:Crime "Pip" {"v1":13,"v2":2,"v3":3,"v4":2,"v5":4,"v6":2,"v7":0,"v8":7,"v9":1,"v10":3,"v11":1,"v12":1}
R25:Science "Tess" {"v1":3,"v2":1,"v3":2,"v4":2,"v5":3,"v6":2,"v7":1,"v8":0,"v9":12,"v10":2,"v11":1,"v12":3}
R26:Fantasy "Bo" {"v1":0,"v2":1,"v3":0,"v4":0,"v5":2,"v6":1,"v7":3,"v8":1,"v9":1,"v10":1,"v11":6,"v12":1}
R27:Nature "Meg" {"v1":4,"v2":2,"v3":0,"v4":4,"v5":1,"v6":0,"v7":12,"v8":0,"v9":1,"v10":2,"v11":0,"v12":1}
R28:History "Omar" {"v1":0,"v2":19,"v3":2,"v4":4,"v5":1,"v6":1,"v7":1,"v8":2,"v9":4,"v10":4,"v11":2,"v12":1}
R29:Fantasy "Eli" {"v1":1,"v2":1,"v3":0,"v4":2,"v5":4,"v6":0,"v7":2,"v8":0,"v9":1,"v10":1,"v11":11,"v12":2}
R30:SF "Lin" {"v1":2,"v2":0,"v3":16,"v4":1,"v5":2,"v6":0,"v7":8,"v8":2,"v9":0,"v10":0,"v11":2,"v12":3}
R31:Fantasy "Ray" {"v1":2,"v2":2,"v3":0,"v4":2,"v5":1,"v6":1,"v7":5,"v8":0,"v9":7,"v10":2,"v11":9,"v12":3}
R32:Art "Asha" {"v1":3,"v2":3,"v3":1,"v4":0,"v5":0,"v6":7,"v7":1,"v8":1,"v9":1,"v10":3,"v11":0,"v12":1}
R33:Crime "Cleo" {"v1":6,"v2":5,"v3":0,"v4":0,"v5":5,"v6":2,"v7":0,"v8":1,"v9":5,"v10":1,"v11":0,"v12":1}
R34:Art "Eve" {"v1":3,"v2":1,"v3":2,"v4":1,"v5":3,"v6":12,"v7":1,"v8":2,"v9":0,"v10":2,"v11":5,"v12":7}
R35:Art "Kim" {"v1":0,"v2":1,"v3":0,"v4":0,"v5":3,"v6":10,"v7":0,"v8":2,"v9":0,"v10":1,"v11":1,"v12":1}
R36:Science "Rory" {"v1":0,"v2":2,"v3":1,"v4":0,"v5":0,"v6":1,"v7":0,"v8":1,"v9":5,"v10":1,"v11":1,"v12":0}
R37:Crime "Sue" {"v1":5,"v2":1,"v3":2,"v4":1,"v5":0,"v6":2,"v7":2,"v8":1,"v9":1,"v10":2,"v11":0,"v12":1}
R38:Food "Finn" {"v1":2,"v2":3,"v3":0,"v4":1,"v5":9,"v6":1,"v7":0,"v8":0,"v9":4,"v10":2,"v11":0,"v12":0}
R39:Poetry "Kai" {"v1":3,"v2":0,"v3":7,"v4":1,"v5":0,"v6":4,"v7":2,"v8":2,"v9":2,"v10":10,"v11":0,"v12":1}
R40:Art "Mae" {"v1":0,"v2":1,"v3":0,"v4":1,"v5":0,"v6":12,"v7":0,"v8":0,"v9":4,"v10":0,"v11":1,"v12":2}
R41:Art "Liz" {"v1":3,"v2":8,"v3":1,"v4":2,"v5":2,"v6":10,"v7":0,"v8":3,"v9":1,"v10":1,"v11":1,"v12":1}
R42:Sport "Ari" {"v1":0,"v2":0,"v3":2,"v4":0,"v5":1,"v6":0,"v7":0,"v8":8,"v9":0,"v10":7,"v11":2,"v12":0}
R43:Fantasy "Una" {"v1":6,"v2":0,"v3":2,"v4":2,"v5":2,"v6":0,"v7":0,"v8":0,"v9":1,"v10":2,"v11":8,"v12":0}
R44:Sport "Jan" {"v1":2,"v2":0,"v3":1,"v4":1,"v5":0,"v6":1,"v7":4,"v8":12,"v9":0,"v10":0,"v11":2,"v12":2}
R45:Food "Al" {"v1":1,"v2":1,"v3":5,"v4":2,"v5":10,"v6":1,"v7":1,"v8":1,"v9":2,"v10":1,"v11":1,"v12":1}
R46:Travel "Tim" {"v1":3,"v2":3,"v3":1,"v4":12,"v5":1,"v6":2,"v7":2,"v8":0,"v9":2,"v10":1,"v11":0,"v12":1}
R47:Fantasy "Ash" {"v1":2,"v2":2,"v3":1,"v4":2,"v5":1,"v6":1,"v7":2,"v8":0,"v9":3,"v10":0,"v11":5,"v12":2}
R48:Food "Mo" {"v1":0,"v2":2,"v3":2,"v4":1,"v5":8,"v6":0,"v7":0,"v8":0,"v9":4,"v10":2,"v11":1,"v12":2}
R49:Poetry "Rob" {"v1":2,"v2":6,"v3":1,"v4":3,"v5":3,"v6":3,"v7":1,"v8":0,"v9":1,"v10":13,"v11":0,"v12":2}
R50:Travel "Beth" {"v1":2,"v2":2,"v3":1,"v4":15,"v5":1,"v6":1,"v7":1,"v8":1,"v9":2,"v10":1,"v11":0,"v12":4}
R51:Science "Max" {"v1":1,"v2":2,"v3":1,"v4":3,"v5":1,"v6":4,"v7":1,"v8":2,"v9":11,"v10":0,"v11":3,"v12":0}
R52:Food "Bea" {"v1":3,"v2":1,"v3":2,"v4":2,"v5":10,"v6":2,"v7":0,"v8":1,"v9":2,"v10":1,"v11":2,"v12":1}
R53:History "Jay" {"v1":0,"v2":10,"v3":1,"v4":0,"v5":3,"v6":3,"v7":1,"v8":2,"v9":2,"v10":0,"v11":4,"v12":0}
R54:History "Fay" {"v1":1,"v2":5,"v3":1,"v4":1,"v5":0,"v6":2,"v7":0,"v8":2,"v9":0,"v10":0,"v11":2,"v12":2}
R55:SF "Jim" {"v1":2,"v2":2,"v3":11,"v4":3,"v5":2,"v6":8,"v7":0,"v8":2,"v9":2,"v10":3,"v11":1,"v12":2}
R56:Art "Ed" {"v1":2,"v2":7,"v3":3,"v4":1,"v5":3,"v6":17,"v7":0,"v8":0,"v9":1,"v10":0,"v11":5,"v12":5}
R57:SF "Joy" {"v1":1,"v2":1,"v3":7,"v4":1,"v5":1,"v6":1,"v7":1,"v8":0,"v9":3,"v10":0,"v11":0,"v12":2}
R58:Music "Lou" {"v1":2,"v2":10,"v3":1,"v4":1,"v5":0,"v6":2,"v7":2,"v8":6,"v9":0,"v10":1,"v11":1,"v12":13}
R59:Science "Neil" {"v1":1,"v2":2,"v3":6,"v4":2,"v5":0,"v6":0,"v7":7,"v8":1,"v9":16,"v10":2,"v11":0,"v12":4}
R60:Poetry "Ted" {"v1":4,"v2":3,"v3":1,"v4":1,"v5":1,"v6":1,"v7":2,"v8":0,"v9":7,"v10":10,"v11":0,"v12":2}
R61:Science "Lily" {"v1":1,"v2":5,"v3":0,"v4":3,"v5":6,"v6":2,"v7":2,"v8":0,"v9":8,"v10":0,"v11":1,"v12":3}
R62:Crime "Aliya" {"v1":12,"v2":4,"v3":1,"v4":3,"v5":2,"v6":1,"v7":0,"v8":1,"v9":8,"v10":2,"v11":0,"v12":0}
R63:Sport "Jem" {"v1":2,"v2":3,"v3":1,"v4":1,"v5":0,"v6":2,"v7":0,"v8":19,"v9":0,"v10":2,"v11":3,"v12":4}
R64:Travel "Val" {"v1":1,"v2":1,"v3":0,"v4":8,"v5":0,"v6":1,"v7":2,"v8":3,"v9":5,"v10":1,"v11":1,"v12":0}
R65:Nature "Pat" {"v1":1,"v2":3,"v3":2,"v4":1,"v5":2,"v6":5,"v7":8,"v8":0,"v9":0,"v10":0,"v11":2,"v12":2}
R66:SF "Mia" {"v1":2,"v2":0,"v3":9,"v4":4,"v5":9,"v6":3,"v7":1,"v8":5,"v9":0,"v10":2,"v11":0,"v12":2}
R67:Poetry "Rui" {"v1":2,"v2":0,"v3":0,"v4":1,"v5":1,"v6":0,"v7":0,"v8":1,"v9":3,"v10":10,"v11":1,"v12":1}
R68:Music "Guy" {"v1":1,"v2":3,"v3":1,"v4":2,"v5":1,"v6":2,"v7":4,"v8":0,"v9":0,"v10":2,"v11":0,"v12":10}
R69:SF "Bill" {"v1":1,"v2":2,"v3":8,"v4":0,"v5":3,"v6":0,"v7":0,"v8":0,"v9":6,"v10":0,"v11":0,"v12":0}
R70:Nature "Fran" {"v1":2,"v2":1,"v3":2,"v4":1,"v5":0,"v6":2,"v7":6,"v8":0,"v9":2,"v10":3,"v11":2,"v12":3}
R71:Science "Ken" {"v1":0,"v2":2,"v3":3,"v4":3,"v5":1,"v6":0,"v7":1,"v8":3,"v9":15,"v10":2,"v11":0,"v12":8}
R72:History "Izzy" {"v1":1,"v2":8,"v3":1,"v4":2,"v5":1,"v6":2,"v7":8,"v8":3,"v9":3,"v10":3,"v11":2,"v12":2}
R73:Food "Len" {"v1":1,"v2":0,"v3":1,"v4":8,"v5":11,"v6":2,"v7":0,"v8":2,"v9":2,"v10":0,"v11":2,"v12":3}
R74:Music "Hal" {"v1":2,"v2":0,"v3":5,"v4":3,"v5":2,"v6":2,"v7":1,"v8":7,"v9":0,"v10":1,"v11":1,"v12":10}
R75:Sport "Yaz" {"v1":1,"v2":2,"v3":3,"v4":3,"v5":1,"v6":1,"v7":5,"v8":18,"v9":1,"v10":5,"v11":2,"v12":8}
R76:Nature "Noa" {"v1":2,"v2":0,"v3":0,"v4":1,"v5":2,"v6":1,"v7":12,"v8":1,"v9":0,"v10":1,"v11":3,"v12":0}
R77:Art "Leon" {"v1":1,"v2":1,"v3":1,"v4":1,"v5":1,"v6":13,"v7":2,"v8":5,"v9":8,"v10":3,"v11":2,"v12":2}
R78:History "Wes" {"v1":1,"v2":8,"v3":0,"v4":8,"v5":1,"v6":1,"v7":2,"v8":3,"v9":0,"v10":3,"v11":1,"v12":0}
R79:Travel "Zed" {"v1":1,"v2":2,"v3":1,"v4":14,"v5":6,"v6":1,"v7":4,"v8":2,"v9":1,"v10":1,"v11":2,"v12":2}
R80:Art "Carl" {"v1":1,"v2":3,"v3":1,"v4":1,"v5":4,"v6":14,"v7":0,"v8":1,"v9":2,"v10":1,"v11":0,"v12":1}
R81:SF "Ava" {"v1":0,"v2":2,"v3":3,"v4":0,"v5":1,"v6":1,"v7":0,"v8":1,"v9":2,"v10":0,"v11":1,"v12":1}
R82:Travel "Ana" {"v1":1,"v2":1,"v3":3,"v4":16,"v5":0,"v6":1,"v7":2,"v8":1,"v9":1,"v10":2,"v11":0,"v12":1}
R83:Food "Dale" {"v1":2,"v2":0,"v3":2,"v4":10,"v5":11,"v6":5,"v7":3,"v8":2,"v9":1,"v10":5,"v11":0,"v12":1}
R84:SF "Nell" {"v1":4,"v2":2,"v3":7,"v4":1,"v5":3,"v6":0,"v7":1,"v8":3,"v9":6,"v10":0,"v11":1,"v12":2}
R85:Music "Erin" {"v1":1,"v2":3,"v3":3,"v4":1,"v5":3,"v6":1,"v7":1,"v8":5,"v9":3,"v10":0,"v11":1,"v12":11}
R86:SF "Pete" {"v1":5,"v2":3,"v3":10,"v4":4,"v5":2,"v6":3,"v7":2,"v8":3,"v9":2,"v10":0,"v11":1,"v12":1}
R87:SF "Luke" {"v1":1,"v2":1,"v3":2,"v4":0,"v5":1,"v6":0,"v7":2,"v8":0,"v9":1,"v10":0,"v11":2,"v12":2}
R88:Crime "Sal" {"v1":5,"v2":2,"v3":0,"v4":0,"v5":2,"v6":2,"v7":2,"v8":2,"v9":0,"v10":0,"v11":1,"v12":1}
R89:Fantasy "Dee" {"v1":1,"v2":0,"v3":0,"v4":0,"v5":0,"v6":1,"v7":3,"v8":1,"v9":0,"v10":0,"v11":14,"v12":2}
R90:Nature "Ron" {"v1":1,"v2":1,"v3":1,"v4":2,"v5":3,"v6":0,"v7":6,"v8":0,"v9":2,"v10":5,"v11":1,"v12":1}
R91:Food "Tony" {"v1":1,"v2":0,"v3":2,"v4":3,"v5":4,"v6":0,"v7":3,"v8":1,"v9":0,"v10":0,"v11":0,"v12":4}
R92:Sport "Uma" {"v1":1,"v2":2,"v3":0,"v4":0,"v5":8,"v6":1,"v7":2,"v8":15,"v9":0,"v10":0,"v11":2,"v12":1}
R93:Poetry "Kofi" {"v1":0,"v2":1,"v3":3,"v4":6,"v5":2,"v6":1,"v7":1,"v8":2,"v9":1,"v10":7,"v11":0,"v12":2}
R94:History "Zoe" {"v1":14,"v2":15,"v3":1,"v4":5,"v5":1,"v6":3,"v7":5,"v8":2,"v9":0,"v10":1,"v11":1,"v12":1}
R95:Poetry "Jen" {"v1":1,"v2":1,"v3":1,"v4":4,"v5":0,"v6":0,"v7":1,"v8":1,"v9":2,"v10":13,"v11":2,"v12":2}
R96:Crime "Sid" {"v1":5,"v2":3,"v3":1,"v4":5,"v5":4,"v6":2,"v7":2,"v8":0,"v9":0,"v10":3,"v11":3,"v12":4}
plot embedding "Similarity" {"after":"v","columns":12,"dimensions":"Crime History SF Travel Food Art Nature Sport Science Poetry Fantasy Music","compare":false}
```

Start with **Jo**. Click **Finn** under the map. Now follow Finn's closest match.

I was rather expecting to end up back where I started.

The shop and the purchases are synthetic. All the bookshop diagrams come from one set of till receipts.

*Updated 1 January 2027. You can now [switch between physical and learnt dimensions on a 3D printer](#what-does-close-mean-on-a-3d-printer) in the same diagram.*

## The picture I wanted to draw

If you've read my [articles on vector search](/blog/self-hosted-vector-databases-qdrant) you'll know I use Qdrant. This is the sort of picture that set me off.

![Ten coloured clusters in Qdrant's two-dimensional map of Midjourney styles](https://qdrant.tech/articles_data/distance-based-exploration/umap-midlib.png)

*Qdrant's Midlib example. The positions come from UMAP and the colours from clustering. From [Data Exploration with Qdrant's Distance Matrix API](https://qdrant.tech/articles/distance-based-exploration/).*

See that little green group on the right? The first thing I wanted to do was **wind the picture back**. Were they together yesterday? Did one of them used to be over there with the red ones?

Then I wanted to stop the clock and change what I meant by *together*.

That's the bit of dimensional entities I've been struggling to draw. I can follow the same thing through time and I can look at it along different dimensions. I'd like you to be able to do both while you're reading.

So I wrote a visualiser for the blog. The little balls reminded me of the tapioca pearls in bubble tea. Hence Boba.

[TOC]

## What keeps turning up in my code?

Take the first picture. Jo is an **entity**. I can still find Jo after they've bought another book. How many cookery books they've bought is a **dimension**. Buying a particular book gives me a recorded **relationship**. Deciding that Jo and Finn have similar tastes gives me an inferred one.

I get to choose which measurements go into that comparison. That's a **projection**. And if I want to know whether their tastes are becoming more alike, I need the observations at more than one point in **time**.

Here's why I've been boring you about this in articles on apparently unrelated subjects.

| What I'm building | Things I can identify | What I compare or follow | What changes over time |
|---|---|---|---|
| Retrieval for a RAG system | A query and a passage | How well the passage matches the query in a shared embedding space | A new revision can supersede the best match |
| Inventory management | A product, a recipe and a branch | Which products a recipe uses and how much of each the branch needs | Sales consume stock and deliveries replenish it |
| Bot detection | A client and a population of clients | How closely their timing, routes and request rates resemble one another | Yesterday's occasional visitor starts fetching every page |

I can reuse the code that takes a snapshot, selects dimensions, scores candidates or follows a chain of dependencies. I still have to decide what a match means. A cake recipe tells me exactly how much butter goes into a cake. Finding that butter and flour sell at much the same rate tells me remarkably little about how to bake one.

That's the hypothesis I'm exploring. I wanted a way to show you where those operations are useful and where the analogy falls apart.

## What did I tell Boba about Jo?

I generated twelve weeks of purchases for 96 customers of a bookshop with 480 titles. Each of the 2,786 records gives me a customer, a book and a day. I know which book Jo bought. I've no idea whether they enjoyed it, gave it to somebody for Christmas or are using it to prop up a wonky table.

There's no column on my customer table called `FondnessForCookery`. I can count purchases by reader and genre, by book and week, or look at what else a book's buyers bought. Those are **derived dimensions**. I've got three different ways of describing the same customers and books without adding a single column to the database.

Here are the two readers from the first picture. Each number counts purchases in that genre, including repeat copies. The lines use all twelve counts. The map uses a three-dimensional projection of the same profiles.

| Reader | Crime | History | SF | Travel | Food | Art | Nature | Sport | Science | Poetry | Fantasy | Music |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Jo | 2 | 2 | 2 | 1 | 6 | 2 | 1 | 1 | 4 | 2 | 2 | 0 |
| Finn | 2 | 3 | 0 | 1 | 9 | 1 | 0 | 0 | 4 | 2 | 0 | 0 |

There's a fair bit of cookery and science going on there. I used cosine similarity to compare the shape of the two profiles across all twelve columns. If you bought twice as many books as I did in every genre we'd get a perfect match.

Go back up to **Jo**. In the comparison panel, switch off **Food**. Bea takes Finn's place. Switch it back on. The pearls haven't moved an inch. I've changed which measurements decide where the lines go.

What would you store against Jo in the application? The purchase has a reader ID, a book ID and a date. The answer to “who's closest to Jo?” also depends on which genres you included. Store Finn's ID alone and there's no way to explain why another part of the application picked Bea.

## Do you like me as much as I like you?

This time I've drawn an arrow from every reader to their closest match across all twelve genres. Select Jo and look at the arrows listed underneath. Now select Finn.

```boba
model "Who picks whom?"
display {"view":"Interests","focus":"R16","labels":false}
R01:Reader "Eva" {"Food":3,"History":3,"Science":3,"Fantasy":0,"Nature":12,"Art":3}
R02:Reader "Tom" {"Food":5,"History":1,"Science":1,"Fantasy":2,"Nature":0,"Art":2}
R03:Reader "Lea" {"Food":2,"History":1,"Science":2,"Fantasy":2,"Nature":3,"Art":4}
R04:Reader "Raj" {"Food":0,"History":0,"Science":0,"Fantasy":0,"Nature":2,"Art":0}
R05:Reader "Nia" {"Food":2,"History":4,"Science":15,"Fantasy":1,"Nature":2,"Art":8}
R06:Reader "Leo" {"Food":0,"History":9,"Science":4,"Fantasy":2,"Nature":1,"Art":1}
R07:Reader "Mei" {"Food":0,"History":2,"Science":0,"Fantasy":3,"Nature":0,"Art":3}
R08:Reader "Sam" {"Food":2,"History":2,"Science":2,"Fantasy":2,"Nature":1,"Art":3}
R09:Reader "Isla" {"Food":1,"History":19,"Science":1,"Fantasy":10,"Nature":1,"Art":1}
R10:Reader "Ben" {"Food":0,"History":9,"Science":2,"Fantasy":2,"Nature":2,"Art":4}
R11:Reader "Amy" {"Food":1,"History":1,"Science":2,"Fantasy":5,"Nature":2,"Art":0}
R12:Reader "Dan" {"Food":3,"History":1,"Science":1,"Fantasy":3,"Nature":1,"Art":1}
R13:Reader "Liv" {"Food":3,"History":2,"Science":9,"Fantasy":1,"Nature":3,"Art":1}
R14:Reader "Gus" {"Food":1,"History":4,"Science":10,"Fantasy":0,"Nature":4,"Art":6}
R15:Reader "Ivy" {"Food":1,"History":1,"Science":3,"Fantasy":2,"Nature":9,"Art":2}
R16:Reader "Jo" {"Food":6,"History":2,"Science":4,"Fantasy":2,"Nature":1,"Art":2}
R17:Reader "Cal" {"Food":6,"History":2,"Science":3,"Fantasy":14,"Nature":2,"Art":4}
R18:Reader "Ann" {"Food":0,"History":6,"Science":2,"Fantasy":0,"Nature":1,"Art":2}
R19:Reader "Kit" {"Food":0,"History":2,"Science":0,"Fantasy":5,"Nature":1,"Art":2}
R20:Reader "Zara" {"Food":1,"History":1,"Science":3,"Fantasy":0,"Nature":22,"Art":6}
R21:Reader "Ada" {"Food":1,"History":11,"Science":1,"Fantasy":4,"Nature":4,"Art":2}
R22:Reader "Ian" {"Food":0,"History":1,"Science":0,"Fantasy":6,"Nature":1,"Art":2}
R23:Reader "Ali" {"Food":6,"History":2,"Science":0,"Fantasy":3,"Nature":1,"Art":1}
R24:Reader "Pip" {"Food":4,"History":2,"Science":1,"Fantasy":1,"Nature":0,"Art":2}
R25:Reader "Tess" {"Food":3,"History":1,"Science":12,"Fantasy":1,"Nature":1,"Art":2}
R26:Reader "Bo" {"Food":2,"History":1,"Science":1,"Fantasy":6,"Nature":3,"Art":1}
R27:Reader "Meg" {"Food":1,"History":2,"Science":1,"Fantasy":0,"Nature":12,"Art":0}
R28:Reader "Omar" {"Food":1,"History":19,"Science":4,"Fantasy":2,"Nature":1,"Art":1}
R29:Reader "Eli" {"Food":4,"History":1,"Science":1,"Fantasy":11,"Nature":2,"Art":0}
R30:Reader "Lin" {"Food":2,"History":0,"Science":0,"Fantasy":2,"Nature":8,"Art":0}
R31:Reader "Ray" {"Food":1,"History":2,"Science":7,"Fantasy":9,"Nature":5,"Art":1}
R32:Reader "Asha" {"Food":0,"History":3,"Science":1,"Fantasy":0,"Nature":1,"Art":7}
R33:Reader "Cleo" {"Food":5,"History":5,"Science":5,"Fantasy":0,"Nature":0,"Art":2}
R34:Reader "Eve" {"Food":3,"History":1,"Science":0,"Fantasy":5,"Nature":1,"Art":12}
R35:Reader "Kim" {"Food":3,"History":1,"Science":0,"Fantasy":1,"Nature":0,"Art":10}
R36:Reader "Rory" {"Food":0,"History":2,"Science":5,"Fantasy":1,"Nature":0,"Art":1}
R37:Reader "Sue" {"Food":0,"History":1,"Science":1,"Fantasy":0,"Nature":2,"Art":2}
R38:Reader "Finn" {"Food":9,"History":3,"Science":4,"Fantasy":0,"Nature":0,"Art":1}
R39:Reader "Kai" {"Food":0,"History":0,"Science":2,"Fantasy":0,"Nature":2,"Art":4}
R40:Reader "Mae" {"Food":0,"History":1,"Science":4,"Fantasy":1,"Nature":0,"Art":12}
R41:Reader "Liz" {"Food":2,"History":8,"Science":1,"Fantasy":1,"Nature":0,"Art":10}
R42:Reader "Ari" {"Food":1,"History":0,"Science":0,"Fantasy":2,"Nature":0,"Art":0}
R43:Reader "Una" {"Food":2,"History":0,"Science":1,"Fantasy":8,"Nature":0,"Art":0}
R44:Reader "Jan" {"Food":0,"History":0,"Science":0,"Fantasy":2,"Nature":4,"Art":1}
R45:Reader "Al" {"Food":10,"History":1,"Science":2,"Fantasy":1,"Nature":1,"Art":1}
R46:Reader "Tim" {"Food":1,"History":3,"Science":2,"Fantasy":0,"Nature":2,"Art":2}
R47:Reader "Ash" {"Food":1,"History":2,"Science":3,"Fantasy":5,"Nature":2,"Art":1}
R48:Reader "Mo" {"Food":8,"History":2,"Science":4,"Fantasy":1,"Nature":0,"Art":0}
R49:Reader "Rob" {"Food":3,"History":6,"Science":1,"Fantasy":0,"Nature":1,"Art":3}
R50:Reader "Beth" {"Food":1,"History":2,"Science":2,"Fantasy":0,"Nature":1,"Art":1}
R51:Reader "Max" {"Food":1,"History":2,"Science":11,"Fantasy":3,"Nature":1,"Art":4}
R52:Reader "Bea" {"Food":10,"History":1,"Science":2,"Fantasy":2,"Nature":0,"Art":2}
R53:Reader "Jay" {"Food":3,"History":10,"Science":2,"Fantasy":4,"Nature":1,"Art":3}
R54:Reader "Fay" {"Food":0,"History":5,"Science":0,"Fantasy":2,"Nature":0,"Art":2}
R55:Reader "Jim" {"Food":2,"History":2,"Science":2,"Fantasy":1,"Nature":0,"Art":8}
R56:Reader "Ed" {"Food":3,"History":7,"Science":1,"Fantasy":5,"Nature":0,"Art":17}
R57:Reader "Joy" {"Food":1,"History":1,"Science":3,"Fantasy":0,"Nature":1,"Art":1}
R58:Reader "Lou" {"Food":0,"History":10,"Science":0,"Fantasy":1,"Nature":2,"Art":2}
R59:Reader "Neil" {"Food":0,"History":2,"Science":16,"Fantasy":0,"Nature":7,"Art":0}
R60:Reader "Ted" {"Food":1,"History":3,"Science":7,"Fantasy":0,"Nature":2,"Art":1}
R61:Reader "Lily" {"Food":6,"History":5,"Science":8,"Fantasy":1,"Nature":2,"Art":2}
R62:Reader "Aliya" {"Food":2,"History":4,"Science":8,"Fantasy":0,"Nature":0,"Art":1}
R63:Reader "Jem" {"Food":0,"History":3,"Science":0,"Fantasy":3,"Nature":0,"Art":2}
R64:Reader "Val" {"Food":0,"History":1,"Science":5,"Fantasy":1,"Nature":2,"Art":1}
R65:Reader "Pat" {"Food":2,"History":3,"Science":0,"Fantasy":2,"Nature":8,"Art":5}
R66:Reader "Mia" {"Food":9,"History":0,"Science":0,"Fantasy":0,"Nature":1,"Art":3}
R67:Reader "Rui" {"Food":1,"History":0,"Science":3,"Fantasy":1,"Nature":0,"Art":0}
R68:Reader "Guy" {"Food":1,"History":3,"Science":0,"Fantasy":0,"Nature":4,"Art":2}
R69:Reader "Bill" {"Food":3,"History":2,"Science":6,"Fantasy":0,"Nature":0,"Art":0}
R70:Reader "Fran" {"Food":0,"History":1,"Science":2,"Fantasy":2,"Nature":6,"Art":2}
R71:Reader "Ken" {"Food":1,"History":2,"Science":15,"Fantasy":0,"Nature":1,"Art":0}
R72:Reader "Izzy" {"Food":1,"History":8,"Science":3,"Fantasy":2,"Nature":8,"Art":2}
R73:Reader "Len" {"Food":11,"History":0,"Science":2,"Fantasy":2,"Nature":0,"Art":2}
R74:Reader "Hal" {"Food":2,"History":0,"Science":0,"Fantasy":1,"Nature":1,"Art":2}
R75:Reader "Yaz" {"Food":1,"History":2,"Science":1,"Fantasy":2,"Nature":5,"Art":1}
R76:Reader "Noa" {"Food":2,"History":0,"Science":0,"Fantasy":3,"Nature":12,"Art":1}
R77:Reader "Leon" {"Food":1,"History":1,"Science":8,"Fantasy":2,"Nature":2,"Art":13}
R78:Reader "Wes" {"Food":1,"History":8,"Science":0,"Fantasy":1,"Nature":2,"Art":1}
R79:Reader "Zed" {"Food":6,"History":2,"Science":1,"Fantasy":2,"Nature":4,"Art":1}
R80:Reader "Carl" {"Food":4,"History":3,"Science":2,"Fantasy":0,"Nature":0,"Art":14}
R81:Reader "Ava" {"Food":1,"History":2,"Science":2,"Fantasy":1,"Nature":0,"Art":1}
R82:Reader "Ana" {"Food":0,"History":1,"Science":1,"Fantasy":0,"Nature":2,"Art":1}
R83:Reader "Dale" {"Food":11,"History":0,"Science":1,"Fantasy":0,"Nature":3,"Art":5}
R84:Reader "Nell" {"Food":3,"History":2,"Science":6,"Fantasy":1,"Nature":1,"Art":0}
R85:Reader "Erin" {"Food":3,"History":3,"Science":3,"Fantasy":1,"Nature":1,"Art":1}
R86:Reader "Pete" {"Food":2,"History":3,"Science":2,"Fantasy":1,"Nature":2,"Art":3}
R87:Reader "Luke" {"Food":1,"History":1,"Science":1,"Fantasy":2,"Nature":2,"Art":0}
R88:Reader "Sal" {"Food":2,"History":2,"Science":0,"Fantasy":1,"Nature":2,"Art":2}
R89:Reader "Dee" {"Food":0,"History":0,"Science":0,"Fantasy":14,"Nature":3,"Art":1}
R90:Reader "Ron" {"Food":3,"History":1,"Science":2,"Fantasy":1,"Nature":6,"Art":0}
R91:Reader "Tony" {"Food":4,"History":0,"Science":0,"Fantasy":0,"Nature":3,"Art":0}
R92:Reader "Uma" {"Food":8,"History":2,"Science":0,"Fantasy":2,"Nature":2,"Art":1}
R93:Reader "Kofi" {"Food":2,"History":1,"Science":1,"Fantasy":0,"Nature":1,"Art":1}
R94:Reader "Zoe" {"Food":1,"History":15,"Science":0,"Fantasy":1,"Nature":5,"Art":3}
R95:Reader "Jen" {"Food":0,"History":1,"Science":2,"Fantasy":2,"Nature":1,"Art":0}
R96:Reader "Sid" {"Food":4,"History":3,"Science":0,"Fantasy":3,"Nature":2,"Art":2}
R01 --> R20 : nearest {"cosine":0.9487}
R02 --> R08 : nearest {"cosine":0.8806}
R03 --> R08 : nearest {"cosine":0.9336}
R04 --> R82 : nearest {"cosine":0.9392}
R05 --> R51 : nearest {"cosine":0.9471}
R06 --> R28 : nearest {"cosine":0.9383}
R07 --> R49 : nearest {"cosine":0.8806}
R08 --> R03 : nearest {"cosine":0.9336}
R09 --> R53 : nearest {"cosine":0.9205}
R10 --> R54 : nearest {"cosine":0.9082}
R11 --> R63 : nearest {"cosine":0.9395}
R12 --> R86 : nearest {"cosine":0.8965}
R13 --> R60 : nearest {"cosine":0.8101}
R14 --> R05 : nearest {"cosine":0.9427}
R15 --> R30 : nearest {"cosine":0.8933}
R16 --> R38 : nearest {"cosine":0.9088}
R17 --> R29 : nearest {"cosine":0.9426}
R18 --> R28 : nearest {"cosine":0.9222}
R19 --> R47 : nearest {"cosine":0.8242}
R20 --> R01 : nearest {"cosine":0.9487}
R21 --> R54 : nearest {"cosine":0.9116}
R22 --> R89 : nearest {"cosine":0.8316}
R23 --> R45 : nearest {"cosine":0.8461}
R24 --> R88 : nearest {"cosine":0.8659}
R25 --> R71 : nearest {"cosine":0.9081}
R26 --> R17 : nearest {"cosine":0.9286}
R27 --> R76 : nearest {"cosine":0.9109}
R28 --> R06 : nearest {"cosine":0.9383}
R29 --> R17 : nearest {"cosine":0.9426}
R30 --> R15 : nearest {"cosine":0.8933}
R31 --> R47 : nearest {"cosine":0.9425}
R32 --> R41 : nearest {"cosine":0.8912}
R33 --> R62 : nearest {"cosine":0.8663}
R34 --> R56 : nearest {"cosine":0.9111}
R35 --> R80 : nearest {"cosine":0.9672}
R36 --> R51 : nearest {"cosine":0.9157}
R37 --> R24 : nearest {"cosine":0.8482}
R38 --> R48 : nearest {"cosine":0.9285}
R39 --> R95 : nearest {"cosine":0.7903}
R40 --> R80 : nearest {"cosine":0.9266}
R41 --> R56 : nearest {"cosine":0.8961}
R42 --> R11 : nearest {"cosine":0.8028}
R43 --> R29 : nearest {"cosine":0.8147}
R44 --> R11 : nearest {"cosine":0.9374}
R45 --> R52 : nearest {"cosine":0.942}
R46 --> R50 : nearest {"cosine":0.9641}
R47 --> R31 : nearest {"cosine":0.9425}
R48 --> R38 : nearest {"cosine":0.9285}
R49 --> R95 : nearest {"cosine":0.8892}
R50 --> R46 : nearest {"cosine":0.9641}
R51 --> R05 : nearest {"cosine":0.9471}
R52 --> R45 : nearest {"cosine":0.942}
R53 --> R09 : nearest {"cosine":0.9205}
R54 --> R21 : nearest {"cosine":0.9116}
R55 --> R08 : nearest {"cosine":0.9154}
R56 --> R80 : nearest {"cosine":0.9206}
R57 --> R03 : nearest {"cosine":0.9114}
R58 --> R85 : nearest {"cosine":0.8735}
R59 --> R71 : nearest {"cosine":0.9029}
R60 --> R67 : nearest {"cosine":0.8977}
R61 --> R25 : nearest {"cosine":0.8446}
R62 --> R33 : nearest {"cosine":0.8663}
R63 --> R11 : nearest {"cosine":0.9395}
R64 --> R46 : nearest {"cosine":0.8623}
R65 --> R01 : nearest {"cosine":0.8959}
R66 --> R45 : nearest {"cosine":0.8871}
R67 --> R95 : nearest {"cosine":0.9521}
R68 --> R58 : nearest {"cosine":0.8444}
R69 --> R57 : nearest {"cosine":0.9086}
R70 --> R15 : nearest {"cosine":0.8679}
R71 --> R25 : nearest {"cosine":0.9081}
R72 --> R21 : nearest {"cosine":0.8747}
R73 --> R83 : nearest {"cosine":0.8972}
R74 --> R85 : nearest {"cosine":0.9095}
R75 --> R63 : nearest {"cosine":0.928}
R76 --> R20 : nearest {"cosine":0.9293}
R77 --> R40 : nearest {"cosine":0.9}
R78 --> R28 : nearest {"cosine":0.813}
R79 --> R50 : nearest {"cosine":0.913}
R80 --> R35 : nearest {"cosine":0.9672}
R81 --> R84 : nearest {"cosine":0.8602}
R82 --> R50 : nearest {"cosine":0.9635}
R83 --> R73 : nearest {"cosine":0.8972}
R84 --> R69 : nearest {"cosine":0.8954}
R85 --> R74 : nearest {"cosine":0.9095}
R86 --> R03 : nearest {"cosine":0.9093}
R87 --> R47 : nearest {"cosine":0.8293}
R88 --> R24 : nearest {"cosine":0.8659}
R89 --> R29 : nearest {"cosine":0.9162}
R90 --> R70 : nearest {"cosine":0.8436}
R91 --> R73 : nearest {"cosine":0.7801}
R92 --> R63 : nearest {"cosine":0.865}
R93 --> R95 : nearest {"cosine":0.8587}
R94 --> R10 : nearest {"cosine":0.8991}
R95 --> R67 : nearest {"cosine":0.9521}
R96 --> R83 : nearest {"cosine":0.757}
view Reader "Interests" Food History Science
view Reader "Another angle" Fantasy Nature Art
```

Jo picks Finn. Finn picks Mo. Mo picks Finn.

The similarity score works in both directions. The competition is different. I can be the person in the room you have most in common with and still have somebody else I'd rather sit next to.

That arrow from Jo to Finn looks awfully definite. Finn scored 0.90882. Bea came second with 0.90728. There's about 0.0015 between them and I've drawn one a lovely big arrow and left the other out entirely.

Change **Interests** to **Another angle**. I've swapped food, history and science for fantasy, nature and art. I've kept the arrows. Some of them now go halfway across the room.

Try **3D network**. Now the positions are just a way of laying out the links. Switch back to **Interests** and every position has three numbers behind it again.

Or pick your own **X**, **Y** and **Z**. Put Food on X, Science on Y and Art on Z. Which readers have you just put together?

| What I change | What Boba changes |
|---|---|
| Switch off **Food** in the first picture | Who counts as a close match. The pearls stay put. |
| Switch from **Interests** to **Another angle** here | Where the pearls sit. The arrows still connect the same readers. |
| Drag to rotate either picture | Where I'm looking from. The coordinates and the matches stay the same. |

That gives the application two separate decisions. Which relationships should it calculate, and which dimensions should it draw? If rotating a chart changes the recommendation, somewhere those two decisions have got mixed up.

## What happens when the fuzzy edges touch?

I've been rather unfair to Bea. I've taken a relationship which has a strength and turned it into a yes or a no.

Go back to the first picture, press **Reset**, then **Fuzzy edges**. Jo's pearl now has a soft edge. Try a minimum similarity of **0.910**. Nobody touches Jo. At **0.908** Finn does. At **0.907** Bea does too.

I'm giving each reader a little room around their profile. As I lower the score I'm prepared to accept, that room gets bigger. Boba checks for contact in all twelve dimensions. Two fuzzy edges can appear to overlap on your screen simply because you're looking at one through the other.

Do that for every pair of readers and I've got a graph. Each connection carries the similarity score. I could give that graph to [Leiden](https://python.igraph.org/en/latest/api/igraph.Graph.html#community_leiden) to look for communities of readers. The interesting experiment would be to move that slider and see which groups hold together.

## What would you put in the window for Isla?

Another regular, **Isla**, has bought 19 history books and 10 fantasy novels in twelve weeks. I've got a new Roman history and a book about dragons. Which one do I show her?

I'd have gone for the Romans. Then I looked at **when** she bought the books.

Each row below is one reader. The left half shows what they bought in weeks 1–6, the right half in weeks 7–12. Each square is a genre. The more books they bought, the stronger the colour.

Find **Isla**. Tap the darkest square on the left, then the darkest one on the right. The figures underneath show how many books they bought in that genre in each half.

```boba
model "Books bought by genre"
display {"view":"Purchases","focus":"R09"}
R01:Reader "Eva" {"a1":1,"b1":0,"a2":3,"b2":0,"a3":0,"b3":1,"a4":0,"b4":0,"a5":1,"b5":2,"a6":0,"b6":3,"a7":8,"b7":4,"a8":0,"b8":0,"a9":0,"b9":3,"a10":1,"b10":1,"a11":0,"b11":0,"a12":2,"b12":0}
R02:Reader "Tom" {"a1":0,"b1":2,"a2":0,"b2":1,"a3":5,"b3":2,"a4":0,"b4":1,"a5":0,"b5":5,"a6":1,"b6":1,"a7":0,"b7":0,"a8":0,"b8":0,"a9":0,"b9":1,"a10":0,"b10":0,"a11":1,"b11":1,"a12":0,"b12":0}
R03:Reader "Lea" {"a1":2,"b1":1,"a2":1,"b2":0,"a3":6,"b3":3,"a4":1,"b4":0,"a5":0,"b5":2,"a6":2,"b6":2,"a7":0,"b7":3,"a8":0,"b8":0,"a9":0,"b9":2,"a10":0,"b10":1,"a11":1,"b11":1,"a12":1,"b12":1}
R04:Reader "Raj" {"a1":0,"b1":1,"a2":0,"b2":0,"a3":2,"b3":1,"a4":5,"b4":3,"a5":0,"b5":0,"a6":0,"b6":0,"a7":2,"b7":0,"a8":0,"b8":1,"a9":0,"b9":0,"a10":0,"b10":1,"a11":0,"b11":0,"a12":0,"b12":3}
R05:Reader "Nia" {"a1":1,"b1":2,"a2":4,"b2":0,"a3":0,"b3":0,"a4":2,"b4":0,"a5":1,"b5":1,"a6":2,"b6":6,"a7":0,"b7":2,"a8":0,"b8":1,"a9":10,"b9":5,"a10":1,"b10":1,"a11":0,"b11":1,"a12":0,"b12":0}
R06:Reader "Leo" {"a1":0,"b1":0,"a2":7,"b2":2,"a3":1,"b3":0,"a4":1,"b4":2,"a5":0,"b5":0,"a6":0,"b6":1,"a7":1,"b7":0,"a8":2,"b8":0,"a9":1,"b9":3,"a10":1,"b10":0,"a11":0,"b11":2,"a12":1,"b12":2}
R07:Reader "Mei" {"a1":0,"b1":2,"a2":1,"b2":1,"a3":0,"b3":0,"a4":0,"b4":0,"a5":0,"b5":0,"a6":2,"b6":1,"a7":0,"b7":0,"a8":0,"b8":0,"a9":0,"b9":0,"a10":9,"b10":0,"a11":0,"b11":3,"a12":0,"b12":0}
R08:Reader "Sam" {"a1":1,"b1":1,"a2":2,"b2":0,"a3":7,"b3":5,"a4":0,"b4":1,"a5":1,"b5":1,"a6":1,"b6":2,"a7":0,"b7":1,"a8":0,"b8":1,"a9":1,"b9":1,"a10":2,"b10":1,"a11":1,"b11":1,"a12":0,"b12":0}
R09:Reader "Isla" {"a1":2,"b1":2,"a2":16,"b2":3,"a3":2,"b3":1,"a4":1,"b4":0,"a5":0,"b5":1,"a6":0,"b6":1,"a7":0,"b7":1,"a8":1,"b8":1,"a9":1,"b9":0,"a10":0,"b10":1,"a11":1,"b11":9,"a12":0,"b12":0}
R10:Reader "Ben" {"a1":0,"b1":4,"a2":8,"b2":1,"a3":0,"b3":1,"a4":2,"b4":0,"a5":0,"b5":0,"a6":3,"b6":1,"a7":1,"b7":1,"a8":0,"b8":2,"a9":1,"b9":1,"a10":0,"b10":0,"a11":0,"b11":2,"a12":1,"b12":0}
R11:Reader "Amy" {"a1":2,"b1":1,"a2":0,"b2":1,"a3":1,"b3":1,"a4":0,"b4":0,"a5":1,"b5":0,"a6":0,"b6":0,"a7":1,"b7":1,"a8":10,"b8":3,"a9":2,"b9":0,"a10":1,"b10":1,"a11":2,"b11":3,"a12":1,"b12":1}
R12:Reader "Dan" {"a1":0,"b1":2,"a2":0,"b2":1,"a3":5,"b3":1,"a4":0,"b4":4,"a5":2,"b5":1,"a6":1,"b6":0,"a7":0,"b7":1,"a8":2,"b8":1,"a9":0,"b9":1,"a10":0,"b10":1,"a11":2,"b11":1,"a12":1,"b12":1}
R13:Reader "Liv" {"a1":1,"b1":4,"a2":2,"b2":0,"a3":2,"b3":1,"a4":0,"b4":1,"a5":1,"b5":2,"a6":1,"b6":0,"a7":2,"b7":1,"a8":1,"b8":6,"a9":6,"b9":3,"a10":3,"b10":3,"a11":1,"b11":0,"a12":0,"b12":3}
R14:Reader "Gus" {"a1":1,"b1":1,"a2":2,"b2":2,"a3":1,"b3":0,"a4":0,"b4":1,"a5":1,"b5":0,"a6":1,"b6":5,"a7":2,"b7":2,"a8":2,"b8":0,"a9":5,"b9":5,"a10":0,"b10":2,"a11":0,"b11":0,"a12":1,"b12":2}
R15:Reader "Ivy" {"a1":2,"b1":0,"a2":0,"b2":1,"a3":7,"b3":2,"a4":0,"b4":1,"a5":1,"b5":0,"a6":1,"b6":1,"a7":2,"b7":7,"a8":1,"b8":0,"a9":1,"b9":2,"a10":2,"b10":1,"a11":1,"b11":1,"a12":1,"b12":1}
R16:Reader "Jo" {"a1":0,"b1":2,"a2":0,"b2":2,"a3":1,"b3":1,"a4":0,"b4":1,"a5":5,"b5":1,"a6":1,"b6":1,"a7":1,"b7":0,"a8":0,"b8":1,"a9":1,"b9":3,"a10":0,"b10":2,"a11":0,"b11":2,"a12":0,"b12":0}
plot matrix "Purchases" {"before":"a","after":"b","columns":12,"label":"Reader","left":"Weeks 1–6","right":"Weeks 7–12","dimensions":"Crime History SF Travel Food Art Nature Sport Science Poetry Fantasy Music"}
```

History went from **16 books to 3**. Fantasy went from **1 to 9**. I'm leaning towards the dragons now.

Here's what bothers me about the profile I used at the start. Suppose I'd swapped the two six-week periods round. I'd be looking at somebody who'd just got rather keen on history. My twelve numbers for Isla would be identical.

I had the date of every purchase. I threw it away when I added up the books.

Isla's ID is what lets us join those two observations. The dates tell us which came first. Keeping just the latest totals on the customer record would make it impossible to ask what the shop knew about Isla six weeks ago.

## Follow one reader through the crowd

When did Isla start buying all that fantasy? I've wound the clock back to the end of week eight. **Press Play and follow Isla's trail.** The line joins her successive positions. Drag the picture round to see where she started.

I'm counting crime, science fiction and fantasy books. A purchase moves Isla one step along the corresponding axis. On days when she buys none of those, she stays put. The clock carries on.

```boba
model "The last four weeks"
display {"view":"Fiction","labels":false,"focus":"R09","seconds":0.55,"loop":false}
R01:Nature "Eva" {"Crime":1,"SF":0,"Fantasy":0,"History":3,"Travel":0,"Food":2}
R02:SF "Tom" {"Crime":0,"SF":7,"Fantasy":1,"History":0,"Travel":1,"Food":1}
R03:SF "Lea" {"Crime":3,"SF":9,"Fantasy":1,"History":1,"Travel":1,"Food":0}
R04:Travel "Raj" {"Crime":0,"SF":2,"Fantasy":0,"History":0,"Travel":5,"Food":0}
R05:Science "Nia" {"Crime":1,"SF":0,"Fantasy":1,"History":4,"Travel":2,"Food":2}
R06:History "Leo" {"Crime":0,"SF":1,"Fantasy":1,"History":8,"Travel":1,"Food":0}
R07:Poetry "Mei" {"Crime":0,"SF":0,"Fantasy":1,"History":1,"Travel":0,"Food":0}
R08:SF "Sam" {"Crime":1,"SF":10,"Fantasy":1,"History":2,"Travel":1,"Food":1}
R09:History "Isla" {"Crime":3,"SF":2,"Fantasy":1,"History":19,"Travel":1,"Food":1}
R10:History "Ben" {"Crime":0,"SF":0,"Fantasy":1,"History":9,"Travel":2,"Food":0}
R11:Sport "Amy" {"Crime":2,"SF":2,"Fantasy":3,"History":0,"Travel":0,"Food":1}
R12:SF "Dan" {"Crime":1,"SF":6,"Fantasy":3,"History":0,"Travel":0,"Food":3}
R13:Science "Liv" {"Crime":4,"SF":3,"Fantasy":1,"History":2,"Travel":1,"Food":2}
R14:Science "Gus" {"Crime":1,"SF":1,"Fantasy":0,"History":2,"Travel":1,"Food":1}
R15:SF "Ivy" {"Crime":2,"SF":9,"Fantasy":1,"History":1,"Travel":1,"Food":1}
R16:Food "Jo" {"Crime":0,"SF":1,"Fantasy":1,"History":0,"Travel":1,"Food":6}
R17:Fantasy "Cal" {"Crime":1,"SF":2,"Fantasy":14,"History":2,"Travel":0,"Food":2}
R18:History "Ann" {"Crime":0,"SF":1,"Fantasy":0,"History":6,"Travel":1,"Food":0}
R19:Fantasy "Kit" {"Crime":1,"SF":1,"Fantasy":5,"History":1,"Travel":0,"Food":0}
R20:Nature "Zara" {"Crime":2,"SF":0,"Fantasy":0,"History":0,"Travel":0,"Food":1}
R21:History "Ada" {"Crime":1,"SF":3,"Fantasy":1,"History":11,"Travel":2,"Food":0}
R22:Fantasy "Ian" {"Crime":0,"SF":0,"Fantasy":5,"History":1,"Travel":0,"Food":0}
R23:Food "Ali" {"Crime":0,"SF":0,"Fantasy":2,"History":1,"Travel":0,"Food":6}
R24:Crime "Pip" {"Crime":11,"SF":1,"Fantasy":1,"History":1,"Travel":1,"Food":3}
R25:Science "Tess" {"Crime":1,"SF":1,"Fantasy":1,"History":1,"Travel":2,"Food":1}
R26:Fantasy "Bo" {"Crime":0,"SF":0,"Fantasy":6,"History":1,"Travel":0,"Food":2}
R27:Nature "Meg" {"Crime":1,"SF":0,"Fantasy":0,"History":0,"Travel":2,"Food":0}
R28:History "Omar" {"Crime":0,"SF":1,"Fantasy":1,"History":13,"Travel":3,"Food":1}
R29:Fantasy "Eli" {"Crime":0,"SF":0,"Fantasy":10,"History":1,"Travel":0,"Food":1}
R30:SF "Lin" {"Crime":0,"SF":13,"Fantasy":1,"History":0,"Travel":1,"Food":0}
R31:Fantasy "Ray" {"Crime":0,"SF":0,"Fantasy":8,"History":0,"Travel":2,"Food":1}
R32:Art "Asha" {"Crime":2,"SF":1,"Fantasy":0,"History":0,"Travel":0,"Food":0}
R33:History "Cleo" {"Crime":3,"SF":0,"Fantasy":0,"History":5,"Travel":0,"Food":1}
R34:Art "Eve" {"Crime":3,"SF":1,"Fantasy":2,"History":1,"Travel":0,"Food":2}
R35:Art "Kim" {"Crime":0,"SF":0,"Fantasy":0,"History":0,"Travel":0,"Food":3}
R36:Science "Rory" {"Crime":0,"SF":0,"Fantasy":0,"History":2,"Travel":0,"Food":0}
R37:Crime "Sue" {"Crime":5,"SF":0,"Fantasy":0,"History":1,"Travel":1,"Food":0}
R38:Food "Finn" {"Crime":1,"SF":0,"Fantasy":0,"History":3,"Travel":0,"Food":9}
R39:Poetry "Kai" {"Crime":1,"SF":2,"Fantasy":0,"History":0,"Travel":1,"Food":0}
R40:Art "Mae" {"Crime":0,"SF":0,"Fantasy":0,"History":1,"Travel":0,"Food":0}
R41:Art "Liz" {"Crime":3,"SF":0,"Fantasy":1,"History":1,"Travel":2,"Food":1}
R42:Sport "Ari" {"Crime":0,"SF":1,"Fantasy":1,"History":0,"Travel":0,"Food":1}
R43:Crime "Una" {"Crime":6,"SF":1,"Fantasy":2,"History":0,"Travel":2,"Food":2}
R44:Sport "Jan" {"Crime":2,"SF":1,"Fantasy":1,"History":0,"Travel":1,"Food":0}
R45:SF "Al" {"Crime":1,"SF":5,"Fantasy":1,"History":1,"Travel":1,"Food":3}
R46:Travel "Tim" {"Crime":1,"SF":0,"Fantasy":0,"History":1,"Travel":12,"Food":0}
R47:Fantasy "Ash" {"Crime":2,"SF":1,"Fantasy":5,"History":2,"Travel":2,"Food":1}
R48:Food "Mo" {"Crime":0,"SF":1,"Fantasy":1,"History":2,"Travel":0,"Food":8}
R49:Poetry "Rob" {"Crime":2,"SF":1,"Fantasy":0,"History":2,"Travel":1,"Food":3}
R50:Travel "Beth" {"Crime":2,"SF":0,"Fantasy":0,"History":2,"Travel":15,"Food":0}
R51:Science "Max" {"Crime":1,"SF":1,"Fantasy":3,"History":1,"Travel":2,"Food":1}
R52:Food "Bea" {"Crime":1,"SF":2,"Fantasy":2,"History":1,"Travel":1,"Food":9}
R53:History "Jay" {"Crime":0,"SF":1,"Fantasy":0,"History":9,"Travel":0,"Food":2}
R54:History "Fay" {"Crime":1,"SF":0,"Fantasy":1,"History":5,"Travel":0,"Food":0}
R55:SF "Jim" {"Crime":2,"SF":9,"Fantasy":0,"History":2,"Travel":3,"Food":2}
R56:Art "Ed" {"Crime":1,"SF":2,"Fantasy":2,"History":1,"Travel":1,"Food":3}
R57:SF "Joy" {"Crime":1,"SF":6,"Fantasy":0,"History":1,"Travel":1,"Food":1}
R58:Music "Lou" {"Crime":1,"SF":1,"Fantasy":1,"History":2,"Travel":1,"Food":0}
R59:Science "Neil" {"Crime":0,"SF":1,"Fantasy":0,"History":1,"Travel":0,"Food":0}
R60:Poetry "Ted" {"Crime":1,"SF":1,"Fantasy":0,"History":2,"Travel":1,"Food":1}
R61:Science "Lily" {"Crime":1,"SF":0,"Fantasy":1,"History":1,"Travel":3,"Food":4}
R62:Crime "Aliya" {"Crime":11,"SF":0,"Fantasy":0,"History":4,"Travel":2,"Food":1}
R63:Sport "Jem" {"Crime":2,"SF":1,"Fantasy":0,"History":2,"Travel":1,"Food":0}
R64:Travel "Val" {"Crime":0,"SF":0,"Fantasy":1,"History":1,"Travel":8,"Food":0}
R65:Nature "Pat" {"Crime":0,"SF":0,"Fantasy":0,"History":2,"Travel":1,"Food":1}
R66:Food "Mia" {"Crime":1,"SF":1,"Fantasy":0,"History":0,"Travel":2,"Food":9}
R67:Poetry "Rui" {"Crime":1,"SF":0,"Fantasy":0,"History":0,"Travel":1,"Food":1}
R68:Music "Guy" {"Crime":0,"SF":1,"Fantasy":0,"History":2,"Travel":1,"Food":1}
R69:Science "Bill" {"Crime":0,"SF":4,"Fantasy":0,"History":1,"Travel":0,"Food":3}
R70:Nature "Fran" {"Crime":1,"SF":2,"Fantasy":1,"History":1,"Travel":1,"Food":0}
R71:Science "Ken" {"Crime":0,"SF":0,"Fantasy":0,"History":1,"Travel":3,"Food":1}
R72:Nature "Izzy" {"Crime":1,"SF":0,"Fantasy":2,"History":1,"Travel":1,"Food":0}
R73:Food "Len" {"Crime":1,"SF":1,"Fantasy":2,"History":0,"Travel":3,"Food":10}
R74:Music "Hal" {"Crime":2,"SF":4,"Fantasy":0,"History":0,"Travel":1,"Food":1}
R75:Sport "Yaz" {"Crime":0,"SF":1,"Fantasy":2,"History":1,"Travel":1,"Food":0}
R76:Nature "Noa" {"Crime":1,"SF":0,"Fantasy":2,"History":0,"Travel":1,"Food":1}
R77:Art "Leon" {"Crime":1,"SF":1,"Fantasy":1,"History":1,"Travel":1,"Food":1}
R78:Travel "Wes" {"Crime":0,"SF":0,"Fantasy":1,"History":3,"Travel":8,"Food":1}
R79:Travel "Zed" {"Crime":1,"SF":1,"Fantasy":1,"History":1,"Travel":14,"Food":1}
R80:Art "Carl" {"Crime":0,"SF":0,"Fantasy":0,"History":0,"Travel":0,"Food":0}
R81:SF "Ava" {"Crime":0,"SF":3,"Fantasy":1,"History":0,"Travel":0,"Food":1}
R82:Travel "Ana" {"Crime":0,"SF":3,"Fantasy":0,"History":1,"Travel":8,"Food":0}
R83:Food "Dale" {"Crime":2,"SF":1,"Fantasy":0,"History":0,"Travel":0,"Food":9}
R84:Science "Nell" {"Crime":3,"SF":1,"Fantasy":1,"History":1,"Travel":1,"Food":1}
R85:Music "Erin" {"Crime":1,"SF":1,"Fantasy":1,"History":2,"Travel":1,"Food":1}
R86:SF "Pete" {"Crime":3,"SF":10,"Fantasy":0,"History":2,"Travel":0,"Food":1}
R87:Nature "Luke" {"Crime":0,"SF":1,"Fantasy":2,"History":1,"Travel":0,"Food":0}
R88:Crime "Sal" {"Crime":4,"SF":0,"Fantasy":1,"History":2,"Travel":0,"Food":1}
R89:Fantasy "Dee" {"Crime":1,"SF":0,"Fantasy":8,"History":0,"Travel":0,"Food":0}
R90:Nature "Ron" {"Crime":1,"SF":0,"Fantasy":1,"History":1,"Travel":1,"Food":2}
R91:Food "Tony" {"Crime":0,"SF":2,"Fantasy":0,"History":0,"Travel":2,"Food":4}
R92:Sport "Uma" {"Crime":1,"SF":0,"Fantasy":1,"History":1,"Travel":0,"Food":1}
R93:Travel "Kofi" {"Crime":0,"SF":3,"Fantasy":0,"History":1,"Travel":6,"Food":2}
R94:History "Zoe" {"Crime":4,"SF":0,"Fantasy":1,"History":15,"Travel":3,"Food":1}
R95:Poetry "Jen" {"Crime":1,"SF":0,"Fantasy":2,"History":0,"Travel":0,"Food":0}
R96:Travel "Sid" {"Crime":1,"SF":0,"Fantasy":2,"History":1,"Travel":5,"Food":2}
view * "Fiction" Crime SF Fantasy
view * "Nonfiction" History Travel Food
at 2026-11-01
at 2026-11-02
R02 {"Fantasy":2}
R19 {"History":2}
R23 {"SF":1}
R34 {"Fantasy":3}
R35 {"History":1}
R46 {"History":2}
R49 {"Travel":2}
R59 {"Travel":1}
R75 {"Travel":2}
R78 {"Crime":1}
R81 {"History":1}
R83 {"Food":10}
R84 {"Food":2}
R86 {"Travel":1}
R94 {"Crime":5}
at 2026-11-03
R05 {"Crime":2}
R11 {"Fantasy":4}
R17 {"Food":3}
R25 {"Food":2}
R27 {"Travel":3}
R31 {"History":1}
R39 {"Crime":2}
R51 {"Travel":3}
R59 {"Travel":2}
R72 {"History":2}
R75 {"Food":1}
R85 {"Food":2}
R86 {"Crime":4}
R92 {"Fantasy":2}
R96 {"Crime":2}
at 2026-11-04
R07 {"Crime":1}
R09 {"Fantasy":2}
R11 {"Crime":3}
R19 {"Travel":1}
R20 {"Travel":1}
R21 {"Food":1}
R25 {"Crime":2}
R31 {"Fantasy":9}
R33 {"Crime":4}
R34 {"Fantasy":4}
R53 {"Fantasy":1}
R56 {"History":2}
R66 {"Travel":3}
R70 {"Crime":2}
R72 {"History":3}
R76 {"Crime":2}
R78 {"History":4}
R82 {"Crime":1}
R83 {"Travel":1}
R89 {"Fantasy":9}
R90 {"SF":1}
R96 {"Food":3}
at 2026-11-05
R07 {"Fantasy":2}
R09 {"Fantasy":3}
R16 {"Crime":1}
R17 {"Food":4}
R23 {"History":2}
R24 {"Travel":2}
R28 {"History":14}
R30 {"SF":14}
R45 {"Food":4}
R65 {"Fantasy":1}
R68 {"Crime":1}
R71 {"SF":1}
R72 {"Food":1}
R73 {"Travel":4}
R78 {"History":5}
R82 {"Travel":9}
R89 {"Fantasy":10}
at 2026-11-06
R02 {"Crime":1}
R04 {"Crime":1}
R24 {"Crime":12}
R27 {"Crime":2}
R58 {"History":3}
R62 {"Crime":12}
R63 {"Fantasy":1}
R69 {"SF":5}
R73 {"Travel":5}
R83 {"SF":2}
R89 {"Fantasy":11}
R90 {"Food":3}
R92 {"Food":2}
at 2026-11-07
R02 {"Food":2}
R10 {"SF":1}
R21 {"Crime":2}
R27 {"Food":1}
R30 {"Fantasy":2}
R32 {"History":1}
R33 {"Crime":5}
R39 {"SF":3}
R43 {"SF":2}
R48 {"SF":2}
R56 {"Fantasy":3}
R74 {"SF":5}
R79 {"Food":2}
R83 {"Travel":2}
R84 {"Crime":4}
R89 {"Fantasy":12}
R90 {"Travel":2}
at 2026-11-08
R01 {"SF":1}
R07 {"History":2}
R09 {"Fantasy":4}
R10 {"Crime":1}
R16 {"History":1}
R17 {"Travel":1}
R56 {"SF":3}
R58 {"History":4}
R59 {"SF":2}
R65 {"Food":2}
R82 {"Travel":10}
R83 {"Travel":3}
R88 {"Food":2}
R89 {"Fantasy":13}
R92 {"Food":3}
R96 {"Crime":3}
at 2026-11-09
R09 {"Fantasy":5}
R14 {"History":3}
R15 {"Fantasy":2}
R28 {"Fantasy":2}
R29 {"Crime":1}
R34 {"SF":2}
R37 {"SF":1}
R41 {"History":2}
R43 {"Fantasy":3}
R53 {"Fantasy":2}
R59 {"SF":3}
R61 {"Food":5}
R65 {"Fantasy":2}
R66 {"SF":2}
R72 {"History":4}
R80 {"Travel":1}
R83 {"Travel":4}
R96 {"Fantasy":3}
at 2026-11-10
R07 {"Crime":2}
R09 {"Fantasy":6}
R12 {"Travel":1}
R14 {"Crime":2}
R21 {"SF":4}
R27 {"History":1}
R39 {"SF":4}
R43 {"Fantasy":4}
R45 {"Food":5}
R53 {"Fantasy":3}
R55 {"SF":10}
R59 {"Crime":1}
R66 {"Crime":2}
R75 {"Travel":3}
R80 {"SF":1}
R81 {"History":2}
R82 {"Travel":11}
R94 {"Travel":4}
at 2026-11-11
R06 {"Travel":2}
R08 {"Food":2}
R19 {"Travel":2}
R24 {"History":2}
R25 {"SF":2}
R27 {"Crime":3}
R46 {"Food":1}
R54 {"Travel":1}
R58 {"Crime":2}
R60 {"Crime":2}
R71 {"History":2}
R78 {"History":6}
R79 {"Fantasy":2}
R80 {"Food":1}
R96 {"SF":1}
at 2026-11-12
R09 {"Fantasy":7}
R10 {"Crime":2}
R20 {"Travel":2}
R21 {"Fantasy":2}
R23 {"SF":2}
R32 {"Crime":3}
R41 {"SF":1}
R54 {"SF":1}
R59 {"History":2}
R62 {"Food":2}
R73 {"Food":11}
R74 {"Travel":2}
R79 {"Food":3}
R87 {"Food":1}
R94 {"Travel":5}
R95 {"Travel":1}
at 2026-11-13
R11 {"Fantasy":5}
R18 {"SF":2}
R19 {"Travel":3}
R28 {"History":15}
R30 {"Food":1}
R31 {"Crime":1}
R32 {"History":2}
R36 {"SF":1}
R38 {"Crime":2}
R49 {"Travel":3}
R52 {"Crime":2}
R53 {"Fantasy":4}
R75 {"Crime":1}
R80 {"History":1}
R82 {"Travel":12}
R84 {"SF":2}
R86 {"Fantasy":1}
R94 {"Crime":6}
at 2026-11-14
R02 {"History":1}
R04 {"SF":3}
R09 {"Crime":4}
R12 {"Crime":2}
R28 {"History":16}
R30 {"Food":2}
R31 {"History":2}
R40 {"Travel":1}
R46 {"SF":1}
R58 {"History":5}
R61 {"Food":6}
R63 {"History":3}
R94 {"Crime":7}
R95 {"Travel":2}
at 2026-11-15
R02 {"Food":3}
R13 {"Food":3}
R24 {"SF":2}
R28 {"History":17}
R39 {"SF":5}
R45 {"Food":6}
R52 {"Food":10}
R56 {"History":3}
R66 {"SF":3}
R69 {"SF":6}
R70 {"Fantasy":2}
R79 {"History":2}
R83 {"Travel":5}
R86 {"Travel":2}
R88 {"Crime":5}
R94 {"Crime":8}
at 2026-11-16
R03 {"Food":1}
R09 {"Fantasy":8}
R21 {"Fantasy":3}
R41 {"Food":2}
R45 {"Food":7}
R50 {"SF":1}
R61 {"History":2}
R68 {"History":3}
R71 {"SF":2}
R75 {"SF":2}
R79 {"Food":4}
R80 {"Food":2}
at 2026-11-17
R04 {"Travel":6}
R08 {"Crime":2}
R09 {"Fantasy":9}
R12 {"History":1}
R14 {"History":4}
R21 {"Fantasy":4}
R25 {"Crime":3}
R30 {"SF":15}
R35 {"Fantasy":1}
R37 {"SF":2}
R39 {"Crime":3}
R49 {"History":3}
R56 {"History":4}
R58 {"History":6}
R59 {"SF":4}
R60 {"History":3}
R64 {"Crime":1}
R66 {"SF":4}
R72 {"History":5}
R76 {"Fantasy":3}
R77 {"Fantasy":2}
R80 {"Food":3}
R83 {"Travel":6}
R84 {"SF":3}
R86 {"Travel":3}
R96 {"Crime":4}
at 2026-11-18
R02 {"Food":4}
R08 {"Fantasy":2}
R11 {"History":1}
R16 {"SF":2}
R23 {"Fantasy":3}
R29 {"Food":2}
R30 {"Crime":1}
R33 {"Food":2}
R34 {"Travel":1}
R39 {"SF":6}
R46 {"Crime":2}
R48 {"Travel":1}
R49 {"History":4}
R58 {"History":7}
R66 {"SF":5}
R67 {"Crime":2}
R68 {"Travel":2}
R69 {"SF":7}
R72 {"SF":1}
R74 {"Food":2}
R87 {"SF":2}
R92 {"Food":4}
R95 {"Travel":3}
at 2026-11-19
R01 {"Food":3}
R06 {"History":9}
R27 {"Travel":4}
R49 {"History":5}
R58 {"History":8}
R66 {"SF":6}
R75 {"SF":3}
R79 {"Food":5}
R83 {"Travel":7}
R92 {"History":2}
R94 {"Crime":9}
R96 {"History":2}
at 2026-11-20
R05 {"Crime":3}
R12 {"Travel":2}
R20 {"SF":1}
R24 {"SF":3}
R40 {"Fantasy":1}
R41 {"History":3}
R42 {"SF":2}
R43 {"Fantasy":5}
R50 {"Food":1}
R56 {"History":5}
R57 {"SF":7}
R61 {"History":3}
R62 {"Travel":3}
R66 {"SF":7}
R69 {"SF":8}
R72 {"Travel":2}
R74 {"Travel":3}
R80 {"History":2}
R83 {"Travel":8}
R84 {"SF":4}
R94 {"SF":1}
R96 {"Crime":5}
at 2026-11-21
R02 {"Food":5}
R03 {"Food":2}
R10 {"Crime":3}
R28 {"History":18}
R29 {"Food":3}
R33 {"Food":3}
R36 {"Fantasy":1}
R41 {"History":4}
R45 {"Travel":2}
R46 {"History":3}
R52 {"Crime":3}
R63 {"Fantasy":2}
R65 {"SF":1}
R66 {"Travel":4}
R69 {"Crime":1}
R71 {"SF":3}
R80 {"History":3}
R82 {"Travel":13}
R83 {"Travel":9}
R86 {"Food":2}
R91 {"Travel":3}
R94 {"Crime":10}
R96 {"Food":4}
at 2026-11-22
R09 {"SF":3}
R12 {"Travel":3}
R17 {"Food":5}
R29 {"Travel":1}
R33 {"Food":4}
R34 {"Food":3}
R55 {"SF":11}
R73 {"Travel":6}
R78 {"History":7}
R79 {"Food":6}
R82 {"Travel":14}
R84 {"SF":5}
R86 {"Crime":5}
R89 {"Fantasy":14}
at 2026-11-23
R03 {"Fantasy":2}
R07 {"Fantasy":3}
R10 {"Crime":4}
R28 {"Travel":4}
R29 {"Food":4}
R31 {"Crime":2}
R41 {"History":5}
R45 {"Food":8}
R53 {"History":10}
R54 {"Fantasy":2}
R65 {"Crime":1}
R66 {"SF":8}
R67 {"Fantasy":1}
R72 {"History":6}
R78 {"History":8}
R84 {"History":2}
R85 {"History":3}
R91 {"Crime":1}
R92 {"Food":5}
at 2026-11-24
R06 {"Travel":3}
R16 {"History":2}
R38 {"Travel":1}
R41 {"History":6}
R55 {"Fantasy":1}
R56 {"Crime":2}
R63 {"Fantasy":3}
R65 {"History":3}
R66 {"SF":9}
R83 {"Food":11}
R84 {"SF":6}
R92 {"Food":6}
at 2026-11-25
R08 {"SF":11}
R10 {"Fantasy":2}
R18 {"Travel":2}
R24 {"Crime":13}
R28 {"SF":2}
R33 {"Crime":6}
R41 {"History":7}
R44 {"Fantasy":2}
R45 {"Food":9}
R56 {"Fantasy":4}
R59 {"SF":5}
R60 {"Crime":3}
R62 {"SF":1}
R72 {"History":7}
R84 {"SF":7}
R87 {"Crime":1}
R92 {"Food":7}
R94 {"Crime":11}
R95 {"SF":1}
at 2026-11-26
R12 {"Travel":4}
R13 {"Crime":5}
R17 {"Food":6}
R27 {"History":2}
R29 {"Travel":2}
R30 {"Crime":2}
R34 {"Fantasy":5}
R43 {"Fantasy":6}
R51 {"History":2}
R61 {"History":4}
R73 {"Travel":7}
R74 {"Fantasy":1}
R83 {"Travel":10}
R95 {"History":1}
at 2026-11-27
R04 {"Travel":7}
R20 {"History":1}
R24 {"Food":4}
R27 {"Crime":4}
R33 {"Food":5}
R39 {"SF":7}
R41 {"History":8}
R45 {"Food":10}
R46 {"Crime":3}
R52 {"Travel":2}
R56 {"Fantasy":5}
R58 {"History":9}
R60 {"Crime":4}
R61 {"History":5}
R73 {"Travel":8}
R76 {"Food":2}
R80 {"Crime":1}
R85 {"SF":2}
R86 {"Travel":4}
R94 {"Crime":12}
at 2026-11-28
R02 {"Crime":2}
R08 {"SF":12}
R16 {"Fantasy":2}
R18 {"Crime":1}
R25 {"Food":3}
R28 {"History":19}
R32 {"History":3}
R42 {"Fantasy":2}
R43 {"Fantasy":7}
R53 {"Food":3}
R56 {"History":6}
R65 {"SF":2}
R75 {"History":2}
R80 {"Food":4}
R82 {"Travel":15}
R85 {"SF":3}
R94 {"Crime":13}
R95 {"Travel":4}
at 2026-11-29
R04 {"Travel":8}
R06 {"Fantasy":2}
R09 {"Fantasy":10}
R16 {"Crime":2}
R22 {"Fantasy":6}
R29 {"Fantasy":11}
R30 {"SF":16}
R43 {"Fantasy":8}
R49 {"History":6}
R56 {"History":7}
R58 {"History":10}
R59 {"SF":6}
R69 {"History":2}
R72 {"History":8}
R82 {"Travel":16}
R84 {"Food":3}
R85 {"Food":3}
R86 {"History":3}
R92 {"Food":8}
R94 {"Crime":14}
R96 {"History":3}
```

Over those four weeks Isla goes from (3, 2, 1) to (4, 3, 10). Leave the clock at the end and switch **Fiction** to **Nonfiction**. Where's her trail gone?

I've asked for history, travel and food. Isla starts at (19, 1, 1) and finishes at (19, 1, 1). Every day in between has exactly the same coordinates.

That's nine more fantasy books, one crime novel and one science fiction book. Eleven. The other two purchases were a book of poetry and a book about nature. Neither view shows those.

I've just managed to make all thirteen purchases invisible in **Nonfiction** by changing three words in my article.

Here's the bit of Markdown which did it.

```text
view * "Fiction" Crime SF Fantasy
view * "Nonfiction" History Travel Food
```

Stay in **Nonfiction** and set **Size** to **Fantasy**. Replay it. Isla grows without going anywhere.

Now leave the clock at the end. Set **Y** to **Δ Fantasy** and **Z** to **Time**. The Δ means change since the start of the replay. Follow the line from **Start**. The flat stretches are days passing without a fantasy purchase. By the end she's nine books up in 28 days.

I can just as easily put **Δ Crime** on X, **Δ Fantasy** on Y and **Δ SF** on Z. Now I'm plotting one change against another. Time still tells me which order to join the observations in. It doesn't have to occupy an axis.

That's what I mean by **drift**. Isla's buying habits can change along any of those dimensions. Rotating the picture or swapping the axes changes what I can see of it.

This is why I wanted Boba in the Markdown I use to write the blog. With two screenshots I'd have had to choose which reader you followed, which dates you saw and which three things you were allowed to notice.

## Which book sells like *Roman Roads*?

I've got a history book and a crime novel that nobody bought together. Why on earth would I put them next to one another?

This time each pearl is a **book**. I've taken 120 titles and counted how many copies each sold every week for twelve weeks. *Roman Roads* sold four copies in week one. *Cold Case* sold six. Then sales of both pretty much dried up.

**Drag the slider under the map from 3 to 12.** Watch the orange pearls turn teal. Each one that turns teal has recovered a closest match it had when I used all twelve weeks.

```boba
model "120 titles · 12 weeks"
display {"view":"Similarity","focus":"History-1","labels":false}
Crime-1:Crime "Cold Case" {"v1":6,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":1,"v9":0,"v10":0,"v11":0,"v12":0}
History-1:History "Roman Roads" {"v1":4,"v2":0,"v3":0,"v4":0,"v5":0,"v6":1,"v7":0,"v8":1,"v9":0,"v10":1,"v11":0,"v12":0}
SF-1:SF "Ion Storm" {"v1":3,"v2":3,"v3":1,"v4":0,"v5":0,"v6":0,"v7":0,"v8":1,"v9":1,"v10":1,"v11":1,"v12":2}
Travel-1:Travel "Night Trains" {"v1":5,"v2":5,"v3":0,"v4":1,"v5":0,"v6":0,"v7":0,"v8":0,"v9":1,"v10":0,"v11":0,"v12":1}
Food-1:Food "Hot Soup" {"v1":3,"v2":1,"v3":0,"v4":0,"v5":0,"v6":2,"v7":1,"v8":0,"v9":0,"v10":0,"v11":1,"v12":0}
Art-1:Art "Still Life" {"v1":7,"v2":2,"v3":0,"v4":1,"v5":0,"v6":1,"v7":2,"v8":1,"v9":0,"v10":1,"v11":1,"v12":1}
Nature-1:Nature "The Orchard" {"v1":9,"v2":2,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":1,"v9":2,"v10":0,"v11":1,"v12":0}
Sport-1:Sport "Extra Time" {"v1":8,"v2":1,"v3":0,"v4":0,"v5":0,"v6":0,"v7":2,"v8":0,"v9":0,"v10":1,"v11":0,"v12":0}
Science-1:Science "Gravity" {"v1":7,"v2":1,"v3":0,"v4":0,"v5":1,"v6":0,"v7":0,"v8":0,"v9":0,"v10":0,"v11":0,"v12":1}
Poetry-1:Poetry "Frost" {"v1":1,"v2":1,"v3":1,"v4":0,"v5":0,"v6":0,"v7":1,"v8":0,"v9":1,"v10":1,"v11":0,"v12":0}
Fantasy-1:Fantasy "Dragon Song" {"v1":6,"v2":0,"v3":1,"v4":1,"v5":1,"v6":0,"v7":1,"v8":0,"v9":1,"v10":0,"v11":0,"v12":0}
Music-1:Music "Blue Notes" {"v1":7,"v2":0,"v3":1,"v4":1,"v5":1,"v6":1,"v7":0,"v8":0,"v9":1,"v10":0,"v11":0,"v12":0}
Crime-2:Crime "The Alibi" {"v1":0,"v2":2,"v3":3,"v4":0,"v5":0,"v6":1,"v7":1,"v8":0,"v9":0,"v10":0,"v11":0,"v12":0}
History-2:History "Lost Kings" {"v1":1,"v2":5,"v3":6,"v4":0,"v5":1,"v6":1,"v7":2,"v8":1,"v9":1,"v10":1,"v11":1,"v12":0}
SF-2:SF "Red Shift" {"v1":0,"v2":6,"v3":4,"v4":0,"v5":2,"v6":0,"v7":0,"v8":1,"v9":0,"v10":0,"v11":0,"v12":0}
Travel-2:Travel "Kyoto" {"v1":0,"v2":5,"v3":4,"v4":1,"v5":0,"v6":1,"v7":0,"v8":0,"v9":0,"v10":1,"v11":0,"v12":0}
Food-2:Food "Bread" {"v1":1,"v2":4,"v3":2,"v4":2,"v5":0,"v6":0,"v7":2,"v8":1,"v9":0,"v10":0,"v11":0,"v12":1}
Art-2:Art "Inks" {"v1":0,"v2":5,"v3":4,"v4":0,"v5":1,"v6":0,"v7":0,"v8":0,"v9":2,"v10":0,"v11":0,"v12":0}
Nature-2:Nature "Woodland" {"v1":0,"v2":7,"v3":3,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":1,"v11":1,"v12":0}
Sport-2:Sport "The Crease" {"v1":1,"v2":4,"v3":2,"v4":0,"v5":1,"v6":0,"v7":1,"v8":0,"v9":0,"v10":1,"v11":1,"v12":0}
Science-2:Science "Deep Time" {"v1":1,"v2":5,"v3":4,"v4":1,"v5":0,"v6":1,"v7":0,"v8":2,"v9":0,"v10":1,"v11":1,"v12":1}
Poetry-2:Poetry "Salt" {"v1":1,"v2":1,"v3":2,"v4":0,"v5":0,"v6":0,"v7":1,"v8":1,"v9":0,"v10":0,"v11":0,"v12":0}
Fantasy-2:Fantasy "The Tower" {"v1":1,"v2":6,"v3":1,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":0,"v11":1,"v12":0}
Music-2:Music "The Fugue" {"v1":0,"v2":3,"v3":0,"v4":1,"v5":0,"v6":0,"v7":0,"v8":2,"v9":0,"v10":0,"v11":2,"v12":0}
Crime-3:Crime "No Witness" {"v1":1,"v2":0,"v3":1,"v4":0,"v5":0,"v6":1,"v7":0,"v8":0,"v9":1,"v10":1,"v11":0,"v12":0}
History-3:History "Silk Routes" {"v1":1,"v2":0,"v3":5,"v4":3,"v5":0,"v6":1,"v7":0,"v8":0,"v9":0,"v10":1,"v11":0,"v12":0}
SF-3:SF "First Contact" {"v1":0,"v2":0,"v3":2,"v4":6,"v5":0,"v6":0,"v7":0,"v8":1,"v9":1,"v10":0,"v11":0,"v12":0}
Travel-3:Travel "The Alps" {"v1":0,"v2":1,"v3":1,"v4":9,"v5":0,"v6":1,"v7":0,"v8":0,"v9":0,"v10":0,"v11":0,"v12":0}
Food-3:Food "Citrus" {"v1":0,"v2":0,"v3":2,"v4":6,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":0,"v11":0,"v12":1}
Art-3:Art "Blue" {"v1":0,"v2":0,"v3":2,"v4":7,"v5":1,"v6":0,"v7":0,"v8":1,"v9":0,"v10":1,"v11":0,"v12":0}
Nature-3:Nature "Wild Bees" {"v1":0,"v2":0,"v3":3,"v4":2,"v5":0,"v6":0,"v7":0,"v8":0,"v9":1,"v10":0,"v11":0,"v12":1}
Sport-3:Sport "Open Water" {"v1":0,"v2":0,"v3":2,"v4":6,"v5":0,"v6":0,"v7":0,"v8":2,"v9":0,"v10":0,"v11":0,"v12":0}
Science-3:Science "Atoms" {"v1":0,"v2":0,"v3":5,"v4":5,"v5":0,"v6":1,"v7":0,"v8":1,"v9":0,"v10":0,"v11":1,"v12":0}
Poetry-3:Poetry "At Dusk" {"v1":2,"v2":0,"v3":4,"v4":3,"v5":0,"v6":0,"v7":1,"v8":0,"v9":0,"v10":0,"v11":0,"v12":0}
Fantasy-3:Fantasy "The Oracle" {"v1":0,"v2":0,"v3":4,"v4":6,"v5":1,"v6":1,"v7":0,"v8":0,"v9":1,"v10":0,"v11":0,"v12":1}
Music-3:Music "Jazz" {"v1":0,"v2":0,"v3":4,"v4":5,"v5":0,"v6":0,"v7":3,"v8":1,"v9":0,"v10":0,"v11":0,"v12":0}
Crime-4:Crime "Black Ice" {"v1":1,"v2":0,"v3":0,"v4":0,"v5":6,"v6":0,"v7":0,"v8":1,"v9":0,"v10":1,"v11":0,"v12":0}
History-4:History "The Levellers" {"v1":0,"v2":0,"v3":1,"v4":2,"v5":7,"v6":1,"v7":1,"v8":1,"v9":1,"v10":0,"v11":0,"v12":0}
SF-4:SF "Star Maps" {"v1":0,"v2":1,"v3":0,"v4":1,"v5":5,"v6":1,"v7":0,"v8":2,"v9":0,"v10":0,"v11":1,"v12":0}
Travel-4:Travel "On Foot" {"v1":2,"v2":1,"v3":0,"v4":3,"v5":2,"v6":2,"v7":0,"v8":1,"v9":1,"v10":0,"v11":1,"v12":1}
Food-4:Food "Spices" {"v1":0,"v2":0,"v3":0,"v4":3,"v5":5,"v6":1,"v7":0,"v8":1,"v9":0,"v10":2,"v11":0,"v12":0}
Art-4:Art "Watercolour" {"v1":1,"v2":1,"v3":0,"v4":0,"v5":7,"v6":0,"v7":0,"v8":1,"v9":0,"v10":0,"v11":0,"v12":1}
Nature-4:Nature "Seabirds" {"v1":1,"v2":0,"v3":0,"v4":1,"v5":2,"v6":0,"v7":0,"v8":1,"v9":0,"v10":0,"v11":0,"v12":0}
Sport-4:Sport "The Tour" {"v1":0,"v2":0,"v3":0,"v4":1,"v5":6,"v6":2,"v7":0,"v8":2,"v9":0,"v10":0,"v11":1,"v12":0}
Science-4:Science "Light" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":5,"v6":2,"v7":1,"v8":2,"v9":2,"v10":0,"v11":2,"v12":0}
Poetry-4:Poetry "Quiet Rooms" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":4,"v6":0,"v7":1,"v8":0,"v9":1,"v10":1,"v11":0,"v12":0}
Fantasy-4:Fantasy "Wyrm" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":1,"v6":0,"v7":0,"v8":0,"v9":0,"v10":3,"v11":0,"v12":2}
Music-4:Music "Opera" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":5,"v6":3,"v7":0,"v8":0,"v9":0,"v10":0,"v11":0,"v12":0}
Crime-5:Crime "The Wharf" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":1,"v7":5,"v8":0,"v9":0,"v10":0,"v11":1,"v12":0}
History-5:History "Iron Age" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":0,"v6":3,"v7":4,"v8":0,"v9":1,"v10":0,"v11":0,"v12":0}
SF-5:SF "Moonbase" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":3,"v7":0,"v8":0,"v9":0,"v10":1,"v11":0,"v12":1}
Travel-5:Travel "The Isles" {"v1":1,"v2":1,"v3":0,"v4":0,"v5":0,"v6":10,"v7":8,"v8":1,"v9":0,"v10":0,"v11":0,"v12":0}
Food-5:Food "Slow Cooking" {"v1":0,"v2":2,"v3":0,"v4":0,"v5":0,"v6":4,"v7":1,"v8":1,"v9":2,"v10":0,"v11":0,"v12":0}
Art-5:Art "The Nude" {"v1":1,"v2":0,"v3":1,"v4":0,"v5":1,"v6":3,"v7":4,"v8":0,"v9":1,"v10":0,"v11":0,"v12":0}
Nature-5:Nature "The River" {"v1":1,"v2":1,"v3":0,"v4":0,"v5":0,"v6":2,"v7":2,"v8":1,"v9":0,"v10":0,"v11":0,"v12":0}
Sport-5:Sport "Downhill" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":4,"v8":0,"v9":1,"v10":1,"v11":0,"v12":0}
Science-5:Science "Dark Matter" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":1,"v7":5,"v8":0,"v9":0,"v10":0,"v11":0,"v12":0}
Poetry-5:Poetry "The Garden" {"v1":2,"v2":1,"v3":0,"v4":0,"v5":0,"v6":3,"v7":2,"v8":1,"v9":0,"v10":0,"v11":1,"v12":1}
Fantasy-5:Fantasy "Spellbound" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":2,"v7":4,"v8":0,"v9":0,"v10":0,"v11":0,"v12":0}
Music-5:Music "The Quartet" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":1,"v6":4,"v7":2,"v8":0,"v9":1,"v10":0,"v11":0,"v12":2}
Crime-6:Crime "Thin Air" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":3,"v8":4,"v9":0,"v10":0,"v11":0,"v12":1}
History-6:History "The Border" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":1,"v6":0,"v7":2,"v8":5,"v9":0,"v10":0,"v11":0,"v12":1}
SF-6:SF "Far Orbit" {"v1":0,"v2":1,"v3":1,"v4":0,"v5":1,"v6":0,"v7":1,"v8":5,"v9":0,"v10":0,"v11":0,"v12":0}
Travel-6:Travel "Lisbon" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":3,"v8":7,"v9":1,"v10":0,"v11":0,"v12":1}
Food-6:Food "Baking" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":6,"v8":4,"v9":0,"v10":1,"v11":0,"v12":0}
Art-6:Art "Landscapes" {"v1":2,"v2":0,"v3":1,"v4":1,"v5":0,"v6":0,"v7":4,"v8":6,"v9":0,"v10":2,"v11":1,"v12":0}
Nature-6:Nature "High Peaks" {"v1":0,"v2":0,"v3":1,"v4":1,"v5":0,"v6":1,"v7":4,"v8":6,"v9":1,"v10":1,"v11":0,"v12":1}
Sport-6:Sport "Match Day" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":0,"v6":0,"v7":4,"v8":6,"v9":1,"v10":0,"v11":0,"v12":0}
Science-6:Science "Cells" {"v1":0,"v2":0,"v3":0,"v4":2,"v5":0,"v6":0,"v7":2,"v8":5,"v9":0,"v10":1,"v11":1,"v12":2}
Poetry-6:Poetry "Glass" {"v1":1,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":3,"v8":3,"v9":0,"v10":0,"v11":0,"v12":0}
Fantasy-6:Fantasy "Elfland" {"v1":1,"v2":1,"v3":0,"v4":0,"v5":1,"v6":0,"v7":3,"v8":1,"v9":0,"v10":1,"v11":0,"v12":0}
Music-6:Music "Bass Lines" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":3,"v8":2,"v9":0,"v10":0,"v11":0,"v12":0}
Crime-7:Crime "The Informant" {"v1":0,"v2":1,"v3":1,"v4":1,"v5":1,"v6":0,"v7":3,"v8":1,"v9":7,"v10":0,"v11":0,"v12":0}
History-7:History "The Raj" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":1,"v9":4,"v10":1,"v11":0,"v12":1}
SF-7:SF "Beacon" {"v1":0,"v2":1,"v3":0,"v4":2,"v5":2,"v6":0,"v7":1,"v8":1,"v9":3,"v10":0,"v11":0,"v12":0}
Travel-7:Travel "The Danube" {"v1":0,"v2":1,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":7,"v10":1,"v11":0,"v12":0}
Food-7:Food "Tapas" {"v1":0,"v2":0,"v3":0,"v4":2,"v5":0,"v6":0,"v7":1,"v8":3,"v9":7,"v10":0,"v11":1,"v12":0}
Art-7:Art "The Studio" {"v1":0,"v2":1,"v3":0,"v4":1,"v5":0,"v6":0,"v7":1,"v8":3,"v9":3,"v10":1,"v11":0,"v12":0}
Nature-7:Nature "Rock Pools" {"v1":2,"v2":1,"v3":0,"v4":0,"v5":2,"v6":0,"v7":1,"v8":3,"v9":2,"v10":1,"v11":0,"v12":0}
Sport-7:Sport "The Ring" {"v1":0,"v2":0,"v3":1,"v4":1,"v5":0,"v6":0,"v7":0,"v8":0,"v9":3,"v10":0,"v11":0,"v12":0}
Science-7:Science "Weather" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":0,"v6":0,"v7":0,"v8":5,"v9":5,"v10":1,"v11":0,"v12":0}
Poetry-7:Poetry "Small Hours" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":1,"v6":0,"v7":0,"v8":3,"v9":4,"v10":0,"v11":0,"v12":2}
Fantasy-7:Fantasy "Wild Magic" {"v1":1,"v2":1,"v3":0,"v4":0,"v5":0,"v6":1,"v7":0,"v8":2,"v9":3,"v10":0,"v11":0,"v12":0}
Music-7:Music "Chords" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":1,"v6":0,"v7":1,"v8":2,"v9":5,"v10":0,"v11":0,"v12":0}
Crime-8:Crime "High Tide" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":1,"v8":0,"v9":0,"v10":5,"v11":1,"v12":0}
History-8:History "The Picts" {"v1":1,"v2":0,"v3":0,"v4":1,"v5":1,"v6":1,"v7":0,"v8":2,"v9":1,"v10":4,"v11":3,"v12":1}
SF-8:SF "Second Sun" {"v1":0,"v2":1,"v3":0,"v4":1,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":6,"v11":3,"v12":0}
Travel-8:Travel "Northbound" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":7,"v11":3,"v12":0}
Food-8:Food "Good Eggs" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":1,"v6":0,"v7":0,"v8":1,"v9":1,"v10":4,"v11":2,"v12":0}
Art-8:Art "Etching" {"v1":0,"v2":1,"v3":1,"v4":0,"v5":0,"v6":1,"v7":0,"v8":0,"v9":1,"v10":5,"v11":1,"v12":0}
Nature-8:Nature "Pond Life" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":1,"v8":0,"v9":0,"v10":5,"v11":1,"v12":0}
Sport-8:Sport "Rally" {"v1":1,"v2":1,"v3":0,"v4":0,"v5":0,"v6":0,"v7":1,"v8":0,"v9":2,"v10":4,"v11":4,"v12":2}
Science-8:Science "The Genome" {"v1":1,"v2":1,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":7,"v11":1,"v12":0}
Poetry-8:Poetry "Ash" {"v1":1,"v2":1,"v3":1,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":2,"v10":10,"v11":2,"v12":2}
Fantasy-8:Fantasy "The Crown" {"v1":0,"v2":1,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":1,"v11":6,"v12":0}
Music-8:Music "Singing" {"v1":0,"v2":1,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":6,"v11":2,"v12":0}
Crime-9:Crime "After Dark" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":1,"v8":0,"v9":1,"v10":0,"v11":3,"v12":4}
History-9:History "The Guilds" {"v1":0,"v2":3,"v3":0,"v4":0,"v5":1,"v6":2,"v7":0,"v8":1,"v9":0,"v10":1,"v11":3,"v12":9}
SF-9:SF "Signal Lost" {"v1":0,"v2":0,"v3":0,"v4":2,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":0,"v11":7,"v12":2}
Travel-9:Travel "Java" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":1,"v6":0,"v7":0,"v8":0,"v9":2,"v10":0,"v11":8,"v12":2}
Food-9:Food "Pickles" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":1,"v10":0,"v11":4,"v12":4}
Art-9:Art "Clay" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":1,"v7":0,"v8":1,"v9":0,"v10":0,"v11":3,"v12":3}
Nature-9:Nature "Migrations" {"v1":0,"v2":0,"v3":3,"v4":1,"v5":1,"v6":1,"v7":1,"v8":0,"v9":0,"v10":0,"v11":0,"v12":4}
Sport-9:Sport "Fast Lane" {"v1":1,"v2":0,"v3":0,"v4":1,"v5":0,"v6":1,"v7":0,"v8":0,"v9":0,"v10":1,"v11":4,"v12":6}
Science-9:Science "The Brain" {"v1":1,"v2":0,"v3":0,"v4":1,"v5":1,"v6":0,"v7":0,"v8":0,"v9":0,"v10":2,"v11":5,"v12":3}
Poetry-9:Poetry "Winter Light" {"v1":1,"v2":0,"v3":2,"v4":1,"v5":0,"v6":0,"v7":0,"v8":0,"v9":0,"v10":0,"v11":5,"v12":1}
Fantasy-9:Fantasy "The Portal" {"v1":0,"v2":0,"v3":1,"v4":0,"v5":0,"v6":0,"v7":1,"v8":0,"v9":0,"v10":0,"v11":1,"v12":2}
Music-9:Music "Rhythm" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":1,"v8":1,"v9":0,"v10":2,"v11":5,"v12":2}
Crime-10:Crime "Cell 17" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":1,"v10":0,"v11":0,"v12":3}
History-10:History "Early Rome" {"v1":1,"v2":0,"v3":1,"v4":0,"v5":1,"v6":1,"v7":0,"v8":0,"v9":0,"v10":0,"v11":0,"v12":5}
SF-10:SF "Offworld" {"v1":1,"v2":0,"v3":1,"v4":0,"v5":0,"v6":2,"v7":0,"v8":0,"v9":0,"v10":0,"v11":0,"v12":3}
Travel-10:Travel "Ferry Tales" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":0,"v7":0,"v8":0,"v9":2,"v10":0,"v11":1,"v12":2}
Food-10:Food "Street Food" {"v1":1,"v2":0,"v3":2,"v4":0,"v5":0,"v6":1,"v7":0,"v8":1,"v9":0,"v10":1,"v11":1,"v12":3}
Art-10:Art "Portraits" {"v1":1,"v2":0,"v3":0,"v4":1,"v5":0,"v6":2,"v7":0,"v8":0,"v9":0,"v10":0,"v11":0,"v12":2}
Nature-10:Nature "Badgers" {"v1":2,"v2":1,"v3":0,"v4":1,"v5":0,"v6":1,"v7":1,"v8":0,"v9":0,"v10":0,"v11":2,"v12":4}
Sport-10:Sport "The Rink" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":1,"v7":0,"v8":0,"v9":0,"v10":0,"v11":1,"v12":4}
Science-10:Science "Stars" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":1,"v6":1,"v7":0,"v8":0,"v9":2,"v10":0,"v11":1,"v12":0}
Poetry-10:Poetry "Dawn" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":0,"v6":1,"v7":1,"v8":0,"v9":0,"v10":0,"v11":0,"v12":2}
Fantasy-10:Fantasy "Ice Queen" {"v1":0,"v2":0,"v3":0,"v4":0,"v5":2,"v6":1,"v7":0,"v8":0,"v9":1,"v10":0,"v11":0,"v12":3}
Music-10:Music "Strings" {"v1":1,"v2":0,"v3":0,"v4":1,"v5":0,"v6":0,"v7":0,"v8":2,"v9":0,"v10":1,"v11":0,"v12":2}
plot embedding "Similarity" {"after":"v","columns":12,"dimensions":"W1 W2 W3 W4 W5 W6 W7 W8 W9 W10 W11 W12","compare":true}
```

At three dimensions *Roman Roads* is closest to *Watercolour*. At twelve it's *Cold Case*. The solid line shows the original match. The dashed line shows where the reduced version disagrees.

I'm asking Boba to squeeze twelve weekly counts into fewer numbers. Each of those new numbers combines information from several weeks. Setting the slider to three is quite different from looking at the first three weeks of sales.

At three dimensions only **32 of the 120 books** keep a closest neighbour from the original twelve.

That's **88 books**, just over 73%, for which I'd pick a different neighbour if I trusted the picture. I can rotate that map until I'm blue in the face. I can't rotate the other nine dimensions back into it.

The map stays put so you can follow the same title. The colours and lines show which relationships survive. At twelve dimensions every pearl is teal.

Now choose **Back to similarities** and switch off **W1**. *Moonbase* takes the place of *Cold Case*. I've just discovered how much of that apparently strong relationship depended on the first week.

The receipts haven't changed. Group them by reader and genre and you get a profile of someone's interests. Group them by title and week and you get a sales history. Both can use the same code to find a neighbour. There's a catch when you try to compare one with the other.

## How close is a customer to a book?

There's a fairly obvious problem here. I've got twelve numbers for a reader and twelve numbers for a book. I can pass both arrays to exactly the same similarity function. It'll quite happily compare the reader's interest in cookery with the book's sales in week five.

It'll even give me the answer to several decimal places.

**What would I have to know about a book to put it in the same space as a reader?**

I've wound the clock back to the end of week eight. I've taken Jo's purchases up to that date and counted them by genre. For each book they haven't bought, I've found the people who *did* buy it and counted what **else** those people bought, by genre. I've kept the 100 titles with the most distinct buyers among those with at least five.

So a cookery book can score quite highly on science. That tells me something about its audience. I haven't read a word of the book.

```boba
model "One reader among the books"
display {"view":"Shared space","focus":"R16","labels":false}
R16:Reader "Jo" {"v1":0,"v2":0,"v3":1,"v4":1,"v5":6,"v6":1,"v7":1,"v8":0,"v9":1,"v10":1,"v11":1,"v12":0}
Travel-5:Book "The Isles" {"v1":16,"v2":33,"v3":45,"v4":54,"v5":25,"v6":26,"v7":23,"v8":21,"v9":44,"v10":33,"v11":12,"v12":24}
History-2:Book "Lost Kings" {"v1":21,"v2":63,"v3":15,"v4":15,"v5":15,"v6":26,"v7":17,"v8":25,"v9":14,"v10":10,"v11":9,"v12":11}
Science-2:Book "Deep Time" {"v1":13,"v2":30,"v3":10,"v4":24,"v5":8,"v6":11,"v7":46,"v8":14,"v9":59,"v10":15,"v11":7,"v12":11}
Music-3:Book "Jazz" {"v1":13,"v2":10,"v3":21,"v4":16,"v5":18,"v6":19,"v7":19,"v8":41,"v9":5,"v10":20,"v11":26,"v12":38}
Art-6:Book "Landscapes" {"v1":24,"v2":25,"v3":15,"v4":8,"v5":19,"v6":72,"v7":15,"v8":6,"v9":7,"v10":19,"v11":21,"v12":14}
Art-1:Book "Still Life" {"v1":20,"v2":6,"v3":22,"v4":6,"v5":11,"v6":43,"v7":7,"v8":20,"v9":4,"v10":11,"v11":13,"v12":19}
Fantasy-3:Book "The Oracle" {"v1":8,"v2":16,"v3":15,"v4":18,"v5":17,"v6":23,"v7":13,"v8":25,"v9":10,"v10":8,"v11":27,"v12":20}
Sport-4:Book "The Tour" {"v1":28,"v2":8,"v3":8,"v4":9,"v5":26,"v6":34,"v7":29,"v8":49,"v9":13,"v10":13,"v11":9,"v12":9}
Travel-1:Book "Night Trains" {"v1":19,"v2":32,"v3":12,"v4":38,"v5":10,"v6":8,"v7":12,"v8":8,"v9":13,"v10":19,"v11":8,"v12":10}
Nature-1:Book "The Orchard" {"v1":12,"v2":9,"v3":8,"v4":25,"v5":10,"v6":5,"v7":50,"v8":27,"v9":23,"v10":11,"v11":18,"v12":13}
Fantasy-1:Book "Dragon Song" {"v1":10,"v2":11,"v3":16,"v4":14,"v5":10,"v6":10,"v7":19,"v8":4,"v9":22,"v10":21,"v11":37,"v12":22}
SF-2:Book "Red Shift" {"v1":13,"v2":13,"v3":46,"v4":14,"v5":17,"v6":14,"v7":7,"v8":7,"v9":10,"v10":7,"v11":3,"v12":17}
Travel-2:Book "Kyoto" {"v1":30,"v2":27,"v3":12,"v4":20,"v5":19,"v6":12,"v7":21,"v8":14,"v9":9,"v10":10,"v11":9,"v12":13}
Art-2:Book "Inks" {"v1":15,"v2":15,"v3":11,"v4":9,"v5":37,"v6":61,"v7":7,"v8":15,"v9":16,"v10":10,"v11":9,"v12":13}
Nature-2:Book "Woodland" {"v1":13,"v2":7,"v3":6,"v4":9,"v5":16,"v6":8,"v7":33,"v8":17,"v9":31,"v10":16,"v11":16,"v12":26}
Travel-3:Book "The Alps" {"v1":9,"v2":25,"v3":8,"v4":33,"v5":17,"v6":37,"v7":17,"v8":28,"v9":6,"v10":13,"v11":12,"v12":13}
Art-3:Book "Blue" {"v1":9,"v2":31,"v3":17,"v4":9,"v5":27,"v6":37,"v7":19,"v8":7,"v9":10,"v10":20,"v11":12,"v12":10}
Science-3:Book "Atoms" {"v1":13,"v2":14,"v3":16,"v4":13,"v5":13,"v6":7,"v7":19,"v8":12,"v9":64,"v10":16,"v11":8,"v12":8}
Travel-4:Book "On Foot" {"v1":9,"v2":36,"v3":16,"v4":45,"v5":10,"v6":14,"v7":12,"v8":11,"v9":38,"v10":11,"v11":5,"v12":9}
Nature-6:Book "High Peaks" {"v1":6,"v2":12,"v3":6,"v4":28,"v5":8,"v6":7,"v7":26,"v8":8,"v9":54,"v10":19,"v11":6,"v12":14}
Science-1:Book "Gravity" {"v1":12,"v2":15,"v3":18,"v4":13,"v5":15,"v6":10,"v7":19,"v8":5,"v9":58,"v10":6,"v11":10,"v12":12}
Music-1:Book "Blue Notes" {"v1":15,"v2":10,"v3":10,"v4":14,"v5":12,"v6":21,"v7":11,"v8":9,"v9":30,"v10":4,"v11":8,"v12":36}
History-3:Book "Silk Routes" {"v1":15,"v2":51,"v3":18,"v4":23,"v5":6,"v6":16,"v7":12,"v8":10,"v9":23,"v10":6,"v11":20,"v12":17}
History-4:Book "The Levellers" {"v1":16,"v2":52,"v3":30,"v4":10,"v5":11,"v6":16,"v7":9,"v8":26,"v9":7,"v10":4,"v11":6,"v12":6}
Food-4:Book "Spices" {"v1":22,"v2":13,"v3":6,"v4":10,"v5":29,"v6":13,"v7":9,"v8":6,"v9":22,"v10":14,"v11":4,"v12":9}
Science-4:Book "Light" {"v1":10,"v2":13,"v3":10,"v4":10,"v5":18,"v6":17,"v7":21,"v8":6,"v9":47,"v10":10,"v11":15,"v12":13}
Art-5:Book "The Nude" {"v1":15,"v2":11,"v3":5,"v4":4,"v5":7,"v6":53,"v7":27,"v8":21,"v9":4,"v10":7,"v11":14,"v12":15}
Poetry-5:Book "The Garden" {"v1":14,"v2":8,"v3":17,"v4":34,"v5":9,"v6":6,"v7":5,"v8":5,"v9":7,"v10":42,"v11":6,"v12":7}
Travel-6:Book "Lisbon" {"v1":20,"v2":19,"v3":12,"v4":50,"v5":6,"v6":6,"v7":8,"v8":9,"v9":7,"v10":9,"v11":3,"v12":5}
Sport-1:Book "Extra Time" {"v1":11,"v2":25,"v3":27,"v4":9,"v5":5,"v6":9,"v7":9,"v8":43,"v9":3,"v10":12,"v11":9,"v12":11}
SF-3:Book "First Contact" {"v1":7,"v2":8,"v3":39,"v4":7,"v5":9,"v6":11,"v7":11,"v8":12,"v9":20,"v10":7,"v11":21,"v12":22}
Food-3:Book "Citrus" {"v1":14,"v2":18,"v3":12,"v4":16,"v5":20,"v6":8,"v7":13,"v8":10,"v9":8,"v10":11,"v11":14,"v12":7}
Sport-3:Book "Open Water" {"v1":22,"v2":7,"v3":16,"v4":5,"v5":7,"v6":8,"v7":16,"v8":60,"v9":4,"v10":10,"v11":10,"v12":10}
Poetry-3:Book "At Dusk" {"v1":10,"v2":8,"v3":21,"v4":3,"v5":4,"v6":14,"v7":40,"v8":21,"v9":4,"v10":23,"v11":7,"v12":8}
Crime-4:Book "Black Ice" {"v1":17,"v2":15,"v3":17,"v4":11,"v5":10,"v6":20,"v7":18,"v8":6,"v9":24,"v10":11,"v11":3,"v12":3}
Art-4:Book "Watercolour" {"v1":7,"v2":13,"v3":6,"v4":7,"v5":8,"v6":50,"v7":11,"v8":21,"v9":7,"v10":13,"v11":6,"v12":10}
Music-4:Book "Opera" {"v1":7,"v2":9,"v3":20,"v4":8,"v5":14,"v6":12,"v7":17,"v8":7,"v9":11,"v10":6,"v11":6,"v12":36}
History-6:Book "The Border" {"v1":11,"v2":33,"v3":23,"v4":11,"v5":27,"v6":31,"v7":6,"v8":7,"v9":9,"v10":7,"v11":7,"v12":7}
Food-6:Book "Baking" {"v1":15,"v2":10,"v3":10,"v4":3,"v5":19,"v6":20,"v7":4,"v8":4,"v9":7,"v10":20,"v11":29,"v12":7}
Sport-6:Book "Match Day" {"v1":9,"v2":17,"v3":6,"v4":20,"v5":5,"v6":16,"v7":9,"v8":40,"v9":6,"v10":9,"v11":16,"v12":5}
Science-6:Book "Cells" {"v1":7,"v2":16,"v3":13,"v4":5,"v5":7,"v6":28,"v7":10,"v8":6,"v9":32,"v10":4,"v11":2,"v12":11}
Crime-7:Book "The Informant" {"v1":19,"v2":26,"v3":12,"v4":17,"v5":8,"v6":18,"v7":8,"v8":9,"v9":20,"v10":16,"v11":9,"v12":9}
Art-11:Book {"v1":16,"v2":20,"v3":7,"v4":16,"v5":19,"v6":17,"v7":16,"v8":11,"v9":22,"v10":10,"v11":20,"v12":6}
History-40:Book {"v1":9,"v2":49,"v3":17,"v4":18,"v5":6,"v6":23,"v7":12,"v8":13,"v9":8,"v10":6,"v11":5,"v12":4}
Crime-1:Book "Cold Case" {"v1":22,"v2":9,"v3":5,"v4":9,"v5":15,"v6":9,"v7":6,"v8":5,"v9":17,"v10":6,"v11":5,"v12":17}
Food-1:Book "Hot Soup" {"v1":8,"v2":20,"v3":13,"v4":12,"v5":29,"v6":19,"v7":5,"v8":7,"v9":11,"v10":5,"v11":6,"v12":9}
Crime-2:Book "The Alibi" {"v1":24,"v2":30,"v3":4,"v4":8,"v5":15,"v6":20,"v7":3,"v8":14,"v9":4,"v10":6,"v11":12,"v12":5}
Sport-2:Book "The Crease" {"v1":3,"v2":10,"v3":6,"v4":22,"v5":1,"v6":6,"v7":8,"v8":32,"v9":20,"v10":11,"v11":4,"v12":22}
Fantasy-2:Book "The Tower" {"v1":7,"v2":4,"v3":11,"v4":7,"v5":17,"v6":6,"v7":6,"v8":15,"v9":10,"v10":6,"v11":28,"v12":10}
SF-4:Book "Star Maps" {"v1":7,"v2":6,"v3":32,"v4":23,"v5":3,"v6":6,"v7":7,"v8":3,"v9":4,"v10":5,"v11":9,"v12":9}
History-5:Book "Iron Age" {"v1":11,"v2":48,"v3":5,"v4":14,"v5":4,"v6":10,"v7":5,"v8":8,"v9":10,"v10":13,"v11":5,"v12":4}
Food-5:Book "Slow Cooking" {"v1":13,"v2":8,"v3":16,"v4":9,"v5":36,"v6":14,"v7":7,"v8":10,"v9":20,"v10":7,"v11":4,"v12":8}
Music-5:Book "The Quartet" {"v1":7,"v2":9,"v3":5,"v4":13,"v5":22,"v6":22,"v7":16,"v8":1,"v9":5,"v10":16,"v11":15,"v12":20}
SF-6:Book "Far Orbit" {"v1":10,"v2":7,"v3":35,"v4":15,"v5":8,"v6":10,"v7":5,"v8":17,"v9":5,"v10":8,"v11":4,"v12":4}
SF-7:Book "Beacon" {"v1":10,"v2":15,"v3":33,"v4":8,"v5":6,"v6":11,"v7":4,"v8":6,"v9":9,"v10":4,"v11":9,"v12":5}
Nature-7:Book "Rock Pools" {"v1":8,"v2":6,"v3":2,"v4":9,"v5":5,"v6":5,"v7":52,"v8":3,"v9":6,"v10":21,"v11":7,"v12":10}
History-9:Book "The Guilds" {"v1":7,"v2":49,"v3":10,"v4":14,"v5":5,"v6":8,"v7":9,"v8":8,"v9":11,"v10":7,"v11":4,"v12":5}
SF-20:Book {"v1":10,"v2":8,"v3":33,"v4":9,"v5":8,"v6":6,"v7":8,"v8":13,"v9":11,"v10":20,"v11":4,"v12":9}
Art-28:Book {"v1":11,"v2":7,"v3":14,"v4":9,"v5":18,"v6":59,"v7":3,"v8":12,"v9":4,"v10":7,"v11":6,"v12":8}
Science-28:Book {"v1":6,"v2":8,"v3":5,"v4":8,"v5":9,"v6":6,"v7":7,"v8":17,"v9":33,"v10":2,"v11":18,"v12":9}
Food-35:Book "The Spice Tin" {"v1":5,"v2":6,"v3":16,"v4":12,"v5":21,"v6":7,"v7":5,"v8":3,"v9":5,"v10":14,"v11":14,"v12":10}
Poetry-2:Book "Salt" {"v1":7,"v2":4,"v3":13,"v4":6,"v5":12,"v6":10,"v7":10,"v8":6,"v9":17,"v10":32,"v11":3,"v12":7}
Music-2:Book "The Fugue" {"v1":9,"v2":9,"v3":7,"v4":11,"v5":2,"v6":15,"v7":3,"v8":18,"v9":2,"v10":8,"v11":2,"v12":23}
Poetry-4:Book "Quiet Rooms" {"v1":8,"v2":9,"v3":8,"v4":15,"v5":14,"v6":9,"v7":6,"v8":18,"v9":8,"v10":11,"v11":4,"v12":4}
Nature-5:Book "The River" {"v1":5,"v2":9,"v3":1,"v4":17,"v5":4,"v6":7,"v7":39,"v8":21,"v9":20,"v10":10,"v11":5,"v12":6}
Science-5:Book "Dark Matter" {"v1":9,"v2":11,"v3":10,"v4":22,"v5":7,"v6":15,"v7":10,"v8":5,"v9":4,"v10":8,"v11":10,"v12":6}
Fantasy-5:Book "Spellbound" {"v1":6,"v2":7,"v3":16,"v4":7,"v5":8,"v6":7,"v7":6,"v8":4,"v9":29,"v10":6,"v11":20,"v12":6}
Crime-6:Book "Thin Air" {"v1":13,"v2":12,"v3":5,"v4":6,"v5":14,"v6":8,"v7":10,"v8":14,"v9":12,"v10":8,"v11":10,"v12":8}
Science-7:Book "Weather" {"v1":7,"v2":30,"v3":6,"v4":12,"v5":7,"v6":10,"v7":9,"v8":7,"v9":39,"v10":7,"v11":8,"v12":4}
History-8:Book "The Picts" {"v1":4,"v2":24,"v3":8,"v4":8,"v5":11,"v6":7,"v7":5,"v8":3,"v9":11,"v10":6,"v11":10,"v12":17}
Nature-9:Book "Migrations" {"v1":6,"v2":5,"v3":7,"v4":3,"v5":8,"v6":15,"v7":28,"v8":20,"v9":6,"v10":5,"v11":6,"v12":6}
Nature-11:Book {"v1":9,"v2":17,"v3":11,"v4":4,"v5":13,"v6":13,"v7":18,"v8":4,"v9":7,"v10":7,"v11":5,"v12":6}
History-14:Book {"v1":4,"v2":22,"v3":2,"v4":6,"v5":12,"v6":9,"v7":6,"v8":4,"v9":17,"v10":13,"v11":3,"v12":4}
Travel-15:Book {"v1":3,"v2":7,"v3":5,"v4":35,"v5":7,"v6":4,"v7":8,"v8":4,"v9":10,"v10":7,"v11":4,"v12":9}
SF-16:Book {"v1":6,"v2":6,"v3":31,"v4":4,"v5":11,"v6":10,"v7":7,"v8":5,"v9":6,"v10":7,"v11":21,"v12":2}
Art-16:Book {"v1":1,"v2":6,"v3":5,"v4":1,"v5":2,"v6":16,"v7":0,"v8":1,"v9":8,"v10":5,"v11":11,"v12":12}
History-18:Book {"v1":12,"v2":39,"v3":4,"v4":18,"v5":5,"v6":6,"v7":4,"v8":8,"v9":6,"v10":3,"v11":5,"v12":5}
History-20:Book {"v1":5,"v2":15,"v3":6,"v4":8,"v5":6,"v6":10,"v7":8,"v8":5,"v9":19,"v10":13,"v11":28,"v12":3}
Sport-20:Book {"v1":9,"v2":5,"v3":9,"v4":4,"v5":5,"v6":5,"v7":14,"v8":12,"v9":38,"v10":21,"v11":4,"v12":8}
History-21:Book {"v1":14,"v2":13,"v3":7,"v4":4,"v5":8,"v6":28,"v7":3,"v8":4,"v9":10,"v10":3,"v11":4,"v12":5}
SF-21:Book {"v1":12,"v2":6,"v3":37,"v4":5,"v5":4,"v6":9,"v7":8,"v8":6,"v9":14,"v10":13,"v11":3,"v12":5}
History-22:Book {"v1":6,"v2":36,"v3":14,"v4":7,"v5":6,"v6":10,"v7":11,"v8":6,"v9":5,"v10":15,"v11":4,"v12":5}
Music-24:Book {"v1":13,"v2":9,"v3":4,"v4":2,"v5":6,"v6":4,"v7":18,"v8":7,"v9":18,"v10":5,"v11":14,"v12":16}
SF-25:Book {"v1":8,"v2":6,"v3":29,"v4":2,"v5":10,"v6":15,"v7":6,"v8":7,"v9":7,"v10":12,"v11":6,"v12":9}
Fantasy-27:Book {"v1":5,"v2":17,"v3":6,"v4":3,"v5":4,"v6":10,"v7":7,"v8":16,"v9":7,"v10":6,"v11":30,"v12":2}
History-28:Book {"v1":18,"v2":34,"v3":3,"v4":11,"v5":3,"v6":10,"v7":7,"v8":11,"v9":7,"v10":4,"v11":9,"v12":17}
Food-30:Book "Fresh Pasta" {"v1":6,"v2":7,"v3":10,"v4":5,"v5":34,"v6":8,"v7":2,"v8":4,"v9":4,"v10":17,"v11":9,"v12":8}
History-33:Book {"v1":7,"v2":43,"v3":6,"v4":32,"v5":7,"v6":6,"v7":4,"v8":9,"v9":12,"v10":6,"v11":5,"v12":5}
Fantasy-33:Book {"v1":8,"v2":20,"v3":5,"v4":4,"v5":12,"v6":14,"v7":8,"v8":4,"v9":5,"v10":4,"v11":28,"v12":3}
Art-35:Book {"v1":8,"v2":6,"v3":11,"v4":1,"v5":6,"v6":46,"v7":4,"v8":7,"v9":3,"v10":4,"v11":2,"v12":5}
SF-38:Book {"v1":12,"v2":7,"v3":34,"v4":5,"v5":4,"v6":14,"v7":6,"v8":7,"v9":16,"v10":8,"v11":6,"v12":4}
Food-38:Book {"v1":7,"v2":9,"v3":30,"v4":6,"v5":13,"v6":22,"v7":3,"v8":2,"v9":11,"v10":6,"v11":3,"v12":4}
History-39:Book {"v1":6,"v2":16,"v3":5,"v4":20,"v5":5,"v6":6,"v7":5,"v8":4,"v9":13,"v10":5,"v11":8,"v12":13}
History-1:Book "Roman Roads" {"v1":3,"v2":32,"v3":2,"v4":5,"v5":4,"v6":7,"v7":2,"v8":6,"v9":14,"v10":3,"v11":2,"v12":2}
Nature-4:Book "Seabirds" {"v1":7,"v2":6,"v3":6,"v4":3,"v5":4,"v6":6,"v7":39,"v8":4,"v9":26,"v10":5,"v11":2,"v12":9}
Crime-5:Book "The Wharf" {"v1":14,"v2":8,"v3":17,"v4":3,"v5":8,"v6":8,"v7":3,"v8":10,"v9":3,"v10":4,"v11":4,"v12":16}
Music-6:Book "Bass Lines" {"v1":7,"v2":8,"v3":5,"v4":10,"v5":15,"v6":3,"v7":25,"v8":4,"v9":7,"v10":14,"v11":2,"v12":4}
Art-7:Book "The Studio" {"v1":5,"v2":7,"v3":3,"v4":13,"v5":15,"v6":14,"v7":5,"v8":12,"v9":9,"v10":7,"v11":4,"v12":16}
Poetry-7:Book "Small Hours" {"v1":4,"v2":4,"v3":4,"v4":10,"v5":4,"v6":5,"v7":2,"v8":2,"v9":3,"v10":31,"v11":7,"v12":4}
Fantasy-7:Book "Wild Magic" {"v1":4,"v2":5,"v3":3,"v4":4,"v5":4,"v6":9,"v7":9,"v8":2,"v9":8,"v10":10,"v11":31,"v12":5}
plot embedding "Shared space" {"after":"v","columns":12,"dimensions":"Crime History SF Travel Food Art Nature Sport Science Poetry Fantasy Music"}
```

There's one reader in that picture. Everything else is a book. Pick **Jo** and follow the lines. The three closest books are ***Fresh Pasta***, ***Slow Cooking*** and ***The Spice Tin***. Pick *Fresh Pasta*. You're now looking at the neighbourhood of a product in the very same space.

I kept the last four weeks out of that calculation. Jo went on to buy another twelve books.

How many of my three recommendations did they buy?

**None.**

## Did I ever give myself a chance?

I went back through Jo's twelve purchases. Three of them were on my list of a hundred books.

| Book Jo bought | Where I put it |
|---|---:|
| *Cells* | 61st |
| *Lost Kings* | 76th |
| *The Guilds* | 93rd |

*Lost Kings* was the second most popular title on Jo's shortlist by number of buyers. I've gone to considerable trouble to move it down 74 places.

What about the other 95 readers? I stopped the clock at the end of week eight, built each reader a shortlist the same way and then opened the last four weeks of receipts. A book counts once even if you bought two copies.

```boba
model "Which books could I have recommended?"
display {"view":"Shortlist","focus":"R16","labels":false}
R01:Missed "Eva" {"Earlier":21,"Later":9,"Titles":9,"Available":2,"Similar":0,"Popular":0}
R02:Missed "Tom" {"Earlier":12,"Later":9,"Titles":9,"Available":4,"Similar":0,"Popular":0}
R03:Missed "Lea" {"Earlier":20,"Later":10,"Titles":10,"Available":3,"Similar":0,"Popular":0}
R04:Missed "Raj" {"Earlier":12,"Later":7,"Titles":7,"Available":1,"Similar":0,"Popular":0}
R05:Missed "Nia" {"Earlier":30,"Later":10,"Titles":9,"Available":3,"Similar":0,"Popular":0}
R06:Missed "Leo" {"Earlier":18,"Later":9,"Titles":9,"Available":2,"Similar":0,"Popular":0}
R07:Missed "Mei" {"Earlier":13,"Later":6,"Titles":6,"Available":1,"Similar":0,"Popular":0}
R08:Missed "Sam" {"Earlier":21,"Later":10,"Titles":10,"Available":1,"Similar":0,"Popular":0}
R09:Missed "Isla" {"Earlier":31,"Later":13,"Titles":10,"Available":1,"Similar":0,"Popular":0}
R10:Missed "Ben" {"Earlier":21,"Later":8,"Titles":8,"Available":1,"Similar":0,"Popular":0}
R11:Missed "Amy" {"Earlier":25,"Later":8,"Titles":8,"Available":2,"Similar":0,"Popular":0}
R12:Missed "Dan" {"Earlier":19,"Later":9,"Titles":7,"Available":2,"Similar":0,"Popular":0}
R13:Missed "Liv" {"Earlier":30,"Later":14,"Titles":13,"Available":3,"Similar":0,"Popular":0}
R14:Missed "Gus" {"Earlier":23,"Later":13,"Titles":13,"Available":2,"Similar":0,"Popular":0}
R15:Missed "Ivy" {"Earlier":24,"Later":12,"Titles":11,"Available":1,"Similar":0,"Popular":0}
R16:Missed "Jo" {"Earlier":13,"Later":12,"Titles":12,"Available":3,"Similar":0,"Popular":1}
R17:Missed "Cal" {"Earlier":31,"Later":7,"Titles":7,"Available":1,"Similar":0,"Popular":0}
R18:Missed "Ann" {"Earlier":10,"Later":7,"Titles":7,"Available":3,"Similar":0,"Popular":1}
R19:Missed "Kit" {"Earlier":12,"Later":6,"Titles":6,"Available":3,"Similar":0,"Popular":0}
R20:Missed "Zara" {"Earlier":32,"Later":14,"Titles":13,"Available":2,"Similar":0,"Popular":0}
R21:Missed "Ada" {"Earlier":27,"Later":12,"Titles":12,"Available":5,"Similar":0,"Popular":0}
R22:Missed "Ian" {"Earlier":9,"Later":6,"Titles":5,"Available":1,"Similar":0,"Popular":0}
R23:Missed "Ali" {"Earlier":14,"Later":5,"Titles":5,"Available":2,"Similar":0,"Popular":0}
R24:Missed "Pip" {"Earlier":25,"Later":14,"Titles":13,"Available":4,"Similar":0,"Popular":0}
R25:Missed "Tess" {"Earlier":20,"Later":12,"Titles":12,"Available":1,"Similar":0,"Popular":1}
R26:Excluded "Bo" {"Earlier":10,"Later":7,"Titles":7,"Available":0,"Similar":0,"Popular":0}
R27:Missed "Meg" {"Earlier":16,"Later":11,"Titles":11,"Available":4,"Similar":0,"Popular":0}
R28:Missed "Omar" {"Earlier":27,"Later":14,"Titles":12,"Available":1,"Similar":0,"Popular":0}
R29:Missed "Eli" {"Earlier":15,"Later":10,"Titles":9,"Available":1,"Similar":0,"Popular":0}
R30:Matched "Lin" {"Earlier":20,"Later":16,"Titles":16,"Available":5,"Similar":1,"Popular":0}
R31:Missed "Ray" {"Earlier":20,"Later":14,"Titles":14,"Available":4,"Similar":0,"Popular":0}
R32:Missed "Asha" {"Earlier":16,"Later":5,"Titles":5,"Available":2,"Similar":0,"Popular":0}
R33:Missed "Cleo" {"Earlier":14,"Later":12,"Titles":12,"Available":2,"Similar":0,"Popular":0}
R34:Missed "Eve" {"Earlier":25,"Later":14,"Titles":14,"Available":3,"Similar":0,"Popular":0}
R35:Excluded "Kim" {"Earlier":16,"Later":3,"Titles":3,"Available":0,"Similar":0,"Popular":0}
R36:Excluded "Rory" {"Earlier":9,"Later":3,"Titles":3,"Available":0,"Similar":0,"Popular":0}
R37:Missed "Sue" {"Earlier":14,"Later":4,"Titles":4,"Available":1,"Similar":0,"Popular":0}
R38:Missed "Finn" {"Earlier":15,"Later":7,"Titles":7,"Available":2,"Similar":0,"Popular":0}
R39:Missed "Kai" {"Earlier":20,"Later":12,"Titles":12,"Available":2,"Similar":0,"Popular":0}
R40:Missed "Mae" {"Earlier":14,"Later":7,"Titles":7,"Available":1,"Similar":0,"Popular":0}
R41:Missed "Liz" {"Earlier":24,"Later":9,"Titles":8,"Available":2,"Similar":0,"Popular":0}
R42:Missed "Ari" {"Earlier":14,"Later":6,"Titles":6,"Available":1,"Similar":0,"Popular":0}
R43:Missed "Una" {"Earlier":15,"Later":8,"Titles":8,"Available":1,"Similar":0,"Popular":0}
R44:Excluded "Jan" {"Earlier":17,"Later":8,"Titles":7,"Available":0,"Similar":0,"Popular":0}
R45:Missed "Al" {"Earlier":17,"Later":10,"Titles":10,"Available":2,"Similar":0,"Popular":0}
R46:Missed "Tim" {"Earlier":20,"Later":8,"Titles":8,"Available":2,"Similar":0,"Popular":0}
R47:Missed "Ash" {"Earlier":20,"Later":1,"Titles":1,"Available":1,"Similar":0,"Popular":0}
R48:Excluded "Mo" {"Earlier":15,"Later":7,"Titles":7,"Available":0,"Similar":0,"Popular":0}
R49:Missed "Rob" {"Earlier":25,"Later":10,"Titles":9,"Available":4,"Similar":0,"Popular":1}
R50:Missed "Beth" {"Earlier":23,"Later":8,"Titles":8,"Available":2,"Similar":0,"Popular":0}
R51:Missed "Max" {"Earlier":24,"Later":5,"Titles":5,"Available":1,"Similar":0,"Popular":0}
R52:Excluded "Bea" {"Earlier":23,"Later":4,"Titles":4,"Available":0,"Similar":0,"Popular":0}
R53:Missed "Jay" {"Earlier":17,"Later":9,"Titles":9,"Available":2,"Similar":0,"Popular":0}
R54:Missed "Fay" {"Earlier":12,"Later":4,"Titles":4,"Available":1,"Similar":0,"Popular":0}
R55:Missed "Jim" {"Earlier":24,"Later":14,"Titles":14,"Available":2,"Similar":0,"Popular":0}
R56:Missed "Ed" {"Earlier":31,"Later":13,"Titles":13,"Available":3,"Similar":0,"Popular":0}
R57:Missed "Joy" {"Earlier":14,"Later":4,"Titles":4,"Available":1,"Similar":0,"Popular":0}
R58:Matched "Lou" {"Earlier":26,"Later":13,"Titles":12,"Available":6,"Similar":1,"Popular":1}
R59:Missed "Neil" {"Earlier":27,"Later":14,"Titles":14,"Available":2,"Similar":0,"Popular":0}
R60:Missed "Ted" {"Earlier":21,"Later":11,"Titles":11,"Available":3,"Similar":0,"Popular":0}
R61:Missed "Lily" {"Earlier":21,"Later":10,"Titles":10,"Available":4,"Similar":0,"Popular":0}
R62:Missed "Aliya" {"Earlier":23,"Later":11,"Titles":10,"Available":1,"Similar":0,"Popular":1}
R63:Missed "Jem" {"Earlier":24,"Later":13,"Titles":11,"Available":1,"Similar":0,"Popular":0}
R64:Excluded "Val" {"Earlier":16,"Later":7,"Titles":6,"Available":0,"Similar":0,"Popular":0}
R65:Missed "Pat" {"Earlier":15,"Later":11,"Titles":11,"Available":1,"Similar":0,"Popular":0}
R66:Missed "Mia" {"Earlier":22,"Later":15,"Titles":15,"Available":1,"Similar":0,"Popular":0}
R67:Excluded "Rui" {"Earlier":15,"Later":5,"Titles":5,"Available":0,"Similar":0,"Popular":0}
R68:Missed "Guy" {"Earlier":18,"Later":8,"Titles":8,"Available":2,"Similar":0,"Popular":0}
R69:Excluded "Bill" {"Earlier":14,"Later":6,"Titles":6,"Available":0,"Similar":0,"Popular":0}
R70:Excluded "Fran" {"Earlier":18,"Later":6,"Titles":6,"Available":0,"Similar":0,"Popular":0}
R71:Missed "Ken" {"Earlier":27,"Later":11,"Titles":10,"Available":3,"Similar":0,"Popular":0}
R72:Missed "Izzy" {"Earlier":21,"Later":15,"Titles":13,"Available":5,"Similar":0,"Popular":0}
R73:Missed "Len" {"Earlier":24,"Later":8,"Titles":7,"Available":1,"Similar":0,"Popular":0}
R74:Missed "Hal" {"Earlier":18,"Later":16,"Titles":12,"Available":3,"Similar":0,"Popular":0}
R75:Missed "Yaz" {"Earlier":33,"Later":17,"Titles":17,"Available":3,"Similar":0,"Popular":0}
R76:Missed "Noa" {"Earlier":15,"Later":8,"Titles":7,"Available":2,"Similar":0,"Popular":0}
R77:Missed "Leon" {"Earlier":26,"Later":14,"Titles":13,"Available":2,"Similar":0,"Popular":0}
R78:Missed "Wes" {"Earlier":19,"Later":9,"Titles":9,"Available":3,"Similar":0,"Popular":0}
R79:Missed "Zed" {"Earlier":25,"Later":12,"Titles":12,"Available":5,"Similar":0,"Popular":0}
R80:Missed "Carl" {"Earlier":17,"Later":12,"Titles":11,"Available":2,"Similar":0,"Popular":0}
R81:Missed "Ava" {"Earlier":9,"Later":3,"Titles":3,"Available":1,"Similar":0,"Popular":0}
R82:Missed "Ana" {"Earlier":19,"Later":10,"Titles":10,"Available":1,"Similar":0,"Popular":0}
R83:Missed "Dale" {"Earlier":24,"Later":18,"Titles":14,"Available":2,"Similar":0,"Popular":0}
R84:Missed "Nell" {"Earlier":17,"Later":13,"Titles":12,"Available":4,"Similar":0,"Popular":0}
R85:Missed "Erin" {"Earlier":19,"Later":14,"Titles":14,"Available":2,"Similar":0,"Popular":0}
R86:Missed "Pete" {"Earlier":24,"Later":12,"Titles":12,"Available":3,"Similar":0,"Popular":0}
R87:Excluded "Luke" {"Earlier":9,"Later":3,"Titles":3,"Available":0,"Similar":0,"Popular":0}
R88:Missed "Sal" {"Earlier":12,"Later":5,"Titles":5,"Available":1,"Similar":0,"Popular":0}
R89:Missed "Dee" {"Earlier":15,"Later":7,"Titles":7,"Available":1,"Similar":0,"Popular":0}
R90:Missed "Ron" {"Earlier":16,"Later":7,"Titles":6,"Available":1,"Similar":0,"Popular":0}
R91:Excluded "Tony" {"Earlier":11,"Later":7,"Titles":7,"Available":0,"Similar":0,"Popular":0}
R92:Missed "Uma" {"Earlier":22,"Later":10,"Titles":9,"Available":5,"Similar":0,"Popular":0}
R93:Missed "Kofi" {"Earlier":18,"Later":8,"Titles":7,"Available":3,"Similar":0,"Popular":0}
R94:Missed "Zoe" {"Earlier":32,"Later":17,"Titles":14,"Available":1,"Similar":0,"Popular":0}
R95:Missed "Jen" {"Earlier":17,"Later":11,"Titles":11,"Available":1,"Similar":0,"Popular":0}
R96:Missed "Sid" {"Earlier":18,"Later":14,"Titles":14,"Available":5,"Similar":0,"Popular":0}
view * "Shortlist" Earlier Available Later
view * "Three picks" Available Similar Popular
```

Start with **Jo**. **Earlier** and **Later** count purchases either side of the cut. The height, **Available**, tells me how many different titles they subsequently bought that were on their shortlist. Jo's three units up. Drag the picture round and pick a pearl with **Available = 0**.

**Bo** bought ten books before the cut and seven afterwards. **Ann** did exactly the same. Try putting **Available** on **Size**. Three of Ann's later titles were in her hundred. Bo's seven were all missing. I could have sorted Bo's list with the benefit of four weeks' hindsight and still scored a magnificent zero.

**Twelve readers** have a zero there, including Bo. If you've ever spent an afternoon fiddling with the prompt in a RAG system, it's worth checking whether the passage with the answer ever made it out of the search.

Switch to **Three picks**. I've let two bits of code loose on exactly the same hundred titles per reader. **Similar** takes my three closest audience profiles. **Popular** takes the three with the most buyers, using catalogue order to break ties. Look at the numbers next to Jo. **Similar** scores zero and **Popular** scores one. That's *Lost Kings*.

Where did everybody go? There are still 96 readers here. Only **eleven different combinations** of those three counts occur. Click a numbered pearl again to cycle through the readers sharing it.

| Whose picks did they buy from? | Readers |
|---|---:|
| Only the similar audiences | 1 |
| Only the popular books | 5 |
| Both lists | 1 |
| Neither list | 89 |

That one reader who bought from both lists is **Lou**. I picked *The Picts*. The bestseller list picked *Lost Kings*. Lou bought both.

I've even built a trap into my little bookshop. From week nine the generator uses a second, independently chosen favourite genre for each reader. I gave the recommender eight weeks of evidence and changed the way the customers shop the following morning. With so few hits I'd be very wary of declaring a winner. And nobody actually saw a recommendation. All I've tested is whether I could anticipate a purchase.

To evaluate the recommendation, keep the candidates the reader could have been offered, the order in which they appeared and the time the list was made. Then compare it with later purchases. A book missing from the candidate list and a book pushed down 74 places by personalisation need different fixes.

## What does close mean on a 3D printer?

Jo and Finn can occupy exactly the same point on a map of reading habits. Try that with two parts on a 3D printer.

Here's another use for Boba. These are sixteen pieces of a model railway from the [PyTorch series](/blog/pytorch-for-dotnet-developers). The little models come from the same grids of occupied cells the C# code uses to check whether they fit.

```boba
model "One railway catalogue, two meanings of close"
display {"view":"Leith","focus":"p2"}
p0:Part "Station" {"layers":"####/####/####|####/####/####|####/####/####|..../####/....","a1":-0.765071,"a2":-0.770664,"a3":0.934161,"a4":-1.170241,"a5":2.585033,"a6":0.902241,"a7":1.607218,"a8":-0.614491,"b1":-1.754722,"b2":-1.085927,"b3":0.894464,"b4":-1.042528,"b5":2.494932,"b6":0.188707,"b7":0.970901,"b8":-0.82076}
p1:Part "Signal" {"layers":"##../##..|.#../.#..|.#../.#..|####/####","a1":-0.911182,"a2":0.470263,"a3":-2.470282,"a4":-1.276243,"a5":-0.216586,"a6":-0.774666,"a7":-1.202028,"a8":0.801212,"b1":-0.740374,"b2":0.495162,"b3":-1.625425,"b4":-0.887041,"b5":-0.69203,"b6":-0.459705,"b7":-0.828455,"b8":0.913319}
p2:Part "Footbridge" {"layers":"#...#/#...#|#...#/#...#|#####/#####|#####/#####","a1":-0.470866,"a2":-0.804519,"a3":-1.355034,"a4":-1.497159,"a5":0.924819,"a6":-0.000752,"a7":0.284537,"a8":-0.650949,"b1":-0.143128,"b2":-0.359788,"b3":-1.883579,"b4":-1.464286,"b5":0.687209,"b6":0.154462,"b7":-0.203274,"b8":-0.468973}
p3:Part "Kiosk" {"layers":"###/###/###|###/###/###|###/###/###","a1":0.922762,"a2":-2.030549,"a3":-1.324955,"a4":-0.136529,"a5":-0.830363,"a6":-1.54753,"a7":1.079839,"a8":-0.459484,"b1":0.200733,"b2":-1.31447,"b3":-0.757822,"b4":-0.355053,"b5":-0.289048,"b6":-1.261146,"b7":1.095915,"b8":-0.518629}
p4:Part "Water tower" {"layers":"..##./..##./.....|..##./..##./.....|.###./.###./.###.|#####/#####/#####","a1":1.11006,"a2":0.228655,"a3":0.330842,"a4":0.637854,"a5":0.205638,"a6":1.626379,"a7":-0.391309,"a8":-1.389872,"b1":0.268112,"b2":0.482167,"b3":1.958416,"b4":0.715951,"b5":0.079512,"b6":1.253698,"b7":0.543467,"b8":-1.606881}
p5:Part "Platform" {"layers":"######/######","a1":2.527712,"a2":-0.995387,"a3":0.384581,"a4":0.496378,"a5":-1.788999,"a6":0.661363,"a7":-0.348035,"a8":-0.442662,"b1":2.649961,"b2":-1.99126,"b3":-0.241936,"b4":0.699631,"b5":-1.429184,"b6":0.735181,"b7":-0.584937,"b8":-1.132987}
p6:Part "Locomotive" {"layers":"#####/#####|#####/#####|##..#/##..#","a1":-0.169758,"a2":0.177485,"a3":-0.675145,"a4":-0.924597,"a5":-0.604774,"a6":-1.176218,"a7":2.584755,"a8":-0.99061,"b1":-0.424806,"b2":-0.590369,"b3":-0.46511,"b4":-0.647788,"b5":-0.615118,"b6":-1.590585,"b7":2.306713,"b8":-1.348337}
p7:Part "Coach" {"layers":"#####/#####|#####/#####|#####/#####","a1":0.013375,"a2":-0.493326,"a3":-0.172507,"a4":-0.680803,"a5":1.212432,"a6":0.05605,"a7":-0.167164,"a8":0.270895,"b1":-0.170226,"b2":-0.932269,"b3":0.429163,"b4":-0.378917,"b5":1.07357,"b6":0.199872,"b7":0.567581,"b8":-0.408225}
p8:Part "Wagon" {"layers":"####/####|####/####","a1":-1.530817,"a2":-0.455867,"a3":-1.255109,"a4":0.310395,"a5":0.812713,"a6":1.512886,"a7":-0.515468,"a8":0.273417,"b1":-1.232984,"b2":-0.131345,"b3":-0.483754,"b4":0.623587,"b5":0.354269,"b6":0.895268,"b7":-0.533863,"b8":0.362617}
p9:Part "Bench" {"layers":"#..#/#..#|####/####|..../####","a1":0.255093,"a2":0.084568,"a3":2.023087,"a4":-0.969284,"a5":0.83883,"a6":0.404711,"a7":-0.969054,"a8":-2.011323,"b1":0.019406,"b2":-0.01845,"b3":1.885263,"b4":-0.675931,"b5":0.452683,"b6":-0.116258,"b7":-1.226384,"b8":-1.592125}
p10:Part "Clock" {"layers":"##/##|##/##|#./#.|##/##","a1":0.132346,"a2":0.808908,"a3":-1.094844,"a4":0.923396,"a5":-0.545339,"a6":1.208166,"a7":-1.817557,"a8":-0.07745,"b1":0.377083,"b2":1.197734,"b3":-0.443345,"b4":0.944668,"b5":-0.878398,"b6":1.271809,"b7":-1.380438,"b8":0.134278}
p11:Part "Lamp" {"layers":"#../#..|#../#..|#../#..|###/###","a1":0.316938,"a2":0.309087,"a3":-1.027205,"a4":0.252254,"a5":0.661614,"a6":0.846874,"a7":-1.315815,"a8":0.567195,"b1":0.276433,"b2":1.533531,"b3":-0.580404,"b4":0.450403,"b5":-0.129253,"b6":-0.133023,"b7":-2.410649,"b8":1.807841}
p12:Part "Shelter" {"layers":"###/..#/..#|###/..#/..#|###/###/###","a1":0.282529,"a2":-0.347935,"a3":-1.035425,"a4":-0.48807,"a5":-0.572259,"a6":-3.262315,"a7":2.058494,"a8":-0.412784,"b1":0.002526,"b2":-0.360812,"b3":-1.071347,"b4":-0.353325,"b5":-0.487265,"b6":-2.912221,"b7":1.775811,"b8":-0.659975}
p13:Part "Buffet" {"layers":"####/####|####/####|####/####|.##./.##.","a1":-1.251614,"a2":1.247441,"a3":-0.175718,"a4":1.532518,"a5":0.192023,"a6":0.191798,"a7":-0.969576,"a8":1.707497,"b1":-1.585464,"b2":-0.01728,"b3":-0.206952,"b4":1.309987,"b5":0.87007,"b6":0.894654,"b7":0.170479,"b8":0.393789}
p14:Part "Tree" {"layers":".#./.#./...|###/###/###|###/###/###|.../.#./...","a1":-0.027946,"a2":-0.398445,"a3":1.620988,"a4":0.236117,"a5":1.795054,"a6":1.03625,"a7":-0.046982,"a8":-1.080379,"b1":0.524276,"b2":-0.25844,"b3":-0.009146,"b4":0.076165,"b5":1.78592,"b6":1.368924,"b7":-0.749975,"b8":-1.487341}
p15:Part "Tunnel" {"layers":"#..#/#..#/#..#|#..#/#..#/#..#|####/####/####","a1":0.836668,"a2":-0.196749,"a3":1.026575,"a4":-1.558475,"a5":-0.278897,"a6":2.002848,"a7":-1.671245,"a8":1.95746,"b1":-0.22663,"b2":-1.105534,"b3":1.105007,"b4":-1.476496,"b5":0.284663,"b6":1.651348,"b7":-1.342239,"b8":0.998689}
p16:Part "Fence" {"layers":"#####|#####","a1":-0.29187,"a2":1.517302,"a3":-1.582871,"a4":0.305195,"a5":-1.985707,"a6":0.133092,"a7":-0.951423,"a8":0.108888,"b1":-0.746978,"b2":1.248376,"b3":-1.113623,"b4":0.389114,"b5":-1.677427,"b6":-0.042416,"b7":-1.475432,"b8":0.539534}
p17:Part "Steps" {"layers":"###/###/###|###/###/...|###/.../...","a1":0.134878,"a2":-0.324556,"a3":0.49973,"a4":0.793247,"a5":1.245538,"a6":-0.057764,"a7":0.435049,"a8":-0.605329,"b1":-0.140756,"b2":-0.161648,"b3":0.056913,"b4":0.691071,"b5":1.263245,"b6":-0.33238,"b7":0.044568,"b8":-0.579062}
p18:Part "Van" {"layers":"####/####|####/####|.###/.###","a1":-1.500423,"a2":-0.889778,"a3":0.190803,"a4":-0.574073,"a5":0.402105,"a6":-0.327526,"a7":0.298221,"a8":-1.642013,"b1":-0.854948,"b2":0.024148,"b3":0.220541,"b4":-0.505232,"b5":-0.072902,"b6":-0.624978,"b7":0.146582,"b8":-1.105448}
p19:Part "Taxi" {"layers":"###/###|.#./.#.","a1":0.89415,"a2":0.99332,"a3":1.153087,"a4":0.747653,"a5":0.103595,"a6":0.430959,"a7":-0.815619,"a8":0.613276,"b1":0.954631,"b2":1.776809,"b3":0.20278,"b4":0.719297,"b5":-0.210313,"b6":0.036652,"b7":-1.874537,"b8":1.458599}
p20:Part "Gantry" {"layers":"#.....#/#.....#|#.....#/#.....#|#.....#/#.....#|#######/#######","a1":0.17068,"a2":-0.098389,"a3":-1.013044,"a4":-1.416463,"a5":0.672286,"a6":0.051867,"a7":1.429314,"a8":-0.275545,"b1":0.846658,"b2":0.801262,"b3":-1.38741,"b4":-1.466217,"b5":0.301319,"b6":0.735943,"b7":1.471588,"b8":-0.092708}
p21:Part "Crane" {"layers":"##.../##...|##.../##...|##.../##...|#####/#####","a1":-1.10878,"a2":0.476375,"a3":0.740215,"a4":-0.257026,"a5":-0.309252,"a6":0.366707,"a7":1.43641,"a8":0.865806,"b1":-0.754571,"b2":0.735032,"b3":-0.050363,"b4":-0.074742,"b5":-0.586646,"b6":-0.263997,"b7":0.427925,"b8":1.40837}
p22:Part "Hut" {"layers":"###/###/###|###/###/###|.../###/...","a1":-0.678426,"a2":-0.064478,"a3":-0.475654,"a4":-0.078493,"a5":0.287164,"a6":0.001627,"a7":-0.150863,"a8":-0.443808,"b1":-1.29206,"b2":-0.775959,"b3":-0.003877,"b4":0.15436,"b5":0.371855,"b6":-0.388548,"b7":0.064744,"b8":-0.921527}
p23:Part "Barrier" {"layers":"##../##..|####/####","a1":0.590117,"a2":0.685985,"a3":-0.774285,"a4":1.839266,"a5":1.492032,"a6":-0.300715,"a7":0.32838,"a8":1.267102,"b1":0.402509,"b2":0.495692,"b3":-0.539006,"b4":2.009103,"b5":1.047026,"b6":-0.722475,"b7":0.090982,"b8":1.514126}
plot printer "Leith" {"width": 13, "depth": 10, "plan": 5, "tumble": true, "full": true, "queue": "p0 p1 p2 p3 p5 p6 p7 p10 p13 p15 p16 p18 p19 p21 p22 p23"}
plot printer "Northbridge" {"width": 13, "depth": 10, "plan": 3, "tumble": true, "queue": "p0 p1 p2 p3 p7 p8 p9 p10 p11 p12 p13 p14 p17 p18 p20 p22"}
plot printer "Westbank" {"width": 13, "depth": 10, "plan": 4, "queue": "p1 p3 p4 p7 p9 p10 p12 p14 p15 p16 p18 p19 p20 p21 p22 p23"}
plot printer "Clip fitted" {"width": 12, "depth": 10, "plan": 4, "queue": "p1 p3 p4 p7 p9 p10 p12 p14 p15 p16 p18 p19 p20 p21 p22 p23"}
plot printer "Fine-tuned" {"width": 12, "depth": 10, "plan": 1, "queue": "p1 p3 p4 p7 p9 p10 p12 p14 p15 p16 p18 p19 p20 p21 p22 p23"}
plot embedding "Latent space" {"before":"a","after":"b","columns":8}
plot matrix "Weights" {"before":"a","after":"b","columns":8,"label":"Part","left":"Initial","right":"Trained"}
```

Drag **Leith** round until you're looking straight down. The parts cover 126 of the 130 squares. Choose **1–25** to look at the first 25 print layers. Only 120 squares are occupied. Six of the squares you could see from above have something hanging over them.

**Could you put another part in that space?** That depends how far up the empty space goes.

Choose **Northbridge** in the view menu, then **First two parts**. The station is beside the gantry. Press **Try all 24 orientations**. The station tips onto its front and fits under the beam. Switch between **1–25** and **76–100**. The station and the beam occupy some of the same squares on the map. They never occupy the same bit of plastic.

Try **Finish layout**. With the station tucked neatly under the gantry, three parts get left behind. Press **Try upright only** and all sixteen fit. The packer took the first legal position it found. Giving it an extra choice changed which position that was.

Now pick **Latent space** and select **Footbridge**. Its closest neighbour is the gantry. Choose **Weights** to see the eight numbers the network learnt for each of the 24 parts in the catalogue. I never gave it the shapes. I gave it examples of which combinations of parts fitted using each packing routine.

That's two quite different relationships I can follow from the same catalogue entry. The gantry **spans** the station in one particular layout. It **resembles** the footbridge in a model trained to predict which layouts will work. Move the station and only one of those answers can change.

For a third experiment choose **Westbank**, then **Clip fitted**. A clip takes 5 mm off the usable width and the clock no longer fits. Choose **Fine-tuned**. Same smaller plate, same sixteen parts, different strategy. There's room for the clock again.

Where does the width belong? I can keep the dimensions of the clock in the catalogue. Whether it fits is something I know about **the clock, this plate and everything already on it**. I'd have much the same problem storing *recommended* as a Boolean on a book.

## Where I'd like to take this

Imagine a recommendation for *Dragon Song* sitting in that space with Isla. As her purchases change, she drifts into its fuzzy edge. Should the book start getting her attention? Should buying it switch the suggestion off again?

I'd like to be able to draw **attractors** and **receptors** in Boba. An attractor would let me explore whether different paths converge on the same region. A receptor would let me show which signals an entity responds to, and which inhibit that response. That's the idea behind the [signal-driven work I've been doing with StyloFlow](/blog/styloflow-signal-driven-workflows) and [Mostlylucid.Ephemeral](/blog/ephemeral-execution-library).

For the moment Boba shows where Isla went. I'd need rather more evidence to tell you what drew her there.

## Stuff with dimensions

That's the bit I keep finding in other systems. In a RAG system I need to put a question and a passage into a space where comparing them means something. In the bookshop I've just done that for a customer and a product. In both cases I can follow the match back to an identifiable thing, change the projection and try the question again as it would have been asked last Tuesday.

In the bookshop I deliberately gave the dimensions names. With an embedding model the useful distinctions might be spread across hundreds of learned coordinates. I can't point to number 317 and tell you that's the one for cookery. I can still pick a point, see which things surround it, track it through time and check whether squeezing the picture onto a screen has changed the answer.

I don't know yet how much of a software architecture I can describe that way. That's why I keep writing about dimensional entities.

At least now, when I tell you two things are close together, you can ask **“along which dimensions?”** and have a go at moving them apart yourself.
