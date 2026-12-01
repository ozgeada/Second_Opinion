// Second Opinion - Day 0 handover: Dr. Benassi teaches the clinic one step at a time.
// Steps come from day0.json; each waits for a game event ("callIn", "chip:pills", "stamp"...).
using System.Collections.Generic;
using UnityEngine;

namespace SecondOpinion
{
    public class Tutorial
    {
        TutorialStep[] steps = new TutorialStep[0];
        int cur = -1;
        public bool Active { get { return cur >= 0 && cur < steps.Length; } }
        public TutorialStep Step { get { return Active ? steps[cur] : null; } }
        readonly HashSet<string> fired = new HashSet<string>();
        static readonly HashSet<string> JUMP = new HashSet<string> { "callIn", "stamp", "next", "report", "ledger", "bed", "desk", "scene:clinic", "shop" };
        static readonly string[] DESK_PREFIX = { "chip:", "examined:", "exam:", "counsel:", "book:" };

        public void Begin(TutorialStep[] s)
        {
            steps = A.Of(s); fired.Clear(); cur = -1;
            if (steps.Length > 0) Go(0);
        }
        public void Stop() { cur = -1; Game.I.UI.CoachHide(); }

        void Go(int i)
        {
            cur = i;
            if (!Active) { Game.I.UI.CoachHide(); return; }
            TutorialStep s = steps[cur];
            Game.I.UI.Coach(s.who, s.text, s.button, () => Advance());
            Game.I.UI.CoachTop(true);
            // already done? (only exact events; "any" steps wait for a fresh action)
            if (A.Has(s.until))
            {
                foreach (string alt in s.until.Split('|'))
                {
                    if (alt.EndsWith(":any"))
                    {
                        if (alt == "chip:any" && Game.I.Desk.AllChipsAsked()) { Advance(); return; }
                        continue;
                    }
                    if (fired.Contains(alt)) { Advance(); return; }
                }
            }
        }

        void Advance() { Synth.Sfx("click"); Go(cur + 1); }

        /// <summary>The game reports what just happened.</summary>
        public void Fire(string ev)
        {
            if (string.IsNullOrEmpty(ev)) return;
            if (ev == "next") { fired.RemoveWhere(e => e == "callIn" || e == "link" || e == "stamp" || e == "focus" || StartsDesk(e)); }
            fired.Add(ev);
            if (!Active) return;
            if (Matches(steps[cur].until, ev)) { Advance(); return; }
            // the player ran ahead: skip to the step waiting for this event
            if (JUMP.Contains(ev))
                for (int k = cur + 1; k < Mathf.Min(steps.Length, cur + 13); k++)
                    if (Matches(steps[k].until, ev)) { cur = k; Advance(); return; }
        }

        static bool StartsDesk(string e) { foreach (string p in DESK_PREFIX) if (e.StartsWith(p)) return true; return false; }

        static bool Matches(string until, string ev)
        {
            if (string.IsNullOrEmpty(until)) return false;
            foreach (string alt in until.Split('|'))
            {
                if (alt == ev) return true;
                if (alt.EndsWith(":any") && ev.StartsWith(alt.Substring(0, alt.Length - 3))) return true;
            }
            return false;
        }

        /// <summary>The town marker the current step points at (first one present in this scene).</summary>
        public string Objective(SceneDef sc)
        {
            if (!Active || sc == null) return null;
            string o = steps[cur].objective;
            if (!A.Has(o)) return null;
            foreach (string alt in o.Split('|')) if (sc.Find(alt) != null) return alt;
            return null;
        }

        public string Highlight { get { return Active ? steps[cur].highlight : null; } }
    }
}
