using UnityEngine;

namespace Zahret
{
    /// <summary>كاميرا علوية ترسم المدينة في صورة للخريطة المصغرة والكبيرة.</summary>
    public class MapView : MonoBehaviour
    {
        public RenderTexture Texture { get; private set; }
        public Transform Target { get; private set; }
        Camera cam;

        public void Init(Transform target)
        {
            Target = target;
            Texture = new RenderTexture(512, 512, 16);
            cam = gameObject.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = CityBuilder.Half;
            cam.transform.SetPositionAndRotation(new Vector3(0, 120, 0), Quaternion.Euler(90, 0, 0));
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.targetTexture = Texture;
        }

        void Update() { cam.enabled = Time.frameCount % 15 == 0; } // توفير للأداء

        /// <summary>موضع عنصر على صورة خريطة عرضها size.</summary>
        public static Vector2 Project(Vector3 world, float size) { return new Vector2(world.x, world.z) * (size / (CityBuilder.Half * 2)); }

        void OnDestroy() { if (Texture != null) Texture.Release(); }
    }
}
