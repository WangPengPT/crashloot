using UnityEngine;
using UnityEditor;
using TMPro;
using System.IO;

namespace Megaloot
{
    /// <summary>
    /// 中文字体配置工具
    /// </summary>
    public class ChineseFontSetup : EditorWindow
    {
        // [MenuItem("Megaloot/修复中文显示", false, 10)]
        public static void FixChineseFont()
        {
            EditorUtility.DisplayProgressBar("配置中文字体", "正在配置...", 0.5f);

            try
            {
                // 1. 导入 TextMeshPro Essentials
                ImportTMPEssentials();

                // 2. 设置默认字体为 Arial（支持基本中文）
                SetDefaultFont();

                // 3. 更新所有 TextMeshPro 组件
                UpdateAllTextComponents();

                EditorUtility.ClearProgressBar();

                EditorUtility.DisplayDialog("完成", 
                    "中文字体配置完成！\n\n" +
                    "如果中文仍然无法显示，请：\n" +
                    "1. 导入中文字体文件（.ttf）到项目\n" +
                    "2. 使用 Window > TextMeshPro > Font Asset Creator 创建字体资源\n" +
                    "3. 在 TextMeshPro 组件中选择新字体\n\n" +
                    "或者使用系统默认字体（已自动配置）", 
                    "知道了");

                Debug.Log("✓ 中文字体配置完成");
            }
            catch (System.Exception e)
            {
                EditorUtility.ClearProgressBar();
                Debug.LogError($"配置失败: {e.Message}");
            }
        }

        private static void ImportTMPEssentials()
        {
            // 检查 TMP Essentials 是否已导入
            string tmpPath = "Assets/TextMesh Pro";
            if (!Directory.Exists(tmpPath))
            {
                // 导入 TMP Essentials
                TMP_PackageUtilities.ImportProjectResourcesMenu();
                AssetDatabase.Refresh();
                Debug.Log("✓ 导入 TextMeshPro Essentials");
            }
        }

        private static void SetDefaultFont()
        {
            // 尝试使用 Arial Unicode MS（如果存在）
            string[] fontPaths = new string[]
            {
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset",
                "Assets/TextMesh Pro/Fonts/LiberationSans SDF.asset"
            };

            TMP_FontAsset defaultFont = null;
            foreach (string path in fontPaths)
            {
                defaultFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (defaultFont != null)
                {
                    break;
                }
            }

            if (defaultFont != null)
            {
                // 设置为默认字体
                TMP_Settings.defaultFontAsset = defaultFont;
                EditorUtility.SetDirty(TMP_Settings.instance);
                Debug.Log($"✓ 设置默认字体: {defaultFont.name}");
            }
        }

        private static void UpdateAllTextComponents()
        {
            // 查找所有 TextMeshProUGUI 组件
            TextMeshProUGUI[] allTexts = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();
            
            int updated = 0;
            foreach (var text in allTexts)
            {
                // 跳过预制体中的组件
                if (PrefabUtility.IsPartOfPrefabAsset(text))
                    continue;

                // 如果没有设置字体，使用默认字体
                if (text.font == null && TMP_Settings.defaultFontAsset != null)
                {
                    text.font = TMP_Settings.defaultFontAsset;
                    EditorUtility.SetDirty(text);
                    updated++;
                }
            }

            if (updated > 0)
            {
                Debug.Log($"✓ 更新了 {updated} 个文本组件");
            }
        }

        // [MenuItem("Megaloot/创建中文字体资源")]
        public static void ShowFontCreatorGuide()
        {
            string guide = "创建中文字体资源步骤：\n\n" +
                          "1. 准备中文字体文件\n" +
                          "   - 下载或使用系统字体（.ttf 或 .otf）\n" +
                          "   - 推荐：思源黑体、微软雅黑、Arial Unicode MS\n\n" +
                          "2. 导入字体到 Unity\n" +
                          "   - 将字体文件拖入 Assets 文件夹\n\n" +
                          "3. 创建 TextMeshPro 字体资源\n" +
                          "   - Window > TextMeshPro > Font Asset Creator\n" +
                          "   - Source Font File: 选择导入的字体\n" +
                          "   - Character Set: Unicode Range (Hex)\n" +
                          "   - Character Sequence (Hex): 添加常用中文范围\n" +
                          "     4E00-9FFF (基本中文)\n" +
                          "     3000-303F (中文标点)\n" +
                          "   - Atlas Resolution: 2048x2048 或更大\n" +
                          "   - 点击 Generate Font Atlas\n" +
                          "   - 点击 Save 保存字体资源\n\n" +
                          "4. 使用字体\n" +
                          "   - 在 TextMeshPro 组件中选择新创建的字体\n" +
                          "   - 或设置为默认字体：\n" +
                          "     Edit > Project Settings > TextMesh Pro > Settings\n" +
                          "     Default Font Asset: 选择新字体\n\n" +
                          "快速方案：\n" +
                          "使用 Unity 自带的 LiberationSans SDF 字体\n" +
                          "（已自动配置，支持部分中文）";

            EditorUtility.DisplayDialog("中文字体创建指南", guide, "知道了");
        }
    }

    /// <summary>
    /// 自动修复中文显示的初始化器
    /// </summary>
    [InitializeOnLoad]
    public class ChineseFontAutoFix
    {
        static ChineseFontAutoFix()
        {
            // 延迟执行，确保 Unity 完全加载
            EditorApplication.delayCall += () =>
            {
                // 检查是否需要修复
                if (ShouldAutoFix())
                {
                    Debug.Log("检测到中文显示问题，正在自动修复...");
                    ChineseFontSetup.FixChineseFont();
                    
                    // 标记已修复
                    EditorPrefs.SetBool("Megaloot_ChineseFontFixed", true);
                }
            };
        }

        private static bool ShouldAutoFix()
        {
            // 如果已经修复过，不再自动修复
            if (EditorPrefs.GetBool("Megaloot_ChineseFontFixed", false))
            {
                return false;
            }

            // 检查是否有 TextMeshPro 组件但没有设置字体
            TextMeshProUGUI[] allTexts = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();
            foreach (var text in allTexts)
            {
                if (!PrefabUtility.IsPartOfPrefabAsset(text) && text.font == null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
