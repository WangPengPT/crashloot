using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Megaloot
{
    /// <summary>
    /// 完美复刻 Megaloot UI - 精美版本
    /// </summary>
    public class PerfectUISetup
    {
        [MenuItem("Megaloot/✨ 创建完美 UI 场景", false, 1)]
        public static void CreatePerfectUI()
        {
            // 创建主 Canvas
            GameObject canvasGO = new GameObject("MegalootCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<GraphicRaycaster>();
            
            // 创建主容器
            GameObject mainContainer = CreateUIObject("MainContainer", canvasGO.transform);
            SetFullScreen(mainContainer);
            
            // 左侧面板 (40%)
            GameObject leftPanel = CreateLeftPanel(mainContainer.transform);
            
            // 右侧战斗区域 (60%)
            GameObject rightPanel = CreateRightPanel(mainContainer.transform);
            
            Debug.Log("✨ 完美 UI 创建完成！");
            Selection.activeGameObject = canvasGO;
        }

        /// <summary>
        /// 创建左侧面板
        /// </summary>
        private static GameObject CreateLeftPanel(Transform parent)
        {
            GameObject leftPanel = CreateUIObject("LeftPanel", parent);
            RectTransform rect = leftPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0.4f, 1);
            rect.sizeDelta = Vector2.zero;
            
            // 深色背景
            Image bg = leftPanel.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 1f);
            
            // 顶部：楼层信息
            CreateFloorInfo(leftPanel.transform);
            
            // 玩家信息区域
            CreatePlayerInfo(leftPanel.transform);
            
            // 状态图标区域
            CreateStatusIcons(leftPanel.transform);
            
            // 装备槽区域（8个）
            CreateEquipmentSlots(leftPanel.transform);
            
            // 背包区域
            CreateInventoryGrid(leftPanel.transform);
            
            return leftPanel;
        }

        /// <summary>
        /// 创建楼层信息
        /// </summary>
        private static void CreateFloorInfo(Transform parent)
        {
            GameObject floorInfo = CreateUIObject("FloorInfo", parent);
            RectTransform rect = floorInfo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.92f);
            rect.anchorMax = new Vector2(0.95f, 0.98f);
            rect.sizeDelta = Vector2.zero;
            
            // 背景
            Image bg = floorInfo.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
            
            // 楼层文本
            GameObject floorText = CreateText("FloorText", floorInfo.transform, "FLOOR 27", 24);
            SetFullScreen(floorText);
            Text text = floorText.GetComponent<Text>();
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            text.color = new Color(0.8f, 0.8f, 1f, 1f);
        }

        /// <summary>
        /// 创建玩家信息
        /// </summary>
        private static void CreatePlayerInfo(Transform parent)
        {
            GameObject playerInfo = CreateUIObject("PlayerInfo", parent);
            RectTransform rect = playerInfo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.78f);
            rect.anchorMax = new Vector2(0.95f, 0.91f);
            rect.sizeDelta = Vector2.zero;
            
            // 左侧：头像
            GameObject avatar = CreateUIObject("Avatar", playerInfo.transform);
            RectTransform avatarRect = avatar.GetComponent<RectTransform>();
            avatarRect.anchorMin = new Vector2(0, 0);
            avatarRect.anchorMax = new Vector2(0.25f, 1);
            avatarRect.sizeDelta = Vector2.zero;
            Image avatarImg = avatar.AddComponent<Image>();
            avatarImg.color = new Color(0.3f, 0.5f, 0.7f, 1f);
            
            // 中间：金币和魔抗
            GameObject middleInfo = CreateUIObject("MiddleInfo", playerInfo.transform);
            RectTransform middleRect = middleInfo.GetComponent<RectTransform>();
            middleRect.anchorMin = new Vector2(0.27f, 0);
            middleRect.anchorMax = new Vector2(0.5f, 1);
            middleRect.sizeDelta = Vector2.zero;
            
            // 金币
            GameObject goldText = CreateText("GoldText", middleInfo.transform, "17.1K", 20);
            RectTransform goldRect = goldText.GetComponent<RectTransform>();
            goldRect.anchorMin = new Vector2(0, 0.5f);
            goldRect.anchorMax = new Vector2(1, 1);
            goldRect.sizeDelta = Vector2.zero;
            goldText.GetComponent<Text>().color = new Color(1f, 0.85f, 0.3f, 1f);
            
            // 右侧：血条和魔法条
            CreateHealthManaBar(playerInfo.transform);
        }

        /// <summary>
        /// 创建血条和魔法条
        /// </summary>
        private static void CreateHealthManaBar(Transform parent)
        {
            GameObject barContainer = CreateUIObject("BarContainer", parent);
            RectTransform rect = barContainer.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.52f, 0);
            rect.anchorMax = new Vector2(0.98f, 1);
            rect.sizeDelta = Vector2.zero;
            
            // 血条
            GameObject healthBar = CreateProgressBar("HealthBar", barContainer.transform, 
                new Color(0.2f, 0.2f, 0.25f, 1f), new Color(0.3f, 0.7f, 0.3f, 1f));
            RectTransform hpRect = healthBar.GetComponent<RectTransform>();
            hpRect.anchorMin = new Vector2(0, 0.55f);
            hpRect.anchorMax = new Vector2(1, 0.95f);
            hpRect.sizeDelta = Vector2.zero;
            
            // 血量文本
            GameObject hpText = CreateText("HPText", healthBar.transform, "1.23K / 1.23K", 14);
            SetFullScreen(hpText);
            hpText.GetComponent<Text>().color = Color.white;
            
            // 魔法条
            GameObject manaBar = CreateProgressBar("ManaBar", barContainer.transform,
                new Color(0.2f, 0.2f, 0.25f, 1f), new Color(0.8f, 0.2f, 0.4f, 1f));
            RectTransform mpRect = manaBar.GetComponent<RectTransform>();
            mpRect.anchorMin = new Vector2(0, 0.05f);
            mpRect.anchorMax = new Vector2(1, 0.45f);
            mpRect.sizeDelta = Vector2.zero;
            
            // 魔法文本
            GameObject mpText = CreateText("MPText", manaBar.transform, "335 / 959", 14);
            SetFullScreen(mpText);
            mpText.GetComponent<Text>().color = Color.white;
        }

        /// <summary>
        /// 创建状态图标区域
        /// </summary>
        private static void CreateStatusIcons(Transform parent)
        {
            GameObject statusIcons = CreateUIObject("StatusIcons", parent);
            RectTransform rect = statusIcons.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.73f);
            rect.anchorMax = new Vector2(0.95f, 0.77f);
            rect.sizeDelta = Vector2.zero;
            
            HorizontalLayoutGroup layout = statusIcons.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            
            // 创建3个状态图标示例
            for (int i = 0; i < 3; i++)
            {
                GameObject icon = CreateUIObject($"StatusIcon{i}", statusIcons.transform);
                RectTransform iconRect = icon.GetComponent<RectTransform>();
                iconRect.sizeDelta = new Vector2(40, 40);
                Image iconImg = icon.AddComponent<Image>();
                iconImg.color = new Color(0.5f + i * 0.2f, 0.3f, 0.6f, 1f);
            }
        }

        /// <summary>
        /// 创建装备槽（8个）
        /// </summary>
        private static void CreateEquipmentSlots(Transform parent)
        {
            GameObject equipSlots = CreateUIObject("EquipmentSlots", parent);
            RectTransform rect = equipSlots.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.52f);
            rect.anchorMax = new Vector2(0.95f, 0.72f);
            rect.sizeDelta = Vector2.zero;
            
            GridLayoutGroup grid = equipSlots.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(70, 70);
            grid.spacing = new Vector2(8, 8);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 7;
            grid.childAlignment = TextAnchor.UpperLeft;
            
            // 创建8个装备槽
            for (int i = 0; i < 8; i++)
            {
                GameObject slot = CreateEquipmentSlot($"EquipSlot{i}", equipSlots.transform, i);
            }
        }
        
        private static GameObject CreateEquipmentSlot(string name, Transform parent, int index)
        {
            GameObject slot = CreateUIObject(name, parent);
            
            // 边框
            Image border = slot.AddComponent<Image>();
            border.color = GetSlotBorderColor(index);
            
            // 内部背景
            GameObject inner = CreateUIObject("Inner", slot.transform);
            RectTransform innerRect = inner.GetComponent<RectTransform>();
            innerRect.anchorMin = new Vector2(0.1f, 0.1f);
            innerRect.anchorMax = new Vector2(0.9f, 0.9f);
            innerRect.sizeDelta = Vector2.zero;
            Image innerImg = inner.AddComponent<Image>();
            innerImg.color = new Color(0.15f, 0.15f, 0.2f, 1f);
            
            return slot;
        }
        
        private static Color GetSlotBorderColor(int index)
        {
            Color[] colors = new Color[]
            {
                new Color(0.6f, 0.3f, 0.8f, 1f), // 紫色
                new Color(0.8f, 0.3f, 0.5f, 1f), // 粉色
                new Color(0.5f, 0.5f, 0.7f, 1f), // 灰蓝
                new Color(0.4f, 0.7f, 0.8f, 1f), // 青色
                new Color(0.7f, 0.6f, 0.3f, 1f), // 金色
                new Color(0.8f, 0.4f, 0.6f, 1f), // 玫瑰
                new Color(0.7f, 0.5f, 0.8f, 1f), // 淡紫
                new Color(0.5f, 0.6f, 0.8f, 1f)  // 蓝紫
            };
            return colors[index % colors.Length];
        }

        /// <summary>
        /// 创建背包网格
        /// </summary>
        private static void CreateInventoryGrid(Transform parent)
        {
            GameObject inventory = CreateUIObject("InventoryGrid", parent);
            RectTransform rect = inventory.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.05f);
            rect.anchorMax = new Vector2(0.95f, 0.50f);
            rect.sizeDelta = Vector2.zero;
            
            GridLayoutGroup grid = inventory.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(70, 70);
            grid.spacing = new Vector2(8, 8);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 7;
            grid.childAlignment = TextAnchor.UpperLeft;
            
            // 创建背包格子
            for (int i = 0; i < 28; i++)
            {
                GameObject cell = CreateUIObject($"Cell{i}", inventory.transform);
                Image cellImg = cell.AddComponent<Image>();
                cellImg.color = new Color(0.12f, 0.12f, 0.16f, 1f);
                
                // 添加边框效果
                GameObject border = CreateUIObject("Border", cell.transform);
                SetFullScreen(border);
                Image borderImg = border.AddComponent<Image>();
                borderImg.color = new Color(0.2f, 0.2f, 0.25f, 0.5f);
            }
        }

        /// <summary>
        /// 创建右侧战斗面板
        /// </summary>
        private static GameObject CreateRightPanel(Transform parent)
        {
            GameObject rightPanel = CreateUIObject("RightPanel", parent);
            RectTransform rect = rightPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.4f, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.sizeDelta = Vector2.zero;
            
            // 地牢背景
            Image bg = rightPanel.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.1f, 0.1f, 1f);
            
            // 顶部：回合信息
            CreateTurnInfo(rightPanel.transform);
            
            // 敌人区域
            CreateEnemyArea(rightPanel.transform);
            
            // 底部：战斗按钮区域
            CreateBattleButtons(rightPanel.transform);
            
            return rightPanel;
        }
        
        /// <summary>
        /// 创建回合信息
        /// </summary>
        private static void CreateTurnInfo(Transform parent)
        {
            GameObject turnInfo = CreateUIObject("TurnInfo", parent);
            RectTransform rect = turnInfo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.7f, 0.95f);
            rect.anchorMax = new Vector2(0.95f, 0.99f);
            rect.sizeDelta = Vector2.zero;
            
            GameObject turnText = CreateText("TurnText", turnInfo.transform, "TURN 1", 20);
            SetFullScreen(turnText);
            Text text = turnText.GetComponent<Text>();
            text.alignment = TextAnchor.MiddleRight;
            text.color = new Color(0.7f, 0.7f, 0.8f, 1f);
        }

        /// <summary>
        /// 创建敌人区域
        /// </summary>
        private static void CreateEnemyArea(Transform parent)
        {
            GameObject enemyArea = CreateUIObject("EnemyArea", parent);
            RectTransform rect = enemyArea.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.25f);
            rect.anchorMax = new Vector2(0.95f, 0.90f);
            rect.sizeDelta = Vector2.zero;
            
            // 敌人容器
            GameObject enemyContainer = CreateUIObject("EnemyContainer", enemyArea.transform);
            RectTransform containerRect = enemyContainer.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.1f, 0.2f);
            containerRect.anchorMax = new Vector2(0.9f, 0.8f);
            containerRect.sizeDelta = Vector2.zero;
            
            HorizontalLayoutGroup layout = enemyContainer.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 50;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            
            // 创建3个敌人示例
            for (int i = 0; i < 3; i++)
            {
                CreateEnemyDisplay(enemyContainer.transform, i);
            }
        }
        
        private static void CreateEnemyDisplay(Transform parent, int index)
        {
            GameObject enemy = CreateUIObject($"Enemy{index}", parent);
            RectTransform rect = enemy.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220, 350);
            
            // 敌人精灵
            GameObject sprite = CreateUIObject("Sprite", enemy.transform);
            RectTransform spriteRect = sprite.GetComponent<RectTransform>();
            spriteRect.anchorMin = new Vector2(0.1f, 0.35f);
            spriteRect.anchorMax = new Vector2(0.9f, 0.85f);
            spriteRect.sizeDelta = Vector2.zero;
            Image spriteImg = sprite.AddComponent<Image>();
            Color[] enemyColors = { 
                new Color(0.9f, 0.8f, 0.2f, 1f),  // 金色
                new Color(0.3f, 0.8f, 0.4f, 1f),  // 绿色
                new Color(0.4f, 0.7f, 1f, 1f)     // 蓝色
            };
            spriteImg.color = enemyColors[index];
            
            // 顶部：类型图标和爱心
            CreateEnemyTopInfo(enemy.transform);
            
            // 血条区域
            CreateEnemyHealthBar(enemy.transform);
        }

        private static void CreateEnemyTopInfo(Transform parent)
        {
            // 爱心图标
            GameObject heart = CreateUIObject("Heart", parent);
            RectTransform heartRect = heart.GetComponent<RectTransform>();
            heartRect.anchorMin = new Vector2(0.4f, 0.88f);
            heartRect.anchorMax = new Vector2(0.6f, 0.96f);
            heartRect.sizeDelta = Vector2.zero;
            Image heartImg = heart.AddComponent<Image>();
            heartImg.color = new Color(1f, 0.6f, 0.2f, 1f); // 橙色爱心
        }
        
        private static void CreateEnemyHealthBar(Transform parent)
        {
            GameObject hpArea = CreateUIObject("HealthArea", parent);
            RectTransform rect = hpArea.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.1f, 0.15f);
            rect.anchorMax = new Vector2(0.9f, 0.32f);
            rect.sizeDelta = Vector2.zero;
            
            // 血量文本
            GameObject hpText = CreateText("HPText", hpArea.transform, "8.23K / 8.23K", 16);
            RectTransform textRect = hpText.GetComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0, 0.6f);
            textRect.anchorMax = new Vector2(1, 1);
            textRect.sizeDelta = Vector2.zero;
            hpText.GetComponent<Text>().color = Color.white;
            
            // 血条
            GameObject hpBar = CreateProgressBar("HPBar", hpArea.transform,
                new Color(0.2f, 0.2f, 0.25f, 1f), new Color(0.8f, 0.2f, 0.3f, 1f));
            RectTransform barRect = hpBar.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0, 0.2f);
            barRect.anchorMax = new Vector2(1, 0.5f);
            barRect.sizeDelta = Vector2.zero;
            
            // 护盾图标（蓝色方块）
            GameObject shield = CreateUIObject("Shield", hpArea.transform);
            RectTransform shieldRect = shield.GetComponent<RectTransform>();
            shieldRect.anchorMin = new Vector2(0.75f, 0.2f);
            shieldRect.anchorMax = new Vector2(0.95f, 0.5f);
            shieldRect.sizeDelta = Vector2.zero;
            Image shieldImg = shield.AddComponent<Image>();
            shieldImg.color = new Color(0.3f, 0.5f, 1f, 1f);
        }

        /// <summary>
        /// 创建战斗按钮区域
        /// </summary>
        private static void CreateBattleButtons(Transform parent)
        {
            GameObject buttonArea = CreateUIObject("BattleButtons", parent);
            RectTransform rect = buttonArea.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0.22f);
            rect.sizeDelta = Vector2.zero;
            
            // 深色背景
            Image bg = buttonArea.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.95f);
            
            // 左侧：攻击力显示
            GameObject attackInfo = CreateUIObject("AttackInfo", buttonArea.transform);
            RectTransform attackRect = attackInfo.GetComponent<RectTransform>();
            attackRect.anchorMin = new Vector2(0.05f, 0.3f);
            attackRect.anchorMax = new Vector2(0.25f, 0.7f);
            attackRect.sizeDelta = Vector2.zero;
            
            // 攻击图标
            GameObject atkIcon = CreateUIObject("AtkIcon", attackInfo.transform);
            RectTransform iconRect = atkIcon.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0, 0);
            iconRect.anchorMax = new Vector2(0.4f, 1);
            iconRect.sizeDelta = Vector2.zero;
            Image iconImg = atkIcon.AddComponent<Image>();
            iconImg.color = new Color(1f, 0.3f, 0.3f, 1f);
            
            // 攻击力数值
            GameObject atkText = CreateText("AtkText", attackInfo.transform, "923", 28);
            RectTransform atkTextRect = atkText.GetComponent<RectTransform>();
            atkTextRect.anchorMin = new Vector2(0.45f, 0);
            atkTextRect.anchorMax = new Vector2(1, 1);
            atkTextRect.sizeDelta = Vector2.zero;
            Text text = atkText.GetComponent<Text>();
            text.alignment = TextAnchor.MiddleLeft;
            text.color = new Color(1f, 0.3f, 0.3f, 1f);
            text.fontStyle = FontStyle.Bold;
            
            // 中间：ATTACK 按钮
            CreateAttackButton(buttonArea.transform);
            
            // 右侧：技能/魔法按钮
            CreateSkillButton(buttonArea.transform);
        }

        private static void CreateAttackButton(Transform parent)
        {
            GameObject attackBtn = CreateUIObject("AttackButton", parent);
            RectTransform rect = attackBtn.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.3f, 0.2f);
            rect.anchorMax = new Vector2(0.65f, 0.8f);
            rect.sizeDelta = Vector2.zero;
            
            Button btn = attackBtn.AddComponent<Button>();
            Image btnImg = attackBtn.AddComponent<Image>();
            btnImg.color = new Color(0.4f, 0.5f, 0.6f, 1f);
            
            // 按钮文本
            GameObject btnText = CreateText("Text", attackBtn.transform, "ATTACK", 32);
            SetFullScreen(btnText);
            Text text = btnText.GetComponent<Text>();
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
        }
        
        private static void CreateSkillButton(Transform parent)
        {
            GameObject skillBtn = CreateUIObject("SkillButton", parent);
            RectTransform rect = skillBtn.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.7f, 0.25f);
            rect.anchorMax = new Vector2(0.92f, 0.75f);
            rect.sizeDelta = Vector2.zero;
            
            Button btn = skillBtn.AddComponent<Button>();
            Image btnImg = skillBtn.AddComponent<Image>();
            btnImg.color = new Color(0.5f, 0.3f, 0.7f, 1f);
            
            // 技能图标
            GameObject icon = CreateUIObject("Icon", skillBtn.transform);
            SetFullScreen(icon);
            Image iconImg = icon.AddComponent<Image>();
            iconImg.color = new Color(0.8f, 0.6f, 1f, 1f);
        }

        // ========== 辅助方法 ==========
        
        private static GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            return go;
        }
        
        private static void SetFullScreen(GameObject go)
        {
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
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
        
        private static GameObject CreateProgressBar(string name, Transform parent, Color bgColor, Color fillColor)
        {
            GameObject bar = CreateUIObject(name, parent);
            
            // 背景
            Image bg = bar.AddComponent<Image>();
            bg.color = bgColor;
            
            // 填充
            GameObject fill = CreateUIObject("Fill", bar.transform);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0.75f, 1); // 75% 填充
            fillRect.sizeDelta = Vector2.zero;
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = fillColor;
            
            return bar;
        }
    }
}
