using UnityEngine;
using Zahret.Logic;

namespace Zahret
{
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public class VanController : MonoBehaviour
    {
        public VehicleConfig Config { get; private set; }
        public VanParts Parts { get; private set; }
        public float Speed { get; private set; }
        public int Gear { get; private set; }
        public bool DoorsOpen { get; private set; }
        public bool FirstPerson;
        Rigidbody body;
        float spin, doorAngle;

        public static VanController Create(Vector3 position, float heading)
        {
            var g = new GameObject("PlayerVan");
            g.transform.SetPositionAndRotation(position, Quaternion.Euler(0, heading, 0));
            var v = g.AddComponent<VanController>();
            v.Init(VehicleConfig.Current(SaveSystem.Data.state));
            foreach (int s in new[] { -1, 1 }) // حزم المصابيح الأمامية
                StreetDetail.Cone(g.transform, new Vector3(s * 0.7f, 1.1f, 3f), new Vector3(0, -0.08f, 1), 9, 1.6f);
            return v;
        }

        void Init(VehicleConfig config)
        {
            Config = config;
            Gear = 1;
            Parts = VanBuilder.Build(transform, config);
            VanBuilder.FillBoxes(Parts, config, SaveSystem.Data.state.cargo);
            var box = GetComponent<BoxCollider>();
            float back = 0.8f - config.cargoLength;
            box.center = new Vector3(0, 1.4f, (back + 2.85f) / 2);
            box.size = new Vector3(config.width, 2.2f, 2.85f - back);
            box.material = new PhysicsMaterial { dynamicFriction = 0, staticFriction = 0, frictionCombine = PhysicsMaterialCombine.Minimum };
            body = GetComponent<Rigidbody>();
            body.mass = config.massKg;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;
            body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        public void RefreshCargo() { VanBuilder.FillBoxes(Parts, Config, SaveSystem.Data.state.cargo); }

        void OnCollisionEnter(Collision hit)
        {
            float force = hit.relativeVelocity.magnitude;
            var car = SaveSystem.Data.state.Car;
            if (force > 4) car.condition = Mathf.Max(20, car.condition - force);
        }

        public void ToggleGear() { if (Mathf.Abs(Speed) < 0.5f) Gear = -Gear; }

        /// <summary>لا تفتح الأبواب إلا والفان متوقفة؛ وتمنع القيادة وهي مفتوحة.</summary>
        public bool ToggleDoors()
        {
            if (!DoorsOpen && Mathf.Abs(Speed) > 0.3f) return false;
            DoorsOpen = !DoorsOpen;
            return true;
        }

        void FixedUpdate()
        {
            float actual = Vector3.Dot(body.linearVelocity, transform.forward);
            if (Mathf.Abs(actual) < Mathf.Abs(Speed) - 2) Speed = actual; // اصطدام
            var car = SaveSystem.Data.state.Car;
            car.fuel = Mathf.Max(0, car.fuel - Mathf.Abs(Speed) * Time.fixedDeltaTime * 0.012f);
            Speed = DrivingMath.Step(Speed, DriveInput.Gas && !DoorsOpen && car.fuel > 0, DriveInput.Brake, Gear, Time.fixedDeltaTime,
                Config.maxForward * (0.5f + car.condition / 200), Config.maxReverse, Config.acceleration, Config.brakeDeceleration, Config.drag);
            // التوجيه يخف مع السرعة
            float radius = Config.turnRadius * (1 + Mathf.Abs(Speed) / 12);
            float yaw = DriveInput.Steer * Speed / radius * Mathf.Rad2Deg * Time.fixedDeltaTime;
            body.MoveRotation(body.rotation * Quaternion.Euler(0, yaw, 0));
            body.angularVelocity = Vector3.zero;
            body.linearVelocity = body.rotation * Vector3.forward * Speed;
        }

        void Update()
        {
            spin += Speed * Time.deltaTime / 0.45f * Mathf.Rad2Deg;
            foreach (var wheel in Parts.wheels) wheel.localRotation = Quaternion.Euler(spin, 0, 0);
            foreach (var pivot in Parts.frontPivots) pivot.localRotation = Quaternion.Euler(0, DriveInput.Steer * 28, 0);
            Parts.steeringWheel.localRotation = Quaternion.Euler(0, 0, -DriveInput.Steer * 120);
            Parts.needle.localRotation = Quaternion.Euler(0, 0, 100 - Mathf.Abs(Speed) / Config.maxForward * 200);
            doorAngle = Mathf.MoveTowards(doorAngle, DoorsOpen ? 105 : 0, 140 * Time.deltaTime);
            Parts.leftDoor.localRotation = Quaternion.Euler(0, doorAngle, 0);
            Parts.rightDoor.localRotation = Quaternion.Euler(0, -doorAngle, 0);
            if (Parts.exterior != null)
            {
                // النموذج الخارجي ثابت؛ للمقصورة ولفتح الصندوق نعرض المجسم المفصّل
                bool outside = !FirstPerson && doorAngle < 1;
                Parts.exterior.SetActive(outside);
                Parts.model.SetActive(!outside);
            }
        }
    }
}
