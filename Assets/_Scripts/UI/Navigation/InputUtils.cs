using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CustomUI.Navigation
{
    public static class InputUtils
    {
        public static Vector2 GetSafeMousePosition(Vector2 fallback)
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
                return Mouse.current.position.ReadValue();
            return fallback;
#else
            try { return Input.mousePosition; }
            catch { return fallback; }
#endif
        }

        public static bool SafeGetMouseButtonDown(int button)
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = Mouse.current;
            if (mouse == null) return false;
            return button switch
            {
                0 => mouse.leftButton.wasPressedThisFrame,
                1 => mouse.rightButton.wasPressedThisFrame,
                2 => mouse.middleButton.wasPressedThisFrame,
                _ => false
            };
#else
            try { return Input.GetMouseButtonDown(button); }
            catch { return false; }
#endif
        }

        public static bool SafeAnyKeyDown()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            return kb != null && kb.anyKey.wasPressedThisFrame;
#else
            try { return Input.anyKeyDown; }
            catch { return false; }
#endif
        }

        public static bool SafeGetKeyDown(KeyCode kc)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            var gp = Gamepad.current;

            if (kc == KeyCode.JoystickButton4)
                return gp != null && gp.leftShoulder.wasPressedThisFrame;
            if (kc == KeyCode.JoystickButton5)
                return gp != null && gp.rightShoulder.wasPressedThisFrame;

            if (kb == null) return false;
            switch (kc)
            {
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                    return kb.enterKey.wasPressedThisFrame || (kb.numpadEnterKey != null && kb.numpadEnterKey.wasPressedThisFrame);
                case KeyCode.Space: return kb.spaceKey.wasPressedThisFrame;
                case KeyCode.Escape: return kb.escapeKey.wasPressedThisFrame;
                case KeyCode.Tab: return kb.tabKey.wasPressedThisFrame;
                case KeyCode.LeftArrow: return kb.leftArrowKey.wasPressedThisFrame;
                case KeyCode.RightArrow: return kb.rightArrowKey.wasPressedThisFrame;
                case KeyCode.UpArrow: return kb.upArrowKey.wasPressedThisFrame;
                case KeyCode.DownArrow: return kb.downArrowKey.wasPressedThisFrame;
                case KeyCode.A: return kb.aKey.wasPressedThisFrame;
                case KeyCode.D: return kb.dKey.wasPressedThisFrame;
                case KeyCode.W: return kb.wKey.wasPressedThisFrame;
                case KeyCode.S: return kb.sKey.wasPressedThisFrame;
                default: return false;
            }
#else
            try { return Input.GetKeyDown(kc); }
            catch { return false; }
#endif
        }

        public static bool SafeGetKey(KeyCode kc)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return false;
            switch (kc)
            {
                case KeyCode.LeftArrow: return kb.leftArrowKey.isPressed;
                case KeyCode.RightArrow: return kb.rightArrowKey.isPressed;
                case KeyCode.UpArrow: return kb.upArrowKey.isPressed;
                case KeyCode.DownArrow: return kb.downArrowKey.isPressed;
                case KeyCode.A: return kb.aKey.isPressed;
                case KeyCode.D: return kb.dKey.isPressed;
                case KeyCode.W: return kb.wKey.isPressed;
                case KeyCode.S: return kb.sKey.isPressed;
                case KeyCode.LeftShift: return kb.leftShiftKey.isPressed;
                case KeyCode.RightShift: return kb.rightShiftKey.isPressed;
                default: return false;
            }
#else
            try { return Input.GetKey(kc); }
            catch { return false; }
#endif
        }

        public static float SafeGetAxisRaw(string axisName, string horizontalAxis = "Horizontal", string verticalAxis = "Vertical")
        {
#if ENABLE_INPUT_SYSTEM
            var gp = Gamepad.current;
            if (gp != null)
            {
                var stick = gp.leftStick.ReadValue();
                if (axisName == horizontalAxis && Mathf.Abs(stick.x) > 0.1f) return stick.x;
                if (axisName == verticalAxis && Mathf.Abs(stick.y) > 0.1f) return stick.y;
            }

            if (axisName == horizontalAxis)
            {
                if (SafeGetKey(KeyCode.LeftArrow) || SafeGetKey(KeyCode.A)) return -1f;
                if (SafeGetKey(KeyCode.RightArrow) || SafeGetKey(KeyCode.D)) return 1f;
            }
            else if (axisName == verticalAxis)
            {
                if (SafeGetKey(KeyCode.DownArrow) || SafeGetKey(KeyCode.S)) return -1f;
                if (SafeGetKey(KeyCode.UpArrow) || SafeGetKey(KeyCode.W)) return 1f;
            }

            return 0f;
#else
            try { return Input.GetAxisRaw(axisName); }
            catch { return 0f; }
#endif
        }

        public static bool SafeGetSubmitDown()
        {
            if (SafeGetKeyDown(KeyCode.Return) || SafeGetKeyDown(KeyCode.KeypadEnter) || SafeGetKeyDown(KeyCode.Space))
                return true;
#if ENABLE_INPUT_SYSTEM
            var gp = Gamepad.current;
            if (gp != null && gp.buttonSouth.wasPressedThisFrame) return true;
#endif
            return SafeGetButtonDown("Submit");
        }

        public static bool SafeGetCancelDown()
        {
            if (SafeGetKeyDown(KeyCode.Escape))
                return true;
#if ENABLE_INPUT_SYSTEM
            var gp = Gamepad.current;
            if (gp != null && gp.buttonEast.wasPressedThisFrame) return true;
#endif
            return SafeGetButtonDown("Cancel");
        }

        public static bool SafeGetButtonDown(string buttonName)
        {
#if ENABLE_INPUT_SYSTEM
            return false;
#else
            try { return Input.GetButtonDown(buttonName); }
            catch { return false; }
#endif
        }
    }
}