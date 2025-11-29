using UnityEngine;
using UnityEditor;
using Megaloot.Inventory;

namespace Megaloot
{
    /// <summary>
    /// 装备数据编辑器 - 提供可视化编辑工具
    /// </summary>
    [CustomEditor(typeof(ItemData))]
    public class ItemDataEditor : UnityEditor.Editor
    {
        private ItemData ItemData;
        private bool showShapePreview = true;

        private void OnEnable()
        {
            ItemData = (ItemData)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // 基础信息
            EditorGUILayout.LabelField("基础信息", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("itemName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("description"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("icon"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("ItemType"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("rarity"));

            EditorGUILayout.Space();

            // 形状定义
            EditorGUILayout.LabelField("形状定义", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shape"), true);

            // 形状预览
            showShapePreview = EditorGUILayout.Foldout(showShapePreview, "形状预览");
            if (showShapePreview)
            {
                DrawShapePreview();
            }

            // 快速形状按钮
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("1x1 方块"))
            {
                SetShape(new Vector2Int[] { Vector2Int.zero });
            }
            if (GUILayout.Button("2x1 横条"))
            {
                SetShape(new Vector2Int[] { Vector2Int.zero, new Vector2Int(1, 0) });
            }
            if (GUILayout.Button("1x2 竖条"))
            {
                SetShape(new Vector2Int[] { Vector2Int.zero, new Vector2Int(0, 1) });
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("L 形"))
            {
                SetShape(new Vector2Int[] { 
                    Vector2Int.zero, 
                    new Vector2Int(0, 1), 
                    new Vector2Int(1, 0) 
                });
            }
            if (GUILayout.Button("T 形"))
            {
                SetShape(new Vector2Int[] { 
                    Vector2Int.zero, 
                    new Vector2Int(1, 0), 
                    new Vector2Int(2, 0), 
                    new Vector2Int(1, 1) 
                });
            }
            if (GUILayout.Button("2x2 方块"))
            {
                SetShape(new Vector2Int[] { 
                    Vector2Int.zero, 
                    new Vector2Int(1, 0), 
                    new Vector2Int(0, 1), 
                    new Vector2Int(1, 1) 
                });
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // 属性
            EditorGUILayout.LabelField("属性", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("attack"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("defense"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("health"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("attackSpeed"));

            EditorGUILayout.Space();

            // 技能
            EditorGUILayout.LabelField("技能", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("skills"), true);

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawShapePreview()
        {
            if (ItemData.shape == null || ItemData.shape.Length == 0)
                return;

            // 计算边界
            int minX = 0, maxX = 0, minY = 0, maxY = 0;
            foreach (Vector2Int cell in ItemData.shape)
            {
                minX = Mathf.Min(minX, cell.x);
                maxX = Mathf.Max(maxX, cell.x);
                minY = Mathf.Min(minY, cell.y);
                maxY = Mathf.Max(maxY, cell.y);
            }

            int width = maxX - minX + 1;
            int height = maxY - minY + 1;

            // 绘制网格
            float cellSize = 30f;
            Rect rect = GUILayoutUtility.GetRect(width * cellSize, height * cellSize);

            // 背景
            EditorGUI.DrawRect(rect, new Color(0.2f, 0.2f, 0.2f));

            // 绘制格子
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2Int checkPos = new Vector2Int(x + minX, y + minY);
                    bool isOccupied = System.Array.Exists(ItemData.shape, cell => cell == checkPos);

                    Rect cellRect = new Rect(
                        rect.x + x * cellSize,
                        rect.y + y * cellSize,
                        cellSize - 2,
                        cellSize - 2
                    );

                    Color cellColor = isOccupied ? GetRarityColor(ItemData.rarity) : new Color(0.3f, 0.3f, 0.3f);
                    EditorGUI.DrawRect(cellRect, cellColor);
                }
            }
        }

        private Color GetRarityColor(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Common: return Color.white;
                case ItemRarity.Uncommon: return Color.green;
                case ItemRarity.Rare: return Color.blue;
                case ItemRarity.Epic: return new Color(0.6f, 0.2f, 0.8f); // 紫色
                case ItemRarity.Legendary: return new Color(1f, 0.5f, 0f); // 橙色
                default: return Color.white;
            }
        }

        private void SetShape(Vector2Int[] newShape)
        {
            SerializedProperty shapeProp = serializedObject.FindProperty("shape");
            shapeProp.arraySize = newShape.Length;
            
            for (int i = 0; i < newShape.Length; i++)
            {
                SerializedProperty element = shapeProp.GetArrayElementAtIndex(i);
                element.vector2IntValue = newShape[i];
            }
            
            serializedObject.ApplyModifiedProperties();
        }
    }
}
