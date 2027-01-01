"""Exploratory comparison. Run from the sample folder after generate and train.py."""
from pathlib import Path
from tempfile import TemporaryDirectory
import json
import shutil
import subprocess

import torch

if Path.cwd() != Path(__file__).resolve().parent:
    raise SystemExit("Run python compare.py from the PrinterPacker sample directory.")

from train import context, fit, ids, metrics, test, validation

def calls(model, rows):
    # A failed search consumes all 12 attempts. argmax alone would report one.
    from train import labels, rank
    successes = labels[rows].gather(1, rank(model, rows)).int()
    return torch.where(successes.bool().any(1), successes.argmax(1) + 1, 12)


root = Path(__file__).resolve().parent
subprocess.run(["dotnet", "build", "-c", "Release", "-p:UseSharedCompilation=false"], check=True)
app = root / "bin" / "Release" / "net10.0" / "Plate.dll"

linear = fit("linear")
small = fit("linear", seed=71, mode="replay", base=linear)

# The original .NET benchmark reads its inputs relative to the working directory.
# Only the temporary directory gets new models and matching reference scores.
with TemporaryDirectory() as directory:
    work = Path(directory)
    for filename in ("parts.json", "jobs.jsonl"):
        shutil.copyfile(root / filename, work / filename)

    for name, model, shift in [("standard", linear, 0), ("compact", small, 1)]:
        contract = json.loads((root / (name + ".json")).read_text())
        assert [c["row"] for c in contract["cases"]] == (validation + shift)[:32].tolist()
        with torch.no_grad():
            for case in contract["cases"]:
                row = case["row"]
                case["scores"] = model(ids[row:row+1], context[row:row+1])[0].tolist()
        (work / (name + ".json")).write_text(json.dumps(contract))
        torch.onnx.export(model, (ids[:1], context[:1]), work / (name + ".onnx"),
                          input_names=["ids", "plate"], output_names=["scores"],
                          opset_version=18, dynamo=False)
        print(name, "PyTorch first, within three, attempts:", metrics(model, test + shift), flush=True)

    base = fit("network")
    adapted = fit("network", seed=71, mode="replay", base=base)
    delta = calls(adapted, test + 1) - calls(None, test + 1)
    for name, mask in [("fewer", delta < 0), ("same", delta == 0), ("more", delta > 0)]:
        print("Compact hidden layer:", name, int(mask.sum()), "jobs,", int(delta[mask].sum()), "net attempts", flush=True)

    print("Original hidden layer vs fixed list", flush=True)
    subprocess.run(["dotnet", str(app), "bench"], cwd=root, check=True)
    print("Linear embeddings vs fixed list", flush=True)
    subprocess.run(["dotnet", str(app), "bench"], cwd=work, check=True)
