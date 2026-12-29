using UnityEngine;
using UnityEngine.UI;
using Zahret.Logic;

namespace Zahret
{
    public class Hud : MonoBehaviour
    {
        DrivingSceneController game;
        MapView map;
        RectTransform ui;
        Text clock, speed, cargo, toast, money;
        Image shopButton, navMarker;
        int nearShop = -1;
        bool rebuild, screenOpen;
        Image gear, doors, arrowsL, arrowsR, wheel, miniMarker, bigMarker;
        GameObject mapPanel, pausePanel;
        float toastUntil;
        Navigation nav;
        Text route;
        Image service;
        static readonly Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BL = Vector2.zero,
            BR = new Vector2(1, 0), C = new Vector2(0.5f, 0.5f), Top = new Vector2(0.5f, 1);

        public void Init(DrivingSceneController owner, MapView mapView)
        {
            game = owner;
            map = mapView;
            ui = UIFactory.Canvas("HudCanvas", 0);
            var dim = new Color(0, 0, 0, 0.55f);
            UIFactory.Button(ui, TL, new Vector2(30, -30), new Vector2(150, 110), "إيقاف", TogglePause, 32);
            clock = Info(TL, new Vector2(200, -30), 210, dim);
            speed = Info(TL, new Vector2(430, -30), 260, dim);
            money = Info(TR, new Vector2(-370, -30), 260, dim);
            cargo = Info(TR, new Vector2(-370, -150), 420, dim);

            var mini = UIFactory.Picture(ui, TR, new Vector2(-30, -30), new Vector2(310, 310), map.Texture);
            mini.gameObject.AddComponent<Button>().onClick.AddListener(ToggleMap);
            miniMarker = UIFactory.Panel(mini.transform, C, Vector2.zero, new Vector2(16, 28), Visuals.Gold);

            var side = new Vector2(1, 0.5f);
            var small = new Vector2(230, 90);
            UIFactory.Button(ui, side, new Vector2(-30, -200), small, "الإدارة", Manage, 34);
            UIFactory.Button(ui, side, new Vector2(-30, 100), small, "الكاميرا", NextCamera, 34);
            UIFactory.Button(ui, side, new Vector2(-30, 0), small, "الخريطة", ToggleMap, 34);
            doors = UIFactory.Button(ui, side, new Vector2(-30, -100), small, "فتح الصندوق", ToggleDoors, 34);
            UIFactory.Button(ui, new Vector2(0, 0.5f), new Vector2(30, 100), new Vector2(100, 90), "+", () => game.Rig.Zoom(-2), 50);
            UIFactory.Button(ui, new Vector2(0, 0.5f), new Vector2(30, 0), new Vector2(100, 90), "-", () => game.Rig.Zoom(2), 50);

            var mid = new Vector2(0, 0.5f);
            var key = new Vector2(120, 90);
            UIFactory.Button(ui, mid, new Vector2(150, 100), key, "غماز ◄", () => game.Van.Lights.ToggleLeft(), 28);
            UIFactory.Button(ui, mid, new Vector2(280, 100), key, "غماز ►", () => game.Van.Lights.ToggleRight(), 28);
            Hold(mid, new Vector2(150, 0), key, "بوق", v => DriveInput.TouchHorn = v);
            UIFactory.Button(ui, mid, new Vector2(280, 0), key, "الأنوار", NextLight, 28);
            UIFactory.Button(ui, mid, new Vector2(150, -100), key, "المطر", () => Extras.Rain.Toggle(), 28);
            arrowsL = Hold(BL, new Vector2(40, 40), new Vector2(230, 200), "◄", v => DriveInput.TouchLeft = v);
            arrowsR = Hold(BL, new Vector2(300, 40), new Vector2(230, 200), "►", v => DriveInput.TouchRight = v);
            wheel = UIFactory.Panel(ui, BL, new Vector2(60, 40), new Vector2(330, 330), new Color(0, 0, 0, 0.6f));
            wheel.gameObject.AddComponent<TouchWheelControl>();
            var tex = Resources.Load<Texture2D>("HUD/steering_wheel");
            if (tex) { wheel.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * .5f); wheel.color = Color.white; }
            // الدوران حول المركز
            wheel.rectTransform.pivot = C;
            wheel.rectTransform.anchoredPosition = new Vector2(225, 205);

            Hold(BR, new Vector2(-40, 40), new Vector2(200, 300), "بنزين", v => DriveInput.TouchGas = v);
            Hold(BR, new Vector2(-270, 40), new Vector2(230, 200), "فرامل", v => DriveInput.TouchBrake = v);
            gear = UIFactory.Button(ui, BR, new Vector2(-270, 260), new Vector2(230, 90), "D أمام", ToggleGear, 34);
            toast = UIFactory.Label(ui, Top, new Vector2(0, -170), new Vector2(900, 80), "", 40, Visuals.Gold);

            shopButton = UIFactory.Button(ui, new Vector2(0.5f, 0), new Vector2(0, 340), new Vector2(520, 110), "فتح المحل",
                () => Show(c => Screens.Customer(ui, nearShop, c)), 40);
            shopButton.gameObject.SetActive(false);
            BuildMapPanel();
            nav = new Navigation(mini.rectTransform, bigView);
            navMarker = UIFactory.Panel(mini.transform, C, Vector2.zero, new Vector2(20, 20), Color.red);
            navMarker.gameObject.SetActive(false);
            route = UIFactory.Label(ui, Top, new Vector2(0, -250), new Vector2(900, 60), "", 34, Color.white);
            service = UIFactory.Button(ui, new Vector2(0.5f, 0), new Vector2(0, 470), new Vector2(520, 100), "", UseService, 38);
            service.gameObject.SetActive(false);
            ApplySettings();
        }

        void Go(Vector3 to, string name)
        {
            nav.Set(to, name);
            navMarker.rectTransform.anchoredPosition = MapView.Project(to, 310);
            if (mapPanel.activeSelf) ToggleMap();
        }

        void UseService()
        {
            var p = game.Van.transform.position;
            if (Places.NearGas(p))
            {
                Toast(SaveSystem.Data.state.Refuel() ? "تمت تعبئة الوقود" : "الخزان ممتلئ أو الرصيد لا يكفي");
                game.Persist();
            }
            else Show(c => Screens.Showroom(ui, true, () => rebuild = true, c));
        }

        Text Info(Vector2 anchor, Vector2 pos, float width, Color bg)
        {
            var p = UIFactory.Panel(ui, anchor, pos, new Vector2(width, 100), bg);
            return UIFactory.Label(p.transform, C, Vector2.zero, p.rectTransform.sizeDelta, "", 38, Color.white);
        }

        Image Hold(Vector2 anchor, Vector2 pos, Vector2 size, string text, System.Action<bool> changed)
        {
            var b = UIFactory.Button(ui, anchor, pos, size, text, null, 48);
            b.gameObject.AddComponent<HoldButton>().changed = changed;
            return b;
        }

        RectTransform bigView;

        void Place(Transform view, Vector3 pos, string name, float width)
        {
            var title = name.Length < 3 ? "زبون " + name : name;
            UIFactory.Button(view, C, MapView.Project(pos, 880), new Vector2(width, 55), name, () => Go(pos, title), 26);
        }

        void BuildMapPanel()
        {
            mapPanel = UIFactory.Stretch(ui, new Color(0, 0.08f, 0.04f, 0.96f)).gameObject;
            var view = UIFactory.Picture(mapPanel.transform, C, new Vector2(0, -20), new Vector2(880, 880), map.Texture);
            UIFactory.Label(mapPanel.transform, Top, new Vector2(0, -10), new Vector2(900, 80), "خريطة المدينة", 48, Visuals.Gold);
            var hq = MapView.Project(CityBuilder.HqSpawn, 880);
            bigView = view.rectTransform;
            view.gameObject.AddComponent<MapTap>().picked = p => Go(p, "الوجهة المحددة");
            string[] quarters = { "حي المقر", "الحي الجنوبي", "الحي الشمالي", "حي المعرض" };
            for (int i = 0; i < 4; i++)
                UIFactory.Label(view.transform, C, MapView.Project(new Vector3(i % 2 == 0 ? -40 : 40, 0, i < 2 ? -40 : 40), 880), new Vector2(200, 40), quarters[i], 28, Color.cyan);
            Place(view.transform, Places.Warehouse, "المستودع", 170);
            Place(view.transform, Places.Showroom, "المعرض", 140);
            foreach (var g in Places.Gas) Place(view.transform, g, "وقود", 90);
            for (int i = 0; i < Shops.Positions.Length; i++)
                Place(view.transform, Shops.Positions[i], (i + 1).ToString(), 55);
            bigMarker = UIFactory.Panel(view.transform, C, Vector2.zero, new Vector2(20, 36), Visuals.Gold);
            bigMarker.raycastTarget = false;
            UIFactory.Button(mapPanel.transform, BL, new Vector2(40, 40), new Vector2(330, 110), "إلغاء المسار", () => { nav.Clear(); ToggleMap(); }, 34);
            UIFactory.Button(mapPanel.transform, BR, new Vector2(-40, 40), new Vector2(260, 110), "إغلاق", ToggleMap);
            mapPanel.SetActive(false);
        }

        /// <summary>يفتح شاشة إدارة ويوقف الوقت حتى إغلاقها.</summary>
        void Show(System.Action<System.Action> open)
        {
            screenOpen = true;
            Time.timeScale = 0;
            DriveInput.Clear();
            open(() =>
            {
                screenOpen = false;
                Time.timeScale = pausePanel != null ? 0 : 1;
                game.Van.RefreshCargo();
                game.Persist();
                if (rebuild) game.Reload();
            });
        }

        void Manage()
        {
            var menu = UIFactory.Stretch(ui, new Color(0, 0.08f, 0.04f, 0.96f)).gameObject;
            var t = menu.transform;
            var size = new Vector2(620, 110);
            System.Action<float, string, System.Action<System.Action>> item = (y, text, open) =>
                UIFactory.Button(t, C, new Vector2(0, y), size, text, () => { Destroy(menu); Show(open); });
            item(330, "المستودع والبضائع", c => Screens.Warehouse(ui, game.AtHq, c));
            item(200, "الزبائن", c => Screens.Customers(ui, i => Go(Shops.Positions[i], "زبون " + (i + 1)), c));
            item(70, "المناطق والجدول", c => Screens.Districts(ui, c));
            item(-60, "معرض السيارات", c => Screens.Showroom(ui, game.AtHq, () => rebuild = true, c));
            item(-190, "حسابات الشركة", c => Screens.Accounts(ui, game.AtHq ? (System.Action)game.EndDay : null, c));
            UIFactory.Button(t, C, new Vector2(0, -340), size, "رجوع", () => Destroy(menu));
        }

        void ToggleMap() { mapPanel.SetActive(!mapPanel.activeSelf); DriveInput.Clear(); }

        void NextCamera() { game.Rig.Toggle(); Toast("الكاميرا: " + game.Rig.ViewName); }

        void NextLight()
        {
            game.Van.Lights.NextMode();
            Toast(new[] { "الأنوار مطفأة", "إضاءة ضعيفة", "إضاءة قوية" }[game.Van.Lights.Mode]);
        }

        void ToggleGear()
        {
            game.Van.ToggleGear();
            UIFactory.SetText(gear, game.Van.Gear > 0 ? "D أمام" : "R خلف");
        }

        void ToggleDoors()
        {
            if (!game.Van.ToggleDoors()) { Toast("أوقف السيارة أولاً"); return; }
            UIFactory.SetText(doors, game.Van.DoorsOpen ? "إغلاق الصندوق" : "فتح الصندوق");
            if (game.Van.DoorsOpen) Toast("الصندوق مفتوح - أغلقه للانطلاق");
        }

        void Toast(string text) { toast.text = ArabicText.Fix(text); toastUntil = Time.unscaledTime + 2.5f; }

        void TogglePause()
        {
            if (pausePanel != null) { Destroy(pausePanel); pausePanel = null; Time.timeScale = 1; return; }
            Time.timeScale = 0;
            DriveInput.Clear();
            game.Persist();
            pausePanel = UIFactory.Stretch(ui, new Color(0, 0.08f, 0.04f, 0.94f)).gameObject;
            var t = pausePanel.transform;
            var size = new Vector2(620, 120);
            UIFactory.Button(t, C, new Vector2(0, 220), size, "متابعة", TogglePause);
            UIFactory.Button(t, C, new Vector2(0, 70), size, "الإعدادات", () => SettingsPanel.Open(t, false, ApplySettings));
            UIFactory.Button(t, C, new Vector2(0, -80), size, "العودة إلى المقر", () => { game.ReturnHome(); TogglePause(); });
            UIFactory.Button(t, C, new Vector2(0, -230), size, "حفظ والقائمة الرئيسية", game.ExitToMenu);
        }

        void ApplySettings()
        {
            bool w = SaveSystem.Data.wheelSteering;
            wheel.gameObject.SetActive(w);
            arrowsL.gameObject.SetActive(!w);
            arrowsR.gameObject.SetActive(!w);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && !screenOpen) TogglePause();
            if (pausePanel == null && !screenOpen)
            {
                if (Input.GetKeyDown(KeyCode.C)) NextCamera();
                if (Input.GetKeyDown(KeyCode.L)) NextLight();
                if (Input.GetKeyDown(KeyCode.Q)) game.Van.Lights.ToggleLeft();
                if (Input.GetKeyDown(KeyCode.E)) game.Van.Lights.ToggleRight();
                if (Input.GetKeyDown(KeyCode.M)) ToggleMap();
                if (Input.GetKeyDown(KeyCode.O)) ToggleDoors();
                if (Input.GetKeyDown(KeyCode.R)) ToggleGear();
            }
            var van = game.Van;
            clock.text = DrivingMath.ClockText(game.Minutes);
            speed.text = ArabicText.Fix(Mathf.RoundToInt(Mathf.Abs(van.Speed) * 3.6f) + " كم/س");
            var g = SaveSystem.Data.state;
            money.text = "$" + g.money;
            cargo.text = ArabicText.Fix("طرود " + g.Parcels + "/" + g.MaxParcels + " | وقود " + (int)g.Car.fuel);
            if (g.Car.fuel <= 0) Toast("نفد الوقود - من الإيقاف عد إلى المقر وعبّئ");
            nearShop = Mathf.Abs(van.Speed) < 0.5f ? Shops.Near(van.transform.position) : -1;
            shopButton.gameObject.SetActive(nearShop >= 0 && !screenOpen);
            if (nav.Tick(van.transform.position, van.Speed)) Toast("وصلت إلى الوجهة");
            navMarker.gameObject.SetActive(nav.Active);
            route.text = ArabicText.Fix(nav.Info);
            bool gas = Places.NearGas(van.transform.position);
            bool show = Mathf.Abs(van.Speed) < 0.5f && !screenOpen && (gas || Vector3.Distance(van.transform.position, Places.Showroom) < 14);
            service.gameObject.SetActive(show);
            if (show) UIFactory.SetText(service, gas ? "تعبئة الوقود" : "دخول المعرض");
            Mark(miniMarker, 310);
            Mark(bigMarker, 880);
            if (Time.unscaledTime > toastUntil) toast.text = "";
        }

        void Mark(Image marker, float size)
        {
            marker.rectTransform.anchoredPosition = MapView.Project(map.Target.position, size);
            marker.rectTransform.localRotation = Quaternion.Euler(0, 0, -map.Target.eulerAngles.y);
        }
    }
}
