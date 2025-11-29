using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace Megaloot
{
    public class FontFixer : EditorWindow
    {
        // [MenuItem("Megaloot/🔧 强制修复所有文本字体", false, 5)]
        public static void ForceFixAllFonts()
        {
            if (!EditorUtility.DisplayDialog("确认", "这将修复当前场景中所有 TextMeshPro 组件的字体。\n\n确定继续？", "确定", "取消"))
            {
                return;
            }

            int ret = FixAllFontsInScene();
            
            EditorUtility.DisplayDialog("完成", $"已修复 {ret} 个文本组件！", "知道了");
        }

        public static int FixAllFontsInScene()
        {
            EnsureTMPEssentials();
            TMP_FontAsset defaultFont = GetDefaultFont();

            if (defaultFont == null)
            {
                Debug.LogError("无法获取默认字体！");
                return 0;
            }

            TMP_Settings.defaultFontAsset = defaultFont;
            EditorUtility.SetDirty(TMP_Settings.instance);

            int ret = 0;
            TextMeshProUGUI[] allTexts = Object.FindObjectsOfType<TextMeshProUGUI>(true);
            
            foreach (var text in allTexts)
            {
                if (PrefabUtility.IsPartOfPrefabAsset(text))
                    continue;

                text.font = defaultFont;
                text.enabled = true;
                EditorUtility.SetDirty(text);
                EditorUtility.SetDirty(text.gameObject);
                ret++;
            }

            if (ret > 0)
            {
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                EditorSceneManager.SaveOpenScenes();
            }

            Debug.Log($"✓ 字体修复完成！共修复 {ret} 个文本组件");
            return ret;
        }

        private static void EnsureTMPEssentials()
        {
            string tmpPath = "Assets/TextMesh Pro";
            if (!System.IO.Directory.Exists(tmpPath))
            {
                Debug.Log("导入 TextMeshPro Essentials...");
                TMP_PackageUtilities.ImportProjectResourcesMenu();
                AssetDatabase.Refresh();
            }
        }

        private static TMP_FontAsset GetDefaultFont()
        {
            string[] fontPaths = new string[]
            {
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset",
                "Packages/com.unity.textmeshpro/Resources/Fonts & Materials/LiberationSans SDF.asset"
            };

            foreach (string path in fontPaths)
            {
                TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (font != null)
                {
                    Debug.Log($"✓ 找到字体: {path}");
                    return font;
                }
            }

            TMP_FontAsset resourceFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (resourceFont != null)
            {
                Debug.Log("✓ 从 Resources 加载字体");
                return resourceFont;
            }

            string[] allFonts = AssetDatabase.FindAssets("t:TMP_FontAsset");
            if (allFonts.Length > 0)
            {
                string fontPath = AssetDatabase.GUIDToAssetPath(allFonts[0]);
                TMP_FontAsset anyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
                if (anyFont != null)
                {
                    Debug.Log($"✓ 使用找到的字体: {fontPath}");
                    return anyFont;
                }
            }

            Debug.LogError("未找到任何 TextMeshPro 字体！");
            return null;
        }

        // [MenuItem("Megaloot/📋 列出所有文本组件")]
        public static void ListAllTextComponents()
        {
            TextMeshProUGUI[] allTexts = Object.FindObjectsOfType<TextMeshProUGUI>(true);
            Debug.Log($"=== 场景中的文本组件 ({allTexts.Length} 个) ===");
            
            foreach (var text in allTexts)
            {
                if (PrefabUtility.IsPartOfPrefabAsset(text))
                    continue;

                string fontName = text.font != null ? text.font.name : "无字体";
                string status = text.font != null ? "✓" : "✗";
                Debug.Log($"{status} {text.gameObject.name} - 文本: \"{text.text}\" - 字体: {fontName}");
            }
        }
    }
}
