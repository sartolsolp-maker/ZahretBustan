using UnityEngine;

namespace Zahret
{
    /// <summary>الغمازات ومصابيح الفرامل والأنوار الأمامية (إطفاء/ضعيف/قوي) والبوق.</summary>
    public class VanLights : MonoBehaviour
    {
        public bool Left { get; private set; }
        public bool Right { get; private set; }
        public int Mode { get; private set; }
        Renderer[] brake = new Renderer[2], left = new Renderer[2], right = new Renderer[2];
        Light[] head = new Light[2];
        Transform beams;
        Material off, red, amber;
        AudioSource horn;

        public void Init(VehicleConfig c)
        {
            off = Visuals.Mat(new Color(.25f, .08f, .06f));
            red = Lit(new Color(3f, .05f, .02f));
            amber = Lit(new Color(3f, 1.4f, 0f));
            float back = .8f - c.cargoLength - .06f, x = c.width * .42f;
            for (int i = 0; i < 2; i++)
            {
                float z = i == 0 ? 2.9f : back;
                left[i] = Lamp(new Vector3(-x - .08f, .95f, z));
                right[i] = Lamp(new Vector3(x + .08f, .95f, z));
                int s = i == 0 ? -1 : 1;
                brake[i] = Lamp(new Vector3(s * (x - .15f), .75f, back));
                var l = new GameObject("HeadLight").AddComponent<Light>();
                l.transform.SetParent(transform, false);
                l.transform.localPosition = new Vector3(s * .65f, 1.05f, 2.95f);
                l.transform.localRotation = Quaternion.Euler(6, 0, 0);
                l.type = LightType.Spot; l.spotAngle = 60; l.color = new Color(1f, .95f, .8f);
                head[i] = l;
            }
            beams = Visuals.Group("Beams", transform, Vector3.zero);
            foreach (int s in new[] { -1, 1 })
                StreetDetail.Cone(beams, new Vector3(s * .7f, 1.1f, 3f), new Vector3(0, -.08f, 1), 9, 1.6f);
            // صوت البوق يولَّد بالكود: نغمتان
            const int rate = 22050;
            var data = new float[rate];
            for (int n = 0; n < rate; n++)
                data[n] = .25f * (Mathf.Sin(2 * Mathf.PI * 400 * n / rate) + Mathf.Sin(2 * Mathf.PI * 500 * n / rate));
            var clip = AudioClip.Create("Horn", rate, 1, rate, false);
            clip.SetData(data, 0);
            horn = gameObject.AddComponent<AudioSource>();
            horn.clip = clip; horn.loop = true; horn.playOnAwake = false;
            Apply();
        }

        static Material Lit(Color c)
        {
            var m = new Material(Resources.Load<Material>("BaseUnlit"));
            m.color = c;
            return m;
        }

        Renderer Lamp(Vector3 p)
        {
            var r = Visuals.Box("Lamp", transform, p, new Vector3(.18f, .14f, .06f), Color.black).GetComponent<Renderer>();
            r.sharedMaterial = off;
            return r;
        }

        public void ToggleLeft() { Left = !Left; Right = false; }
        public void ToggleRight() { Right = !Right; Left = false; }
        public void NextMode() { Mode = (Mode + 1) % 3; Apply(); }

        void Apply()
        {
            foreach (var l in head) { l.enabled = Mode > 0; l.intensity = Mode == 2 ? 6 : 2.5f; l.range = Mode == 2 ? 40 : 18; }
            beams.gameObject.SetActive(Mode > 0);
        }

        void Update()
        {
            bool blink = Time.time % .8f < .4f;
            foreach (var r in left) r.sharedMaterial = Left && blink ? amber : off;
            foreach (var r in right) r.sharedMaterial = Right && blink ? amber : off;
            foreach (var r in brake) r.sharedMaterial = DriveInput.Brake ? red : off;
            bool sound = DriveInput.Horn && Time.timeScale > 0;
            if (sound && !horn.isPlaying) horn.Play();
            else if (!sound && horn.isPlaying) horn.Stop();
        }
    }
}
