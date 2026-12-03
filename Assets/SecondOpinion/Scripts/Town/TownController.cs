// Second Opinion - walking Elena around (WASD or click), picking things, the people of Valdrana,
// and the consult-room director that walks patients to the desk and out again.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SecondOpinion
{
    public class TownController
    {
        public WorldView view;
        public SceneDef Scene { get { return view != null ? view.def : null; } }
        public Character me;
        public bool locked, deskActive;
        public Inter near, hover;
        public readonly HashSet<string> used = new HashSet<string>();
        public Func<Inter, bool> extraActive;      // the game can hide interactables
        public Action<Inter> onInteract;
        public Action onMoved;

        readonly CameraRig rig;
        List<Vector2> path = new List<Vector2>();
        Action onArrive;
        Vector2 vel; float push, doorCool;
        bool pathRun;
        Vector2 downPos; bool down, drag;
        float clickMarkT; Vector3 clickMark; GameObject clickGlow, goalGlow; Mesh clickMesh, goalMesh;
        bool movedOnce;

        public TownController(CameraRig r) { rig = r; }

        public bool Active(Inter i) { return !used.Contains(i.id) && (extraActive == null || extraActive(i)); }

        // ---------- scenes ----------
        public void Enter(string name, Vector2Int spawn, SceneOpts opts)
        {
            if (view != null) view.Destroy();
            SceneDef sc = Scenes.Build(name, opts);
            view = WorldView.Create(sc, rig.cam);
            me = Character.Make("elena", 0, 0, 0, view.root.transform);
            me.role = "me";
            view.actors.Add(me);
            me.state = "stand"; me.hold = sc.outdoor && Weather.Rain ? "umbrella" : null; me.visible = true; me.talk = 0;
            me.x = (spawn.x + 0.5f) * sc.S; me.z = (spawn.y + 0.5f) * sc.S;
            Inter d = NearestDoor(me.x, me.z);
            me.yaw = d != null ? Mathf.Atan2(-d.door.face.x, -d.door.face.y) : 0.6f;
            path.Clear(); onArrive = null; vel = Vector2.zero; push = 0; doorCool = 0.6f; near = null; hover = null;
            rig.OnEnterScene(sc); deskActive = false;
            MakeGlows();
        }

        Inter NearestDoor(float x, float z)
        {
            Inter best = null; float bd = 1e9f; SceneDef sc = Scene;
            foreach (Inter i in sc.inter)
            {
                if (i.door == null) continue;
                Vector2Int a = i.access[0];
                float d = Vector2.Distance(new Vector2((a.x + 0.5f) * sc.S, (a.y + 0.5f) * sc.S), new Vector2(x, z));
                if (d < bd) { bd = d; best = i; }
            }
            return bd < sc.S * 1.6f ? best : null;
        }

        void MakeGlows()
        {
            clickGlow = GlowQuad("ClickMark", out clickMesh); goalGlow = GlowQuad("GoalGlow", out goalMesh);
        }
        GameObject GlowQuad(string name, out Mesh m)
        {
            GameObject go = new GameObject(name); go.transform.SetParent(view.root.transform, false);
            m = new Mesh { name = name };
            m.SetVertices(new List<Vector3> { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero });
            m.SetUVs(0, new List<Vector4> { new Vector4(-1, -1, 1, 0), new Vector4(1, -1, 1, 0), new Vector4(1, 1, 1, 0), new Vector4(-1, 1, 1, 0) });
            m.SetColors(new List<Color> { Color.clear, Color.clear, Color.clear, Color.clear });
            m.SetTriangles(new List<int> { 0, 1, 2, 0, 2, 3 }, 0);
            m.bounds = new Bounds(Vector3.zero, Vector3.one * 6f);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            MeshRenderer mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = WorldView.GlowMaterial; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.SetActive(false);
            return go;
        }
        static void SetGlow(GameObject go, Mesh m, Vector3 p, float size, Color c)
        {
            go.SetActive(true); go.transform.position = p;
            m.SetUVs(0, new List<Vector4> { new Vector4(-1, -1, size, 0), new Vector4(1, -1, size, 0), new Vector4(1, 1, size, 0), new Vector4(-1, 1, size, 0) });
            m.SetColors(new List<Color> { c, c, c, c });
        }

        // ---------- navigation ----------
        public bool Go(List<Vector2Int> goals, Action then)
        {
            List<Vector2> p = view.nav.PathFor(me.x, me.z, goals);
            if (p == null) return false;
            path = p; onArrive = then;
            float len = 0; Vector2 prev = new Vector2(me.x, me.z);
            foreach (Vector2 q in p) { len += Vector2.Distance(prev, q); prev = q; }
            pathRun = Scene.outdoor && len > 9f;
            if (p.Count == 0 && then != null) { onArrive = null; then(); }
            return true;
        }
        static float AngLerp(float a, float b, float k) { float d = Mathf.Atan2(Mathf.Sin(b - a), Mathf.Cos(b - a)); return a + d * k; }
        public static void FaceAt(Character c, Vector3 p) { c.yawT = Mathf.Atan2(p.x - c.x, p.z - c.z); }
        public void Use(Inter i)
        {
            if (i == null || locked) return;
            Go(i.access, () => { if (i.door == null) FaceAt(me, i.at); if (onInteract != null) onInteract(i); });
        }
        bool StepTo(Character c, float tx, float tz, float speed, float dt)
        {
            float dx = tx - c.x, dz = tz - c.z, d = Mathf.Sqrt(dx * dx + dz * dz);
            if (d < 1e-4f) return true;
            float s = Mathf.Min(d, speed * dt); c.x += dx / d * s; c.z += dz / d * s;
            c.yaw = AngLerp(c.yaw, Mathf.Atan2(dx, dz), 1f - Mathf.Exp(-dt * 12f));
            return d <= speed * dt + 1e-4f;
        }
        void AnimWalk(Character c, float speed, float dt)
        {
            float stride = c.run ? 2.5f : 1.75f, prev = Mathf.Sin(c.ph);
            c.ph += dt * speed / stride * Mathf.PI * 2f; c.state = "walk";
            if (c == me && Mathf.Sign(Mathf.Sin(c.ph)) != Mathf.Sign(prev)) Synth.Sfx("step");
        }

        // ---------- per frame ----------
        public void Tick(float dt, float t, bool town)
        {
            if (view == null) return;
            if (town && !deskActive) { HandleInput(dt); UpdateMe(dt); }
            UpdateActors(dt, t);
            // glows: goal tile and click mark
            if (clickMarkT > 0) { clickMarkT -= dt; SetGlow(clickGlow, clickMesh, clickMark, 0.9f * clickMarkT + 0.3f, new Color(0.45f, 0.95f, 0.9f, clickMarkT)); }
            else if (clickGlow != null) clickGlow.SetActive(false);
        }

        public void ShowGoalGlow(Inter goal, float t)
        {
            if (goalGlow == null) return;
            if (goal == null || locked || deskActive) { goalGlow.SetActive(false); return; }
            Vector2Int a = goal.access[0]; float S = Scene.S, pulse = 0.55f + Mathf.Sin(t * 3f) * 0.25f;
            SetGlow(goalGlow, goalMesh, new Vector3((a.x + 0.5f) * S, 0.25f, (a.y + 0.5f) * S), S * 0.9f, new Color(1f, 0.55f, 0.15f, pulse));
        }

        void HandleInput(float dt)
        {
            SceneDef sc = Scene;
            Vector2 mouse = InputBridge.Mouse;
            bool overUI = UIKit.PointerOverUI();
            if (InputBridge.MouseDown(0) && !overUI) { down = true; drag = false; downPos = mouse; }
            if (down && InputBridge.MouseHeld(0))
            {
                Vector2 d = mouse - downPos;
                if (!drag && d.magnitude > 7f) drag = true;
                if (drag)
                {
                    Vector2 L = rig.YawLim(sc);
                    float k = 1080f / Mathf.Max(1, Screen.height);
                    rig.yaw = CameraRig.Clamp(rig.yaw + InputMouseDelta.x * 0.0065f * k, L.x, L.y);
                    rig.pOff = CameraRig.Clamp(rig.pOff - InputMouseDelta.y * 0.004f * k, -0.3f, 0.38f);
                }
            }
            if (InputBridge.MouseUp(0) && down) { down = false; if (!drag && !overUI) ClickAt(mouse); }
            lastMouse = mouse;
            float sc2 = InputBridge.Scroll;
            if (Mathf.Abs(sc2) > 0.01f && !overUI) rig.zoom = CameraRig.Clamp(rig.zoom + Mathf.Sign(sc2) * (rig.zoom < 0 || (rig.zoom < 0.01f && sc2 < 0) ? 0.25f : 0.07f), CameraRig.MinZoom(sc), 1);
            // hover
            hover = (!locked && !overUI && !down) ? Pick(mouse) : null;
            if (locked) return;
            if (InputBridge.AnyDown(KeyCode.E, KeyCode.Return, KeyCode.KeypadEnter) && near != null) Use(near);
            if (InputBridge.Down(KeyCode.Q)) { Vector2 L = rig.YawLim(sc); rig.yaw = CameraRig.Clamp(rig.yaw - 0.3f, L.x, L.y); }
            if (InputBridge.Down(KeyCode.R)) { Vector2 L = rig.YawLim(sc); rig.yaw = CameraRig.Clamp(rig.yaw + 0.3f, L.x, L.y); }
            if (InputBridge.Down(KeyCode.C)) rig.zoom = rig.zoom > 0.6f ? (sc.outdoor ? 0.46f : 0.16f) : 0.9f;
            if (InputBridge.Down(KeyCode.V) && sc.outdoor) rig.zoom = rig.zoom < -0.5f ? 0.46f : -1f;   // V: bird's-eye view of the town and back
        }
        Vector2 lastMouse;
        Vector2 InputMouseDelta { get { return InputBridge.Mouse - lastMouse; } }

        Inter Pick(Vector2 m)
        {
            Inter best = null; float bd = 1e9f; float k = Screen.height / 1080f;
            foreach (Inter i in Scene.inter)
            {
                if (!Active(i)) continue;
                Vector3 p = rig.cam.WorldToScreenPoint(i.at);
                if (p.z <= 0) continue;
                float d = Vector2.Distance(new Vector2(p.x, p.y), m), lim = Mathf.Clamp(900f / p.z, 26f, 60f) * k;
                if (d < lim && d < bd) { bd = d; best = i; }
            }
            return best;
        }

        void ClickAt(Vector2 m)
        {
            if (locked) return;
            Inter it = Pick(m); if (it != null) { Use(it); return; }
            Ray r = rig.cam.ScreenPointToRay(m);
            if (r.direction.y >= -1e-4f) return;
            float k = -r.origin.y / r.direction.y; float x = r.origin.x + r.direction.x * k, z = r.origin.z + r.direction.z * k;
            SceneDef sc = Scene; int tx = Mathf.FloorToInt(x / sc.S), tz = Mathf.FloorToInt(z / sc.S);
            if (tx < 0 || tz < 0 || tx >= sc.W || tz >= sc.H) return;
            foreach (Inter i in sc.inter) if (i.door != null && i.access[0].x == tx && i.access[0].y == tz && Active(i)) { Use(i); return; }
            if (view.nav.Blocked(tx, tz))
            {
                List<Vector2Int> nearT = new List<Vector2Int>();
                for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) if (view.nav.Walkable(tx + dx, tz + dz, false)) nearT.Add(new Vector2Int(tx + dx, tz + dz));
                Go(nearT, null);
            }
            else Go(new List<Vector2Int> { new Vector2Int(tx, tz) }, null);
            clickMark = new Vector3((tx + 0.5f) * sc.S, 0.15f, (tz + 0.5f) * sc.S); clickMarkT = 0.9f;
            Moved();
        }

        void Moved() { if (!movedOnce) { movedOnce = true; } if (onMoved != null) onMoved(); }
        public Vector2 Velocity { get { return vel; } }

        void UpdateMe(float dt)
        {
            SceneDef sc = Scene; float S = sc.S; bool outd = sc.outdoor;
            float ix = 0, iz = 0;
            if (!locked)
            {
                float f = (InputBridge.AnyKey(KeyCode.W, KeyCode.UpArrow) ? 1 : 0) - (InputBridge.AnyKey(KeyCode.S, KeyCode.DownArrow) ? 1 : 0);
                float rr = (InputBridge.AnyKey(KeyCode.D, KeyCode.RightArrow) ? 1 : 0) - (InputBridge.AnyKey(KeyCode.A, KeyCode.LeftArrow) ? 1 : 0);
                if (f != 0 || rr != 0)
                {
                    Vector2 fw, rt; rig.GroundAxes(out fw, out rt);
                    Vector2 v = fw * f + rt * rr; v.Normalize(); ix = v.x; iz = v.y;
                }
            }
            if (ix != 0 || iz != 0)
            {
                path.Clear(); onArrive = null;
                bool run = InputBridge.AnyKey(KeyCode.LeftShift, KeyCode.RightShift);
                float sp = (outd ? 2.8f : 2.0f) * (run ? 1.85f : 1f);
                vel = Vector2.Lerp(vel, new Vector2(ix * sp, iz * sp), 1f - Mathf.Exp(-dt * 14f));
                float ox = me.x, oz = me.z;
                float nx = me.x + vel.x * dt; if (!view.nav.Hits(nx, me.z, 0.28f) && !view.nav.OutOfBounds(nx, me.z, 0.25f)) me.x = nx;
                float nz = me.z + vel.y * dt; if (!view.nav.Hits(me.x, nz, 0.28f) && !view.nav.OutOfBounds(me.x, nz, 0.25f)) me.z = nz;
                float moved = Mathf.Sqrt((me.x - ox) * (me.x - ox) + (me.z - oz) * (me.z - oz)) / Mathf.Max(dt, 1e-4f);
                me.yaw = AngLerp(me.yaw, Mathf.Atan2(ix, iz), 1f - Mathf.Exp(-dt * 14f)); me.run = run;
                if (moved > 0.2f) { AnimWalk(me, moved, dt); Moved(); } else me.state = "stand";
                // walking into a door opens it
                Inter pushing = null;
                if (doorCool <= 0)
                    foreach (Inter i in sc.inter)
                    {
                        if (i.door == null || !Active(i)) continue;
                        Vector2Int a = i.access[0];
                        if (Vector2.Distance(new Vector2((a.x + 0.5f) * S, (a.y + 0.5f) * S), new Vector2(me.x, me.z)) < 0.62f * S && ix * i.door.face.x + iz * i.door.face.y > 0.3f) pushing = i;
                    }
                if (pushing != null) { push += dt; if (push > 0.1f) { push = 0; doorCool = 1.2f; if (onInteract != null) onInteract(pushing); } }
                else push = 0;
            }
            else if (path.Count > 0)
            {
                float sp = (outd ? 2.8f : 2.0f) * (pathRun ? 1.85f : 1f); me.run = pathRun;
                Vector2 tp = path[0];
                if (StepTo(me, tp.x, tp.y, sp, dt))
                {
                    path.RemoveAt(0);
                    if (path.Count == 0) { me.state = "stand"; Action f = onArrive; onArrive = null; if (f != null) f(); }
                }
                else AnimWalk(me, sp, dt);
                vel = Vector2.zero;
            }
            else { me.state = "stand"; vel = Vector2.Lerp(vel, Vector2.zero, 0.3f); }
            if (me.yawT.HasValue && me.state == "stand")
            {
                me.yaw = AngLerp(me.yaw, me.yawT.Value, 1f - Mathf.Exp(-dt * 10f));
                if (Mathf.Abs(Mathf.Atan2(Mathf.Sin(me.yawT.Value - me.yaw), Mathf.Cos(me.yawT.Value - me.yaw))) < 0.02f) me.yawT = null;
            }
            else if (me.state != "stand") me.yawT = null;
            if (doorCool > 0) doorCool -= dt;
            // nearest thing within reach
            near = null;
            if (!locked)
            {
                float bd = 1e9f;
                foreach (Inter i in sc.inter)
                {
                    if (!Active(i)) continue;
                    float d = 1e9f;
                    foreach (Vector2Int a in i.access) d = Mathf.Min(d, Vector2.Distance(new Vector2((a.x + 0.5f) * S, (a.y + 0.5f) * S), new Vector2(me.x, me.z)));
                    if (d <= S * 1.08f && d < bd) { bd = d; near = i; }
                }
            }
        }

        void UpdateActors(float dt, float t)
        {
            SceneDef sc = Scene;
            foreach (Character a in view.actors.ToArray())
            {
                if (a == null) continue;
                if (a != me)
                {
                    if (a.wander)
                    {
                        if (a.route != null && a.route.Count > 0)
                        {
                            Vector2 tp = a.route[0];
                            if (StepTo(a, tp.x, tp.y, a.speed, dt)) a.route.RemoveAt(0);
                            AnimWalk(a, a.speed, dt);
                            if (a.route.Count == 0) { a.state = "stand"; a.wait = 1.5f + UnityEngine.Random.value * 3f; }
                        }
                        else if ((a.wait -= dt) <= 0)
                        {
                            for (int tries = 0; tries < 8; tries++)
                            {
                                int gx = 1 + UnityEngine.Random.Range(0, sc.W - 2), gz = 1 + UnityEngine.Random.Range(0, sc.H - 2);
                                if (!view.nav.Walkable(gx, gz, false)) continue;
                                List<Vector2> p = view.nav.PathFor(a.x, a.z, new List<Vector2Int> { new Vector2Int(gx, gz) });
                                if (p != null && p.Count > 0) { a.route = p; break; }
                            }
                            a.wait = 2f;
                        }
                    }
                    if (a.script != null) RunScript(a, dt);
                    if (a.talkTo && me != null) { FaceAt(a, new Vector3(me.x, 0, me.z)); if (Time.time > a.talkToUntil) a.talkTo = false; }
                    if (a.yawT.HasValue && a.state != "walk") a.yaw = AngLerp(a.yaw, a.yawT.Value, 1f - Mathf.Exp(-dt * 6f));
                }
                // at the desk the camera sits behind Elena's eyes: hide her once it is inside her head
                if (a == me) a.visible = rig.mode != CamMode.Desk || Vector3.Distance(rig.cam.transform.position, me.HeadPos()) > 0.7f;
                a.Apply(dt, t);
            }
        }

        void RunScript(Character a, float dt)
        {
            Character.CharScript s = a.script;
            if (s.wait > 0) { s.wait -= dt; return; }
            if (s.pts.Count > 0)
            {
                Vector2 tp = s.pts[0];
                if (StepTo(a, tp.x, tp.y, s.speed, dt)) s.pts.RemoveAt(0); else AnimWalk(a, s.speed, dt);
                if (s.pts.Count == 0) { a.state = "stand"; Action f = s.done; a.script = null; if (f != null) f(); }
            }
            else { Action f = s.done; a.script = null; if (f != null) f(); }
        }

        /// <summary>Someone in the scene says a line: their mouth moves and they turn to Elena.</summary>
        public void Speak(string who)
        {
            if (view == null) return;
            string n = who;
            switch (who) { case "Signora Bruna": n = "bruna"; break; case "Pharmacist": n = "pharm"; break; case "Nonna": n = "nonna"; break; case "Elena": n = "elena"; break; case "Dr. Benassi": n = "benassi"; break; case "Marco Sala": n = "marco"; break; case "Nadia": n = "nadia"; break; case "Signor Aldo": n = "regular"; break; case "Livia": n = "livia"; break; }
            if (n == "elena") { if (me != null) { me.talk = 1.4f; me.gest = 0.6f; } return; }
            foreach (Character a in view.actors) if (a != null && a.id == n) { a.talk = 1.6f; if (!a.Sitting) { a.talkTo = true; a.talkToUntil = Time.time + 4f; } }
        }

        /// <summary>Bedtime in the flat: Elena lies down, head on the pillows (east), feet towards the foot of the bed.</summary>
        public void LieInBed()
        {
            if (me == null) return;
            path.Clear(); onArrive = null; vel = Vector2.zero;
            me.state = "lie"; me.hold = null; me.yawT = null; me.talk = 0;
            me.yaw = -Mathf.PI / 2f;      // head towards +x, where the headboard is
            me.x = 7.95f - 1.55f; me.z = 5.0f; me.lieY = 0.74f;
        }

        // ---------- consult room ----------
        public Character Patient(string look) { if (view == null) return null; foreach (Character a in view.actors) if (a != null && a.id == look && a.role == "patient") return a; return null; }

        public void DeskBegin()
        {
            DeskDef d = Scene.desk;
            me.x = d.meX; me.z = d.meZ; me.yaw = d.meYaw; me.state = "desk"; me.hold = null; me.yawT = null;
            path.Clear(); onArrive = null; deskActive = true; near = null; hover = null;
        }
        public void DeskEnd()
        {
            deskActive = false;
            if (me != null) { me.state = "stand"; me.x = 9.5f; me.z = 4.4f; }
        }

        public void Call(string look, Action arrived)
        {
            Character a = Patient(look); if (a == null) { if (arrived != null) arrived(); return; }
            SceneDef sc = Scene; DeskDef d = sc.desk;
            Vector2 standAt = new Vector2(1.5f, a.z);
            a.state = "stand"; a.hold = a.hold == "phone" ? "phone" : null; a.temple = false; a.emo = "calm";
            List<Vector2> p = view.nav.PathFor(standAt.x, standAt.y, new List<Vector2Int> { d.approach }) ?? new List<Vector2>();
            Character.CharScript s = new Character.CharScript { wait = 0.08f, speed = 3.0f };
            s.pts.Add(standAt); s.pts.AddRange(p); s.pts.Add(new Vector2(d.ptX - 0.55f, d.ptZ + 0.05f)); s.pts.Add(new Vector2(d.ptX, d.ptZ));
            s.done = () => { a.state = "sit"; a.yawT = 0; a.consult = true; if (arrived != null) arrived(); };
            a.script = s;
            used.Add("pt_" + look);
        }
        /// <summary>Puts a called patient straight into the consult chair (if the walk took too long).</summary>
        public void SnapSeat(string look)
        {
            Character a = Patient(look); if (a == null || a.consult) return;
            DeskDef d = Scene.desk;
            a.script = null; a.x = d.ptX; a.z = d.ptZ; a.yaw = 0; a.yawT = 0; a.state = "sit"; a.consult = true;
        }
        public void Emote(string look, string emo)
        {
            Character a = Patient(look); if (a == null || !A.Has(emo)) return;
            a.emo = emo; if (a.hold == "phone" && emo != "calm") a.hold = null;
        }
        public void SpeakPatient(string look) { Character a = Patient(look); if (a != null) a.talk = 1.5f; }
        public void SpeakElena() { if (me != null) { me.talk = 1.5f; me.gest = 0.9f; } }
        public void Gesture() { if (me != null) me.gest = 1.4f; }
        public void Dismiss(string look, bool angry)
        {
            Character a = Patient(look); if (a == null) return;
            a.consult = false; a.state = "stand"; if (angry) a.emo = "annoyed";
            WalkOut(a, angry);
        }
        public void WalkOut(Character a, bool fast)
        {
            SceneDef sc = Scene; DeskDef d = sc.desk;
            Vector2 from = new Vector2(d.ptX - 0.6f, d.ptZ + 0.05f);
            List<Vector2> p = view.nav.PathFor(from.x, from.y, new List<Vector2Int> { d.door }) ?? new List<Vector2>();
            Character.CharScript s = new Character.CharScript { wait = fast ? 0.1f : 0.25f, speed = fast ? 3.2f : 2.6f };
            s.pts.Add(from); s.pts.AddRange(p); s.pts.Add(new Vector2((d.door.x + 0.5f) * sc.S, (d.door.y + 1.2f) * sc.S));
            s.done = () => { a.visible = false; view.actors.Remove(a); UnityEngine.Object.Destroy(a.gameObject); };
            a.script = s;
        }
        /// <summary>A visitor walks in from the door to the patient's side of the desk.</summary>
        /// <summary>A patient who was not in the waiting room (Nonna on Day 7): comes in through the door and sits down.</summary>
        public void Arrive(string look, Action arrived)
        {
            SceneDef sc = Scene; DeskDef d = sc.desk;
            Character a = view.Spawn(new ActorDef { look = look, x = (d.door.x + 0.5f) * sc.S, z = (d.door.y + 1.1f) * sc.S, yaw = Mathf.PI, role = "patient" });
            a.hold = null;
            List<Vector2> p = view.nav.PathFor(a.x, (d.door.y + 0.5f) * sc.S, new List<Vector2Int> { d.approach }) ?? new List<Vector2>();
            Character.CharScript s = new Character.CharScript { wait = 0.15f, speed = 2.0f };
            s.pts.Add(new Vector2(a.x, (d.door.y + 0.5f) * sc.S)); s.pts.AddRange(p); s.pts.Add(new Vector2(d.ptX - 0.55f, d.ptZ + 0.05f)); s.pts.Add(new Vector2(d.ptX, d.ptZ));
            s.done = () => { a.state = "sit"; a.yawT = 0; a.consult = true; if (arrived != null) arrived(); };
            a.script = s;
            used.Add("pt_" + look);
        }

        public Character Visitor(string look, Action arrived)
        {
            SceneDef sc = Scene; DeskDef d = sc.desk;
            Character a = view.Spawn(new ActorDef { look = look, x = (d.door.x + 0.5f) * sc.S, z = (d.door.y + 1.1f) * sc.S, yaw = Mathf.PI, role = "patient" });
            a.hold = null;
            List<Vector2> p = view.nav.PathFor(a.x, (d.door.y + 0.5f) * sc.S, new List<Vector2Int> { d.approach }) ?? new List<Vector2>();
            Character.CharScript s = new Character.CharScript { wait = 0.2f, speed = 1.7f };
            s.pts.Add(new Vector2(a.x, (d.door.y + 0.5f) * sc.S)); s.pts.AddRange(p); s.pts.Add(new Vector2(d.ptX - 0.3f, d.ptZ - 0.15f));
            s.done = () => { a.yawT = 0; if (arrived != null) arrived(); };
            a.script = s;
            return a;
        }
    }
}
