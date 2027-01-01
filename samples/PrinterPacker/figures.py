import json
from pathlib import Path
parts=json.load(open('parts.json'))
jobs=[json.loads(line) for line in open('jobs.jsonl')][7200:9000]
r=json.load(open('ranks.json'))
def board(i,k=6,title='Northbridge',start=None):
    j=jobs[2*i+k%2]
    lines=['model "'+title+'"','display {"view":"Build plate"}']
    for n in j['ids']:
        name=list(parts)[n]
        lines.append(f'p{n}:Part "{name}" '+json.dumps(dict(layers=parts[name])))
    opt=dict(width=j['width'],depth=10,plan=r[k][i][0])
    if start is not None: opt.update(start=start)
    lines.append('plot printer "Build plate" '+json.dumps(opt))
    if i==26:
        lines.append('plot printer "Clip fitted" '+json.dumps(dict(width=12,depth=10,plan=r[7][i][0])))
        lines.append('plot printer "Fine-tuned" '+json.dumps(dict(width=12,depth=10,plan=r[9][i][0])))
    return '\n'.join(lines)
if __name__=='__main__':
    for i in [11,6,26]:
        Path(str(i)+'.boba').write_text(board(i))
