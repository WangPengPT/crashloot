using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Megaloot
{
    /// <summary>
    /// 2D 战斗场景快速设置工具
    /// </summary>
    public class BattleScene2DSetup
    {
        [MenuItem("Megaloot/🎮 创建 2D 战斗场景", false, 1)]
        public static void Create2DBattleScene()
        {
            // 创建主 Canvas
            GameObject canvasGO = new GameObject("BattleCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGO.AddComponent<GraphicRaycaster>();
            
            CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            // 创建主容器
            GameObject mainContainer = CreateUIObject("MainContainer", canvasGO.transform);
            RectTransform mainRect = mainContainer.GetComponent<RectTransform>();
            mainRect.anchorMin = Vector2.zero;
            mainRect.anchorMax = Vector2.one;
            mainRect.sizeDelta = Vector2.zero;
            
            // 左侧：背包区域 (40%)
            GameObject inventoryArea = CreateInventoryArea(mainContainer.transform);
            
            // 右侧：战斗区域 (60%)
            GameObject battleArea = CreateBattleArea(mainContainer.transform);
            
            // 创建战斗管理器
            GameObject battleManagerGO = new GameObject("BattleManager");
            BattleManager battleManager = battleManagerGO.AddComponent<BattleManager>();
            
            // 创建商店 UI
            GameObject shopUI = CreateShopUI(canvasGO.transform);
            
            Debug.Log("✅ 2D 战斗场景创建完成！");
            Selection.activeGameObject = canvasGO;
        }

        /// <summary>
        /// 创建背包区域
        /// </summary>
        private static GameObject CreateInventoryArea(Transform parent)
        {
            GameObject inventoryArea = CreateUIObject("InventoryArea", parent);
            RectTransform rect = inventoryArea.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0.4f, 1);
            rect.sizeDelta = Vector2.zero;
            
            // 背景
            Image bg = inventoryArea.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            
            // 标题
            GameObject title = CreateText("InventoryTitle", inventoryArea.transform, "背包", 32);
            RectTransform titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.95f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.sizeDelta = new Vector2(0, 50);
            
            // 背包网格容器
            GameObject gridContainer = CreateUIObject("GridContainer", inventoryArea.transform);
            RectTransform gridRect = gridContainer.GetComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.05f, 0.05f);
            gridRect.anchorMax = new Vector2(0.95f, 0.9f);
            gridRect.sizeDelta = Vector2.zero;
            
            GridLayoutGroup grid = gridContainer.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(80, 80);
            grid.spacing = new Vector2(5, 5);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 7;
            
            // 添加背包网格脚本
            gridContainer.AddComponent<InventoryGrid>();
            
            return inventoryArea;
        }

        /// <summary>
        /// 创建战斗区域
        /// </summary>
        private static GameObject CreateBattleArea(Transform parent)
        {
            GameObject battleArea = CreateUIObject("BattleArea", parent);
            RectTransform rect = battleArea.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.4f, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.sizeDelta = Vector2.zero;
            
            // 背景 - 地牢风格
            Image bg = battleArea.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.1f, 0.1f, 1f);
            
            // 顶部信息栏
            GameObject topBar = CreateTopBar(battleArea.transform);
            
            // 玩家信息面板
            GameObject playerPanel = CreatePlayerPanel(battleArea.transform);
            
            // 敌人区域
            GameObject enemyArea = CreateEnemyArea(battleArea.transform);
            
            // 底部按钮区域
            GameObject bottomBar = CreateBottomBar(battleArea.transform);
            
            return battleArea;
        }

        /// <summary>
        /// 创建顶部信息栏
        /// </summary>
        private static GameObject CreateTopBar(Transform parent)
        {
            GameObject topBar = CreateUIObject("TopBar", parent);
            RectTransform rect = topBar.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.9f);
            rect.anchorMax = new Vector2(1, 1);
            rect.sizeDelta = Vector2.zero;
            
            Image bg = topBar.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.7f);
            
            // 楼层信息
            GameObject floorText = CreateText("FloorText", topBar.transform, "第 1 层", 28);
            RectTransform floorRect = floorText.GetComponent<RectTransform>();
            floorRect.anchorMin = new Vector2(0.05f, 0);
            floorRect.anchorMax = new Vector2(0.3f, 1);
            floorRect.sizeDelta = Vector2.zero;
            
            // 回合信息
            GameObject turnText = CreateText("TurnText", topBar.transform, "回合 1", 24);
            RectTransform turnRect = turnText.GetComponent<RectTransform>();
            turnRect.anchorMin = new Vector2(0.7f, 0);
            turnRect.anchorMax = new Vector2(0.95f, 1);
            turnRect.sizeDelta = Vector2.zero;
            
            return topBar;
        }

        /// <summary>
        /// 创建玩家信息面板
        /// </summary>
        private static GameObject CreatePlayerPanel(Transform parent)
        {
            GameObject playerPanel = CreateUIObject("PlayerPanel", parent);
            RectTransform rect = playerPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.7f);
            rect.anchorMax = new Vector2(0.35f, 0.88f);
            rect.sizeDelta = Vector2.zero;
            
            Image bg = playerPanel.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.3f, 0.4f, 0.8f);
            
            // 玩家头像
            GameObject avatar = CreateUIObject("Avatar", playerPanel.transform);
            RectTransform avatarRect = avatar.GetComponent<RectTransform>();
            avatarRect.anchorMin = new Vector2(0.05f, 0.2f);
            avatarRect.anchorMax = new Vector2(0.35f, 0.9f);
            avatarRect.sizeDelta = Vector2.zero;
            Image avatarImg = avatar.AddComponent<Image>();
            avatarImg.color = Color.cyan;
            
            // 生命值
            GameObject healthText = CreateText("HealthText", playerPanel.transform, "HP: 100/100", 20);
            RectTransform healthRect = healthText.GetComponent<RectTransform>();
            healthRect.anchorMin = new Vector2(0.4f, 0.6f);
            healthRect.anchorMax = new Vector2(0.95f, 0.85f);
            healthRect.sizeDelta = Vector2.zero;
            
            // 生命条
            GameObject healthBar = CreateSlider("HealthBar", playerPanel.transform);
            RectTransform barRect = healthBar.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0.4f, 0.45f);
            barRect.anchorMax = new Vector2(0.95f, 0.6f);
            barRect.sizeDelta = Vector2.zero;
            
            // 攻击力
            GameObject attackText = CreateText("AttackText", playerPanel.transform, "ATK: 10", 18);
            RectTransform attackRect = attackText.GetComponent<RectTransform>();
            attackRect.anchorMin = new Vector2(0.4f, 0.25f);
            attackRect.anchorMax = new Vector2(0.7f, 0.4f);
            attackRect.sizeDelta = Vector2.zero;
            
            // 金币
            GameObject goldText = CreateText("GoldText", playerPanel.transform, "金币: 0", 18);
            RectTransform goldRect = goldText.GetComponent<RectTransform>();
            goldRect.anchorMin = new Vector2(0.4f, 0.05f);
            goldRect.anchorMax = new Vector2(0.95f, 0.2f);
            goldRect.sizeDelta = Vector2.zero;
            
            return playerPanel;
        }

        /// <summary>
        /// 创建敌人区域
        /// </summary>
        private static GameObject CreateEnemyArea(Transform parent)
        {
            GameObject enemyArea = CreateUIObject("EnemyArea", parent);
            RectTransform rect = enemyArea.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.25f);
            rect.anchorMax = new Vector2(0.95f, 0.68f);
            rect.sizeDelta = Vector2.zero;
            
            // 地牢背景装饰
            Image bg = enemyArea.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.08f, 0.08f, 0.9f);
            
            // 敌人生成容器
            GameObject spawnParent = CreateUIObject("EnemySpawnParent", enemyArea.transform);
            RectTransform spawnRect = spawnParent.GetComponent<RectTransform>();
            spawnRect.anchorMin = new Vector2(0.1f, 0.1f);
            spawnRect.anchorMax = new Vector2(0.9f, 0.9f);
            spawnRect.sizeDelta = Vector2.zero;
            
            HorizontalLayoutGroup layout = spawnParent.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 50;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            
            // 创建敌人预制体模板
            CreateEnemyPrefab(spawnParent.transform);
            
            return enemyArea;
        }

        /// <summary>
        /// 创建敌人预制体
        /// </summary>
        private static void CreateEnemyPrefab(Transform parent)
        {
            GameObject enemyPrefab = CreateUIObject("EnemyPrefab", parent);
            RectTransform rect = enemyPrefab.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 300);
            
            // 选中指示器
            GameObject indicator = CreateUIObject("SelectionIndicator", enemyPrefab.transform);
            RectTransform indicatorRect = indicator.GetComponent<RectTransform>();
            indicatorRect.anchorMin = Vector2.zero;
            indicatorRect.anchorMax = Vector2.one;
            indicatorRect.sizeDelta = new Vector2(10, 10);
            Image indicatorImg = indicator.AddComponent<Image>();
            indicatorImg.color = Color.yellow;
            indicator.SetActive(false);
            
            // 敌人精灵
            GameObject sprite = CreateUIObject("EnemySprite", enemyPrefab.transform);
            RectTransform spriteRect = sprite.GetComponent<RectTransform>();
            spriteRect.anchorMin = new Vector2(0.1f, 0.3f);
            spriteRect.anchorMax = new Vector2(0.9f, 0.9f);
            spriteRect.sizeDelta = Vector2.zero;
            Image spriteImg = sprite.AddComponent<Image>();
            spriteImg.color = Color.red;
            
            // 血条面板
            GameObject healthPanel = CreateUIObject("HealthBarPanel", enemyPrefab.transform);
            RectTransform healthPanelRect = healthPanel.GetComponent<RectTransform>();
            healthPanelRect.anchorMin = new Vector2(0.1f, 0.15f);
            healthPanelRect.anchorMax = new Vector2(0.9f, 0.28f);
            healthPanelRect.sizeDelta = Vector2.zero;
            
            // 血量文本
            GameObject healthText = CreateText("HealthText", healthPanel.transform, "100/100", 16);
            RectTransform healthTextRect = healthText.GetComponent<RectTransform>();
            healthTextRect.anchorMin = Vector2.zero;
            healthTextRect.anchorMax = Vector2.one;
            healthTextRect.sizeDelta = Vector2.zero;
            
            // 血条
            GameObject healthBar = CreateSlider("HealthBar", healthPanel.transform);
            RectTransform barRect = healthBar.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0, 0);
            barRect.anchorMax = new Vector2(1, 0.4f);
            barRect.sizeDelta = Vector2.zero;
            
            // 攻击力文本
            GameObject attackText = CreateText("AttackText", enemyPrefab.transform, "ATK: 10", 14);
            RectTransform attackRect = attackText.GetComponent<RectTransform>();
            attackRect.anchorMin = new Vector2(0.1f, 0.02f);
            attackRect.anchorMax = new Vector2(0.9f, 0.12f);
            attackRect.sizeDelta = Vector2.zero;
            
            // 添加敌人脚本
            Enemy enemy = enemyPrefab.AddComponent<Enemy>();
            enemy.enemySprite = spriteImg;
            enemy.selectionIndicator = indicatorImg;
            enemy.healthBar = healthBar.GetComponent<Slider>();
            enemy.healthText = healthText.GetComponent<Text>();
            enemy.attackText = attackText.GetComponent<Text>();
            enemy.healthBarPanel = healthPanel;
            
            // 保存为预制体
            string prefabPath = "Assets/_Project/Prefabs/Enemy.prefab";
            PrefabUtility.SaveAsPrefabAsset(enemyPrefab, prefabPath);
            
            DestroyImmediate(enemyPrefab);
        }

        /// <summary>
        /// 创建底部按钮区域
        /// </summary>
        private static GameObject CreateBottomBar(Transform parent)
        {
            GameObject bottomBar = CreateUIObject("BottomBar", parent);
            RectTransform rect = bottomBar.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0.2f);
            rect.sizeDelta = Vector2.zero;
            
            Image bg = bottomBar.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.7f);
            
            // 攻击按钮
            GameObject attackButton = CreateButton("AttackButton", bottomBar.transform, "ATTACK");
            RectTransform btnRect = attackButton.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.3f, 0.2f);
            btnRect.anchorMax = new Vector2(0.7f, 0.8f);
            btnRect.sizeDelta = Vector2.zero;
            
            return bottomBar;
        }

        /// <summary>
        /// 创建商店 UI
        /// </summary>
        private static GameObject CreateShopUI(Transform parent)
        {
            GameObject shopPanel = CreateUIObject("ShopPanel", parent);
            RectTransform rect = shopPanel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            
            Image bg = shopPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.8f);
            
            // 商店容器
            GameObject shopContainer = CreateUIObject("ShopContainer", shopPanel.transform);
            RectTransform containerRect = shopContainer.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.2f, 0.2f);
            containerRect.anchorMax = new Vector2(0.8f, 0.8f);
            containerRect.sizeDelta = Vector2.zero;
            
            Image containerBg = shopContainer.AddComponent<Image>();
            containerBg.color = new Color(0.2f, 0.2f, 0.25f, 1f);
            
            // 标题
            GameObject title = CreateText("Title", shopContainer.transform, "商店 - 购买装备", 36);
            RectTransform titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.9f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.sizeDelta = Vector2.zero;
            
            // 物品容器
            GameObject itemsContainer = CreateUIObject("ItemsContainer", shopContainer.transform);
            RectTransform itemsRect = itemsContainer.GetComponent<RectTransform>();
            itemsRect.anchorMin = new Vector2(0.05f, 0.2f);
            itemsRect.anchorMax = new Vector2(0.95f, 0.85f);
            itemsRect.sizeDelta = Vector2.zero;
            
            HorizontalLayoutGroup layout = itemsContainer.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 20;
            layout.childAlignment = TextAnchor.MiddleCenter;
            
            // 关闭按钮
            GameObject closeButton = CreateButton("CloseButton", shopContainer.transform, "继续冒险");
            RectTransform closeRect = closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.3f, 0.05f);
            closeRect.anchorMax = new Vector2(0.7f, 0.15f);
            closeRect.sizeDelta = Vector2.zero;
            
            // 添加商店脚本
            ShopUI shopUI = shopPanel.AddComponent<ShopUI>();
            shopUI.shopPanel = shopPanel;
            shopUI.itemsContainer = itemsContainer.transform;
            shopUI.closeButton = closeButton.GetComponent<Button>();
            
            shopPanel.SetActive(false);
            
            return shopPanel;
        }

        // 辅助方法
        private static GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            return go;
        }

        private static GameObject CreateText(string name, Transform parent, string text, int fontSize)
        {
            GameObject go = CreateUIObject(name, parent);
            Text textComp = go.AddComponent<Text>();
            textComp.text = text;
            textComp.fontSize = fontSize;
            textComp.alignment = TextAnchor.MiddleCenter;
            textComp.color = Color.white;
            textComp.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return go;
        }

        private static GameObject CreateButton(string name, Transform parent, string text)
        {
            GameObject go = CreateUIObject(name, parent);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.6f, 0.8f, 1f);
            Button btn = go.AddComponent<Button>();
            
            GameObject textGO = CreateText("Text", go.transform, text, 24);
            RectTransform textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            
            return go;
        }

        private static GameObject CreateSlider(string name, Transform parent)
        {
            GameObject go = CreateUIObject(name, parent);
            Slider slider = go.AddComponent<Slider>();
            
            // Background
            GameObject bg = CreateUIObject("Background", go.transform);
            RectTransform bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            Image bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            // Fill Area
            GameObject fillArea = CreateUIObject("Fill Area", go.transform);
            RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = Vector2.zero;
            
            // Fill
            GameObject fill = CreateUIObject("Fill", fillArea.transform);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = Color.green;
            
            slider.fillRect = fillRect;
            slider.maxValue = 100;
            slider.value = 100;
            
            return go;
        }
    }
}
