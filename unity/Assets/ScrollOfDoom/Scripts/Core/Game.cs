using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ScrollOfDoom
{
    /// The Scroll of Doom: game logic (port of js/game.js).
    /// Scroll memes to earn credits, survive thumb pain / eye strain, and keep going until the battery dies.
    public class Game : MonoBehaviour
    {
        public static Game I { get; private set; }

        public SaveData Save { get; private set; }
        public Run CurrentRun => run;
        GameUI ui;
        Run run;
        int memeId;
        float renderAcc;

        void Awake()
        {
            I = this;
            Save = SaveData.Load();
            SoundSynth.Ensure();
            EnsureEventSystem();
            ui = GameUI.Create(this, transform);
        }

        void Start()
        {
            SoundSynth.I.StartMusic();
            SoundSynth.I.StartAmbient();
            if (!Save.introSeen)
            {
                Save.introSeen = true;
                Save.Write(true);
                IntroCutscene.Play(ui.Root, StartDay);
            }
            else StartDay();
        }

        void OnDestroy() { if (I == this) I = null; }
        void OnApplicationQuit() => Save?.Write(true);

        /// Makes sure there is an EventSystem with an input module that matches the active input handling.
        /// With the Input System package (core in Unity 6.7) it always uses InputSystemUIInputModule.
        static void EnsureEventSystem()
        {
            var es = FindFirstObjectByType<EventSystem>();
            if (!es) es = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            var legacy = es.GetComponent<StandaloneInputModule>();
            if (legacy) DestroyImmediate(legacy);
            if (!es.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>())
                es.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            if (!es.GetComponent<BaseInputModule>()) es.gameObject.AddComponent<StandaloneInputModule>();
#endif
        }

        // ---------------------------------------------------------------- helpers

        int Lvl(string id) => Save.Level(id);
        public PhoneDef CurrentPhone => GameContent.Phone(Save.phone) ?? GameContent.Phones[0];
        int SlotCount => Mathf.Min(6, 1 + Lvl("screen") + CurrentPhone.Slots);
        public static double UpgradeCost(UpgradeDef u, int l) => System.Math.Ceiling(u.Base * System.Math.Pow(u.Growth, l));

        // ---------------------------------------------------------------- run state

        void NewRun()
        {
            var phone = CurrentPhone;
            float batteryMax = phone.Battery * (1 + 0.15f * Lvl("battery"));
            run = new Run
            {
                Battery = batteryMax,
                BatteryMax = batteryMax,
                Platform = Save.platforms[Save.platforms.Count - 1],
            };
            FillFeed();
        }

        // ---------------------------------------------------------------- memes

        string RollCategory() => Util.WeightedPick(GameContent.Categories.Select(c => new KeyValuePair<string, float>(c.Id, c.Weight)).ToList());

        /// Chance that a category with uploaded memes shows one of them instead of a drawn meme.
        const float UserMemeChance = 0.35f;

        Meme MakeMeme()
        {
            for (int guard = 0; guard < 50; guard++)
            {
                string cat = null, art = null, caption = null, region = null;
                // regional memes mix in once unlocked
                foreach (var rid in Save.regions)
                {
                    var r = GameContent.Region(rid);
                    if (r != null && Random.value < r.Chance)
                    {
                        region = rid;
                        var e = Util.Pick(r.Memes);
                        cat = e.Category; art = e.Art; caption = e.Caption;
                        break;
                    }
                }
                bool upload = false;
                if (region == null)
                {
                    cat = RollCategory();
                    // memes uploaded to memes/<category>/ (see tools/build-memes.js) mix in with the drawn ones
                    var pool = GameContent.Memes[cat];
                    if (GameContent.UserMemes.TryGetValue(cat, out var uploads) && uploads.Length > 0 && Random.value < UserMemeChance)
                    {
                        pool = uploads;
                        upload = true;
                    }
                    var e = Util.Pick(pool);
                    art = e.Art; caption = e.Caption;
                }

                int vibe = GameContent.Category(cat).Vibe;
                if (vibe == 0) vibe = Random.value < 0.5f ? 1 : -1;

                // Algorithm Training: chance to skip a bad meme entirely
                if (vibe < 0 && region == null && Random.value < Lvl("filter") * 0.1f) continue;

                var phone = CurrentPhone;
                string format = "picture";
                if (!phone.Gray && !upload) format = Util.WeightedPick(new List<KeyValuePair<string, float>>
                    { new KeyValuePair<string, float>("picture", 45), new KeyValuePair<string, float>("gif", 30), new KeyValuePair<string, float>("video", 25) });
                int duration = format == "video" ? Mathf.RoundToInt(Util.Rand(6, 16)) : 0;
                float baseNeed = format == "video" ? duration * 0.25f : GameContent.Format(format).MinView;
                var platform = GameContent.Platform(run != null ? run.Platform : Save.platforms[0]);
                return new Meme
                {
                    Id = ++memeId, Cat = cat, Vibe = vibe, Art = art, Caption = caption, Region = region,
                    Format = format, Duration = duration, BaseNeed = baseNeed,
                    Template = upload ? "upload" : Util.WeightedPick(GameContent.FormatsByKind[format]),
                    PlatformName = platform.Name, PlatformMult = platform.Mult,
                };
            }
            // extremely unlikely: every roll was filtered; fall back to a funny one
            var f = GameContent.Memes["funny"][0];
            return new Meme { Id = ++memeId, Cat = "funny", Vibe = 1, Art = f.Art, Caption = f.Caption, Format = "picture", BaseNeed = 1, Template = "macro", PlatformName = "TakTak", PlatformMult = 1 };
        }

        float ViewMult()
        {
            float m = GameContent.ViewTimeMult(Lvl("thumbSpeed"));
            foreach (var e in run.Effects) if (e.View > 0) m *= e.View;
            return m;
        }

        public float NeedFor(Meme m) => m.BaseNeed * ViewMult();
        bool IsReady(Meme m) => m.Watched >= NeedFor(m);

        double CreditMult()
        {
            double m = 1;
            foreach (var e in run.Effects)
            {
                if (e.Credits > 0) m *= e.Credits;
                if (e.Id == "vibes") m *= 1 + 0.15 * e.Stacks;
            }
            return m;
        }

        double MemeValue(Meme m)
        {
            var phone = CurrentPhone;
            double regionMult = m.Region != null ? GameContent.Region(m.Region).Mult : 1;
            double vibeMult = m.Vibe > 0 ? 1.5 : m.Vibe == -1 ? 0.5 : 0.25;
            return 1 * (1 + 0.25 * Lvl("efficiency")) * m.PlatformMult * phone.Credit * regionMult * vibeMult * CreditMult();
        }

        void FillFeed()
        {
            int n = SlotCount;
            while (run.Memes.Count < n) run.Memes.Add(MakeMeme());
            ui.RenderFeed(run, CurrentPhone);
        }

        // ---------------------------------------------------------------- effects

        void AddEffect(EffectDef def, float dur, int maxStacks = 1, float credits = 0)
        {
            var existing = run.Effects.Find(e => e.Id == def.Id);
            if (existing != null)
            {
                existing.Left = dur;
                existing.Stacks = Mathf.Min(existing.Stacks + 1, maxStacks);
                return;
            }
            run.Effects.Add(new ActiveEffect
            {
                Id = def.Id, Name = def.Name, Icon = def.Icon, Left = dur, View = def.View,
                Credits = credits > 0 ? credits : def.Credits, MaxStacks = maxStacks,
            });
        }

        static readonly EffectDef Vibes = new EffectDef { Id = "vibes", Name = "Good vibes", Icon = "😎", Dur = 12 };
        static readonly EffectDef Meh = new EffectDef { Id = "meh", Name = "Meh", Icon = "😐", Dur = 6, View = 1.1f };
        static readonly EffectDef Boss = new EffectDef { Id = "boss", Name = "Boss is watching (half credits, double thumb pain)", Icon = "👔", Dur = 15, Credits = 0.5f };

        void ApplyVibe(Meme m)
        {
            var cat = GameContent.Category(m.Cat);
            if (m.Vibe > 0) { AddEffect(Vibes, Vibes.Dur, 4); return; }
            var eff = cat.Effect ?? Meh;
            float scale = m.Vibe == -2 ? 1.5f : 1f;
            AddEffect(eff, eff.Dur * scale);
            if (eff.Eye > 0) run.Eye = Mathf.Clamp(run.Eye + eff.Eye, 0, 100);
            if (eff.Thumb > 0) run.Thumb = Mathf.Clamp(run.Thumb + eff.Thumb, 0, 100);
            if (m.Cat == "motivational")
                ui.Log(Util.Pick(new[] { "You briefly consider going to the gym. Disgusting.", "You almost opened a spreadsheet voluntarily.", "A thought about \"your goals\" crosses your mind. Ew." }));
            else ui.Log($"{cat.Name} meme: {eff.Name}.");
        }

        // ---------------------------------------------------------------- scrolling

        public void TryScroll()
        {
            if (run == null || !run.Active || run.Working) return;
            float now = Time.unscaledTime;
            if (now - run.LastScroll < 0.18f) return;
            run.LastScroll = now;

            var notReady = run.Memes.Where(m => !IsReady(m)).ToList();
            if (notReady.Count > 0)
            {
                ui.Shake();
                ui.SetHint(notReady.Any(m => m.Format == "video") ? "Watch at least 25% of the video first!" : "Hey! You didn't even look at it yet.");
                SoundSynth.Play("deny");
                return;
            }

            double earned = 0;
            foreach (var m in run.Memes)
            {
                double val = MemeValue(m);
                earned += val;
                ApplyVibe(m);
                ui.FloatText((m.Vibe > 0 ? "+" : "") + Util.Fmt(val), m.Vibe > 0, m.View ? (RectTransform)m.View.transform : null);
            }
            GainCredits(earned);
            SoundSynth.Play("scroll");
            SoundSynth.Play("coin");
            SoundSynth.Play(run.Memes.Any(m => m.Vibe < 0) ? "bad" : "good");
            run.MemesSeen += run.Memes.Count;
            Save.stats.memes += run.Memes.Count;

            // thumb pain
            float pain = 7 * Mathf.Pow(0.85f, Lvl("stretch")) * (1 + 0.2f * (run.Memes.Count - 1));
            if (run.Effects.Any(e => e.Id == "boss")) pain *= 2;
            run.Thumb = Mathf.Clamp(run.Thumb + pain, 0, 100);

            run.Memes.Clear();
            FillFeed();
            ui.SetHint("");

            if (run.Thumb >= 100) StartWork();
        }

        public void GainCredits(double n)
        {
            Save.credits += n;
            Save.stats.totalEarned += n;
            if (run != null) run.RunCredits += n;
        }

        public void SwitchPlatform(string id)
        {
            if (run == null || !run.Active) return;
            run.Platform = id;
            ui.RenderTabs(run, Save, CurrentPhone);
            ui.Log($"Switched to {GameContent.Platform(id).Name}.");
        }

        // ---------------------------------------------------------------- colleagues

        public void SendToColleague(string cid)
        {
            if (run == null || !run.Active || run.Working) return;
            if (run.Cooldown(cid) > 0) return;
            run.Selected = Mathf.Clamp(run.Selected, 0, run.Memes.Count - 1);
            int idx = run.Selected;
            var m = run.Memes.Count > 0 ? run.Memes[idx] : null;
            if (m == null || !IsReady(m))
            {
                ui.Toast(run.Memes.Count > 1 ? $"Watch meme {idx + 1} first, then send it (or press 1-{run.Memes.Count} to pick another)." : "Watch a meme first, then send it.");
                return;
            }

            var col = GameContent.Colleague(cid);
            double bas = MemeValue(m.WithVibe(1)); // reaction value doesn't care about your mood
            run.Cooldowns[cid] = 20;
            run.Sent++;
            var catName = GameContent.Category(m.Cat).Name;

            if (col.Likes.Contains(m.Cat))
            {
                Save.SetKnown(cid, m.Cat, "like");
                double gain = bas * 3;
                GainCredits(gain);
                SoundSynth.Play("send"); SoundSynth.Play("loved");
                ui.Toast($"{col.Name} loved it! +{Util.Fmt(gain)}", "good", col.Face);
                ui.Log($"{col.Name} loved your {catName} meme.");
                run.Replies.Add(new Reply { At = run.Time + Util.Rand(5, 12), Col = col, Value = bas * 4 });
            }
            else if (col.Hates.Contains(m.Cat))
            {
                Save.SetKnown(cid, m.Cat, "hate");
                SoundSynth.Play("send"); SoundSynth.Play("boss");
                ui.Toast($"{col.Name} hated it and called the boss!", "bad", col.Face);
                ui.Log($"{col.Name} reported you to the boss.");
                AddEffect(Boss, Boss.Dur);
            }
            else
            {
                Save.SetKnown(cid, m.Cat, "meh");
                GainCredits(bas * 0.5);
                SoundSynth.Play("send"); SoundSynth.Play("coin");
                ui.Toast($"{col.Name}: \"lol ok\" +{Util.Fmt(bas * 0.5)}", "", col.Face);
            }

            // a fresh meme takes the sent one's place, so the other memes keep their slots (and number keys)
            run.Memes[idx] = MakeMeme();
            run.MemesSeen++;
            ui.RenderFeed(run, CurrentPhone);
            ui.RenderColleagues(run, Save);
        }

        /// Split screen: pick which meme (0-based) gets sent to colleagues. Keys 1..6, or click the meme.
        public void SelectMeme(int i)
        {
            if (run == null || !run.Active || run.Working || i < 0 || i >= run.Memes.Count || run.Selected == i) return;
            run.Selected = i;
            SoundSynth.Play("click");
            ui.RenderSelection(run);
        }

        // ---------------------------------------------------------------- real work break

        void StartWork()
        {
            SoundSynth.Play("thump"); SoundSynth.Play("workStart");
            run.Working = true;
            run.WorkProgress = 0;
            ui.ShowWork(true);
            ui.Log("Thumb gave up. Doing real work...");
        }

        /// A spreadsheet cell was clicked. Returns false if the break is already over.
        public bool FillCell()
        {
            if (run == null || !run.Working) return false;
            SoundSynth.Play("cell");
            run.WorkProgress += 1f / 14f;
            return true;
        }

        void EndWork()
        {
            SoundSynth.Play("workDone");
            run.Working = false;
            run.Thumb = 15;
            run.Eye = Mathf.Max(0, run.Eye - 40);
            ui.ShowWork(false);
            ui.Log("Work done. Back to the scroll.");
        }

        // ---------------------------------------------------------------- main loop

        void Update()
        {
            if (Save == null) return; // being reset
            float dt = Mathf.Min(0.1f, Time.unscaledDeltaTime);
            HandleKeys();
            if (run == null) return;
            Tick(dt);
            ui.Render(run, Save);
            renderAcc += dt;
            if (renderAcc > 0.5f)
            {
                renderAcc = 0;
                ui.RenderSlow(run, Save);
                Save.Write();
            }
            // never leave a button selected, or Space would press it again
            if (EventSystem.current && EventSystem.current.currentSelectedGameObject) EventSystem.current.SetSelectedGameObject(null);
        }

        void HandleKeys()
        {
            if (InputCompat.EscapePressed) ui.CloseTopOverlay();
            if (InputCompat.ScrollPressed && !ui.ModalOpen && !IntroCutscene.Playing) TryScroll();
            if (InputCompat.LeftPressed) ui.Runner.Move(-1);
            if (InputCompat.RightPressed) ui.Runner.Move(1);
            int digit = InputCompat.DigitPressed;
            if (digit >= 0 && !ui.ModalOpen && !IntroCutscene.Playing) SelectMeme(digit);
        }

        void Tick(float dt)
        {
            if (!run.Active) return;
            run.Time += dt;

            int slots = run.Memes.Count;
            float drain = run.Working ? 0.3f : 1 + 0.12f * (slots - 1);
            run.Battery -= dt * drain;

            if (run.Working)
            {
                run.WorkProgress += dt / 16;
                run.Thumb = Mathf.Max(0, run.Thumb - 6 * dt);
                if (run.WorkProgress >= 1) EndWork();
            }
            else
            {
                // eyes
                run.Eye = Mathf.Clamp(run.Eye + dt * 0.55f * (1 + 0.35f * (slots - 1)) * Mathf.Pow(0.82f, Lvl("eyedrops")), 0, 100);
                run.Thumb = Mathf.Max(0, run.Thumb - dt * 1.2f);

                // blinking: eyes closed pause the watch timer
                bool blinking = run.Time < run.BlinkUntil;
                if (!blinking && run.Eye > 45 && run.Time >= run.NextBlinkAt)
                {
                    float severity = (run.Eye - 45) / 55;
                    run.BlinkUntil = run.Time + 0.25f + severity * 0.9f;
                    run.BlinkStrength = 30 + severity * 20;
                    SoundSynth.Play("blink");
                    run.NextBlinkAt = run.BlinkUntil + Util.Rand(1.2f, 5) * (1.2f - severity);
                }
                bool eyesClosed = run.Time < run.BlinkUntil;
                if (!eyesClosed) foreach (var m in run.Memes) m.Watched += dt;
            }

            // effects
            foreach (var e in run.Effects) e.Left -= dt;
            run.Effects.RemoveAll(e => e.Left <= 0);
            foreach (var k in run.Cooldowns.Keys.ToList()) run.Cooldowns[k] = Mathf.Max(0, run.Cooldowns[k] - dt);

            // replies from colleagues
            for (int i = run.Replies.Count - 1; i >= 0; i--)
            {
                var r = run.Replies[i];
                if (run.Time < r.At) continue;
                GainCredits(r.Value);
                SoundSynth.Play("reply");
                ui.Toast($"{r.Col.Name} sent you a meme back! +{Util.Fmt(r.Value)}", "good", r.Col.Face);
                run.Replies.RemoveAt(i);
            }

            // old phone auto-scroller
            if (Lvl("oldPhone") > 0)
            {
                run.OldPhoneTimer += dt;
                float interval = GameContent.OldPhoneInterval(Lvl("oldPhone"));
                if (run.OldPhoneTimer >= interval)
                {
                    run.OldPhoneTimer -= interval;
                    var m = MakeMeme();
                    double val = MemeValue(m.WithVibe(1)) * 0.4;
                    GainCredits(val);
                    Save.stats.memes++;
                    ui.ShowOldPhone(m.Art, val);
                }
            }

            if (!run.Warned && run.Battery / run.BatteryMax < 0.2f)
            {
                run.Warned = true;
                SoundSynth.Play("lowBattery");
                ui.Toast("Battery low!", "bad", "🪫");
            }
            if (run.Battery <= 0) EndRun();
        }

        // ---------------------------------------------------------------- run end + shop

        /// "Clock out early": bored of memes, end the work day right now. You keep everything earned so far,
        /// colleagues who still owe you a meme reply send it before you leave, and the rest of the battery is unused.
        public void EndDayEarly()
        {
            if (run == null || !run.Active || IntroCutscene.Playing) return;
            foreach (var r in run.Replies) GainCredits(r.Value);
            run.Replies.Clear();
            EndRun(true);
        }

        void EndRun(bool early = false)
        {
            SoundSynth.Play(early ? "workDone" : "dead");
            run.Active = false;
            run.Working = false;
            ui.ShowWork(false);
            bool best = run.RunCredits > Save.stats.bestRun;
            if (best) Save.stats.bestRun = run.RunCredits;
            int left = Mathf.Max(0, Mathf.CeilToInt(run.Battery / run.BatteryMax * 100));
            string summary =
                (early
                    ? $"Day {Save.day} is over. Bored of memes, you left at {GameUI.ClockText(run)} with {left}% battery left.\n\n"
                    : $"Day {Save.day} is over. You \"worked\" until {GameUI.ClockText(run)}.\n\n") +
                $"Memes seen: <b>{run.MemesSeen}</b>\n" +
                $"Memes sent: <b>{run.Sent}</b>\n" +
                $"Credits earned: <b>{Util.Fmt(run.RunCredits)}</b>{(best ? "  <color=#3ddc84>New best!</color>" : "")}";
            Save.day++;
            Save.Write(true);
            ui.ShowRunOver(summary, early);
        }

        public void OpenShop()
        {
            SoundSynth.Play("pageOpen");
            ui.ShowShop(true);
            ui.RenderShop(Save);
        }

        public void Buy(string action, string key)
        {
            double cost = 0;
            switch (action)
            {
                case "upgrade":
                {
                    var u = GameContent.Upgrade(key);
                    if (Lvl(key) >= u.Max) return;
                    cost = UpgradeCost(u, Lvl(key));
                    if (Save.credits < cost) return;
                    Save.AddLevel(key);
                    break;
                }
                case "phone":
                    cost = GameContent.Phone(key).Cost;
                    if (Save.credits < cost) return;
                    Save.phones.Add(key);
                    Save.phone = key;
                    break;
                case "platform":
                    cost = GameContent.Platform(key).Cost;
                    if (Save.credits < cost) return;
                    Save.platforms.Add(key);
                    break;
                case "region":
                    cost = GameContent.Region(key).Cost;
                    if (Save.credits < cost) return;
                    Save.regions.Add(key);
                    break;
                case "equip":
                    Save.phone = key;
                    break;
            }
            Save.credits -= cost;
            SoundSynth.Play(action != "equip" ? "buy" : "click");
            Save.Write(true);
            ui.RenderShop(Save);
        }

        public void StartDay()
        {
            SoundSynth.Play("phoneOn");
            ui.ShowShop(false);
            ui.ClearLog();
            NewRun();
            ui.RenderTabs(run, Save, CurrentPhone);
            ui.RenderColleagues(run, Save);
            ui.Log($"Day {Save.day}. 8:00 AM. Phone out.");
        }

        public void ResetSave()
        {
            SaveData.Delete();
            Save = null; // so OnApplicationQuit/OnDestroy don't write the old save back
            var parent = transform.parent;
            Destroy(gameObject);
            Bootstrap.CreateGame(parent);
        }
    }
}
