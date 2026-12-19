using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace ScrollOfDoom
{
    public static class Util
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static float Rand(float a, float b) => a + UnityEngine.Random.value * (b - a);
        public static T Pick<T>(IList<T> list) => list[UnityEngine.Random.Range(0, list.Count)];

        public static T WeightedPick<T>(IList<KeyValuePair<T, float>> entries)
        {
            float total = 0;
            foreach (var e in entries) total += e.Value;
            float r = UnityEngine.Random.value * total;
            foreach (var e in entries) { r -= e.Value; if (r <= 0) return e.Key; }
            return entries[entries.Count - 1].Key;
        }

        /// Short number format: 4.2, 87, 1.25k, 12.3M (same as the web version).
        public static string Fmt(double n)
        {
            if (n < 10) return (Math.Round(n * 10) / 10).ToString(Inv);
            if (n < 1000) return Math.Round(n).ToString(Inv);
            string[] units = { "k", "M", "B", "T" };
            int i = -1;
            while (n >= 1000 && i < units.Length - 1) { n /= 1000; i++; }
            return n.ToString(n < 10 ? "0.00" : "0.0", Inv) + units[i];
        }

        public static Color Hex(string hex, float alpha = 1f)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var c)) { c.a = alpha; return c; }
            return Color.magenta;
        }

        public static Color Gray(Color c)
        {
            float l = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
            l = Mathf.Clamp01((l - 0.5f) * 1.1f + 0.5f);
            return new Color(l, l, l, c.a);
        }

        // ---- deterministic per-meme picks (ports of art.js helpers, so a meme always shows the same names/counts)
        public static uint Hash(long n)
        {
            uint x = unchecked((uint)(n * 2654435761L));
            x ^= x >> 15;
            return x;
        }
        public static T PickSeed<T>(IList<T> arr, int seed, int off = 0) => arr[(int)(Hash(seed + off * 7919L) % (uint)arr.Count)];
        public static int CountFor(int seed, int off, int lo, int hi) => lo + (int)(Hash(seed + off * 131L) % (uint)(hi - lo));
        public static string Kfmt(int n) => n >= 1000000 ? (n / 1e6).ToString("0.0", Inv) + "M" : n >= 1000 ? (n / 1e3).ToString("0.0", Inv) + "K" : n.ToString(Inv);

        public static string[] SplitCaption(string text)
        {
            var words = text.Split(' ');
            if (words.Length < 4) return new[] { text, "" };
            int mid = (words.Length + 1) / 2;
            return new[] { string.Join(" ", words, 0, mid), string.Join(" ", words, mid, words.Length - mid) };
        }

        /// Legacy UI text can't draw colour emoji, so strip them (icons are drawn as images instead).
        public static string StripEmoji(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (char.IsHighSurrogate(c) && i + 1 < s.Length) { i++; continue; }
                if (c == '\uFE0F' || c == '\u200D' || c == '\u20E3') continue;
                if (c >= '\u2600' && c <= '\u27BF' && !KeepSymbol(c)) continue;
                sb.Append(c);
            }
            return sb.ToString().Replace("  ", " ").Trim();
        }

        static bool KeepSymbol(char c) => c == '★' || c == '♥' || c == '♡' || c == '♫' || c == '✔' || c == '➤' || c == '✖';

        /// File name of a rendered emoji: code points in hex joined by '_', without variation selectors.
        public static string EmojiKey(string emoji)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < emoji.Length; i++)
            {
                int cp = char.ConvertToUtf32(emoji, i);
                if (char.IsHighSurrogate(emoji[i])) i++;
                if (cp == 0xFE0F) continue;
                if (sb.Length > 0) sb.Append('_');
                sb.Append(cp.ToString("x"));
            }
            return sb.ToString();
        }

        public static string Esc(string s) => s?.Replace("<", "<\u200B"); // keep rich text from parsing user-ish text
    }
}
