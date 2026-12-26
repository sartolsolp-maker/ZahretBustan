using UnityEngine;
using Zahret.Logic;

namespace Zahret
{
    public class TrafficLight : MonoBehaviour
    {
        Renderer ns, ew;

        public static TrafficLight Create(Transform parent, Vector3 junction)
        {
            var t = Visuals.Group("TrafficLight", parent, junction);
            var l = t.gameObject.AddComponent<TrafficLight>();
            l.ns = Head(t, new Vector3(7, 0, -7));
            l.ew = Head(t, new Vector3(-7, 0, 7));
            return l;
        }

        static Renderer Head(Transform t, Vector3 p)
        {
            Visuals.Box("Pole", t, p + Vector3.up * 2, new Vector3(0.2f, 4, 0.2f), Visuals.Dark);
            return Visuals.Shape(PrimitiveType.Sphere, "Lamp", t, p + Vector3.up * 4.3f, Vector3.one * 0.7f, Color.red).GetComponent<Renderer>();
        }

        public Signal State(bool northSouth) { return TrafficCycle.State(Time.time, northSouth); }

        void Update()
        {
            ns.sharedMaterial = Visuals.Mat(ColorOf(State(true)));
            ew.sharedMaterial = Visuals.Mat(ColorOf(State(false)));
        }

        static Color ColorOf(Signal s) { return s == Signal.Green ? Color.green : s == Signal.Yellow ? Color.yellow : Color.red; }
    }
}
