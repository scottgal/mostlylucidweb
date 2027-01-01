import { readFileSync, readdirSync } from 'node:fs';
import { runInNewContext } from 'node:vm';
import { describe, expect, it } from 'vitest';

const html = readFileSync('wwwroot/interactive/explainers/boba.html', 'utf8');
const source = html.slice(html.indexOf('const BobaDefinition='), html.indexOf("if(typeof module!=='undefined')module.exports=BobaDefinition;"));
const parser = runInNewContext(source + 'BobaDefinition');
const oldLayouts = JSON.parse(readFileSync('src/js/__tests__/fixtures/boba-packing.json', 'utf8'));
const figures = readdirSync('Markdown')
    .filter(file => file === 'dimensional-entities.md' || file.startsWith('pytorch-for-dotnet-developers') && file.endsWith('.md'))
    .flatMap(file => [...readFileSync('Markdown/' + file, 'utf8').matchAll(/^```boba\r?\n([\s\S]+?)^```/gm)]
        .map(match => [file, match[1]]));

describe('Boba article figures', () => {
    it.each(figures)('round trips the definition in %s', (_, text) => {
        expect(Buffer.byteLength(text)).toBeLessThanOrEqual(16384);
        const model = parser.parse(text);
        expect(parser.parse(parser.serialize(model))).toEqual(model);
        for (const view of model.views) expect(parser.project(model, view).frames.length).toBeGreaterThan(0);
    });

    it.each([
        'plot matrix "M" {"before":"a","after":"b","columns":2}',
        'plot window "W" {"width":2,"prefix":"a","filters":1}',
        'plot quadratic "Q" {"start":1,"minimum":2,"scale":-1}',
        'plot unknown "U" {}',
    ])('rejects invalid plot %s', plot => {
        expect(() => parser.parse('a:Row {"lr":1}\n' + plot)).toThrow();
    });
});

describe('Boba embedding projection', () => {
    const source = figures.find(([name]) => name.endsWith('-embeddings.md'))[1];
    const model = parser.parse(source);
    const { options } = model.plots.find(plot => plot.kind === 'embedding');
    const space = parser.embedding(model.entities, options);

    it('distinguishes the signal’s projected neighbour from its full match', () => {
        expect(space.agreement(1, 3)).toBe(12);
        const { full, projected } = space.neighbours(1, 'p1');
        expect(full[0].id).toBe('p16');
        expect(projected[0].id).toBe('p21');
        expect(space.neighbours(0, 'p2').full[0].id).toBe('p20');
        expect(space.neighbours(1, 'p2').full[0].cosine).toBeCloseTo(0.598827, 5);
    });

    it('packs all five toys into distinct cells of the 6 by 5 by 4 tote', () => {
        const [, definition] = oldLayouts.find(([, text]) => text.includes('Maya and the five toys'));
        const cells = parser.parse(definition).entities.map(e => e.properties);
        expect(cells.length).toBe(109);
        expect(new Set(cells.map(c => [c.X, c.Y, c.Z].join(','))).size).toBe(109);
        for (const { X, Y, Z } of cells) {
            expect(X >= 0 && X < 6 && Y >= 0 && Y < 5 && Z >= 0 && Z < 4).toBe(true);
        }
        expect([1, 2, 3, 4, 5].map(step => cells.filter(c => c.Step === step).length))
            .toEqual([27, 16, 36, 18, 12]);
    });

    it('supports a single table and rejects zero vectors', () => {
        const single = 'a:Row {"v1":1,"v2":0,"v3":0}\nb:Row {"v1":0,"v2":1,"v3":0}\n' +
            'plot embedding "Map" {"after":"v","columns":3}';
        const data = parser.parse(single);
        const map = parser.embedding(data.entities, data.plots[0].options);
        expect(map.frames).toHaveLength(1);
        expect(map.neighbours(0, 'a').full[0].cosine).toBe(0);
        expect(map.neighbours(0, 'a').projected[0].distance).toBeCloseTo(Math.SQRT2);
        expect(() => parser.parse(single.replace('"v1":1', '"v1":0'))).toThrow(/nonzero/);
    });
});

describe('Boba dependency graphs', () => {
    const graph = 'a:Input\nb:Input\nc:Add\nd:Output\na --> c : left\nb --> c : right\nc --> d : result';
    const plot = '\nplot dag "Flow" {}';
    it('traces only dependencies or descendants through a join', () => {
        const model = parser.parse(graph + plot);
        expect([...parser.trace(model, 'c', false).nodes]).toEqual(['c', 'a', 'b']);
        expect([...parser.trace(model, 'a', true).nodes]).toEqual(['a', 'c', 'd']);
    });
    it('rejects feedback only when the author requests a DAG', () => {
        const cycle = graph + '\nd --> a : feedback';
        expect(() => parser.parse(cycle)).not.toThrow();
        expect(() => parser.parse(cycle + plot)).toThrow(/cycle/);
    });
});

describe('Boba recordings', () => {
    const recordings = runInNewContext(html.slice(html.indexOf('function trafficRows()'),
        html.indexOf("const view=$('view')")) + '({demo, branchRecording, areaRadius})');
    it('derives the article snapshots from request and branch counts', { timeout: 20000 }, () => {
        const traffic = recordings.demo();
        expect(traffic.frames).toHaveLength(97);
        expect(traffic.frames[41].points).toHaveLength(620);
        expect(traffic.frames[41].points[176].vector).toEqual([7, 85, 2, 19, 3, 942, 94]);
        expect(traffic.frames[42].points[176].vector).toEqual([4, 76, 1, 16, 30, 630, 81]);
        expect(traffic.frames.every(f => f.points.every(({vector: [pages, api, assets, routes, errors, , requests]}) =>
            pages + api + assets === requests && routes <= requests && errors <= requests))).toBe(true);
        const branches = recordings.branchRecording();
        expect(branches.frames).toHaveLength(84);
        expect(branches.frames[0].points).toHaveLength(240);
        expect(branches.frames[4].points[0].vector).toEqual([10, 19, 34, 60.5, 2070, 53]);
    });

    it('scales area over the recording and handles a constant dimension', () => {
        const radius = recordings.areaRadius;
        expect(radius(0, -1, 1, 2, 10) ** 2).toBeCloseTo(52);
        expect(radius(4, 4, 4, 2, 10)).toBe(2);
    });

    it('accepts a numeric size property outside the three spatial axes', () => {
        const source = `model "Traffic"
view Client "Load" a b c
display {"view":"Load","size":"errors"}
a:Client {"a":1,"b":2,"c":3,"errors":1}
b:Client {"a":1,"b":2,"c":3,"errors":9}`;
        expect(parser.parse(source).display.size).toBe('errors');
        expect(() => parser.parse(source.replace('"errors":9', '"errors":"nine"'))).toThrow();
    });
});

describe('Bookshop comparisons', () => {
    const models = figures.filter(([file]) => file === 'dimensional-entities.md').map(([,text]) => parser.parse(text));
    const rank = runInNewContext(html.slice(html.indexOf('function rankProfiles('),html.indexOf('function startFigure('))+'rankProfiles');

    it.each([[0, 4, 'R38', 'R52', 18], [4, 0, 'Crime-1', 'SF-5', 32]])(
        'recalculates the nearest neighbour without moving projection %i', (i, excluded, initial, changed, retained) => {
            const model = models[i];
            const space = parser.embedding(model.entities, model.plots[0].options);
            const points = space.frames[0];
            const target = points.find(p => p.id === model.display.focus);
            const enabled = new Set(Array.from({length:12}, (_,j) => j));
            expect(rank(points,target,enabled)[0].point.id).toBe(initial);
            enabled.delete(excluded);
            expect(rank(points,target,enabled)[0].point.id).toBe(changed);
            expect(space.agreement(0,3)).toBe(retained);
            expect(space.agreement(0,12)).toBe(points.length);
            expect(rank(points,target,new Set())).toHaveLength(0);
        });

    it('compares a reader with audience profiles over the same dimensions', () => {
        const model = models[5];
        const space = parser.embedding(model.entities, model.plots[0].options);
        expect(space.neighbours(0, 'R16', 12).full.slice(0,3).map(p => p.id)).toEqual(['Food-30','Food-5','Food-35']);
    });
});

describe('Recommendation and packing examples', () => {
    const figure = name => parser.parse([...figures, ...oldLayouts].find(([, text]) => text.includes(name))[1]);

    it('separates missing candidates from ranking errors for all 96 readers', () => {
        const model = figure('Which books could I have recommended?');
        const rows = model.entities.map(e => e.properties);
        expect(rows).toHaveLength(96);
        expect(rows.filter(r => !r.Available)).toHaveLength(12);
        expect(rows.filter(r => r.Similar)).toHaveLength(2);
        expect(rows.filter(r => r.Popular)).toHaveLength(6);
        expect(rows.filter(r => r.Similar && r.Popular)).toHaveLength(1);
        expect(new Set(rows.map(r => [r.Available, r.Similar, r.Popular].join(','))).size).toBe(11);
        expect(model.entities.find(e => e.name === 'Jo').properties)
            .toMatchObject({ Available: 3, Similar: 0, Popular: 1 });
        expect(model.views[0].axes[1]).toBe('Available');
    });

    it('fits Dee’s jigsaw in the top layer on the fourth attempt', () => {
        const model = figure('Dee’s jigsaw');
        const { options } = model.plots[0];
        const place = order => parser.pack(model.entities, options, order.split(' '));
        expect(place(options.order).failed).toBe('jigsaw');
        const fallback = place(options.compare);
        expect(fallback.failed).toBeNull();
        expect(fallback.placed.at(-1)).toEqual({id:'jigsaw',x:2,y:0,z:3,w:4,d:3,h:1});
    });
});

describe('Playing against the packing network', () => {
    const rounds = oldLayouts.filter(([name]) => name.endsWith('-playing-tetris.md'))
        .map(([, text]) => parser.parse(text)).filter(model => model.plots[0].kind === "packing");

    function waysToFinish({ entities, plots }) {
        function count(order, remaining) {
            if (parser.pack(entities, plots[0].options, order).failed) return 0;
            if (!remaining.length) return 1;
            return remaining.reduce((sum, id) =>
                sum + count([...order, id], remaining.filter(other => other !== id)), 0);
        }
        const ids = entities.map(e => e.id);
        return Object.fromEntries(ids.map(id => [id, count([id], ids.filter(other => other !== id))]));
    }

    it('allows every opening for Molly and only the doll for Oscar', () => {
        expect(waysToFinish(rounds[0])).toEqual({ yoyo: 3, kite: 3, robot: 4, train: 6, tower: 6 });
        expect(waysToFinish(rounds[1])).toEqual({ yoyo: 0, robot: 0, doll: 2, train: 0, tower: 0 });
    });

    it('counts only winning continuations of the chosen opening', () => {
        for (const { entities, plots } of rounds) {
            expect(plots[0].options.winningSequences).toBe(true);
            const count = prefix => parser.winningSequences(entities, plots[0].options, prefix);
            const molly = entities.some(e => e.id === 'kite');
            expect(count([])).toBe(molly ? 22 : 2);
            expect(count(['train'])).toBe(molly ? 6 : 0);
            if (!molly) {
                const order = ['doll', 'tower', 'train', 'robot', 'yoyo'];
                expect(order.map((_, i) => count(order.slice(0, i + 1)))).toEqual([2, 2, 2, 1, 1]);
            }
        }
    });

    it('shows matching footprints but different heights on the first move', () => {
        const { entities, plots } = rounds[2];
        const opts = plots[0].options;
        const first = parser.pack(entities, opts, opts.order.split(' '));
        const second = parser.pack(entities, opts, opts.compare.split(' '));
        expect(opts.start).toBe(1);
        expect(first.placed[0]).toMatchObject({ x: 0, y: 0, w: 3, d: 4, h: 3 });
        expect(second.placed[0]).toMatchObject({ x: 0, y: 0, w: 3, d: 4, h: 2 });
        expect(first.failed).toBe('robot');
        expect(second.failed).toBeNull();
    });
});

describe('Loading bay', () => {
    const bays = oldLayouts.filter(([, text]) => text.includes('plot bay "Loading bay"')).map(([, text]) => {
        const model = parser.parse(text);
        return parser.loadingBay(model.entities, model.plots[0].options);
    });
    const small = bays.find(bay => bay.W === 5);
    const large = bays.find(bay => bay.W === 6);

    function play(bay, choices) {
        let top = bay.floor;
        const path = [];
        for (let i = 0; i < bay.toys.length; i++) {
            const move = choices ? bay.drop(top, i, ...choices[i]) : bay.suggest(top, i);
            if (!move?.fits) break;
            const { r, x, y, z } = move;
            const next = top.slice();
            let supported = false;
            for (const [a, b, c] of bay.toys[i].turns[r].cells) {
                const index = (b + y) * bay.W + a + x;
                expect(c + z).toBeGreaterThanOrEqual(top[index]);
                expect(c + z).toBeLessThan(bay.H);
                if (c + z === top[index]) supported = true;
                next[index] = Math.max(next[index], c + z + 1);
            }
            expect(supported).toBe(true);
            expect(bay.after(top, move)).toEqual(next);
            path.push([r, x, y]);
            top = next;
        }
        return path;
    }

    it('reproduces the PyTorch landings in both crates', () => {
        expect(play(small)).toEqual([[12,1,0],[7,0,2],[13,3,1],[22,1,0],[8,0,0]]);
        expect(play(large)).toEqual([[4,0,0],[9,2,0],[3,3,0],[7,2,0],[1,0,0],[18,1,2]]);
    });

    it('lets a player win both challenges', () => {
        expect(play(small, [[0,1,0],[7,1,2],[23,2,0],[0,0,2],[0,2,2],[3,0,0]])).toHaveLength(6);
        expect(play(large, [[7,0,1],[5,0,0],[5,2,0],[6,0,0],[3,3,2],[3,4,0],[19,2,0]])).toHaveLength(7);
    });

    it('fits a raised floor under the bridge and rejects an overhang', () => {
        const floor = small.floor.map(() => 0);
        floor[1] = 1;
        expect(small.drop(floor, 1, 0, 0, 0).z).toBe(0);
        expect(small.drop(floor, 1, 0, 1, 0).z).toBe(1);
        expect(small.drop(floor, 1, 0, 2, 0)).toBeNull();
    });
});

describe('Printer Packer', () => {
    const job = name => parser.parse(figures.find(([, source]) => source.startsWith('model "' + name))[1]);
    const standard = job('Northbridge · three parts in one column');
    const plate = parser.printer(standard.entities, standard.plots[0].options);

    it('agrees with the twelve C# results and the three parts sharing a column', () => {
        expect(Array.from({length: 12}, (_, i) => plate.pack(i).length))
            .toEqual([13,13,16,16,13,16,13,13,13,13,12,14]);
        const board = new Uint8Array(plate.W * plate.D);
        const stack = [];
        for (const m of plate.pack(standard.plots[0].options.plan)) {
            expect(plate.check(board, m)).toBe(-1);
            plate.place(board, m);
            const part = plate.parts[m.id];
            for (const [x,y,z] of part.turns[m.r].cells)
                if (m.x+x === 7 && m.y+y === 6) stack[z] = part.name;
        }
        expect(stack).toEqual(['Wagon','Wagon','Shelter','Gantry']);
        expect([1,2,4,8].map(bit => board.filter(mask => mask & bit).length)).toEqual([102,108,93,51]);
    });

    it('catches a collision with the gantry despite a clear first layer', () => {
        const grid = new Uint8Array(plate.W * plate.D);
        const id = name => plate.parts.find(p => p.name === name).id;
        plate.place(grid, {id:id('Gantry'), x:0, y:0, r:0});
        expect(plate.check(grid, {id:id('Clock'), x:2, y:0, r:0})).toBe(3);
        expect(plate.check(grid, {id:id('Clock'), x:7, y:0, r:0})).toBe(-1);
    });

    it('shows the rotated Leith plate and the three equal-area jobs', () => {
        const leith = job('Leith · sixteen');
        const opts = leith.plots[0].options;
        expect(opts.full).toBe(true);
        const demo = parser.printer(leith.entities, opts);
        const moves = demo.pack(opts.plan);
        expect(moves).toHaveLength(16);
        expect(moves.filter(m => m.r >= 4)).toHaveLength(6);
        const board = new Uint32Array(130);
        for (const move of moves) demo.place(board, move);
        expect(board.filter(Boolean)).toHaveLength(126);
        expect(board.filter(v => v & 1)).toHaveLength(120);

        const comparison = job('Three jobs with');
        expect(comparison.plots.map(({options}) => {
            const p = parser.printer(comparison.entities, options);
            expect(p.parts.reduce((sum, part) => sum + part.keys[1], 0)).toBe(141);
            return Array.from({length:12}, (_, i) => p.pack(i).length).filter(n => n === 16).length;
        })).toEqual([12,3,0]);
        const gantry = job('What fits underneath');
        expect(gantry.plots.map(({options}) => parser.printer(gantry.entities, options).pack(3).length))
            .toEqual([1,2]);
    });

    it('rotates Northbridge about three axes and preserves the original search on request', () => {
        const m = job('Northbridge · turn it around again');
        const p = parser.printer(m.entities, m.plots[0].options);
        expect(p.H).toBe(7);
        for (const part of p.parts) {
            expect(part.turns).toHaveLength(24);
            for (const [r, pose] of part.turns.entries()) {
                expect(pose.cells).toHaveLength(part.keys[0]);
                for (const axis of ['X','Y','Z']) {
                    let index = r;
                    for (let i = 0; i < 4; i++) index = p.rotate(index, axis);
                    expect(index).toBe(r);
                }
            }
        }
        const station = p.parts.find(part => part.name === 'Station');
        expect(station.turns[p.rotate(0, 'X')]).toMatchObject({w:4, d:4, h:3});
        for (let i = 0; i < 12; i++) expect(p.pack(i, false)).toEqual(plate.pack(i));
        expect(Array.from({length:12}, (_, i) => p.pack(i).length))
            .toEqual([16,14,16,13,16,12,15,15,15,14,16,14]);
        expect(p.pack(3)[1]).toEqual({id:station.id, x:1, y:0, r:4});
        expect(p.pack(3,false)[1]).toEqual({id:station.id, x:7, y:0, r:0});
    });

    it('rescues Riverside by moving only the fence', () => {
        const m = job('Riverside');
        const options = m.plots[0].options;
        const p = parser.printer(m.entities, options);
        const path = p.pack(options.plan);
        expect(path).toHaveLength(15);
        const old = path.pop();
        expect(p.parts[old.id].name).toBe('Fence');
        const board = new Uint8Array(p.W*p.D);
        for (const move of path) p.place(board, move);
        const fence = {...old, x:old.x-3, y:old.y+1};
        expect(p.check(board, fence)).toBe(-1);
        p.place(board, fence);
        expect(p.check(board, {id:p.parts.find(t=>t.name==='Clock').id, x:7,y:8,r:0})).toBe(-1);
    });

    it('needs different first choices for Northbridge and Slateford', () => {
        const m = job('Two jobs with 141 squares');
        const wins = m.plots.map(({options}) => {
            const p = parser.printer(m.entities, options);
            expect(p.parts.reduce((sum, part) => sum + part.keys[1], 0)).toBe(141);
            expect(p.pack(options.plan)).toHaveLength(16);
            return Array.from({length:12}, (_, i) => i).filter(i => p.pack(i).length === 16);
        });
        expect(wins).toEqual([[2, 3, 5], [4]]);
    });

    it('fits Haymarket by moving the lamp after all twelve routines fail', () => {
        const m = job('Haymarket');
        const options = m.plots[0].options;
        const p = parser.printer(m.entities, options);
        expect(Array.from({ length: 12 }, (_, i) => p.pack(i).length))
            .toEqual([13,13,13,15,15,10,13,12,14,14,14,14]);
        const board = new Uint8Array(p.W*p.D);
        for (const move of p.pack(options.plan)) {
            if (p.parts[move.id].name !== 'Lamp') p.place(board, move);
        }
        const move = (name, x, y, r) => ({id:p.parts.find(t=>t.name===name).id, x, y, r});
        const lamp = move('Lamp', 9, 7, 3);
        expect(p.check(board, lamp)).toBe(-1);
        p.place(board, lamp);
        expect(p.check(board, move('Clock', 3, 7, 0))).toBe(-1);
    });

    it('recomputes layouts when the usable plate shrinks', () => {
        const m = job('Westbank');
        expect(m.plots.map(({options}) => parser.printer(m.entities, options).pack(options.plan).length))
            .toEqual([16,15,16]);
    });
});
