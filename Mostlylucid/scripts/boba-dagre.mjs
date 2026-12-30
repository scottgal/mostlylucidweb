// Run with node scripts/boba-dagre.mjs after updating Mermaid's dagre-d3-es.
// Embed only the graph and layout modules so article figures work offline.
import { readFile, writeFile } from 'node:fs/promises';
import { resolve } from 'node:path';
import webpack from 'webpack';
import { tmpdir } from 'node:os';
import { mkdtemp, rm } from 'node:fs/promises';

const directory = await mkdtemp(resolve(tmpdir(), 'boba-layout-'));
try {
    const entry = resolve(directory, 'entry.mjs');
    const src = resolve('node_modules/dagre-d3-es/src');
    await writeFile(entry, `export {Graph} from ${JSON.stringify(src + '/graphlib/index.js')};
export {layout} from ${JSON.stringify(src + '/dagre/layout.js')};`);
    await new Promise((ok, fail) => webpack({
        mode: 'production', entry, devtool: false,
        output: { path: directory, filename: 'dagre.js', library: 'BobaDagre' },
    }, (error, stats) => error || stats.hasErrors() ? fail(error || Error(stats.toString())) : ok()));
    const notices = await Promise.all(['dagre-d3-es/LICENSE.md', 'lodash-es/LICENSE']
        .map(file => readFile(resolve('node_modules', file), 'utf8')));
    const code = await readFile(resolve(directory, 'dagre.js'), 'utf8');
    const file = 'wwwroot/interactive/explainers/boba.html';
    const html = await readFile(file, 'utf8');
    const region = /<!-- Dagre start -->[\s\S]*?<!-- Dagre end -->/;
    if (!region.test(html)) throw Error('Missing Dagre region');
    await writeFile(file, html.replace(region, () =>
        `<!-- Dagre start -->\n<script>\n/*! ${notices.join('\n')} */\n${code}\n</script>\n<!-- Dagre end -->`));
} finally {
    await rm(directory, { recursive: true, force: true });
}
