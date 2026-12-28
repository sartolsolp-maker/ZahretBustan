using System.Collections.Generic;
using UnityEngine;

namespace Zahret
{
    /// <summary>آلاف بلاطات الرصيف وأحجار الحافة مرسومة بـ GPU Instancing.</summary>
    public class StreetDetail : MonoBehaviour
    {
        readonly List<Matrix4x4[]> batches = new List<Matrix4x4[]>();
        readonly List<RenderParams> looks = new List<RenderParams>();
        Mesh cube;

        void Start()
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube = g.GetComponent<MeshFilter>().sharedMesh;
            Destroy(g);
            var source = Resources.Load<Material>("PbrLit");
            if (source == null) return;
            var tints = new[] { new Color(0.62f, 0.6f, 0.56f), new Color(0.54f, 0.52f, 0.5f), new Color(0.68f, 0.64f, 0.58f), new Color(0.8f, 0.8f, 0.78f) };
            var lists = new List<Matrix4x4>[4];
            for (int i = 0; i < 4; i++) lists[i] = new List<Matrix4x4>();
            var r = new System.Random(5);
            // المربع الجنوبي الغربي هو المقر فلا يُبلَّط
            foreach (var c in new[] { new Vector3(40, 0, -40), new Vector3(-40, 0, 40), new Vector3(40, 0, 40) })
                for (int x = -33; x <= 33; x++)
                    for (int z = -33; z <= 33; z++)
                    {
                        int edge = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
                        if (edge < 29) continue;
                        bool curb = edge == 33;
                        var pos = c + new Vector3(x, curb ? 0.08f : 0.03f + (float)r.NextDouble() * 0.012f, z);
                        var size = curb ? new Vector3(0.96f, 0.18f, 0.96f) : new Vector3(0.93f, 0.04f, 0.93f);
                        lists[curb ? 3 : r.Next(3)].Add(Matrix4x4.TRS(pos, Quaternion.identity, size));
                    }
            for (int i = 0; i < 4; i++)
            {
                var m = new Material(source);
                m.color = tints[i];
                m.mainTexture = Surfaces.Albedo(Surface.Worn);
                m.enableInstancing = true;
                var all = lists[i].ToArray();
                for (int start = 0; start < all.Length; start += 500)
                {
                    var batch = new Matrix4x4[Mathf.Min(500, all.Length - start)];
                    System.Array.Copy(all, start, batch, 0, batch.Length);
                    batches.Add(batch);
                    looks.Add(new RenderParams(m) { receiveShadows = true });
                }
            }
        }

        void Update()
        {
            if (!SaveSystem.Data.effects) return;
            for (int i = 0; i < batches.Count; i++) Graphics.RenderMeshInstanced(looks[i], cube, 0, batches[i]);
        }

        public static void Lamp(Transform parent, Vector3 pos, Vector3 toRoad)
        {
            Visuals.Box("LampPole", parent, pos + Vector3.up * 2.75f, new Vector3(0.16f, 5.5f, 0.16f), Visuals.Dark);
            var head = pos + Vector3.up * 5.5f + toRoad * 1.2f;
            Visuals.Box("LampArm", parent, (head + pos + Vector3.up * 5.5f) / 2, new Vector3(0.16f + Mathf.Abs(toRoad.x) * 1.2f, 0.12f, 0.16f + Mathf.Abs(toRoad.z) * 1.2f), Visuals.Dark);
            Surfaces.Glow(Visuals.Box("LampBulb", parent, head, new Vector3(0.5f, 0.15f, 0.5f), Color.white), new Color(1f, 0.78f, 0.45f));
            Cone(parent, head, Vector3.down, 5.4f, 2.6f);
        }

        static Material beam;

        /// <summary>حزمة ضوء مرئية في الهواء (محاكاة خفيفة للضوء الحجمي).</summary>
        public static GameObject Cone(Transform parent, Vector3 pos, Vector3 direction, float length, float radius)
        {
            var source = Resources.Load<Shader>("LightCone");
            if (source == null) return null;
            const int sides = 16;
            var v = new Vector3[sides * 2 + 2];
            var n = new Vector3[v.Length];
            var uv = new Vector2[v.Length];
            var t = new int[sides * 6];
            for (int i = 0; i <= sides; i++)
            {
                float a = i * Mathf.PI * 2 / sides;
                var side = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0);
                v[i * 2] = side * 0.2f;
                v[i * 2 + 1] = side * radius + Vector3.forward * length;
                n[i * 2] = n[i * 2 + 1] = side;
                uv[i * 2 + 1] = Vector2.up;
            }
            for (int i = 0; i < sides; i++)
            {
                int b = i * 2, k = i * 6;
                t[k] = b; t[k + 1] = b + 1; t[k + 2] = b + 2;
                t[k + 3] = b + 2; t[k + 4] = b + 1; t[k + 5] = b + 3;
            }
            var g = new GameObject("LightCone");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.LookRotation(direction);
            var mesh = new Mesh { vertices = v, normals = n, uv = uv, triangles = t };
            mesh.RecalculateBounds();
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial = beam != null ? beam : (beam = new Material(source));
            return g;
        }
    }
}
