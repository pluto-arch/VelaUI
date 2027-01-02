const assert = require('node:assert/strict');
const fs = require('node:fs');

module.exports = async function visual({page,visit,audit}) {
  const click = name => page.getByRole('button',{name,exact:true}).click();
  const style = (locator,property) => locator.evaluate((el,prop)=>getComputedStyle(el).getPropertyValue(prop).trim(),property);
  const viewport = width => page.setViewportSize({width,height:900});
  await viewport(1320);
  await visit('/design');
  await click('恢复默认');
  await click('鸢尾主题');
  const sample = page.locator('.theme-sample[data-vela-theme=light]');
  const primary = sample.locator('.v-button').first();
  await page.locator('.ds-presets [aria-label=鸢尾主题][aria-pressed=true]').waitFor();
  assert.equal(await style(primary,'border-radius'),'24px');
  assert.equal(await style(primary,'--vela-speed'),'200ms');
  await page.getByLabel('字体',{exact:true}).selectOption('Mono');
  await page.getByLabel('动效时长').fill('270');
  await page.locator('#export pre').filter({hasText:'270ms'}).waitFor();
  await page.reload();
  await page.locator('#find[data-ready=true]').waitFor();
  assert.match(await style(primary,'font-family'),/monospace/);
  assert.equal(await style(primary,'--vela-speed'),'270ms');
  const [file] = await Promise.all([page.waitForEvent('download'),page.getByText('下载 CSS').click()]);
  const css = fs.readFileSync(await file.path(),'utf8');
  assert.ok(css.includes('--vela-family: ui-monospace') && css.includes('--vela-speed: 270ms'));
  await click('图表');
  const dot = sample.locator('[data-part=canvas] i').first();
  await dot.waitFor();
  assert.equal(await style(dot,'width'),'8px');
  assert.equal(await style(dot,'height'),'8px');
  await audit('theme studio charts');
  await click('交互状态');
  await sample.locator('[aria-invalid=true]').waitFor();
  await sample.locator('button[aria-busy=true]:disabled').waitFor();
  await audit('theme studio states');
  await click('打开弹窗');
  await page.locator('.v-dialog[open]').waitFor();
  assert.equal(await style(page.locator('.v-dialog[open]'),'animation-name'),'v-arrive');
  await page.keyboard.press('Escape');
  await page.locator('.v-dialog[open]').waitFor({state:'detached'});
  await page.emulateMedia({reducedMotion:'reduce'});
  await click('展开侧栏');
  await page.locator('.v-sheet[open]').waitFor();
  assert.equal(await style(page.locator('.v-sheet[open]'),'animation-name'),'none');
  assert.equal(await style(sample,'--vela-speed'),'0ms');
  await page.keyboard.press('Escape');
  await page.locator('.v-sheet[open]').waitFor({state:'detached'});
  await page.emulateMedia({reducedMotion:'no-preference'});
  await click('深色');
  await page.locator('html[data-vela-theme=dark]').waitFor();
  await click('恢复默认');
  console.log('Preset, persisted typography, CSS, state previews and reduced motion passed');

  await require('./alignment.cjs')({page,visit});
  await visit('/components?name=VButton');
  const icons = page.locator('#ButtonIcons .live');
  await icons.getByRole('button',{name:'放大'}).click();
  await icons.locator('output').filter({hasText:'110%'}).waitFor();
  await icons.getByRole('button',{name:'重置缩放'}).click();
  await icons.locator('output').filter({hasText:'100%'}).waitFor();
  const measurements = await icons.evaluate(root => {
    const results = [];
    for (const size of ['Small','Medium','Large']) {
      for (const original of root.querySelectorAll('.v-button')) {
        const button = original.cloneNode(true);
        button.dataset.size = size;
        document.body.append(button);
        const box = button.getBoundingClientRect();
        const content = button.querySelector('[data-part=content]').getBoundingClientRect();
        const svg = button.querySelector('svg').getBoundingClientRect();
        const label = button.textContent.trim();
        results.push({size, label, width:box.width, height:box.height, icon:svg.width,
          dx:content.left + content.right - box.left - box.right,
          dy:svg.top + svg.bottom - box.top - box.bottom});
        button.remove();
      }
    }
    return results;
  });
  assert.equal(measurements.length,9);
  for (const m of measurements) {
    assert.ok(Math.abs(m.dx) < 1 && Math.abs(m.dy) < 1, JSON.stringify(m));
    assert.ok(m.icon > 0 && m.icon < m.height, JSON.stringify(m));
    if (!m.label) assert.equal(m.width,m.height);
  }
  console.log('Leading, trailing and standalone button icons centered at all sizes');

  await visit('/components?name=VChart');
  assert.equal(await page.locator('html').getAttribute('data-vela-theme'),'system');
  assert.equal(await style(page.locator('#ChartArea .v-chart'),'--vela-speed'),'150ms');
  const area = page.locator('#ChartArea');
  const canvas = area.locator('[data-part=canvas]');
  for (const example of ['ChartLine','ChartCombo','ChartArea']) {
    const plot = page.locator(`#${example} [data-part=canvas]`);
    const target = plot.getByRole('button').nth(3);
    await target.hover();
    await target.locator('[data-part=tip]').waitFor();
    await target.click();
    await plot.locator('button[aria-pressed=true]').waitFor();
    await page.mouse.move(0,0);
    assert.equal(await plot.locator('[data-part=tip]:visible').count(),0,`${example} tooltip after pointer exit`);
    assert.equal(await target.getAttribute('aria-pressed'),'true');
  }
  await area.getByText('上次查看 · 14:00 · 71%').waitFor();
  const point = canvas.getByRole('button').nth(3);
  await point.press('Tab');
  await page.keyboard.press('Shift+Tab');
  await point.locator('[data-part=tip]').filter({hasText:'71%'}).waitFor();
  await point.press('Escape');
  await point.locator('[data-part=tip]').waitFor({state:'hidden'});
  assert.equal(await point.getAttribute('aria-pressed'),'false');
  const ring = page.locator('#ChartDonut [data-part=ring]');
  const legend = page.locator('#ChartDonut [data-part=breakdown]');
  await legend.getByRole('button').nth(1).press('Enter');
  await ring.getByText('28.5%').waitFor();
  await legend.getByRole('button').nth(1).press('Escape');
  await ring.getByText('1,000').waitFor();
  assert.equal(await page.locator('#ChartCombo .v-chart rect').count(),5);
  const line = page.locator('#ChartLine [data-part=values]');
  await line.locator('summary').click();
  await line.getByText('周三 · 本周 39 次 · 上周 48 次').waitFor();
  await area.locator('.bench-tools button').click();
  await area.locator('[data-compact=true]').waitFor();
  assert.equal(await canvas.locator('[data-part=ticks] span:visible').count(),3);
  await viewport(320);
  assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));
  await audit('charts at 320px');
  await viewport(1320);
  await visit('/blocks?name=Analytics');
  const stage = page.locator('.block-stage');
  await page.getByLabel('预览主题').selectOption('dark');
  await page.locator('.block-stage[data-vela-theme=dark]').waitFor();
  assert.equal(await style(stage,'color-scheme'),'dark');
  assert.notEqual(await style(page.locator('html'),'color-scheme'),'dark');
  await click('近两周');
  await stage.locator('[data-part=canvas] button').nth(2).waitFor({state:'detached'});
  assert.equal(await stage.locator('[data-part=canvas] button').count(),2);
  await click('窄屏');
  await stage.locator('[data-part=breakdown]').waitFor();
  await audit('dark analytics preview');
  console.log('Chart inspection, selection, mobile ticks, combination and scoped template passed');
};
