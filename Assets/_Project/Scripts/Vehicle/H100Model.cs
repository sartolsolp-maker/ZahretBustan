using System.IO;
using UnityEngine;

namespace Zahret
{
    /// <summary>الشكل الخارجي لـ H100 من نموذج صاحب المشروع (Resources/h100.bytes، محوّل من ‎.3ma).</summary>
    public static class H100Model
    {
        public static GameObject Build(Transform root, Color paint)
        {
            var data = Resources.Load<TextAsset>("h100");
            if (data == null) return null;
            var exterior = Visuals.Group("H100Exterior", root, Vector3.zero);
            var body = Visuals.Group("Body", exterior, new Vector3(0, 0, -0.07f));
            body.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            using (var r = new BinaryReader(new MemoryStream(data.bytes)))
            {
                int groups = r.ReadInt32();
                for (int g = 0; g < groups; g++)
                {
                    byte red = r.ReadByte(), green = r.ReadByte(), blue = r.ReadByte();
                    int count = r.ReadInt32();
                    var vertices = new Vector3[count];
                    var normals = new Vector3[count];
                    var triangles = new int[count];
                    for (int i = 0; i < count; i++)
                    {
                        vertices[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                        normals[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                        triangles[i] = i;
                    }
                    var part = new GameObject("Part" + g);
                    part.transform.SetParent(body, false);
                    var mesh = new Mesh { vertices = vertices, normals = normals, triangles = triangles };
                    mesh.RecalculateBounds();
                    part.AddComponent<MeshFilter>().sharedMesh = mesh;
                    bool isBody = red == 0xF2 && green == 0xF2 && blue == 0xF2;
                    var color = isBody ? paint : new Color(red / 255f, green / 255f, blue / 255f);
                    part.AddComponent<MeshRenderer>().sharedMaterial = Visuals.Mat(color);
                }
            }
            foreach (int s in new[] { -1, 1 })
            {
                Visuals.Box("Stripe", exterior, new Vector3(s * 0.93f, 0.95f, -1.24f), new Vector3(0.02f, 0.3f, 3.3f), Visuals.Green);
                Visuals.Logo(exterior, new Vector3(s * 0.96f, 1.85f, -1.24f), new Vector3(s, 0, 0), 1.6f);
            }
            return exterior.gameObject;
        }
    }
}
