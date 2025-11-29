using UnityEngine;
using UnityEditor;

namespace Megaloot
{
    /// <summary>
    /// 简化的快速菜单 - 只保留核心功能
    /// </summary>
    public class QuickMenu
    {
        [MenuItem("Megaloot/📥 一键导入数据", false, 1)]
        public static void ImportData()
        {
            ExcelImporter.ShowWindow();
        }

        [MenuItem("Megaloot/🎮 一键创建运行场景", false, 2)]
        public static void CreateAndRunScene()
        {
            OneClickSetup.SetupAndRun();
        }
    }
}
