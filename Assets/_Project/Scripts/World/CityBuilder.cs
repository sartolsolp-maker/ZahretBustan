using System.Collections.Generic;
using UnityEngine;

namespace Zahret
{
    /// <summary>مدينة اختبار 3×3 طرق مع مقر الشركة في المربع الجنوبي الغربي.</summary>
    public static class CityBuilder
    {
        public const float Half = 95;
        public static readonly Vector3 HqSpawn = new Vector3(-40, 0, -45);
        static readonly float[] Lines = { -80, 0, 80 };

        public static List<TrafficLight> Build()
        {
            var root = new GameObject("City").transform;
            Visuals.Box("Ground", root, new Vector3(0, -0.55f, 0), new Vector3(Half * 2, 1, Half * 2), new Color(0.33f, 0.5f, 0.25f), true);
            foreach (float l in Lines)
            {
                Wet(Visuals.Box("RoadNS", root, new Vector3(l, -0.04f, 0), new Vector3(12, 0.1f, 172), new Color(0.2f, 0.2f, 0.22f)), 3, 43);
                Wet(Visuals.Box("RoadEW", root, new Vector3(0, -0.035f, l), new Vector3(172, 0.1f, 12), new Color(0.2f, 0.2f, 0.22f)), 43, 3);
                for (float d = -70; d <= 70; d += 10)
                {
                    if (Mathf.Abs(d) < 8) continue;
                    Visuals.Box("Lane", root, new Vector3(l, 0.02f, d), new Vector3(0.2f, 0.01f, 4), Visuals.White);
                    Visuals.Box("Lane", root, new Vector3(d, 0.025f, l), new Vector3(4, 0.01f, 0.2f), Visuals.White);
                }
            }
            // أسوار حدود المدينة
            foreach (int s in new[] { -1, 1 })
            {
                Visuals.Box("Border", root, new Vector3(s * Half, 1, 0), new Vector3(1, 2, Half * 2), Color.gray, true);
                Visuals.Box("Border", root, new Vector3(0, 1, s * Half), new Vector3(Half * 2, 2, 1), Color.gray, true);
            }
            Block(root, new Vector3(-40, 0, -40), 0);
            Block(root, new Vector3(40, 0, -40), 1);
            Block(root, new Vector3(-40, 0, 40), 2);
            Block(root, new Vector3(40, 0, 40), 3);

            for (int d = -60; d <= 60; d += 24) // أعمدة إنارة
                foreach (int l in new[] { -80, 0, 80 })
                {
                    int s = l > 0 ? -1 : 1;
                    StreetDetail.Lamp(root, new Vector3(l + s * 7, 0, d + 5), Vector3.left * s);
                }
            new GameObject("StreetDetail").AddComponent<StreetDetail>();

            var lights = new List<TrafficLight>();
            foreach (var j in new[] { new Vector3(0, 0, 0), new Vector3(0, 0, 80), new Vector3(0, 0, -80), new Vector3(80, 0, 0), new Vector3(-80, 0, 0) })
                lights.Add(TrafficLight.Create(root, j));
            return lights;
        }

        static void Wet(GameObject road, float tileX, float tileY)
        {
            var shader = Resources.Load<Shader>("WetRoad");
            if (shader == null) return;
            var m = new Material(shader);
            m.SetTexture("_BaseMap", Surfaces.Albedo(Surface.Asphalt));
            m.SetVector("_Tiling", new Vector4(tileX, tileY, 0, 0));
            road.GetComponent<Renderer>().sharedMaterial = m;
            road.layer = 4; // لا يظهر في كاميرا الانعكاس
        }

        static void Block(Transform root, Vector3 c, int kind)
        {
            var b = Visuals.Group("Block" + kind, root, c);
            Surfaces.Apply(Visuals.Box("Sidewalk", b, new Vector3(0, -0.01f, 0), new Vector3(68, 0.08f, 68), new Color(0.66f, 0.64f, 0.6f)), new Color(0.66f, 0.64f, 0.6f), Surface.Stone, 17, 17, 0.35f);
            for (int i = -2; i <= 2; i++)
                foreach (int s in new[] { -1, 1 })
                {
                    if (kind == 0 && s > 0) continue; // مدخل المقر من الشمال
                    if (i % 2 == 0) Palm(b, new Vector3(i * 13, 0, s * 32));
                    else Tree(b, new Vector3(i * 13, 0, s * 32));
                }
            if (kind == 0) { Headquarters(b); return; }
            if (kind == 3) { Parking(b); return; }
            var colors = new[] { new Color(0.85f, 0.76f, 0.6f), new Color(0.78f, 0.82f, 0.86f), new Color(0.8f, 0.55f, 0.42f), Visuals.White };
            int n = 0;
            foreach (int x in new[] { -18, 18 })
                foreach (int z in new[] { -18, 18 })
                {
                    float height = 8 + ((kind * 7 + n * 5) % 4) * 4;
                    var wall = Visuals.Box("Building", b, new Vector3(x, height / 2, z), new Vector3(20, height, 20), colors[(kind + n) % 4], true);
                    Surfaces.Apply(wall, colors[(kind + n) % 4], n % 2 == 0 ? Surface.Stone : Surface.Worn, 5, height / 4, 0.2f);
                    for (float y = 3; y < height - 1; y += 3.5f)
                        {
                        Visuals.Box("Windows", b, new Vector3(x, y, z), new Vector3(20.1f, 1.4f, 20.1f), new Color(0.2f, 0.32f, 0.45f));
                        for (int w = -3; w <= 3; w++) // نوافذ مضاءة متفرقة
                            if ((w + (int)y + n) % 3 == 0)
                                Surfaces.Glow(Visuals.Box("LitWindow", b, new Vector3(x + w * 2.7f, y, z - Mathf.Sign(z) * 0f), new Vector3(1.5f, 1.1f, 20.16f), Color.white), new Color(1f, 0.75f, 0.35f));
                    }
                    // واجهة محل بمظلة مخططة نحو الشارع
                    float front = z + Mathf.Sign(z) * 10.1f;
                    Visuals.Box("ShopGlass", b, new Vector3(x, 1.4f, front), new Vector3(14, 2.8f, 0.1f), new Color(0.12f, 0.18f, 0.22f));
                    for (int k = 0; k < 10; k++)
                        Visuals.Box("Awning", b, new Vector3(x - 6.3f + k * 1.4f, 3.1f, front + Mathf.Sign(z) * 0.6f), new Vector3(1.4f, 0.15f, 1.3f),
                            k % 2 == 0 ? (n % 2 == 0 ? Visuals.Green : new Color(0.75f, 0.1f, 0.08f)) : Visuals.White);
                    Surfaces.Glow(Visuals.Box("ShopSign", b, new Vector3(x, 3.7f, front + Mathf.Sign(z) * 0.1f), new Vector3(9, 0.7f, 0.15f), Color.white),
                        n % 2 == 0 ? new Color(0.1f, 1f, 0.45f) : new Color(1f, 0.25f, 0.15f));
                    n++;
                }
        }

        static void Headquarters(Transform b)
        {
            Visuals.Box("Yard", b, new Vector3(0, 0.01f, 0), new Vector3(60, 0.06f, 68), new Color(0.45f, 0.45f, 0.47f));
            Visuals.Box("Office", b, new Vector3(-17, 4.5f, -18), new Vector3(20, 9, 14), Visuals.White, true);
            Visuals.Box("OfficeBand", b, new Vector3(-17, 8.5f, -18), new Vector3(20.2f, 1, 14.2f), Visuals.Green);
            Visuals.Logo(b, new Vector3(-17, 4.6f, -10.9f), Vector3.forward, 8);
            Visuals.Box("Warehouse", b, new Vector3(15, 3.5f, -23), new Vector3(24, 7, 12), new Color(0.75f, 0.77f, 0.78f), true);
            Visuals.Box("Gate", b, new Vector3(15, 2.2f, -16.9f), new Vector3(8, 4.4f, 0.2f), Visuals.Dark);
            Visuals.Logo(b, new Vector3(23, 4, -16.8f), Vector3.forward, 5);
            foreach (int s in new[] { -1, 1 })
                Visuals.Box("YardWall", b, new Vector3(s * 31, 1, 0), new Vector3(0.6f, 2, 66), Visuals.Green, true);
            Visuals.Box("YardWall", b, new Vector3(0, 1, -33), new Vector3(62, 2, 0.6f), Visuals.Green, true);
        }

        static void Parking(Transform b)
        {
            Visuals.Box("Lot", b, new Vector3(0, 0.01f, 0), new Vector3(48, 0.06f, 40), new Color(0.28f, 0.28f, 0.3f));
            for (int i = -4; i <= 4; i++)
                foreach (int z in new[] { -13, 13 })
                    Visuals.Box("Slot", b, new Vector3(i * 5, 0.05f, z), new Vector3(0.15f, 0.01f, 10), Visuals.White);
        }

        static void Palm(Transform parent, Vector3 p)
        {
            Visuals.Shape(PrimitiveType.Cylinder, "PalmTrunk", parent, p + Vector3.up * 2.5f, new Vector3(0.35f, 2.5f, 0.35f), new Color(0.5f, 0.36f, 0.2f), true);
            for (int i = 0; i < 7; i++)
            {
                var turn = Quaternion.Euler(0, i * 360f / 7, 0);
                var leaf = Visuals.Box("Frond", parent, p + Vector3.up * 4.8f + turn * Vector3.forward * 1.2f, new Vector3(0.6f, 0.08f, 2.6f), new Color(0.1f, 0.42f, 0.14f));
                leaf.transform.localRotation = turn * Quaternion.Euler(18, 0, 0);
            }
        }

        static void Tree(Transform parent, Vector3 p)
        {
            Visuals.Shape(PrimitiveType.Cylinder, "Trunk", parent, p + Vector3.up * 1.2f, new Vector3(0.5f, 1.2f, 0.5f), new Color(0.4f, 0.25f, 0.12f), true);
            Visuals.Shape(PrimitiveType.Sphere, "Crown", parent, p + Vector3.up * 3.2f, new Vector3(2.8f, 2.4f, 2.8f), new Color(0.12f, 0.45f, 0.15f));
        }
    }
}
