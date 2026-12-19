using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ScrollOfDoom
{
    /// One-time intro: you walk to your desk, sit down at 7:59 AM, and take out your phone "for one quick scroll".
    public class IntroCutscene : MonoBehaviour
    {
        public static bool Playing { get; private set; }

        Action done;
        CanvasGroup root;
        CanvasGroup walk, sit, phone;
        RectTransform walkWorld, desk, sitView, handPhone;
        Image miniLogoBg;
        Text miniLogo;
        bool finished;
        float t;

        public static void Play(RectTransform canvas, Action done)
        {
            var go = UIKit.Rect("Intro", canvas).Stretch().gameObject;
            go.transform.SetAsLastSibling();
            var intro = go.AddComponent<IntroCutscene>();
            intro.done = done;
            intro.Build();
            Playing = true;
        }

        void Build()
        {
            var rt = (RectTransform)transform;
            var bg = gameObject.AddComponent<Image>(); bg.color = Color.black; // also blocks clicks to the game
            root = gameObject.AddComponent<CanvasGroup>();

            // ---- scene 1: walking down the office, the desk gets closer
            walk = Scene("Walk");
            walkWorld = UIKit.Rect("World", walk.transform).Stretch();
            var wall = UIKit.Box(walkWorld, "Wall", Util.Hex("#bcc5cd"));
            wall.rectTransform.Area(0, 0.45f, 1, 1);
            for (int i = 0; i < 5; i++) // window stripes
            {
                var s = UIKit.Box(wall.transform, "Stripe", Util.Hex("#8fa1ad", 0.5f));
                s.rectTransform.Area(0.1f + 0.18f * i, 0.15f, 0.1f + 0.18f * i + 0.01f, 0.85f);
            }
            var floor = UIKit.Box(walkWorld, "Floor", Util.Hex("#7d746a"));
            floor.rectTransform.Area(0, -0.05f, 1, 0.45f);
            desk = UIKit.Rect("Desk", walkWorld);
            desk.Place(new Vector2(0.5f, 0.48f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(60, 90));
            desk.VLayout(null, 0, TextAnchor.MiddleCenter);
            desk.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
            UIKit.Icon(desk, "🖥️", 48);
            UIKit.Icon(desk, "🪑", 34);
            Caption(walk.transform, "Monday. You walk to your desk.");

            // ---- scene 2: sit down, the clock says 7:59
            sit = Scene("Sit");
            sitView = DeskView(sit.transform, out _);
            Caption(sit.transform, "*creak* ... 7:59 AM. One minute until work.");

            // ---- scene 3: the phone comes out
            phone = Scene("Phone");
            DeskView(phone.transform, out var dim);
            dim.color = new Color(0, 0, 0, 0.55f);
            handPhone = UIKit.Rect("HandPhone", phone.transform);
            handPhone.Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, -420), new Vector2(220, 420));
            var mini = UIKit.Box(handPhone, "MiniPhone", Util.Hex("#050507"), 28);
            mini.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(200, 360));
            var ring = UIKit.Box(mini.transform, "Ring", Util.Hex("#333333"), 30);
            ring.rectTransform.Stretch(-3, -3, -3, -3); ring.transform.SetAsFirstSibling();
            miniLogoBg = UIKit.Box(mini.transform, "Screen", Util.Hex("#111111"), 20);
            miniLogoBg.rectTransform.Stretch(10, 10, 10, 10);
            miniLogo = UIKit.Label(miniLogoBg.transform, "TakTak", 30, new Color(1, 1, 1, 0), TextAnchor.MiddleCenter, true);
            miniLogo.rectTransform.Stretch();
            var hand = UIKit.Icon(handPhone, "✋", 110);
            hand.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, -10), new Vector2(110, 110));
            hand.GetComponent<LayoutElement>().ignoreLayout = true;
            Caption(phone.transform, "Just one quick scroll...");

            var skip = UIKit.Btn(transform, "Skip", UIKit.Panel2, Finish, 15, null, "⏭️");
            skip.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-20, 20), new Vector2(110, 38));

            sit.alpha = phone.alpha = 0;
            walk.alpha = 0;
        }

        CanvasGroup Scene(string name)
        {
            var s = UIKit.Rect(name, transform).Stretch();
            s.gameObject.AddComponent<RectMask2D>();
            var g = s.gameObject.AddComponent<CanvasGroup>();
            g.blocksRaycasts = false;
            return g;
        }

        RectTransform DeskView(Transform parent, out Image dim)
        {
            var view = UIKit.Rect("DeskView", parent).Stretch();
            var top = UIKit.Box(view, "Wall", Util.Hex("#b7c0c8")); top.rectTransform.Area(0, 0.38f, 1, 1);
            var bottom = UIKit.Box(view, "Desk", Util.Hex("#6b4f3a")); bottom.rectTransform.Area(0, 0, 1, 0.38f);
            var monitor = UIKit.Box(view, "Monitor", Util.Hex("#222222"), 10);
            monitor.rectTransform.Place(new Vector2(0.5f, 0.82f), new Vector2(0.5f, 1), Vector2.zero, new Vector2(360, 230));
            var stand = UIKit.Box(view, "Stand", Util.Hex("#333333"), 4);
            stand.rectTransform.Place(new Vector2(0.5f, 0.82f), new Vector2(0.5f, 1), new Vector2(0, -226), new Vector2(120, 24));
            var scr = UIKit.Box(monitor.transform, "Screen", Util.Hex("#2c77bf"), 4);
            scr.rectTransform.Stretch(12, 12, 12, 12);
            var clock = UIKit.Label(scr.transform, "7:59 AM", 14, Color.white, TextAnchor.LowerRight);
            clock.rectTransform.Stretch(8, 6, 8, 6);
            var items = UIKit.Rect("DeskTop", view);
            items.Area(0, 0.22f, 1, 0.32f);
            var hl = items.HLayout(null, 0, TextAnchor.MiddleCenter); hl.childForceExpandWidth = true;
            UIKit.Icon(items, "☕", 48);
            var papers = UIKit.Rect("Papers", items); papers.HLayout(null, 0, TextAnchor.MiddleCenter);
            UIKit.Icon(papers, "📄", 48); UIKit.Icon(papers, "📄", 48);
            dim = UIKit.Box(view, "Dim", Color.clear);
            dim.rectTransform.Stretch();
            return view;
        }

        void Caption(Transform scene, string text)
        {
            var box = UIKit.Box(scene, "Caption", new Color(0, 0, 0, 0.7f), 8);
            box.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 60), Vector2.zero);
            box.HLayout(new RectOffset(18, 18, 10, 10));
            var fit = box.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            UIKit.Label(box.transform, text, 20, Color.white, TextAnchor.MiddleCenter).horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        IEnumerator Start()
        {
            for (int i = 0; i < 9; i++) StartCoroutine(After(0.2f + i * 0.4f, () => SoundSynth.Play("footstep")));
            StartCoroutine(After(4.6f, () => SoundSynth.Play("chair")));
            StartCoroutine(After(10.6f, () => SoundSynth.Play("phoneOn")));
            yield return new WaitForSecondsRealtime(12.8f);
            Finish();
        }

        IEnumerator After(float s, Action a) { yield return new WaitForSecondsRealtime(s); if (!finished) a(); }

        static float Ease(float k) => k * k * (3 - 2 * k);
        static float EaseIn(float k) => k * k;
        static float EaseOut(float k) => 1 - (1 - k) * (1 - k);

        void Update()
        {
            if (finished) return;
            t += Time.unscaledDeltaTime;
            var size = ((RectTransform)transform).rect.size;
            // zoom target: the clock in the bottom-right corner of the monitor
            sitView.pivot = new Vector2(0.5f + 160f / Mathf.Max(1, size.x), 0.82f - 220f / Mathf.Max(1, size.y));

            // scene cross-fades (0.8s)
            Fade(walk, t >= 0 && t < 4.2f);
            Fade(sit, t >= 4.2f && t < 8.4f);
            Fade(phone, t >= 8.4f);

            // walking: head bob + desk approaching
            float bob = Mathf.Sin(t / 0.55f * Mathf.PI * 2) * 0.5f + 0.5f;
            walkWorld.anchoredPosition = new Vector2(0, -6 * bob);
            float a = EaseIn(Mathf.Clamp01(t / 4.2f));
            desk.localScale = Vector3.one * Mathf.Lerp(0.6f, 4.5f, a);
            desk.anchoredPosition = new Vector2(0, -0.2f * 90 * desk.localScale.y * a);

            // sitting down, then zoom on the clock
            float ts = t - 4.2f;
            if (ts > 0)
            {
                float y;
                if (ts < 0.9f * 0.6f) y = Mathf.Lerp(60, -12, EaseOut(ts / 0.54f));
                else if (ts < 0.9f) y = Mathf.Lerp(-12, 0, (ts - 0.54f) / 0.36f);
                else y = 0;
                sitView.anchoredPosition = new Vector2(0, y);
                float z = Ease(Mathf.Clamp01((ts - 1.3f) / 2.6f));
                sitView.localScale = Vector3.one * Mathf.Lerp(1, 5.5f, z);
            }

            // phone up from the bottom, then the screen turns on
            float tp = t - 8.4f;
            if (tp > 0)
            {
                float up = EaseOut(Mathf.Clamp01((tp - 0.3f) / 1.6f));
                handPhone.anchoredPosition = new Vector2(0, Mathf.Lerp(-420, 40, up));
                float on = Mathf.Clamp01((tp - 2f) / 0.8f);
                miniLogo.color = new Color(1, 1, 1, on);
                miniLogoBg.color = Color.Lerp(Util.Hex("#111111"), Color.Lerp(Util.Hex("#ff2d55"), Util.Hex("#6a00f4"), 0.5f), on);
            }
        }

        void Fade(CanvasGroup g, bool on) => g.alpha = Mathf.MoveTowards(g.alpha, on ? 1 : 0, Time.unscaledDeltaTime / 0.8f);

        void Finish()
        {
            if (finished) return;
            finished = true;
            StartCoroutine(FadeOut());
        }

        IEnumerator FadeOut()
        {
            for (float k = 0; k < 0.6f; k += Time.unscaledDeltaTime) { root.alpha = 1 - k / 0.6f; yield return null; }
            Playing = false;
            Destroy(gameObject);
            done?.Invoke();
        }

        void OnDestroy() { if (!finished) Playing = false; }
    }
}
