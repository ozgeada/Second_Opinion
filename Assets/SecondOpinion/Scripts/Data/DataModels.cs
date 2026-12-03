// Second Opinion - data model.
// Every class here mirrors the JSON files in Assets/StreamingAssets/Data.
// Unity's JsonUtility fills public fields by name; missing fields stay null / 0 / false,
// so the rest of the code always checks for null arrays.
// The persona LLM pipeline (offline, Python) writes the dialogue fields of CaseData
// (complaint, chip answers "a", counsel reactions "re"/"re2", link reactions "re").
using System;

namespace SecondOpinion
{
    [Serializable] public class Line { public string who; public string text; }

    [Serializable] public class TermData { public string id, t, m, r, w, s; }
    [Serializable] public class PageData { public string id, t, tag, body, src; }
    [Serializable] public class TipData { public string id, text; }
    [Serializable] public class ApproachData { public string id, name, hint; public int min; }
    [Serializable] public class IntakeQ { public string q; public string[] a; }
    [Serializable] public class BlindData { public string id, who, t, b, page; }
    // room: "flat" or "nonna"; gift: a free thank-you after a good day (day = which day), from giver
    [Serializable] public class UpgradeData { public string id, label, desc, room, giver, need; public int price, day; public bool gift; }
    [Serializable] public class LedgerLine { public string label; public int amount; }

    [Serializable]
    public class CommonData
    {
        public TermData[] terms;
        public PageData[] pages;
        public TipData[] tips;
        public ApproachData[] approaches;
        public IntakeQ[] intake;
        public BlindData[] blind;
        public UpgradeData[] upgrades;
    }

    // ---------- one patient visit ----------
    [Serializable] public class CondText { public string need; public string text; }
    [Serializable] public class CondInt { public string need; public int value; }
    [Serializable] public class CondItems { public string need; public string[] items; }

    [Serializable]
    public class ChipData
    {
        public string id, q, el, a, emo, unlock, showIf, clue, clueMsg;   // clue: a mystery clue the answer gives (Day 6: Benassi, Daniel)
        public string[] items;
        public int trust;
    }

    [Serializable] public class ItemData { public string id, t, b; }
    [Serializable] public class ItemOverride { public string item, b; }

    [Serializable]
    public class ExamData
    {
        public string id, name, item, line, showIf;
        public int min;
        public ItemOverride[] overrides;
    }

    [Serializable]
    public class TestData
    {
        public string id, name, line, showIf;
        public int min;
        public bool ok;
    }

    // Specials: extra actions. walk = the patient storms out; end = the visit ends at once with o/why;
    // money = a Veridane signup payment; otherwise a normal action that may add an item.
    [Serializable]
    public class SpecialData
    {
        public string id, name, line, item, el, pt, label, o, why, showIf, requires;
        public int min, trust, money;
        public bool end, walk, once;
    }

    [Serializable]
    public class LinkData
    {
        public string claim, el, re, el2, emo;
        public string[] items;
        public bool req;
    }

    [Serializable] public class DeductionData { public string think, why; public string[] hl; }

    [Serializable]
    public class CounselData
    {
        public string approach, r, el, re, re2, el2, emo, item, needs, needsMsg, needsChip, needsChipMsg, minigame;
        public string[] needsAny;
        public bool sticky, walkIfLow;
    }

    [Serializable] public class StampOption { public string id, label, o, why; public int trust; }
    [Serializable] public class Missing { public string need, text; }

    // Outcome rules are checked top to bottom; the first whose stamp and needs match decides.
    // stamp: "treat", "treat:<optionId>", "order", "refer", "refer:<optionId>", "reassure" or "any".
    [Serializable]
    public class OutcomeRule
    {
        public string stamp, o, why, prefix;
        public string[] need;
        public Missing[] missing;
    }

    [Serializable] public class TipHook { public string on, id; }
    [Serializable] public class BookItem { public string page, item; }
    [Serializable] public class DomainData { public string k; public int from; }

    [Serializable]
    public class CaseData
    {
        public string id, who, name, job, skill, persona, cut, enter, complaint, complaintEmo, check;
        public int age, trust;
        public DomainData domain;
        public bool noGuide;
        public CondInt[] trustIf;
        public CondText[] enterIf, complaintIf;
        public string[] startItems;
        public CondItems[] startIf;
        public ChipData[] chips;
        public ItemData[] items;
        public ExamData[] exams;
        public TestData[] tests;
        public SpecialData[] specials;
        public LinkData[] links;
        public DeductionData[] deductions;
        public CounselData[] counsel;
        public StampOption[] treat, refer;
        public OutcomeRule[] outcomes;
        public string[] literacyNeed;
        public TipHook[] tips;
        public BookItem[] bookItems;
        public string[] hold; // what the patient holds while waiting: [prop, emotion]
        public int limit;     // minutes for an emergency (Day 7: Nonna, 15); the desk shows a countdown instead of the clock
        public bool late;     // not in the waiting room: brought in through the door when called (Day 7: Nonna)
    }

    // ---------- day-level content ----------
    [Serializable] public class PostData { public string acc, meta, text, tone; }

    [Serializable]
    public class CutsceneData
    {
        public string id, kind, where, thought, note, music;
        public PostData[] posts;
        public string[] bits;
    }

    [Serializable] public class PaperData { public string mast, date, head, body, side; }
    [Serializable] public class CondLines { public string need; public Line[] lines; }

    // A town interaction for one interactable id. phase: "morning", "evening" or "any".
    // action: "newspaper", "laptop", "board", "bed", "chair", "nonna", "door", "cutscene" (plays the cutscene named in effect,
    // then the lines; Day 6: the livestream on the bar TV) or empty (just lines).
    // evening: the evening-action key (costs 1 action, once per day); effect: "rested", "journals", "mood", "clue:<k>".
    [Serializable]
    public class TownEntry
    {
        public string id, phase, action, evening, effect, spot, spotMsg, clue, clueMsg, sfx, need, needLine;
        public Line[] lines;
        public CondLines[] alt;
        public bool once;
    }

    [Serializable]
    public class BoardRule
    {
        public string[] need;
        public Line[] lines;
        public string result, clue;
    }

    [Serializable]
    public class LaptopData
    {
        public string date, head, body, forumCase, forumWon, forumWalked, forumNeutral, clue, clueMsg, title;
    }

    [Serializable]
    public class TutorialStep
    {
        public string id, who, text, until, highlight, objective;
        public bool button; // shows a "Got it" button; the step ends when it is pressed
    }

    [Serializable] public class ChoiceData { public string id, label, effect, flash; public int money; public Line[] lines; }

    // A scripted visitor at the desk (Marco on Day 2). after = case id after which it plays.
    [Serializable]
    public class EventData
    {
        public string id, after, actor, title, clue, clueMsg, item;
        public Line[] lines;
        public ChoiceData[] choices;
    }

    [Serializable]
    public class DayData
    {
        public int day, open, close, startSavings, eveningActions;
        public string name, weekday, title, intro, rule, newPage, startScene, introLine;
        public string[] queue;
        public CaseData[] cases;
        public PaperData paper, tomorrow;
        public TownEntry[] town;
        public BoardRule[] board;
        public LaptopData laptop;
        public Line[] nonna;
        public LedgerLine[] bills;
        public CutsceneData[] cutscenes;
        public EventData[] events;
        public TutorialStep[] tutorial;
        public string[] tipsOn;     // which general tips (common.tips) may show today
        public string[] waiting;    // character ids seated in the waiting room at the start
        public string coach;        // NPC who stands in the clinic (Day 0: benassi)
        public bool shop;           // the cozy shop opens after the ledger
        public string teaser;
        public int testCap;         // max lab tests ordered in the whole day (0 = no cap; Day 3+: 4)
        public string nightCut;     // a cutscene that must be seen before the day ends (Day 6: the livestream; on the phone if missed at the bar)
        public string evening;      // a line flashed when the evening starts (Day 6: Nadia waves from the bar)
    }
}
