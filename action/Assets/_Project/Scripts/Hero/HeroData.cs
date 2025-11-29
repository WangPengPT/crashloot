using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 英雄数据 - 传统RPG属性系统
    /// </summary>
    [CreateAssetMenu(fileName = "Hero_", menuName = "Megaloot/Hero Data", order = 1)]
    public class HeroData : ScriptableObject
    {
        [Header("基础信息")]
        public string heroID;
        public string heroName;
        [TextArea(3, 5)]
        public string description;
        public Sprite avatar;
        public Color themeColor = Color.cyan;

        [Header("6大基础属性")]
        public int baseStrength = 10;      // 力量 - 物理攻击、生命
        public int baseDexterity = 10;     // 敏捷 - 攻速、闪避、暴击
        public int baseIntelligence = 10;  // 智力 - 魔法攻击、法力
        public int baseVitality = 10;      // 体质 - 生命、生命恢复
        public int baseSpirit = 10;        // 精神 - 法力、法力恢复
        public int baseLuck = 10;          // 幸运 - 掉落、暴击伤害

        [Header("每级属性成长")]
        public int strengthPerLevel = 2;
        public int dexterityPerLevel = 1;
        public int intelligencePerLevel = 1;
        public int vitalityPerLevel = 2;
        public int spiritPerLevel = 1;
        public int luckPerLevel = 1;

        [Header("基础战斗属性")]
        public int baseHealth = 100;
        public int baseMana = 100;
        public int basePhysicalAttack = 10;
        public int baseMagicalAttack = 10;
        public int basePhysicalDefense = 10;
        public int baseMagicalDefense = 10;
        public float baseAttackSpeed = 1.0f;
        public float baseCriticalRate = 0.05f;
        public float baseCriticalDamage = 1.5f;

        [Header("职业特性")]
        public HeroClass HeroClass;
        public string[] startingItems;

        /// <summary>
        /// 计算指定等级的属性
        /// </summary>
        public HeroAttributes GetAttributesAtLevel(int level)
        {
            return new HeroAttributes
            {
                // 基础属性
                strength = baseStrength + (level - 1) * strengthPerLevel,
                dexterity = baseDexterity + (level - 1) * dexterityPerLevel,
                intelligence = baseIntelligence + (level - 1) * intelligencePerLevel,
                vitality = baseVitality + (level - 1) * vitalityPerLevel,
                spirit = baseSpirit + (level - 1) * spiritPerLevel,
                luck = baseLuck + (level - 1) * luckPerLevel
            };
        }

        /// <summary>
        /// 计算战斗属性
        /// </summary>
        public CombatStats CalculateCombatStats(HeroAttributes attributes, EquipmentBonus equipBonus)
        {
            CombatStats stats = new CombatStats();

            // 生命值 = 基础 + 体质×10 + 力量×2 + 装备
            stats.maxHealth = baseHealth + attributes.vitality * 10 + attributes.strength * 2 + equipBonus.health;

            // 法力值 = 基础 + 精神×10 + 智力×5 + 装备
            stats.maxMana = baseMana + attributes.spirit * 10 + attributes.intelligence * 5 + equipBonus.mana;

            // 物理攻击 = 基础 + 力量 + 装备
            stats.physicalAttack = basePhysicalAttack + attributes.strength + equipBonus.physicalAttack;

            // 魔法攻击 = 基础 + 智力 + 装备
            stats.magicalAttack = baseMagicalAttack + attributes.intelligence + equipBonus.magicalAttack;

            // 物理防御 = 基础 + 装备
            stats.physicalDefense = basePhysicalDefense + equipBonus.physicalDefense;

            // 魔法防御 = 基础 + 装备
            stats.magicalDefense = baseMagicalDefense + equipBonus.magicalDefense;

            // 攻击速度 = 基础 × (1 + 敏捷×0.005 + 装备加成)
            stats.attackSpeed = baseAttackSpeed * (1 + attributes.dexterity * 0.005f + equipBonus.attackSpeedPercent);

            // 暴击率 = 基础 + 敏捷×0.003 + 装备
            stats.criticalRate = baseCriticalRate + attributes.dexterity * 0.003f + equipBonus.criticalRate;

            // 暴击伤害 = 基础 + 幸运×0.01 + 装备
            stats.criticalDamage = baseCriticalDamage + attributes.luck * 0.01f + equipBonus.criticalDamage;

            // 闪避率 = 敏捷×0.002 + 装备
            stats.dodgeRate = attributes.dexterity * 0.002f + equipBonus.dodgeRate;

            // 生命恢复 = 体质×0.5 + 装备
            stats.healthRegen = attributes.vitality * 0.5f + equipBonus.healthRegen;

            // 法力恢复 = 精神×1 + 装备
            stats.manaRegen = attributes.spirit * 1.0f + equipBonus.manaRegen;

            return stats;
        }
    }

    /// <summary>
    /// 职业
    /// </summary>
    public enum HeroClass
    {
        Warrior,    // 战士 - 力量、体质
        Mage,       // 法师 - 智力、精神
        Ranger      // 游侠 - 敏捷、幸运
    }

    /// <summary>
    /// 6大基础属性
    /// </summary>
    [System.Serializable]
    public struct HeroAttributes
    {
        public int strength;      // 力量
        public int dexterity;     // 敏捷
        public int intelligence;  // 智力
        public int vitality;      // 体质
        public int spirit;        // 精神
        public int luck;          // 幸运
    }

    /// <summary>
    /// 战斗属性
    /// </summary>
    [System.Serializable]
    public struct CombatStats
    {
        public int maxHealth;
        public int maxMana;
        public int physicalAttack;
        public int magicalAttack;
        public int physicalDefense;
        public int magicalDefense;
        public float attackSpeed;
        public float criticalRate;
        public float criticalDamage;
        public float dodgeRate;
        public float healthRegen;
        public float manaRegen;

        /// <summary>
        /// 计算战斗力
        /// </summary>
        public int CalculatePower()
        {
            return (int)(
                maxHealth * 0.5f +
                physicalAttack * 10f +
                magicalAttack * 10f +
                physicalDefense * 5f +
                magicalDefense * 5f +
                attackSpeed * 100f +
                criticalRate * 5000f +
                criticalDamage * 200f +
                dodgeRate * 5000f
            );
        }

        /// <summary>
        /// 计算物理伤害减免
        /// </summary>
        public float GetPhysicalDamageReduction()
        {
            return physicalDefense / (physicalDefense + 100f);
        }

        /// <summary>
        /// 计算魔法伤害减免
        /// </summary>
        public float GetMagicalDamageReduction()
        {
            return magicalDefense / (magicalDefense + 100f);
        }
    }

    /// <summary>
    /// 装备加成
    /// </summary>
    [System.Serializable]
    public struct EquipmentBonus
    {
        // 基础属性加成
        public int strength;
        public int dexterity;
        public int intelligence;
        public int vitality;
        public int spirit;
        public int luck;

        // 战斗属性加成
        public int health;
        public int mana;
        public int physicalAttack;
        public int magicalAttack;
        public int physicalDefense;
        public int magicalDefense;
        public float attackSpeedPercent;
        public float criticalRate;
        public float criticalDamage;
        public float dodgeRate;
        public float healthRegen;
        public float manaRegen;
    }
}
