// Second Opinion - third-person follow camera, desk framing, title orbit and slow drift.
using UnityEngine;

namespace SecondOpinion
{
    public enum CamMode { Title, Town, Desk, Drift }

    public class CameraRig
    {
        public Camera cam;
        public CamMode mode = CamMode.Title;
        public float yaw = 0.72f, pOff, zoom = 0.42f, mx, my;
        public Vector3 eye = new Vector3(44, 22, 40), at = new Vector3(18, 1, 14);
        public float fov = 0.78f;
        Vector3? tgt;
        float blend = 1f; bool cut = true;
        Vector3 fromEye, fromAt; float fromFov;
        bool customProj;
        public Rect deskGap;    // the screen rectangle (pixels, origin bottom-left) left free by the desk panels

        public CameraRig(Camera c) { cam = c; }

        public static float Clamp(float v, float a, float b) { return Mathf.Max(a, Mathf.Min(b, v)); }
        static float Ease(float x) { return x < 0.5f ? 4f * x * x * x : 1f - Mathf.Pow(-2f * x + 2f, 3f) / 2f; }

        public Vector2 YawLim(SceneDef sc) { return sc != null && !sc.outdoor ? new Vector2(0.2f, 1.37f) : new Vector2(-0.55f, 2.1f); }

        public void OnEnterScene(SceneDef sc)
        {
            zoom = sc.outdoor ? 0.46f : 0.16f; pOff = 0;
            Vector2 L = YawLim(sc); yaw = Clamp(yaw, L.x, L.y);
            tgt = null; blend = 1f; cut = true;
            if (mode == CamMode.Desk) mode = CamMode.Town;
        }

        public void SetMode(CamMode m)
        {
            if (m == mode) return;
            if (cut) blend = 1f; else { fromEye = eye; fromAt = at; fromFov = fov; blend = 0f; }
            if (m == CamMode.Town && mode == CamMode.Desk) tgt = null;
            if (m == CamMode.Drift) tgt = at;
            mode = m;
        }

        public void Snap() { blend = 1f; tgt = null; cut = true; }

        void Desired(float dt, SceneDef sc, Character me, Vector2 vel, float t, out Vector3 e, out Vector3 a, out float f)
        {
            f = 0.78f;
            if (mode == CamMode.Desk && sc != null && sc.desk != null)
            {
                float x = sc.desk.meX, z = sc.desk.meZ, px = sc.desk.ptX, pz = sc.desk.ptZ;
                float mxx = mx * 0.35f, myy = my * 0.18f;
                e = new Vector3(x - 0.78f + mxx * 0.5f, 1.82f + myy * 0.3f, z + 1.55f);
                a = new Vector3(px + 0.12f + mxx * 0.6f, 1.05f, pz + 0.35f + myy * 0.2f);
                float Hh = Screen.height, rh = Mathf.Max(140f, deskGap.height > 0 ? deskGap.height : Hh);
                f = Mathf.Min(1.7f, 2f * Mathf.Atan(Mathf.Tan(0.3f) * Hh / rh));
                return;
            }
            if (mode == CamMode.Title || sc == null || me == null)
            {
                float yy = 0.75f + Mathf.Sin(t * 0.045f) * 0.75f, d = 40f, p = 0.5f; Vector3 c = new Vector3(18, 1.5f, 14);
                e = c + new Vector3(Mathf.Sin(yy) * Mathf.Cos(p) * d, Mathf.Sin(p) * d, Mathf.Cos(yy) * Mathf.Cos(p) * d); a = c;
                return;
            }
            if (mode == CamMode.Drift)
            {
                yaw += dt * 0.025f; Vector3 c = tgt ?? at; float d = sc.outdoor ? 22f : 10f, p = 0.55f;
                e = c + new Vector3(Mathf.Sin(yaw) * Mathf.Cos(p) * d, Mathf.Sin(p) * d, Mathf.Cos(yaw) * Mathf.Cos(p) * d); a = c;
                return;
            }
            float farD = sc.outdoor ? 18f : Mathf.Max(sc.W, sc.H) * 1.2f + 1.6f, nearD = sc.outdoor ? 4.4f : 3.4f;
            float farP = sc.outdoor ? 0.92f : 1.0f, nearP = sc.outdoor ? 0.24f : 0.34f;
            float asp = Screen.width / Mathf.Max(1f, (float)Screen.height);
            float dist = Mathf.Lerp(farD, nearD, zoom) * (asp < 1 ? Mathf.Pow(1 / asp, 0.55f) : 1f);
            float pitch = Clamp(Mathf.Lerp(farP, nearP, zoom) + pOff, 0.1f, 1.3f);
            float tx = me.x, tz = me.z;
            if (!sc.outdoor) { float k = Mathf.Lerp(0.3f, 0.9f, zoom); tx = Mathf.Lerp(sc.W / 2f, me.x, k); tz = Mathf.Lerp(sc.H / 2f + 0.3f, me.z, k); }
            else { tx += vel.x * 0.3f; tz += vel.y * 0.3f; }
            Vector3 want = new Vector3(tx, 1.0f + zoom * 0.25f, tz);
            if (!tgt.HasValue) tgt = want; else tgt = Vector3.Lerp(tgt.Value, want, 1f - Mathf.Exp(-dt * 5.5f));
            Vector3 cc = tgt.Value;
            e = cc + new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch) * dist, Mathf.Sin(pitch) * dist, Mathf.Cos(yaw) * Mathf.Cos(pitch) * dist);
            a = cc;
        }

        public void Update(float dt, SceneDef sc, Character me, Vector2 vel, float t)
        {
            Vector3 e, a; float f;
            Desired(dt, sc, me, vel, t, out e, out a, out f);
            if (blend < 1f)
            {
                blend = Mathf.Min(1f, blend + dt / 1.5f); float k = Ease(blend);
                eye = Vector3.Lerp(fromEye, e, k); at = Vector3.Lerp(fromAt, a, k); fov = Mathf.Lerp(fromFov, f, k);
            }
            else { eye = e; at = a; fov = f; }
            if (dt > 0.001f) cut = false;
            cam.transform.position = eye;
            Vector3 fwd = at - eye;
            if (fwd.sqrMagnitude > 1e-6f) cam.transform.rotation = Quaternion.LookRotation(fwd, Vector3.up);
            cam.fieldOfView = fov * Mathf.Rad2Deg;
            if (mode == CamMode.Desk && deskGap.width > 0)
            {
                // lens shift: centre the patient in the gap between the desk panels
                float W = Screen.width, H = Screen.height;
                float l = deskGap.xMin, r = W - deskGap.xMax, b = deskGap.yMin, tp = H - deskGap.yMax;
                Matrix4x4 P = Matrix4x4.Perspective(cam.fieldOfView, cam.aspect, cam.nearClipPlane, cam.farClipPlane);
                P[0, 2] = -(l - r) / W;
                P[1, 2] = -(b - tp) / H;
                cam.projectionMatrix = P;
                customProj = true;
            }
            else if (customProj) { cam.ResetProjectionMatrix(); customProj = false; }
        }

        /// <summary>Camera's ground-plane forward and right, for WASD.</summary>
        public void GroundAxes(out Vector2 fwd, out Vector2 right)
        {
            Vector3 f = cam.transform.forward; f.y = 0; if (f.sqrMagnitude < 1e-6f) f = Vector3.forward; f.Normalize();
            Vector3 r = cam.transform.right; r.y = 0; if (r.sqrMagnitude < 1e-6f) r = Vector3.right; r.Normalize();
            fwd = new Vector2(f.x, f.z); right = new Vector2(r.x, r.z);
        }
    }
}
