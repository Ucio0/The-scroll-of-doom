// Drawn meme art. Every picture is a small original SVG scene (viewBox 200x150), no emoji.
// Meme "formats" (templates) below wrap a scene the way real feeds do: image macro, tweet,
// TikTok video, Facebook post, Instagram post/reel, group chat, Reddit post, etc.
'use strict';

const SK = '#f2c9a0', SK2 = '#c98f62', INK = '#222';

const eyes = (cx, cy, g = 9, mood = 'open') => {
  if (mood === 'dead') return `<path d="M${cx - g - 4} ${cy - 4}l8 8m0-8l-8 8M${cx + g - 4} ${cy - 4}l8 8m0-8l-8 8" stroke="${INK}" stroke-width="2.5" fill="none"/>`;
  if (mood === 'tired') return `<path d="M${cx - g - 5} ${cy}h10M${cx + g - 5} ${cy}h10" stroke="${INK}" stroke-width="3"/>`;
  if (mood === 'smug') return `<path d="M${cx - g - 5} ${cy + 1}q5 -5 10 0M${cx + g - 5} ${cy + 1}q5 -5 10 0" stroke="${INK}" stroke-width="2.5" fill="none"/>`;
  const r = mood === 'shock' ? 6 : 3.5;
  return `<circle cx="${cx - g}" cy="${cy}" r="${r}" fill="${mood === 'shock' ? '#fff' : INK}" stroke="${INK}"/><circle cx="${cx + g}" cy="${cy}" r="${r}" fill="${mood === 'shock' ? '#fff' : INK}" stroke="${INK}"/>${mood === 'shock' ? `<circle cx="${cx - g}" cy="${cy}" r="1.8" fill="${INK}"/><circle cx="${cx + g}" cy="${cy}" r="1.8" fill="${INK}"/>` : ''}`;
};
const mouth = (cx, cy, mood) => ({
  happy: `<path d="M${cx - 10} ${cy}q10 12 20 0" stroke="${INK}" stroke-width="2.5" fill="#fff"/>`,
  sad: `<path d="M${cx - 9} ${cy + 6}q9 -10 18 0" stroke="${INK}" stroke-width="2.5" fill="none"/>`,
  flat: `<path d="M${cx - 8} ${cy + 3}h16" stroke="${INK}" stroke-width="2.5"/>`,
  shock: `<ellipse cx="${cx}" cy="${cy + 4}" rx="6" ry="8" fill="${INK}"/>`,
  smug: `<path d="M${cx - 9} ${cy + 3}q9 6 18 -2" stroke="${INK}" stroke-width="2.5" fill="none"/>`,
}[mood] || '');

// A person (office worker) with a mood, drawn from the chest up. opts: shirt, hair, prop.
function person(cx, cy, mood = 'flat', o = {}) {
  const shirt = o.shirt || '#4a6fa5', hair = o.hair || '#4a3020';
  const eyeMood = { happy: 'open', sad: 'tired', flat: 'tired', shock: 'shock', smug: 'smug', dead: 'dead' }[mood] || 'open';
  const m = mood === 'dead' ? 'flat' : mood;
  return `<g>
    <path d="M${cx - 42} ${cy + 70}q0 -40 42 -40t42 40z" fill="${shirt}"/>
    <path d="M${cx - 8} ${cy + 30}l8 22l8 -22z" fill="#fff"/><path d="M${cx - 3} ${cy + 34}l3 18l3 -18z" fill="#c0392b"/>
    <rect x="${cx - 7}" y="${cy + 18}" width="14" height="16" fill="${SK2}"/>
    <ellipse cx="${cx}" cy="${cy}" rx="30" ry="34" fill="${SK}" stroke="${INK}" stroke-width="2"/>
    <path d="M${cx - 31} ${cy - 6}q-4 -38 31 -36q35 -2 31 36q-8 -20 -31 -20t-31 20z" fill="${hair}"/>
    ${eyes(cx, cy - 2, 11, eyeMood)}${mouth(cx, cy + 14, m)}
    ${mood === 'tired' || mood === 'flat' || mood === 'dead' ? `<path d="M${cx - 18} ${cy + 5}q4 3 8 0M${cx + 10} ${cy + 5}q4 3 8 0" stroke="#8a5" stroke-width="1" fill="none" opacity=".35"/>` : ''}
    ${o.sweat ? `<path d="M${cx + 30} ${cy - 20}q6 10 0 14q-6 -4 0 -14z" fill="#7fd1ff"/>` : ''}
  </g>`;
}

const bg = (a, b) => `<defs><linearGradient id="g${a.slice(1)}${b.slice(1)}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="${a}"/><stop offset="1" stop-color="${b}"/></linearGradient></defs><rect width="200" height="150" fill="url(#g${a.slice(1)}${b.slice(1)})"/>`;
const ground = (c = '#6b8f5a', y = 112) => `<rect y="${y}" width="200" height="${150 - y}" fill="${c}"/>`;

// Animals: round blob bodies with faces.
function animalFace(cx, cy, c, kind, mood = 'happy') {
  const ears = {
    cat: `<path d="M${cx - 30} ${cy - 18}l4 -30l22 18zM${cx + 30} ${cy - 18}l-4 -30l-22 18z" fill="${c}" stroke="${INK}" stroke-width="2"/>`,
    dog: `<ellipse cx="${cx - 34}" cy="${cy - 4}" rx="10" ry="22" fill="#6a4a2a" stroke="${INK}" stroke-width="2" transform="rotate(12 ${cx - 34} ${cy - 4})"/><ellipse cx="${cx + 34}" cy="${cy - 4}" rx="10" ry="22" fill="#6a4a2a" stroke="${INK}" stroke-width="2" transform="rotate(-12 ${cx + 34} ${cy - 4})"/>`,
    hamster: `<circle cx="${cx - 26}" cy="${cy - 26}" r="9" fill="#f4b6b6" stroke="${INK}" stroke-width="2"/><circle cx="${cx + 26}" cy="${cy - 26}" r="9" fill="#f4b6b6" stroke="${INK}" stroke-width="2"/>`,
    otter: `<circle cx="${cx - 24}" cy="${cy - 28}" r="7" fill="${c}" stroke="${INK}" stroke-width="2"/><circle cx="${cx + 24}" cy="${cy - 28}" r="7" fill="${c}" stroke="${INK}" stroke-width="2"/>`,
    bear: `<circle cx="${cx - 26}" cy="${cy - 28}" r="11" fill="${c}" stroke="${INK}" stroke-width="2"/><circle cx="${cx + 26}" cy="${cy - 28}" r="11" fill="${c}" stroke="${INK}" stroke-width="2"/>`,
  }[kind] || '';
  const cheeks = kind === 'hamster' ? `<ellipse cx="${cx - 26}" cy="${cy + 10}" rx="14" ry="12" fill="${c}" stroke="${INK}" stroke-width="2"/><ellipse cx="${cx + 26}" cy="${cy + 10}" rx="14" ry="12" fill="${c}" stroke="${INK}" stroke-width="2"/>` : '';
  return `${ears}<ellipse cx="${cx}" cy="${cy}" rx="${kind === 'hamster' ? 32 : 36}" ry="${kind === 'hamster' ? 28 : 32}" fill="${c}" stroke="${INK}" stroke-width="2"/>${cheeks}
    ${eyes(cx, cy - 4, 13, mood === 'happy' ? 'open' : 'tired')}
    <path d="M${cx - 4} ${cy + 4}h8l-4 5z" fill="#e58b8b" stroke="${INK}"/>
    <path d="M${cx} ${cy + 9}q-6 8 -12 3M${cx} ${cy + 9}q6 8 12 3" stroke="${INK}" stroke-width="2" fill="none"/>
    ${kind === 'cat' ? `<path d="M${cx - 18} ${cy + 6}h-22M${cx - 18} ${cy + 11}l-20 6M${cx + 18} ${cy + 6}h22M${cx + 18} ${cy + 11}l20 6" stroke="${INK}" stroke-width="1.2"/>` : ''}`;
}

const food = {
  pizza: `<path d="M100 28L40 110q60 22 120 0z" fill="#f0b64a" stroke="${INK}" stroke-width="3"/><path d="M40 110q60 22 120 0" fill="none" stroke="#c88a2a" stroke-width="9"/><circle cx="90" cy="82" r="7" fill="#c0392b"/><circle cx="116" cy="92" r="7" fill="#c0392b"/><circle cx="98" cy="62" r="6" fill="#c0392b"/><path d="M104 110v26" stroke="#f7e07a" stroke-width="5" stroke-linecap="round"/>`,
  noodles: `<path d="M44 76h112q-4 44 -56 46q-52 -2 -56 -46z" fill="#e8dcc0" stroke="${INK}" stroke-width="3"/><path d="M58 76q10 -26 22 0t22 0t22 0t18 0" stroke="#f0c040" stroke-width="5" fill="none"/><path d="M120 76l30 -40M130 78l30 -36" stroke="#a0662a" stroke-width="4"/><path d="M80 50q-6 -10 0 -18M100 50q-6 -10 0 -18" stroke="#fff" stroke-width="3" fill="none" opacity=".7"/>`,
  burger: `<path d="M50 70q50 -52 100 0z" fill="#d89040" stroke="${INK}" stroke-width="3"/><rect x="46" y="72" width="108" height="9" rx="4" fill="#4caf50"/><rect x="46" y="81" width="108" height="14" rx="6" fill="#6b3a1f"/><rect x="46" y="95" width="108" height="8" rx="4" fill="#f0c040"/><path d="M50 103h100q-4 20 -50 20t-50 -20z" fill="#d89040" stroke="${INK}" stroke-width="3"/>`,
  salad: `<path d="M44 80h112q-6 44 -56 44t-56 -44z" fill="#fff" stroke="${INK}" stroke-width="3"/><circle cx="76" cy="76" r="18" fill="#6bb04a"/><circle cx="104" cy="70" r="20" fill="#7cc65a"/><circle cx="130" cy="78" r="15" fill="#6bb04a"/><circle cx="96" cy="64" r="6" fill="#e5533d"/>`,
  donut: `<circle cx="100" cy="78" r="46" fill="#e0a85a" stroke="${INK}" stroke-width="3"/><circle cx="100" cy="78" r="38" fill="#f06a9c"/><circle cx="100" cy="78" r="12" fill="#bfe3ee" stroke="${INK}" stroke-width="3"/><path d="M70 60l8 4M118 54l-4 8M126 86l9 2M84 100l3 8M64 82l8 -2" stroke="#fff" stroke-width="3"/>`,
  dumpling: `<path d="M40 100q60 -80 120 0q-60 24 -120 0z" fill="#f5ecd8" stroke="${INK}" stroke-width="3"/><path d="M60 82q10 -6 14 0M82 70q10 -6 14 0M106 66q10 -4 14 2M128 76q8 0 12 6" stroke="#cbb88a" stroke-width="3" fill="none"/>`,
};

const SCENES = {
  duck: () => bg('#8fd3f4', '#c6ecff') + ground('#7ab6d8', 108) + `<ellipse cx="90" cy="96" rx="44" ry="30" fill="#ffd93d" stroke="${INK}" stroke-width="2.5"/><circle cx="128" cy="62" r="24" fill="#ffd93d" stroke="${INK}" stroke-width="2.5"/><path d="M148 62l22 4l-22 8z" fill="#ff9f1c" stroke="${INK}" stroke-width="2"/><path d="M132 52q5 -3 9 0" stroke="${INK}" stroke-width="3" fill="none"/><circle cx="130" cy="58" r="3" fill="${INK}"/><path d="M168 72l16 -14l6 6l-12 16z" fill="#ddd" stroke="${INK}" stroke-width="2"/><rect x="162" y="68" width="30" height="5" rx="2" fill="#aaa" transform="rotate(-40 170 72)"/>`,
  cat: () => bg('#ffe5b4', '#ffc98b') + ground('#c98f62', 118) + `<rect x="50" y="64" width="100" height="66" fill="#c9954f" stroke="${INK}" stroke-width="3"/><path d="M50 64l15 -12h70l15 12z" fill="#dba865" stroke="${INK}" stroke-width="3"/>${animalFace(100, 66, '#9a9a9a', 'cat', 'happy')}`,
  dog: () => bg('#b9e4ff', '#e8f6ff') + ground('#7bbf5a', 110) + animalFace(100, 80, '#e4b878', 'dog') + `<circle cx="164" cy="116" r="12" fill="#c8e63c" stroke="${INK}" stroke-width="2"/><path d="M154 112q10 6 20 0" stroke="#fff" stroke-width="2" fill="none"/><path d="M82 112q18 20 36 0z" fill="#e58b8b"/>`,
  otter: () => bg('#8bd3e6', '#5aa9c8') + `<path d="M0 100q25 -12 50 0t50 0t50 0t50 0v50H0z" fill="#3d8fb5"/>` + animalFace(70, 88, '#8b5a2b', 'otter') + animalFace(132, 88, '#a56a35', 'otter') + `<path d="M96 108q8 -8 14 0" stroke="${INK}" stroke-width="5" fill="none"/>`,
  hamster: () => bg('#fff0d6', '#ffd9a0') + ground('#d9b27a', 118) + animalFace(100, 78, '#f4d6a0', 'hamster') + `<ellipse cx="82" cy="98" rx="5" ry="3" fill="#a0662a"/><ellipse cx="118" cy="98" rx="5" ry="3" fill="#a0662a"/>`,
  penguin: () => bg('#cfeeff', '#eaf8ff') + ground('#fff', 112) + `<ellipse cx="100" cy="82" rx="38" ry="52" fill="#222" stroke="${INK}" stroke-width="2"/><ellipse cx="100" cy="92" rx="26" ry="38" fill="#fff"/>${eyes(100, 52, 11)}<path d="M92 62h16l-8 10z" fill="#ff9f1c" stroke="${INK}" stroke-width="2"/><path d="M62 78q-14 26 -2 38M138 78q14 26 2 38" stroke="#222" stroke-width="8" fill="none" stroke-linecap="round"/><ellipse cx="88" cy="136" rx="14" ry="6" fill="#ff9f1c"/><ellipse cx="114" cy="136" rx="14" ry="6" fill="#ff9f1c"/>`,
  parrot: () => bg('#b9f0c4', '#7fd68f') + `<path d="M0 118h200" stroke="#7a5230" stroke-width="10"/><ellipse cx="100" cy="84" rx="28" ry="38" fill="#e53935" stroke="${INK}" stroke-width="2.5"/><circle cx="100" cy="48" r="24" fill="#e53935" stroke="${INK}" stroke-width="2.5"/><path d="M118 46q22 4 10 24q-10 -6 -14 -12z" fill="#ffd93d" stroke="${INK}" stroke-width="2"/><circle cx="104" cy="44" r="6" fill="#fff" stroke="${INK}"/><circle cx="105" cy="44" r="2.5" fill="${INK}"/><path d="M76 84q-18 30 4 40" fill="#2e7de0" stroke="${INK}" stroke-width="2"/><path d="M86 118q14 28 4 28M112 118q14 28 4 28" stroke="#2e7de0" stroke-width="8" stroke-linecap="round"/>`,
  frog: () => bg('#d6f0c0', '#9bd080') + ground('#5a8f4a', 108) + `<ellipse cx="100" cy="92" rx="48" ry="34" fill="#5cb85c" stroke="${INK}" stroke-width="2.5"/><circle cx="76" cy="62" r="16" fill="#5cb85c" stroke="${INK}" stroke-width="2.5"/><circle cx="124" cy="62" r="16" fill="#5cb85c" stroke="${INK}" stroke-width="2.5"/><circle cx="76" cy="62" r="8" fill="#fff" stroke="${INK}"/><circle cx="124" cy="62" r="8" fill="#fff" stroke="${INK}"/><path d="M68 62h16M116 62h16" stroke="${INK}" stroke-width="3"/><path d="M76 98q24 12 48 0" stroke="${INK}" stroke-width="3" fill="none"/><rect x="132" y="96" width="30" height="26" rx="5" fill="#fff" stroke="${INK}" stroke-width="2.5"/><path d="M162 102q12 2 0 14" stroke="${INK}" stroke-width="3" fill="none"/>`,
  potato: () => bg('#f3e3c3', '#e0c898') + `<ellipse cx="100" cy="82" rx="52" ry="44" fill="#c89a5a" stroke="${INK}" stroke-width="3"/><circle cx="80" cy="70" r="3" fill="#a07a3a"/><circle cx="124" cy="94" r="3" fill="#a07a3a"/><circle cx="110" cy="62" r="2" fill="#a07a3a"/>${eyes(100, 78, 14, 'tired')}${mouth(100, 96, 'flat')}<rect x="80" y="118" width="40" height="28" fill="#aaa" stroke="${INK}" stroke-width="2"/><rect x="84" y="122" width="32" height="18" fill="#7fb4e8"/>`,
  bread: () => bg('#fff3d6', '#ffe0a0') + `<path d="M50 70q0 -34 50 -34t50 34v36h-100z" fill="#e0a55a" stroke="${INK}" stroke-width="3"/><rect x="58" y="76" width="84" height="28" rx="4" fill="#f6dfa8"/>${eyes(100, 86, 14)}${mouth(100, 92, 'happy')}<ellipse cx="80" cy="128" rx="10" ry="14" fill="${SK}" stroke="${INK}" stroke-width="2.5"/><ellipse cx="120" cy="128" rx="10" ry="14" fill="${SK}" stroke="${INK}" stroke-width="2.5"/>`,
  desk_person: (mood = 'tired', o = {}) => bg('#d8dee4', '#b9c3cc') + ground('#7b5a3a', 118) + `<rect x="120" y="50" width="70" height="46" rx="3" fill="#333"/><rect x="124" y="54" width="62" height="36" fill="#6fa8dc"/><rect x="148" y="96" width="14" height="16" fill="#444"/>` + person(78, 66, mood, o) + `<rect x="0" y="116" width="200" height="8" fill="#5e4329"/>`,
  person_void: () => bg('#2b2b3a', '#0e0e16') + `<ellipse cx="100" cy="122" rx="60" ry="12" fill="#000"/><ellipse cx="100" cy="118" rx="52" ry="9" fill="#1b1b2a" stroke="#6b6b8a" stroke-width="2"/>` + person(100, 56, 'dead', { shirt: '#4a4a6a' }),
  fire_room: () => bg('#ffb36b', '#ff6b3d') + `<path d="M20 150q10 -60 30 -20q4 -46 26 -40q4 -30 22 -10q10 -50 32 0q16 -34 26 10q14 -22 24 60z" fill="#ffd23d" opacity=".85"/><path d="M50 150q6 -40 20 -14q4 -30 18 -24q10 -34 26 0q14 -20 18 18q10 -10 14 20z" fill="#ff8a1f"/>` + person(100, 70, 'smug', { shirt: '#fff' }) + `<rect x="128" y="66" width="30" height="26" rx="4" fill="#fff" stroke="${INK}" stroke-width="2"/><path d="M158 72q12 2 0 14" stroke="${INK}" stroke-width="2.5" fill="none"/>`,
  zombie_mail: () => bg('#c6d4a8', '#8ea07a') + `<rect x="30" y="40" width="140" height="84" rx="6" fill="#fff" stroke="${INK}" stroke-width="3"/><path d="M30 46l70 46l70 -46" stroke="${INK}" stroke-width="3" fill="none"/><circle cx="100" cy="96" r="22" fill="#9bc07a" stroke="${INK}" stroke-width="2.5"/>${eyes(100, 92, 8, 'dead')}<path d="M88 106q12 6 24 0" stroke="${INK}" stroke-width="2.5" fill="none"/><text x="100" y="28" font-size="14" text-anchor="middle" font-weight="800" fill="#c0392b">REPLY ALL</text>`,
  moon: () => bg('#0b1030', '#26346b') + `<circle cx="40" cy="30" r="1.5" fill="#fff"/><circle cx="160" cy="24" r="1.5" fill="#fff"/><circle cx="180" cy="70" r="1.5" fill="#fff"/><circle cx="26" cy="90" r="1.5" fill="#fff"/><circle cx="100" cy="76" r="48" fill="#f1ecc8"/><circle cx="84" cy="62" r="9" fill="#d8d2a4"/><circle cx="118" cy="88" r="12" fill="#d8d2a4"/><circle cx="110" cy="56" r="5" fill="#d8d2a4"/><path d="M60 126l40 -8l40 8l-40 14z" fill="#f0b64a" stroke="${INK}" stroke-width="2"/>`,
  bird_wifi: () => bg('#bfe6ff', '#e6f6ff') + `<path d="M0 120h200" stroke="#444" stroke-width="3"/><path d="M60 118v32M140 118v32" stroke="#444" stroke-width="4"/><ellipse cx="100" cy="102" rx="22" ry="16" fill="#8d8d9b" stroke="${INK}" stroke-width="2.5"/><circle cx="118" cy="90" r="11" fill="#8d8d9b" stroke="${INK}" stroke-width="2.5"/><path d="M127 90l9 2l-9 4z" fill="#ff9f1c"/><circle cx="120" cy="88" r="2" fill="${INK}"/><path d="M88 54a30 30 0 0 1 36 0M80 44a44 44 0 0 1 52 0M96 64a14 14 0 0 1 20 0" stroke="#2e7de0" stroke-width="4" fill="none" stroke-linecap="round"/><circle cx="106" cy="72" r="3" fill="#2e7de0"/>`,
  giraffe: () => bg('#cfeeff', '#f7f1c8') + ground('#c8b058', 120) + `<rect x="88" y="-10" width="20" height="120" fill="#f0c050" stroke="${INK}" stroke-width="2.5"/><circle cx="96" cy="30" r="4" fill="#a0662a"/><circle cx="102" cy="64" r="5" fill="#a0662a"/><circle cx="94" cy="90" r="5" fill="#a0662a"/><ellipse cx="98" cy="118" rx="40" ry="22" fill="#f0c050" stroke="${INK}" stroke-width="2.5"/><path d="M60 8q-20 6 -4 20" stroke="${INK}" stroke-width="3" fill="none"/><text x="100" y="146" font-size="10" text-anchor="middle" fill="#333">(head not in frame)</text>`,
  stapler: () => bg('#e8e8f0', '#c8c8d8') + `<rect x="30" y="90" width="140" height="26" rx="6" fill="#c0392b" stroke="${INK}" stroke-width="3"/><path d="M30 90q70 -40 140 0z" fill="#a52a20" stroke="${INK}" stroke-width="3"/><circle cx="62" cy="68" r="10" fill="#fff" stroke="${INK}" stroke-width="2.5"/><circle cx="64" cy="68" r="4" fill="${INK}"/><circle cx="92" cy="64" r="10" fill="#fff" stroke="${INK}" stroke-width="2.5"/><circle cx="94" cy="64" r="4" fill="${INK}"/>`,
  ocean_soup: () => bg('#9ad5f0', '#5aa9d0') + `<ellipse cx="100" cy="86" rx="76" ry="40" fill="#fff" stroke="${INK}" stroke-width="3"/><ellipse cx="100" cy="82" rx="66" ry="32" fill="#3d9fd0"/><path d="M60 80q10 -8 20 0t20 0t20 0t20 0" stroke="#9ad5f0" stroke-width="3" fill="none"/><path d="M150 40q18 -8 22 12" stroke="#fff" stroke-width="3" fill="none"/><path d="M158 20l30 26" stroke="#c0a060" stroke-width="5"/>`,
  rain_dog: () => bg('#8ea3b8', '#5f7288') + `<rect x="60" y="30" width="80" height="110" fill="#6b4a2f" stroke="${INK}" stroke-width="3"/><circle cx="128" cy="86" r="4" fill="#ffd93d"/><path d="M10 0l-8 24M40 10l-8 24M70 0l-8 24M150 6l-8 24M180 0l-8 24" stroke="#cfe3f5" stroke-width="2"/>` + animalFace(100, 112, '#e4b878', 'dog', 'sad'),
  balloon: () => bg('#bfe6ff', '#e6f6ff') + `<path d="M96 120q-20 -30 -10 -40" stroke="${INK}" stroke-width="2" fill="none"/>` + `<ellipse cx="150" cy="38" rx="16" ry="20" fill="#e53935" stroke="${INK}" stroke-width="2"/><path d="M150 58q-8 40 -30 92" stroke="${INK}" stroke-width="1.5" fill="none"/>` + person(60, 92, 'sad', { shirt: '#6b8f5a' }),
  icecream: () => bg('#fde2ee', '#fbc5dc') + ground('#9a9a9a', 124) + `<path d="M84 90l16 -60l16 60z" fill="#e0a85a" stroke="${INK}" stroke-width="2.5"/><circle cx="100" cy="30" r="0"/><ellipse cx="100" cy="128" rx="34" ry="8" fill="#f7a8c8" stroke="${INK}" stroke-width="2"/><circle cx="100" cy="116" r="16" fill="#f7a8c8" stroke="${INK}" stroke-width="2"/><path d="M80 40q20 -34 40 0" stroke="#7fd1ff" stroke-width="0"/>`,
  dead_plant: () => bg('#d8dee4', '#b9c3cc') + ground('#7b5a3a', 118) + `<path d="M76 104h48l-6 36h-36z" fill="#c0603a" stroke="${INK}" stroke-width="2.5"/><path d="M100 104q-2 -30 -26 -40M100 104q4 -34 28 -50M100 104q-10 -20 4 -34" stroke="#8a7a3a" stroke-width="4" fill="none"/><path d="M74 64q-12 4 -14 14q10 -2 14 -14zM128 54q12 0 16 10q-12 2 -16 -10z" fill="#a89a4a"/><text x="100" y="22" font-size="12" text-anchor="middle" fill="#555" font-weight="700">Day 412 without water</text>`,
  war_news: () => bg('#3d4a3d', '#1e261e') + `<path d="M0 110q40 -20 80 0t120 -10v50H0z" fill="#2a2a22"/><rect x="120" y="36" width="52" height="40" fill="#555" stroke="#aaa" stroke-width="2"/><path d="M60 100l22 -30l22 30z" fill="#6b705a" stroke="${INK}" stroke-width="2.5"/><path d="M30 28q16 -10 30 4q12 -16 30 -2" stroke="#999" stroke-width="10" fill="none" opacity=".5"/>`,
  map_arrows: () => bg('#e8dcb0', '#d4c68a') + `<path d="M20 30q40 -10 60 20t50 10t50 -30v70q-30 30 -60 10t-50 0t-50 20z" fill="#b5c68a" stroke="#7a6a3a" stroke-width="2"/><path d="M30 120l40 -40M160 30l-40 40M40 40l50 30M170 110l-60 -30" stroke="#c0392b" stroke-width="5"/><path d="M70 80l-10 0l6 8zM120 70l8 -2l-4 8zM90 70l-8 -6l-2 10zM110 80l8 6l2 -10z" fill="#c0392b"/>`,
  helicopter_fog: () => bg('#9aa5aa', '#6e7a80') + `<ellipse cx="100" cy="76" rx="36" ry="18" fill="#3a4448" stroke="#111" stroke-width="2"/><path d="M52 60h96" stroke="#222" stroke-width="3"/><path d="M136 74l36 -6v8l-36 6z" fill="#3a4448"/><path d="M0 120q50 -20 100 0t100 0v30H0z" fill="#b8c4c8" opacity=".8"/>`,
  dove: () => bg('#ffe9b8', '#ffc08a') + `<circle cx="100" cy="124" r="46" fill="#ff9a4a" opacity=".9"/><rect y="120" width="200" height="30" fill="#4a6b8a"/><path d="M70 66q30 -40 70 -16q-20 4 -26 20q10 8 30 4q-24 24 -48 10q-12 6 -26 -18z" fill="#fff" stroke="${INK}" stroke-width="2.5"/><circle cx="130" cy="56" r="2.5" fill="${INK}"/>`,
  flower_bee: () => bg('#d8f2ff', '#effae0') + ground('#6bb04a', 118) + `<path d="M100 120v-48" stroke="#3d8a3a" stroke-width="5"/><circle cx="100" cy="56" r="12" fill="#7a4a1a"/>${[0, 45, 90, 135, 180, 225, 270, 315].map(a => `<ellipse cx="${100 + Math.cos(a * Math.PI / 180) * 22}" cy="${56 + Math.sin(a * Math.PI / 180) * 22}" rx="11" ry="8" fill="#ffd93d" stroke="${INK}" stroke-width="1.5" transform="rotate(${a} ${100 + Math.cos(a * Math.PI / 180) * 22} ${56 + Math.sin(a * Math.PI / 180) * 22})"/>`).join('')}<circle cx="100" cy="56" r="11" fill="#7a4a1a"/><ellipse cx="152" cy="46" rx="12" ry="8" fill="#ffd93d" stroke="${INK}" stroke-width="2"/><path d="M146 40v12M152 38v16M158 40v12" stroke="${INK}" stroke-width="3"/><ellipse cx="148" cy="34" rx="8" ry="5" fill="#cfeaff" stroke="${INK}"/>`,
  fisher: () => bg('#ffe9c0', '#ffc88a') + `<rect y="96" width="200" height="54" fill="#4a8fb5"/><path d="M0 100q25 -8 50 0t50 0t50 0t50 0" stroke="#8fd0f0" stroke-width="3" fill="none"/><rect x="20" y="86" width="60" height="10" fill="#7a5230"/>` + person(46, 50, 'happy', { shirt: '#c0603a', hair: '#888' }) + `<path d="M66 70l70 -40v70" stroke="${INK}" stroke-width="2" fill="none"/><path d="M136 100v10" stroke="${INK}"/><circle cx="136" cy="112" r="4" fill="#c0392b"/>`,
  tea: () => bg('#e6f2e0', '#c8e0c0') + ground('#8a6a4a', 118) + `<path d="M70 70h60v30q0 20 -30 20t-30 -20z" fill="#fff" stroke="${INK}" stroke-width="3"/><path d="M130 76q22 0 20 14t-22 12" stroke="${INK}" stroke-width="4" fill="none"/><path d="M70 74h60" stroke="#8a5a2a" stroke-width="6"/><path d="M90 56q-6 -10 0 -18M110 56q-6 -10 0 -18" stroke="#9ab" stroke-width="3" fill="none"/><path d="M40 120q10 -20 22 -8q-8 8 -22 8zM160 120q-10 -20 -22 -8q8 8 22 8z" fill="#4caf50"/>`,
  gamepad: () => bg('#1b1b3a', '#2d2d6a') + `<path d="M50 70q0 -22 22 -22h56q22 0 22 22l12 40q2 14 -12 14q-10 0 -16 -14l-6 -10h-60l-6 10q-6 14 -16 14q-14 0 -12 -14z" fill="#e8e8f0" stroke="${INK}" stroke-width="3"/><path d="M74 66v16M66 74h16" stroke="${INK}" stroke-width="5"/><circle cx="122" cy="64" r="5" fill="#e53935"/><circle cx="134" cy="76" r="5" fill="#4caf50"/><circle cx="110" cy="76" r="5" fill="#2e7de0"/><circle cx="122" cy="88" r="5" fill="#ffd93d"/><text x="100" y="26" font-size="12" text-anchor="middle" fill="#8f8" font-weight="800">PATCH 4.2.1 AVAILABLE</text>`,
  trophy: () => bg('#1b1b3a', '#2d2d6a') + `<path d="M70 36h60v28q0 26 -30 30q-30 -4 -30 -30z" fill="#ffd93d" stroke="${INK}" stroke-width="3"/><path d="M70 44q-22 0 -18 18q4 14 20 14M130 44q22 0 18 18q-4 14 -20 14" stroke="${INK}" stroke-width="4" fill="none"/><rect x="92" y="94" width="16" height="18" fill="#ffd93d" stroke="${INK}" stroke-width="2"/><rect x="74" y="112" width="52" height="12" rx="3" fill="#a0662a" stroke="${INK}" stroke-width="2"/><text x="100" y="144" font-size="11" text-anchor="middle" fill="#fff">VICTORY (6 hours ago)</text>`,
  castle: () => bg('#bfe6ff', '#effae0') + ground('#7bbf5a', 116) + `<rect x="50" y="60" width="100" height="58" fill="#b5b5c0" stroke="${INK}" stroke-width="3"/><rect x="40" y="44" width="28" height="74" fill="#c5c5d0" stroke="${INK}" stroke-width="3"/><rect x="132" y="44" width="28" height="74" fill="#c5c5d0" stroke="${INK}" stroke-width="3"/><path d="M40 44h28M132 44h28" stroke="${INK}" stroke-width="3"/><path d="M40 44v-10h8v6h4v-6h8v6h4v-10M132 44v-10h8v6h4v-6h8v6h4v-10" stroke="${INK}" stroke-width="3" fill="none"/><path d="M88 118v-28q12 -14 24 0v28z" fill="#5a3a1a"/><rect x="10" y="120" width="26" height="22" fill="#8a8a95" stroke="${INK}" stroke-width="2"/>`,
  invader: () => bg('#0b0b1a', '#1b1b3a') + `<g fill="#6cf06c">${['..#.....#..', '...#...#...', '..#######..', '.##.###.##.', '###########', '#.#######.#', '#.#.....#.#', '...##.##...'].map((row, y) => [...row].map((ch, x) => ch === '#' ? `<rect x="${42 + x * 10}" y="${26 + y * 10}" width="10" height="10"/>` : '').join('')).join('')}</g>`,
  bullbear: () => bg('#fff0d6', '#ffd9a0') + `<path d="M24 120q8 -50 50 -40l8 40z" fill="#c0392b" stroke="${INK}" stroke-width="3"/><path d="M28 86q-14 -18 -4 -30M72 80q14 -20 6 -34" stroke="${INK}" stroke-width="5" fill="none"/><path d="M176 120q-8 -50 -50 -40l-8 40z" fill="#6b4a2f" stroke="${INK}" stroke-width="3"/><circle cx="134" cy="80" r="8" fill="#6b4a2f" stroke="${INK}" stroke-width="2.5"/><circle cx="162" cy="86" r="8" fill="#6b4a2f" stroke="${INK}" stroke-width="2.5"/><path d="M90 26l20 20M110 26l-20 20" stroke="#222" stroke-width="3"/>`,
  banana: () => bg('#e6fff4', '#c8f0e0') + `<path d="M50 100q30 40 100 -30q-60 20 -100 -20q-6 36 0 50z" fill="#ffd93d" stroke="${INK}" stroke-width="3"/><path d="M148 70l8 -8" stroke="#6b4a2f" stroke-width="6"/><path d="M30 126h140" stroke="#06a06f" stroke-width="3"/><path d="M30 126l30 -16l30 8l30 -26l30 10l20 -18" stroke="#06a06f" stroke-width="4" fill="none"/>`,
  chart_up: () => bg('#0f2a1f', '#0a1a14') + `<path d="M20 20v110h170" stroke="#456" stroke-width="2" fill="none"/><path d="M26 118l24 -10l18 8l24 -30l16 10l26 -42l20 12l26 -44" stroke="#2ee59d" stroke-width="5" fill="none"/><path d="M158 38l20 -4l-6 18" fill="#2ee59d"/><path d="M170 22l12 6l-4 12" stroke="#2ee59d" stroke-width="5" fill="none"/>`,
  chart_down: () => bg('#2a0f12', '#1a0a0c') + `<path d="M20 20v110h170" stroke="#645" stroke-width="2" fill="none"/><path d="M26 32l24 14l18 -8l24 34l16 -10l26 42l20 -12l26 44" stroke="#ff5a5a" stroke-width="5" fill="none"/><circle cx="160" cy="46" r="20" fill="#fff"/><path d="M148 40l8 6m8 0l8 -6" stroke="${INK}" stroke-width="3"/><ellipse cx="160" cy="56" rx="5" ry="7" fill="${INK}"/><text x="160" y="90" font-size="10" fill="#ff8a8a" text-anchor="middle" font-weight="800">-87%</text>`,
  rocket: () => bg('#0b0b2a', '#24246a') + `<circle cx="30" cy="30" r="1.5" fill="#fff"/><circle cx="170" cy="50" r="1.5" fill="#fff"/><circle cx="150" cy="110" r="1.5" fill="#fff"/><path d="M100 18q26 30 20 74h-40q-6 -44 20 -74z" fill="#eee" stroke="${INK}" stroke-width="3"/><circle cx="100" cy="58" r="10" fill="#7fc4f0" stroke="${INK}" stroke-width="2.5"/><path d="M80 80l-18 22l20 -6zM120 80l18 22l-20 -6z" fill="#e53935" stroke="${INK}" stroke-width="2.5"/><path d="M88 92q12 40 24 0q-12 -8 -24 0z" fill="#ff9f1c"/>`,
  sandwich: () => bg('#e6f2e0', '#c8e0c0') + `<rect x="46" y="62" width="108" height="14" rx="6" fill="#e0a55a" stroke="${INK}" stroke-width="3"/><rect x="40" y="76" width="120" height="8" fill="#4caf50"/><rect x="46" y="84" width="108" height="10" fill="#e5533d"/><rect x="46" y="94" width="108" height="14" rx="6" fill="#e0a55a" stroke="${INK}" stroke-width="3"/>`,
  selfie: () => bg('#ffd1e8', '#ffb3d9') + person(100, 74, 'smug', { shirt: '#ff6fb0', hair: '#e8c040' }) + `<rect x="130" y="40" width="40" height="64" rx="6" fill="#222" stroke="#666" stroke-width="2"/><circle cx="150" cy="48" r="3" fill="#555"/><path d="M20 30l4 8l8 4l-8 4l-4 8l-4 -8l-8 -4l8 -4zM170 20l3 6l6 3l-6 3l-3 6l-3 -6l-6 -3l6 -3z" fill="#fff"/>`,
  island_cash: () => bg('#8fe0ff', '#c6f2ff') + `<ellipse cx="100" cy="128" rx="80" ry="22" fill="#f0d890"/><path d="M96 128q-4 -50 8 -82" stroke="#7a5230" stroke-width="7" fill="none"/><path d="M104 46q-30 -14 -46 8q22 -6 46 -8zM104 46q30 -14 46 8q-22 -6 -46 -8zM104 46q-10 -26 -34 -26q22 6 34 26zM104 46q10 -26 34 -26q-22 6 -34 26z" fill="#4caf50" stroke="${INK}" stroke-width="1.5"/><rect x="26" y="96" width="34" height="18" fill="#6bb04a" stroke="${INK}" stroke-width="2" transform="rotate(-10 43 105)"/><text x="43" y="109" font-size="11" text-anchor="middle" fill="#fff" font-weight="800" transform="rotate(-10 43 105)">$$$</text>`,
  mountain: () => bg('#ffb36b', '#ffe0a0') + `<circle cx="150" cy="50" r="22" fill="#fff3b0"/><path d="M0 130l60 -80l30 40l40 -60l70 100z" fill="#5a6a8a" stroke="${INK}" stroke-width="3"/><path d="M60 50l-12 16l12 -6l10 8zM130 30l-14 20l14 -6l12 10z" fill="#fff"/>` + `<path d="M80 130l12 -20l8 10" stroke="${INK}" stroke-width="3" fill="none"/>`,
  runner: () => bg('#8a6aa8', '#e0a0b8') + ground('#3a2a3a', 122) + `<circle cx="100" cy="46" r="12" fill="${SK}" stroke="${INK}" stroke-width="2.5"/><path d="M100 58l-6 30l-20 14M94 88l18 18l10 20M100 62l-24 14M100 62l24 -4" stroke="#e53935" stroke-width="8" stroke-linecap="round" fill="none"/><text x="100" y="20" font-size="14" text-anchor="middle" fill="#fff" font-weight="800">5:00 AM</text>`,
  book_fire: () => bg('#f5e6c8', '#e0c898') + `<path d="M40 40h56v90h-56z M104 40h56v90h-56z" fill="#fff" stroke="${INK}" stroke-width="3"/><path d="M50 60h36M50 74h36M50 88h28M114 60h36M114 74h36M114 88h28" stroke="#999" stroke-width="3"/><path d="M96 40l4 0v90h-4z" fill="#a0662a"/><path d="M60 40q10 -24 20 -4q6 -22 20 0q10 -24 24 -4q10 -12 16 8z" fill="#ff8a1f" stroke="#c0392b" stroke-width="2"/>`,
  lion_suit: () => bg('#ffe0a0', '#ffc070') + `<circle cx="100" cy="64" r="44" fill="#c0702a" stroke="${INK}" stroke-width="3"/><circle cx="100" cy="64" r="30" fill="#f0c060" stroke="${INK}" stroke-width="2.5"/>${eyes(100, 58, 11, 'smug')}<path d="M94 70h12l-6 6z" fill="#6a3a1a"/><path d="M100 76q-8 8 -14 2M100 76q8 8 14 2" stroke="${INK}" stroke-width="2" fill="none"/><path d="M70 106l30 40l30 -40z" fill="#222"/><path d="M96 110l4 14l4 -14z" fill="#c0392b"/>`,
  couple: () => bg('#ffd9e6', '#ffc0d4') + person(66, 80, 'happy', { shirt: '#4a6fa5' }) + person(136, 80, 'happy', { shirt: '#e0609a', hair: '#e8c040' }) + `<path d="M100 36q-14 -16 -22 0q0 12 22 26q22 -14 22 -26q-8 -16 -22 0z" fill="#e53935" stroke="${INK}" stroke-width="2"/>`,
  roses: () => bg('#3a1a2a', '#6a2a44') + [30, 60, 90, 120, 150, 180].map((x, i) => `<circle cx="${x}" cy="${40 + (i % 3) * 30}" r="14" fill="#e53935" stroke="#7a0f1a" stroke-width="2"/><path d="M${x - 6} ${40 + (i % 3) * 30}q6 -8 12 0q-6 6 -12 0z" fill="#b71c2a"/>`).join('') + `<circle cx="60" cy="116" r="14" fill="#e53935"/><circle cx="100" cy="124" r="14" fill="#e53935"/><circle cx="140" cy="116" r="14" fill="#e53935"/>`,
  ring: () => bg('#d4e8ff', '#fff0f6') + `<circle cx="100" cy="94" r="30" fill="none" stroke="#ffd93d" stroke-width="10"/><path d="M84 50l16 -20l16 20l-16 20z" fill="#7fe6ff" stroke="${INK}" stroke-width="3"/><path d="M84 50h32M100 30v40" stroke="#fff" stroke-width="2"/>`,
  tractor: () => bg('#e8f2ff', '#cfe0f5') + `<path d="M0 118q50 -14 100 0t100 -6v38H0z" fill="#fff"/><path d="M10 20l3 6M40 10l3 6M70 30l3 6M150 14l3 6M180 36l3 6" stroke="#fff" stroke-width="3"/><rect x="60" y="74" width="62" height="32" fill="#3d8a3a" stroke="${INK}" stroke-width="3"/><rect x="104" y="52" width="32" height="30" fill="#3d8a3a" stroke="${INK}" stroke-width="3"/><rect x="110" y="58" width="20" height="16" fill="#cfeaff"/><circle cx="76" cy="112" r="20" fill="#222"/><circle cx="76" cy="112" r="8" fill="#ccc"/><circle cx="130" cy="120" r="12" fill="#222"/><circle cx="130" cy="120" r="5" fill="#ccc"/>`,
  bear_bike: () => bg('#d6f0c0', '#9bd080') + ground('#7a6a4a', 118) + `<circle cx="64" cy="108" r="20" fill="none" stroke="${INK}" stroke-width="4"/><circle cx="140" cy="108" r="20" fill="none" stroke="${INK}" stroke-width="4"/><path d="M64 108l30 -34l46 34M94 74h24" stroke="${INK}" stroke-width="4" fill="none"/>` + animalFace(104, 50, '#6b4a2f', 'bear') + `<ellipse cx="102" cy="84" rx="22" ry="20" fill="#6b4a2f" stroke="${INK}" stroke-width="2.5"/>`,
  panda: () => bg('#c8f0d0', '#8fd0a0') + `<rect x="150" y="0" width="14" height="150" fill="#5a8f4a"/><rect x="170" y="0" width="14" height="150" fill="#4a7f3a"/><path d="M30 110l90 -26v-6" stroke="#ccc" stroke-width="0"/><path d="M20 128l110 -50l20 20l-100 40z" fill="#c0603a" stroke="${INK}" stroke-width="2"/>` + `<circle cx="82" cy="60" r="12" fill="#222"/><circle cx="126" cy="60" r="12" fill="#222"/><ellipse cx="104" cy="82" rx="34" ry="30" fill="#fff" stroke="${INK}" stroke-width="2.5"/><ellipse cx="90" cy="78" rx="8" ry="10" fill="#222" transform="rotate(20 90 78)"/><ellipse cx="118" cy="78" rx="8" ry="10" fill="#222" transform="rotate(-20 118 78)"/><circle cx="91" cy="78" r="2.5" fill="#fff"/><circle cx="117" cy="78" r="2.5" fill="#fff"/><ellipse cx="104" cy="92" rx="5" ry="3.5" fill="#222"/>`,
  snail: () => bg('#1b0b3a', '#4a2a8a') + `<circle cx="30" cy="30" r="2" fill="#fff"/><circle cx="170" cy="26" r="2" fill="#fff"/><circle cx="150" cy="120" r="2" fill="#fff"/><circle cx="100" cy="82" r="62" fill="none" stroke="#7a5ad0" stroke-width="2" stroke-dasharray="6 6"/><path d="M70 100q60 10 76 -6v14h-76z" fill="#8ac07a" stroke="${INK}" stroke-width="2.5"/><circle cx="108" cy="86" r="20" fill="#e0a05a" stroke="${INK}" stroke-width="2.5"/><path d="M108 86m-12 0a12 12 0 1 1 12 12" stroke="${INK}" stroke-width="2" fill="none"/><path d="M146 94l6 -22M154 96l10 -18" stroke="#8ac07a" stroke-width="3"/><path d="M70 90h10v-18l-14 0z" fill="none"/><path d="M78 48h40l-6 14h-28z" fill="#222"/><rect x="88" y="38" width="20" height="14" fill="#222"/>`,
  fish_legs: () => bg('#8fd0f0', '#4a9fd0') + `<ellipse cx="100" cy="66" rx="40" ry="22" fill="#ff9f4a" stroke="${INK}" stroke-width="2.5"/><path d="M60 66l-22 -16v32z" fill="#ff7a2a" stroke="${INK}" stroke-width="2.5"/><circle cx="124" cy="60" r="5" fill="#fff" stroke="${INK}"/><circle cx="125" cy="60" r="2" fill="${INK}"/><path d="M90 86l-6 38h14M112 86l6 38h-14" stroke="${INK}" stroke-width="5" fill="none"/><rect x="132" y="94" width="40" height="22" rx="3" fill="#6bb04a" stroke="${INK}" stroke-width="2"/><text x="152" y="109" font-size="11" fill="#fff" text-anchor="middle" font-weight="800">RENT</text>`,
  triangle: () => bg('#1b0b2a', '#3a1a5a') + `<path d="M100 20l56 100h-112z" fill="#ffd93d" stroke="${INK}" stroke-width="3"/><circle cx="100" cy="84" r="20" fill="#fff" stroke="${INK}" stroke-width="2.5"/><circle cx="100" cy="84" r="9" fill="#2e7de0"/><circle cx="100" cy="84" r="4" fill="${INK}"/><path d="M0 50q50 20 100 4t100 14" stroke="#c070ff" stroke-width="2" fill="none" opacity=".6"/>`,
  mirror: () => bg('#3a3a4a', '#1a1a2a') + `<rect x="50" y="14" width="100" height="122" rx="40" fill="#bcd7e8" stroke="#d4af37" stroke-width="6"/>` + person(100, 66, 'smug', { shirt: '#889' }) + `<path d="M62 120q38 -8 76 0" stroke="#fff" stroke-width="0"/><text x="100" y="128" font-size="9" text-anchor="middle" fill="#456">has logged off</text>`,
  butter_cloud: () => bg('#8fc8ff', '#d6eeff') + `<path d="M40 100q-14 -28 20 -30q10 -30 40 -18q26 -18 44 6q30 4 20 36q-30 16 -124 6z" fill="#ffe27a" stroke="${INK}" stroke-width="3"/><path d="M70 86q10 -8 20 0M110 78q10 -8 20 0" stroke="#e0b030" stroke-width="3" fill="none"/>${eyes(100, 86, 14, 'smug')}${mouth(100, 92, 'happy')}`,
  seven_tooth: () => bg('#ffd1a8', '#ffb078') + `<text x="100" y="124" font-size="130" text-anchor="middle" font-weight="900" fill="#fff" stroke="${INK}" stroke-width="4" font-family="Arial Black, Impact, sans-serif">7</text><rect x="104" y="100" width="12" height="16" fill="#ffd1a8"/><path d="M110 118l4 14l4 -14" stroke="#fff" stroke-width="3" fill="none"/><text x="100" y="146" font-size="10" text-anchor="middle" fill="#733" font-weight="700">(tooth fairy has been notified)</text>`,
  panda_dumpling: () => bg('#fff0d6', '#ffd9a0') + `<g transform="translate(0 -20)">${food.dumpling}</g>` + `<g transform="translate(0 -10)"><rect x="20" y="100" width="160" height="14" fill="#c0a060" stroke="${INK}" stroke-width="2"/></g>`,
  slide_panda: () => bg('#bfe6ff', '#e8f6ff') + `<path d="M20 36q70 10 90 70l30 30" stroke="#e0a030" stroke-width="12" fill="none"/><circle cx="76" cy="70" r="12" fill="#222"/><circle cx="116" cy="70" r="12" fill="#222"/><ellipse cx="96" cy="86" rx="28" ry="24" fill="#fff" stroke="${INK}" stroke-width="2.5"/><ellipse cx="86" cy="84" rx="6" ry="8" fill="#222"/><ellipse cx="106" cy="84" rx="6" ry="8" fill="#222"/><ellipse cx="96" cy="94" rx="4" ry="3" fill="#222"/>`,
  boss: () => bg('#c8c8d0', '#9a9aa8') + person(100, 70, 'shock', { shirt: '#222', hair: '#aaa', sweat: true }) + `<rect x="130" y="20" width="56" height="30" rx="4" fill="#fff" stroke="${INK}" stroke-width="2"/><text x="158" y="40" font-size="12" text-anchor="middle" font-weight="800" fill="#c0392b">???</text>`,
  scroll_doom: () => bg('#2b0f3a', '#0f0f20') + person(100, 70, 'dead', { shirt: '#5a5a7a' }) + `<rect x="80" y="98" width="40" height="64" rx="6" fill="#111" stroke="#888" stroke-width="2"/><rect x="85" y="103" width="30" height="48" fill="#3a6ad0"/>`,
};

// food scenes that wrap the dishes in a nice background
['pizza', 'noodles', 'burger', 'salad', 'donut', 'dumpling'].forEach(k => {
  SCENES['food_' + k] = () => bg('#fff0d6', '#ffd9a0') + ground('#e0b27a', 124) + food[k];
});

const ART_MOODS = ['tired', 'flat', 'smug', 'shock', 'happy', 'sad'];

function artSvg(key, seed = 0) {
  let fn = SCENES[key];
  let body;
  if (!fn) body = SCENES.desk_person('tired');
  else body = key === 'desk_person' ? fn(ART_MOODS[seed % ART_MOODS.length]) : fn();
  return `<svg viewBox="0 0 200 150" preserveAspectRatio="xMidYMid slice" xmlns="http://www.w3.org/2000/svg">${body}</svg>`;
}

// ---------------------------------------------------------------- meme formats
const NAMES = ['xX_CoffeeGoblin_Xx', 'mike.from.accounting', 'brainrot.daily', 'chaos.office', 'sarah_but_tired', 'Dave (Dave)', 'the_real_gary', 'meme.lord.69', 'janet.reposts', 'ur.mom.lol', 'tiredintern', 'cringe.archive'];
const FACES = ['#ff6b6b', '#4ecdc4', '#ffd93d', '#9b5de5', '#4a90e2', '#ff9f1c'];
const hash = n => { let x = (n * 2654435761) >>> 0; x ^= x >>> 15; return x >>> 0; };
const pickSeed = (arr, seed, off = 0) => arr[hash(seed + off * 7919) % arr.length];
const kfmt = n => n >= 1e6 ? (n / 1e6).toFixed(1) + 'M' : n >= 1e3 ? (n / 1e3).toFixed(1) + 'K' : String(n);
const countFor = (seed, off, lo, hi) => lo + (hash(seed + off * 131) % (hi - lo));
const esc = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

function splitCaption(text) {
  const words = text.toUpperCase().split(' ');
  if (words.length < 4) return [text.toUpperCase(), ''];
  const mid = Math.ceil(words.length / 2);
  return [words.slice(0, mid).join(' '), words.slice(mid).join(' ')];
}

const avatar = (seed, name) => `<span class="avatar" style="background:${pickSeed(FACES, seed, 3)}">${esc(name[0].toUpperCase())}</span>`;

const FORMAT_RENDER = {
  macro: m => {
    const [t, b] = splitCaption(m.caption);
    return `<div class="tpl macro"><div class="art">${artSvg(m.art, m.id)}</div><div class="imp top">${esc(t)}</div><div class="imp bot">${esc(b)}</div></div>`;
  },
  tweet: m => {
    const n = pickSeed(NAMES, m.id);
    return `<div class="tpl tweet"><div class="tw-head">${avatar(m.id, n)}<div><b>${esc(n)}</b> <span class="verified">✔</span><div class="sub">@${esc(n.toLowerCase().replace(/[^a-z0-9_]/g, ''))}</div></div><span class="logo-x">𝕏</span></div>
      <div class="tw-text">${esc(m.caption)}</div><div class="art round">${artSvg(m.art, m.id)}</div>
      <div class="tw-stats"><span>💬 ${kfmt(countFor(m.id, 1, 40, 9000))}</span><span>🔁 ${kfmt(countFor(m.id, 2, 200, 90000))}</span><span>♥ ${kfmt(countFor(m.id, 3, 1000, 900000))}</span></div></div>`;
  },
  facebook: m => {
    const n = pickSeed(['Linda Kowalski', 'Big Mike', 'Grandma Rosa', 'Dave Funnyguy', 'Barbara Q. Smith'], m.id);
    return `<div class="tpl fb"><div class="fb-head">${avatar(m.id, n)}<div><b>${esc(n)}</b><div class="sub">${countFor(m.id, 4, 1, 23)}h · 🌍</div></div></div>
      <div class="fb-text">${esc(m.caption)} 😂😂 <b>SHARE if you agree!!</b></div><div class="art">${artSvg(m.art, m.id)}</div>
      <div class="fb-bar"><span>👍❤️ ${kfmt(countFor(m.id, 5, 30, 40000))}</span><span>${countFor(m.id, 6, 2, 900)} comments · ${countFor(m.id, 7, 1, 2000)} shares</span></div>
      <div class="fb-actions"><span>👍 Like</span><span>💬 Comment</span><span>↪ Share</span></div></div>`;
  },
  insta: m => {
    const n = pickSeed(NAMES, m.id, 1);
    return `<div class="tpl ig"><div class="ig-head"><span class="ring">${avatar(m.id, n)}</span><b>${esc(n.split('.')[0])}</b><span class="dots">•••</span></div>
      <div class="art">${artSvg(m.art, m.id)}</div><div class="ig-actions">♡ 💬 ➤<span class="save">🔖</span></div>
      <div class="ig-likes">${kfmt(countFor(m.id, 8, 200, 2000000))} likes</div><div class="ig-cap"><b>${esc(n.split('.')[0])}</b> ${esc(m.caption)} <span class="tag">#relatable #mood #fyp</span></div></div>`;
  },
  twopanel: m => {
    const bad = pickSeed(['Doing actual work', 'Replying to emails', 'Sleeping 8 hours', 'Going outside', 'Drinking water', 'Touching grass'], m.id);
    return `<div class="tpl two"><div class="panel no"><div class="art">${artSvg('desk_person', 0)}</div><div class="pt">${esc(bad)}</div></div><div class="panel yes"><div class="art">${artSvg(m.art, m.id)}</div><div class="pt">${esc(m.caption)}</div></div></div>`;
  },
  brain: m => {
    const tiers = [pickSeed(['Check the news', 'Open email', 'Look at a spreadsheet'], m.id), 'Scroll for a few minutes', 'Scroll all day', m.caption];
    return `<div class="tpl brain">${tiers.map((t, i) => `<div class="tier t${i}"><div class="pt">${esc(t)}</div><div class="bico">${['🧠', '🧠', '✨🧠✨', '🌌🧠🌌'][i]}</div></div>`).join('')}<div class="art side">${artSvg(m.art, m.id)}</div></div>`;
  },
  chat: m => {
    const a = pickSeed(NAMES, m.id, 2).split('.')[0], b = pickSeed(NAMES, m.id, 5).split('.')[0];
    return `<div class="tpl chat"><div class="chat-head">‹ <b>work group 💼</b> <span class="sub">12 members</span></div>
      <div class="bubble l"><b>${esc(a)}</b>${esc(pickSeed(['anyone seen the report??', 'did you see the thing', 'meeting moved again', 'who ate my yogurt'], m.id))}</div>
      <div class="bubble r">${esc(m.caption)}<div class="art">${artSvg(m.art, m.id)}</div></div>
      <div class="bubble l"><b>${esc(b)}</b>😭😭😭 stop</div></div>`;
  },
  reddit: m => {
    const sub = pickSeed(['r/memes', 'r/mildlyinfuriating', 'r/me_irl', 'r/wholesome', 'r/antiwork'], m.id);
    return `<div class="tpl reddit"><div class="rd-vote">▲<b>${kfmt(countFor(m.id, 9, 400, 90000))}</b>▼</div><div class="rd-main"><div class="sub"><b>${sub}</b> · u/${esc(pickSeed(NAMES, m.id, 4).split('.')[0])}</div>
      <div class="rd-title">${esc(m.caption)}</div><div class="art">${artSvg(m.art, m.id)}</div><div class="sub">💬 ${kfmt(countFor(m.id, 10, 20, 6000))} comments</div></div></div>`;
  },
  gifcap: m => `<div class="tpl gifcap"><div class="gc-text">${esc(m.caption)}</div><div class="art anim">${artSvg(m.art, m.id)}<span class="gifbadge">GIF</span></div></div>`,
  tiktok: m => {
    const n = pickSeed(NAMES, m.id, 6);
    return `<div class="tpl tiktok"><div class="art">${artSvg(m.art, m.id)}</div>
      <div class="tt-side"><span>${avatar(m.id, n)}</span><span>♥<small>${kfmt(countFor(m.id, 11, 1000, 5000000))}</small></span><span>💬<small>${kfmt(countFor(m.id, 12, 100, 90000))}</small></span><span>➤<small>Share</small></span></div>
      <div class="tt-sub"><span class="w1">${esc(m.caption)}</span></div>
      <div class="tt-info"><b>@${esc(n)}</b><div>${esc(m.caption.split(' ').slice(0, 5).join(' '))}… <span class="tag">#fyp #foryou</span></div><div class="music">♫ original sound - ${esc(n)}</div></div></div>`;
  },
  reel: m => {
    const n = pickSeed(NAMES, m.id, 7).split('.')[0];
    return `<div class="tpl reel"><div class="art anim">${artSvg(m.art, m.id)}</div><div class="reel-top">Reels</div>
      <div class="tt-side"><span>♡<small>${kfmt(countFor(m.id, 13, 1000, 900000))}</small></span><span>💬<small>${kfmt(countFor(m.id, 14, 100, 9000))}</small></span><span>➤</span><span>⋮</span></div>
      <div class="reel-cap"><span class="ring">${avatar(m.id, n)}</span><b>${esc(n)}</b> <span class="follow">Follow</span><div>${esc(m.caption)}</div></div></div>`;
  },
  news: m => `<div class="tpl news"><div class="art">${artSvg(m.art, m.id)}</div><div class="live">● LIVE</div><div class="news-bar"><span class="breaking">BREAKING</span><span class="headline">${esc(m.caption)}</span></div><div class="ticker"><span>${esc(pickSeed(['EXPERTS BAFFLED', 'LOCAL MAN SAYS "HONESTLY, SAME"', 'MORE ON THIS STORY AT 11', 'NO ONE KNOWS WHY'], m.id))} ••• ${esc(pickSeed(['OFFICE COFFEE SHORTAGE CONTINUES', 'SCIENTISTS SHRUG', 'MONDAY STILL EXISTS'], m.id, 2))}</span></div></div>`,
};

const FORMATS_BY_KIND = {
  picture: [['macro', 3], ['tweet', 3], ['facebook', 2], ['insta', 3], ['twopanel', 2], ['brain', 1.5], ['chat', 2], ['reddit', 2]],
  gif:     [['gifcap', 4], ['macro', 2]],
  video:   [['tiktok', 5], ['reel', 3], ['news', 1.5]],
};

function pickTemplate(kind) {
  const list = FORMATS_BY_KIND[kind];
  const total = list.reduce((s, e) => s + e[1], 0);
  let r = Math.random() * total;
  for (const [k, w] of list) { r -= w; if (r <= 0) return k; }
  return list[0][0];
}

function renderMemeBody(m) { return FORMAT_RENDER[m.template](m); }
