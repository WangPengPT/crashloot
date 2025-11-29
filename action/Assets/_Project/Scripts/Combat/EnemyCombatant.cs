using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 敌人战斗单位
    /// </summary>
    public class EnemyCombatant : Combatant
    {
        [Header("敌人设置")]
        [SerializeField] private string enemyName = "敌人";
        [SerializeField] private EnemyType enemyType;

        public override void ProcessTurn(params object[] targets)
        {
            if (targets.Length == 0) return;

            PlayerCombatant player = targets[0] as PlayerCombatant;
            if (player == null || !player.IsAlive()) return;

            // 简单的攻击逻辑
            if (CanAttack())
            {
                player.TakeDamage(attack);
                ResetAttackCooldown();
            }
        }

        protected override void Die()
        {
            base.Die();
            // 播放死亡动画
            // 掉落奖励
        }

        public string GetEnemyName() => enemyName;
        public EnemyType GetEnemyType() => enemyType;
    }

    public enum EnemyType
    {
        Normal,
        Elite,
        Boss
    }
}
