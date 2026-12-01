// Second Opinion - walking grid: breadth-first paths, line-of-sight smoothing, solid boxes.
using System.Collections.Generic;
using UnityEngine;

namespace SecondOpinion
{
    public class Navigation
    {
        readonly SceneDef sc;
        readonly HashSet<int> block = new HashSet<int>();
        readonly HashSet<int> doorTiles = new HashSet<int>();
        static readonly int[,] DIRS = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 }, { 1, 1 }, { -1, -1 }, { 1, -1 }, { -1, 1 } };

        public Navigation(SceneDef s)
        {
            sc = s;
            float S = s.S;
            foreach (float[] r in s.solids)
            {
                for (int tx = Mathf.FloorToInt(r[0] / S + 0.02f); tx < Mathf.CeilToInt(r[2] / S - 0.02f); tx++)
                    for (int tz = Mathf.FloorToInt(r[1] / S + 0.02f); tz < Mathf.CeilToInt(r[3] / S - 0.02f); tz++)
                        block.Add(Key(tx, tz));
            }
            foreach (Inter i in s.inter) if (i.door != null && i.access.Count > 0) doorTiles.Add(Key(i.access[0].x, i.access[0].y));
        }

        public static int Key(int x, int z) { return (x + 512) * 4096 + (z + 512); }
        public bool Blocked(int x, int z) { return block.Contains(Key(x, z)); }
        public bool IsDoorTile(int x, int z) { return doorTiles.Contains(Key(x, z)); }

        public bool Walkable(int x, int z, bool target)
        {
            return x >= 0 && z >= 0 && x < sc.W && z < sc.H && !block.Contains(Key(x, z)) && (!doorTiles.Contains(Key(x, z)) || target);
        }

        List<Vector2Int> Bfs(int sx, int sz, List<Vector2Int> goals)
        {
            HashSet<int> gset = new HashSet<int>();
            foreach (Vector2Int g in goals) gset.Add(Key(g.x, g.y));
            int start = Key(sx, sz);
            if (gset.Contains(start)) return new List<Vector2Int>();
            Dictionary<int, int> prev = new Dictionary<int, int>();
            Dictionary<int, Vector2Int> pos = new Dictionary<int, Vector2Int>();
            prev[start] = -1; pos[start] = new Vector2Int(sx, sz);
            Queue<Vector2Int> q = new Queue<Vector2Int>();
            q.Enqueue(new Vector2Int(sx, sz));
            while (q.Count > 0)
            {
                Vector2Int c = q.Dequeue();
                for (int d = 0; d < 8; d++)
                {
                    int dx = DIRS[d, 0], dz = DIRS[d, 1], nx = c.x + dx, nz = c.y + dz, k = Key(nx, nz);
                    if (prev.ContainsKey(k)) continue;
                    bool goal = gset.Contains(k);
                    if (!Walkable(nx, nz, goal)) continue;
                    if (dx != 0 && dz != 0 && (!Walkable(c.x + dx, c.y, false) || !Walkable(c.x, c.y + dz, false))) continue;
                    prev[k] = Key(c.x, c.y); pos[k] = new Vector2Int(nx, nz);
                    if (goal)
                    {
                        List<Vector2Int> p = new List<Vector2Int>();
                        int cur = k;
                        while (cur != -1 && cur != start) { p.Insert(0, pos[cur]); cur = prev[cur]; }
                        return p;
                    }
                    q.Enqueue(new Vector2Int(nx, nz));
                }
            }
            return null;
        }

        public bool Hits(float x, float z, float r)
        {
            foreach (float[] s in sc.solids) if (x > s[0] - r && x < s[2] + r && z > s[1] - r && z < s[3] + r) return true;
            return false;
        }
        public bool OutOfBounds(float x, float z, float r) { return x < r || z < r || x > sc.W * sc.S - r || z > sc.H * sc.S - r; }

        bool Los(Vector2 a, Vector2 b, int goalKey)
        {
            float S = sc.S, d = Vector2.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(d / 0.2f));
            for (int k = 1; k < n; k++)
            {
                float x = a.x + (b.x - a.x) * k / n, z = a.y + (b.y - a.y) * k / n;
                if (Hits(x, z, 0.3f) || OutOfBounds(x, z, 0.05f)) return false;
                int tk = Key(Mathf.FloorToInt(x / S), Mathf.FloorToInt(z / S));
                if (doorTiles.Contains(tk) && tk != goalKey) return false;
            }
            return true;
        }

        /// <summary>World-space waypoints from (x, z) to the nearest goal tile, or null if unreachable.</summary>
        public List<Vector2> PathFor(float x, float z, List<Vector2Int> goals)
        {
            float S = sc.S; int sx = Mathf.FloorToInt(x / S), sz = Mathf.FloorToInt(z / S);
            List<Vector2Int> p = Bfs(sx, sz, goals);
            if (p == null) return null;
            List<Vector2> outp = new List<Vector2>();
            if (p.Count == 0) return outp;
            List<Vector2> pts = new List<Vector2>();
            foreach (Vector2Int t in p) pts.Add(new Vector2((t.x + 0.5f) * S, (t.y + 0.5f) * S));
            int gk = Key(p[p.Count - 1].x, p[p.Count - 1].y);
            Vector2 cur = new Vector2(x, z); int i = 0;
            while (i < pts.Count)
            {
                int j = pts.Count - 1;
                while (j > i && !Los(cur, pts[j], gk)) j--;
                outp.Add(pts[j]); cur = pts[j]; i = j + 1;
            }
            return outp;
        }
    }
}
