import { readFileSync } from 'node:fs';
import { runInNewContext } from 'node:vm';
import { describe, expect, it } from 'vitest';

const html = readFileSync('wwwroot/interactive/explainers/boba.html', 'utf8');
function section(start, end) {
    const first = html.indexOf(start);
    const last = html.indexOf(end, first);
    if (first < 0 || last < 0) throw Error('Missing viewer section ' + start);
    return html.slice(first, last);
}
const definition = runInNewContext(section('const BobaDefinition=', 'if(typeof module') + 'BobaDefinition');
const rank = runInNewContext(section('function rankProfiles(', 'function startFigure(') + 'rankProfiles');

describe('Boba dimension controls', () => {
    it('uses elapsed days and signed changes from the first observation', () => {
        const model = definition.parse(`model "Changes"
a:Reader "Jo" {"books":7}
b:Reader "Finn" {"books":9}
at 2026-11-01
at 2026-11-05
a {"books":4}`);
        const at = step => definition.state(model, step);
        const value = runInNewContext(section('function observedValue(', 'trail.onclick=') +
            'observedValue', {model, at});
        expect(value('time', ['books'], 'a', 1)).toBe(4);
        expect(value('d0', ['books'], 'a', 1)).toBe(-3);
        expect(value('d0', ['books'], 'b', 1)).toBe(0);
        expect(value('0', ['books'], 'a', 1)).toBe(4);
    });

    it('ranks in the enabled dimensions and leaves map coordinates alone', () => {
        const points = [[3,1,4],[3,1,0],[1,3,4]].map((raw, id) => ({id, raw}));
        const original = structuredClone(points);
        expect(rank(points, points[0], [0,1,2])[0].point.id).toBe(2);
        expect(rank(points, points[0], [0,1])[0].point.id).toBe(1);
        expect(rank(points, points[1], [2])).toEqual([]);
        expect(points).toEqual(original);
    });

    it('colours exactly the points retaining a full-space match, including ties', () => {
        const rows = [[1,1,2,0],[2,1,1,1],[2,1,1,1],[1,2,3,1],[4,1,1,2],[1,1,1,4]];
        const list = rows.map(([v1,v2,v3,v4],id) => ({id, properties:{v1,v2,v3,v4}}));
        const space = definition.embedding(list, {after:'v', columns:4});
        expect(space.retainedIds(0,4)).toEqual([0,1,2,3,4,5]);
        expect(space.retainedIds(0,1)).toContain(1);
        expect(space.retainedIds(0,1).length).toBeLessThan(list.length);
    });
});
