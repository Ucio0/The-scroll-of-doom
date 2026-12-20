using System.Collections.Generic;
using UnityEngine;

namespace ScrollOfDoom
{
    /// Loads the meme art and emoji images (pre-rendered PNGs stored as .bytes in Resources, so no
    /// import settings are needed and grayscale copies can be made at runtime), the font, and
    /// generates the rounded-rectangle and circle sprites used by the UI.
    public static class GameArt
    {
        static readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Texture2D> grayArt = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> emoji = new Dictionary<string, Sprite>();
        static Font font;
        static Sprite rounded, roundedBorder, circle;

        public static Font Font
        {
            get
            {
                if (font) return font;
                font = Resources.Load<Font>("SodFonts/DejaVuSans");
                if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font;
            }
        }

        public static Texture2D Art(string key, bool gray = false)
        {
            // "user:<cat>/<name>": a meme uploaded to memes/ (copied to Resources/SodMemes by tools/build-memes.js)
            bool upload = key != null && key.StartsWith("user:");
            if (!upload && !GameContent.SceneKeys.Contains(key)) key = "desk_person_0"; // same fallback as the web version
            var cache = gray ? grayArt : art;
            if (cache.TryGetValue(key, out var tex) && tex) return tex;
            var color = upload ? LoadPng("SodMemes/" + key.Substring(5)) ?? Art("desk_person_0") : LoadPng("SodArt/" + key);
            if (!gray) { art[key] = color; return color; }
            if (color == null) return null;
            var g = new Texture2D(color.width, color.height, TextureFormat.RGBA32, false);
            var px = color.GetPixels32();
            for (int i = 0; i < px.Length; i++)
            {
                // grayscale(1) contrast(1.1), like the CSS filter on the Nokla Brick
                float l = (px[i].r * 0.299f + px[i].g * 0.587f + px[i].b * 0.114f) / 255f;
                byte v = (byte)(Mathf.Clamp01((l - 0.5f) * 1.1f + 0.5f) * 255);
                px[i] = new Color32(v, v, v, px[i].a);
            }
            g.SetPixels32(px);
            g.Apply(false, true);
            g.wrapMode = TextureWrapMode.Clamp;
            grayArt[key] = g;
            return g;
        }

        public static Sprite Emoji(string e)
        {
            if (string.IsNullOrEmpty(e)) return null;
            string key = Util.EmojiKey(e);
            if (emoji.TryGetValue(key, out var s)) return s;
            var tex = LoadPng("SodEmoji/" + key);
            s = tex ? Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100) : null;
            if (!s) Debug.LogWarning($"Scroll of Doom: no image for emoji '{e}' ({key}).");
            emoji[key] = s;
            return s;
        }

        static Texture2D LoadPng(string path)
        {
            var bytes = Resources.Load<TextAsset>(path);
            if (!bytes) return null;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(bytes.bytes, false); // stays readable, so grayscale copies can be made
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Resources.UnloadAsset(bytes);
            return tex;
        }

        /// 9-sliced rounded rectangle with a 16px corner radius (scale it with Image.pixelsPerUnitMultiplier).
        public static Sprite Rounded => rounded ? rounded : rounded = MakeRounded(false);
        /// Same shape, outline only (3px).
        public static Sprite RoundedBorder => roundedBorder ? roundedBorder : roundedBorder = MakeRounded(true);
        public static Sprite Circle => circle ? circle : circle = MakeCircle();

        const int R = 16, Size = 48;

        static Sprite MakeRounded(bool border)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float a = Coverage(x + 0.5f, y + 0.5f, 0);
                    if (border) a = Mathf.Clamp01(a - Coverage(x + 0.5f, y + 0.5f, 3));
                    px[y * Size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(R, R, R, R));
        }

        // anti-aliased coverage of a rounded rect inset by `inset` pixels
        static float Coverage(float x, float y, float inset)
        {
            float r = R - inset, lo = inset + r, hi = Size - inset - r;
            float cx = Mathf.Clamp(x, lo, hi), cy = Mathf.Clamp(y, lo, hi);
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
            return Mathf.Clamp01(r - d + 0.5f);
        }

        static Sprite MakeCircle()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(n / 2f - d) * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
        }
    }
}
