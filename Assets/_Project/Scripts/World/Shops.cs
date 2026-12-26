using UnityEngine;
using Zahret.Logic;

namespace Zahret
{
    /// <summary>12 محلاً على الأرصفة؛ الأسماء والطلبات حسب المنطقة الحالية.</summary>
    public static class Shops
    {
        public static readonly Vector3[] Positions =
        {
            new Vector3(-22, 0, 10), new Vector3(-58, 0, 10), new Vector3(22, 0, 10), new Vector3(58, 0, 10),
            new Vector3(10, 0, 22), new Vector3(10, 0, 58), new Vector3(-10, 0, 58), new Vector3(58, 0, -10),
            new Vector3(22, 0, -10), new Vector3(10, 0, -22), new Vector3(10, 0, -58), new Vector3(58, 0, 70)
        };

        public static void Build()
        {
            var root = new GameObject("Shops").transform;
            for (int i = 0; i < Positions.Length; i++)
            {
                var p = Positions[i];
                var t = Visuals.Group("Shop" + i, root, p);
                Visuals.Box("Kiosk", t, new Vector3(0, 1.4f, 0), new Vector3(3, 2.8f, 3), new Color(0.9f, 0.82f, 0.65f), true);
                Visuals.Box("Awning", t, new Vector3(0, 2.9f, 0), new Vector3(3.8f, 0.2f, 3.8f), i % 2 == 0 ? Visuals.Green : new Color(0.75f, 0.1f, 0.08f));
                Visuals.Box("Beacon", t, new Vector3(0, 4.2f, 0), Vector3.one * 0.6f, Visuals.Gold);
            }
        }

        /// <summary>أقرب محل ضمن 11 متراً أو -1.</summary>
        public static int Near(Vector3 pos)
        {
            for (int i = 0; i < Positions.Length; i++)
                if (Vector3.Distance(pos, Positions[i]) < 11) return i;
            return -1;
        }
    }
}
