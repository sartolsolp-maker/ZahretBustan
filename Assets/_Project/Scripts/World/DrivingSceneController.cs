using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zahret
{
    public class DrivingSceneController : MonoBehaviour
    {
        public VanController Van { get; private set; }
        public CameraRig Rig { get; private set; }
        public float Minutes { get; private set; }
        Light sun;

        void Start()
        {
            var save = SaveSystem.Data;
            Time.timeScale = 1;
            DriveInput.Clear();
            Application.targetFrameRate = save.targetFps;
            var lights = CityBuilder.Build();
            var pos = save.hasProgress ? new Vector3(save.x, 0, save.z) : CityBuilder.HqSpawn;
            Van = VanController.Create(pos, save.hasProgress ? save.heading : 0);
            TrafficCar.Spawn(lights);
            Shops.Build();
            Places.Build();
            Extras.Build();
            Minutes = save.clockMinutes;

            sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;

            var cam = new GameObject("MainCamera") { tag = "MainCamera" };
            var c = cam.AddComponent<Camera>();
            c.clearFlags = CameraClearFlags.SolidColor;
            cam.AddComponent<AudioListener>();
            Rig = cam.AddComponent<CameraRig>();
            Rig.FirstPerson = save.firstPerson;
            Rig.Init(Van);
            ApplyLight();
            new GameObject("Cinematic").AddComponent<Cinematic>().Init(c);
            var map = new GameObject("Map").AddComponent<MapView>();
            map.Init(Van.transform);
            Visuals.Screen(Van.transform.Find("Model/Screen"), map.Texture); // ملاحة داخل المقصورة
            new GameObject("Hud").AddComponent<Hud>().Init(this, map);
        }

        void Update()
        {
            Minutes += Time.deltaTime; // ثانية حقيقية = دقيقة في اللعبة
            ApplyLight();
        }

        void ApplyLight()
        {
            float m = SaveSystem.Data.night ? 1320 : SaveSystem.Data.dayNight ? Minutes % 1440 : 600;
            float day = Mathf.Clamp01(Mathf.Sin((m - 360) / 720 * Mathf.PI) * 2); // الشروق 06:00 والغروب 18:00
            Surfaces.SetNight(1 - day);
            sun.intensity = 0.15f + day;
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(20, 60, day), (m - 720) * 0.25f, 0);
            RenderSettings.ambientLight = Color.Lerp(new Color(0.18f, 0.2f, 0.32f), new Color(0.55f, 0.57f, 0.6f), day);
            Camera.main.backgroundColor = Color.Lerp(new Color(0.05f, 0.07f, 0.16f), new Color(0.55f, 0.78f, 0.95f), day);
        }

        public void Persist()
        {
            if (Van == null) return;
            var s = SaveSystem.Data;
            s.hasProgress = true;
            s.x = Van.transform.position.x;
            s.z = Van.transform.position.z;
            s.heading = Van.transform.eulerAngles.y;
            s.clockMinutes = Minutes % 1440;
            s.firstPerson = Rig.FirstPerson;
            SaveSystem.Write();
        }

        public void ReturnHome()
        {
            Van.transform.SetPositionAndRotation(CityBuilder.HqSpawn, Quaternion.identity);
            var body = Van.GetComponent<Rigidbody>();
            body.position = CityBuilder.HqSpawn;
            body.rotation = Quaternion.identity;
        }

        public bool AtHq { get { return Vector3.Distance(Van.transform.position, CityBuilder.HqSpawn) < 30; } }

        public void EndDay()
        {
            SaveSystem.Data.state.EndDay();
            Minutes = 420;
            ReturnHome();
            Persist();
        }

        /// <summary>بعد تبديل السيارة أو طلائها يعاد تحميل المشهد من الحفظ.</summary>
        public void Reload() { Persist(); SceneManager.LoadScene("DrivingCity"); }

        public void ExitToMenu() { Persist(); Time.timeScale = 1; SceneManager.LoadScene("MainMenu"); }
        void OnApplicationPause(bool paused) { if (paused) Persist(); }
        void OnApplicationQuit() { Persist(); }
    }
}
