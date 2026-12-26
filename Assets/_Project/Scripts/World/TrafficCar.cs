using System.Collections.Generic;
using UnityEngine;
using Zahret.Logic;

namespace Zahret
{
    /// <summary>عدد ثابت من السيارات يدور في حلقتين (لا إنشاء أو حذف أثناء اللعب).</summary>
    public class TrafficCar : MonoBehaviour
    {
        Vector3[] path;
        int target;
        List<TrafficLight> lights;
        Rigidbody body;

        public static void Spawn(List<TrafficLight> lights)
        {
            var colors = new[] { Color.red, Color.blue, Color.gray, Color.yellow, Color.white, Color.cyan };
            for (int i = 0; i < 6; i++)
            {
                // اليمين هو جهة السير: الحلقة الخارجية عكس عقارب الساعة والداخلية معها
                float r = i < 3 ? 83 : 77;
                var p = new[] { new Vector3(-r, 0, -r), new Vector3(r, 0, -r), new Vector3(r, 0, r), new Vector3(-r, 0, r) };
                if (i >= 3) System.Array.Reverse(p);
                var g = new GameObject("TrafficCar" + i);
                int from = i % 3 + (i % 3 == 2 ? 1 : 0);
                g.transform.position = Vector3.Lerp(p[from], p[(from + 1) % 4], 0.25f);
                Visuals.Box("Body", g.transform, new Vector3(0, 0.75f, 0), new Vector3(1.9f, 0.8f, 4), colors[i]);
                Visuals.Box("Glass", g.transform, new Vector3(0, 1.4f, -0.2f), new Vector3(1.7f, 0.6f, 2), Visuals.Dark);
                var box = g.AddComponent<BoxCollider>();
                box.center = new Vector3(0, 1, 0);
                box.size = new Vector3(1.9f, 1.5f, 4);
                var car = g.AddComponent<TrafficCar>();
                car.body = g.AddComponent<Rigidbody>();
                car.body.isKinematic = true;
                car.body.interpolation = RigidbodyInterpolation.Interpolate;
                car.path = p;
                car.target = (from + 1) % 4;
                car.lights = lights;
                g.transform.LookAt(p[car.target]);
            }
        }

        void FixedUpdate()
        {
            Vector3 pos = body.position, to = path[target] - pos;
            if (to.magnitude < 0.5f) { target = (target + 1) % path.Length; to = path[target] - pos; }
            var dir = to.normalized;
            body.MoveRotation(Quaternion.LookRotation(dir));
            if (Blocked(pos, dir)) return;
            body.MovePosition(pos + dir * Mathf.Min(9 * Time.fixedDeltaTime, to.magnitude));
        }

        bool Blocked(Vector3 pos, Vector3 dir)
        {
            if (Physics.Raycast(pos + Vector3.up + dir * 2.2f, dir, 6)) return true;
            bool ns = Mathf.Abs(dir.z) > Mathf.Abs(dir.x);
            foreach (var l in lights)
            {
                var d = l.transform.position - pos;
                float ahead = Vector3.Dot(d, dir), side = Mathf.Abs(Vector3.Dot(d, Vector3.Cross(Vector3.up, dir)));
                if (side < 6 && ahead > 8 && ahead < 10 && l.State(ns) != Signal.Green) return true;
            }
            return false;
        }
    }
}
