using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace Apothecary
{
    public enum GameKey
    {
        Interact, Sprint, Help, Perf, Benchmark, QuickLight,
        Cam1, Cam2, Cam3, CamPlayer, Escape
    }

    /// <summary>
    /// Pembungkus input supaya script jalan di Input Manager lama maupun Input System baru
    /// (Unity 6 secara default memakai Input System baru).
    /// </summary>
    public static class GameInput
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        public static Vector2 Move()
        {
            var kb = Keyboard.current;
            if (kb == null) return Vector2.zero;
            float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
            float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }

        public static Vector2 Look()
        {
            var m = Mouse.current;
            if (m == null) return Vector2.zero;
            return m.delta.ReadValue() * 0.05f;
        }

        public static bool Down(GameKey key)
        {
            var c = Map(key);
            return c != null && c.wasPressedThisFrame;
        }

        public static bool Held(GameKey key)
        {
            var c = Map(key);
            return c != null && c.isPressed;
        }

        public static bool ClickDown()
        {
            var m = Mouse.current;
            return m != null && m.leftButton.wasPressedThisFrame;
        }

        static ButtonControl Map(GameKey key)
        {
            var kb = Keyboard.current;
            if (kb == null) return null;
            switch (key)
            {
                case GameKey.Interact: return kb.eKey;
                case GameKey.Sprint: return kb.leftShiftKey;
                case GameKey.Help: return kb.hKey;
                case GameKey.Perf: return kb.pKey;
                case GameKey.Benchmark: return kb.bKey;
                case GameKey.QuickLight: return kb.lKey;
                case GameKey.Cam1: return kb.digit1Key;
                case GameKey.Cam2: return kb.digit2Key;
                case GameKey.Cam3: return kb.digit3Key;
                case GameKey.CamPlayer: return kb.digit0Key;
                case GameKey.Escape: return kb.escapeKey;
            }
            return null;
        }
#else
        public static Vector2 Move()
        {
            return Vector2.ClampMagnitude(
                new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
        }

        public static Vector2 Look()
        {
            return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        }

        public static bool Down(GameKey key) { return Input.GetKeyDown(Map(key)); }
        public static bool Held(GameKey key) { return Input.GetKey(Map(key)); }
        public static bool ClickDown() { return Input.GetMouseButtonDown(0); }

        static KeyCode Map(GameKey key)
        {
            switch (key)
            {
                case GameKey.Interact: return KeyCode.E;
                case GameKey.Sprint: return KeyCode.LeftShift;
                case GameKey.Help: return KeyCode.H;
                case GameKey.Perf: return KeyCode.P;
                case GameKey.Benchmark: return KeyCode.B;
                case GameKey.QuickLight: return KeyCode.L;
                case GameKey.Cam1: return KeyCode.Alpha1;
                case GameKey.Cam2: return KeyCode.Alpha2;
                case GameKey.Cam3: return KeyCode.Alpha3;
                case GameKey.CamPlayer: return KeyCode.Alpha0;
                case GameKey.Escape: return KeyCode.Escape;
            }
            return KeyCode.None;
        }
#endif
    }
}
