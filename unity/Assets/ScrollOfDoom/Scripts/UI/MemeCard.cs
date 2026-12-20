using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ScrollOfDoom
{
    /// One meme in the phone feed: header (platform, category chip, format), the meme drawn in a
    /// feed-style format (tweet, TikTok, group chat, ... ported from the FORMAT_RENDER table in
    /// js/art.js) and the watch-progress bar.
    public class MemeCard : MonoBehaviour
    {
        public Meme Meme;
        public Image Fill, ReadyBorder;
        public RectTransform Mark;
        public Image KeyBadge;   // split screen: the "1" / "2" ... key that selects this meme
        public Text KeyText;

        public static readonly Color SelectColor = Util.Hex("#ffd60a");

        public void SetSelected(bool on)
        {
            if (!KeyBadge) return;
            KeyBadge.color = on ? SelectColor : Util.Hex("#2c2c3c");
            KeyText.color = on ? Util.Hex("#111111") : Util.Hex("#ececf3");
        }

        public void SetProgress(float fill, float mark, bool ready)
        {
            Fill.SetFill(fill);
            if (Mark) Mark.anchorMin = Mark.anchorMax = new Vector2(Mathf.Clamp01(mark), 0.5f);
            ReadyBorder.enabled = ready;
        }

        /// key: the number key that selects this meme in split screen (1..6), or 0 for no key badge.
        public static MemeCard Build(Transform parent, Meme m, bool gray, bool small, int key = 0)
        {
            var b = new Builder { m = m, gray = gray, baseSize = small ? 9 : 13, key = key };
            return b.Card(parent);
        }

        class Builder
        {
            public Meme m;
            public bool gray;
            public float baseSize;
            public int key;

            int Em(float e) => Mathf.Max(6, Mathf.RoundToInt(baseSize * e));
            Color C(string hex, float a = 1) => gray ? Util.Gray(Util.Hex(hex, a)) : Util.Hex(hex, a);
            static Vector2 V(float x, float y) => new Vector2(x, y);
            int Px(float em) => Mathf.RoundToInt(baseSize * em);
            RectOffset Pad(float h, float v) => new RectOffset(Px(h), Px(h), Px(v), Px(v));

            // ---------------------------------------------------------------- card shell

            public MemeCard Card(Transform parent)
            {
                var cat = GameContent.Category(m.Cat);
                var catCol = C(cat.Color);
                var card = UIKit.Box(parent, "Meme " + m.Id, C("#15151c"), 14);
                card.gameObject.AddComponent<RectMask2D>();
                var mc = card.gameObject.AddComponent<MemeCard>();
                mc.Meme = m;
                // tinted background like linear-gradient(160deg, cat 35%, #1a1a22)
                var tint = UIKit.Box(card.transform, "Tint", Color.Lerp(C("#1a1a22"), catCol, 0.35f), 14);
                tint.rectTransform.Stretch();
                var col = UIKit.Rect("Column", card.transform).Stretch();
                col.VLayout();

                // header
                var head = UIKit.Rect("Head", col);
                head.HLayout(new RectOffset(8, 8, 5, 5), 4);
                head.LE(minH: Em(1.1f) + 10, prefH: Em(1.1f) + 10);
                if (key > 0)
                {
                    var badge = UIKit.Box(head, "Key", Util.Hex("#2c2c3c"), 6);
                    badge.HLayout(new RectOffset(5, 5, 0, 0), 0, TextAnchor.MiddleCenter);
                    var keyText = UIKit.Label(badge.transform, key.ToString(), Em(1f), Util.Hex("#ececf3"), TextAnchor.MiddleCenter, true);
                    keyText.horizontalOverflow = HorizontalWrapMode.Overflow;
                    badge.LE(minW: Em(1.6f), prefW: Em(1.6f));
                    mc.KeyBadge = badge; mc.KeyText = keyText;
                }
                var plat = Label(head, "@" + m.PlatformName.ToLowerInvariant(), 12f / 13f, "#c4c4d6");
                plat.verticalOverflow = VerticalWrapMode.Truncate; // cut off instead of running under the chip
                plat.LE(minW: 0, prefW: 0, flexW: 1);
                if (m.Region != null) UIKit.Icon(head, GameContent.Region(m.Region).Icon, Em(1.1f));
                var chip = UIKit.Box(head, "Chip", catCol, 8);
                chip.HLayout(new RectOffset(5, 5, 1, 1));
                var chipText = Label(chip.transform, cat.Name, 12f / 13f, "#111111", bold: true);
                chipText.horizontalOverflow = HorizontalWrapMode.Overflow;
                chipText.color = new Color(0.07f, 0.07f, 0.07f);
                chip.LE(minW: chipText.preferredWidth + 10);
                var fmtDef = GameContent.Format(m.Format);
                UIKit.Icon(head, fmtDef.Icon, Em(1f));
                if (m.Format == "video")
                {
                    var dur = Label(head, "0:" + m.Duration.ToString("00"), 12f / 13f, "#ececf3");
                    dur.horizontalOverflow = HorizontalWrapMode.Overflow;
                    dur.LE(minW: dur.preferredWidth);
                }

                // body
                var body = UIKit.Rect("Body", col);
                body.LE(minH: 0, flexH: 1, flexW: 1);
                body.gameObject.AddComponent<RectMask2D>();
                Template(body);

                // progress
                var prog = UIKit.Box(col, "Progress", Color.black);
                prog.LE(minH: 4, prefH: 4);
                mc.Fill = UIKit.Box(prog.transform, "Fill", C("#3ddc84"));
                mc.Fill.rectTransform.anchorMin = Vector2.zero; mc.Fill.rectTransform.anchorMax = V(0, 1);
                mc.Fill.rectTransform.offsetMin = mc.Fill.rectTransform.offsetMax = Vector2.zero;
                if (m.Format == "video")
                {
                    var mark = UIKit.Box(prog.transform, "Mark", Color.white);
                    mark.rectTransform.Place(V(0, 0.5f), V(0.5f, 0.5f), Vector2.zero, V(2, 8));
                    mc.Mark = mark.rectTransform;
                }

                mc.ReadyBorder = UIKit.Box(card.transform, "Ready", C("#3ddc84"));
                mc.ReadyBorder.sprite = GameArt.RoundedBorder;
                mc.ReadyBorder.type = Image.Type.Sliced;
                mc.ReadyBorder.pixelsPerUnitMultiplier = 16f / 14f;
                mc.ReadyBorder.rectTransform.Stretch();
                mc.ReadyBorder.enabled = false;
                return mc;
            }

            // ---------------------------------------------------------------- building blocks

            Text Label(Transform p, string s, float em, string color, bool bold = false, TextAnchor align = TextAnchor.UpperLeft)
            {
                var t = UIKit.Label(p, s, Em(em), C(color), align, bold);
                t.verticalOverflow = VerticalWrapMode.Overflow;
                t.lineSpacing = 0.95f;
                return t;
            }

            RectTransform Root(RectTransform body, string bg)
            {
                var img = UIKit.Box(body, "Template " + m.Template, C(bg));
                img.rectTransform.Stretch();
                return img.rectTransform;
            }

            RectTransform Col(Transform p, RectOffset pad = null, float spacing = 0, string bg = null)
            {
                var r = bg != null ? UIKit.Box(p, "Col", C(bg)).rectTransform : UIKit.Rect("Col", p);
                r.VLayout(pad, spacing);
                return r;
            }

            RectTransform Row(Transform p, float spacing = 0, RectOffset pad = null, TextAnchor align = TextAnchor.MiddleLeft, string bg = null)
            {
                var r = bg != null ? UIKit.Box(p, "Row", C(bg)).rectTransform : UIKit.Rect("Row", p);
                r.HLayout(pad, spacing, align);
                return r;
            }

            void Spacer(Transform p, float flexW = 1) => UIKit.Rect("Spacer", p).LE(minW: 0, flexW: flexW);
            void Gap(Transform p, float em) => UIKit.Rect("Gap", p).LE(minH: Px(em), prefH: Px(em));
            void Line(Transform p, string color, float h = 1) => UIKit.Box(p, "Line", C(color)).LE(minH: h, prefH: h);

            /// The drawn scene, scaled to cover its box (like preserveAspectRatio="xMidYMid slice").
            RectTransform Art(Transform p, string key = null, float flex = 1, bool round = false, RectOffset margin = null, bool layout = true, bool? anim = null, Color? tint = null)
            {
                RectTransform outer = UIKit.Rect("Art", p);
                RectTransform box = outer;
                if (margin != null)
                {
                    outer.VLayout(margin);
                    box = UIKit.Rect("Inner", outer);
                    box.LE(minH: 0, flexH: 1, flexW: 1);
                }
                if (layout) outer.LE(minH: Px(2), flexH: flex, flexW: 1);
                if (round)
                {
                    var maskImg = UIKit.Box(box, "Mask", Color.white, Px(0.8f));
                    maskImg.rectTransform.Stretch();
                    maskImg.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                    box = maskImg.rectTransform;
                }
                else box.gameObject.AddComponent<RectMask2D>();
                var raw = UIKit.Rect("Scene", box).gameObject.AddComponent<RawImage>();
                raw.raycastTarget = false;
                raw.texture = GameArt.Art(key ?? m.Art, gray);
                if (tint.HasValue) raw.color = tint.Value;
                raw.rectTransform.anchorMin = raw.rectTransform.anchorMax = V(0.5f, 0.5f);
                var fit = raw.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = 4f / 3f;
                bool doAnim = anim ?? (m.Format != "picture");
                if (doAnim)
                {
                    var a = raw.gameObject.AddComponent<LoopAnim>();
                    a.mode = m.Format == "video" ? LoopAnim.Mode.Pan : LoopAnim.Mode.Wiggle;
                    a.period = m.Format == "video" ? 5f : 0.7f;
                }
                return outer;
            }

            RectTransform Fill(RectTransform root, RectTransform child) { child.Stretch(); child.GetComponent<LayoutElement>()?.SetIgnore(); return child; }

            Image Avatar(Transform p, int seed, string name, float em = 2.4f, bool square = false)
            {
                var img = square ? UIKit.Box(p, "Avatar", C(Util.PickSeed(GameContent.Faces, seed, 3)), Px(em) * 0.2f)
                                 : UIKit.CircleImg(p, "Avatar", C(Util.PickSeed(GameContent.Faces, seed, 3)));
                img.LE(Px(em), Px(em), Px(em), Px(em));
                var t = UIKit.Label(img.transform, name.Substring(0, 1).ToUpperInvariant(), Mathf.RoundToInt(Px(em) * 0.45f), Color.white, TextAnchor.MiddleCenter, true);
                t.rectTransform.Stretch();
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                return img;
            }

            Image Ring(Transform p, int seed, string name, float em = 2.2f)
            {
                var ring = UIKit.CircleImg(p, "Ring", C("#ee2a7b"));
                ring.LE(Px(em), Px(em), Px(em), Px(em));
                var inner = UIKit.CircleImg(ring.transform, "Gap", C("#000000"));
                inner.rectTransform.Stretch(2, 2, 2, 2);
                var av = Avatar(ring.transform, seed, name, em - 0.5f);
                av.rectTransform.Stretch(Px(0.25f) + 1, Px(0.25f) + 1, Px(0.25f) + 1, Px(0.25f) + 1);
                return ring;
            }

            /// emoji + text, e.g. a like counter
            RectTransform IconText(Transform p, string emoji, string text, float em, string color, bool bold = false)
            {
                var r = Row(p, Px(0.25f));
                foreach (var e in emoji.Split(' ')) if (e.Length > 0) UIKit.Icon(r, e, Em(em * 1.1f));
                if (!string.IsNullOrEmpty(text)) Label(r, text, em, color, bold).horizontalOverflow = HorizontalWrapMode.Overflow;
                return r;
            }

            RectTransform Overlay(Transform root, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 offMin, Vector2 offMax)
            {
                var r = UIKit.Rect("Overlay", root);
                r.anchorMin = anchorMin; r.anchorMax = anchorMax; r.pivot = pivot;
                r.offsetMin = offMin; r.offsetMax = offMax;
                return r;
            }

            /// A box pinned to the top or bottom edge whose height follows its content.
            RectTransform Pinned(Transform root, bool top, float left, float right, float y, string bg = null, float radius = 0)
            {
                var r = bg != null ? UIKit.Box(root, "Pinned", C(bg), radius).rectTransform : UIKit.Rect("Pinned", root);
                r.anchorMin = V(0, top ? 1 : 0); r.anchorMax = V(1, top ? 1 : 0); r.pivot = V(0.5f, top ? 1 : 0);
                r.offsetMin = V(left, 0); r.offsetMax = V(-right, 0);
                r.anchoredPosition = V((left - right) / 2, top ? -y : y);
                r.FitHeight();
                return r;
            }

            Text Shadowed(Text t) { var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = new Color(0, 0, 0, 0.9f); s.effectDistance = V(1, -1); return t; }

            string Pick(string[] arr, int off = 0) => Util.PickSeed(arr, m.Id, off);
            string Name(int off = 0) => Util.PickSeed(GameContent.Names, m.Id, off);
            string Count(int off, int lo, int hi) => Util.Kfmt(Util.CountFor(m.Id, off, lo, hi));
            int CountN(int off, int lo, int hi) => Util.CountFor(m.Id, off, lo, hi);
            static string First(string s) => s.Split('.')[0];

            // ---------------------------------------------------------------- formats

            void Template(RectTransform body)
            {
                switch (m.Template)
                {
                    case "macro": Macro(body); break;
                    case "tweet": Tweet(body); break;
                    case "facebook": Facebook(body); break;
                    case "insta": Insta(body); break;
                    case "twopanel": TwoPanel(body); break;
                    case "brain": Brain(body); break;
                    case "chat": Chat(body); break;
                    case "reddit": Reddit(body); break;
                    case "nobody": Nobody(body); break;
                    case "notes": Notes(body); break;
                    case "comments": Comments(body); break;
                    case "dm": Dm(body); break;
                    case "gifcap": GifCap(body); break;
                    case "tiktok": TikTok(body); break;
                    case "reel": Reel(body); break;
                    case "news": News(body); break;
                    case "linkedin": LinkedIn(body); break;
                    case "poll": Poll(body); break;
                    case "wikihow": WikiHow(body); break;
                    case "review": Review(body); break;
                    case "slack": Slack(body); break;
                    case "story": Story(body); break;
                    case "upload": Upload(body); break;
                    default: Macro(body); break;
                }
            }

            void Macro(RectTransform body)
            {
                var root = Root(body, "#000000");
                Fill(root, Art(root, layout: false));
                var parts = Util.SplitCaption(m.Caption);
                for (int i = 0; i < 2; i++)
                {
                    if (string.IsNullOrEmpty(parts[i])) continue;
                    var box = Pinned(root, i == 0, Px(0.5f), Px(0.5f), Px(0.4f), "#ffffff", Px(0.4f));
                    box.GetComponent<Image>().color = C("#ffffff", 0.94f);
                    box.VLayout(Pad(0.5f, 0.2f));
                    Label(box, parts[i], 1.25f, "#111111", true, TextAnchor.MiddleCenter);
                }
            }

            void Tweet(RectTransform body)
            {
                var root = Root(body, "#000000");
                var col = Col(root, Pad(0.7f, 0.6f), Px(0.3f)); col.Stretch();
                string n = Name();
                var head = Row(col, Px(0.6f));
                Avatar(head, m.Id, n);
                var who = Col(head);
                var nameRow = Row(who, Px(0.3f));
                Label(nameRow, n, 1f, "#ffffff", true).horizontalOverflow = HorizontalWrapMode.Overflow;
                Label(nameRow, "✔", 0.85f, "#1d9bf0");
                Label(who, "@" + new string(n.ToLowerInvariant().Where(ch => char.IsLetterOrDigit(ch) || ch == '_').ToArray()), 0.85f, "#b4bfca");
                Spacer(head);
                Label(head, "X", 1.3f, "#ffffff", true);
                Label(col, m.Caption, 1.15f, "#e7e9ea");
                Art(col, round: true, margin: Pad(0.7f, 0.4f));
                var stats = Row(col, 0);
                stats.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
                IconText(stats, "💬", Count(1, 40, 9000), 0.85f, "#71767b");
                IconText(stats, "🔁", Count(2, 200, 90000), 0.85f, "#71767b");
                IconText(stats, "", "♥ " + Count(3, 1000, 900000), 0.85f, "#71767b");
            }

            void Facebook(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                string n = Pick(new[] { "Linda Kowalski", "Big Mike", "Grandma Rosa", "Dave Funnyguy", "Barbara Q. Smith" });
                var head = Row(col, Px(0.6f), Pad(0.6f, 0.5f));
                Avatar(head, m.Id, n);
                var who = Col(head);
                Label(who, n, 1f, "#1c1e21", true);
                IconText(who, "🌍", CountN(4, 1, 23) + "h ·", 0.85f, "#65676b");
                var text = Col(col, new RectOffset(Px(0.7f), Px(0.7f), 0, Px(0.5f)));
                Label(text, m.Caption + " <b>SHARE if you agree!!</b>", 1.1f, "#1c1e21");
                Art(col);
                var bar = Row(col, Px(0.4f), Pad(0.7f, 0.4f));
                IconText(bar, "👍 ❤️", Count(5, 30, 40000), 0.85f, "#65676b");
                Spacer(bar);
                Label(bar, $"{CountN(6, 2, 900)} comments · {CountN(7, 1, 2000)} shares", 0.85f, "#65676b").horizontalOverflow = HorizontalWrapMode.Overflow;
                Line(col, "#dddddd");
                var actions = Row(col, 0, Pad(0.4f, 0.45f), TextAnchor.MiddleCenter);
                actions.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
                IconText(actions, "👍", "Like", 0.9f, "#65676b", true);
                IconText(actions, "💬", "Comment", 0.9f, "#65676b", true);
                IconText(actions, "", "↪ Share", 0.9f, "#65676b", true);
            }

            /// A meme uploaded to memes/<category>/: the whole picture, letterboxed, never cropped
            /// (the joke is usually written in the picture), with the file name as the caption.
            void Upload(RectTransform body)
            {
                var root = Root(body, "#000000");
                var col = Col(root); col.Stretch();
                string n = First(Name(1));
                var head = Row(col, Px(0.6f), Pad(0.6f, 0.45f));
                Ring(head, m.Id, n);
                Label(head, n, 1f, "#ffffff", true).horizontalOverflow = HorizontalWrapMode.Overflow;
                Spacer(head);
                Label(head, "•••", 1f, "#aaaaaa");
                var cap = Col(col, new RectOffset(Px(0.7f), Px(0.7f), 0, Px(0.35f)));
                Label(cap, m.Caption, 1.05f, "#ffffff", true);
                var box = UIKit.Box(col, "Media", C("#111111")).rectTransform;
                box.LE(minH: Px(2), flexH: 1, flexW: 1);
                box.gameObject.AddComponent<RectMask2D>();
                var tex = GameArt.Art(m.Art, gray);
                var raw = UIKit.Rect("Upload", box).gameObject.AddComponent<RawImage>();
                raw.raycastTarget = false;
                raw.texture = tex;
                raw.rectTransform.anchorMin = raw.rectTransform.anchorMax = V(0.5f, 0.5f);
                var fit = raw.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fit.aspectRatio = tex ? (float)tex.width / tex.height : 1f;
                var stats = Row(col, Px(1.1f), Pad(0.7f, 0.4f));
                Label(stats, "♡ " + Count(8, 200, 2000000), 0.9f, "#dddddd").horizontalOverflow = HorizontalWrapMode.Overflow;
                IconText(stats, "💬", Count(1, 40, 9000), 0.9f, "#dddddd");
                Label(stats, "➤", 0.9f, "#dddddd");
                Spacer(stats);
            }

            void Insta(RectTransform body)
            {
                var root = Root(body, "#000000");
                var col = Col(root); col.Stretch();
                string n = First(Name(1));
                var head = Row(col, Px(0.6f), Pad(0.6f, 0.45f));
                Ring(head, m.Id, n);
                Label(head, n, 1f, "#ffffff", true).horizontalOverflow = HorizontalWrapMode.Overflow;
                Spacer(head);
                Label(head, "•••", 1f, "#aaaaaa");
                Art(col);
                var actions = Row(col, Px(0.5f), new RectOffset(Px(0.7f), Px(0.7f), Px(0.35f), 0));
                Label(actions, "♡", 1.25f, "#ffffff");
                UIKit.Icon(actions, "💬", Em(1.25f));
                Label(actions, "➤", 1.25f, "#ffffff");
                Spacer(actions);
                UIKit.Icon(actions, "🔖", Em(1.25f));
                var likes = Col(col, Pad(0.7f, 0.15f));
                Label(likes, Count(8, 200, 2000000) + " likes", 1f, "#ffffff", true);
                var cap = Col(col, new RectOffset(Px(0.7f), Px(0.7f), 0, Px(0.5f)));
                Label(cap, $"<b>{n}</b> {m.Caption} <color=#6fb3ff>#relatable #mood #fyp</color>", 0.95f, "#ffffff");
            }

            void TwoPanel(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                string bad = Pick(new[] { "Doing actual work", "Replying to emails", "Sleeping 8 hours", "Going outside", "Drinking water", "Touching grass" });
                for (int i = 0; i < 2; i++)
                {
                    var panel = Row(col);
                    panel.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                    panel.LE(minH: 0, flexH: 1, flexW: 1);
                    var art = i == 0 ? Art(panel, "desk_person_0", anim: false, tint: new Color(0.85f, 0.85f, 0.85f)) : Art(panel);
                    art.LE(minH: 0, flexH: 1, flexW: 0.92f);
                    if (i == 0) art.GetComponentInChildren<RawImage>().texture = GameArt.Art("desk_person_0", true);
                    var pt = Col(panel, Pad(0.5f, 0.5f));
                    pt.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
                    pt.LE(minH: 0, flexH: 1, flexW: 1);
                    Label(pt, i == 0 ? bad : m.Caption, 1.05f, "#111111", true, TextAnchor.MiddleCenter);
                    if (i == 0) Line(col, "#111111", 3);
                }
            }

            void Brain(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                string[] tiers = { Pick(new[] { "Check the news", "Open email", "Look at a spreadsheet" }), "Scroll for a few minutes", "Scroll all day", m.Caption };
                string[] icons = { "🧠", "🧠", "✨ 🧠 ✨", "🌌 🧠 🌌" };
                string[] bgs = { "#c4c4c4", "#a6cff2", "#ffc862", "#da7bea" };
                for (int i = 0; i < 4; i++)
                {
                    var tier = Row(col);
                    tier.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                    tier.LE(minH: 0, flexH: 1, flexW: 1);
                    var pt = Col(tier, Pad(0.6f, 0.3f));
                    pt.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
                    pt.LE(flexW: 1);
                    Label(pt, tiers[i], 0.95f, "#111111", true);
                    var ico = Row(tier, 0, null, TextAnchor.MiddleCenter, bgs[i]);
                    ico.LE(minW: Px(4), prefW: Px(5), flexW: 0.39f);
                    foreach (var e in icons[i].Split(' ')) UIKit.Icon(ico, e, Em(i < 2 ? 1.5f : 1.1f));
                    Line(col, "#111111", 2);
                }
            }

            RectTransform Bubble(Transform col, bool right, string bg, float flexH = 0)
            {
                var row = Row(col);
                row.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                if (flexH > 0) row.LE(minH: 0, flexH: flexH, flexW: 1);
                if (right) Spacer(row, 18);
                var bubble = UIKit.Box(row, "Bubble", C(bg), Px(1f)).rectTransform;
                bubble.LE(minW: 0, prefW: 0, flexW: 82);
                bubble.VLayout(Pad(0.7f, 0.5f), Px(0.2f));
                if (!right) Spacer(row, 18);
                return bubble;
            }

            void Chat(RectTransform body)
            {
                var root = Root(body, "#0d1117");
                var col = Col(root, Pad(0.5f, 0.4f), Px(0.45f)); col.Stretch();
                string a = First(Name(2)), b = First(Name(5));
                var head = Row(col, Px(0.4f), new RectOffset(Px(0.3f), Px(0.3f), Px(0.2f), Px(0.45f)));
                Label(head, "‹ <b>work group</b>", 1f, "#e6edf3").horizontalOverflow = HorizontalWrapMode.Overflow;
                UIKit.Icon(head, "💼", Em(1f));
                Label(head, "12 members", 0.85f, "#b4bfca").horizontalOverflow = HorizontalWrapMode.Overflow;
                Line(col, "#30363d");
                var b1 = Bubble(col, false, "#21262d");
                Label(b1, a, 0.8f, "#7ee787", true);
                Label(b1, Pick(new[] { "anyone seen the report??", "did you see the thing", "meeting moved again", "who ate my yogurt" }), 1.02f, "#e6edf3");
                var b2 = Bubble(col, true, "#1f6feb", 1);
                Label(b2, m.Caption, 1.02f, "#ffffff");
                Art(b2, round: true);
                var b3 = Bubble(col, false, "#21262d");
                Label(b3, b, 0.8f, "#7ee787", true);
                IconText(b3, "😭 😭 😭", "stop", 1.02f, "#e6edf3");
            }

            void Reddit(RectTransform body)
            {
                var root = Root(body, "#1a1a1b");
                var row = Row(root); row.Stretch();
                row.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                var vote = Col(row, new RectOffset(0, 0, Px(0.6f), 0), Px(0.2f), "#161617");
                vote.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
                vote.LE(minW: Px(2.8f), prefW: Px(2.8f));
                Label(vote, "▲", 0.95f, "#818384", false, TextAnchor.UpperCenter);
                Label(vote, Count(9, 400, 90000), 0.8f, "#d7dadc", true, TextAnchor.UpperCenter);
                Label(vote, "▼", 0.95f, "#818384", false, TextAnchor.UpperCenter);
                var main = Col(row, Pad(0.5f, 0.5f), Px(0.35f));
                main.LE(minW: 0, flexW: 1);
                string sub = Pick(new[] { "r/memes", "r/mildlyinfuriating", "r/me_irl", "r/wholesome", "r/antiwork" });
                Label(main, $"<b>{sub}</b> · u/{First(Name(4))}", 0.85f, "#b4bfca");
                Label(main, m.Caption, 1.1f, "#d7dadc", true);
                Art(main, round: true);
                IconText(main, "💬", Count(10, 20, 6000) + " comments", 0.85f, "#b4bfca");
            }

            void Nobody(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                var top = Col(col, Pad(0.8f, 0.6f));
                Label(top, "<b>Nobody:</b>", 1.15f, "#111111");
                Gap(top, 0.9f);
                Label(top, "<b>Me:</b> " + m.Caption, 1.15f, "#111111");
                Line(col, "#dddddd");
                Art(col);
            }

            void Notes(RectTransform body)
            {
                var root = Root(body, "#1c1c1e");
                var col = Col(root, Pad(0.8f, 0.5f), Px(0.2f)); col.Stretch();
                var bar = Row(col);
                Label(bar, "‹ Notes", 1f, "#ffd60a").horizontalOverflow = HorizontalWrapMode.Overflow;
                Spacer(bar);
                Label(bar, "Done", 1f, "#ffd60a");
                Label(col, Pick(new[] { "3:47 AM", "2:13 AM", "4:02 AM", "11:58 PM" }), 0.8f, "#8e8e93", false, TextAnchor.UpperCenter);
                Label(col, m.Caption, 1.3f, "#f2f2f7", true);
                Label(col, "- " + Pick(new[] { "buy milk", "do the thing", "call mom", "stop scrolling", "drink water", "fix my life" }), 1f, "#f2f2f7");
                var struck = Label(col, "- " + Pick(new[] { "sleep", "touch grass", "be a person" }, 2), 1f, "#8e8e93");
                var strike = UIKit.Box(struck.transform, "Strike", C("#8e8e93"));
                strike.rectTransform.anchorMin = V(0, 0.5f); strike.rectTransform.anchorMax = V(0, 0.5f);
                strike.rectTransform.pivot = V(0, 0.5f);
                strike.rectTransform.sizeDelta = V(struck.preferredWidth, 1);
                Art(col, round: true, margin: Pad(0, 0.4f));
            }

            void Comments(RectTransform body)
            {
                var root = Root(body, "#121212");
                var col = Col(root); col.Stretch();
                Art(col, flex: 1.2f);
                var head = Col(col, Pad(0.7f, 0.45f));
                Label(head, m.Caption, 1f, "#ffffff", true);
                Line(col, "#333333");
                string[] lines = { "this is so real", "why is this me", "I'm crying in the office", "who sent you into my life", "this hit different", "not me watching this at work", "the algorithm knows me" };
                for (int i = 0; i < 2; i++)
                {
                    var cm = Row(col, Px(0.6f), Pad(0.7f, 0.4f), TextAnchor.UpperLeft);
                    string n = Name(10 + i);
                    var av = UIKit.CircleImg(cm, "Avatar", C(Util.PickSeed(GameContent.Faces, m.Id, 10 + i)));
                    av.LE(Px(2), Px(2), Px(2), Px(2));
                    UIKit.Label(av.transform, n.Substring(0, 1).ToUpperInvariant(), Px(0.9f), Color.white, TextAnchor.MiddleCenter, true).rectTransform.Stretch();
                    var c = Col(cm); c.LE(minW: 0, flexW: 1);
                    Label(c, n, 0.95f, "#ffffff", true);
                    Label(c, Pick(lines, 20 + i), 0.95f, "#ffffff");
                    Label(c, "♥ " + Count(30 + i, 10, 90000) + " · Reply", 0.8f, "#b4bfca");
                }
            }

            void Dm(RectTransform body)
            {
                var root = Root(body, "#000000");
                var col = Col(root, null, Px(0.3f)); col.Stretch();
                string n = First(Name(3));
                var head = Row(col, Px(0.6f), Pad(0.6f, 0.45f));
                Ring(head, m.Id, n);
                var who = Col(head);
                Label(who, n, 1f, "#ffffff", true);
                Label(who, "Active now", 0.85f, "#b4bfca");
                Line(col, "#262626");
                Art(col, round: true, margin: Pad(0.5f, 0.3f));
                var b1 = Bubble(col, false, "#262626");
                Label(b1, m.Caption, 1f, "#ffffff");
                var b2 = Bubble(col, true, "#5b55ea");
                Label(b2, Pick(new[] { "LMAOOO", "stop it", "send more", "I am dead 💀", "bro 😭", "forwarding to the group chat" }), 1f, "#ffffff");
                Gap(col, 0.3f);
            }

            void GifCap(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                var text = Col(col, Pad(0.7f, 0.5f));
                Label(text, m.Caption, 1.1f, "#111111", true);
                var art = Art(col, anim: true);
                var badge = UIKit.Box(art, "GIF", new Color(0, 0, 0, 0.65f), Px(0.4f));
                badge.rectTransform.Place(V(0, 0), V(0, 0), V(Px(0.5f), Px(0.5f)), V(Px(2.6f), Px(1.3f)));
                badge.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                UIKit.Label(badge.transform, "GIF", Em(0.7f), Color.white, TextAnchor.MiddleCenter, true).rectTransform.Stretch();
            }

            RectTransform SideBar(RectTransform root)
            {
                var side = Overlay(root, V(1, 0), V(1, 0), V(1, 0), V(-Px(3), Px(3.2f)), V(-Px(0.4f), Px(3.2f)));
                side.VLayout(null, Px(0.6f), TextAnchor.LowerCenter);
                side.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = true;
                var fit = side.gameObject.AddComponent<ContentSizeFitter>();
                fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                return side;
            }

            void SideItem(Transform side, string glyph, string emoji, string small)
            {
                var c = Col(side, null, 0);
                c.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
                c.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
                if (emoji != null) UIKit.Icon(c, emoji, Em(1.35f));
                else Shadowed(Label(c, glyph, 1.35f, "#ffffff", false, TextAnchor.MiddleCenter));
                if (small != null) Shadowed(Label(c, small, 0.65f, "#ffffff", false, TextAnchor.MiddleCenter)).horizontalOverflow = HorizontalWrapMode.Overflow;
            }

            void TikTok(RectTransform body)
            {
                var root = Root(body, "#000000");
                Fill(root, Art(root, layout: false));
                string n = Name(6);
                var side = SideBar(root);
                var avBox = Col(side); avBox.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
                avBox.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
                Avatar(avBox, m.Id, n, 1.6f);
                SideItem(side, "♥", null, Count(11, 1000, 5000000));
                SideItem(side, null, "💬", Count(12, 100, 90000));
                SideItem(side, "➤", null, "Share");
                // big caption in the middle
                var sub = Overlay(root, V(0, 0.62f), V(1, 0.62f), V(0.5f, 1), V(Px(0.6f), 0), V(-Px(3.4f), 0));
                sub.FitHeight();
                sub.VLayout(null, 0, TextAnchor.UpperCenter);
                sub.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
                var w1 = UIKit.Box(sub, "Caption", new Color(0, 0, 0, 0.82f)).rectTransform;
                w1.VLayout(Pad(0.4f, 0.1f));
                Label(w1, m.Caption, 1.3f, "#ffffff", true, TextAnchor.MiddleCenter);
                // info
                var info = Pinned(root, false, Px(0.6f), Px(3.5f), Px(0.6f));
                info.VLayout(null, Px(0.25f));
                Shadowed(Label(info, "@" + n, 0.9f, "#ffffff", true));
                Shadowed(Label(info, string.Join(" ", m.Caption.Split(' ').Take(5)) + "… <b>#fyp #foryou</b>", 0.9f, "#ffffff"));
                Shadowed(Label(info, "♫ original sound - " + n, 0.9f, "#ffffff"));
            }

            void Reel(RectTransform body)
            {
                var root = Root(body, "#000000");
                Fill(root, Art(root, layout: false, anim: true));
                string n = First(Name(7));
                var top = Overlay(root, V(0, 1), V(0, 1), V(0, 1), V(Px(0.7f), -Px(2)), V(Px(8), -Px(0.4f)));
                Shadowed(Label(top, "Reels", 1.3f, "#ffffff", true)).rectTransform.Stretch();
                var side = SideBar(root);
                SideItem(side, "♡", null, Count(13, 1000, 900000));
                SideItem(side, null, "💬", Count(14, 100, 9000));
                SideItem(side, "➤", null, null);
                SideItem(side, "⋮", null, null);
                var cap = Pinned(root, false, Px(0.6f), Px(3.5f), Px(0.6f));
                cap.VLayout(null, Px(0.3f));
                var who = Row(cap, Px(0.4f));
                Ring(who, m.Id, n, 1.8f);
                Shadowed(Label(who, n, 0.95f, "#ffffff", true)).horizontalOverflow = HorizontalWrapMode.Overflow;
                var follow = UIKit.Box(who, "Follow", Color.white, Px(0.4f));
                follow.sprite = GameArt.RoundedBorder;
                follow.HLayout(Pad(0.4f, 0));
                Label(follow.transform, "Follow", 0.8f, "#ffffff").horizontalOverflow = HorizontalWrapMode.Overflow;
                Shadowed(Label(cap, m.Caption, 0.95f, "#ffffff"));
            }

            void News(RectTransform body)
            {
                var root = Root(body, "#000000");
                Fill(root, Art(root, layout: false));
                var live = UIKit.Box(root, "Live", C("#c0392b"), Px(0.3f));
                live.rectTransform.Place(V(0, 1), V(0, 1), V(Px(0.6f), -Px(0.5f)), V(Px(4), Px(1.4f)));
                UIKit.Label(live.transform, "● LIVE", Em(0.8f), Color.white, TextAnchor.MiddleCenter, true).rectTransform.Stretch();
                live.gameObject.AddComponent<LoopAnim>().mode = LoopAnim.Mode.Pulse;
                live.GetComponent<LoopAnim>().period = 1.2f;
                // ticker
                float tickerH = Px(1.9f) * 0.85f + 2;
                var ticker = UIKit.Box(root, "Ticker", C("#f0f0f0"));
                ticker.rectTransform.anchorMin = V(0, 0); ticker.rectTransform.anchorMax = V(1, 0); ticker.rectTransform.pivot = V(0.5f, 0);
                ticker.rectTransform.offsetMin = V(0, 0); ticker.rectTransform.offsetMax = V(0, tickerH);
                ticker.gameObject.AddComponent<RectMask2D>();
                var tt = UIKit.Label(ticker.transform, Pick(new[] { "EXPERTS BAFFLED", "LOCAL MAN SAYS \"HONESTLY, SAME\"", "MORE ON THIS STORY AT 11", "NO ONE KNOWS WHY" }) + "  •••  " +
                    Pick(new[] { "OFFICE COFFEE SHORTAGE CONTINUES", "SCIENTISTS SHRUG", "MONDAY STILL EXISTS" }, 2), Em(0.85f), C("#111111"), TextAnchor.MiddleLeft, true);
                tt.horizontalOverflow = HorizontalWrapMode.Overflow;
                tt.rectTransform.anchorMin = V(0, 0); tt.rectTransform.anchorMax = V(0, 1); tt.rectTransform.pivot = V(0, 0.5f);
                tt.rectTransform.sizeDelta = V(tt.preferredWidth + 10, 0);
                var tick = tt.gameObject.AddComponent<LoopAnim>(); tick.mode = LoopAnim.Mode.Ticker; tick.period = 9f;
                // breaking bar
                var bar = Pinned(root, false, 0, 0, tickerH);
                bar.HLayout(null, 0);
                bar.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                var brk = UIKit.Box(bar, "Breaking", C("#c0392b"));
                brk.HLayout(Pad(0.6f, 0.35f), 0, TextAnchor.MiddleCenter);
                Label(brk.transform, "BREAKING", 0.85f, "#ffffff", true).horizontalOverflow = HorizontalWrapMode.Overflow;
                var hl = UIKit.Box(bar, "Headline", C("#0b2a6b"));
                hl.VLayout(Pad(0.6f, 0.4f));
                hl.LE(minW: 0, flexW: 1);
                Label(hl.transform, m.Caption, 1f, "#ffffff", true);
            }

            void LinkedIn(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                string n = Pick(new[] { "Chad Visionary", "Kimberly Synergy-Jones", "Brett (Thought Leader)", "Dr. Hustle McGrind", "Tiffany, Chief Vibes Officer" });
                var head = Row(col, Px(0.5f), Pad(0.6f, 0.45f));
                Avatar(head, m.Id, n);
                var who = Col(head); who.LE(minW: 0, flexW: 1);
                Label(who, $"<b>{n}</b> <color=#666666>· 1st</color>", 1f, "#191919");
                Label(who, Pick(new[] { "CEO of Me · Ex-Intern", "Disrupting disruption", "Top Voice in Breathing", "Ninja · Rockstar · Guru" }, 1), 0.85f, "#666666");
                var text = Col(col, new RectOffset(Px(0.7f), Px(0.7f), 0, Px(0.4f)));
                Label(text, m.Caption + "\n\n" + Pick(new[] { "Agree?", "Thoughts?", "What did this teach you about B2B sales?", "I'm humbled.", "Let that sink in." }, 2), 0.95f, "#191919");
                Art(col);
                Line(col, "#e6e6e6");
                var bar = Row(col, Px(0.3f), Pad(0.7f, 0.35f));
                IconText(bar, "👏 💡 ❤️", $"{Count(20, 50, 40000)} · {CountN(21, 3, 900)} comments", 0.8f, "#666666");
            }

            void Poll(RectTransform body)
            {
                var root = Root(body, "#000000");
                var col = Col(root, Pad(0.7f, 0.6f), Px(0.3f)); col.Stretch();
                string n = Name(8);
                var head = Row(col, Px(0.6f));
                Avatar(head, m.Id, n);
                var who = Col(head);
                Label(who, n, 1f, "#ffffff", true);
                Label(who, "poll · " + Count(23, 300, 90000) + " votes", 0.85f, "#b4bfca");
                Label(col, m.Caption, 1.15f, "#e7e9ea");
                Art(col, round: true, margin: Pad(0.7f, 0.4f));
                string[] opts = { Pick(new[] { "yes", "same", "every day", "this is me" }), Pick(new[] { "no", "never", "I'm in danger", "only on mondays" }, 1) };
                int a = CountN(22, 40, 90);
                int[] pct = { a, 100 - a };
                for (int i = 0; i < 2; i++)
                {
                    var o = UIKit.Box(col, "Option", C("#16181c"), Px(0.3f));
                    o.LE(minH: Em(0.9f) + Px(0.6f), prefH: Em(0.9f) + Px(0.6f));
                    var fill = UIKit.Box(o.transform, "Fill", C(i == 0 ? "#1d9bf0" : "#333639"), Px(0.3f));
                    fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = V(pct[i] / 100f, 1);
                    fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
                    var l = Label(o.transform, opts[i], 0.9f, "#ffffff", true, TextAnchor.MiddleLeft); l.rectTransform.Stretch(Px(0.5f), 0, Px(0.5f), 0);
                    var r = Label(o.transform, pct[i] + "%", 0.9f, "#ffffff", false, TextAnchor.MiddleRight); r.rectTransform.Stretch(Px(0.5f), 0, Px(0.5f), 0);
                }
            }

            void WikiHow(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                var top = Col(col, Pad(0.7f, 0.35f), 0, "#93b874");
                Label(top, "wiki<b>How</b> to Survive the Workday", 0.9f, "#ffffff");
                Art(col);
                var step = Row(col, Px(0.6f), Pad(0.7f, 0.5f));
                var n = UIKit.CircleImg(step, "N", C("#93b874"));
                n.LE(Px(1.8f), Px(1.8f), Px(1.8f), Px(1.8f));
                UIKit.Label(n.transform, CountN(24, 2, 14).ToString(), Em(0.9f), Color.white, TextAnchor.MiddleCenter, true).rectTransform.Stretch();
                Label(step, m.Caption, 1f, "#222222", true).LE(minW: 0, flexW: 1);
            }

            void Review(RectTransform body)
            {
                var root = Root(body, "#ffffff");
                var col = Col(root); col.Stretch();
                Art(col);
                var b = Col(col, new RectOffset(Px(0.7f), Px(0.7f), Px(0.4f), Px(0.5f)), Px(0.15f));
                int stars = 1 + (int)(Util.Hash(m.Id + 77) % 2);
                Label(b, $"<color=#ff9900>{new string('★', stars)}</color><color=#cccccc>{new string('★', 5 - stars)}</color>", 1.1f, "#ff9900");
                Label(b, Pick(new[] { "Would not recommend", "Not as advertised", "Changed my life (badly)", "Ok I guess", "Do NOT buy" }), 1f, "#111111", true);
                Label(b, "\"" + m.Caption + "\"", 0.95f, "#111111");
                Label(b, $"{Name(9)} · Verified purchase · {CountN(25, 2, 400)} found this helpful", 0.85f, "#777777");
            }

            void Slack(RectTransform body)
            {
                var root = Root(body, "#1a1d21");
                var col = Col(root); col.Stretch();
                string n = First(Name(11));
                var head = Col(col, Pad(0.7f, 0.45f));
                Label(head, "# " + Pick(new[] { "random", "general", "memes-do-not-tell-hr", "watercooler", "q4-panic" }), 1f, "#ffffff", true);
                Line(col, "#333333");
                var msg = Row(col, Px(0.6f), new RectOffset(Px(0.7f), Px(0.7f), Px(0.45f), 0), TextAnchor.UpperLeft);
                Avatar(msg, m.Id + 1, n, 2.4f, true);
                var c = Col(msg); c.LE(minW: 0, flexW: 1);
                Label(c, $"<b>{n}</b> <color=#b4bfca>{CountN(26, 9, 12)}:{CountN(27, 10, 59)} AM</color>", 0.95f, "#ffffff");
                Label(c, m.Caption, 0.95f, "#d1d2d3");
                Art(col, round: true, margin: Pad(0.7f, 0.4f));
                var reacts = Row(col, Px(0.35f), new RectOffset(Px(0.7f), Px(0.7f), Px(0.1f), Px(0.5f)));
                string[] e = { "😂", "💀", "👀" };
                int[] counts = { CountN(28, 2, 30), CountN(29, 1, 20), CountN(30, 1, 9) };
                for (int i = 0; i < 3; i++)
                {
                    var chip = UIKit.Box(reacts, "React", C("#2c2f33"), Px(1f));
                    chip.HLayout(Pad(0.5f, 0.1f), Px(0.2f));
                    UIKit.Icon(chip.transform, e[i], Em(0.9f));
                    Label(chip.transform, counts[i].ToString(), 0.8f, "#d1d2d3").horizontalOverflow = HorizontalWrapMode.Overflow;
                }
                Label(reacts, CountN(31, 2, 40) + " replies", 0.8f, "#4ea1ff").horizontalOverflow = HorizontalWrapMode.Overflow;
            }

            void Story(RectTransform body)
            {
                var root = Root(body, "#000000");
                Fill(root, Art(root, layout: false));
                string n = First(Name(12));
                var bars = Overlay(root, V(0, 1), V(1, 1), V(0.5f, 1), V(Px(0.5f), -Px(0.4f) - 3), V(-Px(0.5f), -Px(0.4f)));
                bars.HLayout(null, Px(0.25f));
                bars.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
                bars.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                for (int i = 0; i < 4; i++)
                {
                    var seg = UIKit.Box(bars, "Seg", new Color(1, 1, 1, i == 0 ? 1 : 0.35f), 1.5f);
                    seg.LE(flexW: 1);
                    if (i == 1)
                    {
                        var part = UIKit.Box(seg.transform, "Now", Color.white, 1.5f);
                        part.rectTransform.anchorMin = Vector2.zero; part.rectTransform.anchorMax = V(0.55f, 1);
                        part.rectTransform.offsetMin = part.rectTransform.offsetMax = Vector2.zero;
                    }
                }
                var head = Overlay(root, V(0, 1), V(1, 1), V(0, 1), V(Px(0.6f), -Px(3.2f)), V(0, -Px(1f)));
                head.HLayout(null, Px(0.5f));
                Avatar(head, m.Id, n, 2f);
                Shadowed(Label(head, n, 1f, "#ffffff", true)).horizontalOverflow = HorizontalWrapMode.Overflow;
                Shadowed(Label(head, CountN(32, 1, 23) + "h", 0.85f, "#dddddd")).horizontalOverflow = HorizontalWrapMode.Overflow;
                var cap = Overlay(root, V(0.08f, 0.58f), V(0.92f, 0.58f), V(0.5f, 1), Vector2.zero, Vector2.zero);
                var capBox = UIKit.Box(cap, "Caption", new Color(0, 0, 0, 0.6f), Px(0.4f)).rectTransform;
                capBox.anchorMin = V(0, 1); capBox.anchorMax = V(1, 1); capBox.pivot = V(0.5f, 1);
                capBox.offsetMin = capBox.offsetMax = Vector2.zero;
                capBox.VLayout(Pad(0.5f, 0.35f));
                capBox.FitHeight();
                Label(capBox, m.Caption, 1f, "#ffffff", true, TextAnchor.MiddleCenter);
                var reply = Pinned(root, false, Px(0.6f), Px(0.6f), Px(0.5f), "#ffffff", Px(1.5f));
                var ri = reply.GetComponent<Image>(); ri.sprite = GameArt.RoundedBorder; ri.color = new Color(1, 1, 1, 0.7f);
                reply.VLayout(Pad(0.8f, 0.35f));
                Label(reply, "Send message", 0.85f, "#ffffff");
            }
        }
    }

    static class LayoutExt
    {
        public static void SetIgnore(this LayoutElement le) { if (le) le.ignoreLayout = true; }
    }
}
