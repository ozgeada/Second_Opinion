// Second Opinion - Valdrana's square and four interiors, built from code (port of scenes.js).
// Units are metres; S is the walking-grid tile size (2 m outside, 1 m inside).
using System.Collections.Generic;
using UnityEngine;

namespace SecondOpinion
{
    public class DoorDef { public string to; public Vector2Int spawn; public Vector2 face; }
    public class Inter
    {
        public string id, label, actor;
        public Vector3 at;
        public List<Vector2Int> access = new List<Vector2Int>();
        public bool mark = true;
        public DoorDef door;
    }
    public class LightDef { public Vector3 p; public float r, i; public string c; }
    public class GlowDef { public Vector3 p; public float size, a; public string c; }
    public class ActorDef
    {
        public string look, state = "stand", emo = "calm", hold, role;
        public float x, z, yaw, speed = 1.25f, seatY = 0.555f;
        public bool wander, temple, holdSet;
        public int seatK = -1;
    }
    public class PropDef { public string kind; public float x, y, z, yaw; }
    public class EnvDef
    {
        public Color skyTop, skyBot, fog;           // gamma colours
        public float fogD, shK = 0.65f, exp = 1f;
        public Vector3 sunDir;
        public string sunC, skyC, groundC;
        public float sunK, skyK, groundK;
    }
    public class DeskDef { public float meX, meZ, meYaw, ptX, ptZ; public Vector2Int approach, door; }
    public class SceneOpts
    {
        public bool night;
        public int day;
        public List<ActorDef> waiting = new List<ActorDef>();
        public bool benassi;
        public HashSet<string> upgrades = new HashSet<string>();
        public string news = "NEW DOCTOR ARRIVES";
    }

    public class SceneDef
    {
        public string name, title;
        public float S;
        public int W, H;
        public bool outdoor, rain, night;
        public MB b = new MB();
        public List<float[]> solids = new List<float[]>();
        public List<Inter> inter = new List<Inter>();
        public List<KeyValuePair<string, Vector3>> labels = new List<KeyValuePair<string, Vector3>>();
        public List<LightDef> lights = new List<LightDef>();
        public List<GlowDef> glows = new List<GlowDef>();
        public List<ActorDef> actors = new List<ActorDef>();
        public List<PropDef> props = new List<PropDef>();
        public EnvDef env;
        public DeskDef desk;

        public void Solid(float x0, float z0, float x1, float z1) { solids.Add(new[] { x0, z0, x1, z1 }); }
        public void Light(float x, float y, float z, float r, string c, float i) { lights.Add(new LightDef { p = new Vector3(x, y, z), r = r, c = c, i = i }); }
        public void Glow(float x, float y, float z, float s, string c, float a) { glows.Add(new GlowDef { p = new Vector3(x, y, z), size = s, c = c, a = a }); }
        public Inter I(string id, string label, Vector3 at, params int[] tiles)
        {
            Inter it = new Inter { id = id, label = label, at = at };
            for (int i = 0; i + 1 < tiles.Length; i += 2) it.access.Add(new Vector2Int(tiles[i], tiles[i + 1]));
            inter.Add(it);
            return it;
        }
        public Inter Find(string id) { foreach (Inter i in inter) if (i.id == id) return i; return null; }
    }

    public static class Scenes
    {
        static Color C(string h) { return Pal.L(h); }
        static Color Mul(string h, float f) { return Pal.Mul(h, f); }
        static Vector2 M(float e, float g) { return new Vector2(e, g); }
        static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }
        static float Rnd(int i, float s) { double v = System.Math.Sin(i * 127.1 + s * 311.7) * 43758.5453; v -= System.Math.Floor(v); return Mathf.Clamp((float)v, 0f, 0.9999f); }

        public static SceneDef Build(string name, SceneOpts o)
        {
            switch (name)
            {
                case "square": return Square(o);
                case "flat": return Flat(o);
                case "clinic": return Clinic(o);
                case "pharmacy": return Pharmacy(o);
                default: return Care(o);
            }
        }

        // ---------- building blocks ----------
        static readonly Dictionary<string, float> FACE = new Dictionary<string, float> { { "s", 0f }, { "n", Mathf.PI }, { "e", Mathf.PI / 2f }, { "w", -Mathf.PI / 2f } };
        static void OnFace(MB b, string f, float x, float y, float z, System.Action<MB> fn) { b.Push().Tr(x, y, z).Ry(FACE[f]); fn(b); b.Pop(); }

        struct Glass { public string c; public Vector2 m; public Glass(string c, float e, float g) { this.c = c; m = new Vector2(e, g); } }
        static Glass G(string state)
        {
            switch (state)
            {
                case "lit": return new Glass("#ffd08a", 1.35f, 0f);
                case "dark": return new Glass("#1b2635", 0f, 0.7f);
                case "rainDay": return new Glass("#9fb7c0", 0.45f, 2f);
                case "rainNight": return new Glass("#1d2c3e", 0.12f, 2f);
                default: return new Glass("#9ab4bf", 0f, 0.6f);
            }
        }
        class WinOpt { public string state = "day", frame = "#f2efe6", art, shut, sillCol = "#d8d0c0"; public float t = 0.07f; public Vector2 mat = new Vector2(0.2f, 0.6f); public bool noMull, sill = true, flowers; }
        /// <summary>Window centred at the local origin on a wall (local +z = outwards).</summary>
        static void Win(MB b, float w, float h, WinOpt o)
        {
            Glass g = G(o.state); Color fr = C(o.frame); float t = o.t, d = 0.08f;
            if (o.art != null) b.Sign(V(0, 0, 0.014f), "s", w, h, o.art, o.mat);
            else b.Quad(V(-w / 2, -h / 2, 0.014f), V(w / 2, -h / 2, 0.014f), V(w / 2, h / 2, 0.014f), V(-w / 2, h / 2, 0.014f), C(g.c), g.m);
            b.Box(-w / 2 - t, -h / 2 - t, 0, w / 2 + t, -h / 2, d, fr); b.Box(-w / 2 - t, h / 2, 0, w / 2 + t, h / 2 + t, d, fr);
            b.Box(-w / 2 - t, -h / 2, 0, -w / 2, h / 2, d, fr); b.Box(w / 2, -h / 2, 0, w / 2 + t, h / 2, d, fr);
            if (!o.noMull) { b.Box(-0.022f, -h / 2, 0, 0.022f, h / 2, 0.05f, fr); if (h > 1.1f) b.Box(-w / 2, h * 0.12f - 0.02f, 0, w / 2, h * 0.12f + 0.02f, 0.05f, fr); }
            if (o.sill) b.Box(-w / 2 - 0.13f, -h / 2 - t - 0.06f, 0, w / 2 + 0.13f, -h / 2 - t, 0.17f, C(o.sillCol));
            if (o.shut != null)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x0 = s < 0 ? -w / 2 - t - w * 0.48f : w / 2 + t, x1 = x0 + w * 0.48f;
                    b.Box(x0, -h / 2 - 0.02f, 0, x1, h / 2 + 0.02f, 0.04f, C(o.shut));
                    for (int k = 1; k < 7; k++) b.Box(x0 + 0.03f, -h / 2 + k * h / 7 - 0.012f, 0.04f, x1 - 0.03f, -h / 2 + k * h / 7 + 0.012f, 0.05f, Mul(o.shut, 0.8f));
                }
            }
            if (o.flowers)
            {
                b.Box(-w / 2 - 0.05f, -h / 2 - t - 0.3f, 0.05f, w / 2 + 0.05f, -h / 2 - t - 0.06f, 0.32f, C("#8a4a33"));
                string[] fc = { "#d6334a", "#f07890", "#e8e0d0", "#d6334a", "#4f8a3a" };
                for (int k = 0; k < 5; k++) b.Ico(-w / 2 + 0.05f + k * (w - 0.1f) / 4f, -h / 2 - t - 0.02f, 0.2f, 0.09f, C(fc[k]), new MB.IcoOpt { seed = k });
            }
        }
        class DoorOpt { public string frame = "#e9e2d2", col = "#6b4433", stepCol = "#b8b1a2"; public bool glass, lit, step = true; }
        /// <summary>Door with its bottom centre at the local origin.</summary>
        static void Door(MB b, float w, float h, DoorOpt o)
        {
            Color fr = C(o.frame);
            if (o.glass)
            {
                b.Quad(V(-w / 2, 0, 0.014f), V(w / 2, 0, 0.014f), V(w / 2, h, 0.014f), V(-w / 2, h, 0.014f), C(o.lit ? "#ffe3b0" : "#9bbac2"), o.lit ? M(0.9f, 0.3f) : M(0.15f, 0.7f));
                b.Box(-0.03f, 0, 0, 0.03f, h, 0.06f, fr);
            }
            else
            {
                b.Quad(V(-w / 2, 0, 0.014f), V(w / 2, 0, 0.014f), V(w / 2, h, 0.014f), V(-w / 2, h, 0.014f), C(o.col));
                for (int s = -1; s <= 1; s += 2)
                {
                    b.Box(s * w / 4 - w * 0.18f, 0.25f, 0.014f, s * w / 4 + w * 0.18f, h * 0.45f, 0.04f, Mul(o.col, 0.86f));
                    b.Box(s * w / 4 - w * 0.18f, h * 0.52f, 0.014f, s * w / 4 + w * 0.18f, h - 0.2f, 0.04f, Mul(o.col, 0.86f));
                }
                b.Box(-0.015f, 0, 0.014f, 0.015f, h, 0.035f, Mul(o.col, 0.7f));
            }
            b.BoxM(w / 2 - 0.16f, h * 0.47f, 0.04f, w / 2 - 0.08f, h * 0.5f, 0.09f, C("#c9a64a"), M(0, 0.8f));
            b.Box(-w / 2 - 0.1f, 0, 0, -w / 2, h + 0.1f, 0.1f, fr); b.Box(w / 2, 0, 0, w / 2 + 0.1f, h + 0.1f, 0.1f, fr); b.Box(-w / 2 - 0.1f, h, 0, w / 2 + 0.1f, h + 0.12f, 0.12f, fr);
            if (o.step) b.Box(-w / 2 - 0.25f, 0, 0, w / 2 + 0.25f, 0.12f, 0.45f, C(o.stepCol));
        }
        static void Chair(MB b, float x, float z, float yaw, string col, string leg)
        {
            b.Push().Tr(x, 0, z).Ry(yaw); Color lg = C(leg ?? "#4a3a2c"), cc = C(col);
            float[,] L = { { -0.19f, -0.19f }, { 0.19f, -0.19f }, { -0.19f, 0.19f }, { 0.19f, 0.19f } };
            for (int i = 0; i < 4; i++) b.Box(L[i, 0] - 0.025f, 0, L[i, 1] - 0.025f, L[i, 0] + 0.025f, 0.39f, L[i, 1] + 0.025f, lg);
            b.Box(-0.235f, 0.39f, -0.235f, 0.235f, 0.44f, 0.235f, cc); b.Box(-0.235f, 0.44f, -0.26f, 0.235f, 0.95f, -0.205f, cc); b.Box(-0.235f, 0.88f, -0.27f, 0.235f, 0.96f, -0.195f, Mul(col, 0.85f));
            b.Pop();
        }
        static void OfficeChair(MB b, float x, float z, float yaw, string col)
        {
            b.Push().Tr(x, 0, z).Ry(yaw); Color cc = C(col);
            for (int i = 0; i < 5; i++) { b.Push().Ry(i / 5f * Mathf.PI * 2f); b.Box(-0.025f, 0.04f, 0, 0.025f, 0.08f, 0.3f, C("#2a2d31")); b.Box(-0.03f, 0, 0.27f, 0.03f, 0.05f, 0.32f, C("#1a1c1f")); b.Pop(); }
            b.Cyl(0, 0.06f, 0, 0.03f, 0.36f, 6, C("#9aa0a6")); b.BBox(-0.25f, 0.4f, -0.24f, 0.25f, 0.47f, 0.24f, 0.03f, cc);
            b.Box(-0.03f, 0.42f, 0.22f, 0.03f, 0.62f, 0.27f, C("#2a2d31")); b.BBox(-0.23f, 0.6f, 0.24f, 0.23f, 1.08f, 0.31f, 0.04f, cc); b.Pop();
        }
        static void LampPost(SceneDef sc, MB b, float x, float z, bool night)
        {
            Color ir = C("#26302d");
            b.Box(x - 0.11f, 0, z - 0.11f, x + 0.11f, 0.4f, z + 0.11f, ir); b.Cyl(x, 0.38f, z, 0.065f, 3.55f, 6, ir);
            b.Box(x - 0.05f, 3.9f, z - 0.05f, x + 0.05f, 4.0f, z + 0.05f, ir);
            b.Cyl(x, 3.95f, z, 0.17f, 0.45f, 6, C(night ? "#ffd27a" : "#e9e2c8"), new MB.CylOpt { r2 = 0.23f, mat = M(night ? 2.6f : 0.15f, 0) });
            b.Cyl(x, 4.4f, z, 0.29f, 0.16f, 6, ir, new MB.CylOpt { r2 = 0.05f });
            sc.Solid(x - 0.2f, z - 0.2f, x + 0.2f, z + 0.2f);
            if (night) { sc.Light(x, 4.0f, z, 11, "#ffc684", 1.55f); sc.Glow(x, 4.15f, z, 1.7f, "#ffcf8a", 0.8f); }
        }
        static void Tree(SceneDef sc, MB b, float x, float z, int k)
        {
            b.Cyl(x, 0, z, 0.17f, 2.4f, 6, C("#6b4a31"), new MB.CylOpt { r2 = 0.12f });
            string[][] P = { new[] { "#c9772f", "#d9a441", "#b5652a", "#a8822f" }, new[] { "#d9a441", "#c98a2f", "#9c7a35", "#e0b24a" }, new[] { "#b5652a", "#c9772f", "#8a5a2a", "#d18a3a" } };
            string[] ph = P[k % 3]; Color[] cols = new Color[ph.Length]; for (int i = 0; i < ph.Length; i++) cols[i] = C(ph[i]);
            b.Ico(x, 3.0f, z, 1.55f, Color.white, new MB.IcoOpt { sub = 1, jit = 0.25f, seed = k + 1, cols = cols, sy = 0.9f });
            b.Ico(x + 0.6f, 3.8f, z - 0.35f, 1.05f, Color.white, new MB.IcoOpt { sub = 1, jit = 0.3f, seed = k + 5, cols = cols });
            b.Ico(x - 0.5f, 3.6f, z + 0.45f, 0.95f, Color.white, new MB.IcoOpt { sub = 1, jit = 0.3f, seed = k + 9, cols = cols });
            sc.Solid(x - 0.3f, z - 0.3f, x + 0.3f, z + 0.3f);
        }
        static void Bench(SceneDef sc, MB b, float x0, float z0, float x1, float z1)
        {
            bool alongX = (x1 - x0) > (z1 - z0); Color wood = C("#7a5236"), iron = C("#2d3330");
            if (alongX)
            {
                for (int i = 0; i < 3; i++) b.Box(x0, 0.42f, z0 + 0.1f + i * 0.16f, x1, 0.47f, z0 + 0.24f + i * 0.16f, wood);
                for (int i = 0; i < 2; i++) b.Box(x0, 0.6f + i * 0.18f, z0 + 0.04f, x1, 0.72f + i * 0.18f, z0 + 0.1f, wood);
                foreach (float x in new[] { x0 + 0.15f, x1 - 0.2f }) { b.Box(x, 0, z0 + 0.05f, x + 0.06f, 0.45f, z1 - 0.15f, iron); b.Box(x, 0.45f, z0 + 0.02f, x + 0.06f, 0.95f, z0 + 0.08f, iron); }
            }
            else
            {
                for (int i = 0; i < 3; i++) b.Box(x0 + 0.1f + i * 0.16f, 0.42f, z0, x0 + 0.24f + i * 0.16f, 0.47f, z1, wood);
                for (int i = 0; i < 2; i++) b.Box(x0 + 0.04f, 0.6f + i * 0.18f, z0, x0 + 0.1f, 0.72f + i * 0.18f, z1, wood);
                foreach (float z in new[] { z0 + 0.15f, z1 - 0.2f }) { b.Box(x0 + 0.05f, 0, z, x1 - 0.15f, 0.45f, z + 0.06f, iron); b.Box(x0 + 0.02f, 0.45f, z, x0 + 0.08f, 0.95f, z + 0.06f, iron); }
            }
            sc.Solid(x0, z0, x1, z1);
        }
        static void Puddle(MB b, float x, float z, float r, bool night, int k)
        {
            Vector3[] p = new Vector3[9];
            for (int i = 0; i < 9; i++) { float a = i / 9f * Mathf.PI * 2f, rr = r * (0.75f + Rnd(i, k) * 0.4f); p[8 - i] = V(x + Mathf.Cos(a) * rr * 1.3f, 0.012f, z + Mathf.Sin(a) * rr); }
            b.Poly(p, C(night ? "#1a2129" : "#6b777c"), M(0, 1));
        }
        class RoomOpt { public float wh = 3.0f; public int door = -1; public string doorFrame = "#e9e2d2"; public Vector2 floorMat = new Vector2(0, 0.12f); }
        static void SlabRoom(MB b, int W, int H, System.Func<int, int, string> floorFn, string wallLo, string wallHi, string trim, RoomOpt o)
        {
            float wh = o.wh; Color cap = C("#2c2826"), lo = C(wallLo), hi = C(wallHi), tr = C(trim);
            b.Box(-0.22f, -0.4f, -0.22f, W + 0.22f, -0.001f, H + 0.22f, C("#2f2925"), new MB.BoxOpt { no = "t" });
            for (int x = 0; x < W * 2; x++) for (int z = 0; z < H * 2; z++)
                    b.Quad(V(x / 2f, 0, z / 2f), V(x / 2f, 0, z / 2f + 0.5f), V(x / 2f + 0.5f, 0, z / 2f + 0.5f), V(x / 2f + 0.5f, 0, z / 2f), C(floorFn(x, z)), o.floorMat);
            System.Action<float, float, float, float> wl = (x0, z0, x1, z1) => { b.BoxT(x0, 0, z0, x1, 1.0f, z1, lo, cap); b.BoxT(x0, 1.0f, z0, x1, wh, z1, hi, cap); };
            wl(-0.22f, -0.22f, W + 0.22f, 0); wl(-0.22f, 0, 0, H + 0.22f);
            b.Box(0, 0.98f, 0, W, 1.05f, 0.035f, tr); b.Box(0, 0.98f, 0, 0.035f, 1.05f, H, tr);
            b.Box(0, 0, 0, W, 0.11f, 0.03f, tr); b.Box(0, 0, 0, 0.03f, 0.11f, H, tr);
            float lh = 0.32f; int dx = o.door;
            b.BoxT(W, 0, -0.22f, W + 0.22f, lh, H + 0.22f, lo, cap);
            if (dx >= 0)
            {
                b.BoxT(-0.22f, 0, H, dx, lh, H + 0.22f, lo, cap); b.BoxT(dx + 1, 0, H, W, lh, H + 0.22f, lo, cap);
                Color fr = C(o.doorFrame);
                b.Box(dx - 0.1f, 0, H - 0.02f, dx, 0.5f, H + 0.24f, fr); b.Box(dx + 1, 0, H - 0.02f, dx + 1.1f, 0.5f, H + 0.24f, fr);
                b.Box(dx, 0, H, dx + 1, 0.025f, H + 0.22f, C("#b9a98f")); b.Box(dx + 0.08f, 0.005f, H - 0.72f, dx + 0.92f, 0.02f, H - 0.06f, C("#3d3029")); b.Box(dx + 0.14f, 0.02f, H - 0.66f, dx + 0.86f, 0.024f, H - 0.12f, C("#5b463a"));
            }
            else b.BoxT(-0.22f, 0, H, W, lh, H + 0.22f, lo, cap);
        }
        static SceneDef Base(string name, float S, int W, int H, bool outdoor, string title, bool night)
        {
            return new SceneDef { name = name, S = S, W = W, H = H, outdoor = outdoor, title = title, night = night };
        }
        static EnvDef Env(string top, string bot, string fog, float fogD, Vector3 sunDir, string sunC, float sunK, string skyC, float skyK, string groundC, float groundK, float shK, float exp)
        {
            return new EnvDef { skyTop = Pal.Hex(top), skyBot = Pal.Hex(bot), fog = fog != null ? Pal.Hex(fog) : Color.black, fogD = fogD, sunDir = sunDir.normalized, sunC = sunC, sunK = sunK, skyC = skyC, skyK = skyK, groundC = groundC, groundK = groundK, shK = shK, exp = exp };
        }
        static ActorDef Actor(string look, float x, float z, float yaw) { return new ActorDef { look = look, x = x, z = z, yaw = yaw }; }

        // ---------- the square ----------
        static SceneDef Square(SceneOpts op)
        {
            bool night = op.night; SceneDef sc = Base("square", 2, 18, 14, true, "Valdrana · the square", night); MB b = sc.b;
            int wi = 0;
            System.Func<string> ws = () => { wi++; float r = Rnd(wi, 7); return night ? (r < 0.58f ? "lit" : "dark") : (r < 0.12f ? "lit" : "day"); };
            System.Action<float, float, float, string> glowWin = (x, y, z, st) => { if (night && st == "lit" && sc.glows.Count < 60) sc.Glow(x, y, z, 1.25f, "#ffcf7a", 0.22f); };
            // ground, streets, pavers
            b.Quad(V(-180, -0.04f, -180), V(-180, -0.04f, 220), V(220, -0.04f, 220), V(220, -0.04f, -180), C(night ? "#1f2522" : "#55604f"));
            b.Quad(V(-0.2f, -0.01f, -0.2f), V(-0.2f, -0.01f, 28.2f), V(36.2f, -0.01f, 28.2f), V(36.2f, -0.01f, -0.2f), C(night ? "#2a2b2a" : "#6a6b65"));
            string[] pav = night ? new[] { "#5f615e", "#666865", "#5b5d5a", "#6a6c68" } : new[] { "#8f9089", "#979891", "#8a8b84", "#9c9d95", "#93948c" };
            for (int x = 0; x < 36; x++) for (int z = 0; z < 28; z++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - 18) * (x + 0.5f - 18) + (z + 0.5f - 16) * (z + 0.5f - 16));
                    string col = pav[Mathf.Clamp(Mathf.FloorToInt(Rnd(x * 31 + z * 7, 1) * pav.Length), 0, pav.Length - 1)];
                    if (d > 2.6f && d < 4.3f) col = night ? "#6e6858" : (Rnd(x + z * 3, 2) < 0.5f ? "#b3aa93" : "#aba28b");
                    b.Quad(V(x + 0.03f, 0, z + 0.03f), V(x + 0.03f, 0, z + 0.97f), V(x + 0.97f, 0, z + 0.97f), V(x + 0.97f, 0, z + 0.03f), C(col), M(0, night ? 0.45f : 0.22f));
                }
            Color walk = C(night ? "#55574f" : "#a8a69d"), road = C(night ? "#24272a" : "#3d4044"), stripe = C("#d8d6cc");
            b.Box(-8, 0, 28.2f, 46, 0.13f, 29.6f, walk); b.Quad(V(-60, 0, 29.6f), V(-60, 0, 35.6f), V(80, 0, 35.6f), V(80, 0, 29.6f), road, M(0, 0.55f));
            for (float x = -50; x < 75; x += 3.2f) b.Box(x, 0.004f, 32.5f, x + 1.6f, 0.01f, 32.7f, stripe);
            b.Box(36.2f, 0, -14, 37.6f, 0.13f, 29.6f, walk); b.Quad(V(37.6f, 0, -60), V(37.6f, 0, 29.6f), V(43.6f, 0, 29.6f), V(43.6f, 0, -60), road, M(0, 0.55f));
            for (float z = -50; z < 29; z += 3.2f) b.Box(40.5f, 0.004f, z, 40.7f, 0.01f, z + 1.6f, stripe);
            b.Box(-8, 0, 35.6f, 60, 0.13f, 37.4f, walk); b.Box(43.6f, 0, -40, 45.4f, 0.13f, 35.6f, walk);
            b.Box(-3, 0, -3, 36.2f, 0.1f, -0.2f, walk); b.Box(-3, 0, -0.2f, -0.2f, 0.1f, 28.2f, walk);
            for (float x = 1; x < 36; x += 2.5f) b.Cyl(x, 0, 28.5f, 0.09f, 0.75f, 6, C("#3a3f3d"));
            for (float z = 1.5f; z < 28; z += 2.5f) b.Cyl(36.5f, 0, z, 0.09f, 0.75f, 6, C("#3a3f3d"));
            // background town (not walkable)
            string[] palette = { "#d9b98f", "#c98f6a", "#e3d0a8", "#d7a68a", "#bfa07a", "#e6c7a0", "#c7a98e", "#d3b48f" };
            System.Action<float, float, float, float, float, int, string> bgB = (x0, z0, x1, z1, h, k, face) =>
            {
                string colH = palette[k % palette.Length]; Color col = C(colH);
                b.BoxT(x0, 0, z0, x1, h, z1, col, C("#7a4a38"));
                if (Rnd(k, 4) < 0.6f) b.Gable(x0, z0, x1, z1, h, 1.6f + Rnd(k, 5), C("#9a5640"), (x1 - x0) > (z1 - z0), 0.3f, col);
                bool along = face == "s" || face == "n"; float len = along ? x1 - x0 : z1 - z0; int n = Mathf.Max(1, Mathf.FloorToInt(len / 2.1f));
                for (int f = 0; f * 2.9f + 1.4f < h - 0.8f; f++) for (int i = 0; i < n; i++)
                    {
                        float u = (i + 0.5f) * len / n, y = 1.5f + f * 2.9f;
                        string st = night ? (Rnd(i + f * 13 + k * 7, 8) < 0.42f ? "lit" : "dark") : "day"; Glass g = G(st);
                        Vector3[] q;
                        if (face == "s") q = new[] { V(x0 + u - 0.4f, y - 0.6f, z1 + 0.02f), V(x0 + u + 0.4f, y - 0.6f, z1 + 0.02f), V(x0 + u + 0.4f, y + 0.6f, z1 + 0.02f), V(x0 + u - 0.4f, y + 0.6f, z1 + 0.02f) };
                        else if (face == "n") q = new[] { V(x0 + u + 0.4f, y - 0.6f, z0 - 0.02f), V(x0 + u - 0.4f, y - 0.6f, z0 - 0.02f), V(x0 + u - 0.4f, y + 0.6f, z0 - 0.02f), V(x0 + u + 0.4f, y + 0.6f, z0 - 0.02f) };
                        else if (face == "e") q = new[] { V(x1 + 0.02f, y - 0.6f, z0 + u + 0.4f), V(x1 + 0.02f, y - 0.6f, z0 + u - 0.4f), V(x1 + 0.02f, y + 0.6f, z0 + u - 0.4f), V(x1 + 0.02f, y + 0.6f, z0 + u + 0.4f) };
                        else q = new[] { V(x0 - 0.02f, y - 0.6f, z0 + u - 0.4f), V(x0 - 0.02f, y - 0.6f, z0 + u + 0.4f), V(x0 - 0.02f, y + 0.6f, z0 + u + 0.4f), V(x0 - 0.02f, y + 0.6f, z0 + u - 0.4f) };
                        b.Poly(q, C(g.c), g.m);
                    }
            };
            int kk = 0;
            for (float x = -16; x < 56; kk++) { float w = 6 + Rnd(kk, 11) * 5; bgB(x, -15, x + w - 0.3f, -3.5f, 8 + Rnd(kk, 12) * 7, kk, "s"); x += w; }
            for (float z = -3; z < 42; kk++) { float w = 6 + Rnd(kk, 13) * 5; bgB(-16, z, -3.5f, z + w - 0.3f, 8 + Rnd(kk, 14) * 6, kk, "e"); z += w; }
            for (float x = -3; x < 60; kk++) { float w = 6 + Rnd(kk, 15) * 4; bgB(x, 38.5f, x + w - 0.3f, 48, 6.5f + Rnd(kk, 16) * 4, kk, "n"); x += w; }
            for (float z = -14; z < 36; kk++) { float w = 6 + Rnd(kk, 17) * 4; bgB(46.5f, z, 56, z + w - 0.3f, 7 + Rnd(kk, 18) * 5, kk, "w"); z += w; }
            for (int i = 0; i < 18; i++)
            {
                float a = -3.5f + i * 0.16f + Rnd(i, 19) * 0.08f, d = 190 + Rnd(i, 20) * 70, x = 18 + Mathf.Cos(a) * d, z = 14 + Mathf.Sin(a) * d, r = 38 + Rnd(i, 21) * 36, h = 48 + Rnd(i, 22) * 50, a0 = Rnd(i, 23) * 3;
                b.Cyl(x, -2, z, r, h, 7, C(night ? "#1d2633" : "#66788a"), new MB.CylOpt { r2 = 0, a0 = a0 });
                b.Cyl(x, h * 0.7f - 2, z, r * 0.3f, h * 0.3f, 7, C(night ? "#4a5668" : "#e9eef2"), new MB.CylOpt { r2 = 0, a0 = a0 });
            }
            // Elena's building
            Color wallH = C("#d8b48a"), trimH = C("#efe2c8");
            b.BoxT(0, 0, 4, 8, 8.4f, 12, wallH, C("#8c4a35")); b.Box(-0.06f, 0, 3.94f, 8.06f, 0.7f, 12.06f, C("#b39470"));
            foreach (float y in new[] { 2.8f, 5.6f }) b.Box(-0.08f, y - 0.07f, 3.92f, 8.08f, y + 0.07f, 12.08f, trimH);
            b.Box(-0.14f, 8.3f, 3.86f, 8.14f, 8.56f, 12.14f, trimH);
            b.Gable(0, 4, 8, 12, 8.56f, 2.5f, C("#a9573d"), false, 0.45f, wallH); b.Box(5.6f, 8.6f, 9.5f, 6.3f, 11.6f, 10.2f, C("#a9573d")); b.Box(5.5f, 11.6f, 9.4f, 6.4f, 11.8f, 10.3f, C("#7a3e2c"));
            OnFace(b, "e", 8, 0, 7.0f, q => Door(q, 1.25f, 2.35f, new DoorOpt { col = "#5a3a28" }));
            float[] ys = { 1.55f, 4.3f, 7.1f }; float[][] zss = { new[] { 5f, 9f, 11f }, new[] { 5f, 7f, 9f, 11f }, new[] { 5f, 7f, 9f, 11f } };
            for (int f = 0; f < 3; f++) foreach (float z in zss[f])
                {
                    string st = ws(); float y = ys[f]; bool fl = f == 1 && z != 9f;
                    OnFace(b, "e", 8, y, z, q => Win(q, 0.85f, 1.4f, new WinOpt { state = st, shut = "#4d7a5c", flowers = fl }));
                    glowWin(8.3f, y, z, st);
                }
            foreach (float y in new[] { 4.3f, 7.1f }) foreach (float x in new[] { 1.6f, 4f, 6.4f })
                {
                    string st = ws(); OnFace(b, "s", x, y, 12, q => Win(q, 0.85f, 1.4f, new WinOpt { state = st, shut = "#4d7a5c" })); glowWin(x, y, 12.3f, st);
                    string st2 = ws(); OnFace(b, "n", x, y, 4, q => Win(q, 0.85f, 1.4f, new WinOpt { state = st2, shut = "#4d7a5c" }));
                }
            foreach (float x in new[] { 1.6f, 6.4f }) { string st = ws(); OnFace(b, "s", x, 1.55f, 12, q => Win(q, 0.85f, 1.4f, new WinOpt { state = st, shut = "#4d7a5c" })); }
            Color dk = C("#2b2f2e");
            b.Box(8, 2.86f, 8.3f, 8.95f, 3.0f, 9.7f, C("#cfc2a8")); b.Box(8.9f, 3.0f, 8.3f, 8.95f, 3.9f, 9.7f, dk); b.Box(8.0f, 3.85f, 8.3f, 8.98f, 3.92f, 8.36f, dk); b.Box(8.0f, 3.85f, 9.64f, 8.98f, 3.92f, 9.7f, dk);
            for (float z = 8.4f; z < 9.7f; z += 0.18f) b.Box(8.92f, 3.0f, z, 8.95f, 3.88f, z + 0.025f, dk);
            OnFace(b, "e", 8.02f, 3.35f, 5.0f, q => q.Sign(V(0, 0, 0.01f), "s", 1.3f, 0.37f, "street"));
            b.Box(8.02f, 2.45f, 7.85f, 8.25f, 2.75f, 8.05f, dk); b.Cyl(8.3f, 2.25f, 7.95f, 0.09f, 0.22f, 6, C(night ? "#ffd27a" : "#e9e2c8"), new MB.CylOpt { mat = M(night ? 2f : 0.1f, 0) });
            if (night) { sc.Light(8.6f, 2.4f, 7.4f, 6, "#ffc684", 1.6f); sc.Glow(8.35f, 2.4f, 7.95f, 0.9f, "#ffcf8a", 0.8f); }
            // care home
            Color wallC = C("#e2c6b8");
            b.BoxT(0, 0, 16, 8, 6.0f, 24, wallC, C("#9e5a48")); b.Box(-0.06f, 0, 15.94f, 8.06f, 0.6f, 24.06f, C("#bfa497"));
            b.Box(-0.08f, 2.93f, 15.92f, 8.08f, 3.07f, 24.08f, C("#f4e8e0")); b.Box(-0.14f, 5.9f, 15.86f, 8.14f, 6.14f, 24.14f, C("#f4e8e0")); b.Gable(0, 16, 8, 24, 6.14f, 2.0f, C("#9e5a48"), false, 0.4f, wallC);
            OnFace(b, "e", 8, 0, 19.0f, q => Door(q, 1.3f, 2.3f, new DoorOpt { col = "#7a4b36" }));
            b.Box(8, 2.5f, 18.0f, 9.2f, 2.62f, 20.0f, C("#7a4b36")); b.Box(9.05f, 0, 18.05f, 9.15f, 2.5f, 18.15f, C("#e9e2d2")); b.Box(9.05f, 0, 19.85f, 9.15f, 2.5f, 19.95f, C("#e9e2d2"));
            OnFace(b, "e", 8.02f, 3.5f, 19.0f, q => q.Sign(V(0, 0, 0.01f), "s", 2.9f, 0.54f, "care"));
            float[] cys = { 1.5f, 4.4f }; float[][] czs = { new[] { 17f, 21.2f, 22.8f }, new[] { 17f, 19f, 21f, 22.8f } };
            for (int f = 0; f < 2; f++) foreach (float z in czs[f]) { string st = ws(); float y = cys[f]; OnFace(b, "e", 8, y, z, q => Win(q, 0.85f, 1.3f, new WinOpt { state = st, shut = "#7a5a3a" })); glowWin(8.3f, y, z, st); }
            foreach (float y in cys) foreach (float x in new[] { 2f, 4f, 6f }) { string st = ws(); OnFace(b, "s", x, y, 24, q => Win(q, 0.85f, 1.3f, new WinOpt { state = st, shut = "#7a5a3a" })); }
            if (night) sc.Light(8.7f, 2.3f, 19, 6, "#ffc684", 1.4f);
            // clinic
            Color wallK = C("#eef1ec"), teal = C("#2a7f7a");
            b.BoxT(14, 0, 0, 24, 6.4f, 8, wallK, C("#aab1ad")); b.Box(13.95f, 0, -0.05f, 24.05f, 0.5f, 8.05f, C("#a9b0ad")); b.Box(13.93f, 3.0f, -0.07f, 24.07f, 3.32f, 8.07f, teal);
            b.Box(13.9f, 6.4f, -0.1f, 24.1f, 6.95f, 0.12f, wallK); b.Box(13.9f, 6.4f, 7.88f, 24.1f, 6.95f, 8.1f, wallK); b.Box(13.9f, 6.4f, -0.1f, 14.12f, 6.95f, 8.1f, wallK); b.Box(23.88f, 6.4f, -0.1f, 24.1f, 6.95f, 8.1f, wallK);
            b.Box(16, 6.4f, 2, 17.6f, 7.3f, 3.2f, C("#c9ced0")); b.Box(20.5f, 6.4f, 3.5f, 21.6f, 7.0f, 4.6f, C("#c9ced0"));
            OnFace(b, "s", 19, 0, 8, q => Door(q, 1.7f, 2.45f, new DoorOpt { glass = true, lit = true, frame = "#2a7f7a", stepCol = "#c9cdcb" }));
            b.Box(17.5f, 2.62f, 8, 20.5f, 2.76f, 9.4f, teal); b.Box(17.55f, 0, 9.25f, 17.65f, 2.62f, 9.35f, C("#d0d5d3")); b.Box(20.35f, 0, 9.25f, 20.45f, 2.62f, 9.35f, C("#d0d5d3"));
            OnFace(b, "s", 19, 3.95f, 8.02f, q => q.Sign(V(0, 0, 0.01f), "s", 3.6f, 0.79f, "clinica", M(night ? 0.7f : 0.05f, 0)));
            foreach (float x in new[] { 15.6f, 22.4f }) { string st = night ? "lit" : "day"; OnFace(b, "s", x, 1.55f, 8, q => Win(q, 1.9f, 1.5f, new WinOpt { state = st, frame = "#2a7f7a", t = 0.05f })); glowWin(x, 1.55f, 8.3f, st); }
            foreach (float x in new[] { 15.4f, 17.8f, 20.2f, 22.6f }) { string st = ws(); OnFace(b, "s", x, 4.75f, 8, q => Win(q, 1.5f, 1.3f, new WinOpt { state = st, frame = "#2a7f7a", t = 0.05f, sill = false })); glowWin(x, 4.75f, 8.3f, st); }
            foreach (float z in new[] { 1.8f, 4f, 6.2f }) foreach (float y in new[] { 1.55f, 4.75f }) { string st = ws(); OnFace(b, "e", 24, y, z, q => Win(q, 1.3f, 1.3f, new WinOpt { state = st, frame = "#2a7f7a", t = 0.05f, sill = false })); }
            b.Box(24.0f, 4.0f, 7.05f, 24.9f, 4.9f, 7.2f, C("#f4f6f4")); b.BoxM(24.3f, 4.1f, 7.03f, 24.6f, 4.8f, 7.22f, teal, M(night ? 1.6f : 0.2f, 0)); b.BoxM(24.1f, 4.3f, 7.03f, 24.8f, 4.6f, 7.22f, teal, M(night ? 1.6f : 0.2f, 0));
            if (night) { sc.Light(19, 2.4f, 9.6f, 8, "#bff0e8", 1.5f); sc.Glow(24.45f, 4.45f, 7.12f, 1.2f, "#7fe0d0", 0.7f); }
            // pharmacy
            Color wallP = C("#e8dcc4"), green = C("#1e6b46");
            b.BoxT(26, 0, 0, 34, 6.2f, 8, wallP, C("#9e5a48")); b.Box(25.95f, 0, -0.05f, 34.05f, 0.55f, 8.05f, C("#bfae8f"));
            b.Box(25.92f, 2.95f, -0.08f, 34.08f, 3.08f, 8.08f, C("#f7efe0")); b.Box(25.86f, 6.1f, -0.14f, 34.14f, 6.32f, 8.14f, C("#f7efe0")); b.Gable(26, 0, 34, 8, 6.32f, 2.2f, C("#9e5a48"), true, 0.45f, wallP);
            OnFace(b, "s", 27.4f, 1.35f, 8, q => Win(q, 1.6f, 1.9f, new WinOpt { art = "soleaWin", mat = M(night ? 0.9f : 0.25f, 0.5f), frame = "#1e6b46", noMull = true, sill = false }));
            OnFace(b, "s", 29.2f, 0, 8, q => Door(q, 1.2f, 2.3f, new DoorOpt { glass = true, lit = true, frame = "#1e6b46" }));
            for (int i = 0; i < 12; i++)
            {
                float x = 26.5f + i * 0.4f; Color aw = i % 2 == 1 ? C("#f2f2ea") : green;
                b.Quad(V(x, 3.0f, 8.01f), V(x + 0.4f, 3.0f, 8.01f), V(x + 0.4f, 2.55f, 9.2f), V(x, 2.55f, 9.2f), aw);
                b.Quad(V(x, 2.55f, 9.2f), V(x + 0.4f, 2.55f, 9.2f), V(x + 0.4f, 2.33f, 9.2f), V(x, 2.33f, 9.2f), aw);
            }
            OnFace(b, "s", 29, 3.62f, 8.02f, q => q.Sign(V(0, 0, 0.01f), "s", 3.4f, 0.74f, "farmacia", M(night ? 0.6f : 0.05f, 0)));
            b.Box(32.15f, 3.5f, 8.0f, 32.25f, 4.5f, 8.85f, dk);
            Color cross = C("#2fd36a"); Vector2 cm = M(night ? 2.4f : 0.6f, 0);
            b.BoxM(32.12f, 3.66f, 8.32f, 32.28f, 4.34f, 8.58f, cross, cm); b.BoxM(32.12f, 3.89f, 8.12f, 32.28f, 4.11f, 8.78f, cross, cm);
            foreach (float x in new[] { 27.2f, 29.6f, 32f }) { string st = ws(); OnFace(b, "s", x, 4.6f, 8, q => Win(q, 0.85f, 1.3f, new WinOpt { state = st, shut = "#6a5a3a" })); glowWin(x, 4.6f, 8.3f, st); }
            foreach (float z in new[] { 2f, 6f }) foreach (float y in new[] { 1.5f, 4.6f }) { string st = ws(); OnFace(b, "e", 34, y, z, q => Win(q, 0.85f, 1.3f, new WinOpt { state = st, shut = "#6a5a3a" })); }
            sc.Glow(32.2f, 4.0f, 8.45f, 1.1f, "#5dff96", night ? 0.8f : 0.25f);
            if (night) { sc.Light(32.2f, 4.0f, 9.2f, 6, "#5dff96", 1.2f); sc.Light(27.4f, 1.4f, 8.8f, 5, "#ffb0cc", 1.0f); }
            // vespa
            b.Push().Tr(33.2f, 0, 9.6f).Ry(0.2f); b.Cyl(0, 0.0f, -0.5f, 0.2f, 0.12f, 8, C("#1c1c1c")); b.Cyl(0, 0.0f, 0.55f, 0.2f, 0.12f, 8, C("#1c1c1c"));
            b.BBox(-0.22f, 0.22f, -0.75f, 0.22f, 0.7f, 0.1f, 0.08f, C("#9fd3c7")); b.BBox(-0.2f, 0.2f, 0.25f, 0.2f, 1.0f, 0.55f, 0.06f, C("#9fd3c7")); b.Box(-0.18f, 0.72f, -0.65f, 0.18f, 0.8f, -0.05f, C("#3a2a22")); b.Box(-0.35f, 1.0f, 0.42f, 0.35f, 1.04f, 0.47f, C("#2b2b2b")); b.Pop();
            sc.Solid(32.7f, 9.0f, 33.7f, 10.2f);
            // kiosk
            b.Box(10, 0, 20, 12.4f, 2.3f, 22, C("#2f6f6a")); b.Box(9.75f, 2.3f, 19.75f, 12.65f, 2.42f, 22.25f, C("#d9a441")); b.Cyl(11.2f, 2.42f, 21, 1.9f, 0.5f, 4, C("#d9a441"), new MB.CylOpt { r2 = 0.15f, a0 = Mathf.PI / 4 });
            b.Box(10.2f, 0.9f, 22.0f, 12.2f, 1.9f, 22.06f, C("#1d2b2a")); b.Sign(V(11.2f, 1.4f, 22.08f), "s", 1.9f, 0.72f, "mags"); b.Box(10.1f, 0.86f, 22.0f, 12.3f, 0.92f, 22.35f, C("#e8dcc4"));
            b.Sign(V(11.2f, 2.72f, 22.3f), "s", 1.6f, 0.4f, "lavoce"); b.Sign(V(12.7f, 2.72f, 21), "e", 1.4f, 0.35f, "lavoce");
            b.Push().Tr(12.9f, 0, 21.2f).Ry(Mathf.PI / 2); b.Box(-0.35f, 0, -0.05f, 0.35f, 1.05f, 0.05f, C("#3a3a3a")); b.Sign(V(0, 0.62f, 0.06f), "s", 0.6f, 0.75f, "news"); b.Pop();
            sc.Light(11.2f, 2.15f, 22.6f, 5, "#ffd8a0", night ? 1.6f : 0.6f);
            sc.Solid(10, 20, 12.4f, 22); sc.Solid(12.6f, 20.7f, 13.2f, 21.7f);
            // fountain
            Color water = C(night ? "#1d3446" : "#5d8c9c");
            b.Tube(18, 0, 16, 1.72f, 2.02f, 0.55f, 12, C("#a7a196"), new MB.TubeOpt { top = C("#c2bbad") }); b.Tube(18, 0.55f, 16, 1.66f, 2.1f, 0.09f, 12, C("#bdb6a8"), null);
            b.Cyl(18, 0, 16, 1.73f, 0.4f, 12, water, new MB.CylOpt { mat = M(night ? 0.12f : 0.05f, 1) });
            for (int i = 0; i < 4; i++) { float a = i / 4f * Mathf.PI * 2 + 0.4f; b.Cyl(18 + Mathf.Cos(a) * 0.95f, 0.4f, 16 + Mathf.Sin(a) * 0.95f, 0.12f, 0.008f, 8, C(night ? "#2f4a5e" : "#8fb8c6"), new MB.CylOpt { mat = M(0.05f, 1) }); }
            b.Cyl(18, 0.4f, 16, 0.26f, 1.15f, 8, C("#b8b2a6")); b.Cyl(18, 1.35f, 16, 0.3f, 0.25f, 10, C("#bdb6a8"), new MB.CylOpt { r2 = 0.75f }); b.Cyl(18, 1.55f, 16, 0.68f, 0.04f, 10, water, new MB.CylOpt { mat = M(0, 1) }); b.Ico(18, 1.95f, 16, 0.15f, C("#c9c2b4"));
            sc.Solid(16.1f, 14.1f, 19.9f, 17.9f);
            // billboard
            Color post = C("#55595a");
            b.Box(30.85f, 0, 14.4f, 31.05f, 1.7f, 14.6f, post); b.Box(30.85f, 0, 17.4f, 31.05f, 1.7f, 17.6f, post); b.Box(30.7f, 1.6f, 13.85f, 31.0f, 4.45f, 18.15f, C("#e9edf3"));
            b.Sign(V(31.012f, 3.02f, 16), "e", 4.1f, 2.7f, "panacea", M(night ? 0.65f : 0.06f, 0.25f));
            b.Box(31.0f, 4.45f, 15.95f, 31.6f, 4.52f, 16.05f, dk); b.Box(31.45f, 4.3f, 15.8f, 31.75f, 4.45f, 16.2f, dk);
            if (night) sc.Glow(31.5f, 4.3f, 16, 1.0f, "#d9e8ff", 0.5f);
            sc.Solid(30.75f, 14.3f, 31.1f, 14.7f); sc.Solid(30.75f, 17.3f, 31.1f, 17.7f);
            // benches, lamps, trees, planter, puddles
            Bench(sc, b, 22.4f, 18.4f, 25.6f, 19.4f); Bench(sc, b, 11.2f, 12.4f, 12.2f, 15.6f);
            float[,] lp = { { 14, 12 }, { 23.2f, 12 }, { 25.2f, 22.8f }, { 6.8f, 24.8f } };
            for (int i = 0; i < 4; i++) LampPost(sc, b, lp[i, 0], lp[i, 1], night);
            float[,] tp = { { 27, 24 }, { 2.4f, 25.2f }, { 32.6f, 21.6f } };
            for (int i = 0; i < 3; i++) Tree(sc, b, tp[i, 0], tp[i, 1], i);
            b.Box(8.8f, 0, 14.4f, 10, 0.75f, 17.6f, C("#8a6a4f")); b.Box(8.9f, 0.7f, 14.5f, 9.9f, 0.76f, 17.5f, C("#4a3626"));
            string[] flw = { "#c96f8a", "#e9e2d0", "#d6334a" };
            for (int i = 0; i < 9; i++) b.Ico(9.15f + Rnd(i, 30) * 0.7f, 0.86f, 14.7f + i * 0.33f, 0.13f, C(flw[i % 3]), new MB.IcoOpt { seed = i });
            sc.Solid(8.8f, 14.4f, 10, 17.6f);
            Puddle(b, 15, 20.6f, 0.9f, night, 1); Puddle(b, 25.5f, 14, 1.1f, night, 2); Puddle(b, 5.8f, 14.6f, 0.7f, night, 3); Puddle(b, 29.5f, 25.5f, 1.2f, night, 4); Puddle(b, 20.5f, 9.8f, 0.8f, night, 5);
            // people
            if (!night)
            {
                sc.actors.Add(Actor("bruna", 13, 15, 0.6f)); sc.Solid(12.7f, 14.7f, 13.3f, 15.3f);
                Inter br = sc.I("bruna", "Talk to Signora Bruna", V(13, 2.35f, 15), 7, 7, 6, 8, 7, 8); br.actor = "bruna";
                sc.actors.Add(new ActorDef { look = "walkA", x = 6, z = 27, wander = true, speed = 1.25f });
                sc.actors.Add(new ActorDef { look = "walkB", x = 30, z = 11, wander = true, speed = 1.25f });
            }
            else sc.actors.Add(new ActorDef { look = "walkC", x = 6, z = 27, wander = true, speed = 1.25f });
            sc.labels.Add(new KeyValuePair<string, Vector3>("Home", V(4, 11.6f, 8))); sc.labels.Add(new KeyValuePair<string, Vector3>("Care home", V(4, 8.8f, 20)));
            sc.labels.Add(new KeyValuePair<string, Vector3>("Clinic", V(19, 8.0f, 4))); sc.labels.Add(new KeyValuePair<string, Vector3>("Pharmacy", V(30, 9.2f, 4))); sc.labels.Add(new KeyValuePair<string, Vector3>("La Voce", V(11.2f, 3.6f, 21)));
            sc.I("door:flat", "Go home", V(8.2f, 2.3f, 7.0f), 4, 3).door = new DoorDef { to = "flat", spawn = new Vector2Int(4, 5), face = new Vector2(-1, 0) };
            sc.I("door:care", "Enter the care home", V(8.2f, 2.3f, 19.0f), 4, 9).door = new DoorDef { to = "care", spawn = new Vector2Int(4, 4), face = new Vector2(-1, 0) };
            sc.I("door:clinic", "Enter the clinic", V(19, 2.5f, 8.2f), 9, 4).door = new DoorDef { to = "clinic", spawn = new Vector2Int(6, 7), face = new Vector2(0, -1) };
            sc.I("door:pharmacy", "Enter the pharmacy", V(29.2f, 2.4f, 8.2f), 14, 4).door = new DoorDef { to = "pharmacy", spawn = new Vector2Int(4, 4), face = new Vector2(0, -1) };
            sc.I("kiosk", "Read today’s La Voce", V(11.2f, 2.0f, 22.2f), 7, 10, 6, 11, 5, 11, 4, 10);
            sc.I("window", "Look at the pharmacy window", V(27.4f, 1.6f, 8.2f), 13, 4);
            sc.I("billboard", "Read the billboard", V(31.2f, 3.0f, 16), 16, 8, 16, 7);
            sc.I("fountain", "Look at the fountain", V(18, 1.9f, 16), 10, 8, 10, 7, 8, 9, 7, 8);
            sc.Solid(0, 4, 8, 12); sc.Solid(0, 16, 8, 24); sc.Solid(14, 0, 24, 8); sc.Solid(26, 0, 34, 8);
            sc.rain = true;
            sc.env = night
                ? Env("#0a1322", "#26364d", "#1e2b40", 0.015f, V(-0.4f, 0.75f, 0.55f), "#9db4e0", 0.26f, "#3a4e74", 0.5f, "#1a1d26", 0.4f, 0.5f, 1.15f)
                : Env("#6f879b", "#b8c3c8", "#a9b5bc", 0.0072f, V(0.55f, 0.78f, 0.42f), "#fff0dc", 0.95f, "#b8c8d6", 0.62f, "#7a7266", 0.38f, 0.7f, 1.0f);
            return sc;
        }

        // ---------- Elena's flat ----------
        static SceneDef Flat(SceneOpts op)
        {
            bool night = op.night; SceneDef sc = Base("flat", 1, 9, 7, false, "Elena’s flat", night); MB b = sc.b;
            string[] planks = { "#93613c", "#8a5a37", "#9a6842", "#8f5e3a" };
            SlabRoom(b, 9, 7, (x, z) => planks[(z + (x + (z % 3) * 2) / 5) % 4], "#c9ab84", "#dcc39c", "#f1e6d0", new RoomOpt { door = 4, floorMat = M(0, 0.25f) });
            // north wall: cork board, window, lamp, desk, sideboard
            b.Sign(V(2.4f, 1.5f, 0.015f), "s", 2.0f, 0.95f, "board");
            OnFace(b, "s", 5.9f, 1.75f, 0, q => Win(q, 1.3f, 1.1f, new WinOpt { state = night ? "rainNight" : "rainDay", frame = "#efe6d4" }));
            Color dk = C("#2b2f2e");
            b.Box(3.55f, 0, 0.15f, 3.85f, 0.05f, 0.45f, dk); b.Cyl(3.7f, 0.05f, 0.3f, 0.025f, 1.45f, 6, dk); b.Cyl(3.7f, 1.42f, 0.3f, 0.26f, 0.32f, 8, C("#e8a948"), new MB.CylOpt { r2 = 0.16f, mat = M(night ? 1.2f : 0.5f, 0) });
            b.Box(4.4f, 0.72f, 0.05f, 6.3f, 0.77f, 0.95f, C("#7b5638"));
            float[,] dl = { { 4.45f, 0.1f }, { 6.2f, 0.1f }, { 4.45f, 0.85f }, { 6.2f, 0.85f } };
            for (int i = 0; i < 4; i++) b.Box(dl[i, 0], 0, dl[i, 1], dl[i, 0] + 0.05f, 0.72f, dl[i, 1] + 0.05f, C("#5d4029"));
            b.Box(4.95f, 0.77f, 0.3f, 5.75f, 0.8f, 0.82f, C("#3b3f44")); b.Push().Tr(5.35f, 0.8f, 0.32f).Rx(-0.25f); b.Box(-0.4f, 0, -0.02f, 0.4f, 0.5f, 0.0f, C("#2c3237")); b.Sign(V(0, 0.25f, 0.003f), "s", 0.74f, 0.44f, "laptop", M(night ? 1.2f : 0.7f, 0)); b.Pop();
            b.Cyl(4.7f, 0.77f, 0.55f, 0.05f, 0.11f, 8, C("#e9e4d8")); OfficeChair(b, 5.35f, 1.05f, 0, "#4f6d7a");
            b.Box(7.1f, 0, 0.05f, 8.6f, 0.6f, 0.42f, C("#e8e4dc")); b.Box(7.15f, 0.08f, 0.42f, 7.8f, 0.52f, 0.43f, C("#d8d2c6")); b.Box(7.9f, 0.08f, 0.42f, 8.55f, 0.52f, 0.43f, C("#d8d2c6"));
            // west wall: photo shelf, books, kitchen
            b.Box(0.02f, 1.25f, 1.6f, 0.36f, 1.3f, 3.2f, C("#7b5638"));
            b.Push().Tr(0.12f, 1.3f, 2.25f).Ry(Mathf.PI / 2).Rx(-0.12f); b.Box(-0.2f, 0, -0.02f, 0.2f, 0.48f, 0.02f, C(op.upgrades.Contains("frame") ? "#3a2a1e" : "#c9a35a"));
            if (op.upgrades.Contains("frame")) b.Box(-0.23f, -0.02f, -0.03f, 0.23f, 0.5f, 0.01f, C("#5a3d27"));
            b.Sign(V(0, 0.24f, 0.022f), "s", 0.34f, 0.42f, "photo"); b.Pop();
            b.Cyl(0.18f, 1.3f, 2.9f, 0.06f, 0.16f, 8, C("#e8e0d0")); b.Ico(0.18f, 1.5f, 2.9f, 0.1f, C("#5f8a4a"), new MB.IcoOpt { seed = 4 });
            Color shelf = C("#6b4a31");
            b.Box(0.05f, 0, 3.4f, 0.1f, 1.9f, 4.8f, C("#5a3d27")); b.Box(0.05f, 0, 3.4f, 0.65f, 1.9f, 3.45f, shelf); b.Box(0.05f, 0, 4.75f, 0.65f, 1.9f, 4.8f, shelf); b.Box(0.05f, 1.86f, 3.4f, 0.65f, 1.9f, 4.8f, shelf);
            string[] bookC = { "#8f3f3a", "#2e6f8e", "#d9a441", "#4f7a45", "#e8e0d0", "#6d5a8a" };
            for (int r = 0; r < 3; r++)
            {
                b.Box(0.08f, 0.1f + r * 0.6f, 3.45f, 0.62f, 0.13f + r * 0.6f, 4.75f, C("#5a3d27"));
                float z = 3.48f;
                for (int i = 0; z < 4.7f; i++) { float w = 0.05f + Rnd(i + r * 20, 40) * 0.05f, h = 0.32f + Rnd(i + r * 20, 41) * 0.15f; b.Box(0.12f, 0.13f + r * 0.6f, z, 0.58f, 0.13f + r * 0.6f + h, z + w, C(bookC[(i + r) % 6])); z += w + 0.008f; }
            }
            b.BoxT(0.05f, 0, 5.1f, 0.85f, 0.88f, 6.9f, C("#c9b79c"), C("#e8e2d6")); b.Box(0.15f, 0.88f, 5.35f, 0.65f, 0.9f, 5.95f, C("#2b2f33")); b.Cyl(0.42f, 0.9f, 5.65f, 0.16f, 0.18f, 10, C("#cf5a3a")); b.Cyl(0.42f, 0.9f, 6.45f, 0.09f, 0.2f, 8, C("#d8d8d8"), new MB.CylOpt { r2 = 0.06f });
            b.Box(0.02f, 1.5f, 5.6f, 0.06f, 2.4f, 6.6f, C("#d9c9ad")); b.Push().Tr(0.065f, 1.95f, 6.1f).Ry(Mathf.PI / 2); b.Sign(V(0, 0, 0), "s", 0.55f, 0.4f, "recipe"); b.Pop();
            // bed, rug
            b.Box(5.6f, 0, 4.2f, 8.5f, 0.35f, 6.6f, C("#7b5638")); b.Box(5.65f, 0.35f, 4.25f, 8.45f, 0.5f, 6.55f, C("#efe6d8")); b.Box(5.62f, 0.5f, 4.9f, 8.48f, 0.58f, 6.58f, C("#c96f4a")); b.BBox(7.6f, 0.5f, 4.35f, 8.35f, 0.66f, 4.85f, 0.05f, C("#f6f1e6")); b.BBox(6.7f, 0.5f, 4.35f, 7.5f, 0.66f, 4.85f, 0.05f, C("#f6f1e6"));
            b.Box(8.45f, 0, 4.2f, 8.55f, 1.05f, 6.6f, shelf);
            b.Box(2.2f, 0.002f, 2.4f, 4.8f, 0.012f, 4.4f, C("#8f3f3a")); b.Box(2.4f, 0.012f, 2.6f, 4.6f, 0.016f, 4.2f, C("#a85a4a"));
            // the small comforts bought in the shop
            if (op.upgrades.Contains("plant")) { b.Cyl(5.45f, 1.21f, 0.12f, 0.1f, 0.18f, 8, C("#b86a45"), new MB.CylOpt { r2 = 0.12f }); b.Ico(5.45f, 1.5f, 0.12f, 0.18f, C("#4f8a3a"), new MB.IcoOpt { sub = 1, jit = 0.3f, seed = 12, cols = new[] { C("#4f8a3a"), C("#5f9a48"), C("#3f7432") } }); }
            if (op.upgrades.Contains("lights"))
            {
                for (int i = 0; i < 9; i++)
                {
                    float x = 5.7f + i * 0.34f, y = 1.75f - Mathf.Sin(i / 8f * Mathf.PI) * 0.18f;
                    b.Cyl(x, y, 6.62f, 0.025f, 0.05f, 6, C(i % 2 == 0 ? "#ffd27a" : "#ffb0a0"), new MB.CylOpt { mat = M(2.2f, 0) });
                    sc.Glow(x, y + 0.02f, 6.6f, 0.28f, "#ffcf8a", night ? 0.6f : 0.25f);
                }
                sc.Light(7.1f, 1.7f, 6.2f, 3.2f, "#ffc98a", night ? 1.1f : 0.4f);
            }
            if (op.upgrades.Contains("catbed")) { b.Tube(7.85f, 0.6f, 0.24f, 0.17f, 0.24f, 0.07f, 10, C("#6d8fb0"), null); b.Cyl(7.85f, 0.6f, 0.24f, 0.18f, 0.03f, 10, C("#e9e1d3")); }
            FlatDecor(sc, b, night);
            // lights
            sc.Light(3.7f, 1.55f, 0.45f, 6.5f, "#ffc98a", night ? 2.2f : 1.2f); sc.Light(0.8f, 2.3f, 6.0f, 4.5f, "#ffd9a8", night ? 1.3f : 0.6f); sc.Light(5.35f, 1.1f, 0.6f, 2.2f, "#8ec5ff", 0.6f);
            sc.Glow(3.7f, 1.55f, 0.35f, 0.8f, "#ffcf8a", night ? 0.7f : 0.35f);
            sc.props.Add(new PropDef { kind = "cat", x = 7.85f, y = op.upgrades.Contains("catbed") ? 0.66f : 0.6f, z = 0.24f, yaw = -0.4f });
            sc.Solid(4.4f, 0.05f, 6.3f, 0.95f); sc.Solid(5.05f, 0.55f, 5.6f, 1.0f); sc.Solid(7.1f, 0.05f, 8.6f, 0.42f); sc.Solid(0.02f, 1.6f, 0.37f, 3.2f); sc.Solid(0.05f, 3.4f, 0.65f, 4.8f); sc.Solid(0.05f, 5.1f, 0.85f, 6.9f); sc.Solid(5.6f, 4.2f, 8.55f, 6.6f); sc.Solid(3.55f, 0.15f, 3.85f, 0.45f);
            sc.I("photo", "Look at the photo", V(0.15f, 1.75f, 2.25f), 1, 2, 1, 1, 1, 3);
            sc.I("board", "Look at the cork board", V(2.4f, 2.1f, 0.1f), 2, 1, 3, 1);
            sc.I("laptop", "Use the laptop", V(5.35f, 1.35f, 0.5f), 5, 1, 4, 1, 6, 1);
            sc.I("fibo", "Fibo", V(7.85f, 1.05f, 0.25f), 8, 1, 7, 1);
            sc.I("books", "Read the journals", V(0.35f, 2.1f, 4.1f), 1, 4, 1, 3);
            sc.I("kitchen", "Kitchen", V(0.45f, 1.35f, 6.0f), 1, 5, 1, 6);
            sc.I("bed", "Bed", V(7.0f, 0.95f, 5.4f), 4, 5, 5, 3, 6, 3, 4, 4);
            sc.I("door:out", "Go out to the square", V(4.5f, 0.6f, 6.85f), 4, 6).door = new DoorDef { to = "square", spawn = new Vector2Int(5, 3), face = new Vector2(0, 1) };
            sc.env = Env("#2a211a", "#120d0a", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe9cf", night ? 0.12f : 0.5f, "#ffe2c0", night ? 0.24f : 0.42f, "#5a4636", 0.3f, 0.6f, 0.95f);
            return sc;
        }


        // ---------- interior dressing (wallpaper, textiles, lamps, small objects) ----------
        static void Stripes(MB b, bool north, float len, float y0, float y1, float step, float w, string col)
        {
            Color c = C(col);
            for (float t = 0.08f; t + w < len; t += step)
            {
                if (north) b.Quad(V(t, y0, 0.006f), V(t + w, y0, 0.006f), V(t + w, y1, 0.006f), V(t, y1, 0.006f), c);
                else b.Quad(V(0.006f, y0, t), V(0.006f, y0, t + w), V(0.006f, y1, t + w), V(0.006f, y1, t), c);
            }
        }
        static void Frame(MB b, float x, float y, float z, bool westWall, float w, float h, string art, string frameCol)
        {
            b.Push().Tr(x, y, z); if (westWall) b.Ry(Mathf.PI / 2);
            b.Box(-w / 2 - 0.035f, -h / 2 - 0.035f, -0.01f, w / 2 + 0.035f, h / 2 + 0.035f, 0.02f, C(frameCol));
            b.Sign(V(0, 0, 0.024f), "s", w, h, art); b.Pop();
        }
        static void Sconce(SceneDef sc, MB b, float x, float y, float z, bool westWall, bool night)
        {
            b.Push().Tr(x, y, z); if (westWall) b.Ry(Mathf.PI / 2);
            b.Box(-0.06f, -0.1f, 0, 0.06f, 0.1f, 0.03f, C("#c9a64a")); b.Box(-0.015f, -0.015f, 0.03f, 0.015f, 0.015f, 0.14f, C("#c9a64a"));
            b.Cyl(0, -0.02f, 0.17f, 0.11f, 0.17f, 10, C("#f3e2c0"), new MB.CylOpt { r2 = 0.07f, mat = M(night ? 1.6f : 0.6f, 0) }); b.Pop();
            Vector3 p = westWall ? V(x + 0.17f, y + 0.06f, z) : V(x, y + 0.06f, z + 0.17f);
            sc.Light(p.x, p.y, p.z, 3.2f, "#ffd59a", night ? 1.1f : 0.45f); sc.Glow(p.x, p.y, p.z, 0.55f, "#ffd59a", night ? 0.55f : 0.22f);
        }
        static void Plant(MB b, float x, float z, float s, int seed, string pot)
        {
            b.Cyl(x, 0, z, 0.2f * s, 0.42f * s, 10, C(pot), new MB.CylOpt { r2 = 0.24f * s }); b.Cyl(x, 0.42f * s, z, 0.22f * s, 0.02f, 10, C("#4a3626"));
            Color[] lc = { C("#4f8a3a"), C("#5f9a48"), C("#3f7432"), C("#6aa84f") };
            for (int i = 0; i < 6; i++) { float a = i / 6f * Mathf.PI * 2f + seed; b.Ico(x + Mathf.Cos(a) * 0.17f * s, (0.75f + (i % 3) * 0.18f) * s, z + Mathf.Sin(a) * 0.17f * s, 0.2f * s, Color.white, new MB.IcoOpt { sub = 1, jit = 0.35f, seed = seed + i, cols = lc, sy = 0.8f }); }
            b.Ico(x, 1.25f * s, z, 0.22f * s, Color.white, new MB.IcoOpt { sub = 1, jit = 0.35f, seed = seed + 9, cols = lc });
        }

        static void FlatDecor(SceneDef sc, MB b, bool night)
        {
            // wallpaper stripes, crown moulding and a picture rail
            Stripes(b, true, 9f, 1.06f, 2.86f, 0.34f, 0.13f, "#d2b68f"); Stripes(b, false, 7f, 1.06f, 2.86f, 0.34f, 0.13f, "#d2b68f");
            Color tr = C("#f1e6d0"); b.Box(0, 2.86f, 0, 9, 3.0f, 0.07f, tr); b.Box(0, 2.86f, 0, 0.07f, 3.0f, 7, tr);
            // wall clock and two framed pictures
            b.Box(0.56f, 2.08f, 0, 1.0f, 2.52f, 0.035f, C("#3a2a1e")); b.Sign(V(0.78f, 2.3f, 0.04f), "s", 0.4f, 0.4f, "clock");
            sc.props.Add(new PropDef { kind = "clock", x = 0.78f, y = 2.3f, z = 0.055f });
            Frame(b, 4.55f, 2.25f, 0.0f, false, 0.5f, 0.34f, "watercolor", "#5a3d27");
            Frame(b, 0.0f, 2.35f, 4.1f, true, 0.66f, 0.44f, "landscape", "#3a2a1e");
            // curtains and rod around the window (window centre x 5.9, 1.3 wide)
            Color rod = C("#c9a64a"); b.Box(4.95f, 2.5f, 0.07f, 6.85f, 2.53f, 0.1f, rod); b.Cyl(4.95f, 2.475f, 0.085f, 0.03f, 0.08f, 8, rod); b.Cyl(6.85f, 2.475f, 0.085f, 0.03f, 0.08f, 8, rod);
            string[] cur = { "#a65a44", "#954e3b", "#b2654d" };
            for (int side = 0; side < 2; side++)
            {
                float x0 = side == 0 ? 4.98f : 6.58f;
                for (int k = 0; k < 4; k++) b.Box(x0 + k * 0.065f, 0.92f, 0.05f + (k % 2) * 0.03f, x0 + k * 0.065f + 0.07f, 2.48f, 0.12f + (k % 2) * 0.03f, C(cur[k % 3]));
                b.Box(x0 - 0.01f, 1.42f, 0.03f, x0 + 0.27f, 1.47f, 0.17f, C("#e8d7b8"));
            }
            // reading armchair with a throw and cushion (tile 8,2)
            Color fab = C("#5f7f8f"), fabD = Mul("#5f7f8f", 0.82f), leg = C("#4a3626");
            foreach (float lx in new[] { 8.08f, 8.82f }) foreach (float lz in new[] { 2.13f, 2.87f }) b.Box(lx - 0.025f, 0, lz - 0.025f, lx + 0.025f, 0.13f, lz + 0.025f, leg);
            b.BBox(8.02f, 0.13f, 2.08f, 8.92f, 0.42f, 2.92f, 0.04f, fabD); b.BBox(8.05f, 0.42f, 2.2f, 8.7f, 0.53f, 2.8f, 0.04f, fab);
            b.BBox(8.68f, 0.42f, 2.08f, 8.92f, 1.08f, 2.92f, 0.05f, fab);
            b.BBox(8.02f, 0.42f, 2.06f, 8.9f, 0.72f, 2.2f, 0.04f, fabD); b.BBox(8.02f, 0.42f, 2.8f, 8.9f, 0.72f, 2.94f, 0.04f, fabD);
            b.BBox(8.5f, 0.53f, 2.32f, 8.66f, 0.86f, 2.68f, 0.05f, C("#e9b44c"));
            b.Box(8.3f, 0.72f, 2.78f, 8.9f, 0.75f, 2.97f, C("#e8d7b8")); b.Box(8.3f, 0.3f, 2.94f, 8.9f, 0.75f, 2.97f, C("#e8d7b8"));
            sc.Solid(8.04f, 2.06f, 8.94f, 2.94f);
            // bedside table with a lamp, books and glasses (tiles 7-8,3)
            Color oak = C("#8a5f3c");
            foreach (float lx in new[] { 7.66f, 8.04f }) foreach (float lz in new[] { 3.71f, 4.09f }) b.Box(lx - 0.02f, 0, lz - 0.02f, lx + 0.02f, 0.55f, lz + 0.02f, Mul("#8a5f3c", 0.75f));
            b.Box(7.62f, 0.55f, 3.67f, 8.08f, 0.6f, 4.13f, oak); b.Box(7.64f, 0.35f, 3.69f, 8.06f, 0.55f, 4.11f, Mul("#8a5f3c", 0.9f)); b.Box(7.8f, 0.43f, 3.66f, 7.9f, 0.46f, 3.69f, C("#c9a64a"));
            b.Cyl(7.95f, 0.6f, 3.8f, 0.06f, 0.03f, 8, C("#d9cdb8")); b.Cyl(7.95f, 0.63f, 3.8f, 0.012f, 0.25f, 6, C("#d9cdb8"));
            b.Cyl(7.95f, 0.84f, 3.8f, 0.13f, 0.16f, 10, C("#f3e2c0"), new MB.CylOpt { r2 = 0.08f, mat = M(night ? 1.8f : 0.5f, 0) });
            b.Box(7.68f, 0.6f, 3.95f, 7.9f, 0.63f, 4.1f, C("#2e6f8e")); b.Box(7.7f, 0.63f, 3.96f, 7.88f, 0.66f, 4.09f, C("#8f3f3a")); b.Box(7.72f, 0.66f, 3.98f, 7.86f, 0.675f, 4.07f, C("#e8e0d0"));
            sc.Light(7.95f, 0.95f, 3.85f, 2.6f, "#ffc98a", night ? 1.2f : 0.35f); sc.Glow(7.95f, 0.92f, 3.8f, 0.5f, "#ffcf8a", night ? 0.6f : 0.2f);
            sc.Solid(7.62f, 3.67f, 8.08f, 4.13f);
            // knitted throw and a book on the bed
            b.Box(5.62f, 0.58f, 6.1f, 8.48f, 0.615f, 6.48f, C("#e8d7b8")); for (int k = 0; k < 9; k++) b.Box(5.75f + k * 0.31f, 0.615f, 6.12f, 5.8f + k * 0.31f, 0.62f, 6.46f, C("#d6c29f"));
            b.Push().Tr(6.4f, 0.6f, 5.5f).Ry(0.4f); b.Box(-0.16f, 0, -0.11f, 0.16f, 0.035f, 0.11f, C("#6d5a8a")); b.Box(-0.15f, 0.035f, -0.1f, 0.15f, 0.04f, 0.1f, C("#f4efe2")); b.Pop();
            // rug pattern
            Color rp = C("#e8c58a");
            b.Box(2.55f, 0.016f, 2.75f, 4.45f, 0.019f, 2.8f, rp); b.Box(2.55f, 0.016f, 4.0f, 4.45f, 0.019f, 4.05f, rp);
            b.Box(2.55f, 0.016f, 2.75f, 2.6f, 0.019f, 4.05f, rp); b.Box(4.4f, 0.016f, 2.75f, 4.45f, 0.019f, 4.05f, rp);
            for (int k = 0; k < 3; k++) { float cx = 2.95f + k * 0.55f, cz = 3.4f; b.Poly(new[] { V(cx, 0.02f, cz - 0.3f), V(cx + 0.2f, 0.02f, cz), V(cx, 0.02f, cz + 0.3f), V(cx - 0.2f, 0.02f, cz) }, C(k == 1 ? "#2e6f8e" : "#e8c58a")); }
            // bistro table by the kitchen (tiles 2,5-6)
            Color iron = C("#2d3330");
            b.Cyl(2.5f, 0, 6.1f, 0.18f, 0.03f, 10, iron); b.Cyl(2.5f, 0.03f, 6.1f, 0.03f, 0.68f, 6, iron); b.Cyl(2.5f, 0.71f, 6.1f, 0.34f, 0.035f, 14, C("#f1ebe0"));
            b.Cyl(2.42f, 0.745f, 6.02f, 0.05f, 0.2f, 8, C("#7fb7b2"), new MB.CylOpt { r2 = 0.035f, mat = M(0.05f, 0.9f) });
            string[] fl = { "#e9b44c", "#d6334a", "#f6f1e6" }; for (int k = 0; k < 3; k++) b.Ico(2.42f + (k - 1) * 0.05f, 0.98f + (k % 2) * 0.04f, 6.02f, 0.045f, C(fl[k]), new MB.IcoOpt { seed = 30 + k });
            b.Cyl(2.62f, 0.745f, 6.22f, 0.045f, 0.09f, 8, C("#e9e4d8"));
            Chair(b, 2.5f, 5.55f, 0, "#8f3f3a", "#2d3330"); Chair(b, 2.5f, 6.68f, Mathf.PI, "#8f3f3a", "#2d3330");
            sc.Solid(2.06f, 5.3f, 2.94f, 6.94f);
            // kitchen: open shelf with jars, kettle
            b.Box(0.02f, 2.48f, 5.15f, 0.3f, 2.52f, 6.85f, C("#7b5638"));
            string[] jar = { "#e8e0d0", "#d9a441", "#c96f4a", "#9fc5a8", "#e8e0d0" }; for (int k = 0; k < 5; k++) b.Cyl(0.16f, 2.52f, 5.3f + k * 0.33f, 0.07f, 0.16f + (k % 2) * 0.05f, 8, C(jar[k]), new MB.CylOpt { mat = M(0, 0.6f) });
            b.Cyl(0.45f, 0.9f, 6.75f, 0.09f, 0.16f, 10, C("#cf5a3a"), new MB.CylOpt { r2 = 0.07f }); b.Box(0.53f, 0.95f, 6.73f, 0.6f, 0.98f, 6.77f, C("#cf5a3a"));
            // big plant by the door (tile 3,6)
            Plant(b, 3.5f, 6.5f, 1.15f, 21, "#b86a45"); sc.Solid(3.25f, 6.25f, 3.75f, 6.75f);
            // soft daylight from the window
            sc.Light(5.9f, 1.9f, 0.9f, 4.5f, night ? "#7d9cc4" : "#d6e6ff", night ? 0.25f : 0.55f);
        }

        static void ClinicDecor(SceneDef sc, MB b, bool night)
        {
            // panelled lower walls, crown moulding
            Color groove = Mul("#4f9a92", 0.82f);
            for (float x = 0.6f; x < 12f; x += 0.6f) b.Box(x, 0.12f, 0.003f, x + 0.02f, 0.97f, 0.012f, groove);
            for (float z = 0.6f; z < 9f; z += 0.6f) b.Box(0.003f, 0.12f, z, 0.012f, 0.97f, z + 0.02f, groove);
            Color tr = C("#f6faf9"); b.Box(0, 2.86f, 0, 12, 3.0f, 0.07f, tr); b.Box(0, 2.86f, 0, 0.07f, 3.0f, 9, tr);
            // health-literacy poster, eye chart
            Frame(b, 5.25f, 1.85f, 0.0f, false, 0.7f, 0.96f, "hlposter", "#2a2f33");
            Frame(b, 10.75f, 1.9f, 0.0f, false, 0.42f, 0.63f, "eyechart", "#e9ecea");
            // leaflet rack between two waiting chairs (west wall)
            b.Box(0.02f, 1.08f, 5.45f, 0.13f, 1.12f, 6.05f, C("#c9d2d4")); b.Box(0.02f, 1.08f, 5.45f, 0.13f, 1.72f, 5.47f, C("#c9d2d4")); b.Box(0.02f, 1.08f, 6.03f, 0.13f, 1.72f, 6.05f, C("#c9d2d4"));
            for (int k = 0; k < 3; k++) { b.Push().Tr(0.09f, 1.38f, 5.56f + k * 0.17f).Ry(Mathf.PI / 2).Rx(-0.12f); b.Sign(V(0, 0, 0), "s", 0.15f, 0.22f, "leaflet"); b.Pop(); }
            // wall lamps
            Sconce(sc, b, 3.6f, 2.15f, 0.0f, false, night); Sconce(sc, b, 0.0f, 2.15f, 3.15f, true, night);
            // runner rug from the door to the reception, kids' corner
            b.Box(5.65f, 0.002f, 3.6f, 7.35f, 0.01f, 8.6f, C("#5f8f8a")); b.Box(5.8f, 0.01f, 3.75f, 7.2f, 0.013f, 8.45f, C("#7aa8a2"));
            for (float z = 4.1f; z < 8.3f; z += 0.6f) b.Box(6.2f, 0.013f, z, 6.8f, 0.016f, z + 0.12f, C("#d9ecea"));
            b.Box(1.15f, 0.002f, 6.95f, 2.65f, 0.01f, 8.15f, C("#f2d27a")); b.Box(1.3f, 0.01f, 7.1f, 2.5f, 0.013f, 8.0f, C("#f6e2a6"));
            string[] toy = { "#d9534f", "#5bc0de", "#5cb85c", "#f0ad4e" };
            for (int k = 0; k < 5; k++) { float bx = 1.45f + (k % 3) * 0.17f, bz = 7.3f + (k / 3) * 0.17f; b.Box(bx, 0.013f, bz, bx + 0.12f, 0.133f, bz + 0.12f, C(toy[k % 4])); }
            b.Box(1.56f, 0.133f, 7.31f, 1.68f, 0.253f, 7.43f, C(toy[3]));
            // flowers and a pen pot on the reception
            b.Cyl(4.3f, 1.06f, 2.8f, 0.06f, 0.18f, 8, C("#e9e4d8"), new MB.CylOpt { r2 = 0.045f });
            string[] fl = { "#f07890", "#e9b44c", "#f6f1e6", "#d6334a" }; for (int k = 0; k < 4; k++) b.Ico(4.3f + (k - 1.5f) * 0.045f, 1.3f + (k % 2) * 0.05f, 2.8f, 0.045f, C(fl[k]), new MB.IcoOpt { seed = 40 + k });
            b.Cyl(3.9f, 1.06f, 2.85f, 0.035f, 0.1f, 8, C("#2a7f7a"));
            // second plant by the door, step stool by the exam bed
            Plant(b, 7.75f, 8.45f, 1.2f, 11, "#e9ecea"); sc.Solid(7.5f, 8.2f, 8.0f, 8.7f);
            b.Box(10.62f, 0, 5.12f, 10.95f, 0.2f, 5.45f, C("#c9d2d4")); b.Box(10.6f, 0.2f, 5.1f, 10.97f, 0.24f, 5.47f, C("#7fb7b2")); sc.Solid(10.6f, 5.1f, 10.97f, 5.47f);
            // daylight from the window
            sc.Light(7.1f, 1.9f, 1.0f, 4.5f, night ? "#7d9cc4" : "#d6e6ff", night ? 0.2f : 0.5f);
        }

        // ---------- the clinic ----------
        static SceneDef Clinic(SceneOpts op)
        {
            bool night = op.night; SceneDef sc = Base("clinic", 1, 12, 9, false, "The clinic", night); MB b = sc.b;
            SlabRoom(b, 12, 9, (x, z) => (x + z) % 2 == 1 ? "#c2d7d2" : "#b5ccc6", "#4f9a92", "#d9e6e3", "#f6faf9", new RoomOpt { door = 6, floorMat = M(0, 0.3f) });
            // north wall
            b.Box(1.3f, 1.08f, 0.0f, 2.3f, 2.42f, 0.03f, C("#2a2f33")); b.Sign(V(1.8f, 1.75f, 0.035f), "s", 0.92f, 1.26f, "poster");
            OnFace(b, "s", 7.1f, 1.75f, 0, q => Win(q, 1.4f, 1.1f, new WinOpt { state = night ? "rainNight" : "rainDay", frame = "#f3f7f6" }));
            b.Box(8.85f, 1.12f, 0.0f, 9.75f, 2.38f, 0.025f, C("#e9ecea")); b.Sign(V(9.3f, 1.75f, 0.03f), "s", 0.82f, 1.14f, "askme");
            b.Sign(V(10.05f, 1.95f, 0.02f), "s", 0.44f, 0.33f, "diploma"); b.Sign(V(4.4f, 1.8f, 0.02f), "s", 0.42f, 0.52f, "calendar");
            b.Box(7.87f, 2.1f, 0.0f, 8.33f, 2.56f, 0.04f, C("#2b2b2b"));
            b.Sign(V(8.1f, 2.33f, 0.045f), "s", 0.42f, 0.42f, "clock");
            // west wall: chairs, table, cooler, painting, coat stand
            b.Push().Tr(0.02f, 1.95f, 3.8f).Ry(Mathf.PI / 2); b.Sign(V(0, 0, 0), "s", 0.9f, 0.6f, "landscape"); b.Pop();
            for (int k = 0; k < 5; k++) Chair(b, 0.55f, 1.2f + k * 1.3f, Mathf.PI / 2, "#d9a441", "#8a6a3a");
            b.Box(0.25f, 0, 4.25f, 0.65f, 0.45f, 4.65f, C("#7b5638")); b.Box(0.3f, 0.45f, 4.3f, 0.6f, 0.48f, 4.6f, C("#e8e2d0")); b.Box(0.32f, 0.48f, 4.35f, 0.55f, 0.5f, 4.55f, C("#5bc0de"));
            b.Box(0.2f, 0, 7.35f, 0.7f, 1.0f, 7.85f, C("#e9ecea")); b.Cyl(0.45f, 1.0f, 7.6f, 0.17f, 0.42f, 10, C("#7fc0e8"), new MB.CylOpt { mat = M(0.15f, 0.9f) });
            b.Cyl(0.4f, 0, 8.4f, 0.03f, 1.75f, 6, C("#3a3a3a")); b.Box(0.15f, 0, 8.15f, 0.65f, 0.04f, 8.65f, C("#3a3a3a")); b.BBox(0.25f, 1.2f, 8.3f, 0.55f, 1.65f, 8.5f, 0.04f, C("#8a5a3a"));
            // reception, plant
            b.Box(3, 0, 2.6f, 5, 1.0f, 3.2f, C("#eef1ec")); b.Box(2.95f, 1.0f, 2.55f, 5.05f, 1.06f, 3.25f, C("#7b5638")); b.Box(3.2f, 1.06f, 2.7f, 3.6f, 1.1f, 2.95f, C("#2a7f7a")); b.Cyl(4.6f, 1.06f, 2.9f, 0.06f, 0.05f, 8, C("#c9a64a"), new MB.CylOpt { r2 = 0.02f, mat = M(0, 0.8f) });
            b.Cyl(5.6f, 0, 0.45f, 0.22f, 0.45f, 8, C("#8a6a4f"), new MB.CylOpt { r2 = 0.26f }); b.Ico(5.6f, 0.85f, 0.45f, 0.42f, C("#4f7a45"), new MB.IcoOpt { sub = 1, jit = 0.3f, seed = 7, cols = new[] { C("#4f7a45"), C("#5d8a4f"), C("#44703c") } });
            // consult corner
            Color wood = C("#6b4a31");
            b.Box(8.0f, 0.72f, 1.6f, 10.6f, 0.77f, 2.5f, C("#7b5638")); b.Box(8.0f, 0, 1.6f, 8.06f, 0.72f, 2.5f, wood); b.Box(10.54f, 0, 1.6f, 10.6f, 0.72f, 2.5f, wood); b.Box(8.06f, 0.2f, 1.6f, 10.54f, 0.72f, 1.66f, wood);
            b.Box(8.08f, 0, 1.68f, 8.62f, 0.7f, 2.48f, C("#86603f")); foreach (float y in new[] { 0.12f, 0.36f, 0.58f }) b.Box(8.25f, y, 2.48f, 8.45f, y + 0.03f, 2.5f, C("#c9a64a"));
            b.Push().Tr(10.22f, 0, 1.92f).Ry(-0.35f); Color mon = C("#2a2d31"); b.Box(-0.15f, 0.77f, -0.1f, 0.15f, 0.8f, 0.1f, mon); b.Box(-0.03f, 0.8f, -0.04f, 0.03f, 1.0f, 0.01f, mon); b.Box(-0.32f, 1.0f, -0.03f, 0.32f, 1.38f, 0.03f, mon); b.Sign(V(0, 1.19f, 0.035f), "s", 0.6f, 0.34f, "monitor", M(0.8f, 0)); b.Pop();
            b.Box(9.4f, 0.77f, 2.12f, 9.85f, 0.79f, 2.28f, C("#d9dde0")); b.Box(8.65f, 0.77f, 1.95f, 8.95f, 0.775f, 2.35f, C("#f6f4ee")); b.Box(8.7f, 0.775f, 2.0f, 9.0f, 0.78f, 2.38f, C("#ffffff"));
            b.Box(8.25f, 0.77f, 2.15f, 8.45f, 0.86f, 2.35f, C("#e9e4f0")); b.Cyl(8.3f, 0.77f, 1.8f, 0.07f, 0.03f, 8, C("#2b2f33")); b.Cyl(8.3f, 0.8f, 1.8f, 0.015f, 0.4f, 6, C("#2b2f33")); b.Cyl(8.38f, 1.12f, 1.8f, 0.13f, 0.13f, 8, C("#2a7f7a"), new MB.CylOpt { r2 = 0.05f });
            OfficeChair(b, 9.3f, 3.15f, Mathf.PI, "#2a7f7a");
            Chair(b, 9.3f, 0.95f, 0, "#c48f33", "#6b4a31");
            b.Box(11.3f, 0, 0.3f, 11.95f, 1.9f, 1.9f, C("#f2f4f3")); b.BoxM(11.28f, 0.95f, 0.35f, 11.3f, 1.85f, 1.85f, C("#a8d0d6"), M(0.05f, 0.9f));
            string[] med = { "#e8a948", "#7fb7b2", "#ffffff" };
            for (int i = 0; i < 6; i++) b.Cyl(11.55f, 1.0f + (i % 2) * 0.45f, 0.6f + (i / 2) * 0.45f, 0.05f, 0.2f, 6, C(med[i % 3]));
            b.Box(11.0f, 0, 3.6f, 11.9f, 0.55f, 5.6f, C("#c9d2d4")); b.Box(11.02f, 0.55f, 3.62f, 11.88f, 0.68f, 5.58f, C("#7fb7b2")); b.Box(11.15f, 0.68f, 3.7f, 11.75f, 0.69f, 5.5f, C("#f6f6f2")); b.Quad(V(11.02f, 0.68f, 3.62f), V(11.88f, 0.68f, 3.62f), V(11.88f, 0.95f, 3.95f), V(11.02f, 0.95f, 3.95f), C("#7fb7b2"));
            for (int i = 0; i < 3; i++) { float x0 = 10.35f + i * 0.55f; b.Box(x0, 0.05f, 6.0f, x0 + 0.52f, 1.75f, 6.05f, C("#d9ecea")); b.Box(x0, 0, 5.98f, x0 + 0.03f, 1.8f, 6.07f, C("#9aa0a6")); }
            b.Cyl(10.9f, 0, 2.7f, 0.15f, 0.4f, 8, C("#7d8b8d"));
            ClinicDecor(sc, b, night);
            // lights
            sc.Light(3.0f, 2.9f, 4.2f, 8.5f, "#eef6ff", 0.55f); sc.Light(9.2f, 2.9f, 4.0f, 8.5f, "#eef6ff", 0.55f); sc.Light(8.38f, 1.1f, 1.85f, 3.2f, "#ffd59a", 1.3f); sc.Light(10.1f, 1.2f, 2.3f, 1.6f, "#9fd4ff", 0.35f);
            sc.Glow(8.38f, 1.08f, 1.82f, 0.5f, "#ffd59a", 0.5f); sc.Glow(10.22f, 1.19f, 2.0f, 0.6f, "#9fd4ff", 0.14f);
            sc.props.Add(new PropDef { kind = "clock", x = 8.1f, y = 2.33f, z = 0.06f });
            sc.Solid(3, 2.6f, 5, 3.2f); sc.Solid(5.35f, 0.2f, 5.85f, 0.7f); sc.Solid(8.0f, 1.6f, 10.6f, 2.5f); sc.Solid(9.05f, 0.68f, 9.55f, 1.2f); sc.Solid(11.3f, 0.3f, 11.95f, 1.9f); sc.Solid(11.0f, 3.6f, 11.9f, 5.6f); sc.Solid(10.3f, 5.95f, 11.95f, 6.1f); sc.Solid(0.25f, 4.25f, 0.65f, 4.65f); sc.Solid(0.2f, 7.35f, 0.7f, 7.85f); sc.Solid(0.15f, 8.15f, 0.65f, 8.65f); sc.Solid(10.75f, 2.55f, 11.05f, 2.85f);
            for (int k = 0; k < 5; k++) sc.Solid(0.25f, 1.2f + k * 1.3f - 0.27f, 0.86f, 1.2f + k * 1.3f + 0.27f);
            // waiting patients
            foreach (ActorDef w in op.waiting)
            {
                float z = 1.2f + w.seatK * 1.3f;
                w.x = 0.45f; w.z = z; w.yaw = Mathf.PI / 2; w.state = "sit"; w.role = "patient"; w.holdSet = true;
                sc.actors.Add(w);
                Inter it = sc.I("pt_" + w.look, "Waiting patient", V(0.6f, 1.5f, z), 1, Mathf.FloorToInt(z)); it.mark = false; it.actor = w.look;
            }
            if (op.benassi)
            {
                sc.actors.Add(new ActorDef { look = "benassi", x = 10.75f, z = 3.15f, yaw = -2.3f, role = "coach" });
                sc.Solid(10.5f, 2.9f, 11.0f, 3.4f);
                Inter bi = sc.I("benassi", "Talk to Dr. Benassi", V(10.75f, 1.95f, 3.15f), 10, 4, 9, 4); bi.actor = "benassi";
            }
            sc.labels.Add(new KeyValuePair<string, Vector3>("Waiting room", V(0.6f, 2.5f, 3.8f))); sc.labels.Add(new KeyValuePair<string, Vector3>("Your desk", V(9.3f, 1.6f, 2.1f)));
            sc.I("poster", "Read the poster", V(1.8f, 2.55f, 0.12f), 2, 1, 1, 1);
            sc.I("drawer", "Open the desk drawer", V(8.35f, 0.95f, 2.55f), 7, 2, 8, 3);
            sc.I("chair", "Sit at the desk", V(9.3f, 1.35f, 3.15f), 9, 3, 10, 3, 8, 3, 9, 4);
            sc.I("door:out", "Go out to the square", V(6.5f, 0.6f, 8.85f), 6, 8).door = new DoorDef { to = "square", spawn = new Vector2Int(9, 5), face = new Vector2(0, 1) };
            sc.desk = new DeskDef { meX = 9.3f, meZ = 3.25f, meYaw = Mathf.PI, ptX = 9.3f, ptZ = 0.83f, approach = new Vector2Int(8, 0), door = new Vector2Int(6, 8) };
            sc.env = Env("#1d2a2a", "#0c1414", null, 0, V(0.42f, 0.85f, 0.32f), "#fff6ea", night ? 0.1f : 0.48f, "#e1ecea", night ? 0.25f : 0.45f, "#6f6459", 0.3f, 0.6f, 0.92f);
            return sc;
        }

        // ---------- the pharmacy ----------
        static SceneDef Pharmacy(SceneOpts op)
        {
            bool night = op.night; SceneDef sc = Base("pharmacy", 1, 8, 6, false, "The pharmacy", night); MB b = sc.b;
            SlabRoom(b, 8, 6, (x, z) => (x + z) % 2 == 1 ? "#d8d0bf" : "#cbc2af", "#8cc2a4", "#cfe6d9", "#f7fbf8", new RoomOpt { door = 4, floorMat = M(0, 0.35f) });
            Color sh = C("#f1ede4");
            b.Box(0.4f, 0, 0.05f, 7.6f, 1.95f, 0.12f, C("#e9e4da")); b.Box(0.4f, 0, 0.05f, 0.46f, 1.95f, 0.65f, sh); b.Box(7.54f, 0, 0.05f, 7.6f, 1.95f, 0.65f, sh); b.Box(0.4f, 1.9f, 0.05f, 7.6f, 1.95f, 0.65f, sh); b.Box(0.4f, 0, 0.6f, 7.6f, 0.18f, 0.65f, sh);
            for (int r = 0; r < 4; r++) b.Box(0.42f, 0.18f + r * 0.45f, 0.08f, 7.58f, 0.21f + r * 0.45f, 0.64f, C("#dcd6c9"));
            string[] pc = { "#e98f6f", "#7fb7b2", "#f3d7e6", "#d9a441", "#9fb0e0", "#ffffff", "#c96f8a", "#8ac07a" };
            for (int r = 0; r < 3; r++) for (int i = 0; i < 22; i++) { float x = 0.5f + i * 0.32f, h = 0.18f + Rnd(i + r * 30, 50) * 0.16f; b.Box(x, 0.21f + r * 0.45f, 0.25f + Rnd(i, r) * 0.1f, x + 0.24f, 0.21f + r * 0.45f + h, 0.55f, C(pc[(i * 3 + r) % pc.Length])); }
            b.Box(0.6f, 2.1f, 0.0f, 2.0f, 2.5f, 0.03f, C("#1e6b46")); b.Sign(V(1.3f, 2.3f, 0.035f), "s", 1.3f, 0.3f, "farmacia");
            b.Box(0.8f, 0, 1.8f, 1.7f, 0.95f, 4.4f, C("#7b5638")); b.Box(0.75f, 0.95f, 1.75f, 1.75f, 1.02f, 4.45f, sh); b.Box(1.1f, 1.02f, 2.2f, 1.5f, 1.2f, 2.55f, C("#2b2f33")); b.Box(1.15f, 1.02f, 3.6f, 1.45f, 1.06f, 3.9f, C("#f3d7e6"));
            b.Push().Tr(3.7f, 0, 2.6f); b.Box(-0.6f, 0, -0.4f, 0.6f, 1.0f, 0.4f, C("#f4d9e2")); b.Box(-0.62f, 1.0f, -0.42f, 0.62f, 1.05f, 0.42f, C("#e9b7cb"));
            string[] bc = { "#e98fae", "#f1b8c9", "#d96f94" };
            for (int i = 0; i < 6; i++) b.Box(-0.5f + (i % 3) * 0.36f, 1.05f, -0.3f + (i / 3) * 0.32f, -0.25f + (i % 3) * 0.36f, 1.32f, -0.08f + (i / 3) * 0.32f, C(bc[i % 3]));
            b.Box(-0.45f, 1.05f, 0.25f, 0.45f, 1.55f, 0.29f, C("#f6dbe6")); b.Sign(V(0, 1.3f, 0.295f), "s", 0.86f, 0.43f, "solStand"); b.Sign(V(0, 0.55f, 0.402f), "s", 1.0f, 0.33f, "solea"); b.Pop();
            b.Box(6.2f, 0, 2.2f, 6.8f, 1.35f, 2.7f, C("#cfe8d8"));
            for (int i = 0; i < 3; i++) { b.Push().Tr(6.5f, 0.45f + i * 0.32f, 2.71f).Rx(-0.2f); b.Sign(V(0, 0, 0), "s", 0.22f, 0.32f, "leaflet"); b.Pop(); }
            sc.Light(2.2f, 2.9f, 2.6f, 7.5f, "#f2fff6", 0.6f); sc.Light(5.8f, 2.9f, 2.6f, 7.5f, "#f2fff6", 0.6f); sc.Light(3.7f, 1.8f, 3.2f, 2.6f, "#ffb7d0", 0.7f);
            sc.actors.Add(Actor("pharm", 0.38f, 3.0f, Mathf.PI / 2));
            sc.Solid(0.4f, 0.05f, 7.6f, 0.65f); sc.Solid(0.0f, 1.8f, 1.75f, 4.45f); sc.Solid(3.1f, 2.2f, 4.3f, 3.0f); sc.Solid(6.2f, 2.2f, 6.8f, 2.7f);
            sc.I("pharm", "Talk to the pharmacist", V(0.4f, 1.95f, 3.0f), 2, 3, 2, 2).actor = "pharm";
            sc.I("solea", "Look at the SOLÉA display", V(3.7f, 1.75f, 2.6f), 3, 3, 4, 3, 5, 2);
            sc.I("leaflets", "Read a leaflet", V(6.5f, 1.65f, 2.45f), 6, 3, 5, 3, 7, 3);
            sc.I("door:out", "Go out to the square", V(4.5f, 0.6f, 5.85f), 4, 5).door = new DoorDef { to = "square", spawn = new Vector2Int(14, 5), face = new Vector2(0, 1) };
            sc.env = Env("#1b2a22", "#0b1410", null, 0, V(0.4f, 0.85f, 0.35f), "#f7fff9", night ? 0.1f : 0.45f, "#e6f4ec", night ? 0.25f : 0.42f, "#6f6a5c", 0.3f, 0.6f, 0.92f);
            return sc;
        }

        // ---------- the care home ----------
        static SceneDef Care(SceneOpts op)
        {
            bool night = op.night; SceneDef sc = Base("care", 1, 8, 6, false, "The care home · Nonna’s room", night); MB b = sc.b;
            SlabRoom(b, 8, 6, (x, z) => (x + z) % 2 == 1 ? "#a47c6a" : "#9a7262", "#c99f8f", "#e6cbbd", "#f6ece6", new RoomOpt { door = 4, floorMat = M(0, 0.2f) });
            OnFace(b, "s", 2.7f, 1.6f, 0, q => Win(q, 1.4f, 1.0f, new WinOpt { state = night ? "rainNight" : "rainDay", frame = "#f3ece6" }));
            b.Box(1.6f, 1.0f, 0.03f, 1.9f, 2.4f, 0.12f, C("#8a4f5f")); b.Box(3.5f, 1.0f, 0.03f, 3.8f, 2.4f, 0.12f, C("#8a4f5f"));
            Color wd = C("#8a6a4f");
            b.Box(5.5f, 0, 0.3f, 7.8f, 0.4f, 2.3f, wd); b.Box(5.55f, 0.4f, 0.35f, 7.75f, 0.55f, 2.25f, C("#efe6d8")); b.Box(5.52f, 0.55f, 1.0f, 7.78f, 0.62f, 2.28f, C("#7d9c8b")); b.BBox(5.75f, 0.55f, 0.45f, 7.55f, 0.7f, 0.9f, 0.05f, C("#f6f1e6")); b.Box(5.5f, 0, 0.25f, 7.8f, 0.95f, 0.33f, wd);
            b.Box(4.5f, 0, 0.3f, 5.3f, 0.6f, 1.0f, C("#7b5638")); b.Sign(V(4.85f, 0.602f, 0.7f), "up", 0.28f, 0.28f, "crossword"); b.Box(5.0f, 0.6f, 0.45f, 5.2f, 0.62f, 0.55f, C("#2b2f33"));
            b.Cyl(4.68f, 0.6f, 0.45f, 0.06f, 0.04f, 8, C("#c9a64a"), new MB.CylOpt { r2 = 0.03f }); b.Cyl(4.68f, 0.64f, 0.45f, 0.012f, 0.25f, 6, C("#c9a64a")); b.Cyl(4.68f, 0.86f, 0.45f, 0.13f, 0.15f, 8, C("#f3e0c0"), new MB.CylOpt { r2 = 0.07f, mat = M(night ? 1.2f : 0.4f, 0) });
            if (op.day >= 2) { b.Box(4.95f, 0.6f, 0.66f, 5.22f, 0.615f, 0.86f, C("#e99ab4")); b.BoxM(4.97f, 0.615f, 0.68f, 5.2f, 0.62f, 0.84f, C("#7fb7e8"), M(1.2f, 0)); }
            b.BBox(1.0f, 0, 1.0f, 2.1f, 0.45f, 2.0f, 0.06f, C("#a65d57")); b.BBox(1.0f, 0.45f, 1.0f, 1.3f, 1.05f, 2.0f, 0.06f, C("#94504b")); b.BBox(1.25f, 0.45f, 1.0f, 2.1f, 0.7f, 1.18f, 0.05f, C("#94504b")); b.BBox(1.25f, 0.45f, 1.82f, 2.1f, 0.7f, 2.0f, 0.05f, C("#94504b"));
            b.Box(0.05f, 0, 3.2f, 0.45f, 0.75f, 4.2f, C("#5d4430")); b.Box(0.1f, 0.75f, 3.3f, 0.18f, 1.3f, 4.1f, C("#1c1f24")); b.Push().Tr(0.185f, 1.025f, 3.7f).Ry(Mathf.PI / 2); b.Sign(V(0, 0, 0), "s", 0.74f, 0.46f, "tv", M(night ? 0.6f : 0.15f, 0.5f)); b.Pop();
            b.Box(2.6f, 0.002f, 3.2f, 4.8f, 0.012f, 4.8f, C("#6f4a5a")); b.Box(2.8f, 0.012f, 3.4f, 4.6f, 0.016f, 4.6f, C("#85596b"));
            b.Push().Tr(0.02f, 1.9f, 1.8f).Ry(Mathf.PI / 2); b.Sign(V(0, 0, 0), "s", 0.7f, 0.48f, "landscape"); b.Pop();
            b.Push().Tr(0.02f, 1.7f, 5.0f).Ry(Mathf.PI / 2); b.Box(-0.18f, -0.22f, 0, 0.18f, 0.22f, 0.03f, C("#c9a35a")); b.Pop();
            sc.Light(4.68f, 0.95f, 0.5f, 4, "#ffd29a", night ? 1.8f : 0.9f); sc.Light(3.0f, 2.7f, 3.2f, 7, "#ffd7b0", night ? 1.2f : 0.8f);
            sc.Glow(4.68f, 0.93f, 0.5f, 0.55f, "#ffd29a", night ? 0.7f : 0.3f);
            if (night)
            {
                sc.actors.Add(new ActorDef { look = "nonna", x = 1.52f, z = 1.5f, yaw = Mathf.PI / 2, state = "sit", seatY = 0.58f });
                sc.I("nonna", "Sit with Nonna", V(1.7f, 1.45f, 1.5f), 2, 2, 3, 1, 1, 2).actor = "nonna";
            }
            sc.Solid(5.5f, 0.25f, 7.8f, 2.3f); sc.Solid(4.5f, 0.3f, 5.3f, 1.0f); sc.Solid(1.0f, 1.0f, 2.1f, 2.0f); sc.Solid(0.05f, 3.2f, 0.45f, 4.2f);
            sc.I("nightstand", "Look at the nightstand", V(4.9f, 1.0f, 0.65f), 4, 1, 3, 1);
            sc.I("door:out", "Go out to the square", V(4.5f, 0.6f, 5.85f), 4, 5).door = new DoorDef { to = "square", spawn = new Vector2Int(5, 9), face = new Vector2(0, 1) };
            sc.env = Env("#2a1c16", "#120c09", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe9d6", night ? 0.1f : 0.5f, "#ffe0cc", night ? 0.26f : 0.42f, "#5a4034", 0.3f, 0.6f, 0.95f);
            return sc;
        }
    }
}
