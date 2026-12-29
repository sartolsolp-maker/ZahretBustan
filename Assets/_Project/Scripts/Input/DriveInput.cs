using UnityEngine;

namespace Zahret
{
    /// <summary>يجمع اللمس ولوحة المفاتيح (للتجربة داخل المحرر).</summary>
    public static class DriveInput
    {
        public static bool TouchGas, TouchBrake, TouchLeft, TouchRight, TouchHorn;
        public static bool Horn { get { return TouchHorn || Input.GetKey(KeyCode.H); } }
        public static float TouchWheel;
        public static bool Gas { get { return TouchGas || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow); } }
        public static bool Brake { get { return TouchBrake || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.Space); } }
        public static float Steer
        {
            get
            {
                float s = TouchWheel + (TouchRight ? 1 : 0) - (TouchLeft ? 1 : 0);
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) s += 1;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) s -= 1;
                return Mathf.Clamp(s, -1, 1);
            }
        }
        public static void Clear() { TouchGas = TouchBrake = TouchLeft = TouchRight = TouchHorn = false; TouchWheel = 0; }
    }
}
