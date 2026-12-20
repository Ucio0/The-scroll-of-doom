using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ScrollOfDoom
{
    /// Builds the whole screen from code (top bar, status panel, phone, colleagues, overlays)
    /// and updates it from the game state. Mirrors index.html + style.css of the web version.
    public class GameUI : MonoBehaviour
    {
        Game game;
        public RectTransform Root { get; private set; }

        // top bar
        Text credits, runCredits, day, workClock;
        // status
        Image batteryBar, thumbBar, eyeBar;
        Text batteryText, thumbText, eyeText, effectsText;
        readonly List<Text> logLines = new List<Text>();
        readonly List<string> logItems = new List<string>();
        // phone
        RectTransform tabs, feed, screen;
        CanvasGroup feedGroup;
        Text phoneName, hint;
        Image blinkTop, blinkBottom;
        float blinkH;
        GameObject bossPeek;
        public CoinRunner Runner { get; private set; }
        readonly List<MemeCard> cards = new List<MemeCard>();
        readonly List<Image> selectRings = new List<Image>();
        RectTransform layoutRt, phoneArea, phoneRing, phoneRt, controlsRt;
        // colleagues
        class ColView { public ColleagueDef def; public Button send; public Text sendText, known; }
        readonly List<ColView> colViews = new List<ColView>();
        GameObject oldPhoneBox;
        RawImage oldPhoneArt;
        Text oldPhoneValue, oldPhoneRate;
        // overlays
        GameObject workOverlay, runOverOverlay, shopOverlay, settingsOverlay, confirmOverlay;
        RectTransform sheet;
        Image workBar;
        Text runSummary, shopCredits, nextDay;
        GameObject runOverDied, runOverEarly;
        RectTransform shopUpgrades, shopRight;
        readonly Dictionary<string, (Slider slider, Text value)> sliders = new Dictionary<string, (Slider, Text)>();
        RectTransform toastLayer, fxLayer;
        public RectTransform OverlayLayer { get; private set; }

        public bool ShopOpen => shopOverlay && shopOverlay.activeSelf;
        public bool ModalOpen => ShopOpen || settingsOverlay.activeSelf || confirmOverlay.activeSelf || runOverOverlay.activeSelf;

        public static GameUI Create(Game game, Transform parent)
        {
            var go = new GameObject("UI", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            var ui = go.AddComponent<GameUI>();
            ui.game = game;
            ui.Root = (RectTransform)go.transform;
            ui.Build();
            return ui;
        }

        // ================================================================ build

        void Build()
        {
            var bg = UIKit.Box(Root, "Background", UIKit.Bg);
            bg.rectTransform.Stretch();
            BuildTopBar();

            var layout = UIKit.Rect("Layout", Root);
            layout.anchorMin = new Vector2(0.5f, 0); layout.anchorMax = new Vector2(0.5f, 1);
            layout.pivot = new Vector2(0.5f, 1);
            layout.sizeDelta = new Vector2(1200, -76);
            layout.anchoredPosition = new Vector2(0, -70);
            layoutRt = layout;

            var left = Panel(layout, "Status", 0, 260);
            BuildStatus(left);
            var right = Panel(layout, "Social", 1, 300);
            BuildSocial(right);
            BuildPhone(layout);

            fxLayer = UIKit.Rect("FX", Root).Stretch();
            OverlayLayer = UIKit.Rect("Overlays", Root).Stretch();
            BuildWork(); BuildRunOver(); BuildShop(); BuildSettings(); BuildConfirm();
            toastLayer = UIKit.Rect("Toasts", Root);
            toastLayer.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -64), new Vector2(700, 400));
            var tl = toastLayer.VLayout(null, 6, TextAnchor.UpperCenter);
            tl.childForceExpandWidth = false;
        }

        void BuildTopBar()
        {
            var bar = UIKit.Box(Root, "TopBar", Util.Hex("#0e0e15"));
            bar.rectTransform.anchorMin = new Vector2(0, 1); bar.rectTransform.anchorMax = Vector2.one;
            bar.rectTransform.pivot = new Vector2(0.5f, 1);
            bar.rectTransform.sizeDelta = new Vector2(0, 50);
            bar.HLayout(new RectOffset(20, 70, 8, 8), 18);
            var logo = UIKit.Rect("Logo", bar.transform); logo.HLayout(null, 8);
            UIKit.Icon(logo, "📜", 24);
            UIKit.Label(logo, "The Scroll of Doom", 20, UIKit.TextCol, TextAnchor.MiddleLeft, true).horizontalOverflow = HorizontalWrapMode.Overflow;
            UIKit.Rect("Spacer", bar.transform).LE(flexW: 1);
            credits = Stat(bar.transform, "💰", "");
            runCredits = Stat(bar.transform, "📈", "run ");
            day = Stat(bar.transform, "📅", "Day ");
            workClock = Stat(bar.transform, "🕗", "");
            var line = UIKit.Box(bar.transform, "Border", Util.Hex("#2c2c3c"));
            line.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            line.rectTransform.anchorMin = Vector2.zero; line.rectTransform.anchorMax = new Vector2(1, 0);
            line.rectTransform.sizeDelta = new Vector2(0, 1);

            var gear = UIKit.Btn(Root, "", UIKit.Panel2, () => { SoundSynth.Play("click"); settingsOverlay.SetActive(true); RefreshSliders(); }, 16, null, "⚙️");
            gear.GetComponent<RectTransform>().Place(Vector2.one, Vector2.one, new Vector2(-12, -8), new Vector2(42, 34));
            gear.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(4, 4, 4, 4);
            Destroy(gear.BtnLabel().gameObject);
        }

        Text Stat(Transform parent, string icon, string prefix)
        {
            var row = UIKit.Rect("Stat", parent); row.HLayout(null, 5);
            UIKit.Icon(row, icon, 18);
            var t = UIKit.Label(row, prefix + "0", 16, UIKit.TextCol);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.supportRichText = true;
            return t;
        }

        RectTransform Panel(RectTransform parent, string name, float side, float width)
        {
            var p = UIKit.Box(parent, name, UIKit.Panel, 14).rectTransform;
            p.anchorMin = p.anchorMax = new Vector2(side, 1);
            p.pivot = new Vector2(side, 1);
            p.anchoredPosition = Vector2.zero;
            p.sizeDelta = new Vector2(width, 0);
            p.VLayout(new RectOffset(16, 16, 14, 14), 6);
            p.FitHeight();
            return p;
        }

        Text H3(Transform p, string s) { var t = UIKit.Label(p, s, 19, UIKit.TextCol, TextAnchor.MiddleLeft, true); return t; }
        Text H4(Transform p, string s)
        {
            UIKit.Rect("Gap", p).LE(minH: 8, prefH: 8);
            return UIKit.Label(p, s.ToUpperInvariant(), 12, UIKit.Muted, TextAnchor.MiddleLeft, true);
        }

        void BuildStatus(RectTransform p)
        {
            H3(p, "You");
            Meter(p, "🔋", "Battery", "#3ddc84", out batteryBar, out batteryText);
            Meter(p, "👍", "Thumb pain", "#ff9f1c", out thumbBar, out thumbText);
            Meter(p, "👁️", "Eye strain", "#9b5de5", out eyeBar, out eyeText);
            H4(p, "Effects");
            effectsText = UIKit.Label(p, "None. Pure brainrot.", 13, UIKit.Muted);
            effectsText.verticalOverflow = VerticalWrapMode.Overflow;
            effectsText.lineSpacing = 1.25f;
            H4(p, "Log");
            for (int i = 0; i < 6; i++)
            {
                var t = UIKit.Label(p, "", 13, UIKit.Muted);
                t.verticalOverflow = VerticalWrapMode.Overflow;
                logLines.Add(t);
            }
        }

        void Meter(Transform p, string icon, string name, string color, out Image fill, out Text value)
        {
            var row = UIKit.Rect("Meter " + name, p); row.HLayout(null, 6);
            UIKit.Icon(row, icon, 16);
            UIKit.Label(row, name, 14, UIKit.TextCol).LE(flexW: 1);
            value = UIKit.Label(row, "", 14, UIKit.Muted, TextAnchor.MiddleRight);
            value.horizontalOverflow = HorizontalWrapMode.Overflow;
            UIKit.Bar(p, Util.Hex(color), 12, out fill);
        }

        void BuildPhone(RectTransform layout)
        {
            var area = UIKit.Rect("PhoneArea", layout);
            area.anchorMin = area.anchorMax = new Vector2(0.5f, 1);
            area.pivot = new Vector2(0.5f, 1);
            area.sizeDelta = new Vector2(340, 760);
            area.anchoredPosition = new Vector2(-20, 0);
            phoneArea = area;

            var ring = UIKit.Box(area, "PhoneRing", Util.Hex("#333333"), 45);
            ring.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, 3), new Vector2(346, 626));
            phoneRing = ring.rectTransform;
            var phone = UIKit.Box(area, "Phone", Util.Hex("#050507"), 42);
            phone.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(340, 620));
            phone.raycastTarget = true;
            phoneRt = phone.rectTransform;
            var input = phone.gameObject.AddComponent<PhoneInput>();
            input.Game = game;
            input.Tap = TapAt;
            var col = phone.rectTransform;
            col.VLayout(new RectOffset(12, 12, 10, 8), 4);

            var notch = UIKit.Rect("NotchRow", col); notch.LE(minH: 8, prefH: 8);
            var notchImg = UIKit.Box(notch, "Notch", Util.Hex("#1a1a22"), 4);
            notchImg.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90, 8));

            tabs = UIKit.Rect("Tabs", col);
            tabs.HLayout(null, 4, TextAnchor.MiddleCenter);
            tabs.LE(minH: 24, prefH: 24);

            var scr = UIKit.Box(col, "Screen", Util.Hex("#111111"), 22);
            scr.LE(minH: 0, flexH: 1, flexW: 1);
            scr.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            screen = scr.rectTransform;

            feed = UIKit.Rect("Feed", screen);
            feed.anchorMin = Vector2.zero; feed.anchorMax = Vector2.one;
            feed.offsetMin = new Vector2(0, 152); feed.offsetMax = Vector2.zero;
            feedGroup = feed.gameObject.AddComponent<CanvasGroup>();

            var runnerBorder = UIKit.Box(screen, "RunnerBorder", Color.black);
            runnerBorder.rectTransform.anchorMin = Vector2.zero; runnerBorder.rectTransform.anchorMax = new Vector2(1, 0);
            runnerBorder.rectTransform.pivot = new Vector2(0.5f, 0);
            runnerBorder.rectTransform.sizeDelta = new Vector2(0, 152);
            var runnerRt = UIKit.Rect("CoinRunner", screen);
            runnerRt.anchorMin = Vector2.zero; runnerRt.anchorMax = new Vector2(1, 0);
            runnerRt.pivot = new Vector2(0.5f, 0);
            runnerRt.sizeDelta = new Vector2(0, 150);
            // a Graphic needs a CanvasRenderer; add it explicitly (without it the GraphicRaycaster throws and nothing is clickable)
            if (!runnerRt.GetComponent<CanvasRenderer>()) runnerRt.gameObject.AddComponent<CanvasRenderer>();
            Runner = runnerRt.gameObject.AddComponent<CoinRunner>();
            Runner.Game = game;
            Runner.BuildHud();

            blinkTop = UIKit.Box(screen, "BlinkTop", Color.black);
            blinkTop.rectTransform.anchorMin = new Vector2(0, 1); blinkTop.rectTransform.anchorMax = Vector2.one;
            blinkTop.rectTransform.pivot = new Vector2(0.5f, 1);
            blinkBottom = UIKit.Box(screen, "BlinkBottom", Color.black);
            blinkBottom.rectTransform.anchorMin = Vector2.zero; blinkBottom.rectTransform.anchorMax = new Vector2(1, 0);
            blinkBottom.rectTransform.pivot = new Vector2(0.5f, 0);
            SetBlink(0);

            var boss = UIKit.Rect("BossPeek", screen);
            boss.Place(new Vector2(1, 0.3f), new Vector2(1, 0), new Vector2(8, 0), new Vector2(90, 44));
            boss.HLayout(null, 0);
            UIKit.Icon(boss, "👔", 40); UIKit.Icon(boss, "😠", 40);
            boss.gameObject.AddComponent<LoopAnim>().mode = LoopAnim.Mode.Peek;
            boss.GetComponent<LoopAnim>().period = 1f;
            bossPeek = boss.gameObject;
            bossPeek.SetActive(false);

            phoneName = UIKit.Label(col, "Brick", 12, Util.Hex("#777788"), TextAnchor.MiddleCenter);
            phoneName.LE(minH: 16, prefH: 16);

            // controls under the phone
            var controls = UIKit.Rect("Controls", area);
            controls.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -636), new Vector2(620, 100));
            controlsRt = controls;
            controls.VLayout(null, 8, TextAnchor.UpperCenter);
            controls.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
            var buttons = UIKit.Rect("Buttons", controls);
            buttons.HLayout(null, 10, TextAnchor.MiddleCenter);
            var scrollBtn = UIKit.Btn(buttons, "Scroll  <size=12>(wheel / swipe / Space)</size>", UIKit.Accent, game.TryScroll, 18, null, "⬆️");
            scrollBtn.LE(minH: 44, prefH: 44);
            // bored of memes? end the work day now
            var endBtn = UIKit.Btn(buttons, "Clock out early  <size=11>(end the day now)</size>", UIKit.Panel2, game.EndDayEarly, 14, null, "🏃");
            endBtn.LE(minH: 40, prefH: 40);
            hint = UIKit.Label(controls, "Watch each meme for a moment before you can scroll.", 13, UIKit.Muted, TextAnchor.UpperCenter);
            hint.LE(prefW: 400, minH: 20);
        }

        void BuildSocial(RectTransform p)
        {
            H3(p, "Colleagues");
            UIKit.Label(p, "Send the selected meme to someone who'll like it. Guess wrong and they call the boss. With split screen, press <b>1</b>, <b>2</b>... or click a meme to pick which one you send.", 12, UIKit.Muted).verticalOverflow = VerticalWrapMode.Overflow;
            foreach (var c in GameContent.Colleagues)
            {
                var card = UIKit.Box(p, "Colleague " + c.Name, UIKit.Panel2, 10);
                card.HLayout(new RectOffset(8, 8, 8, 8), 8, TextAnchor.UpperLeft);
                UIKit.Icon(card.transform, c.Face, 30);
                var body = UIKit.Rect("Body", card.transform); body.VLayout(null, 2); body.LE(minW: 0, flexW: 1);
                UIKit.Label(body, $"<b>{c.Name}</b> <size=11><color=#c4c4d6>{c.Role}</color></size>", 14, UIKit.TextCol);
                var bio = UIKit.Label(body, c.Bio, 11, UIKit.Muted); bio.verticalOverflow = VerticalWrapMode.Overflow;
                var known = UIKit.Label(body, "", 11, UIKit.TextCol); known.verticalOverflow = VerticalWrapMode.Overflow;
                string id = c.Id;
                var send = UIKit.Btn(card.transform, "Send", UIKit.Accent, () => game.SendToColleague(id), 13, null, "📤");
                send.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(8, 8, 5, 5);
                colViews.Add(new ColView { def = c, send = send, sendText = send.BtnLabel(), known = known });
            }
            var box = UIKit.Rect("OldPhone", p);
            box.VLayout(null, 6);
            oldPhoneBox = box.gameObject;
            UIKit.Rect("Gap", box).LE(minH: 6, prefH: 6);
            var title = UIKit.Rect("Title", box); title.HLayout(null, 6);
            UIKit.Label(title, "Old phone", 19, UIKit.TextCol, TextAnchor.MiddleLeft, true).horizontalOverflow = HorizontalWrapMode.Overflow;
            UIKit.Icon(title, "📱", 20); UIKit.Icon(title, "💥", 20);
            var oldPhone = UIKit.Box(box, "Screen", Util.Hex("#0a0a0a"), 10);
            oldPhone.LE(minH: 104, prefH: 104);
            var mask = UIKit.Box(oldPhone.transform, "Mask", Color.white, 6);
            mask.rectTransform.Stretch(8, 6, 8, 24);
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            oldPhoneArt = UIKit.Rect("Art", mask.transform).gameObject.AddComponent<RawImage>();
            oldPhoneArt.rectTransform.anchorMin = oldPhoneArt.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            var fit = oldPhoneArt.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio = 4f / 3f;
            oldPhoneArt.color = Color.clear;
            var crack = UIKit.Label(oldPhone.transform, "/ \\ /", 26, new Color(1, 1, 1, 0.25f), TextAnchor.MiddleCenter);
            crack.rectTransform.Stretch(0, 0, 0, 20);
            oldPhoneValue = UIKit.Label(oldPhone.transform, "...", 12, UIKit.Good, TextAnchor.MiddleCenter, true);
            oldPhoneValue.rectTransform.Stretch(0, 82, 0, 2);
            oldPhoneRate = UIKit.Label(box, "", 12, UIKit.Muted);
            oldPhoneBox.SetActive(false);
        }

        // ---------------------------------------------------------------- overlays

        RectTransform Modal(string name, float width, out GameObject overlay, UnityAction onBackdrop = null)
        {
            var dim = UIKit.Box(OverlayLayer, name, new Color(0, 0, 0, 0.7f));
            dim.rectTransform.Stretch();
            dim.raycastTarget = true;
            if (onBackdrop != null)
            {
                var b = dim.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.navigation = new Navigation { mode = Navigation.Mode.None };
                b.onClick.AddListener(onBackdrop);
            }
            var modal = UIKit.Box(dim.transform, "Modal", UIKit.Panel, 16);
            modal.raycastTarget = true; // clicks inside the modal don't reach the backdrop
            modal.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, 0));
            modal.VLayout(new RectOffset(26, 26, 22, 22), 10);
            modal.FitHeight();
            overlay = dim.gameObject;
            overlay.SetActive(false);
            return modal.rectTransform;
        }

        void Title(Transform p, string emoji, string text, int size = 24)
        {
            var row = UIKit.Rect("Title", p); row.HLayout(null, 10);
            if (emoji != null) UIKit.Icon(row, emoji, size + 4);
            UIKit.Label(row, text, size, UIKit.TextCol, TextAnchor.MiddleLeft, true).LE(flexW: 1);
        }

        void BuildWork()
        {
            var m = Modal("WorkOverlay", 520, out workOverlay);
            Title(m, "😩", "Your thumb hurts.");
            UIKit.Label(m, "Time to do some <b>real work</b>. Yikes. Click the cells to fill the spreadsheet.", 15, UIKit.TextCol).verticalOverflow = VerticalWrapMode.Overflow;
            var sheetBg = UIKit.Box(m, "Sheet", Util.Hex("#1b6e3a"), 4);
            sheetBg.LE(minH: 4 * 30 + 3 * 2 + 4, prefH: 4 * 30 + 3 * 2 + 4);
            sheet = sheetBg.rectTransform;
            var grid = sheetBg.gameObject.AddComponent<GridLayoutGroup>();
            grid.padding = new RectOffset(2, 2, 2, 2);
            grid.spacing = new Vector2(2, 2);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 6;
            grid.cellSize = new Vector2((468 - 4 - 10) / 6f, 30);
            UIKit.Bar(m, Util.Hex("#4a90e2"), 12, out workBar);
        }

        public void ShowWork(bool show)
        {
            if (show)
            {
                sheet.Clear();
                string[] words = { "42", "=SUM", "#REF!", "1,337", "TBD", "???", "0.00", "Q3" };
                for (int i = 0; i < 24; i++)
                {
                    var cell = UIKit.Box(sheet, "Cell", Color.white);
                    cell.raycastTarget = true;
                    var label = UIKit.Label(cell.transform, "", 12, Util.Hex("#222222"), TextAnchor.MiddleCenter);
                    label.rectTransform.Stretch();
                    var btn = cell.gameObject.AddComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    btn.navigation = new Navigation { mode = Navigation.Mode.None };
                    bool done = false;
                    btn.onClick.AddListener(() =>
                    {
                        if (done || !game.FillCell()) return;
                        done = true;
                        cell.color = Util.Hex("#d9f5e3");
                        label.text = Util.Pick(words);
                    });
                }
            }
            workOverlay.SetActive(show);
        }

        void BuildRunOver()
        {
            var m = Modal("RunOverOverlay", 520, out runOverOverlay);
            Title(m, "🪫", "Your phone died.");
            runOverDied = m.GetChild(m.childCount - 1).gameObject;
            Title(m, "🏃", "You clocked out early.");
            runOverEarly = m.GetChild(m.childCount - 1).gameObject;
            runSummary = UIKit.Label(m, "", 16, UIKit.TextCol);
            runSummary.verticalOverflow = VerticalWrapMode.Overflow;
            runSummary.lineSpacing = 1.5f;
            var b = UIKit.Btn(m, "Go to the upgrade menu", UIKit.Accent, game.OpenShop, 18);
            b.LE(minH: 44, prefH: 44);
        }

        public void ShowRunOver(string summary, bool early = false)
        {
            runOverDied.SetActive(!early);
            runOverEarly.SetActive(early);
            runSummary.text = summary;
            runOverOverlay.SetActive(true);
        }

        void BuildShop()
        {
            var m = Modal("ShopOverlay", 980, out shopOverlay);
            var head = UIKit.Rect("Head", m); head.HLayout(null, 10);
            Title(head, "🛒", "Upgrades");
            head.GetChild(0).GetComponent<RectTransform>().LE(flexW: 1);
            UIKit.Icon(head, "💰", 20);
            shopCredits = UIKit.Label(head, "0", 18, UIKit.TextCol, TextAnchor.MiddleLeft, true);
            shopCredits.horizontalOverflow = HorizontalWrapMode.Overflow;

            var cols = UIKit.Rect("Columns", m);
            cols.HLayout(null, 20);
            var hl = cols.GetComponent<HorizontalLayoutGroup>(); hl.childForceExpandWidth = true; hl.childForceExpandHeight = true;
            cols.LE(minH: 560, prefH: 560);
            var s1 = UIKit.Scroll(cols, out shopUpgrades, 6); s1.LE(flexW: 1);
            var s2 = UIKit.Scroll(cols, out shopRight, 6); s2.LE(flexW: 1);

            var foot = UIKit.Rect("Foot", m); foot.HLayout(null, 12);
            UIKit.Btn(foot, "Delete save", Util.Hex("#3a1f26"), () => confirmOverlay.SetActive(true), 14, UIKit.Bad);
            UIKit.Rect("Spacer", foot).LE(flexW: 1);
            var start = UIKit.Btn(foot, "Start Day 2 ▶", UIKit.Accent, game.StartDay, 18);
            start.LE(minH: 44, prefH: 44);
            nextDay = start.BtnLabel();
        }

        public void ShowShop(bool show) { shopOverlay.SetActive(show); if (show) runOverOverlay.SetActive(false); }

        public void RenderShop(SaveData save)
        {
            shopCredits.text = Util.Fmt(save.credits);
            nextDay.text = $"Start Day {save.day} ▶";
            shopUpgrades.Clear();
            shopRight.Clear();

            ShopHeader(shopUpgrades, "Upgrades");
            foreach (var u in GameContent.Upgrades)
            {
                int l = save.Level(u.Id);
                bool max = l >= u.Max;
                ShopItem(shopUpgrades, u.Icon, $"{u.Name} (lvl {l})", max ? GameContent.UpgradeDesc(u.Id, l) : "Next: " + GameContent.UpgradeDesc(u.Id, l + 1),
                    Game.UpgradeCost(u, l), max ? "max" : "buy", "upgrade", u.Id, save.credits);
            }
            ShopHeader(shopRight, "Phones");
            foreach (var p in GameContent.Phones)
            {
                bool owned = save.phones.Contains(p.Id);
                string state = save.phone == p.Id ? "equipped" : owned ? "equip" : "buy";
                string extra = $"{p.Battery}s battery{(p.Slots > 0 ? $", +{p.Slots} screen" : "")}{(p.Gray ? ", grayscale" : "")}. ";
                ShopItem(shopRight, p.Icon, p.Name, extra + p.Desc, p.Cost, state, "phone", p.Id, save.credits);
            }
            ShopHeader(shopRight, "Platforms");
            foreach (var p in GameContent.Platforms)
                ShopItem(shopRight, "📲", p.Name, $"×{p.Mult} credits per meme.", p.Cost, save.platforms.Contains(p.Id) ? "owned" : "buy", "platform", p.Id, save.credits);
            ShopHeader(shopRight, "Meme regions");
            foreach (var r in GameContent.Regions)
                ShopItem(shopRight, r.Icon, r.Name, $"Mixed into your feed. ×{r.Mult} credits each.", r.Cost, save.regions.Contains(r.Id) ? "owned" : "buy", "region", r.Id, save.credits);
        }

        void ShopHeader(Transform p, string text)
        {
            var t = UIKit.Label(p, text, 18, UIKit.TextCol, TextAnchor.LowerLeft, true);
            t.LE(minH: 30, prefH: 30);
        }

        void ShopItem(Transform p, string icon, string name, string desc, double cost, string state, string action, string key, double credits)
        {
            var row = UIKit.Box(p, "Item " + name, UIKit.Panel2, 10);
            row.HLayout(new RectOffset(10, 10, 8, 8), 10);
            UIKit.Icon(row.transform, icon, 28);
            var body = UIKit.Rect("Body", row.transform); body.VLayout(null, 2); body.LE(minW: 0, flexW: 1);
            UIKit.Label(body, name, 15, UIKit.TextCol, TextAnchor.MiddleLeft, true);
            UIKit.Label(body, desc, 12, UIKit.Muted).verticalOverflow = VerticalWrapMode.Overflow;
            if (state == "buy")
            {
                var b = UIKit.Btn(row.transform, Util.Fmt(cost), UIKit.Accent, () => game.Buy(action, key), 14, null, "💰");
                b.interactable = credits >= cost;
            }
            else if (state == "equip") UIKit.Btn(row.transform, "Equip", UIKit.Panel, () => game.Buy("equip", key), 14);
            else
            {
                var tag = UIKit.Label(row.transform, state == "equipped" ? "Equipped" : state == "max" ? "Max" : "Owned", 12, UIKit.Muted, TextAnchor.MiddleRight);
                tag.horizontalOverflow = HorizontalWrapMode.Overflow;
            }
        }

        void BuildSettings()
        {
            var m = Modal("SettingsOverlay", 420, out settingsOverlay, () => settingsOverlay.SetActive(false));
            Title(m, "⚙️", "Settings");
            UIKit.Label(m, "SOUND (0–100)", 12, UIKit.Muted, TextAnchor.MiddleLeft, true);
            SliderRow(m, "master", "🔊", "Master");
            SliderRow(m, "sfx", "🔔", "Effects");
            SliderRow(m, "music", "🎵", "Music");
            SliderRow(m, "ambient", "🏢", "Office ambience");
            var foot = UIKit.Rect("Foot", m); foot.HLayout(null, 12);
            UIKit.Btn(foot, "Mute all", UIKit.Panel2, () =>
            {
                SoundSynth.I.Set("master", 0);
                RefreshSliders();
            }, 14);
            UIKit.Rect("Spacer", foot).LE(flexW: 1);
            UIKit.Btn(foot, "Done", UIKit.Accent, () => settingsOverlay.SetActive(false), 18).LE(minH: 40, prefH: 40);
        }

        void SliderRow(Transform p, string kind, string icon, string label)
        {
            var row = UIKit.Rect("Slider " + kind, p); row.HLayout(null, 10);
            var name = UIKit.Rect("Name", row); name.HLayout(null, 6); name.LE(minW: 150, prefW: 150);
            UIKit.Icon(name, icon, 16);
            UIKit.Label(name, label, 14, UIKit.TextCol).horizontalOverflow = HorizontalWrapMode.Overflow;
            Text value = null;
            var s = UIKit.MakeSlider(row, 0, 100, SoundSynth.I.Get(kind), v =>
            {
                if (refreshingSliders) return;
                SoundSynth.I.Set(kind, v);
                if (value) value.text = ((int)v).ToString();
            });
            // "change" in the web version: play a test sound when you let go of the effects/master slider
            var trigger = s.gameObject.AddComponent<EventTrigger>();
            var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            up.callback.AddListener(_ => { if (kind == "sfx" || kind == "master") SoundSynth.Play("coin"); });
            trigger.triggers.Add(up);
            value = UIKit.Label(row, SoundSynth.I.Get(kind).ToString(), 14, UIKit.TextCol, TextAnchor.MiddleRight, true);
            value.LE(minW: 34, prefW: 34);
            sliders[kind] = (s, value);
        }

        bool refreshingSliders;
        void RefreshSliders()
        {
            refreshingSliders = true;
            foreach (var kv in sliders)
            {
                int v = SoundSynth.I.Get(kv.Key);
                kv.Value.slider.value = v;
                kv.Value.value.text = v.ToString();
            }
            refreshingSliders = false;
        }

        void BuildConfirm()
        {
            var m = Modal("ConfirmOverlay", 420, out confirmOverlay, () => confirmOverlay.SetActive(false));
            Title(m, null, "Delete all progress and start over?", 20);
            var foot = UIKit.Rect("Foot", m); foot.HLayout(null, 12);
            UIKit.Rect("Spacer", foot).LE(flexW: 1);
            UIKit.Btn(foot, "Cancel", UIKit.Panel2, () => confirmOverlay.SetActive(false), 15);
            UIKit.Btn(foot, "Delete save", Util.Hex("#b3261e"), game.ResetSave, 15);
        }

        public bool CloseTopOverlay()
        {
            if (confirmOverlay.activeSelf) { confirmOverlay.SetActive(false); return true; }
            if (settingsOverlay.activeSelf) { settingsOverlay.SetActive(false); return true; }
            return false;
        }

        // ================================================================ render

        public void RenderFeed(Run run, PhoneDef phone)
        {
            feed.Clear();
            cards.Clear();
            selectRings.Clear();
            int n = run.Memes.Count;
            SizePhone(n);
            // split screen: memes side by side in a bigger phone (2 or 3 in a row, then 2 rows of 2 or 3)
            int cols = n <= 3 ? n : n == 4 ? 2 : 3, rows = n <= 3 ? 1 : 2;
            const float pad = 6, gap = 6, ringW = 3;
            run.Selected = Mathf.Clamp(run.Selected, 0, Mathf.Max(0, n - 1));
            for (int i = 0; i < n; i++)
            {
                var m = run.Memes[i];
                int c = i % cols, r = i / cols;
                var anchorMin = new Vector2((float)c / cols, 1 - (float)(r + 1) / rows);
                var anchorMax = new Vector2((float)(c + 1) / cols, 1 - (float)r / rows);
                var offMin = new Vector2(c == 0 ? pad : gap / 2, r == rows - 1 ? pad : gap / 2);
                var offMax = new Vector2(c == cols - 1 ? -pad : -gap / 2, r == 0 ? -pad : -gap / 2);
                // yellow ring behind the selected card (the card itself clips its children)
                var ring = UIKit.Box(feed, "SelectRing", MemeCard.SelectColor, 17);
                ring.rectTransform.anchorMin = anchorMin; ring.rectTransform.anchorMax = anchorMax;
                ring.rectTransform.offsetMin = offMin - new Vector2(ringW, ringW);
                ring.rectTransform.offsetMax = offMax + new Vector2(ringW, ringW);
                ring.enabled = false;
                selectRings.Add(ring);
                var card = MemeCard.Build(feed, m, phone.Gray, n >= 4, n > 1 ? i + 1 : 0);
                var rt = (RectTransform)card.transform;
                rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
                rt.offsetMin = offMin; rt.offsetMax = offMax;
                m.View = card;
                cards.Add(card);
            }
            RenderSelection(run);
            StopCoroutine(nameof(FeedEnter));
            StartCoroutine(nameof(FeedEnter));
        }

        /// Highlights the meme that gets sent to colleagues (only shown when there is more than one).
        public void RenderSelection(Run run)
        {
            bool multi = cards.Count > 1;
            for (int i = 0; i < cards.Count; i++)
            {
                bool on = multi && i == run.Selected;
                if (cards[i]) cards[i].SetSelected(on);
                if (i < selectRings.Count && selectRings[i]) selectRings[i].enabled = on;
            }
        }

        /// A click (not a swipe) on the phone: select the meme under the pointer.
        void TapAt(Vector2 screenPos, Camera cam)
        {
            if (cards.Count < 2) return;
            for (int i = 0; i < cards.Count; i++)
                if (cards[i] && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)cards[i].transform, screenPos, cam))
                {
                    game.SelectMeme(i);
                    return;
                }
        }

        /// Split screen makes the phone bigger so every meme gets a full-size slot. Mirrors .phone.wide-N in style.css.
        void SizePhone(int n)
        {
            float w = n <= 1 ? 340 : n == 2 ? 640 : n == 3 ? 900 : n == 4 ? 760 : 960;
            float h = n <= 3 ? 620 : 700;
            // stay on screen: side panels take 260 + 300, plus gaps; top bar + controls under the phone take ~190
            var canvas = Root.rect.size;
            if (canvas.x > 0) w = Mathf.Clamp(canvas.x - 20 - 560 - 40, 340, w);
            if (canvas.y > 0) h = Mathf.Clamp(canvas.y - 190, 620, h);
            layoutRt.sizeDelta = new Vector2(Mathf.Max(1200, Mathf.Min(w + 560 + 60, canvas.x > 0 ? canvas.x - 20 : w + 620)), layoutRt.sizeDelta.y);
            phoneArea.sizeDelta = new Vector2(w, h + 140);
            phoneRt.sizeDelta = new Vector2(w, h);
            phoneRing.sizeDelta = new Vector2(w + 6, h + 6);
            controlsRt.anchoredPosition = new Vector2(0, -(h + 16));
            LayoutRebuilder.ForceRebuildLayoutImmediate(phoneRt);
        }

        IEnumerator FeedEnter()
        {
            float h = feed.rect.height;
            for (float t = 0; t < 0.22f; t += Time.unscaledDeltaTime)
            {
                float k = 1 - Mathf.Pow(1 - t / 0.22f, 3); // ease-out
                feed.anchoredPosition = new Vector2(0, -0.4f * h * (1 - k));
                feedGroup.alpha = k;
                yield return null;
            }
            feed.anchoredPosition = Vector2.zero;
            feedGroup.alpha = 1;
        }

        public void Shake()
        {
            StopCoroutine(nameof(ShakeRoutine));
            StartCoroutine(nameof(ShakeRoutine));
        }

        IEnumerator ShakeRoutine()
        {
            for (float t = 0; t < 0.3f; t += Time.unscaledDeltaTime)
            {
                feed.anchoredPosition = new Vector2(Mathf.Sin(t / 0.3f * Mathf.PI * 6) * 6 * (1 - t / 0.3f), feed.anchoredPosition.y);
                yield return null;
            }
            feed.anchoredPosition = new Vector2(0, feed.anchoredPosition.y);
        }

        public void SetHint(string text) => hint.text = text;

        void SetBlink(float pct)
        {
            float h = screen.rect.height * pct / 100f;
            blinkTop.rectTransform.sizeDelta = new Vector2(0, h);
            blinkBottom.rectTransform.sizeDelta = new Vector2(0, h);
            blinkTop.enabled = blinkBottom.enabled = h > 0.5f;
        }

        /// Every frame: progress bars, meters, blink bars, clock.
        public void Render(Run run, SaveData save)
        {
            foreach (var m in run.Memes)
            {
                if (!m.View) continue;
                float need = game.NeedFor(m);
                bool ready = m.Watched >= need;
                if (m.Format == "video") m.View.SetProgress(m.Watched / m.Duration, need / m.Duration, ready);
                else m.View.SetProgress(m.Watched / Mathf.Max(0.0001f, need), 0, ready);
            }

            bool eyesClosed = run.Active && !run.Working && run.Time < run.BlinkUntil;
            float constant = run.Eye > 85 ? 12 : 0;
            float target = eyesClosed ? run.BlinkStrength : constant;
            blinkH = Mathf.MoveTowards(blinkH, target, Time.unscaledDeltaTime * 400); // ~0.12s transition
            SetBlink(blinkH);
            bossPeek.SetActive(run.Effects.Any(e => e.Id == "boss"));

            float bpct = Mathf.Max(0, run.Battery / run.BatteryMax * 100);
            batteryBar.SetFill(bpct / 100);
            batteryBar.color = bpct < 20 ? UIKit.Bad : UIKit.Good;
            batteryText.text = Mathf.CeilToInt(bpct) + "%";
            thumbBar.SetFill(run.Thumb / 100); thumbText.text = Mathf.RoundToInt(run.Thumb) + "%";
            eyeBar.SetFill(run.Eye / 100); eyeText.text = Mathf.RoundToInt(run.Eye) + "%";
            workBar.SetFill(run.WorkProgress);

            credits.text = $"<b>{Util.Fmt(save.credits)}</b>";
            runCredits.text = $"run <b>{Util.Fmt(run.RunCredits)}</b>";
            workClock.text = $"<b>{ClockText(run)}</b>";
        }

        public static string ClockText(Run run)
        {
            int mins = 8 * 60 + Mathf.FloorToInt(run.Time * 2);
            return $"{(mins / 60) % 24}:{mins % 60:00}";
        }

        /// Twice a second: effects list, colleagues.
        public void RenderSlow(Run run, SaveData save)
        {
            if (run.Effects.Count == 0) effectsText.text = "<color=#c4c4d6>None. Pure brainrot.</color>";
            else effectsText.text = string.Join("\n", run.Effects.Select(e =>
                $"<color={(e.Id == "vibes" ? "#3ddc84" : "#ffb3b3")}>{e.Name}{(e.Stacks > 1 ? " ×" + e.Stacks : "")}</color> <color=#c4c4d6>{Mathf.CeilToInt(e.Left)}s</color>"));
            RenderColleagues(run, save);
        }

        public void RenderColleagues(Run run, SaveData save)
        {
            foreach (var v in colViews)
            {
                var chips = save.known.Where(k => k.colleague == v.def.Id).Select(k =>
                {
                    var cat = GameContent.Category(k.category);
                    string mark = k.reaction == "like" ? "<color=#3ddc84>♥</color>" : k.reaction == "hate" ? "<color=#ff5c5c>✖</color>" : "<color=#c4c4d6>~</color>";
                    return $"{mark} {cat?.Name}";
                });
                v.known.text = string.Join("   ", chips);
                int cd = run != null ? Mathf.CeilToInt(run.Cooldown(v.def.Id)) : 0;
                v.send.interactable = cd <= 0;
                v.sendText.text = cd > 0 ? cd + "s" : "Send";
            }
        }

        public void RenderTabs(Run run, SaveData save, PhoneDef phone)
        {
            tabs.Clear();
            foreach (var pid in save.platforms)
            {
                var p = GameContent.Platform(pid);
                bool active = run != null && run.Platform == pid;
                string id = pid;
                var b = UIKit.Btn(tabs, p.Name, active ? Util.Hex(p.Color) : Util.Hex("#1a1a22"), () => game.SwitchPlatform(id), 11, active ? Color.white : UIKit.Muted);
                b.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(8, 8, 3, 3);
            }
            phoneName.text = phone.Name;
            int op = save.Level("oldPhone");
            oldPhoneBox.SetActive(op > 0);
            oldPhoneRate.text = op > 0 ? $"1 meme every {GameContent.OldPhoneInterval(op):0.0}s" : "";
            day.text = $"Day <b>{save.day}</b>";
        }

        public void ShowOldPhone(string art, double value)
        {
            oldPhoneArt.texture = GameArt.Art(art);
            oldPhoneArt.color = Color.white;
            oldPhoneValue.text = "+" + Util.Fmt(value);
        }

        // ---------------------------------------------------------------- feedback

        public void Log(string text)
        {
            logItems.Insert(0, text);
            while (logItems.Count > 6) logItems.RemoveAt(logItems.Count - 1);
            for (int i = 0; i < logLines.Count; i++) logLines[i].SetText(i < logItems.Count ? logItems[i] : "");
        }

        public void ClearLog() { logItems.Clear(); foreach (var l in logLines) l.text = ""; }

        public void Toast(string text, string kind = "", string icon = null)
        {
            var bg = kind == "good" ? Util.Hex("#1d5c3a") : kind == "bad" ? Util.Hex("#7a2020") : Util.Hex("#333333");
            var t = UIKit.Box(toastLayer, "Toast", bg, 10);
            t.HLayout(new RectOffset(14, 14, 8, 8), 8);
            if (icon != null) UIKit.Icon(t.transform, icon, 18);
            var label = UIKit.Label(t.transform, text, 15, UIKit.TextCol);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            var group = t.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            StartCoroutine(ToastLife(t.gameObject, group));
        }

        IEnumerator ToastLife(GameObject go, CanvasGroup g)
        {
            for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime) { g.alpha = t / 0.25f; yield return null; }
            g.alpha = 1;
            yield return new WaitForSecondsRealtime(1.95f);
            for (float t = 0; t < 0.4f; t += Time.unscaledDeltaTime) { g.alpha = 1 - t / 0.4f; yield return null; }
            Destroy(go);
        }

        public void FloatText(string text, bool good, RectTransform anchor)
        {
            var t = UIKit.Label(fxLayer, text, 20, good ? UIKit.Good : UIKit.Bad, TextAnchor.MiddleCenter, true);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = new Color(0, 0, 0, 0.9f); s.effectDistance = new Vector2(0, -2);
            var src = anchor ? anchor : screen;
            var corners = new Vector3[4];
            src.GetWorldCorners(corners);
            // centre horizontally, a third from the top
            var world = new Vector3((corners[0].x + corners[2].x) / 2, Mathf.Lerp(corners[1].y, corners[0].y, 1f / 3f), 0);
            t.rectTransform.position = world;
            t.rectTransform.sizeDelta = new Vector2(200, 30);
            StartCoroutine(FloatLife(t));
        }

        IEnumerator FloatLife(Text t)
        {
            var start = t.rectTransform.anchoredPosition;
            for (float k = 0; k < 1; k += Time.unscaledDeltaTime)
            {
                t.rectTransform.anchoredPosition = start + new Vector2(0, 60 * k);
                var c = t.color; c.a = 1 - k; t.color = c;
                yield return null;
            }
            Destroy(t.gameObject);
        }
    }

    /// Mouse wheel and swipe on the phone scroll the feed (like the web version).
    public class PhoneInput : MonoBehaviour, IScrollHandler, IPointerDownHandler, IPointerUpHandler
    {
        public Game Game;
        public Action<Vector2, Camera> Tap; // a click without a swipe
        float wheelAcc;
        Vector2? start;

        public void OnScroll(PointerEventData e)
        {
            // scrollDelta.y < 0 is "wheel down" (deltaY > 0 in the browser). One notch is ~1 (legacy) or ~120 (Input System).
            float down = -e.scrollDelta.y;
            wheelAcc = Mathf.Max(0, wheelAcc + down);
            if (wheelAcc >= 0.5f) { wheelAcc = 0; Game.TryScroll(); }
        }

        public void OnPointerDown(PointerEventData e) => start = e.position;

        public void OnPointerUp(PointerEventData e)
        {
            // swipe up by 40+ pixels (in canvas units) scrolls
            if (start.HasValue)
            {
                var canvas = GetComponentInParent<Canvas>();
                float scale = canvas ? canvas.scaleFactor : 1;
                var moved = (e.position - start.Value) / scale;
                if (moved.y > 40) Game.TryScroll();
                else if (moved.magnitude < 10) Tap?.Invoke(e.position, e.pressEventCamera);
            }
            start = null;
        }
    }
}
