// Second Opinion - the town HUD: place and goal, money, glowing markers, labels, the "E" prompt,
// an edge arrow towards the goal, hover names and the dialogue box.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SecondOpinion
{
    public class TownUI
    {
        public Canvas canvas;
        RectTransform root, hud, marks, labelsRoot;
        Text place, time, goal, money, spotted, clues, evening;
        public RectTransform hudRect, bookBtn, moneyRect, camHelpRect;
        Text camHelp; bool camHelpOutdoor, camHelpSet;
        RectTransform prompt; Text promptText;
        RectTransform edge; RectTransform edgeArrow; Text edgeText;
        Text hoverTip;
        // dialogue
        RectTransform dlg; Text dlgWho, dlgLine; Button dlgNext; List<Line> lines; int li; Action dlgDone; public bool Talking;
        public Action<string> onSpeak;
        readonly List<RectTransform> markPool = new List<RectTransform>();
        readonly List<Text> labelPool = new List<Text>();

        public TownUI()
        {
            canvas = UIKit.MakeCanvas("TownUI", 10);
            root = canvas.GetComponent<RectTransform>();
            labelsRoot = UIKit.Node(root, "Labels"); UIKit.Stretch(labelsRoot);
            marks = UIKit.Node(root, "Marks"); UIKit.Stretch(marks);
            // HUD: top-left place card
            Image hp = UIKit.Panel(root, "Hud", UIKit.Glass); hud = UIKit.Place(hp.rectTransform, 0, 1, 560, 10, 24, -24);
            UIKit.V(hp, 4, 18); UIKit.FitV(hp); hudRect = hud;
            place = UIKit.Label(hud, "", 26, UIKit.White, UIKit.Bold);
            time = UIKit.Label(hud, "", 19, UIKit.Hex("#bcd6d2"), UIKit.Semi);
            goal = UIKit.Label(hud, "", 21, UIKit.Cream, UIKit.Regular);
            // top-right money card + buttons
            // bottom-right: a small, always-visible reminder of the camera controls
            // and of what the marker colours mean (claims to spot vs. mystery clues). H hides and shows it.
            Image ch = UIKit.Panel(root, "CameraHelp", UIKit.Glass); camHelpRect = UIKit.Place(ch.rectTransform, 1, 0, 330, 10, -24, 24);
            UIKit.V(ch, 2, 14); UIKit.FitV(ch);
            UIKit.Label(camHelpRect, "CAMERA", 14, UIKit.Amber, UIKit.Bold);
            camHelp = UIKit.Label(camHelpRect, "", 17, UIKit.Cream, UIKit.Regular);
            UIKit.Label(camHelpRect, "MARKERS", 14, UIKit.Amber, UIKit.Bold);
            UIKit.Label(camHelpRect, "<color=#ffb35c><b>Orange</b></color>: a health claim to spot (counted top right)\n<color=#ff7f9e><b>Pink</b></color>: a mystery clue for the cork board at home\n<color=#9ff0e6><b>Teal</b></color>: a door · <color=#f2b33d><b>Amber</b></color>: where to go now", 16, UIKit.Cream, UIKit.Regular);
            UIKit.Label(camHelpRect, "H: hide or show this card", 14, UIKit.Hex("#8fa7a4"), UIKit.Regular);
            Image mp = UIKit.Panel(root, "Money", UIKit.Glass); moneyRect = UIKit.Place(mp.rectTransform, 1, 1, 380, 10, -24, -24);
            UIKit.V(mp, 4, 18); UIKit.FitV(mp);
            money = UIKit.Label(moneyRect, "", 24, UIKit.White, UIKit.Bold, TextAnchor.UpperRight);
            spotted = UIKit.Label(moneyRect, "", 19, ClaimC, UIKit.Semi, TextAnchor.UpperRight);
            clues = UIKit.Label(moneyRect, "", 19, ClueC, UIKit.Semi, TextAnchor.UpperRight);
            evening = UIKit.Label(moneyRect, "", 19, UIKit.Hex("#bcd6d2"), UIKit.Semi, TextAnchor.UpperRight);
            RectTransform br = UIKit.Node(moneyRect, "Buttons"); HorizontalLayoutGroup bh = UIKit.H(br, 8); bh.childAlignment = TextAnchor.MiddleRight;
            UIKit.Style small = new UIKit.Style { bg = new Color(1, 1, 1, 0.14f), fg = UIKit.White, size = 18, h = 40, padX = 12 };
            bookBtn = UIKit.Btn(br, "Handbook", () => Game.I.OpenHandbook(null), small).GetComponent<RectTransform>();
            UIKit.Btn(br, "Menu", () => Game.I.OpenMenu(), small);
            // prompt
            Image pp = UIKit.Panel(root, "Prompt", UIKit.Glass); prompt = pp.rectTransform; prompt.anchorMin = prompt.anchorMax = Vector2.zero; prompt.pivot = new Vector2(0.5f, 1);
            UIKit.H(pp, 10, 10); ContentSizeFitter pf = pp.gameObject.AddComponent<ContentSizeFitter>(); pf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize; pf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            Image key = UIKit.Panel(prompt, "Key", UIKit.Amber); UIKit.LE(key, 34, 34);
            Text kt = UIKit.Label(key.transform, "E", 20, UIKit.Ink, UIKit.Bold, TextAnchor.MiddleCenter); UIKit.Stretch(kt.rectTransform);
            promptText = UIKit.Label(prompt, "", 21, UIKit.White, UIKit.Semi); promptText.horizontalOverflow = HorizontalWrapMode.Overflow;
            prompt.gameObject.SetActive(false);
            // edge arrow
            Image ep = UIKit.Panel(root, "Edge", UIKit.Glass); edge = ep.rectTransform; edge.anchorMin = edge.anchorMax = Vector2.zero; edge.pivot = new Vector2(0.5f, 0.5f); edge.sizeDelta = new Vector2(250, 48);
            Image ar = UIKit.Panel(edge, "Arrow", UIKit.Amber); ar.sprite = UIKit.Circle; edgeArrow = UIKit.Place(ar.rectTransform, 0, 0.5f, 34, 34, 8, 0);
            Text at = UIKit.Label(ar.transform, "→", 22, UIKit.Ink, UIKit.Bold, TextAnchor.MiddleCenter); UIKit.Stretch(at.rectTransform); at.font = UIKit.Regular;
            edgeText = UIKit.Label(edge, "", 18, UIKit.White, UIKit.Semi, TextAnchor.MiddleLeft); UIKit.Stretch(edgeText.rectTransform, 50, 0, 10, 0);
            edge.gameObject.SetActive(false);
            // hover tip
            hoverTip = UIKit.Label(root, "", 20, UIKit.White, UIKit.Semi); hoverTip.horizontalOverflow = HorizontalWrapMode.Overflow;
            Outline ho = hoverTip.gameObject.AddComponent<Outline>(); ho.effectColor = new Color(0, 0, 0, 0.8f); ho.effectDistance = new Vector2(1.5f, -1.5f);
            RectTransform hr = hoverTip.rectTransform; hr.anchorMin = hr.anchorMax = Vector2.zero; hr.pivot = new Vector2(0, 0.5f); hr.sizeDelta = new Vector2(400, 30);
            hoverTip.gameObject.SetActive(false);
            // dialogue
            Image dp = UIKit.Panel(root, "Dialogue", UIKit.Hex("#fbf6ea")); dlg = UIKit.Place(dp.rectTransform, 0.5f, 0, 1080, 10, 0, 36);
            UIKit.V(dp, 8, 26); UIKit.FitV(dp);
            dlgWho = UIKit.Label(dlg, "", 20, UIKit.Teal, UIKit.Bold);
            dlgLine = UIKit.Label(dlg, "", 26, UIKit.Ink, UIKit.Regular);
            RectTransform drow = UIKit.Node(dlg, "Row"); HorizontalLayoutGroup dh = UIKit.H(drow, 10); dh.childAlignment = TextAnchor.MiddleRight;
            Text hint = UIKit.Label(drow, "Space / E", 17, UIKit.Ink2, UIKit.Regular, TextAnchor.MiddleRight); UIKit.LE(hint, -1, -1, 1);
            dlgNext = UIKit.Btn(drow, "Continue", Next, UIKit.Primary, 150);
            dlg.gameObject.SetActive(false);
        }

        public static readonly Color ClaimC = UIKit.Hex("#ffb35c"), ClueC = UIKit.Hex("#ff7f9e");
        /// <summary>Set by the game: 1 = a claim still to spot here, 2 = a clue still to find here, 0 = neither.</summary>
        public Func<Inter, int> MarkKind;

        public void Show(bool on) { canvas.gameObject.SetActive(on); }
        public void SetHud(string p, string t, string g) { place.text = p; time.text = t; goal.text = g; goal.gameObject.SetActive(A.Has(g)); }
        public void SetMoney(string m, string s, string c, string e)
        {
            money.text = m; spotted.text = s; spotted.gameObject.SetActive(A.Has(s)); clues.text = c; clues.gameObject.SetActive(A.Has(c));
            evening.text = e; evening.gameObject.SetActive(A.Has(e));
        }

        // ---------- dialogue ----------
        public void Say(Line[] ls, Action done)
        {
            if (ls == null || ls.Length == 0) { if (done != null) done(); return; }
            lines = new List<Line>(ls); li = 0; dlgDone = done; Talking = true;
            dlg.gameObject.SetActive(true); prompt.gameObject.SetActive(false);
            ShowLine();
        }
        void ShowLine()
        {
            Line l = lines[li];
            dlgWho.text = l.who; dlgLine.text = UIKit.Parse(l.text).text;
            UIKit.SetBtnLabel(dlgNext, li < lines.Count - 1 ? "Continue" : "Close");
            if (onSpeak != null) onSpeak(l.who);
        }
        public void Next()
        {
            if (!Talking) return;
            li++;
            if (li >= lines.Count) { dlg.gameObject.SetActive(false); Talking = false; Action d = dlgDone; dlgDone = null; if (d != null) d(); }
            else { Synth.Sfx("click"); ShowLine(); }
        }

        // ---------- per-frame overlays ----------
        Vector2 ToCanvas(Vector3 screen) { float s = canvas.scaleFactor > 0 ? canvas.scaleFactor : 1f; return new Vector2(screen.x / s, screen.y / s); }

        public void UpdateWorld(Camera cam, SceneDef sc, bool show, Func<Inter, bool> active, Inter near, Inter hover, string goalId, bool locked, float t)
        {
            if (InputBridge.Down(KeyCode.H)) camHelpRect.gameObject.SetActive(!camHelpRect.gameObject.activeSelf);
            if (sc != null && (!camHelpSet || camHelpOutdoor != sc.outdoor))
            {
                camHelpSet = true; camHelpOutdoor = sc.outdoor;
                camHelp.text = "Drag with the mouse · Q / R: turn\nWheel: zoom in and out\nC: close-up" + (sc.outdoor ? "\n<b>V</b> (or the wheel all the way out): <b>bird's-eye view of the whole town</b>" : "");
            }
            labelsRoot.gameObject.SetActive(show); marks.gameObject.SetActive(show);
            if (!show || sc == null) { prompt.gameObject.SetActive(false); edge.gameObject.SetActive(false); hoverTip.gameObject.SetActive(false); return; }
            float sw = Screen.width, sh = Screen.height;
            // place labels
            int n = 0;
            foreach (KeyValuePair<string, Vector3> kv in sc.labels)
            {
                Text lb = n < labelPool.Count ? labelPool[n] : NewLabel(); n++;
                Vector3 p = cam.WorldToScreenPoint(kv.Value);
                bool vis = p.z > 0 && p.x > -80 && p.x < sw + 80 && p.y > -40 && p.y < sh + 40;
                lb.gameObject.SetActive(vis);
                if (!vis) continue;
                lb.text = kv.Key; lb.rectTransform.anchoredPosition = ToCanvas(p);
                float ov = Game.I != null && Game.I.Rig != null ? Game.I.Rig.Overview : 0f;   // the bird's-eye view keeps the names readable
                Color c = lb.color; c.a = sc.outdoor ? Mathf.Max(Mathf.Clamp01(1.25f - p.z / 46f), ov) : 0.85f; lb.color = c;
            }
            for (int i = n; i < labelPool.Count; i++) labelPool[i].gameObject.SetActive(false);
            // markers
            int m = 0; Inter goalI = null; bool goalVisible = false;
            foreach (Inter it in sc.inter)
            {
                bool isGoal = goalId != null && it.id == goalId;
                if (isGoal && active(it)) goalI = it;
                if (!it.mark || !active(it)) continue;
                Vector3 p = cam.WorldToScreenPoint(it.at);
                if (p.z <= 0 || p.x < -30 || p.x > sw + 30 || p.y < -30 || p.y > sh + 30) continue;
                RectTransform mk = m < markPool.Count ? markPool[m] : NewMark(); m++;
                mk.gameObject.SetActive(true);
                float bob = Mathf.Sin(t * 3f + it.at.x) * 4f;
                Vector2 cp = ToCanvas(p); mk.anchoredPosition = new Vector2(cp.x, cp.y + 10 + bob);
                Image im = mk.GetComponent<Image>();
                float a = sc.outdoor ? Mathf.Clamp(1.3f - p.z / 40f, 0.25f, 1f) : 1f;
                // colour code: amber = where to go now, teal = a door, orange = a health claim still to spot,
                // pink = a mystery clue still to find, white = anything else
                int kind = MarkKind != null ? MarkKind(it) : 0;
                Color baseC = isGoal ? UIKit.Amber : (it.door != null ? UIKit.Hex("#9ff0e6") : kind == 2 ? ClueC : kind == 1 ? ClaimC : UIKit.White);
                im.color = new Color(baseC.r, baseC.g, baseC.b, locked ? 0.35f : a);
                float s = (isGoal ? 1.35f + Mathf.Sin(t * 5f) * 0.12f : 1f) * (near == it || hover == it ? 1.25f : 1f);
                mk.localScale = new Vector3(s, s, 1);
                Text lab = mk.GetComponentInChildren<Text>(true);
                bool showLab = isGoal || near == it || hover == it;
                lab.gameObject.SetActive(showLab); if (showLab) lab.text = it.label;
                if (isGoal) goalVisible = true;
            }
            for (int i = m; i < markPool.Count; i++) markPool[i].gameObject.SetActive(false);
            // edge arrow towards an off-screen goal
            bool showEdge = false;
            if (goalI != null && !goalVisible && !locked)
            {
                Vector3 p = cam.WorldToScreenPoint(goalI.at);
                float cx = sw / 2, cy = sh / 2, dx = p.x - cx, dy = p.y - cy;
                if (p.z < 0) { dx = -dx; dy = -dy; if (Mathf.Abs(dy) < 1) dy = -1; }
                if (p.z < 0 || p.x < 0 || p.x > sw || p.y < 0 || p.y > sh)
                {
                    float mg = 80f, s = Mathf.Min((cx - mg) / Mathf.Max(1e-3f, Mathf.Abs(dx)), (cy - mg) / Mathf.Max(1e-3f, Mathf.Abs(dy)));
                    edge.anchoredPosition = ToCanvas(new Vector3(cx + dx * s, cy + dy * s, 0));
                    edgeArrow.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
                    edgeText.text = goalI.label; showEdge = true;
                }
            }
            edge.gameObject.SetActive(showEdge);
            // the "E" prompt near the closest thing
            if (near != null && !locked && !Talking)
            {
                Vector3 p = cam.WorldToScreenPoint(near.at);
                prompt.gameObject.SetActive(true); promptText.text = near.label;
                Vector2 cp = p.z > 0 ? ToCanvas(p) : new Vector2(960, 200);
                prompt.anchoredPosition = new Vector2(cp.x, cp.y - 26);
            }
            else prompt.gameObject.SetActive(false);
            // hover name
            if (hover != null && !locked && !Talking)
            {
                hoverTip.gameObject.SetActive(true); hoverTip.text = hover.label;
                Vector2 mp = ToCanvas(InputBridge.Mouse); hoverTip.rectTransform.anchoredPosition = new Vector2(mp.x + 18, mp.y - 14);
            }
            else hoverTip.gameObject.SetActive(false);
        }

        Text NewLabel()
        {
            Text t = UIKit.Label(labelsRoot, "", 22, UIKit.White, UIKit.Bold, TextAnchor.LowerCenter);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            RectTransform r = t.rectTransform; r.anchorMin = r.anchorMax = Vector2.zero; r.pivot = new Vector2(0.5f, 0); r.sizeDelta = new Vector2(300, 30);
            Outline o = t.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, 0.7f); o.effectDistance = new Vector2(1.5f, -1.5f);
            labelPool.Add(t); return t;
        }
        RectTransform NewMark()
        {
            Image im = UIKit.Panel(marks, "Mark", UIKit.White, false);
            im.sprite = UIKit.Round; im.type = Image.Type.Simple; im.raycastTarget = false;
            RectTransform r = im.rectTransform; r.anchorMin = r.anchorMax = Vector2.zero; r.pivot = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(20, 20);
            r.localRotation = Quaternion.Euler(0, 0, 45);
            Text t = UIKit.Label(r, "", 19, UIKit.White, UIKit.Semi, TextAnchor.LowerCenter); t.horizontalOverflow = HorizontalWrapMode.Overflow;
            RectTransform tr = t.rectTransform; tr.anchorMin = tr.anchorMax = new Vector2(0.5f, 0.5f); tr.pivot = new Vector2(0.5f, 0); tr.sizeDelta = new Vector2(360, 28);
            tr.localRotation = Quaternion.Euler(0, 0, -45); tr.anchoredPosition = new Vector2(16, 16);
            Outline o = t.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, 0.8f); o.effectDistance = new Vector2(1.5f, -1.5f);
            markPool.Add(r); return r;
        }
    }
}
