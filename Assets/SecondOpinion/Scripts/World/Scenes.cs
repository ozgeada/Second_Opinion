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
    public class PropDef { public string kind; public float x, y, z, yaw, s = 1f; }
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
        public string weather = "sun";
    }

    public class SceneDef
    {
        public string name, title;
        public float S;
        public int W, H;
        public bool outdoor, rain, snow, night;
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

    /// <summary>Valdrana's weather for each day of the week (it is not always raining).</summary>
    public static class Weather
    {
        public static string Now = "sun";   // sun, cloudy, rain, fog, snow
        public static string For(int day)
        {
            switch (day)
            {
                case 0: return "sun";      // Sunday afternoon, the handover
                case 1: return "rain";
                case 2: return "cloudy";   // the rain stopped in the night
                case 3: return "sun";      // cold, bright
                case 4: return "fog";
                case 5: return "snow";     // the first snow
                case 6: return "sun";
                default: return "snow";
            }
        }
        public static bool Rain { get { return Now == "rain"; } }
        public static bool Snow { get { return Now == "snow"; } }
        /// <summary>The ground is still wet (puddles) when it rains or just after.</summary>
        public static bool WetGround { get { return Now == "rain" || Now == "cloudy"; } }
        public static string Label(string w)
        {
            switch (w) { case "rain": return "rain"; case "cloudy": return "cloudy"; case "fog": return "fog"; case "snow": return "snow"; default: return "sunny"; }
        }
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
                case "bar": return Bar(o);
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
        static void Tree(SceneDef sc, MB b, float x, float z, int k, bool snow = false)
        {
            b.Cyl(x, 0, z, 0.17f, 2.4f, 6, C("#6b4a31"), new MB.CylOpt { r2 = 0.12f });
            string[][] P = { new[] { "#c9772f", "#d9a441", "#b5652a", "#a8822f" }, new[] { "#d9a441", "#c98a2f", "#9c7a35", "#e0b24a" }, new[] { "#b5652a", "#c9772f", "#8a5a2a", "#d18a3a" } };
            string[] ph = snow ? new[] { "#eef1f3", "#c9772f", "#e4e8ea", "#b5652a" } : P[k % 3]; Color[] cols = new Color[ph.Length]; for (int i = 0; i < ph.Length; i++) cols[i] = C(ph[i]);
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
        /// <summary>Window glass for interiors: rain runs down it only when it is raining.</summary>
        static string Pane(SceneOpts op) { bool r = op.weather == "rain"; return op.night ? (r ? "rainNight" : "dark") : (r ? "rainDay" : "day"); }

        // ---------- the square: Piazza del Duomo, Valdrana ----------
        // Walking grid: 1 m tiles, 48 x 38. The tall buildings stand on the north and west sides with their
        // fronts towards the camera; the south and east edges are a low stone parapet over the lower town and
        // the valley, so nothing stands between the camera and a door.
        public static readonly Vector2Int SquareSpawn = new Vector2Int(27, 31), ClinicDoorSpawn = new Vector2Int(19, 11);
        public static readonly Vector3 SquareCenter = new Vector3(27f, 1.5f, 21f);

        static readonly string[] Plaster = { "#e6c7a0", "#c98f6a", "#efe2c8", "#d7a68a", "#b5583a", "#7d8f68", "#e9d3a0", "#d9b98f", "#c7a98e", "#dcc7b0" };

        class FrontOpt
        {
            public string wall = "#e6c7a0", roof = "#b5583a", shut = "#5e7d55", trim = "#f1e6d0", stone = "#b8ab96";
            public int floors = 3; public float floorH = 2.8f, roofH = 1.5f;
            public bool flowers = true, quoins = true, groundWindows = true, chimney = true, simple;
            public int seed;
        }
        /// <summary>
        /// A town house with its front on face f ("s": the front is the z1 side, "e": the x1 side). Plinth, string
        /// courses, cornice, corner stones, windows with shutters and flower boxes, a tiled roof and a chimney.
        /// Returns the building height. Doors and shop fronts are added by the caller.
        /// </summary>
        static float Front(SceneDef sc, MB b, float x0, float z0, float x1, float z1, string f, FrontOpt o, bool night, System.Func<string> ws, System.Action<float, float, float, string> glowWin, bool snow)
        {
            float h = o.floors * o.floorH + 0.4f;
            Color wall = C(o.wall), trim = C(o.trim), stone = C(o.stone);
            b.BoxT(x0, 0, z0, x1, h, z1, wall, C("#6e4434"));
            if (!o.simple)
            {
                b.Box(x0 - 0.06f, 0, z0 - 0.06f, x1 + 0.06f, 0.75f, z1 + 0.06f, stone);
                for (int k = 1; k < o.floors; k++) b.Box(x0 - 0.07f, k * o.floorH - 0.06f, z0 - 0.07f, x1 + 0.07f, k * o.floorH + 0.08f, z1 + 0.07f, trim);
                b.Box(x0 - 0.16f, h - 0.1f, z0 - 0.16f, x1 + 0.16f, h + 0.16f, z1 + 0.16f, trim);
            }
            bool alongX = f == "s" || f == "n";
            b.Gable(x0, z0, x1, z1, h + 0.16f, o.roofH, C(snow ? "#eef1f4" : o.roof), alongX, 0.45f, wall);
            if (o.chimney) { float cx = x0 + (x1 - x0) * (0.25f + Rnd(o.seed, 61) * 0.5f), cz = z0 + (z1 - z0) * (0.3f + Rnd(o.seed, 62) * 0.4f); b.Box(cx - 0.3f, h, cz - 0.3f, cx + 0.3f, h + o.roofH + 0.9f, cz + 0.3f, C(o.wall)); b.Box(cx - 0.38f, h + o.roofH + 0.9f, cz - 0.38f, cx + 0.38f, h + o.roofH + 1.05f, cz + 0.38f, C(snow ? "#eef1f4" : "#7a3e2c")); }
            float len = alongX ? x1 - x0 : z1 - z0; int n = Mathf.Max(1, Mathf.FloorToInt(len / 2.3f));
            if (o.quoins && !o.simple)
            {
                for (float y = 0.75f; y < h - 0.3f; y += 0.5f)
                {
                    float w = ((int)(y * 2) % 2 == 0) ? 0.5f : 0.32f;
                    if (f == "s") { b.Box(x0 - 0.05f, y, z1 - 0.02f, x0 + w, y + 0.44f, z1 + 0.05f, stone); b.Box(x1 - w, y, z1 - 0.02f, x1 + 0.05f, y + 0.44f, z1 + 0.05f, stone); }
                    else { b.Box(x1 - 0.02f, y, z0 - 0.05f, x1 + 0.05f, y + 0.44f, z0 + w, stone); b.Box(x1 - 0.02f, y, z1 - w, x1 + 0.05f, y + 0.44f, z1 + 0.05f, stone); }
                }
            }
            for (int fl = o.groundWindows ? 0 : 1; fl < o.floors; fl++)
                for (int i = 0; i < n; i++)
                {
                    float u = (i + 0.5f) * len / n, y = fl * o.floorH + 1.55f;
                    string st = ws(); bool flw = o.flowers && fl == 1 && Rnd(i + o.seed * 7, 63) < 0.6f;
                    WinOpt wo = new WinOpt { state = st, shut = o.simple ? null : o.shut, flowers = flw, frame = o.trim };
                    if (o.simple) { wo.sill = false; wo.noMull = true; }
                    if (f == "s") { OnFace(b, "s", x0 + u, y, z1, q => Win(q, 0.85f, 1.35f, wo)); glowWin(x0 + u, y, z1 + 0.3f, st); }
                    else { OnFace(b, "e", x1, y, z0 + u, q => Win(q, 0.85f, 1.35f, wo)); glowWin(x1 + 0.3f, y, z0 + u, st); }
                }
            return h;
        }
        static void Balustrade(MB b, float x0, float z0, float x1, float z1, Color stone)
        {
            bool alongX = (x1 - x0) > (z1 - z0);
            b.Box(x0, 0, z0, x1, 0.14f, z1, stone); b.Box(x0 - 0.04f, 0.86f, z0 - 0.04f, x1 + 0.04f, 1.0f, z1 + 0.04f, stone);
            float len = alongX ? x1 - x0 : z1 - z0;
            for (float t = 0.2f; t < len - 0.1f; t += 0.38f)
            {
                float x = alongX ? x0 + t : (x0 + x1) / 2f, z = alongX ? (z0 + z1) / 2f : z0 + t;
                b.Cyl(x, 0.14f, z, 0.07f, 0.72f, 6, stone, new MB.CylOpt { r2 = 0.05f });
            }
            for (float t = 0; t <= len; t += 6f)
            {
                float x = alongX ? x0 + t : (x0 + x1) / 2f, z = alongX ? (z0 + z1) / 2f : z0 + t;
                b.Box(x - 0.2f, 0, z - 0.2f, x + 0.2f, 1.08f, z + 0.2f, stone);
            }
        }
        static void Pot(SceneDef sc, MB b, float x, float z, float s, int seed, bool solid = true)
        {
            b.Cyl(x, 0, z, 0.26f * s, 0.55f * s, 10, C("#b8613f"), new MB.CylOpt { r2 = 0.34f * s }); b.Cyl(x, 0.55f * s, z, 0.36f * s, 0.06f * s, 10, C("#a5543a"));
            Color[] lc = { C("#4f7a45"), C("#5d8a4f"), C("#44703c"), C("#6a9a52") };
            if (seed % 2 == 0) { b.Cyl(x, 0.6f * s, z, 0.05f * s, 0.5f * s, 6, C("#6b4a31")); b.Ico(x, 1.35f * s, z, 0.42f * s, Color.white, new MB.IcoOpt { sub = 1, jit = 0.3f, seed = seed, cols = lc }); }
            else for (int i = 0; i < 5; i++) { float a = i / 5f * Mathf.PI * 2f + seed; b.Ico(x + Mathf.Cos(a) * 0.14f * s, (0.85f + (i % 2) * 0.2f) * s, z + Mathf.Sin(a) * 0.14f * s, 0.24f * s, Color.white, new MB.IcoOpt { sub = 1, jit = 0.35f, seed = seed + i, cols = lc, sy = 1.3f }); }
            if (solid) sc.Solid(x - 0.3f * s, z - 0.3f * s, x + 0.3f * s, z + 0.3f * s);
        }
        static void CafeTable(SceneDef sc, MB b, float x, float z, bool parasol, string pc)
        {
            Color iron = C("#2d3330");
            b.Cyl(x, 0, z, 0.22f, 0.03f, 10, iron); b.Cyl(x, 0.03f, z, 0.03f, 0.7f, 6, iron); b.Cyl(x, 0.73f, z, 0.38f, 0.035f, 14, C("#efe9dc"));
            b.Cyl(x - 0.1f, 0.765f, z, 0.04f, 0.07f, 8, C("#ffffff")); b.Cyl(x + 0.12f, 0.765f, z + 0.05f, 0.035f, 0.06f, 8, C("#ffffff"));
            Chair(b, x, z - 0.62f, 0, "#2f5a4a", "#2d3330"); Chair(b, x, z + 0.62f, Mathf.PI, "#2f5a4a", "#2d3330");
            b.Cyl(x, 0.77f, z, 0.025f, 1.6f, 6, C("#d8d2c4"));
            if (parasol) { b.Cyl(x, 2.2f, z, 1.35f, 0.42f, 8, C(pc), new MB.CylOpt { r2 = 0.05f, a0 = Mathf.PI / 8 }); b.Cyl(x, 2.12f, z, 1.36f, 0.1f, 8, Pal.Mul(pc, 0.8f), new MB.CylOpt { r2 = 1.34f, a0 = Mathf.PI / 8, noTop = true }); }
            else b.Cyl(x, 1.25f, z, 0.16f, 1.15f, 8, C(pc), new MB.CylOpt { r2 = 0.03f, a0 = Mathf.PI / 8 });
            sc.Solid(x - 0.45f, z - 0.9f, x + 0.45f, z + 0.9f);
        }
        static void Flag(MB b, float x, float y, float z, string[] stripes, bool vertical)
        {
            b.Push().Tr(x, y, z).Rx(-0.5f);
            b.Cyl(0, 0, 0, 0.025f, 2.2f, 6, C("#d8d2c4"));
            for (int i = 0; i < stripes.Length; i++)
            {
                float w = 1.2f / stripes.Length;
                if (vertical) b.Box(0.04f + i * w, 1.35f, -0.01f, 0.04f + (i + 1) * w, 2.15f, 0.01f, C(stripes[i]));
                else b.Box(0.04f, 2.15f - (i + 1) * 0.8f / stripes.Length, -0.01f, 1.24f, 2.15f - i * 0.8f / stripes.Length, 0.01f, C(stripes[i]));
            }
            b.Pop();
        }
        static void Arch(MB b, float cx, float y0, float z, float w, float h, Color c)
        {
            // a dark arched opening on a south-facing wall (the plane z), centred at cx
            b.Quad(V(cx - w / 2, y0, z), V(cx + w / 2, y0, z), V(cx + w / 2, y0 + h - w / 2, z), V(cx - w / 2, y0 + h - w / 2, z), c);
            Vector3[] p = new Vector3[10];
            for (int i = 0; i < 10; i++) { float a = Mathf.PI * i / 9f; p[i] = V(cx + Mathf.Cos(a) * w / 2, y0 + h - w / 2 + Mathf.Sin(a) * w / 2, z); }
            b.Poly(p, c);
        }
        static EnvDef SquareEnv(string wx, bool night)
        {
            if (night)
            {
                if (wx == "rain") return Env("#0a1322", "#26364d", "#1e2b40", 0.015f, V(-0.4f, 0.75f, 0.55f), "#9db4e0", 0.26f, "#3a4e74", 0.5f, "#1a1d26", 0.4f, 0.5f, 1.15f);
                if (wx == "snow") return Env("#16233a", "#3a4a66", "#33425c", 0.012f, V(-0.4f, 0.75f, 0.55f), "#c4d4f0", 0.32f, "#4a5e84", 0.62f, "#7a8aa0", 0.5f, 0.5f, 1.15f);
                if (wx == "fog") return Env("#141c28", "#2c3646", "#2a3342", 0.03f, V(-0.4f, 0.75f, 0.55f), "#a8b8d8", 0.22f, "#3e4a64", 0.55f, "#1e222a", 0.4f, 0.4f, 1.15f);
                return Env("#0b1630", "#2a3c5e", "#1e2b40", 0.009f, V(-0.4f, 0.75f, 0.55f), "#b4c6ec", 0.3f, "#3a4e74", 0.52f, "#1a1d26", 0.4f, 0.55f, 1.15f);
            }
            switch (wx)
            {
                case "rain": return Env("#6f879b", "#b8c3c8", "#a9b5bc", 0.0072f, V(0.55f, 0.78f, 0.42f), "#fff0dc", 0.95f, "#b8c8d6", 0.62f, "#7a7266", 0.38f, 0.7f, 1.0f);
                case "cloudy": return Env("#8e9ba5", "#d3d6d1", "#c6cac6", 0.006f, V(0.5f, 0.75f, 0.45f), "#f4efe6", 0.75f, "#c4ccd2", 0.72f, "#8a8070", 0.4f, 0.45f, 1.0f);
                case "fog": return Env("#b9bec0", "#dcded9", "#d4d6d2", 0.018f, V(0.5f, 0.7f, 0.5f), "#f6f2ea", 0.55f, "#d2d6d6", 0.82f, "#8f8a80", 0.42f, 0.25f, 1.0f);
                case "snow": return Env("#a9b8c8", "#eaeef1", "#e1e6ea", 0.009f, V(0.5f, 0.7f, 0.5f), "#f2f6ff", 0.8f, "#d6dee8", 0.8f, "#e8ecef", 0.5f, 0.4f, 1.0f);
                default: return Env("#86aed3", "#f6dcb4", "#efd8b6", 0.0042f, V(0.55f, 0.5f, 0.67f), "#ffd9a0", 1.2f, "#bcd3e6", 0.56f, "#c9a77a", 0.36f, 0.78f, 1.0f);
            }
        }

        static SceneDef Square(SceneOpts op)
        {
            bool night = op.night; string wx = op.weather ?? "sun";
            bool rain = wx == "rain", snow = wx == "snow", wet = rain || wx == "cloudy";
            SceneDef sc = Base("square", 1, 48, 38, true, "Valdrana · Piazza del Duomo", night); MB b = sc.b;
            int wi = 0;
            System.Func<string> ws = () => { wi++; float r = Rnd(wi, 7); return night ? (r < 0.58f ? "lit" : "dark") : (r < 0.08f ? "lit" : "day"); };
            System.Action<float, float, float, string> glowWin = (x, y, z, st) => { if (night && st == "lit" && sc.glows.Count < 70) sc.Glow(x, y, z, 1.25f, "#ffcf7a", 0.22f); };
            string roofC = snow ? "#eef1f4" : "#b5583a";
            Color stone = C(snow ? "#dcd8d0" : "#b8ab96"), stoneD = Mul("#a89a84", night ? 0.55f : 1f), trimC = C("#f1e6d0"), dk = C("#2b2f2e");

            // ---- ground: the piazza level, and the lower town 7 m below the parapets
            string grass = snow ? "#dfe4e8" : night ? "#1f2522" : "#7d8a68", low = snow ? "#d4dade" : night ? "#1a201d" : "#71895a";
            b.Quad(V(-240, -0.04f, -240), V(-240, -0.04f, 38.6f), V(48.6f, -0.04f, 38.6f), V(48.6f, -0.04f, -240), C(grass));
            b.Quad(V(-240, -7f, 38.6f), V(-240, -7f, 460), V(460, -7f, 460), V(460, -7f, 38.6f), C(low));
            b.Quad(V(48.6f, -7f, -240), V(48.6f, -7f, 38.6f), V(460, -7f, 38.6f), V(460, -7f, -240), C(low));
            b.Quad(V(120, -6.8f, 140), V(120, -6.8f, 460), V(460, -6.8f, 460), V(460, -6.8f, 140), C(night ? "#162436" : snow ? "#9fb6c4" : "#5d8ca8"), M(0, 0.9f));   // the lake
            // ---- paving: warm stone setts, darker bands every 6 m, a pale ring round the fountain
            string[] pav = snow ? new[] { "#dfe3e6", "#e6e9ec", "#d8dde0", "#eceff1" } : night ? new[] { "#5f5d58", "#66645e", "#5a5853", "#6a6862" } : new[] { "#b9ad98", "#c2b6a1", "#b0a48f", "#c8bca6", "#bcae96" };
            Vector2 pm = M(0, wet ? (night ? 0.55f : 0.34f) : 0.08f);
            for (int x = 0; x < 48; x++) for (int z = 10; z < 38; z++)
                {
                    if (x < 10 && z < 36) continue;     // under the west buildings
                    string col = pav[Mathf.Clamp(Mathf.FloorToInt(Rnd(x * 31 + z * 7, 1) * pav.Length), 0, pav.Length - 1)];
                    float d = Mathf.Sqrt((x + 0.5f - 28) * (x + 0.5f - 28) + (z + 0.5f - 24) * (z + 0.5f - 24));
                    if (!snow && (x % 6 == 0 || z % 6 == 4)) col = night ? "#55534e" : "#a89c86";
                    if (d > 3.0f && d < 4.6f) col = snow ? "#f0f2f4" : night ? "#6e6858" : (Rnd(x + z * 3, 2) < 0.5f ? "#d6cbb2" : "#cfc3a9");
                    b.Quad(V(x + 0.03f, 0, z + 0.03f), V(x + 0.03f, 0, z + 0.97f), V(x + 0.97f, 0, z + 0.97f), V(x + 0.97f, 0, z + 0.03f), C(col), pm);
                }
            // ---- parapets over the lower town (south and east), with the retaining walls below
            b.Box(-240f, -7f, 38.0f, 48.6f, 0f, 38.6f, stoneD); b.Box(48.0f, -7f, -240f, 48.6f, 0f, 38.6f, stoneD);
            for (float y = -6.4f; y < 0; y += 1.1f) { b.Box(-0.22f, y, 38.58f, 48.62f, y + 0.06f, 38.64f, Mul("#8f826e", night ? 0.55f : 1f)); b.Box(48.58f, y, 9.6f, 48.64f, y + 0.06f, 38.62f, Mul("#8f826e", night ? 0.55f : 1f)); }
            Balustrade(b, 0.2f, 38.05f, 48.4f, 38.55f, stone); Balustrade(b, 48.05f, 10.2f, 48.55f, 38.4f, stone);
            // ---- the town sign, read by anyone coming up from the valley (and by the camera)
            b.Box(43.3f, 0, 37.3f, 43.4f, 2.2f, 37.4f, dk); b.Box(45.3f, 0, 37.3f, 45.4f, 2.2f, 37.4f, dk);
            b.Box(43.15f, 1.35f, 37.38f, 45.55f, 2.35f, 37.44f, C("#f4f4f0")); b.Sign(V(44.35f, 1.85f, 37.452f), "s", 2.3f, 0.95f, "townsign");
            sc.Solid(43.1f, 37.1f, 45.6f, 37.6f);

            // ---- north row: the church and its bell tower, the clinic, the pharmacy, the town hall
            // church (x 0-8.6), front with a pediment, a rose window and three steps
            Color cw = C("#ecdfc6");
            b.BoxT(0, 0, 0, 8.6f, 9.4f, 10, cw, C("#7a4a38")); b.Box(-0.05f, 0, -0.05f, 8.65f, 0.9f, 10.05f, stone);
            b.Gable(0, 0, 8.6f, 10, 9.4f, 3.3f, C(roofC), false, 0.3f, cw);
            foreach (float px in new[] { 0.15f, 2.6f, 6.0f, 7.95f }) b.Box(px, 0.9f, 9.98f, px + 0.5f, 9.3f, 10.16f, trimC);
            b.Box(-0.05f, 9.2f, 9.95f, 8.65f, 9.5f, 10.2f, trimC);
            { Vector3[] rp = new Vector3[16], rq = new Vector3[16]; for (int i = 0; i < 16; i++) { float a = i / 16f * Mathf.PI * 2f; rp[i] = V(4.3f + Mathf.Cos(a) * 1.15f, 7.0f + Mathf.Sin(a) * 1.15f, 10.02f); rq[i] = V(4.3f + Mathf.Cos(a) * 0.9f, 7.0f + Mathf.Sin(a) * 0.9f, 10.04f); } b.Poly(rp, trimC); b.Poly(rq, C(night ? "#e8a948" : "#5a6a9a"), M(night ? 1.2f : 0.1f, 0.6f)); }
            Arch(b, 4.3f, 0.36f, 10.02f, 2.0f, 3.6f, C("#3a2a22")); OnFace(b, "s", 4.3f, 0.36f, 10.03f, q => Door(q, 1.7f, 2.9f, new DoorOpt { col = "#5a3826", step = false }));
            for (int k = 0; k < 3; k++) b.Box(2.2f - k * 0.2f, 0, 10f, 6.4f + k * 0.2f, 0.36f - k * 0.12f, 10.4f + k * 0.4f, stone);
            sc.Solid(1.8f, 10f, 6.8f, 11.2f);
            if (night) sc.Glow(4.3f, 7.0f, 10.3f, 1.8f, "#ffcf7a", 0.3f);
            // the campanile, with a clock that keeps the game's time
            Color tw = C("#dcc9a6");
            b.BoxT(8.8f, 0, 6.6f, 12.2f, 18f, 10f, tw, C("#7a4a38")); b.Box(8.75f, 0, 6.55f, 12.25f, 0.9f, 10.05f, stone);
            foreach (float y in new[] { 6.2f, 11.8f, 15.0f, 17.8f }) b.Box(8.68f, y, 6.48f, 12.32f, y + 0.2f, 10.12f, trimC);
            for (int k = 0; k < 2; k++) { Arch(b, 9.7f + k * 1.6f, 15.5f, 10.03f, 1.0f, 2.1f, C("#2a2420")); }
            b.Push().Tr(12.2f, 0, 8.3f).Ry(Mathf.PI / 2); Arch(b, -0.7f, 15.5f, 0.03f, 1.0f, 2.1f, C("#2a2420")); Arch(b, 0.9f, 15.5f, 0.03f, 1.0f, 2.1f, C("#2a2420")); b.Pop();
            b.Cyl(10.5f, 15.7f, 8.3f, 0.45f, 0.75f, 8, C("#c9a64a"), new MB.CylOpt { r2 = 0.18f, mat = M(0, 0.7f) });
            b.Cyl(10.5f, 18.0f, 8.3f, 2.5f, 3.2f, 4, C(roofC), new MB.CylOpt { r2 = 0f, a0 = Mathf.PI / 4 });
            b.Cyl(10.5f, 21.2f, 8.3f, 0.04f, 1.2f, 6, C("#3a3a3a")); b.Box(10.2f, 21.9f, 8.27f, 10.8f, 21.96f, 8.33f, C("#3a3a3a"));
            b.Box(9.55f, 12.65f, 10.0f, 11.45f, 14.55f, 10.04f, trimC); b.Sign(V(10.5f, 13.6f, 10.045f), "s", 1.65f, 1.65f, "clock");
            sc.props.Add(new PropDef { kind = "clock", x = 10.5f, y = 13.6f, z = 10.06f, s = 4.2f });
            sc.Solid(0, 0, 12.2f, 10);

            // clinic (x 13-25): cream plaster, terracotta roof, teal trim, "AMBULATORIO" over a glass door
            FrontOpt ko = new FrontOpt { wall = "#efe6d6", shut = "#7d8f68", floors = 2, floorH = 3.2f, groundWindows = false, seed = 3, roofH = 1.7f };
            float kh = Front(sc, b, 13, 0, 25, 10, "s", ko, night, ws, glowWin, snow);
            Color teal = C("#2a7f7a");
            b.Box(12.95f, 3.05f, 9.95f, 25.05f, 3.3f, 10.09f, teal);
            OnFace(b, "s", 19.5f, 0, 10, q => Door(q, 1.7f, 2.45f, new DoorOpt { glass = true, lit = true, frame = "#2a7f7a", stepCol = "#c9cdcb" }));
            b.Box(17.9f, 2.62f, 10f, 21.1f, 2.74f, 11.3f, teal);
            OnFace(b, "s", 19.5f, 3.95f, 10.11f, q => q.Sign(V(0, 0, 0.01f), "s", 3.9f, 0.8f, "ambulatorio", M(night ? 0.7f : 0.05f, 0)));
            foreach (float x in new[] { 15.4f, 23.6f }) { string st = night ? "lit" : "day"; OnFace(b, "s", x, 1.55f, 10, q => Win(q, 2.2f, 1.6f, new WinOpt { state = st, frame = "#2a7f7a", t = 0.06f })); glowWin(x, 1.55f, 10.3f, st); }
            b.Box(24.95f, 4.0f, 9.0f, 25.85f, 4.9f, 9.15f, C("#f4f6f4")); b.BoxM(25.25f, 4.1f, 8.98f, 25.55f, 4.8f, 9.17f, teal, M(night ? 1.6f : 0.2f, 0)); b.BoxM(25.05f, 4.3f, 8.98f, 25.75f, 4.6f, 9.17f, teal, M(night ? 1.6f : 0.2f, 0));
            Pot(sc, b, 17.4f, 10.55f, 1.1f, 2); Pot(sc, b, 21.6f, 10.55f, 1.1f, 5);
            Bench(sc, b, 22.4f, 10.15f, 25.0f, 10.95f);
            if (night) { sc.Light(19.5f, 2.4f, 11.6f, 8, "#bff0e8", 1.5f); sc.Glow(25.4f, 4.45f, 9.07f, 1.2f, "#7fe0d0", 0.7f); }
            sc.Solid(13, 0, 25, 10);

            // pharmacy (x 26-34)
            FrontOpt po = new FrontOpt { wall = "#e9dcc2", shut = "#6a5a3a", floors = 2, floorH = 3.1f, groundWindows = false, seed = 5, roofH = 1.6f };
            Front(sc, b, 26, 0, 34, 10, "s", po, night, ws, glowWin, snow);
            Color green = C("#1e6b46");
            OnFace(b, "s", 27.6f, 1.35f, 10, q => Win(q, 1.6f, 1.9f, new WinOpt { art = "soleaWin", mat = M(night ? 0.9f : 0.25f, 0.5f), frame = "#1e6b46", noMull = true, sill = false }));
            OnFace(b, "s", 30.5f, 0, 10, q => Door(q, 1.2f, 2.3f, new DoorOpt { glass = true, lit = true, frame = "#1e6b46" }));
            OnFace(b, "s", 32.6f, 1.45f, 10, q => Win(q, 1.0f, 1.5f, new WinOpt { state = night ? "lit" : "day", frame = "#1e6b46", sill = false }));
            for (int i = 0; i < 14; i++)
            {
                float x = 26.4f + i * 0.5f; Color aw = i % 2 == 1 ? C("#f2f2ea") : green;
                b.Quad(V(x, 3.0f, 10.01f), V(x + 0.5f, 3.0f, 10.01f), V(x + 0.5f, 2.55f, 11.1f), V(x, 2.55f, 11.1f), aw);
                b.Quad(V(x, 2.55f, 11.1f), V(x + 0.5f, 2.55f, 11.1f), V(x + 0.5f, 2.33f, 11.1f), V(x, 2.33f, 11.1f), aw);
            }
            OnFace(b, "s", 30.0f, 3.62f, 10.02f, q => q.Sign(V(0, 0, 0.01f), "s", 3.4f, 0.74f, "farmacia", M(night ? 0.6f : 0.05f, 0)));
            b.Box(33.4f, 3.5f, 10.0f, 33.5f, 4.5f, 10.85f, dk);
            Color cross = C("#2fd36a"); Vector2 cm = M(night ? 2.4f : 0.6f, 0);
            b.BoxM(33.37f, 3.66f, 10.32f, 33.53f, 4.34f, 10.58f, cross, cm); b.BoxM(33.37f, 3.89f, 10.12f, 33.53f, 4.11f, 10.78f, cross, cm);
            sc.Glow(33.45f, 4.0f, 10.45f, 1.1f, "#5dff96", night ? 0.8f : 0.25f);
            if (night) { sc.Light(33.4f, 4.0f, 11.2f, 6, "#5dff96", 1.2f); sc.Light(27.6f, 1.4f, 10.8f, 5, "#ffb0cc", 1.0f); }
            // vespa
            b.Push().Tr(34.9f, 0, 11.7f).Ry(0.35f); b.Cyl(0, 0.0f, -0.5f, 0.2f, 0.12f, 8, C("#1c1c1c")); b.Cyl(0, 0.0f, 0.55f, 0.2f, 0.12f, 8, C("#1c1c1c"));
            b.BBox(-0.22f, 0.22f, -0.75f, 0.22f, 0.7f, 0.1f, 0.08f, C("#9fd3c7")); b.BBox(-0.2f, 0.2f, 0.25f, 0.2f, 1.0f, 0.55f, 0.06f, C("#9fd3c7")); b.Box(-0.18f, 0.72f, -0.65f, 0.18f, 0.8f, -0.05f, C("#3a2a22")); b.Box(-0.35f, 1.0f, 0.42f, 0.35f, 1.04f, 0.47f, C("#2b2b2b")); b.Pop();
            sc.Solid(34.4f, 11.0f, 35.4f, 12.4f);
            sc.Solid(26, 0, 34, 10);

            // town hall (x 35-48): a portico of arches, a balcony with flags and the town's name across the front
            Color mw = C("#e4d8c0");
            b.BoxT(35, 0, 0, 48, 10.2f, 10, mw, C("#6e4434")); b.Box(34.95f, 0, -0.05f, 48.05f, 4.0f, 10.05f, C(snow ? "#d6d0c4" : "#cdbfa5"));
            b.Box(34.9f, 3.95f, 9.95f, 48.1f, 4.15f, 10.15f, trimC); b.Box(34.84f, 10.0f, 9.9f, 48.16f, 10.38f, 10.22f, trimC);
            b.Gable(35, 0, 48, 10, 10.38f, 1.7f, C(roofC), true, 0.45f, mw);
            for (int k = 0; k < 5; k++) Arch(b, 36.4f + k * 2.55f, 0, 10.06f, 1.8f, 3.3f, C(night ? "#3a2c1e" : "#4a3b2c"));
            if (night) for (int k = 0; k < 5; k++) sc.Glow(36.4f + k * 2.55f, 2.2f, 10.4f, 1.1f, "#ffcf7a", 0.18f);
            for (int k = 0; k < 4; k++) { string st = ws(); float x = 37.6f + k * 2.55f; OnFace(b, "s", x, 5.7f, 10, q => Win(q, 1.0f, 1.9f, new WinOpt { state = st, shut = "#5e7d55", frame = "#f1e6d0" })); glowWin(x, 5.7f, 10.3f, st); }
            b.Box(38.3f, 4.6f, 10f, 44.6f, 4.75f, 10.9f, stone);
            for (float x = 38.4f; x < 44.6f; x += 0.3f) b.Box(x, 4.75f, 10.82f, x + 0.04f, 5.6f, 10.86f, C("#2d3330"));
            b.Box(38.3f, 5.56f, 10.78f, 44.6f, 5.64f, 10.9f, C("#2d3330"));
            Flag(b, 39.0f, 4.75f, 10.7f, new[] { "#2e8b4a", "#f4f4f0", "#c8302f" }, true); Flag(b, 43.6f, 4.75f, 10.7f, new[] { "#1f3f8f" }, true);
            b.Sign(V(41.45f, 8.5f, 10.08f), "s", 8.6f, 1.0f, "municipio");
            sc.Solid(35, 0, 48, 10);
            // the Panacea billboard, in front of the town hall, facing the square (the kiosk stands beside it)
            Color post = C("#55595a");
            b.Box(39.1f, 0, 13.2f, 39.3f, 1.7f, 13.4f, post); b.Box(42.3f, 0, 13.2f, 42.5f, 1.7f, 13.4f, post); b.Box(38.6f, 1.6f, 13.4f, 43.0f, 4.45f, 13.7f, C("#e9edf3"));
            b.Sign(V(40.8f, 3.02f, 13.712f), "s", 4.1f, 2.7f, "panacea", M(night ? 0.65f : 0.06f, 0.25f));
            b.Box(40.75f, 4.45f, 13.7f, 40.85f, 4.52f, 14.3f, dk); b.Box(40.6f, 4.3f, 14.15f, 41.0f, 4.45f, 14.45f, dk);
            if (night) sc.Glow(40.8f, 4.3f, 14.3f, 1.0f, "#d9e8ff", 0.5f);
            sc.Solid(39.0f, 13.1f, 39.4f, 13.5f); sc.Solid(42.2f, 13.1f, 42.6f, 13.5f);

            // ---- west side: an archway, Elena's building, Bar Centrale, the care home
            Color av = C("#d3b48f");
            b.BoxT(0, 0, 10, 10, 7.6f, 12.4f, av, C("#6e4434")); b.Box(-0.05f, 0, 9.95f, 10.06f, 0.75f, 12.45f, stone);
            b.Push().Tr(10.02f, 0, 11.2f).Ry(Mathf.PI / 2); Arch(b, 0, 0, 0, 1.9f, 3.1f, C("#2a2420")); b.Pop();
            b.Box(10.0f, 2.6f, 10.2f, 10.1f, 2.75f, 12.2f, trimC);
            OnFace(b, "e", 10.03f, 3.6f, 11.2f, q => q.Sign(V(0, 0, 0.01f), "s", 1.3f, 0.4f, "via"));
            b.Gable(0, 10, 10, 12.4f, 7.6f, 1.2f, C(roofC), false, 0.3f, av);
            sc.Solid(0, 10, 10, 12.4f);

            // Elena's building (z 12.4-21): ochre, green shutters, the home door
            FrontOpt ho = new FrontOpt { wall = "#d8b48a", shut = "#4d7a5c", floors = 3, floorH = 2.8f, groundWindows = false, seed = 11, roofH = 2.0f };
            Front(sc, b, 0, 12.4f, 10, 21, "e", ho, night, ws, glowWin, snow);
            OnFace(b, "e", 10, 0, 16.5f, q => Door(q, 1.25f, 2.35f, new DoorOpt { col = "#5a3a28" }));
            foreach (float z in new[] { 14.2f, 19.0f }) { string st = ws(); OnFace(b, "e", 10, 1.55f, z, q => Win(q, 0.85f, 1.35f, new WinOpt { state = st, shut = "#4d7a5c", frame = "#f1e6d0" })); glowWin(10.3f, 1.55f, z, st); }
            b.Box(10, 5.66f, 15.6f, 10.95f, 5.8f, 17.4f, C("#cfc2a8")); b.Box(10.9f, 5.8f, 15.6f, 10.95f, 6.7f, 17.4f, dk); b.Box(10.0f, 6.65f, 15.6f, 10.98f, 6.72f, 15.66f, dk); b.Box(10.0f, 6.65f, 17.34f, 10.98f, 6.72f, 17.4f, dk);
            for (float z = 15.7f; z < 17.4f; z += 0.18f) b.Box(10.92f, 5.8f, z, 10.95f, 6.68f, z + 0.025f, dk);
            OnFace(b, "e", 10.02f, 3.0f, 14.2f, q => q.Sign(V(0, 0, 0.01f), "s", 1.3f, 0.37f, "street"));
            b.Box(10.02f, 2.45f, 15.55f, 10.25f, 2.75f, 15.75f, dk); b.Cyl(10.3f, 2.25f, 15.65f, 0.09f, 0.22f, 6, C(night ? "#ffd27a" : "#e9e2c8"), new MB.CylOpt { mat = M(night ? 2f : 0.1f, 0) });
            if (night) { sc.Light(10.8f, 2.4f, 15.4f, 6, "#ffc684", 1.6f); sc.Glow(10.35f, 2.4f, 15.65f, 0.9f, "#ffcf8a", 0.8f); }
            Pot(sc, b, 10.55f, 18.2f, 0.95f, 7);
            sc.Solid(0, 12.4f, 10, 21);

            // Bar Centrale (z 21-27): a salmon front, a striped awning and tables outside when it is dry
            FrontOpt bo = new FrontOpt { wall = "#c98f6a", shut = "#6a5a3a", floors = 2, floorH = 3.2f, groundWindows = false, seed = 13, roofH = 1.6f };
            Front(sc, b, 0, 21, 10, 27, "e", bo, night, ws, glowWin, snow);
            OnFace(b, "e", 10, 0, 24f, q => Door(q, 1.2f, 2.3f, new DoorOpt { glass = true, lit = true, frame = "#3a2a22" }));
            foreach (float z in new[] { 22.3f, 25.7f }) OnFace(b, "e", 10, 1.4f, z, q => Win(q, 1.5f, 1.7f, new WinOpt { state = "lit", frame = "#3a2a22", sill = false }));
            for (int i = 0; i < 12; i++)
            {
                float z = 21.2f + i * 0.5f; Color aw = i % 2 == 1 ? C("#f2ead8") : C("#8a2b2b");
                b.Quad(V(10.01f, 3.05f, z), V(10.01f, 3.05f, z + 0.5f), V(11.3f, 2.6f, z + 0.5f), V(11.3f, 2.6f, z), aw);
                b.Quad(V(11.3f, 2.6f, z), V(11.3f, 2.6f, z + 0.5f), V(11.3f, 2.38f, z + 0.5f), V(11.3f, 2.38f, z), aw);
            }
            OnFace(b, "e", 10.02f, 3.55f, 24f, q => q.Sign(V(0, 0, 0.01f), "s", 3.0f, 0.62f, "bar", M(night ? 0.6f : 0.05f, 0)));
            if (night) sc.Light(10.9f, 2.0f, 24f, 6, "#ffc98a", 1.4f);
            bool dry = !rain && !snow && !night;
            CafeTable(sc, b, 13.0f, 22.6f, dry, "#f2ead8"); CafeTable(sc, b, 13.0f, 25.6f, dry, "#8a2b2b");
            sc.Solid(0, 21, 10, 27);

            // care home (z 27-36)
            FrontOpt co = new FrontOpt { wall = "#e2c6b8", shut = "#7a5a3a", floors = 2, floorH = 3.0f, groundWindows = false, seed = 17, roofH = 1.8f };
            Front(sc, b, 0, 27, 10, 36, "e", co, night, ws, glowWin, snow);
            OnFace(b, "e", 10, 0, 31.5f, q => Door(q, 1.3f, 2.3f, new DoorOpt { col = "#7a4b36" }));
            foreach (float z in new[] { 28.8f, 34.2f }) { string st = ws(); OnFace(b, "e", 10, 1.5f, z, q => Win(q, 0.85f, 1.3f, new WinOpt { state = st, shut = "#7a5a3a", frame = "#f1e6d0" })); glowWin(10.3f, 1.5f, z, st); }
            b.Box(10, 2.5f, 30.5f, 11.2f, 2.62f, 32.5f, C("#7a4b36")); b.Box(11.05f, 0, 30.55f, 11.15f, 2.5f, 30.65f, C("#e9e2d2")); b.Box(11.05f, 0, 32.35f, 11.15f, 2.5f, 32.45f, C("#e9e2d2"));
            OnFace(b, "e", 10.02f, 3.5f, 31.5f, q => q.Sign(V(0, 0, 0.01f), "s", 2.9f, 0.54f, "care"));
            if (night) sc.Light(10.7f, 2.3f, 31.5f, 6, "#ffc684", 1.4f);
            Pot(sc, b, 11.0f, 29.6f, 0.9f, 4); Pot(sc, b, 11.0f, 33.4f, 0.9f, 9);
            sc.Solid(0, 27, 10, 36);
            Bench(sc, b, 2.0f, 36.6f, 6.0f, 37.6f);

            // ---- the hill town behind (north and west, on terraces) and the lower town (south and east)
            int kk = 0;
            for (int t = 0; t < 3; t++)
            {
                float baseY = 2.4f + t * 2.6f, zf = -3.5f - t * 11f, xf = -3.5f - t * 11f;
                b.BoxT(-60, 0, -240, 48.6f, baseY, zf + 0.4f, stoneD, C(grass));
                b.BoxT(-240, 0, -60, xf + 0.4f, baseY, 38.6f, stoneD, C(grass));
                float by = baseY; System.Action<float, float, float, string> gw = (x, y, z, st) => glowWin(x, y + by, z, st);
                b.Push().Tr(0, baseY, 0);
                for (float x = xf + 0.2f; x < 44; kk++)
                {
                    float w = 6 + Rnd(kk, 11) * 4.5f;
                    if (x + w > 48.4f) w = 48.4f - x;
                    if (w < 4f) break;
                    FrontOpt bg = new FrontOpt { wall = Plaster[kk % Plaster.Length], shut = kk % 3 == 0 ? "#5e7d55" : kk % 3 == 1 ? "#6a5a3a" : "#7d8f68", floors = 2 + (int)(Rnd(kk, 12) * 2.2f), floorH = 2.7f, simple = true, seed = kk, flowers = false, chimney = Rnd(kk, 19) < 0.5f };
                    Front(sc, b, x, zf - 9f, x + w - 0.25f, zf, "s", bg, night, ws, gw, snow);
                    x += w;
                }
                for (float z = zf + 0.2f; z < 34; kk++)
                {
                    float w = 6 + Rnd(kk, 13) * 4.5f;
                    FrontOpt bg = new FrontOpt { wall = Plaster[kk % Plaster.Length], shut = kk % 2 == 0 ? "#5e7d55" : "#6a5a3a", floors = 2 + (int)(Rnd(kk, 14) * 2.2f), floorH = 2.7f, simple = true, seed = kk, flowers = false, chimney = Rnd(kk, 18) < 0.5f };
                    Front(sc, b, xf - 9f, z, xf, z + w - 0.25f, "e", bg, night, ws, gw, snow);
                    z += w;
                }
                b.Pop();
            }
            System.Action<float, float, float, string> gwLow = (x, y, z, st) => glowWin(x, y - 7f, z, st);
            b.Push().Tr(0, -7f, 0);
            for (int t = 0; t < 2; t++)
            {
                float z0 = 44f + t * 14f;
                for (float x = -20f + t * 4f; x < 70; kk++) { float w = 6 + Rnd(kk, 15) * 4f; FrontOpt bg = new FrontOpt { wall = Plaster[kk % Plaster.Length], floors = 2 + (int)(Rnd(kk, 16) * 2f), floorH = 2.7f, simple = true, seed = kk, flowers = false }; Front(sc, b, x, z0, x + w - 0.3f, z0 + 8f, "s", bg, night, ws, gwLow, snow); x += w; }
                float x0 = 54f + t * 14f;
                for (float z = -10f; z < 40; kk++) { float w = 6 + Rnd(kk, 17) * 4f; FrontOpt bg = new FrontOpt { wall = Plaster[kk % Plaster.Length], floors = 2 + (int)(Rnd(kk, 18) * 2f), floorH = 2.7f, simple = true, seed = kk, flowers = false }; Front(sc, b, x0, z, x0 + 8f, z + w - 0.3f, "e", bg, night, ws, gwLow, snow); z += w; }
            }
            b.Pop();
            // the pre-Alps
            for (int i = 0; i < 20; i++)
            {
                float a = -3.6f + i * 0.17f + Rnd(i, 19) * 0.08f, d = 210 + Rnd(i, 20) * 80, x = 27 + Mathf.Cos(a) * d, z = 21 + Mathf.Sin(a) * d, r = 40 + Rnd(i, 21) * 38, h = 55 + Rnd(i, 22) * 60, a0 = Rnd(i, 23) * 3;
                b.Cyl(x, -8, z, r, h, 7, C(night ? "#1d2633" : snow ? "#93a3b2" : "#6d7f86"), new MB.CylOpt { r2 = 0, a0 = a0 });
                b.Cyl(x, h * (snow ? 0.45f : 0.68f) - 8, z, r * (snow ? 0.55f : 0.32f), h * (snow ? 0.55f : 0.32f), 7, C(night ? "#4a5668" : "#eef2f5"), new MB.CylOpt { r2 = 0, a0 = a0 });
            }
            for (int i = 0; i < 14; i++)
            {
                float a = -2.2f + i * 0.33f, d = 95 + Rnd(i, 24) * 30, x = 27 + Mathf.Cos(a) * d, z = 21 + Mathf.Sin(a) * d;
                if (x > -10 && x < 70 && z > -20 && z < 60) continue;
                b.Ico(x, 2 + Rnd(i, 25) * 3, z, 9 + Rnd(i, 26) * 6, C(night ? "#1a2420" : snow ? "#c9d2cf" : "#5f7a4a"), new MB.IcoOpt { sub = 1, jit = 0.25f, seed = i + 40, sy = 0.5f });
            }

            // ---- in the square: the fountain, the kiosk, benches, lamps, trees and pots
            Color water = C(night ? "#1d3446" : snow ? "#9fb6c4" : "#5d8c9c");
            b.Tube(28, 0, 24, 2.0f, 2.3f, 0.55f, 14, C("#a7a196"), new MB.TubeOpt { top = C(snow ? "#eef1f3" : "#c2bbad") }); b.Tube(28, 0.55f, 24, 1.94f, 2.38f, 0.09f, 14, C("#bdb6a8"), null);
            b.Cyl(28, 0, 24, 2.01f, 0.4f, 14, water, new MB.CylOpt { mat = M(night ? 0.12f : 0.05f, 1) });
            b.Cyl(28, 0.4f, 24, 0.3f, 1.25f, 8, C("#b8b2a6")); b.Cyl(28, 1.45f, 24, 0.34f, 0.28f, 10, C("#bdb6a8"), new MB.CylOpt { r2 = 0.85f }); b.Cyl(28, 1.68f, 24, 0.78f, 0.04f, 10, water, new MB.CylOpt { mat = M(0, 1) });
            b.Cyl(28, 1.72f, 24, 0.16f, 0.5f, 8, C("#c9c2b4")); b.Ico(28, 2.35f, 24, 0.2f, C("#c9c2b4"));
            sc.Solid(25.6f, 21.6f, 30.4f, 26.4f);
            // kiosk "La Voce" with today's headline on a board, in front of the town hall next to the billboard
            b.Push().Tr(8.0f, 0, -14.0f);
            b.Box(36, 0, 26, 38.4f, 2.3f, 28, C("#2f6f6a")); b.Box(35.75f, 2.3f, 25.75f, 38.65f, 2.42f, 28.25f, C("#d9a441")); b.Cyl(37.2f, 2.42f, 27, 1.9f, 0.5f, 4, C(snow ? "#eef1f3" : "#d9a441"), new MB.CylOpt { r2 = 0.15f, a0 = Mathf.PI / 4 });
            b.Box(36.2f, 0.9f, 28.0f, 38.2f, 1.9f, 28.06f, C("#1d2b2a")); b.Sign(V(37.2f, 1.4f, 28.08f), "s", 1.9f, 0.72f, "mags"); b.Box(36.1f, 0.86f, 28.0f, 38.3f, 0.92f, 28.35f, C("#e8dcc4"));
            b.Sign(V(37.2f, 2.72f, 28.3f), "s", 1.6f, 0.4f, "lavoce"); b.Sign(V(38.7f, 2.72f, 27), "e", 1.4f, 0.35f, "lavoce");
            b.Push().Tr(38.9f, 0, 27.2f).Ry(Mathf.PI / 2); b.Box(-0.35f, 0, -0.05f, 0.35f, 1.05f, 0.05f, C("#3a3a3a")); b.Sign(V(0, 0.62f, 0.06f), "s", 0.6f, 0.75f, "news"); b.Pop();
            b.Pop();
            sc.Light(45.2f, 2.15f, 14.6f, 5, "#ffd8a0", night ? 1.6f : 0.6f);
            sc.Solid(44.0f, 12.0f, 46.4f, 14.0f); sc.Solid(46.6f, 12.7f, 47.2f, 13.7f);
            // benches round the fountain, lamps on tile centres, autumn plane trees in planters
            Bench(sc, b, 26.5f, 29.2f, 29.5f, 30.0f); Bench(sc, b, 22.2f, 22.5f, 23.0f, 25.5f); Bench(sc, b, 33.0f, 22.5f, 33.8f, 25.5f);
            float[,] lp = { { 16.5f, 13.5f }, { 25.5f, 13.5f }, { 35.5f, 13.5f }, { 14.5f, 28.5f }, { 22.5f, 35.5f }, { 34.5f, 35.5f }, { 45.5f, 25.5f } };
            for (int i = 0; i < lp.GetLength(0); i++) LampPost(sc, b, lp[i, 0], lp[i, 1], night);
            float[,] tp = { { 45.5f, 34.5f }, { 17.5f, 35.5f }, { 45.5f, 17.5f } };
            for (int i = 0; i < tp.GetLength(0); i++) { b.Tube(tp[i, 0], 0, tp[i, 1], 0.9f, 1.05f, 0.45f, 10, stone, null); Tree(sc, b, tp[i, 0], tp[i, 1], i, snow); sc.Solid(tp[i, 0] - 0.9f, tp[i, 1] - 0.9f, tp[i, 0] + 0.9f, tp[i, 1] + 0.9f); }
            Pot(sc, b, 40.5f, 36.5f, 1.2f, 6); Pot(sc, b, 47.2f, 30.5f, 1.1f, 3); Pot(sc, b, 12.5f, 36.8f, 1.1f, 8);
            if (wet) { Puddle(b, 16.5f, 24.5f, 0.9f, night, 1); Puddle(b, 34f, 18.5f, 1.1f, night, 2); Puddle(b, 21.5f, 31.5f, 0.8f, night, 3); Puddle(b, 40.5f, 32.5f, 1.2f, night, 4); Puddle(b, 25.5f, 16.5f, 0.8f, night, 5); }
            if (snow) for (int i = 0; i < 9; i++) { float x = 12 + Rnd(i, 70) * 34, z = 12 + Rnd(i, 71) * 24; if (Mathf.Abs(x - 28) < 3 && Mathf.Abs(z - 24) < 3) continue; b.Ico(x, 0.02f, z, 0.6f + Rnd(i, 72) * 0.6f, C("#f4f6f8"), new MB.IcoOpt { sub = 1, jit = 0.3f, seed = i + 80, sy = 0.18f }); }

            // ---- Day 7, Panacea Health Day: Veridane's blue stands fill the east side of the square
            if (op.day == 7 && !night)
            {
                Color blue = C("#1f4fbf"), metal = C("#c8ced2"), white = C("#f4f6fa");
                foreach (float sx in new[] { 33.5f, 39.5f })
                {
                    const float sz = 30f;
                    for (int k = 0; k < 4; k++) { float px = sx + (k % 2 == 0 ? -1.2f : 1.2f), pz = sz + (k < 2 ? -0.9f : 0.9f); b.Box(px - 0.04f, 0, pz - 0.04f, px + 0.04f, 2.2f, pz + 0.04f, metal); }
                    b.Cyl(sx, 2.2f, sz, 1.8f, 0.6f, 4, blue, new MB.CylOpt { r2 = 0.05f, a0 = Mathf.PI / 4 });
                    b.Box(sx - 1.27f, 2.0f, sz + 0.93f, sx + 1.27f, 2.22f, sz + 0.97f, white);
                    b.Box(sx - 1.1f, 0, sz + 0.45f, sx + 1.1f, 0.95f, sz + 0.7f, white);
                    b.Sign(V(sx, 0.5f, sz + 0.705f), "s", 2.1f, 0.7f, "healthday");
                    b.Box(sx - 0.25f, 0.95f, sz + 0.5f, sx + 0.1f, 1.2f, sz + 0.65f, C("#2b2f33"));
                    sc.Solid(sx - 1.3f, sz - 1.0f, sx + 1.3f, sz + 1.0f);
                }
                sc.I("stand", "Look at the Panacea stand", V(33.5f, 1.6f, 31.0f), 33, 31, 34, 31, 32, 31);
                sc.labels.Add(new KeyValuePair<string, Vector3>("Panacea Health Day", V(36.5f, 3.6f, 30f)));
            }

            // ---- people
            if (!night)
            {
                sc.actors.Add(Actor("bruna", 14.5f, 20.5f, 0.6f)); sc.Solid(14.2f, 20.2f, 14.8f, 20.8f);
                Inter br = sc.I("bruna", "Talk to Signora Bruna", V(14.5f, 2.35f, 20.5f), 15, 20, 14, 21, 13, 20, 15, 21); br.actor = "bruna";
                sc.actors.Add(new ActorDef { look = "walkA", x = 22, z = 33, wander = true, speed = 1.25f });
                sc.actors.Add(new ActorDef { look = "walkB", x = 38, z = 19, wander = true, speed = 1.25f });
                if (dry)
                {
                    sc.actors.Add(new ActorDef { look = "cafeA", x = 13.0f, z = 21.98f, yaw = 0, state = "sit" });
                    sc.actors.Add(new ActorDef { look = "cafeB", x = 13.0f, z = 26.22f, yaw = Mathf.PI, state = "sit" });
                }
            }
            else sc.actors.Add(new ActorDef { look = "walkC", x = 22, z = 33, wander = true, speed = 1.25f });
            sc.labels.Add(new KeyValuePair<string, Vector3>("Home", V(5, 11.4f, 16.7f))); sc.labels.Add(new KeyValuePair<string, Vector3>("Care home", V(5, 9.0f, 31.5f)));
            sc.labels.Add(new KeyValuePair<string, Vector3>("Clinic", V(19.5f, 10.0f, 5))); sc.labels.Add(new KeyValuePair<string, Vector3>("Pharmacy", V(30, 9.6f, 5))); sc.labels.Add(new KeyValuePair<string, Vector3>("La Voce", V(45.2f, 3.6f, 13.0f)));
            sc.labels.Add(new KeyValuePair<string, Vector3>("Bar Centrale", V(5, 8.6f, 24))); sc.labels.Add(new KeyValuePair<string, Vector3>("Town hall", V(41.5f, 13.4f, 5))); sc.labels.Add(new KeyValuePair<string, Vector3>("Church", V(4.3f, 14.2f, 5)));
            sc.I("door:flat", "Go home", V(10.2f, 2.3f, 16.5f), 10, 16).door = new DoorDef { to = "flat", spawn = new Vector2Int(4, 5), face = new Vector2(-1, 0) };
            sc.I("door:care", "Enter the care home", V(10.2f, 2.3f, 31.5f), 10, 31).door = new DoorDef { to = "care", spawn = new Vector2Int(4, 4), face = new Vector2(-1, 0) };
            sc.I("door:clinic", "Enter the clinic", V(19.5f, 2.5f, 10.2f), 19, 10).door = new DoorDef { to = "clinic", spawn = new Vector2Int(6, 7), face = new Vector2(0, -1) };
            sc.I("door:pharmacy", "Enter the pharmacy", V(30.5f, 2.4f, 10.2f), 30, 10).door = new DoorDef { to = "pharmacy", spawn = new Vector2Int(4, 4), face = new Vector2(0, -1) };
            sc.I("door:bar", "Enter Bar Centrale", V(10.2f, 2.3f, 24f), 10, 24).door = new DoorDef { to = "bar", spawn = new Vector2Int(4, 4), face = new Vector2(0, -1) };
            sc.I("kiosk", "Read today’s La Voce", V(45.2f, 2.0f, 14.2f), 44, 14, 45, 14, 43, 12, 43, 13);
            sc.I("window", "Look at the pharmacy window", V(27.6f, 1.6f, 10.2f), 27, 10, 28, 10);
            sc.I("billboard", "Read the billboard", V(40.8f, 3.0f, 13.8f), 40, 14, 41, 14, 39, 14);
            sc.I("fountain", "Look at the fountain", V(28, 2.4f, 24), 28, 27, 31, 24, 24, 24, 28, 20);
            sc.rain = rain; sc.snow = snow;
            sc.env = SquareEnv(wx, night);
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
            string pane = Pane(op);
            OnFace(b, "s", 5.9f, 1.75f, 0, q => Win(q, 1.3f, 1.1f, new WinOpt { state = pane, frame = "#efe6d4" }));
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
            // bed: the headboard against the east wall, two pillows at the head, the duvet towards the foot
            string duvet = op.upgrades.Contains("quilt") ? "#d9a441" : "#c96f4a";
            b.Box(6.3f, 0, 4.4f, 8.42f, 0.32f, 6.3f, C("#7b5638")); b.Box(6.32f, 0.32f, 4.42f, 8.4f, 0.5f, 6.28f, C("#efe6d8"));
            b.BBox(8.42f, 0, 4.32f, 8.58f, 1.18f, 6.38f, 0.04f, C("#6b4a31")); b.BBox(8.36f, 0.5f, 4.45f, 8.44f, 1.08f, 6.25f, 0.04f, C("#a85a4a"));
            b.BBox(7.72f, 0.5f, 4.56f, 8.32f, 0.68f, 5.3f, 0.06f, C("#f6f1e6")); b.BBox(7.72f, 0.5f, 5.4f, 8.32f, 0.68f, 6.14f, 0.06f, C("#f6f1e6"));
            b.Box(6.3f, 0.5f, 4.4f, 7.66f, 0.6f, 6.32f, C(duvet)); b.Box(7.5f, 0.6f, 4.4f, 7.7f, 0.64f, 6.32f, C("#f6f1e6"));
            b.Box(6.28f, 0.2f, 4.38f, 6.32f, 0.6f, 6.32f, C(duvet)); b.Box(6.3f, 0.2f, 6.28f, 7.66f, 0.6f, 6.33f, C(duvet));
            if (op.upgrades.Contains("quilt")) for (int i = 0; i < 4; i++) for (int k = 0; k < 4; k++) if ((i + k) % 2 == 0) b.Box(6.36f + i * 0.31f, 0.6f, 4.5f + k * 0.44f, 6.62f + i * 0.31f, 0.605f, 4.88f + k * 0.44f, C(k % 2 == 0 ? "#c96f4a" : "#4f7a8a"));
            b.Box(2.2f, 0.002f, 2.4f, 4.8f, 0.012f, 4.4f, C("#8f3f3a")); b.Box(2.4f, 0.012f, 2.6f, 4.6f, 0.016f, 4.2f, C("#a85a4a"));
            // the small comforts bought in the shop
            if (op.upgrades.Contains("plant")) { b.Cyl(5.45f, 1.21f, 0.12f, 0.1f, 0.18f, 8, C("#b86a45"), new MB.CylOpt { r2 = 0.12f }); b.Ico(5.45f, 1.5f, 0.12f, 0.18f, C("#4f8a3a"), new MB.IcoOpt { sub = 1, jit = 0.3f, seed = 12, cols = new[] { C("#4f8a3a"), C("#5f9a48"), C("#3f7432") } }); }
            if (op.upgrades.Contains("lights"))
            {
                for (int i = 0; i < 9; i++)
                {
                    float z = 4.45f + i * 0.23f, y = 1.24f - Mathf.Sin(i / 8f * Mathf.PI) * 0.1f;
                    b.Cyl(8.5f, y, z, 0.025f, 0.05f, 6, C(i % 2 == 0 ? "#ffd27a" : "#ffb0a0"), new MB.CylOpt { mat = M(2.2f, 0) });
                    sc.Glow(8.5f, y + 0.02f, z, 0.28f, "#ffcf8a", night ? 0.6f : 0.25f);
                }
                sc.Light(8.1f, 1.3f, 5.35f, 3.2f, "#ffc98a", night ? 1.1f : 0.4f);
            }
            FlatUpgrades(sc, b, op, night);
            if (op.upgrades.Contains("catbed")) { b.Tube(7.85f, 0.6f, 0.24f, 0.17f, 0.24f, 0.07f, 10, C("#6d8fb0"), null); b.Cyl(7.85f, 0.6f, 0.24f, 0.18f, 0.03f, 10, C("#e9e1d3")); }
            FlatDecor(sc, b, night);
            // lights
            sc.Light(3.7f, 1.55f, 0.45f, 6.5f, "#ffc98a", night ? 2.2f : 1.2f); sc.Light(0.8f, 2.3f, 6.0f, 4.5f, "#ffd9a8", night ? 1.3f : 0.6f); sc.Light(5.35f, 1.1f, 0.6f, 2.2f, "#8ec5ff", 0.6f);
            sc.Glow(3.7f, 1.55f, 0.35f, 0.8f, "#ffcf8a", night ? 0.7f : 0.35f);
            sc.props.Add(new PropDef { kind = "cat", x = 7.85f, y = op.upgrades.Contains("catbed") ? 0.66f : 0.6f, z = 0.24f, yaw = -0.4f });
            sc.Solid(4.4f, 0.05f, 6.3f, 0.95f); sc.Solid(5.05f, 0.55f, 5.6f, 1.0f); sc.Solid(7.1f, 0.05f, 8.6f, 0.42f); sc.Solid(0.02f, 1.6f, 0.37f, 3.2f); sc.Solid(0.05f, 3.4f, 0.65f, 4.8f); sc.Solid(0.05f, 5.1f, 0.85f, 6.9f); sc.Solid(6.3f, 4.32f, 8.58f, 6.38f); sc.Solid(3.55f, 0.15f, 3.85f, 0.45f);
            sc.I("photo", "Look at the photo", V(0.15f, 1.75f, 2.25f), 1, 2, 1, 1, 1, 3);
            sc.I("board", "Look at the cork board", V(2.4f, 2.1f, 0.1f), 2, 1, 3, 1);
            sc.I("laptop", "Use the laptop", V(5.35f, 1.35f, 0.5f), 5, 1, 4, 1, 6, 1);
            sc.I("fibo", "Fibo", V(7.85f, 1.05f, 0.25f), 8, 1, 7, 1);
            sc.I("books", "Read the journals", V(0.35f, 2.1f, 4.1f), 1, 4, 1, 3);
            sc.I("kitchen", "Kitchen", V(0.45f, 1.35f, 6.0f), 1, 5, 1, 6);
            sc.I("bed", "Bed", V(7.2f, 0.95f, 5.35f), 5, 5, 5, 4, 6, 3, 5, 6);
            sc.I("door:out", "Go out to the square", V(4.5f, 0.6f, 6.85f), 4, 6).door = new DoorDef { to = "square", spawn = new Vector2Int(11, 16), face = new Vector2(0, 1) };
            sc.env = night ? Env("#2a3350", "#151b2c", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe9cf", 0.12f, "#ffe2c0", 0.24f, "#5a4636", 0.3f, 0.6f, 0.95f)
                           : Env("#f3e4cd", "#dcc39f", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe9cf", 0.5f, "#ffe2c0", 0.42f, "#5a4636", 0.3f, 0.6f, 0.95f);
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

        /// <summary>Things bought in the evening shop, and thank-you gifts from patients after good days.</summary>
        static void FlatUpgrades(SceneDef sc, MB b, SceneOpts op, bool night)
        {
            HashSet<string> u = op.upgrades;
            if (u.Contains("rug"))
            {
                Vector3[] p = new Vector3[14], q = new Vector3[14];
                for (int i = 0; i < 14; i++) { float a = i / 14f * Mathf.PI * 2f; p[i] = V(7.6f + Mathf.Cos(a) * 0.95f, 0.018f, 2.55f + Mathf.Sin(a) * 0.8f); q[i] = V(7.6f + Mathf.Cos(a) * 0.62f, 0.022f, 2.55f + Mathf.Sin(a) * 0.52f); }
                b.Poly(p, C("#d9b56a")); b.Poly(q, C("#4f7a8a"));
            }
            if (u.Contains("radio"))
            {
                b.BBox(7.18f, 0.6f, 0.1f, 7.62f, 0.86f, 0.36f, 0.03f, C("#8a5a3a")); b.Box(7.22f, 0.64f, 0.36f, 7.44f, 0.82f, 0.37f, C("#e8d7b8"));
                b.Cyl(7.53f, 0.7f, 0.37f, 0.035f, 0.02f, 8, C("#c9a64a")); b.Cyl(7.53f, 0.78f, 0.37f, 0.035f, 0.02f, 8, C("#c9a64a"));
            }
            if (u.Contains("gift_basil")) { b.Cyl(0.4f, 0.9f, 5.32f, 0.1f, 0.16f, 8, C("#b8613f"), new MB.CylOpt { r2 = 0.12f }); b.Ico(0.4f, 1.16f, 5.32f, 0.16f, Color.white, new MB.IcoOpt { sub = 1, jit = 0.3f, seed = 33, cols = new[] { C("#4f8a3a"), C("#6aa84f"), C("#3f7432") } }); }
            if (u.Contains("gift_bread")) { b.Cyl(2.62f, 0.745f, 5.98f, 0.17f, 0.06f, 10, C("#a07a4a"), new MB.CylOpt { r2 = 0.2f }); b.BBox(2.5f, 0.79f, 5.92f, 2.74f, 0.87f, 6.04f, 0.04f, C("#d9a45a")); }
            if (u.Contains("gift_drawing"))
            {
                b.Box(3.0f, 1.25f, 0.025f, 3.36f, 1.71f, 0.03f, C("#fbfaf6"));
                b.Box(3.06f, 1.3f, 0.031f, 3.3f, 1.34f, 0.034f, C("#4f8a3a")); b.Box(3.14f, 1.36f, 0.031f, 3.2f, 1.56f, 0.034f, C("#f4f5f2")); b.Box(3.13f, 1.56f, 0.031f, 3.21f, 1.63f, 0.034f, C("#e8b48a"));
                b.Box(3.21f, 1.42f, 0.031f, 3.3f, 1.55f, 0.034f, C("#c0392b")); b.Cyl(3.31f, 1.62f, 0.032f, 0.03f, 0.003f, 8, C("#e3a33a"));
            }
            if (u.Contains("gift_honey")) { b.Cyl(2.36f, 0.745f, 6.22f, 0.05f, 0.11f, 8, C("#e3a33a"), new MB.CylOpt { mat = M(0.1f, 0.8f) }); b.Cyl(2.36f, 0.855f, 6.22f, 0.052f, 0.02f, 8, C("#c96f4a")); }
            if (u.Contains("gift_flowers"))
            {
                b.Cyl(6.05f, 0.77f, 0.3f, 0.06f, 0.2f, 8, C("#7fb7b2"), new MB.CylOpt { r2 = 0.045f, mat = M(0.05f, 0.9f) });
                string[] fc = { "#e3a33a", "#c96f4a", "#d6334a", "#f6f1e6", "#d9a441" };
                for (int i = 0; i < 5; i++) b.Ico(6.05f + Mathf.Cos(i * 1.3f) * 0.06f, 1.02f + (i % 2) * 0.05f, 0.3f + Mathf.Sin(i * 1.3f) * 0.05f, 0.045f, C(fc[i]), new MB.IcoOpt { seed = 50 + i });
            }
            // Fibo's bowl by the kitchen
            b.Cyl(1.35f, 0, 6.45f, 0.12f, 0.06f, 10, C("#4f7a8a"), new MB.CylOpt { r2 = 0.09f }); b.Cyl(1.35f, 0.04f, 6.45f, 0.08f, 0.02f, 10, C("#8a5a3a"));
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
            b.Box(6.34f, 0.6f, 4.42f, 6.86f, 0.64f, 6.3f, C("#e8d7b8")); for (int k = 0; k < 6; k++) b.Box(6.36f, 0.64f, 4.5f + k * 0.3f, 6.84f, 0.645f, 4.55f + k * 0.3f, C("#d6c29f"));
            b.Push().Tr(7.2f, 0.6f, 4.75f).Ry(0.4f); b.Box(-0.16f, 0, -0.11f, 0.16f, 0.035f, 0.11f, C("#6d5a8a")); b.Box(-0.15f, 0.035f, -0.1f, 0.15f, 0.04f, 0.1f, C("#f4efe2")); b.Pop();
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
            b.Box(5.65f, 0.002f, 6.45f, 7.35f, 0.01f, 8.6f, C("#5f8f8a")); b.Box(5.8f, 0.01f, 6.6f, 7.2f, 0.013f, 8.45f, C("#7aa8a2"));
            for (float z = 6.9f; z < 8.3f; z += 0.6f) b.Box(6.2f, 0.013f, z, 6.8f, 0.016f, z + 0.12f, C("#d9ecea"));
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
            string pane = Pane(op);
            OnFace(b, "s", 7.1f, 1.75f, 0, q => Win(q, 1.4f, 1.1f, new WinOpt { state = pane, frame = "#f3f7f6" }));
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
            // the consulting room is closed off from the waiting room: a wall with a door (x 6.2), and a low wall
            // with a privacy curtain on the side of the square (z 6), so other patients don't see or hear the visit
            Color pw = C("#eef3f1"), pt = C("#4f9a92"), cap = C("#2c2826");
            b.BoxT(6.1f, 0, -0.02f, 6.25f, 2.8f, 4.0f, pw, cap); b.BoxT(6.1f, 0, 5.0f, 6.25f, 2.8f, 6.15f, pw, cap);
            b.Box(6.07f, 0, 0, 6.28f, 0.12f, 4.0f, pt); b.Box(6.07f, 0, 5.0f, 6.28f, 0.12f, 6.15f, pt);
            b.Box(6.07f, 0.98f, 0, 6.28f, 1.05f, 4.0f, C("#f6faf9")); b.Box(6.07f, 0.98f, 5.0f, 6.28f, 1.05f, 6.15f, C("#f6faf9"));
            b.Box(6.05f, 2.25f, 3.96f, 6.3f, 2.8f, 5.04f, pw); b.Box(6.03f, 0, 3.92f, 6.32f, 2.27f, 4.0f, pt); b.Box(6.03f, 0, 5.0f, 6.32f, 2.27f, 5.08f, pt); b.Box(6.03f, 2.22f, 3.92f, 6.32f, 2.3f, 5.08f, pt);
            b.Push().Tr(6.27f, 0, 5.0f).Ry(-1.15f); b.Box(0, 0.02f, -0.035f, 0.94f, 2.18f, 0.0f, C("#d9ecea")); b.Box(0.05f, 1.2f, -0.06f, 0.89f, 2.05f, -0.035f, C("#f2f8f7"), null); b.BoxM(0.78f, 1.0f, -0.07f, 0.86f, 1.06f, 0.035f, C("#c9a64a"), M(0, 0.8f)); b.Pop();
            b.Push().Tr(6.02f, 2.55f, 4.5f).Ry(-Mathf.PI / 2); b.Sign(V(0, 0, 0), "s", 0.9f, 0.22f, "consult"); b.Pop();
            b.BoxT(6.1f, 0, 6.0f, 12f, 1.12f, 6.15f, pw, C("#7b5638")); b.Box(6.1f, 0, 5.98f, 12f, 0.12f, 6.17f, pt); b.Box(6.08f, 1.12f, 5.96f, 12f, 1.16f, 6.19f, C("#7b5638"));
            b.Box(6.25f, 2.2f, 6.04f, 12f, 2.23f, 6.08f, C("#9aa0a6"));
            for (int i = 0; i < 4; i++) { float x0 = 9.75f + i * 0.56f; b.Box(x0, 0.3f, 6.06f, x0 + 0.54f, 2.2f, 6.11f, C(i % 2 == 0 ? "#d9ecea" : "#cfe5e2")); b.Box(x0, 2.17f, 6.04f, x0 + 0.04f, 2.23f, 6.12f, C("#7d8b8d")); }
            b.Cyl(10.9f, 0, 2.7f, 0.15f, 0.4f, 8, C("#7d8b8d"));
            ClinicDecor(sc, b, night);
            // lights
            sc.Light(3.0f, 2.9f, 4.2f, 8.5f, "#eef6ff", 0.55f); sc.Light(9.2f, 2.9f, 4.0f, 8.5f, "#eef6ff", 0.55f); sc.Light(8.38f, 1.1f, 1.85f, 3.2f, "#ffd59a", 1.3f); sc.Light(10.1f, 1.2f, 2.3f, 1.6f, "#9fd4ff", 0.35f);
            sc.Glow(8.38f, 1.08f, 1.82f, 0.5f, "#ffd59a", 0.5f); sc.Glow(10.22f, 1.19f, 2.0f, 0.6f, "#9fd4ff", 0.14f);
            sc.props.Add(new PropDef { kind = "clock", x = 8.1f, y = 2.33f, z = 0.06f });
            sc.Solid(3, 2.6f, 5, 3.2f); sc.Solid(5.35f, 0.2f, 5.85f, 0.7f); sc.Solid(8.0f, 1.6f, 10.6f, 2.5f); sc.Solid(9.05f, 0.68f, 9.55f, 1.2f); sc.Solid(11.3f, 0.3f, 11.95f, 1.9f); sc.Solid(11.0f, 3.6f, 11.9f, 5.6f); sc.Solid(6.1f, -0.02f, 6.25f, 4.0f); sc.Solid(6.1f, 5.0f, 6.25f, 6.15f); sc.Solid(6.1f, 6.0f, 12f, 6.15f); sc.Solid(0.25f, 4.25f, 0.65f, 4.65f); sc.Solid(0.2f, 7.35f, 0.7f, 7.85f); sc.Solid(0.15f, 8.15f, 0.65f, 8.65f); sc.Solid(10.75f, 2.55f, 11.05f, 2.85f);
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
            sc.labels.Add(new KeyValuePair<string, Vector3>("Waiting room", V(0.6f, 2.5f, 3.8f))); sc.labels.Add(new KeyValuePair<string, Vector3>("Consulting room", V(9.3f, 2.9f, 3.0f)));
            sc.I("poster", "Read the poster", V(1.8f, 2.55f, 0.12f), 2, 1, 1, 1);
            sc.I("drawer", "Open the desk drawer", V(8.35f, 0.95f, 2.55f), 7, 2, 8, 3);
            sc.I("chair", "Sit at the desk", V(9.3f, 1.35f, 3.15f), 9, 3, 10, 3, 8, 3, 9, 4);
            sc.I("door:out", "Go out to the square", V(6.5f, 0.6f, 8.85f), 6, 8).door = new DoorDef { to = "square", spawn = Scenes.ClinicDoorSpawn, face = new Vector2(0, 1) };
            sc.desk = new DeskDef { meX = 9.3f, meZ = 3.25f, meYaw = Mathf.PI, ptX = 9.3f, ptZ = 0.83f, approach = new Vector2Int(8, 0), door = new Vector2Int(6, 8) };
            sc.env = night ? Env("#22303a", "#121a22", null, 0, V(0.42f, 0.85f, 0.32f), "#fff6ea", 0.1f, "#e1ecea", 0.25f, "#6f6459", 0.3f, 0.6f, 0.92f)
                           : Env("#e8f0ed", "#c9dcd6", null, 0, V(0.42f, 0.85f, 0.32f), "#fff6ea", 0.48f, "#e1ecea", 0.45f, "#6f6459", 0.3f, 0.6f, 0.92f);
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
            sc.I("door:out", "Go out to the square", V(4.5f, 0.6f, 5.85f), 4, 5).door = new DoorDef { to = "square", spawn = new Vector2Int(30, 11), face = new Vector2(0, 1) };
            sc.env = night ? Env("#22303a", "#121a22", null, 0, V(0.4f, 0.85f, 0.35f), "#f7fff9", 0.1f, "#e6f4ec", 0.25f, "#6f6a5c", 0.3f, 0.6f, 0.92f)
                           : Env("#eaf2ea", "#cfe0d2", null, 0, V(0.4f, 0.85f, 0.35f), "#f7fff9", 0.45f, "#e6f4ec", 0.42f, "#6f6a5c", 0.3f, 0.6f, 0.92f);
            return sc;
        }

        // ---------- Bar Centrale ----------
        // Nadia's bar on the piazza: a standing counter with the espresso machine, the TV, today's La Voce
        // on the counter and a notice board. Town gossip (and now and then a clue) is heard here.
        static SceneDef Bar(SceneOpts op)
        {
            bool night = op.night; SceneDef sc = Base("bar", 1, 9, 6, false, "Bar Centrale", night); MB b = sc.b;
            SlabRoom(b, 9, 6, (x, z) => (x / 2 + z / 2) % 2 == 1 ? "#d8c6a6" : "#c4ad8a", "#6e4a32", "#ead9bb", "#f4ead6", new RoomOpt { door = 4, doorFrame = "#5a3f2a", floorMat = M(0, 0.3f) });
            Color wood = C("#7a4e30"), woodD = C("#4a3426"), zinc = C("#cdd3d4"), brass = C("#c9a64a");
            // back bar: dark panelling, a mirror and two shelves of bottles
            b.Box(0.5f, 0, 0.03f, 5.7f, 2.65f, 0.14f, woodD);
            b.BoxM(0.75f, 1.25f, 0.141f, 5.45f, 2.3f, 0.15f, C("#a9bcc2"), M(0.05f, 0.9f));
            string[] bc = { "#3b6b3a", "#8a2b2b", "#d9a441", "#e9e4d8", "#2b4f7a", "#6a3a5a", "#c96f4a" };
            for (int r = 0; r < 2; r++)
            {
                float y = 1.38f + r * 0.5f;
                b.Box(0.6f, y - 0.03f, 0.14f, 5.6f, y, 0.36f, woodD);
                for (int i = 0; i < 15; i++) { float x = 0.8f + i * 0.32f, h = 0.2f + Rnd(i + r * 20, 41) * 0.1f; b.Cyl(x, y, 0.25f, 0.045f, h, 6, C(bc[(i + r * 3) % bc.Length]), new MB.CylOpt { mat = M(0, 0.7f) }); b.Cyl(x, y + h, 0.25f, 0.018f, 0.07f, 5, C("#2b2b2b")); }
            }
            // the counter: wood front, zinc top, a brass foot rail
            b.Box(0.6f, 0, 1.2f, 5.6f, 1.05f, 1.72f, wood); b.BoxM(0.55f, 1.05f, 1.15f, 5.65f, 1.1f, 1.78f, zinc, M(0, 0.8f));
            for (float x = 0.9f; x < 5.5f; x += 0.6f) b.Box(x, 0.12f, 1.72f, x + 0.3f, 0.92f, 1.74f, C("#8a5a37"));
            b.Box(0.6f, 0.14f, 1.8f, 5.6f, 0.18f, 1.84f, brass);
            // espresso machine with cups on top
            b.BoxM(1.35f, 1.1f, 1.22f, 2.35f, 1.55f, 1.62f, C("#c8ced2"), M(0.05f, 0.9f)); b.Box(1.35f, 1.55f, 1.22f, 2.35f, 1.6f, 1.62f, C("#b03a2e"));
            for (int i = 0; i < 4; i++) b.Cyl(1.5f + i * 0.22f, 1.6f, 1.42f, 0.05f, 0.06f, 8, C("#f6f3ea"));
            b.Cyl(1.6f, 1.25f, 1.66f, 0.035f, 0.1f, 6, C("#2b2b2b")); b.Cyl(2.1f, 1.25f, 1.66f, 0.035f, 0.1f, 6, C("#2b2b2b"));
            // pastry case with cornetti, the till, today's paper
            b.Box(3.55f, 1.1f, 1.22f, 4.65f, 1.16f, 1.68f, C("#efe6d4")); b.BoxM(3.58f, 1.16f, 1.25f, 4.62f, 1.46f, 1.65f, C("#d6e8ec"), M(0.05f, 0.85f));
            for (int i = 0; i < 5; i++) b.Ico(3.75f + i * 0.2f, 1.22f, 1.45f, 0.07f, C("#d9a441"), new MB.IcoOpt { seed = 30 + i, sy = 0.6f });
            b.Box(5.0f, 1.1f, 1.3f, 5.45f, 1.3f, 1.6f, C("#2b2f33")); b.Box(5.05f, 1.3f, 1.32f, 5.4f, 1.42f, 1.4f, C("#3a3f44"));
            b.Box(4.72f, 1.1f, 1.3f, 4.98f, 1.112f, 1.7f, C("#efe9dc")); b.Sign(V(4.85f, 1.113f, 1.5f), "up", 0.24f, 0.3f, "news");
            // the TV on the west wall, the price list and the notice board on the back wall
            b.Box(0.02f, 1.95f, 2.55f, 0.14f, 2.75f, 3.85f, C("#1c1f24"));
            b.Push().Tr(0.145f, 2.35f, 3.2f).Ry(Mathf.PI / 2); b.Sign(V(0, 0, 0), "s", 1.18f, 0.7f, "bartv", M(night ? 0.9f : 0.45f, 0.4f)); b.Pop();
            b.Push().Tr(0.02f, 1.55f, 4.8f).Ry(Mathf.PI / 2); b.Box(-0.38f, -0.48f, 0, 0.38f, 0.48f, 0.03f, C("#5a3f2a")); b.Sign(V(0, 0, 0.035f), "s", 0.66f, 0.82f, "barmenu"); b.Pop();
            b.Box(6.3f, 1.25f, 0.02f, 8.5f, 2.55f, 0.06f, C("#6b4a30")); b.Sign(V(7.4f, 1.9f, 0.065f), "s", 2.1f, 1.26f, "bacheca");
            // two marble tables with bistro chairs
            foreach (float tz in new[] { 2.5f, 4.5f })
            {
                b.Cyl(7.0f, 0, tz, 0.22f, 0.03f, 10, C("#2d3330")); b.Cyl(7.0f, 0.03f, tz, 0.035f, 0.7f, 6, C("#2d3330")); b.Cyl(7.0f, 0.73f, tz, 0.4f, 0.04f, 14, C("#f1ece2"), new MB.CylOpt { mat = M(0, 0.5f) });
                Chair(b, 6.4f, tz, Mathf.PI / 2, "#8a2b2b", "#2d3330"); Chair(b, 7.6f, tz, -Mathf.PI / 2, "#8a2b2b", "#2d3330");
                b.Cyl(6.9f, 0.77f, tz - 0.05f, 0.04f, 0.06f, 8, C("#f6f3ea"));
            }
            // pendant lamps
            foreach (float lx in new[] { 1.8f, 3.9f, 7.0f })
            {
                float lz = lx > 6 ? 3.5f : 1.9f;
                b.Cyl(lx, 2.55f, lz, 0.012f, 0.45f, 4, C("#2b2b2b")); b.Cyl(lx, 2.38f, lz, 0.24f, 0.18f, 10, C("#2f5a4a"), new MB.CylOpt { r2 = 0.06f });
                sc.Glow(lx, 2.35f, lz, 0.6f, "#ffd29a", night ? 0.7f : 0.35f);
            }
            sc.Light(2.6f, 2.5f, 2.0f, 6.5f, "#ffd7a0", night ? 1.3f : 0.9f); sc.Light(7.0f, 2.5f, 3.5f, 6.5f, "#ffd7a0", night ? 1.2f : 0.8f);
            sc.Light(0.6f, 2.3f, 3.2f, 2.5f, "#9fc4ff", 0.5f);
            // Nadia behind the counter, and a regular at the first table
            sc.actors.Add(Actor("nadia", 3.0f, 0.75f, 0));
            sc.actors.Add(new ActorDef { look = "regular", x = 7.6f, z = 2.5f, yaw = -Mathf.PI / 2, state = "sit" });
            sc.Solid(0.0f, 0.0f, 5.7f, 1.85f); sc.Solid(6.05f, 2.05f, 7.95f, 2.95f); sc.Solid(6.05f, 4.05f, 7.95f, 4.95f);
            sc.I("nadia", "Talk to Nadia", V(3.0f, 1.85f, 0.8f), 3, 2, 2, 2, 4, 2).actor = "nadia";
            sc.I("espresso", "Order an espresso (€1)", V(1.85f, 1.75f, 1.42f), 1, 2, 2, 2);
            sc.I("barpaper", "Read La Voce on the counter", V(4.85f, 1.3f, 1.5f), 5, 2, 4, 2);
            sc.I("bartv", "Watch the TV", V(0.25f, 2.35f, 3.2f), 1, 3, 1, 4, 2, 3);
            sc.I("bacheca", "Read the notice board", V(7.4f, 1.9f, 0.2f), 7, 1, 6, 1, 8, 1);
            sc.I("regular", "Talk to Signor Aldo", V(7.6f, 1.45f, 2.5f), 8, 2, 8, 3, 7, 3).actor = "regular";
            sc.I("door:out", "Go out to the square", V(4.5f, 0.6f, 5.85f), 4, 5).door = new DoorDef { to = "square", spawn = new Vector2Int(11, 24), face = new Vector2(1, 0) };
            sc.env = night ? Env("#2e2622", "#18120f", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe2c0", 0.1f, "#ffd9b0", 0.28f, "#4a3326", 0.3f, 0.6f, 0.95f)
                           : Env("#f2e3cc", "#dcc4a2", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe9d0", 0.45f, "#ffe2c4", 0.42f, "#5a4034", 0.3f, 0.6f, 0.95f);
            return sc;
        }

        // ---------- the care home ----------
        static SceneDef Care(SceneOpts op)
        {
            bool night = op.night; SceneDef sc = Base("care", 1, 8, 6, false, "The care home · Nonna’s room", night); MB b = sc.b;
            SlabRoom(b, 8, 6, (x, z) => (x + z) % 2 == 1 ? "#a47c6a" : "#9a7262", "#c99f8f", "#e6cbbd", "#f6ece6", new RoomOpt { door = 4, floorMat = M(0, 0.2f) });
            string pane = Pane(op);
            OnFace(b, "s", 2.7f, 1.6f, 0, q => Win(q, 1.4f, 1.0f, new WinOpt { state = pane, frame = "#f3ece6" }));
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
            // what Elena has brought for Nonna's room (bought in the evening shop)
            HashSet<string> u = op.upgrades;
            if (u.Contains("nonna_flowers"))
            {
                b.Cyl(2.3f, 1.03f, 0.1f, 0.06f, 0.18f, 8, C("#e9e4d8"), new MB.CylOpt { r2 = 0.045f });
                string[] fc = { "#d6334a", "#f6f1e6", "#e3a33a", "#c96f8a" };
                for (int i = 0; i < 4; i++) b.Ico(2.3f + (i - 1.5f) * 0.045f, 1.26f + (i % 2) * 0.05f, 0.1f, 0.05f, C(fc[i]), new MB.IcoOpt { seed = 60 + i });
            }
            if (u.Contains("nonna_radio")) { b.Box(0.02f, 1.25f, 1.1f, 0.3f, 1.29f, 1.9f, C("#7b5638")); b.BBox(0.06f, 1.29f, 1.3f, 0.28f, 1.52f, 1.7f, 0.03f, C("#c96f4a")); b.Box(0.28f, 1.33f, 1.36f, 0.29f, 1.48f, 1.56f, C("#e8d7b8")); }
            if (u.Contains("nonna_album")) { b.Push().Tr(6.6f, 0.62f, 1.9f).Ry(0.3f); b.Box(-0.2f, 0, -0.14f, 0.2f, 0.03f, 0.14f, C("#8a3a32")); b.Box(-0.18f, 0.03f, -0.12f, 0.0f, 0.035f, 0.12f, C("#f4efe2")); b.Box(0.0f, 0.03f, -0.12f, 0.18f, 0.035f, 0.12f, C("#f4efe2")); b.Box(-0.15f, 0.036f, -0.08f, -0.03f, 0.037f, 0.06f, C("#a9cfe0")); b.Box(0.03f, 0.036f, -0.08f, 0.15f, 0.037f, 0.06f, C("#d9a441")); b.Pop(); }
            if (u.Contains("nonna_blanket"))
            {
                string[] pc = { "#c96f4a", "#e3a33a", "#4f7a8a", "#d6334a", "#7d8f68", "#f6f1e6" };
                for (int i = 0; i < 3; i++) for (int k = 0; k < 4; k++) b.Box(1.3f + i * 0.27f, 0.7f, 1.18f + k * 0.16f, 1.56f + i * 0.27f, 0.72f, 1.33f + k * 0.16f, C(pc[(i + k * 2) % pc.Length]));
                for (int k = 0; k < 4; k++) b.Box(1.02f, 0.75f + k * 0.07f, 1.05f, 1.06f, 0.81f + k * 0.07f, 1.95f, C(pc[k % pc.Length]));
            }
            if (u.Contains("nonna_lamp"))
            {
                b.Cyl(0.5f, 0, 0.55f, 0.16f, 0.03f, 10, C("#2b2f2e")); b.Cyl(0.5f, 0.03f, 0.55f, 0.02f, 1.35f, 6, C("#c9a64a"));
                b.Cyl(0.5f, 1.32f, 0.55f, 0.24f, 0.28f, 10, C("#f3e0c0"), new MB.CylOpt { r2 = 0.14f, mat = M(night ? 1.5f : 0.4f, 0) });
                sc.Light(0.6f, 1.4f, 0.7f, 3.5f, "#ffd29a", night ? 1.4f : 0.5f); sc.Glow(0.5f, 1.42f, 0.55f, 0.6f, "#ffd29a", night ? 0.6f : 0.2f);
                sc.Solid(0.32f, 0.37f, 0.68f, 0.73f);
            }
            if (u.Contains("nonna_pillbox"))
            {
                string[] lid = { "#e74c3c", "#f1c40f", "#3498db", "#2ecc71", "#9b59b6", "#e67e22", "#1abc9c" };
                b.Box(4.55f, 0.6f, 0.86f, 5.25f, 0.64f, 0.97f, C("#f4f4f0"));
                for (int i = 0; i < 7; i++) b.Box(4.57f + i * 0.098f, 0.64f, 0.87f, 4.65f + i * 0.098f, 0.65f, 0.96f, C(lid[i]));
            }
            sc.Light(4.68f, 0.95f, 0.5f, 4, "#ffd29a", night ? 1.8f : 0.9f); sc.Light(3.0f, 2.7f, 3.2f, 7, "#ffd7b0", night ? 1.2f : 0.8f);
            sc.Glow(4.68f, 0.93f, 0.5f, 0.55f, "#ffd29a", night ? 0.7f : 0.3f);
            if (night)
            {
                sc.actors.Add(new ActorDef { look = "nonna", x = 1.52f, z = 1.5f, yaw = Mathf.PI / 2, state = "sit", seatY = 0.58f });
                sc.I("nonna", "Sit with Nonna", V(1.7f, 1.45f, 1.5f), 2, 2, 3, 1, 1, 2).actor = "nonna";
            }
            sc.Solid(5.5f, 0.25f, 7.8f, 2.3f); sc.Solid(4.5f, 0.3f, 5.3f, 1.0f); sc.Solid(1.0f, 1.0f, 2.1f, 2.0f); sc.Solid(0.05f, 3.2f, 0.45f, 4.2f);
            sc.I("nightstand", "Look at the nightstand", V(4.9f, 1.0f, 0.65f), 4, 1, 3, 1);
            sc.I("door:out", "Go out to the square", V(4.5f, 0.6f, 5.85f), 4, 5).door = new DoorDef { to = "square", spawn = new Vector2Int(11, 31), face = new Vector2(0, 1) };
            sc.env = night ? Env("#2c2a40", "#17162a", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe9d6", 0.1f, "#ffe0cc", 0.26f, "#5a4034", 0.3f, 0.6f, 0.95f)
                           : Env("#f3e3d8", "#dfc5b4", null, 0, V(0.4f, 0.85f, 0.35f), "#ffe9d6", 0.5f, "#ffe0cc", 0.42f, "#5a4034", 0.3f, 0.6f, 0.95f);
            return sc;
        }
    }
}
