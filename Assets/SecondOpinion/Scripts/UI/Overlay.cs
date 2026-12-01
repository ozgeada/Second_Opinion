// Second Opinion - everything that floats above the world: modals, tips, Dr. Benassi's coaching,
// term cards, full-screen sheets (title, intake, report, end of day), cutscene frames and fades.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SecondOpinion
{
    public class Overlay
    {
        public Canvas canvas;
        RectTransform root;
        // modal
        Image dim; RectTransform card, body, buttons; Text modalTitle; public bool ModalOpen, ModalSticky; Action onModalClose;
        public RectTransform ModalCard { get { return card; } }
        // sheet
        RectTransform sheet, sheetContent; ScrollRect sheetScroll; public bool SheetOpen;
        // toast
        RectTransform toast; Text toastText; Action toastOk, toastOff;
        // coach
        RectTransform coach; Text coachWho, coachText; Button coachBtn; Action coachOk; Image coachPortrait; Text coachInit;
        Image hlFrame; RectTransform hlTarget;
        // term card
        RectTransform termCard; Text termText; float termHideAt = -1;
        // flash and fade
        Text flash; float flashUntil; Image fade; float fadeA, fadeTarget; Action fadeMid; bool fadeHeld;
        // cutscene layer
        public RectTransform cut;

        public Overlay()
        {
            canvas = UIKit.MakeCanvas("Overlay", 20);
            root = canvas.GetComponent<RectTransform>();
            // sheet (full screen)
            Image sh = UIKit.Panel(root, "Sheet", UIKit.Hex("#efe8da"), false); sheet = UIKit.Stretch(sh.rectTransform);
            sheetScroll = UIKit.Scroll(sheet, out sheetContent, 18, 0); UIKit.Stretch(sheetScroll.GetComponent<RectTransform>());
            VerticalLayoutGroup sv = sheetContent.GetComponent<VerticalLayoutGroup>(); sv.padding = new RectOffset(360, 360, 70, 90);
            sheet.gameObject.SetActive(false);
            // cutscene layer
            Image cb = UIKit.Panel(root, "Cutscene", UIKit.Hex("#0b1016"), false); cut = UIKit.Stretch(cb.rectTransform); cut.gameObject.SetActive(false);
            // modal
            dim = UIKit.Panel(root, "Dim", UIKit.Dim, false); UIKit.Stretch(dim.rectTransform); dim.raycastTarget = true;
            Image cd = UIKit.Panel(dim.transform, "Card", UIKit.Paper);
            card = cd.rectTransform; card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f); card.pivot = new Vector2(0.5f, 0.5f);
            UIKit.V(cd, 14, 30); UIKit.FitV(cd).horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            modalTitle = UIKit.Label(card, "", 34, UIKit.Ink, UIKit.Bold);
            body = UIKit.Node(card, "Body"); UIKit.V(body, 12);
            buttons = UIKit.Node(card, "Buttons"); HorizontalLayoutGroup bh = UIKit.H(buttons, 12); bh.childAlignment = TextAnchor.MiddleRight;
            dim.gameObject.SetActive(false);
            // toast
            Image tb = UIKit.Panel(root, "Toast", UIKit.Glass); toast = UIKit.Place(tb.rectTransform, 0, 0, 560, 10, 28, 28);
            UIKit.V(tb, 10, 20); UIKit.FitV(tb);
            Text tk = UIKit.Label(toast, "TIP", 17, UIKit.Amber, UIKit.Bold);
            toastText = UIKit.Label(toast, "", 22, UIKit.White, UIKit.Regular);
            RectTransform trow = UIKit.Node(toast, "Row"); UIKit.H(trow, 12);
            UIKit.Btn(trow, "OK", () => { Action a = toastOk; HideToast(); if (a != null) a(); }, UIKit.Primary, 110);
            UIKit.Btn(trow, "Turn off tips", () => { Action a = toastOff; HideToast(); if (a != null) a(); }, new UIKit.Style { bg = new Color(1, 1, 1, 0.12f), fg = UIKit.White, size = 18, h = 44 });
            toast.gameObject.SetActive(false); tk.raycastTarget = false;
            // coach
            Image cc = UIKit.Panel(root, "Coach", UIKit.Hex("#fff9ee")); coach = UIKit.Place(cc.rectTransform, 0.5f, 1, 800, 10, 80, -100);
            HorizontalLayoutGroup ch = UIKit.H(cc, 18, 18, TextAnchor.UpperLeft); ch.childForceExpandHeight = false; UIKit.FitV(cc);
            Image pr = UIKit.Panel(coach, "Portrait", UIKit.Teal); pr.sprite = UIKit.Circle; UIKit.LE(pr, 72, 72);
            coachPortrait = pr; coachInit = UIKit.Label(pr.transform, "DB", 26, UIKit.White, UIKit.Bold, TextAnchor.MiddleCenter); UIKit.Stretch(coachInit.rectTransform);
            RectTransform col = UIKit.Node(coach, "Col"); UIKit.V(col, 8); UIKit.LE(col, -1, -1, 1);
            coachWho = UIKit.Label(col, "Dr. Benassi", 18, UIKit.Teal, UIKit.Bold);
            coachText = UIKit.Label(col, "", 23, UIKit.Ink, UIKit.Regular);
            RectTransform crow = UIKit.Node(col, "Row"); UIKit.H(crow, 10);
            coachBtn = UIKit.Btn(crow, "Got it", () => { Action a = coachOk; coachOk = null; if (a != null) a(); }, UIKit.Primary, 130);
            coach.gameObject.SetActive(false);
            hlFrame = UIKit.Panel(root, "Highlight", UIKit.Amber); hlFrame.sprite = UIKit.Frame; hlFrame.raycastTarget = false; hlFrame.gameObject.SetActive(false);
            // term card
            Image tc = UIKit.Panel(root, "Term", UIKit.Hex("#16232b")); termCard = tc.rectTransform; termCard.anchorMin = termCard.anchorMax = Vector2.zero; termCard.pivot = new Vector2(0, 1);
            termCard.sizeDelta = new Vector2(420, 10); UIKit.V(tc, 6, 18); UIKit.FitV(tc); tc.raycastTarget = false;
            termText = UIKit.Label(termCard, "", 20, UIKit.White, UIKit.Regular);
            termCard.gameObject.SetActive(false);
            // flash
            flash = UIKit.Label(root, "", 26, UIKit.White, UIKit.Semi, TextAnchor.MiddleCenter);
            UIKit.Place(flash.rectTransform, 0.5f, 1, 1100, 60, 0, -150);
            Outline ol = flash.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0, 0, 0, 0.75f); ol.effectDistance = new Vector2(2, -2);
            flash.gameObject.SetActive(false);
            // fade
            fade = UIKit.Panel(root, "Fade", Color.black, false); UIKit.Stretch(fade.rectTransform); fade.raycastTarget = false; fade.color = new Color(0, 0, 0, 0);
        }

        // ---------- modal ----------
        public RectTransform Modal(string title, float width = 820, bool sticky = false, Action onClose = null)
        {
            UIKit.Clear(body); UIKit.Clear(buttons);
            card.sizeDelta = new Vector2(width, card.sizeDelta.y);
            modalTitle.text = title ?? ""; modalTitle.gameObject.SetActive(A.Has(title));
            ModalOpen = true; ModalSticky = sticky; onModalClose = onClose;
            dim.gameObject.SetActive(true); dim.transform.SetAsLastSibling();
            toast.SetAsLastSibling(); coach.SetAsLastSibling(); hlFrame.transform.SetAsLastSibling(); termCard.SetAsLastSibling(); flash.transform.SetAsLastSibling(); fade.transform.SetAsLastSibling();
            buttons.gameObject.SetActive(true);
            return body;
        }
        public RectTransform ModalButtons { get { return buttons; } }
        public Button ModalButton(string label, Action a, UIKit.Style st = null) { return UIKit.Btn(buttons, label, a, st ?? UIKit.Primary, 150); }
        public void CloseModal()
        {
            if (!ModalOpen) return;
            ModalOpen = false; ModalSticky = false; dim.gameObject.SetActive(false); HideTerm();
            Action a = onModalClose; onModalClose = null; if (a != null) a();
        }

        // ---------- content helpers ----------
        public Text P(Transform parent, string text, int size = 22, Color? c = null, Font f = null)
        {
            UIKit.Parsed p = UIKit.Parse(text);
            Text t = UIKit.Label(parent, p.text, size, c ?? UIKit.Ink, f ?? UIKit.Regular);
            if (p.terms.Count > 0) TermPills(parent, p.terms);
            return t;
        }
        public void TermPills(Transform parent, List<KeyValuePair<string, string>> terms)
        {
            RectTransform row = UIKit.Node(parent, "Terms"); UIKit.Flow(row, 6, 6);
            foreach (KeyValuePair<string, string> kv in terms) TermPill(row, kv.Key, kv.Value);
        }
        public void TermPill(Transform parent, string id, string label)
        {
            Button b = UIKit.Btn(parent, "<b>i</b>  " + label, null, new UIKit.Style { bg = UIKit.Hex("#e3eff4"), fg = UIKit.Hex("#1f6f8b"), size = 17, h = 32, padX = 10 });
            Hover h = b.gameObject.AddComponent<Hover>();
            string tid = id;
            h.onEnter = () => ShowTerm(tid, b.GetComponent<RectTransform>());
            h.onExit = () => { termHideAt = Time.unscaledTime + 0.25f; };
            b.onClick.AddListener(() => ShowTerm(tid, b.GetComponent<RectTransform>()));
        }
        public Image Rule(Transform parent) { Image i = UIKit.Panel(parent, "Rule", UIKit.Line, false); UIKit.LE(i, -1, 2); return i; }
        public Text Kicker(Transform parent, string s, Color? c = null) { return UIKit.Label(parent, s.ToUpperInvariant(), 17, c ?? UIKit.Teal, UIKit.Bold); }
        public RectTransform Card(Transform parent, Color bg, int pad = 18)
        {
            Image i = UIKit.Panel(parent, "Card", bg); UIKit.V(i, 8, pad); return i.rectTransform;
        }
        public RectTransform Row(Transform parent, float spacing = 12)
        {
            RectTransform r = UIKit.Node(parent, "Row"); UIKit.H(r, spacing); return r;
        }
        /// <summary>Label on the left, value on the right (tables and ledgers).</summary>
        public void Pair(Transform parent, string left, string right, int size = 22, Font f = null, Color? c = null)
        {
            RectTransform r = UIKit.Node(parent, "Pair"); HorizontalLayoutGroup h = UIKit.H(r, 10); h.childForceExpandWidth = false;
            Text a = UIKit.Label(r, left, size, c ?? UIKit.Ink, f ?? UIKit.Regular); UIKit.LE(a, -1, -1, 1);
            Text b = UIKit.Label(r, right, size, c ?? UIKit.Ink, f ?? UIKit.Semi, TextAnchor.UpperRight); b.horizontalOverflow = HorizontalWrapMode.Overflow; UIKit.LE(b, 160);
        }

        // ---------- full-screen sheet ----------
        public RectTransform Sheet()
        {
            UIKit.Clear(sheetContent);
            sheet.gameObject.SetActive(true); SheetOpen = true;
            sheet.SetSiblingIndex(0);
            sheetScroll.verticalNormalizedPosition = 1f;
            return sheetContent;
        }
        public void SheetPadding(int side) { VerticalLayoutGroup sv = sheetContent.GetComponent<VerticalLayoutGroup>(); sv.padding = new RectOffset(side, side, 70, 90); }
        public void CloseSheet() { sheet.gameObject.SetActive(false); SheetOpen = false; }
        public void SheetTransparent(bool t) { sheet.GetComponent<Image>().color = t ? new Color(0.94f, 0.91f, 0.85f, 0.0f) : UIKit.Hex("#efe8da"); }

        // ---------- tips ----------
        public bool ToastOpen { get { return toast.gameObject.activeSelf; } }
        public void Toast(string text, Action ok, Action off)
        {
            toastText.text = text; toastOk = ok; toastOff = off;
            toast.gameObject.SetActive(true); toast.SetAsLastSibling(); fade.transform.SetAsLastSibling();
            Synth.Sfx("pop");
        }
        public void HideToast() { toast.gameObject.SetActive(false); }

        // ---------- coach (Day 0) ----------
        public void Coach(string who, string text, bool button, Action ok)
        {
            coach.gameObject.SetActive(true);
            bool tip = who == "Tip";
            coachWho.text = tip ? "TIP" : who; coachWho.color = tip ? UIKit.Amber : UIKit.Teal;
            coachPortrait.color = tip ? UIKit.Amber : UIKit.Teal; coachInit.text = tip ? "?" : "DB";
            coachText.text = UIKit.Parse(text).text;
            coachBtn.gameObject.SetActive(button); coachOk = ok;
            coach.SetAsLastSibling(); hlFrame.transform.SetAsLastSibling(); fade.transform.SetAsLastSibling();
        }
        public void CoachHide() { coach.gameObject.SetActive(false); Highlight(null); }
        public void CoachTop(bool top) { UIKit.Place(coach, 0.5f, top ? 1 : 0, 800, coach.sizeDelta.y, 80, top ? -100 : 470); }
        public void Highlight(RectTransform target) { hlTarget = target; hlFrame.gameObject.SetActive(target != null); }

        // ---------- term card ----------
        public void ShowTerm(string id, RectTransform near)
        {
            TermData t = Game.I.Data.Term(id); if (t == null) return;
            string s = "<b>" + t.t + "</b>\n" + t.m;
            if (A.Has(t.r)) s += "\n<color=#9fd8d0>" + t.r + "</color>";
            if (A.Has(t.w)) s += "\n<i>" + t.w + "</i>";
            if (A.Has(t.s)) s += "\n<size=16><color=#8aa0a8>Source: " + t.s + "</color></size>";
            termText.text = s;
            termCard.gameObject.SetActive(true); termCard.SetAsLastSibling(); termHideAt = -1;
            Vector3[] wc = new Vector3[4]; near.GetWorldCorners(wc);
            float sc = canvas.scaleFactor > 0 ? canvas.scaleFactor : 1f;
            Vector2 p = new Vector2(wc[0].x / sc, wc[0].y / sc - 6);
            float w = 420f, refW = Screen.width / sc;
            p.x = Mathf.Clamp(p.x, 10, refW - w - 10);
            if (p.y < 260) p.y = wc[1].y / sc + 240;
            termCard.anchoredPosition = p;
            Game.I.Tut.Fire("term");
        }
        public void HideTerm() { termCard.gameObject.SetActive(false); }

        // ---------- flash, fade ----------
        public void Flash(string msg, float secs = 3.2f) { flash.text = msg; flash.gameObject.SetActive(true); flashUntil = Time.unscaledTime + secs; flash.transform.SetAsLastSibling(); }
        public bool Fading { get { return fadeTarget > 0 || fadeA > 0.01f; } }
        /// <summary>Fade to black, run mid, fade back in.</summary>
        public void FadeThrough(Action mid, float hold = 0f) { fadeTarget = 1f; fadeMid = mid; fadeHeld = false; holdT = hold; }
        float holdT;

        public void Tick()
        {
            float dt = Time.unscaledDeltaTime;
            if (flash.gameObject.activeSelf && Time.unscaledTime > flashUntil) flash.gameObject.SetActive(false);
            if (termHideAt > 0 && Time.unscaledTime > termHideAt) { termHideAt = -1; HideTerm(); }
            // fade
            if (fadeTarget > fadeA) { fadeA = Mathf.Min(fadeTarget, fadeA + dt / 0.28f); if (fadeA >= 1f && fadeMid != null && !fadeHeld) { fadeHeld = true; Action m = fadeMid; fadeMid = null; try { m(); } catch (Exception e) { Debug.LogException(e); } } }
            else if (fadeA >= 1f && fadeHeld) { holdT -= dt; if (holdT <= 0) { fadeTarget = 0; fadeHeld = false; } }
            else if (fadeTarget < fadeA) fadeA = Mathf.Max(0, fadeA - dt / 0.35f);
            fade.color = new Color(0, 0, 0, fadeA);
            fade.raycastTarget = fadeA > 0.5f;
            // highlight frame follows its target and pulses
            if (hlTarget != null && hlTarget.gameObject.activeInHierarchy)
            {
                Vector3[] wc = new Vector3[4]; hlTarget.GetWorldCorners(wc);
                float sc = canvas.scaleFactor > 0 ? canvas.scaleFactor : 1f;
                RectTransform hr = hlFrame.rectTransform; hr.anchorMin = hr.anchorMax = Vector2.zero; hr.pivot = Vector2.zero;
                float pad = 8 + Mathf.Sin(Time.unscaledTime * 5f) * 3f;
                hr.anchoredPosition = new Vector2(wc[0].x / sc - pad, wc[0].y / sc - pad);
                hr.sizeDelta = new Vector2((wc[2].x - wc[0].x) / sc + pad * 2, (wc[2].y - wc[0].y) / sc + pad * 2);
                hlFrame.gameObject.SetActive(true);
                hlFrame.color = new Color(UIKit.Amber.r, UIKit.Amber.g, UIKit.Amber.b, 0.75f + Mathf.Sin(Time.unscaledTime * 5f) * 0.25f);
                hlFrame.transform.SetAsLastSibling(); fade.transform.SetAsLastSibling();
            }
            else hlFrame.gameObject.SetActive(false);
        }
    }
}
