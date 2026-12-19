// Content types and the handwritten parts of the game data (the rest is generated from js/data.js).
using System;
using UnityEngine;

namespace ScrollOfDoom
{
    public class EffectDef
    {
        public string Id, Name, Icon;
        public float Dur;
        public float Eye, Thumb;     // instant eye strain / thumb pain added when applied (0 = none)
        public float View, Credits;  // watch-time and credit multipliers (0 = none)
        public int MaxStacks = 1;

        public EffectDef Clone() => (EffectDef)MemberwiseClone();
    }

    public class CategoryDef
    {
        public string Id, Name, Color;
        public int Vibe;             // 1 good, -1 bad, -2 very bad, 0 mixed (rolled per meme)
        public float Weight;
        public EffectDef Effect;
    }

    public class MemeEntry
    {
        public readonly string Art, Caption, Category; // Category only for regional memes
        public MemeEntry(string art, string caption, string category = null) { Art = art; Caption = caption; Category = category; }
    }

    public class RegionDef
    {
        public string Id, Name, Icon;
        public float Mult, Chance;
        public int Cost;
        public MemeEntry[] Memes;
    }

    public class FormatDef { public string Id, Name, Icon; public float MinView; }

    public class PhoneDef
    {
        public string Id, Name, Icon, Desc;
        public float Battery, Credit;
        public int Slots, Cost;
        public bool Gray;
    }

    public class PlatformDef { public string Id, Name, Color; public float Mult; public int Cost; }

    public class ColleagueDef
    {
        public string Id, Name, Role, Face, Bio;
        public string[] Likes, Hates;
    }

    public class UpgradeDef
    {
        public string Id, Name, Icon;
        public float Base, Growth;
        public int Max;
    }

    public static partial class GameContent
    {
        public static float ViewTimeMult(int lvl) => Mathf.Pow(0.9f, lvl);
        public static float OldPhoneInterval(int lvl) => Mathf.Max(1f, 6f * Mathf.Pow(0.85f, lvl - 1));

        public static string UpgradeDesc(string id, int lvl)
        {
            switch (id)
            {
                case "thumbSpeed": return $"Memes need {Mathf.RoundToInt((1 - ViewTimeMult(lvl)) * 100)}% less watch time.";
                case "efficiency": return $"+{lvl * 25}% credits per meme.";
                case "screen": return $"Watch {1 + lvl} memes at the same time.";
                case "battery": return $"+{lvl * 15}% battery.";
                case "stretch": return $"Thumb pain per scroll -{Mathf.RoundToInt((1 - Mathf.Pow(0.85f, lvl)) * 100)}%.";
                case "eyedrops": return $"Eye strain -{Mathf.RoundToInt((1 - Mathf.Pow(0.82f, lvl)) * 100)}%.";
                case "filter": return $"{lvl * 10}% chance to skip bad-vibe memes.";
                case "oldPhone": return lvl == 0 ? "Auto-scrolls memes in the background." : $"Auto-scrolls 1 meme every {OldPhoneInterval(lvl):0.0}s.";
                default: return "";
            }
        }

        public static CategoryDef Category(string id) => Array.Find(Categories, c => c.Id == id);
        public static RegionDef Region(string id) => Array.Find(Regions, r => r.Id == id);
        public static FormatDef Format(string id) => Array.Find(Formats, f => f.Id == id);
        public static PhoneDef Phone(string id) => Array.Find(Phones, p => p.Id == id);
        public static PlatformDef Platform(string id) => Array.Find(Platforms, p => p.Id == id);
        public static ColleagueDef Colleague(string id) => Array.Find(Colleagues, c => c.Id == id);
        public static UpgradeDef Upgrade(string id) => Array.Find(Upgrades, u => u.Id == id);
    }
}
