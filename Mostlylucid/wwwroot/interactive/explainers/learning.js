const length = 120;

function targetAt(index, scenario) {
    if (scenario === 'step') return index < 45 ? .28 : .75;
    if (scenario === 'drift') return .5 + .27 * Math.sin((index - 16) / 15);
    return .62;
}

function makeRandom() {
    let seed = 42;
    return () => {
        seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
        return seed / 4294967296;
    };
}

export function estimates(scenario, gain) {
    const random = makeRandom();
    let estimate = .21;
    return Array.from({ length }, (_, index) => {
        const target = targetAt(index, scenario);
        const observation = target + .14 * (random() - .5);
        estimate += gain * (observation - estimate);
        return { target, observation, estimate, fixed: .21 };
    });
}

function learner(memory) {
    const positive = [0, 0];
    const negative = [0, 0];
    return {
        weights: () => positive.map((count, i) => .5 + (1 + count) / (2 + count + negative[i])),
        update(rewards) {
            rewards.forEach((reward, i) => {
                positive[i] = memory * positive[i] + reward;
                negative[i] = memory * negative[i] + 1 - reward;
            });
        }
    };
}

function expectedRegret(weights, target) {
    const expectedReward = (weights[0] * target + weights[1] * (1 - target)) / (weights[0] + weights[1]);
    return Math.max(target, 1 - target) - expectedReward;
}

export function weightReplay(scenario, delay, windowSize) {
    const random = makeRandom();
    const slow = learner(.99);
    const fast = learner(.65);
    const pending = [];
    const errors = [];
    let regret = [0, 0, 0];
    return Array.from({ length }, (_, index) => {
        const target = targetAt(index, scenario);
        const fixed = [1, 1];
        const baseline = slow.weights();
        const candidate = fast.weights();
        const margin = errors.reduce((sum, error) => sum + error, 0);
        const useFast = margin > 0;
        const selected = useFast ? candidate : baseline;
        regret = [fixed, baseline, selected].map((weights, i) => regret[i] + expectedRegret(weights, target));
        pending.push({
            baseline, candidate,
            rewards: [Number(random() < target), Number(random() < 1 - target)]
        });
        // Scores are captured before feedback and evaluated when the recorded outcome arrives.
        if (index >= delay) {
            const report = pending[index - delay];
            const error = weights => weights.reduce((sum, weight, i) =>
                sum + (weight - .5 - report.rewards[i]) ** 2, 0);
            errors.push(error(report.baseline) - error(report.candidate));
            if (errors.length > windowSize) errors.shift();
            slow.update(report.rewards);
            fast.update(report.rewards);
        }
        return { baseline, selected, fixed, target, useFast, regret };
    });
}

const byId = id => document.getElementById(id);
const controlIds = ['mode', 'scene', 'gain', 'delay', 'window', 'step'];

function draw(canvas, rows, lines, low, high) {
    const ratio = window.devicePixelRatio || 1;
    const width = canvas.clientWidth;
    const height = canvas.clientHeight;
    if (!width || !height) return;
    canvas.width = width * ratio;
    canvas.height = height * ratio;
    const ctx = canvas.getContext('2d');
    ctx.scale(ratio, ratio);
    const inset = { left: 42, top: 12, right: 12, bottom: 25 };
    const x = i => inset.left + i * (width - inset.left - inset.right) / (length - 1);
    const y = value => inset.top + (high - value) * (height - inset.top - inset.bottom) / (high - low);
    ctx.font = '11px system-ui';
    const theme = getComputedStyle(canvas);
    ctx.fillStyle = theme.getPropertyValue('--ink');
    ctx.strokeStyle = theme.getPropertyValue('--line');
    for (let i = 0; i <= 4; i++) {
        const value = low + i * (high - low) / 4;
        ctx.beginPath();
        ctx.moveTo(inset.left, y(value));
        ctx.lineTo(x(length - 1), y(value));
        ctx.stroke();
        ctx.fillText(value.toFixed(2), 3, y(value) + 3);
    }
    ctx.fillText('1', inset.left, height - 7);
    ctx.textAlign = 'right';
    ctx.fillText('Step 120', x(length - 1), height - 7);
    for (const { color, read, dash } of lines) {
        ctx.strokeStyle = color;
        ctx.fillStyle = color;
        ctx.setLineDash(dash ?? []);
        ctx.lineWidth = 2;
        ctx.beginPath();
        rows.forEach((row, i) => i ? ctx.lineTo(x(i), y(read(row))) : ctx.moveTo(x(i), y(read(row))));
        ctx.stroke();
        ctx.fillRect(x(rows.length - 1) - 2, y(read(rows.at(-1))) - 2, 4, 4);
    }
}

function render() {
    const [mode, scene, gain, delay, windowSize, step] = controlIds.map(id => byId(id).value);
    const showingWeights = mode === 'weights';
    byId('gain-control').hidden = showingWeights;
    byId('delay-control').hidden = !showingWeights;
    byId('window-control').hidden = !showingWeights;
    byId('gain-value').textContent = Number(gain).toFixed(2);
    byId('delay-value').textContent = delay;
    byId('window-value').textContent = windowSize;
    byId('step-value').textContent = step + ' / ' + length;
    const rows = (showingWeights ? weightReplay(scene, +delay, +windowSize) :
        estimates(scene, +gain)).slice(0, +step);
    const line = (label, color, read, dash) => ({ label, color, read, dash });
    const dark = document.documentElement.classList.contains('dark');
    const palette = dark ? ['#b9c0c7', '#77c3a5', '#8ab9f8', '#f5a384'] :
        ['#595d66', '#256d54', '#164680', '#9d4326'];
    const [neutral, green, blue, orange] = palette;
    const lines = showingWeights ? [
        line('Fixed weights', neutral, row => row.fixed[0], [2, 4]),
        line('Slow update A', green, row => row.baseline[0], [8, 4]),
        line('Selected update A', blue, row => row.selected[0]),
        line('Selected update B', orange, row => row.selected[1])
    ] : [
        line('Fixed estimate', neutral, row => row.fixed, [8, 4]),
        line('Target', orange, row => row.target, [2, 4]),
        line('Observation', green, row => row.observation, [3, 3]),
        line('Moving estimate', blue, row => row.estimate)
    ];
    const range = rows.flatMap(row => lines.map(series => series.read(row)));
    const low = showingWeights ? .5 : Math.min(0, ...range);
    const high = showingWeights ? 1.5 : Math.max(1, ...range);
    draw(byId('chart'), rows, lines, low, high);
    byId('legend').replaceChildren(...lines.map(series => {
        const item = document.createElement('span');
        item.textContent = series.label;
        item.style.borderColor = series.color;
        return item;
    }));
    byId('caption').textContent = showingWeights
        ? 'Head A and head B trade places in usefulness as the environment changes. The controller scores slow and fast memory on the latest completed outcomes.'
        : 'Each observation pulls the moving estimate toward itself. A gain above 2 can amplify the error.';
    const latest = rows.at(-1);
    const format = value => value.toFixed(2);
    byId('values').textContent = showingWeights
        ? `Selected memory ${latest.useFast ? 'fast (0.65)' : 'slow (0.99)'}. A ${format(latest.selected[0])}, B ${format(latest.selected[1])}. Cumulative expected regret (fixed / slow / controller) ${latest.regret.map(format).join(' / ')}.`
        : `Target ${format(latest.target)}. Observation ${format(latest.observation)}. Estimate ${format(latest.estimate)}. Absolute error ${format(Math.abs(latest.target - latest.estimate))}.`;
}

if (typeof document !== 'undefined') {
    controlIds.forEach(id => byId(id).addEventListener('input', render));
    new ResizeObserver(render).observe(byId('chart'));
    if (window.parent !== window) {
        const main = document.querySelector('main');
        new ResizeObserver(() => {
            window.parent.postMessage({
                type: 'mostlylucid-explainer-size',
                height: Math.ceil(main.getBoundingClientRect().height) + 4
            }, window.location.origin);
        }).observe(main);
        window.addEventListener('message', event => {
            if (event.source !== window.parent || event.origin !== window.location.origin ||
                event.data?.type !== 'mostlylucid-explainer-theme') return;
            document.documentElement.classList.toggle('dark', event.data.dark === true);
            render();
        });
    }
    render();
}
