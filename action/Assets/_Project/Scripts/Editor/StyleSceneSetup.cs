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
    /// Megaloot 风格场景设置 - 背包为主，战斗在侧边
    /// </summary>
    public class StyleSceneSetup
    {
        public static void CreateMegalootStyleScene()
        {
            // 1. 创建 GameManager
            CreateGameManager();

            // 2. 创建 Megaloot 风格的 UI
            CreateMegalootUI();

            // 3. 创建背包网格
            CreateInventoryGrid();

            // 4. 创建战斗系统
            CreateCombatSystem();

            // 5. 设置相机
            SetupCamera();

            Debug.Log("✓ Megaloot 风格场景创建完成！");
        }

        private static void CreateGameManager()
        {
            if (GameObject.Find("GameManager") != null)
            {
                Debug.Log("GameManager 已存在");
                return;
            }

            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
            Debug.Log("✓ GameManager 创建完成");
        }

        private static void CreateMegalootUI()
        {
            // 检查是否已有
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

            // === 左侧：背包区域（占 60%） ===
            GameObject inventoryArea = CreateInventoryArea(canvasGO);

            // === 右侧：战斗区域（占 40%） ===
            GameObject combatArea = CreateCombatArea(canvasGO);

            // === 顶部：状态栏 ===
            GameObject statusBar = CreateStatusBar(canvasGO);

            // === 底部：操作按钮 ===
            GameObject actionBar = CreateActionBar(canvasGO);

            // 添加 InventoryUI 组件
            InventoryUI InventoryUI = canvasGO.AddComponent<InventoryUI>();
            SetInventoryUIReferences(InventoryUI, inventoryArea, combatArea);

            Debug.Log("✓ Megaloot 风格 UI 创建完成");
        }

        // 创建背包区域（左侧 60%）
        private static GameObject CreateInventoryArea(GameObject parent)
        {
            GameObject area = new GameObject("InventoryArea");
            area.transform.SetParent(parent.transform, false);

            RectTransform rect = area.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.08f);      // 左下角，留出底部操作栏
            rect.anchorMax = new Vector2(0.6f, 0.92f);   // 占据左侧 60%，留出顶部状态栏
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = area.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.12f, 0.15f, 0.95f);

            // 标题
            CreateLabel(area, "背包", new Vector2(0.5f, 0.97f), 28, TextAlignmentOptions.Center);

            // 网格容器
            GameObject gridContainer = new GameObject("GridContainer");
            gridContainer.transform.SetParent(area.transform, false);

            RectTransform gridRect = gridContainer.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.05f, 0.05f);
            gridRect.anchorMax = new Vector2(0.95f, 0.92f);
            gridRect.offsetMin = Vector2.zero;
            gridRect.offsetMax = Vector2.zero;

            GridLayoutGroup grid = gridContainer.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(70, 70);
            grid.spacing = new Vector2(4, 4);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 8;
            grid.childAlignment = TextAnchor.UpperLeft;

            return area;
        }

        // 创建战斗区域（右侧 40%）
        private static GameObject CreateCombatArea(GameObject parent)
        {
            GameObject area = new GameObject("CombatArea");
            area.transform.SetParent(parent.transform, false);

            RectTransform rect = area.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.6f, 0.08f);   // 右侧 40%
            rect.anchorMax = new Vector2(1f, 0.92f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = area.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.95f);

            // 标题
            CreateLabel(area, "战斗", new Vector2(0.5f, 0.97f), 28, TextAlignmentOptions.Center);

            // === 玩家区域（上半部分） ===
            GameObject playerArea = new GameObject("PlayerArea");
            playerArea.transform.SetParent(area.transform, false);

            RectTransform playerRect = playerArea.AddComponent<RectTransform>();
            playerRect.anchorMin = new Vector2(0.05f, 0.55f);
            playerRect.anchorMax = new Vector2(0.95f, 0.92f);
            playerRect.offsetMin = Vector2.zero;
            playerRect.offsetMax = Vector2.zero;

            Image playerBg = playerArea.AddComponent<Image>();
            playerBg.color = new Color(0.1f, 0.3f, 0.4f, 0.3f);

            CreateLabel(playerArea, "玩家", new Vector2(0.5f, 0.95f), 20, TextAlignmentOptions.Center);
            CreateHealthBar(playerArea, "PlayerHealth", new Vector2(0.1f, 0.8f), new Vector2(0.9f, 0.88f), Color.cyan);
            CreateLabel(playerArea, "HP: 100/100", new Vector2(0.5f, 0.7f), 18, TextAlignmentOptions.Center);
            CreateLabel(playerArea, "攻击: 25", new Vector2(0.5f, 0.55f), 16, TextAlignmentOptions.Center);
            CreateLabel(playerArea, "防御: 10", new Vector2(0.5f, 0.4f), 16, TextAlignmentOptions.Center);

            // === 敌人区域（中间部分） ===
            GameObject enemyArea = new GameObject("EnemyArea");
            enemyArea.transform.SetParent(area.transform, false);

            RectTransform enemyRect = enemyArea.AddComponent<RectTransform>();
            enemyRect.anchorMin = new Vector2(0.05f, 0.25f);
            enemyRect.anchorMax = new Vector2(0.95f, 0.52f);
            enemyRect.offsetMin = Vector2.zero;
            enemyRect.offsetMax = Vector2.zero;

            Image enemyBg = enemyArea.AddComponent<Image>();
            enemyBg.color = new Color(0.4f, 0.1f, 0.1f, 0.3f);

            CreateLabel(enemyArea, "敌人", new Vector2(0.5f, 0.95f), 20, TextAlignmentOptions.Center);
            CreateHealthBar(enemyArea, "EnemyHealth", new Vector2(0.1f, 0.75f), new Vector2(0.9f, 0.83f), Color.red);
            CreateLabel(enemyArea, "史莱姆 Lv.1", new Vector2(0.5f, 0.6f), 18, TextAlignmentOptions.Center);
            CreateLabel(enemyArea, "HP: 50/50", new Vector2(0.5f, 0.4f), 16, TextAlignmentOptions.Center);

            // === 战斗日志（下半部分） ===
            GameObject logArea = new GameObject("CombatLog");
            logArea.transform.SetParent(area.transform, false);

            RectTransform logRect = logArea.AddComponent<RectTransform>();
            logRect.anchorMin = new Vector2(0.05f, 0.05f);
            logRect.anchorMax = new Vector2(0.95f, 0.22f);
            logRect.offsetMin = Vector2.zero;
            logRect.offsetMax = Vector2.zero;

            Image logBg = logArea.AddComponent<Image>();
            logBg.color = new Color(0, 0, 0, 0.5f);

            // 滚动视图
            ScrollRect scroll = logArea.AddComponent<ScrollRect>();
            scroll.vertical = true;
            scroll.horizontal = false;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(logArea.transform, false);

            RectTransform contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 300);

            scroll.content = contentRect;

            VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
            layout.childForceExpandHeight = false;
            layout.childControlHeight = true;
            layout.spacing = 2;

            return area;
        }

        // 创建顶部状态栏
        private static GameObject CreateStatusBar(GameObject parent)
        {
            GameObject bar = new GameObject("StatusBar");
            bar.transform.SetParent(parent.transform, false);

            RectTransform rect = bar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.92f);
            rect.anchorMax = new Vector2(1, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = bar.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.95f);

            // 关卡信息
            CreateLabel(bar, "第 1 关", new Vector2(0.1f, 0.5f), 24, TextAlignmentOptions.Left);

            // 金币
            CreateLabel(bar, "💰 金币: 0", new Vector2(0.35f, 0.5f), 22, TextAlignmentOptions.Center);

            // 经验
            CreateLabel(bar, "⭐ 等级: 1", new Vector2(0.6f, 0.5f), 22, TextAlignmentOptions.Center);

            // 设置按钮
            CreateSimpleButton(bar, "⚙️", new Vector2(0.95f, 0.5f));

            return bar;
        }

        // 创建底部操作栏
        private static GameObject CreateActionBar(GameObject parent)
        {
            GameObject bar = new GameObject("ActionBar");
            bar.transform.SetParent(parent.transform, false);

            RectTransform rect = bar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0.08f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = bar.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.95f);

            // 按钮组
            CreateActionButton(bar, "⚔️ 开始战斗 (C)", new Vector2(0.15f, 0.5f));
            CreateActionButton(bar, "🎲 生成装备 (Space)", new Vector2(0.4f, 0.5f));
            CreateActionButton(bar, "🗑️ 清空背包 (X)", new Vector2(0.65f, 0.5f));
            CreateActionButton(bar, "❓ 帮助 (H)", new Vector2(0.85f, 0.5f));

            return bar;
        }

        // 辅助方法
        private static void CreateLabel(GameObject parent, string text, Vector2 anchorPos, int fontSize, TextAlignmentOptions alignment)
        {
            GameObject labelGO = new GameObject($"Label_{text}");
            labelGO.transform.SetParent(parent.transform, false);

            RectTransform rect = labelGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(200, 40);

            TextMeshProUGUI label = labelGO.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = Color.white;
            label.enableWordWrapping = false;
        }

        private static void CreateHealthBar(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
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

        private static void CreateActionButton(GameObject parent, string text, Vector2 anchorPos)
        {
            GameObject buttonGO = new GameObject($"Button_{text}");
            buttonGO.transform.SetParent(parent.transform, false);

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(220, 50);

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
            buttonText.fontSize = 18;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.color = Color.white;
        }

        private static void CreateSimpleButton(GameObject parent, string text, Vector2 anchorPos)
        {
            GameObject buttonGO = new GameObject($"Button_{text}");
            buttonGO.transform.SetParent(parent.transform, false);

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(60, 60);

            Image image = buttonGO.AddComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.4f, 1f);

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
            buttonText.fontSize = 28;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.color = Color.white;
        }

        private static void SetInventoryUIReferences(InventoryUI InventoryUI, GameObject inventoryArea, GameObject combatArea)
        {
            var type = typeof(InventoryUI);
            
            type.GetField("inventoryPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(InventoryUI, inventoryArea);
            
            Transform gridContainer = inventoryArea.transform.Find("GridContainer");
            type.GetField("gridContainer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(InventoryUI, gridContainer);
            
            type.GetField("itemInfoPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(InventoryUI, combatArea);
        }

        private static void CreateInventoryGrid()
        {
            if (GameObject.Find("InventoryGrid") != null)
            {
                Debug.Log("InventoryGrid 已存在");
                return;
            }

            GameObject gridGO = new GameObject("InventoryGrid");
            gridGO.AddComponent<InventoryGrid>();
            
            Debug.Log("✓ 背包网格创建完成");
        }

        private static void CreateCombatSystem()
        {
            if (GameObject.Find("CombatManager") != null)
            {
                Debug.Log("CombatManager 已存在");
                return;
            }

            GameObject combatManagerGO = new GameObject("CombatManager");
            CombatManager CombatManager = combatManagerGO.AddComponent<CombatManager>();

            GameObject playerGO = new GameObject("Player");
            playerGO.transform.position = new Vector3(-3, 0, 0);
            PlayerCombatant player = playerGO.AddComponent<PlayerCombatant>();
            
            SpriteRenderer playerSprite = playerGO.AddComponent<SpriteRenderer>();
            playerSprite.color = Color.cyan;

            GameObject enemyContainer = new GameObject("Enemies");
            enemyContainer.transform.position = new Vector3(3, 0, 0);

            for (int i = 0; i < 3; i++)
            {
                GameObject enemyGO = new GameObject($"Enemy_{i + 1}");
                enemyGO.transform.SetParent(enemyContainer.transform);
                enemyGO.transform.localPosition = new Vector3(0, i * 1.5f - 1.5f, 0);
                
                EnemyCombatant enemy = enemyGO.AddComponent<EnemyCombatant>();
                
                SpriteRenderer enemySprite = enemyGO.AddComponent<SpriteRenderer>();
                enemySprite.color = Color.red;
            }

            Debug.Log("✓ 战斗系统创建完成");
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
            mainCamera.backgroundColor = new Color(0.1f, 0.1f, 0.15f);

            Debug.Log("✓ 相机设置完成");
        }
    }
}
