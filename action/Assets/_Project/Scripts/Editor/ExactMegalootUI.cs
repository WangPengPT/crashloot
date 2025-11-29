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
    /// 精确复刻 Megaloot UI - 基于真实截图
    /// </summary>
    public class ExactMegalootUI
    {
        public static void CreateExactMegalootScene()
        {
            CreateGameManager();
            CreateExactUI();
            CreateInventoryGrid();
            CreateCombatSystem();
            SetupCamera();

            Debug.Log("✓ 精确 Megaloot UI 创建完成！");
        }

        private static void CreateGameManager()
        {
            if (GameObject.Find("GameManager") != null) return;
            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

        private static void CreateExactUI()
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

            // 深色背景
            CreateBackground(canvasGO);

            // === 左侧面板（45%）===
            CreateLeftPanel(canvasGO);

            // === 右侧战斗场景（55%）===
            CreateRightPanel(canvasGO);

            Debug.Log("✓ 精确 Megaloot UI 创建完成");
        }

        private static void CreateBackground(GameObject parent)
        {
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(parent.transform, false);
            
            RectTransform rect = bg.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            Image image = bg.AddComponent<Image>();
            image.color = new Color(0.08f, 0.1f, 0.12f, 1f);
        }

        // 左侧面板
        private static void CreateLeftPanel(GameObject parent)
        {
            GameObject leftPanel = new GameObject("LeftPanel");
            leftPanel.transform.SetParent(parent.transform, false);

            RectTransform rect = leftPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0.45f, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = leftPanel.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.14f, 0.16f, 1f);

            // 顶部：角色信息
            CreatePlayerInfoTop(leftPanel);

            // 中部：装备和背包
            CreateEquipmentArea(leftPanel);

            // 底部：快捷栏
            CreateQuickBar(leftPanel);
        }

        // 角色信息（顶部）
        private static void CreatePlayerInfoTop(GameObject parent)
        {
            GameObject infoArea = new GameObject("PlayerInfoTop");
            infoArea.transform.SetParent(parent.transform, false);

            RectTransform rect = infoArea.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.85f);
            rect.anchorMax = new Vector2(1, 1f);
            rect.offsetMin = new Vector2(10, -10);
            rect.offsetMax = new Vector2(-10, -10);

            // 角色头像
            GameObject avatar = new GameObject("Avatar");
            avatar.transform.SetParent(infoArea.transform, false);
            RectTransform avatarRect = avatar.AddComponent<RectTransform>();
            avatarRect.anchorMin = new Vector2(0, 0);
            avatarRect.anchorMax = new Vector2(0, 1);
            avatarRect.pivot = new Vector2(0, 0.5f);
            avatarRect.anchoredPosition = new Vector2(10, 0);
            avatarRect.sizeDelta = new Vector2(80, 80);
            
            Image avatarImg = avatar.AddComponent<Image>();
            avatarImg.color = new Color(0.2f, 0.4f, 0.5f, 1f);

            // 金币
            CreateResourceIcon(infoArea, "💰", "40", new Vector2(110, 60), new Color(1f, 0.8f, 0.2f));

            // 生命值条
            CreateHealthBarTop(infoArea, new Vector2(200, 40), new Vector2(450, 70), "7/7", Color.red);

            // 护甲
            CreateResourceIcon(infoArea, "🛡️", "1", new Vector2(110, 20), new Color(0.5f, 0.7f, 1f));
        }

        private static void CreateResourceIcon(GameObject parent, string icon, string value, Vector2 position, Color color)
        {
            GameObject resource = new GameObject($"Resource_{icon}");
            resource.transform.SetParent(parent.transform, false);

            RectTransform rect = resource.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0, 0);
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(100, 30);

            Text text = resource.AddComponent<Text>();
            text.text = $"{icon} {value}";
            text.fontSize = 20;
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void CreateHealthBarTop(GameObject parent, Vector2 position, Vector2 size, string label, Color color)
        {
            GameObject bar = new GameObject("HealthBar");
            bar.transform.SetParent(parent.transform, false);

            RectTransform rect = bar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0, 0);
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image bg = bar.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f, 1f);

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

            // 文本
            GameObject labelGO = new GameObject("Label");
            labelGO.transform.SetParent(bar.transform, false);
            RectTransform labelRect = labelGO.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text text = labelGO.AddComponent<Text>();
            text.text = label;
            text.fontSize = 18;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        // 装备区域（中部）
        private static void CreateEquipmentArea(GameObject parent)
        {
            GameObject equipArea = new GameObject("EquipmentArea");
            equipArea.transform.SetParent(parent.transform, false);

            RectTransform rect = equipArea.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.2f);
            rect.anchorMax = new Vector2(1, 0.85f);
            rect.offsetMin = new Vector2(10, 0);
            rect.offsetMax = new Vector2(-10, 0);

            // 左侧：装备类型图标（2列）
            CreateEquipmentSlots(equipArea);

            // 右侧：5x4 背包网格
            CreateInventoryGrid(equipArea);
        }

        private static void CreateEquipmentSlots(GameObject parent)
        {
            GameObject slots = new GameObject("EquipmentSlots");
            slots.transform.SetParent(parent.transform, false);

            RectTransform rect = slots.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0.25f, 1);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // 创建装备槽图标（2列 x 4行）
            string[] equipTypes = { "头盔", "脑袋", "胸甲", "武器", "裤子", "戒指", "靴子", "戒指" };
            
            for (int i = 0; i < 8; i++)
            {
                int row = i / 2;
                int col = i % 2;
                
                GameObject slot = new GameObject($"Slot_{equipTypes[i]}");
                slot.transform.SetParent(slots.transform, false);

                RectTransform slotRect = slot.AddComponent<RectTransform>();
                slotRect.anchorMin = new Vector2(col * 0.5f, 1 - (row + 1) * 0.25f);
                slotRect.anchorMax = new Vector2((col + 1) * 0.5f, 1 - row * 0.25f);
                slotRect.offsetMin = new Vector2(5, 5);
                slotRect.offsetMax = new Vector2(-5, -5);

                Image slotImg = slot.AddComponent<Image>();
                slotImg.color = new Color(0.15f, 0.18f, 0.22f, 1f);

                // 图标文本
                GameObject iconText = new GameObject("Icon");
                iconText.transform.SetParent(slot.transform, false);
                RectTransform iconRect = iconText.AddComponent<RectTransform>();
                iconRect.anchorMin = Vector2.zero;
                iconRect.anchorMax = Vector2.one;
                iconRect.offsetMin = Vector2.zero;
                iconRect.offsetMax = Vector2.zero;

                Text text = iconText.AddComponent<Text>();
                text.text = equipTypes[i];
                text.fontSize = 12;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = new Color(0.6f, 0.6f, 0.7f, 1f);
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
        }

        private static void CreateInventoryGrid(GameObject parent)
        {
            GameObject grid = new GameObject("InventoryGrid");
            grid.transform.SetParent(parent.transform, false);

            RectTransform rect = grid.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.27f, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = new Vector2(5, 5);
            rect.offsetMax = new Vector2(-5, -5);

            Image bg = grid.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.12f, 0.15f, 1f);

            // 5x4 网格
            GridLayoutGroup gridLayout = grid.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(70, 70);
            gridLayout.spacing = new Vector2(5, 5);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 5;
            gridLayout.padding = new RectOffset(10, 10, 10, 10);
            gridLayout.childAlignment = TextAnchor.UpperLeft;
        }

        // 快捷栏（底部）
        private static void CreateQuickBar(GameObject parent)
        {
            GameObject quickBar = new GameObject("QuickBar");
            quickBar.transform.SetParent(parent.transform, false);

            RectTransform rect = quickBar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0.2f);
            rect.offsetMin = new Vector2(10, 10);
            rect.offsetMax = new Vector2(-10, 0);

            Image bg = quickBar.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.12f, 0.14f, 1f);

            // 宝箱图标
            CreateQuickButton(quickBar, "📦", new Vector2(0.05f, 0.7f), new Vector2(60, 60));

            // 4个快捷装备槽
            for (int i = 0; i < 4; i++)
            {
                CreateQuickButton(quickBar, "", new Vector2(0.15f + i * 0.12f, 0.7f), new Vector2(60, 60));
            }

            // 刷新按钮（橙色）
            CreateQuickButton(quickBar, "🔄", new Vector2(0.65f, 0.7f), new Vector2(60, 60), new Color(0.9f, 0.5f, 0.1f));

            // 商店背景框
            GameObject shopBg = new GameObject("ShopBackground");
            shopBg.transform.SetParent(quickBar.transform, false);
            RectTransform shopBgRect = shopBg.AddComponent<RectTransform>();
            shopBgRect.anchorMin = new Vector2(0.02f, 0.05f);
            shopBgRect.anchorMax = new Vector2(0.72f, 0.55f);
            shopBgRect.offsetMin = Vector2.zero;
            shopBgRect.offsetMax = Vector2.zero;
            Image shopBgImg = shopBg.AddComponent<Image>();
            shopBgImg.color = new Color(0.15f, 0.12f, 0.1f, 0.8f);

            // 红心
            CreateQuickButton(quickBar, "❤️ 1", new Vector2(0.05f, 0.3f), new Vector2(80, 40));

            // 商店图标
            CreateQuickButton(quickBar, "🏪", new Vector2(0.65f, 0.3f), new Vector2(50, 50), new Color(0.4f, 0.3f, 0.2f));

            // 结束回合按钮（大绿色）
            CreateQuickButton(quickBar, "结束回合", new Vector2(0.85f, 0.3f), new Vector2(200, 60), new Color(0.3f, 0.6f, 0.4f));
        }

        private static void CreateQuickButton(GameObject parent, string label, Vector2 anchorPos, Vector2 size, Color? color = null)
        {
            GameObject button = new GameObject($"Button_{label}");
            button.transform.SetParent(parent.transform, false);

            RectTransform rect = button.AddComponent<RectTransform>();
            rect.anchorMin = anchorPos;
            rect.anchorMax = anchorPos;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;

            Image img = button.AddComponent<Image>();
            img.color = color ?? new Color(0.2f, 0.25f, 0.3f, 1f);

            Button btn = button.AddComponent<Button>();

            if (!string.IsNullOrEmpty(label))
            {
                GameObject textGO = new GameObject("Text");
                textGO.transform.SetParent(button.transform, false);
                RectTransform textRect = textGO.AddComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = Vector2.zero;
                textRect.offsetMax = Vector2.zero;

                Text text = textGO.AddComponent<Text>();
                text.text = label;
                text.fontSize = 16;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = Color.white;
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
        }

        // 右侧战斗场景
        private static void CreateRightPanel(GameObject parent)
        {
            GameObject rightPanel = new GameObject("RightPanel");
            rightPanel.transform.SetParent(parent.transform, false);

            RectTransform rect = rightPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.45f, 0);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = rightPanel.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.18f, 1f);

            // 顶部：TURN 1 + 设置
            CreateBattleTop(rightPanel);

            // 中部：战斗场景占位
            CreateBattleScene(rightPanel);

            // 底部：小地图
            CreateMiniMap(rightPanel);
        }

        private static void CreateBattleTop(GameObject parent)
        {
            GameObject top = new GameObject("BattleTop");
            top.transform.SetParent(parent.transform, false);

            RectTransform rect = top.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.92f);
            rect.anchorMax = new Vector2(1, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // TURN 1
            GameObject turnText = new GameObject("TurnText");
            turnText.transform.SetParent(top.transform, false);
            RectTransform turnRect = turnText.AddComponent<RectTransform>();
            turnRect.anchorMin = new Vector2(0.5f, 0.5f);
            turnRect.anchorMax = new Vector2(0.5f, 0.5f);
            turnRect.pivot = new Vector2(0.5f, 0.5f);
            turnRect.sizeDelta = new Vector2(200, 40);

            Text text = turnText.AddComponent<Text>();
            text.text = "TURN 1";
            text.fontSize = 24;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.8f, 0.8f, 0.9f, 1f);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // 设置按钮
            CreateQuickButton(top, "⚙️", new Vector2(0.95f, 0.5f), new Vector2(50, 50));
        }

        private static void CreateBattleScene(GameObject parent)
        {
            GameObject scene = new GameObject("BattleScene");
            scene.transform.SetParent(parent.transform, false);

            RectTransform rect = scene.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.15f);
            rect.anchorMax = new Vector2(0.95f, 0.9f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = scene.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.12f, 1f);

            // 提示文本
            GameObject hint = new GameObject("Hint");
            hint.transform.SetParent(scene.transform, false);
            RectTransform hintRect = hint.AddComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0.5f, 0.5f);
            hintRect.anchorMax = new Vector2(0.5f, 0.5f);
            hintRect.pivot = new Vector2(0.5f, 0.5f);
            hintRect.sizeDelta = new Vector2(400, 100);

            Text text = hint.AddComponent<Text>();
            text.text = "3D 战斗场景\n（需要 3D 相机渲染）";
            text.fontSize = 20;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.5f, 0.5f, 0.6f, 1f);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void CreateMiniMap(GameObject parent)
        {
            GameObject miniMap = new GameObject("MiniMap");
            miniMap.transform.SetParent(parent.transform, false);

            RectTransform rect = miniMap.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.8f, 0.02f);
            rect.anchorMax = new Vector2(0.98f, 0.12f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bg = miniMap.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.12f, 0.8f);

            GameObject label = new GameObject("Label");
            label.transform.SetParent(miniMap.transform, false);
            RectTransform labelRect = label.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text text = label.AddComponent<Text>();
            text.text = "小地图";
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.6f, 0.6f, 0.7f, 1f);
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
