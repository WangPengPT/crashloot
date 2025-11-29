using UnityEngine;
using UnityEngine.UI;


namespace Megaloot
{
    /// <summary>
    /// 英雄 UI 显示 - 传统RPG属性系统
    /// </summary>
    public class HeroUI : MonoBehaviour
    {
        [Header("基础信息")]
        public Image avatarImage;
        public Text nameText;
        public Text levelText;
        public Text classText;

        [Header("生命和法力")]
        public Text healthText;
        public Text manaText;
        public Image healthBar;
        public Image manaBar;
        public Image expBar;

        [Header("6大基础属性")]
        public Text strengthText;
        public Text dexterityText;
        public Text intelligenceText;
        public Text vitalityText;
        public Text spiritText;
        public Text luckText;

        [Header("战斗属性")]
        public Text physicalAttackText;
        public Text magicalAttackText;
        public Text physicalDefenseText;
        public Text magicalDefenseText;
        public Text attackSpeedText;
        public Text criticalRateText;
        public Text criticalDamageText;
        public Text dodgeRateText;

        [Header("其他")]
        public Text powerText;
        public Text healthRegenText;
        public Text manaRegenText;

        private Hero currentHero;

        /// <summary>
        /// 设置显示的英雄
        /// </summary>
        public void SetHero(Hero hero)
        {
            currentHero = hero;
            UpdateDisplay();
        }

        /// <summary>
        /// 更新显示
        /// </summary>
        public void UpdateDisplay()
        {
            if (currentHero == null || currentHero.heroData == null)
                return;

            // 基础信息
            if (avatarImage != null && currentHero.heroData.avatar != null)
            {
                avatarImage.sprite = currentHero.heroData.avatar;
                avatarImage.color = Color.white;
            }
            else if (avatarImage != null)
            {
                avatarImage.color = currentHero.heroData.themeColor;
            }

            if (nameText != null)
                nameText.text = currentHero.heroData.heroName;

            if (levelText != null)
                levelText.text = $"Lv.{currentHero.currentLevel}";

            if (classText != null)
                classText.text = GetClassText(currentHero.heroData.HeroClass);

            // 生命和法力
            if (healthText != null)
                healthText.text = $"{currentHero.currentHealth}/{currentHero.CombatStats.maxHealth}";

            if (manaText != null)
                manaText.text = $"{currentHero.currentMana}/{currentHero.CombatStats.maxMana}";

            if (healthBar != null)
                healthBar.fillAmount = currentHero.GetHealthPercent();

            if (manaBar != null)
                manaBar.fillAmount = currentHero.GetManaPercent();

            if (expBar != null)
                expBar.fillAmount = currentHero.GetExpPercent();

            // 6大基础属性
            var attrs = currentHero.finalAttributes;
            var baseAttrs = currentHero.baseAttributes;
            var bonus = currentHero.EquipmentBonus;

            if (strengthText != null)
                strengthText.text = FormatAttribute("力量", attrs.strength, baseAttrs.strength, bonus.strength);

            if (dexterityText != null)
                dexterityText.text = FormatAttribute("敏捷", attrs.dexterity, baseAttrs.dexterity, bonus.dexterity);

            if (intelligenceText != null)
                intelligenceText.text = FormatAttribute("智力", attrs.intelligence, baseAttrs.intelligence, bonus.intelligence);

            if (vitalityText != null)
                vitalityText.text = FormatAttribute("体质", attrs.vitality, baseAttrs.vitality, bonus.vitality);

            if (spiritText != null)
                spiritText.text = FormatAttribute("精神", attrs.spirit, baseAttrs.spirit, bonus.spirit);

            if (luckText != null)
                luckText.text = FormatAttribute("幸运", attrs.luck, baseAttrs.luck, bonus.luck);

            // 战斗属性
            var stats = currentHero.CombatStats;

            if (physicalAttackText != null)
                physicalAttackText.text = $"⚔️ {stats.physicalAttack}";

            if (magicalAttackText != null)
                magicalAttackText.text = $"✨ {stats.magicalAttack}";

            if (physicalDefenseText != null)
            {
                float reduction = stats.GetPhysicalDamageReduction();
                physicalDefenseText.text = $"🛡️ {stats.physicalDefense} ({reduction:P0})";
            }

            if (magicalDefenseText != null)
            {
                float reduction = stats.GetMagicalDamageReduction();
                magicalDefenseText.text = $"🔮 {stats.magicalDefense} ({reduction:P0})";
            }

            if (attackSpeedText != null)
                attackSpeedText.text = $"⚡ {stats.attackSpeed:F2}";

            if (criticalRateText != null)
                criticalRateText.text = $"💥 {stats.criticalRate:P1}";

            if (criticalDamageText != null)
                criticalDamageText.text = $"💢 {stats.criticalDamage:P0}";

            if (dodgeRateText != null)
                dodgeRateText.text = $"💨 {stats.dodgeRate:P1}";

            // 其他
            if (powerText != null)
                powerText.text = $"💪 {currentHero.GetPower()}";

            if (healthRegenText != null)
                healthRegenText.text = $"❤️ +{stats.healthRegen:F1}/s";

            if (manaRegenText != null)
                manaRegenText.text = $"💙 +{stats.manaRegen:F1}/s";
        }

        /// <summary>
        /// 格式化属性显示
        /// </summary>
        private string FormatAttribute(string name, int total, int baseValue, int bonus)
        {
            if (bonus > 0)
                return $"{name}: {total} ({baseValue}+{bonus})";
            else
                return $"{name}: {total}";
        }

        /// <summary>
        /// 获取职业文本
        /// </summary>
        private string GetClassText(HeroClass HeroClass)
        {
            switch (HeroClass)
            {
                case HeroClass.Warrior: return "战士";
                case HeroClass.Mage: return "法师";
                case HeroClass.Ranger: return "游侠";
                default: return "未知";
            }
        }

        private void Update()
        {
            // 实时更新显示
            if (currentHero != null)
            {
                UpdateDisplay();
            }
        }
    }
}
