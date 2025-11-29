using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using Megaloot.Inventory;
using Megaloot.Combat;
using Megaloot.Core;
using Megaloot.UI;

namespace Megaloot
{
    /// <summary>
    /// 真实 Megaloot 风格场景设置
    /// 特点：背包为中心，战斗在上方，单一界面
    /// </summary>
    public class AuthenticMegalootSetup
    {
        public static void CreateAuthenticMegalootScene()
        {
            CreateGameManager();
            CreateAuthenticMegalootUI();
            CreateInventoryGrid();
            CreateCombatSystem();
            SetupCamera();

            Debug.Log("✓ 真实 Megaloot 风格场景创建完成！");
        }

        private static void CreateGameManager()
        {
            if (GameObject.Find("GameManager") != null) return;
            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

        private static void CreateAuthenticMegalootUI()
        {
            if (GameObject.Find("Canvas") != null)
            {
                Debug.Log("Canvas 已存在");
                return;
            }

            // 创建 Canvas
            GameObject canvasGO = new GameObject("Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasGO.AddComponent<GraphicRaycaster>();

            // === 主容器 - 居中 ===
            GameObject mainContainer = new GameObject("MainContainer");
            mainContainer.transform.SetParent(canvasGO.transform, false);

            RectTransform mainRect = mainContainer.AddComponent<RectTransform>();
            mainRect.anchorMin = new Vector2(0.5f, 0.5f);
            mainRect.anchorMax = new Vector2(0.5f, 0.5f);
            mainRect.pivot = new Vector2(0.5f, 0.5f);
            mainRect.anchoredPosition = Vector2.zero;
            mainRect.sizeDelta = new Vector2(900, 1000);  // 固定大小，保持比例

            // === 顶部：战斗区域 ===
            CreateBattleArea(mainContainer);

            // === 中部：背包区域 ===
            CreateInventoryArea(mainContainer);

            // === 底部：状态栏 ===
            CreateBottomBar(mainContainer);

            // === 左上角：资源显示 ===
            CreateResourceDisplay(canvasGO);

            // === 右上角：设置按钮 ===
            CreateSettingsButton(canvasGO);

            Debug.Log("✓ 真实 Megaloot UI 创建完成");
        }

        // 战斗区域（顶部 30%）
        private static void CreateBattleArea(GameObject parent)
        {
            GameObject battleArea = new GameObject("BattleArea");
            battleArea.transform.SetParent(parent.transform, false);

            RectTransform rect = battleArea.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.7f);
            rect.anchorMax = new Vector2(1, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = battleArea.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.95f);

            // 敌人显示区域
            GameObject enemyDisplay = new GameObject("EnemyDisplay");
            enemyDisplay.transform.SetParent(battleArea.transform, false);

            RectTransform enemyRect = enemyDisplay.AddComponent<RectTransform>();
            enemyRect.anchorMin = new Vector2(0.1f, 0.3f);
            enemyRect.anchorMax = new Vector2(0.9f, 0.9f);
            enemyRect.offsetMin = Vector2.zero;
            enemyRect.offsetMax = Vector2.zero;

            // 敌人名称
            CreateText(enemyDisplay, "EnemyName", new Vector2(0.5f, 0.9f), 
                "史莱姆 Lv.1", 24, TextAlignmentOptions.Center);

            // 敌人血条
            CreateHealthBar(enemyDisplay, "EnemyHealth", 
                new Vector2(0.1f, 0.65f), new Vector2(0.9f, 0.75f), 
                Color.red, "50/50");

            // 敌人图标/精灵占位
            GameObject enemyIcon = new GameObject("EnemyIcon");
            enemyIcon.transform.SetParent(enemyDisplay.transform, false);

            RectTransform iconRect = enemyIcon.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.35f, 0.15f);
            iconRect.anchorMax = new Vector2(0.65f, 0.55f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;

            Image iconImage = enemyIcon.AddComponent<Image>();
            iconImage.color = new Color(0.8f, 0.2f, 0.2f, 0.5f);

            // 回合指示器
            CreateText(battleArea, "TurnIndicator", new Vector2(0.5f, 0.1f), 
                "回合 1", 18, TextAlignmentOptions.Center);
        }

        // 背包区域（中部 60%）
        private static void CreateInventoryArea(GameObject parent)
        {
            GameObject inventoryArea = new GameObject("InventoryArea");
            inventoryArea.transform.SetParent(parent.transform, false);

            RectTransform rect = inventoryArea.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.1f);
            rect.anchorMax = new Vector2(1, 0.7f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = inventoryArea.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.12f, 0.15f, 0.95f);

            // 标题
            CreateText(inventoryArea, "Title", new Vector2(0.5f, 0.97f), 
                "背包", 22, TextAlignmentOptions.Center);

            // 网格容器
            GameObject gridContainer = new GameObject("GridContainer");
            gridContainer.transform.SetParent(inventoryArea.transform, false);

            RectTransform gridRect = gridContainer.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.05f, 0.05f);
            gridRect.anchorMax = new Vector2(0.95f, 0.92f);
            gridRect.offsetMin = Vector2.zero;
            gridRect.offsetMax = Vector2.zero;

            // 使用 GridLayoutGroup
            GridLayoutGroup grid = gridContainer.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(75, 75);
            grid.spacing = new Vector2(5, 5);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 8;
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.padding = new RectOffset(10, 10, 10, 10);

            // 添加背景网格线（可选）
            CreateGridBackground(gridContainer);
        }

        // 底部状态栏（底部 10%）
        private static void CreateBottomBar(GameObject parent)
        {
            GameObject bottomBar = new GameObject("BottomBar");
            bottomBar.transform.SetParent(parent.transform, false);

            RectTransform rect = bottomBar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0.1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = bottomBar.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.95f);

            // 玩家血条
            CreateHealthBar(bottomBar, "PlayerHealth", 
                new Vector2(0.05f, 0.4f), new Vector2(0.45f, 0.7f), 
                Color.cyan, "100/100");

            // 操作按钮
            CreateCompactButton(bottomBar, "开始", new Vector2(0.55f, 0.5f), 100, 40);
            CreateCompactButton(bottomBar, "生成", new Vector2(0.7f, 0.5f), 100, 40);
            CreateCompactButton(bottomBar, "清空", new Vector2(0.85f, 0.5f), 100, 40);
        }

        // 资源显示（左上角）
        private static void CreateResourceDisplay(GameObject parent)
        {
            GameObject resourceDisplay = new GameObject("ResourceDisplay");
            resourceDisplay.transform.SetParent(parent.transform, false);

            RectTransform rect = resourceDisplay.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(20, -20);
            rect.sizeDelta = new Vector2(300, 120);

            Image bg = resourceDisplay.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

            // 金币
            CreateText(resourceDisplay, "Gold", new Vector2(0.5f, 0.75f), 
                "💰 金币: 0", 20, TextAlignmentOptions.Center);

            // 等级
            CreateText(resourceDisplay, "Level", new Vector2(0.5f, 0.5f), 
                "⭐ 等级: 1", 20, TextAlignmentOptions.Center);

            // 关卡
            CreateText(resourceDisplay, "Stage", new Vector2(0.5f, 0.25f), 
                "🏰 第 1 关", 20, TextAlignmentOptions.Center);
        }

        // 设置按钮（右上角）
        private static void CreateSettingsButton(GameObject parent)
        {
            GameObject settingsBtn = new GameObject("SettingsButton");
            settingsBtn.transform.SetParent(parent.transform, false);

            RectTransform rect = settingsBtn.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(1, 1);
            rect.anchoredPosition = new Vector2(-20, -20);
            rect.sizeDelta = new Vector2(60, 60);

            Image image = settingsBtn.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.3f, 0.9f);

            Button button = settingsBtn.AddComponent<Button>();

            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(settingsBtn.transform, false);

            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            TextMeshProUGUI text = textGO.AddComponent<TextMeshProUGUI>();
            text.text = "⚙️";
            text.fontSize = 32;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
        }

        // 辅助方法
        private static void CreateText(GameObject parent, string name, Vector2 anchorPos, 
            string content, int fontSize, TextAlignmentOptions alignment)
        {
            GameObject textGO = new GameObject(name);
            textGO.transform.SetParent(parent.transform, false);

            RectTransform rect = textGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(300, 40);

            TextMeshProUGUI text = textGO.AddComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.enableWordWrapping = false;
        }

        private static void CreateHealthBar(GameObject parent, string name, 
            Vector2 anchorMin, Vector2 anchorMax, Color color, string labelText)
        {
            GameObject barGO = new GameObject(name);
            barGO.transform.SetParent(parent.transform, false);

            RectTransform rect = barGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = barGO.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

            // 填充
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

            // 文本标签
            GameObject labelGO = new GameObject("Label");
            labelGO.transform.SetParent(barGO.transform, false);

            RectTransform labelRect = labelGO.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            TextMeshProUGUI label = labelGO.AddComponent<TextMeshProUGUI>();
            label.text = labelText;
            label.fontSize = 16;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.fontStyle = FontStyles.Bold;
        }

        private static void CreateCompactButton(GameObject parent, string text, 
            Vector2 anchorPos, float width, float height)
        {
            GameObject buttonGO = new GameObject($"Button_{text}");
            buttonGO.transform.SetParent(parent.transform, false);

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(width, height);

            Image image = buttonGO.AddComponent<Image>();
            image.color = new Color(0.25f, 0.35f, 0.55f, 1f);

            Button button = buttonGO.AddComponent<Button>();

            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform, false);

            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            TextMeshProUGUI buttonText = textGO.AddComponent<TextMeshProUGUI>();
            buttonText.text = text;
            buttonText.fontSize = 16;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.color = Color.white;
        }

        private static void CreateGridBackground(GameObject parent)
        {
            GameObject gridBg = new GameObject("GridBackground");
            gridBg.transform.SetParent(parent.transform, false);
            gridBg.transform.SetAsFirstSibling();

            RectTransform rect = gridBg.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = gridBg.AddComponent<Image>();
            image.color = new Color(0.15f, 0.15f, 0.18f, 0.5f);
        }

        private static void CreateInventoryGrid()
        {
            if (GameObject.Find("InventoryGrid") != null) return;
            GameObject gridGO = new GameObject("InventoryGrid");
            gridGO.AddComponent<InventoryGrid>();
        }

        private static void CreateCombatSystem()
        {
            if (GameObject.Find("CombatManager") != null) return;

            GameObject combatManagerGO = new GameObject("CombatManager");
            combatManagerGO.AddComponent<CombatManager>();

            GameObject playerGO = new GameObject("Player");
            playerGO.transform.position = new Vector3(-3, 0, 0);
            playerGO.AddComponent<PlayerCombatant>();

            GameObject enemyContainer = new GameObject("Enemies");
            enemyContainer.transform.position = new Vector3(3, 0, 0);

            for (int i = 0; i < 3; i++)
            {
                GameObject enemyGO = new GameObject($"Enemy_{i + 1}");
                enemyGO.transform.SetParent(enemyContainer.transform);
                enemyGO.transform.localPosition = new Vector3(0, i * 1.5f - 1.5f, 0);
                enemyGO.AddComponent<EnemyCombatant>();
            }
        }

        private static void SetupCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraGO = new GameObject("Main Camera");
                mainCamera = cameraGO.AddComponent<Camera>();
                cameraGO.tag = "MainCamera";
            }

            mainCamera.transform.position = new Vector3(0, 0, -10);
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 5;
            mainCamera.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
        }
    }
}
