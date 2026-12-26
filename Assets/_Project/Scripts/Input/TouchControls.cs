using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Zahret
{
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public Action<bool> changed;
        public void OnPointerDown(PointerEventData e) { changed(true); }
        public void OnPointerUp(PointerEventData e) { changed(false); }
        void OnDisable() { if (changed != null) changed(false); }
    }

    /// <summary>مقود لمسي: السحب أفقياً يحدد مقدار الانعطاف.</summary>
    public class TouchWheelControl : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        float startX;
        public void OnPointerDown(PointerEventData e) { startX = e.position.x; }
        public void OnDrag(PointerEventData e) { Set((e.position.x - startX) / (Screen.width * 0.09f)); }
        public void OnPointerUp(PointerEventData e) { Set(0); }
        void OnDisable() { Set(0); }
        void Set(float v)
        {
            DriveInput.TouchWheel = Mathf.Clamp(v, -1, 1);
            transform.localRotation = Quaternion.Euler(0, 0, -DriveInput.TouchWheel * 100);
        }
    }
}
