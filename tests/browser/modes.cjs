const assert = require('node:assert/strict');
const engines = require('playwright');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const app = process.env.VELA_MODES || 'http://127.0.0.1:5181';
const standalone = process.env.VELA_STANDALONE || 'http://127.0.0.1:5182';

async function staticForm(browser) {
  const page = await browser.newPage({javaScriptEnabled:false});
  await page.goto(app);
  await page.locator('summary').click();
  assert.equal(await page.locator('details').getAttribute('open'),'');
  const email = page.locator('#email');
  const submit = async text => {
    await email.fill(text);
    const [response] = await Promise.all([
      page.waitForResponse(r => r.request().method() === 'POST'),
      page.locator('button[type=submit]').click()
    ]);
    assert.equal(response.status(),200);
  };
  await page.locator('#role').selectOption('editor');
  await page.locator('#notify').check();
  await submit('bad');
  await page.getByText('Enter a valid email').waitFor();
  assert.equal(await email.getAttribute('aria-describedby'),'email-hint email-error');
  assert.equal(await email.inputValue(),'bad');
  assert.equal(await page.locator('#role').inputValue(),'editor');
  assert.ok(await page.locator('#notify').isChecked());
  await submit('alex@example.com');
  await page.getByText('Already a member').waitFor();
  await submit('team@example.com');
  await page.getByText('Invited team@example.com · editor · notify').waitFor();
  await page.locator('#notify').uncheck();
  await submit('team@example.com');
  await page.getByText('Invited team@example.com · editor · silent').waitFor();
  await page.close();
}

async function enhancedProgress(browser) {
  const page = await browser.newPage();
  page.setDefaultTimeout(5000);
  await page.goto(app+'/progress');
  await page.waitForFunction(() => customElements.get('vela-navigation-progress') !== undefined);
  const bar = page.locator('.v-navigation-progress');
  const initial = await page.evaluate(()=>performance.timeOrigin);
  let release;
  const gate = new Promise(resolve => release = resolve);
  await page.route('**/progress/next', async route => {
    await gate;
    await route.continue();
  });
  await page.getByText('Next step').click();
  try {
    await bar.waitFor();
    assert.equal(await bar.getAttribute('data-state'), 'running');
  } finally { release(); }
  await page.getByRole('heading',{name:'progress/next'}).waitFor();
  await bar.waitFor({state:'hidden'});
  assert.equal(await page.evaluate(()=>performance.timeOrigin), initial);
  await page.close();
  console.log('Static SSR enhanced navigation showed progress until the response arrived');
}

async function reconnect(browser) {
  const page = await browser.newPage();
  page.setDefaultTimeout(18000);
  let client, backend, connected = 0;
  await page.routeWebSocket(/\/_blazor\?/, socket => {
    client = socket;
    backend = socket.connectToServer();
    connected++;
  });
  await page.goto(app+'/server');
  await page.getByText('Stream 1',{exact:true}).waitFor();
  const button = name => page.getByRole('button',{name,exact:true});
  await button('Count 0').click();
  await button('Open dialog').click();
  await page.locator('#note').fill('Draft');
  await page.locator('#note').press('Tab');
  assert.equal(connected,1);
  const nextSocket = page.waitForEvent('websocket', ws=>ws.url().includes('/_blazor?'));
  await Promise.all([client.close({code:1011}),backend.close({code:1011})]);
  await nextSocket;
  await page.locator('#components-reconnect-modal').waitFor({state:'hidden'});
  assert.ok(connected >= 2);
  assert.equal(await page.locator('#note').inputValue(),'Draft');
  await button('Close').click();
  await button('Count 1').click();
  await button('Count 2').waitFor();
  await page.getByRole('tab',{name:'One'}).press('ArrowRight');
  await page.getByText('Panel Two').waitFor();
  await page.getByText('Stream 1',{exact:true}).waitFor();
  await page.close();
  console.log('Server reconnected with draft, dialog, counter, tabs and stream intact');
}

async function visuals(page, baseline) {
  const calendar = page.locator('.v-calendar');
  // Standalone has no host navigation. Match the pixel origin for rounded edges.
  const alignment = await page.addStyleTag({content:'body > nav[aria-label="Render modes"] { display:none }'});
  await page.evaluate(()=>document.fonts.ready);
  await page.mouse.move(0,0);
  for (const width of [1280,360]) {
    await page.setViewportSize({width,height:850});
    for (const theme of ['light','dark']) {
      await page.locator('section[lang]').evaluate((el,t)=>el.dataset.velaTheme=t,theme);
      const png = await calendar.screenshot({animations:'disabled'});
      const key = width+'-'+theme;
      if (baseline.has(key)) assert.ok(baseline.get(key).equals(png),'Calendar mismatch: '+key);
      else baseline.set(key,png);
    }
    assert.ok(!baseline.get(width+'-light').equals(baseline.get(width+'-dark')));
  }
  await alignment.evaluate(el=>el.remove());
  await page.locator('section[lang]').evaluate(el=>el.dataset.velaTheme='light');
  await page.setViewportSize({width:1280,height:850});
}

async function exercise(page, path, expected, baseline) {
  const response = await page.goto(path);
  assert.ok(response.ok(), path);
  if (path !== standalone) {
    const html = await response.text();
    assert.match(html,/data-renderer="Static"/);
    assert.ok(html.includes('type="date"') && html.includes('type="time"'));
    assert.ok(!html.includes('Stream 1'), 'must not enumerate during prerender');
  }
  await page.getByText('Stream 1',{exact:true}).waitFor();
  const renderer = await page.locator('h1').getAttribute('data-renderer');
  console.log(path,renderer);
  if (baseline) await visuals(page,baseline);
  assert.ok(expected.includes(renderer), 'unexpected renderer '+renderer);
  const button = name => page.getByRole('button',{name,exact:true});
  await button('Count 0').click();
  await button('Count 1').waitFor();
  const bar = page.getByRole('progressbar',{name:'Loading page'});
  await page.locator('.v-navigation-progress').evaluate(el => {
    window.progressStates = [];
    new MutationObserver(() => window.progressStates.push([el.dataset.state,performance.now()]))
      .observe(el,{attributes:true,attributeFilter:['data-state']});
  });
  if (renderer === 'WebAssembly') {
    await button('Toggle progress').evaluate(el => { el.click(); el.click(); });
    await page.waitForTimeout(180);
    assert.equal(await page.evaluate(()=>window.progressStates.length),0,'Quick operations must not flash');
  }
  await button('Toggle progress').click();
  await bar.locator('.v-spinner').waitFor();
  assert.equal((await bar.boundingBox()).height,3);
  assert.equal(await bar.getAttribute('aria-valuenow'),null);
  await button('Toggle progress').click();
  await bar.waitFor({state:'hidden'});
  const [shown,finishing] = await page.evaluate(()=>window.progressStates);
  assert.equal(shown[0],'running');
  assert.equal(finishing[0],'finishing');
  assert.ok(finishing[1] - shown[1] >= 295, 'Minimum display duration');
  // Enter activates a link inside a custom node, but must not reopen a tree picker.
  const destination = new URL('#file', page.url()).href;
  await page.locator('.v-tree a').press('Enter');
  await page.waitForURL(destination);
  const picker = page.locator('.v-tree-select');
  await picker.locator('button.v-select').click();
  await picker.locator('[role=treeitem]:focus').waitFor();
  await page.keyboard.press('Enter');
  await page.getByText('File key home').waitFor();
  await picker.locator('[popover]:popover-open').waitFor({state:'hidden'});
  await picker.locator('button.v-select:focus').waitFor();
  const chart = page.locator('.v-chart');
  await chart.getByRole('button').last().press('Enter');
  await page.getByText('Point Tue').waitFor();
  assert.equal(await chart.evaluate(el=>getComputedStyle(el).colorScheme),'dark');
  await button('Open dialog').click();
  await page.locator('#note:focus').waitFor();
  await button('Close').click();
  await page.locator('dialog[open]').waitFor({state:'hidden'});
  await page.getByRole('tab',{name:'One'}).press('ArrowRight');
  await page.getByText('Panel Two').waitFor();
  await button('Choose month, February 2028').waitFor();
  await button('Choose year, February 2028').waitFor();
  const region = page.locator('section[lang]');
  await region.evaluate(el=>el.dir='rtl');
  await page.getByRole('tab',{name:'Two'}).press('ArrowRight');
  await page.getByText('Panel One').waitFor();
  await page.getByRole('tab',{name:'One'}).press('ArrowLeft');
  await page.getByText('Panel Two').waitFor();
  await button('2028-02-29').press('ArrowRight');
  await page.locator('[aria-label="2028-02-28"]:focus').waitFor();
  await region.evaluate(el=>el.dir='ltr');
  await button('2028-02-28').press('ArrowRight');
  await page.locator('[aria-label="2028-02-29"]:focus').waitFor();
  await button('中文 / English').click();
  await button('选择月份，2028 年 2 月').waitFor();
  await button('选择年份，2028 年 2 月').waitFor();
  await button('批准').click();
  await page.getByText('1 · approved · 1').waitFor();
  await page.getByText('Panel Two').waitFor();
  await button('Details').click();
  await page.getByText('Popover body').waitFor();
  await button('Toggle controls').click();
  await page.locator('.v-tabs').waitFor({state:'detached'});
  await button('Toggle controls').click();
  await page.getByText('Stream 2',{exact:true}).waitFor();
  await button('中文 / English').click();
  await button('Approve').waitFor();
  const project = page.getByLabel('Project name');
  await project.fill('used');
  await button('Save project').click();
  await page.getByText('Name taken').waitFor();
  await project.fill('Cedar');
  await button('Save project').click();
  await page.getByText('Saved Cedar').waitFor();
  const budget = page.getByLabel('Budget');
  await budget.fill('24');
  await budget.press('Tab');
  await page.getByText('Budget 24').waitFor();
  const due = page.getByLabel('Due date',{exact:true});
  await due.press('ArrowDown');
  await page.locator('.v-picker [aria-label="2028-02-28"]:focus').waitFor();
  await page.keyboard.press('ArrowRight');
  await page.locator('.v-picker [aria-label="2028-02-29"]:focus').waitFor();
  await page.keyboard.press('Enter');
  await page.getByText('Plan 2028-02-29 09:30').waitFor();
  await button('Choose time').click();
  const minutes = page.getByRole('listbox',{name:'Minute'});
  await minutes.getByRole('option',{name:'31',exact:true}).click();
  await button('Apply').click();
  await page.getByText('Plan 2028-02-29 09:31').waitFor();
  const grid = page.getByRole('region',{name:'Versions'});
  await grid.scrollIntoViewIfNeeded();
  await grid.getByRole('cell',{name:'1',exact:true}).waitFor();
  await grid.getByRole('slider').press('ArrowRight');
  await grid.locator('th[style*="161px"]').waitFor();
  await grid.evaluate(el=>el.scrollTop=el.scrollHeight);
  await grid.getByRole('cell',{name:'500'}).waitFor();
  await button('Toggle provider').click();
  await grid.getByRole('cell',{name:'1',exact:true}).waitFor();
  await grid.evaluate(el=>el.scrollTop=el.scrollHeight);
  await grid.getByRole('cell',{name:'500'}).waitFor();
  await button('Count 1').waitFor();
  assert.ok(await page.evaluate(()=>getComputedStyle(document.querySelector('.v-button')).borderRadius==='8px'));
  return renderer;
}

async function run(engine) {
  const options = engine === 'chromium' ? {executablePath:process.env.CHROME_PATH} : {};
  let browser, home;
  const errors = [];
  try {
    // Firefox on a fresh macOS account may have no profile directories yet.
    if (engine === 'firefox' && process.platform === 'darwin') {
      home = fs.mkdtempSync(path.join(os.tmpdir(),'vela-firefox-'));
      fs.mkdirSync(path.join(home,'Downloads'));
      for (const folder of ['Application Support','Caches'])
        fs.mkdirSync(path.join(home,'Library',folder,'Firefox','Profiles'),{recursive:true});
      options.env = {...process.env,HOME:home,CFFIXED_USER_HOME:home,MOZ_LEGACY_PROFILES:'1'};
    }
    browser = await engines[engine].launch(options);
    console.log(engine, browser.version());
    await staticForm(browser);
    console.log('Static SSR without JS: validation, duplicate, retry, select and checkbox passed');
    await enhancedProgress(browser);
    const page = await browser.newPage({locale:'en-US'});
    page.setDefaultTimeout(20000);
    page.on('pageerror',e=>errors.push(e.message));
    page.on('console',m=>{if (m.type()==='error') { console.error(m.text().slice(0,450)); errors.push(m.text()); }});
    const cold = await exercise(page,app+'/auto',['Server','WebAssembly']);
    // Auto can still be downloading WASM in the background after Server is interactive.
    await page.waitForLoadState('networkidle');
    const baseline = engine === 'chromium' ? new Map() : null;
    await exercise(page,app+'/server',['Server'],baseline);
    await exercise(page,app+'/wasm',['WebAssembly'],baseline);
    const warm = await exercise(page,app+'/auto',['WebAssembly']);
    console.log('Auto',cold,'→',warm);
    await exercise(page,standalone,['WebAssembly'],baseline);
    if (engine === 'chromium') await reconnect(browser);
    assert.deepEqual(errors,[]);
  } finally {
    await browser?.close();
    if (home) await fs.promises.rm(home,{recursive:true,force:true,maxRetries:5,retryDelay:150});
  }
}
(async()=>{
  for (const engine of (process.env.VELA_BROWSERS || 'chromium,firefox,webkit').split(',')) await run(engine);
})().catch(e=>{console.error(e);process.exitCode=1});
