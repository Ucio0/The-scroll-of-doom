// Coin runner strip at the bottom of the screen. Always moving; A / D (or ← / →) switch lanes.
// Coins collected during a work day are added to your credits.
'use strict';

const Runner = (() => {
  const LANES = 5, H = 96;
  let cv, cx, w = 0, dpr = 1;
  let lane = 2, x = 2;           // target lane, drawn lane position (smoothed)
  let dist = 0, spawnIn = 0.6, coins = [], pops = [], streak = 0, total = 0;

  function init() {
    const bar = document.createElement('div');
    bar.id = 'runner';
    bar.innerHTML = '<canvas></canvas><div class="rn-hud"><b>A</b> ◀ ▶ <b>D</b> &nbsp;collect coins &nbsp;·&nbsp; 🪙 <span id="rn-total">0</span></div>';
    document.body.appendChild(bar);
    cv = bar.querySelector('canvas');
    cx = cv.getContext('2d');
    resize();
    window.addEventListener('resize', resize);
    document.addEventListener('keydown', e => {
      if (e.target.closest && e.target.closest('input, textarea')) return;
      if (e.code === 'KeyA' || e.code === 'ArrowLeft') { lane = Math.max(0, lane - 1); e.preventDefault(); }
      if (e.code === 'KeyD' || e.code === 'ArrowRight') { lane = Math.min(LANES - 1, lane + 1); e.preventDefault(); }
    });
  }

  function resize() {
    dpr = window.devicePixelRatio || 1;
    w = cv.clientWidth || window.innerWidth;
    cv.width = Math.round(w * dpr); cv.height = Math.round(H * dpr);
  }

  // Track geometry: lanes are vertical rails in the middle of the strip, the world scrolls downwards.
  const trackW = () => Math.min(w - 40, 560);
  const laneX = l => (w - trackW()) / 2 + trackW() * (l + 0.5) / LANES;
  const playerY = () => H - 24;

  function coinValue() {
    if (typeof run === 'undefined' || !run) return 0;
    const plat = PLATFORMS.find(p => p.id === run.platform) || PLATFORMS[0];
    return 0.2 * (1 + 0.25 * lvl('efficiency')) * plat.mult * (1 + Math.min(streak, 20) * 0.05);
  }

  function update(dt) {
    if (!cx) return;
    const playing = typeof run !== 'undefined' && run && run.active;
    const speed = 70 + Math.min(60, dist / 200);
    dist += dt * speed;
    x += (lane - x) * Math.min(1, dt * 14);

    if (playing) {
      spawnIn -= dt;
      if (spawnIn <= 0) {
        // coins come in short lines on one lane, sometimes switching lanes
        const l = Math.floor(Math.random() * LANES), n = 2 + Math.floor(Math.random() * 4);
        for (let i = 0; i < n; i++) coins.push({ l, y: -10 - i * 22 });
        spawnIn = 0.9 + Math.random() * 1.2;
      }
    }
    const py = playerY();
    coins.forEach(c => { c.y += dt * speed; });
    coins = coins.filter(c => {
      if (!c.got && Math.abs(c.y - py) < 12 && Math.abs(c.l - x) < 0.45) {
        c.got = true;
        streak++;
        const v = coinValue();
        if (playing && v > 0) { gainCredits(v); total += v; }
        pops.push({ x: laneX(c.l), y: py - 18, t: 0, v });
        Sound.play('coin');
        return false;
      }
      if (c.y > H + 10) { if (!c.got) streak = 0; return false; }
      return true;
    });
    pops.forEach(p => { p.t += dt; });
    pops = pops.filter(p => p.t < 0.7);
    draw(dt);
  }

  function draw() {
    const g = cx;
    g.setTransform(dpr, 0, 0, dpr, 0, 0);
    // tunnel walls
    g.fillStyle = '#1b1d26'; g.fillRect(0, 0, w, H);
    const tw = trackW(), left = (w - tw) / 2;
    g.fillStyle = '#2b2a33'; g.fillRect(left - 10, 0, tw + 20, H);
    // wall lights scroll by
    if (left > 30) {
      g.fillStyle = '#ffd16655';
      for (let y = (dist % 40) - 40; y < H; y += 40) { g.fillRect(left - 26, y, 6, 16); g.fillRect(left + tw + 20, y, 6, 16); }
    }
    // sleepers and rails
    g.fillStyle = '#5b4632';
    for (let y = (dist % 18) - 18; y < H; y += 18) g.fillRect(left, y, tw, 6);
    g.strokeStyle = '#9aa3ad'; g.lineWidth = 2;
    for (let l = 0; l < LANES; l++) {
      const lx = laneX(l);
      g.beginPath(); g.moveTo(lx - 12, 0); g.lineTo(lx - 12, H); g.moveTo(lx + 12, 0); g.lineTo(lx + 12, H); g.stroke();
    }
    // coins
    coins.forEach(c => {
      const cxp = laneX(c.l), s = Math.abs(Math.sin(dist / 14 + c.y / 30));
      g.fillStyle = '#ffcc33'; g.strokeStyle = '#b8860b'; g.lineWidth = 2;
      g.beginPath(); g.ellipse(cxp, c.y, 2 + 6 * s, 8, 0, 0, Math.PI * 2); g.fill(); g.stroke();
    });
    // the runner: office worker seen from behind, tie flapping over the shoulder
    const px = laneX(0) + (laneX(1) - laneX(0)) * x, py = playerY(), step = Math.sin(dist / 6);
    g.fillStyle = '#00000055'; g.beginPath(); g.ellipse(px, py + 14, 12, 4, 0, 0, Math.PI * 2); g.fill();
    g.strokeStyle = '#2d3142'; g.lineWidth = 5; g.lineCap = 'round';
    g.beginPath(); g.moveTo(px - 4, py + 4); g.lineTo(px - 5, py + 13 + step * 2); g.moveTo(px + 4, py + 4); g.lineTo(px + 5, py + 13 - step * 2); g.stroke();
    g.fillStyle = '#4a6fa5'; g.beginPath(); g.roundRect(px - 10, py - 12, 20, 18, 5); g.fill();
    g.strokeStyle = '#4a6fa5'; g.lineWidth = 4;
    g.beginPath(); g.moveTo(px - 9, py - 8); g.lineTo(px - 14, py + 2 + step * 3); g.moveTo(px + 9, py - 8); g.lineTo(px + 14, py + 2 - step * 3); g.stroke();
    g.fillStyle = '#c0392b'; g.beginPath(); g.moveTo(px + 3, py - 12); g.lineTo(px + 12, py - 20 + step * 2); g.lineTo(px + 7, py - 10); g.fill();
    g.fillStyle = '#4a3020'; g.beginPath(); g.arc(px, py - 18, 8, 0, Math.PI * 2); g.fill();
    // +credits pops
    g.font = 'bold 13px system-ui, sans-serif'; g.textAlign = 'center';
    pops.forEach(p => {
      if (!p.v) return;
      g.globalAlpha = 1 - p.t / 0.7; g.fillStyle = '#ffe066';
      g.fillText('+' + fmt(p.v), p.x, p.y - p.t * 30);
      g.globalAlpha = 1;
    });
    const el = document.getElementById('rn-total');
    if (el) el.textContent = fmt(total);
  }

  return { init, update, height: H };
})();
