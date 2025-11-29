using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Megaloot
{
    /// <summary>
    /// 掉落系统 - 处理战利品生成
    /// </summary>
    public class LootSystem : MonoBehaviour
    {
        private static LootSystem instance;
        public static LootSystem Instance => instance;

        private List<ItemData> allItems = new List<ItemData>();

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;

            LoadAllItems();
        }

        private void LoadAllItems()
        {
            allItems.Clear();
            ItemData[] items = Resources.LoadAll<ItemData>("ScriptableObjects/Items");
            allItems.AddRange(items);

            if (allItems.Count == 0)
            {
                Debug.LogWarning("没有找到装备数据！");
            }
        }

        /// <summary>
        /// 生成金币奖励
        /// </summary>
        public int GenerateGold(int min, int max)
        {
            return Random.Range(min, max + 1);
        }

        /// <summary>
        /// 生成装备掉落
        /// </summary>
        public List<ItemData> GenerateItemDrops(int count, ItemRarityWeight[] rarityWeights)
        {
            List<ItemData> drops = new List<ItemData>();

            if (allItems.Count == 0)
            {
                LoadAllItems();
            }

            for (int i = 0; i < count; i++)
            {
                ItemRarity targetRarity = SelectRarityByWeight(rarityWeights);
                ItemData item = GetRandomItemByRarity(targetRarity);
                
                if (item != null)
                {
                    drops.Add(item);
                }
            }

            return drops;
        }

        /// <summary>
        /// 根据权重选择稀有度
        /// </summary>
        private ItemRarity SelectRarityByWeight(ItemRarityWeight[] weights)
        {
            if (weights == null || weights.Length == 0)
            {
                // 默认权重
                return GetDefaultRarity();
            }

            float totalWeight = weights.Sum(w => w.weight);
            float randomValue = Random.Range(0f, totalWeight);
            float currentWeight = 0f;

            foreach (var weight in weights)
            {
                currentWeight += weight.weight;
                if (randomValue <= currentWeight)
                {
                    return weight.rarity;
                }
            }

            return weights[0].rarity;
        }

        /// <summary>
        /// 获取指定稀有度的随机装备
        /// </summary>
        private ItemData GetRandomItemByRarity(ItemRarity rarity)
        {
            var itemsOfRarity = allItems.Where(item => item.rarity == rarity).ToList();

            if (itemsOfRarity.Count == 0)
            {
                // 如果没有该稀有度的装备，返回任意装备
                return allItems.Count > 0 ? allItems[Random.Range(0, allItems.Count)] : null;
            }

            return itemsOfRarity[Random.Range(0, itemsOfRarity.Count)];
        }

        /// <summary>
        /// 默认稀有度分布
        /// </summary>
        private ItemRarity GetDefaultRarity()
        {
            float rand = Random.value;

            if (rand < 0.5f) return ItemRarity.Common;      // 50%
            if (rand < 0.75f) return ItemRarity.Uncommon;   // 25%
            if (rand < 0.9f) return ItemRarity.Rare;        // 15%
            if (rand < 0.97f) return ItemRarity.Epic;       // 7%
            return ItemRarity.Legendary;                     // 3%
        }

        /// <summary>
        /// 生成敌人掉落
        /// </summary>
        public LootResult GenerateEnemyLoot(EnemyData enemyData)
        {
            LootResult result = new LootResult();

            // 生成金币
            result.gold = GenerateGold(enemyData.goldMin, enemyData.goldMax);

            // 判断是否掉落装备
            if (Random.value < enemyData.itemDropChance)
            {
                // 根据敌人类型决定稀有度
                ItemRarityWeight[] weights = GetRarityWeightsByEnemyType(enemyData.enemyType);
                result.items = GenerateItemDrops(1, weights);
            }

            return result;
        }

        private ItemRarityWeight[] GetRarityWeightsByEnemyType(EnemyType enemyType)
        {
            switch (enemyType)
            {
                case EnemyType.Normal:
                    return new ItemRarityWeight[]
                    {
                        new ItemRarityWeight { rarity = ItemRarity.Common, weight = 60 },
                        new ItemRarityWeight { rarity = ItemRarity.Uncommon, weight = 30 },
                        new ItemRarityWeight { rarity = ItemRarity.Rare, weight = 10 }
                    };

                case EnemyType.Elite:
                    return new ItemRarityWeight[]
                    {
                        new ItemRarityWeight { rarity = ItemRarity.Uncommon, weight = 40 },
                        new ItemRarityWeight { rarity = ItemRarity.Rare, weight = 40 },
                        new ItemRarityWeight { rarity = ItemRarity.Epic, weight = 20 }
                    };

                case EnemyType.Boss:
                    return new ItemRarityWeight[]
                    {
                        new ItemRarityWeight { rarity = ItemRarity.Rare, weight = 30 },
                        new ItemRarityWeight { rarity = ItemRarity.Epic, weight = 50 },
                        new ItemRarityWeight { rarity = ItemRarity.Legendary, weight = 20 }
                    };

                default:
                    return null;
            }
        }
    }

    [System.Serializable]
    public class LootResult
    {
        public int gold;
        public List<ItemData> items = new List<ItemData>();
    }
}
