const assert = require('node:assert/strict');

module.exports = async function localization({page, visit, url, audit}) {
  const ready = lang => page.locator(`html[lang="${lang}"] #find[data-ready=true]`).waitFor();
  const switchLanguage = async lang => {
    const before = page.url();
    await page.locator(`button[data-docs-language="${lang}"]`).click();
    await ready(lang);
    assert.equal(page.url(), before);
  };
  await page.setViewportSize({width:1360,height:900});
  await visit('/components?name=VDateRangePicker#RangeBasic');
  await ready('zh-CN');
  await switchLanguage('en-US');
  const version = page.locator('.docs-version a[href="version.json"]');
  assert.match(await version.textContent(), /^Docs /);
  await page.getByRole('link', {name:'View VelaUI on GitHub (opens in a new tab)'}).waitFor();
  assert.match(await page.title(), /Date range/);
  await page.getByRole('link',{name:'Get started', exact:true}).first().waitFor();
  assert.deepEqual(await page.locator('.props thead th').allTextContents(), ['Parameter','Type','Default','Description']);
  assert.match(await page.locator('#RangeBasic code').first().textContent(), /Reporting period/);
  await page.locator('#RangeBasic button.v-range').click();
  await page.getByRole('button',{name:'Next month'}).first().waitFor();
  await page.keyboard.press('Escape');
  await page.reload();
  await ready('en-US');
  const other = await page.context().newPage();
  await other.goto(url + '/start');
  await other.locator('html[lang="en-US"] #find[data-ready=true]').waitFor();
  await other.getByRole('heading', {name:/Create an admin app/}).waitFor();
  await other.getByRole('button',{name:'Standalone WASM'}).click();
  await other.locator('#templates pre').filter({hasText:'dotnet new vela-admin-wasm'}).waitFor();
  assert.doesNotMatch(await other.locator('footer.docs-version').innerText(),/Vela\.Blazor|Commit|sha-/i);
  await other.locator('header a[href=changelog]').click();
  await other.getByRole('heading',{name:'Changelog',exact:true}).waitFor();
  assert.doesNotMatch(await other.locator('main').innerText(), /[一-鿿]/);
  await other.locator('#find').click();
  await other.getByRole('searchbox').fill('0.1.0-preview.3');
  await other.locator('.results a[href="changelog#v0.1.0-preview.3"]').click();
  await other.waitForURL('**/changelog#v0.1.0-preview.3');
  await other.locator('.changelog section[id="v0.1.0-preview.3"]').filter({hasText:'six bundled skills'}).waitFor();
  await other.locator('header a[href="agents"]').click();
  await other.getByRole('heading',{name:'AI agent setup',exact:true}).waitFor();
  await other.getByRole('button',{name:'Auto / Hosted WASM'}).click();
  await other.locator('#sync pre').filter({hasText:'Client/MyAdmin.Client.csproj'}).first().waitFor();
  await other.getByRole('button',{name:/Routing and layout/}).click();
  await other.locator('#try pre').filter({hasText:'Use vela-navigation'}).waitFor();
  assert.doesNotMatch(await other.locator('main').innerText(), /[一-鿿]/);
  await other.close();

  // Read server HTML with the same cookie. This also checks hidden code samples and aria labels.
  const links = await page.locator('.directory a').evaluateAll(items => items.map(a => a.href));
  assert.ok(links.length > 0);
  let count = 0;
  for (const link of links) {
    const response = await page.request.get(link);
    assert.ok(response.ok(), link);
    const html = (await response.text()).split('<main id="main"')[1];
    assert.ok(html, link);
    const decoded = html.replace(/&#x([a-f0-9]+);/ig, (_, hex) => String.fromCodePoint(parseInt(hex,16)));
    assert.doesNotMatch(decoded, /[一-鿿]|@L\(/, link);
    assert.match(decoded, /Parameters and events/, link);
    const examples = decoded.match(/class="lesson"/g);
    assert.ok(examples, link);
    count += examples.length;
    await response.dispose();
  }
  console.log(`English SSR checked ${links.length} guides and ${count} examples`);

  await page.locator('.directory input').fill('日期范围');
  await page.locator('.directory a[href$="VDateRangePicker"]').waitFor();
  await page.locator('#find').click();
  const search = page.getByRole('searchbox',{name:'Component name',exact:true});
  await search.fill('Searchable');
  await page.locator('.results a[href$="VTreeSelect"]').waitFor();
  await search.fill('按钮');
  await page.locator('.results a[href$="VButton"]').click();
  await page.locator('#ButtonBasic').waitFor();
  const counter = page.locator('#ButtonBasic .live button').first();
  await counter.click();
  await counter.filter({hasText:"Add to list (1)"}).waitFor();
  await audit('English component guide');

  // The search term in the guide must work in both the preview and the copied example.
  await visit('/components?name=VDataGrid#GridBasic');
  const grid = page.locator('#GridBasic');
  for (const lang of ['en-US', 'zh-CN']) {
    if (lang === 'zh-CN') await switchLanguage(lang);
    const owner = 'Sadie Wells';
    assert.ok((await grid.locator('code').first().textContent()).includes(owner));
    assert.ok((await grid.locator('p').first().textContent()).includes(owner));
    await grid.getByRole('searchbox').fill(owner);
    await grid.locator('.live tbody tr').nth(2).waitFor({state:'detached'});
    assert.deepEqual(await grid.locator('.live tbody tr td:nth-child(2)').allTextContents(), [owner, owner]);
  }
  await switchLanguage('en-US');

  await page.setViewportSize({width:320,height:800});
  await visit('/components?name=VCalendar');
  const calendar = page.locator('#CalendarBasic .v-calendar');
  await calendar.locator('[data-part=month-heading]').click();
  await calendar.getByRole('button',{name:'Sep',exact:true}).click();
  const month = calendar.locator('[data-part=month-heading]');
  await month.locator('[data-part=short-month]').filter({hasText:'Sep'}).waitFor();
  assert.match(await month.getAttribute('aria-label'),/September/);
  const year = calendar.locator('[data-part=heading]');
  assert.equal((await month.boundingBox()).y,(await year.boundingBox()).y);
  await page.setViewportSize({width:1360,height:900});
  await month.locator('span:visible').filter({hasText:'September'}).waitFor();

  await visit('/playground?name=VButton');
  await page.getByRole('button',{name:'Edit snippet'}).click();
  assert.match(await page.locator('textarea').first().inputValue(), /Workspace ready/);
  await visit('/blocks?name=Dashboard');
  await page.getByRole('heading',{name:'Page templates'}).waitFor();
  await visit('/');
  assert.match(await version.textContent(), /^Docs /);
  for (const width of [320,390,768,961,1024,1081,1151,1161,1281,1321,1360]) {
    await page.setViewportSize({width,height:900});
    assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth), width, 'English home overflow');
    assert.ok(await page.locator('header .bar').evaluate(el => el.scrollWidth <= el.clientWidth), 'English toolbar overflow at ' + width);
    const repo = await page.locator('header .repo-link').boundingBox();
    const theme = await page.locator('[data-docs-toggle]').boundingBox();
    assert.ok(Math.abs(repo.y - theme.y) < 3, 'English toolbar wrapped at ' + width);
  }
  const isolated = await page.context().browser().newPage();
  await isolated.goto(url + '/');
  assert.equal(await isolated.locator('html').getAttribute('lang'), 'zh-CN');
  await isolated.close();
  await switchLanguage('zh-CN');
  assert.match(await version.textContent(), /^文档站 /);
  await page.getByRole('link', {name:'在 GitHub 上查看 VelaUI 仓库（新标签页）'}).waitFor();
  await visit('/components?name=VButton');
  await ready('zh-CN');
  await page.locator('#find').click();
  await page.getByRole('searchbox',{name:'组件名称',exact:true}).fill('date range');
  await page.locator('.results a[href$="VDateRangePicker"]').filter({hasText:'日期范围'}).click();
  await page.locator('#RangeBasic').waitFor();
  console.log('Language switch, preference isolation, bilingual search and interactive examples passed');
};
