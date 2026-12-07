const { test } = require("node:test");
const assert = require("node:assert/strict");
const { readFileSync } = require("node:fs");
const path = require("node:path");
const vm = require("node:vm");

const script = readFileSync(path.join(__dirname, "../KeinishkataKushta/wwwroot/js/places.js"), "utf8");

function attachImage(complete, naturalWidth) {
    const fallback = { hidden: true };
    const caption = { hidden: false };
    const listeners = {};
    const image = {
        complete, naturalWidth, hidden: false, alt: "Пътеката край реката",
        addEventListener: (name, handler) => { listeners[name] = handler; },
        parentElement: { querySelector: selector => selector === ".place-photo-caption" ? caption : fallback }
    };
    vm.runInNewContext(script, { document: { querySelectorAll: () => [image] } });
    return { image, fallback, caption, listeners };
}

test("An already failed photo exposes its localized fallback and hides its caption", () => {
    const { image, fallback, caption } = attachImage(true, 0);
    assert.ok(image.hidden && !fallback.hidden && caption.hidden);
});

test("A lazy photo retains its caption until the request fails", () => {
    const { image, fallback, caption, listeners } = attachImage(false, 0);
    assert.ok(!image.hidden && fallback.hidden && !caption.hidden);
    listeners.error();
    assert.ok(image.hidden && !fallback.hidden && caption.hidden);
});

test("A decoded photo keeps its original alternative text and visible caption", () => {
    const { image, fallback, caption } = attachImage(true, 480);
    assert.ok(!image.hidden && fallback.hidden && !caption.hidden);
    assert.equal(image.alt, "Пътеката край реката");
});
