// Second Opinion - loads the approved dialogue banks (JSON in StreamingAssets/Data).
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SecondOpinion
{
    public static class A
    {
        /// <summary>Null-safe array access: JsonUtility may leave missing arrays null.</summary>
        public static T[] Of<T>(T[] a) { return a ?? new T[0]; }
        public static bool Has(string s) { return !string.IsNullOrEmpty(s); }
    }

    public class DataStore
    {
        public CommonData common;
        public readonly Dictionary<int, DayData> days = new Dictionary<int, DayData>();
        public readonly Dictionary<string, TermData> terms = new Dictionary<string, TermData>();
        public readonly Dictionary<string, PageData> pages = new Dictionary<string, PageData>();
        public readonly Dictionary<string, string> tips = new Dictionary<string, string>();
        public string error;
        public const int LastDay = 7;

        public static string Folder { get { return Path.Combine(Application.streamingAssetsPath, "Data"); } }

        public bool Load()
        {
            try
            {
                common = JsonUtility.FromJson<CommonData>(File.ReadAllText(Path.Combine(Folder, "common.json")));
                foreach (TermData t in A.Of(common.terms)) terms[t.id] = t;
                foreach (PageData p in A.Of(common.pages)) pages[p.id] = p;
                foreach (TipData t in A.Of(common.tips)) tips[t.id] = t.text;
                for (int d = 0; d <= LastDay; d++)
                {
                    string path = Path.Combine(Folder, "day" + d + ".json");
                    if (!File.Exists(path)) continue;
                    DayData dd = JsonUtility.FromJson<DayData>(File.ReadAllText(path));
                    days[d] = dd;
                }
                if (days.Count == 0) { error = "No day files found in " + Folder; return false; }
                return true;
            }
            catch (System.Exception e)
            {
                error = "Could not read the game data in " + Folder + ": " + e.Message;
                Debug.LogError(error);
                return false;
            }
        }

        public DayData Day(int d) { DayData x; return days.TryGetValue(d, out x) ? x : null; }
        public CaseData Case(DayData day, string id) { foreach (CaseData c in A.Of(day.cases)) if (c.id == id) return c; return null; }
        public ApproachData Approach(string id) { foreach (ApproachData a in A.Of(common.approaches)) if (a.id == id) return a; return null; }
        public BlindData Blind(string id) { foreach (BlindData b in A.Of(common.blind)) if (b.id == id) return b; return A.Of(common.blind).Length > 0 ? common.blind[0] : null; }
        public string Tip(string id) { string s; return tips.TryGetValue(id, out s) ? s : null; }
        public TermData Term(string id) { TermData t; return terms.TryGetValue(id, out t) ? t : null; }
        public PageData Page(string id) { PageData p; return pages.TryGetValue(id, out p) ? p : null; }
        public UpgradeData Upgrade(string id) { foreach (UpgradeData u in A.Of(common.upgrades)) if (u.id == id) return u; return null; }

        /// <summary>Claims to spot in town ("spot" keys in the town entries) from day a to day b.</summary>
        public HashSet<string> SpotKeys(int a, int b)
        {
            HashSet<string> s = new HashSet<string>();
            for (int d = Mathf.Max(0, a); d <= b; d++)
            {
                DayData dd = Day(d); if (dd == null) continue;
                foreach (TownEntry e in A.Of(dd.town)) if (A.Has(e.spot)) s.Add(e.spot);
            }
            return s;
        }
        /// <summary>How many claims first appear in town on this day.</summary>
        public int NewSpots(int day, int firstDay)
        {
            HashSet<string> before = day > firstDay ? SpotKeys(firstDay, day - 1) : new HashSet<string>();
            HashSet<string> today = SpotKeys(day, day); int n = 0;
            foreach (string k in today) if (!before.Contains(k)) n++;
            return n;
        }

        /// <summary>Handbook pages open on a day: untagged ones, and those tagged up to that day.</summary>
        public List<PageData> PagesFor(int day, bool journals)
        {
            List<PageData> outp = new List<PageData>();
            foreach (PageData p in A.Of(common.pages))
            {
                int pd = -1;
                if (A.Has(p.tag) && p.tag.StartsWith("Day ")) int.TryParse(p.tag.Substring(4), out pd);
                if (pd <= day || (journals && pd == day + 1)) outp.Add(p);
            }
            return outp;
        }
    }
}
