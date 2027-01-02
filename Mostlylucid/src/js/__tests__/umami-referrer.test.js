import { readFileSync } from 'node:fs';
import { describe, expect, it } from 'vitest';

const layout = readFileSync('Views/Shared/_Layout.cshtml', 'utf8');
const hook = layout.match(/window\.pageViewsOnly = (function [\s\S]*?\n        });/)[1];
const beforeSend = new Function('location', 'return ' + hook)(new URL('https://mostlylucid.net/blog/post?private=1'));
const page = { website: 'test', title: 'private', url: '/blog/post?private=1' };

describe('Umami page view filter', () => {
    it('retains only the external origin', () => {
        expect(beforeSend('event', { ...page, referrer: 'https://user:pass@news.example/story?q=a#title' }))
            .toEqual({ website: 'test', hostname: 'mostlylucid.net', url: '/blog/post', referrer: 'https://news.example' });
    });
    it.each(['', '/blog/one', 'https://mostlylucid.net/blog/one', 'file:///private', 'invalid'])(
        'omits internal or invalid source %s', referrer => {
            expect(beforeSend('event', { ...page, referrer })).not.toHaveProperty('referrer');
        });
    it('still blocks other client events', () => {
        expect(beforeSend('event', { ...page, name: 'click' })).toBe(false);
        expect(beforeSend('identify', page)).toBe(false);
    });
});
