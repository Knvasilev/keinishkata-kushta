// Optional real-browser verification. Uses an already installed Chromium browser
// and Node's built-in WebSocket; no browser automation package is required.
const assert = require('node:assert/strict');
const fs = require('node:fs/promises');
const path = require('node:path');
const os = require('node:os');
const { spawn } = require('node:child_process');

const root = path.resolve(__dirname, '..');
const output = path.join(__dirname, 'GalleryUpload.Tests', 'bin', 'AdminResponsiveScreenshots');
const browser = process.argv[2];
const base = 'http://127.0.0.1:5193';
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));

async function until(fn, description, timeout = 12000) {
    const deadline = Date.now() + timeout;
    let last;
    while (Date.now() < deadline) {
        try { const result = await fn(); if (result) return result; } catch (error) { last = error; }
        await delay(150);
    }
    throw new Error(description + (last ? ': ' + last.message : ' timed out'));
}

async function run() {
    assert.ok(browser, 'Pass the path to an installed Chrome or Edge executable.');
    await fs.access(browser);
    const profile = await fs.mkdtemp(path.join(os.tmpdir(), 'kk-browser-'));
    await fs.mkdir(output, { recursive: true });
    const dll = path.join(__dirname, 'GalleryUpload.Tests', 'bin', 'Debug', 'net10.0', 'GalleryUpload.Tests.dll');
    let hostLog = '';
    const host = spawn('dotnet', [dll, '--admin-preview', '--contentRoot', path.join(root, 'KeinishkataKushta')], { cwd: root, windowsHide: true });
    host.stdout.on('data', chunk => { hostLog += chunk.toString(); });
    host.stderr.on('data', chunk => { hostLog += chunk.toString(); });
    let chrome, socket, send;
    try {
        await until(() => hostLog.includes('Now listening on:') && host.exitCode === null, 'Fixture host startup');
        await until(async () => (await fetch(base + '/Admin/Account/Login', { signal: AbortSignal.timeout(1000) })).ok, 'Fixture HTTP accessibility');
        chrome = spawn(browser, ['--headless=new', '--disable-gpu', '--no-first-run', '--no-default-browser-check',
            '--remote-debugging-port=0', '--user-data-dir=' + profile, 'about:blank'], { windowsHide: true });
        let browserLog = '';
        chrome.stderr.on('data', chunk => { browserLog += chunk.toString(); });
        let port;
        try {
            port = await until(async () => (await fs.readFile(path.join(profile, 'DevToolsActivePort'), 'utf8')).split(/\r?\n/)[0], 'Chrome DevTools startup');
        } catch (error) {
            throw new Error(error.message + '\n' + browserLog.slice(-1500));
        }
        const targets = await (await fetch('http://127.0.0.1:' + port + '/json/list')).json();
        socket = new WebSocket(targets.find(target => target.type === 'page').webSocketDebuggerUrl);
        await new Promise((resolve, reject) => {
            socket.addEventListener('open', resolve, { once: true });
            socket.addEventListener('error', reject, { once: true });
        });
        let sequence = 0;
        const pending = new Map();
        socket.addEventListener('message', event => {
            const message = JSON.parse(event.data);
            if (!pending.has(message.id)) return;
            const { resolve, reject } = pending.get(message.id);
            pending.delete(message.id);
            if (message.error) reject(new Error(message.error.message)); else resolve(message.result);
        });
        send = (method, params = {}) => new Promise((resolve, reject) => {
            const id = ++sequence;
            pending.set(id, { resolve, reject });
            socket.send(JSON.stringify({ id, method, params }));
        });
        const evaluate = async expression => {
            const result = await send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
            if (result.exceptionDetails) throw new Error(JSON.stringify(result.exceptionDetails));
            return result.result.value;
        };
        await send('Page.enable');
        await send('Page.bringToFront');
        const viewport = async (width, height = 780) => send('Emulation.setDeviceMetricsOverride', {
            width, height, deviceScaleFactor: 1, mobile: false
        });
        const navigate = async route => {
            const result = await send('Page.navigate', { url: base + route });
            if (result.errorText) throw new Error(result.errorText);
            await until(async () => await evaluate("document.readyState === 'complete' && location.origin === '" + base + "'"), 'Page loading');
            await delay(100);
        };
        const capture = async name => {
            const screenshot = await send('Page.captureScreenshot', { format: 'png', captureBeyondViewport: false });
            await fs.writeFile(path.join(output, name + '.png'), Buffer.from(screenshot.data, 'base64'));
        };
        const geometry = () => evaluate(`(() => {
            const visible = el => el.getClientRects().length > 0 && getComputedStyle(el).visibility !== 'hidden';
            const overflow = el => el.scrollWidth > el.clientWidth + 2;
            const boxes = [...document.querySelectorAll('.admin-record-card,.admin-record-table,.admin-record-table th,.admin-record-table td,main,nav,.card,.input-group')].filter(visible);
            const buttons = [...document.querySelectorAll('main .btn')].filter(visible);
            const hidden = [...document.querySelectorAll('.admin-record-cards,.admin-record-table')].filter(el => !visible(el));
            const controls = hidden.flatMap(el => [...el.querySelectorAll('a,button,input')]).filter(visible);
            return {
                language: document.documentElement.lang, width: innerWidth, actual: document.documentElement.scrollWidth,
                table: [...document.querySelectorAll('.admin-record-table')].some(visible),
                cards: [...document.querySelectorAll('.admin-record-cards')].some(visible),
                overflow: boxes.filter(overflow).map(el => el.className),
                small: buttons.filter(el => el.getBoundingClientRect().height < 43.9 || el.getBoundingClientRect().width < 43.9).map(el => el.innerText),
                hiddenControls: controls.length,
                nav: visible(document.querySelector('#admin-navigation') || document.body),
                toggler: !!document.querySelector('[data-admin-menu-toggle]') && visible(document.querySelector('[data-admin-menu-toggle]')),
                nameWordBreak: [...document.querySelectorAll('.admin-record-heading')].filter(visible).every(el => getComputedStyle(el).wordBreak === 'normal'),
                imagesFit: [...document.querySelectorAll('.admin-room-cover')].filter(visible).every(el => el.getBoundingClientRect().width <= el.parentElement.clientWidth + 1)
            };
        })()`);
        const widths = [320, 360, 375, 390, 414, 768, 991, 992, 1024, 1199, 1200, 1280, 1440];
        const pages = [['ContactMessages', 'inquiries'], ['Room', 'rooms'], ['Availability', 'availability']];
        let cases = 0;
        const failures = [];
        for (const culture of ['bg-BG', 'en-GB']) {
            await viewport(390);
            await navigate('/fixture/session?culture=' + culture);
            for (const [route, name] of pages) {
                await navigate('/Admin/' + route);
                for (const width of widths) {
                    await viewport(width, width >= 992 ? 900 : 780);
                    await delay(50);
                    const result = await geometry();
                    const tableExpected = width >= (route === 'Room' ? 1200 : 992);
                    cases++;
                    if (result.language !== culture || result.width !== width || result.actual > width + 2 ||
                        result.overflow.length || result.table !== tableExpected || result.cards === tableExpected ||
                        result.hiddenControls || result.toggler !== (width < 1200) || result.nav !== (width >= 1200) ||
                        !result.nameWordBreak || !result.imagesFit || (width < 1200 && result.small.length)) {
                        failures.push({ culture, name, width, result });
                    }
                    if ([320, 390, 1440].includes(width)) await capture(culture + '-' + name + '-' + width);
                }
            }
            await viewport(390);
            await navigate('/Admin/ContactMessages');
            // A real keyboard activation opens the native Bootstrap collapse.
            assert.equal(await evaluate("document.querySelector('[data-admin-menu-toggle]').focus(); document.activeElement === document.querySelector('[data-admin-menu-toggle]')"), true,
                'Toggle receives keyboard focus');
            await send('Input.dispatchKeyEvent', { type: 'keyDown', key: 'Enter', code: 'Enter', text: '\r', unmodifiedText: '\r', windowsVirtualKeyCode: 13 });
            await send('Input.dispatchKeyEvent', { type: 'keyUp', key: 'Enter', code: 'Enter', windowsVirtualKeyCode: 13 });
            try {
                await until(() => evaluate("document.querySelector('#admin-navigation').classList.contains('show') && document.querySelector('[data-admin-menu-toggle]').getAttribute('aria-expanded') === 'true'"), 'Navigation opens with Enter', 2500);
            } catch (error) {
                console.log('Keyboard state:', await evaluate("({focus:document.activeElement?.outerHTML, menu:document.querySelector('#admin-navigation').className, expanded:document.querySelector('[data-admin-menu-toggle]').getAttribute('aria-expanded'), bootstrap:!!window.bootstrap})"));
                failures.push({ culture, interaction: error.message });
                await evaluate("document.querySelector('[data-admin-menu-toggle]').click()");
                await until(() => evaluate("document.querySelector('#admin-navigation').classList.contains('show')"), 'Navigation opens with click', 2500);
            }
            await capture(culture + '-navigation-open-390');
            assert.equal((await geometry()).nav, true);
            await evaluate("document.querySelector('[data-admin-menu-toggle]').focus()");
            await send('Input.dispatchKeyEvent', { type: 'rawKeyDown', key: 'Tab', code: 'Tab', windowsVirtualKeyCode: 9 });
            await send('Input.dispatchKeyEvent', { type: 'keyUp', key: 'Tab', code: 'Tab', windowsVirtualKeyCode: 9 });
            assert.equal(await evaluate("document.activeElement === document.querySelector('#admin-navigation .nav-link')"), true,
                'Tab moves from the open toggle into the menu');
            assert.equal(await evaluate("getComputedStyle(document.activeElement).outlineStyle !== 'none'"), true, 'Keyboard focus is visible');
            await evaluate("document.querySelector('[data-admin-menu-toggle]').click()");
            await until(() => evaluate("getComputedStyle(document.querySelector('#admin-navigation')).display === 'none' && document.querySelector('[data-admin-menu-toggle]').getAttribute('aria-expanded') === 'false'"), 'Navigation closes');
            assert.equal((await geometry()).nav, false);
            assert.equal(await evaluate("document.activeElement === document.querySelector('[data-admin-menu-toggle]')"), true,
                'Closing returns focus from the hidden menu');
            await evaluate("document.querySelector('.admin-record-cards .admin-actions a').focus()");
            await send('Input.dispatchKeyEvent', { type: 'rawKeyDown', key: 'Tab', code: 'Tab', windowsVirtualKeyCode: 9 });
            await send('Input.dispatchKeyEvent', { type: 'keyUp', key: 'Tab', code: 'Tab', windowsVirtualKeyCode: 9 });
            assert.equal(await evaluate("document.activeElement === document.querySelector('.admin-record-cards .admin-actions button')"), true,
                'Tab reaches the delete action belonging to the same visible record');
            await viewport(1440);
            await until(() => evaluate("getComputedStyle(document.querySelector('#admin-navigation')).display !== 'none'"), 'Desktop navigation visible');
            assert.equal(await evaluate("document.querySelector('#admin-navigation .nav-link').focus(); document.activeElement === document.querySelector('#admin-navigation .nav-link')"), true,
                'Desktop menu link receives focus');
            await viewport(390);
            await until(() => evaluate("document.activeElement === document.querySelector('[data-admin-menu-toggle]')"), 'Breakpoint focus recovery', 2500);
            await send('Emulation.setEmulatedMedia', { features: [{ name: 'prefers-reduced-motion', value: 'reduce' }] });
            await evaluate("document.querySelector('[data-admin-menu-toggle]').click()");
            await until(() => evaluate("document.querySelector('#admin-navigation').classList.contains('show')"), 'Menu opens with reduced motion');
            await evaluate("document.querySelector('[data-admin-menu-toggle]').click()");
            await until(() => evaluate("getComputedStyle(document.querySelector('#admin-navigation')).display === 'none'"), 'Menu closes with reduced motion');
            await send('Emulation.setEmulatedMedia', { features: [] });
            for (const route of ['/Admin/ContactMessages/Details/1', '/Admin/Availability/Create', '/Admin/Availability/Edit/1',
                '/Admin/Availability/Delete/1', '/Admin/Room/Create', '/Admin/Room/Edit/1', '/Admin/Room/Delete/1',
                '/Admin/Gallery?roomId=1', '/Admin/Gallery/Property']) {
                await navigate(route);
                for (const width of [320, 390, 768, 1024, 1440]) {
                    await viewport(width);
                    await delay(50);
                    const result = await geometry();
                    cases++;
                    if (result.language !== culture || result.actual > width + 2 || result.overflow.length ||
                        (width < 1200 && result.small.length)) failures.push({ culture, route, width, result });
                }
            }
            await viewport(390);
            await send('Emulation.setScriptExecutionDisabled', { value: true });
            await navigate('/Admin/ContactMessages');
            // Runtime.evaluate is still available in the debugging protocol with page script disabled.
            const fallback = await geometry();
            assert.equal(fallback.nav, true);
            assert.equal(fallback.toggler, false);
            await send('Emulation.setScriptExecutionDisabled', { value: false });
            await navigate('/fixture/session?culture=' + culture + '&signedOut=true');
            for (const route of ['/Admin/Account/Login', '/Admin/Setup']) {
                await navigate(route);
                for (const width of [320, 390, 768, 1440]) {
                    await viewport(width);
                    await delay(50);
                    const result = await geometry();
                    cases++;
                    if (result.actual > width + 2 || result.overflow.length || result.language !== culture)
                        failures.push({ culture, route, width, result });
                }
            }
        }
        console.log(JSON.stringify({ cases, failures, screenshotDirectory: output }, null, 2));
        assert.equal(failures.length, 0, 'Browser layout checks failed');
    } finally {
        if (send && socket?.readyState === WebSocket.OPEN) {
            // Browser.close may close the socket without a response.
            await Promise.race([send('Browser.close').catch(() => {}), delay(1000)]);
            socket.close();
        }
        chrome?.kill();
        host.kill();
        // Only a unique profile directory created above; never a user browser profile.
        await delay(500);
        await fs.rm(profile, { recursive: true, force: true, maxRetries: 3 }).catch(() => {});
    }
}

run().catch(error => { console.error(error.stack || error.message); process.exitCode = 1; });
