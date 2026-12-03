// Second Opinion - paints signs, posters and pictures.
// Shapes become flat coloured polygons; words become small world-space UI texts.
// Coordinates follow the web demo's canvas textures: pixels, origin top-left.
using UnityEngine;
using UnityEngine.UI;

namespace SecondOpinion
{
    public static class SignArt
    {
        class F
        {
            public MB b; public Vector3 c, r, u, n; public float w, h, tw, th; public Vector2 mat;
            public Transform canvas; public float dim = 1f; public float layer = 0.0008f;
            public Vector3 At(float px, float py, float d) { return c + r * ((px / tw - 0.5f) * w) + u * ((0.5f - py / th) * h) + n * d; }
            float D() { layer += 0.0004f; return layer; }
            public void Rect(float x, float y, float rw, float rh, string col) { Rect(x, y, rw, rh, Pal.L(col)); }
            public void Rect(float x, float y, float rw, float rh, Color col)
            {
                float d = D();
                b.Poly(new[] { At(x, y + rh, d), At(x + rw, y + rh, d), At(x + rw, y, d), At(x, y, d) }, col, mat);
            }
            public void Grad(float x, float y, float rw, float rh, string top, string bot)
            {
                float d = D(); Color a = Pal.L(top), z = Pal.L(bot);
                b.Poly(new[] { At(x, y + rh, d), At(x + rw, y + rh, d), At(x + rw, y, d), At(x, y, d) }, a, mat, new[] { z, z, a, a });
            }
            public void Disc(float cx, float cy, float rad, string col, int seg = 16)
            {
                float d = D(); Vector3[] p = new Vector3[seg];
                for (int i = 0; i < seg; i++) { float a = i / (float)seg * Mathf.PI * 2f; p[i] = At(cx + Mathf.Cos(a) * rad, cy + Mathf.Sin(a) * rad, d); }
                b.Poly(p, Pal.L(col), mat);
            }
            public void Ring(float cx, float cy, float rad, float thick, float a0, float a1, string col, int seg = 28)
            {
                float d = D(); Color k = Pal.L(col); float r0 = rad - thick / 2f, r1 = rad + thick / 2f;
                for (int i = 0; i < seg; i++)
                {
                    float a = a0 + (a1 - a0) * i / seg, e = a0 + (a1 - a0) * (i + 1) / seg;
                    b.Poly(new[] { At(cx + Mathf.Cos(a) * r0, cy + Mathf.Sin(a) * r0, d), At(cx + Mathf.Cos(e) * r0, cy + Mathf.Sin(e) * r0, d), At(cx + Mathf.Cos(e) * r1, cy + Mathf.Sin(e) * r1, d), At(cx + Mathf.Cos(a) * r1, cy + Mathf.Sin(a) * r1, d) }, k, mat);
                }
            }
            public void Tri(float x0, float y0, float x1, float y1, float x2, float y2, string col)
            {
                float d = D(); b.Poly(new[] { At(x0, y0, d), At(x1, y1, d), At(x2, y2, d) }, Pal.L(col), mat);
            }
            public void Lines(float x, float y, float lw, int n, float gap, string col, int seed)
            {
                for (int i = 0; i < n; i++) { float v = Mathf.Sin((i + seed) * 127.1f) * 43758.5453f; v -= Mathf.Floor(v); Rect(x, y + i * gap, lw * (0.65f + 0.35f * v), 3, col); }
            }
            /// <summary>Text at canvas pixel (x, y). align: 0 centre, -1 left.</summary>
            public void T(string s, float x, float y, float px, string col, int align = 0, Font font = null, float maxW = 0)
            {
                if (canvas == null) return;
                GameObject go = new GameObject("t");
                go.transform.SetParent(canvas, false);
                Text t = go.AddComponent<Text>();
                t.font = font != null ? font : UIKit.Bold;
                t.fontSize = Mathf.Max(6, Mathf.RoundToInt(px));
                t.text = s;
                Color c0 = Pal.Hex(col); t.color = new Color(c0.r * dim, c0.g * dim, c0.b * dim, c0.a);
                t.alignment = align == 0 ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
                t.horizontalOverflow = maxW > 0 ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
                t.verticalOverflow = VerticalWrapMode.Overflow;
                t.raycastTarget = false;
                t.supportRichText = false;
                RectTransform rt = t.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(align == 0 ? 0.5f : 0f, 0.5f);
                rt.sizeDelta = new Vector2(maxW > 0 ? maxW : tw * 2f, px * 1.4f);
                rt.anchoredPosition = new Vector2(x, -y);
            }
        }

        static void Size(string art, out float tw, out float th)
        {
            switch (art)
            {
                case "clinica": case "farmacia": case "ambulatorio": tw = 512; th = 112; return;
                case "municipio": tw = 860; th = 100; return;
                case "bar": tw = 480; th = 100; return;
                case "townsign": tw = 460; th = 190; return;
                case "via": tw = 260; th = 80; return;
                case "consult": tw = 360; th = 88; return;
                case "lavoce": tw = 256; th = 64; return;
                case "news": tw = 256; th = 320; return;
                case "panacea": tw = 512; th = 336; return;
                case "poster": case "askme": tw = 256; th = 352; return;
                case "solea": tw = 384; th = 128; return;
                case "soleaWin": tw = 256; th = 304; return;
                case "care": tw = 512; th = 96; return;
                case "street": tw = 256; th = 72; return;
                case "board": tw = 384; th = 224; return;
                case "photo": tw = 128; th = 160; return;
                case "laptop": case "monitor": tw = 256; th = 160; return;
                case "clock": case "crossword": tw = 128; th = 128; return;
                case "calendar": tw = 128; th = 160; return;
                case "leaflet": tw = 128; th = 192; return;
                case "tv": tw = 160; th = 96; return;
                case "bartv": tw = 256; th = 150; return;
                case "healthday": tw = 384; th = 128; return;
                case "bacheca": tw = 320; th = 192; return;
                case "barmenu": tw = 192; th = 240; return;
                case "recipe": tw = 128; th = 96; return;
                case "diploma": tw = 160; th = 120; return;
                case "landscape": tw = 192; th = 128; return;
                case "mags": tw = 256; th = 96; return;
                case "solStand": tw = 192; th = 96; return;
                case "eyechart": tw = 128; th = 192; return;
                case "hlposter": tw = 256; th = 352; return;
                case "watercolor": tw = 192; th = 128; return;
                default: tw = 128; th = 128; return;
            }
        }

        static bool HasText(string art)
        {
            switch (art)
            {
                case "board": case "photo": case "laptop": case "crossword": case "tv": case "landscape": case "mags": case "clock": case "watercolor": return false;
                default: return true;
            }
        }

        /// <summary>Adds the sign's shapes to b (world space) and its words under parent.</summary>
        public static void Paint(SignSpot s, MB b, Transform parent, float dim, string news)
        {
            float tw, th; Size(s.art, out tw, out th);
            F f = new F { b = b, c = s.center, r = s.right, u = s.up, n = s.normal, w = s.w, h = s.h, tw = tw, th = th, mat = s.mat, dim = dim };
            if (HasText(s.art) && parent != null)
            {
                GameObject cg = new GameObject("Sign_" + s.art);
                cg.transform.SetParent(parent, false);
                Canvas cv = cg.AddComponent<Canvas>();
                cv.renderMode = RenderMode.WorldSpace;
                RectTransform rt = cg.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(tw, th);
                rt.pivot = new Vector2(0.5f, 0.5f);
                cg.transform.position = s.center + s.normal * 0.0085f;
                cg.transform.rotation = Quaternion.LookRotation(-s.normal, s.up);
                cg.transform.localScale = Vector3.one * (s.w / tw);
                f.canvas = cg.transform;
            }
            Font serif = UIKit.Bold, sans = UIKit.Medium, body = UIKit.Regular;
            switch (s.art)
            {
                case "clinica":
                    f.Rect(0, 0, tw, th, "#1d6d68"); f.Rect(0, th - 8, tw, 8, "#16524e"); f.Rect(46, 28, 20, 56, "#ffffff"); f.Rect(28, 46, 56, 20, "#ffffff");
                    f.T("CLINICA", tw / 2 + 40, th / 2, 66, "#f1fbf8"); break;
                case "ambulatorio":
                    f.Rect(0, 0, tw, th, "#1d6d68"); f.Rect(0, th - 8, tw, 8, "#16524e"); f.Rect(40, 30, 18, 52, "#ffffff"); f.Rect(23, 47, 52, 18, "#ffffff");
                    f.T("AMBULATORIO", tw / 2 + 40, th / 2, 54, "#f1fbf8"); break;
                case "municipio":
                    f.Rect(0, 0, tw, th, "#d9cfbf"); f.Rect(6, 6, tw - 12, 4, "#8a7a62"); f.Rect(6, th - 10, tw - 12, 4, "#8a7a62");
                    f.T("MUNICIPIO  DI  VALDRANA", tw / 2, th / 2 + 2, 52, "#3a3226", 0, serif); break;
                case "bar":
                    f.Rect(0, 0, tw, th, "#24382d"); f.Rect(8, 8, tw - 16, 3, "#d9b56a"); f.Rect(8, th - 11, tw - 16, 3, "#d9b56a");
                    f.T("BAR  CENTRALE", tw / 2, th / 2 + 2, 50, "#f3e3b5", 0, serif); break;
                case "townsign":
                    f.Rect(0, 0, tw, th, "#f7f7f2"); f.Rect(10, 10, tw - 20, 6, "#1b1b1b"); f.Rect(10, th - 16, tw - 20, 6, "#1b1b1b"); f.Rect(10, 10, 6, th - 20, "#1b1b1b"); f.Rect(tw - 16, 10, 6, th - 20, "#1b1b1b");
                    f.T("VALDRANA", tw / 2, 82, 80, "#1b1b1b", 0, serif); f.T("Comune · Provincia di Lecco", tw / 2, 146, 22, "#3a3a3a", 0, sans); break;
                case "via":
                    f.Rect(0, 0, tw, th, "#f2efe8"); f.Rect(5, 5, tw - 10, th - 10, "#9a9286"); f.Rect(9, 9, tw - 18, th - 18, "#f2efe8");
                    f.T("Via del Duomo", tw / 2, th / 2 + 2, 30, "#2a2a2a", 0, serif); break;
                case "consult":
                    f.Rect(0, 0, tw, th, "#2a7f7a"); f.T("Studio medico", tw / 2, th / 2 + 2, 40, "#ffffff", 0, sans); break;
                case "farmacia":
                    f.Rect(0, 0, tw, th, "#1e6b46"); f.Rect(8, 8, tw - 16, 4, "#e8f5ec"); f.Rect(8, th - 12, tw - 16, 4, "#e8f5ec"); f.Rect(8, 8, 4, th - 16, "#e8f5ec"); f.Rect(tw - 12, 8, 4, th - 16, "#e8f5ec");
                    f.T("FARMACIA", tw / 2, th / 2 + 2, 64, "#f4fbf6"); break;
                case "lavoce":
                    f.Rect(0, 0, tw, th, "#f3e7cf"); f.T("LA VOCE", tw / 2, th / 2 + 2, 40, "#b23a2e", 0, serif); break;
                case "news":
                    f.Rect(0, 0, tw, th, "#f2ede2"); f.T("La Voce di Valdrana", tw / 2, 26, 20, "#222222", 0, serif);
                    f.Rect(14, 44, tw - 28, 2, "#222222"); f.T(news, tw / 2, 86, 26, "#1b1b1b", 0, serif, tw - 30);
                    f.Rect(16, 138, tw - 32, 70, "#b9b4a8"); f.Lines(16, 222, tw - 32, 9, 10, "#6f6a62", 3); break;
                case "panacea":
                    f.Grad(0, 0, tw, th, "#1f4fbf", "#4a8ae6");
                    f.T("PANACEA", 34, 70, 78, "#ffffff", -1); f.T("is coming.", 38, 128, 32, "#dbe8ff", -1, sans); f.T("Your health, scored.", 38, 178, 38, "#ffffff", -1);
                    f.Ring(410, 150, 62, 16, 0, Mathf.PI * 2f, "#7d9fe0"); f.Ring(410, 150, 62, 16, -Mathf.PI / 2f, Mathf.PI * 1.22f, "#ffd25a");
                    f.T("86", 410, 152, 46, "#ffffff");
                    f.Rect(34, 226, 300, 52, "#ffd25a"); f.T("Free for residents*", 184, 253, 28, "#1b3a7a");
                    f.T("*With a Panacea account and data sharing switched on.", 36, 310, 17, "#cfe0ff", -1, body); break;
                case "poster":
                    f.Grad(0, 0, tw, th, "#2459c9", "#4d8de6"); f.T("PANACEA", tw / 2, 60, 44, "#ffffff"); f.T("is coming", tw / 2, 100, 22, "#dbe8ff", 0, sans);
                    f.Ring(tw / 2, 185, 52, 12, -Mathf.PI / 2f, Mathf.PI * 1.2f, "#ffd25a"); f.T("86", tw / 2, 187, 40, "#ffffff");
                    f.T("Your health, scored.", tw / 2, 268, 24, "#ffffff", 0, null, tw - 30); f.T("A regional e-health pilot", tw / 2, 326, 15, "#cfe0ff", 0, body); break;
                case "askme":
                    f.Rect(0, 0, tw, th, "#fbfbf8"); f.Rect(0, 0, tw, 74, "#1d6d68"); f.T("ASK ME 3", tw / 2, 40, 36, "#ffffff");
                    string[] qs = { "What is my main problem?", "What do I need to do?", "Why is it important for me to do this?" };
                    for (int i = 0; i < 3; i++) { float y = 112 + i * 78; f.Disc(34, y, 17, "#e3a33a"); f.T((i + 1).ToString(), 34, y + 1, 20, "#ffffff"); f.T(qs[i], 62, y + 4, 18, "#1d2a2a", -1, sans, tw - 76); }
                    f.T("Ask at every visit.", tw / 2, 334, 16, "#1d6d68", 0, sans); break;
                case "solea":
                    f.Rect(0, 0, tw, th, "#f2c3d5"); f.T("SOLÉA", tw / 2, 54, 58, "#ffffff", 0, serif); f.T("Glow from within · Clinically inspired", tw / 2, 102, 19, "#9b4a6a", 0, sans); break;
                case "soleaWin":
                    f.Rect(0, 0, tw, th, "#f6dbe6"); f.T("SOLÉA", tw / 2, 50, 46, "#b0577c", 0, serif); f.T("Detox. Glow. Calm.", tw / 2, 92, 20, "#7a3a56", 0, sans);
                    string[] bt = { "#e98fae", "#f1b8c9", "#d96f94" };
                    for (int i = 0; i < 3; i++) { f.Rect(30 + i * 70, 140, 56, 90, bt[i]); f.Rect(38 + i * 70, 160, 40, 10, "#ffffff"); }
                    f.Rect(0, 248, tw, 56, "#e9cdb0"); f.T("Clinically inspired", tw / 2, 276, 18, "#7a3a56", 0, sans); break;
                case "care":
                    f.Rect(0, 0, tw, th, "#6b4433"); f.T("CARE HOME · VISITS FROM 16:00", tw / 2, th / 2 + 2, 32, "#f7ecd9"); break;
                case "street":
                    f.Rect(0, 0, tw, th, "#2b4f8f"); f.Rect(6, 6, tw - 12, 4, "#ffffff"); f.Rect(6, th - 10, tw - 12, 4, "#ffffff"); f.Rect(6, 6, 4, th - 12, "#ffffff"); f.Rect(tw - 10, 6, 4, th - 12, "#ffffff");
                    f.T("PIAZZA VALDRANA", tw / 2, th / 2 + 2, 24, "#ffffff"); break;
                case "board":
                    f.Rect(0, 0, tw, th, "#6b4a2f"); f.Rect(12, 12, tw - 24, th - 24, "#b88a55");
                    for (int i = 0; i < 70; i++) { float a = Mathf.Abs(Mathf.Sin(i * 12.9898f) * 43758.55f) % 1f, bb = Mathf.Abs(Mathf.Sin(i * 78.233f) * 12543.12f) % 1f; f.Rect(14 + a * (tw - 30), 14 + bb * (th - 30), 3, 3, i % 2 == 0 ? "#9a6e3f" : "#cfa274"); }
                    f.Rect(260, 40, 80, 70, "#f4f0e2"); f.Disc(300, 44, 6, "#c0392b", 8); f.Disc(80, 60, 6, "#2c6e9b", 8); break;
                case "photo":
                    f.Rect(0, 0, tw, th, "#c9a35a"); f.Grad(10, 10, tw - 20, th - 20, "#a9cfe0", "#e8dcc0");
                    f.Rect(10, 110, tw - 20, 40, "#7fae6a"); f.Tri(10, 110, 64, 92, 118, 110, "#7fae6a");
                    f.Rect(37, 100, 18, 30, "#d0705a"); f.Disc(46, 92, 9, "#f0c8a6", 10); f.Rect(37, 80, 18, 8, "#6a4a3a");
                    f.Rect(71, 100, 18, 30, "#4f86b0"); f.Disc(80, 92, 9, "#f0c8a6", 10); f.Rect(71, 80, 18, 8, "#3a2a22"); break;
                case "laptop":
                    f.Rect(0, 0, tw, th, "#14304d"); f.Rect(16, 16, 140, 90, "#2a5d8f"); f.Rect(24, 26, 90, 8, "#e6eef6"); f.Lines(24, 46, 120, 5, 12, "#9fc1e0", 7); f.Rect(170, 16, 70, 50, "#e8a948"); break;
                case "monitor":
                    f.Rect(0, 0, tw, th, "#f3f7f6"); f.Rect(0, 0, tw, 26, "#1d6d68"); f.T("Patient record", 12, 14, 15, "#ffffff", -1); f.Lines(14, 42, 140, 7, 15, "#8a9a98", 11); f.Rect(170, 40, 72, 100, "#d9eeea"); break;
                case "clock":
                    f.Disc(64, 64, 63, "#2b2b2b", 24); f.Disc(64, 64, 56, "#fbfaf6", 24);
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i / 12f * Mathf.PI * 2f, len = i % 3 == 0 ? 12 : 7, cx = 64 + Mathf.Sin(a) * (52 - len / 2), cy = 64 - Mathf.Cos(a) * (52 - len / 2);
                        f.Rect(cx - 2, cy - len / 2, 4, len, "#222222");
                    }
                    break;
                case "calendar":
                    f.Rect(0, 0, tw, th, "#ffffff"); f.Rect(0, 0, tw, 40, "#c0392b"); f.T("NOVEMBER", tw / 2, 21, 18, "#ffffff");
                    for (int r = 0; r < 5; r++) for (int k = 0; k < 7; k++) f.Rect(8 + k * 16.5f, 52 + r * 21, 11, 11, "#555555");
                    f.Rect(5, 49 + 4 * 21, 17, 3, "#c0392b"); f.Rect(5, 63 + 4 * 21, 17, 3, "#c0392b"); break;
                case "leaflet":
                    f.Rect(0, 0, tw, th, "#ffffff"); f.Rect(0, 0, tw, 54, "#1e6b46"); f.T("Ask your pharmacist", tw / 2, 27, 16, "#ffffff", 0, null, tw - 14); f.Lines(12, 74, 100, 8, 13, "#8a8f96", 5); break;
                case "crossword":
                    f.Rect(0, 0, tw, th, "#f2ede2");
                    for (int r = 0; r < 8; r++) for (int k = 0; k < 8; k++) { float v = Mathf.Abs(Mathf.Sin((r * 8 + k) * 127.1f + 5 * 311.7f) * 43758.5453f) % 1f; f.Rect(8 + k * 14, 8 + r * 14, 13, 13, v < 0.22f ? "#222222" : "#ffffff"); }
                    break;
                case "tv":
                    f.Grad(0, 0, tw, th, "#1b2e4a", "#0b1422"); break;
                case "bartv":
                    f.Grad(0, 0, tw, th, "#24466e", "#0f1d33"); f.Rect(0, 0, tw, 26, "#b8322a"); f.T("TG LOMBARDIA", 12, 13, 15, "#ffffff", -1, sans);
                    f.Disc(92, 66, 17, "#e2b48f"); f.Rect(66, 84, 52, 44, "#2d3a4f"); f.Rect(150, 40, 86, 60, "#3c6fa8"); f.T("LIVE", 193, 70, 16, "#ffffff", 0, sans);
                    f.Rect(0, th - 24, tw, 24, "#e3a33a"); f.T("PANACEA PILOT · VALDRANA", 10, th - 12, 13, "#1d1d1d", -1, sans); break;
                case "healthday":
                    f.Grad(0, 0, tw, th, "#1f4fbf", "#4a8ae6"); f.T("PANACEA HEALTH DAY", tw / 2, 44, 34, "#ffffff", 0, serif);
                    f.T("Free checks · your heart age in 2 minutes*", tw / 2, 84, 18, "#dbe8ff", 0, sans); f.T("*with a Panacea account · a Veridane initiative", tw / 2, 110, 12, "#b8cdf5", 0, sans); break;
                case "bacheca":
                    f.Rect(0, 0, tw, th, "#6b4a30"); f.Rect(8, 8, tw - 16, th - 16, "#b98b5a");
                    f.Rect(18, 18, 128, 92, "#f6f3ea"); f.Rect(18, 18, 128, 22, "#1f4fbf"); f.T("PANACEA HEALTH DAY", 82, 29, 11, "#ffffff", 0, sans);
                    f.T("Sunday · the square", 82, 56, 12, "#1d2a3a", 0, sans); f.T("Free checks for all!", 82, 78, 12, "#1d2a3a", 0, sans); f.Disc(82, 20, 4, "#c0392b", 8);
                    f.Rect(162, 22, 128, 70, "#f4d86a"); f.T("Coro parrocchiale", 226, 44, 12, "#3a2e12", 0, serif); f.T("Thursday 20:30", 226, 66, 12, "#3a2e12", 0, sans); f.Disc(226, 24, 4, "#2a7f7a", 8);
                    f.Rect(40, 122, 110, 54, "#f2c4d0"); f.T("Lost: grey cat", 95, 140, 12, "#4a2030", 0, sans); f.T("'Pepe' · ask Nadia", 95, 160, 11, "#4a2030", 0, sans); f.Disc(95, 124, 4, "#1f4fbf", 8);
                    f.Rect(170, 108, 122, 66, "#cfe6c8"); f.T("Tombola", 231, 128, 13, "#1f3a1f", 0, serif); f.T("Saturday · Sala civica", 231, 150, 11, "#1f3a1f", 0, sans); f.Disc(231, 110, 4, "#e3a33a", 8); break;
                case "barmenu":
                    f.Rect(0, 0, tw, th, "#5a3f2a"); f.Rect(8, 8, tw - 16, th - 16, "#26302b");
                    f.T("Listino", tw / 2, 34, 26, "#f2ead8", 0, serif); f.Rect(30, 54, tw - 60, 2, "#cfc6b0");
                    f.T("Caffè ........ 1,00", 22, 82, 17, "#f2ead8", -1, sans); f.T("Cappuccino .. 1,50", 22, 112, 17, "#f2ead8", -1, sans);
                    f.T("Cornetto ..... 1,20", 22, 142, 17, "#f2ead8", -1, sans); f.T("Spremuta ..... 3,00", 22, 172, 17, "#f2ead8", -1, sans); f.T("Focaccia ..... 2,50", 22, 202, 17, "#f2ead8", -1, sans); break;
                case "recipe":
                    f.Rect(0, 0, tw, th, "#fbf4e2"); f.T("Risotto", 14, 22, 20, "#6b3a2a", -1, serif); f.Lines(14, 44, 96, 4, 11, "#a08a70", 2); break;
                case "diploma":
                    f.Rect(0, 0, tw, th, "#3a2a1e"); f.Rect(8, 8, tw - 16, th - 16, "#f8f3e6"); f.T("Laurea in Medicina", tw / 2, 36, 14, "#5a4a3a", 0, body); f.T("Elena Marini", tw / 2, 64, 18, "#2a2a2a", 0, serif); f.Disc(tw / 2, 92, 9, "#c0392b", 10); break;
                case "landscape":
                    f.Rect(0, 0, tw, th, "#6a4a2e"); f.Grad(8, 8, tw - 16, th - 16, "#f2c59a", "#8fb6c8");
                    f.Tri(8, 100, 60, 40, 100, 100, "#6f8a9a"); f.Tri(70, 100, 140, 46, 184, 100, "#6f8a9a"); f.Rect(8, 98, tw - 16, 22, "#5d7d55"); break;
                case "mags":
                    string[] mc = { "#d9534f", "#5bc0de", "#f0ad4e", "#5cb85c", "#9b59b6", "#e8e2d0" };
                    for (int i = 0; i < 6; i++) { f.Rect(4 + i * 42, 6, 38, 84, mc[i]); f.Rect(8 + i * 42, 12, 30, 8, "#f6f6f6"); }
                    break;
                case "solStand":
                    f.Rect(0, 0, tw, th, "#f6dbe6"); f.T("SOLÉA", tw / 2, 42, 36, "#b0577c", 0, serif); f.T("Glow from within", tw / 2, 76, 15, "#7a3a56", 0, sans); break;
                case "eyechart":
                    f.Rect(0, 0, tw, th, "#fbfaf6"); f.Rect(0, 0, tw, 6, "#1d6d68"); f.Rect(0, th - 6, tw, 6, "#1d6d68");
                    f.T("E", tw / 2, 34, 44, "#111111", 0, serif); f.T("F P", tw / 2, 76, 26, "#111111", 0, serif); f.T("T O Z", tw / 2, 106, 19, "#111111", 0, serif);
                    f.T("L P E D", tw / 2, 130, 14, "#111111", 0, serif); f.T("P E C F D", tw / 2, 150, 11, "#111111", 0, serif); f.T("E D F C Z P", tw / 2, 168, 8, "#111111", 0, serif); break;
                case "hlposter":
                    f.Rect(0, 0, tw, th, "#fdf6e3"); f.Rect(0, 0, tw, 78, "#1d6d68");
                    f.T("Before you trust it", tw / 2, 30, 24, "#ffffff", 0, serif); f.T("three quick questions", tw / 2, 58, 14, "#cfe9e6", 0, sans);
                    f.Disc(38, 120, 18, "#e8a948", 14); f.T("1", 38, 121, 18, "#ffffff", 0, serif); f.T("Who wrote it?", 66, 120, 18, "#2a2a2a", -1, sans);
                    f.Disc(38, 182, 18, "#d9534f", 14); f.T("2", 38, 183, 18, "#ffffff", 0, serif); f.T("Who pays for it?", 66, 182, 18, "#2a2a2a", -1, sans);
                    f.Disc(38, 244, 18, "#5b9a4a", 14); f.T("3", 38, 245, 18, "#ffffff", 0, serif); f.T("Is it right for you?", 66, 244, 18, "#2a2a2a", -1, sans);
                    f.Rect(18, 290, tw - 36, 2, "#c9bfa6"); f.T("Not sure? Ask us. It's free.", tw / 2, 318, 15, "#1d6d68", 0, body); break;
                case "watercolor":
                    f.Rect(0, 0, tw, th, "#5a3d27"); f.Rect(7, 7, tw - 14, th - 14, "#f4ecdc");
                    f.Grad(14, 14, tw - 28, 60, "#f3c9a4", "#bcd3dc"); f.Tri(14, 74, 62, 34, 110, 74, "#8fa3ad"); f.Tri(84, 74, 140, 40, 178, 74, "#7d939e");
                    f.Rect(14, 74, tw - 28, 26, "#7fa8b8"); f.Lines(22, 82, 140, 3, 6, "#a9c8d4", 3); f.Rect(14, 98, tw - 28, 16, "#7a9a62");
                    f.Rect(40, 86, 12, 12, "#e2a07a"); f.Tri(38, 86, 46, 79, 54, 86, "#a5503a"); f.Rect(58, 88, 10, 10, "#f0d9a0"); f.Tri(56, 88, 63, 82, 70, 88, "#a5503a"); break;
                default:
                    f.Rect(0, 0, tw, th, "#cccccc"); break;
            }
        }
    }
}
