using UnityEngine;

namespace Zahret
{
    [CreateAssetMenu(menuName = "Zahret/Vehicle Config")]
    public class VehicleConfig : ScriptableObject
    {
        public string displayName = "فان زهرة بستان";
        public int type;
        public float width = 2.1f;
        public float cargoLength = 3.3f;
        public float cargoHeight = 2.0f;
        public float massKg = 2200;
        public float maxForward = 19;   // م/ث
        public float maxReverse = 5;
        public float acceleration = 4;
        public float brakeDeceleration = 11;
        public float drag = 1.5f;
        public float turnRadius = 7;
        [Tooltip("اختياري: نموذج بديل للمجسمات المؤقتة (يبقى التصادم والتحكم كما هما)")]
        public GameObject modelOverride;

        /// <summary>إعدادات السيارة المختارة من الكتالوج مع الترقيات.</summary>
        public static VehicleConfig Current(Zahret.Logic.GameState g)
        {
            var c = Instantiate(Load());
            var d = Zahret.Logic.Catalog.Vehicles[g.current];
            c.type = g.current;
            c.width = d.Width; c.cargoLength = d.CargoLength; c.cargoHeight = d.CargoHeight;
            c.maxForward = d.MaxSpeed + 2 * g.Car.speedLevel;
            if (g.current > 0) c.modelOverride = null;
            return c;
        }

        public static VehicleConfig Load()
        {
            var c = Resources.Load<VehicleConfig>("VanConfig");
            return c != null ? c : CreateInstance<VehicleConfig>();
        }
    }
}
