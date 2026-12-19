// All static game content lives here: memes, categories, phones, platforms, colleagues, upgrades.
'use strict';

// vibe: 1 = good, -1 = bad, -2 = very bad, 0 = mixed (rolled when the meme appears)
// effect: the debuff applied when a bad version of this category is seen
const CATEGORIES = {
  funny:        { name: 'Funny',        vibe: 1,  weight: 14, color: '#ffd166' },
  dark:         { name: 'Dark Humor',   vibe: 1,  weight: 8,  color: '#6c5b7b' },
  conspiracy:   { name: 'Conspiracy',   vibe: 0,  weight: 7,  color: '#2a9d8f', effect: { id: 'paranoid', name: 'Paranoid', icon: '🕵️', dur: 10, eye: 15, view: 1.15 } },
  sad:          { name: 'Sad',          vibe: -1, weight: 6,  color: '#577590', effect: { id: 'sad', name: 'Sad', icon: '😢', dur: 10, view: 1.25 } },
  war:          { name: 'War',          vibe: -1, weight: 4,  color: '#7f5539', effect: { id: 'anxious', name: 'Anxious', icon: '😰', dur: 10, view: 1.25 } },
  peace:        { name: 'Peace',        vibe: 1,  weight: 6,  color: '#90be6d' },
  games:        { name: 'Games',        vibe: -1, weight: 7,  color: '#4361ee', effect: { id: 'gamer', name: 'Wants to play games', icon: '🎮', dur: 10, credits: 0.8 } },
  stocks:       { name: 'Stock Market', vibe: 0,  weight: 6,  color: '#06d6a0', effect: { id: 'portfolio', name: 'Portfolio down', icon: '📉', dur: 8, credits: 0.7 } },
  influencers:  { name: 'Influencers',  vibe: -2, weight: 6,  color: '#f72585', effect: { id: 'cringe', name: 'Cringe', icon: '😬', dur: 12, view: 1.5, thumb: 12 } },
  motivational: { name: 'Motivational', vibe: -1, weight: 5,  color: '#ff9f1c', effect: { id: 'motivated', name: 'Motivated (gross)', icon: '💪', dur: 12, view: 1.6 } },
  food:         { name: 'Food',         vibe: 0,  weight: 7,  color: '#e76f51', effect: { id: 'hungry', name: 'Hungry', icon: '🤤', dur: 10, credits: 0.75 } },
  animals:      { name: 'Animals',      vibe: 1,  weight: 12, color: '#bc6c25' },
  couples:      { name: 'Couples',      vibe: -2, weight: 5,  color: '#e5989b', effect: { id: 'lonely', name: 'Lonely', icon: '💔', dur: 12, view: 1.5, credits: 0.7 } },
};

// Base meme pool: [emoji visual, caption]
const MEMES = {
  funny: [
    ['🦆🔪', 'POV: the duck knows what you did'],
    ['🧦🧦🧦', 'me pretending the laundry is "decor"'],
    ['🐸☕', 'monday? never heard of her'],
    ['🥔📺', 'my brain cell watching me open the 400th meme'],
    ['🧍‍♂️🚪', 'when you walk into a room and forget why: the sequel'],
    ['🍞🦶', 'bread feet. that is the whole meme.'],
    ['🤖🎤', 'the printer when you need it urgently: *beep boop no*'],
  ],
  dark: [
    ['💀📅', 'my calendar after "quick sync" #7'],
    ['⚰️💼', 'retirement plan: vibes'],
    ['🔥🏠', 'this is fine, says the guy who is me'],
    ['🧟📧', 'reply-all at 4:59 PM'],
    ['🕳️🚶', 'me walking into the void of another meeting'],
  ],
  conspiracy: [
    ['🐦📡', 'birds are just pigeon-shaped wifi routers. think about it.'],
    ['🌕🧀', 'nobody has ever eaten the moon. suspicious.'],
    ['🦒🚫', 'giraffes are too tall to be real'],
    ['📎👁️', 'the stapler has been watching since 2019'],
    ['🧂🌊', 'the ocean is just soup with no ingredients'],
  ],
  sad: [
    ['🌧️🐕', 'he waited at the door every day'],
    ['🎈😢', 'the balloon just floated away. no one noticed.'],
    ['🍦⬇️', 'first lick. ice cream on the floor.'],
    ['🪴🥀', 'the office plant gave up'],
  ],
  war: [
    ['🪖📰', 'breaking news you did not need today'],
    ['💣🗺️', 'map with too many red arrows'],
    ['🚁🌫️', 'grainy footage, ominous music'],
  ],
  peace: [
    ['🕊️🌅', 'a dove, a sunset, nothing else. bliss.'],
    ['🌻🐝', 'the bee and the flower are friends'],
    ['🏞️🎣', 'a guy fishing, catching nothing, totally happy'],
    ['🫖🌿', 'tea. leaves. silence.'],
  ],
  games: [
    ['🎮🔥', 'new patch dropped (you are at work)'],
    ['🏆😭', 'one more match... 6 hours ago'],
    ['🧱⛏️', 'built a whole castle instead of the quarterly report'],
    ['🕹️👾', 'speedrunner skips entire level with one jump'],
  ],
  stocks: [
    ['📈🚀', 'TO THE MOON (it is a sandwich company)'],
    ['📉🤡', 'bought the top. again.'],
    ['🐂🐻', 'bulls vs bears, no one wins'],
    ['💹🍌', 'banana index up 3%'],
  ],
  influencers: [
    ['🤳✨', '"just woke up like this" (4 hours of makeup)'],
    ['🏝️💸', 'quit my job to sell you this course'],
    ['🥤😮', 'trying the 9,000 calorie challenge!!!'],
    ['💅📦', 'unboxing 40 things nobody needs'],
  ],
  motivational: [
    ['🏔️💪', 'RISE AND GRIND. you could be doing more.'],
    ['🌄🏃', 'at 5 AM I run 30 km. what did YOU do?'],
    ['📚🔥', 'read 1 book a day to become a CEO'],
    ['🦁👔', 'lions do not scroll memes'],
  ],
  food: [
    ['🍕🧀', 'cheese pull that lasts 11 seconds'],
    ['🍜🌙', 'midnight noodles hit different'],
    ['🍔🍔🍔', 'triple burger, zero regrets'],
    ['🥗😐', 'salad. just a salad.'],
    ['🍩☕', 'donut and coffee, perfect pair'],
  ],
  animals: [
    ['🐈📦', 'if it fits, it sits'],
    ['🐕🎾', 'he brought the ball back 400 times. good boy.'],
    ['🦦🤝', 'otters holding hands while sleeping'],
    ['🐹🥜', 'hamster stuffing 30 nuts in its cheeks'],
    ['🐧🚶', 'penguin waddle compilation'],
    ['🦜🗣️', 'parrot says your boss\'s name. perfectly.'],
  ],
  couples: [
    ['💑🌹', 'my boyfriend surprised me with 900 roses'],
    ['👫🏖️', 'us on our 14th anniversary trip this year'],
    ['💍✨', 'she said yes (in a hot air balloon)'],
    ['🥰📸', 'couple matching outfits, day 365'],
  ],
};

// Regional / weird meme pools, unlocked in the shop. Mixed into the feed once unlocked.
const REGIONS = {
  china: {
    name: 'Chinese memes', icon: '🇨🇳', mult: 1.8, chance: 0.25, cost: 250,
    memes: [
      ['funny', '🐼🛌', '躺平 — lying flat is a lifestyle'],
      ['funny', '🍵😑', '"多喝热水" — drink hot water (fixes everything)'],
      ['animals', '🐼🎋', 'panda falls off slide, gets back up, falls again'],
      ['food', '🥟🥟', 'grandma made 300 dumplings for 2 people'],
      ['stocks', '📊🧧', 'red envelope economics'],
    ],
  },
  russia: {
    name: 'Russian memes', icon: '🇷🇺', mult: 2.5, chance: 0.25, cost: 900,
    memes: [
      ['funny', '🚜❄️', 'tractor in the snow, driver unbothered'],
      ['dark', '🥶🏚️', 'apartment block at -30, still going to work'],
      ['animals', '🐻🚲', 'bear on a bicycle. no context.'],
      ['funny', '🥒🫙', 'grandpa pickled the entire garden'],
      ['conspiracy', '🛰️🥔', 'satellite made of potatoes, allegedly'],
    ],
  },
  void: {
    name: 'Memes no one has seen', icon: '🌀', mult: 5, chance: 0.3, cost: 6000,
    memes: [
      ['funny', '🐟🦵💸', 'a fish with legs pays your rent'],
      ['conspiracy', '🫥🔺', 'the triangle remembers you'],
      ['dark', '🪞🫠', 'your reflection logged off early'],
      ['animals', '🐌🎩🌌', 'snail in a top hat orbiting a sock'],
      ['peace', '☁️🧈', 'butter cloud. it is warm there.'],
      ['funny', '🔢🦷', 'the number 7 lost a tooth'],
    ],
  },
};

const FORMATS = {
  picture: { name: 'Picture', icon: '🖼️', minView: 1.0 },
  gif:     { name: 'GIF',     icon: '🎞️', minView: 1.6 },
  video:   { name: 'Video',   icon: '▶️', minView: 0 }, // 25% of duration, set per meme
};

// Phones: replace each other. Battery in seconds.
const PHONES = [
  { id: 'brick',    name: 'Nokla Brick',   icon: '📟', battery: 45,  slots: 0, gray: true,  credit: 0.6, cost: 0,
    desc: 'Buttons. Gray memes only. Unbreakable.' },
  { id: 'fruit',    name: 'Fruitphone',    icon: '📱', battery: 70,  slots: 0, gray: false, credit: 1,   cost: 120,
    desc: 'Colour! Touch screen! Memes in full HD.' },
  { id: 'tank',     name: 'Tank3 Pro',     icon: '🔋', battery: 160, slots: 0, gray: false, credit: 1,   cost: 600,
    desc: 'Weighs 2 kg. Battery lasts forever.' },
  { id: 'tablet',   name: 'Tablet',        icon: '💻', battery: 140, slots: 1, gray: false, credit: 1.2, cost: 2500,
    desc: 'Huge screen: +1 meme at the same time.' },
  { id: 'foldable', name: 'Foldable Ultra',icon: '📲', battery: 200, slots: 2, gray: false, credit: 1.5, cost: 12000,
    desc: 'Unfolds twice. +2 memes at the same time.' },
];

// Platforms: the app you scroll on. You can switch between unlocked ones during a run.
const PLATFORMS = [
  { id: 'taktak',   name: 'TakTak',      mult: 1,   cost: 0,     color: '#ff2d55' },
  { id: 'reelz',    name: 'Reelz',       mult: 1.6, cost: 150,   color: '#c13584' },
  { id: 'shortz',   name: 'Shortz',      mult: 2.4, cost: 700,   color: '#ff0000' },
  { id: 'brainrot', name: 'Brainrot.tv', mult: 4,   cost: 4000,  color: '#7b2cbf' },
];

// Colleagues: likes/dislikes are hidden at first; the bio gives hints.
const COLLEAGUES = [
  { id: 'gary',   name: 'Gary',   role: 'Accounting', face: '🧔', bio: 'Checks his portfolio every 5 min. Always eating.',
    likes: ['stocks', 'food', 'funny'], hates: ['couples', 'influencers', 'motivational'] },
  { id: 'brenda', name: 'Brenda', role: 'HR',         face: '👩‍💼', bio: 'Has 3 cats. Puts inspirational posters everywhere.',
    likes: ['animals', 'peace', 'motivational'], hates: ['dark', 'conspiracy', 'war'] },
  { id: 'kevin',  name: 'Kevin',  role: 'Intern',     face: '🧑‍🎓', bio: 'Streams at night. Wants to be famous.',
    likes: ['games', 'influencers', 'funny'], hates: ['sad', 'stocks', 'peace'] },
  { id: 'olga',   name: 'Olga',   role: 'IT',         face: '👩‍💻', bio: 'Trusts no one. Especially the router.',
    likes: ['conspiracy', 'dark', 'games'], hates: ['motivational', 'couples', 'food'] },
];

// Repeatable upgrades. cost(level) = base * growth^level
const UPGRADES = [
  { id: 'thumbSpeed', name: 'Speed Thumb',       icon: '⚡', base: 15,  growth: 1.6, max: 10,
    desc: lvl => `Memes need ${Math.round((1 - viewTimeMult(lvl)) * 100)}% less watch time.` },
  { id: 'efficiency', name: 'Meme Appreciation', icon: '🧠', base: 20,  growth: 1.55, max: 25,
    desc: lvl => `+${lvl * 25}% credits per meme.` },
  { id: 'screen',     name: 'Split Screen',      icon: '🪟', base: 80,  growth: 3.2, max: 3,
    desc: lvl => `Watch ${1 + lvl} memes at the same time.` },
  { id: 'battery',    name: 'Power Bank',        icon: '🔌', base: 25,  growth: 1.7, max: 10,
    desc: lvl => `+${lvl * 15}% battery.` },
  { id: 'stretch',    name: 'Thumb Yoga',        icon: '🧘', base: 20,  growth: 1.6, max: 10,
    desc: lvl => `Thumb pain per scroll -${Math.round((1 - Math.pow(0.85, lvl)) * 100)}%.` },
  { id: 'eyedrops',   name: 'Eye Drops',         icon: '💧', base: 30,  growth: 1.7, max: 8,
    desc: lvl => `Eye strain -${Math.round((1 - Math.pow(0.82, lvl)) * 100)}%.` },
  { id: 'filter',     name: 'Algorithm Training',icon: '🎯', base: 60,  growth: 1.9, max: 6,
    desc: lvl => `${lvl * 10}% chance to skip bad-vibe memes.` },
  { id: 'oldPhone',   name: 'Old Phone (broken screen)', icon: '📱', base: 100, growth: 1.8, max: 10,
    desc: lvl => lvl === 0 ? 'Auto-scrolls memes in the background.' : `Auto-scrolls 1 meme every ${oldPhoneInterval(lvl).toFixed(1)}s.` },
];

function viewTimeMult(lvl) { return Math.pow(0.9, lvl); }
function oldPhoneInterval(lvl) { return Math.max(1, 6 * Math.pow(0.85, lvl - 1)); }
