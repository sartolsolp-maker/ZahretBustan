using System;
using System.IO;
using UnityEngine;
using Zahret.Logic;

namespace Zahret
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public bool hasProgress;
        public float x, z, heading;
        public float clockMinutes = 420; // 07:00
        public GameState state = new GameState();
        public bool firstPerson;
        public bool wheelSteering = true;
        public bool dayNight = true;
        public int targetFps = 30;
        public bool effects = true, night;
    }

    public static class SaveSystem
    {
        static SaveData data;
        static string FilePath { get { return Path.Combine(Application.persistentDataPath, "save.zb"); } }
        public static SaveData Data { get { if (data == null) data = Read(FilePath) ?? Read(FilePath + ".bak") ?? new SaveData(); return data; } }

        static SaveData Read(string path)
        {
            try
            {
                string json;
                if (!File.Exists(path) || !SaveCodec.TryDecode(File.ReadAllText(path), out json)) return null;
                var d = JsonUtility.FromJson<SaveData>(json);
                return d != null && d.version == 1 ? d : null;
            }
            catch (Exception e) { Debug.LogWarning("تعذر قراءة الحفظ: " + e.Message); return null; }
        }

        public static void Write()
        {
            try
            {
                string tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, SaveCodec.Encode(JsonUtility.ToJson(Data)));
                if (File.Exists(FilePath)) File.Copy(FilePath, FilePath + ".bak", true);
                File.Copy(tmp, FilePath, true);
                File.Delete(tmp);
            }
            catch (Exception e) { Debug.LogError("تعذر الحفظ: " + e.Message); }
        }

        public static void ResetProgress()
        {
            var old = Data;
            data = new SaveData { wheelSteering = old.wheelSteering, dayNight = old.dayNight, targetFps = old.targetFps, effects = old.effects, night = old.night };
            Write();
        }
    }
}
