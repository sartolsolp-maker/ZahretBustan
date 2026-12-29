using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zahret.Logic;

namespace Zahret
{
    public static class Places
    {
        public static readonly Vector3 Warehouse = new Vector3(-25, 0, -55), Showroom = new Vector3(40, 0, 68);
        public static readonly Vector3[] Gas = { new Vector3(90, 0, -40), new Vector3(-90, 0, 40) };

        public static void Build()
        {
            var root = new GameObject("Places").transform;
            foreach (var p in Gas)
            {
                var g = Visuals.Group("GasStation", root, p);
                Visuals.Box("Roof", g, new Vector3(0, 4, 0), new Vector3(7, .4f, 10), new Color(.85f, .1f, .08f));
                foreach (int z in new[] { -4, 4 }) Visuals.Box("Post", g, new Vector3(2, 2, z), new Vector3(.3f, 4, .3f), Visuals.White, true);
                foreach (int z in new[] { -2, 2 }) Visuals.Box("Pump", g, new Vector3(2, .8f, z), new Vector3(.7f, 1.6f, .7f), Visuals.Gold, true);
            }
            var s = Visuals.Group("Showroom", root, new Vector3(40, 0, 40));
            Visuals.Box("Hall", s, new Vector3(0, 2.5f, 0), new Vector3(22, 5, 12), new Color(.35f, .55f, .7f), true);
            Visuals.Box("Band", s, new Vector3(0, 5.2f, 0), new Vector3(23, .6f, 13), Visuals.Green);
        }

        public static bool NearGas(Vector3 p) { foreach (var g in Gas) if (Vector3.Distance(p, g) < 14) return true; return false; }
    }

    /// <summary>الوجهة والمسار على الخريطتين.</summary>
    public class Navigation
    {
        public bool Active { get; private set; }
        public string Name { get; private set; }
        public string Info { get; private set; }
        Vector3 dest;
        float next;
        readonly RectTransform mini, big;
        readonly List<Image> miniLines = new List<Image>(), bigLines = new List<Image>();

        public Navigation(RectTransform miniMap, RectTransform bigMap) { mini = miniMap; big = bigMap; Info = ""; }

        public void Set(Vector3 to, string name) { dest = to; Name = name; Active = true; next = 0; }
        public void Clear() { Active = false; Info = ""; Draw(mini, miniLines, null, 0, 0); Draw(big, bigLines, null, 0, 0); }

        /// <returns>true عند الوصول.</returns>
        public bool Tick(Vector3 car, float speed)
        {
            if (!Active) return false;
            if (Vector3.Distance(car, dest) < 14) { Clear(); return true; }
            if (Time.unscaledTime < next) return false;
            next = Time.unscaledTime + .4f;
            var path = RoadGraph.Route(new Pt(car.x, car.z), new Pt(dest.x, dest.z));
            float metres = RoadGraph.Length(path);
            int seconds = Mathf.CeilToInt(metres / Mathf.Max(Mathf.Abs(speed), 8));
            Info = Name + " | " + Mathf.RoundToInt(metres) + " م | " + seconds + " ثانية";
            Draw(mini, miniLines, path, mini.sizeDelta.x, 6);
            Draw(big, bigLines, path, big.sizeDelta.x, 12);
            return false;
        }

        static void Draw(RectTransform map, List<Image> pool, List<Pt> path, float size, float width)
        {
            int used = path == null ? 0 : path.Count - 1;
            while (pool.Count < used)
            {
                var line = UIFactory.Panel(map, Vector2.one * .5f, Vector2.zero, Vector2.one, new Color(.1f, .8f, 1f));
                line.raycastTarget = false;
                line.transform.SetSiblingIndex(0);
                pool.Add(line);
            }
            for (int i = 0; i < pool.Count; i++)
            {
                pool[i].gameObject.SetActive(i < used);
                if (i >= used) continue;
                var a = MapView.Project(new Vector3(path[i].x, 0, path[i].z), size);
                var b = MapView.Project(new Vector3(path[i + 1].x, 0, path[i + 1].z), size);
                var r = pool[i].rectTransform;
                r.anchoredPosition = (a + b) / 2;
                r.sizeDelta = new Vector2((b - a).magnitude + width, width);
                r.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
            }
        }
    }

    /// <summary>لمس الخريطة الكبيرة لتحديد وجهة.</summary>
    public class MapTap : MonoBehaviour, IPointerClickHandler
    {
        public Action<Vector3> picked;
        public void OnPointerClick(PointerEventData e)
        {
            var r = (RectTransform)transform;
            Vector2 p;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(r, e.position, e.pressEventCamera, out p)) return;
            p = (p - r.rect.center) * (CityBuilder.Half * 2 / r.rect.width);
            var road = RoadGraph.Access(new Pt(p.x, p.y));
            picked(new Vector3(road.x, 0, road.z));
        }
    }
}
