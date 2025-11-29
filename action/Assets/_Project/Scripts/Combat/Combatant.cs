using UnityEngine;
using System.Collections.Generic;

namespace Megaloot
{
    /// <summary>
    /// 战斗单位基类
    /// </summary>
    public abstract class Combatant : MonoBehaviour
    {
        [Header("基础属性")]
        [SerializeField] protected int maxHealth = 100;
        [SerializeField] protected int currentHealth;
        [SerializeField] protected int attack = 10;
        [SerializeField] protected int defense = 5;
        [SerializeField] protected float attackSpeed = 1f;

        protected float attackCooldown = 0f;
        protected List<ActiveSkill> activeSkills = new List<ActiveSkill>();

        public System.Action<int, int> OnHealthChanged; // current, max
        public System.Action OnDeath;

        protected virtual void Awake()
        {
            currentHealth = maxHealth;
        }

        protected virtual void Update()
        {
            if (attackCooldown > 0)
            {
                attackCooldown -= Time.deltaTime;
            }

            UpdateSkillCooldowns();
        }

        public virtual void OnCombatStart()
        {
            currentHealth = maxHealth;
            attackCooldown = 0f;
            
            foreach (var skill in activeSkills)
            {
                skill.currentCooldown = 0f;
            }
        }

        public abstract void ProcessTurn(params object[] targets);

        public virtual void TakeDamage(int damage)
        {
            int actualDamage = Mathf.Max(1, damage - defense);
            currentHealth -= actualDamage;
            currentHealth = Mathf.Max(0, currentHealth);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            // 记录战斗日志
            var CombatUI = FindObjectOfType<CombatUI>();
            if (CombatUI != null)
            {
                string name = gameObject.name;
                CombatUI.AddCombatLog($"{name} 受到 {actualDamage} 点伤害 (剩余 {currentHealth}/{maxHealth})");
            }

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public virtual void Heal(int amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        protected virtual void Die()
        {
            OnDeath?.Invoke();
        }

        public bool IsAlive() => currentHealth > 0;

        protected void UpdateSkillCooldowns()
        {
            foreach (var skill in activeSkills)
            {
                if (skill.currentCooldown > 0)
                {
                    skill.currentCooldown -= Time.deltaTime;
                }
            }
        }

        protected bool CanAttack() => attackCooldown <= 0f;

        protected void ResetAttackCooldown()
        {
            attackCooldown = 1f / attackSpeed;
        }

        // Getters
        public int GetCurrentHealth() => currentHealth;
        public int GetMaxHealth() => maxHealth;
        public int GetAttack() => attack;
        public int GetDefense() => defense;

        // Setters for equipment bonuses
        public void ModifyAttack(int amount) => attack += amount;
        public void ModifyDefense(int amount) => defense += amount;
        public void ModifyMaxHealth(int amount)
        {
            maxHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }
    }

    [System.Serializable]
    public class ActiveSkill
    {
        public string skillName;
        public float cooldown;
        public float currentCooldown;
        public System.Action<Combatant, object[]> skillAction;

        public bool IsReady() => currentCooldown <= 0f;

        public void Use(Combatant caster, params object[] targets)
        {
            if (!IsReady()) return;

            skillAction?.Invoke(caster, targets);
            currentCooldown = cooldown;
        }
    }
}
