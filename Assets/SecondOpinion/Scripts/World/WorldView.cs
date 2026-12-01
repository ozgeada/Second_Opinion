// Second Opinion - turns a SceneDef into GameObjects: meshes, signs, lights, halos, rain and people.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SecondOpinion
{
    public class WorldView
    {
        public SceneDef def;
        public Navigation nav;
        public GameObject root;
        public readonly List<Character> actors = new List<Character>();
        public Light sun;
        Transform catBody, catHead, catTail, clockHr, clockMn;
        PropDef cat, clock;
        ParticleSystem rain;
        static Material lowPoly, glowMat, rainMat, skyMat;

        public static Material LowPoly
        {
            get
            {
                if (lowPoly == null)
                {
                    Shader s = Shader.Find("SecondOpinion/LowPoly");
                    if (s == null) { Debug.LogError("Second Opinion: shader SecondOpinion/LowPoly not found (Assets/Resources/Shaders)."); s = Shader.Find("Diffuse"); }
                    lowPoly = new Material(s) { name = "LowPoly" };
                    lowPoly.enableInstancing = false;
                }
                return lowPoly;
            }
        }
        static Material Make(ref Material m, string shader)
        {
            if (m == null) { Shader s = Shader.Find(shader); if (s == null) { Debug.LogError("Missing shader " + shader); s = Shader.Find("Sprites/Default"); } m = new Material(s) { name = shader }; }
            return m;
        }

        public static WorldView Create(SceneDef def, Camera cam)
        {
            WorldView w = new WorldView { def = def, nav = new Navigation(def) };
            w.root = new GameObject("Scene_" + def.name);
            Character.Mat = LowPoly;
            // signs: shapes into their own builder, words as world-space canvases
            MB art = new MB();
            Transform signRoot = new GameObject("Signs").transform; signRoot.SetParent(w.root.transform, false);
            foreach (SignSpot s in def.b.signs)
            {
                float dim = def.outdoor && def.night && s.mat.x < 0.3f ? 0.42f : 1f;
                SignArt.Paint(s, art, signRoot, dim, Game.I != null ? Game.I.NewsHead() : "NEW DOCTOR ARRIVES");
            }
            // static geometry, chunked so lights and culling work per area
            foreach (Mesh m in def.b.BuildChunks(def.name, def.outdoor ? 14f : 6f)) w.AddMesh(m, true);
            if (art.PolyCount > 0) w.AddMesh(art.Build(def.name + "_art"), false);
            // lights
            foreach (LightDef l in def.lights)
            {
                GameObject lg = new GameObject("Light");
                lg.transform.SetParent(w.root.transform, false);
                lg.transform.position = l.p;
                Light li = lg.AddComponent<Light>();
                li.type = LightType.Point; li.range = l.r * 1.1f; li.color = Pal.Hex(l.c); li.intensity = l.i * (def.env != null ? def.env.exp : 1f) * 0.95f;
                li.shadows = LightShadows.None; li.renderMode = LightRenderMode.Auto;
            }
            // the sun or the room's window light
            GameObject sg = new GameObject("Sun");
            sg.transform.SetParent(w.root.transform, false);
            w.sun = sg.AddComponent<Light>();
            w.sun.type = LightType.Directional;
            EnvDef e = def.env;
            sg.transform.rotation = Quaternion.LookRotation(-e.sunDir, Vector3.up);
            w.sun.color = Pal.Hex(e.sunC);
            w.sun.intensity = e.sunK * e.exp * 1.15f;
            w.sun.shadows = LightShadows.Soft;
            w.sun.shadowStrength = Mathf.Clamp01(e.shK + 0.1f);
            w.sun.shadowBias = 0.04f; w.sun.shadowNormalBias = 0.3f;
            // halos
            w.BuildGlows();
            // props
            foreach (PropDef p in def.props)
            {
                if (p.kind == "cat") w.MakeCat(p);
                else if (p.kind == "clock") w.MakeClock(p);
            }
            // people
            foreach (ActorDef a in def.actors) w.Spawn(a);
            // environment
            ApplyEnv(def, cam);
            if (def.rain) w.MakeRain();
            return w;
        }

        void AddMesh(Mesh m, bool shadows)
        {
            GameObject go = new GameObject(m.name);
            go.transform.SetParent(root.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = LowPoly;
            mr.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            mr.receiveShadows = true;
        }

        public Character Spawn(ActorDef a)
        {
            Character c = Character.Make(a.look, a.x, a.z, a.yaw, root.transform);
            c.state = a.state; c.emo = a.emo; c.role = a.role; c.wander = a.wander; c.speed = a.speed; c.seatY = a.seatY; c.temple = a.temple; c.seatK = a.seatK;
            if (a.holdSet) c.hold = string.IsNullOrEmpty(a.hold) ? null : a.hold;
            if (!def.outdoor && c.hold == "umbrella") c.hold = null;
            if (c.wander) c.wait = Random.value * 2f;
            actors.Add(c);
            return c;
        }

        public Character Find(string look, string role = null)
        {
            foreach (Character c in actors) if (c != null && c.id == look && (role == null || c.role == role)) return c;
            return null;
        }

        void BuildGlows()
        {
            if (def.glows.Count == 0) return;
            List<Vector3> v = new List<Vector3>(); List<Color> c = new List<Color>(); List<Vector4> uv = new List<Vector4>(); List<int> t = new List<int>();
            float maxS = 0;
            foreach (GlowDef g in def.glows)
            {
                int b0 = v.Count; Color col = Pal.L(g.c); col.a = g.a;
                Vector2[] cs = { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };
                foreach (Vector2 k in cs) { v.Add(g.p); c.Add(col); uv.Add(new Vector4(k.x, k.y, g.size, 0)); }
                t.Add(b0); t.Add(b0 + 1); t.Add(b0 + 2); t.Add(b0); t.Add(b0 + 2); t.Add(b0 + 3);
                maxS = Mathf.Max(maxS, g.size);
            }
            Mesh m = new Mesh { name = "glows" };
            m.SetVertices(v); m.SetColors(c); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateBounds();
            Bounds bb = m.bounds; bb.Expand(maxS * 2.5f); m.bounds = bb;
            GameObject go = new GameObject("Glows");
            go.transform.SetParent(root.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Make(ref glowMat, "SecondOpinion/Glow");
            mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
        }

        public static Material GlowMaterial { get { return Make(ref glowMat, "SecondOpinion/Glow"); } }

        void MakeCat(PropDef p)
        {
            cat = p;
            string o = "#d98c3a", d = "#b86f28";
            Color oc = Pal.L(o), dc = Pal.L(d);
            MB b = new MB(); b.BBox(-0.13f, 0, -0.2f, 0.13f, 0.17f, 0.2f, 0.06f, oc); b.Box(-0.1f, 0, 0.12f, -0.04f, 0.05f, 0.22f, dc); b.Box(0.04f, 0, 0.12f, 0.1f, 0.05f, 0.22f, dc);
            Mesh body = b.Build("cat_body");
            b = new MB(); b.BBox(-0.09f, -0.07f, -0.07f, 0.09f, 0.08f, 0.08f, 0.035f, oc); b.Tri(new Vector3(-0.085f, 0.07f, -0.02f), new Vector3(-0.03f, 0.07f, -0.02f), new Vector3(-0.06f, 0.15f, -0.01f), dc); b.Tri(new Vector3(0.03f, 0.07f, -0.02f), new Vector3(0.085f, 0.07f, -0.02f), new Vector3(0.06f, 0.15f, -0.01f), dc);
            b.Box(-0.05f, 0.0f, 0.08f, -0.025f, 0.012f, 0.085f, Pal.L("#2a201c")); b.Box(0.025f, 0.0f, 0.08f, 0.05f, 0.012f, 0.085f, Pal.L("#2a201c")); b.Box(-0.012f, -0.03f, 0.08f, 0.012f, -0.015f, 0.088f, Pal.L("#e08a8a"));
            Mesh head = b.Build("cat_head");
            b = new MB(); b.BBox(-0.025f, -0.025f, 0, 0.025f, 0.025f, 0.24f, 0.012f, dc); Mesh tail = b.Build("cat_tail");
            GameObject r = new GameObject("Fibo"); r.transform.SetParent(root.transform, false);
            r.transform.position = new Vector3(p.x, p.y, p.z); r.transform.rotation = Quaternion.Euler(0, p.yaw * Mathf.Rad2Deg, 0);
            catBody = Piece("body", r.transform, body); catHead = Piece("head", r.transform, head); catTail = Piece("tail", r.transform, tail);
            catHead.localPosition = new Vector3(0, 0.17f, 0.2f); catTail.localPosition = new Vector3(0.05f, 0.06f, -0.18f);
        }
        void MakeClock(PropDef p)
        {
            clock = p;
            MB b = new MB(); b.Box(-0.012f, -0.02f, 0, 0.012f, 0.11f, 0.008f, Pal.L("#1b1b1b")); Mesh hr = b.Build("clock_hr");
            b = new MB(); b.Box(-0.008f, -0.02f, 0, 0.008f, 0.16f, 0.008f, Pal.L("#1b1b1b")); Mesh mn = b.Build("clock_mn");
            clockHr = Piece("hr", root.transform, hr); clockMn = Piece("mn", root.transform, mn);
            clockHr.position = new Vector3(p.x, p.y, p.z); clockMn.position = new Vector3(p.x, p.y, p.z + 0.01f);
        }
        Transform Piece(string n, Transform parent, Mesh m)
        {
            GameObject go = new GameObject(n); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = LowPoly; mr.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        /// <summary>Animate Fibo and the clinic clock.</summary>
        public void UpdateProps(float t, int clockMin)
        {
            if (catBody != null)
            {
                catBody.localScale = new Vector3(1, 1 + Mathf.Sin(t * 2.2f) * 0.03f, 1);
                catHead.localRotation = Quaternion.Euler(0, Mathf.Sin(t * 0.5f) * 0.4f * Mathf.Rad2Deg, 0);
                catTail.localRotation = Quaternion.Euler(-0.15f * Mathf.Rad2Deg, (Mathf.PI + 0.6f + Mathf.Sin(t * 1.6f) * 0.5f) * Mathf.Rad2Deg, 0);
            }
            if (clockHr != null)
            {
                float h = (clockMin / 60f % 12f) / 12f * 360f, mi = (clockMin % 60) / 60f * 360f;
                clockHr.rotation = Quaternion.Euler(0, 0, -h); clockMn.rotation = Quaternion.Euler(0, 0, -mi);
            }
        }

        void MakeRain()
        {
            GameObject go = new GameObject("Rain");
            go.transform.SetParent(root.transform, false);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 8f);
            rain = go.AddComponent<ParticleSystem>();
            rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = rain.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = 1.4f;
            main.startSpeed = 15f;
            main.startSize = 0.035f;
            main.maxParticles = 3500;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            Color rc = def.night ? new Color(0.6f, 0.68f, 0.8f, 0.42f) : new Color(0.82f, 0.87f, 0.93f, 0.42f);
            main.startColor = rc;
            ParticleSystem.EmissionModule em = rain.emission; em.rateOverTime = 2000f;
            ParticleSystem.ShapeModule sh = rain.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(34f, 34f, 0.5f);
            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.035f;
            r.lengthScale = 1.5f;
            Material rm = Make(ref rainMat, "SecondOpinion/Rain");
            r.sharedMaterial = rm;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            rain.Play();
        }

        /// <summary>Keep the rain box above whatever the camera looks at.</summary>
        public void FollowRain(Vector3 at)
        {
            if (rain != null) rain.transform.position = new Vector3(at.x, at.y + 11f, at.z);
        }

        public static void ApplyEnv(SceneDef def, Camera cam)
        {
            EnvDef e = def.env;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            Color sky = Pal.Gamma(e.skyC, e.skyK * e.exp), ground = Pal.Gamma(e.groundC, e.groundK * e.exp);
            RenderSettings.ambientSkyColor = sky;
            RenderSettings.ambientEquatorColor = Color.Lerp(sky, ground, 0.5f);
            RenderSettings.ambientGroundColor = ground;
            RenderSettings.fog = def.outdoor && e.fogD > 0;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = e.fogD * 1.6f;
            RenderSettings.fogColor = e.fog;
            Material sm = Make(ref skyMat, "SecondOpinion/SkyGradient");
            sm.SetColor("_Top", e.skyTop); sm.SetColor("_Bottom", e.skyBot); sm.SetColor("_Ground", def.outdoor ? e.fog : e.skyBot);
            RenderSettings.skybox = sm;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.Skybox;
                cam.farClipPlane = def.outdoor ? 420f : 60f;
                cam.nearClipPlane = 0.1f;
            }
            QualitySettings.shadowDistance = def.outdoor ? 45f : 22f;
        }

        public void Destroy()
        {
            if (root != null) Object.Destroy(root);
            actors.Clear();
        }
    }
}
