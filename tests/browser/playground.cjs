// Iterate the exported guides so each playground deep link is checked against its compiled example.
const { chromium } = require('playwright');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

async function main() {
  const url = process.env.VELA_URL || 'http://127.0.0.1:5168';
  const dir = path.resolve(__dirname,'../../docs/components');
  const browser = await chromium.launch({executablePath:process.env.CHROME_PATH});
  const page = await browser.newPage({viewport:{width:1360,height:940}});
  const errors = [];
  page.on('pageerror', e => errors.push(e.message));
  page.on('console', message => {if (message.type()==='error') errors.push(message.text());});
  let total = 0;
  try {
    for (const guide of fs.readdirSync(dir).filter(x=>x.endsWith('.md'))) {
      const name = path.basename(guide,'.md');
      const text = fs.readFileSync(path.join(dir,guide),'utf8');
      const examples = [...text.matchAll(/\[查看 (\w+)\.razor\]/g)].map(match=>match[1]);
      assert.ok(examples.length >= 2,name);
      for (const example of examples) {
        await page.goto(url + '/playground?name='+name+'&example='+example);
        await page.locator('#find[data-ready=true]').waitFor({timeout:6000});
        const code = await page.locator('.play-work .snippet pre code').last().textContent();
        assert.equal(code,fs.readFileSync(path.resolve(dir,'../../samples/Vela.Docs/Blocks',example+'.razor'),'utf8'),example);
        assert.equal(await page.locator('.play-select select').last().inputValue(),example);
        await page.getByRole('button',{name:'窄屏',exact:true}).click();
        await page.locator('.play-canvas[data-narrow=true]').waitFor();
        const fit = await page.locator('.play-canvas').evaluate(el=>el.scrollWidth<=el.clientWidth + 1);
        if (!fit) errors.push(example+' overflows its narrow preview');
        total++;
      }
    }
    console.log('Checked '+total+' playground previews and their source files');
    assert.deepEqual(errors,[]);
  } finally { await browser.close(); }
}
main().catch(error=>{ console.error(error.stack); process.exitCode=1; });
