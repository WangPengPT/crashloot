using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 英雄实例 - 传统RPG属性系统
    /// </summary>
    public class Hero : MonoBehaviour
    {
        [Header("英雄数据")]
        public HeroData heroData;
        
        [Header("当前状态")]
        public int currentLevel = 1;
        public int currentHealth;
        public int currentMana;
        public int currentExp = 0;
        public int expToNextLevel = 100;
        
        [Header("基础属性")]
        public HeroAttributes baseAttributes;
        
        [Header("装备加成")]
        public EquipmentBonus equipmentBonus;
        
        [Header("最终属性")]
        public HeroAttributes finalAttributes;
        public CombatStats combatStats;

        private void Start()
        {
            Initialize();
        }

        /// <summary>
        /// 初始化英雄
        /// </summary>
        public void Initialize()
        {
            if (heroData == null)
            {
                Debug.LogError("英雄数据为空！");
                return;
            }

            // 获取基础属性
            baseAttributes = heroData.GetAttributesAtLevel(currentLevel);
            
            // 计算最终属性
            RecalculateStats();
            
            // 设置当前生命和法力
            currentHealth = combatStats.maxHealth;
            currentMana = combatStats.maxMana;
            
            Debug.Log($"英雄 {heroData.heroName} 初始化完成");
            Debug.Log($"力量:{finalAttributes.strength} 敏捷:{finalAttributes.dexterity} 智力:{finalAttributes.intelligence}");
            Debug.Log($"生命:{combatStats.maxHealth} 物攻:{combatStats.physicalAttack} 战斗力:{GetPower()}");
        }

        /// <summary>
        /// 重新计算所有属性
        /// </summary>
        public void RecalculateStats()
        {
            // 最终属性 = 基础属性 + 装备加成
            finalAttributes = new HeroAttributes
            {
                strength = baseAttributes.strength + equipmentBonus.strength,
                dexterity = baseAttributes.dexterity + equipmentBonus.dexterity,
                intelligence = baseAttributes.intelligence + equipmentBonus.intelligence,
                vitality = baseAttributes.vitality + equipmentBonus.vitality,
                spirit = baseAttributes.spirit + equipmentBonus.spirit,
                luck = baseAttributes.luck + equipmentBonus.luck
            };

            // 计算战斗属性
            CombatStats = heroData.CalculateCombatStats(finalAttributes, EquipmentBonus);
            
            // 调整当前生命和法力（不超过最大值）
            currentHealth = Mathf.Min(currentHealth, combatStats.maxHealth);
            currentMana = Mathf.Min(currentMana, combatStats.maxMana);
        }

        /// <summary>
        /// 升级
        /// </summary>
        public void LevelUp()
        {
            currentLevel++;
            
            // 更新基础属性
            baseAttributes = heroData.GetAttributesAtLevel(currentLevel);
            
            // 重新计算
            RecalculateStats();
            
            // 恢复生命和法力
            currentHealth = combatStats.maxHealth;
            currentMana = combatStats.maxMana;
            
            // 更新经验值
            expToNextLevel = CalculateExpForNextLevel();
            
            Debug.Log($"{heroData.heroName} 升级到 {currentLevel} 级！战斗力: {GetPower()}");
        }

        /// <summary>
        /// 获得经验
        /// </summary>
        public void GainExp(int exp)
        {
            currentExp += exp;
            
            while (currentExp >= expToNextLevel)
            {
                currentExp -= expToNextLevel;
                LevelUp();
            }
        }

        /// <summary>
        /// 计算下一级所需经验
        /// </summary>
        private int CalculateExpForNextLevel()
        {
            return (int)(100 * Mathf.Pow(currentLevel, 1.5f));
        }

        /// <summary>
        /// 更新装备加成
        /// </summary>
        public void UpdateEquipmentBonus(EquipmentBonus bonus)
        {
            equipmentBonus = bonus;
            RecalculateStats();
        }

        /// <summary>
        /// 受到物理伤害
        /// </summary>
        public int TakePhysicalDamage(int damage)
        {
            // 闪避检测
            if (Random.value < combatStats.dodgeRate)
            {
                Debug.Log($"{heroData.heroName} 闪避了攻击！");
                return 0;
            }

            // 计算减伤
            float reduction = combatStats.GetPhysicalDamageReduction();
            int actualDamage = Mathf.Max(1, (int)(damage * (1 - reduction)));
            
            currentHealth -= actualDamage;
            currentHealth = Mathf.Max(0, currentHealth);
            
            Debug.Log($"{heroData.heroName} 受到 {actualDamage} 点物理伤害 (减伤{reduction:P0})，剩余生命: {currentHealth}/{combatStats.maxHealth}");
            
            return actualDamage;
        }

        /// <summary>
        /// 受到魔法伤害
        /// </summary>
        public int TakeMagicalDamage(int damage)
        {
            // 闪避检测
            if (Random.value < combatStats.dodgeRate)
            {
                Debug.Log($"{heroData.heroName} 闪避了攻击！");
                return 0;
            }

            // 计算减伤
            float reduction = combatStats.GetMagicalDamageReduction();
            int actualDamage = Mathf.Max(1, (int)(damage * (1 - reduction)));
            
            currentHealth -= actualDamage;
            currentHealth = Mathf.Max(0, currentHealth);
            
            Debug.Log($"{heroData.heroName} 受到 {actualDamage} 点魔法伤害 (减伤{reduction:P0})，剩余生命: {currentHealth}/{combatStats.maxHealth}");
            
            return actualDamage;
        }

        /// <summary>
        /// 治疗
        /// </summary>
        public void Heal(int amount)
        {
            int oldHealth = currentHealth;
            currentHealth = Mathf.Min(currentHealth + amount, combatStats.maxHealth);
            int actualHeal = currentHealth - oldHealth;
            
            Debug.Log($"{heroData.heroName} 恢复了 {actualHeal} 点生命");
        }

        /// <summary>
        /// 恢复法力
        /// </summary>
        public void RestoreMana(int amount)
        {
            int oldMana = currentMana;
            currentMana = Mathf.Min(currentMana + amount, combatStats.maxMana);
            int actualRestore = currentMana - oldMana;
            
            Debug.Log($"{heroData.heroName} 恢复了 {actualRestore} 点法力");
        }

        /// <summary>
        /// 消耗法力
        /// </summary>
        public bool ConsumeMana(int amount)
        {
            if (currentMana >= amount)
            {
                currentMana -= amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 是否存活
        /// </summary>
        public bool IsAlive()
        {
            return currentHealth > 0;
        }

        /// <summary>
        /// 获取战斗力
        /// </summary>
        public int GetPower()
        {
            return combatStats.CalculatePower();
        }

        /// <summary>
        /// 获取生命值百分比
        /// </summary>
        public float GetHealthPercent()
        {
            return (float)currentHealth / combatStats.maxHealth;
        }

        /// <summary>
        /// 获取法力值百分比
        /// </summary>
        public float GetManaPercent()
        {
            return (float)currentMana / combatStats.maxMana;
        }

        /// <summary>
        /// 获取经验值百分比
        /// </summary>
        public float GetExpPercent()
        {
            return (float)currentExp / expToNextLevel;
        }

        /// <summary>
        /// 每秒恢复
        /// </summary>
        private void Update()
        {
            if (!IsAlive()) return;

            // 生命恢复
            if (currentHealth < combatStats.maxHealth)
            {
                currentHealth = Mathf.Min(currentHealth + (int)(combatStats.healthRegen * Time.deltaTime), combatStats.maxHealth);
            }

            // 法力恢复
            if (currentMana < combatStats.maxMana)
            {
                currentMana = Mathf.Min(currentMana + (int)(combatStats.manaRegen * Time.deltaTime), combatStats.maxMana);
            }
        }
    }
}
