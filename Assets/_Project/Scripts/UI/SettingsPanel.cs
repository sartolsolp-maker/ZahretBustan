using System;
using UnityEngine;

namespace Zahret
{
    public static class SettingsPanel
    {
        static readonly Vector2 C = new Vector2(0.5f, 0.5f);

        public static GameObject Open(Transform parent, bool canReset, Action changed)
        {
            var root = UIFactory.Stretch(parent, new Color(0, 0.08f, 0.04f, 0.96f)).gameObject;
            var t = root.transform;
            var s = SaveSystem.Data;
            var size = new Vector2(760, 110);
            UIFactory.Label(t, C, new Vector2(0, 360), size, "الإعدادات", 64, Visuals.Gold);
            Toggle(t, 210, size, () => "التوجيه: " + (s.wheelSteering ? "مقود" : "أسهم"), () => s.wheelSteering = !s.wheelSteering, changed);
            Toggle(t, 80, size, () => "الإطارات في الثانية: " + s.targetFps, () => Application.targetFrameRate = s.targetFps = s.targetFps == 30 ? 60 : 30, changed);
            Toggle(t, -50, size, () => "دورة الليل والنهار: " + (s.dayNight ? "تعمل" : "متوقفة"), () => s.dayNight = !s.dayNight, changed);
            if (canReset)
            {
                bool armed = false;
                UnityEngine.UI.Image reset = null;
                reset = UIFactory.Button(t, C, new Vector2(0, -180), size, "مسح التقدم", () =>
                {
                    if (!armed) { armed = true; UIFactory.SetText(reset, "اضغط مرة أخرى لتأكيد المسح"); return; }
                    SaveSystem.ResetProgress();
                    UnityEngine.Object.Destroy(root);
                    if (changed != null) changed();
                });
            }
            UIFactory.Button(t, C, new Vector2(0, -340), size, "رجوع", () => UnityEngine.Object.Destroy(root));
            return root;
        }

        static void Toggle(Transform t, float y, Vector2 size, Func<string> text, Action flip, Action changed)
        {
            UnityEngine.UI.Image b = null;
            b = UIFactory.Button(t, C, new Vector2(0, y), size, text(), () =>
            {
                flip();
                SaveSystem.Write();
                UIFactory.SetText(b, text());
                if (changed != null) changed();
            });
        }
    }
}
