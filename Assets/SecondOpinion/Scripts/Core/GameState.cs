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
        public int Cozy { get { return upgrades.Count; } }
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
        public bool rested, journals, mood;
        public int Total { get { return data != null ? A.Of(data.queue).Length : 0; } }
    }

    public static class SaveSystem
    {
        static string Path0 { get { return Path.Combine(Application.persistentDataPath, "second_opinion_save.json"); } }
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
