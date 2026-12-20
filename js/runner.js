// Coin runner at the bottom of the phone screen: an endless 3-lane subway-track run seen from behind.
// A / D (or ← / →) switch lanes. Grab coins (added to your credits during a work day), dodge trains.
// Hitting a train is GAME OVER: the runner stops and collects nothing more until the next work day starts.
'use strict';

const Runner = (() => {
  const LANES = 3, FAR = 60, D0 = 5;
  let cv, cx, W = 0, H = 0, dpr = 1;
  let lane = 1, px = 1;                 // target lane and smoothed drawn lane
  let dist = 0, coinIn = 0.5, trainIn = 3, items = [], pops = [], streak = 0, total = 0;
  let over = false, overT = 0, session = null; // game over for the current run (work day); resets when a new run starts

  function init() {
    const box = document.createElement('div');
    box.id = 'runner';
    box.innerHTML = '<canvas></canvas><div class="rn-hud">🪙 <span id="rn-total">0</span></div><div class="rn-keys"><b>A</b> ◀ ▶ <b>D</b></div>';
    $('screen').appendChild(box);
    cv = box.querySelector('canvas');
    cx = cv.getContext('2d');
    resize();
    window.addEventListener('resize', resize);
    document.addEventListener('keydown', e => {
      if (e.target.closest && e.target.closest('input, textarea')) return;
      if (e.code === 'KeyA' || e.code === 'ArrowLeft') { move(-1); e.preventDefault(); }
      if (e.code === 'KeyD' || e.code === 'ArrowRight') { move(1); e.preventDefault(); }
    });
    // tap the left / right half of the runner on touch screens
    cv.addEventListener('pointerdown', e => { e.stopPropagation(); move(e.offsetX < W / 2 ? -1 : 1); });
  }

  function move(dir) { if (over) return; lane = Math.max(0, Math.min(LANES - 1, lane + dir)); }

  function resize() {
    dpr = window.devicePixelRatio || 1;
    W = cv.clientWidth; H = cv.clientHeight;
    if (!W || !H) return;
    cv.width = Math.round(W * dpr); cv.height = Math.round(H * dpr);
  }

  // perspective: d = distance ahead of the player (0 = player, FAR = horizon)
  const horizon = () => 14;
  const ground = () => H - 10;
  const scale = d => 1 / (1 + Math.max(d, -0.9) / D0);
  const yAt = d => horizon() + (ground() - horizon()) * scale(d);
  const laneW = () => Math.min(W * 0.27, 90);
  const xAt = (l, d) => W / 2 + (l - 1) * laneW() * scale(d);

  function coinValue() {
    if (typeof run === 'undefined' || !run) return 0;
    const plat = PLATFORMS.find(p => p.id === run.platform) || PLATFORMS[0];
    return 0.2 * (1 + 0.25 * lvl('efficiency')) * plat.mult * (1 + Math.min(streak, 20) * 0.05);
  }

  function update(dt) {
    if (!cx) return;
    if (!W || !H || cv.clientWidth !== W) resize();
    if (!W || !H) return;
    const cur = typeof run !== 'undefined' ? run : null;
    if (cur && cur !== session) reset(cur);
    const playing = !!(cur && cur.active) && !over;
    if (over) overT += dt;
    const speed = over ? 0 : Math.min(24, 13 + dist / 400);
    dist += dt * speed;
    px += (lane - px) * Math.min(1, dt * 16);

    if (playing) {
      coinIn -= dt; trainIn -= dt;
      if (coinIn <= 0) {
        const l = Math.floor(Math.random() * LANES), n = 3 + Math.floor(Math.random() * 4);
        if (!items.some(it => it.train && it.l === l && it.d > FAR - 14)) {
          for (let i = 0; i < n; i++) items.push({ l, d: FAR + i * 2.2 });
        }
        coinIn = 1 + Math.random() * 1.1;
      }
      if (trainIn <= 0) {
        const l = Math.floor(Math.random() * LANES);
        items = items.filter(it => it.train || it.l !== l || it.d < FAR - 2);
        items.push({ l, d: FAR + 4, train: true, len: 9 });
        trainIn = 3.5 + Math.random() * 4;
      }
    }

    const me = Math.round(px);
    items.forEach(it => { it.d -= dt * speed; });
    items = items.filter(it => {
      if (it.train) {
        if (!it.hit && it.d < 0.6 && it.d + it.len > 0 && it.l === me) {
          it.hit = true; streak = 0; over = true; overT = 0; lane = me; px = me;
          Sound.play('deny');
        }
        return it.d + it.len > -1;
      }
      if (!over && it.d < 0.7 && it.d > -0.7 && it.l === me) {
        streak++;
        const v = coinValue();
        if (playing && v > 0) { gainCredits(v); total += v; }
        pops.push({ l: it.l, t: 0, text: v ? '+' + fmt(v) : '' });
        Sound.play('coin');
        return false;
      }
      if (it.d < -1) { streak = 0; return false; }
      return true;
    });
    pops.forEach(p => { p.t += dt; });
    pops = pops.filter(p => p.t < 0.7);
    draw();
  }

  // a new run (work day) starts a fresh runner
  function reset(cur) {
    session = cur; over = false; overT = 0;
    items = []; pops = []; streak = 0; coinIn = 0.5; trainIn = 3; lane = 1; px = 1;
  }

  function quad(g, x1, y1, w1, x2, y2, w2) {
    g.beginPath(); g.moveTo(x1 - w1, y1); g.lineTo(x1 + w1, y1); g.lineTo(x2 + w2, y2); g.lineTo(x2 - w2, y2); g.closePath(); g.fill();
  }

  function draw() {
    const g = cx, hz = horizon(), lw = laneW();
    g.setTransform(dpr, 0, 0, dpr, 0, 0);
    // tunnel: dark sky, walls, ballast
    const sky = g.createLinearGradient(0, 0, 0, H);
    sky.addColorStop(0, '#0d0f1a'); sky.addColorStop(1, '#262a3a');
    g.fillStyle = sky; g.fillRect(0, 0, W, H);
    const halfFar = lw * 1.7 * scale(FAR), halfNear = lw * 1.7 * scale(-0.6);
    g.fillStyle = '#4b4f5c'; quad(g, W / 2, hz, halfFar * 2.2, W / 2, H, W);
    g.fillStyle = '#5c4a3a'; quad(g, W / 2, hz, halfFar, W / 2, H, halfNear);
    // wall lamps rushing past
    g.fillStyle = '#ffd166';
    for (let k = 0; k < 8; k++) {
      const d = ((k * 8 - dist) % 64 + 64) % 64 - 2, s = scale(d), y = yAt(d);
      g.globalAlpha = Math.min(1, s * 2);
      g.fillRect(W / 2 - lw * 2.3 * s - 3 * s, y - 30 * s, 6 * s, 12 * s);
      g.fillRect(W / 2 + lw * 2.3 * s - 3 * s, y - 30 * s, 6 * s, 12 * s);
    }
    g.globalAlpha = 1;
    // sleepers
    g.fillStyle = '#3a2c20';
    for (let d = -(dist % 2) - 0.5; d < FAR; d += 2) {
      const s = scale(d), y = yAt(d);
      g.fillRect(W / 2 - lw * 1.6 * s, y - 2.5 * s, lw * 3.2 * s, 5 * s);
    }
    // rails
    g.strokeStyle = '#b9c0c9'; g.lineWidth = 2;
    for (let l = 0; l < LANES; l++) {
      [-0.28, 0.28].forEach(o => {
        g.beginPath(); g.moveTo(xAt(l + o, FAR), hz + 1); g.lineTo(xAt(l + o, -0.6), H); g.stroke();
      });
    }
    // items far to near, then the player
    items.slice().sort((a, b) => b.d - a.d).forEach(it => it.train ? drawTrain(it) : drawCoin(it));
    drawPlayer();
    g.textAlign = 'center'; g.font = 'bold 14px system-ui, sans-serif';
    pops.forEach(p => {
      if (!p.text) return;
      g.globalAlpha = 1 - p.t / 0.7; g.fillStyle = p.bad ? '#ff6b6b' : '#ffe066';
      g.fillText(p.text, xAt(p.l, 0), ground() - 58 - p.t * 30);
    });
    g.globalAlpha = 1;
    if (over) drawGameOver();
    const el = document.getElementById('rn-total');
    if (el) el.textContent = fmt(total);
  }

  function drawGameOver() {
    const g = cx, a = Math.min(1, overT * 4);
    g.globalAlpha = a;
    g.fillStyle = 'rgba(0,0,0,.6)'; g.fillRect(0, 0, W, H);
    g.textAlign = 'center'; g.textBaseline = 'middle';
    const pulse = 1 + Math.max(0, 0.25 - overT) * 2;
    g.font = `900 ${Math.round(30 * pulse)}px system-ui, sans-serif`;
    g.lineWidth = 5; g.strokeStyle = '#000'; g.strokeText('GAME OVER', W / 2, H / 2 - 8);
    g.fillStyle = '#ff4d4d'; g.fillText('GAME OVER', W / 2, H / 2 - 8);
    g.font = '600 11px system-ui, sans-serif'; g.fillStyle = '#ddd';
    g.fillText('no more coins until the next work day', W / 2, H / 2 + 18);
    g.textBaseline = 'alphabetic'; g.globalAlpha = 1;
  }

  function drawCoin(it) {
    if (it.d > FAR) return;
    const g = cx, s = scale(it.d), x = xAt(it.l, it.d), y = yAt(it.d) - 16 * s;
    const spin = Math.abs(Math.cos(dist / 3 + it.d));
    g.fillStyle = '#ffcc33'; g.strokeStyle = '#a87400'; g.lineWidth = Math.max(1, 2 * s);
    g.beginPath(); g.ellipse(x, y, Math.max(1, 9 * s * (0.3 + 0.7 * spin)), 9 * s, 0, 0, Math.PI * 2); g.fill(); g.stroke();
  }

  function drawTrain(it) {
    const g = cx;
    const dF = Math.max(it.d, -0.6), dB = Math.min(it.d + it.len, FAR);
    if (dF > FAR) return;
    const sF = scale(dF), sB = scale(dB), xF = xAt(it.l, dF), xB = xAt(it.l, dB), yF = yAt(dF), yB = yAt(dB);
    const hw = 0.46 * laneW(), ht = 62;
    g.fillStyle = '#9aa7b4'; // roof
    g.beginPath(); g.moveTo(xF - hw * sF, yF - ht * sF); g.lineTo(xF + hw * sF, yF - ht * sF); g.lineTo(xB + hw * sB, yB - ht * sB); g.lineTo(xB - hw * sB, yB - ht * sB); g.closePath(); g.fill();
    if (it.l !== 1) { // the side facing the middle lane
      const side = it.l < 1 ? 1 : -1;
      g.fillStyle = '#2f6f8f';
      g.beginPath(); g.moveTo(xF + side * hw * sF, yF); g.lineTo(xF + side * hw * sF, yF - ht * sF); g.lineTo(xB + side * hw * sB, yB - ht * sB); g.lineTo(xB + side * hw * sB, yB); g.closePath(); g.fill();
    }
    if (it.d < -0.6) return;
    g.fillStyle = '#3d8bb0'; g.fillRect(xF - hw * sF, yF - ht * sF, hw * 2 * sF, ht * sF);
    g.fillStyle = '#cfefff'; g.fillRect(xF - hw * 0.75 * sF, yF - ht * 0.85 * sF, hw * 1.5 * sF, ht * 0.32 * sF);
    g.fillStyle = '#ffe680';
    g.beginPath(); g.arc(xF - hw * 0.6 * sF, yF - ht * 0.2 * sF, 4 * sF, 0, Math.PI * 2); g.arc(xF + hw * 0.6 * sF, yF - ht * 0.2 * sF, 4 * sF, 0, Math.PI * 2); g.fill();
    g.fillStyle = '#fff'; g.font = `bold ${Math.max(5, 9 * sF)}px system-ui, sans-serif`; g.textAlign = 'center';
    g.fillText('LATE', xF, yF - ht * 0.4 * sF);
  }

  // the runner: an office worker seen from behind, tie flapping over the shoulder
  function drawPlayer() {
    const g = cx, x = W / 2 + (px - 1) * laneW(), y = ground(), step = Math.sin(dist * 2.2);
    g.save(); g.translate(x, y);
    g.fillStyle = 'rgba(0,0,0,.35)'; g.beginPath(); g.ellipse(0, 0, 14, 4, 0, 0, Math.PI * 2); g.fill();
    g.rotate(over ? -1.2 : (lane - px) * 0.4); // knocked over on game over
    g.lineCap = 'round';
    g.strokeStyle = '#2d3142'; g.lineWidth = 6;
    g.beginPath(); g.moveTo(-5, -16); g.lineTo(-6, -2 - Math.max(0, step) * 6); g.moveTo(5, -16); g.lineTo(6, -2 - Math.max(0, -step) * 6); g.stroke();
    g.fillStyle = '#e8e8f0'; g.beginPath(); g.roundRect(-11, -38, 22, 24, 6); g.fill();
    g.strokeStyle = '#e8e8f0'; g.lineWidth = 5;
    g.beginPath(); g.moveTo(-10, -34); g.lineTo(-16, -22 + step * 5); g.moveTo(10, -34); g.lineTo(16, -22 - step * 5); g.stroke();
    g.fillStyle = '#c0392b'; g.beginPath(); g.moveTo(3, -38); g.lineTo(15, -46 + step * 3); g.lineTo(8, -36); g.fill();
    g.fillStyle = '#5a3a22'; g.beginPath(); g.arc(0, -46, 9, 0, Math.PI * 2); g.fill();
    g.fillStyle = '#222'; g.fillRect(-11, -30, 4, 10);
    g.restore();
    g.globalAlpha = 1;
  }

  return { init, update };
})();
