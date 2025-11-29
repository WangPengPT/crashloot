using UnityEngine;
using UnityEditor;
using TMPro;
using System.IO;

namespace Megaloot
{
    /// <summary>
    /// TextMeshPro 中文字体创建工具
    /// </summary>
    public class TMPChineseFontCreator : EditorWindow
    {
        private Font sourceFont;
        private string characterSet = "";
        
        // [MenuItem("Megaloot/🈶 创建 TMP 中文字体", false, 5)]
        public static void ShowWindow()
        {
            var window = GetWindow<TMPChineseFontCreator>("TMP 中文字体创建");
            window.minSize = new Vector2(400, 500);
            window.Show();
        }

        // [MenuItem("Megaloot/⚡ 快速修复中文（推荐）", false, 4)]
        public static void QuickFix()
        {
            if (EditorUtility.DisplayDialog("快速修复中文显示", 
                "这将打开 TextMeshPro 字体创建器。\n\n" +
                "推荐设置：\n\n" +
                "1. Source Font File: 选择中文字体（思源黑体等）\n" +
                "2. Character Set: 选择 'Unicode Range (Hex)'\n" +
                "3. Character Sequence (Hex): 输入 Unicode 范围\n" +
                "   • 基本汉字：4E00-9FFF\n" +
                "   • 常用符号：0020-007E, 3000-303F\n" +
                "4. Atlas Resolution: 4096 x 4096（支持更多字符）\n" +
                "5. 点击 'Generate Font Atlas'\n" +
                "6. 保存字体到 Assets/_Project/Fonts/\n\n" +
                "是否继续？", 
                "打开字体创建器", "取消"))
            {
                EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Font Asset Creator");
                
                // 显示 Unicode 范围说明
                ShowUnicodeRangeWindow();
            }
        }

        private static void ShowUnicodeRangeWindow()
        {
            var window = GetWindow<UnicodeRangeHelper>("Unicode 范围说明");
            window.minSize = new Vector2(600, 500);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("TextMeshPro 中文字体创建", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "TextMeshPro 需要预先生成包含中文字符的字体图集。\n" +
                "请使用下面的工具创建支持中文的字体资源。", 
                MessageType.Info);

            EditorGUILayout.Space(10);

            // 方法一：使用 TMP Font Asset Creator
            if (GUILayout.Button("方法一：打开 TMP 字体创建器（推荐）", GUILayout.Height(40)))
            {
                EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Font Asset Creator");
                ShowUnicodeRangeWindow();
            }

            EditorGUILayout.Space(5);
            EditorGUILayout.HelpBox(
                "推荐步骤（支持所有中文）：\n" +
                "1. 下载并导入中文字体（思源黑体等）\n" +
                "2. Character Set 选择 'Unicode Range (Hex)'\n" +
                "3. Character Sequence: 4E00-9FFF, 0020-007E, 3000-303F\n" +
                "4. Atlas Resolution 设置为 4096 x 4096\n" +
                "5. 点击 'Generate Font Atlas'\n" +
                "6. 保存到 Assets/_Project/Fonts/\n\n" +
                "这样可以支持 20000+ 常用汉字！", 
                MessageType.None);

            EditorGUILayout.Space(20);

            // Unicode 范围说明
            EditorGUILayout.LabelField("Unicode 范围（推荐）", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("使用 Unicode 范围可以包含所有常用汉字，无需手动列举", MessageType.Info);
            
            EditorGUILayout.Space(5);
            
            string unicodeRanges = "4E00-9FFF, 0020-007E, 3000-303F, FF00-FFEF";
            EditorGUILayout.TextArea(unicodeRanges, GUILayout.Height(50));
            
            if (GUILayout.Button("复制 Unicode 范围到剪贴板"))
            {
                EditorGUIUtility.systemCopyBuffer = unicodeRanges;
                EditorUtility.DisplayDialog("已复制", 
                    "Unicode 范围已复制到剪贴板！\n\n" +
                    "在 Font Asset Creator 中：\n" +
                    "1. Character Set 选择 'Unicode Range (Hex)'\n" +
                    "2. 粘贴到 Character Sequence (Hex) 输入框\n\n" +
                    "这将包含 20000+ 常用汉字！", 
                    "知道了");
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.HelpBox(
                "Unicode 范围说明：\n" +
                "• 4E00-9FFF: CJK 统一汉字（20992 个常用汉字）\n" +
                "• 0020-007E: 基本拉丁字母和数字\n" +
                "• 3000-303F: CJK 符号和标点\n" +
                "• FF00-FFEF: 全角字符", 
                MessageType.None);

            EditorGUILayout.Space(20);

            // 方法二：下载字体
            EditorGUILayout.LabelField("方法二：使用中文字体文件", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "推荐字体：\n" +
                "• 思源黑体 (Source Han Sans)\n" +
                "• 思源宋体 (Source Han Serif)\n" +
                "• 文泉驿微米黑\n\n" +
                "下载后导入到项目，然后使用 Font Asset Creator 创建。", 
                MessageType.None);

            if (GUILayout.Button("打开思源黑体下载页面"))
            {
                Application.OpenURL("https://github.com/adobe-fonts/source-han-sans/releases");
            }

            EditorGUILayout.Space(20);

            // 应用字体
            EditorGUILayout.LabelField("创建字体后", EditorStyles.boldLabel);
            if (GUILayout.Button("应用字体到所有文本", GUILayout.Height(30)))
            {
                ApplyFontToAllTexts();
            }
        }



        private static void ApplyFontToAllTexts()
        {
            // 查找创建的字体
            string[] fontGuids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/_Project/Fonts" });
            
            if (fontGuids.Length == 0)
            {
                EditorUtility.DisplayDialog("未找到字体", 
                    "请先创建 TMP 字体资源并保存到 Assets/_Project/Fonts/", 
                    "知道了");
                return;
            }

            // 让用户选择字体
            string[] fontPaths = new string[fontGuids.Length];
            string[] fontNames = new string[fontGuids.Length];
            
            for (int i = 0; i < fontGuids.Length; i++)
            {
                fontPaths[i] = AssetDatabase.GUIDToAssetPath(fontGuids[i]);
                fontNames[i] = Path.GetFileNameWithoutExtension(fontPaths[i]);
            }

            int selectedIndex = 0;
            if (fontGuids.Length > 1)
            {
                selectedIndex = EditorUtility.DisplayDialogComplex("选择字体",
                    "找到多个字体，请选择要应用的字体：",
                    fontNames[0],
                    fontNames.Length > 1 ? fontNames[1] : "取消",
                    fontNames.Length > 2 ? fontNames[2] : "");
                
                if (selectedIndex == 1 && fontNames.Length <= 1) return;
                if (selectedIndex == 2 && fontNames.Length <= 2) return;
            }

            TMP_FontAsset selectedFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPaths[selectedIndex]);
            
            if (selectedFont == null)
            {
                EditorUtility.DisplayDialog("错误", "无法加载字体资源", "知道了");
                return;
            }

            // 设置为默认字体
            TMP_Settings.defaultFontAsset = selectedFont;
            EditorUtility.SetDirty(TMP_Settings.instance);

            // 应用到所有文本
            TextMeshProUGUI[] allTexts = Object.FindObjectsOfType<TextMeshProUGUI>(true);
            int count = 0;

            foreach (var text in allTexts)
            {
                if (PrefabUtility.IsPartOfPrefabAsset(text)) continue;
                
                text.font = selectedFont;
                EditorUtility.SetDirty(text);
                count++;
            }

            if (count > 0)
            {
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
            }

            AssetDatabase.SaveAssets();
            
            EditorUtility.DisplayDialog("完成", 
                $"已将字体 '{selectedFont.name}' 应用到 {count} 个文本组件！\n\n" +
                "现在中文应该可以正常显示了。", 
                "知道了");
        }
    }

    /// <summary>
    /// Unicode 范围帮助窗口
    /// </summary>
    public class UnicodeRangeHelper : EditorWindow
    {
        private Vector2 scrollPos;

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Unicode 范围 - 支持所有中文", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            EditorGUILayout.HelpBox(
                "使用 Unicode 范围可以包含所有常用汉字（20000+ 字符）\n" +
                "适合需要输入任意中文的场景，如取名、聊天等", 
                MessageType.Info);

            EditorGUILayout.Space(10);

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            // 推荐配置
            DrawUnicodeRangeSection("推荐配置（完整中文支持）", 
                "4E00-9FFF, 0020-007E, 3000-303F, FF00-FFEF",
                "包含：\n" +
                "• 20992 个 CJK 统一汉字\n" +
                "• 英文字母和数字\n" +
                "• 中文标点符号\n" +
                "• 全角字符\n\n" +
                "图集大小：4096 x 4096 或更大");

            EditorGUILayout.Space(10);

            // 精简配置
            DrawUnicodeRangeSection("精简配置（常用汉字）", 
                "4E00-62FF, 6300-77FF, 7800-9FFF, 0020-007E, 3000-303F",
                "包含：\n" +
                "• 约 3500 个常用汉字\n" +
                "• 英文字母和数字\n" +
                "• 中文标点符号\n\n" +
                "图集大小：2048 x 2048");

            EditorGUILayout.Space(10);

            // 游戏专用配置
            DrawUnicodeRangeSection("游戏专用（最小）", 
                "0020-007E, 3000-303F",
                "仅包含：\n" +
                "• 英文字母和数字\n" +
                "• 基本标点符号\n\n" +
                "需要手动添加游戏中使用的汉字\n" +
                "图集大小：1024 x 1024");

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "使用步骤：\n" +
                "1. 在 Font Asset Creator 中选择 'Unicode Range (Hex)'\n" +
                "2. 复制上面的范围到 'Character Sequence (Hex)'\n" +
                "3. 设置合适的 Atlas Resolution\n" +
                "4. 点击 'Generate Font Atlas'", 
                MessageType.None);

            EditorGUILayout.Space(5);

            EditorGUILayout.HelpBox(
                "⚠️ 注意：\n" +
                "• 字符越多，生成时间越长，内存占用越大\n" +
                "• 推荐使用专业中文字体（思源黑体等）\n" +
                "• Arial 等西文字体对中文支持有限", 
                MessageType.Warning);
        }

        private void DrawUnicodeRangeSection(string title, string range, string description)
        {
            EditorGUILayout.BeginVertical("box");
            
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUILayout.Space(5);
            
            EditorGUILayout.TextArea(range, GUILayout.Height(40));
            
            if (GUILayout.Button("复制此范围"))
            {
                EditorGUIUtility.systemCopyBuffer = range;
                ShowNotification(new GUIContent("已复制！"));
            }
            
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField(description, EditorStyles.wordWrappedLabel);
            
            EditorGUILayout.EndVertical();
        }
    }
}
