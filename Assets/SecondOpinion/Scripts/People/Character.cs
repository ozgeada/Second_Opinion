// Second Opinion - low-poly people with a simple skeleton, faces and poses (port of chars.js).
using System.Collections.Generic;
using UnityEngine;

namespace SecondOpinion
{
    public class Look
    {
        public string skin, hair, style, top, shirt, legs, shoes, cap, skirt, umbrella, scarf;
        public bool coat, jacket, steth, fem, glasses, mous, stubble, earring, grey;
    }

    public static class Looks
    {
        public static readonly Dictionary<string, Look> All = new Dictionary<string, Look>
        {
            // Dr. Elena Marini: white coat over a beige jumper, jeans, brown boots (art reference: "Valdrana, warm low-poly")
            { "elena", new Look { skin = "#efc4a2", hair = "#4a3020", style = "bob", top = "#f4f5f2", shirt = "#cdb79a", legs = "#4d607a", shoes = "#5a3a28", coat = true, steth = true, fem = true, umbrella = "#2f5d68" } },
            { "bruna", new Look { skin = "#e9bf9c", hair = "#d6d3cf", style = "bun", top = "#7a3e5d", legs = "#3c3434", skirt = "#4a3a48", shoes = "#2a2222", fem = true, umbrella = "#2e6f8e", scarf = "#c96f4a" } },
            // Nonna Rosa: a knitted cardigan over a cream blouse
            { "nonna", new Look { skin = "#eec7aa", hair = "#efefef", style = "bun", top = "#8a6a4a", shirt = "#efe6d4", jacket = true, legs = "#5a4636", skirt = "#5a4636", shoes = "#3a2a2a", glasses = true, fem = true } },
            { "pharm", new Look { skin = "#d9a985", hair = "#1f1a17", style = "short", top = "#f4f4f0", shirt = "#3d7f6a", legs = "#3b4048", coat = true } },
            { "bruno", new Look { skin = "#e8b58f", hair = "#d8d8d8", style = "cap", cap = "#6b5b4b", top = "#6b8f5e", legs = "#4a4036", mous = true } },
            { "sofia", new Look { skin = "#f1c9a8", hair = "#3a2418", style = "long", top = "#c9a06a", shirt = "#f2e6d8", jacket = true, legs = "#2c2f45", earring = true, fem = true } },
            { "daniel", new Look { skin = "#eec29f", hair = "#6b5a4a", style = "neat", top = "#2f3e57", legs = "#3b3b3b", glasses = true, grey = true } },
            // Alex Moretti: a brown work jacket over a red check shirt, jeans
            { "alex", new Look { skin = "#dcae88", hair = "#3a2a20", style = "short", top = "#8a5a2e", shirt = "#a8432f", jacket = true, legs = "#46597a", shoes = "#5a4030", stubble = true } },
            { "paola", new Look { skin = "#efc6a4", hair = "#8a3b25", style = "bob", top = "#6d5a8a", legs = "#2f2f3a", fem = true } },
            { "ada", new Look { skin = "#efc9ad", hair = "#e6e2dc", style = "bun", top = "#5d6b8a", legs = "#3e4a63", skirt = "#3e4a63", shoes = "#2a2626", glasses = true, fem = true } },
            { "benassi", new Look { skin = "#e2b391", hair = "#cfcac4", style = "neat", top = "#7a6a55", legs = "#4a4440", glasses = true, mous = true, grey = true } },
            { "giorgio", new Look { skin = "#d9a47e", hair = "#2a221d", style = "short", top = "#2f4a6b", legs = "#2f4a6b", stubble = true } },
            { "sergio", new Look { skin = "#dfae88", hair = "#4a3a30", style = "neat", top = "#8a4b3a", legs = "#3a3a40", grey = true } },
            { "marta", new Look { skin = "#f0c6a2", hair = "#5a3322", style = "bob", top = "#c25a4a", legs = "#2f2f3a", earring = true, fem = true } },
            { "marco", new Look { skin = "#e6b894", hair = "#1e1a17", style = "neat", top = "#2b3442", shirt = "#dfe6ee", legs = "#2b3442", coat = true } },
            { "gino", new Look { skin = "#e6b896", hair = "#e2e0dc", style = "cap", cap = "#3f4a5a", top = "#5a4a3c", legs = "#3a3632", glasses = true, grey = true, umbrella = "#3a3f46", scarf = "#8a3a32" } },
            { "luca", new Look { skin = "#d9a47e", hair = "#3a2e26", style = "short", top = "#3b5a8a", shirt = "#d9e2ec", legs = "#2a2f3a", stubble = true, grey = true } },
            { "davide", new Look { skin = "#d4a07a", hair = "#2a221d", style = "short", top = "#8a5a2e", legs = "#2f3a4a", stubble = true } },
            { "irene", new Look { skin = "#f2ccb0", hair = "#c08a4a", style = "long", top = "#7aa08a", legs = "#3a3a48", fem = true, umbrella = "#d9a441" } },
            { "silvia", new Look { skin = "#ecc2a0", hair = "#5a4030", style = "bob", top = "#4a6a8a", legs = "#2f2f3a", glasses = true, fem = true } },
            { "ornella", new Look { skin = "#eec7aa", hair = "#dcd6d0", style = "bun", top = "#8a4a5a", legs = "#4a4048", skirt = "#5a4652", shoes = "#2a2222", glasses = true, fem = true, umbrella = "#7a5aa0", scarf = "#d9c7a6" } },
            { "walkA", new Look { skin = "#d7a27c", hair = "#2a2a2a", style = "short", top = "#7a4b2e", shirt = "#d9cdb8", jacket = true, legs = "#2f3440", umbrella = "#b8433a", scarf = "#3f5a7a" } },
            { "walkB", new Look { skin = "#f0cdb2", hair = "#a35a2e", style = "long", top = "#3c5a4a", legs = "#2b2b33", umbrella = "#e2b33c", fem = true, scarf = "#d9a441" } },
            { "walkC", new Look { skin = "#c99572", hair = "#1c1a18", style = "neat", top = "#4a5568", legs = "#2a2c30", umbrella = "#3a3f46", scarf = "#8a2b2b" } },
            { "cafeA", new Look { skin = "#e2b08c", hair = "#d8d4ce", style = "cap", cap = "#4a4036", top = "#6b5a4b", shirt = "#e8dfcf", jacket = true, legs = "#3e3a34", mous = true, grey = true, scarf = "#a8432f" } },
            { "cafeB", new Look { skin = "#efc6a4", hair = "#6a3a2a", style = "long", top = "#3f6a5a", legs = "#2f2f3a", fem = true, earring = true, scarf = "#e2b33c" } },
            // Nadia Rinaldi, the barista of Bar Centrale: black shirt, a bottle-green apron (as a coat), hair up
            { "nadia", new Look { skin = "#e7b994", hair = "#2a1a14", style = "bun", top = "#2f5a4a", shirt = "#1f1f22", coat = true, legs = "#262629", shoes = "#1d1d1d", earring = true, fem = true } },
            // Signor Aldo, the regular at the first table, sports pages in hand
            { "regular", new Look { skin = "#dcaa86", hair = "#cfcac4", style = "neat", top = "#5a6a4a", shirt = "#e8dfcf", jacket = true, legs = "#3e3a34", glasses = true, mous = true, grey = true } },
            // Carla Fumagalli, retired bank clerk, with her smartwatch
            { "carla", new Look { skin = "#efc6a6", hair = "#b9b3ad", style = "bob", top = "#3f5a7a", shirt = "#efe6d4", jacket = true, legs = "#3a3a44", skirt = "#3a3a44", shoes = "#2a2626", glasses = true, fem = true, scarf = "#c9a06a" } },
            // Livia Marini ("L. Arden"), 29: a long grey coat, dark hair like her sister's
            { "livia", new Look { skin = "#efc4a2", hair = "#3a2418", style = "long", top = "#6f7378", shirt = "#1f1f22", coat = true, legs = "#26262a", shoes = "#1d1d1d", fem = true, scarf = "#8a2b3a" } },
        };
        public static Look Get(string id) { Look l; return All.TryGetValue(id ?? "", out l) ? l : All["walkA"]; }
    }

    /// <summary>Builds and caches the body-part meshes for each look.</summary>
    public static class PeopleMeshes
    {
        public class Parts { public Mesh pelvis, torso, head, eyes, uarm, farm, thigh, shin; public Dictionary<string, Mesh[]> face = new Dictionary<string, Mesh[]>(); }
        static readonly Dictionary<string, Parts> cache = new Dictionary<string, Parts>();
        static readonly Dictionary<string, Mesh> props = new Dictionary<string, Mesh>();
        static Color C(string h) { return Pal.L(h); }
        static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }

        static void Hair(MB b, Look lk)
        {
            Color h = C(lk.hair); string st = lk.style;
            System.Action fringe = () => b.BBox(-0.118f, 0.2f, 0.06f, 0.118f, 0.292f, 0.146f, 0.03f, h);
            if (st == "cap")
            {
                b.BBox(-0.137f, 0.19f, -0.137f, 0.137f, 0.312f, 0.128f, 0.045f, C(lk.cap));
                b.Box(-0.112f, 0.19f, 0.1f, 0.112f, 0.214f, 0.235f, Pal.Mul(lk.cap, 0.8f));
                b.Box(-0.139f, 0.08f, -0.1f, -0.122f, 0.2f, 0.05f, h); b.Box(0.122f, 0.08f, -0.1f, 0.139f, 0.2f, 0.05f, h);
                b.Box(-0.13f, 0.07f, -0.135f, 0.13f, 0.2f, -0.11f, h);
                return;
            }
            b.BBox(-0.137f, 0.17f, -0.137f, 0.137f, 0.312f, 0.118f, 0.045f, h);
            if (st == "bun")
            {
                b.Ico(0, 0.25f, -0.155f, 0.08f, h, new MB.IcoOpt { sub = 1, seed = 3 }); b.BBox(-0.122f, 0.205f, 0.06f, 0.06f, 0.292f, 0.145f, 0.025f, h); b.Box(-0.136f, 0.08f, -0.13f, 0.136f, 0.2f, -0.08f, h);
                if (lk.fem) { b.BBox(-0.15f, 0.02f, -0.07f, -0.115f, 0.235f, 0.105f, 0.015f, h); b.BBox(0.115f, 0.02f, -0.07f, 0.15f, 0.235f, 0.105f, 0.015f, h); }
            }
            else if (st == "long") { fringe(); b.BBox(-0.142f, -0.13f, -0.152f, 0.142f, 0.24f, -0.035f, 0.03f, h); b.Box(-0.147f, -0.07f, -0.09f, -0.118f, 0.22f, 0.09f, h); b.Box(0.118f, -0.07f, -0.09f, 0.147f, 0.22f, 0.09f, h); }
            else if (st == "bob") { fringe(); b.BBox(-0.143f, 0.02f, -0.152f, 0.143f, 0.24f, -0.035f, 0.03f, h); b.Box(-0.147f, 0.03f, -0.09f, -0.118f, 0.22f, 0.105f, h); b.Box(0.118f, 0.03f, -0.09f, 0.147f, 0.22f, 0.105f, h); }
            else
            {
                b.Box(-0.134f, 0.07f, -0.137f, 0.134f, 0.2f, -0.085f, h);
                Color side = lk.grey ? C("#9a9089") : h;
                b.Box(-0.139f, 0.08f, -0.085f, -0.121f, 0.19f, 0.055f, side); b.Box(0.121f, 0.08f, -0.085f, 0.139f, 0.19f, 0.055f, side);
                if (st == "short") b.BBox(-0.12f, 0.235f, 0.05f, 0.12f, 0.305f, 0.13f, 0.025f, h);
            }
        }

        public static Parts Get(string id)
        {
            Parts P;
            if (cache.TryGetValue(id, out P)) return P;
            Look lk = Looks.Get(id); P = new Parts();
            Color sk = C(lk.skin), skD = Pal.Mul(lk.skin, 0.84f), top = C(lk.top), legs = C(lk.legs), shoe = C(lk.shoes ?? "#26221f");
            float sw = lk.fem ? 0.19f : 0.212f;
            MB b = new MB();
            b.Box(-0.155f, -0.09f, -0.1f, 0.155f, 0.075f, 0.1f, legs);
            if (lk.coat) b.Box(-0.178f, -0.38f, -0.125f, 0.178f, 0.07f, 0.125f, top);
            else if (lk.jacket) b.Box(-0.172f, -0.13f, -0.122f, 0.172f, 0.07f, 0.122f, top);
            if (lk.skirt != null) b.Cyl(0, -0.44f, 0, 0.235f, 0.52f, 8, C(lk.skirt), new MB.CylOpt { r2 = 0.168f, a0 = Mathf.PI / 8 });
            P.pelvis = b.Build(id + "_pelvis");
            // torso
            b = new MB(); float th = 0.45f, d0 = 0.1f, d1 = 0.118f, w0 = 0.152f;
            Vector3[] Vt = { V(-w0, 0, -d0), V(w0, 0, -d0), V(w0, 0, d0), V(-w0, 0, d0), V(-sw, th, -d1), V(sw, th, -d1), V(sw, th, d1), V(-sw, th, d1) };
            int[][] faces = { new[] { 3, 2, 6, 7 }, new[] { 1, 0, 4, 5 }, new[] { 2, 1, 5, 6 }, new[] { 0, 3, 7, 4 }, new[] { 7, 6, 5, 4 } };
            foreach (int[] fc in faces) b.Poly(new[] { Vt[fc[0]], Vt[fc[1]], Vt[fc[2]], Vt[fc[3]] }, top);
            b.Box(-sw + 0.02f, th - 0.03f, -d1 + 0.01f, sw - 0.02f, th + 0.012f, d1 - 0.01f, top);
            System.Func<float, float> zf = y => d0 + (d1 - d0) * y / th + 0.004f;
            if (lk.jacket && !lk.coat)
            {
                b.Quad(V(-0.06f, th, zf(th)), V(0.06f, th, zf(th)), V(0.02f, 0.02f, zf(0.02f)), V(-0.02f, 0.02f, zf(0.02f)), C(lk.shirt ?? "#dfe4e2"));
                b.Box(-0.006f, 0.02f, zf(0.02f), 0.006f, th - 0.02f, zf(th) + 0.004f, Pal.Mul(lk.top, 0.7f));
            }
            if (lk.coat)
            {
                b.Tri(V(-0.075f, th, zf(th)), V(0.075f, th, zf(th)), V(0, th - 0.2f, zf(th - 0.2f)), C(lk.shirt ?? "#dfe4e2"));
                b.Quad(V(0.06f, 0.2f, zf(0.2f)), V(0.13f, 0.2f, zf(0.2f)), V(0.13f, 0.27f, zf(0.27f)), V(0.06f, 0.27f, zf(0.27f)), C("#dfe4e2"));
                if (lk.steth)
                {
                    Color s = C("#2c3036");
                    b.Box(-0.07f, 0.25f, zf(0.25f) - 0.006f, -0.055f, th + 0.01f, zf(th) + 0.01f, s); b.Box(0.055f, 0.29f, zf(0.29f) - 0.006f, 0.07f, th + 0.01f, zf(th) + 0.01f, s);
                    b.Cyl(0.062f, 0.255f, zf(0.27f) + 0.008f, 0.024f, 0.03f, 8, C("#b9bec4"), new MB.CylOpt { r2 = 0.024f }); b.Box(-0.075f, 0.225f, zf(0.22f) - 0.004f, -0.05f, 0.25f, zf(0.24f) + 0.01f, C("#b9bec4"));
                }
            }
            else if (!lk.jacket) b.Tri(V(-0.07f, th, zf(th)), V(0.07f, th, zf(th)), V(0, th - 0.06f, zf(th - 0.06f)), skD);
            b.Box(-0.052f, th - 0.02f, -0.048f, 0.052f, th + 0.07f, 0.05f, sk);
            if (lk.scarf != null)
            {
                Color sf = C(lk.scarf);
                b.BBox(-0.105f, th - 0.035f, -0.085f, 0.105f, th + 0.06f, 0.095f, 0.025f, sf);
                b.Box(0.025f, th - 0.24f, zf(th - 0.24f) + 0.004f, 0.085f, th - 0.02f, zf(th) + 0.03f, sf);
                b.Box(0.03f, th - 0.25f, zf(th - 0.25f) + 0.03f, 0.08f, th - 0.23f, zf(th - 0.23f) + 0.034f, Pal.Mul(lk.scarf, 0.8f));
            }
            P.torso = b.Build(id + "_torso");
            // head
            b = new MB();
            b.BBox(-0.125f, 0.0f, -0.12f, 0.125f, 0.272f, 0.13f, 0.048f, sk);
            b.Box(-0.144f, 0.09f, -0.02f, -0.118f, 0.16f, 0.03f, skD); b.Box(0.118f, 0.09f, -0.02f, 0.144f, 0.16f, 0.03f, skD);
            b.Box(-0.019f, 0.085f, 0.118f, 0.019f, 0.132f, 0.156f, skD);
            Hair(b, lk);
            if (lk.glasses)
            {
                Color g = C("#1f2328"); float z0 = 0.134f, z1 = 0.146f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float cx = s * 0.052f;
                    b.Box(cx - 0.04f, 0.17f, z0, cx + 0.04f, 0.18f, z1, g); b.Box(cx - 0.04f, 0.115f, z0, cx + 0.04f, 0.124f, z1, g); b.Box(cx - 0.04f, 0.115f, z0, cx - 0.031f, 0.18f, z1, g); b.Box(cx + 0.031f, 0.115f, z0, cx + 0.04f, 0.18f, z1, g);
                    b.Box(s * 0.126f, 0.162f, -0.02f, s * 0.136f, 0.172f, z1, g);
                }
                b.Box(-0.013f, 0.152f, z0, 0.013f, 0.16f, z1, g);
            }
            if (lk.mous) b.Box(-0.052f, 0.056f, 0.124f, 0.052f, 0.076f, 0.148f, C(lk.hair));
            if (lk.stubble) b.Quad(V(-0.1f, 0.022f, 0.1315f), V(0.1f, 0.022f, 0.1315f), V(0.085f, 0.105f, 0.1316f), V(-0.085f, 0.105f, 0.1316f), Pal.Mul(lk.skin, 0.74f));
            if (lk.earring) for (int s = -1; s <= 1; s += 2) b.BoxM(s * 0.131f - 0.008f, 0.055f, 0.0f, s * 0.131f + 0.008f, 0.085f, 0.016f, C("#e8c45a"), new Vector2(0.3f, 0.8f));
            P.head = b.Build(id + "_head");
            // eyes
            b = new MB();
            for (int s = -1; s <= 1; s += 2) { b.Box(s * 0.052f - 0.017f, -0.022f, 0.122f, s * 0.052f + 0.017f, 0.022f, 0.136f, C("#2a201c")); b.BoxM(s * 0.052f + 0.002f, 0.004f, 0.136f, s * 0.052f + 0.011f, 0.014f, 0.1375f, C("#ffffff"), new Vector2(0.6f, 0)); }
            P.eyes = b.Build(id + "_eyes");
            b = new MB(); b.BBox(-0.054f, -0.3f, -0.058f, 0.054f, 0.035f, 0.058f, 0.022f, top); P.uarm = b.Build(id + "_uarm");
            b = new MB(); b.BBox(-0.048f, -0.25f, -0.052f, 0.048f, 0.012f, 0.052f, 0.02f, top); b.BBox(-0.043f, -0.345f, -0.05f, 0.043f, -0.235f, 0.046f, 0.022f, sk); P.farm = b.Build(id + "_farm");
            b = new MB(); b.BBox(-0.072f, -0.41f, -0.078f, 0.072f, 0.045f, 0.078f, 0.022f, legs); P.thigh = b.Build(id + "_thigh");
            b = new MB(); b.BBox(-0.064f, -0.38f, -0.066f, 0.064f, 0.012f, 0.066f, 0.02f, lk.skirt != null ? Pal.Mul(lk.skin, 0.7f) : legs); b.BBox(-0.068f, -0.44f, -0.088f, 0.068f, -0.366f, 0.155f, 0.026f, shoe); P.shin = b.Build(id + "_shin");
            cache[id] = P;
            return P;
        }

        static readonly Dictionary<string, float[]> BROW = new Dictionary<string, float[]>
        {
            { "calm", new[] { 0f, 0.06f, 0f, 0.06f } }, { "anxious", new[] { 0.013f, 0.36f, 0.013f, 0.36f } }, { "defensive", new[] { -0.012f, -0.06f, -0.012f, -0.06f } },
            { "annoyed", new[] { -0.008f, -0.4f, -0.008f, -0.4f } }, { "relieved", new[] { 0.017f, 0.12f, 0.017f, 0.12f } }, { "curious", new[] { 0.024f, 0.12f, 0f, -0.06f } }
        };

        /// <summary>[brows, mouth] meshes for an emotion.</summary>
        public static Mesh[] Face(string id, string emo)
        {
            Parts P = Get(id); if (string.IsNullOrEmpty(emo)) emo = "calm";
            Mesh[] f;
            if (P.face.TryGetValue(emo, out f)) return f;
            Look lk = Looks.Get(id);
            bool light = lk.hair == "#eeeeee" || lk.hair == "#d6d3cf" || lk.hair == "#d8d8d8" || lk.hair == "#e6e2dc" || lk.hair == "#cfcac4";
            Color br = lk.style == "cap" ? C(lk.hair) : Pal.Mul(lk.hair, light ? 0.75f : 0.85f);
            float[] bw; if (!BROW.TryGetValue(emo, out bw)) bw = BROW["calm"];
            MB b = new MB();
            for (int s = -1; s <= 1; s += 2)
            {
                float dy = s > 0 ? bw[0] : bw[2], ang = s > 0 ? bw[1] : bw[3];
                b.Push().Tr(s * 0.053f, 0.192f + dy, 0.132f).Rz(-s * ang); b.Box(-0.03f, -0.007f, -0.004f, 0.03f, 0.007f, 0.008f, br); b.Pop();
            }
            if (emo == "relieved") for (int s = -1; s <= 1; s += 2) b.Box(s * 0.078f - 0.022f, 0.085f, 0.118f, s * 0.078f + 0.022f, 0.1f, 0.131f, C("#e6a3a0"));
            Mesh brows = b.Build(id + "_brows_" + emo);
            b = new MB(); Color mc = C(lk.fem ? "#a8474f" : "#8a3a32"); float z0 = 0.131f, z1 = 0.142f;
            System.Action<float, float, float, float> seg = (x0, y0, x1, y1) => b.Box(x0, y0, z0, x1, y1, z1, mc);
            if (emo == "anxious") b.Box(-0.015f, -0.013f, z0, 0.015f, 0.011f, z1, C("#5a2a24"));
            else if (emo == "defensive") seg(-0.04f, -0.005f, 0.04f, 0.004f);
            else if (emo == "annoyed") { seg(-0.028f, -0.002f, 0.028f, 0.007f); seg(-0.046f, -0.013f, -0.028f, -0.001f); seg(0.028f, -0.013f, 0.046f, -0.001f); }
            else if (emo == "relieved") { b.Box(-0.036f, -0.012f, z0, 0.036f, 0.002f, z1, C("#6e2a26")); seg(-0.054f, -0.001f, -0.036f, 0.013f); seg(0.036f, -0.001f, 0.054f, 0.013f); }
            else if (emo == "curious") { seg(-0.026f, -0.004f, 0.02f, 0.005f); seg(0.02f, 0f, 0.04f, 0.01f); }
            else { seg(-0.03f, -0.006f, 0.03f, 0.003f); seg(-0.044f, -0.002f, -0.03f, 0.007f); seg(0.03f, -0.002f, 0.044f, 0.007f); }
            Mesh mouth = b.Build(id + "_mouth_" + emo);
            f = new[] { brows, mouth };
            P.face[emo] = f;
            return f;
        }

        public static Mesh Prop(string name)
        {
            Mesh m;
            if (props.TryGetValue(name, out m)) return m;
            MB b = new MB();
            if (name == "phone") { b.Box(-0.036f, -0.068f, -0.006f, 0.036f, 0.068f, 0.006f, C("#1c242c")); b.BoxM(-0.031f, -0.06f, 0.006f, 0.031f, 0.06f, 0.008f, C("#6fb3d6"), new Vector2(1.4f, 0)); }
            else if (name == "letter") { b.Box(-0.105f, -0.14f, -0.002f, 0.105f, 0.14f, 0.002f, C("#f4f1e8")); for (int i = 0; i < 6; i++) b.Box(-0.08f, 0.08f - i * 0.035f, 0.002f, 0.06f - (i % 2) * 0.04f, 0.088f - i * 0.035f, 0.003f, C("#8a8f96")); }
            else if (name == "paper") { b.Box(-0.1f, -0.13f, -0.002f, 0.1f, 0.13f, 0.002f, C("#eef0f2")); b.Box(-0.08f, 0.06f, 0.002f, 0.08f, 0.1f, 0.003f, C("#c0392b")); for (int i = 0; i < 4; i++) b.Box(-0.08f, 0.02f - i * 0.04f, 0.002f, 0.07f, 0.028f - i * 0.04f, 0.003f, C("#7d848c")); }
            else if (name == "pillbox")
            {
                b.Box(-0.09f, -0.02f, -0.035f, 0.09f, 0.02f, 0.035f, C("#f2f2f2"));
                string[] pc = { "#e74c3c", "#f1c40f", "#3498db", "#2ecc71", "#9b59b6", "#e67e22", "#1abc9c" };
                for (int i = 0; i < pc.Length; i++) b.Box(-0.085f + i * 0.0245f, 0.02f, -0.03f, -0.065f + i * 0.0245f, 0.026f, 0.03f, C(pc[i]));
            }
            else if (name.StartsWith("umbrella:"))
            {
                string c = name.Substring(9);
                b.Cyl(0, -0.12f, 0, 0.011f, 1.12f, 6, C("#2a2a2a")); b.Box(-0.012f, -0.16f, -0.05f, 0.012f, -0.12f, 0.012f, C("#3a2a22"));
                b.Cyl(0, 0.84f, 0, 0.64f, 0.26f, 8, C(c), new MB.CylOpt { r2 = 0.0f, a0 = Mathf.PI / 8 }); b.Cyl(0, 0.84f, 0, 0.64f, 0.02f, 8, Pal.Mul(c, 0.75f), new MB.CylOpt { r2 = 0.6f, a0 = Mathf.PI / 8, noTop = true });
                b.Cyl(0, 1.08f, 0, 0.012f, 0.09f, 6, C("#2a2a2a"));
            }
            m = b.Build("prop_" + name);
            props[name] = m;
            return m;
        }
    }

    /// <summary>One person in the world. Position and pose are driven from code each frame.</summary>
    public class Character : MonoBehaviour
    {
        public string id, role, state = "stand", emo = "calm", hold;
        public float x, z, yaw, speed = 1.25f, seatY = 0.555f, ph, talk, blink, gest, wait;
        public bool run, temple, wander, consult, talkTo, visible = true;
        public int seatK = -1;
        public float? yawT;
        public List<Vector2> route;
        public CharScript script;
        public float talkToUntil, lieY = 0.74f;

        public class CharScript { public float wait, speed; public List<Vector2> pts = new List<Vector2>(); public System.Action done; }

        // joint values
        const int PY = 0, SP = 1, SPZ = 2, HX = 3, HY = 4, HZ = 5, SLX = 6, SLZ = 7, ELX = 8, ELY = 9, SRX = 10, SRZ = 11, ERX = 12, ERY = 13, TLX = 14, KLX = 15, TRX = 16, KRX = 17, TLZ = 18, TRZ = 19, NJ = 20;
        static readonly float[] BASE = { 0.88f, 0, 0, 0, 0, 0, 0.03f, 0.08f, -0.14f, 0, 0.03f, -0.08f, -0.14f, 0, 0, 0, 0, 0, 0, 0 };
        float[] j; readonly float[] tg = new float[NJ];
        float nextBlink = 2f, seed;
        string faceEmo = null, propName = null;

        Transform pelvis, torso, head, eyes, brows, mouth, shL, elL, shR, elR, hipL, knL, hipR, knR, propT, umbT;
        MeshFilter browsF, mouthF, propF, umbF;
        Look lk;

        public static Material Mat;

        static Transform Part(string name, Transform parent, Mesh mesh)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            if (mesh != null)
            {
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                MeshRenderer mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = Mat;
            }
            return go.transform;
        }

        public static Character Make(string look, float x, float z, float yaw, Transform parent)
        {
            GameObject go = new GameObject("Person_" + look);
            if (parent != null) go.transform.SetParent(parent, false);
            Character c = go.AddComponent<Character>();
            c.Init(look, x, z, yaw);
            return c;
        }

        void Init(string look, float px, float pz, float pyaw)
        {
            id = look; x = px; z = pz; yaw = pyaw; lk = Looks.Get(look);
            hold = lk.umbrella != null && Weather.Rain ? "umbrella" : null;
            seed = Random.value * 10f; nextBlink = 1f + Random.value * 3f;
            PeopleMeshes.Parts P = PeopleMeshes.Get(look);
            Transform root = transform;
            pelvis = Part("pelvis", root, P.pelvis);
            torso = Part("torso", pelvis, P.torso); torso.localPosition = new Vector3(0, 0.075f, 0);
            head = Part("head", torso, P.head); head.localPosition = new Vector3(0, 0.475f, 0); head.localScale = Vector3.one * 0.88f;
            eyes = Part("eyes", head, P.eyes); eyes.localPosition = new Vector3(0, 0.145f, 0);
            brows = Part("brows", head, null); browsF = brows.gameObject.AddComponent<MeshFilter>(); brows.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mat;
            mouth = Part("mouth", head, null); mouth.localPosition = new Vector3(0, 0.075f, 0); mouthF = mouth.gameObject.AddComponent<MeshFilter>(); mouth.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mat;
            float sw = lk.fem ? 0.215f : 0.235f;
            shL = Part("shL", torso, P.uarm); shL.localPosition = new Vector3(sw, 0.415f, 0);
            elL = Part("elL", shL, P.farm); elL.localPosition = new Vector3(0, -0.295f, 0);
            shR = Part("shR", torso, P.uarm); shR.localPosition = new Vector3(-sw, 0.415f, 0);
            elR = Part("elR", shR, P.farm); elR.localPosition = new Vector3(0, -0.295f, 0);
            hipL = Part("hipL", pelvis, P.thigh); hipL.localPosition = new Vector3(0.087f, -0.06f, 0);
            knL = Part("knL", hipL, P.shin); knL.localPosition = new Vector3(0, -0.395f, 0);
            hipR = Part("hipR", pelvis, P.thigh); hipR.localPosition = new Vector3(-0.087f, -0.06f, 0);
            knR = Part("knR", hipR, P.shin); knR.localPosition = new Vector3(0, -0.395f, 0);
            propT = Part("prop", elR, null); propF = propT.gameObject.AddComponent<MeshFilter>(); propT.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mat;
            umbT = Part("umbrella", root, null); umbF = umbT.gameObject.AddComponent<MeshFilter>(); umbT.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mat;
            if (lk.umbrella != null) umbF.sharedMesh = PeopleMeshes.Prop("umbrella:" + lk.umbrella);
            Apply(0f, Time.time);
        }

        public bool Sitting { get { return state == "sit" || state == "desk"; } }

        void Target(float t)
        {
            System.Array.Copy(BASE, tg, NJ);
            bool sit = Sitting;
            if (sit) { tg[PY] = seatY; tg[TLX] = -1.42f; tg[KLX] = 1.42f; tg[TRX] = -1.42f; tg[KRX] = 1.42f; tg[SLX] = -0.3f; tg[SRX] = -0.3f; tg[ELX] = -0.95f; tg[ERX] = -0.95f; tg[SLZ] = 0.1f; tg[SRZ] = -0.1f; tg[TLZ] = 0.05f; tg[TRZ] = -0.05f; }
            if (state == "desk") { tg[SLX] = -0.62f; tg[SRX] = -0.62f; tg[ELX] = -0.95f; tg[ERX] = -0.95f; tg[SP] = 0.1f; tg[SLZ] = 0.16f; tg[SRZ] = -0.16f; tg[ELY] = -0.3f; tg[ERY] = 0.3f; }
            string e = emo;
            if (sit && state != "desk")
            {
                if (e == "anxious") { tg[SP] += 0.14f; tg[HX] += 0.14f; tg[SLX] = -0.48f; tg[SRX] = -0.48f; tg[ELX] = -1.15f; tg[ERX] = -1.15f; tg[ELY] = -0.5f; tg[ERY] = 0.5f; tg[SLZ] = -0.02f; tg[SRZ] = 0.02f; }
                else if (e == "defensive" || e == "annoyed") { tg[SP] -= 0.1f; tg[HX] -= 0.07f; tg[SLX] = -0.38f; tg[SRX] = -0.38f; tg[ELX] = -1.62f; tg[ERX] = -1.62f; tg[ELY] = -1.05f; tg[ERY] = 1.05f; tg[SLZ] = 0.2f; tg[SRZ] = -0.2f; if (e == "annoyed") { tg[HY] = 0.26f; tg[HZ] = -0.06f; } }
                else if (e == "relieved") { tg[SP] -= 0.08f; tg[HX] -= 0.1f; }
                else if (e == "curious") { tg[SP] += 0.16f; tg[HZ] = 0.12f; tg[HX] -= 0.03f; }
                if (temple && e == "anxious") { tg[SRX] = -1.6f; tg[SRZ] = -0.55f; tg[ERX] = -2.2f; tg[ERY] = 0.4f; tg[HZ] = -0.12f; }
            }
            if (hold == "phone") { tg[SRX] = -0.42f; tg[SRZ] = -0.05f; tg[ERX] = -1.7f; tg[ERY] = 0.45f; tg[HX] += sit ? 0.3f : 0.2f; }
            else if (hold == "letter" || hold == "paper" || hold == "pillbox") { tg[SLX] = -0.42f; tg[SRX] = -0.42f; tg[ELX] = -1.35f; tg[ERX] = -1.35f; tg[ELY] = -0.35f; tg[ERY] = 0.35f; tg[SLZ] = 0.06f; tg[SRZ] = -0.06f; tg[HX] += 0.22f; }
            else if (hold == "umbrella") { tg[SRX] = -0.5f; tg[SRZ] = -0.12f; tg[ERX] = -1.25f; tg[ERY] = 0.25f; }
            if (state == "walk")
            {
                float s = Mathf.Sin(ph), co = Mathf.Cos(ph), a = run ? 0.8f : 0.5f;
                tg[TLX] = -s * a; tg[TRX] = s * a; tg[KLX] = Mathf.Max(0, co) * (run ? 1.3f : 0.95f) + 0.05f; tg[KRX] = Mathf.Max(0, -co) * (run ? 1.3f : 0.95f) + 0.05f;
                if (hold == null || hold == "umbrella") { tg[SLX] = s * (run ? 0.7f : 0.45f); tg[ELX] = run ? -1.2f : -0.25f; }
                if (hold == null) { tg[SRX] = -s * (run ? 0.7f : 0.45f); tg[ERX] = run ? -1.2f : -0.25f; }
                tg[PY] = 0.86f + Mathf.Abs(co) * (run ? 0.05f : 0.03f); tg[SP] = run ? 0.18f : 0.05f;
            }
            tg[SP] += Mathf.Sin(t * 1.7f + seed) * 0.012f;
            tg[HY] += Mathf.Sin(t * 0.45f + seed * 2f) * 0.06f;
            if (talk > 0)
            {
                tg[HX] += Mathf.Sin(t * 7.5f) * 0.035f;
                if (hold == null && sit && state != "desk" && e != "defensive" && e != "annoyed" && !(temple && e == "anxious")) { tg[SRX] = -0.6f + Mathf.Sin(t * 3.1f) * 0.12f; tg[ERX] = -1.5f; tg[ERY] = 0.4f; }
            }
            if (gest > 0 && state == "desk") { tg[SRX] = -0.95f; tg[ERX] = -0.75f; tg[SP] += 0.12f; }
        }

        /// <summary>Advance the pose towards its target and copy it onto the transforms.</summary>
        public void Apply(float dt, float t)
        {
            Target(t);
            if (j == null) { j = new float[NJ]; System.Array.Copy(tg, j, NJ); }
            else
            {
                float k = 1f - Mathf.Exp(-dt * (state == "walk" ? 18f : 7f));
                for (int i = 0; i < NJ; i++) j[i] += (tg[i] - j[i]) * k;
            }
            if (talk > 0) talk = Mathf.Max(0, talk - dt);
            if (gest > 0) gest = Mathf.Max(0, gest - dt);
            nextBlink -= dt; if (nextBlink <= 0) { blink = 0.14f; nextBlink = 2.2f + Random.value * 3.5f; }
            if (blink > 0) blink = Mathf.Max(0, blink - dt);

            if (state == "lie")
            {
                // on her back, head towards yaw: the body's up axis lies flat and the face looks at the ceiling
                transform.localPosition = new Vector3(x, lieY, z);
                transform.localRotation = Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0) * Quaternion.Euler(-90f, 0, 0);
            }
            else
            {
                transform.localPosition = new Vector3(x, 0, z);
                transform.localRotation = Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0);
            }
            pelvis.localPosition = new Vector3(0, j[PY], 0);
            torso.localRotation = E(j[SP], 0, j[SPZ]);
            head.localRotation = E(j[HX], j[HY], j[HZ]);
            eyes.localScale = new Vector3(1, blink > 0 ? 0.12f : 1f, 1);
            float mo = talk > 0 ? 1f + Mathf.Max(0, Mathf.Sin(t * 17f)) * 2.2f : 1f;
            mouth.localScale = new Vector3(1, mo, 1);
            shL.localRotation = E(j[SLX], 0, j[SLZ]); elL.localRotation = E(j[ELX], j[ELY], 0);
            shR.localRotation = E(j[SRX], 0, j[SRZ]); elR.localRotation = E(j[ERX], j[ERY], 0);
            hipL.localRotation = E(j[TLX], 0, j[TLZ]); knL.localRotation = E(j[KLX], 0, 0);
            hipR.localRotation = E(j[TRX], 0, j[TRZ]); knR.localRotation = E(j[KRX], 0, 0);
            if (faceEmo != emo) { Mesh[] f = PeopleMeshes.Face(id, emo); browsF.sharedMesh = f[0]; mouthF.sharedMesh = f[1]; faceEmo = emo; }
            string want = (hold == "phone" || hold == "letter" || hold == "paper" || hold == "pillbox") ? hold : null;
            if (want != propName)
            {
                propName = want; propF.sharedMesh = want != null ? PeopleMeshes.Prop(want) : null;
                if (want == "phone") { propT.localPosition = new Vector3(0, -0.31f, 0.045f); propT.localRotation = E(-0.25f, 0, 0); }
                else if (want == "pillbox") { propT.localPosition = new Vector3(0.1f, -0.34f, 0.03f); propT.localRotation = E(0, -0.4f, 0); }
                else { propT.localPosition = new Vector3(0.1f, -0.33f, 0.06f); propT.localRotation = E(-0.6f, -0.5f, 0); }
            }
            bool umb = hold == "umbrella" && lk.umbrella != null;
            umbT.gameObject.SetActive(umb);
            if (umb) { umbT.position = elR.TransformPoint(new Vector3(0, -0.3f, 0)); umbT.rotation = transform.rotation; }
            if (gameObject.activeSelf != visible) gameObject.SetActive(visible);
        }

        static Quaternion E(float rx, float ry, float rz) { return Quaternion.Euler(rx * Mathf.Rad2Deg, ry * Mathf.Rad2Deg, rz * Mathf.Rad2Deg); }

        /// <summary>World position of the head, for markers and camera aims.</summary>
        public Vector3 HeadPos()
        {
            float py = j != null ? j[PY] : 0.88f;
            return new Vector3(x + Mathf.Sin(yaw) * 0.02f, py + 0.075f + 0.475f + 0.13f, z + Mathf.Cos(yaw) * 0.02f);
        }
    }
}
