# Printer Packer

Run from this folder with .NET 10. The ONNX models and parity cases are included.
The example uses reserved grid cells for a fictional miniature railway. It does not slice meshes or produce machine instructions.

    dotnet run -c Release -- generate
    dotnet run -c Release -- bench
    dotnet run -c Release -- serve

From a second terminal in this folder, try these commands.

    curl -sS -H 'Content-Type: application/json' --data @northbridge.json http://127.0.0.1:5087/layout
    curl -sS -H 'Content-Type: application/json' --data @riverside.json http://127.0.0.1:5087/layout

## Training

After generate, use Python 3.11 in a fresh environment. Training overwrites the bundled models and reference data in this directory.

    python3 -m venv .venv
    source .venv/bin/activate
    python -m pip install -r requirements.txt
    python train.py
    python figures.py
    dotnet run -c Release -- bench

On Windows activate with .venv\Scripts\Activate.ps1 in PowerShell.
Generated figures 11, 6 and 26 are the Northbridge, Riverside and Westbank validation jobs.

## Contract

Keep parts.json in order. It defines catalogue IDs. Each string contains horizontal slices from bottom to top separated by |. Within a slice / separates rows from front to back and # reserves a cell. Each cell measures 5 mm per axis, including any allowance the designer wants to reserve. There are 25 identical 0.2 mm layers per slice. Only quarter turns around Z are allowed. All parts start on the plate. No support, thermal or tool path simulation.

The model takes sorted distinct catalogue IDs (int64 [1,16]) and plate context (float32 [1,2]). Context is the sum of bounding rectangle areas in cells minus 130, divided by 10, and usable plate width in cells minus 13. Depth is 10. Standard width is 13, compact width is 12. Outputs are 12 logits. The plan index is three times the descending sort key index plus the initial rotation index. Sort by occupied cell count, bounding area, base cell count or longest horizontal side. Break ties by catalogue ID. Try 0, 90 or 180 degrees first, then the next three quarter turns. The scan checks increasing Y then X, starting at zero. API coordinates are one-based. A plan stops on the first unplaceable part.

Generate uses seed 71 for 5,400 distinct baskets with both widths per basket. First 3,600 train, next 900 validate, final 900 test. The compact fine-tuning pool uses only the first 512 training baskets. Both fixed frequency lists use the full training split. The benchmark checks score parity before timing, excludes file loading, startup and HTTP, alternates order and reports the median of seven measured passes after one warm-up. Hardware, package versions and floating point differences can change results.
