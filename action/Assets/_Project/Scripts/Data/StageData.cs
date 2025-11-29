using UnityEngine;
using System.Collections.Generic;

namespace Megaloot
{
    /// <summary>
    /// 关卡数据
    /// </summary>
    [CreateAssetMenu(fileName = "New Stage", menuName = "Megaloot/Stage Data")]
    public class StageData : ScriptableObject
    {
        [Header("关卡信息")]
        public int stageNumber;
        public string stageName = "关卡";
        public string description = "关卡描述";
        public StageType StageType;

        [Header("敌人配置")]
        public List<EnemySpawn> enemies = new List<EnemySpawn>();

        [Header("奖励配置")]
        public int goldRewardMin = 50;
        public int goldRewardMax = 100;
        public int itemDropCount = 1; // 掉落装备数量
        public ItemRarityWeight[] itemRarityWeights; // 装备稀有度权重

        [Header("难度")]
        public int recommendedLevel = 1;
        public float difficultyMultiplier = 1.0f;
    }

    [System.Serializable]
    public class EnemySpawn
    {
        public EnemyData EnemyData;
        public int count = 1;
        public int level = 1;
    }

    [System.Serializable]
    public class ItemRarityWeight
    {
        public ItemRarity rarity;
        public float weight = 1.0f; // 权重，数值越大越容易掉落
    }

    public enum StageType
    {
        Normal,     // 普通关卡
        Boss        // Boss 关卡
    }
}
