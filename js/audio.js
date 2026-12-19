// Synthesized sound (WebAudio, no asset files). Volumes are 0-100 and persisted.
'use strict';

const SND_KEY = 'scrollOfDoom.sound.v1';

const Sound = (() => {
  const vol = { master: 70, sfx: 80, music: 40, ambient: 30 };
  try { Object.assign(vol, JSON.parse(localStorage.getItem(SND_KEY) || '{}')); } catch (e) { /* ignore */ }

  let ctx = null, masterGain, sfxGain, musicGain, ambGain, noiseBuf;
  let musicTimer = null, ambNodes = null, step = 0;

  function ensure() {
    if (ctx) { if (ctx.state === 'suspended') ctx.resume(); return true; }
    const AC = window.AudioContext || window.webkitAudioContext;
    if (!AC) return false;
    ctx = new AC();
    masterGain = ctx.createGain(); masterGain.connect(ctx.destination);
    sfxGain = ctx.createGain(); sfxGain.connect(masterGain);
    musicGain = ctx.createGain(); musicGain.connect(masterGain);
    ambGain = ctx.createGain(); ambGain.connect(masterGain);
    noiseBuf = ctx.createBuffer(1, ctx.sampleRate * 1, ctx.sampleRate);
    const d = noiseBuf.getChannelData(0);
    for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
    applyVolumes();
    return true;
  }

  function applyVolumes() {
    if (!ctx) return;
    const t = ctx.currentTime;
    masterGain.gain.setTargetAtTime((vol.master / 100) ** 2, t, 0.02);
    sfxGain.gain.setTargetAtTime((vol.sfx / 100) ** 2, t, 0.02);
    musicGain.gain.setTargetAtTime((vol.music / 100) ** 2 * 0.5, t, 0.02);
    ambGain.gain.setTargetAtTime((vol.ambient / 100) ** 2 * 0.5, t, 0.02);
  }

  function set(kind, v) {
    vol[kind] = Math.max(0, Math.min(100, Math.round(v)));
    applyVolumes();
    try { localStorage.setItem(SND_KEY, JSON.stringify(vol)); } catch (e) { /* ignore */ }
  }

  // ---- primitives
  function tone(freq, dur, { type = 'sine', vol: v = 0.3, slide = 0, delay = 0, dest = null } = {}) {
    if (!ensure()) return;
    const t = ctx.currentTime + delay;
    const o = ctx.createOscillator(), g = ctx.createGain();
    o.type = type;
    o.frequency.setValueAtTime(freq, t);
    if (slide) o.frequency.exponentialRampToValueAtTime(Math.max(20, freq + slide), t + dur);
    g.gain.setValueAtTime(0.0001, t);
    g.gain.exponentialRampToValueAtTime(v, t + 0.01);
    g.gain.exponentialRampToValueAtTime(0.0001, t + dur);
    o.connect(g); g.connect(dest || sfxGain);
    o.start(t); o.stop(t + dur + 0.05);
  }

  function noise(dur, { vol: v = 0.2, freq = 1000, q = 1, type = 'bandpass', delay = 0, sweep = 0, dest = null } = {}) {
    if (!ensure()) return;
    const t = ctx.currentTime + delay;
    const s = ctx.createBufferSource(); s.buffer = noiseBuf;
    const f = ctx.createBiquadFilter(); f.type = type; f.Q.value = q;
    f.frequency.setValueAtTime(freq, t);
    if (sweep) f.frequency.exponentialRampToValueAtTime(Math.max(40, freq + sweep), t + dur);
    const g = ctx.createGain();
    g.gain.setValueAtTime(v, t);
    g.gain.exponentialRampToValueAtTime(0.0001, t + dur);
    s.connect(f); f.connect(g); g.connect(dest || sfxGain);
    s.start(t); s.stop(t + dur + 0.05);
  }

  // ---- sound effects
  const sfx = {
    scroll()   { noise(0.16, { freq: 700, sweep: 2500, q: 0.8, vol: 0.35 }); tone(300, 0.08, { type: 'triangle', slide: 200, vol: 0.12 }); },
    deny()     { tone(160, 0.14, { type: 'square', vol: 0.12, slide: -40 }); tone(130, 0.14, { type: 'square', vol: 0.12, delay: 0.12 }); },
    coin()     { tone(988, 0.07, { type: 'square', vol: 0.1 }); tone(1319, 0.18, { type: 'square', vol: 0.1, delay: 0.07 }); },
    good()     { [523, 659, 784].forEach((f, i) => tone(f, 0.16, { type: 'triangle', vol: 0.18, delay: i * 0.06 })); },
    bad()      { tone(220, 0.3, { type: 'sawtooth', vol: 0.14, slide: -120 }); },
    loved()    { [659, 784, 988, 1319].forEach((f, i) => tone(f, 0.15, { type: 'triangle', vol: 0.2, delay: i * 0.07 })); },
    boss()     { tone(110, 0.5, { type: 'sawtooth', vol: 0.2, slide: -30 }); tone(104, 0.5, { type: 'sawtooth', vol: 0.2, slide: -30, delay: 0.25 }); },
    reply()    { tone(880, 0.1, { type: 'sine', vol: 0.2 }); tone(1175, 0.2, { type: 'sine', vol: 0.2, delay: 0.1 }); },
    send()     { noise(0.2, { freq: 1500, sweep: 3000, q: 2, vol: 0.2 }); tone(600, 0.15, { type: 'sine', slide: 500, vol: 0.15 }); },
    click()    { tone(1200, 0.04, { type: 'square', vol: 0.08 }); },
    cell()     { tone(800 + Math.random() * 200, 0.05, { type: 'square', vol: 0.08 }); noise(0.03, { freq: 3000, vol: 0.1 }); },
    workStart(){ tone(392, 0.2, { type: 'sawtooth', vol: 0.12, slide: -150 }); tone(262, 0.4, { type: 'sawtooth', vol: 0.12, delay: 0.2, slide: -80 }); },
    workDone() { [392, 523, 659, 784].forEach((f, i) => tone(f, 0.18, { type: 'triangle', vol: 0.2, delay: i * 0.08 })); },
    buy()      { tone(1047, 0.06, { type: 'square', vol: 0.1 }); tone(1568, 0.06, { type: 'square', vol: 0.1, delay: 0.06 }); tone(2093, 0.2, { type: 'square', vol: 0.1, delay: 0.12 }); },
    lowBattery(){ tone(880, 0.1, { type: 'square', vol: 0.1 }); tone(880, 0.1, { type: 'square', vol: 0.1, delay: 0.2 }); },
    dead()     { [440, 330, 247, 165].forEach((f, i) => tone(f, 0.3, { type: 'sawtooth', vol: 0.15, delay: i * 0.18, slide: -30 })); },
    blink()    { noise(0.08, { freq: 300, type: 'lowpass', vol: 0.15 }); },
    thump()    { tone(70, 0.3, { type: 'sine', vol: 0.4, slide: -30 }); },
    pageOpen() { noise(0.25, { freq: 500, sweep: 1500, q: 1, vol: 0.15 }); },
    footstep() { noise(0.07, { freq: 220, type: 'lowpass', vol: 0.35 }); },
    chair()    { noise(0.5, { freq: 400, sweep: -150, q: 6, vol: 0.2 }); tone(90, 0.4, { type: 'sine', vol: 0.3, slide: -30, delay: 0.4 }); },
    phoneOn()  { [523, 784, 1047].forEach((f, i) => tone(f, 0.25, { type: 'sine', vol: 0.2, delay: i * 0.1 })); },
  };

  function play(name) { if (sfx[name] && vol.master > 0 && vol.sfx > 0) { try { sfx[name](); } catch (e) { /* ignore */ } } }

  // ---- music: a slow, slightly sad office lo-fi loop (Am - F - C - G)
  const CHORDS = [[57, 60, 64], [53, 57, 60], [48, 52, 55], [55, 59, 62]];
  const mtof = n => 440 * Math.pow(2, (n - 69) / 12);
  const BEAT = 0.42;

  function musicStep() {
    const bar = Math.floor(step / 8) % CHORDS.length, i = step % 8;
    const chord = CHORDS[bar];
    if (i === 0) chord.forEach(n => tone(mtof(n), BEAT * 7, { type: 'triangle', vol: 0.09, dest: musicGain }));
    if (i === 0 || i === 4) tone(mtof(chord[0] - 12), BEAT * 2, { type: 'sine', vol: 0.22, dest: musicGain });
    if (i % 2 === 1) tone(mtof(chord[(i >> 1) % 3] + 12), BEAT * 1.2, { type: 'sine', vol: 0.07, dest: musicGain });
    if (i === 2 || i === 6) noise(0.05, { freq: 7000, type: 'highpass', vol: 0.05, dest: musicGain });
    if (i === 0 || i === 4) noise(0.1, { freq: 120, type: 'lowpass', vol: 0.5, dest: musicGain });
    step++;
  }

  function startMusic() {
    if (!ensure() || musicTimer) return;
    musicStep();
    musicTimer = setInterval(musicStep, BEAT * 1000);
  }
  function stopMusic() { clearInterval(musicTimer); musicTimer = null; }

  // ---- ambience: office air-conditioning hum + occasional keyboard clacks
  let clackTimer = null;
  function startAmbient() {
    if (!ensure() || ambNodes) return;
    const s = ctx.createBufferSource(); s.buffer = noiseBuf; s.loop = true;
    const f = ctx.createBiquadFilter(); f.type = 'lowpass'; f.frequency.value = 260;
    s.connect(f); f.connect(ambGain); s.start();
    const hum = ctx.createOscillator(); hum.frequency.value = 50; hum.type = 'sine';
    const hg = ctx.createGain(); hg.gain.value = 0.08; hum.connect(hg); hg.connect(ambGain); hum.start();
    ambNodes = [s, hum];
    const clack = () => {
      if (ambNodes) {
        const n = 2 + Math.floor(Math.random() * 6);
        for (let i = 0; i < n; i++) noise(0.025, { freq: 2500 + Math.random() * 1500, q: 3, vol: 0.18, delay: i * (0.08 + Math.random() * 0.1), dest: ambGain });
      }
      clackTimer = setTimeout(clack, 1500 + Math.random() * 5000);
    };
    clack();
  }
  function stopAmbient() { if (ambNodes) { ambNodes.forEach(n => { try { n.stop(); } catch (e) { /* ignore */ } }); ambNodes = null; } clearTimeout(clackTimer); }

  return { vol, set, play, ensure, startMusic, stopMusic, startAmbient, stopAmbient };
})();

// Browsers only allow audio after a user gesture.
['pointerdown', 'keydown'].forEach(ev => document.addEventListener(ev, () => {
  if (Sound.ensure()) { Sound.startMusic(); Sound.startAmbient(); }
}, { once: false, passive: true }));
