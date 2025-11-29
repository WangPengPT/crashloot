using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace Megaloot
{
    /// <summary>
    /// 使用 Legacy Text 替代 TextMeshPro 以支持中文
    /// </summary>
    public class UseLegacyText
    {
        // [MenuItem("Megaloot/🔤 切换到 Legacy Text（支持中文）", false, 7)]
        public static void ConvertToLegacyText()
        {
            if (!EditorUtility.DisplayDialog("确认", 
                "这将把所有 TextMeshPro 组件替换为 Unity Legacy Text。\n\n" +
                "Legacy Text 原生支持中文显示。\n\n确定继续？", 
                "确定", "取消"))
            {
                return;
            }

            int converted = ConvertAllTextComponents();
            
            EditorUtility.DisplayDialog("完成", 
                $"已转换 {converted} 个文本组件！\n\n" +
                "现在中文应该可以正常显示了。\n" +
                "请重新运行游戏测试。", 
                "知道了");
        }

        public static int ConvertAllTextComponents()
        {
            int converted = 0;
            TextMeshProUGUI[] allTMPTexts = Object.FindObjectsOfType<TextMeshProUGUI>(true);

            foreach (var tmpText in allTMPTexts)
            {
                if (PrefabUtility.IsPartOfPrefabAsset(tmpText))
                    continue;

                GameObject go = tmpText.gameObject;
                string textContent = tmpText.text;
                int fontSize = (int)tmpText.fontSize;
                Color textColor = tmpText.color;
                TextAlignmentOptions alignment = tmpText.alignment;
                RectTransform rectTransform = tmpText.GetComponent<RectTransform>();

                // 删除 TMP 组件
                Object.DestroyImmediate(tmpText);

                // 添加 Legacy Text 组件
                Text legacyText = go.AddComponent<Text>();
                legacyText.text = textContent;
                legacyText.fontSize = fontSize;
                legacyText.color = textColor;
                
                // 转换对齐方式
                legacyText.alignment = ConvertAlignment(alignment);
                
                // 使用 Arial 字体（系统自带，支持中文）
                legacyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                
                // 启用最佳适配
                legacyText.resizeTextForBestFit = false;
                legacyText.supportRichText = true;

                EditorUtility.SetDirty(go);
                converted++;

                Debug.Log($"转换: {go.name} - \"{textContent}\"");
            }

            if (converted > 0)
            {
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
            }

            Debug.Log($"✓ 已转换 {converted} 个文本组件为 Legacy Text");
            return converted;
        }

        private static TextAnchor ConvertAlignment(TextAlignmentOptions tmpAlignment)
        {
            switch (tmpAlignment)
            {
                case TextAlignmentOptions.TopLeft: return TextAnchor.UpperLeft;
                case TextAlignmentOptions.Top: return TextAnchor.UpperCenter;
                case TextAlignmentOptions.TopRight: return TextAnchor.UpperRight;
                case TextAlignmentOptions.Left: return TextAnchor.MiddleLeft;
                case TextAlignmentOptions.Center: return TextAnchor.MiddleCenter;
                case TextAlignmentOptions.Right: return TextAnchor.MiddleRight;
                case TextAlignmentOptions.BottomLeft: return TextAnchor.LowerLeft;
                case TextAlignmentOptions.Bottom: return TextAnchor.LowerCenter;
                case TextAlignmentOptions.BottomRight: return TextAnchor.LowerRight;
                default: return TextAnchor.MiddleCenter;
            }
        }
    }
}
