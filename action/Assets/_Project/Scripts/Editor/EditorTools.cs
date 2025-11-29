using UnityEngine;
using UnityEditor;
using Megaloot.Inventory;

namespace Megaloot
{
    /// <summary>
    /// Megaloot 编辑器工具集
    /// </summary>
    public class EditorTools : EditorWindow
    {
        // [MenuItem("Megaloot/编辑器工具")]
        public static void ShowWindow()
        {
            GetWindow<MegalootEditorTools>("Megaloot 工具");
        }

        private void OnGUI()
        {
            GUILayout.Label("快速创建工具", EditorStyles.boldLabel);

            EditorGUILayout.Space();

            if (GUILayout.Button("创建新装备数据", GUILayout.Height(30)))
            {
                CreateNewItem();
            }

            if (GUILayout.Button("创建新技能数据", GUILayout.Height(30)))
            {
                CreateNewSkill();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
            EditorGUILayout.Space();

            GUILayout.Label("项目设置", EditorStyles.boldLabel);

            if (GUILayout.Button("打开装备文件夹"))
            {
                string path = "Assets/_Project/ScriptableObjects/Items";
                System.IO.Directory.CreateDirectory(path);
                EditorUtility.RevealInFinder(path);
            }

            if (GUILayout.Button("打开技能文件夹"))
            {
                string path = "Assets/_Project/ScriptableObjects/Skills";
                System.IO.Directory.CreateDirectory(path);
                EditorUtility.RevealInFinder(path);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
            EditorGUILayout.Space();

            GUILayout.Label("文档", EditorStyles.boldLabel);

            if (GUILayout.Button("打开项目 README"))
            {
                string path = "Assets/_Project/README.md";
                if (System.IO.File.Exists(path))
                {
                    Application.OpenURL("file://" + System.IO.Path.GetFullPath(path));
                }
            }

            if (GUILayout.Button("打开游戏设计文档"))
            {
                string path = ".kiro/steering/game-design.md";
                if (System.IO.File.Exists(path))
                {
                    Application.OpenURL("file://" + System.IO.Path.GetFullPath(path));
                }
            }
        }

        private void CreateNewItem()
        {
            ItemData newItem = CreateInstance<ItemData>();
            newItem.itemName = "新装备";
            newItem.shape = new Vector2Int[] { Vector2Int.zero };

            string path = "Assets/_Project/ScriptableObjects/Items/NewItem.asset";
            path = AssetDatabase.GenerateUniqueAssetPath(path);

            AssetDatabase.CreateAsset(newItem, path);
            AssetDatabase.SaveAssets();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = newItem;

            Debug.Log($"创建新装备: {path}");
        }

        private void CreateNewSkill()
        {
            SkillData newSkill = CreateInstance<SkillData>();
            newSkill.skillName = "新技能";

            string path = "Assets/_Project/ScriptableObjects/Skills/NewSkill.asset";
            path = AssetDatabase.GenerateUniqueAssetPath(path);

            AssetDatabase.CreateAsset(newSkill, path);
            AssetDatabase.SaveAssets();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = newSkill;

            Debug.Log($"创建新技能: {path}");
        }
    }

    /// <summary>
    /// 项目设置验证器
    /// </summary>
    public class ProjectValidator
    {
        // [MenuItem("Megaloot/验证项目设置")]
        public static void ValidateProject()
        {
            bool allGood = true;

            // 检查必需文件夹
            string[] requiredFolders = new string[]
            {
                "Assets/_Project",
                "Assets/_Project/Scripts",
                "Assets/_Project/ScriptableObjects",
                "Assets/_Project/ScriptableObjects/Items",
                "Assets/_Project/ScriptableObjects/Skills",
                "Assets/_Project/Prefabs",
                "Assets/_Project/Sprites"
            };

            foreach (string folder in requiredFolders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    Debug.LogWarning($"缺少文件夹: {folder}");
                    allGood = false;
                }
            }

            if (allGood)
            {
                Debug.Log("✓ 项目结构验证通过！");
            }
            else
            {
                Debug.LogWarning("项目结构不完整，请检查上述警告。");
            }
        }
    }
}
