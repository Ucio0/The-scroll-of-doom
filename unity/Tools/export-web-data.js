// Exports the web game's content (memes, art scenes, data) for the Unity port.
// Usage: node unity/Tools/export-web-data.js <out.json>   (run from the repo root)
'use strict';
const fs = require('fs');
const vm = require('vm');
const path = require('path');
const root = path.resolve(__dirname, '..', '..');
const ctx = { console, Math };
vm.createContext(ctx);
for (const f of ['js/data.js', 'js/art.js']) {
  // top-level const/let are not put on the context, so turn them into var
  const src = fs.readFileSync(path.join(root, f), 'utf8').replace(/^(const|let) /gm, 'var ');
  vm.runInContext(src, ctx, { filename: f });
}
const scenes = {};
for (const key of Object.keys(ctx.SCENES)) {
  if (key === 'desk_person') {
    ctx.ART_MOODS.forEach((m, i) => { scenes['desk_person_' + i] = ctx.artSvg('desk_person', i); });
  } else scenes[key] = ctx.artSvg(key, 0);
}
const out = {
  categories: ctx.CATEGORIES, memes: ctx.MEMES, regions: ctx.REGIONS, formats: ctx.FORMATS,
  phones: ctx.PHONES, platforms: ctx.PLATFORMS, colleagues: ctx.COLLEAGUES,
  upgrades: ctx.UPGRADES.map(u => ({ ...u, desc: undefined })),
  names: ctx.NAMES, faces: ctx.FACES, formatsByKind: ctx.FORMATS_BY_KIND, artMoods: ctx.ART_MOODS,
  scenes,
};
fs.writeFileSync(process.argv[2] || 'web-data.json', JSON.stringify(out, null, 1));
console.log('scenes:', Object.keys(scenes).length);
