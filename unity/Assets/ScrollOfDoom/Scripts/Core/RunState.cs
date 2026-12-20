using System.Collections.Generic;

namespace ScrollOfDoom
{
    public class Meme
    {
        public int Id;
        public string Cat, Art, Caption, Region, Format, Template, PlatformName;
        public int Vibe, Duration;
        public float BaseNeed, Watched, PlatformMult;
        public MemeCard View;

        public Meme WithVibe(int vibe) { var m = (Meme)MemberwiseClone(); m.Vibe = vibe; return m; }
    }

    public class ActiveEffect
    {
        public string Id, Name, Icon;
        public float Left, View, Credits;
        public int Stacks = 1, MaxStacks = 1;
    }

    public class Reply { public float At; public ColleagueDef Col; public double Value; }

    /// One work day (a "run"): ends when the phone battery dies.
    public class Run
    {
        public bool Active = true, Working, Warned;
        public float Time, Battery, BatteryMax, Thumb, Eye;
        public readonly List<ActiveEffect> Effects = new List<ActiveEffect>();
        public readonly List<Meme> Memes = new List<Meme>();
        public double RunCredits;
        public int MemesSeen, Sent;
        public int Selected; // which meme (0-based) gets sent to colleagues; keys 1..6 pick it
        public string Platform;
        public float WorkProgress, BlinkUntil, BlinkStrength, NextBlinkAt = 3, OldPhoneTimer;
        public readonly Dictionary<string, float> Cooldowns = new Dictionary<string, float>();
        public readonly List<Reply> Replies = new List<Reply>();
        public float LastScroll = -10;

        public float Cooldown(string id) => Cooldowns.TryGetValue(id, out var v) ? v : 0;
    }
}
