"""Run after dotnet run -c Release -- generate. CPU only."""
import copy
import json
from pathlib import Path
import torch
from torch import nn

torch.set_num_threads(1)
parts = list(json.loads(Path('parts.json').read_text()))
jobs = [json.loads(line) for line in Path('jobs.jsonl').read_text().splitlines()]
assert len(jobs)==10800
ids = torch.tensor([j['ids'] for j in jobs])
context = torch.tensor([[(j['area']-130)/10, j['width']-13] for j in jobs])
labels = torch.tensor([j['counts'] for j in jobs]).eq(16).float()
train, validation, test = (torch.arange(a,b,2) for a,b in [(0,7200),(7200,9000),(9000,10800)])

class Ranker(nn.Module):
    def __init__(self,kind):
        super().__init__()
        self.kind = kind
        self.table = nn.Embedding(len(parts),8)
        if kind=='area':
            self.head=nn.Linear(2,12)
        elif kind=='linear':
            self.head=nn.Linear(10,12)
        else:
            self.head=nn.Sequential(nn.Linear(10,48), nn.ReLU(), nn.Linear(48,12))

    def forward(self, products, plate):
        if self.kind=='area':
            return self.head(plate)
        basket = self.table(products).sum(dim=1)
        return self.head(torch.cat([basket,plate],dim=1))

def fit(kind,seed=71,mode='base',base=None):
    torch.manual_seed(seed)
    model=Ranker(kind) if base is None else copy.deepcopy(base)
    if mode=='freeze':
        model.table.requires_grad_(False)
    opt=torch.optim.Adam(model.parameters(),lr=0.02 if base is None else 0.006)
    for _ in range(220 if mode=='base' else 60):
        rows=train[torch.randint(len(train) if mode=='base' else 512,(128,))]
        if mode!='base':
            rows+=1
        if mode=='replay':
            rows[:64]=train[torch.randint(len(train),(64,))]
        opt.zero_grad()
        scores=model(ids[rows],context[rows])
        loss=nn.functional.binary_cross_entropy_with_logits(scores,labels[rows])
        loss.backward()
        opt.step()
    return model.eval()

@torch.no_grad()
def rank(model,rows):
    if model is None:
        return labels[train+(int(rows[0])%2)].sum(0).argsort(descending=True,stable=True).expand(len(rows),-1)
    return model(ids[rows],context[rows]).argsort(dim=1,descending=True,stable=True)

def metrics(model,rows):
    order=rank(model,rows)
    hits=labels[rows].gather(1,order).bool()
    calls=torch.where(hits.any(1),hits.int().argmax(1)+1,12)
    return [int(hits[:,0].sum()),int(hits[:,:3].any(1).sum()),int(calls.sum())]

def write(file,data):
    Path(file).write_text(json.dumps(data,indent=2))

if __name__=='__main__':
    area,linear,network = [fit(k) for k in ['area','linear','network']]
    models=[None,area,linear,network]
    print('Validation successes per rule',labels[validation].sum(0))
    print('Success rate first strategy',labels[train,0].sum(),labels[validation,0].sum())
    print('Some success',labels[validation].any(1).sum())
    print('Frequency, area, embeddings, hidden', [metrics(m,validation) for m in models])
    for seed in [71,72,73]:
        base=network if seed==71 else fit('network',seed)
        for mode in ['base','scratch','freeze','full','replay']:
            model=base if mode=='base' else fit('network',seed,mode,None if mode=='scratch' else base)
            print(seed,mode,metrics(model,validation),metrics(model,validation+1))
    adapted=fit('network',71,'replay',network)
    models.append(adapted)
    for name,model,shift in [('standard',network,0),('compact',adapted,1)]:
        print('test',name,metrics(None,test+shift),metrics(model,test+shift))
        torch.onnx.export(model,(ids[:1],context[:1]),name+'.onnx',input_names=['ids','plate'],
            output_names=['scores'],opset_version=18,dynamo=False)
        order=rank(None,test+shift)[0].tolist()
        write(name+'.json',dict(frequency=order,cases=[dict(row=int(row),scores=model(
            ids[row:row+1],context[row:row+1])[0].detach().tolist()) for row in (validation+shift)[:32]]))
    torch.manual_seed(71)
    write('embeddings.json',dict(initial=Ranker('linear').table.weight.tolist(),trained=linear.table.weight.tolist()))
    write('ranks.json',[rank(m,validation+shift).tolist() for m in models for shift in [0,1]])
