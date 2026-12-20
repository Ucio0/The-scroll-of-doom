// The Scroll of Doom: game logic.
'use strict';

const SAVE_KEY = 'scrollOfDoom.save.v1';
const $ = id => document.getElementById(id);

// ---------------------------------------------------------------- save

function defaultSave() {
  const upgrades = {};
  UPGRADES.forEach(u => { upgrades[u.id] = 0; });
  return {
    credits: 0,
    day: 1,
    introSeen: false,
    phone: 'brick',
    phones: ['brick'],
    platforms: ['taktak'],
    regions: [],
    upgrades,
    known: {},          // known[colleagueId][category] = 'like' | 'hate' | 'meh'
    stats: { memes: 0, bestRun: 0, totalEarned: 0 },
  };
}

function loadSave() {
  try {
    const raw = localStorage.getItem(SAVE_KEY);
    if (!raw) return defaultSave();
    const data = JSON.parse(raw);
    const base = defaultSave();
    return { ...base, ...data, upgrades: { ...base.upgrades, ...data.upgrades }, stats: { ...base.stats, ...data.stats } };
  } catch (e) {
    return defaultSave();
  }
}

function writeSave() {
  try { localStorage.setItem(SAVE_KEY, JSON.stringify(save)); } catch (e) { /* storage full or blocked */ }
}

let save = loadSave();

// ---------------------------------------------------------------- helpers

const rand = (a, b) => a + Math.random() * (b - a);
const pick = arr => arr[Math.floor(Math.random() * arr.length)];
const clamp = (v, a, b) => Math.max(a, Math.min(b, v));

function weightedPick(entries) {
  const total = entries.reduce((s, e) => s + e[1], 0);
  let r = Math.random() * total;
  for (const [key, w] of entries) { r -= w; if (r <= 0) return key; }
  return entries[entries.length - 1][0];
}

function fmt(n) {
  if (n < 10) return (Math.round(n * 10) / 10).toString();
  if (n < 1000) return Math.round(n).toString();
  const units = ['k', 'M', 'B', 'T'];
  let i = -1;
  while (n >= 1000 && i < units.length - 1) { n /= 1000; i++; }
  return n.toFixed(n < 10 ? 2 : 1) + units[i];
}

function escapeHtml(s) {
  return String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
}

const lvl = id => save.upgrades[id] || 0;
const currentPhone = () => PHONES.find(p => p.id === save.phone) || PHONES[0];
const slotCount = () => Math.min(6, 1 + lvl('screen') + currentPhone().slots);
const upgradeCost = (u, l) => Math.ceil(u.base * Math.pow(u.growth, l));

// ---------------------------------------------------------------- run state

let run = null;
let memeId = 0;

function newRun() {
  const phone = currentPhone();
  const batteryMax = phone.battery * (1 + 0.15 * lvl('battery'));
  run = {
    active: true,
    time: 0,
    battery: batteryMax,
    batteryMax,
    thumb: 0,
    eye: 0,
    effects: [],
    memes: [],
    selected: 0,        // which meme (0-based) gets sent to colleagues; keys 1..6 pick it
    runCredits: 0,
    memesSeen: 0,
    sent: 0,
    platform: save.platforms[save.platforms.length - 1],
    working: false,
    workProgress: 0,
    blinkUntil: 0,
    blinkStrength: 0,
    nextBlinkAt: 3,
    oldPhoneTimer: 0,
    cooldowns: {},
    replies: [],
    lastScroll: 0,
  };
  fillFeed();
}

// ---------------------------------------------------------------- memes

function rollCategory() {
  return weightedPick(Object.entries(CATEGORIES).map(([k, c]) => [k, c.weight]));
}

// chance that a category with uploaded memes shows one of them instead of a drawn meme
const USER_MEME_CHANCE = 0.35;

function makeMeme() {
  let cat, art, caption, region = null;

  // Regional memes mix in once unlocked
  for (const rid of save.regions) {
    const r = REGIONS[rid];
    if (Math.random() < r.chance) {
      region = rid;
      [cat, art, caption] = pick(r.memes);
      break;
    }
  }
  let file = null, fileKind = null;
  if (!region) {
    cat = rollCategory();
    // memes uploaded to memes/<category>/ (see tools/build-memes.js) mix in with the drawn ones
    const uploads = typeof USER_MEMES !== 'undefined' ? USER_MEMES[cat] : null;
    if (uploads && uploads.length && Math.random() < USER_MEME_CHANCE) {
      [file, caption, fileKind] = pick(uploads);
      art = null;
    } else {
      [art, caption] = pick(MEMES[cat]);
    }
  }

  let vibe = CATEGORIES[cat].vibe;
  if (vibe === 0) vibe = Math.random() < 0.5 ? 1 : -1;

  // Algorithm Training: chance to skip a bad meme entirely
  if (vibe < 0 && !region && Math.random() < lvl('filter') * 0.1) return makeMeme();

  const phone = currentPhone();
  let format = 'picture';
  if (!phone.gray) format = file ? fileKind : weightedPick([['picture', 45], ['gif', 30], ['video', 25]]);
  const duration = format === 'video' ? Math.round(rand(6, 16)) : 0;
  const baseNeed = format === 'video' ? duration * 0.25 : FORMATS[format].minView;

  const platform = PLATFORMS.find(p => p.id === run.platform);
  return {
    id: ++memeId,
    cat, vibe, art, caption, region, format, duration, baseNeed, file,
    template: file ? 'upload' : pickTemplate(format),
    watched: 0,
    platformName: platform.name,
    platformMult: platform.mult,
    el: null,
  };
}

function viewMult() {
  let m = viewTimeMult(lvl('thumbSpeed'));
  run.effects.forEach(e => { if (e.view) m *= e.view; });
  return m;
}

function needFor(m) { return m.baseNeed * viewMult(); }
function isReady(m) { return m.watched >= needFor(m); }

function creditMult() {
  let m = 1;
  run.effects.forEach(e => {
    if (e.credits) m *= e.credits;
    if (e.id === 'vibes') m *= 1 + 0.15 * e.stacks;
  });
  return m;
}

function memeValue(m) {
  const phone = currentPhone();
  const regionMult = m.region ? REGIONS[m.region].mult : 1;
  const vibeMult = m.vibe > 0 ? 1.5 : m.vibe === -1 ? 0.5 : 0.25;
  return 1 * (1 + 0.25 * lvl('efficiency')) * m.platformMult * phone.credit * regionMult * vibeMult * creditMult();
}

function fillFeed() {
  const n = slotCount();
  while (run.memes.length < n) run.memes.push(makeMeme());
  renderFeed(true);
}

// ---------------------------------------------------------------- effects

function addEffect(def) {
  const existing = run.effects.find(e => e.id === def.id);
  if (existing) {
    existing.left = def.dur;
    existing.stacks = Math.min((existing.stacks || 1) + 1, def.maxStacks || 1);
    return;
  }
  run.effects.push({ ...def, left: def.dur, stacks: 1 });
}

function applyVibe(m) {
  const cat = CATEGORIES[m.cat];
  if (m.vibe > 0) {
    addEffect({ id: 'vibes', name: 'Good vibes', icon: '😎', dur: 12, maxStacks: 4 });
    return;
  }
  const eff = cat.effect || { id: 'meh', name: 'Meh', icon: '😐', dur: 6, view: 1.1 };
  const scale = m.vibe === -2 ? 1.5 : 1;
  addEffect({ ...eff, dur: eff.dur * scale });
  if (eff.eye) run.eye = clamp(run.eye + eff.eye, 0, 100);
  if (eff.thumb) run.thumb = clamp(run.thumb + eff.thumb, 0, 100);
  if (m.cat === 'motivational') log(pick(['You briefly consider going to the gym. Disgusting.', 'You almost opened a spreadsheet voluntarily.', 'A thought about "your goals" crosses your mind. Ew.']));
  else log(`${eff.icon} ${cat.name} meme: ${eff.name}.`);
}

// ---------------------------------------------------------------- scrolling

function tryScroll() {
  if (!run || !run.active || run.working) return;
  const now = performance.now();
  if (now - run.lastScroll < 180) return;
  run.lastScroll = now;

  const notReady = run.memes.filter(m => !isReady(m));
  if (notReady.length) {
    const feed = $('feed');
    feed.classList.remove('shake'); void feed.offsetWidth; feed.classList.add('shake');
    const v = notReady.find(m => m.format === 'video');
    $('hint').textContent = v ? 'Watch at least 25% of the video first!' : 'Hey! You didn\'t even look at it yet.';
    Sound.play('deny');
    return;
  }

  let earned = 0;
  run.memes.forEach(m => {
    const val = memeValue(m);
    earned += val;
    applyVibe(m);
    floatText((m.vibe > 0 ? '+' : '') + fmt(val), m.vibe > 0 ? 'good' : 'bad', m.el);
  });
  gainCredits(earned);
  Sound.play('scroll');
  Sound.play('coin');
  if (run.memes.some(m => m.vibe < 0)) Sound.play('bad'); else Sound.play('good');
  run.memesSeen += run.memes.length;
  save.stats.memes += run.memes.length;

  // thumb pain
  let pain = 7 * Math.pow(0.85, lvl('stretch')) * (1 + 0.2 * (run.memes.length - 1));
  if (run.effects.some(e => e.id === 'boss')) pain *= 2;
  run.thumb = clamp(run.thumb + pain, 0, 100);

  run.memes = [];
  fillFeed();
  $('hint').textContent = '';

  if (run.thumb >= 100) startWork();
}

function gainCredits(n) {
  save.credits += n;
  save.stats.totalEarned += n;
  run.runCredits += n;
}

// ---------------------------------------------------------------- colleagues

function sendToColleague(cid) {
  if (!run || !run.active || run.working) return;
  if ((run.cooldowns[cid] || 0) > 0) return;
  run.selected = clamp(run.selected, 0, run.memes.length - 1);
  const idx = run.selected;
  const m = run.memes[idx];
  if (!m || !isReady(m)) {
    toast(run.memes.length > 1 ? `Watch meme ${idx + 1} first, then send it (or press 1–${run.memes.length} to pick another).` : 'Watch a meme first, then send it.');
    return;
  }

  const col = COLLEAGUES.find(c => c.id === cid);
  const known = save.known[cid] || (save.known[cid] = {});
  const base = memeValue({ ...m, vibe: 1 }); // reaction value doesn't care about your mood
  run.cooldowns[cid] = 20;
  run.sent++;

  if (col.likes.includes(m.cat)) {
    known[m.cat] = 'like';
    const gain = base * 3;
    gainCredits(gain);
    Sound.play('send'); Sound.play('loved');
    toast(`${col.face} ${col.name} loved it! +${fmt(gain)}`, 'good');
    log(`${col.name} 😂 loved your ${CATEGORIES[m.cat].name} meme.`);
    run.replies.push({ at: run.time + rand(5, 12), col, value: base * 4 });
  } else if (col.hates.includes(m.cat)) {
    known[m.cat] = 'hate';
    Sound.play('send'); Sound.play('boss');
    toast(`${col.face} ${col.name} hated it and called the boss!`, 'bad');
    log(`${col.name} 😡 reported you to the boss.`);
    addEffect({ id: 'boss', name: 'Boss is watching (half credits, double thumb pain)', icon: '👔', dur: 15, credits: 0.5 });
  } else {
    known[m.cat] = 'meh';
    gainCredits(base * 0.5);
    Sound.play('send'); Sound.play('coin');
    toast(`${col.face} ${col.name}: "lol ok" +${fmt(base * 0.5)}`);
  }

  // a fresh meme takes the sent one's place, so the other memes keep their slots (and number keys)
  run.memes[idx] = makeMeme();
  run.memesSeen++;
  renderFeed();
  renderColleagues();
}

function selectMeme(i) {
  if (!run || !run.active || run.working || i < 0 || i >= run.memes.length) return;
  if (run.selected === i) return;
  run.selected = i;
  Sound.play('click');
  renderSelection();
}

function renderSelection() {
  run.memes.forEach((m, i) => { if (m.el) m.el.classList.toggle('selected', run.memes.length > 1 && i === run.selected); });
}

// ---------------------------------------------------------------- real work break

function startWork() {
  Sound.play('thump'); Sound.play('workStart');
  run.working = true;
  run.workProgress = 0;
  const sheet = $('sheet');
  sheet.innerHTML = '';
  for (let i = 0; i < 24; i++) {
    const c = document.createElement('div');
    c.className = 'cell';
    c.addEventListener('click', () => {
      if (c.classList.contains('done') || !run.working) return;
      Sound.play('cell');
      c.classList.add('done');
      c.textContent = pick(['42', '=SUM', '#REF!', '1,337', 'TBD', '???', '0.00', 'Q3']);
      run.workProgress += 1 / 14;
    });
    sheet.appendChild(c);
  }
  $('work-overlay').classList.remove('hidden');
  log('😩 Thumb gave up. Doing real work...');
}

function endWork() {
  Sound.play('workDone');
  run.working = false;
  run.thumb = 15;
  run.eye = Math.max(0, run.eye - 40);
  $('work-overlay').classList.add('hidden');
  log('Work done. Back to the scroll.');
}

// ---------------------------------------------------------------- main loop

function tick(dt) {
  if (!run || !run.active) return;
  run.time += dt;

  const slots = run.memes.length;
  const drain = run.working ? 0.3 : 1 + 0.12 * (slots - 1);
  run.battery -= dt * drain;

  if (run.working) {
    run.workProgress += dt / 16;
    run.thumb = Math.max(0, run.thumb - 6 * dt);
    if (run.workProgress >= 1) endWork();
  } else {
    // eyes
    run.eye = clamp(run.eye + dt * 0.55 * (1 + 0.35 * (slots - 1)) * Math.pow(0.82, lvl('eyedrops')), 0, 100);
    run.thumb = Math.max(0, run.thumb - dt * 1.2);

    // blinking: eyes closed pause the watch timer
    const blinking = run.time < run.blinkUntil;
    if (!blinking && run.eye > 45 && run.time >= run.nextBlinkAt) {
      const severity = (run.eye - 45) / 55;
      run.blinkUntil = run.time + 0.25 + severity * 0.9;
      run.blinkStrength = 30 + severity * 20;
      Sound.play('blink');
      run.nextBlinkAt = run.blinkUntil + rand(1.2, 5) * (1.2 - severity);
    }
    const eyesClosed = run.time < run.blinkUntil;
    if (!eyesClosed) run.memes.forEach(m => { m.watched += dt; });
  }

  // effects
  run.effects.forEach(e => { e.left -= dt; });
  run.effects = run.effects.filter(e => e.left > 0);
  Object.keys(run.cooldowns).forEach(k => { run.cooldowns[k] = Math.max(0, run.cooldowns[k] - dt); });

  // replies from colleagues
  run.replies = run.replies.filter(r => {
    if (run.time < r.at) return true;
    gainCredits(r.value);
    Sound.play('reply');
    toast(`${r.col.face} ${r.col.name} sent you a meme back! +${fmt(r.value)}`, 'good');
    return false;
  });

  // old phone auto-scroller
  if (lvl('oldPhone') > 0) {
    run.oldPhoneTimer += dt;
    const interval = oldPhoneInterval(lvl('oldPhone'));
    if (run.oldPhoneTimer >= interval) {
      run.oldPhoneTimer -= interval;
      const m = makeMeme();
      const val = memeValue({ ...m, vibe: 1 }) * 0.4;
      gainCredits(val);
      save.stats.memes++;
      $('old-phone-screen').innerHTML = `<div class="old-meme">${m.file ? uploadMedia(m, true) : artSvg(m.art, m.id)}</div><div class="small">+${fmt(val)}</div>`;
    }
  }

  if (!run.warned && run.battery / run.batteryMax < 0.2) { run.warned = true; Sound.play('lowBattery'); toast('🪫 Battery low!', 'bad'); }
  if (run.battery <= 0) endRun();
}

let lastFrame = performance.now();
let renderAcc = 0;
function frame(now) {
  const dt = Math.min(0.1, (now - lastFrame) / 1000);
  lastFrame = now;
  tick(dt);
  Runner.update(dt);
  render();
  renderAcc += dt;
  if (renderAcc > 0.5) { renderAcc = 0; renderSlow(); }
  requestAnimationFrame(frame);
}

// ---------------------------------------------------------------- rendering

function renderFeed() {
  const feed = $('feed');
  const phone = currentPhone();
  const n = run.memes.length;
  feed.className = `slots-${n}`;
  // split screen: a bigger phone with the memes side by side instead of squashed on top of each other
  $('phone').className = n > 1 ? `phone wide-${n}` : 'phone';
  $('layout').classList.toggle('wide', n > 1);
  run.selected = clamp(run.selected, 0, n - 1);
  $('screen').classList.toggle('gray', phone.gray);
  feed.innerHTML = '';
  run.memes.forEach((m, i) => {
    const cat = CATEGORIES[m.cat];
    const fmtDef = FORMATS[m.format];
    const el = document.createElement('div');
    el.className = `meme fmt-${m.format} tpl-${m.template}`;
    el.style.setProperty('--cat', cat.color);
    const regionTag = m.region ? `<span class="region">${REGIONS[m.region].icon}</span>` : '';
    el.innerHTML = `
      <div class="meme-head">
        ${n > 1 ? `<span class="key" title="Press ${i + 1} to select this meme">${i + 1}</span>` : ''}
        <span class="plat">@${escapeHtml(m.platformName.toLowerCase())}</span>
        ${regionTag}
        <span class="chip">${escapeHtml(cat.name)}</span>
        <span class="fmt">${fmtDef.icon}${m.format === 'video' ? ' 0:' + String(m.duration).padStart(2, '0') : ''}</span>
      </div>
      <div class="meme-body">${renderMemeBody(m)}</div>
      <div class="meme-progress">${m.format === 'video' ? '<div class="mark"></div>' : ''}<div class="fill"></div></div>`;
    m.el = el;
    m.fillEl = el.querySelector('.meme-progress .fill');
    feed.appendChild(el);
  });
  renderSelection();
  feed.classList.remove('enter'); void feed.offsetWidth; feed.classList.add('enter');
}

function render() {
  if (!run) return;
  // meme watch progress
  run.memes.forEach(m => {
    if (!m.fillEl) return;
    const ready = isReady(m);
    if (m.format === 'video') {
      const pct = Math.min(100, (m.watched / m.duration) * 100);
      m.fillEl.style.width = pct + '%';
      m.el.querySelector('.mark').style.left = Math.min(100, (needFor(m) / m.duration) * 100) + '%';
    } else {
      m.fillEl.style.width = Math.min(100, (m.watched / needFor(m)) * 100) + '%';
    }
    m.el.classList.toggle('ready', ready);
  });

  // blink bars
  const eyesClosed = run.active && !run.working && run.time < run.blinkUntil;
  const constant = run.eye > 85 ? 12 : 0;
  const h = eyesClosed ? run.blinkStrength : constant;
  $('blink-top').style.height = h + '%';
  $('blink-bottom').style.height = h + '%';

  $('boss-peek').classList.toggle('hidden', !run.effects.some(e => e.id === 'boss'));

  // meters
  const bpct = Math.max(0, run.battery / run.batteryMax * 100);
  $('battery-bar').style.width = bpct + '%';
  $('battery-bar').classList.toggle('low', bpct < 20);
  $('battery-text').textContent = Math.ceil(bpct) + '%';
  $('thumb-bar').style.width = run.thumb + '%';
  $('thumb-text').textContent = Math.round(run.thumb) + '%';
  $('eye-bar').style.width = run.eye + '%';
  $('eye-text').textContent = Math.round(run.eye) + '%';
  $('work-bar').style.width = Math.min(100, run.workProgress * 100) + '%';

  $('credits').textContent = fmt(save.credits);
  $('run-credits').textContent = fmt(run.runCredits);
  const mins = 8 * 60 + Math.floor(run.time * 2);
  $('work-clock').textContent = `${Math.floor(mins / 60) % 24}:${String(mins % 60).padStart(2, '0')}`;
}

function renderSlow() {
  if (!run) return;
  // effects list
  const ul = $('effects');
  if (!run.effects.length) ul.innerHTML = '<li class="muted">None. Pure brainrot.</li>';
  else ul.innerHTML = run.effects.map(e =>
    `<li class="${e.id === 'vibes' ? 'buff' : 'debuff'}">${e.icon} ${escapeHtml(e.name)}${e.stacks > 1 ? ' ×' + e.stacks : ''} <span class="muted">${Math.ceil(e.left)}s</span></li>`).join('');
  renderColleagues();
  writeSave();
}

function renderColleagues() {
  const box = $('colleagues');
  const html = COLLEAGUES.map(c => {
    const known = save.known[c.id] || {};
    const chips = Object.entries(known).map(([cat, r]) =>
      `<span class="known ${r}">${r === 'like' ? '❤️' : r === 'hate' ? '🚫' : '😐'} ${escapeHtml(CATEGORIES[cat].name)}</span>`).join('');
    const cd = run ? Math.ceil(run.cooldowns[c.id] || 0) : 0;
    return `<div class="colleague">
      <div class="col-face">${c.face}</div>
      <div class="col-body">
        <div><b>${escapeHtml(c.name)}</b> <span class="muted small">${escapeHtml(c.role)}</span></div>
        <div class="small muted">${escapeHtml(c.bio)}</div>
        <div class="known-list">${chips}</div>
      </div>
      <button class="send" data-col="${c.id}" ${cd > 0 ? 'disabled' : ''}>${cd > 0 ? cd + 's' : '📤 Send'}</button>
    </div>`;
  }).join('');
  // only touch the DOM when something changed, so clicks aren't lost mid-press
  if (box.dataset.html !== html) { box.innerHTML = html; box.dataset.html = html; }
}

function renderTabs() {
  $('app-tabs').innerHTML = save.platforms.map(pid => {
    const p = PLATFORMS.find(x => x.id === pid);
    return `<button class="tab ${run && run.platform === pid ? 'active' : ''}" data-plat="${pid}" style="--pc:${p.color}">${escapeHtml(p.name)}</button>`;
  }).join('');
  $('phone-name').textContent = currentPhone().name;
  $('old-phone-box').classList.toggle('hidden', lvl('oldPhone') === 0);
  $('old-phone-rate').textContent = lvl('oldPhone') ? `1 meme every ${oldPhoneInterval(lvl('oldPhone')).toFixed(1)}s` : '';
  $('day').textContent = save.day;
}

// ---------------------------------------------------------------- feedback

function log(text) {
  const ul = $('log');
  const li = document.createElement('li');
  li.textContent = text;
  ul.prepend(li);
  while (ul.children.length > 6) ul.lastChild.remove();
}

function toast(text, kind = '') {
  const t = document.createElement('div');
  t.className = 'toast ' + kind;
  t.textContent = text;
  $('toast-layer').appendChild(t);
  setTimeout(() => t.remove(), 2600);
}

function floatText(text, kind, anchor) {
  const t = document.createElement('div');
  t.className = 'float ' + kind;
  t.textContent = text;
  const r = (anchor && anchor.isConnected ? anchor : $('screen')).getBoundingClientRect();
  t.style.left = (r.left + r.width / 2) + 'px';
  t.style.top = (r.top + r.height / 3) + 'px';
  document.body.appendChild(t);
  setTimeout(() => t.remove(), 1000);
}

// ---------------------------------------------------------------- run end + shop

// "Clock out early": bored of memes, end the work day right now. You keep everything earned so far,
// colleagues who still owe you a meme reply send it before you leave, and the rest of the battery is unused.
function endDayEarly() {
  if (!run || !run.active) return;
  run.replies.forEach(r => gainCredits(r.value));
  run.replies = [];
  endRun(true);
}

function endRun(early = false) {
  if (early) Sound.play('workDone'); else Sound.play('dead');
  run.active = false;
  run.working = false;
  $('work-overlay').classList.add('hidden');
  const best = run.runCredits > save.stats.bestRun;
  if (best) save.stats.bestRun = run.runCredits;
  const left = Math.max(0, Math.ceil(run.battery / run.batteryMax * 100));
  $('runover-title').textContent = early ? '🏃 You clocked out early.' : '🪫 Your phone died.';
  $('run-summary').innerHTML = `
    <p>Day ${save.day} is over. ${early
      ? `Bored of memes, you left at ${$('work-clock').textContent} with ${left}% battery left.`
      : `You "worked" until ${$('work-clock').textContent}.`}</p>
    <ul class="summary">
      <li>🖼️ Memes seen: <b>${run.memesSeen}</b></li>
      <li>📤 Memes sent: <b>${run.sent}</b></li>
      <li>💰 Credits earned: <b>${fmt(run.runCredits)}</b> ${best ? '<span class="good">New best!</span>' : ''}</li>
    </ul>`;
  save.day++;
  writeSave();
  $('runover-overlay').classList.remove('hidden');
}

function openShop() {
  Sound.play('pageOpen');
  $('runover-overlay').classList.add('hidden');
  $('shop-overlay').classList.remove('hidden');
  renderShop();
}

function shopItem({ icon, name, desc, cost, state, action, key }) {
  // state: 'buy' | 'owned' | 'equipped' | 'equip' | 'max'
  let btn;
  if (state === 'buy') btn = `<button data-action="${action}" data-key="${key}" ${save.credits < cost ? 'disabled' : ''}>💰 ${fmt(cost)}</button>`;
  else if (state === 'equip') btn = `<button data-action="equip" data-key="${key}" class="ghost">Equip</button>`;
  else if (state === 'equipped') btn = `<span class="tag">Equipped</span>`;
  else if (state === 'max') btn = `<span class="tag">Max</span>`;
  else btn = `<span class="tag">Owned</span>`;
  return `<div class="item"><div class="item-icon">${icon}</div><div class="item-body"><b>${escapeHtml(name)}</b><div class="small muted">${escapeHtml(desc)}</div></div>${btn}</div>`;
}

function renderShop() {
  $('shop-credits').textContent = fmt(save.credits);
  $('next-day').textContent = save.day;

  const upgrades = UPGRADES.map(u => {
    const l = lvl(u.id);
    const max = l >= u.max;
    return shopItem({
      icon: u.icon, name: `${u.name} (lvl ${l})`,
      desc: max ? u.desc(l) : `Next: ${u.desc(l + 1)}`,
      cost: upgradeCost(u, l), state: max ? 'max' : 'buy', action: 'upgrade', key: u.id,
    });
  }).join('');

  const phones = PHONES.map(p => {
    const owned = save.phones.includes(p.id);
    const state = save.phone === p.id ? 'equipped' : owned ? 'equip' : 'buy';
    const extra = `${p.battery}s battery${p.slots ? `, +${p.slots} screen` : ''}${p.gray ? ', grayscale' : ''}. `;
    return shopItem({ icon: p.icon, name: p.name, desc: extra + p.desc, cost: p.cost, state, action: 'phone', key: p.id });
  }).join('');

  const platforms = PLATFORMS.map(p => shopItem({
    icon: '📲', name: p.name, desc: `×${p.mult} credits per meme.`, cost: p.cost,
    state: save.platforms.includes(p.id) ? 'owned' : 'buy', action: 'platform', key: p.id,
  })).join('');

  const regions = Object.entries(REGIONS).map(([id, r]) => shopItem({
    icon: r.icon, name: r.name, desc: `Mixed into your feed. ×${r.mult} credits each.`, cost: r.cost,
    state: save.regions.includes(id) ? 'owned' : 'buy', action: 'region', key: id,
  })).join('');

  $('shop').innerHTML = `
    <div class="shop-col"><h3>Upgrades</h3>${upgrades}</div>
    <div class="shop-col">
      <h3>Phones</h3>${phones}
      <h3>Platforms</h3>${platforms}
      <h3>Meme regions</h3>${regions}
    </div>`;
}

function buy(action, key) {
  let cost = 0;
  if (action === 'upgrade') {
    const u = UPGRADES.find(x => x.id === key);
    if (lvl(key) >= u.max) return;
    cost = upgradeCost(u, lvl(key));
    if (save.credits < cost) return;
    save.upgrades[key]++;
  } else if (action === 'phone') {
    const p = PHONES.find(x => x.id === key);
    cost = p.cost;
    if (save.credits < cost) return;
    save.phones.push(key);
    save.phone = key;
  } else if (action === 'platform') {
    cost = PLATFORMS.find(x => x.id === key).cost;
    if (save.credits < cost) return;
    save.platforms.push(key);
  } else if (action === 'region') {
    cost = REGIONS[key].cost;
    if (save.credits < cost) return;
    save.regions.push(key);
  } else if (action === 'equip') {
    save.phone = key;
  }
  save.credits -= cost;
  if (action !== 'equip') Sound.play('buy'); else Sound.play('click');
  writeSave();
  renderShop();
}

function startDay() {
  Sound.play('phoneOn');
  $('shop-overlay').classList.add('hidden');
  $('log').innerHTML = '';
  newRun();
  renderTabs();
  renderColleagues();
  log(`Day ${save.day}. 8:00 AM. Phone out.`);
}

// ---------------------------------------------------------------- intro

function playIntro(done) {
  const intro = $('intro');
  intro.classList.remove('hidden');
  const scenes = ['scene-walk', 'scene-sit', 'scene-phone'];
  const times = [0, 4200, 8400, 12800];
  const timers = [];
  let finished = false;
  const finish = () => {
    if (finished) return;
    finished = true;
    timers.forEach(clearTimeout);
    intro.classList.add('fade-out');
    setTimeout(() => { intro.classList.add('hidden'); done(); }, 600);
  };
  [200, 600, 1000, 1400, 1800, 2200, 2600, 3000, 3400].forEach(t => timers.push(setTimeout(() => Sound.play('footstep'), t)));
  timers.push(setTimeout(() => Sound.play('chair'), 4600));
  timers.push(setTimeout(() => Sound.play('phoneOn'), 10600));
  scenes.forEach((id, i) => {
    timers.push(setTimeout(() => {
      scenes.forEach(s => $(s).classList.toggle('active', s === id));
    }, times[i]));
  });
  timers.push(setTimeout(finish, times[3]));
  $('skip-intro').addEventListener('click', finish);
}

// ---------------------------------------------------------------- input

function bindInput() {
  $('scroll-btn').addEventListener('click', tryScroll);
  $('end-day-btn').addEventListener('click', endDayEarly);
  $('feed').addEventListener('click', e => {
    const el = e.target.closest('.meme');
    if (el && run) selectMeme(run.memes.findIndex(m => m.el === el));
  });

  let wheelAcc = 0;
  $('phone').addEventListener('wheel', e => {
    e.preventDefault();
    wheelAcc += e.deltaY;
    if (wheelAcc > 60) { wheelAcc = 0; tryScroll(); }
    if (wheelAcc < 0) wheelAcc = 0;
  }, { passive: false });

  let startY = null;
  const screen = $('screen');
  screen.addEventListener('pointerdown', e => { startY = e.clientY; });
  screen.addEventListener('pointerup', e => {
    if (startY !== null && startY - e.clientY > 40) tryScroll();
    startY = null;
  });

  document.addEventListener('keydown', e => {
    // 1..6 (top row or numpad): pick which meme is selected for sending
    const digit = /^(?:Digit|Numpad)([1-9])$/.exec(e.code);
    if (digit && $('shop-overlay').classList.contains('hidden')) { selectMeme(+digit[1] - 1); return; }
    if (e.code === 'Space' || e.code === 'ArrowDown' || e.code === 'KeyS') {
      if (!$('shop-overlay').classList.contains('hidden')) return;
      e.preventDefault();
      tryScroll();
    }
  });

  $('colleagues').addEventListener('click', e => {
    const b = e.target.closest('button.send');
    if (b) sendToColleague(b.dataset.col);
  });

  $('app-tabs').addEventListener('click', e => {
    const b = e.target.closest('button.tab');
    if (!b || !run || !run.active) return;
    run.platform = b.dataset.plat;
    renderTabs();
    log(`Switched to ${PLATFORMS.find(p => p.id === run.platform).name}.`);
  });

  // settings
  const sliders = [['master', 'vol-master'], ['sfx', 'vol-sfx'], ['music', 'vol-music'], ['ambient', 'vol-ambient']];
  sliders.forEach(([kind, id]) => {
    const input = $(id), out = $(id + '-v');
    input.value = Sound.vol[kind]; out.textContent = Sound.vol[kind];
    input.addEventListener('input', () => {
      Sound.set(kind, +input.value); out.textContent = input.value;
      Sound.ensure(); Sound.startMusic(); Sound.startAmbient();
    });
    input.addEventListener('change', () => { if (kind === 'sfx' || kind === 'master') Sound.play('coin'); });
  });
  $('settings-btn').addEventListener('click', () => { Sound.play('click'); $('settings-overlay').classList.remove('hidden'); });
  $('settings-close').addEventListener('click', () => $('settings-overlay').classList.add('hidden'));
  $('settings-overlay').addEventListener('click', e => { if (e.target.id === 'settings-overlay') $('settings-overlay').classList.add('hidden'); });
  $('mute-all').addEventListener('click', () => {
    sliders.forEach(([kind, id]) => { if (kind === 'master') { Sound.set('master', 0); $(id).value = 0; $(id + '-v').textContent = 0; } });
  });

  $('to-shop').addEventListener('click', openShop);
  $('start-run').addEventListener('click', startDay);
  $('shop').addEventListener('click', e => {
    const b = e.target.closest('button[data-action]');
    if (b) buy(b.dataset.action, b.dataset.key);
  });
  $('reset-save').addEventListener('click', () => {
    if (!confirm('Delete all progress and start over?')) return;
    localStorage.removeItem(SAVE_KEY);
    location.reload();
  });
}

// ---------------------------------------------------------------- boot

function boot() {
  bindInput();
  Runner.init();
  const begin = () => {
    $('app').classList.remove('hidden');
    startDay();
  };
  if (!save.introSeen) {
    save.introSeen = true;
    writeSave();
    playIntro(begin);
  } else {
    begin();
  }
  requestAnimationFrame(frame);
}

boot();
