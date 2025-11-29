using UnityEngine;
using System.Collections.Generic;


namespace Megaloot
{
    /// <summary>
    /// 玩家战斗单位 - 基于装备的战斗
    /// </summary>
    public class PlayerCombatant : Combatant
    {
        [Header("装备系统")]
        [SerializeField] private InventoryGrid inventoryGrid;

        private List<InventoryItem> equippedItems = new List<InventoryItem>();

        public override void OnCombatStart()
        {
            base.OnCombatStart();
            LoadEquipmentStats();
        }

        /// <summary>
        /// 从背包加载装备属性
        /// </summary>
        private void LoadEquipmentStats()
        {
            if (inventoryGrid == null) return;

            // 重置基础属性
            attack = 10;
            defense = 5;
            maxHealth = 100;
            attackSpeed = 1f;

            equippedItems = InventoryGrid.GetAllItems();
            activeSkills.Clear();

            // 累加装备属性
            foreach (var item in equippedItems)
            {
                ItemData data = item.itemData;
                
                attack += data.attack;
                defense += data.defense;
                maxHealth += data.health;
                attackSpeed = Mathf.Max(0.1f, attackSpeed * data.attackSpeed);

                // 加载装备技能
                if (data.skills != null)
                {
                    foreach (var SkillData in data.skills)
                    {
                        AddSkillFromData(SkillData);
                    }
                }
            }

            currentHealth = maxHealth;
        }

        private void AddSkillFromData(SkillData skillData)
        {
            ActiveSkill skill = new ActiveSkill
            {
                skillName = skillData.skillName,
                cooldown = skillData.cooldown,
                currentCooldown = 0f,
                skillAction = (caster, targets) => ExecuteSkill(skillData, targets)
            };

            activeSkills.Add(skill);
        }

        private void ExecuteSkill(SkillData skillData, object[] targets)
        {
            switch (skillData.skillType)
            {
                case SkillType.Attack:
                    if (targets.Length > 0 && targets[0] is List<EnemyCombatant> enemies)
                    {
                        int targetCount = Mathf.Min(skillData.targetCount, enemies.Count);
                        for (int i = 0; i < targetCount; i++)
                        {
                            if (enemies[i].IsAlive())
                            {
                                enemies[i].TakeDamage((int)skillData.damage);
                            }
                        }
                    }
                    break;

                case SkillType.Heal:
                    Heal((int)skillData.damage);
                    break;
            }
        }

        public override void ProcessTurn(params object[] targets)
        {
            if (targets.Length == 0) return;

            List<EnemyCombatant> enemies = targets[0] as List<EnemyCombatant>;
            if (enemies == null || enemies.Count == 0) return;

            // 触发技能
            foreach (var skill in activeSkills)
            {
                if (skill.IsReady())
                {
                    skill.Use(this, enemies);
                }
            }

            // 基础攻击
            if (CanAttack() && enemies.Count > 0)
            {
                EnemyCombatant target = enemies[0];
                if (target.IsAlive())
                {
                    target.TakeDamage(attack);
                    ResetAttackCooldown();
                }
            }
        }

        public void SetInventoryGrid(InventoryGrid grid)
        {
            InventoryGrid = grid;
        }
    }
}
