using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 技能数据
    /// </summary>
    [CreateAssetMenu(fileName = "New Skill", menuName = "Megaloot/Skill Data")]
    public class SkillData : ScriptableObject
    {
        [Header("基础信息")]
        public string skillName = "新技能";
        public string description = "技能描述";
        public Sprite icon;

        [Header("技能类型")]
        public SkillType skillType;
        public SkillTrigger triggerType;

        [Header("技能参数")]
        public float cooldown = 1f;
        public float damage = 10f;
        public float duration = 0f;
        public int targetCount = 1;

        [Header("特效")]
        public GameObject effectPrefab;
        public AudioClip soundEffect;
    }

    public enum SkillType
    {
        Attack,         // 攻击技能
        Heal,           // 治疗技能
        Buff,           // 增益技能
        Debuff,         // 减益技能
        Summon,         // 召唤技能
        Passive         // 被动技能
    }

    public enum SkillTrigger
    {
        OnCooldown,     // 冷却完成时触发
        OnHit,          // 命中时触发
        OnKill,         // 击杀时触发
        OnDamaged,      // 受伤时触发
        OnCombatStart,  // 战斗开始时触发
        Passive         // 被动效果
    }
}
