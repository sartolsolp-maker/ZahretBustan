using System;

namespace Zahret.Logic
{
    public static class DrivingMath
    {
        /// <summary>السرعة بالمتر/ثانية، موجبة للأمام. gear = +1 أو -1.</summary>
        public static float Step(float speed, bool gas, bool brake, int gear, float dt,
            float maxForward, float maxReverse, float accel, float brakeDecel, float drag)
        {
            if (brake) return Toward(speed, 0, brakeDecel * dt);
            if (!gas) return Toward(speed, 0, drag * dt);
            if (speed * gear < 0) return Toward(speed, 0, brakeDecel * dt);
            return Toward(speed, gear > 0 ? maxForward : -maxReverse, accel * dt);
        }

        public static float Toward(float v, float target, float max)
        {
            return Math.Abs(target - v) <= max ? target : v + Math.Sign(target - v) * max;
        }

        public static string ClockText(float minutes)
        {
            int m = ((int)minutes % 1440 + 1440) % 1440;
            return (m / 60).ToString("00") + ":" + (m % 60).ToString("00");
        }
    }

    public enum Signal { Green, Yellow, Red }

    public static class TrafficCycle
    {
        public const float Green = 10f, Yellow = 2f, Period = 2 * (Green + Yellow);
        public static Signal State(float time, bool northSouth)
        {
            float t = (time + (northSouth ? 0 : Green + Yellow)) % Period;
            return t < Green ? Signal.Green : t < Green + Yellow ? Signal.Yellow : Signal.Red;
        }
    }

    /// <summary>غلاف ملف الحفظ: إصدار + CRC32 + البيانات.</summary>
    public static class SaveCodec
    {
        const string Magic = "ZB1";

        public static uint Crc32(string s)
        {
            uint crc = 0xFFFFFFFF;
            foreach (byte b in System.Text.Encoding.UTF8.GetBytes(s))
            {
                crc ^= b;
                for (int i = 0; i < 8; i++) crc = (crc >> 1) ^ (0xEDB88320u & (uint)-(int)(crc & 1));
            }
            return ~crc;
        }

        public static string Encode(string json) { return Magic + "|" + Crc32(json).ToString("X8") + "|" + json; }

        public static bool TryDecode(string file, out string json)
        {
            json = null;
            if (file == null) return false;
            var p = file.Split(new[] { '|' }, 3);
            if (p.Length != 3 || p[0] != Magic || p[1] != Crc32(p[2]).ToString("X8")) return false;
            json = p[2];
            return true;
        }
    }
}
