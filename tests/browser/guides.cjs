const assert = require('node:assert/strict');

module.exports = async function guides({page, visit, audit, shot}) {
  const names = await page.locator('.directory a span').allTextContents();
  const docs = require('node:fs').readdirSync(require('node:path').join(__dirname,'../../docs/components'))
    .filter(name=>name.endsWith('.md')).map(name=>name.slice(0,-3));
  assert.deepEqual([...names].sort(),docs.sort());
  assert.equal(new Set(names).size, names.length);
  const guide = async name => {
    await visit('/components?name=' + name);
    await page.locator('article h1').filter({hasText:name}).waitFor();
  };
  let count = 0;
  for (const name of names) {
    await guide(name);
    assert.equal(await page.locator('.directory a').count(), names.length);
    assert.equal(await page.locator('.directory [aria-current=page] span').textContent(), name);
    await page.waitForFunction(() => {
      const item = document.querySelector('.directory [aria-current=page]');
      return item.getBoundingClientRect().bottom <= innerHeight;
    });
    const demos = page.locator('.lesson');
    assert.ok(await demos.count() >= 2);
    assert.ok(await page.locator('.props tbody tr').count() >= 2);
    for (const demo of await demos.all()) {
      const source = demo.locator('.workbench > details');
      await source.locator('summary').click();
      assert.ok((await source.locator('pre').innerText()).includes('<' + name),name);
      await source.locator('summary').click();
      count++;
    }
    await audit(name);
    if (name === 'VTabs') await shot('tabs');
    if (name === 'VCheckbox') await shot('checkbox');
    await page.setViewportSize({width:320,height:800});
    assert.ok(await page.evaluate(()=> document.documentElement.scrollWidth <= 320), name);
    await page.setViewportSize({width:1360,height:980});
  }
  console.log('Documented ' + names.length + ' components with ' + count + ' live examples');
  const staticPage = await page.context().browser().newPage({javaScriptEnabled:false});
  await staticPage.goto(new URL('/components?name=VDisclosure', page.url()).href);
  const native = staticPage.locator('#DisclosureBasic .v-disclosure').first();
  await native.locator('summary').click();
  assert.notEqual(await native.getAttribute('open'), null);
  await staticPage.close();

  await guide('VDisclosure');  const first = page.locator('#DisclosureBasic .v-disclosure').first();
  const second = page.locator('#DisclosureBasic .v-disclosure').last();
  await first.locator('summary').press('Enter');
  assert.ok(await first.evaluate(x=>x.open));
  await second.locator('summary').press('Space');
  assert.ok(await second.evaluate(x=>x.open));
  assert.ok(!await first.evaluate(x=>x.open));
  await page.locator('#DisclosureBound .v-disclosure summary').press('Enter');
  await page.locator('#DisclosureBound .v-disclosure:not([open])').waitFor();
  await page.getByRole('button',{name:'查看详情'}).click();
  await page.locator('#DisclosureBound .v-disclosure[open]').waitFor();

  await shot('disclosure');
  await guide('VCheckbox');
  const form = page.locator('#CheckboxForm .live');
  const submit = form.getByRole('button',{name:'确认'});
  await submit.click();
  await form.getByText('请先同意使用条款').waitFor();
  const terms = form.getByRole('checkbox');
  assert.equal(await terms.getAttribute('aria-describedby'),'terms-error');
  await terms.press('Space');
  await form.getByText('请先同意使用条款').waitFor({state:'hidden'});
  await submit.click();
  await form.getByText('已确认条款。').waitFor();
  assert.ok(await page.locator('#CheckboxBasic input:disabled').isChecked());

  await guide('VTabs');
  const tab = name => page.getByRole('tab',{name,exact:true});
  const selected = async name => {
    await page.locator('[role=tab][aria-selected=true]:focus').filter({hasText:name}).waitFor();
    const id = await tab(name).getAttribute('aria-controls');
    const panel = page.locator('#' + id);
    assert.ok(await panel.isVisible());
    assert.equal(await panel.getAttribute('aria-labelledby'),await tab(name).getAttribute('id'));
    assert.equal(await tab(name).getAttribute('tabindex'),'0');
  };
  await tab('成员').press('Home');
  await selected('常规');
  await page.getByLabel('工作区名称').fill('Vela Team');
  await tab('常规').press('ArrowRight');
  await selected('成员');
  await page.getByText('Vela Team 目前有 3 名成员。').waitFor();
  await tab('成员').press('ArrowRight');
  await selected('常规');
  assert.equal(await page.getByLabel('工作区名称').inputValue(),'Vela Team');
  await tab('常规').press('ArrowLeft');
  await selected('成员');
  await tab('概览').press('End');
  await selected('动态');
  await page.getByRole('button',{name:'返回常规设置'}).click();
  await page.locator('#TabsBound [aria-selected=true]').filter({hasText:'常规'}).waitFor();
  assert.ok(await tab('账单').isDisabled());
  await page.locator('.launch').click();
  await page.waitForURL('**/start');
  await page.locator('#install code').first().waitFor();
  await page.goBack();
  await page.locator('#TabsBasic').waitFor();
  await page.locator('.toc').getByText('参数与事件').click();
  await page.waitForURL(/#api$/);
  await page.waitForFunction(()=>document.querySelector('#api').getBoundingClientRect().top < 100);
  await page.setViewportSize({width:390,height:844});
  await page.evaluate(()=>window.scrollTo(0,0));
  await shot('tabs-mobile');
  await page.locator('.jump').selectOption('VSelect');
  await page.locator('article h1').filter({hasText:'VSelect'}).waitFor();
  await page.locator('#SelectNumber select').selectOption('');
  await page.getByText('当前设置 · 自动').waitFor();
  await page.setViewportSize({width:1360,height:980});
  console.log('Checkbox validation, grouped and bound details, tab keys and mobile navigation passed');
};
