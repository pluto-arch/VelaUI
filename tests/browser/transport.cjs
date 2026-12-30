// Run against an origin or its proxy. Never print SignalR connection tokens.
const { chromium } = require('playwright');
const assert = require('node:assert/strict');

async function check() {
  const origin = new URL(process.env.VELA_URL || 'http://127.0.0.1:5168').origin;
  const browser = await chromium.launch({ executablePath: process.env.CHROME_PATH });
  try {
    const page = await browser.newPage({ viewport: { width: 1360, height: 900 } });
    let frames = 0, polling = false, handshake = '', hubRequests = 0;
    page.on('request', request => {
      if (new URL(request.url()).pathname.startsWith('/_blazor')) hubRequests++;
    });
    page.on('websocket', socket => {
      if (new URL(socket.url()).pathname !== '/_blazor') return;
      socket.on('framereceived', () => frames++);
    });
    page.on('console', message => {
      const text = message.text();
      if (/Long Polling fallback/i.test(text)) polling = true;
      const status = text.match(/WebSocket handshake: Unexpected response code: (\d+)/i);
      if (status) handshake = status[1];
    });
    const start = Date.now();
    await page.goto(origin + '/components?name=VToggle', { waitUntil: 'domcontentloaded' });
    await page.locator('#find[data-ready=true]').waitFor();
    const renderer = await page.locator('main#main').getAttribute('data-renderer');
    console.log(renderer, 'interactive after', Date.now() - start, 'ms');
    assert.equal(renderer, process.env.VELA_DOCS_MODE || 'WebAssembly');
    if (renderer === 'WebAssembly') {
      // Leave the tab running, but prove that these already loaded interactions need no connection.
      await page.context().setOffline(true);
    }

    async function measure(label, trigger, result) {
      const elapsed = await page.evaluate(({ trigger, result }) => new Promise((resolve, reject) => {
        const element = document.querySelector(trigger);
        if (!element || document.querySelector(result)) return reject(new Error('Unexpected initial state'));
        const timer = setTimeout(() => { observer.disconnect(); reject(new Error('No DOM update')); }, 30000);
        const observer = new MutationObserver(() => {
          if (!document.querySelector(result)) return;
          observer.disconnect();
          clearTimeout(timer);
          resolve(Math.round(performance.now() - began));
        });
        observer.observe(document.body, { childList: true, attributes: true, subtree: true });
        const began = performance.now();
        element.click();
      }), { trigger, result });
      console.log(label, elapsed, 'ms');
    }

    await measure('Toggle', '#ToggleBasic .v-toggle', '#ToggleBasic .v-toggle[aria-pressed=true]');
    await measure('Guide', '.directory a[href$="=VButton"]', '#ButtonBasic');
    const increment = '#ButtonBasic .live button:first-of-type';
    const reset = '#ButtonBasic .live button:last-of-type';
    await measure('VButton increment', increment, reset + ':enabled');
    assert.match(await page.locator(increment).innerText(), /\(1\)/);
    await measure('VButton reset', reset, reset + ':disabled');
    assert.match(await page.locator(increment).innerText(), /\(0\)/);
    await measure('Section', 'header nav a[href=start]', '#install');
    if (renderer === 'WebAssembly') {
      assert.equal(frames + hubRequests, 0, 'Unexpected SignalR traffic');
      console.log('Local interactions passed with the browser offline');
    } else {
      console.log('Blazor WebSocket frames', frames, 'Long Polling', polling);
      assert.ok(frames && !polling, 'WebSocket unavailable' + (handshake ? ' (HTTP ' + handshake + ')' : ''));
    }
  } finally {
    await browser.close();
  }
}

check().catch(error => {
  console.error(error.message.replace(/\?[^\s]+/g, '?…'));
  process.exitCode = 1;
});
