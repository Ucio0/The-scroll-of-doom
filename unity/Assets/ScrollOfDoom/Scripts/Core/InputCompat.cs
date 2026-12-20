using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ScrollOfDoom
{
    /// Keyboard input. Uses the Input System package whenever it is enabled (it is a core package in
    /// Unity 6.7), and falls back to the legacy Input Manager otherwise.
    public static class InputCompat
    {
#if ENABLE_INPUT_SYSTEM
        static bool Down(params Key[] keys)
        {
            var k = Keyboard.current;
            if (k == null) return false;
            foreach (var key in keys) if (k[key].wasPressedThisFrame) return true;
            return false;
        }
        public static bool ScrollPressed => Down(Key.Space, Key.DownArrow, Key.S);
        public static bool LeftPressed => Down(Key.A, Key.LeftArrow);
        public static bool RightPressed => Down(Key.D, Key.RightArrow);
        public static bool EscapePressed => Down(Key.Escape);
        static readonly Key[] digits = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
        static readonly Key[] numpad = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9 };
        /// 0 for the 1 key, 1 for the 2 key, ... (top row or numpad); -1 when none was pressed this frame.
        public static int DigitPressed
        {
            get
            {
                for (int i = 0; i < digits.Length; i++) if (Down(digits[i], numpad[i])) return i;
                return -1;
            }
        }
#else
        static bool Down(params KeyCode[] keys)
        {
            foreach (var key in keys) if (Input.GetKeyDown(key)) return true;
            return false;
        }
        public static bool ScrollPressed => Down(KeyCode.Space, KeyCode.DownArrow, KeyCode.S);
        public static bool LeftPressed => Down(KeyCode.A, KeyCode.LeftArrow);
        public static bool RightPressed => Down(KeyCode.D, KeyCode.RightArrow);
        public static bool EscapePressed => Down(KeyCode.Escape);
        /// 0 for the 1 key, 1 for the 2 key, ... (top row or numpad); -1 when none was pressed this frame.
        public static int DigitPressed
        {
            get
            {
                for (int i = 0; i < 9; i++) if (Down(KeyCode.Alpha1 + i, KeyCode.Keypad1 + i)) return i;
                return -1;
            }
        }
#endif
    }
}
