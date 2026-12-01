// Second Opinion - one place for keyboard and mouse input.
// Uses the classic Input Manager. The editor script sets "Active Input Handling" to
// "Both" if a project was switched to the new Input System only.
using UnityEngine;

namespace SecondOpinion
{
    public static class InputBridge
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        public static bool Key(KeyCode k) { return Input.GetKey(k); }
        public static bool Down(KeyCode k) { return Input.GetKeyDown(k); }
        public static bool MouseDown(int b) { return Input.GetMouseButtonDown(b); }
        public static bool MouseHeld(int b) { return Input.GetMouseButton(b); }
        public static bool MouseUp(int b) { return Input.GetMouseButtonUp(b); }
        public static Vector2 Mouse { get { return Input.mousePosition; } }
        public static float Scroll { get { return Input.mouseScrollDelta.y; } }
        public static bool Available { get { return true; } }
#else
        static bool warned;
        static void Warn() { if (!warned) { warned = true; Debug.LogError("Second Opinion: set Project Settings > Player > Active Input Handling to 'Both' (or 'Input Manager (Old)') and restart Unity."); } }
        public static bool Key(KeyCode k) { Warn(); return false; }
        public static bool Down(KeyCode k) { Warn(); return false; }
        public static bool MouseDown(int b) { Warn(); return false; }
        public static bool MouseHeld(int b) { return false; }
        public static bool MouseUp(int b) { return false; }
        public static Vector2 Mouse { get { return Vector2.zero; } }
        public static float Scroll { get { return 0f; } }
        public static bool Available { get { return false; } }
#endif
        public static bool AnyKey(params KeyCode[] keys) { foreach (KeyCode k in keys) if (Key(k)) return true; return false; }
        public static bool AnyDown(params KeyCode[] keys) { foreach (KeyCode k in keys) if (Down(k)) return true; return false; }
    }
}
