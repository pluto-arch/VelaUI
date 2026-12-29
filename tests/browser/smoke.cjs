const { chromium } = require('playwright');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const url = process.env.VELA_URL || 'http://127.0.0.1:5168';
const output = process.env.VELA_SHOTS;
if (output) fs.mkdirSync(output, { recursive: true });

async function main() {
  const browser = await chromium.launch({ executablePath: process.env.CHROME_PATH });
  const context = await browser.newContext({viewport: {width: 1360, height: 980}, colorScheme:'light'});
  const page = await context.newPage();
  const errors = [];
  page.setDefaultTimeout(4500);
  page.on('pageerror', error => errors.push(error.message));
  page.on('console', message => { if (message.type() === 'error') errors.push(message.text()); });
  const button = name => page.getByRole('button', {name, exact: true});
  const click = name => button(name).click();
  const shot = async name => {
    if (!output) return;
    await page.screenshot({animations:'disabled', path: path.join(output, name + '.png'), fullPage:name !== 'dialog' && !name.startsWith('advanced-')});
  };
  const violations = [];
  async function audit(name) {
    await page.addScriptTag({path:require.resolve('axe-core/axe.min.js')});
    // Measure settled theme colors, not the first frame of a tab's color transition.
    await page.evaluate(() => Promise.allSettled(document.getAnimations()
      .filter(a => a instanceof CSSTransition && a.transitionProperty.endsWith('color'))
      .map(a => a.finished)));
    const issues = await page.evaluate(async () => (await axe.run({
      runOnly: {type:'tag', values:['wcag2a','wcag2aa','wcag21aa','wcag22aa']}
    })).violations.map(v=>[v.id,v.nodes.map(n=>[n.target,n.failureSummary])]));
    if (issues.length) violations.push([name,issues]);
  }
  const visit = async path => {
    await page.goto(url + path);
    await page.waitForFunction(() => document.querySelector('#find')?.getAttribute('data-ready') === 'true');
  };
  try {
    const full = !process.env.VELA_LOCALIZATION_ONLY && !process.env.VELA_NAVIGATION_ONLY && !process.env.VELA_PICKERS_ONLY && !process.env.VELA_VISUAL_ONLY && !process.env.VELA_ENTERPRISE_ONLY && !process.env.VELA_PRODUCTION_ONLY && !process.env.VELA_ADVANCED_ONLY && !process.env.VELA_COMMON_ONLY &&
                 !process.env.VELA_SITE_ONLY && !process.env.VELA_AGENT_ONLY && !process.env.VELA_AI_ONLY && !process.env.VELA_DATA_ONLY && !process.env.VELA_BLOCKS_ONLY;
    if (full) {
      await visit('/');
      await shot('home');
      await audit('light');
      await click('创建项目');
      const name = page.locator('#project-name');
      await page.getByText('请输入项目名称').waitFor();
      assert.equal(await name.getAttribute('aria-invalid'),'true');
      assert.equal(await name.getAttribute('aria-describedby'),'project-name-error');
      await name.fill('Vela');
      await page.locator('#project-template').selectOption({label:'Razor Class Library'});
      const toggle = page.getByRole('switch',{name:'私有项目'});
      await toggle.press('Space');
      assert.equal(await toggle.isChecked(),false);
      await click('创建项目');
      await page.locator('button[aria-busy=true]:disabled').waitFor();
      await page.getByText('已模拟创建 Vela · Razor Class Library · 公开').waitFor();
      console.log('Form validation, select, switch, submit and loading passed');

      await click('邀请成员');
      await page.locator('#invite-email:focus').waitFor();
      await shot('dialog');
      await audit('dialog');
      await page.keyboard.press('Escape');
      await page.locator('dialog[open]').waitFor({state:'detached'});
      await page.locator('.demo-Team button:focus').waitFor();
      await click('邀请成员');
      await page.locator('#invite-email').fill('bad');
      await click('发送邀请');
      await page.getByText('请输入有效的邮箱地址').waitFor();
      await page.locator('#invite-email').fill('alex@example.com');
      await click('发送邀请');
      await page.getByText('该成员已在团队中',{exact:false}).waitFor();
      await page.locator('#invite-email').fill('vela@example.com');
      await click('发送邀请');
      await page.getByText('vela@example.com',{exact:true}).waitFor();
      console.log('Dialog, focus return, errors and retry passed');

      await click('表单');
      await page.locator('.demo-Team').waitFor({state:'hidden'});
      assert.equal(await page.locator('.demo:visible').count(),3);
      await click('全部示例');
      await click('查看创建项目源码');
      await page.locator('dialog[open] pre').filter({hasText:'<VTextInput'}).waitFor();
      await page.keyboard.press('Escape');
      await page.locator('dialog[open]').waitFor({state:'detached'});
      await click('调整圆角');
      await page.locator('input[type=range]').fill('14');
      await click('完成');
      await click('紫色');
      await page.waitForFunction(()=>getComputedStyle(document.querySelector('.v-input')).borderRadius === '14px');
      await click('快速开始');
      await page.locator('dialog[open] code').first().waitFor();
      await page.keyboard.press('Escape');
      await page.locator('dialog[open]').waitFor({state:'detached'});
      await page.keyboard.press('Control+k');
      await page.getByLabel('组件名称').fill('VSwitch');
      await page.locator('.results a').first().click();
      await page.locator('article h1').filter({hasText:'VSwitch'}).waitFor();
      await page.evaluate(()=>sessionStorage.clear());
      await require('./guides.cjs')({page, visit, audit, shot});
      await visit('/design');
      assert.equal(await page.locator('.tokens .v-card').count(),2);
      await audit('tokens');
      console.log('Filters, source preview, theme controls, search and navigation passed');

      await page.evaluate(()=>sessionStorage.clear());
      await visit('/');
      await click('大号');
      await page.locator('.demo-Sizes .v-button[data-size=Large]').filter({hasText:'试试加载状态'}).waitFor();
      assert.equal(await page.locator('.demo-Sizes .stack').evaluate(el => getComputedStyle(el).display),'grid');
      const load = button('试试加载状态');
      const before = (await load.boundingBox()).width;
      await load.click();
      const spinner = page.locator('button[aria-busy=true]:disabled');
      await spinner.waitFor();
      assert.equal((await spinner.boundingBox()).width,before);
      await spinner.waitFor({state:'detached'});
      await click('切换明暗主题');
      await page.locator('html[data-vela-theme=dark]').waitFor();
      await page.waitForTimeout(200);
      await shot('dark');
      await audit('dark');
      await click('切换明暗主题');
      await page.locator('html[data-vela-theme=light]').waitFor();
      for (const width of [320,390,768,1024]) {
        await page.setViewportSize({width,height:844});
        const size = await page.evaluate(()=> document.documentElement.scrollWidth);
        assert.equal(size, width, 'Horizontal overflow at ' + width);
        if (width===390) await shot('mobile');
      }
      console.log('Light/dark and viewport checks passed');
    }
    if (full || process.env.VELA_ADVANCED_ONLY) await require("./advanced.cjs")({page,visit,audit,shot});
    if (full || process.env.VELA_COMMON_ONLY) await require("./common.cjs")({page,visit,audit,shot});
    if (full || process.env.VELA_DATA_ONLY) await require("./data.cjs")({page,visit,audit,shot});
    if (full || process.env.VELA_BLOCKS_ONLY) await require("./blocks.cjs")({page,visit,audit,shot});
    if (full || process.env.VELA_AI_ONLY) await require("./ai.cjs")({page,visit,audit,shot});
    if (full || process.env.VELA_AGENT_ONLY) await require("./agent.cjs")({page,visit,audit});
    if (full || process.env.VELA_PRODUCTION_ONLY) await require("./production.cjs")({page,visit,audit});
    if (full || process.env.VELA_ENTERPRISE_ONLY) await require("./enterprise.cjs")({page,visit,audit});
    if (full || process.env.VELA_SITE_ONLY) await require("./site.cjs")({page,visit,audit});
    if (full || process.env.VELA_VISUAL_ONLY) await require("./visual.cjs")({page,visit,audit});
    if (full || process.env.VELA_PICKERS_ONLY) await require("./pickers.cjs")({page,visit,audit});
    if (full || process.env.VELA_NAVIGATION_ONLY) await require("./navigation.cjs")({page,url,visit,audit,shot});
    if (full || process.env.VELA_LOCALIZATION_ONLY) await require("./localization.cjs")({page,visit,url,audit});
    assert.deepEqual(errors, []);
    assert.deepEqual(violations, []);
    console.log('No runtime errors or automated WCAG violations in checked views');
  } finally {
    if (errors.length || violations.length) console.error(JSON.stringify({errors,violations}));
    await browser.close();
  }
}
main().catch(error=>{ console.error(error.stack); process.exitCode=1; });
