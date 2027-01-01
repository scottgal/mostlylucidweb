"""CPU experiments for Printer Packer. Run the C# generate command first.

Importing this file exposes the same tensors and functions as the article snippets.
Only running it as a script trains the full series and replaces the exported models.
"""
import copy
import json
from pathlib import Path

import torch
from torch import nn

torch.set_num_threads(1)
catalogue = json.loads(Path("parts.json").read_text())
parts = list(catalogue)
jobs = [json.loads(line) for line in Path("jobs.jsonl").read_text().splitlines()]

# The unit of a split is a selection of parts, not a line of JSON. Otherwise
# the standard and compact versions of a job could appear on opposite sides.
if len(jobs) != 10800 or len(parts) != 24:
    raise ValueError("Expected 5,400 job pairs and 24 parts. Run generate again.")
seen = set()
for wide, narrow in zip(jobs[::2], jobs[1::2]):
    key = tuple(wide["ids"])
    if (wide["width"] != 13 or narrow["width"] != 12 or wide["ids"] != narrow["ids"]
            or len(key) != 16 or sorted(set(key)) != list(key) or key in seen):
        raise ValueError("Expected distinct, sorted selections paired by width.")
    seen.add(key)

# One row per job. The two context features must match Planner.Score in C#.
ids = torch.tensor([job["ids"] for job in jobs], dtype=torch.long)
context = torch.tensor([[(job["area"] - 130) / 10, job["width"] - 13] for job in jobs],
                       dtype=torch.float32)
# A job may have zero, one or several correct strategies. Keep every answer.
labels = torch.tensor([job["counts"] for job in jobs]).eq(16).float()
if labels.shape != (10800, 12):
    raise ValueError("Each job needs twelve strategy outcomes.")

# Add one to any of these indices to get the matching compact printer job.
train = torch.arange(0, 7200, 2)
validation = torch.arange(7200, 9000, 2)
test = torch.arange(9000, 10800, 2)


class Ranker(nn.Module):
    """Return twelve raw scores per job. The C# packer decides what fits."""

    def __init__(self, kind):
        super().__init__()
        self.kind = kind
        # Initialise in the same order for reproducibility across the series.
        # The area baseline bypasses the table, so its rows receive no gradients.
        self.table = nn.Embedding(len(parts), 8)
        if kind == "area":
            self.head = nn.Linear(2, 12)
        elif kind == "linear":
            self.head = nn.Linear(10, 12)
        elif kind == "network":
            self.head = nn.Sequential(nn.Linear(10, 48), nn.ReLU(), nn.Linear(48, 12))
        else:
            raise ValueError(f"Unknown model: {kind}")

    def forward(self, products, plate):
        if self.kind == "area":
            return self.head(plate)
        # [batch, 16, 8] -> [batch, 8]. Adding over parts makes catalogue
        # order irrelevant. Concatenate the two plate features for each job.
        basket = self.table(products).sum(dim=1)
        return self.head(torch.cat([basket, plate], dim=1))


def batch_rows(mode):
    """Draw one training batch. Validation and test rows are never eligible."""
    if mode == "base":
        return train[torch.randint(len(train), (128,))]

    # Fine-tuning has only the first 512 compact selections available.
    rows = train[torch.randint(512, (128,))] + 1
    if mode in ("replay", "control"):
        rows[:64] = train[torch.randint(len(train), (64,))]
        if mode == "control":
            # Draw and discard the old examples. Advancing the RNG identically
            # gives both runs exactly the same 64 new examples on every step.
            return rows[64:]
    return rows


def fit(kind, seed=71, mode="base", base=None):
    """Train from scratch or adapt a private copy of a previous model."""
    if mode not in ("base", "scratch", "freeze", "full", "replay", "control"):
        raise ValueError(f"Unknown training mode: {mode}")
    if (base is None) != (mode in ("base", "scratch")):
        raise ValueError("Only base and scratch runs start without a trained model.")
    if base is not None and base.kind != kind:
        raise ValueError("The starting model must have the requested architecture.")

    torch.manual_seed(seed)
    model = Ranker(kind) if base is None else copy.deepcopy(base)
    model.train()
    model.table.requires_grad_(mode != "freeze")
    optimiser = torch.optim.Adam(model.parameters(), lr=0.02 if base is None else 0.006)
    steps = 220 if mode == "base" else 60

    for _ in range(steps):
        rows = batch_rows(mode)
        optimiser.zero_grad()  # Otherwise backward adds to the previous gradients.
        scores = model(ids[rows], context[rows])
        loss = nn.functional.binary_cross_entropy_with_logits(scores, labels[rows])
        loss.backward()         # Compute how the loss changes with each weight.
        optimiser.step()        # This is where the weights actually change.
    return model.eval()


@torch.no_grad()
def rank(model, rows):
    """Order strategies for each row. Equal scores keep the lower strategy ID."""
    if model is None:
        # The baseline uses only training outcomes, separately for each width.
        counts = torch.stack([labels[train].sum(0), labels[train + 1].sum(0)])
        return counts.argsort(dim=1, descending=True, stable=True)[rows % 2]
    return model(ids[rows], context[rows]).argsort(dim=1, descending=True, stable=True)


def attempts(hits):
    """Count through the first success, or charge all twelve for a failed search."""
    # argmax alone returns zero for an all-false row.
    return torch.where(hits.any(1), hits.int().argmax(1) + 1, hits.shape[1])


def metrics(model, rows):
    # gather is a per-row lookup. Column zero now means the first suggestion.
    hits = labels[rows].gather(1, rank(model, rows)).bool()
    return [int(hits[:, 0].sum()), int(hits[:, :3].any(1).sum()), int(attempts(hits).sum())]


def write(file, data):
    Path(file).write_text(json.dumps(data, indent=2))


@torch.no_grad()
def export_model(model, name, shift, folder=Path(".")):
    """Export one-job inference and independent PyTorch reference outputs."""
    rows = (validation + shift)[:32]
    example = rows[:1]
    torch.onnx.export(model, (ids[example], context[example]), folder / (name + ".onnx"),
                      input_names=["ids", "plate"], output_names=["scores"],
                      opset_version=18, dynamo=False)
    cases = []
    for row in rows.tolist():
        scores = model(ids[row:row + 1], context[row:row + 1])[0]
        cases.append({"row": row, "scores": scores.tolist()})
    # The model sees IDs. Save the names and shapes in ID order so the API
    # can reject a re-ordered catalogue before accepting requests.
    contract = {
        "catalogue": [{"name": part, "layers": mask} for part, mask in catalogue.items()],
        "frequency": rank(None, example)[0].tolist(),
        "cases": cases,
    }
    write(folder / (name + ".json"), contract)


def main():
    area, linear, network = [fit(kind) for kind in ("area", "linear", "network")]
    models = [None, area, linear, network]
    print("Validation successes per rule", labels[validation].sum(0))
    print("Successes for first strategy", labels[train, 0].sum(), labels[validation, 0].sum())
    print("Some success", labels[validation].any(1).sum())
    print("Frequency, area, embeddings, hidden", [metrics(m, validation) for m in models])

    for seed in (71, 72, 73):
        base = network if seed == 71 else fit("network", seed)
        print(seed, "base", metrics(base, validation), metrics(base, validation + 1))
        for mode in ("scratch", "freeze", "full", "replay", "control"):
            start = None if mode == "scratch" else base
            model = fit("network", seed, mode, start)
            print(seed, mode, metrics(model, validation), metrics(model, validation + 1))

    adapted = fit("network", 71, "replay", network)
    models.append(adapted)
    for name, model, shift in [("standard", network, 0), ("compact", adapted, 1)]:
        print("test", name, metrics(None, test + shift), metrics(model, test + shift))
        export_model(model, name, shift)

    # Recreate the initial table with the same seed for the before/after figure.
    torch.manual_seed(71)
    write("embeddings.json", {"initial": Ranker("linear").table.weight.tolist(),
                              "trained": linear.table.weight.tolist()})
    write("ranks.json", [rank(m, validation + shift).tolist() for m in models for shift in (0, 1)])


if __name__ == "__main__":
    main()
