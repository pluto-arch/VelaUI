const assert = require('node:assert/strict');

// Check rendered geometry, including layouts where the icon is a sibling of the input.
module.exports = async function alignment({page,visit}) {
  const open = name => visit('/components?name=V' + name);
  const check = async (selector, kind) => {
    const rows = await page.locator('.lesson .live').locator(selector).evaluateAll(els =>
      els.filter(el => el.getClientRects().length).map(el => {
        const icon = el.querySelector('svg').getBoundingClientRect();
        const box = el.getBoundingClientRect();
        const x = icon.x + icon.width / 2;
        return {
          dx: x - box.x - box.width / 2,
          dy: icon.y + icon.height / 2 - box.y - box.height / 2,
          end: getComputedStyle(el).direction === 'rtl' ? x - box.left : box.right - x,
          width:box.width, height:box.height
        };
      }));
    assert.ok(rows.length,selector);
    for (const r of rows) {
      const detail = selector + ' ' + JSON.stringify(r);
      assert.ok(Math.abs(r.dy) < 0.6, detail);
      if (kind === 'square') {
        assert.ok(Math.abs(r.dx) < 0.6, detail);
        assert.ok(Math.abs(r.width-r.height) < 0.6, detail);
      }
      if (kind === 'field') assert.ok(Math.abs(r.end - 19) < 0.6, detail);
    }
  };

  await open('Toggle');
  const favorite = page.locator('#ToggleBasic .v-toggle');
  await favorite.click();
  await favorite.locator('svg[fill=currentColor]').waitFor();
  await check('.v-toggle[aria-pressed=true]:has(svg)','label');
  assert.equal(await favorite.evaluate(el=>el.offsetHeight),36);

  for (const [name,selector] of [
    ['Calendar','.v-calendar [data-part=controls] > button'],
    ['Carousel','.v-carousel [data-part=controls] > button'],
    ['Pagination','.v-pagination button:has(svg)'],
    ['Conversation','button[data-part=rename]'],
    ['Attachment','.v-attachment > button'],
    ['PromptInput','.v-prompt [data-part=send]']
  ]) {
    await open(name);
    await check(selector,'square');
  }
  for (const name of ['Combobox','DatePicker','TimePicker','DateRangePicker']) {
    await open(name);
    for (const direction of ['ltr','rtl']) {
      await page.locator('article').evaluate((root,dir)=>root.dir=dir,direction);
      await check(name==='Combobox' ? '.v-combo' : '.v-picker','field');
    }
  }
  await open('InputGroup');
  await check('.v-input-group:has(svg)','label');
  await open('DataGrid');
  await check('[data-part=sort]','label');
  console.log('Icon buttons, input groups, sorting controls and LTR/RTL field insets passed');
};
