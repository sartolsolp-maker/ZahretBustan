using System.Collections.Generic;
using UnityEngine;

namespace Zahret
{
    public enum Surface { Asphalt, Stone, Worn }

    /// <summary>خامات PBR تُولَّد بالكود: لون + خريطة نتوءات (حجر، صدأ، خدوش).</summary>
    public static class Surfaces
    {
        const int Size = 256;
        static readonly Texture2D[] albedo = new Texture2D[3], normal = new Texture2D[3];
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        static readonly List<Material> glows = new List<Material>();
        static readonly List<Color> glowColors = new List<Color>();

        public static Texture2D Albedo(Surface s) { Make(s); return albedo[(int)s]; }

        static void Make(Surface s)
        {
            int k = (int)s;
            if (albedo[k] != null) return;
            var color = new Color[Size * Size];
            var height = new float[Size * Size];
            var r = new System.Random(k + 7);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float n = Mathf.PerlinNoise(x / 9f, y / 9f) * 0.6f + (float)r.NextDouble() * 0.4f;
                    float v = 0.75f + n * 0.25f, h = n * 0.4f;
                    var c = new Color(v, v, v);
                    if (s == Surface.Stone)
                    {
                        int row = y / 64, shifted = x + (row % 2) * 64;
                        if (y % 64 < 4 || shifted % 128 < 4) { c *= 0.55f; h = 0; } else h += 0.6f;
                    }
                    if (s == Surface.Worn)
                    {
                        float rust = Mathf.PerlinNoise(x / 40f + 3, y / 40f + 9);
                        if (rust > 0.62f) c = Color.Lerp(c, new Color(0.55f, 0.27f, 0.1f), (rust - 0.62f) * 4);
                    }
                    c.a = 1;
                    color[y * Size + x] = c;
                    height[y * Size + x] = h;
                }
            if (s == Surface.Worn)
                for (int i = 0; i < 60; i++) // خدوش
                {
                    int x = r.Next(Size), y = r.Next(Size), len = 10 + r.Next(50);
                    for (int t = 0; t < len; t++)
                    {
                        int p = ((y + t / 3) % Size) * Size + (x + t) % Size;
                        color[p] = Color.Lerp(color[p], Color.white, 0.6f);
                        height[p] -= 0.3f;
                    }
                }
            var bumps = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float dx = height[y * Size + (x + 1) % Size] - height[y * Size + x];
                    float dy = height[((y + 1) % Size) * Size + x] - height[y * Size + x];
                    var n = new Vector3(-dx * 2, -dy * 2, 1).normalized;
                    bumps[y * Size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1);
                }
            albedo[k] = new Texture2D(Size, Size, TextureFormat.RGBA32, true);
            albedo[k].SetPixels(color);
            albedo[k].Apply();
            normal[k] = new Texture2D(Size, Size, TextureFormat.RGBA32, true, true);
            normal[k].SetPixels(bumps);
            normal[k].Apply();
        }

        public static void Apply(GameObject g, Color tint, Surface s, float tileX, float tileY, float smoothness)
        {
            string key = tint.ToString() + s + tileX + "x" + tileY;
            Material m;
            if (!cache.TryGetValue(key, out m) || m == null)
            {
                var source = Resources.Load<Material>("PbrLit");
                if (source == null) return; // يبقى اللون العادي
                Make(s);
                m = new Material(source);
                m.color = tint;
                m.mainTexture = albedo[(int)s];
                m.mainTextureScale = new Vector2(tileX, tileY);
                m.SetTexture("_BumpMap", normal[(int)s]);
                m.SetFloat("_Smoothness", smoothness);
                cache[key] = m;
            }
            g.GetComponent<Renderer>().sharedMaterial = m;
        }

        /// <summary>مادة مضيئة تشتد ليلاً ويلتقطها الـ Bloom.</summary>
        public static void Glow(GameObject g, Color color)
        {
            string key = "glow" + color;
            Material m;
            if (!cache.TryGetValue(key, out m) || m == null)
            {
                var source = Resources.Load<Material>("GlowLit");
                if (source == null) return;
                m = new Material(source);
                m.color = color * 0.5f;
                cache[key] = m;
                glows.Add(m);
                glowColors.Add(color);
            }
            g.GetComponent<Renderer>().sharedMaterial = m;
        }

        public static void SetNight(float night)
        {
            Shader.SetGlobalFloat("_ZahretNight", night);
            for (int i = 0; i < glows.Count; i++)
                if (glows[i] != null) glows[i].SetColor("_EmissionColor", glowColors[i] * Mathf.Lerp(0.15f, 3f, night));
        }
    }
}
