import { readFileSync, readdirSync } from 'node:fs';
import { runInNewContext } from 'node:vm';
import { describe, expect, it } from 'vitest';

const html = readFileSync('wwwroot/interactive/explainers/boba.html', 'utf8');
const source = html.slice(html.indexOf('const BobaDefinition='), html.indexOf("if(typeof module!=='undefined')module.exports=BobaDefinition;"));
const parser = runInNewContext(source + 'BobaDefinition');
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

    it('distinguishes the jigsaw’s projected neighbour from its full match', () => {
        expect([1, 2, 3, 4, 5, 6, 7, 8].map(k => space.agreement(1, k)))
            .toEqual([3, 6, 8, 14, 14, 16, 20, 24]);
        expect(space.fraction).toBeCloseTo(0.562525195, 7);
        const { full, projected } = space.neighbours(1, 'p4');
        expect(full[0].id).toBe('p20');
        expect(full[0].cosine).toBeCloseTo(0.613737, 5);
        expect(projected[0].id).toBe('p3');
        expect(space.neighbours(0, 'p16').full[0].id).toBe('p23');
        expect(space.neighbours(1, 'p16').full[0].id).toBe('p17');
    });

    it('packs all five toys into distinct cells of the 6 by 5 by 4 tote', () => {
        const [, definition] = figures.find(([, text]) => text.includes('Maya and the five toys'));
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
    it('derives the article snapshots from request and branch counts', () => {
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
    const figure = name => parser.parse(figures.find(([, text]) => text.includes(name))[1]);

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
