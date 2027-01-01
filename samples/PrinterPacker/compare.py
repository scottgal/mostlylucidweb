"""Exploratory comparison after generate and train.py. Preserve the bundled models."""
from pathlib import Path
import shutil
import subprocess
from tempfile import TemporaryDirectory

from train import attempts, export_model, fit, labels, metrics, rank, test


def calls(model, rows):
    """Replay the recorded outcomes in the order this policy would try them."""
    return attempts(labels[rows].gather(1, rank(model, rows)).bool())


def main():
    root = Path(__file__).resolve().parent
    subprocess.run(["dotnet", "build", "-c", "Release", "-p:UseSharedCompilation=false"], check=True)
    app = root / "bin" / "Release" / "net10.0" / "Plate.dll"

    linear = fit("linear")
    small = fit("linear", seed=71, mode="replay", base=linear)

    # The .NET program reads the catalogue, jobs, models and reference cases
    # from its working directory. Use the same executable for both comparisons.
    with TemporaryDirectory() as directory:
        work = Path(directory)
        for filename in ("parts.json", "jobs.jsonl"):
            shutil.copyfile(root / filename, work / filename)

        for name, model, shift in [("standard", linear, 0), ("compact", small, 1)]:
            export_model(model, name, shift, work)
            print(name, "PyTorch first, within three, attempts:", metrics(model, test + shift), flush=True)

        # Net attempts hide regressions. Count the jobs that move each way.
        base = fit("network")
        adapted = fit("network", seed=71, mode="replay", base=base)
        delta = calls(adapted, test + 1) - calls(None, test + 1)
        for name, mask in [("fewer", delta < 0), ("same", delta == 0), ("more", delta > 0)]:
            print("Compact hidden layer:", name, int(mask.sum()), "jobs,",
                  int(delta[mask].sum()), "net attempts", flush=True)

        print("Original hidden layer vs fixed list", flush=True)
        subprocess.run(["dotnet", str(app), "bench"], cwd=root, check=True)
        print("Linear embeddings vs fixed list", flush=True)
        subprocess.run(["dotnet", str(app), "bench"], cwd=work, check=True)


if __name__ == "__main__":
    main()
