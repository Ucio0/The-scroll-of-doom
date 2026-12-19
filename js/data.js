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

// Base meme pool: [art scene key (see js/art.js), caption]
const MEMES = {
  funny: [
    ['duck', 'POV: the duck knows what you did'],
    ['cat', 'me pretending the laundry is "decor"'],
    ['frog', 'monday? never heard of her'],
    ['potato', 'my brain cell watching me open the 400th meme'],
    ['desk_person', 'when you walk into a room and forget why: the sequel'],
    ['bread', 'bread feet. that is the whole meme.'],
    ['desk_person', 'the printer when you need it urgently: *beep boop no*'],
  ],
  dark: [
    ['scroll_doom', 'my calendar after "quick sync" #7'],
    ['person_void', 'retirement plan: vibes'],
    ['fire_room', 'this is fine, says the guy who is me'],
    ['zombie_mail', 'reply-all at 4:59 PM'],
    ['person_void', 'me walking into the void of another meeting'],
  ],
  conspiracy: [
    ['bird_wifi', 'birds are just pigeon-shaped wifi routers. think about it.'],
    ['moon', 'nobody has ever eaten the moon. suspicious.'],
    ['giraffe', 'giraffes are too tall to be real'],
    ['stapler', 'the stapler has been watching since 2019'],
    ['ocean_soup', 'the ocean is just soup with no ingredients'],
  ],
  sad: [
    ['rain_dog', 'he waited at the door every day'],
    ['balloon', 'the balloon just floated away. no one noticed.'],
    ['icecream', 'first lick. ice cream on the floor.'],
    ['dead_plant', 'the office plant gave up'],
  ],
  war: [
    ['war_news', 'breaking news you did not need today'],
    ['map_arrows', 'map with too many red arrows'],
    ['helicopter_fog', 'grainy footage, ominous music'],
  ],
  peace: [
    ['dove', 'a dove, a sunset, nothing else. bliss.'],
    ['flower_bee', 'the bee and the flower are friends'],
    ['fisher', 'a guy fishing, catching nothing, totally happy'],
    ['tea', 'tea. leaves. silence.'],
  ],
  games: [
    ['gamepad', 'new patch dropped (you are at work)'],
    ['trophy', 'one more match... 6 hours ago'],
    ['castle', 'built a whole castle instead of the quarterly report'],
    ['invader', 'speedrunner skips entire level with one jump'],
  ],
  stocks: [
    ['rocket', 'TO THE MOON (it is a sandwich company)'],
    ['chart_down', 'bought the top. again.'],
    ['bullbear', 'bulls vs bears, no one wins'],
    ['banana', 'banana index up 3%'],
  ],
  influencers: [
    ['selfie', '"just woke up like this" (4 hours of makeup)'],
    ['island_cash', 'quit my job to sell you this course'],
    ['food_burger', 'trying the 9,000 calorie challenge!!!'],
    ['selfie', 'unboxing 40 things nobody needs'],
  ],
  motivational: [
    ['mountain', 'RISE AND GRIND. you could be doing more.'],
    ['runner', 'at 5 AM I run 30 km. what did YOU do?'],
    ['book_fire', 'read 1 book a day to become a CEO'],
    ['lion_suit', 'lions do not scroll memes'],
  ],
  food: [
    ['food_pizza', 'cheese pull that lasts 11 seconds'],
    ['food_noodles', 'midnight noodles hit different'],
    ['food_burger', 'triple burger, zero regrets'],
    ['food_salad', 'salad. just a salad.'],
    ['food_donut', 'donut and coffee, perfect pair'],
  ],
  animals: [
    ['cat', 'if it fits, it sits'],
    ['dog', 'he brought the ball back 400 times. good boy.'],
    ['otter', 'otters holding hands while sleeping'],
    ['hamster', 'hamster stuffing 30 nuts in its cheeks'],
    ['penguin', 'penguin waddle compilation'],
    ['parrot', 'parrot says your boss\'s name. perfectly.'],
  ],
  couples: [
    ['couple', 'my boyfriend surprised me with 900 roses'],
    ['couple', 'us on our 14th anniversary trip this year'],
    ['ring', 'she said yes (in a hot air balloon)'],
    ['roses', 'couple matching outfits, day 365'],
  ],
};

// Regional / weird meme pools, unlocked in the shop. Mixed into the feed once unlocked.
const REGIONS = {
  china: {
    name: 'Chinese memes', icon: '🇨🇳', mult: 1.8, chance: 0.25, cost: 250,
    memes: [
      ['funny', 'panda', '躺平 — lying flat is a lifestyle'],
      ['funny', 'tea', '"多喝热水" — drink hot water (fixes everything)'],
      ['animals', 'slide_panda', 'panda falls off slide, gets back up, falls again'],
      ['food', 'food_dumpling', 'grandma made 300 dumplings for 2 people'],
      ['stocks', 'chart_up', 'red envelope economics'],
    ],
  },
  russia: {
    name: 'Russian memes', icon: '🇷🇺', mult: 2.5, chance: 0.25, cost: 900,
    memes: [
      ['funny', 'tractor', 'tractor in the snow, driver unbothered'],
      ['dark', 'person_void', 'apartment block at -30, still going to work'],
      ['animals', 'bear_bike', 'bear on a bicycle. no context.'],
      ['funny', 'food_salad', 'grandpa pickled the entire garden'],
      ['conspiracy', 'potato', 'satellite made of potatoes, allegedly'],
    ],
  },
  void: {
    name: 'Memes no one has seen', icon: '🌀', mult: 5, chance: 0.3, cost: 6000,
    memes: [
      ['funny', 'fish_legs', 'a fish with legs pays your rent'],
      ['conspiracy', 'triangle', 'the triangle remembers you'],
      ['dark', 'mirror', 'your reflection logged off early'],
      ['animals', 'snail', 'snail in a top hat orbiting a sock'],
      ['peace', 'butter_cloud', 'butter cloud. it is warm there.'],
      ['funny', 'seven_tooth', 'the number 7 lost a tooth'],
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
