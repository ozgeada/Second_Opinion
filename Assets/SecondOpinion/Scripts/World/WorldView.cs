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
        Transform catBody, catHead, catTail;
        readonly List<Transform> clockHr = new List<Transform>(), clockMn = new List<Transform>();
        readonly List<PropDef> clocks = new List<PropDef>();
        PropDef cat;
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
            LowPoly.SetFloat("_Rain", Weather.Rain ? 1f : 0f);
            if (def.rain || def.snow) w.MakeRain();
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

        // ---------- Fibo: he naps, wanders the flat, comes to Elena, and sleeps on the bed at night ----------
        Transform catRoot;
        Vector3 catPos, catJumpFrom, catJumpTo; float catYaw, catTimer = 3f, catJumpT, catHappy;
        string catMode = "rest";                       // rest, sleep, walk, jump
        readonly List<Vector2> catPath = new List<Vector2>();
        Vector3? catAfterJump; bool catHigh;           // the spot to reach once he is back on the floor
        Inter catInter; Character catMe;
        static readonly Vector3[] CatSpots = { new Vector3(7.85f, 0.6f, 0.24f), new Vector3(8.45f, 0.53f, 2.5f), new Vector3(6.8f, 0.64f, 5.95f), new Vector3(3.5f, 0.02f, 3.4f), new Vector3(1.6f, 0.02f, 6.2f), new Vector3(5.2f, 0.02f, 3.0f) };
        static readonly Vector3 CatBed = new Vector3(6.75f, 0.64f, 5.85f);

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
            catRoot = r.transform; catPos = new Vector3(p.x, p.y, p.z); catYaw = p.yaw;
            catInter = def.Find("fibo");
            // in the morning he is still asleep on the bed; in the evening he waits on the sideboard
            if (!def.night) { catPos = CatBed; catYaw = 2.2f; catMode = "sleep"; catTimer = 3.5f; }
            else { catMode = "rest"; catTimer = 1.2f; }
        }

        Character Me() { if (catMe == null) foreach (Character c in actors) if (c != null && c.role == "me") catMe = c; return catMe; }

        /// <summary>Fibo walks (and jumps) to a spot; a spot above the floor is reached with a final hop.</summary>
        void CatGo(Vector3 spot)
        {
            float S = def.S; int tx = Mathf.FloorToInt(spot.x / S), tz = Mathf.FloorToInt(spot.z / S);
            List<Vector2Int> goals = new List<Vector2Int>();
            if (spot.y < 0.1f && nav.Walkable(tx, tz, true)) goals.Add(new Vector2Int(tx, tz));
            else for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) if ((dx != 0 || dz != 0) && nav.Walkable(tx + dx, tz + dz, false)) goals.Add(new Vector2Int(tx + dx, tz + dz));
            if (goals.Count == 0) return;
            List<Vector2> p = nav.PathFor(catPos.x, catPos.z, goals);
            if (p == null) return;
            catPath.Clear(); catPath.AddRange(p);
            catHigh = spot.y > 0.1f; catAfterJump = spot;
            if (catPos.y > 0.1f)
            {
                Vector2 first = catPath.Count > 0 ? catPath[0] : new Vector2(spot.x, spot.z);
                if (catPath.Count > 0) catPath.RemoveAt(0);
                CatJump(new Vector3(first.x, 0.02f, first.y)); return;
            }
            catMode = "walk";
        }
        void CatJump(Vector3 to) { catJumpFrom = catPos; catJumpTo = to; catJumpT = 0; catMode = "jump"; catYaw = Mathf.Atan2(to.x - catPos.x, to.z - catPos.z); }

        /// <summary>Elena pets him: he turns to her, purrs and flicks his tail up.</summary>
        public void CatPet()
        {
            if (catRoot == null) return;
            catHappy = 2.5f; if (catMode == "sleep") catMode = "rest"; catTimer = 8f;
            Character me = Me(); if (me != null && catMode != "walk" && catMode != "jump") catYaw = Mathf.Atan2(me.x - catPos.x, me.z - catPos.z);
        }
        /// <summary>Bedtime: he curls up at Elena's feet.</summary>
        public void CatToBed()
        {
            if (catRoot == null) return;
            catPath.Clear(); catAfterJump = null; catPos = new Vector3(6.6f, 0.64f, 5.9f); catYaw = -2.4f; catMode = "sleep"; catTimer = 999f;
        }

        void UpdateCat(float dt, float t)
        {
            if (catRoot == null) return;
            Character me = Me();
            switch (catMode)
            {
                case "walk":
                    if (catPath.Count == 0)
                    {
                        if (catHigh && catAfterJump.HasValue) { Vector3 to = catAfterJump.Value; catAfterJump = null; catHigh = false; CatJump(to); }
                        else { catMode = "rest"; catTimer = 5f + Random.value * 7f; }
                        break;
                    }
                    Vector2 tp = catPath[0], cp = new Vector2(catPos.x, catPos.z), d = tp - cp; float dist = d.magnitude, sp = 0.95f * dt;
                    if (dist <= sp) { catPos.x = tp.x; catPos.z = tp.y; catPath.RemoveAt(0); }
                    else { catPos.x += d.x / dist * sp; catPos.z += d.y / dist * sp; catYaw = Mathf.LerpAngle(catYaw * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 1f - Mathf.Exp(-dt * 10f)) * Mathf.Deg2Rad; }
                    catPos.y = 0.02f;
                    break;
                case "jump":
                    catJumpT += dt / 0.38f; float k = Mathf.Clamp01(catJumpT);
                    catPos = Vector3.Lerp(catJumpFrom, catJumpTo, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.32f;
                    if (k >= 1f)
                    {
                        catPos = catJumpTo;
                        if (catPath.Count > 0) catMode = "walk";
                        else if (catHigh && catAfterJump.HasValue && (catAfterJump.Value - catPos).sqrMagnitude > 0.05f) { Vector3 to = catAfterJump.Value; catAfterJump = null; catHigh = false; CatJump(to); }
                        else { catMode = "rest"; catTimer = 6f + Random.value * 8f; Synth.Sfx("step"); }
                    }
                    break;
                default:
                    catTimer -= dt;
                    if (catTimer <= 0)
                    {
                        if (catMode == "sleep") { catMode = "rest"; catTimer = 1.5f; break; }
                        // now and then he comes to Elena; otherwise he picks another favourite spot
                        if (me != null && Random.value < 0.4f && Vector2.Distance(new Vector2(me.x, me.z), new Vector2(catPos.x, catPos.z)) > 1.3f)
                            CatGo(new Vector3(me.x + Mathf.Sin(me.yaw) * 0.6f, 0.02f, me.z + Mathf.Cos(me.yaw) * 0.6f));
                        else CatGo(CatSpots[Random.Range(0, CatSpots.Length)]);
                        if (catMode == "rest") catTimer = 3f;
                    }
                    else if (catMode == "rest" && me != null && Vector2.Distance(new Vector2(me.x, me.z), new Vector2(catPos.x, catPos.z)) < 1.6f)
                        catYaw = Mathf.LerpAngle(catYaw * Mathf.Rad2Deg, Mathf.Atan2(me.x - catPos.x, me.z - catPos.z) * Mathf.Rad2Deg, 1f - Mathf.Exp(-dt * 2f)) * Mathf.Deg2Rad;
                    break;
            }
            if (catHappy > 0) catHappy -= dt;
            catRoot.position = catPos; catRoot.rotation = Quaternion.Euler(0, catYaw * Mathf.Rad2Deg, 0);
            bool walking = catMode == "walk", sleeping = catMode == "sleep";
            catBody.localPosition = new Vector3(0, walking ? Mathf.Abs(Mathf.Sin(t * 14f)) * 0.015f : 0, 0);
            catBody.localScale = sleeping ? new Vector3(1.15f, 0.75f + Mathf.Sin(t * 1.6f) * 0.03f, 0.8f) : new Vector3(1, 1 + Mathf.Sin(t * 2.2f) * 0.03f, 1);
            catHead.localPosition = sleeping ? new Vector3(0.06f, 0.09f, 0.16f) : new Vector3(0, 0.17f, 0.2f);
            catHead.localRotation = sleeping ? Quaternion.Euler(25f, -35f, 0) : Quaternion.Euler(catHappy > 0 ? -12f : 0, Mathf.Sin(t * 0.5f) * 0.4f * Mathf.Rad2Deg, 0);
            float wag = catHappy > 0 ? 0.35f : 0.5f;
            catTail.localRotation = sleeping ? Quaternion.Euler(-80f, 140f, 0) : Quaternion.Euler((catHappy > 0 ? -1.1f : -0.15f) * Mathf.Rad2Deg, (Mathf.PI + 0.6f + Mathf.Sin(t * (walking ? 4f : 1.6f)) * wag) * Mathf.Rad2Deg, 0);
            // the "Fibo" marker and its reach follow him around the room
            if (catInter != null)
            {
                catInter.at = catPos + Vector3.up * 0.45f;
                float S = def.S; int cx = Mathf.FloorToInt(catPos.x / S), cz = Mathf.FloorToInt(catPos.z / S);
                List<Vector2Int> acc = new List<Vector2Int>();
                if (catPos.y < 0.1f && nav.Walkable(cx, cz, false)) acc.Add(new Vector2Int(cx, cz));
                for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) if ((dx != 0 || dz != 0) && nav.Walkable(cx + dx, cz + dz, false)) acc.Add(new Vector2Int(cx + dx, cz + dz));
                if (acc.Count > 0) { catInter.access.Clear(); catInter.access.AddRange(acc); }
            }
        }
        void MakeClock(PropDef p)
        {
            float k = p.s > 0 ? p.s : 1f;
            MB b = new MB(); b.Box(-0.012f * k, -0.02f * k, 0, 0.012f * k, 0.11f * k, 0.008f, Pal.L("#1b1b1b")); Mesh hr = b.Build("clock_hr");
            b = new MB(); b.Box(-0.008f * k, -0.02f * k, 0, 0.008f * k, 0.16f * k, 0.008f, Pal.L("#1b1b1b")); Mesh mn = b.Build("clock_mn");
            Transform h = Piece("hr", root.transform, hr), m = Piece("mn", root.transform, mn);
            Vector3 fwd = Quaternion.Euler(0, p.yaw * Mathf.Rad2Deg, 0) * Vector3.forward;
            h.position = new Vector3(p.x, p.y, p.z); m.position = new Vector3(p.x, p.y, p.z) + fwd * 0.01f;
            clocks.Add(p); clockHr.Add(h); clockMn.Add(m);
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
            if (catBody != null) UpdateCat(Mathf.Min(Time.deltaTime, 0.05f), t);
            if (clockHr.Count > 0)
            {
                // the faces look along +z (rotated by the prop's yaw); a positive z-rotation turns a hand
                // clockwise for someone looking at the face, so the hands follow the game clock
                float h = (clockMin / 60f % 12f) / 12f * 360f, mi = (clockMin % 60) / 60f * 360f;
                for (int i = 0; i < clockHr.Count; i++)
                {
                    Quaternion face = Quaternion.Euler(0, clocks[i].yaw * Mathf.Rad2Deg, 0);
                    clockHr[i].rotation = face * Quaternion.Euler(0, 0, h); clockMn[i].rotation = face * Quaternion.Euler(0, 0, mi);
                }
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
            bool snow = def.snow && !def.rain;
            main.startLifetime = snow ? 9f : 1.4f;
            main.startSpeed = snow ? 1.6f : 15f;
            main.startSize = snow ? 0.07f : 0.035f;
            main.maxParticles = snow ? 2600 : 3500;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            Color rc = snow ? new Color(1f, 1f, 1f, 0.85f) : def.night ? new Color(0.6f, 0.68f, 0.8f, 0.42f) : new Color(0.82f, 0.87f, 0.93f, 0.42f);
            main.startColor = rc;
            ParticleSystem.EmissionModule em = rain.emission; em.rateOverTime = snow ? 280f : 2000f;
            if (snow)
            {
                // flakes drift sideways a little as they fall
                ParticleSystem.NoiseModule nz = rain.noise; nz.enabled = true; nz.strength = 0.6f; nz.frequency = 0.3f; nz.scrollSpeed = 0.2f;
            }
            ParticleSystem.ShapeModule sh = rain.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(34f, 34f, 0.5f);
            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            if (snow) r.renderMode = ParticleSystemRenderMode.Billboard;
            else { r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.035f; r.lengthScale = 1.5f; }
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
