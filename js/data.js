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
    ['duck', 'the duck has seen your browser history'],
    ['cat_scream', 'me when the meeting could have been an email AND it is an email'],
    ['frog', 'monday has entered the chat'],
    ['potato', 'my one braincell watching me open the 400th meme'],
    ['bread', 'bread has feet. nobody is talking about this.'],
    ['goose', 'untitled goose: "so you work here? how about i work here instead"'],
    ['raccoon', 'me at 3am with a bag of chips and zero regrets'],
    ['cat_judge', 'my cat watching me say "five more minutes" for 3 hours'],
    ['capybara', 'capybara has no deadlines. be the capybara.'],
    ['desk_person', 'me explaining to HR why I was "just resting my eyes"'],
    ['seagull', 'seagull stole the fries. seagull has no remorse.'],
    ['nugget', 'chicken nugget in a tiny hat: "i am the CEO now"'],
  ],
  dark: [
    ['skeleton_desk', 'still waiting on that reply to my "quick question"'],
    ['person_void', 'my motivation, my hopes and my dreams: [deleted]'],
    ['fire_room', 'this is fine (my 401k)'],
    ['zombie_mail', 'the email: "per my last email". me: per my last breath'],
    ['coffee_iv', 'coffee is not a personality. it is life support.'],
    ['scroll_doom', 'doing great, just 47 more minutes of scrolling before I start'],
    ['clock', '4:58 PM: "do you have a minute?"'],
    ['sleepy_blob', 'sleep is just a free trial of death and I keep cancelling'],
    ['skeleton_desk', 'the interview said "we are a family" and so was the Addams one'],
    ['mirror', 'looked in the mirror. it said "same shirt again?"'],
  ],
  conspiracy: [
    ['bird_wifi', 'birds are just pigeon-shaped wifi routers. wake up.'],
    ['moon', 'nobody has ever seen the moon and a cheese at the same time'],
    ['giraffe', 'giraffes: too tall to be real. do the math.'],
    ['stapler', 'the stapler has been watching since 2019'],
    ['ocean_soup', 'the ocean is just soup with no ingredients'],
    ['triangle', 'they don\'t want you to know why Mondays exist'],
    ['goose', 'geese are government drones. ever seen a baby goose? exactly.'],
    ['cat_judge', 'cats knock things off tables to test gravity for the aliens'],
  ],
  sad: [
    ['rain_dog', 'he waited at the door every day. he is still waiting.'],
    ['balloon', 'the balloon floated away. no one noticed but me.'],
    ['icecream', 'first lick. gone. that is the whole story.'],
    ['dead_plant', 'the office plant gave up before I did'],
    ['sleepy_blob', 'me: "I\'m fine" my eyes: [loading...]'],
    ['cat_judge', 'the last slice of pizza was eaten by someone else. 9 years ago.'],
  ],
  war: [
    ['war_news', 'breaking news you did not need before your coffee'],
    ['map_arrows', 'map with too many red arrows. again.'],
    ['helicopter_fog', 'grainy footage, ominous music, 4 million views'],
  ],
  peace: [
    ['dove', 'a dove, a sunset, nothing else. bliss.'],
    ['flower_bee', 'the bee and the flower are in a healthy relationship'],
    ['fisher', 'old man fishing. catches nothing. best day of his life.'],
    ['tea', 'tea. leaves. silence. no notifications.'],
    ['capybara', 'capybara sits. orange floats. nothing is wrong.'],
    ['otter', 'otters hold hands while they sleep so they don\'t drift apart'],
  ],
  games: [
    ['gamepad', 'new patch dropped. you are at work. you know what that means.'],
    ['trophy', '"one more match" (6 hours ago)'],
    ['castle', 'built a castle in 3 days, still can\'t file the quarterly report'],
    ['invader', 'speedrunner skips the entire level with a single glitch'],
    ['cat_scream', 'me when the game says "saving, do not turn off console"'],
    ['sleepy_blob', 'bought 400 games, played 3, wishlisted 900 more'],
  ],
  stocks: [
    ['rocket', 'TO THE MOON (it is a sandwich company)'],
    ['chart_down', 'bought the top, sold the bottom. a gift to the market.'],
    ['bullbear', 'bulls vs bears. i am the crab.'],
    ['banana', 'banana index up 3%. analysts: "bananas."'],
    ['person_void', 'my portfolio and I are both on life support'],
    ['island_cash', 'one more green day and I quit and live on an island. (I won\'t)'],
  ],
  influencers: [
    ['selfie', '"just woke up like this" (4 hours of makeup, 3 ring lights)'],
    ['island_cash', 'quit my 9-5 to sell you a course about quitting your 9-5'],
    ['food_burger', 'trying the 9,000 calorie challenge!!! smash that like button!!!'],
    ['selfie', 'unboxing 40 things nobody needs. #gifted'],
    ['lion_suit', 'wake up at 4am. sigma grindset. be a lion. (he sells protein)'],
  ],
  motivational: [
    ['mountain', 'RISE AND GRIND. you could be doing more. always.'],
    ['runner', 'at 5 AM I run 30 km. what did YOU do?'],
    ['book_fire', 'read 1 book a day to become a CEO (the CEO has an assistant)'],
    ['lion_suit', 'lions do not scroll memes. be a lion.'],
    ['boss', 'your boss: "we should all think like owners" (we are not paid like owners)'],
  ],
  food: [
    ['food_pizza', 'cheese pull that lasts 11 seconds. no cuts. no tricks.'],
    ['food_noodles', 'midnight noodles hit different. the soul needs it.'],
    ['food_burger', 'triple burger, zero regrets, 4 napkins'],
    ['food_salad', 'salad. just a salad. nobody asked how it felt.'],
    ['food_donut', 'donut and coffee: the real work-life balance'],
    ['nugget', 'the nugget is not a personality, it is a lifestyle'],
    ['seagull', 'seagull: "sharing is caring, I care a lot"'],
  ],
  animals: [
    ['cat', 'if it fits, it sits. physics does not apply.'],
    ['dog', 'he brought the ball back 400 times. good boy. 10/10.'],
    ['otter', 'otters holding hands while sleeping. protect them at all costs.'],
    ['hamster', 'hamster stuffing 30 nuts in its cheeks. no ragrets.'],
    ['penguin', 'penguin waddle compilation. day 412. still elite.'],
    ['parrot', 'parrot says your boss\'s name. perfectly. at the worst time.'],
    ['capybara', 'every animal is friends with the capybara. every single one.'],
    ['raccoon', 'raccoon washing cotton candy. it disappears. he is sad. so are we.'],
    ['goose', 'goose has entered the building. he has demands.'],
  ],
  couples: [
    ['couple', 'my boyfriend surprised me with 900 roses (he is the florist)'],
    ['couple', 'us on our 14th anniversary trip this year (trip #14!!)'],
    ['ring', 'she said yes (in a hot air balloon over the sea) (I am single)'],
    ['roses', 'couple matching outfits, day 365. adorable and nauseating.'],
    ['couple', 'when your man says "no it\'s fine" and you know it\'s not fine'],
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
