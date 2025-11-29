using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Megaloot
{
    /// <summary>
    /// 一键配置系统 - 简化版
    /// </summary>
    public class OneClickSetup
    {
        public static void SetupAndRun()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("请先停止运行！");
                return;
            }

            EditorUtility.DisplayProgressBar("一键配置", "开始配置...", 0f);

            try
            {
                // 1. 创建场景
                EditorUtility.DisplayProgressBar("一键配置", "创建场景...", 0.3f);
                CreateNewScene();

                // 2. 创建完整场景内容（精确 Megaloot UI）
                EditorUtility.DisplayProgressBar("一键配置", "创建游戏对象...", 0.6f);
                ExactMegalootUI.CreateExactMegalootScene();

                // 3. 保存场景
                EditorUtility.DisplayProgressBar("一键配置", "保存场景...", 0.9f);
                SaveScene();

                EditorUtility.ClearProgressBar();

                Debug.Log("✓ 一键配置完成！\n" +
                         "场景已保存: TestScene.unity\n" +
                         "按 Play 按钮开始测试！\n\n" +
                         "快捷键:\n" +
                         "Space - 生成装备\n" +
                         "C - 开始战斗\n" +
                         "X - 清除装备\n" +
                         "H - 显示帮助");

                // 询问是否立即运行
                if (EditorUtility.DisplayDialog("配置完成", 
                    "场景配置完成！\n\n是否立即运行测试？", 
                    "立即运行", "稍后"))
                {
                    EditorApplication.isPlaying = true;
                }
            }
            catch (System.Exception e)
            {
                EditorUtility.ClearProgressBar();
                Debug.LogError($"配置失败: {e.Message}\n{e.StackTrace}");
            }
        }

        private static void CreateNewScene()
        {
            // 创建新场景
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        }

        private static void SaveScene()
        {
            string scenePath = "Assets/_Project/Scenes/TestScene.unity";
            
            // 确保目录存在
            string directory = System.IO.Path.GetDirectoryName(scenePath);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
                AssetDatabase.Refresh();
            }

            // 保存场景
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), scenePath);
        }
    }
}
