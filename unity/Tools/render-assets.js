// Renders the images the Unity port needs, with the pre-installed Playwright + Chromium:
//  - every drawn meme scene from js/art.js -> Assets/ScrollOfDoom/Resources/SodArt/<key>.bytes (400x300 PNG)
//  - every emoji used in the C# scripts    -> Assets/ScrollOfDoom/Resources/SodEmoji/<codepoints>.bytes (72x72 PNG)
// The PNGs are stored as .bytes so Unity loads them as raw data (readable, no import settings needed).
// Usage (from the repo root): node unity/Tools/render-assets.js
'use strict';
const fs = require('fs');
const os = require('os');
const path = require('path');
const { execFileSync } = require('child_process');
const { chromium } = require('playwright');

const unity = path.resolve(__dirname, '..');
const res = path.join(unity, 'Assets', 'ScrollOfDoom', 'Resources');
const tmp = path.join(os.tmpdir(), 'sod-web-data.json');
execFileSync(process.execPath, [path.join(__dirname, 'export-web-data.js'), tmp]);
const data = JSON.parse(fs.readFileSync(tmp, 'utf8'));

function walk(dir) {
  return fs.readdirSync(dir, { withFileTypes: true }).flatMap(d => d.isDirectory() ? walk(path.join(dir, d.name)) : [path.join(dir, d.name)]);
}
const EMOJI = /(?:\p{Regional_Indicator}\p{Regional_Indicator}|\p{Extended_Pictographic}\uFE0F?(?:\u200D\p{Extended_Pictographic}\uFE0F?)*)/gu;
const emoji = new Set();
for (const f of walk(path.join(unity, 'Assets', 'ScrollOfDoom', 'Scripts')).filter(f => f.endsWith('.cs')))
  for (const m of fs.readFileSync(f, 'utf8').matchAll(EMOJI)) emoji.add(m[0]);
const key = e => [...e].map(c => c.codePointAt(0)).filter(cp => cp !== 0xfe0f).map(cp => cp.toString(16)).join('_');

(async () => {
  const browser = await chromium.launch();
  const artDir = path.join(res, 'SodArt');
  fs.mkdirSync(artDir, { recursive: true });
  const page = await browser.newPage({ viewport: { width: 400, height: 300 } });
  for (const [k, svg] of Object.entries(data.scenes)) {
    await page.setContent(`<html><body style="margin:0;background:#000">${svg.replace('<svg ', '<svg width="400" height="300" ')}</body></html>`);
    fs.writeFileSync(path.join(artDir, k + '.bytes'), await page.screenshot({ clip: { x: 0, y: 0, width: 400, height: 300 } }));
  }
  const emojiDir = path.join(res, 'SodEmoji');
  fs.mkdirSync(emojiDir, { recursive: true });
  const ep = await browser.newPage({ viewport: { width: 72, height: 72 } });
  for (const e of emoji) {
    await ep.setContent(`<html><body style="margin:0;background:transparent"><div style="width:72px;height:72px;display:flex;align-items:center;justify-content:center;font:62px/1 'Noto Color Emoji','Apple Color Emoji','Segoe UI Emoji'">${e}</div></body></html>`);
    fs.writeFileSync(path.join(emojiDir, key(e) + '.bytes'), await ep.screenshot({ omitBackground: true }));
  }
  await browser.close();
  console.log(`rendered ${Object.keys(data.scenes).length} scenes and ${emoji.size} emoji`);
})();
