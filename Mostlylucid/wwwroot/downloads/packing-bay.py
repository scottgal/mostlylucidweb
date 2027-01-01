"""Crate Drop. Python 3.11, torch 2.8 and numpy. Run python packing-bay.py.
Each mask is a vertical slice (top row first), separated front to back by |.
Coordinates start at the front left corner on the floor. Rotations are quarter turns.
"""
from functools import lru_cache
import json
import random
import numpy as np
import torch
from torch import nn

SHAPES = {
    'Bridge': '####/#..#|####/#..#',
    'Train': '#..#/####|#..#/####',
    'Chair': '#../#../###/#.#|#../#../###/#.#',
    'Hammer': '###/.#./.#./.#.|###/.#./.#./.#.',
    'Boat': '..../####/.##.|.##./####/.##.|..../####/.##.',
    'Duck': '.##/.#./###|.../.#./###',
    'Castle': '#.#.#/#####|...../#####',
    'Step': '##./###|##./###|.../###',
}
CHALLENGES = [
    ('10002/00001/00000/10000', 5, 'Duck Bridge Step Chair Hammer Train'),
    ('110000/000000/000001/000012', 5, 'Hammer Bridge Boat Train Duck Castle Step'),
]


def cells(mask):
    return tuple(sorted((x,y,z) for y, layer in enumerate(mask.split('|'))
                        for z, line in enumerate(reversed(layer.split('/')))
                        for x, c in enumerate(line) if c == '#'))


def turn(shape, axis):
    a, b = (axis+1)%3, (axis+2)%3
    edge = max(p[a] for p in shape)
    rotated = []
    for point in shape:
        p = list(point)
        p[a], p[b] = p[b], edge-p[a]
        rotated.append(tuple(p))
    return tuple(sorted(rotated))


@lru_cache(None)
def turns(name):
    result = [cells(SHAPES[name])]
    for shape in result:
        for axis in (2, 0, 1):
            other = turn(shape, axis)
            if other not in result:
                result.append(other)
    return result


@lru_cache(None)
def placements(name, w, d):
    bottom, roof, moves = [], [], []
    for index, shape in enumerate(turns(name)):
        for y in range(d-max(p[1] for p in shape)):
            for x in range(w-max(p[0] for p in shape)):
                lo, hi = [-100]*(w*d), [-100]*(w*d)
                for a,b,c in shape:
                    k = (b+y)*w + a+x
                    lo[k] = max(lo[k], -c)
                    hi[k] = max(hi[k], c+1)
                bottom.append(lo)
                roof.append(hi)
                moves.append((index,x,y))
    return np.array(bottom), np.array(roof), moves


def drops(top, height, w, name):
    bottom, roof, moves = placements(name, w, len(top)//w)
    z = (top+bottom).max(axis=1)
    after = np.maximum(top, roof+z[:,None])
    legal = np.flatnonzero(after.max(axis=1)<=height)
    return after[legal], [moves[i] for i in legal]


def features(top, height, w, upcoming):
    gaps = height-top
    grid = top.reshape(-1,w)
    variation = sum(np.abs(np.diff(grid,axis=i)).sum() for i in (0,1))
    volume = len(top)*height
    values = [gaps.sum()/volume, gaps.max()/height, gaps.min()/height, variation/volume]
    for i in range(2):
        if i < len(upcoming):
            name = upcoming[i]
            options, _ = drops(top, height, w, name)
            values += [len(options)/len(placements(name,w,len(top)//w)[2]),len(turns(name)[0])/volume]
        else:
            values += [0, 0]
    return values


def possible(top,height,w,queue):
    if not queue:
        return True
    options, _ = drops(top,height,w,queue[0])
    if len(queue)==1:
        return len(options)>0
    return any(possible(t,height,w,queue[1:]) for t in options)


def floor_grid(floor):
    return np.array([int(c) for c in floor.replace('/','')])


def examples():
    rng = random.Random(71)
    for _ in range(1100):
        w,d = rng.choice([(4,4),(5,4),(5,5),(6,4)])
        height = rng.choice([4,5,6])
        top = np.array(rng.choices([0,0,0,0,1,2],k=w*d))
        if any(height==h and np.array_equal(floor_grid(f),top) for f,h,_ in CHALLENGES):
            continue
        queue = rng.sample(list(SHAPES),8)
        for i,name in enumerate(queue[:-1]):
            choices, _ = drops(top,height,w,name)
            if not len(choices):
                break
            top = rng.choice(choices)
            following = queue[i+1:i+3]
            yield features(top,height,w,following), float(possible(top,height,w,following))


def train():
    torch.manual_seed(71)
    torch.set_num_threads(1)
    x, y = map(torch.tensor, zip(*examples()))
    x = x.float()
    model = nn.Sequential(nn.Linear(8,12), nn.ReLU(), nn.Linear(12,1))
    opt = torch.optim.Adam(model.parameters(), lr=0.03)
    for _ in range(200):
        opt.zero_grad()
        loss = nn.functional.binary_cross_entropy_with_logits(model(x).flatten(), y)
        loss.backward()
        opt.step()
    print(len(y), 'positions,', int(y.sum()), 'positive labels')
    return model.eval()


@torch.no_grad()
def replay(model,floor,height,toys):
    top = floor_grid(floor)
    w = len(floor.split('/')[0])
    queue = toys.split()
    for i,name in enumerate(queue):
        options, moves = drops(top,height,w,name)
        if not moves:
            print('Blocked at',name)
            break
        inputs = torch.tensor([features(t,height,w,queue[i+1:i+3]) for t in options],dtype=torch.float32)
        best = int(model(inputs).argmax())
        top = options[best]
        print(name, moves[best], top.tolist())


if __name__ == '__main__':
    model = train()
    with open('bay-weights.json','w') as out:
        json.dump([p.detach().tolist() for p in model.parameters()],out)
    for game in CHALLENGES:
        replay(model,*game)
