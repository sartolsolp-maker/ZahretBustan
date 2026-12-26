using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zahret
{
    public class MainMenu : MonoBehaviour
    {
        Transform van;

        void Start()
        {
            Time.timeScale = 1;
            var cam = new GameObject("MenuCamera") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.78f, 0.95f);
            cam.transform.position = new Vector3(0, 4, 11);
            cam.transform.LookAt(new Vector3(0, 1.3f, 0));
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(40, 200, 0);
            Visuals.Box("Floor", transform, new Vector3(0, -0.5f, 0), new Vector3(60, 1, 60), new Color(0.45f, 0.45f, 0.47f));
            van = Visuals.Group("ShowVan", transform, Vector3.zero);
            VanBuilder.Build(van, VehicleConfig.Current(SaveSystem.Data.state));

            var ui = UIFactory.Canvas("MenuCanvas", 0);
            var right = new Vector2(1, 0.5f);
            var size = new Vector2(560, 130);
            UIFactory.Picture(ui, right, new Vector2(-170, 290), new Vector2(440, 330), Resources.Load<Texture2D>("logo"));
            UIFactory.Label(ui, new Vector2(0, 1), new Vector2(60, -50), new Vector2(900, 100), "مندوب المبيعات", 76, Visuals.Green);
            UIFactory.Button(ui, right, new Vector2(-110, 20), size, SaveSystem.Data.hasProgress ? "متابعة العمل" : "بدء العمل",
                () => SceneManager.LoadScene("DrivingCity"), 52);
            UIFactory.Button(ui, right, new Vector2(-110, -130), size, "الإعدادات",
                () => SettingsPanel.Open(ui, true, () => { if (!SaveSystem.Data.hasProgress) SceneManager.LoadScene("MainMenu"); }));
            UIFactory.Button(ui, right, new Vector2(-110, -280), size, "خروج", Application.Quit);

            // أقسام الإدارة (تعمل على آخر موضع محفوظ للفان)
            var save = SaveSystem.Data;
            bool atHq = !save.hasProgress || Vector3.Distance(new Vector3(save.x, 0, save.z), CityBuilder.HqSpawn) < 30;
            System.Action<float, string, System.Action> item = (y, text, open) =>
                UIFactory.Button(ui, new Vector2(0, 0.5f), new Vector2(60, y), new Vector2(460, 110), text, open);
            System.Action reload = () => SceneManager.LoadScene("MainMenu");
            item(200, "المستودع والبضائع", () => Screens.Warehouse(ui, atHq, null));
            item(75, "الزبائن", () => Screens.Customers(ui, null, null));
            item(-50, "المناطق والجدول", () => Screens.Districts(ui, null));
            item(-175, "معرض السيارات", () => Screens.Showroom(ui, atHq, null, reload));
            item(-300, "حسابات الشركة", () => Screens.Accounts(ui, atHq ? (System.Action)EndDay : null, null));
        }

        void EndDay()
        {
            var save = SaveSystem.Data;
            save.state.EndDay();
            save.clockMinutes = 420;
            save.hasProgress = false; // يبدأ اليوم التالي من المقر
            SaveSystem.Write();
        }

        void Update()
        {
            van.Rotate(0, 8 * Time.deltaTime, 0);
            if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
        }
    }
}
