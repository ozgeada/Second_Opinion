// Second Opinion - the rules engine. The dialogue banks never decide medical correctness;
// these tokens do (chip:, exam:, test:, link:, item:, has:, special:, book:, rating:, portal:,
// prev:<case>:<what>, flag:, clue:; "!" negates, "a|b" means either).
using System.Collections.Generic;

namespace SecondOpinion
{
    /// <summary>One visit in progress at the desk.</summary>
    public class Visit
    {
        public CaseData c;
        public readonly HashSet<string> chips = new HashSet<string>(), examined = new HashSet<string>(), linked = new HashSet<string>(), linkedItems = new HashSet<string>(),
            exams = new HashSet<string>(), specials = new HashSet<string>(), tests = new HashSet<string>(), book = new HashSet<string>();
        public readonly List<string> items = new List<string>();
        public readonly Dictionary<string, string> over = new Dictionary<string, string>();
        public readonly List<FeeLine> extra = new List<FeeLine>();
        public string bestRating, emo = "calm", portal, sel, stampKind;
        public int trust, ded;
        public int start;   // game clock when the patient sat down (for a timed emergency)
        public bool inspect, sticky, walked, left, done, firstLine = true, arriving, late;

        static readonly Dictionary<string, int> RANK = new Dictionary<string, int> { { "best", 4 }, { "good", 3 }, { "neutral", 2 }, { "poor", 1 }, { "bad", 0 } };
        public void Rate(string r)
        {
            int a, b;
            if (!RANK.TryGetValue(r ?? "neutral", out a)) a = 2;
            if (bestRating == null || !RANK.TryGetValue(bestRating, out b) || a > b) bestRating = r;
        }
        public bool RatingGood { get { return bestRating == "best" || bestRating == "good"; } }

        public List<string> Tokens()
        {
            List<string> t = new List<string>();
            foreach (string s in chips) t.Add("chip:" + s);
            foreach (string s in exams) t.Add("exam:" + s);
            foreach (string s in tests) t.Add("test:" + s);
            foreach (string s in specials) t.Add("special:" + s);
            foreach (string s in linked) t.Add("link:" + s);
            foreach (string s in examined) t.Add("item:" + s);
            foreach (string s in items) t.Add("has:" + s);
            foreach (string s in book) t.Add("book:" + s);
            if (portal == "ok") t.Add("portal:ok");
            if (RatingGood) t.Add("rating:good");
            if (bestRating == "best") t.Add("rating:best");
            return t;
        }
    }

    public static class Rules
    {
        public static bool All(string[] toks, Visit v, GameState gs)
        {
            foreach (string t in A.Of(toks)) if (!Token(t, v, gs)) return false;
            return true;
        }

        public static bool Token(string tok, Visit v, GameState gs)
        {
            if (string.IsNullOrEmpty(tok)) return true;
            bool neg = tok[0] == '!';
            string body = neg ? tok.Substring(1) : tok;
            bool any = false;
            foreach (string alt in body.Split('|')) if (One(alt, v, gs)) { any = true; break; }
            return neg ? !any : any;
        }

        static bool One(string tok, Visit v, GameState gs)
        {
            int c = tok.IndexOf(':');
            string kind = c >= 0 ? tok.Substring(0, c) : tok, rest = c >= 0 ? tok.Substring(c + 1) : "";
            switch (kind)
            {
                case "flag": return gs != null && gs.Flag(rest);
                case "clue": return gs != null && gs.Clue(rest);
                case "prev":
                    {
                        if (gs == null) return false;
                        int c2 = rest.IndexOf(':');
                        string id = c2 >= 0 ? rest.Substring(0, c2) : rest, what = c2 >= 0 ? rest.Substring(c2 + 1) : "seen";
                        VisitRecord r = gs.Record(id);
                        if (r == null) return false;
                        switch (what)
                        {
                            case "seen": return r.o != "unseen";
                            case "literacy": return r.literacy;
                            case "walked": return r.walked;
                            case "correct": case "acceptable": case "mistreatment": case "unseen": return r.o == what;
                            default: return r.tokens.Contains(what);
                        }
                    }
            }
            if (v == null) return false;
            switch (kind)
            {
                case "chip": return v.chips.Contains(rest);
                case "exam": return v.exams.Contains(rest);
                case "test": return v.tests.Contains(rest);
                case "special": return v.specials.Contains(rest);
                case "link": return v.linked.Contains(rest);
                case "item": return v.examined.Contains(rest);
                case "has": return v.items.Contains(rest);
                case "book": return v.book.Contains(rest);
                case "portal": return v.portal == rest;
                case "rating": return rest == "best" ? v.bestRating == "best" : v.RatingGood;
            }
            return false;
        }

        /// <summary>First matching outcome rule for a stamp: (outcome, why). Null when no rule matches.</summary>
        public static string[] Evaluate(CaseData c, Visit v, GameState gs, string kind, string option)
        {
            foreach (OutcomeRule r in A.Of(c.outcomes))
            {
                if (r.stamp != kind && r.stamp != kind + ":" + option) continue;
                if (!All(r.need, v, gs)) continue;
                string why = r.why;
                if (A.Has(r.prefix))
                {
                    string miss = null;
                    foreach (Missing m in A.Of(r.missing)) if (!Token(m.need, v, gs)) { miss = m.text; break; }
                    why = r.prefix + (miss ?? "a step was missed.");
                }
                return new[] { r.o, why ?? "" };
            }
            return null;
        }

        /// <summary>Did the persona's health-literacy skill rise in this visit?</summary>
        public static bool Literacy(CaseData c, Visit v, GameState gs)
        {
            if (!A.Has(c.persona) || v.sticky || !v.RatingGood) return false;
            if (A.Of(c.literacyNeed).Length > 0) return All(c.literacyNeed, v, gs);
            foreach (LinkData l in A.Of(c.links)) if (l.req && !v.linked.Contains(l.claim)) return false;
            return true;
        }
    }
}
