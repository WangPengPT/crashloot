using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Megaloot
{
    /// <summary>
    /// 战斗 UI - 显示战斗信息和动画
    /// </summary>
    public class CombatUI : MonoBehaviour
    {
        [Header("战斗区域")]
        [SerializeField] private GameObject combatPanel;
        [SerializeField] private Transform playerPosition;
        [SerializeField] private Transform enemyContainer;

        [Header("生命条")]
        [SerializeField] private Slider playerHealthBar;
        [SerializeField] private TextMeshProUGUI playerHealthText;
        [SerializeField] private TextMeshProUGUI playerStatsText;

        [Header("战斗日志")]
        [SerializeField] private TextMeshProUGUI combatLogText;
        [SerializeField] private ScrollRect combatLogScroll;

        [Header("战斗按钮")]
        [SerializeField] private Button startCombatButton;
        [SerializeField] private Button endCombatButton;

        private System.Text.StringBuilder combatLog = new System.Text.StringBuilder();
        private const int maxLogLines = 20;

        private void Start()
        {
            if (startCombatButton != null)
            {
                startCombatButton.onClick.AddListener(OnStartCombatClicked);
            }

            if (endCombatButton != null)
            {
                endCombatButton.onClick.AddListener(OnEndCombatClicked);
                endCombatButton.gameObject.SetActive(false);
            }
        }

        public void ShowCombatPanel(bool show)
        {
            if (combatPanel != null)
            {
                combatPanel.SetActive(show);
            }
        }

        public void UpdatePlayerHealth(int current, int max)
        {
            if (playerHealthBar != null)
            {
                playerHealthBar.maxValue = max;
                playerHealthBar.value = current;
            }

            if (playerHealthText != null)
            {
                playerHealthText.text = $"{current} / {max}";
            }
        }

        public void UpdatePlayerStats(int attack, int defense)
        {
            if (playerStatsText != null)
            {
                playerStatsText.text = $"攻击: {attack}\n防御: {defense}";
            }
        }

        public void AddCombatLog(string message)
        {
            combatLog.AppendLine($"[{Time.time:F1}s] {message}");

            // 限制日志行数
            string[] lines = combatLog.ToString().Split('\n');
            if (lines.Length > maxLogLines)
            {
                combatLog.Clear();
                for (int i = lines.Length - maxLogLines; i < lines.Length; i++)
                {
                    combatLog.AppendLine(lines[i]);
                }
            }

            if (combatLogText != null)
            {
                combatLogText.text = combatLog.ToString();
            }

            // 自动滚动到底部
            if (combatLogScroll != null)
            {
                Canvas.ForceUpdateCanvases();
                combatLogScroll.verticalNormalizedPosition = 0f;
            }
        }

        public void ClearCombatLog()
        {
            combatLog.Clear();
            if (combatLogText != null)
            {
                combatLogText.text = "";
            }
        }

        public void OnCombatStart()
        {
            if (startCombatButton != null)
            {
                startCombatButton.gameObject.SetActive(false);
            }

            if (endCombatButton != null)
            {
                endCombatButton.gameObject.SetActive(true);
            }

            AddCombatLog("=== 战斗开始 ===");
        }

        public void OnCombatEnd(bool victory)
        {
            if (startCombatButton != null)
            {
                startCombatButton.gameObject.SetActive(true);
            }

            if (endCombatButton != null)
            {
                endCombatButton.gameObject.SetActive(false);
            }

            string result = victory ? "胜利！" : "失败...";
            AddCombatLog($"=== 战斗结束 - {result} ===");
        }

        private void OnStartCombatClicked()
        {
            // 触发战斗开始事件
            var CombatManager = FindObjectOfType<CombatManager>();
            if (CombatManager != null)
            {
                var enemies = FindObjectsOfType<EnemyCombatant>();
                CombatManager.StartCombat(new System.Collections.Generic.List<EnemyCombatant>(enemies));
            }
        }

        private void OnEndCombatClicked()
        {
            // 强制结束战斗（用于测试）
            Debug.Log("手动结束战斗");
        }

        public Transform GetPlayerPosition() => playerPosition;
        public Transform GetEnemyContainer() => enemyContainer;
    }
}
