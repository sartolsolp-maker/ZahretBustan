using System.Collections.Generic;
using UnityEngine;

namespace Zahret
{
    public class VanParts
    {
        public Transform leftDoor, rightDoor, steeringWheel, needle, boxes;
        public GameObject model, exterior;
        public readonly List<Transform> wheels = new List<Transform>();
        public readonly List<Transform> frontPivots = new List<Transform>();
        public static readonly Vector3 DriverEye = new Vector3(-0.45f, 2.05f, 1.35f);
    }

    /// <summary>نموذج مؤقت: شاسيه + مقصورة مفتوحة النوافذ + صندوق مغلق + لوحة قيادة خاصة بالفان.</summary>
    public static class VanBuilder
    {
        /// <summary>يعرض كرتونة لكل طرد محمّل فعلاً، ملونة حسب المنتج.</summary>
        public static void FillBoxes(VanParts p, VehicleConfig c, int[] cargo)
        {
            foreach (Transform child in p.boxes) Object.Destroy(child.gameObject);
            var colors = new[] { new Color(0.7f, 0.15f, 0.1f), new Color(0.2f, 0.45f, 0.7f), new Color(0.9f, 0.6f, 0.1f), new Color(0.9f, 0.1f, 0.1f),
                new Color(0.35f, 0.55f, 0.15f), new Color(0.95f, 0.35f, 0.1f), new Color(0.75f, 0.6f, 0.4f), new Color(0.45f, 0.05f, 0.2f) };
            float size = (c.width - 0.2f) / 4;
            int rows = Mathf.Max(1, (int)((c.cargoLength - 0.3f) / size)), n = 0;
            for (int product = 0; product < cargo.Length; product++)
                for (int k = 0; k < cargo[product]; k++, n++)
                {
                    var pos = new Vector3((n % 4 - 1.5f) * size, (n / (4 * rows) + 0.5f) * 0.36f, -(n / 4 % rows + 0.5f) * size);
                    Visuals.Box("Parcel", p.boxes, pos, new Vector3(size - 0.04f, 0.34f, size - 0.04f), new Color(0.72f, 0.54f, 0.32f));
                    Visuals.Box("Band", p.boxes, pos, new Vector3(size - 0.035f, 0.1f, size - 0.035f), colors[product]);
                }
        }

        public static VanParts Build(Transform root, VehicleConfig c)
        {
            var p = new VanParts();
            var m = Visuals.Group("Model", root, Vector3.zero);
            float w = c.width, h = w / 2, len = c.cargoLength, ch = c.cargoHeight;
            float back = 0.8f - len, mid = 0.8f - len / 2, top = 0.8f + ch;
            var paints = new[] { Visuals.White, new Color(0.75f, 0.78f, 0.8f), new Color(0.93f, 0.85f, 0.6f), new Color(0.55f, 0.75f, 0.6f) };
            Color white = paints[SaveSystem.Data.state.Car.paint], green = Visuals.Green, dark = Visuals.Dark;

            Visuals.Box("Chassis", m, new Vector3(0, 0.65f, (back + 2.8f) / 2), new Vector3(w * 0.8f, 0.25f, 2.8f - back), dark);

            // صندوق الشحن المغلق
            Visuals.Box("CargoFloor", m, new Vector3(0, 0.82f, mid), new Vector3(w, 0.1f, len), dark);
            Visuals.Box("CargoRoof", m, new Vector3(0, top, mid), new Vector3(w, 0.08f, len), white);
            Visuals.Box("CargoFront", m, new Vector3(0, 0.8f + ch / 2, 0.8f), new Vector3(w, ch, 0.08f), white);
            foreach (int s in new[] { -1, 1 })
            {
                Visuals.Box("CargoSide", m, new Vector3(s * h, 0.8f + ch / 2, mid), new Vector3(0.08f, ch, len), white);
                Visuals.Box("Stripe", m, new Vector3(s * (h + 0.045f), 1.05f, mid), new Vector3(0.02f, 0.45f, len), green);
                Visuals.Logo(m, new Vector3(s * (h + 0.06f), 0.95f + ch / 2, mid), new Vector3(s, 0, 0), 1.6f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                var hinge = Visuals.Group(s < 0 ? "RearDoorL" : "RearDoorR", m, new Vector3(s * h, 0.8f + ch / 2, back));
                Visuals.Box("Panel", hinge, new Vector3(-s * h / 2, 0, 0), new Vector3(h - 0.02f, ch - 0.05f, 0.07f), white);
                Visuals.Box("Stripe", hinge, new Vector3(-s * h / 2, -ch / 2 + 0.25f, -0.045f), new Vector3(h - 0.02f, 0.4f, 0.02f), green);
                Visuals.Logo(hinge, new Vector3(-s * h / 2, 0.2f, -0.05f), Vector3.back, 0.8f);
                if (s < 0) p.leftDoor = hinge; else p.rightDoor = hinge;
            }

            p.boxes = Visuals.Group("Boxes", m, new Vector3(0, 0.87f, 0.55f));

            // المقصورة
            Visuals.Box("CabFloor", m, new Vector3(0, 0.82f, 1.8f), new Vector3(w, 0.1f, 1.85f), dark);
            Visuals.Box("Nose", m, new Vector3(0, 1.15f, 2.68f), new Vector3(w, 0.7f, 0.2f), white);
            Visuals.Box("Bumper", m, new Vector3(0, 0.75f, 2.8f), new Vector3(w, 0.22f, 0.12f), dark);
            Visuals.Box("CabBack", m, new Vector3(0, 1.65f, 0.93f), new Vector3(w, 1.6f, 0.06f), white);
            Visuals.Box("CabRoof", m, new Vector3(0, 2.48f, 1.75f), new Vector3(w, 0.1f, 1.7f), white);
            foreach (int s in new[] { -1, 1 })
            {
                Visuals.Box("CabDoor", m, new Vector3(s * h, 1.25f, 1.85f), new Vector3(0.07f, 0.8f, 1.75f), white);
                Visuals.Box("DoorStripe", m, new Vector3(s * (h + 0.04f), 1.1f, 1.85f), new Vector3(0.02f, 0.3f, 1.75f), green);
                Visuals.Box("APillar", m, new Vector3(s * (h - 0.03f), 2.05f, 2.57f), new Vector3(0.08f, 0.85f, 0.08f), white);
                Visuals.Box("Headlight", m, new Vector3(s * 0.7f, 1.2f, 2.79f), new Vector3(0.35f, 0.18f, 0.03f), Visuals.Gold);
                Visuals.Box("TailLight", m, new Vector3(s * 0.8f, 0.7f, back - 0.02f), new Vector3(0.25f, 0.14f, 0.03f), Color.red);
                Visuals.Box("Mirror", m, new Vector3(s * (h + 0.2f), 1.9f, 2.4f), new Vector3(0.18f, 0.35f, 0.08f), dark);
                Visuals.Box("MirrorFace", m, new Vector3(s * (h + 0.2f), 1.9f, 2.35f), new Vector3(0.14f, 0.3f, 0.01f), new Color(0.45f, 0.62f, 0.75f));
                Visuals.Box("Seat", m, new Vector3(s * 0.45f, 1.15f, 1.3f), new Vector3(0.55f, 0.15f, 0.55f), green);
                Visuals.Box("SeatBack", m, new Vector3(s * 0.45f, 1.55f, 1.05f), new Vector3(0.55f, 0.75f, 0.12f), green);
            }

            // لوحة القيادة
            Visuals.Box("Dashboard", m, new Vector3(0, 1.45f, 2.35f), new Vector3(w - 0.1f, 0.3f, 0.4f), dark);
            Visuals.Box("Cluster", m, new Vector3(-0.45f, 1.66f, 2.25f), new Vector3(0.5f, 0.18f, 0.06f), new Color(0.2f, 0.22f, 0.25f));
            p.needle = Visuals.Group("Needle", m, new Vector3(-0.57f, 1.66f, 2.2f));
            Visuals.Box("Pointer", p.needle, new Vector3(0, 0.03f, 0), new Vector3(0.01f, 0.06f, 0.005f), Color.red);
            Visuals.Box("Screen", m, new Vector3(0.05f, 1.63f, 2.2f), new Vector3(0.3f, 0.16f, 0.04f), green);
            foreach (float x in new[] { -0.57f, -0.33f })
            {
                var dial = Visuals.Shape(PrimitiveType.Cylinder, "Dial", m, new Vector3(x, 1.66f, 2.215f), new Vector3(0.14f, 0.004f, 0.14f), Color.black);
                dial.transform.localRotation = Quaternion.Euler(90, 0, 0);
            }
            foreach (float x in new[] { -0.9f, -0.12f, 0.35f, 0.9f })
                for (int i = 0; i < 3; i++)
                    Visuals.Box("Vent", m, new Vector3(x, 1.5f + i * 0.035f, 2.14f), new Vector3(0.14f, 0.012f, 0.02f), Color.gray);
            Visuals.Box("GearStick", m, new Vector3(0, 1.3f, 1.95f), new Vector3(0.04f, 0.3f, 0.04f), Color.black);
            Visuals.Box("RearViewMirror", m, new Vector3(0, 2.32f, 2.4f), new Vector3(0.32f, 0.1f, 0.04f), dark);
            var column = Visuals.Group("Column", m, new Vector3(-0.45f, 1.5f, 1.95f));
            column.localRotation = Quaternion.Euler(20, 0, 0);
            p.steeringWheel = Visuals.Group("SteeringWheel", column, Vector3.zero);
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI / 8;
                var seg = Visuals.Box("Rim", p.steeringWheel, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * 0.22f, new Vector3(0.04f, 0.095f, 0.04f), Color.black);
                seg.transform.localRotation = Quaternion.Euler(0, 0, a * Mathf.Rad2Deg);
            }
            Visuals.Box("Spoke", p.steeringWheel, Vector3.zero, new Vector3(0.42f, 0.04f, 0.03f), Color.black);
            Visuals.Box("Hub", p.steeringWheel, Vector3.zero, new Vector3(0.11f, 0.09f, 0.05f), green);

            foreach (float z in new[] { 2.05f, back + 0.7f })
                foreach (int s in new[] { -1, 1 })
                {
                    var pivot = Visuals.Group("WheelPivot", m, new Vector3(s * (h - 0.05f), 0.45f, z));
                    var spin = Visuals.Group("WheelSpin", pivot, Vector3.zero);
                    var tyre = Visuals.Shape(PrimitiveType.Cylinder, "Tyre", spin, Vector3.zero, new Vector3(0.9f, 0.15f, 0.9f), Color.black);
                    tyre.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    Visuals.Box("Rim", spin, new Vector3(s * 0.16f, 0, 0), new Vector3(0.02f, 0.45f, 0.12f), Color.gray);
                    p.wheels.Add(spin);
                    if (z > 0) p.frontPivots.Add(pivot);
                }

            // لوحة قيادة مختلفة لكل طراز
            if (c.type == 1)
            {
                Visuals.Box("KiaTrim", m, new Vector3(0, 1.585f, 2.13f), new Vector3(w - 0.2f, 0.025f, 0.02f), new Color(0.75f, 0.1f, 0.08f));
                Visuals.Box("KiaConsole", m, new Vector3(0.05f, 1.25f, 2.1f), new Vector3(0.45f, 0.35f, 0.25f), new Color(0.22f, 0.22f, 0.24f));
            }
            else if (c.type == 2)
            {
                Visuals.Box("HyundaiTrim", m, new Vector3(0, 1.3f, 2.2f), new Vector3(w - 0.2f, 0.08f, 0.15f), new Color(0.55f, 0.57f, 0.6f));
                foreach (float x in new[] { 0.35f, 0.6f }) Visuals.Box("HyundaiKnob", m, new Vector3(x, 1.44f, 2.12f), new Vector3(0.1f, 0.1f, 0.06f), Color.gray);
            }

            if (c.modelOverride != null)
            {
                foreach (var r in m.GetComponentsInChildren<Renderer>()) r.enabled = false;
                Object.Instantiate(c.modelOverride, root, false);
            }
            p.model = m.gameObject;
            if (c.type == 2)
            {
                p.exterior = H100Model.Build(root, white);
                if (p.exterior != null) p.model.SetActive(false);
            }
            return p;
        }
    }
}
