using UnityEngine;
using UnityEngine.InputSystem;

namespace Megaloot
{
    /// <summary>
    /// 输入管理器 - 统一处理新旧输入系统
    /// </summary>
    public static class InputManager
    {
        private static Keyboard keyboard => Keyboard.current;
        private static Mouse mouse => Mouse.current;

        /// <summary>
        /// 检查按键是否按下（本帧）
        /// </summary>
        public static bool GetKeyDown(KeyCode keyCode)
        {
            if (keyboard == null) return false;

            return keyCode switch
            {
                KeyCode.Space => keyboard.spaceKey.wasPressedThisFrame,
                KeyCode.R => keyboard.rKey.wasPressedThisFrame,
                KeyCode.C => keyboard.cKey.wasPressedThisFrame,
                KeyCode.X => keyboard.xKey.wasPressedThisFrame,
                KeyCode.I => keyboard.iKey.wasPressedThisFrame,
                KeyCode.H => keyboard.hKey.wasPressedThisFrame,
                KeyCode.Escape => keyboard.escapeKey.wasPressedThisFrame,
                _ => false
            };
        }

        /// <summary>
        /// 检查按键是否持续按住
        /// </summary>
        public static bool GetKey(KeyCode keyCode)
        {
            if (keyboard == null) return false;

            return keyCode switch
            {
                KeyCode.Space => keyboard.spaceKey.isPressed,
                KeyCode.R => keyboard.rKey.isPressed,
                KeyCode.C => keyboard.cKey.isPressed,
                KeyCode.X => keyboard.xKey.isPressed,
                KeyCode.I => keyboard.iKey.isPressed,
                KeyCode.H => keyboard.hKey.isPressed,
                KeyCode.Escape => keyboard.escapeKey.isPressed,
                _ => false
            };
        }

        /// <summary>
        /// 检查按键是否释放（本帧）
        /// </summary>
        public static bool GetKeyUp(KeyCode keyCode)
        {
            if (keyboard == null) return false;

            return keyCode switch
            {
                KeyCode.Space => keyboard.spaceKey.wasReleasedThisFrame,
                KeyCode.R => keyboard.rKey.wasReleasedThisFrame,
                KeyCode.C => keyboard.cKey.wasReleasedThisFrame,
                KeyCode.X => keyboard.xKey.wasReleasedThisFrame,
                KeyCode.I => keyboard.iKey.wasReleasedThisFrame,
                KeyCode.H => keyboard.hKey.wasReleasedThisFrame,
                KeyCode.Escape => keyboard.escapeKey.wasReleasedThisFrame,
                _ => false
            };
        }

        /// <summary>
        /// 获取鼠标位置
        /// </summary>
        public static Vector2 GetMousePosition()
        {
            if (mouse == null) return Vector2.zero;
            return mouse.position.ReadValue();
        }

        /// <summary>
        /// 检查鼠标按钮是否按下
        /// </summary>
        public static bool GetMouseButtonDown(int button)
        {
            if (mouse == null) return false;

            return button switch
            {
                0 => mouse.leftButton.wasPressedThisFrame,
                1 => mouse.rightButton.wasPressedThisFrame,
                2 => mouse.middleButton.wasPressedThisFrame,
                _ => false
            };
        }

        /// <summary>
        /// 检查鼠标按钮是否持续按住
        /// </summary>
        public static bool GetMouseButton(int button)
        {
            if (mouse == null) return false;

            return button switch
            {
                0 => mouse.leftButton.isPressed,
                1 => mouse.rightButton.isPressed,
                2 => mouse.middleButton.isPressed,
                _ => false
            };
        }

        /// <summary>
        /// 检查鼠标按钮是否释放
        /// </summary>
        public static bool GetMouseButtonUp(int button)
        {
            if (mouse == null) return false;

            return button switch
            {
                0 => mouse.leftButton.wasReleasedThisFrame,
                1 => mouse.rightButton.wasReleasedThisFrame,
                2 => mouse.middleButton.wasReleasedThisFrame,
                _ => false
            };
        }
    }
}
