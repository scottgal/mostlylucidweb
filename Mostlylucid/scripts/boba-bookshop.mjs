// Rebuild the article's Boba definitions from synthetic purchases.
// Run from Mostlylucid with node scripts/boba-bookshop.mjs
import { readFileSync, writeFileSync } from 'node:fs';

const genres = 'Crime History SF Travel Food Art Nature Sport Science Poetry Fantasy Music'.split(' ');
const readers = Array.from({length: 96}, (_, i) => 'R' + String(i + 1).padStart(2, '0'));
// Stable display names are shared by the heatmap, network, replay and both similarity maps.
const names = `Eva Tom Lea Raj Nia Leo Mei Sam Isla Ben Amy Dan Liv Gus Ivy Jo
Cal Ann Kit Zara Ada Ian Ali Pip Tess Bo Meg Omar Eli Lin Ray Asha
Cleo Eve Kim Rory Sue Finn Kai Mae Liz Ari Una Jan Al Tim Ash Mo
Rob Beth Max Bea Jay Fay Jim Ed Joy Lou Neil Ted Lily Aliya Jem Val
Pat Mia Rui Guy Bill Fran Ken Izzy Len Hal Yaz Noa Leon Wes Zed Carl
Ava Ana Dale Nell Erin Pete Luke Sal Dee Ron Tony Uma Kofi Zoe Jen Sid`.split(/\s+/);
if (new Set(names).size !== readers.length || names.length !== readers.length) throw Error('Check reader names');
const displayNames = new Map(readers.map((id, i) => [id, names[i]]));
function label(id) {
    return displayNames.has(id) ? ' ' + JSON.stringify(displayNames.get(id)) : '';
}
const books = Array.from({length: 480}, (_, i) => genres[i % 12] + '-' + (1 + Math.floor(i / 12)));
// Titles follow catalogue order within each genre. Sales and matches still use the original keys.
const titles = [
    'Cold Case|The Alibi|No Witness|Black Ice|The Wharf|Thin Air|The Informant|High Tide|After Dark|Cell 17',
    'Roman Roads|Lost Kings|Silk Routes|The Levellers|Iron Age|The Border|The Raj|The Picts|The Guilds|Early Rome',
    'Ion Storm|Red Shift|First Contact|Star Maps|Moonbase|Far Orbit|Beacon|Second Sun|Signal Lost|Offworld',
    'Night Trains|Kyoto|The Alps|On Foot|The Isles|Lisbon|The Danube|Northbound|Java|Ferry Tales',
    'Hot Soup|Bread|Citrus|Spices|Slow Cooking|Baking|Tapas|Good Eggs|Pickles|Street Food',
    'Still Life|Inks|Blue|Watercolour|The Nude|Landscapes|The Studio|Etching|Clay|Portraits',
    'The Orchard|Woodland|Wild Bees|Seabirds|The River|High Peaks|Rock Pools|Pond Life|Migrations|Badgers',
    'Extra Time|The Crease|Open Water|The Tour|Downhill|Match Day|The Ring|Rally|Fast Lane|The Rink',
    'Gravity|Deep Time|Atoms|Light|Dark Matter|Cells|Weather|The Genome|The Brain|Stars',
    'Frost|Salt|At Dusk|Quiet Rooms|The Garden|Glass|Small Hours|Ash|Winter Light|Dawn',
    'Dragon Song|The Tower|The Oracle|Wyrm|Spellbound|Elfland|Wild Magic|The Crown|The Portal|Ice Queen',
    'Blue Notes|The Fugue|Jazz|Opera|The Quartet|Bass Lines|Chords|Singing|Rhythm|Strings'
].map(row => row.split('|'));
for (const [i, id] of books.slice(0,120).entries()) displayNames.set(id,titles[i%12][Math.floor(i/12)]);
displayNames.set('Food-30','Fresh Pasta');
displayNames.set('Food-35','The Spice Tin');
let seed = 765;
function random() {
    seed = (Math.imul(1664525, seed) + 1013904223) >>> 0;
    return seed / 4294967296;
}

// Each event is one purchase. Preference groups affect sampling only.
const purchases = [];
for (const reader of readers) {
    const favourite = Math.floor(random() * 12);
    const next = Math.floor(random() * 12);
    const frequency = .18 + .31 * random();
    for (let day = 0; day < 84; day++) {
        if (random() >= frequency) continue;
        const category = random() < .42 ? (day < 56 ? favourite : next) : Math.floor(random() * 12);
        const edition = random() < .25 ? Math.floor(day / 9) : Math.floor(random() * 40);
        purchases.push({reader, day, book: books[edition * 12 + category]});
    }
}

function counts(keys) {
    return Object.fromEntries(keys.map(key => [key, 0]));
}
const weeks = Array.from({length: 12}, (_, i) => 'W' + (i + 1));
const history = readers.map(reader => purchases.filter(row => row.reader === reader));
const profiles = history.map(rows => {
    const profile = counts(genres);
    for (const {book} of rows) profile[book.split('-')[0]]++;
    return profile;
});
const sales = books.map(id => {
    const profile = counts(weeks);
    for (const {day, book} of purchases) if (book === id) profile[weeks[Math.floor(day / 7)]]++;
    return profile;
});

function space(title, ids, rows, dimensions, focus) {
    const lines = ['model ' + JSON.stringify(title), 'display ' + JSON.stringify({view:'Similarity',focus,labels:false})];
    rows.forEach((row, i) => {
        const vector = Object.fromEntries(dimensions.map((name,j) => ['v' + (j + 1),row[name]]));
        const type = ids === readers ? dimensions.reduce((a,b) => row[a] >= row[b] ? a : b) : ids[i].split('-')[0];
        lines.push(ids[i] + ':' + type + label(ids[i]) + ' ' + JSON.stringify(vector));
    });
    lines.push('plot embedding "Similarity" ' + JSON.stringify({after:'v',columns:12,dimensions:dimensions.join(' '),compare:dimensions===weeks}));
    return lines.join('\n');
}

function replay() {
    const lines = ['model "The last four weeks"', 'display {"view":"Fiction","labels":false,"focus":"R09","seconds":0.55,"loop":false}'];
    const running = readers.map(() => counts(genres));
    const fields = ['Crime','SF','Fantasy','History','Travel','Food'];
    const snapshot = row => Object.fromEntries(fields.map(key => [key,row[key]]));
    for (let day = 0; day < 84; day++) {
        const changes = new Map();
        for (const {reader,book} of purchases.filter(p => p.day === day)) {
            const i = readers.indexOf(reader), name = book.split('-')[0];
            running[i][name]++;
            if (fields.includes(name)) changes.set(reader,{[name]:running[i][name]});
        }
        if (day < 55) continue;
        if (day === 55) {
            running.forEach((row,i) => {
                const favourite = genres.reduce((a,b) => row[a] >= row[b] ? a : b);
                lines.push(readers[i] + ':' + favourite + label(readers[i]) + ' ' + JSON.stringify(snapshot(row)));
            });
            lines.push('view * "Fiction" Crime SF Fantasy','view * "Nonfiction" History Travel Food');
        }
        lines.push('at ' + new Date(Date.UTC(2026,8,7 + day)).toISOString().slice(0,10));
        if (day > 55) for (const [id,change] of changes) lines.push(id + ' ' + JSON.stringify(change));
    }
    return lines.join('\n');
}

const figures = [
    space('96 readers · 12 genres',readers,profiles,genres,'R16'),
    replay(),
    space('120 titles · 12 weeks',books.slice(0,120),sales.slice(0,120),weeks,'History-1')
];

function heatmap() {
    const lines = ['model "Books bought by genre"', 'display {"view":"Purchases","focus":"R09"}'];
    for (let i = 0; i < 16; i++) {
        const values = {};
        for (let j = 0; j < genres.length; j++) {
            const rows = history[i].filter(p => p.book.startsWith(genres[j] + '-'));
            values['a'+(j+1)] = rows.filter(p => p.day < 42).length;
            values['b'+(j+1)] = rows.length - values['a'+(j+1)];
        }
        lines.push(readers[i] + ':Reader' + label(readers[i]) + ' ' + JSON.stringify(values));
    }
    lines.push('plot matrix "Purchases" ' + JSON.stringify({before:'a',after:'b',columns:12,label:'Reader',left:'Weeks 1–6',right:'Weeks 7–12',dimensions:genres.join(' ')}));
    return lines.join('\n');
}

function network() {
    const lines = ['model "Who picks whom?"','display {"view":"Interests","focus":"R16","labels":false}'];
    const vectors = profiles.map(row => Object.values(row));
    const norm = v => Math.hypot(...v);
    const cosine = (a,b) => a.reduce((sum,n,j) => sum+n*b[j],0)/(norm(a)*norm(b));
    const axes = ['Food','History','Science','Fantasy','Nature','Art'];
    profiles.forEach((row,i) => {
        const coords = Object.fromEntries(axes.map(name=>[name,row[name]]));
        lines.push(readers[i]+':Reader'+label(readers[i])+' '+JSON.stringify(coords));
    });
    vectors.forEach((v,i) => {
        const matches = vectors.map((w,j) => ({j,score:cosine(v,w)})).filter(m=>m.j!==i);
        const {j,score} = matches.sort((a,b)=>b.score-a.score)[0];
        lines.push(readers[i]+' --> '+readers[j]+' : nearest '+JSON.stringify({cosine:+score.toFixed(4)}));
    });
    lines.push('view Reader "Interests" Food History Science','view Reader "Another angle" Fantasy Nature Art');
    return lines.join('\n');
}
// Build the candidate pool once, using only purchases through Sunday of week eight.
const past = purchases.filter(p => p.day < 56);
function genreCounts(rows) {
    const totals = counts(genres);
    for (const p of rows) totals[p.book.split('-')[0]]++;
    return Object.values(totals);
}
const audience = [];
for (const title of books) {
    const buyers = new Set(past.filter(p => p.book === title).map(p => p.reader));
    if (buyers.size < 5) continue;
    const other = past.filter(p => buyers.has(p.reader) && p.book !== title);
    audience.push({title, buyers: buyers.size, vector: genreCounts(other)});
}
audience.sort((a,b) => b.buyers - a.buyers); // Catalogue order breaks ties.

function shortlist(reader) {
    const customer = past.filter(p => p.reader === reader);
    const bought = new Set(customer.map(p => p.book));
    const vector = genreCounts(customer);
    const popular = audience.filter(item => !bought.has(item.title)).slice(0,100);
    const unit = v => {
        const length = Math.hypot(...v);
        return v.map(x => x / length);
    };
    const direction = unit(vector);
    const score = item => unit(item.vector).reduce((sum, x, i) => sum + x * direction[i], 0);
    const similar = popular.map(item => ({...item, score: score(item)})).sort((a,b) => b.score - a.score);
    return {vector, popular, similar};
}

function audit() {
    const lines = ['model "Which books could I have recommended?"', 'display {"view":"Shortlist","focus":"R16","labels":false}'];
    for (const reader of readers) {
        const {popular, similar} = shortlist(reader);
        const later = purchases.filter(p => p.reader === reader && p.day >= 56);
        const titles = new Set(later.map(p => p.book));
        const hits = items => items.filter(item => titles.has(item.title)).length;
        const values = {
            Earlier: past.filter(p => p.reader === reader).length, Later: later.length,
            Titles: titles.size, Available: hits(popular),
            Similar: hits(similar.slice(0,3)), Popular: hits(popular.slice(0,3))
        };
        const group = values.Available === 0 ? 'Excluded' : values.Similar ? 'Matched' : 'Missed';
        lines.push(reader + ':' + group + label(reader) + ' ' + JSON.stringify(values));
    }
    lines.push('view * "Shortlist" Earlier Available Later', 'view * "Three picks" Available Similar Popular');
    return lines.join('\n');
}

function sharedSpace() {
    const target = 'R16';
    const {vector, popular} = shortlist(target);
    const lines=['model "One reader among the books"','display {"view":"Shared space","focus":"R16","labels":false}'];
    function point(id,type,v) {
        lines.push(id+':'+type+label(id)+' '+JSON.stringify(Object.fromEntries(v.map((x,i)=>['v'+(i+1),x]))));
    }
    point(target,'Reader',vector);
    for(const item of popular)point(item.title,'Book',item.vector);
    lines.push('plot embedding "Shared space" '+JSON.stringify({after:'v',columns:12,dimensions:genres.join(' ')}));
    return lines.join('\n');
}

const definitions = [figures[0],network(),heatmap(),figures[1],figures[2],sharedSpace(),audit()];
const path = 'Markdown/dimensional-entities.md';
let index = 0;
const updated = readFileSync(path,'utf8').replace(/^```boba\n[\s\S]*?^```$/gm, () => {
    const body = definitions[index++];
    if (!body || Buffer.byteLength(body) > 16384) throw Error('Check figure ' + index);
    return '```boba\n' + body + '\n```';
});
if (index !== definitions.length) throw Error('Expected seven article figures');
writeFileSync(path, updated);
