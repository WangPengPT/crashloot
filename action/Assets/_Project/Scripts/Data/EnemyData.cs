using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 敌人数据
    /// </summary>
    [CreateAssetMenu(fileName = "New Enemy", menuName = "Megaloot/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("基础信息")]
        public string enemyID;
        public string enemyName = "敌人";
        public string description = "敌人描述";
        public Sprite icon;
        public EnemyType enemyType;

        [Header("属性")]
        public int baseHealth = 50;
        public int baseAttack = 10;
        public int baseDefense = 5;
        public float attackSpeed = 1.0f;

        [Header("等级成长")]
        public float healthGrowth = 1.2f;  // 每级增长倍率
        public float attackGrowth = 1.15f;
        public float defenseGrowth = 1.1f;

        [Header("掉落")]
        public int goldMin = 10;
        public int goldMax = 30;
        public float itemDropChance = 0.3f; // 30% 掉落装备

        /// <summary>
        /// 获取指定等级的属性
        /// </summary>
        public EnemyStats GetStatsForLevel(int level)
        {
            return new EnemyStats
            {
                health = Mathf.RoundToInt(baseHealth * Mathf.Pow(healthGrowth, level - 1)),
                attack = Mathf.RoundToInt(baseAttack * Mathf.Pow(attackGrowth, level - 1)),
                defense = Mathf.RoundToInt(baseDefense * Mathf.Pow(defenseGrowth, level - 1)),
                attackSpeed = attackSpeed
            };
        }
    }



    [System.Serializable]
    public struct EnemyStats
    {
        public int health;
        public int attack;
        public int defense;
        public float attackSpeed;
    }
}
