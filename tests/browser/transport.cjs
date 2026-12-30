// Run against an origin or its proxy. Never print SignalR connection tokens.
const { chromium } = require('playwright');
const assert = require('node:assert/strict');

async function check() {
  const origin = new URL(process.env.VELA_URL || 'http://127.0.0.1:5168').origin;
  const browser = await chromium.launch({ executablePath: process.env.CHROME_PATH });
  try {
    const page = await browser.newPage({ viewport: { width: 1360, height: 900 } });
    let frames = 0, polling = false, handshake = '';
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
    console.log('Interactive after', Date.now() - start, 'ms');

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
    await measure('Section', 'header nav a[href=start]', '#install');
    console.log('Blazor WebSocket frames', frames, 'Long Polling', polling);
    assert.ok(frames && !polling, 'WebSocket unavailable' + (handshake ? ' (HTTP ' + handshake + ')' : ''));
  } finally {
    await browser.close();
  }
}

check().catch(error => {
  console.error(error.message.replace(/\?[^\s]+/g, '?…'));
  process.exitCode = 1;
});
