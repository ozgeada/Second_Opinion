// Second Opinion - small uGUI toolkit: fonts, rounded panels, buttons, scroll areas, layouts.
// Everything is created from code, so the project needs no prefabs or scenes edited by hand.
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SecondOpinion
{
    public static class UIKit
    {
        static Font bold, medium, regular, semi;
        public static Font Bold { get { return bold != null ? bold : (bold = LoadFont("Fonts/Poppins-Bold")); } }
        public static Font Medium { get { return medium != null ? medium : (medium = LoadFont("Fonts/Poppins-Medium")); } }
        public static Font Regular { get { return regular != null ? regular : (regular = LoadFont("Fonts/Inter-Regular")); } }
        public static Font Semi { get { return semi != null ? semi : (semi = LoadFont("Fonts/Inter-SemiBold")); } }
        static Font LoadFont(string path)
        {
            Font f = Resources.Load<Font>(path);
            if (f == null) { Debug.LogWarning("Second Opinion: font " + path + " missing, using a built-in font."); f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
            return f;
        }

        // palette (sRGB)
        public static readonly Color Ink = Hex("#1d2a2a"), Ink2 = Hex("#4a5a58"), Paper = Hex("#fbf8f1"), Paper2 = Hex("#f1ebdf"), Teal = Hex("#2a7f7a"), TealD = Hex("#1d5f5b"),
            Amber = Hex("#e3a33a"), Red = Hex("#c0392b"), Green = Hex("#2e8b57"), Night = Hex("#14202a"), Claim = Hex("#b5541d"), Line = Hex("#d9d1c2"), White = Color.white,
            Dim = new Color(0.05f, 0.08f, 0.1f, 0.62f), Glass = new Color(0.08f, 0.12f, 0.15f, 0.86f), Cream = Hex("#fff6e2");
        public static Color Hex(string h) { Color c; return ColorUtility.TryParseHtmlString(h, out c) ? c : Color.magenta; }
        public static string Html(Color c) { return "#" + ColorUtility.ToHtmlStringRGB(c); }

        // ---------- sprites ----------
        static Sprite round, circle, frame;
        public static Sprite Round { get { return round != null ? round : (round = MakeRound(64, 18, false)); } }
        public static Sprite Circle { get { return circle != null ? circle : (circle = MakeRound(64, 32, false)); } }
        public static Sprite Frame { get { return frame != null ? frame : (frame = MakeRound(64, 20, true)); } }
        static Sprite MakeRound(int size, int rad, bool outline)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, rad, size - rad), cy = Mathf.Clamp(y + 0.5f, rad, size - rad);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    float a = Mathf.Clamp01(rad - d + 0.5f);
                    if (outline) a *= Mathf.Clamp01(d - (rad - 5f) + 0.5f);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px); t.Apply();
            return Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(rad, rad, rad, rad));
        }

        // ---------- canvas ----------
        public static Canvas MakeCanvas(string name, int order)
        {
            GameObject go = new GameObject(name);
            Canvas c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            CanvasScaler s = go.AddComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            s.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return c;
        }
        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
        public static bool PointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        // ---------- rect helpers ----------
        public static RectTransform RT(GameObject go) { RectTransform r = go.GetComponent<RectTransform>(); return r != null ? r : go.AddComponent<RectTransform>(); }
        public static RectTransform Node(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }
        public static RectTransform Stretch(RectTransform r, float l = 0, float t = 0, float rr = 0, float b = 0)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(0.5f, 0.5f);
            r.offsetMin = new Vector2(l, b); r.offsetMax = new Vector2(-rr, -t);
            return r;
        }
        /// <summary>Anchor to a corner/edge: ax, ay in 0..1, size, then position offset from that anchor.</summary>
        public static RectTransform Place(RectTransform r, float ax, float ay, float w, float h, float x, float y)
        {
            r.anchorMin = r.anchorMax = new Vector2(ax, ay); r.pivot = new Vector2(ax, ay);
            r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, y);
            return r;
        }

        public static Image Panel(Transform parent, string name, Color c, bool rounded = true)
        {
            RectTransform r = Node(parent, name);
            Image im = r.gameObject.AddComponent<Image>();
            im.color = c;
            if (rounded) { im.sprite = Round; im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 1f; }
            return im;
        }

        public static Text Label(Transform parent, string text, int size, Color color, Font font = null, TextAnchor align = TextAnchor.UpperLeft)
        {
            RectTransform r = Node(parent, "Text");
            Text t = r.gameObject.AddComponent<Text>();
            t.font = font != null ? font : Regular;
            t.fontSize = size; t.color = color; t.text = text; t.alignment = align;
            t.supportRichText = true; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = 1.08f; t.raycastTarget = false;
            return t;
        }

        public class Style { public Color bg = Teal, fg = White; public int size = 22; public Font font; public float h = 48, padX = 18; public bool outline; }
        public static readonly Style Primary = new Style();
        public static readonly Style Ghost = new Style { bg = new Color(1, 1, 1, 0.0f), fg = Teal, outline = true };
        public static readonly Style Chip = new Style { bg = Hex("#e9f2f0"), fg = Ink, size = 19, h = 40, padX = 14 };
        public static readonly Style Danger = new Style { bg = Hex("#f6e1dc"), fg = Hex("#8a2b1f"), size = 19, h = 40, padX = 14 };
        public static readonly Style Big = new Style { bg = Teal, fg = White, size = 26, h = 62, padX = 30 };

        public static Button Btn(Transform parent, string label, Action onClick, Style st = null, float minW = 0)
        {
            if (st == null) st = Primary;
            Image im = Panel(parent, "Btn", st.bg);
            if (st.outline) { im.sprite = Frame; im.color = st.fg; }
            Button b = im.gameObject.AddComponent<Button>();
            ColorBlock cb = b.colors; cb.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1); cb.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1); cb.disabledColor = new Color(0.75f, 0.75f, 0.75f, 0.55f); cb.fadeDuration = 0.08f; b.colors = cb;
            Text t = Label(im.transform, label, st.size, st.fg, st.font ?? Semi, TextAnchor.MiddleCenter);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(t.rectTransform, st.padX, 2, st.padX, 2);
            LayoutElement le = im.gameObject.AddComponent<LayoutElement>();
            le.minHeight = st.h; le.preferredHeight = st.h;
            le.preferredWidth = Mathf.Max(minW, t.preferredWidth + st.padX * 2f + 4f);
            le.minWidth = Mathf.Min(le.preferredWidth, 80f);
            if (onClick != null) b.onClick.AddListener(() => { Synth.Sfx("click"); onClick(); });
            return b;
        }
        public static Text BtnText(Button b) { return b.GetComponentInChildren<Text>(); }
        public static void SetBtnLabel(Button b, string s)
        {
            Text t = BtnText(b); if (t == null) return; t.text = s;
            LayoutElement le = b.GetComponent<LayoutElement>(); if (le != null) le.preferredWidth = Mathf.Max(le.minWidth, t.preferredWidth + 40f);
        }

        public static LayoutElement LE(Component c, float prefW = -1, float prefH = -1, float flexW = -1, float flexH = -1, float minH = -1)
        {
            LayoutElement le = c.GetComponent<LayoutElement>(); if (le == null) le = c.gameObject.AddComponent<LayoutElement>();
            if (prefW >= 0) le.preferredWidth = prefW; if (prefH >= 0) le.preferredHeight = prefH;
            if (flexW >= 0) le.flexibleWidth = flexW; if (flexH >= 0) le.flexibleHeight = flexH; if (minH >= 0) le.minHeight = minH;
            return le;
        }
        public static VerticalLayoutGroup V(Component c, float spacing, int pad = 0, TextAnchor align = TextAnchor.UpperLeft)
        {
            VerticalLayoutGroup g = c.gameObject.AddComponent<VerticalLayoutGroup>();
            g.spacing = spacing; g.padding = new RectOffset(pad, pad, pad, pad); g.childAlignment = align;
            g.childControlWidth = true; g.childControlHeight = true; g.childForceExpandWidth = true; g.childForceExpandHeight = false;
            return g;
        }
        public static HorizontalLayoutGroup H(Component c, float spacing, int pad = 0, TextAnchor align = TextAnchor.MiddleLeft)
        {
            HorizontalLayoutGroup g = c.gameObject.AddComponent<HorizontalLayoutGroup>();
            g.spacing = spacing; g.padding = new RectOffset(pad, pad, pad, pad); g.childAlignment = align;
            g.childControlWidth = true; g.childControlHeight = true; g.childForceExpandWidth = false; g.childForceExpandHeight = false;
            return g;
        }
        public static FlowLayoutGroup Flow(Component c, float sx = 8, float sy = 8)
        {
            FlowLayoutGroup f = c.gameObject.AddComponent<FlowLayoutGroup>(); f.spacingX = sx; f.spacingY = sy; return f;
        }
        public static ContentSizeFitter FitV(Component c)
        {
            ContentSizeFitter f = c.gameObject.AddComponent<ContentSizeFitter>();
            f.verticalFit = ContentSizeFitter.FitMode.PreferredSize; f.horizontalFit = ContentSizeFitter.FitMode.Unconstrained; return f;
        }

        /// <summary>A vertical scroll area; returns the ScrollRect, content is a vertical layout.</summary>
        public static ScrollRect Scroll(Transform parent, out RectTransform content, float spacing = 10, int pad = 14)
        {
            RectTransform r = Node(parent, "Scroll");
            Image bg = r.gameObject.AddComponent<Image>(); bg.color = new Color(1, 1, 1, 0.001f);
            ScrollRect sr = r.gameObject.AddComponent<ScrollRect>();
            RectTransform vp = Node(r, "Viewport"); Stretch(vp);
            vp.gameObject.AddComponent<RectMask2D>();
            Image vpi = vp.gameObject.AddComponent<Image>(); vpi.color = new Color(1, 1, 1, 0.001f);
            content = Node(vp, "Content");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = new Vector2(0, 0); content.offsetMax = new Vector2(0, 0);
            VerticalLayoutGroup g = V(content, spacing, pad); g.childForceExpandWidth = true;
            FitV(content);
            sr.viewport = vp; sr.content = content; sr.horizontal = false; sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped; sr.scrollSensitivity = 32f; sr.inertia = true;
            return sr;
        }
        public static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) { GameObject g = t.GetChild(i).gameObject; g.SetActive(false); UnityEngine.Object.Destroy(g); }
        }

        // ---------- rich text from the dialogue banks ----------
        static readonly Regex TermRx = new Regex(@"\[\[(\w+)\|([^\]]+)\]\]");
        static readonly Regex ClaimRx = new Regex(@"\{\{(\w+)\|([^}]+)\}\}");
        public class Parsed { public string text; public List<KeyValuePair<string, string>> terms = new List<KeyValuePair<string, string>>(); public List<KeyValuePair<string, string>> claims = new List<KeyValuePair<string, string>>(); }
        /// <summary>Turns [[term|label]] and {{claim|label}} into coloured text and lists them.</summary>
        public static Parsed Parse(string s, string selectedClaim = null, HashSet<string> linked = null)
        {
            Parsed p = new Parsed();
            if (string.IsNullOrEmpty(s)) { p.text = ""; return p; }
            string outS = TermRx.Replace(s, m =>
            {
                p.terms.Add(new KeyValuePair<string, string>(m.Groups[1].Value, m.Groups[2].Value));
                return "<color=#1f6f8b><b>" + m.Groups[2].Value + "</b></color>";
            });
            outS = ClaimRx.Replace(outS, m =>
            {
                string id = m.Groups[1].Value;
                p.claims.Add(new KeyValuePair<string, string>(id, m.Groups[2].Value));
                string col = linked != null && linked.Contains(id) ? "#8a8a8a" : (selectedClaim == id ? "#d4880f" : "#b5541d");
                return "<color=" + col + "><b>" + m.Groups[2].Value + "</b></color>";
            });
            p.text = outS;
            return p;
        }
        public static string Plain(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return ClaimRx.Replace(TermRx.Replace(s, "$2"), "$2");
        }
        public static string Money(int v) { return v >= 0 ? "€" + v : "−€" + (-v); }
        public static string Signed(int v) { return v >= 0 ? "+€" + v : "−€" + (-v); }
        public static string Clock(int m) { return (m / 60).ToString("00") + ":" + (m % 60).ToString("00"); }
    }

}
