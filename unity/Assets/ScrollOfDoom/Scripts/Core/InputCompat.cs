using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ScrollOfDoom
{
    /// Keyboard input that works with either the legacy Input Manager or the Input System package,
    /// whichever the project has enabled (Project Settings > Player > Active Input Handling).
    public static class InputCompat
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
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
#endif
    }
}
