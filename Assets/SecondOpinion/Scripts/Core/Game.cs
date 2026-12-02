// Second Opinion - the game loop: title, intake, each day's morning walk, the shift at the desk,
// the report and bills, the evening in town, and bedtime. Days 0-5 are in this build.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SecondOpinion
{
    public class TownHub
    {
        public TownController Ctl;
        public bool Talking() { return Game.I != null && Game.I.TownUI != null && Game.I.TownUI.Talking; }
    }

    public class Game : MonoBehaviour
    {
        public static Game I;
        public DataStore Data;
        public GameState State = new GameState();
        public DayRun Run;
        public Overlay UI;
        public TownUI TownUI;
        public Desk Desk;
        public Tutorial Tut = new Tutorial();
        public CameraRig Rig;
        public TownHub Town = new TownHub();
        public string phase = "title";            // title, intake, intro, town, shift, report, evening, end
        Camera cam;
        float t, hudT;
        int sayFrame = -1;
        readonly Queue<string> tipQ = new Queue<string>();
        bool cutActive;

        public bool IsTutorialDay { get { return Run != null && Run.data != null && Run.data.day == 0; } }
        TownController Ctl { get { return Town.Ctl; } }

        // ---------- start-up ----------
        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this; DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
            QualitySettings.pixelLightCount = 8;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.High;
            QualitySettings.antiAliasing = 4;
            cam = Camera.main;
            if (cam == null) { GameObject cg = new GameObject("Main Camera"); cg.tag = "MainCamera"; cam = cg.AddComponent<Camera>(); }
            DontDestroyOnLoad(cam.gameObject);
            if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
            if (cam.GetComponent<Synth>() == null) cam.gameObject.AddComponent<Synth>();
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) l.gameObject.SetActive(false);
            cam.allowHDR = false; cam.allowMSAA = true;
            Rig = new CameraRig(cam);
            Town.Ctl = new TownController(Rig);
            Ctl.onInteract = OnInteract;
            Ctl.onMoved = () => Tut.Fire("moved");
            Ctl.extraActive = IsActive;
            UIKit.EnsureEventSystem();
            Data = new DataStore();
            UI = new Overlay();
            TownUI = new TownUI(); TownUI.onSpeak = who => Ctl.Speak(who); TownUI.Show(false);
            Desk = new Desk(); Desk.Build();
            if (!Data.Load()) { ShowError(Data.error); return; }
            Ctl.Enter("square", new Vector2Int(9, 6), new SceneOpts { night = false, day = 1 });
            Rig.SetMode(CamMode.Title); Rig.Snap();
            Ctl.locked = true;
            Synth.Music("square"); Synth.Rain(0.3f, false);
            Title();
        }

        void ShowError(string msg)
        {
            RectTransform b = UI.Modal("The game data could not be loaded", 900, true);
            UIKit.Label(b, msg ?? "Unknown error.", 21, UIKit.Ink, UIKit.Regular);
            UIKit.Label(b, "Check that Assets/StreamingAssets/Data contains common.json and day0.json to day5.json.", 20, UIKit.Ink2, UIKit.Regular);
        }

        // ---------- helpers used by other systems ----------
        public void RunAfter(float secs, Action a) { StartCoroutine(After(secs, a)); }
        IEnumerator After(float s, Action a) { yield return new WaitForSecondsRealtime(s); if (a != null) a(); }
        public string NewsHead()
        {
            if (Run != null && Run.data != null && Run.data.paper != null && A.Has(Run.data.paper.head)) return Run.data.paper.head.ToUpperInvariant();
            return Run != null && Run.data != null && Run.data.day == 0 ? "CLOSED ON SUNDAYS" : "NEW DOCTOR ARRIVES";
        }
        public void Guide(string id)
        {
            if (!State.tips || Run == null || Run.data == null || !A.Has(id) || State.shownTips.Contains(id)) return;
            if (Array.IndexOf(A.Of(Run.data.tipsOn), id) < 0) return;
            if (Desk.v != null && Desk.v.c.noGuide && id != "G19") return;
            State.shownTips.Add(id); tipQ.Enqueue(id);
            if (!UI.ToastOpen) NextTip();
        }
        void NextTip()
        {
            if (tipQ.Count == 0 || !State.tips) { tipQ.Clear(); return; }
            string id = tipQ.Dequeue(); string s = Data.Tip(id);
            if (s == null) { NextTip(); return; }
            UI.Toast(s, NextTip, () => { State.tips = false; tipQ.Clear(); });
        }
        void Say(Line[] lines, Action done) { sayFrame = Time.frameCount; TownUI.Say(lines, done); }
        void Say(string who, string text, Action done = null) { Say(new[] { new Line { who = who, text = text } }, done); }

        bool IsActive(Inter i)
        {
            if (i.id.StartsWith("pt_")) return true;
            if (Run == null) return true;
            return true;
        }

        // ---------- title, intake, day select ----------
        void Title()
        {
            phase = "title"; TownUI.Show(false); Desk.Show(false); Tut.Stop();
            RectTransform s = UI.Sheet(); UI.SheetTransparent(true); UI.SheetPadding(120);
            RectTransform card = UI.Card(s, new Color(0.08f, 0.12f, 0.15f, 0.84f), 40);
            UIKit.LE(card, 760);
            UIKit.Label(card, "VALDRANA · NOVEMBER", 18, UIKit.Amber, UIKit.Bold);
            UIKit.Label(card, "Second Opinion", 76, UIKit.White, UIKit.Bold);
            UIKit.Label(card, "A cozy clinic game about health claims, trust and the small print. You are Dr. Elena Marini, the new doctor in a rainy Italian town.", 23, UIKit.Hex("#d7e4e1"), UIKit.Regular);
            RectTransform col = UIKit.Node(card, "Buttons"); VerticalLayoutGroup v = UIKit.V(col, 10); v.childForceExpandWidth = false;
            UIKit.Btn(col, "New game (with the Day 0 handover)", () => NewGame(true), UIKit.Big, 520);
            UIKit.Btn(col, "New game, skip the tutorial", () => NewGame(false), new UIKit.Style { bg = UIKit.Hex("#3d6f6b"), fg = UIKit.White, size = 22, h = 54, padX = 24 }, 520);
            if (SaveSystem.Exists)
            {
                GameState sv = SaveSystem.Load();
                if (sv != null && Data.Day(sv.day) != null) UIKit.Btn(col, "Continue: Day " + sv.day, () => { State = sv; StartDay(sv.day, false); }, new UIKit.Style { bg = UIKit.Hex("#3d6f6b"), fg = UIKit.White, size = 22, h = 54, padX = 24 }, 520);
            }
            RectTransform row = UI.Row(col, 10);
            UIKit.Label(row, "Play a day:", 20, UIKit.Hex("#bcd6d2"), UIKit.Semi).horizontalOverflow = HorizontalWrapMode.Overflow;
            for (int d = 0; d <= DataStore.LastDay; d++) { int dd = d; if (Data.Day(d) != null) UIKit.Btn(row, "Day " + d, () => QuickDay(dd), new UIKit.Style { bg = new Color(1, 1, 1, 0.14f), fg = UIKit.White, size = 20, h = 46, padX = 16 }); }
            RectTransform row2 = UI.Row(col, 10);
            Button snd = null; snd = UIKit.Btn(row2, "Sound: " + (Synth.On ? "on" : "off"), () => { bool on = Synth.Toggle(); UIKit.SetBtnLabel(snd, "Sound: " + (on ? "on" : "off")); }, new UIKit.Style { bg = new Color(1, 1, 1, 0.14f), fg = UIKit.White, size = 20, h = 46, padX = 16 });
            UIKit.Btn(row2, "Quit", Quit, new UIKit.Style { bg = new Color(1, 1, 1, 0.14f), fg = UIKit.White, size = 20, h = 46, padX = 16 });
            UIKit.Label(card, "Group project · E-Health Methods and Applications · Politecnico di Milano. Medical content is simplified for a game.", 16, UIKit.Hex("#8fa7a4"), UIKit.Regular);
        }
        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void NewGame(bool tutorial)
        {
            State = new GameState();
            DayData d0 = Data.Day(tutorial ? 0 : 1);
            State.savings = d0 != null ? d0.startSavings : 50;
            Intake(() => StartDay(tutorial ? 0 : 1, true));
        }
        void QuickDay(int d)
        {
            State = new GameState(); DayData dd = Data.Day(d); State.savings = dd != null ? dd.startSavings : 80;
            StartDay(d, true);
        }

        void Intake(Action done)
        {
            phase = "intake";
            IntakeQ[] qs = A.Of(Data.common.intake);
            State.intake.Clear();
            Action render = null;
            render = () =>
            {
                int i = State.intake.Count;
                if (i >= qs.Length) { IntakeDone(); done(); return; }
                RectTransform s = UI.Sheet(); UI.SheetTransparent(false); UI.SheetPadding(420);
                UIKit.Label(s, "BEFORE YOU START · " + (i + 1) + " / " + qs.Length, 18, UIKit.Teal, UIKit.Bold);
                UIKit.Label(s, "A few questions about you. There are no wrong answers: they set your blind spot for the end of the day.", 20, UIKit.Ink2, UIKit.Regular);
                UIKit.Label(s, qs[i].q, 36, UIKit.Ink, UIKit.Bold);
                foreach (string a in A.Of(qs[i].a))
                {
                    int k = Array.IndexOf(qs[i].a, a);
                    UIKit.Btn(s, a, () => { State.intake.Add(k); render(); }, new UIKit.Style { bg = UIKit.White, fg = UIKit.Ink, size = 24, h = 64, padX = 24 });
                }
                UIKit.Btn(s, "Skip the questions", () => { IntakeDone(); done(); }, UIKit.Ghost, 260);
            };
            render();
        }
        void IntakeDone()
        {
            int[] n = new int[3]; foreach (int a in State.intake) if (a >= 0 && a < 3) n[a]++;
            int best = 0; for (int k = 1; k < 3; k++) if (n[k] > n[best]) best = k;
            State.nearest = new[] { "sofia", "alex", "daniel" }[best];
        }

        // ---------- a day ----------
        public void StartDay(int d, bool fresh)
        {
            DayData data = Data.Day(d); if (data == null) { Title(); return; }
            UI.CloseSheet(); UI.CloseModal(); Tut.Stop();
            Run = new DayRun { data = data, clock = data.open, close = data.close, eveningLeft = Mathf.Max(1, data.eveningActions) };
            Run.rested = false;
            Run.focus = 3 + (State.restedNext || State.Cozy >= 3 ? 1 : 0);
            bool cold = State.Flag("cold") && d >= 5; if (cold) Run.focus = Mathf.Max(2, Run.focus - 1);
            Run.journals = State.journalsNext;
            State.restedNext = false; State.journalsNext = false; State.moodNext = false;
            State.day = d;
            if (fresh && State.history.Count == 0) State.savings = data.startSavings;
            Ctl.used.Clear();
            phase = "intro";
            RectTransform b = UI.Modal(data.name + " · " + data.weekday, 900, true);
            UIKit.Label(b, data.title, 44, UIKit.Teal, UIKit.Bold);
            UIKit.Label(b, data.intro, 24, UIKit.Ink, UIKit.Regular);
            if (A.Has(data.introLine)) UIKit.Label(b, data.introLine, 22, UIKit.Ink2, UIKit.Regular);
            if (A.Has(data.rule)) { RectTransform c = UI.Card(b, UIKit.Hex("#eef6f4")); UI.Kicker(c, "Today’s rule"); UIKit.Label(c, data.rule, 22, UIKit.Ink, UIKit.Semi); }
            UI.Pair(b, "Savings", UIKit.Money(State.savings), 22, UIKit.Semi);
            UI.Pair(b, "Focus today", Run.focus + (Run.focus > 3 ? " (rested)" : cold ? " (cold flat: −1)" : ""), 22, UIKit.Semi);
            UI.ModalButton("Begin", () =>
            {
                UI.CloseModal(); phase = "town";
                Synth.Sfx("door");
                EnterScene(A.Has(data.startScene) ? data.startScene : "flat", new Vector2Int(3, 3), () =>
                {
                    if (d == 0) Tut.Begin(data.tutorial);
                    RunAfter(0.6f, () => Guide("G1"));
                });
            });
        }

        SceneOpts Opts(string name)
        {
            bool night = phase == "evening" || phase == "end";
            SceneOpts o = new SceneOpts { night = night, day = Run != null ? Run.data.day : 1 };
            foreach (string u in State.upgrades) o.upgrades.Add(u);
            if (name == "clinic" && Run != null && !night && !Run.shiftOver)
            {
                string[] q = A.Of(Run.data.queue);
                for (int i = Run.queue; i < q.Length; i++)
                {
                    CaseData c = Data.Case(Run.data, q[i]); if (c == null) continue;
                    string[] h = A.Of(c.hold);
                    string hold = h.Length > 0 ? h[0] : "", emo = h.Length > 1 && A.Has(h[1]) ? h[1] : "calm";
                    o.waiting.Add(new ActorDef { look = c.who, seatK = i, hold = hold == "temple" ? "" : hold, temple = hold == "temple", emo = emo, holdSet = true });
                }
                o.benassi = Run.data.day == 0;
            }
            return o;
        }

        public void EnterScene(string name, Vector2Int spawn, Action after = null)
        {
            UI.FadeThrough(() =>
            {
                Ctl.Enter(name, spawn, Opts(name));
                Rig.SetMode(CamMode.Town); Rig.Snap();
                TownUI.Show(phase == "town" || phase == "evening");
                bool outd = name == "square", eve = phase == "evening";
                Synth.Rain(outd ? 0.32f : 0.07f, !outd);
                string mus;
                if (eve) mus = name == "care" ? "care" : name == "pharmacy" ? "pharmacy" : "evening";
                else mus = name == "flat" ? "flat" : name == "square" ? "square" : name == "pharmacy" ? "pharmacy" : name == "care" ? "care" : "none";
                Synth.Music(mus);
                if (outd && phase == "town" && Run != null && Run.firstSquare) { Run.firstSquare = false; RunAfter(0.4f, () => Synth.Sfx("bell")); }
                if (outd && eve && UnityEngine.Random.value < 0.5f) RunAfter(2.5f, () => Synth.Sfx("thunder"));
                if (name == "clinic" && phase == "town" && Run != null && Run.firstClinic) { Run.firstClinic = false; Guide("G2"); }
                RefreshHud();
                Tut.Fire("scene:" + name);
                if (after != null) after();
            }, 0.05f);
        }

        // ---------- town interactions (data-driven from dayN.json "town") ----------
        TownEntry Entry(string id)
        {
            string ph = phase == "evening" ? "evening" : "morning";
            TownEntry any = null;
            foreach (TownEntry e in A.Of(Run.data.town))
            {
                if (e.id != id) continue;
                if (e.phase == ph) return e;
                if (e.phase == "any" && any == null) any = e;
            }
            return any;
        }

        void OnInteract(Inter i)
        {
            if (Run == null || TownUI.Talking || UI.ModalOpen) return;
            string id = i.id;
            if (i.door != null)
            {
                TownEntry de = Entry(id);
                if (de != null && de.lines != null && de.lines.Length > 0 && !A.Has(de.action)) { Say(de.lines, () => Tut.Fire("used:" + id)); return; }
                if (i.door.to == "care" && phase != "evening") { Say("Sign", "Care home · Visiting hours from 16:00."); return; }
                Tut.Fire("used:" + id);
                Synth.Sfx("door");
                EnterScene(i.door.to, i.door.spawn);
                return;
            }
            if (id.StartsWith("pt_"))
            {
                string look = id.Substring(3); string line = "A patient waits for the clinic to open.";
                foreach (CaseData c in A.Of(Run.data.cases)) if (c.who == look) line = UIKit.Plain(c.enter);
                Say("Waiting room", line); return;
            }
            TownEntry e = Entry(id);
            if (e == null) { Say("Elena", Fallback(id), () => Tut.Fire("used:" + id)); return; }
            if (A.Has(e.action))
            {
                switch (e.action)
                {
                    case "newspaper": Newspaper(); Tut.Fire("used:" + id); return;
                    case "chair": Tut.Fire("used:chair"); Guide("G3"); Desk.StartShift(); return;
                    case "laptop": Evening(e, () => Laptop(e)); return;
                    case "board": Board(); return;
                    case "bed": Bed(); return;
                }
            }
            if (A.Has(e.evening))
            {
                if (Run.evDone.Contains(e.evening)) { Say("Elena", "Done for tonight."); return; }
                if (Run.eveningLeft <= 0) { Say("Elena", "I’m too tired for anything else. Time for bed."); return; }
            }
            Line[] lines = e.lines;
            foreach (CondLines alt in A.Of(e.alt)) if (Rules.Token(alt.need, null, State)) { lines = alt.lines; break; }
            if (A.Has(e.sfx)) Synth.Sfx(e.sfx);
            Say(lines, () =>
            {
                if (e.once) Ctl.used.Add(id);
                if (A.Has(e.clue) && !State.Clue(e.clue)) { State.AddClue(e.clue); UI.Flash(A.Has(e.clueMsg) ? e.clueMsg : "Clue found."); Synth.Sfx("chime"); }
                if (A.Has(e.spot)) Spot(e.spot, e.spotMsg);
                if (A.Has(e.evening)) UseAction(e.evening, e.effect);
                Tut.Fire("used:" + id);
                RefreshHud();
            });
        }

        string Fallback(string id)
        {
            switch (id)
            {
                case "fountain": return "Rain on rain.";
                case "photo": return "Livia.";
                case "bed": return "Not yet.";
                default: return "Nothing new here.";
            }
        }

        void Evening(TownEntry e, Action act)
        {
            if (phase != "evening") { Say("Elena", "Later."); return; }
            if (A.Has(e.evening) && Run.evDone.Contains(e.evening)) { Say("Elena", "Enough screens for tonight."); return; }
            if (Run.eveningLeft <= 0) { Say("Elena", "I’m too tired for anything else. Time for bed."); return; }
            act();
        }

        void UseAction(string key, string effect)
        {
            Run.evDone.Add(key); Run.eveningLeft--;
            string msg = "Done.";
            if (effect == "rested") { Run.rested = true; msg = "Rested: +1 Focus tomorrow."; }
            else if (effect == "journals") { Run.journals = true; msg = "Tomorrow’s Handbook page unlocked early."; }
            else if (effect == "mood") { Run.mood = true; msg = "Nonna’s company lifts your mood."; }
            else if (key == "laptop") msg = "New clue on the laptop.";
            UI.Flash(msg); Synth.Sfx("chime");
            if (Run.eveningLeft == 0) RunAfter(3.3f, () => UI.Flash("No evening actions left. Time for bed."));
            RefreshHud();
        }

        void Spot(string key, string msg)
        {
            if (State.spotted.Contains(key)) return;
            State.spotted.Add(key); RefreshHud(); UI.Flash("Spotted · " + msg); Synth.Sfx("chime");
        }

        void Newspaper()
        {
            PaperData p = Run.data.paper;
            if (p == null || !A.Has(p.head)) { Say("La Voce", "Closed today."); return; }
            Synth.Sfx("page");
            RectTransform b = UI.Modal(null, 860);
            RectTransform paper = UI.Card(b, UIKit.Hex("#f2ede2"), 26);
            UIKit.Label(paper, p.mast, 30, UIKit.Ink, UIKit.Bold, TextAnchor.UpperCenter);
            UIKit.Label(paper, p.date, 18, UIKit.Ink2, UIKit.Regular, TextAnchor.UpperCenter);
            UI.Rule(paper);
            UIKit.Label(paper, p.head, 34, UIKit.Hex("#1b1b1b"), UIKit.Bold);
            UIKit.Label(paper, p.body, 22, UIKit.Ink, UIKit.Regular);
            if (A.Has(p.side)) UIKit.Label(paper, p.side, 18, UIKit.Ink2, UIKit.Regular);
            UI.ModalButton("Fold the paper", () => UI.CloseModal());
            Ctl.used.Add("kiosk");
        }

        void Laptop(TownEntry e)
        {
            LaptopData L = Run.data.laptop;
            if (L == null || !A.Has(L.head)) { Say("Elena", "Nothing new online tonight."); return; }
            Synth.Sfx("click");
            RectTransform b = UI.Modal(null, 900);
            RectTransform br = UI.Card(b, UIKit.Hex("#e9eef5"), 24);
            UIKit.Label(br, (A.Has(L.title) ? L.title : "Browser") + " · " + L.date, 18, UIKit.Hex("#4f6fa8"), UIKit.Semi);
            UIKit.Label(br, L.head, 30, UIKit.Ink, UIKit.Bold);
            UIKit.Label(br, L.body, 22, UIKit.Ink, UIKit.Regular);
            if (A.Has(L.forumCase))
            {
                VisitRecord r = State.Record(L.forumCase);
                string post = r != null && r.literacy ? L.forumWon : r != null && r.walked ? L.forumWalked : L.forumNeutral;
                RectTransform f = UI.Card(b, UIKit.Hex("#f4efe6"), 20);
                UIKit.Label(f, "UNFILTERED forum · AlexM", 18, UIKit.Claim, UIKit.Bold);
                UIKit.Label(f, post, 22, UIKit.Ink, UIKit.Regular);
            }
            UI.ModalButton("Close the laptop", () =>
            {
                UI.CloseModal();
                if (A.Has(L.clue)) { State.AddClue(L.clue); }
                UseAction(e.evening ?? "laptop", null);
                if (A.Has(L.clueMsg)) RunAfter(3.3f, () => UI.Flash(L.clueMsg));
                Ctl.used.Add("laptop");
            });
        }

        void Board()
        {
            foreach (BoardRule r in A.Of(Run.data.board))
            {
                bool ok = true; foreach (string n in A.Of(r.need)) if (!State.Clue(n)) ok = false;
                if (!ok) continue;
                bool fresh = A.Has(r.clue) && !State.connected.Contains(r.clue);
                Line[] lines = r.lines;
                if (A.Has(r.clue) && !fresh) lines = new[] { new Line { who = "Board", text = "Already connected: " + UIKit.Plain(r.lines.Length > 0 ? r.lines[r.lines.Length - 1].text : "") } };
                Synth.Sfx("page");
                Say(lines, () =>
                {
                    if (fresh) { State.connected.Add(r.clue); State.AddClue(r.clue); UI.Flash(A.Has(r.result) ? r.result : "Clue connected."); Synth.Sfx("chime"); }
                    Tut.Fire("used:board");
                });
                return;
            }
            Say("Elena", "Nothing to connect yet.", () => Tut.Fire("used:board"));
        }

        void Bed()
        {
            if (phase != "evening") { TownEntry e = Entry("bed"); Say(e != null && e.lines != null ? e.lines : new[] { new Line { who = "Elena", text = "Not yet." } }, null); return; }
            if (Run.eveningLeft > 0)
            {
                RectTransform b = UI.Modal("Go to bed?");
                UIKit.Label(b, "You still have " + Run.eveningLeft + " evening action" + (Run.eveningLeft > 1 ? "s" : "") + " left.", 22, UIKit.Ink, UIKit.Regular);
                UI.ModalButton("Sleep", () => { UI.CloseModal(); EndDay(); });
                UI.ModalButton("Not yet", () => UI.CloseModal(), UIKit.Ghost);
                return;
            }
            EndDay();
        }

        // ---------- handbook and menu ----------
        public void OpenHandbook(string page)
        {
            if (Run == null) return;
            List<PageData> pages = Data.PagesFor(Run.data.day, Run.journals);
            BlindData blind = Data.Blind(State.nearest);
            pages.Sort((pa, pb) => Rank(pb, blind) - Rank(pa, blind));
            string cur = page ?? (pages.Count > 0 ? pages[0].id : "checks");
            if (cur != "checks") { if (Desk.v != null) Desk.BookOpened(cur); Tut.Fire("book:" + cur); }
            Synth.Sfx("page");
            RectTransform b = UI.Modal("Handbook", 1240);
            RectTransform row = UI.Row(b, 18); row.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.UpperLeft;
            RectTransform nav = UIKit.Node(row, "Nav"); UIKit.V(nav, 6); UIKit.LE(nav, 330);
            foreach (PageData p in pages)
            {
                string pid = p.id; bool on = pid == cur;
                UIKit.Btn(nav, p.t + (A.Has(p.tag) ? "  · " + p.tag : ""), () => OpenHandbook(pid), new UIKit.Style { bg = on ? UIKit.Teal : UIKit.Hex("#eef3f2"), fg = on ? UIKit.White : UIKit.Ink, size = 18, h = 42, padX = 12 });
            }
            UIKit.Btn(nav, "My checks", () => OpenHandbook("checks"), new UIKit.Style { bg = cur == "checks" ? UIKit.Teal : UIKit.Hex("#f6efe2"), fg = cur == "checks" ? UIKit.White : UIKit.Ink, size = 18, h = 42, padX = 12 });
            RectTransform artContent; ScrollRect sr = UIKit.Scroll(row, out artContent, 12, 6); UIKit.LE(sr, -1, 600, 1);
            if (cur == "checks")
            {
                UIKit.Label(artContent, "My checks", 32, UIKit.Ink, UIKit.Bold);
                List<string> checks = new List<string>(); foreach (VisitRecord r in State.history) if (A.Has(r.check) && r.o != "unseen" && !checks.Contains(r.check)) checks.Add(r.check);
                if (checks.Count == 0) UIKit.Label(artContent, "Your check cards collect here after each visit.", 21, UIKit.Ink2, UIKit.Regular);
                foreach (string c in checks) { RectTransform cc = UI.Card(artContent, UIKit.Hex("#eef6f4")); UIKit.Label(cc, c, 21, UIKit.Ink, UIKit.Regular); }
            }
            else
            {
                PageData P = Data.Page(cur);
                if (P != null)
                {
                    UIKit.Label(artContent, P.t, 32, UIKit.Ink, UIKit.Bold);
                    UI.P(artContent, P.body, 22);
                    if (A.Has(P.src)) UIKit.Label(artContent, "Source: " + P.src, 18, UIKit.Ink2, UIKit.Regular);
                }
                if (Desk.v != null && !Desk.v.done) UIKit.Label(artContent, "During a visit, opening a new page costs 1 minute.", 18, UIKit.Claim, UIKit.Semi);
            }
            UI.ModalButton("Close the Handbook", () => UI.CloseModal());
        }

        int Rank(PageData p, BlindData blind) { return p.id == Run.data.newPage ? 2 : blind != null && p.id == blind.page ? 1 : 0; }

        public void OpenMenu()
        {
            if (phase == "title" || phase == "intake") return;
            RectTransform b = UI.Modal("Paused", 640);
            Button snd = null; snd = UIKit.Btn(b, "Sound: " + (Synth.On ? "on" : "off"), () => { bool on = Synth.Toggle(); UIKit.SetBtnLabel(snd, "Sound: " + (on ? "on" : "off")); }, new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 52 });
            Button tip = null; tip = UIKit.Btn(b, "Tips: " + (State.tips ? "on" : "off"), () => { State.tips = !State.tips; UIKit.SetBtnLabel(tip, "Tips: " + (State.tips ? "on" : "off")); }, new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 52 });
            UIKit.Btn(b, "Controls", Controls, new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 52 });
            if (Run != null) UIKit.Btn(b, "Restart " + Run.data.name, () => { UI.CloseModal(); int d = Run.data.day; RestoreDayStart(); StartDay(d, false); }, new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 52 });
            UIKit.Btn(b, "Main menu", () => { UI.CloseModal(); BackToTitle(); }, new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 52 });
            UIKit.Btn(b, "Quit", Quit, new UIKit.Style { bg = UIKit.Hex("#f6e1dc"), fg = UIKit.Hex("#8a2b1f"), size = 21, h = 52 });
            UI.ModalButton("Resume", () => UI.CloseModal());
        }
        void Controls()
        {
            RectTransform b = UI.Modal("Controls", 760);
            string[] rows = { "WASD / arrows · walk (Shift to run)", "Click the floor · walk there; click a glowing marker · use it", "E or Enter · use the closest thing", "Drag the mouse · turn the camera; wheel · zoom; Q / R · rotate; C · zoom toggle", "Space · Inspect mode at the desk (click a claim, then an item)", "Esc · close a window or pause" };
            foreach (string r in rows) UIKit.Label(b, "• " + r, 21, UIKit.Ink, UIKit.Regular);
            UI.ModalButton("Back", () => OpenMenu());
        }
        GameState dayStartSnapshot;
        void RestoreDayStart() { if (dayStartSnapshot != null) State = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(dayStartSnapshot)); }
        void BackToTitle()
        {
            Desk.Show(false); Tut.Stop(); UI.CloseSheet(); Run = null;
            UI.FadeThrough(() =>
            {
                Ctl.Enter("square", new Vector2Int(9, 6), new SceneOpts { night = false, day = 1 });
                Rig.SetMode(CamMode.Title); Rig.Snap(); Ctl.locked = true;
                Synth.Music("square"); Synth.Rain(0.3f, false);
                Title();
            });
        }

        // ---------- cutscenes ----------
        public void Cutscene(CutsceneData cs, Action then)
        {
            cutActive = true;
            RectTransform L = UI.cut; L.gameObject.SetActive(true); L.SetAsLastSibling(); UIKit.Clear(L);
            Synth.Music(A.Has(cs.music) ? cs.music : "none");
            Guide("G11");
            RectTransform col = UIKit.Node(L, "Col"); UIKit.Place(col, 0.5f, 0.5f, 760, 900, 0, 0);
            VerticalLayoutGroup v = UIKit.V(col, 14, 0, TextAnchor.MiddleCenter); v.childForceExpandWidth = true;
            Text where = UIKit.Label(col, cs.where, 20, UIKit.Hex("#9fb3c8"), UIKit.Semi, TextAnchor.UpperCenter);
            RectTransform stage = UIKit.Node(col, "Stage"); UIKit.V(stage, 12); UIKit.LE(stage, -1, -1, -1, 1);
            Text foot = UIKit.Label(col, "", 22, UIKit.Hex("#f0e6d2"), UIKit.Regular, TextAnchor.UpperCenter);
            RectTransform row = UIKit.Node(col, "Row"); HorizontalLayoutGroup rh = UIKit.H(row, 10); rh.childAlignment = TextAnchor.MiddleCenter;
            int n = 0;
            bool phone = cs.kind == "phone";
            int total = phone ? A.Of(cs.posts).Length : A.Of(cs.bits).Length;
            Button next = null;
            Action draw = null;
            draw = () =>
            {
                UIKit.Clear(stage);
                if (phone)
                {
                    RectTransform ph = UI.Card(stage, UIKit.Hex("#1c242c"), 22);
                    UIKit.Label(ph, "· · ·", 18, UIKit.Hex("#5a6a78"), UIKit.Regular, TextAnchor.UpperCenter);
                    for (int i = 0; i <= n && i < total; i++)
                    {
                        PostData p = cs.posts[i];
                        RectTransform post = UI.Card(ph, Pal.Hex(A.Has(p.tone) ? p.tone : "#c9d8f2"), 16);
                        UIKit.Label(post, "<b>" + p.acc + "</b>   <size=16>" + p.meta + "</size>", 20, UIKit.Ink, UIKit.Regular);
                        UIKit.Label(post, p.text, 23, UIKit.Ink, UIKit.Semi);
                    }
                    foot.text = n >= total - 1 && A.Has(cs.thought) ? "<i>“" + cs.thought + "”</i>" : "";
                }
                else
                {
                    RectTransform win = UI.Card(stage, cs.kind == "kitchen" ? UIKit.Hex("#efe3cf") : UIKit.Hex("#1e2a38"), 22);
                    Color tc = cs.kind == "kitchen" ? UIKit.Ink : UIKit.Hex("#e6eef6");
                    for (int i = 0; i <= n && i < total; i++) UIKit.Label(win, (i == total - 1 && cs.kind == "kitchen" ? "<b>" : "") + cs.bits[i] + (i == total - 1 && cs.kind == "kitchen" ? "</b>" : ""), 22, tc, UIKit.Regular);
                    foot.text = n >= total - 1 && A.Has(cs.note) ? "<i>" + cs.note + "</i>" : "";
                }
                if (next != null) UIKit.SetBtnLabel(next, n < total - 1 ? (phone ? "Swipe" : "Next") : "Continue");
            };
            next = UIKit.Btn(row, phone ? "Swipe" : "Next", () =>
            {
                if (n < total - 1) { n++; Synth.Sfx(phone ? "swipe" : "click"); draw(); }
                else { L.gameObject.SetActive(false); UIKit.Clear(L); cutActive = false; Synth.Music("desk"); then(); }
            }, UIKit.Big, 240);
            Synth.Sfx(phone ? "swipe" : "page");
            draw();
            where.raycastTarget = false;
        }

        // ---------- report, bills, shop, evening ----------
        public void ShowReport()
        {
            phase = "report"; Run.phase = "report";
            Rig.SetMode(CamMode.Drift); TownUI.Show(false);
            Synth.Music("none"); Synth.Rain(0.05f, true);
            int good = 0, stamped = 0; foreach (VisitRecord r in Run.results) { if (r.o == "correct") good++; if (r.o != "unseen" && r.o != "walked") stamped++; }
            Synth.Sfx(good * 2 >= Mathf.Max(1, Run.results.Count) ? "good" : "bad");
            RectTransform s = UI.Sheet(); UI.SheetTransparent(false); UI.SheetPadding(300);
            UIKit.Label(s, "END OF " + Run.data.name.ToUpperInvariant() + " · " + Run.data.weekday.ToUpperInvariant(), 18, UIKit.Teal, UIKit.Bold);
            UIKit.Label(s, Run.data.name + " report", 52, UIKit.Ink, UIKit.Bold);
            bool unseen = false; foreach (VisitRecord r in Run.results) if (r.o == "unseen") unseen = true;
            UIKit.Label(s, "You earned <b>" + UIKit.Money(Run.earned) + "</b> from " + stamped + " stamped visit" + (stamped == 1 ? "" : "s") + ". " + (unseen ? "The clinic closed with patients still waiting." : "The last patient left at " + UIKit.Clock(Run.clock) + "."), 24, UIKit.Ink, UIKit.Regular);
            RectTransform table = UI.Card(s, UIKit.White, 20);
            ReportRow(table, "Patient", "Result", "Trust", "Literacy", "Earned", true);
            foreach (VisitRecord r in Run.results)
            {
                string res = r.o == "correct" ? "<color=#2e8b57>Correct</color>" : r.o == "acceptable" ? "<color=#b07a12>Acceptable</color>" : r.o == "mistreatment" ? "<color=#c0392b>Mistreatment</color>" : r.o == "walked" ? "<color=#c0392b>Walked out</color>" : "<color=#8a8a8a>Unseen</color>";
                string lit = A.Has(r.persona) ? (r.literacy ? r.domainK + " ↑" : "No change") : (r.o == "unseen" ? "—" : "Check card");
                ReportRow(table, r.name, res, r.o == "unseen" ? "—" : r.trust.ToString(), lit, UIKit.Money(r.fee), false);
            }
            ReportRow(table, "Total", "", "", "", UIKit.Money(Run.earned), true);
            bool anyPersona = false; foreach (VisitRecord r in Run.results) if (A.Has(r.persona) && A.Has(r.domainK)) anyPersona = true;
            if (anyPersona)
            {
                UIKit.Label(s, "Persona health literacy", 30, UIKit.Ink, UIKit.Bold);
                foreach (VisitRecord r in Run.results)
                {
                    if (!A.Has(r.persona) || !A.Has(r.domainK)) continue;
                    RectTransform row = UI.Row(s, 14);
                    Text nm = UIKit.Label(row, r.name.Split(' ')[0] + " · " + r.domainK, 20, UIKit.Ink, UIKit.Semi); UIKit.LE(nm, 420);
                    Image bar = UIKit.Panel(row, "Bar", UIKit.Hex("#e4ddd0")); UIKit.LE(bar, 420, 20);
                    Image fill = UIKit.Panel(bar.transform, "Fill", UIKit.Teal); RectTransform fr = fill.rectTransform; fr.anchorMin = Vector2.zero; fr.anchorMax = new Vector2((r.domainFrom + (r.literacy ? 1 : 0)) / 12f, 1); fr.offsetMin = fr.offsetMax = Vector2.zero;
                    if (r.literacy) fill.color = UIKit.Green;
                    UIKit.Label(row, r.domainFrom + (r.literacy ? " → " + (r.domainFrom + 1) : "") + " / 12", 20, UIKit.Ink2, UIKit.Semi);
                }
            }
            UIKit.Label(s, "Check cards", 30, UIKit.Ink, UIKit.Bold);
            foreach (string c in Run.checks) { RectTransform cc = UI.Card(s, UIKit.Hex("#eef6f4")); UIKit.Label(cc, c, 21, UIKit.Ink, UIKit.Regular); }
            UIKit.Btn(s, "Pay tonight’s bills", Ledger, UIKit.Big, 380);
            Guide("G20");
            Tut.Fire("report");
        }
        void ReportRow(Transform t, string a, string b, string c, string d, string e, bool head)
        {
            RectTransform r = UI.Row(t, 12);
            Font f = head ? UIKit.Bold : UIKit.Regular; int sz = head ? 19 : 21; Color col = head ? UIKit.Teal : UIKit.Ink;
            UIKit.LE(UIKit.Label(r, a, sz, col, f), 300); UIKit.LE(UIKit.Label(r, b, sz, col, f), 200); UIKit.LE(UIKit.Label(r, c, sz, col, f), 90);
            UIKit.LE(UIKit.Label(r, d, sz, col, f), 280, -1, 1); UIKit.LE(UIKit.Label(r, e, sz, col, f, TextAnchor.UpperRight), 120);
        }

        void Ledger()
        {
            int total = 0; foreach (LedgerLine l in A.Of(Run.data.bills)) total += l.amount;
            int before = State.savings;
            State.savings = before + Run.earned - total;
            State.negEvenings = State.savings < 0 ? State.negEvenings + 1 : 0;
            Synth.Sfx("coin");
            Tut.Fire("ledger");
            RectTransform b = UI.Modal("The ledger", 760, true);
            foreach (LedgerLine l in A.Of(Run.data.bills)) UI.Pair(b, l.label, "€" + l.amount, 21);
            UI.Pair(b, "Total", "€" + total, 23, UIKit.Bold);
            UI.Rule(b);
            UIKit.Label(b, "Savings: " + UIKit.Money(before) + " + " + UIKit.Money(Run.earned) + " − €" + total + " = <b>" + UIKit.Money(State.savings) + "</b>" + (State.savings < 0 ? ". In debt: two evenings below zero means eviction." : "."), 22, UIKit.Ink, UIKit.Regular);
            if (State.negEvenings >= 2) { UI.ModalButton("…", () => { UI.CloseModal(); Evicted(); }); return; }
            if (Run.data.shop) UI.ModalButton("Visit the shop", () => { UI.CloseModal(); Shop(); });
            else
            {
                UI.ModalButton("Small comforts (shop)", () => { UI.CloseModal(); Shop(); }, UIKit.Ghost);
                UI.ModalButton("Walk out into the evening", () => { UI.CloseModal(); StartEvening(); });
            }
        }

        void Shop()
        {
            RectTransform b = UI.Modal("Small comforts", 820, true);
            UIKit.Label(b, "Savings: <b>" + UIKit.Money(State.savings) + "</b>. With three comforts at home, Elena wakes up rested (+1 Focus). Or save the money.", 21, UIKit.Ink, UIKit.Regular);
            foreach (UpgradeData u in A.Of(Data.common.upgrades))
            {
                bool own = State.upgrades.Contains(u.id), can = !own && State.savings >= u.price;
                RectTransform row = UI.Row(b, 14);
                Text tx = UIKit.Label(row, "<b>" + u.label + "</b>\n<size=18>" + u.desc + "</size>", 21, UIKit.Ink, UIKit.Regular); UIKit.LE(tx, -1, -1, 1);
                UpgradeData uu = u;
                Button bb = UIKit.Btn(row, own ? "Bought" : "Buy · €" + u.price, () => { State.savings -= uu.price; State.upgrades.Add(uu.id); Synth.Sfx("coin"); UI.Flash("Bought: " + uu.label); Shop(); }, own ? UIKit.Ghost : UIKit.Primary, 150);
                bb.interactable = can;
            }
            UI.ModalButton("Done", () => { UI.CloseModal(); Tut.Fire("shop"); StartEvening(); });
        }

        void StartEvening()
        {
            UI.CloseSheet();
            phase = "evening"; Run.phase = "evening";
            Ctl.used.Clear();
            EnterScene("square", new Vector2Int(9, 5), () =>
            {
                Synth.Rain(0.3f, false);
                RunAfter(0.4f, () => Guide("G21"));
                RunAfter(0.9f, () => UI.Flash("Evening actions wait at home and at the care home."));
            });
        }

        void Evicted()
        {
            phase = "end";
            RectTransform s = UI.Sheet(); UI.SheetTransparent(false); UI.SheetPadding(360);
            UIKit.Label(s, "Evicted", 64, UIKit.Red, UIKit.Bold);
            UIKit.Label(s, "Two evenings in debt. Signora Bruna is kind, but the rent is the rent. Elena packs her journals and Fibo into a taxi.", 24, UIKit.Ink, UIKit.Regular);
            UIKit.Label(s, "Correct handling and satisfied patients pay; mistakes and unnecessary tests cost. Try the day again.", 22, UIKit.Ink2, UIKit.Regular);
            UIKit.Btn(s, "Restart " + Run.data.name, () => { int d = Run.data.day; RestoreDayStart(); StartDay(d, false); }, UIKit.Big, 360);
            UIKit.Btn(s, "Main menu", BackToTitle, UIKit.Ghost, 260);
        }

        void EndDay()
        {
            phase = "end"; Run.phase = "end"; Tut.Fire("bed");
            Rig.SetMode(CamMode.Drift); TownUI.Show(false);
            Synth.Music("flat"); Synth.Rain(0.06f, true);
            bool rested = Run.rested || State.Cozy >= 3;
            State.restedNext = Run.rested; State.journalsNext = Run.journals; State.moodNext = Run.mood;
            int next = Run.data.day + 1;
            bool more = Data.Day(next) != null;
            BlindData B = Data.Blind(State.nearest);
            RectTransform s = UI.Sheet(); UI.SheetTransparent(false); UI.SheetPadding(320);
            UIKit.Label(s, Run.data.weekday.ToUpperInvariant() + " NIGHT", 18, UIKit.Teal, UIKit.Bold);
            UIKit.Label(s, "End of " + Run.data.name, 52, UIKit.Ink, UIKit.Bold);
            UIKit.Label(s, "Elena falls asleep to the rain. Fibo takes the warm side of the pillow.", 24, UIKit.Ink, UIKit.Regular);
            RectTransform stats = UI.Row(s, 16);
            int raised = 0; foreach (VisitRecord r in Run.results) if (r.literacy) raised++;
            Stat(stats, UIKit.Money(State.savings), "savings");
            Stat(stats, (rested ? 4 : 3).ToString(), "Focus tomorrow" + (rested ? " (rested)" : ""));
            Stat(stats, raised.ToString(), "persona skills raised");
            Stat(stats, State.spotted.Count.ToString(), "claims spotted in town");
            if (B != null && Run.data.day >= 1)
            {
                RectTransform bc = UI.Card(s, UIKit.Hex("#fff3dc"), 22);
                UI.Kicker(bc, "Your blind spot", UIKit.Claim);
                UIKit.Label(bc, B.t, 32, UIKit.Ink, UIKit.Bold);
                UIKit.Label(bc, B.b, 22, UIKit.Ink, UIKit.Regular);
                UIKit.Label(bc, "From your intake answers, closest to " + B.who + ". In the full game the same questions run again after Day 7.", 18, UIKit.Ink2, UIKit.Regular);
            }
            List<string> cl = new List<string>(); foreach (string c in State.clues) cl.Add(ClueName(c));
            UIKit.Label(s, "<b>Clue board:</b> " + (cl.Count > 0 ? string.Join(" · ", cl.ToArray()) : "nothing yet"), 21, UIKit.Ink, UIKit.Regular);
            PaperData tm = Run.data.tomorrow;
            if (tm != null && A.Has(tm.head))
            {
                RectTransform tc = UI.Card(s, UIKit.Hex("#f2ede2"), 24);
                UIKit.Label(tc, tm.mast, 20, UIKit.Ink2, UIKit.Semi);
                UIKit.Label(tc, tm.head, 30, UIKit.Ink, UIKit.Bold);
                UIKit.Label(tc, tm.body, 21, UIKit.Ink, UIKit.Regular);
            }
            if (more)
            {
                State.day = next; SaveSystem.Save(State);
                UIKit.Btn(s, "Sleep until " + Data.Day(next).weekday + " · " + Data.Day(next).name, () => StartDay(next, false), UIKit.Big, 460);
            }
            else
            {
                UIKit.Label(s, A.Has(Run.data.teaser) ? Run.data.teaser : "The next days are coming.", 22, UIKit.Teal, UIKit.Semi);
                UIKit.Label(s, "This build covers Day 0 (tutorial) to Day 5 of Second Opinion.", 20, UIKit.Ink2, UIKit.Regular);
                UIKit.Btn(s, "Main menu", BackToTitle, UIKit.Big, 360);
            }
        }
        void Stat(Transform row, string big, string small)
        {
            RectTransform c = UI.Card(row, UIKit.White, 18); UIKit.LE(c, 260);
            UIKit.Label(c, big, 38, UIKit.Teal, UIKit.Bold); UIKit.Label(c, small, 18, UIKit.Ink2, UIKit.Semi);
        }
        static string ClueName(string c)
        {
            switch (c)
            {
                case "photo": return "Livia's photo";
                case "board0": return "first pin: Livia";
                case "pen": return "a Veridane pen";
                case "poster": return "the Panacea poster";
                case "fair": return "Veridane sponsored the fair where Livia vanished";
                case "veridane1": return "red string: Veridane";
                case "card": return "Marco's card";
                case "samples": return "SOLÉA samples from Veridane";
                case "vghp": return "VG Health Partners, Lugano";
                case "vg_question": return "why would pharma give away detox tea?";
                case "tablet": return "Panacea on Nonna's tablet";
                default: return c;
            }
        }

        // ---------- HUD ----------
        static readonly Dictionary<string, string> GOAL = new Dictionary<string, string> { { "flat", "Go out to the square" }, { "square", "Walk to the clinic" }, { "clinic", "Sit at your desk" }, { "pharmacy", "Back to the square, then the clinic" }, { "care", "Back to the square" } };
        static readonly Dictionary<string, string> GOALID = new Dictionary<string, string> { { "flat", "door:out" }, { "square", "door:clinic" }, { "clinic", "chair" }, { "pharmacy", "door:out" }, { "care", "door:out" } };
        string GoalId()
        {
            SceneDef sc = Ctl.Scene; if (sc == null || Run == null) return null;
            if (Tut.Active) return Tut.Objective(sc);
            if (phase == "town" && !Run.shiftStarted) { string g; return GOALID.TryGetValue(sc.name, out g) ? g : null; }
            if (phase == "evening" && Run.eveningLeft <= 0) return sc.name == "flat" ? "bed" : (sc.name == "square" ? "door:flat" : "door:out");
            return null;
        }
        public void RefreshHud()
        {
            SceneDef sc = Ctl.Scene; if (sc == null || Run == null) return;
            string time = Run.data.weekday + " " + (phase == "evening" ? "evening" : UIKit.Clock(Run.clock - (Run.shiftStarted ? 0 : 10))) + " · rain";
            string goal = "";
            if (Tut.Active && Tut.Step != null && A.Has(Tut.Step.objective)) { Inter gi = sc.Find(Tut.Objective(sc) ?? ""); goal = gi != null ? gi.label : ""; }
            else if (phase == "town" && !Run.shiftStarted) { string g; goal = GOAL.TryGetValue(sc.name, out g) ? g : ""; }
            else if (phase == "evening") goal = Run.eveningLeft > 0 ? "Evening: go home, or visit Nonna at the care home" : "Go home to bed";
            TownUI.SetHud(sc.title, time, goal);
            TownUI.SetMoney("Savings " + UIKit.Money(State.savings), State.spotted.Count > 0 ? "Spotted claims: " + State.spotted.Count : "", phase == "evening" ? "Evening actions left: " + Run.eveningLeft : "");
        }

        RectTransform HighlightRect(string key)
        {
            if (!A.Has(key)) return null;
            if (key == "outcome") return UI.ModalOpen ? UI.ModalCard : null;
            if (Desk.Open) { RectTransform r; if (Desk.hl.TryGetValue(key, out r) && r != null) return r; return null; }
            if (key == "hud") return TownUI.hudRect;
            if (key == "book") return TownUI.bookBtn;
            return null;
        }

        // ---------- frame ----------
        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f); t += dt;
            if (UI == null) return;
            UI.Tick(); Desk.Tick();
            if (InputBridge.Down(KeyCode.Escape))
            {
                if (UI.ModalOpen && !UI.ModalSticky) UI.CloseModal();
                else if (!UI.ModalOpen && !TownUI.Talking && !cutActive && (phase == "town" || phase == "evening" || phase == "shift")) OpenMenu();
            }
            if (TownUI.Talking && Time.frameCount > sayFrame + 1 && InputBridge.AnyDown(KeyCode.Space, KeyCode.E, KeyCode.Return, KeyCode.KeypadEnter)) TownUI.Next();
            bool townPhase = phase == "town" || phase == "evening";
            Ctl.locked = !townPhase || TownUI.Talking || UI.ModalOpen || UI.SheetOpen || UI.Fading || cutActive || Ctl.deskActive;
            Ctl.Tick(dt, t, townPhase);
            if (Desk.Open)
            {
                Rig.deskGap = Desk.Gap();
                Vector2 m = InputBridge.Mouse;
                Rig.mx = Mathf.Clamp(m.x / Mathf.Max(1, Screen.width) * 2f - 1f, -1, 1);
                Rig.my = Mathf.Clamp(1f - m.y / Mathf.Max(1, Screen.height) * 2f, -1, 1);
            }
            Rig.Update(dt, Ctl.Scene, Ctl.me, Ctl.Velocity, t);
            if (Ctl.view != null) { Ctl.view.FollowRain(Rig.at); Ctl.view.UpdateProps(t, Run != null ? Run.clock : 510); }
            string goalId = townPhase ? GoalId() : null;
            Inter goalI = goalId != null && Ctl.Scene != null ? Ctl.Scene.Find(goalId) : null;
            if (goalI != null && !Ctl.Active(goalI)) goalI = null;
            Ctl.ShowGoalGlow(townPhase && !Ctl.locked ? goalI : null, t);
            TownUI.UpdateWorld(cam, Ctl.Scene, townPhase && !Ctl.deskActive && !UI.SheetOpen, Ctl.Active, Ctl.near, Ctl.hover, goalId, Ctl.locked, t);
            UI.Highlight(Tut.Active ? HighlightRect(Tut.Highlight) : null);
            hudT -= dt; if (hudT <= 0) { hudT = 0.25f; if (townPhase) RefreshHud(); }
            if (phase == "intro" && Run != null && dayStartSnapshot == null) dayStartSnapshot = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(State));
            if (phase != "intro" && phase != "town" && phase != "shift" && phase != "report" && phase != "evening") dayStartSnapshot = phase == "end" ? null : dayStartSnapshot;
        }
    }
}
