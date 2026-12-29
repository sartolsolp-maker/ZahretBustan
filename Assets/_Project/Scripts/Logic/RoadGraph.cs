using System;
using System.Collections.Generic;

namespace Zahret.Logic
{
    public struct Pt
    {
        public float x, z;
        public Pt(float x, float z) { this.x = x; this.z = z; }
        public float Dist(Pt o) { return (float)Math.Sqrt((x - o.x) * (x - o.x) + (z - o.z) * (z - o.z)); }
    }

    /// <summary>شبكة طرق المدينة الفعلية وأقصر مسار عليها (Dijkstra).</summary>
    public static class RoadGraph
    {
        public static readonly float[] Lines = { -80, 0, 80 };

        /// <summary>أقرب نقطة دخول إلى الطريق.</summary>
        public static Pt Access(Pt p)
        {
            // ساحة المقر مسوّرة ومدخلها من الشمال
            if (p.x > -71 && p.x < -9 && p.z > -73 && p.z < -6) return new Pt(-40, 0);
            var best = p; float d = float.MaxValue;
            foreach (float l in Lines)
            {
                var v = new Pt(l, Math.Max(-80, Math.Min(80, p.z)));
                var h = new Pt(Math.Max(-80, Math.Min(80, p.x)), l);
                if (p.Dist(v) < d) { d = p.Dist(v); best = v; }
                if (p.Dist(h) < d) { d = p.Dist(h); best = h; }
            }
            return best;
        }

        // هل النقطتان على نفس القطعة بين تقاطعين؟
        static bool Linked(Pt a, Pt b)
        {
            foreach (float l in Lines)
            {
                bool v = Math.Abs(a.x - l) < .01f && Math.Abs(b.x - l) < .01f;
                bool h = Math.Abs(a.z - l) < .01f && Math.Abs(b.z - l) < .01f;
                if (!v && !h) continue;
                float u = v ? a.z : a.x, w = v ? b.z : b.x;
                bool crosses = false;
                foreach (float m in Lines) if (m > Math.Min(u, w) + .01f && m < Math.Max(u, w) - .01f) crosses = true;
                if (!crosses) return true;
            }
            return false;
        }

        public static List<Pt> Route(Pt from, Pt to)
        {
            var n = new List<Pt> { Access(from), Access(to) };
            foreach (float x in Lines) foreach (float z in Lines) n.Add(new Pt(x, z));
            var dist = new float[n.Count]; var prev = new int[n.Count]; var done = new bool[n.Count];
            for (int i = 0; i < n.Count; i++) { dist[i] = float.MaxValue; prev[i] = -1; }
            dist[0] = 0;
            while (true)
            {
                int c = -1;
                for (int i = 0; i < n.Count; i++) if (!done[i] && dist[i] < float.MaxValue && (c < 0 || dist[i] < dist[c])) c = i;
                if (c < 0 || c == 1) break;
                done[c] = true;
                for (int i = 0; i < n.Count; i++)
                    if (!done[i] && Linked(n[c], n[i]) && dist[c] + n[c].Dist(n[i]) < dist[i]) { dist[i] = dist[c] + n[c].Dist(n[i]); prev[i] = c; }
            }
            var path = new List<Pt>();
            for (int i = 1; i >= 0; i = prev[i]) path.Add(n[i]);
            path.Reverse();
            path.Insert(0, from); path.Add(to);
            return path;
        }

        public static float Length(List<Pt> p)
        {
            float s = 0;
            for (int i = 1; i < p.Count; i++) s += p[i - 1].Dist(p[i]);
            return s;
        }
    }
}
