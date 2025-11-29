using UnityEngine;


namespace Megaloot
{
    /// <summary>
    /// 启动验证器 - 检查场景配置是否正确
    /// </summary>
    public class StartupValidator : MonoBehaviour
    {
        private void Start()
        {
            ValidateScene();
        }

        private void ValidateScene()
        {
            bool allGood = true;
            System.Text.StringBuilder report = new System.Text.StringBuilder();
            report.AppendLine("=== 场景配置验证 ===\n");

            // 检查 GameManager
            if (GameManager.Instance == null)
            {
                report.AppendLine("❌ 缺少 GameManager");
                allGood = false;
            }
            else
            {
                report.AppendLine("✓ GameManager 正常");
            }

            // 检查 InventoryGrid
            InventoryGrid InventoryGrid = FindObjectOfType<InventoryGrid>();
            if (InventoryGrid == null)
            {
                report.AppendLine("❌ 缺少 InventoryGrid");
                allGood = false;
            }
            else
            {
                report.AppendLine("✓ InventoryGrid 正常");
            }

            // 检查 PlayerCombatant
            PlayerCombatant player = FindObjectOfType<PlayerCombatant>();
            if (player == null)
            {
                report.AppendLine("❌ 缺少 PlayerCombatant");
                allGood = false;
            }
            else
            {
                report.AppendLine("✓ PlayerCombatant 正常");
            }

            // 检查 CombatManager
            CombatManager CombatManager = FindObjectOfType<CombatManager>();
            if (CombatManager == null)
            {
                report.AppendLine("❌ 缺少 CombatManager");
                allGood = false;
            }
            else
            {
                report.AppendLine("✓ CombatManager 正常");
            }

            // 检查 TestController
            TestController TestController = FindObjectOfType<TestController>();
            if (TestController == null)
            {
                report.AppendLine("❌ 缺少 TestController");
                allGood = false;
            }
            else
            {
                report.AppendLine("✓ TestController 正常");
            }

            // 检查敌人
            EnemyCombatant[] enemies = FindObjectsOfType<EnemyCombatant>();
            if (enemies.Length == 0)
            {
                report.AppendLine("❌ 场景中没有敌人");
                allGood = false;
            }
            else
            {
                report.AppendLine($"✓ 找到 {enemies.Length} 个敌人");
            }

            // 检查 Camera
            if (Camera.main == null)
            {
                report.AppendLine("❌ 缺少主相机");
                allGood = false;
            }
            else
            {
                report.AppendLine("✓ 主相机正常");
            }

            // 检查 Canvas
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                report.AppendLine("❌ 缺少 Canvas");
                allGood = false;
            }
            else
            {
                report.AppendLine("✓ Canvas 正常");
            }

            report.AppendLine();
            if (allGood)
            {
                report.AppendLine("✓✓✓ 所有配置正常！✓✓✓");
                report.AppendLine("\n快捷键:");
                report.AppendLine("Space - 生成装备");
                report.AppendLine("C - 开始战斗");
                report.AppendLine("R - 旋转装备");
                report.AppendLine("H - 显示帮助");
            }
            else
            {
                report.AppendLine("❌ 配置不完整，请重新执行一键配置");
            }

            Debug.Log(report.ToString());

            // 3秒后销毁自己
            Destroy(gameObject, 3f);
        }
    }
}
