using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;

namespace Megaloot
{
    /// <summary>
    /// Input System 修复工具
    /// </summary>
    public class InputSystemFixer
    {
        // [MenuItem("Megaloot/🎮 修复 Input System 错误", false, 6)]
        public static void FixInputSystem()
        {
            // 1. 修改 Player Settings
            FixPlayerSettings();

            // 2. 修复 EventSystem
            FixEventSystem();

            EditorUtility.DisplayDialog("完成", 
                "Input System 已修复！\n\n" +
                "修改内容：\n" +
                "• Player Settings 设置为 Both\n" +
                "• EventSystem 使用 InputSystemUIInputModule\n\n" +
                "请重新运行游戏。", 
                "知道了");
        }

        private static void FixPlayerSettings()
        {
            // 设置为 Both，同时支持新旧输入系统
            #if UNITY_2020_1_OR_NEWER
            var playerSettings = Resources.FindObjectsOfTypeAll<PlayerSettings>();
            if (playerSettings.Length > 0)
            {
                // 使用反射设置 Active Input Handling
                var serializedObject = new SerializedObject(playerSettings[0]);
                var activeInputHandler = serializedObject.FindProperty("activeInputHandler");
                if (activeInputHandler != null)
                {
                    // 0 = Input Manager (Old), 1 = Input System Package (New), 2 = Both
                    activeInputHandler.intValue = 2; // Both
                    serializedObject.ApplyModifiedProperties();
                    Debug.Log("✓ Player Settings: Active Input Handling 设置为 Both");
                }
            }
            #endif
        }

        private static void FixEventSystem()
        {
            // 查找场景中的 EventSystem
            EventSystem eventSystem = Object.FindObjectOfType<EventSystem>();
            
            if (eventSystem == null)
            {
                Debug.LogWarning("场景中没有 EventSystem");
                return;
            }

            GameObject eventSystemGO = eventSystem.gameObject;

            // 移除旧的 StandaloneInputModule
            StandaloneInputModule oldModule = eventSystemGO.GetComponent<StandaloneInputModule>();
            if (oldModule != null)
            {
                Object.DestroyImmediate(oldModule);
                Debug.Log("✓ 移除 StandaloneInputModule");
            }

            // 添加新的 InputSystemUIInputModule
            var inputSystemModule = eventSystemGO.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (inputSystemModule == null)
            {
                eventSystemGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
                Debug.Log("✓ 添加 InputSystemUIInputModule");
            }

            EditorUtility.SetDirty(eventSystemGO);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(eventSystemGO.scene);
        }

        [InitializeOnLoadMethod]
        private static void AutoFixOnLoad()
        {
            // 延迟执行，确保场景加载完成
            EditorApplication.delayCall += () =>
            {
                if (NeedsInputSystemFix())
                {
                    Debug.LogWarning("检测到 Input System 配置问题，正在自动修复...");
                    FixPlayerSettings();
                    
                    // 标记已修复
                    EditorPrefs.SetBool("Megaloot_InputSystemFixed", true);
                }
            };
        }

        private static bool NeedsInputSystemFix()
        {
            // 如果已经修复过，不再自动修复
            if (EditorPrefs.GetBool("Megaloot_InputSystemFixed", false))
            {
                return false;
            }

            // 检查是否使用了新的 Input System
            #if UNITY_2020_1_OR_NEWER
            var playerSettings = Resources.FindObjectsOfTypeAll<PlayerSettings>();
            if (playerSettings.Length > 0)
            {
                var serializedObject = new SerializedObject(playerSettings[0]);
                var activeInputHandler = serializedObject.FindProperty("activeInputHandler");
                if (activeInputHandler != null && activeInputHandler.intValue == 1)
                {
                    // 只使用新的 Input System，需要修复
                    return true;
                }
            }
            #endif

            return false;
        }
    }
}
