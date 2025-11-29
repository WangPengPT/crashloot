using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace Megaloot
{
    /// <summary>
    /// UI 预制体生成器 - 为每个 UI 创建独立预制体
    /// </summary>
    public class UIPrefabGenerator : EditorWindow
    {
        private const string PREFAB_PATH = "Assets/_Project/Prefabs/UI/";

        // [MenuItem("Megaloot/UI 工具/生成背包 UI 预制体")]
        public static void GenerateInventoryUIPrefab()
        {
            GameObject ui = CreateInventoryUI();
            SaveAsPrefab(ui, "InventoryUI.prefab");
            DestroyImmediate(ui);
            Debug.Log("✓ 背包 UI 预制体已生成");
        }

        // [MenuItem("Megaloot/UI 工具/生成战斗 UI 预制体")]
        public static void GenerateCombatUIPrefab()
        {
            GameObject ui = CreateCombatUI();
            SaveAsPrefab(ui, "CombatUI.prefab");
            DestroyImmediate(ui);
            Debug.Log("✓ 战斗 UI 预制体已生成");
        }

        // [MenuItem("Megaloot/UI 工具/生成主菜单 UI 预制体")]
        public static void GenerateMainMenuUIPrefab()
        {
            GameObject ui = CreateMainMenuUI();
            SaveAsPrefab(ui, "MainMenuUI.prefab");
            DestroyImmediate(ui);
            Debug.Log("✓ 主菜单 UI 预制体已生成");
        }

        // [MenuItem("Megaloot/UI 工具/生成所有 UI 预制体")]
        public static void GenerateAllUIPrefabs()
        {
            GenerateInventoryUIPrefab();
            GenerateCombatUIPrefab();
            GenerateMainMenuUIPrefab();
            Debug.Log("✓ 所有 UI 预制体已生成");
        }

        // 创建背包 UI
        private static GameObject CreateInventoryUI()
        {
            GameObject panel = new GameObject("InventoryUI");
            
            // 全屏相对布局
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

            // 添加标题 - 顶部居中
            CreateTitle(panel, "背包", new Vector2(0.5f, 0.95f));

            // 添加网格容器 - 相对布局，占据中央区域
            GameObject gridContainer = new GameObject("GridContainer");
            gridContainer.transform.SetParent(panel.transform, false);
            
            RectTransform gridRect = gridContainer.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.1f, 0.1f);
            gridRect.anchorMax = new Vector2(0.9f, 0.85f);
            gridRect.offsetMin = Vector2.zero;
            gridRect.offsetMax = Vector2.zero;

            GridLayoutGroup grid = gridContainer.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(64, 64);
            grid.spacing = new Vector2(4, 4);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 10;
            grid.childAlignment = TextAnchor.UpperLeft;

            // 添加关闭按钮 - 右上角
            CreateButton(panel, "关闭", new Vector2(0.95f, 0.95f), () => {});

            return panel;
        }

        // 创建战斗 UI
        private static GameObject CreateCombatUI()
        {
            GameObject panel = new GameObject("CombatUI");
            
            // 全屏相对布局
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // 玩家血条 - 左上角
            CreateHealthBar(panel, "PlayerHealth", new Vector2(0.05f, 0.95f), new Vector2(0.35f, 0.95f), Color.cyan);

            // 敌人血条 - 右上角
            CreateHealthBar(panel, "EnemyHealth", new Vector2(0.65f, 0.95f), new Vector2(0.95f, 0.95f), Color.red);

            // 战斗日志 - 中央区域
            CreateCombatLog(panel);

            // 开始战斗按钮 - 底部居中
            CreateButton(panel, "开始战斗", new Vector2(0.5f, 0.08f), () => {});

            return panel;
        }

        // 创建主菜单 UI
        private static GameObject CreateMainMenuUI()
        {
            GameObject panel = new GameObject("MainMenuUI");
            
            // 全屏相对布局
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.05f, 0.1f, 1f);

            // 标题 - 顶部居中
            CreateTitle(panel, "Megaloot Clone", new Vector2(0.5f, 0.75f), 48);

            // 按钮组 - 垂直居中排列
            CreateButton(panel, "开始游戏", new Vector2(0.5f, 0.55f), () => {});
            CreateButton(panel, "继续游戏", new Vector2(0.5f, 0.45f), () => {});
            CreateButton(panel, "设置", new Vector2(0.5f, 0.35f), () => {});
            CreateButton(panel, "退出", new Vector2(0.5f, 0.25f), () => {});

            return panel;
        }

        // 辅助方法：创建标题
        private static void CreateTitle(GameObject parent, string text, Vector2 anchorPosition, int fontSize = 32)
        {
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(parent.transform, false);

            // 使用相对布局
            RectTransform rect = titleGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPosition;
            rect.anchorMax = anchorPosition;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(400, 80);

            TextMeshProUGUI title = titleGO.AddComponent<TextMeshProUGUI>();
            title.text = text;
            title.fontSize = fontSize;
            title.alignment = TextAlignmentOptions.Center;
            title.color = Color.white;
            title.enableWordWrapping = true;
        }
        
        // 重载方法保持兼容性
        private static void CreateTitle(GameObject parent, string text, int fontSize = 32)
        {
            CreateTitle(parent, text, new Vector2(0.5f, 0.9f), fontSize);
        }

        // 辅助方法：创建按钮
        private static GameObject CreateButton(GameObject parent, string text, Vector2 anchorPos, System.Action onClick)
        {
            GameObject buttonGO = new GameObject($"Button_{text}");
            buttonGO.transform.SetParent(parent.transform, false);

            // 使用相对布局 - 按钮固定大小但位置相对
            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(200, 50);

            Image image = buttonGO.AddComponent<Image>();
            image.color = new Color(0.2f, 0.3f, 0.5f, 1f);

            Button button = buttonGO.AddComponent<Button>();
            if (onClick != null)
            {
                button.onClick.AddListener(() => onClick());
            }

            // 按钮文本 - 填充整个按钮
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform, false);

            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            TextMeshProUGUI buttonText = textGO.AddComponent<TextMeshProUGUI>();
            buttonText.text = text;
            buttonText.fontSize = 24;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.color = Color.white;
            buttonText.enableWordWrapping = false;

            return buttonGO;
        }

        // 辅助方法：创建血条（相对布局版本）
        private static void CreateHealthBar(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            GameObject barGO = new GameObject(name);
            barGO.transform.SetParent(parent.transform, false);

            // 使用相对布局 - 血条宽度随屏幕缩放
            RectTransform rect = barGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = barGO.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // 血条填充 - 相对于血条容器
            GameObject fillGO = new GameObject("Fill");
            fillGO.transform.SetParent(barGO.transform, false);

            RectTransform fillRect = fillGO.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(2, 2);
            fillRect.offsetMax = new Vector2(-2, -2);

            Image fill = fillGO.AddComponent<Image>();
            fill.color = color;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
        }

        // 辅助方法：创建战斗日志
        private static void CreateCombatLog(GameObject parent)
        {
            GameObject logGO = new GameObject("CombatLog");
            logGO.transform.SetParent(parent.transform, false);

            RectTransform rect = logGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.1f, 0.2f);
            rect.anchorMax = new Vector2(0.9f, 0.7f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = logGO.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.5f);

            // 滚动视图
            ScrollRect scroll = logGO.AddComponent<ScrollRect>();
            scroll.vertical = true;
            scroll.horizontal = false;

            // 内容容器
            GameObject contentGO = new GameObject("Content");
            contentGO.transform.SetParent(logGO.transform, false);

            RectTransform contentRect = contentGO.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 500);

            scroll.content = contentRect;

            VerticalLayoutGroup layout = contentGO.AddComponent<VerticalLayoutGroup>();
            layout.childForceExpandHeight = false;
        }

        // 保存为预制体
        private static void SaveAsPrefab(GameObject obj, string fileName)
        {
            // 确保目录存在
            if (!System.IO.Directory.Exists(PREFAB_PATH))
            {
                System.IO.Directory.CreateDirectory(PREFAB_PATH);
                AssetDatabase.Refresh();
            }

            string fullPath = PREFAB_PATH + fileName;
            PrefabUtility.SaveAsPrefabAsset(obj, fullPath);
        }
    }
}
