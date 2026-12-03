// Second Opinion - what the game remembers: money, clues, past visits, and today's run.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SecondOpinion
{
    [Serializable] public class FeeLine { public string label; public int amount; public FeeLine() { } public FeeLine(string l, int a) { label = l; amount = a; } }

    [Serializable]
    public class VisitRecord
    {
        public int day;
        public string id, name, persona, o, why, check, domainK;
        public int fee, trust, domainFrom;
        public bool literacy, walked;
        public List<string> tokens = new List<string>();
        public List<FeeLine> lines = new List<FeeLine>();
    }

    /// <summary>Everything that carries from one day to the next (saved to disk).</summary>
    [Serializable]
    public class GameState
    {
        public int day;
        public int firstDay;          // the day this playthrough started (0, 1, or a replayed day)
        public int savings = 50;
        public int negEvenings;
        public string nearest = "sofia";
        public bool tips = true;
        public bool restedNext, journalsNext, moodNext;
        public List<int> intake = new List<int>();
        public List<string> clues = new List<string>(), spotted = new List<string>(), flags = new List<string>(), upgrades = new List<string>(), shownTips = new List<string>(), connected = new List<string>();
        public List<VisitRecord> history = new List<VisitRecord>();

        public bool Clue(string c) { return clues.Contains(c); }
        public void AddClue(string c) { if (A.Has(c) && !clues.Contains(c)) clues.Add(c); }
        public bool Flag(string f) { return flags.Contains(f); }
        public void SetFlag(string f) { if (A.Has(f) && !flags.Contains(f)) flags.Add(f); }
        public VisitRecord Record(string id) { for (int i = history.Count - 1; i >= 0; i--) if (history[i].id == id) return history[i]; return null; }
        /// <summary>Comforts in Elena's flat (bought or given); Nonna's room things are counted apart.</summary>
        public int Cozy { get { int n = 0; foreach (string u in upgrades) if (!u.StartsWith("nonna_")) n++; return n; } }
        public int NonnaComforts { get { int n = 0; foreach (string u in upgrades) if (u.StartsWith("nonna_")) n++; return n; } }
    }

    /// <summary>Today only: the clock, the queue and the evening.</summary>
    public class DayRun
    {
        public DayData data;
        public int clock, close, focus, earned, queue, testsUsed;
        public bool warned, closingWarned, firstSquare = true, firstClinic = true, shiftStarted, shiftOver;
        public string phase = "town";              // town, shift, report, evening, end
        public int eveningLeft;
        public readonly HashSet<string> evDone = new HashSet<string>(), used = new HashSet<string>(), eventsDone = new HashSet<string>();
        public readonly List<VisitRecord> results = new List<VisitRecord>();
        public readonly List<string> checks = new List<string>();
        public bool rested, journals, mood, weatherChat;
        public int Total { get { return data != null ? A.Of(data.queue).Length : 0; } }
    }

    /// <summary>
    /// Which days may be started from the title screen. A day opens only after the day before it
    /// has been finished (slept through). Day 0 (tutorial) and Day 1 are always open.
    /// Kept in PlayerPrefs so it survives a new game. Ctrl+Shift+U on the title opens every day
    /// for testing (this session only). The key carries a version: saves and unlocks from older
    /// test builds (where any day could be started) are ignored, so a fresh install opens Day 0 and Day 1 only.
    /// </summary>
    public static class Progress
    {
        public const string Key = "pd_unlocked_v2";
        public static bool DevUnlock;
        public static int Unlocked { get { return Mathf.Max(1, PlayerPrefs.GetInt(Key, 1)); } }
        public static bool CanPlay(int day) { return DevUnlock || day <= Unlocked; }
        public static void Complete(int day)
        {
            if (day + 1 > PlayerPrefs.GetInt(Key, 1)) { PlayerPrefs.SetInt(Key, day + 1); PlayerPrefs.Save(); }
        }
    }

    public static class SaveSystem
    {
        public const string FileName = "pronto_dottoressa_save_v2.json";   // older "second_opinion_save.json" files are ignored
        static string Path0 { get { return Path.Combine(Application.persistentDataPath, FileName); } }
        public static bool Exists { get { return File.Exists(Path0); } }
        public static void Save(GameState s)
        {
            try { File.WriteAllText(Path0, JsonUtility.ToJson(s, true)); }
            catch (Exception e) { Debug.LogWarning("Second Opinion: could not save: " + e.Message); }
        }
        public static GameState Load()
        {
            try { return Exists ? JsonUtility.FromJson<GameState>(File.ReadAllText(Path0)) : null; }
            catch (Exception e) { Debug.LogWarning("Second Opinion: could not load the save: " + e.Message); return null; }
        }
        public static void Delete() { try { if (Exists) File.Delete(Path0); } catch (Exception) { } }
    }
}
