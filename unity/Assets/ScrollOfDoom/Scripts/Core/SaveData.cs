using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrollOfDoom
{
    [Serializable] public class LevelEntry { public string id; public int level; }
    [Serializable] public class KnownEntry { public string colleague; public string category; public string reaction; } // like | hate | meh
    [Serializable] public class SaveStats { public int memes; public double bestRun; public double totalEarned; }

    /// Persistent progress, stored as JSON in PlayerPrefs (the web version uses localStorage).
    [Serializable]
    public class SaveData
    {
        public const string Key = "scrollOfDoom.save.v1";

        public double credits;
        public int day = 1;
        public bool introSeen;
        public string phone = "brick";
        public List<string> phones = new List<string> { "brick" };
        public List<string> platforms = new List<string> { "taktak" };
        public List<string> regions = new List<string>();
        public List<LevelEntry> upgrades = new List<LevelEntry>();
        public List<KnownEntry> known = new List<KnownEntry>();
        public SaveStats stats = new SaveStats();

        public int Level(string id)
        {
            var e = upgrades.Find(u => u.id == id);
            return e == null ? 0 : e.level;
        }

        public void AddLevel(string id)
        {
            var e = upgrades.Find(u => u.id == id);
            if (e == null) upgrades.Add(new LevelEntry { id = id, level = 1 });
            else e.level++;
        }

        public string Known(string colleague, string category) =>
            known.Find(k => k.colleague == colleague && k.category == category)?.reaction;

        public void SetKnown(string colleague, string category, string reaction)
        {
            var e = known.Find(k => k.colleague == colleague && k.category == category);
            if (e == null) known.Add(new KnownEntry { colleague = colleague, category = category, reaction = reaction });
            else e.reaction = reaction;
        }

        public static SaveData Load()
        {
            try
            {
                string raw = PlayerPrefs.GetString(Key, "");
                if (string.IsNullOrEmpty(raw)) return new SaveData();
                var data = JsonUtility.FromJson<SaveData>(raw) ?? new SaveData();
                if (data.phones == null || data.phones.Count == 0) data.phones = new List<string> { "brick" };
                if (data.platforms == null || data.platforms.Count == 0) data.platforms = new List<string> { "taktak" };
                data.regions ??= new List<string>();
                data.upgrades ??= new List<LevelEntry>();
                data.known ??= new List<KnownEntry>();
                data.stats ??= new SaveStats();
                return data;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Scroll of Doom: could not read the save, starting fresh. " + e.Message);
                return new SaveData();
            }
        }

        public void Write(bool flush = false)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
            if (flush) PlayerPrefs.Save(); // Unity also flushes PlayerPrefs on quit
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
