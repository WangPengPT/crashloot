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
    /// 场景设置工具 - 使用预制体系统
    /// </summary>
    public class SceneSetup
    {
        private const string PREFAB_PATH = "Assets/_Project/Prefabs/UI/";

        public static void CreateCompleteTestScene()
        {
            // 1. 创建 GameManager
            CreateGameManager();

            // 2. 创建或加载 UI
            CreateOrLoadInventoryUI();

            // 3. 创建背包网格
            CreateInventoryGrid();

            // 4. 创建战斗系统
            CreateCombatSystem();

            // 5. 设置相机
            SetupCamera();

            Debug.Log("✓ 完整测试场景创建完成！");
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

        private static void CreateOrLoadInventoryUI()
        {
            // 检查场景中是否已有
            if (GameObject.Find("Canvas") != null)
            {
                Debug.Log("Canvas 已存在");
                return;
            }

            // 尝试从预制体加载
            string prefabPath = PREFAB_PATH + "InventoryCanvas.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            if (prefab != null)
            {
                // 从预制体实例化
                GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                Debug.Log("✓ 从预制体加载 InventoryCanvas");
            }
            else
            {
                // 创建新的并保存为预制体
                GameObject canvas = CreateInventoryUIFromScratch();
                SaveAsPrefab(canvas, prefabPath);
                Debug.Log("✓ 创建并保存 InventoryCanvas 预制体");
            }
        }

        private static GameObject CreateInventoryUIFromScratch()
        {
            // 创建 Canvas
            GameObject canvasGO = new GameObject("Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasGO.AddComponent<GraphicRaycaster>();

            // 创建背包面板
            GameObject inventoryPanel = CreateInventoryPanel(canvasGO);

            // 创建装备信息面板
            GameObject infoPanel = CreateItemInfoPanel(canvasGO);

            // 添加 InventoryUI 组件
            InventoryUI InventoryUI = canvasGO.AddComponent<InventoryUI>();
            SetInventoryUIReferences(InventoryUI, inventoryPanel, infoPanel);

            infoPanel.SetActive(false);

            return canvasGO;
        }

        private static GameObject CreateInventoryPanel(GameObject parent)
        {
            GameObject panel = new GameObject("InventoryPanel");
            panel.transform.SetParent(parent.transform, false);
            
            // 使用相对布局 - 占据屏幕中央 60% 宽度和 70% 高度
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.2f, 0.15f);  // 左下角相对位置
            rect.anchorMax = new Vector2(0.8f, 0.85f);  // 右上角相对位置
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            Image image = panel.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

            // 创建网格容器 - 相对于父容器的边距
            GameObject gridContainer = new GameObject("GridContainer");
            gridContainer.transform.SetParent(panel.transform, false);
            
            RectTransform gridRect = gridContainer.AddComponent<RectTransform>();
            gridRect.anchorMin = Vector2.zero;
            gridRect.anchorMax = Vector2.one;
            gridRect.offsetMin = new Vector2(20, 20);   // 左下边距
            gridRect.offsetMax = new Vector2(-20, -20); // 右上边距

            GridLayoutGroup gridLayout = gridContainer.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(64, 64);
            gridLayout.spacing = new Vector2(2, 2);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 10;
            gridLayout.childAlignment = TextAnchor.UpperLeft;

            return panel;
        }

        private static GameObject CreateItemInfoPanel(GameObject parent)
        {
            GameObject panel = new GameObject("ItemInfoPanel");
            panel.transform.SetParent(parent.transform, false);
            
            // 使用相对布局 - 固定在右侧，占据 20% 宽度，垂直居中 60% 高度
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.82f, 0.2f);  // 右侧 18% 处开始
            rect.anchorMax = new Vector2(0.98f, 0.8f);  // 右侧 2% 处结束
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            
            Image image = panel.AddComponent<Image>();
            image.color = new Color(0.15f, 0.15f, 0.2f, 0.95f);

            // 添加文本元素 - 使用相对位置
            CreateTextElement(panel, "ItemName", new Vector2(0.5f, 0.85f), "装备名称", 24);
            CreateTextElement(panel, "ItemDescription", new Vector2(0.5f, 0.6f), "装备描述", 16);
            CreateTextElement(panel, "ItemStats", new Vector2(0.5f, 0.3f), "属性", 18);

            return panel;
        }

        private static void CreateTextElement(GameObject parent, string name, Vector2 anchorPosition, string defaultText, int fontSize = 18)
        {
            GameObject textGO = new GameObject(name);
            textGO.transform.SetParent(parent.transform, false);
            
            // 使用相对布局 - anchorPosition 是相对于父容器的百分比位置
            RectTransform rect = textGO.AddComponent<RectTransform>();
            rect.anchorMin = anchorPosition;
            rect.anchorMax = anchorPosition;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(280, 60);

            TextMeshProUGUI text = textGO.AddComponent<TextMeshProUGUI>();
            text.text = defaultText;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            text.enableWordWrapping = true;
        }

        private static void SetInventoryUIReferences(InventoryUI InventoryUI, GameObject inventoryPanel, GameObject infoPanel)
        {
            var type = typeof(InventoryUI);
            
            type.GetField("inventoryPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(InventoryUI, inventoryPanel);
            
            Transform gridContainer = inventoryPanel.transform.Find("GridContainer");
            type.GetField("gridContainer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(InventoryUI, gridContainer);
            
            type.GetField("itemInfoPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(InventoryUI, infoPanel);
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

            // 创建战斗管理器
            GameObject combatManagerGO = new GameObject("CombatManager");
            CombatManager CombatManager = combatManagerGO.AddComponent<CombatManager>();

            // 创建玩家
            GameObject playerGO = new GameObject("Player");
            playerGO.transform.position = new Vector3(-3, 0, 0);
            PlayerCombatant player = playerGO.AddComponent<PlayerCombatant>();
            
            SpriteRenderer playerSprite = playerGO.AddComponent<SpriteRenderer>();
            playerSprite.color = Color.cyan;
            playerSprite.sprite = CreateSquareSprite(Color.cyan);

            // 创建敌人容器
            GameObject enemyContainer = new GameObject("Enemies");
            enemyContainer.transform.position = new Vector3(3, 0, 0);

            // 创建测试敌人
            for (int i = 0; i < 3; i++)
            {
                GameObject enemyGO = new GameObject($"Enemy_{i + 1}");
                enemyGO.transform.SetParent(enemyContainer.transform);
                enemyGO.transform.localPosition = new Vector3(0, i * 1.5f - 1.5f, 0);
                
                EnemyCombatant enemy = enemyGO.AddComponent<EnemyCombatant>();
                
                SpriteRenderer enemySprite = enemyGO.AddComponent<SpriteRenderer>();
                enemySprite.color = Color.red;
                enemySprite.sprite = CreateSquareSprite(Color.red);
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

        private static Sprite CreateSquareSprite(Color color)
        {
            Texture2D texture = new Texture2D(32, 32);
            Color[] pixels = new Color[32 * 32];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }
            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        }

        private static void SaveAsPrefab(GameObject obj, string path)
        {
            // 确保目录存在
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
                AssetDatabase.Refresh();
            }

            // 保存为预制体
            PrefabUtility.SaveAsPrefabAsset(obj, path);
        }
    }
}
