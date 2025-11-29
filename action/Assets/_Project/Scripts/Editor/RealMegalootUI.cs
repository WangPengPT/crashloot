using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using Megaloot.Inventory;
using Megaloot.Combat;
using Megaloot.Core;
using Megaloot.UI;

namespace Megaloot
{
    /// <summary>
    /// 真实 Megaloot UI - 基于官方截图
    /// 左侧：背包网格（占 70%）
    /// 右侧：角色信息 + 敌人信息 + 战斗按钮（占 30%）
    /// </summary>
    public class RealMegalootUI
    {
        public static void CreateRealMegalootScene()
        {
            CreateGameManager();
            CreateRealMegalootUI();
            CreateInventoryGrid();
            CreateCombatSystem();
            SetupCamera();

            Debug.Log("✓ 真实 Megaloot UI 创建完成！");
        }

        private static void CreateGameManager()
        {
            if (GameObject.Find("GameManager") != null) return;
            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

        private static void CreateRealMegalootUI()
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

            // 背景
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(canvasGO.transform, false);
            RectTransform bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImage = bg.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.12f, 1f);

            // === 左侧：背包区域（70%）===
            CreateInventoryArea(canvasGO);

            // === 右侧：信息面板（30%）===
            CreateInfoPanel(canvasGO);

            // === 顶部：资源栏 ===
            CreateTopBar(canvasGO);

            Debug.Log("✓ 真实 Megaloot UI 创建完成");
        }

        // 左侧背包区域（70% 宽度）
        private static void CreateInventoryArea(GameObject parent)
        {
            GameObject inventoryArea = new GameObject("InventoryArea");
            inventoryArea.transform.SetParent(parent.transform, false);

            RectTransform rect = inventoryArea.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0.7f, 1f);
            rect.offsetMin = new Vector2(10, 10);
            rect.offsetMax = new Vector2(-5, -10);

            Image bg = inventoryArea.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.18f, 0.95f);

            // 标题
            GameObject title = new GameObject("Title");
            title.transform.SetParent(inventoryArea.transform, false);
            RectTransform titleRect = title.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 1);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.pivot = new Vector2(0.5f, 1);
            titleRect.anchoredPosition = new Vector2(0, -10);
            titleRect.sizeDelta = new Vector2(0, 50);

            Text titleText = title.AddComponent<Text>();
            titleText.text = "背包";
            titleText.fontSize = 32;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = new Color(0.9f, 0.9f, 0.95f, 1f);
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // 网格容器
            GameObject gridContainer = new GameObject("GridContainer");
            gridContainer.transform.SetParent(inventoryArea.transform, false);

            RectTransform gridRect = gridContainer.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.05f, 0.05f);
            gridRect.anchorMax = new Vector2(0.95f, 0.92f);
            gridRect.offsetMin = Vector2.zero;
            gridRect.offsetMax = Vector2.zero;

            // 网格布局 - 10x8 网格
            GridLayoutGroup grid = gridContainer.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(80, 80);
            grid.spacing = new Vector2(5, 5);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 10;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.padding = new RectOffset(10, 10, 10, 10);

            // 网格背景
            Image gridBg = gridContainer.AddComponent<Image>();
            gridBg.color = new Color(0.12f, 0.12f, 0.15f, 0.8f);
        }

        // 右侧信息面板（30% 宽度）
        private static void CreateInfoPanel(GameObject parent)
        {
            GameObject infoPanel = new GameObject("InfoPanel");
            infoPanel.transform.SetParent(parent.transform, false);

            RectTransform rect = infoPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.7f, 0);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.offsetMin = new Vector2(5, 10);
            rect.offsetMax = new Vector2(-10, -10);

            Image bg = infoPanel.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.18f, 0.95f);

            // === 上部：角色信息（40%）===
            CreatePlayerInfo(infoPanel);

            // === 中部：敌人信息（35%）===
            CreateEnemyInfo(infoPanel);

            // === 下部：战斗控制（25%）===
            CreateCombatControls(infoPanel);
        }

        // 角色信息区域
        private static void CreatePlayerInfo(GameObject parent)
        {
            GameObject playerInfo = new GameObject("PlayerInfo");
            playerInfo.transform.SetParent(parent.transform, false);

            RectTransform rect = playerInfo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.6f);
            rect.anchorMax = new Vector2(1, 1f);
            rect.offsetMin = new Vector2(10, 5);
            rect.offsetMax = new Vector2(-10, -10);

            Image bg = playerInfo.AddComponent<Image>();
            bg.color = new Color(0.18f, 0.25f, 0.35f, 0.5f);

            // 标题
            CreateLabel(playerInfo, "玩家", new Vector2(0.5f, 0.95f), 24, FontStyle.Bold);

            // 角色头像占位
            GameObject avatar = new GameObject("Avatar");
            avatar.transform.SetParent(playerInfo.transform, false);
            RectTransform avatarRect = avatar.AddComponent<RectTransform>();
            avatarRect.anchorMin = new Vector2(0.5f, 0.55f);
            avatarRect.anchorMax = new Vector2(0.5f, 0.55f);
            avatarRect.pivot = new Vector2(0.5f, 0.5f);
            avatarRect.sizeDelta = new Vector2(120, 120);
            Image avatarImg = avatar.AddComponent<Image>();
            avatarImg.color = new Color(0.3f, 0.5f, 0.7f, 0.8f);

            // 生命值
            CreateStatBar(playerInfo, "HP", new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.38f), 
                Color.green, "100/100");

            // 属性显示
            CreateLabel(playerInfo, "⚔️ 攻击: 25", new Vector2(0.5f, 0.2f), 18, FontStyle.Normal);
            CreateLabel(playerInfo, "🛡️ 防御: 10", new Vector2(0.5f, 0.1f), 18, FontStyle.Normal);
        }

        // 敌人信息区域
        private static void CreateEnemyInfo(GameObject parent)
        {
            GameObject enemyInfo = new GameObject("EnemyInfo");
            enemyInfo.transform.SetParent(parent.transform, false);

            RectTransform rect = enemyInfo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.25f);
            rect.anchorMax = new Vector2(1, 0.59f);
            rect.offsetMin = new Vector2(10, 5);
            rect.offsetMax = new Vector2(-10, -5);

            Image bg = enemyInfo.AddComponent<Image>();
            bg.color = new Color(0.35f, 0.18f, 0.18f, 0.5f);

            // 标题
            CreateLabel(enemyInfo, "敌人", new Vector2(0.5f, 0.95f), 24, FontStyle.Bold);

            // 敌人名称
            CreateLabel(enemyInfo, "史莱姆 Lv.1", new Vector2(0.5f, 0.8f), 20, FontStyle.Normal);

            // 敌人图标占位
            GameObject enemyIcon = new GameObject("EnemyIcon");
            enemyIcon.transform.SetParent(enemyInfo.transform, false);
            RectTransform iconRect = enemyIcon.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.45f);
            iconRect.anchorMax = new Vector2(0.5f, 0.45f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(100, 100);
            Image iconImg = enemyIcon.AddComponent<Image>();
            iconImg.color = new Color(0.7f, 0.3f, 0.3f, 0.8f);

            // 生命值
            CreateStatBar(enemyInfo, "HP", new Vector2(0.1f, 0.15f), new Vector2(0.9f, 0.23f), 
                Color.red, "50/50");
        }

        // 战斗控制区域
        private static void CreateCombatControls(GameObject parent)
        {
            GameObject controls = new GameObject("CombatControls");
            controls.transform.SetParent(parent.transform, false);

            RectTransform rect = controls.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0.24f);
            rect.offsetMin = new Vector2(10, 10);
            rect.offsetMax = new Vector2(-10, -5);

            Image bg = controls.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f, 0.5f);

            // 战斗按钮
            CreateBigButton(controls, "⚔️ 开始战斗", new Vector2(0.5f, 0.7f), 
                new Vector2(0, 0), new Vector2(-20, 50));

            // 其他按钮
            CreateSmallButton(controls, "🎲 生成", new Vector2(0.25f, 0.25f));
            CreateSmallButton(controls, "🗑️ 清空", new Vector2(0.75f, 0.25f));
        }

        // 顶部资源栏
        private static void CreateTopBar(GameObject parent)
        {
            GameObject topBar = new GameObject("TopBar");
            topBar.transform.SetParent(parent.transform, false);

            RectTransform rect = topBar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0, 60);

            Image bg = topBar.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.12f, 0.15f, 0.95f);

            // 金币
            CreateResourceLabel(topBar, "💰 金币: 0", new Vector2(0.15f, 0.5f));

            // 等级
            CreateResourceLabel(topBar, "⭐ 等级: 1", new Vector2(0.35f, 0.5f));

            // 关卡
            CreateResourceLabel(topBar, "🏰 第 1 关", new Vector2(0.55f, 0.5f));

            // 设置按钮
            GameObject settingsBtn = new GameObject("SettingsButton");
            settingsBtn.transform.SetParent(topBar.transform, false);
            RectTransform btnRect = settingsBtn.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.95f, 0.5f);
            btnRect.anchorMax = new Vector2(0.95f, 0.5f);
            btnRect.pivot = new Vector2(0.5f, 0.5f);
            btnRect.sizeDelta = new Vector2(50, 50);

            Image btnImg = settingsBtn.AddComponent<Image>();
            btnImg.color = new Color(0.25f, 0.25f, 0.3f, 1f);

            Button btn = settingsBtn.AddComponent<Button>();

            GameObject btnText = new GameObject("Text");
            btnText.transform.SetParent(settingsBtn.transform, false);
            RectTransform textRect = btnText.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = btnText.AddComponent<Text>();
            text.text = "⚙️";
            text.fontSize = 28;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        // 辅助方法
        private static void CreateLabel(GameObject parent, string content, Vector2 anchorPos, 
            int fontSize, FontStyle style)
        {
            GameObject label = new GameObject($"Label_{content}");
            label.transform.SetParent(parent.transform, false);

            RectTransform rect = label.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(300, 40);

            Text text = label.AddComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.95f, 0.95f, 1f, 1f);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void CreateStatBar(GameObject parent, string name, 
            Vector2 anchorMin, Vector2 anchorMax, Color color, string labelText)
        {
            GameObject bar = new GameObject(name);
            bar.transform.SetParent(parent.transform, false);

            RectTransform rect = bar.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = bar.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

            // 填充
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(bar.transform, false);
            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(2, 2);
            fillRect.offsetMax = new Vector2(-2, -2);

            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = color;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;

            // 文本
            GameObject label = new GameObject("Label");
            label.transform.SetParent(bar.transform, false);
            RectTransform labelRect = label.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text text = label.AddComponent<Text>();
            text.text = labelText;
            text.fontSize = 18;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void CreateBigButton(GameObject parent, string content, 
            Vector2 anchorPos, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject button = new GameObject($"Button_{content}");
            button.transform.SetParent(parent.transform, false);

            RectTransform rect = button.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            rect.sizeDelta = new Vector2(250, 50);

            Image img = button.AddComponent<Image>();
            img.color = new Color(0.3f, 0.5f, 0.7f, 1f);

            Button btn = button.AddComponent<Button>();

            GameObject text = new GameObject("Text");
            text.transform.SetParent(button.transform, false);
            RectTransform textRect = text.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text tmp = text.AddComponent<Text>();
            tmp.text = content;
            tmp.fontSize = 22;
            tmp.fontStyle = FontStyle.Bold;
            tmp.alignment = TextAnchor.MiddleCenter;
            tmp.color = Color.white;
            tmp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void CreateSmallButton(GameObject parent, string content, Vector2 anchorPos)
        {
            GameObject button = new GameObject($"Button_{content}");
            button.transform.SetParent(parent.transform, false);

            RectTransform rect = button.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(110, 40);

            Image img = button.AddComponent<Image>();
            img.color = new Color(0.25f, 0.35f, 0.5f, 1f);

            Button btn = button.AddComponent<Button>();

            GameObject text = new GameObject("Text");
            text.transform.SetParent(button.transform, false);
            RectTransform textRect = text.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text tmp = text.AddComponent<Text>();
            tmp.text = content;
            tmp.fontSize = 16;
            tmp.alignment = TextAnchor.MiddleCenter;
            tmp.color = Color.white;
            tmp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void CreateResourceLabel(GameObject parent, string content, Vector2 anchorPos)
        {
            GameObject label = new GameObject($"Resource_{content}");
            label.transform.SetParent(parent.transform, false);

            RectTransform rect = label.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(200, 40);

            Text text = label.AddComponent<Text>();
            text.text = content;
            text.fontSize = 20;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(1f, 0.95f, 0.7f, 1f);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
            mainCamera.backgroundColor = new Color(0.08f, 0.08f, 0.1f);
        }
    }
}
