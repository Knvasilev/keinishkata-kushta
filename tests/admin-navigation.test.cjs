const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const script = fs.readFileSync(path.join(__dirname, '../KeinishkataKushta/wwwroot/js/admin.js'), 'utf8');

function fixture(bootstrapAvailable = true) {
    const classes = new Set();
    const listeners = {};
    const media = { matches: false, addEventListener(name, callback) { listeners[name] = callback; } };
    const document = { body: {}, activeElement: null, addEventListener(name, callback) { listeners[name] = callback; },
        querySelector() { return toggle; }, getElementById() { return navigation; } };
    const link = { focus() { document.activeElement = link; } };
    const toggle = { hidden: true, focus() { document.activeElement = toggle; }, contains(element) { return element === toggle; } };
    const navigation = {
        classList: { add(value) { classes.add(value); }, contains(value) { return classes.has(value); } },
        contains(element) { return element === link; },
        querySelector() { return link; },
        addEventListener(name, callback) { listeners[name] = callback; }
    };
    const window = { bootstrap: bootstrapAvailable ? { Collapse: function () {} } : undefined,
        matchMedia(query) { assert.equal(query, '(min-width: 1200px)'); return media; },
        confirm() { return false; } };
    vm.runInNewContext(script, { document, window });
    return { classes, listeners, document, link, toggle, media };
}

test('menu enhancement only hides the links when Bootstrap is available', () => {
    const enhanced = fixture();
    assert.equal(enhanced.toggle.hidden, false);
    assert.ok(enhanced.classes.has('collapse'));
    const fallback = fixture(false);
    assert.equal(fallback.toggle.hidden, true);
    assert.ok(!fallback.classes.has('collapse'));
});

test('focus moves to a visible navigation control on collapse and breakpoint changes', () => {
    const { classes, listeners, document, link, toggle, media } = fixture();
    document.activeElement = link;
    listeners['hide.bs.collapse']();
    assert.equal(document.activeElement, toggle);
    media.matches = true;
    listeners.change({ matches: true });
    assert.equal(document.activeElement, link);
    media.matches = false;
    listeners.change({ matches: false });
    assert.equal(document.activeElement, toggle);
    classes.add('show');
    document.activeElement = link;
    listeners.change({ matches: false });
    assert.equal(document.activeElement, link);
    classes.delete('show');
    // Browsers may already have blurred a disappearing link to body.
    listeners.focusin({ target: link });
    document.activeElement = document.body;
    listeners.change({ matches: false });
    assert.equal(document.activeElement, toggle);
    // A deliberate pointer interaction outside the menu must not steal focus.
    listeners.focusin({ target: link });
    listeners.pointerdown({ target: document.body });
    document.activeElement = document.body;
    listeners.change({ matches: false });
    assert.equal(document.activeElement, document.body);
});

test('existing delegated confirmation still cancels destructive submissions', () => {
    const { listeners } = fixture();
    let cancelled = false;
    listeners.submit({ target: { dataset: { adminConfirm: 'Confirm?' } }, preventDefault() { cancelled = true; } });
    assert.ok(cancelled);
    cancelled = false;
    listeners.submit({ target: { dataset: {} }, preventDefault() { cancelled = true; } });
    assert.equal(cancelled, false);
});
