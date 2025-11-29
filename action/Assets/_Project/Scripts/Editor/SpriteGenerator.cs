using UnityEngine;
using UnityEditor;
using System.IO;

namespace Megaloot
{
    /// <summary>
    /// 简单的精灵图生成器 - 用于快速原型
    /// </summary>
    public class SpriteGenerator : EditorWindow
    {
        private int width = 64;
        private int height = 64;
        private Color spriteColor = Color.white;
        private string spriteName = "NewSprite";

        // [MenuItem("Megaloot/精灵图生成器")]
        public static void ShowWindow()
        {
            GetWindow<SpriteGenerator>("精灵图生成器");
        }

        private void OnGUI()
        {
            GUILayout.Label("快速生成测试用精灵图", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            spriteName = EditorGUILayout.TextField("名称", spriteName);
            width = EditorGUILayout.IntField("宽度", width);
            height = EditorGUILayout.IntField("高度", height);
            spriteColor = EditorGUILayout.ColorField("颜色", spriteColor);

            EditorGUILayout.Space();

            if (GUILayout.Button("生成精灵图", GUILayout.Height(30)))
            {
                GenerateSprite();
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("这会生成一个纯色方块精灵图用于测试。\n生成位置: Assets/_Project/Sprites/Generated/", MessageType.Info);

            EditorGUILayout.Space();

            if (GUILayout.Button("生成所有装备图标"))
            {
                GenerateAllItemIcons();
            }
        }

        private void GenerateSprite()
        {
            Texture2D texture = new Texture2D(width, height);
            
            // 填充颜色
            Color[] pixels = new Color[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = spriteColor;
            }
            texture.SetPixels(pixels);
            texture.Apply();

            // 保存
            string directory = "Assets/_Project/Sprites/Generated";
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string path = $"{directory}/{spriteName}.png";
            byte[] bytes = texture.EncodeToPNG();
            File.WriteAllBytes(path, bytes);

            AssetDatabase.Refresh();

            // 设置为精灵
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 64;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }

            Debug.Log($"生成精灵图: {path}");
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private void GenerateAllItemIcons()
        {
            // 为不同稀有度生成不同颜色的图标
            GenerateItemIcon("Sword", new Color(0.8f, 0.8f, 0.8f)); // 剑 - 灰色
            GenerateItemIcon("Dagger", new Color(0.9f, 0.9f, 0.6f)); // 匕首 - 淡黄
            GenerateItemIcon("Bow", new Color(0.6f, 0.4f, 0.2f)); // 弓 - 棕色
            GenerateItemIcon("Staff", new Color(0.5f, 0.3f, 0.8f)); // 法杖 - 紫色
            GenerateItemIcon("Hammer", new Color(0.6f, 0.6f, 0.6f)); // 锤子 - 深灰
            GenerateItemIcon("Shield", new Color(0.7f, 0.7f, 0.8f)); // 盾牌 - 银色
            GenerateItemIcon("Armor", new Color(0.5f, 0.4f, 0.3f)); // 护甲 - 皮革色
            GenerateItemIcon("Amulet", new Color(1f, 0.8f, 0.2f)); // 护符 - 金色

            // 生成网格背景
            GenerateGridCell();

            AssetDatabase.Refresh();
            Debug.Log("所有装备图标生成完成！");
        }

        private void GenerateItemIcon(string name, Color color)
        {
            Texture2D texture = new Texture2D(64, 64);
            
            // 创建带边框的图标
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    // 边框
                    if (x < 2 || x > 61 || y < 2 || y > 61)
                    {
                        texture.SetPixel(x, y, Color.black);
                    }
                    // 内部渐变
                    else
                    {
                        float gradient = 1f - (y / 64f) * 0.3f;
                        texture.SetPixel(x, y, color * gradient);
                    }
                }
            }
            
            texture.Apply();

            string directory = "Assets/_Project/Sprites/Items";
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string path = $"{directory}/Icon_{name}.png";
            byte[] bytes = texture.EncodeToPNG();
            File.WriteAllBytes(path, bytes);

            // 设置导入选项
            AssetDatabase.Refresh();
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 64;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
        }

        private void GenerateGridCell()
        {
            Texture2D texture = new Texture2D(64, 64);
            
            Color bgColor = new Color(0.2f, 0.2f, 0.25f);
            Color borderColor = new Color(0.3f, 0.3f, 0.35f);
            
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    if (x == 0 || x == 63 || y == 0 || y == 63)
                    {
                        texture.SetPixel(x, y, borderColor);
                    }
                    else
                    {
                        texture.SetPixel(x, y, bgColor);
                    }
                }
            }
            
            texture.Apply();

            string directory = "Assets/_Project/Sprites/UI";
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string path = $"{directory}/GridCell.png";
            byte[] bytes = texture.EncodeToPNG();
            File.WriteAllBytes(path, bytes);

            AssetDatabase.Refresh();
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 64;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
        }
    }
}
