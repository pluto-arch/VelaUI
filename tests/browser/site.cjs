const assert = require('node:assert/strict');
const path = require('node:path');
const fs = require('node:fs');

module.exports = async function site({page, visit, audit}) {
  const button = name => page.getByRole('button',{name,exact:true});
  const click = name => button(name).click();
  const capture = async name => {
    if (process.env.VELA_SHOTS) await page.screenshot({
      path:path.join(process.env.VELA_SHOTS,'docs-'+name+'.png'),animations:'disabled'
    });
  };
  const size = width => page.setViewportSize({width,height:940});
  const fit = async (name,width) => {
    await size(width);
    assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth <= innerWidth),name+' '+width);
  };
  const mockCopy = () => page.evaluate(()=>Object.defineProperty(navigator,'clipboard',{
    value:{writeText:async text=>window.copied=text},configurable:true
  }));
  await size(1360);
  // Use actual links. Direct visits can't catch stale content after a path-only change.
  await visit('/');
  const origin = new URL(page.url()).origin;
  const version = await page.request.get(origin + '/version.json');
  assert.equal(version.status(), 200);
  assert.equal(version.headers()['cache-control'], 'no-store');
  const build = await version.json();
  assert.equal(await page.locator('.hero .release').textContent(), 'v' + build.libraryVersion);
  assert.doesNotMatch(await page.locator('.hero').innerText(), /文档站/);
  assert.equal(await page.locator('header a[href="version.json"], main a[href="version.json"]').count(), 0);
  const footer = page.locator('footer.docs-version');
  const docsLabel = build.docsVersion === 'local' ? '本地构建' :
    /^sha-/i.test(build.docsVersion) || build.docsVersion === build.commit ? '手动构建' : build.docsVersion;
  assert.ok((await footer.locator('a[href="version.json"]').textContent()).includes(docsLabel));
  const footerText = await footer.textContent();
  assert.doesNotMatch(footerText, /Vela\.Blazor|提交|Commit|sha-/i);
  if (build.commit) assert.ok(!footerText.includes(build.commit));
  assert.equal(await footer.locator(':scope > *').count(),build.builtAt ? 3 : 2);
  for (const area of [page.locator('header'), footer]) {
    const repo = area.getByRole('link', {name:/GitHub/});
    assert.ok(await repo.isVisible());
    assert.equal(await repo.getAttribute('href'), 'https://github.com/pluto-arch/VelaUI');
    assert.equal(await repo.getAttribute('target'), '_blank');
    assert.match(await repo.getAttribute('rel'), /\bnoopener\b/);
  }
  assert.match(footerText, /pluto-arch\/VelaUI/);
  if (build.builtAt) {
    assert.equal(Date.parse(await footer.locator('time').getAttribute('datetime')), Date.parse(build.builtAt));
  } else {
    assert.equal(await footer.locator('time').count(), 0);
  }
  const initialDocument = await page.evaluate(() => performance.timeOrigin);
  await page.evaluate(() => {
    const read = window.velaDemo.preferences;
    window.extraThemeReads = 0;
    window.velaDemo.preferences = () => { window.extraThemeReads++; return read(); };
    // Sample inside the click to catch even a single frame of unexpected link decoration.
    window.navDecorations = {};
    document.addEventListener('click', event => {
      const link = event.target.closest('.bar nav a, .directory nav a');
      if (link) window.navDecorations[link.getAttribute('href')] = getComputedStyle(link).textDecorationLine;
    }, true);
  });
  const checkRoute = async (path, heading, title = heading) => {
    await page.waitForURL(origin + path);
    await page.locator('main h1').first().filter({hasText:heading}).waitFor();
    await page.locator('#find[data-ready=true]').waitFor();
    assert.ok((await footer.textContent()).includes(docsLabel));
    const active = page.locator('header nav [aria-current=page]');
    assert.equal(new URL(await active.getAttribute('href'),origin).pathname, new URL(path,origin).pathname);
    assert.ok((await page.title()).startsWith(title), await page.title());
    assert.equal(await page.evaluate(() => performance.timeOrigin), initialDocument);
  };
  const navigate = async (path, ...expected) => {
    await page.locator(`header nav a[href="${path.slice(1) || '/'}"]`).click();
    await checkRoute(path, ...expected);
  };
  const checkRelease = async (version, text) => {
    await checkRoute('/changelog#v' + version, '更新日志');
    const section = page.locator(`.changelog section[id="v${version}"]`).filter({hasText:text});
    await section.waitFor();
    await page.waitForFunction(el => Math.abs(el.getBoundingClientRect().top) < 32, await section.elementHandle());
  };
  await page.locator('.hero a.release').click();
  await checkRoute('/changelog','更新日志');
  const latest = page.locator('.changelog section').first();
  assert.equal(await latest.getAttribute('id'),'v'+build.libraryVersion);
  await latest.getByText('最新版本',{exact:true}).waitFor();
  for (const id of ['Vela.Blazor','Vela.Blazor.Templates']) {
    const pkg = latest.getByRole('link',{name:id,exact:true});
    assert.equal(await pkg.getAttribute('href'),`https://www.nuget.org/packages/${id}/${build.libraryVersion}`);
  }
  await page.locator('.changelog .toc a[href="changelog#v0.1.0-preview.4"]').click();
  await checkRelease('0.1.0-preview.4', 'launchSettings.json');
  await audit('Package changelog');
  await navigate('/start','快速开始');
  await page.locator('#find').click();
  await page.getByLabel('组件名称').fill('chart tooltips');
  await page.locator('.results a[href="changelog#v0.1.0-preview.5"]').click();
  await checkRelease('0.1.0-preview.5', 'OnSelect');
  await navigate('/changelog','更新日志');
  await navigate('/agents','AI Agent 集成');
  await navigate('/components','VButton');
  await navigate('/blocks','页面模板');
  await navigate('/design','设计系统');
  await navigate('/playground','Playground');
  await navigate('/','Vela for Blazor','概览');
  await page.goBack();
  await checkRoute('/playground','Playground');
  await page.goForward();
  await checkRoute('/','Vela for Blazor','概览');
  await page.locator('.hero a.browse').click();
  await checkRoute('/components','VButton');
  const directory = await page.locator('.directory').elementHandle();
  const first = page.locator('#ButtonBasic .workbench');
  await first.locator('.bench-tools button').click();
  await page.locator('#ButtonBasic [data-compact=true]').waitFor();
  await page.locator('.directory a[href="components?name=VSwitch"]').click();
  await checkRoute('/components?name=VSwitch','VSwitch');
  assert.ok(await directory.evaluate(el => el === document.querySelector('.directory')));
  await page.locator('.v-navigation-progress').waitFor({state:'hidden'});
  const decorations = await page.evaluate(() => window.navDecorations);
  assert.equal(decorations.components, 'none', 'Header links should not flash an underline');
  assert.equal(decorations['components?name=VSwitch'], 'none', 'Directory links should not flash an underline');
  await page.goBack();
  await checkRoute('/components','VButton');
  assert.equal(await first.getAttribute('data-compact'), null);
  assert.equal(await page.evaluate(() => window.extraThemeReads), 0);
  assert.equal(await page.locator('#ButtonBasic pre code :not(span)').count(), 0);
  assert.match(await page.locator('#ButtonBasic pre code').textContent(), /<VButton/);
  const wasDark = await page.evaluate(() => window.velaDemo.current());
  assert.equal(await page.evaluate(() => {
    document.querySelector('[data-docs-toggle]').click();
    return document.documentElement.dataset.velaTheme;
  }), wasDark ? 'light' : 'dark');
  await page.getByRole('button',{name:'切换明暗主题'}).click();
  await page.locator(`html[data-vela-theme=${wasDark ? 'dark' : 'light'}]`).waitFor();
  await navigate('/design','设计系统');
  console.log('Header links, page content, active navigation, titles and browser history passed');
  await click('恢复默认');
  await page.locator('[data-vela-theme=system]').first().waitFor();
  await capture('design');
  await click('紫色');
  await click('宽松');
  await page.getByRole('slider',{name:'控件圆角'}).fill('13');
  await page.getByRole('slider',{name:'正文字号'}).fill('15');
  await page.getByRole('slider',{name:'焦点描边'}).fill('3');
  await page.getByRole('switch',{name:'主按钮使用强调色'}).click();
  const styled = () => page.waitForFunction(()=>{
    const button = document.querySelector('.theme-sample .v-button, .demo-ProjectForm .v-button');
    const css = getComputedStyle(button);
    return css.backgroundColor==='rgb(118, 68, 205)' && css.fontSize==='15px' && css.minHeight==='42px' && css.borderRadius==='13px';
  });
  await styled();
  const [download] = await Promise.all([page.waitForEvent('download'),page.getByRole('link',{name:'下载 CSS'}).click()]);
  const css = fs.readFileSync(await download.path(),'utf8');
  assert.equal(css,await page.locator('#export pre').textContent());
  assert.ok(css.includes('--vela-focus-width: 3px') && css.includes('--vela-space: 5px'));
  await click('排版');
  await page.getByText('--vela-font-sm',{exact:true}).waitFor();
  await click('尺寸与间距');
  await page.getByText('--vela-panel-radius',{exact:true}).waitFor();
  await page.getByRole('link',{name:'导出主题'}).click();
  await page.waitForURL(origin + '/design#export');
  await page.waitForFunction(() => {
    const top = document.querySelector('#export')?.getBoundingClientRect().top;
    return top >= -1 && top < innerHeight;
  });
  assert.equal(await page.locator('#export pre').textContent(),css);
  await visit('/');
  await styled();
  await visit('/design');
  await page.getByLabel('浅色强调色').fill('#ffffff');
  await page.getByText(/对比度偏低/).waitFor();
  await click('恢复默认');
  await page.getByText(/对比度偏低/).waitFor({state:'hidden'});
  await click('深色');
  await page.locator('html[data-vela-theme=dark]').waitFor();
  await capture('design-dark');
  await audit('Design dark');
  await click('浅色');
  await page.locator('html[data-vela-theme=light]').waitFor();
  await visit('/');
  const startLink = page.locator('.headline a[href="start"]');
  for (const theme of ['dark', 'light']) {
    await page.locator('[data-docs-toggle]').click();
    await page.locator(`html[data-vela-theme=${theme}]`).waitFor();
    const [ink, fill] = await startLink.evaluate(link => {
      const style = getComputedStyle(link);
      return [style.color, style.backgroundColor];
    });
    assert.notEqual(ink, fill, 'Get started link needs visible text in ' + theme + ' mode');
  }
  await startLink.click();
  await page.locator('#install').waitFor();
  await capture('start');
  await audit('Getting started');
  const install = page.locator('#install pre');
  const nuget = 'dotnet add MyApp package Vela.Blazor --version ' + build.libraryVersion;
  assert.equal(await install.innerText(), nuget);
  await click('项目引用');
  await install.filter({hasText:'reference src/Vela.Blazor'}).waitFor();
  await click('NuGet.org');
  await install.filter({hasText:nuget}).waitFor();
  const templates = page.locator('#templates');
  const commands = templates.locator(':scope > .snippet pre');
  assert.equal(await commands.first().innerText(),'dotnet new install Vela.Blazor.Templates@' + build.libraryVersion);
  await page.locator('.start-options a[href="start#templates"]').click();
  for (const [label,cli] of [
    ['Server','vela-admin -n MyAdmin'],
    ['Auto','vela-admin -n MyAdmin --interactivity Auto'],
    ['托管 WASM','vela-admin -n MyAdmin --interactivity WebAssembly'],
    ['独立 WASM','vela-admin-wasm -n MyAdmin']
  ]) {
    await templates.getByRole('button',{name:label,exact:true}).click();
    await templates.locator('.start-modes [aria-pressed=true]').filter({hasText:label}).waitFor();
    assert.equal(await commands.nth(1).innerText(), 'dotnet new '+cli+'\ndotnet run --project MyAdmin');
    const devHelp = templates.locator('details').filter({hasText:'Properties/launchSettings.json'});
    assert.equal(await devHelp.count(), label === '独立 WASM' ? 0 : 1);
    if (label === 'Server') {
      await devHelp.locator('summary').click();
      assert.equal(await devHelp.locator('pre').innerText(), 'dotnet run --project MyAdmin -e ASPNETCORE_ENVIRONMENT=Development');
      await devHelp.locator('summary').click();
    }
    await click('.NET 11');
    await commands.nth(1).filter({hasText:'--framework net11.0'}).waitFor();
    assert.equal(await commands.nth(1).innerText(), 'dotnet new '+cli+' --framework net11.0\ndotnet run --project MyAdmin');
    await click('.NET 10');
    await commands.nth(1).filter({hasText:'--framework net11.0'}).waitFor({state:'hidden'});
  }
  const manageTemplates = templates.getByText('查看或卸载已安装的模板',{exact:true});
  await manageTemplates.click();
  await templates.getByText('dotnet new list vela-admin',{exact:true}).waitFor();
  await manageTemplates.click();
  await click('已点击 0 次');
  await button('已点击 1 次').waitFor();
  await click('静态 SSR');
  await page.locator('#first .live .v-alert').waitFor();
  await page.locator('#first details summary').click();
  await page.locator('#first details pre').filter({hasText:'SupplyParameterFromForm'}).waitFor();
  await page.locator('#first details summary').click();
  const region = page.locator('#locale');
  await region.getByRole('button',{name:'2028-02-28'}).click();
  await region.getByRole('button',{name:'English'}).click();
  await region.getByRole('group',{name:'Booking calendar'}).waitFor();
  await region.getByRole('button',{name:'Choose month, February 2028'}).waitFor();
  await region.locator('[aria-label="2028-02-28"][aria-pressed=true]').waitFor();
  await region.getByRole('button',{name:'中文'}).click();
  await region.getByRole('button',{name:'选择月份，2028 年 2 月'}).waitFor();
  await mockCopy();
  await page.locator('#install .snippet').getByRole('button',{name:'复制',exact:true}).click();
  await page.waitForFunction(expected=>window.copied === expected, nuget);
  assert.equal(await page.evaluate(()=>window.copied),await page.locator('#install pre').textContent());
  await page.locator('#skills a[href="agents"]').click();
  await page.locator('#setup').waitFor();
  await capture('agents');
  await audit('Agent setup');
  const sync = page.locator('#sync > .snippet pre').nth(1);
  assert.equal(await sync.innerText(), 'dotnet-package-skills install --source MyAdmin.csproj --destination .agents/skills');
  await page.locator('#project-name').fill('Northwind.Admin');
  await sync.filter({hasText:'--source Northwind.Admin.csproj'}).waitFor();
  await page.locator('#project-name').fill('My App & Extra');
  await page.locator('#project-name[aria-invalid=true]').waitFor();
  assert.doesNotMatch(await sync.innerText(), /Extra/);
  await page.locator('#project-name').fill('MyAdmin');
  await click('Auto / 托管 WASM');
  for (const [name, destination] of [['GitHub Copilot','.github/skills'], ['Claude Code','.claude/skills'], ['Codex','.agents/skills']]) {
    await click(name);
    const value = 'dotnet-package-skills install --source Client/MyAdmin.Client.csproj --destination '+destination;
    await sync.filter({hasText:value}).waitFor();
    assert.equal(await sync.innerText(), value);
    assert.ok((await page.locator('#manage pre').last().innerText()).includes(destination));
    await page.locator('#sync > .snippet').nth(1).getByRole('button',{name:'复制',exact:true}).click();
    await page.waitForFunction(text=>window.copied === text, value);
    await page.waitForFunction(()=>document.querySelectorAll('#sync button[aria-label="复制"]').length >= 2);
  }
  const choices = page.locator('.agent-skills button');
  assert.equal(await choices.count(), 6);
  for (const choice of await choices.all()) {
    await choice.click();
    const name = await choice.locator('code').innerText();
    await page.locator('.agent-file').filter({hasText:'.agents/skills/'+name+'/SKILL.md'}).waitFor();
    assert.ok((await page.locator('#try pre').innerText()).includes(name));
  }
  await page.keyboard.press('Control+k');
  const term = page.getByLabel('组件名称');
  await term.fill('dotnet-package-skills');
  await page.locator('.results a[href="agents"]').waitFor();
  await term.fill('VDataGrid');
  await page.locator('.results a').first().filter({hasText:'VDataGrid'}).waitFor();
  await capture('search');
  await term.press('ArrowDown');
  await page.locator('.results a:focus').waitFor();
  await page.keyboard.press('Enter');
  await page.locator('article h1').filter({hasText:'VDataGrid'}).waitFor();
  await page.getByLabel('筛选组件目录').fill('虚拟列表');
  await page.waitForFunction(()=>document.querySelectorAll('.directory a').length===1);
  await page.getByLabel('筛选组件目录').fill('');
  await page.locator('.directory a[aria-current=page]').waitFor();
  await page.locator('.lesson-title a').first().click();
  await page.locator('.play-canvas .v-grid').waitFor();
  await page.getByLabel('运行示例').selectOption('GridRemote');
  await page.locator('.code-bar').filter({hasText:'GridRemote.razor'}).waitFor();
  await mockCopy();
  await click('复制示例链接');
  await page.waitForFunction(()=>window.copied?.includes('name=VDataGrid&example=GridRemote'));
  await page.getByRole('combobox',{name:'组件',exact:true}).selectOption('VButton');
  await page.locator('.play-canvas .v-button').first().waitFor();
  await capture('playground');
  await audit('Playground examples');
  await click('窄屏');
  await page.locator('.play-canvas[data-narrow=true]').waitFor();
  await click('编辑片段');
  const editor = page.getByLabel('编辑组件片段');
  await editor.waitFor();
  await capture('editor');
  await audit('Fragment editor');
  const tags = await page.locator('.play-select option').allTextContents();
  assert.equal(tags.length,16);
  for (const name of tags) {
    await page.getByLabel('起始片段').selectOption(name);
    await page.waitForFunction(name=>document.querySelector('.play-pane textarea').value.startsWith('<'+name),name);
    assert.equal(await page.locator('.play-pane [role=alert]').count(),0);
  }
  await editor.fill('<VButton Variant="VVariant.Danger">撤销邀请</VButton>');
  await page.locator('.play-canvas [data-variant=Danger]').filter({hasText:'撤销邀请'}).waitFor();
  for (const invalid of ['<VButton>','<img src="x" />','<VButton OnClick="run">运行</VButton>','<VButton Variant="Oops" />','<VCard>@code</VCard>']) {
    await editor.fill(invalid);
    await page.locator('.play-pane [role=alert]').waitFor();
    assert.equal(await page.locator('.play-canvas img').count(),0);
    assert.equal(await page.locator('.play-canvas button').textContent(),'撤销邀请');
  }
  await click('重置');
  await page.locator('.play-canvas .v-tool').waitFor();
  await page.keyboard.press('Control+k');
  await term.fill('无此条目');
  await page.getByText(/没有匹配的结果/).waitFor();
  await term.fill('AI 工作区');
  await page.locator('.doc-search .segmented').getByRole('button',{name:'模板'}).click();
  await page.locator('.results a').filter({hasText:'AIWorkspace'}).click();
  await page.locator('.vb-agent').waitFor();
  for (const name of ['start','agents','changelog','design','playground','playground?name=VChat','playground?name=VDataGrid','components?name=VButton']) {
    await visit('/'+name);
    for (const width of [320,390,680,691,768,841,1024]) await fit(name,width);
    if (name==='design') { await size(390); await capture('design-mobile'); }
    await size(1360);
  }
  console.log('Themes, CSS export, quick start, search, code, playground, 16 editable components and responsive layouts passed');
};
