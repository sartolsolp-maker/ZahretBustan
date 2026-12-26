using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zahret.Logic;

namespace Zahret
{
    public static class UIFactory
    {
        static Font font;

        public static RectTransform Canvas(string name, int order)
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            var g = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = g.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = order;
            var s = g.GetComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.matchWidthOrHeight = 0.5f;
            // المنطقة الآمنة (نوتش الهاتف)
            var safe = Rect("SafeArea", g.transform, Vector2.zero, Vector2.zero);
            var a = Screen.safeArea;
            safe.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height);
            safe.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height);
            return safe;
        }

        static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            return r;
        }

        /// <summary>anchor: (0,0) أسفل اليسار ... (1,1) أعلى اليمين؛ pos إزاحة للداخل.</summary>
        static RectTransform Anchored(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var r = Rect(name, parent, Vector2.zero, size);
            r.anchorMin = r.anchorMax = r.pivot = anchor;
            r.anchoredPosition = pos;
            return r;
        }

        public static Image Panel(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var i = Anchored("Panel", parent, anchor, pos, size).gameObject.AddComponent<Image>();
            i.color = color;
            return i;
        }

        public static Image Stretch(Transform parent, Color color)
        {
            var i = Panel(parent, Vector2.zero, Vector2.zero, Vector2.zero, color);
            i.rectTransform.anchorMax = Vector2.one;
            return i;
        }

        public static RawImage Picture(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Texture texture)
        {
            var i = Anchored("Picture", parent, anchor, pos, size).gameObject.AddComponent<RawImage>();
            i.texture = texture;
            return i;
        }

        public static Text Label(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string text, int fontSize, Color color)
        {
            if (font == null) font = Resources.Load<Font>("Fonts/DejaVuSans-Bold");
            var t = Anchored("Label", parent, anchor, pos, size).gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = ArabicText.Fix(text);
            return t;
        }

        public static Image Button(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string text, Action onClick, int fontSize = 40)
        {
            var i = Panel(parent, anchor, pos, size, new Color(Visuals.Green.r, Visuals.Green.g, Visuals.Green.b, 0.88f));
            var b = i.gameObject.AddComponent<Button>();
            if (onClick != null) b.onClick.AddListener(() => onClick());
            var half = new Vector2(0.5f, 0.5f);
            Label(i.transform, half, Vector2.zero, size, text, fontSize, Color.white);
            return i;
        }

        public static void SetText(Component button, string text) { button.GetComponentInChildren<Text>().text = ArabicText.Fix(text); }
    }
}
