using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ScrollOfDoom
{
    /// Coin runner at the bottom of the phone screen: an endless 3-lane subway run seen from behind
    /// (port of js/runner.js). A / D or the arrow keys switch lanes, as does tapping the left/right half.
    /// Coins are added to your credits during a work day. Hitting a train is GAME OVER: the runner stops
    /// and collects nothing more until the next work day (run) starts.
    /// Drawn as a UI mesh, rebuilt every frame (canvas coordinates: x right, y down, from the top-left).
    public class CoinRunner : MaskableGraphic, IPointerDownHandler
    {
        const int Lanes = 3;
        const float Far = 60, D0 = 5;

        class Item { public int l; public float d; public bool train, hit; public float len; }
        class Pop { public int l; public float t; public string text; public bool bad; public Text label; }

        int lane = 1;
        float px = 1, dist, coinIn = 0.5f, trainIn = 3;
        int streak;
        bool over;        // game over for the current run; resets when a new run starts
        float overT;
        Run session;
        Image overBox;
        Text overTitle;
        double total;
        readonly List<Item> items = new List<Item>();
        readonly List<Pop> pops = new List<Pop>();
        readonly Stack<Text> labelPool = new Stack<Text>();
        Text hud;
        float W, H;
        VertexHelper vh;

        public Game Game;

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = true;
        }

        public void BuildHud()
        {
            // GAME OVER overlay, built first so the coin HUD stays on top of it
            overBox = UIKit.Box(transform, "GameOver", new Color(0, 0, 0, 0.6f));
            overBox.rectTransform.Stretch();
            overBox.raycastTarget = false;
            overTitle = UIKit.Label(overBox.transform, "GAME OVER", 30, Util.Hex("#ff4d4d"), TextAnchor.MiddleCenter, true);
            overTitle.horizontalOverflow = HorizontalWrapMode.Overflow;
            overTitle.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(240, 40));
            var ol = overTitle.gameObject.AddComponent<Outline>(); ol.effectColor = Color.black; ol.effectDistance = new Vector2(2, -2);
            var sub = UIKit.Label(overBox.transform, "no more coins until the next work day", 11, Util.Hex("#dddddd"), TextAnchor.MiddleCenter);
            sub.horizontalOverflow = HorizontalWrapMode.Overflow;
            sub.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -18), new Vector2(240, 16));
            overBox.gameObject.SetActive(false);

            var hudBox = UIKit.Box(transform, "HUD", new Color(0, 0, 0, 0.6f), 6);
            hudBox.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(8, -6), new Vector2(90, 20));
            hudBox.HLayout(UIKit.Pad(6, 2), 4);
            UIKit.Icon(hudBox.transform, "🪙", 14);
            hud = UIKit.Label(hudBox.transform, "0", 12, Color.white, TextAnchor.MiddleLeft, true);
            hud.horizontalOverflow = HorizontalWrapMode.Overflow;
            var keys = UIKit.Box(transform, "Keys", new Color(0, 0, 0, 0.6f), 6);
            keys.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-8, -6), new Vector2(76, 20));
            UIKit.Label(keys.transform, "<b>A</b> ◀ ▶ <b>D</b>", 12, Color.white, TextAnchor.MiddleCenter).rectTransform.Stretch();
        }

        public void Move(int dir) { if (!over) lane = Mathf.Clamp(lane + dir, 0, Lanes - 1); }

        // a new run (work day) starts a fresh runner
        void ResetSession(Run run)
        {
            session = run; over = false; overT = 0;
            items.Clear(); streak = 0; coinIn = 0.5f; trainIn = 3; lane = 1; px = 1;
            if (overBox) overBox.gameObject.SetActive(false);
        }

        public void OnPointerDown(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, e.position, e.pressEventCamera, out var local);
            Move(local.x < rectTransform.rect.center.x ? -1 : 1);
        }

        // ---- perspective: d = distance ahead of the player (0 = player, Far = horizon)
        float Horizon => 14;
        float Ground => H - 10;
        static float Scale(float d) => 1f / (1f + Mathf.Max(d, -0.9f) / D0);
        float YAt(float d) => Horizon + (Ground - Horizon) * Scale(d);
        float LaneW => Mathf.Min(W * 0.27f, 90);
        float XAt(float l, float d) => W / 2 + (l - 1) * LaneW * Scale(d);

        double CoinValue()
        {
            var run = Game ? Game.CurrentRun : null;
            if (run == null) return 0;
            var plat = GameContent.Platform(run.Platform) ?? GameContent.Platforms[0];
            return 0.2 * (1 + 0.25 * Game.Save.Level("efficiency")) * plat.Mult * (1 + Mathf.Min(streak, 20) * 0.05);
        }

        void Update()
        {
            float dt = Mathf.Min(0.1f, Time.unscaledDeltaTime);
            var r = rectTransform.rect;
            W = r.width; H = r.height;
            if (W <= 0 || H <= 0) return;
            var cur = Game ? Game.CurrentRun : null;
            if (cur != null && cur != session) ResetSession(cur);
            bool playing = cur != null && cur.Active && !over;
            if (over) overT += dt;
            if (over && overBox)
            {
                var oc = overBox.color; oc.a = 0.6f * Mathf.Min(1, overT * 4); overBox.color = oc;
                overTitle.rectTransform.localScale = Vector3.one * (1 + Mathf.Max(0, 0.25f - overT) * 2);
            }
            float speed = over ? 0 : Mathf.Min(24, 13 + dist / 400);
            dist += dt * speed;
            px += (lane - px) * Mathf.Min(1, dt * 16);

            if (playing)
            {
                coinIn -= dt; trainIn -= dt;
                if (coinIn <= 0)
                {
                    int l = Random.Range(0, Lanes), n = 3 + Random.Range(0, 4);
                    if (!items.Exists(it => it.train && it.l == l && it.d > Far - 14))
                        for (int i = 0; i < n; i++) items.Add(new Item { l = l, d = Far + i * 2.2f });
                    coinIn = 1 + Random.value * 1.1f;
                }
                if (trainIn <= 0)
                {
                    int l = Random.Range(0, Lanes);
                    items.RemoveAll(it => !it.train && it.l == l && it.d >= Far - 2);
                    items.Add(new Item { l = l, d = Far + 4, train = true, len = 9 });
                    trainIn = 3.5f + Random.value * 4;
                }
            }

            int me = Mathf.RoundToInt(px);
            foreach (var it in items) it.d -= dt * speed;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                var it = items[i];
                if (it.train)
                {
                    if (!it.hit && it.d < 0.6f && it.d + it.len > 0 && it.l == me)
                    {
                        it.hit = true; streak = 0; over = true; overT = 0; lane = me; px = me;
                        SoundSynth.Play("deny");
                        if (overBox) { overBox.gameObject.SetActive(true); }
                    }
                    if (it.d + it.len <= -1) items.RemoveAt(i);
                    continue;
                }
                if (!over && it.d < 0.7f && it.d > -0.7f && it.l == me)
                {
                    streak++;
                    double v = CoinValue();
                    if (playing && v > 0) { Game.GainCredits(v); total += v; }
                    AddPop(it.l, v > 0 ? "+" + Util.Fmt(v) : "", false);
                    SoundSynth.Play("coin");
                    items.RemoveAt(i);
                    continue;
                }
                if (it.d < -1) { streak = 0; items.RemoveAt(i); }
            }

            for (int i = pops.Count - 1; i >= 0; i--)
            {
                var p = pops[i];
                p.t += dt;
                if (p.t >= 0.7f) { if (p.label) { p.label.gameObject.SetActive(false); labelPool.Push(p.label); } pops.RemoveAt(i); continue; }
                if (p.label)
                {
                    p.label.rectTransform.anchoredPosition = ToLocal(XAt(p.l, 0), Ground - 58 - p.t * 30);
                    var c = p.label.color; c.a = 1 - p.t / 0.7f; p.label.color = c;
                }
            }
            if (hud) hud.text = Util.Fmt(total);
            SetVerticesDirty();
        }

        void AddPop(int l, string text, bool bad)
        {
            var p = new Pop { l = l, text = text, bad = bad };
            if (!string.IsNullOrEmpty(text))
            {
                var t = labelPool.Count > 0 ? labelPool.Pop() : null;
                if (!t)
                {
                    t = UIKit.Label(transform, "", 14, Color.white, TextAnchor.MiddleCenter, true);
                    t.horizontalOverflow = HorizontalWrapMode.Overflow;
                    t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    t.rectTransform.sizeDelta = new Vector2(80, 20);
                    var o = t.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(0, 0, 0, 0.8f);
                }
                t.gameObject.SetActive(true);
                t.text = text;
                t.color = bad ? Util.Hex("#ff6b6b") : Util.Hex("#ffe066");
                t.transform.SetAsLastSibling();
                p.label = t;
            }
            pops.Add(p);
        }

        // canvas-style (top-left origin, y down) to this rect's local space
        Vector2 ToLocal(float x, float y)
        {
            var r = rectTransform.rect;
            return new Vector2(r.xMin + x, r.yMax - y) - r.center;
        }

        Vector2 P(float x, float y) { var r = rectTransform.rect; return new Vector2(r.xMin + x, r.yMax - y); }

        // ------------------------------------------------------------ mesh drawing helpers

        void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 ca, Color32? cd = null)
        {
            var c2 = cd ?? ca;
            int i = vh.currentVertCount;
            vh.AddVert(a, ca, Vector2.zero); vh.AddVert(b, ca, Vector2.zero);
            vh.AddVert(c, c2, Vector2.zero); vh.AddVert(d, c2, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2); vh.AddTriangle(i, i + 2, i + 3);
        }

        void RectFill(float x, float y, float w, float h, Color32 c) => Quad(P(x, y), P(x + w, y), P(x + w, y + h), P(x, y + h), c);

        // trapezoid centred on x1 (top, half-width w1) and x2 (bottom, half-width w2), canvas coords
        void Trap(float x1, float y1, float w1, float x2, float y2, float w2, Color32 c) =>
            Quad(P(x1 - w1, y1), P(x1 + w1, y1), P(x2 + w2, y2), P(x2 - w2, y2), c);

        void Ellipse(float cx, float cy, float rx, float ry, Color32 c, float rot = 0, int seg = 20)
        {
            int center = vh.currentVertCount;
            vh.AddVert(P(cx, cy), c, Vector2.zero);
            float cs = Mathf.Cos(rot), sn = Mathf.Sin(rot);
            for (int k = 0; k <= seg; k++)
            {
                float a = k * Mathf.PI * 2 / seg, ex = Mathf.Cos(a) * rx, ey = Mathf.Sin(a) * ry;
                vh.AddVert(P(cx + ex * cs - ey * sn, cy + ex * sn + ey * cs), c, Vector2.zero);
                if (k > 0) vh.AddTriangle(center, center + k, center + k + 1);
            }
        }

        void Line(float x1, float y1, float x2, float y2, float w, Color32 c)
        {
            var a = new Vector2(x1, y1); var b = new Vector2(x2, y2);
            var dir = (b - a).normalized; var n = new Vector2(-dir.y, dir.x) * (w / 2);
            Quad(P(a.x + n.x, a.y + n.y), P(b.x + n.x, b.y + n.y), P(b.x - n.x, b.y - n.y), P(a.x - n.x, a.y - n.y), c);
        }

        void Poly(Color32 c, params Vector2[] pts) // convex polygon, canvas coords
        {
            int i0 = vh.currentVertCount;
            foreach (var p in pts) vh.AddVert(P(p.x, p.y), c, Vector2.zero);
            for (int k = 1; k < pts.Length - 1; k++) vh.AddTriangle(i0, i0 + k, i0 + k + 1);
        }

        static Color32 C(string hex, float a = 1) => Util.Hex(hex, a);

        // ------------------------------------------------------------ drawing

        protected override void OnPopulateMesh(VertexHelper v)
        {
            v.Clear();
            vh = v;
            var r = rectTransform.rect;
            W = r.width; H = r.height;
            if (W <= 0 || H <= 0) return;
            float hz = Horizon, lw = LaneW;

            // tunnel: dark sky, walls, ballast
            Quad(P(0, 0), P(W, 0), P(W, H), P(0, H), C("#0d0f1a"), C("#262a3a"));
            float halfFar = lw * 1.7f * Scale(Far), halfNear = lw * 1.7f * Scale(-0.6f);
            Trap(W / 2, hz, halfFar * 2.2f, W / 2, H, W, C("#4b4f5c"));
            Trap(W / 2, hz, halfFar, W / 2, H, halfNear, C("#5c4a3a"));

            // wall lamps rushing past
            for (int k = 0; k < 8; k++)
            {
                float d = ((k * 8 - dist) % 64 + 64) % 64 - 2, s = Scale(d), y = YAt(d);
                var lamp = C("#ffd166", Mathf.Min(1, s * 2));
                RectFill(W / 2 - lw * 2.3f * s - 3 * s, y - 30 * s, 6 * s, 12 * s, lamp);
                RectFill(W / 2 + lw * 2.3f * s - 3 * s, y - 30 * s, 6 * s, 12 * s, lamp);
            }

            // sleepers
            for (float d = -(dist % 2) - 0.5f; d < Far; d += 2)
            {
                float s = Scale(d), y = YAt(d);
                RectFill(W / 2 - lw * 1.6f * s, y - 2.5f * s, lw * 3.2f * s, 5 * s, C("#3a2c20"));
            }

            // rails
            for (int l = 0; l < Lanes; l++)
                foreach (var o in new[] { -0.28f, 0.28f })
                    Line(XAt(l + o, Far), hz + 1, XAt(l + o, -0.6f), H, 2, C("#b9c0c9"));

            // items far to near, then the player
            items.Sort((a, b) => b.d.CompareTo(a.d));
            foreach (var it in items) { if (it.train) DrawTrain(it); else DrawCoin(it); }
            DrawPlayer();
        }

        void DrawCoin(Item it)
        {
            if (it.d > Far) return;
            float s = Scale(it.d), x = XAt(it.l, it.d), y = YAt(it.d) - 16 * s;
            float spin = Mathf.Abs(Mathf.Cos(dist / 3 + it.d));
            float rx = Mathf.Max(1, 9 * s * (0.3f + 0.7f * spin)), ry = Mathf.Max(1, 9 * s), stroke = Mathf.Max(1, 2 * s);
            Ellipse(x, y, rx + stroke / 2, ry + stroke / 2, C("#a87400"));
            Ellipse(x, y, Mathf.Max(0.5f, rx - stroke / 2), Mathf.Max(0.5f, ry - stroke / 2), C("#ffcc33"));
        }

        void DrawTrain(Item it)
        {
            float dF = Mathf.Max(it.d, -0.6f), dB = Mathf.Min(it.d + it.len, Far);
            if (dF > Far) return;
            float sF = Scale(dF), sB = Scale(dB), xF = XAt(it.l, dF), xB = XAt(it.l, dB), yF = YAt(dF), yB = YAt(dB);
            float hw = 0.46f * LaneW, ht = 62;
            // roof
            Quad(P(xF - hw * sF, yF - ht * sF), P(xF + hw * sF, yF - ht * sF), P(xB + hw * sB, yB - ht * sB), P(xB - hw * sB, yB - ht * sB), C("#9aa7b4"));
            if (it.l != 1) // the side facing the middle lane
            {
                int side = it.l < 1 ? 1 : -1;
                Quad(P(xF + side * hw * sF, yF), P(xF + side * hw * sF, yF - ht * sF), P(xB + side * hw * sB, yB - ht * sB), P(xB + side * hw * sB, yB), C("#2f6f8f"));
            }
            if (it.d < -0.6f) return;
            RectFill(xF - hw * sF, yF - ht * sF, hw * 2 * sF, ht * sF, C("#3d8bb0"));
            RectFill(xF - hw * 0.75f * sF, yF - ht * 0.85f * sF, hw * 1.5f * sF, ht * 0.32f * sF, C("#cfefff"));
            Ellipse(xF - hw * 0.6f * sF, yF - ht * 0.2f * sF, 4 * sF, 4 * sF, C("#ffe680"), 0, 12);
            Ellipse(xF + hw * 0.6f * sF, yF - ht * 0.2f * sF, 4 * sF, 4 * sF, C("#ffe680"), 0, 12);
            // "LATE" plate (drawn as a white strip, text would need a label per train)
            RectFill(xF - hw * 0.35f * sF, yF - ht * 0.47f * sF, hw * 0.7f * sF, ht * 0.12f * sF, C("#ffffff", 0.9f));
        }

        // the runner: an office worker seen from behind, tie flapping over the shoulder
        void DrawPlayer()
        {
            float x = W / 2 + (px - 1) * LaneW, y = Ground, step = Mathf.Sin(dist * 2.2f);
            float alpha = 1f;
            float rot = over ? -1.2f : (lane - px) * 0.4f, cs = Mathf.Cos(rot), sn = Mathf.Sin(rot); // knocked over on game over
            Vector2 T(float lx, float ly) => new Vector2(x + lx * cs - ly * sn, y + lx * sn + ly * cs);
            Color32 Col(string hex) => C(hex, alpha);

            Ellipse(x, y, 14, 4, new Color(0, 0, 0, 0.35f * alpha));
            void Seg(float x1, float y1, float x2, float y2, float w, string hex) { var a = T(x1, y1); var b = T(x2, y2); Line(a.x, a.y, b.x, b.y, w, Col(hex)); }
            // legs
            Seg(-5, -16, -6, -2 - Mathf.Max(0, step) * 6, 6, "#2d3142");
            Seg(5, -16, 6, -2 - Mathf.Max(0, -step) * 6, 6, "#2d3142");
            // shirt
            Poly(Col("#e8e8f0"), T(-11, -38), T(11, -38), T(11, -14), T(-11, -14));
            // arms
            Seg(-10, -34, -16, -22 + step * 5, 5, "#e8e8f0");
            Seg(10, -34, 16, -22 - step * 5, 5, "#e8e8f0");
            // tie over the shoulder
            Poly(Col("#c0392b"), T(3, -38), T(15, -46 + step * 3), T(8, -36));
            // head (hair from behind)
            var h = T(0, -46);
            Ellipse(h.x, h.y, 9, 9, Col("#5a3a22"));
            // phone in the back pocket
            Poly(Col("#222222"), T(-11, -30), T(-7, -30), T(-7, -20), T(-11, -20));
        }
    }
}
