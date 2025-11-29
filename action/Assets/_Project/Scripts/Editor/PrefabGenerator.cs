using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using Megaloot.Inventory;
using Megaloot.Combat;

namespace Megaloot
{
    /// <summary>
    /// 预制体生成器
    /// </summary>
    public class PrefabGenerator : EditorWindow
    {
        // [MenuItem("Megaloot/预制体生成器")]
        public static void ShowWindow()
        {
            GetWindow<PrefabGenerator>("预制体生成器");
        }

        private void OnGUI()
        {
            GUILayout.Label("预制体生成工具", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            if (GUILayout.Button("生成 InventoryItem 预制体", GUILayout.Height(30)))
            {
                GenerateInventoryItemPrefab();
            }

            if (GUILayout.Button("生成 Enemy 预制体", GUILayout.Height(30)))
            {
                GenerateEnemyPrefab();
            }

            if (GUILayout.Button("生成 GridCell 预制体", GUILayout.Height(30)))
            {
                GenerateGridCellPrefab();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
            EditorGUILayout.Space();

            if (GUILayout.Button("生成所有预制体", GUILayout.Height(40)))
            {
                GenerateAllPrefabs();
            }
        }

        private void GenerateInventoryItemPrefab()
        {
            // 创建主对象
            GameObject itemGO = new GameObject("InventoryItem");
            
            // 添加 SpriteRenderer
            SpriteRenderer spriteRenderer = itemGO.AddComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = 10;

            // 添加 BoxCollider2D
            BoxCollider2D collider = itemGO.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(1, 1);

            // 添加 InventoryItem 脚本
            InventoryItem InventoryItem = itemGO.AddComponent<InventoryItem>();

            // 创建高亮子对象
            GameObject highlightGO = new GameObject("Highlight");
            highlightGO.transform.SetParent(itemGO.transform);
            highlightGO.transform.localPosition = Vector3.zero;
            
            SpriteRenderer highlightRenderer = highlightGO.AddComponent<SpriteRenderer>();
            highlightRenderer.sortingOrder = 9;
            highlightRenderer.color = new Color(1, 1, 1, 0.3f);
            highlightRenderer.enabled = false;

            // 保存预制体
            string path = "Assets/_Project/Prefabs/InventoryItem.prefab";
            EnsureDirectory(path);
            
            PrefabUtility.SaveAsPrefabAsset(itemGO, path);
            DestroyImmediate(itemGO);

            Debug.Log($"✓ InventoryItem 预制体已生成: {path}");
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private void GenerateEnemyPrefab()
        {
            // 创建主对象
            GameObject enemyGO = new GameObject("Enemy");
            
            // 添加 SpriteRenderer
            SpriteRenderer spriteRenderer = enemyGO.AddComponent<SpriteRenderer>();
            spriteRenderer.color = Color.red;
            spriteRenderer.sprite = CreateSquareSprite(Color.red, 64);

            // 添加 EnemyCombatant 脚本
            EnemyCombatant enemy = enemyGO.AddComponent<EnemyCombatant>();

            // 创建生命条（简单版本）
            GameObject healthBarGO = new GameObject("HealthBar");
            healthBarGO.transform.SetParent(enemyGO.transform);
            healthBarGO.transform.localPosition = new Vector3(0, 0.7f, 0);
            healthBarGO.transform.localScale = new Vector3(0.01f, 0.01f, 1);

            Canvas canvas = healthBarGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            GameObject sliderGO = new GameObject("Slider");
            sliderGO.transform.SetParent(healthBarGO.transform);
            
            RectTransform sliderRect = sliderGO.AddComponent<RectTransform>();
            sliderRect.sizeDelta = new Vector2(100, 10);

            Slider slider = sliderGO.AddComponent<Slider>();
            slider.minValue = 0;
            slider.maxValue = 100;
            slider.value = 100;

            // 保存预制体
            string path = "Assets/_Project/Prefabs/Enemy.prefab";
            EnsureDirectory(path);
            
            PrefabUtility.SaveAsPrefabAsset(enemyGO, path);
            DestroyImmediate(enemyGO);

            Debug.Log($"✓ Enemy 预制体已生成: {path}");
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private void GenerateGridCellPrefab()
        {
            // 创建 Canvas（临时）
            GameObject canvasGO = new GameObject("TempCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();

            // 创建 GridCell
            GameObject cellGO = new GameObject("GridCell");
            cellGO.transform.SetParent(canvasGO.transform);
            
            RectTransform rect = cellGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(64, 64);

            Image image = cellGO.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.25f, 1);

            // 保存预制体
            string path = "Assets/_Project/Prefabs/GridCell.prefab";
            EnsureDirectory(path);
            
            PrefabUtility.SaveAsPrefabAsset(cellGO, path);
            DestroyImmediate(canvasGO);

            Debug.Log($"✓ GridCell 预制体已生成: {path}");
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private void GenerateAllPrefabs()
        {
            GenerateInventoryItemPrefab();
            GenerateEnemyPrefab();
            GenerateGridCellPrefab();
            
            Debug.Log("✓ 所有预制体生成完成！");
        }

        private void EnsureDirectory(string path)
        {
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }
        }

        private Sprite CreateSquareSprite(Color color, int size)
        {
            Texture2D texture = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];
            
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }
            
            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
