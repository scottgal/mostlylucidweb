"""Generate Boba build plates from validation jobs and the saved strategy scores."""
import json
from pathlib import Path

parts = json.loads(Path("parts.json").read_text())
jobs = [json.loads(line) for line in Path("jobs.jsonl").read_text().splitlines()[7200:9000]]
ranks = json.loads(Path("ranks.json").read_text())

# train.py emits a pair of rankings per model, wide first, then compact.
# Models are fixed frequency, area, linear, hidden layer and replay.
STANDARD = 6
ORIGINAL_ON_COMPACT = 7
REPLAY_ON_COMPACT = 9


def board(index, title):
    job = jobs[2 * index]
    lines = [f'model "{title}"', 'display {"view":"Build plate"}']
    for part_id in job["ids"]:
        name = list(parts)[part_id]
        shape = json.dumps({"layers": parts[name]})
        lines.append(f'p{part_id}:Part "{name}" {shape}')

    def view(label, ranking, **options):
        # Only the prediction is recorded. Boba computes the placements itself.
        row = jobs[2 * index + ranking % 2]
        settings = dict(width=row["width"], depth=10, plan=ranks[ranking][index][0], **options)
        lines.append(f'plot printer "{label}" ' + json.dumps(settings))

    if index == 314:
        view("Build plate", STANDARD, tumble=True, full=True)
    else:
        view("Build plate", STANDARD)
    if index == 26:
        view("Clip fitted", ORIGINAL_ON_COMPACT)
        view("Fine-tuned", REPLAY_ON_COMPACT)
    return "\n".join(lines)


if __name__ == "__main__":
    for index, title in [(314, "Leith"), (11, "Northbridge"), (6, "Riverside"), (26, "Westbank")]:
        Path(f"{index}.boba").write_text(board(index, title))
