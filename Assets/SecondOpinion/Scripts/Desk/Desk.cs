// Second Opinion - the consult desk: call patients in, ask, examine, link claims to evidence,
// explain in a way each person can take in, then stamp a decision and get paid (port of game.js).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SecondOpinion
{
    public class Desk
    {
        Game G { get { return Game.I; } }
        public Visit v;
        public Canvas canvas;
        RectTransform root, top, left, right, bottom, logContent, itemsContent, actContent;
        ScrollRect logScroll, itemsScroll, actScroll;
        Text dayT, clockT, focusT, earnedT, queueT, ptName, ptMeta, ptSkill, trustVal, avatarT, inspectHint, flashT;
        Image avatar, trustFill; RectTransform trustBox, trustBar;
        RectTransform bubble; Text bubbleWho, bubbleText;
        static readonly Color DeskPaper = new Color(0.965f, 0.94f, 0.894f, 0.97f);
        // layout (reference pixels at 1920x1080): side panels, the actions strip and the speech bubble
        const float LeftW = 480f, RightW = 440f, ActH = 340f, TopH = 100f, BubbleH = 118f;
        float flashUntil, inspectSince, glowUntil;
        readonly HashSet<string> glowIds = new HashSet<string>();
        readonly List<KeyValuePair<string, Button>> claimPills = new List<KeyValuePair<string, Button>>();
        public readonly Dictionary<string, RectTransform> hl = new Dictionary<string, RectTransform>();
        static readonly Dictionary<string, int> TRUSTD = new Dictionary<string, int> { { "best", 15 }, { "good", 8 }, { "neutral", 0 }, { "poor", -8 }, { "bad", -15 } };
        int portalStep; bool[] boxes;
        bool idleTipShown;

        public bool Open { get { return root != null && root.gameObject.activeSelf; } }
        DayRun R { get { return G.Run; } }

        // ---------- UI ----------
        public void Build()
        {
            canvas = UIKit.MakeCanvas("DeskUI", 12);
            root = canvas.GetComponent<RectTransform>();
            // top bar
            Image tb = UIKit.Panel(root, "Top", UIKit.Glass); top = tb.rectTransform;
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1); top.offsetMin = new Vector2(20, -86); top.offsetMax = new Vector2(-20, -16);
            HorizontalLayoutGroup th = UIKit.H(tb, 26, 14); th.childAlignment = TextAnchor.MiddleLeft;
            dayT = UIKit.Label(top, "", 21, UIKit.Hex("#bcd6d2"), UIKit.Semi); UIKit.LE(dayT, 340);
            clockT = UIKit.Label(top, "08:30", 38, UIKit.White, UIKit.Bold, TextAnchor.MiddleCenter); UIKit.LE(clockT, 130);
            focusT = UIKit.Label(top, "", 22, UIKit.Cream, UIKit.Semi); UIKit.LE(focusT, 190);
            earnedT = UIKit.Label(top, "", 24, UIKit.Hex("#ffd28a"), UIKit.Bold); UIKit.LE(earnedT, 170);
            queueT = UIKit.Label(top, "", 21, UIKit.White, UIKit.Regular); UIKit.LE(queueT, -1, -1, 1);
            UIKit.Style small = new UIKit.Style { bg = new Color(1, 1, 1, 0.14f), fg = UIKit.White, size = 19, h = 44, padX = 14 };
            hl["book"] = UIKit.Btn(top, "Handbook", () => G.OpenHandbook(null), small).GetComponent<RectTransform>();
            UIKit.Btn(top, "Menu", () => G.OpenMenu(), small);
            hl["hud"] = top;
            // left: patient + notes
            Image lp = UIKit.Panel(root, "Left", DeskPaper); left = lp.rectTransform;
            left.anchorMin = new Vector2(0, 0); left.anchorMax = new Vector2(0, 1); left.pivot = new Vector2(0, 0.5f); left.offsetMin = new Vector2(20, 20); left.offsetMax = new Vector2(20 + LeftW, -TopH);
            VerticalLayoutGroup lv = UIKit.V(lp, 10, 18); lv.childForceExpandHeight = false;
            RectTransform head = UIKit.Node(left, "Patient"); HorizontalLayoutGroup hh = UIKit.H(head, 14); hh.childAlignment = TextAnchor.MiddleLeft;
            avatar = UIKit.Panel(head, "Avatar", UIKit.Teal); avatar.sprite = UIKit.Circle; UIKit.LE(avatar, 72, 72);
            avatarT = UIKit.Label(avatar.transform, "", 26, UIKit.White, UIKit.Bold, TextAnchor.MiddleCenter); UIKit.Stretch(avatarT.rectTransform);
            RectTransform hcol = UIKit.Node(head, "Col"); UIKit.V(hcol, 2); UIKit.LE(hcol, -1, -1, 1);
            ptName = UIKit.Label(hcol, "", 27, UIKit.Ink, UIKit.Bold);
            ptMeta = UIKit.Label(hcol, "", 19, UIKit.Ink2, UIKit.Regular);
            ptSkill = UIKit.Label(left, "", 19, UIKit.Teal, UIKit.Semi);
            trustBox = UIKit.Node(left, "Trust"); HorizontalLayoutGroup trh = UIKit.H(trustBox, 10); trh.childAlignment = TextAnchor.MiddleLeft; UIKit.LE(trustBox, -1, 30);
            Text tl = UIKit.Label(trustBox, "Trust", 19, UIKit.Ink2, UIKit.Semi); UIKit.LE(tl, 60);
            Image tbg = UIKit.Panel(trustBox, "Bar", UIKit.Hex("#e4ddd0")); UIKit.LE(tbg, -1, 18, 1); trustBar = tbg.rectTransform;
            trustFill = UIKit.Panel(tbg.transform, "Fill", UIKit.Teal); RectTransform tf = trustFill.rectTransform; tf.anchorMin = Vector2.zero; tf.anchorMax = new Vector2(0.5f, 1); tf.offsetMin = tf.offsetMax = Vector2.zero;
            trustVal = UIKit.Label(trustBox, "50", 19, UIKit.Ink, UIKit.Bold, TextAnchor.MiddleRight); UIKit.LE(trustVal, 44);
            hl["trust"] = trustBox;
            G.UI.Rule(left);
            Text nh = UIKit.Label(left, "NOTES", 17, UIKit.Teal, UIKit.Bold);
            logScroll = UIKit.Scroll(left, out logContent, 12, 4); UIKit.LE(logScroll, -1, -1, -1, 1);
            nh.raycastTarget = false;
            // right: items on the desk
            Image rp = UIKit.Panel(root, "Right", DeskPaper); right = rp.rectTransform;
            right.anchorMin = new Vector2(1, 0); right.anchorMax = new Vector2(1, 1); right.pivot = new Vector2(1, 0.5f); right.offsetMin = new Vector2(-20 - RightW, 20); right.offsetMax = new Vector2(-20, -TopH);
            VerticalLayoutGroup rv = UIKit.V(rp, 10, 18); rv.childForceExpandHeight = false;
            UIKit.Label(right, "ON THE DESK", 17, UIKit.Teal, UIKit.Bold);
            inspectHint = UIKit.Label(right, "", 19, UIKit.Claim, UIKit.Semi);
            itemsScroll = UIKit.Scroll(right, out itemsContent, 12, 2); UIKit.LE(itemsScroll, -1, -1, -1, 1);
            // bottom: actions
            Image bp = UIKit.Panel(root, "Actions", DeskPaper); bottom = bp.rectTransform;
            bottom.anchorMin = new Vector2(0, 0); bottom.anchorMax = new Vector2(1, 0); bottom.pivot = new Vector2(0.5f, 0); bottom.offsetMin = new Vector2(40 + LeftW, 20); bottom.offsetMax = new Vector2(-40 - RightW, 20 + ActH);
            actScroll = UIKit.Scroll(bottom, out actContent, 10, 16); UIKit.Stretch(actScroll.GetComponent<RectTransform>());
            flashT = UIKit.Label(root, "", 23, UIKit.White, UIKit.Semi, TextAnchor.MiddleCenter);
            RectTransform fr = flashT.rectTransform; fr.anchorMin = new Vector2(0, 0); fr.anchorMax = new Vector2(1, 0); fr.pivot = new Vector2(0.5f, 0); fr.offsetMin = new Vector2(40 + LeftW, 30 + ActH); fr.offsetMax = new Vector2(-40 - RightW, 80 + ActH);
            Outline o = flashT.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, 0.85f); o.effectDistance = new Vector2(2, -2);
            // the patient's latest words and mood, above their head in the 3D view
            Image bub = UIKit.Panel(root, "Bubble", new Color(0.08f, 0.12f, 0.15f, 0.86f)); bubble = bub.rectTransform;
            bubble.anchorMin = new Vector2(0, 1); bubble.anchorMax = new Vector2(1, 1); bubble.pivot = new Vector2(0.5f, 1);
            bubble.offsetMin = new Vector2(60 + LeftW, -TopH - 8 - BubbleH); bubble.offsetMax = new Vector2(-60 - RightW, -TopH - 8);
            VerticalLayoutGroup bv2 = UIKit.V(bub, 4, 16); bv2.childForceExpandHeight = false;
            bubbleWho = UIKit.Label(bubble, "", 18, UIKit.Amber, UIKit.Bold);
            bubbleText = UIKit.Label(bubble, "", 22, UIKit.White, UIKit.Regular);
            bubble.gameObject.SetActive(false);
            root.gameObject.SetActive(false);
        }

        /// <summary>Screen-pixel rectangle the 3D view keeps free between the panels.</summary>
        public Rect Gap()
        {
            float s = canvas.scaleFactor > 0 ? canvas.scaleFactor : 1f;
            float x0 = (40 + LeftW) * s, x1 = Screen.width - (40 + RightW) * s, y0 = (90 + ActH) * s, y1 = Screen.height - (TopH + 16 + BubbleH) * s;
            if (x1 - x0 < 120) { x0 = 0; x1 = Screen.width; }
            return new Rect(x0, y0, Mathf.Max(1, x1 - x0), Mathf.Max(1, y1 - y0));
        }

        public void Show(bool on) { root.gameObject.SetActive(on); if (!on && bubble != null) bubble.gameObject.SetActive(false); }

        static readonly Dictionary<string, string> FEEL = new Dictionary<string, string> {
            { "calm", "calm" }, { "anxious", "worried" }, { "defensive", "defensive" }, { "annoyed", "annoyed" }, { "relieved", "relieved" }, { "curious", "curious" } };
        static readonly Dictionary<string, string> FEELC = new Dictionary<string, string> {
            { "calm", "#bcd6d2" }, { "anxious", "#ffcf7a" }, { "defensive", "#ffb08a" }, { "annoyed", "#ff9a8a" }, { "relieved", "#9fe0b0" }, { "curious", "#a9c8ff" } };
        /// <summary>The speech bubble over the 3D view: what the patient just said, and how they feel.</summary>
        void Bubble(string text, string emo)
        {
            if (bubble == null) return;
            if (!A.Has(text)) { bubble.gameObject.SetActive(false); return; }
            string plain = UIKit.Plain(text);
            if (plain.Length > 170) { int cut = plain.LastIndexOf(' ', 165); plain = plain.Substring(0, cut > 60 ? cut : 165) + "…"; }
            string name = v != null ? v.c.name.Split(' ')[0] : "";
            string f, fc;
            if (A.Has(emo) && FEEL.TryGetValue(emo, out f)) { FEELC.TryGetValue(emo, out fc); bubbleWho.text = name + "  <color=" + fc + ">· " + f + "</color>"; }
            else bubbleWho.text = name;
            bubbleText.text = A.Has(emo) ? "“" + plain + "”" : "<i>" + plain + "</i>";
            bubble.gameObject.SetActive(true);
        }

        public void Tick()
        {
            if (!Open) return;
            if (flashT.gameObject.activeSelf && Time.unscaledTime > flashUntil) flashT.gameObject.SetActive(false);
            if (glowIds.Count > 0 && Time.unscaledTime > glowUntil) { glowIds.Clear(); RenderItems(); RestyleClaims(); }
            if (v != null && v.inspect && !idleTipShown && v.linked.Count == 0 && Time.unscaledTime - inspectSince > 30f) { idleTipShown = true; Hook("inspectIdle"); }
            if (v != null && !v.done && !G.UI.ModalOpen && InputBridge.Down(KeyCode.Space) && !G.Town.Talking()) ToggleInspect();
        }

        void Flash(string msg) { flashT.text = msg; flashT.gameObject.SetActive(true); flashUntil = Time.unscaledTime + 2.8f; Synth.Sfx("wrong"); }

        // ---------- shift ----------
        public void StartShift()
        {
            R.phase = "shift"; R.shiftStarted = true;
            G.Town.Ctl.DeskBegin();
            G.Rig.SetMode(CamMode.Desk);
            Show(true); G.TownUI.Show(false);
            Synth.Music("desk"); Synth.Rain(Weather.Rain ? 0.04f : 0f, true);
            v = null; UIKit.Clear(logContent); claimPills.Clear();
            Sys(UIKit.Clock(R.clock) + " · The clinic opens. " + R.Total + " patient" + (R.Total == 1 ? "" : "s") + " wait outside.");
            RenderAll();
            G.Guide("G4"); G.Guide("G5");
            G.Tut.Fire("desk");
        }

        void RenderAll() { RenderHud(); RenderPatient(); RenderItems(); RenderActions(); }

        void RenderHud()
        {
            DayData d = R.data;
            dayT.text = d.name + " · " + d.weekday + "\n<size=17>" + d.title + "</size>";
            clockT.text = UIKit.Clock(R.clock); clockT.color = R.clock >= R.close && !G.IsTutorialDay ? UIKit.Hex("#ff9a8a") : UIKit.White;
            if (v != null && v.c.limit > 0 && !v.arriving && !v.done)
            {
                // a timed emergency: the clock becomes a countdown
                int left = v.c.limit - (R.clock - v.start);
                clockT.text = Mathf.Max(0, left) + " min left"; clockT.color = left <= 5 ? UIKit.Hex("#ff6b5a") : UIKit.Amber;
            }
            int maxF = Mathf.Max(3, R.focus);
            focusT.text = "Focus " + R.focus + " / " + maxF;
            earnedT.text = "Earned " + UIKit.Money(R.earned);
            queueT.text = v != null ? "Patient " + (R.queue + 1) + " of " + R.Total : (R.queue < R.Total ? "Next: patient " + (R.queue + 1) + " of " + R.Total : "All patients seen");
            Synth.Layers(!G.IsTutorialDay && R.clock >= R.close - 30, !G.IsTutorialDay && R.clock >= R.close - 15);
        }

        void RenderPatient()
        {
            if (v == null)
            {
                if (bubble != null) bubble.gameObject.SetActive(false);
                bool more = R.queue < R.Total;
                CaseData nx = more ? NextCase() : null;
                avatar.color = more ? UIKit.Hex("#9aa8a6") : UIKit.Teal; avatarT.text = more ? Initials(nx.name) : "OK";
                ptName.text = more ? "Waiting room" : "Day done";
                ptMeta.text = more ? (R.Total - R.queue) + " still waiting · next: " + nx.name : "";
                ptSkill.text = ""; trustBox.gameObject.SetActive(false);
                return;
            }
            CaseData c = v.c;
            avatar.color = Pal.Hex(Looks.Get(c.who).top); avatarT.text = Initials(c.name);
            ptName.text = c.name; ptMeta.text = c.age + " · " + c.job + (A.Has(c.persona) ? " · persona" : "");
            ptSkill.text = A.Has(c.skill) && c.skill.StartsWith("Everyday") ? c.skill : "Skill: " + c.skill; trustBox.gameObject.SetActive(true); RenderTrust();
        }
        static string Initials(string n) { string s = ""; foreach (string w in n.Split(' ')) if (w.Length > 0) s += w[0]; return s; }
        void RenderTrust()
        {
            int t = Mathf.Clamp(v.trust, 0, 100);
            trustFill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.02f, t / 100f), 1);
            trustFill.color = t >= 70 ? UIKit.Green : t < 30 ? UIKit.Red : UIKit.Amber;
            trustVal.text = t.ToString();
        }
        void Trust(int d) { if (v == null) return; v.trust = Mathf.Clamp(v.trust + d, 0, 100); RenderTrust(); }

        CaseData NextCase() { return G.Data.Case(R.data, R.data.queue[R.queue]); }
        /// <summary>Index of the first emergency still in the queue (a case with a time limit), or -1.</summary>
        int UrgentIndex()
        {
            for (int i = R.queue; i < R.Total; i++) { CaseData c = G.Data.Case(R.data, R.data.queue[i]); if (c != null && c.limit > 0) return i; }
            return -1;
        }
        /// <summary>After closing time, the patients before an emergency go home unseen; the emergency is still seen.</summary>
        void SkipTo(int idx)
        {
            for (int i = R.queue; i < idx; i++)
            {
                CaseData c = G.Data.Case(R.data, R.data.queue[i]); if (c == null) continue;
                VisitRecord r = new VisitRecord { day = R.data.day, id = c.id, name = c.name, persona = c.persona, o = "unseen", why = "Went home unseen.", fee = 0, check = c.check };
                if (c.domain != null && A.Has(c.domain.k)) { r.domainK = c.domain.k; r.domainFrom = c.domain.from; }
                R.results.Add(r); G.State.history.Add(r);
                Character p = G.Town.Ctl.Patient(c.who); if (p != null) G.Town.Ctl.WalkOut(p, false);
            }
            if (idx > R.queue) Sys(UIKit.Clock(R.clock) + " · Closing time: the others go home. One more patient is on her way.");
            R.queue = idx;
        }

        // ---------- the notes ----------
        void Sys(string text)
        {
            UIKit.Parsed p = UIKit.Parse(text);
            Text t = UIKit.Label(logContent, "<i>" + p.text + "</i>", 19, UIKit.Ink2, UIKit.Regular);
            if (p.terms.Count > 0) G.UI.TermPills(logContent, p.terms);
            ScrollDown(); t.raycastTarget = false;
        }
        void Log(bool elena, string text, string emo = null)
        {
            string who = elena ? "Elena" : v.c.name.Split(' ')[0];
            UIKit.Parsed p = UIKit.Parse(text, v != null ? v.sel : null, v != null ? v.linked : null);
            RectTransform box = UIKit.Node(logContent, "Line"); UIKit.V(box, 4);
            Text t = UIKit.Label(box, "<b><color=" + (elena ? "#2a7f7a" : "#7a3e2c") + ">" + who + "</color></b>   " + p.text, 21, UIKit.Ink, UIKit.Regular);
            t.raycastTarget = false;
            if (p.claims.Count > 0 || p.terms.Count > 0)
            {
                RectTransform row = UIKit.Node(box, "Pills"); UIKit.Flow(row, 6, 6);
                foreach (KeyValuePair<string, string> kv in p.claims) ClaimPill(row, kv.Key, kv.Value);
                foreach (KeyValuePair<string, string> kv in p.terms) G.UI.TermPill(row, kv.Key, kv.Value);
            }
            ScrollDown();
            if (!elena && v != null) { if (A.Has(emo)) { v.emo = emo; G.Town.Ctl.Emote(v.c.who, emo); } G.Town.Ctl.SpeakPatient(v.c.who); Bubble(text, A.Has(emo) ? emo : v.emo); }
            if (elena) G.Town.Ctl.SpeakElena();
        }
        void ClaimPill(Transform row, string id, string label)
        {
            Button b = UIKit.Btn(row, "“" + label + "”", null, new UIKit.Style { bg = UIKit.Hex("#fbe9dc"), fg = UIKit.Claim, size = 18, h = 34, padX = 10 });
            string cid = id;
            b.onClick.AddListener(() => SelectClaim(cid));
            claimPills.Add(new KeyValuePair<string, Button>(id, b));
            hl["claim:" + id] = b.GetComponent<RectTransform>();
            RestyleClaims();
        }
        void RestyleClaims()
        {
            foreach (KeyValuePair<string, Button> kv in claimPills)
            {
                if (kv.Value == null) continue;
                Image im = kv.Value.GetComponent<Image>(); Text t = UIKit.BtnText(kv.Value);
                bool linked = v != null && v.linked.Contains(kv.Key), sel = v != null && v.sel == kv.Key, glow = glowIds.Contains(kv.Key);
                im.color = linked ? UIKit.Hex("#e2e2e2") : sel ? UIKit.Amber : glow ? UIKit.Hex("#ffe08a") : (v != null && v.inspect ? UIKit.Hex("#f8d4bd") : UIKit.Hex("#fbe9dc"));
                t.color = linked ? UIKit.Hex("#7a7a7a") : sel ? UIKit.Ink : UIKit.Claim;
                kv.Value.interactable = v != null && !v.done && !linked;
            }
        }
        void ScrollDown()
        {
            Canvas.ForceUpdateCanvases();
            if (logScroll != null) logScroll.verticalNormalizedPosition = 0f;
        }

        // ---------- items ----------
        void AddItem(string id, bool open)
        {
            if (v.items.Contains(id)) return;
            v.items.Add(id); if (open) v.examined.Add(id);
            RenderItems();
        }
        ItemData Item(string id) { foreach (ItemData i in A.Of(v.c.items)) if (i.id == id) return i; return null; }
        void RenderItems()
        {
            UIKit.Clear(itemsContent);
            foreach (string k in new List<string>(hl.Keys)) if (k.StartsWith("item:")) hl.Remove(k);
            if (v == null || v.items.Count == 0)
            {
                UIKit.Label(itemsContent, v == null ? "Items appear here as you ask and examine." : "Nothing on the desk yet. Ask a question or examine.", 19, UIKit.Ink2, UIKit.Regular);
                inspectHint.text = "";
                return;
            }
            inspectHint.text = v.inspect ? (v.sel == null ? "Inspect: click a claim in the notes, then an item." : "Now click the item that contradicts it.") : "";
            foreach (string id in v.items)
            {
                ItemData it = Item(id); if (it == null) continue;
                bool open = v.examined.Contains(id), linked = v.linkedItems.Contains(id), glow = glowIds.Contains(id);
                Color bg = linked ? UIKit.Hex("#eef6ef") : glow ? UIKit.Hex("#fff1c4") : (v.inspect && v.sel != null ? UIKit.Hex("#fdf0e4") : UIKit.White);
                Image card = UIKit.Panel(itemsContent, "Item", bg); UIKit.V(card, 6, 16);
                Button b = card.gameObject.AddComponent<Button>(); string iid = id;
                b.onClick.AddListener(() => ClickItem(iid));
                ColorBlock cb = b.colors; cb.highlightedColor = new Color(0.96f, 0.96f, 0.93f); b.colors = cb;
                UIKit.Parsed tp = UIKit.Parse(it.t);
                UIKit.Label(card.transform, "<b>" + tp.text + "</b>" + (open ? "" : "   <size=16><color=#8a8f8a>examine · 1 min</color></size>"), 21, UIKit.Ink, UIKit.Semi);
                if (open)
                {
                    string body = v.over.ContainsKey(id) ? v.over[id] : it.b;
                    UIKit.Parsed bp = UIKit.Parse(body);
                    UIKit.Label(card.transform, bp.text, 20, UIKit.Ink, UIKit.Regular);
                    List<KeyValuePair<string, string>> terms = new List<KeyValuePair<string, string>>(tp.terms); terms.AddRange(bp.terms);
                    if (terms.Count > 0) G.UI.TermPills(card.transform, terms);
                }
                if (linked) UIKit.Label(card.transform, "DISCREPANCY", 18, UIKit.Red, UIKit.Bold);
                hl["item:" + id] = card.rectTransform;
            }
        }

        // ---------- actions ----------
        RectTransform Row(string label)
        {
            RectTransform r = UIKit.Node(actContent, "Row"); HorizontalLayoutGroup h = UIKit.H(r, 12, 0, TextAnchor.UpperLeft);
            Text t = UIKit.Label(r, label.ToUpperInvariant(), 17, UIKit.Teal, UIKit.Bold); UIKit.LE(t, 118);
            RectTransform chips = UIKit.Node(r, "Chips"); UIKit.Flow(chips, 8, 8); UIKit.LE(chips, -1, -1, 1);
            return chips;
        }
        Button Tool(Transform parent, string key, string label, int? min, bool disabled, Action a, UIKit.Style st = null)
        {
            Button b = UIKit.Btn(parent, label + (min.HasValue ? "  ·  " + min.Value + " min" : ""), a, st ?? UIKit.Chip);
            b.interactable = !disabled;
            if (key != null) hl[key] = b.GetComponent<RectTransform>();
            return b;
        }

        public void RenderActions()
        {
            UIKit.Clear(actContent);
            foreach (string k in new List<string>(hl.Keys)) if (k.StartsWith("chip:") || k.StartsWith("exam:") || k.StartsWith("appr:") || k.StartsWith("stamp:") || k == "callIn" || k == "inspect" || k == "focus") hl.Remove(k);
            if (v == null)
            {
                bool closed = !G.IsTutorialDay && R.clock >= R.close;
                if (closed && R.queue < R.Total) { int ui = UrgentIndex(); if (ui >= 0) { if (ui > R.queue) SkipTo(ui); closed = false; } }
                RectTransform box = UIKit.Node(actContent, "Between"); VerticalLayoutGroup bv = UIKit.V(box, 14, 10, TextAnchor.MiddleCenter); bv.childForceExpandWidth = false;
                if (R.queue >= R.Total || closed)
                {
                    UIKit.Label(box, R.queue >= R.Total ? "All patients seen." : UIKit.Clock(R.close) + " · The clinic is closed.", 24, UIKit.Ink, UIKit.Semi, TextAnchor.MiddleCenter);
                    UIKit.Btn(box, "Close the clinic", CloseDay, UIKit.Big, 360);
                }
                else
                {
                    CaseData c = NextCase();
                    UIKit.Label(box, "Next in the queue: <b>" + c.name + "</b>, " + c.age + ".", 24, UIKit.Ink, UIKit.Regular, TextAnchor.MiddleCenter);
                    hl["callIn"] = UIKit.Btn(box, "Call in " + c.name.Split(' ')[0] + "  ·  2 min", CallIn, UIKit.Big, 360).GetComponent<RectTransform>();
                }
                return;
            }
            if (v.arriving)
            {
                RectTransform wbox = UIKit.Node(actContent, "Arriving"); VerticalLayoutGroup wv = UIKit.V(wbox, 10, 10, TextAnchor.MiddleCenter); wv.childForceExpandWidth = false;
                UIKit.Label(wbox, "<b>" + v.c.name + "</b> is coming in and sitting down…", 24, UIKit.Ink, UIKit.Regular, TextAnchor.MiddleCenter);
                return;
            }
            CaseData cc = v.c; bool done = v.done;
            RectTransform ask = Row("1 · Ask");
            foreach (ChipData ch in A.Of(cc.chips))
            {
                if (A.Has(ch.showIf) && !Rules.Token(ch.showIf, v, G.State)) continue;
                bool asked = v.chips.Contains(ch.id); string id = ch.id;
                Button b = Tool(ask, "chip:" + id, ch.q, 3, asked || done, () => Chip(id));
                if (asked) UIKit.BtnText(b).color = UIKit.Ink2;
            }
            RectTransform ex = Row("2 · Examine");
            foreach (ExamData e in A.Of(cc.exams))
            {
                if (A.Has(e.showIf) && !Rules.Token(e.showIf, v, G.State)) continue;
                string id = e.id; Tool(ex, "exam:" + id, e.name, e.min, v.exams.Contains(id) || done, () => Exam(id));
            }
            foreach (TestData t in A.Of(cc.tests))
            {
                if (A.Has(t.showIf) && !Rules.Token(t.showIf, v, G.State)) continue;
                string id = t.id; Tool(ex, "test:" + id, "Order: " + t.name + (R.data.testCap > 0 ? "  [" + (R.data.testCap - R.testsUsed) + " left]" : ""), t.min, v.tests.Contains(id) || done, () => Test(id), new UIKit.Style { bg = UIKit.Hex("#e8eef8"), fg = UIKit.Ink, size = 19, h = 40, padX = 14 });
            }
            foreach (SpecialData s in A.Of(cc.specials))
            {
                if (s.walk || !SpecialVisible(s)) continue;
                string id = s.id; Tool(ex, "special:" + id, s.name, s.min, (v.specials.Contains(id) && !s.end) || done, () => Special(id), s.end ? UIKit.Danger : null);
            }
            hl["inspect"] = Tool(ex, null, v.inspect ? "Inspect: ON  (Space)" : "Inspect  (Space)", null, done, ToggleInspect, new UIKit.Style { bg = v.inspect ? UIKit.Amber : UIKit.Hex("#fbe9dc"), fg = UIKit.Ink, size = 19, h = 40, padX = 14 }).GetComponent<RectTransform>();
            hl["focus"] = Tool(ex, null, "Deduction  ·  1 Focus", null, done || R.focus <= 0 || v.ded >= A.Of(cc.deductions).Length, Focus, new UIKit.Style { bg = UIKit.Hex("#ece4f6"), fg = UIKit.Ink, size = 19, h = 40, padX = 14 }).GetComponent<RectTransform>();
            RectTransform expl = Row("3 · Explain");
            foreach (ApproachData ap in A.Of(G.Data.common.approaches))
            {
                string id = ap.id; Tool(expl, "appr:" + id, ap.name, ap.min, done, () => Counsel(id));
            }
            foreach (SpecialData s in A.Of(cc.specials))
            {
                if (!s.walk || !SpecialVisible(s)) continue;
                string id = s.id; Tool(expl, "special:" + id, s.name, s.min, done, () => Special(id), UIKit.Danger);
            }
            RectTransform dec = Row("4 · Decide");
            StampBtn(dec, "treat", "Treat", "#c96f4a", done);
            StampBtn(dec, "order", "Order test", "#4f6fa8", done);
            StampBtn(dec, "refer", "Refer", "#7a5aa0", done);
            StampBtn(dec, "reassure", "Reassure & educate", "#2e8b57", done);
        }
        void StampBtn(Transform row, string kind, string label, string col, bool done)
        {
            Button b = UIKit.Btn(row, label, () => Stamp(kind), new UIKit.Style { bg = UIKit.Hex(col), fg = UIKit.White, size = 20, h = 46, padX = 18, font = UIKit.Bold });
            b.interactable = !done; hl["stamp:" + kind] = b.GetComponent<RectTransform>();
        }
        bool SpecialVisible(SpecialData s)
        {
            if (A.Has(s.showIf) && !Rules.Token(s.showIf, v, G.State)) return false;
            if (A.Has(s.requires) && !Rules.Token(s.requires, v, G.State)) return false;
            return true;
        }

        public bool AllChipsAsked()
        {
            if (v == null) return false;
            foreach (ChipData ch in A.Of(v.c.chips)) { if (A.Has(ch.showIf) && !Rules.Token(ch.showIf, v, G.State)) continue; if (!v.chips.Contains(ch.id)) return false; }
            return true;
        }

        void Hook(string on)
        {
            if (v == null) return;
            foreach (TipHook t in A.Of(v.c.tips)) if (t.on == on) G.Guide(t.id);
        }

        void TickClock(int min)
        {
            R.clock += min; RenderHud();
            if (v != null && v.c.limit > 0 && !v.done && !v.arriving && !v.late && R.clock - v.start >= v.c.limit)
            {
                v.late = true; Synth.Sfx("wrong");
                Sys("Time is up. " + v.c.name.Split(' ')[0] + " is paler, and the bleeding hasn't stopped. Decide now.");
            }
            if (!G.IsTutorialDay && R.clock >= R.close && !R.closingWarned && (v == null || v.c.limit <= 0)) { R.closingWarned = true; Sys(UIKit.Clock(R.close) + " · The clinic is closing. Finish this patient; anyone still waiting goes home."); }
        }

        // ---------- a visit ----------
        void CallIn()
        {
            if (!G.IsTutorialDay && R.clock >= R.close && NextCase().limit <= 0) { RenderActions(); return; }
            CaseData c = NextCase();
            if (A.Has(c.cut))
            {
                CutsceneData cs = null; foreach (CutsceneData x in A.Of(R.data.cutscenes)) if (x.id == c.cut) cs = x;
                if (cs != null) { G.Cutscene(cs, () => BeginVisit(c)); return; }
            }
            BeginVisit(c);
        }

        readonly System.Random rng = new System.Random();
        int moodRoll;

        void BeginVisit(CaseData c)
        {
            v = new Visit { c = c, trust = c.trust };
            foreach (CondInt ti in A.Of(c.trustIf)) if (Rules.Token(ti.need, null, G.State)) { v.trust = ti.value; break; }
            moodRoll = rng.Next(-6, 7); v.trust = Mathf.Clamp(v.trust + moodRoll, 5, 95); // chance: how the patient slept, the bus, the rain
            idleTipShown = false;
            R.closingWarned = R.clock >= R.close;
            TickClock(2); Synth.Music("desk");
            UIKit.Clear(logContent); claimPills.Clear();
            string enter = c.enter; foreach (CondText e in A.Of(c.enterIf)) if (Rules.Token(e.need, null, G.State)) { enter = e.text; break; }
            string comp = c.complaint; foreach (CondText e in A.Of(c.complaintIf)) if (Rules.Token(e.need, null, G.State)) { comp = e.text; break; }
            RenderPatient();
            // the patient walks in first; they speak once they are sitting at the desk
            Visit thisVisit = v; thisVisit.arriving = true;
            Bubble(c.name.Split(' ')[0] + " is coming in…", null);
            RenderItems(); RenderActions();
            Action seated = () =>
            {
                if (v != thisVisit || !thisVisit.arriving) return;
                thisVisit.arriving = false; thisVisit.start = R.clock;
                G.Town.Ctl.SnapSeat(c.who);
                if (c.limit > 0) { Synth.Sfx("bad"); Sys("Emergency · " + c.limit + " minutes. The countdown replaces the clock."); }
                Sys(UIKit.Clock(R.clock - 2) + " · " + enter);
                Log(false, comp, A.Has(c.complaintEmo) ? c.complaintEmo : "calm");
                foreach (string it in A.Of(c.startItems)) AddItem(it, true);
                foreach (CondItems si in A.Of(c.startIf)) if (Rules.Token(si.need, null, G.State)) foreach (string it in A.Of(si.items)) AddItem(it, true);
                RenderItems(); RenderActions();
                Hook("start");
                G.Tut.Fire("callIn");
            };
            if (c.late) G.Town.Ctl.Arrive(c.who, seated); else G.Town.Ctl.Call(c.who, seated);
            G.RunAfter(c.late ? 6f : 5f, seated);   // never keep the player waiting if the walk gets stuck
        }

        void Chip(string id)
        {
            if (v == null || v.arriving || v.done || v.chips.Contains(id)) return;
            ChipData ch = null; foreach (ChipData x in A.Of(v.c.chips)) if (x.id == id) ch = x; if (ch == null) return;
            v.chips.Add(id); TickClock(3);
            Log(true, A.Has(ch.el) ? ch.el : ch.q); Log(false, ch.a, ch.emo);
            Trust(ch.trust != 0 ? ch.trust : 2);
            foreach (string it in A.Of(ch.items)) AddItem(it, false);
            if (A.Of(ch.items).Length > 0) Hook("chipItems");
            if (A.Has(ch.clue) && !G.State.Clue(ch.clue)) { G.State.AddClue(ch.clue); G.RunAfter(0.6f, () => G.UI.Flash(A.Has(ch.clueMsg) ? ch.clueMsg : "Clue found.")); Synth.Sfx("chime"); }
            if (A.Has(ch.unlock)) Hook("unlock:" + ch.unlock);
            RenderActions();
            G.Tut.Fire("chip:" + id);
        }

        void Exam(string id)
        {
            if (v == null || v.arriving || v.done || v.exams.Contains(id)) return;
            ExamData e = null; foreach (ExamData x in A.Of(v.c.exams)) if (x.id == id) e = x; if (e == null) return;
            v.exams.Add(id); TickClock(e.min); Synth.Sfx("cuff"); G.Town.Ctl.Gesture();
            Sys(e.line); AddItem(e.item, true); v.examined.Add(e.item);
            foreach (ItemOverride o in A.Of(e.overrides)) v.over[o.item] = o.b;
            Trust(2); RenderItems(); RenderActions();
            Hook("exam");
            G.Tut.Fire("exam:" + id);
        }

        void Test(string id)
        {
            if (v == null || v.arriving || v.done || v.tests.Contains(id)) return;
            TestData t = null; foreach (TestData x in A.Of(v.c.tests)) if (x.id == id) t = x; if (t == null) return;
            int cap = R.data.testCap;
            if (cap > 0 && R.testsUsed >= cap) { Flash("Lab limit reached: " + cap + " tests a day under the Panacea pilot. Decide with what you have."); return; }
            R.testsUsed++;
            v.tests.Add(id); TickClock(t.min); Synth.Sfx("pen"); Sys(t.line + (cap > 0 ? "  (" + (cap - R.testsUsed) + " of " + cap + " lab tests left today)" : "")); RenderActions();
            G.Tut.Fire("test:" + id);
        }

        void Special(string id)
        {
            if (v == null || v.arriving || v.done) return;
            SpecialData s = null; foreach (SpecialData x in A.Of(v.c.specials)) if (x.id == id) s = x; if (s == null) return;
            if (s.walk) { TickClock(s.min); Log(true, s.el); Log(false, s.pt, "annoyed"); Trust(s.trust); WalkOut(); return; }
            if (s.end) { TickClock(s.min); Log(true, s.el); Log(false, s.pt, "annoyed"); Trust(s.trust); Finish("push", s.label, s.o, s.why); return; }
            if (v.specials.Contains(id)) return;
            v.specials.Add(id); TickClock(s.min);
            if (A.Has(s.el)) Log(true, s.el);
            if (A.Has(s.pt)) Log(false, s.pt);
            if (A.Has(s.line)) Sys(s.line);
            if (A.Has(s.item)) AddItem(s.item, true);
            if (s.money != 0) { v.extra.Add(new FeeLine("Panacea sign-up (paid by Veridane)", s.money)); G.State.SetFlag("signedUp"); Synth.Sfx("coin"); }
            if (s.trust != 0) Trust(s.trust);
            RenderActions();
        }

        void ToggleInspect()
        {
            if (v == null || v.arriving || v.done) return;
            v.inspect = !v.inspect; v.sel = null; inspectSince = Time.unscaledTime;
            Synth.Sfx("click");
            RenderItems(); RenderActions(); RestyleClaims();
            if (v.inspect) Hook("inspect");
            G.Tut.Fire(v.inspect ? "inspect:on" : "inspect:off");
        }

        void SelectClaim(string k)
        {
            if (v == null || v.arriving || v.done) return;
            if (!v.inspect) { ToggleInspect(); }
            v.sel = k; Synth.Sfx("click");
            RestyleClaims(); RenderItems();
        }

        void ClickItem(string id)
        {
            if (v == null || v.arriving || v.done) return;
            if (v.inspect && v.sel == null && !v.examined.Contains(id))
            {
                // a closed card opens first, even in inspect mode
                v.examined.Add(id); TickClock(1); Synth.Sfx("page"); RenderItems();
                Hook("examine:" + id); G.Tut.Fire("examined:" + id);
                return;
            }
            if (v.inspect)
            {
                if (v.sel == null) { Flash("First click what the patient said (a claim in the notes), then an item."); return; }
                v.examined.Add(id);
                TickClock(2);
                LinkData L = null; foreach (LinkData l in A.Of(v.c.links)) if (l.claim == v.sel && Array.IndexOf(A.Of(l.items), id) >= 0) L = l;
                if (L != null && !v.linked.Contains(L.claim))
                {
                    v.linked.Add(L.claim); v.linkedItems.Add(id); Synth.Sfx("stamp"); Synth.Sfx("chime");
                    Log(true, L.el); Log(false, L.re, L.emo); if (A.Has(L.el2)) Log(true, L.el2);
                    Trust(5); Hook("link");
                    G.Tut.Fire("link");
                }
                else if (L != null) Flash("Already shown.");
                else { Synth.Sfx("wrong"); Sys("No contradiction between those two."); }
                v.sel = null; RestyleClaims(); RenderItems();
                return;
            }
            if (!v.examined.Contains(id))
            {
                v.examined.Add(id); TickClock(1); Synth.Sfx("page"); RenderItems();
                Hook("examine:" + id);
                G.Tut.Fire("examined:" + id);
            }
        }

        void Focus()
        {
            if (v == null || v.arriving || v.done) return;
            DeductionData[] ds = A.Of(v.c.deductions);
            if (v.ded >= ds.Length || R.focus <= 0) return;
            DeductionData d = ds[v.ded]; R.focus--; v.ded++; RenderHud(); RenderActions(); Synth.Sfx("chime");
            RectTransform b = G.UI.Modal("Deduction");
            G.UI.Kicker(b, "Focus " + R.focus + " left", UIKit.Hex("#7a5aa0"));
            UIKit.Label(b, "Elena thinks: <i>“" + d.think + "”</i>", 26, UIKit.Ink, UIKit.Semi);
            G.UI.P(b, "<b>Why:</b> " + d.why, 22);
            G.UI.ModalButton("Back to the patient", () => G.UI.CloseModal());
            glowIds.Clear(); foreach (string h in A.Of(d.hl)) glowIds.Add(h); glowUntil = Time.unscaledTime + 9f;
            RenderItems(); RestyleClaims();
            G.Tut.Fire("focus");
        }

        static readonly Dictionary<string, string> GEN = new Dictionary<string, string> {
            { "orders", "Do as I say, and you’ll be fine." }, { "summary", "Let me put it simply." }, { "visual", "Elena draws three simple steps on a card." },
            { "evidence", "Elena lays out the evidence." }, { "teachback", "Tell me the plan in your own words, so I know I explained it well." },
            { "options", "Here are the options, side by side." }, { "demo", "Let’s go through it step by step." } };

        void Counsel(string id)
        {
            if (v == null || v.arriving || v.done) return;
            CaseData c = v.c; ApproachData ap = G.Data.Approach(id); if (ap == null) return;
            CounselData r = null; foreach (CounselData x in A.Of(c.counsel)) if (x.approach == id) r = x;
            if (r == null) r = new CounselData { approach = id, r = "neutral", re = "Mm. OK.", emo = "calm" };
            if (r.minigame == "portal")
            {
                if (A.Has(r.needsChip) && !v.chips.Contains(r.needsChip)) { Flash(A.Has(r.needsChipMsg) ? r.needsChipMsg : "Ask more first."); return; }
                if (v.portal == "ok") { Flash("He already has his results."); return; }
                Portal(); return;
            }
            if (A.Has(r.needsChip) && !v.chips.Contains(r.needsChip)) { Flash(A.Has(r.needsChipMsg) ? r.needsChipMsg : "Ask more first."); return; }
            if (A.Has(r.needs) && !v.items.Contains(r.needs)) { Flash(A.Has(r.needsMsg) ? r.needsMsg : "Something is missing first."); return; }
            string[] any = A.Of(r.needsAny);
            if (any.Length > 0) { bool ok = false; foreach (string n in any) if (v.items.Contains(n)) ok = true; if (!ok) { Flash(A.Has(r.needsMsg) ? r.needsMsg : "Something is missing first."); return; } }
            TickClock(ap.min);
            if (A.Has(r.el)) Log(true, r.el); else if (id == "visual" || id == "evidence") Sys(GEN[id]); else Log(true, GEN[id]);
            if (A.Has(r.item)) AddItem(r.item, true);
            Log(false, r.re, r.emo); if (A.Has(r.re2)) Log(false, r.re2, r.emo); if (A.Has(r.el2)) Log(true, r.el2);
            int td; Trust(TRUSTD.TryGetValue(r.r ?? "neutral", out td) ? td : 0);
            v.Rate(r.r); if (r.sticky) v.sticky = true;
            Synth.Sfx(r.r == "best" || r.r == "good" ? "chime" : r.r == "poor" || r.r == "bad" ? "wrong" : "click");
            Hook("counsel");
            G.Tut.Fire("counsel:" + id);
            if (r.walkIfLow && v.trust < 30) { Sys(c.name.Split(' ')[0] + " stands up."); WalkOut(); return; }
            RenderActions();
        }

        // ---------- stamps ----------
        void Stamp(string kind)
        {
            if (v == null || v.arriving || v.done) return;
            CaseData c = v.c; string first = c.name.Split(' ')[0];
            if (kind == "treat" || kind == "refer")
            {
                StampOption[] opts = kind == "treat" ? A.Of(c.treat) : A.Of(c.refer);
                RectTransform b = G.UI.Modal(kind == "treat" ? "Treat" : "Refer");
                UIKit.Label(b, kind == "treat" ? "Choose a treatment for " + first + "." : "Refer " + first + " to someone else.", 22, UIKit.Ink2, UIKit.Regular);
                if (opts.Length == 0) UIKit.Label(b, "No options for this visit.", 20, UIKit.Ink2, UIKit.Regular);
                foreach (StampOption o in opts) { StampOption oo = o; UIKit.Btn(b, o.label, () => { G.UI.CloseModal(); if (oo.trust != 0) Trust(oo.trust); Finish(kind, oo.label, oo.o, oo.why, oo.id); }, new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 54, padX = 18 }); }
                G.UI.ModalButton("Cancel", () => G.UI.CloseModal(), UIKit.Ghost);
                return;
            }
            if (kind == "order")
            {
                List<string> ord = new List<string>(); foreach (TestData t in A.Of(c.tests)) if (v.tests.Contains(t.id)) ord.Add(t.name);
                if (ord.Count == 0) { Flash(A.Of(c.tests).Length > 0 ? "Order a test first (Examine row), then stamp." : "There is no test to order for this visit."); return; }
                RectTransform b = G.UI.Modal("Order test");
                UIKit.Label(b, "Ordered: " + string.Join(", ", ord.ToArray()) + ".", 22, UIKit.Ink, UIKit.Regular);
                G.UI.ModalButton("Stamp: Order test", () => { G.UI.CloseModal(); Finish("order", "Order test", null, null); });
                G.UI.ModalButton("Cancel", () => G.UI.CloseModal(), UIKit.Ghost);
                return;
            }
            RectTransform bb = G.UI.Modal("Reassure and educate");
            UIKit.Label(bb, "End the visit with reassurance and advice.", 22, UIKit.Ink, UIKit.Regular);
            G.UI.ModalButton("Stamp: Reassure & educate", () => { G.UI.CloseModal(); Finish("reassure", "Reassure and educate", null, null); });
            G.UI.ModalButton("Cancel", () => G.UI.CloseModal(), UIKit.Ghost);
        }

        void WalkOut()
        {
            v.done = true; v.walked = true; v.left = true; v.inspect = false;
            G.Town.Ctl.Dismiss(v.c.who, true); Synth.Sfx("door");
            VisitRecord res = Record("walked", v.c.name.Split(' ')[0] + " left before you could finish. No fee; tomorrow they come back untaught.", 0, new List<FeeLine> { new FeeLine("Visit fee", 0) }, false);
            res.walked = true;
            RenderActions(); RestyleClaims();
            G.Tut.Fire("stamp");
            Outcome(res);
        }

        VisitRecord Record(string o, string why, int fee, List<FeeLine> lines, bool literacy)
        {
            CaseData c = v.c;
            VisitRecord r = new VisitRecord { day = R.data.day, id = c.id, name = c.name, persona = c.persona, o = o, why = why, fee = fee, trust = v.trust, literacy = literacy, check = c.check, tokens = v.Tokens(), lines = lines };
            if (c.domain != null && A.Has(c.domain.k)) { r.domainK = c.domain.k; r.domainFrom = c.domain.from; }
            R.results.Add(r); R.checks.Add(c.check); G.State.history.Add(r);
            return r;
        }

        void Finish(string kind, string label, string o, string why, string option = null)
        {
            CaseData c = v.c; v.done = true; v.stampKind = kind; v.inspect = false;
            TickClock(2); Synth.Sfx("stamp");
            if (!A.Has(o))
            {
                string[] ev = Rules.Evaluate(c, v, G.State, kind, option);
                if (ev != null) { o = ev[0]; why = ev[1]; }
                else { o = "acceptable"; why = "A safe decision, though not the best one."; }
            }
            if (c.limit > 0 && o == "correct" && R.clock - v.start > c.limit)
            {
                o = "acceptable";
                why = "The right decision, but it took " + (R.clock - v.start) + " of her " + c.limit + " minutes. " + why;
            }
            int unn = 0; foreach (TestData t in A.Of(c.tests)) if (v.tests.Contains(t.id) && !t.ok) unn++;
            bool lit = Rules.Literacy(c, v, G.State);
            List<FeeLine> lines = new List<FeeLine> { new FeeLine("Visit fee", 10) };
            if (o == "correct") lines.Add(new FeeLine("Correct handling", 10)); else if (o == "acceptable") lines.Add(new FeeLine("Acceptable handling", 4));
            if (v.trust >= 70) lines.Add(new FeeLine("Satisfied patient", 2));
            if (o == "mistreatment") { if (!R.warned) { R.warned = true; lines.Add(new FeeLine("Mistreatment: written warning (first today)", 0)); } else lines.Add(new FeeLine("Mistreatment", -30)); }
            if (unn > 0) lines.Add(new FeeLine("Unnecessary test" + (unn > 1 ? "s ×" + unn : ""), -8 * unn));
            if (v.trust < 30) lines.Add(new FeeLine("Formal complaint", -6));
            lines.AddRange(v.extra);
            int fee = 0; foreach (FeeLine l in lines) fee += l.amount;
            R.earned += fee; RenderHud();
            Sys("Stamped: " + label + ".");
            VisitRecord res = Record(o, why, fee, lines, lit);
            RenderActions(); RestyleClaims(); RenderItems();
            G.Tut.Fire("stamp");
            G.RunAfter(0.45f, () => Outcome(res));
        }

        void Outcome(VisitRecord res)
        {
            bool last = R.queue >= R.Total - 1;
            string label = res.o == "correct" ? "Correct" : res.o == "acceptable" ? "Acceptable" : res.o == "mistreatment" ? "Mistreatment" : "Walked out";
            Color col = res.o == "correct" ? UIKit.Green : res.o == "acceptable" ? UIKit.Amber : UIKit.Red;
            Synth.Sfx(res.o == "correct" ? "good" : res.o == "acceptable" ? "coin" : "bad");
            RectTransform b = G.UI.Modal(null, 820, true);
            Text vt = UIKit.Label(b, label.ToUpperInvariant(), 40, col, UIKit.Bold);
            UIKit.Label(b, res.name, 26, UIKit.Ink, UIKit.Bold);
            UIKit.Label(b, res.why, 22, UIKit.Ink, UIKit.Regular);
            G.UI.Rule(b);
            foreach (FeeLine l in res.lines) G.UI.Pair(b, l.label, UIKit.Signed(l.amount), 21);
            G.UI.Pair(b, "This visit", UIKit.Money(res.fee), 23, UIKit.Bold);
            string meta = "Trust " + res.trust + "/100";
            if (A.Has(res.persona)) meta += res.literacy ? " · Literacy: " + res.domainK + " rises (" + res.domainFrom + " → " + (res.domainFrom + 1) + ")" : " · Literacy: no change today";
            UIKit.Label(b, meta, 19, UIKit.Ink2, UIKit.Semi);
            RectTransform cc = G.UI.Card(b, UIKit.Hex("#eef6f4"));
            G.UI.Kicker(cc, "Check card");
            UIKit.Label(cc, res.check, 21, UIKit.Ink, UIKit.Regular);
            G.UI.ModalButton(last ? "Back to the desk" : "Next patient", Next);
            hl["outcome"] = G.UI.ModalCard;
            vt.raycastTarget = false;
        }

        void Next()
        {
            Visit pv = v; G.UI.CloseModal();
            if (pv != null && !pv.left) G.Town.Ctl.Dismiss(pv.c.who, false);
            R.queue++; v = null; claimPills.Clear();
            RenderAll();
            G.Tut.Fire("next");
            if (pv != null) foreach (EventData e in A.Of(R.data.events)) if (e.after == pv.c.id && !R.eventsDone.Contains(e.id)) { R.eventsDone.Add(e.id); RunEvent(e); break; }
        }

        // ---------- visitors (Day 2: Marco) ----------
        void RunEvent(EventData e)
        {
            bool phone = !A.Has(e.actor);
            Sys(UIKit.Clock(R.clock) + (phone ? " · Your phone buzzes between patients." : " · Someone knocks. It isn't a patient."));
            if (!phone) G.Guide("D2c"); else Synth.Sfx("buzz");
            System.Action show = () =>
            {
                RectTransform b = G.UI.Modal(e.title, 860, true);
                foreach (Line l in A.Of(e.lines)) UIKit.Label(b, "<b><color=#7a3e2c>" + l.who + "</color></b>   " + UIKit.Parse(l.text).text, 22, UIKit.Ink, UIKit.Regular);
                foreach (ChoiceData ch in A.Of(e.choices))
                {
                    ChoiceData cc = ch;
                    UIKit.Btn(b, ch.label, () => Choose(e, cc), new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 54, padX = 18 });
                }
                G.UI.ModalButtons.gameObject.SetActive(false);
                if (!phone) G.Town.Ctl.Speak(e.actor);
            };
            if (phone) { show(); return; }
            Character a = G.Town.Ctl.Visitor(e.actor, show);
            if (a != null) a.emo = "relieved";
        }
        void Choose(EventData e, ChoiceData ch)
        {
            G.UI.ModalButtons.gameObject.SetActive(true);
            G.UI.CloseModal();
            G.State.SetFlag(ch.effect);
            if (ch.money != 0) { G.State.savings += ch.money; Sys((ch.money < 0 ? "Paid " : "Received ") + UIKit.Money(Mathf.Abs(ch.money)) + " from savings."); }
            foreach (Line l in A.Of(ch.lines)) Sys(l.who + ": " + UIKit.Parse(l.text).text);
            if (A.Has(e.clue)) G.State.AddClue(e.clue);
            if (A.Has(e.item)) G.State.AddClue(e.item);
            G.UI.Flash(A.Has(ch.flash) ? ch.flash : "Done.");
            if (A.Has(e.clueMsg)) G.RunAfter(3.3f, () => G.UI.Flash(e.clueMsg));
            Synth.Sfx(ch.effect == "marcoDeal" || ch.money != 0 ? "coin" : "chime");
            Character m = A.Has(e.actor) ? G.Town.Ctl.Patient(e.actor) : null;
            if (m != null) { m.role = "patient"; G.Town.Ctl.WalkOut(m, false); }
            RenderActions();
        }

        // ---------- Daniel's portal walkthrough ----------
        void Portal()
        {
            TickClock(10); Sys("Elena turns the screen towards Daniel. He takes the mouse.");
            portalStep = 1; boxes = new[] { true, true, true }; RenderPortal();
        }
        void RenderPortal()
        {
            RectTransform b = G.UI.Modal("Regional Health Portal", 860, true);
            if (portalStep == 1)
            {
                UIKit.Label(b, "<b>Sign in</b>", 26, UIKit.Ink, UIKit.Bold);
                UIKit.Label(b, "Code sent by text:  <b>" + (codeSent ? "481920" : "••••••") + "</b>", 24, UIKit.Ink, UIKit.Regular);
                UIKit.Label(b, "<i>Elena: “Ask for the code by text, then type it here.” Daniel: “This is where I gave up last time.”</i>", 20, UIKit.Ink2, UIKit.Regular);
                if (!codeSent) G.UI.ModalButton("Send code", () => { codeSent = true; Synth.Sfx("buzz"); RenderPortal(); });
                else G.UI.ModalButton("Sign in", () => { portalStep = 2; RenderPortal(); });
            }
            else if (portalStep == 2)
            {
                UIKit.Label(b, "<b>Before you continue</b>", 26, UIKit.Ink, UIKit.Bold);
                string[] labels = { "Share my data with Panacea partners", "Send me personalised offers", "Allow research use of my anonymised data" };
                for (int i = 0; i < 3; i++)
                {
                    int k = i;
                    UIKit.Btn(b, (boxes[i] ? "[x]  " : "[  ]  ") + labels[i], () => { boxes[k] = !boxes[k]; Synth.Sfx("click"); RenderPortal(); }, new UIKit.Style { bg = UIKit.Hex("#eef3f2"), fg = UIKit.Ink, size = 21, h = 50, padX = 18 });
                }
                G.UI.P(b, "These boxes came [[ticked|pre-ticked]]. Untick what Daniel did not choose.", 20, UIKit.Ink2);
                G.UI.ModalButton("Continue", () =>
                {
                    if (boxes[0] || boxes[1])
                    {
                        G.UI.CloseModal(); Log(false, "Wait. Why is that box ticked?", "annoyed"); Log(true, "You’re right. Let’s not do it like that."); Trust(-10); v.portal = "fail"; RenderActions(); return;
                    }
                    Log(true, "That last one is up to you."); Log(false, boxes[2] ? "Research, yes. Offers, no." : "No research either. Fine.", "curious");
                    portalStep = 3; RenderPortal();
                });
            }
            else
            {
                UIKit.Label(b, "<b>Your results</b>", 26, UIKit.Ink, UIKit.Bold);
                ItemData res = Item("results");
                if (res != null) UIKit.Label(b, UIKit.Parse(res.b).text, 22, UIKit.Ink, UIKit.Regular);
                G.UI.ModalButton("Done", () =>
                {
                    G.UI.CloseModal(); v.portal = "ok"; AddItem("results", true);
                    Log(false, "That’s all it took? Thank you for not making me install anything.", "relieved");
                    Trust(TRUSTD["best"]); v.Rate("best"); Synth.Sfx("good");
                    Hook("portal"); RenderActions();
                    G.Tut.Fire("counsel:demo");
                });
            }
        }
        bool codeSent;

        /// <summary>The Handbook was opened at a page; during a visit a new page costs a minute.</summary>
        public void BookOpened(string page)
        {
            if (v == null || v.done) return;
            if (v.book.Contains(page)) return;
            v.book.Add(page); TickClock(1);
            foreach (BookItem bi in A.Of(v.c.bookItems)) if (bi.page == page) AddItem(bi.item, true);
            RenderActions();
        }

        // ---------- end of the shift ----------
        void CloseDay()
        {
            for (int i = R.queue; i < R.Total; i++)
            {
                CaseData c = G.Data.Case(R.data, R.data.queue[i]); if (c == null) continue;
                VisitRecord r = new VisitRecord { day = R.data.day, id = c.id, name = c.name, persona = c.persona, o = "unseen", why = "Went home unseen.", fee = 0, check = c.check };
                if (c.domain != null && A.Has(c.domain.k)) { r.domainK = c.domain.k; r.domainFrom = c.domain.from; }
                R.results.Add(r); G.State.history.Add(r);
                Character p = G.Town.Ctl.Patient(c.who); if (p != null) G.Town.Ctl.WalkOut(p, false);
            }
            R.queue = R.Total; R.shiftOver = true;
            Show(false);
            G.Town.Ctl.DeskEnd();
            G.ShowReport();
        }
    }
}
