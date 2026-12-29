using UnityEngine;

namespace Zahret
{
    public class CameraRig : MonoBehaviour
    {
        public bool FirstPerson;
        static readonly string[] Names = { "المقصورة", "خلفية", "خلفية بعيدة", "علوية", "جانبية" };
        int view = 1;
        public string ViewName { get { return Names[view]; } }
        Camera cam;
        VanController van;
        float distance = 10, pinch;

        public void Init(VanController target)
        {
            van = target;
            cam = GetComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 350;
            view = FirstPerson ? 0 : 1;
            Snap();
        }

        public void Zoom(float delta) { distance = Mathf.Clamp(distance + delta, 6, 18); }
        public void Toggle() { view = (view + 1) % Names.Length; FirstPerson = view == 0; Snap(); }
        void Snap() { Place(1); }

        void LateUpdate()
        {
            if (van == null) return;
            if (Input.touchCount == 2 && !FirstPerson)
            {
                float d = Vector2.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
                // لا تعتبر إصبعي الدواسة والتوجيه تقريباً
                bool free = !DriveInput.Gas && !DriveInput.Brake && DriveInput.Steer == 0;
                if (pinch > 0 && free) Zoom((pinch - d) * 0.02f);
                pinch = d;
            }
            else pinch = 0;
            Place(1 - Mathf.Exp(-6 * Time.deltaTime));
        }

        void Place(float t)
        {
            var v = van.transform;
            van.FirstPerson = FirstPerson;
            if (FirstPerson)
            {
                cam.fieldOfView = 68;
                transform.SetPositionAndRotation(v.TransformPoint(VanParts.DriverEye), v.rotation * Quaternion.Euler(7, 0, 0));
                return;
            }
            cam.fieldOfView = 60;
            var pos = v.position - v.forward * distance + Vector3.up * (distance * 0.45f);
            if (view == 2) pos = v.position - v.forward * distance * 2 + Vector3.up * distance;
            if (view == 3) pos = v.position - v.forward * 2 + Vector3.up * distance * 3;
            if (view == 4) pos = v.position + v.right * distance + Vector3.up * 3;
            transform.position = Vector3.Lerp(transform.position, pos, t);
            transform.LookAt(v.position + Vector3.up * 2);
        }
    }
}
