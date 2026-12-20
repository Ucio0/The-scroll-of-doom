# The-scroll-of-doom
The scroll of doom game incremental 


## How to play

Open `index.html` in a browser (no build step, no dependencies).

- Scroll with the mouse wheel, a swipe, Space, or the button. You must watch each meme first (pictures 1s, GIFs 1.6s, videos 25% of their length).
- Memes earn credits. Good-vibe categories pay more; bad ones (influencers, couples, motivational...) give debuffs.
- Thumb pain forces a real-work break. Eye strain makes you blink (black bars). When the battery dies the run ends.
- Bored of memes? Press **🏃 Clock out early** under the phone to end the work day right away. You keep every credit earned that day (colleagues who still owe you a meme reply pay out before you leave); the leftover battery is simply unused.
- Spend credits in the upgrade menu: phones, split screen, platforms, meme regions, the old phone auto-scroller.
- Split screen makes the phone bigger and shows the memes side by side (2 or 3 in a row, then 2 rows for 4 to 6 with the Tablet or Foldable). Press 1, 2, ... or click a meme to select it; the selected one (yellow frame) is the one you send.
- Send memes to colleagues: learn their tastes, earn more, or get reported to the boss.
- Progress is saved in `localStorage`.
- A coin runner plays at the bottom of the phone screen: an endless 3-lane subway run. Press A and D (or the arrow keys, or tap left/right) to switch lanes, grab coins (added to your credits during a work day) and dodge the trains.
- Sound is synthesized in the browser (no audio files). Use the ⚙️ button (top right) to set master, effects, music and ambience volume from 0 to 100.
- Memes are drawn as small SVG scenes and shown in feed-style formats: image macro, tweet, Facebook post, Instagram post and Reel, TikTok, group chat, Reddit, GIF, news clip, two-panel, expanding-brain, LinkedIn post, poll, wikiHow step, product review, Slack message and story.

## Your own memes

Put pictures in `memes/<category>/` (funny, dark, conspiracy, sad, war, peace, games, stocks, influencers, motivational, food, animals, couples). The file name is the caption. Then run `node tools/build-memes.js` from the repository root: it updates `js/user-memes.js` for the web game and copies the pictures into the Unity port. A category with uploaded memes shows one about a third of the time. See [`memes/README.txt`](memes/README.txt).

## Unity version

A Unity (C#) port lives in [`unity/`](unity/README.md). Open that folder with Unity 6.7 LTS or any Unity 6 editor and press Play.
