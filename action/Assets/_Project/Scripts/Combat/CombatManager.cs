using UnityEngine;
using System.Collections.Generic;

namespace Megaloot
{
    /// <summary>
    /// 战斗管理器 - 处理自动战斗逻辑
    /// </summary>
    public class CombatManager : MonoBehaviour
    {
        [Header("战斗设置")]
        [SerializeField] private float combatTickRate = 0.5f;

        [Header("引用")]
        [SerializeField] private PlayerCombatant player;
        [SerializeField] private Transform enemyContainer;

        private List<EnemyCombatant> enemies = new List<EnemyCombatant>();
        private bool isCombatActive = false;
        private float combatTimer = 0f;
        private CombatUI CombatUI;

        public System.Action OnCombatStart;
        public System.Action OnCombatEnd;
        public System.Action<bool> OnCombatComplete; // true = victory, false = defeat

        private void Awake()
        {
            CombatUI = FindObjectOfType<CombatUI>();
        }

        private void Update()
        {
            if (!isCombatActive) return;

            combatTimer += Time.deltaTime;

            if (combatTimer >= combatTickRate)
            {
                combatTimer = 0f;
                ProcessCombatTick();
            }
        }

        public void StartCombat(List<EnemyCombatant> enemyList)
        {
            isCombatActive = true;
            enemies = enemyList;
            combatTimer = 0f;

            player.OnCombatStart();
            foreach (var enemy in enemies)
            {
                enemy.OnCombatStart();
            }

            OnCombatStart?.Invoke();

            if (CombatUI != null)
            {
                CombatUI.OnCombatStart();
                CombatUI.AddCombatLog($"战斗开始！敌人数量: {enemies.Count}");
                CombatUI.UpdatePlayerHealth(player.GetCurrentHealth(), player.GetMaxHealth());
                CombatUI.UpdatePlayerStats(player.GetAttack(), player.GetDefense());
            }

            Debug.Log($"战斗开始！玩家: HP={player.GetCurrentHealth()}, ATK={player.GetAttack()}, DEF={player.GetDefense()}");
        }

        private void ProcessCombatTick()
        {
            // 玩家行动
            if (player.IsAlive())
            {
                player.ProcessTurn(enemies);
            }

            // 敌人行动
            enemies.RemoveAll(e => !e.IsAlive());
            foreach (var enemy in enemies)
            {
                enemy.ProcessTurn(player);
            }

            // 检查战斗结束条件
            CheckCombatEnd();
        }

        private void CheckCombatEnd()
        {
            if (!player.IsAlive())
            {
                EndCombat(false);
            }
            else if (enemies.Count == 0 || enemies.TrueForAll(e => !e.IsAlive()))
            {
                EndCombat(true);
            }
        }

        private void EndCombat(bool victory)
        {
            isCombatActive = false;
            OnCombatEnd?.Invoke();
            OnCombatComplete?.Invoke(victory);

            if (CombatUI != null)
            {
                CombatUI.OnCombatEnd(victory);
                string result = victory ? "胜利！" : "失败...";
                CombatUI.AddCombatLog($"战斗结束 - {result}");
            }

            Debug.Log($"战斗结束 - {(victory ? "胜利" : "失败")}");
        }

        public bool IsCombatActive() => isCombatActive;
    }
}
