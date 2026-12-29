using UnityEngine;

namespace Zahret
{
    /// <summary>مستودع برفوف، عرض منتجات عند المحلات، مشاة، مطر، وأبراج في الأفق (مجسمات مؤقتة).</summary>
    public static class Extras
    {
        static readonly Color[] Goods = { new Color(.8f, .2f, .15f), new Color(.95f, .65f, .1f), new Color(.15f, .4f, .75f), new Color(.2f, .6f, .25f), new Color(.65f, .48f, .3f) };
        static readonly Color Steel = new Color(.3f, .32f, .36f);
        public static Rain Rain { get; private set; }

        public static void Build()
        {
            var fixedRoot = new GameObject("Extras").transform;
            // المستودع: ساحة المقر، واجهته مفتوحة نحو الشمال
            var w = Visuals.Group("WarehouseHall", fixedRoot, new Vector3(-25, 0, -63));
            var wall = new Color(.75f, .77f, .78f);
            Visuals.Box("Back", w, new Vector3(0, 3.5f, -6), new Vector3(24, 7, .4f), wall, true);
            foreach (int s in new[] { -1, 1 }) Visuals.Box("Side", w, new Vector3(s * 12, 3.5f, 0), new Vector3(.4f, 7, 12), wall, true);
            Visuals.Box("Roof", w, new Vector3(0, 7.2f, 0), new Vector3(25, .4f, 13), Visuals.Green);
            for (int row = -1; row <= 1; row++) Rack(w, new Vector3(row * 8, 0, -3.5f), 6, 3);
            for (int i = 0; i < Shops.Positions.Length; i++)
            {
                var p = Shops.Positions[i];
                var side = Mathf.Abs(Mathf.Abs(p.z) - 10) < .1f ? Vector3.right : Vector3.forward;
                var stand = Visuals.Group("Display" + i, fixedRoot, p + side * 3.2f);
                if (side == Vector3.forward) stand.rotation = Quaternion.Euler(0, 90, 0);
                Rack(stand, Vector3.zero, 2.4f, 2);
            }
            // أبراج خارج حدود المدينة
            var rnd = new System.Random(7);
            for (int i = -5; i <= 5; i++)
                foreach (int s in new[] { -1, 1 })
                {
                    float h = 18 + rnd.Next(40);
                    var c = new Color(.32f, .42f, .55f) * (.8f + (float)rnd.NextDouble() * .4f);
                    Visuals.Box("Tower", fixedRoot, new Vector3(i * 22, h / 2, s * 120), new Vector3(12, h, 12), c);
                    Visuals.Box("Tower", fixedRoot, new Vector3(s * 120, h / 2, i * 22), new Vector3(12, h, 12), c);
                }
            StaticBatchingUtility.Combine(fixedRoot.gameObject); // تقليل أوامر الرسم

            var centres = new[] { new Vector3(40, 0, -40), new Vector3(-40, 0, 40), new Vector3(40, 0, 40) };
            for (int i = 0; i < 12; i++) Walker.Create(centres[i % 3], i);
            Rain = new GameObject("Rain").AddComponent<Rain>();
        }

        static void Rack(Transform parent, Vector3 at, float width, int levels)
        {
            var r = Visuals.Group("Rack", parent, at);
            foreach (int s in new[] { -1, 1 }) Visuals.Box("Upright", r, new Vector3(s * width / 2, levels * .6f, 0), new Vector3(.12f, levels * 1.2f, .9f), Steel);
            for (int l = 0; l < levels; l++)
            {
                float y = .15f + l * 1.2f;
                Visuals.Box("Shelf", r, new Vector3(0, y, 0), new Vector3(width, .08f, .9f), Steel);
                for (float x = -width / 2 + .45f; x < width / 2 - .2f; x += .75f)
                    Visuals.Box("Goods", r, new Vector3(x, y + .35f, 0), new Vector3(.62f, .6f, .65f), Goods[Mathf.Abs((int)(x * 3) + l) % Goods.Length]);
            }
        }
    }

    /// <summary>ماشٍ يدور على رصيف المربع.</summary>
    public class Walker : MonoBehaviour
    {
        Vector3[] path;
        int target;

        public static void Create(Vector3 c, int index)
        {
            var g = new GameObject("Walker" + index);
            Visuals.Shape(PrimitiveType.Capsule, "Body", g.transform, new Vector3(0, .9f, 0), new Vector3(.5f, .65f, .35f), index % 2 == 0 ? Visuals.Green : new Color(.2f, .25f, .6f));
            Visuals.Shape(PrimitiveType.Sphere, "Head", g.transform, new Vector3(0, 1.7f, 0), Vector3.one * .35f, new Color(.85f, .65f, .5f));
            var lod = g.AddComponent<LODGroup>(); // يختفي عن بعد
            lod.SetLODs(new[] { new LOD(.02f, g.GetComponentsInChildren<Renderer>()) });
            lod.RecalculateBounds();
            var w = g.AddComponent<Walker>();
            const float r = 29;
            w.path = new[] { c + new Vector3(-r, 0, -r), c + new Vector3(r, 0, -r), c + new Vector3(r, 0, r), c + new Vector3(-r, 0, r) };
            int from = index / 3;
            g.transform.position = w.path[from % 4];
            w.target = (from + 1) % 4;
        }

        void Update()
        {
            var to = path[target] - transform.position;
            if (to.magnitude < .2f) { target = (target + 1) % path.Length; return; }
            transform.rotation = Quaternion.LookRotation(to);
            transform.position = Vector3.MoveTowards(transform.position, path[target], 1.3f * Time.deltaTime);
        }
    }

    /// <summary>قطرات تتبع الكاميرا ويعاد استخدامها.</summary>
    public class Rain : MonoBehaviour
    {
        public bool On { get; private set; }
        Transform[] drops;

        void Awake()
        {
            drops = new Transform[220];
            for (int i = 0; i < drops.Length; i++)
            {
                drops[i] = Visuals.Box("Drop", transform, Vector3.zero, new Vector3(.015f, .5f, .015f), new Color(.65f, .75f, .9f)).transform;
                drops[i].position = new Vector3(Random.Range(-18f, 18f), Random.Range(0f, 14f), Random.Range(-18f, 18f));
                drops[i].gameObject.SetActive(false);
            }
        }

        public void Toggle() { On = !On; foreach (var d in drops) d.gameObject.SetActive(On); }

        void LateUpdate()
        {
            var cam = Camera.main;
            if (!On || cam == null) return;
            var centre = cam.transform.position + cam.transform.forward * 12;
            foreach (var d in drops)
            {
                var p = d.position + Vector3.down * 18 * Time.deltaTime;
                if (p.y < 0 || Mathf.Abs(p.x - centre.x) > 18 || Mathf.Abs(p.z - centre.z) > 18)
                    p = new Vector3(centre.x + Random.Range(-18f, 18f), Random.Range(8f, 14f), centre.z + Random.Range(-18f, 18f));
                d.position = p;
            }
        }
    }
}
