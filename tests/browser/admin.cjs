const assert = require('node:assert/strict');
const { chromium } = require('playwright');

async function main() {
  const browser = await chromium.launch({executablePath:process.env.CHROME_PATH});
  const baseURL = process.env.ADMIN_URL || 'http://127.0.0.1:5179';
  const mode = process.env.ADMIN_MODE || 'Server';
  const errors = [];
  const page = await browser.newPage({baseURL, viewport:{width:1360,height:910}, colorScheme:'light'});
  // Hold a real server render so the indicator must start in the browser.
  let hold;
  if (mode === 'Server') await page.routeWebSocket(/\/_blazor\?/, client => {
    const server = client.connectToServer();
    server.onMessage(async message => {
      if (hold) await hold;
      client.send(message);
    });
  });
  page.setDefaultTimeout(12000);
  page.on('pageerror', error => errors.push(error.message));
  page.on('console', m => { if (m.type() === 'error' && !m.text().includes('404')) errors.push(m.text()); });
  const button = name => page.getByRole('button',{name,exact:true});
  const link = name => page.getByRole('link',{name,exact:true});
  const field = name => page.getByLabel(name,{exact:true});
  const heading = name => page.locator('main h1').filter({hasText:name}).waitFor();
  const crumbs = name => page.locator('.v-breadcrumb [aria-current=page]').filter({hasText:name}).waitFor();
  const ready = () => page.locator('[data-renderer]:not([data-renderer=Static]) .admin .v-shell-desktop').waitFor({state:'attached'});
  const renderer = () => page.locator('[data-renderer]:has(> .admin)').getAttribute('data-renderer');
  const login = async name => {
    await page.locator('vela-navigation-progress[data-route]').waitFor({state:'attached'});
    await button(name).click();
    await ready();
  };
  async function audit(view) {
    await page.addScriptTag({path:require.resolve('axe-core/axe.min.js')});
    await page.evaluate(() => Promise.allSettled(document.getAnimations()
        .filter(a => a instanceof CSSTransition && a.transitionProperty.endsWith('color')).map(a => a.finished)));
    const issues = await page.evaluate(async () => (await axe.run({
      runOnly:{type:'tag',values:['wcag2a','wcag2aa','wcag21aa','wcag22aa']}
    })).violations.map(v=>[v.id,v.nodes.map(n=>[n.target,n.failureSummary])]));
    if (issues.length) errors.push([view,issues]);
  }
  try {
    await page.goto('/');
    await heading('登录管理后台');
    const styles = await page.evaluate(() => Array.from(document.styleSheets)
      .filter(sheet => sheet.href && sheet.cssRules.length)
      .map(sheet => new URL(sheet.href).pathname));
    assert.ok(styles.some(path => /^\/_content\/Vela\.Blazor\/vela(?:\.[\w-]+)?\.css$/.test(path)), 'Vela stylesheet missing');
    assert.ok(styles.some(path => /^\/admin(?:\.[\w-]+)?\.css$/.test(path)), 'Admin stylesheet missing');
    await page.waitForFunction(() => typeof window.Blazor?.start === 'function');
    await audit('login');
    if (mode === 'Wasm') {
      // Simulate disabled storage for a single attempt. A failed write must not redirect.
      await page.evaluate(() => {
        const setItem = Storage.prototype.setItem;
        let blocked = true; // JS interop may cache the bound function.
        Storage.prototype.setItem = function (key, value) {
          if (blocked && key.endsWith('.demo')) {
            blocked = false;
            Storage.prototype.setItem = setItem;
            throw new DOMException('Storage unavailable', 'QuotaExceededError');
          }
          return setItem.call(this, key, value);
        };
      });
      await button('以管理员身份进入').click();
      await page.getByRole('alert').filter({hasText:'无法保存演示会话'}).waitFor({timeout:5000});
    }
    await login('以管理员身份进入');
    await heading('工作台');
    if (mode === 'Auto') {
      await page.waitForLoadState('networkidle');
      await page.reload();
      await ready();
    }
    assert.equal(await renderer(),mode === 'Server' ? 'Server' : 'WebAssembly');
    await audit('dashboard');
    const initial = await page.evaluate(()=>performance.timeOrigin);
    await button('切换侧栏').click();
    await page.locator('.v-navigation[data-compact=True]').waitFor();
    await button('组织管理').hover();
    let release;
    hold = new Promise(resolve => release = resolve);
    const progress = page.locator('.v-navigation-progress');
    try {
      await link('成员管理').click();
      if (mode === 'Server') {
        await progress.waitFor();
        assert.equal(await progress.getAttribute('data-state'), 'running');
        assert.equal((await progress.boundingBox()).height, 2);
        assert.equal(await progress.evaluate(el=>getComputedStyle(el).pointerEvents), 'none');
      }
    } finally { hold = null; release(); }
    await crumbs('成员管理');
    await progress.waitFor({state:'hidden'});
    assert.equal(await page.evaluate(()=>performance.timeOrigin),initial);
    assert.equal(await button('切换侧栏').getAttribute('aria-expanded'),'false');
    await button('切换侧栏').click();
    await button('下一页').click();
    await page.waitForURL('**/members?page=2');
    await field('搜索成员').fill('nora@');
    await link('Nora Finch').click();
    await crumbs('Nora Finch');
    await page.goBack();
    await heading('成员管理');
    assert.equal(await field('搜索成员').inputValue(),'nora@');
    await button('重置').click();
    await page.waitForURL('**/members');
    await button('新增成员').click();
    await button('保存成员').click();
    await page.getByText('请输入姓名').waitFor();
    await field('姓名').fill('测试成员');
    await field('邮箱').fill('NORA@example.com');
    await button('保存成员').click();
    await page.getByText('此邮箱已被其他成员使用。').waitFor();
    await field('邮箱').fill('test@example.com');
    await button('保存成员').click();
    await link('测试成员').click();
    await crumbs('测试成员');
    await button('编辑成员').click();
    await field('姓名').fill('新名字');
    await field('角色').selectOption({label:'管理员'});
    await field('启用成员').uncheck();
    await button('保存成员').click();
    await crumbs('新名字');
    await page.reload();
    await ready();
    await heading('新名字');
    await button('删除成员').click();
    await button('取消').click();
    await button('删除成员').click();
    await button('确认删除').click();
    await heading('成员管理');
    assert.equal(await link('新名字').count(),0);
    await link('角色管理').click();
    await link('查看管理员').click();
    await page.getByText('共 3 名成员').waitFor();
    await link('系统设置').click();
    await field('工作区名称').fill('项目测试组');
    await field('新成员默认角色').selectOption({label:'管理员'});
    await field('紧凑表格').check();
    await button('保存设置').click();
    await link('项目测试组').click();
    await page.locator('.v-table[data-dense=true]').waitFor();
    await button('新增成员').click();
    assert.equal(await field('角色').inputValue(),'管理员');
    await button('取消').click();
    await field('外观').selectOption('dark');
    await page.locator('[data-vela-theme=dark] .admin').waitFor();
    await audit('dark dashboard');
    console.log('Admin CRUD, validation, settings, role filters, layout state and history passed');
    for (const width of [320,390,768]) {
      await page.setViewportSize({width,height:820});
      assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),'dashboard overflow '+width);
    }
    await page.setViewportSize({width:320,height:820});
    await button('工作区导航').click();
    await page.locator('dialog[open] .v-navigation a[href=members]').click();
    await page.locator('dialog[open]').waitFor({state:'hidden'});
    await heading('成员管理');
    assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));
    await audit('mobile directory');
    await button('退出登录').click();
    await heading('登录管理后台');
    await page.goto('/members/1');
    await login('以只读访客身份进入');
    await crumbs('Nora Finch');
    assert.equal(await button('编辑成员').count(),0);
    assert.equal(await page.locator('.v-navigation a[href=settings]').count(),0);
    await page.goto('/settings');
    await heading('当前角色无权');
    await page.goto('/members/999');
    await heading('成员不存在');
    const missing = await page.goto('/does-not-exist');
    assert.equal(missing.status(),mode === 'Wasm' ? 200 : 404);
    await heading('页面不存在');
    assert.deepEqual(errors,[]);
    console.log('Mobile drawer, logout, deep link, viewer permissions, 404 and accessibility passed');
  } finally {
    if (errors.length) console.error(JSON.stringify(errors));
    await browser.close();
  }
}
main().catch(error=>{console.error(error.stack);process.exitCode=1});
