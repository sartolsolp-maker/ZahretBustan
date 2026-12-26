using System.Collections.Generic;
using UnityEngine;

namespace Zahret
{
    /// <summary>ألوان العلامة وصناعة المجسمات المؤقتة.</summary>
    public static class Visuals
    {
        public static readonly Color Green = new Color(0.02f, 0.40f, 0.18f);
        public static readonly Color Gold = new Color(1f, 0.72f, 0.08f);
        public static readonly Color White = new Color(0.95f, 0.95f, 0.93f);
        public static readonly Color Dark = new Color(0.09f, 0.09f, 0.10f);
        static readonly Dictionary<Color, Material> cache = new Dictionary<Color, Material>();
        static Material logo;

        static Material Base(string resource, string shader)
        {
            var m = Resources.Load<Material>(resource);
            return m != null ? new Material(m) : new Material(Shader.Find(shader));
        }

        public static Material Mat(Color c)
        {
            Material m;
            if (cache.TryGetValue(c, out m) && m != null) return m;
            m = Base("BaseLit", "Universal Render Pipeline/Lit");
            m.color = c;
            m.enableInstancing = true;
            cache[c] = m;
            return m;
        }

        public static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 size, Color c, bool solid = false)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = Mat(c);
            if (!solid) Object.Destroy(g.GetComponent<Collider>());
            return g;
        }

        public static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Color c, bool solid = false)
        {
            return Shape(PrimitiveType.Cube, name, parent, pos, size, c, solid);
        }

        /// <summary>لوحة شعار؛ facing هو اتجاه وجهها في إحداثيات الأب.</summary>
        public static void Logo(Transform parent, Vector3 pos, Vector3 facing, float width)
        {
            if (logo == null)
            {
                logo = Base("BaseUnlit", "Universal Render Pipeline/Unlit");
                logo.mainTexture = Resources.Load<Texture2D>("logo");
            }
            var q = Shape(PrimitiveType.Quad, "Logo", parent, pos, new Vector3(width, width * 0.75f, 1), Color.white);
            q.transform.localRotation = Quaternion.LookRotation(-facing);
            q.GetComponent<Renderer>().sharedMaterial = logo;
        }

        public static void Screen(Transform target, Texture texture)
        {
            var m = Base("BaseUnlit", "Universal Render Pipeline/Unlit");
            m.mainTexture = texture;
            target.GetComponent<Renderer>().sharedMaterial = m;
        }

        public static Transform Group(string name, Transform parent, Vector3 pos)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            return t;
        }
    }
}
