// Second Opinion - low-poly mesh builder (port of the web demo's MeshBuilder).
// Every shape is made of flat polygons with one colour each. Colours are linear.
// Polygons are emitted on both sides, so walls and signs look right from anywhere.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SecondOpinion
{
    public static class Pal
    {
        static readonly Dictionary<string, Color> cache = new Dictionary<string, Color>();

        /// <summary>sRGB colour from "#rrggbb".</summary>
        public static Color Hex(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return Color.white;
            Color c;
            if (cache.TryGetValue(hex, out c)) return c;
            if (!ColorUtility.TryParseHtmlString(hex, out c)) c = Color.magenta;
            cache[hex] = c;
            return c;
        }
        /// <summary>Linear colour from "#rrggbb" (what the mesh builder expects).</summary>
        public static Color L(string hex) { return Hex(hex).linear; }
        /// <summary>Linear colour multiplied by f (the web demo's mulC).</summary>
        public static Color Mul(string hex, float f) { Color c = L(hex); return new Color(c.r * f, c.g * f, c.b * f, 1f); }
        public static Color Mul(Color c, float f) { return new Color(c.r * f, c.g * f, c.b * f, 1f); }
        public static Color Mix(Color a, Color b, float t) { return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, 1f); }
        /// <summary>Linear colour scaled by f, returned in gamma space (for lights and ambient).</summary>
        public static Color Gamma(string hex, float f) { Color c = L(hex); return new Color(c.r * f, c.g * f, c.b * f, 1f).gamma; }
    }

    /// <summary>A sign or picture recorded while building: the view turns it into text and shapes.</summary>
    public class SignSpot
    {
        public string art;          // name of the painting (clinica, poster, photo...)
        public Vector3 center, normal, up, right;
        public float w, h;
        public Vector2 mat;
    }

    public class MB
    {
        struct PolyRec { public int start, count; public Vector3 centroid; }

        readonly List<Vector3> pos = new List<Vector3>();
        readonly List<Vector3> nor = new List<Vector3>();
        readonly List<Color> col = new List<Color>();
        readonly List<Vector2> mat = new List<Vector2>();
        readonly List<PolyRec> polys = new List<PolyRec>();
        public readonly List<SignSpot> signs = new List<SignSpot>();

        Matrix4x4 T = Matrix4x4.identity;
        readonly Stack<Matrix4x4> st = new Stack<Matrix4x4>();
        static readonly Vector2 Zero2 = Vector2.zero;

        public int PolyCount { get { return polys.Count; } }

        public MB Push() { st.Push(T); return this; }
        public MB Pop() { T = st.Count > 0 ? st.Pop() : Matrix4x4.identity; return this; }
        public MB Tf(Matrix4x4 m) { T = T * m; return this; }
        public MB Tr(float x, float y, float z) { return Tf(Matrix4x4.Translate(new Vector3(x, y, z))); }
        public MB Ry(float a) { return Tf(Matrix4x4.Rotate(Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f))); }
        public MB Rx(float a) { return Tf(Matrix4x4.Rotate(Quaternion.Euler(a * Mathf.Rad2Deg, 0f, 0f))); }
        public MB Rz(float a) { return Tf(Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg))); }
        public Vector3 P(Vector3 p) { return T.MultiplyPoint3x4(p); }
        public Vector3 Dir(Vector3 d) { return T.MultiplyVector(d); }

        public static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }

        // ---------- polygons ----------
        public MB Poly(Vector3[] pts, Color c) { return Poly(pts, c, Zero2, null); }
        public MB Poly(Vector3[] pts, Color c, Vector2 m) { return Poly(pts, c, m, null); }
        /// <summary>Convex polygon; cols (optional) gives one colour per corner for gradients.</summary>
        public MB Poly(Vector3[] pts, Color c, Vector2 m, Color[] cols)
        {
            int n = pts.Length;
            if (n < 3) return this;
            Vector3[] P3 = new Vector3[n];
            for (int i = 0; i < n; i++) P3[i] = P(pts[i]);
            Vector3 nn = Vector3.Cross(P3[1] - P3[0], P3[2] - P3[0]);
            if (nn.sqrMagnitude < 1e-14f && n > 3) nn = Vector3.Cross(P3[2] - P3[0], P3[3] - P3[0]);
            nn = nn.sqrMagnitude > 0 ? nn.normalized : Vector3.up;
            PolyRec r = new PolyRec { start = pos.Count, count = n };
            Vector3 cen = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                pos.Add(P3[i]); nor.Add(nn); col.Add(cols != null ? cols[i] : c); mat.Add(m);
                cen += P3[i];
            }
            r.centroid = cen / n;
            polys.Add(r);
            return this;
        }
        public MB Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color k) { return Poly(new[] { a, b, c, d }, k, Zero2, null); }
        public MB Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color k, Vector2 m) { return Poly(new[] { a, b, c, d }, k, m, null); }
        public MB Tri(Vector3 a, Vector3 b, Vector3 c, Color k) { return Poly(new[] { a, b, c }, k, Zero2, null); }

        // ---------- boxes ----------
        public class BoxOpt { public Color? top, side, front; public Vector2 mat; public bool bot; public string no = ""; }
        public MB Box(float x0, float y0, float z0, float x1, float y1, float z1, Color c) { return Box(x0, y0, z0, x1, y1, z1, c, null); }
        public MB Box(float x0, float y0, float z0, float x1, float y1, float z1, Color c, BoxOpt o)
        {
            Color tc = o != null && o.top.HasValue ? o.top.Value : c;
            Color sc = o != null && o.side.HasValue ? o.side.Value : c;
            Color fc = o != null && o.front.HasValue ? o.front.Value : sc;
            Vector2 m = o != null ? o.mat : Zero2;
            string no = o != null && o.no != null ? o.no : "";
            if (no.IndexOf('t') < 0) Quad(V(x0, y1, z0), V(x0, y1, z1), V(x1, y1, z1), V(x1, y1, z0), tc, m);
            if (o != null && o.bot) Quad(V(x0, y0, z0), V(x1, y0, z0), V(x1, y0, z1), V(x0, y0, z1), sc, m);
            if (no.IndexOf('s') < 0) Quad(V(x0, y0, z1), V(x1, y0, z1), V(x1, y1, z1), V(x0, y1, z1), fc, m);
            if (no.IndexOf('n') < 0) Quad(V(x1, y0, z0), V(x0, y0, z0), V(x0, y1, z0), V(x1, y1, z0), sc, m);
            if (no.IndexOf('w') < 0) Quad(V(x0, y0, z0), V(x0, y0, z1), V(x0, y1, z1), V(x0, y1, z0), sc, m);
            if (no.IndexOf('e') < 0) Quad(V(x1, y0, z1), V(x1, y0, z0), V(x1, y1, z0), V(x1, y1, z1), sc, m);
            return this;
        }
        public MB BoxM(float x0, float y0, float z0, float x1, float y1, float z1, Color c, Vector2 m)
        {
            return Box(x0, y0, z0, x1, y1, z1, c, new BoxOpt { mat = m });
        }
        public MB BoxT(float x0, float y0, float z0, float x1, float y1, float z1, Color c, Color top)
        {
            return Box(x0, y0, z0, x1, y1, z1, c, new BoxOpt { top = top });
        }

        /// <summary>Box with chamfered edges: rounder shapes for heads, cushions, hair.</summary>
        public MB BBox(float x0, float y0, float z0, float x1, float y1, float z1, float b, Color c) { return BBox(x0, y0, z0, x1, y1, z1, b, c, Zero2); }
        public MB BBox(float x0, float y0, float z0, float x1, float y1, float z1, float b, Color c, Vector2 m)
        {
            float[] X = { x0, x0 + b, x1 - b, x1 }, Y = { y0, y0 + b, y1 - b, y1 }, Z = { z0, z0 + b, z1 - b, z1 };
            System.Func<int, int, int, Vector3> p = (i, j, k) => new Vector3(X[i], Y[j], Z[k]);
            Quad(p(1, 3, 1), p(1, 3, 2), p(2, 3, 2), p(2, 3, 1), c, m);
            Quad(p(1, 0, 1), p(2, 0, 1), p(2, 0, 2), p(1, 0, 2), c, m);
            Quad(p(1, 1, 3), p(2, 1, 3), p(2, 2, 3), p(1, 2, 3), c, m);
            Quad(p(2, 1, 0), p(1, 1, 0), p(1, 2, 0), p(2, 2, 0), c, m);
            Quad(p(3, 1, 2), p(3, 1, 1), p(3, 2, 1), p(3, 2, 2), c, m);
            Quad(p(0, 1, 1), p(0, 1, 2), p(0, 2, 2), p(0, 2, 1), c, m);
            Quad(p(1, 3, 2), p(1, 2, 3), p(2, 2, 3), p(2, 3, 2), c, m);
            Quad(p(2, 3, 1), p(2, 2, 0), p(1, 2, 0), p(1, 3, 1), c, m);
            Quad(p(2, 3, 2), p(3, 2, 2), p(3, 2, 1), p(2, 3, 1), c, m);
            Quad(p(1, 3, 1), p(0, 2, 1), p(0, 2, 2), p(1, 3, 2), c, m);
            Quad(p(1, 0, 2), p(2, 0, 2), p(2, 1, 3), p(1, 1, 3), c, m);
            Quad(p(2, 0, 1), p(1, 0, 1), p(1, 1, 0), p(2, 1, 0), c, m);
            Quad(p(2, 0, 2), p(2, 0, 1), p(3, 1, 1), p(3, 1, 2), c, m);
            Quad(p(1, 0, 1), p(1, 0, 2), p(0, 1, 2), p(0, 1, 1), c, m);
            Quad(p(2, 1, 3), p(3, 1, 2), p(3, 2, 2), p(2, 2, 3), c, m);
            Quad(p(0, 1, 2), p(1, 1, 3), p(1, 2, 3), p(0, 2, 2), c, m);
            Quad(p(3, 1, 1), p(2, 1, 0), p(2, 2, 0), p(3, 2, 1), c, m);
            Quad(p(1, 1, 0), p(0, 1, 1), p(0, 2, 1), p(1, 2, 0), c, m);
            int[] ends = { 0, 3 };
            foreach (int i in ends) foreach (int j in ends) foreach (int k in ends)
                    {
                        int ii = i != 0 ? 2 : 1, jj = j != 0 ? 2 : 1, kk = k != 0 ? 2 : 1;
                        Poly(new[] { p(i, jj, kk), p(ii, j, kk), p(ii, jj, k) }, c, m);
                    }
            return this;
        }

        // ---------- round things ----------
        public class CylOpt { public float? r2; public Color? top, side; public Vector2 mat; public float a0; public bool noTop, bot; }
        public MB Cyl(float x, float y0, float z, float r, float h, int seg, Color c) { return Cyl(x, y0, z, r, h, seg, c, null); }
        public MB Cyl(float x, float y0, float z, float r, float h, int seg, Color c, CylOpt o)
        {
            float r2 = o != null && o.r2.HasValue ? o.r2.Value : r;
            Vector2 m = o != null ? o.mat : Zero2;
            float a0 = o != null ? o.a0 : 0f;
            Color sc = o != null && o.side.HasValue ? o.side.Value : c;
            Vector3[] top = new Vector3[seg], bot = new Vector3[seg];
            for (int i = 0; i < seg; i++)
            {
                float a = a0 + (float)i / seg * Mathf.PI * 2f;
                top[i] = V(x + Mathf.Cos(a) * r2, y0 + h, z + Mathf.Sin(a) * r2);
                bot[i] = V(x + Mathf.Cos(a) * r, y0, z + Mathf.Sin(a) * r);
            }
            for (int i = 0; i < seg; i++)
            {
                int j = (i + 1) % seg;
                if (r2 > 0.0001f) Quad(bot[i], top[i], top[j], bot[j], sc, m);
                else Tri(bot[i], V(x, y0 + h, z), bot[j], sc);
            }
            if (r2 > 0.0001f && !(o != null && o.noTop))
            {
                Vector3[] rv = new Vector3[seg];
                for (int i = 0; i < seg; i++) rv[i] = top[seg - 1 - i];
                Poly(rv, o != null && o.top.HasValue ? o.top.Value : c, m);
            }
            if (o != null && o.bot) Poly(bot, c, m);
            return this;
        }
        public MB CylM(float x, float y0, float z, float r, float h, int seg, Color c, Vector2 m) { return Cyl(x, y0, z, r, h, seg, c, new CylOpt { mat = m }); }
        public MB Cone(float x, float y0, float z, float r, float h, int seg, Color c, float r2) { return Cyl(x, y0, z, r, h, seg, c, new CylOpt { r2 = r2 }); }

        public class TubeOpt { public Color? side, inner, top; public Vector2 mat; public float a0; }
        public MB Tube(float x, float y0, float z, float r0, float r1, float h, int seg, Color c, TubeOpt o)
        {
            Color sc = o != null && o.side.HasValue ? o.side.Value : c, ic = o != null && o.inner.HasValue ? o.inner.Value : c, tc = o != null && o.top.HasValue ? o.top.Value : c;
            Vector2 m = o != null ? o.mat : Zero2; float a0 = o != null ? o.a0 : 0f;
            System.Func<float, float, float, Vector3> PP = (rr, a, y) => V(x + Mathf.Cos(a) * rr, y, z + Mathf.Sin(a) * rr);
            for (int i = 0; i < seg; i++)
            {
                float a = a0 + (float)i / seg * Mathf.PI * 2f, b = a0 + (float)(i + 1) / seg * Mathf.PI * 2f;
                Quad(PP(r1, a, y0), PP(r1, a, y0 + h), PP(r1, b, y0 + h), PP(r1, b, y0), sc, m);
                Quad(PP(r0, b, y0), PP(r0, b, y0 + h), PP(r0, a, y0 + h), PP(r0, a, y0), ic, m);
                Quad(PP(r0, a, y0 + h), PP(r0, b, y0 + h), PP(r1, b, y0 + h), PP(r1, a, y0 + h), tc, m);
            }
            return this;
        }

        public class IcoOpt { public int sub; public float jit, sy = 1f; public int seed = 1; public Color[] cols; public Vector2 mat; }
        static float Rnd(int i, int seed) { double s = System.Math.Sin(i * 127.1 + seed * 311.7) * 43758.5453; s -= System.Math.Floor(s); return Mathf.Clamp((float)s, 0f, 0.9999f); }
        /// <summary>Low-poly blob: icosahedron with optional subdivision and jitter.</summary>
        public MB Ico(float x, float y, float z, float r, Color c, IcoOpt o)
        {
            if (o == null) o = new IcoOpt();
            float t = (1f + Mathf.Sqrt(5f)) / 2f;
            List<Vector3> Vs = new List<Vector3> {
                V(-1, t, 0), V(1, t, 0), V(-1, -t, 0), V(1, -t, 0), V(0, -1, t), V(0, 1, t),
                V(0, -1, -t), V(0, 1, -t), V(t, 0, -1), V(t, 0, 1), V(-t, 0, -1), V(-t, 0, 1) };
            for (int i = 0; i < Vs.Count; i++) Vs[i] = Vs[i].normalized;
            List<int[]> F = new List<int[]> {
                new[]{0,11,5}, new[]{0,5,1}, new[]{0,1,7}, new[]{0,7,10}, new[]{0,10,11}, new[]{1,5,9}, new[]{5,11,4}, new[]{11,10,2}, new[]{10,7,6}, new[]{7,1,8},
                new[]{3,9,4}, new[]{3,4,2}, new[]{3,2,6}, new[]{3,6,8}, new[]{3,8,9}, new[]{4,9,5}, new[]{2,4,11}, new[]{6,2,10}, new[]{8,6,7}, new[]{9,8,1} };
            for (int s = 0; s < o.sub; s++)
            {
                Dictionary<long, int> mid = new Dictionary<long, int>();
                List<int[]> NF = new List<int[]>();
                System.Func<int, int, int> md = (a, b) =>
                {
                    long k = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                    int idx;
                    if (mid.TryGetValue(k, out idx)) return idx;
                    Vs.Add(((Vs[a] + Vs[b]) * 0.5f).normalized);
                    mid[k] = Vs.Count - 1;
                    return Vs.Count - 1;
                };
                foreach (int[] f in F)
                {
                    int ab = md(f[0], f[1]), bc = md(f[1], f[2]), ca = md(f[2], f[0]);
                    NF.Add(new[] { f[0], ab, ca }); NF.Add(new[] { f[1], bc, ab }); NF.Add(new[] { f[2], ca, bc }); NF.Add(new[] { ab, bc, ca });
                }
                F = NF;
            }
            Vector3[] Pts = new Vector3[Vs.Count];
            for (int i = 0; i < Vs.Count; i++)
            {
                float k = 1f + (Rnd(i, o.seed) - 0.5f) * o.jit;
                Pts[i] = V(x + Vs[i].x * r * k, y + Vs[i].y * r * o.sy * k, z + Vs[i].z * r * k);
            }
            for (int i = 0; i < F.Count; i++)
            {
                Color cc = o.cols != null ? o.cols[i % o.cols.Length] : c;
                Poly(new[] { Pts[F[i][0]], Pts[F[i][1]], Pts[F[i][2]] }, cc, o.mat);
            }
            return this;
        }
        public MB Ico(float x, float y, float z, float r, Color c) { return Ico(x, y, z, r, c, null); }

        /// <summary>Gable roof over [x0,x1]x[z0,z1]; ridge along x (axisX) or z.</summary>
        public MB Gable(float x0, float z0, float x1, float z1, float y0, float h, Color c, bool axisX, float ov, Color side)
        {
            x0 -= ov; z0 -= ov; x1 += ov; z1 += ov;
            if (axisX)
            {
                float zm = (z0 + z1) / 2f;
                Quad(V(x0, y0, z1), V(x1, y0, z1), V(x1, y0 + h, zm), V(x0, y0 + h, zm), c);
                Quad(V(x1, y0, z0), V(x0, y0, z0), V(x0, y0 + h, zm), V(x1, y0 + h, zm), c);
                Tri(V(x0, y0, z0), V(x0, y0, z1), V(x0, y0 + h, zm), side);
                Tri(V(x1, y0, z1), V(x1, y0, z0), V(x1, y0 + h, zm), side);
            }
            else
            {
                float xm = (x0 + x1) / 2f;
                Quad(V(x1, y0, z1), V(x1, y0, z0), V(xm, y0 + h, z0), V(xm, y0 + h, z1), c);
                Quad(V(x0, y0, z0), V(x0, y0, z1), V(xm, y0 + h, z1), V(xm, y0 + h, z0), c);
                Tri(V(x0, y0, z1), V(x1, y0, z1), V(xm, y0 + h, z1), side);
                Tri(V(x1, y0, z0), V(x0, y0, z0), V(xm, y0 + h, z0), side);
            }
            return this;
        }

        /// <summary>
        /// A sign or picture facing direction f ("n","s","e","w","up"), centred at c.
        /// The backing panel is drawn in the art's base colour; the view adds texts and shapes.
        /// </summary>
        public MB Sign(Vector3 c, string f, float w, float h, string art) { return Sign(c, f, w, h, art, Zero2); }
        public MB Sign(Vector3 c, string f, float w, float h, string art, Vector2 m)
        {
            float x = c.x, y = c.y, z = c.z, hw = w / 2f, hh = h / 2f;
            Vector3[] Pq;
            if (f == "s") Pq = new[] { V(x - hw, y - hh, z), V(x + hw, y - hh, z), V(x + hw, y + hh, z), V(x - hw, y + hh, z) };
            else if (f == "n") Pq = new[] { V(x + hw, y - hh, z), V(x - hw, y - hh, z), V(x - hw, y + hh, z), V(x + hw, y + hh, z) };
            else if (f == "e") Pq = new[] { V(x, y - hh, z + hw), V(x, y - hh, z - hw), V(x, y + hh, z - hw), V(x, y + hh, z + hw) };
            else if (f == "w") Pq = new[] { V(x, y - hh, z - hw), V(x, y - hh, z + hw), V(x, y + hh, z + hw), V(x, y + hh, z - hw) };
            else Pq = new[] { V(x - hw, y, z + hh), V(x + hw, y, z + hh), V(x + hw, y, z - hh), V(x - hw, y, z - hh) };
            Vector3 p0 = P(Pq[0]), p1 = P(Pq[1]), p2 = P(Pq[2]), p3 = P(Pq[3]);
            Vector3 n = Vector3.Cross(p1 - p0, p2 - p0).normalized;
            Vector3 up = (p3 - p0).normalized;
            SignSpot s = new SignSpot
            {
                art = art,
                center = (p0 + p1 + p2 + p3) * 0.25f,
                normal = n,
                up = up,
                right = Vector3.Cross(n, up).normalized,
                w = (p1 - p0).magnitude,
                h = (p3 - p0).magnitude,
                mat = m
            };
            signs.Add(s);
            return this;
        }

        // ---------- upload ----------
        /// <summary>One mesh with every polygon (characters, small props).</summary>
        public Mesh Build(string name)
        {
            List<int> all = new List<int>(polys.Count);
            for (int i = 0; i < polys.Count; i++) all.Add(i);
            return BuildFrom(name, all);
        }

        /// <summary>Split into square cells by polygon centre, so lights and culling work per area.</summary>
        public List<Mesh> BuildChunks(string name, float cell)
        {
            Dictionary<long, List<int>> buckets = new Dictionary<long, List<int>>();
            for (int i = 0; i < polys.Count; i++)
            {
                Vector3 c = polys[i].centroid;
                long kx = Mathf.FloorToInt(c.x / cell), kz = Mathf.FloorToInt(c.z / cell);
                long key = (kx + 100000) * 1000000L + (kz + 100000);
                List<int> l;
                if (!buckets.TryGetValue(key, out l)) { l = new List<int>(); buckets[key] = l; }
                l.Add(i);
            }
            List<Mesh> outp = new List<Mesh>();
            int k2 = 0;
            foreach (KeyValuePair<long, List<int>> kv in buckets) outp.Add(BuildFrom(name + "_" + (k2++), kv.Value));
            return outp;
        }

        Mesh BuildFrom(string name, List<int> which)
        {
            int nv = 0;
            foreach (int pi in which) nv += polys[pi].count * 2;
            List<Vector3> v = new List<Vector3>(nv), n = new List<Vector3>(nv);
            List<Color> c = new List<Color>(nv);
            List<Vector2> m = new List<Vector2>(nv);
            List<int> tri = new List<int>(nv * 3);
            foreach (int pi in which)
            {
                PolyRec r = polys[pi];
                int b = v.Count;
                for (int i = 0; i < r.count; i++) { v.Add(pos[r.start + i]); n.Add(nor[r.start + i]); c.Add(col[r.start + i]); m.Add(mat[r.start + i]); }
                for (int i = 1; i < r.count - 1; i++) { tri.Add(b); tri.Add(b + i); tri.Add(b + i + 1); }
                int b2 = v.Count;
                for (int i = 0; i < r.count; i++) { v.Add(pos[r.start + i]); n.Add(-nor[r.start + i]); c.Add(col[r.start + i]); m.Add(mat[r.start + i]); }
                for (int i = 1; i < r.count - 1; i++) { tri.Add(b2); tri.Add(b2 + i + 1); tri.Add(b2 + i); }
            }
            Mesh mesh = new Mesh();
            mesh.name = name;
            if (v.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(v);
            mesh.SetNormals(n);
            mesh.SetColors(c);
            mesh.SetUVs(2, m);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
