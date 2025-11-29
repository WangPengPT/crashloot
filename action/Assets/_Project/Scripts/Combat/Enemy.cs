using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Megaloot
{
    /// <summary>
    /// 2D 敌人实例 - 可点击选中
    /// </summary>
    public class Enemy : MonoBehaviour, IPointerClickHandler
    {
        [Header("敌人数据")]
        public EnemyData enemyData;
        
        [Header("当前状态")]
        public int currentHealth;
        public int maxHealth;
        public int attack;
        public int defense;
        
        [Header("UI 引用")]
        public Image enemySprite;
        public Image selectionIndicator;
        public Slider healthBar;
        public Text healthText;
        public Text attackText;
        public GameObject healthBarPanel;
        
        [Header("选中状态")]
        public bool isSelected = false;
        
        public System.Action<Enemy> OnClicked;
        public System.Action<Enemy> OnDeath;

        private void Start()
        {
            if (enemyData != null)
            {
                Initialize(enemyData);
            }
        }

        /// <summary>
        /// 初始化敌人
        /// </summary>
        public void Initialize(EnemyData data)
        {
            enemyData = data;
            maxHealth = data.baseHealth;
            currentHealth = maxHealth;
            attack = data.baseAttack;
            defense = data.baseDefense;
            
            UpdateDisplay();
        }

        /// <summary>
        /// 更新显示
        /// </summary>
        public void UpdateDisplay()
        {
            if (enemySprite != null && enemyData != null && enemyData.icon != null)
            {
                enemySprite.sprite = enemyData.icon;
            }
            
            if (healthBar != null)
            {
                healthBar.maxValue = maxHealth;
                healthBar.value = currentHealth;
            }
            
            if (healthText != null)
            {
                healthText.text = $"{currentHealth}/{maxHealth}";
            }
            
            if (attackText != null)
            {
                attackText.text = $"ATK: {attack}";
            }
            
            UpdateSelectionIndicator();
        }

        /// <summary>
        /// 更新选中指示器
        /// </summary>
        public void UpdateSelectionIndicator()
        {
            if (selectionIndicator != null)
            {
                selectionIndicator.gameObject.SetActive(isSelected);
            }
        }

        /// <summary>
        /// 设置选中状态
        /// </summary>
        public void SetSelected(bool selected)
        {
            isSelected = selected;
            UpdateSelectionIndicator();
        }

        /// <summary>
        /// 受到伤害
        /// </summary>
        public void TakeDamage(int damage)
        {
            int actualDamage = Mathf.Max(1, damage - defense);
            currentHealth -= actualDamage;
            currentHealth = Mathf.Max(0, currentHealth);
            
            UpdateDisplay();
            
            // 播放受击动画
            PlayHitAnimation();
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// 死亡
        /// </summary>
        private void Die()
        {
            OnDeath?.Invoke(this);
            
            // 播放死亡动画
            PlayDeathAnimation();
            
            // 延迟销毁
            Destroy(gameObject, 0.5f);
        }

        /// <summary>
        /// 播放受击动画
        /// </summary>
        private void PlayHitAnimation()
        {
            // 简单的闪烁效果
            if (enemySprite != null)
            {
                StartCoroutine(FlashRed());
            }
        }

        /// <summary>
        /// 播放死亡动画
        /// </summary>
        private void PlayDeathAnimation()
        {
            // 简单的淡出效果
            if (enemySprite != null)
            {
                StartCoroutine(FadeOut());
            }
        }

        private System.Collections.IEnumerator FlashRed()
        {
            Color original = enemySprite.color;
            enemySprite.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            enemySprite.color = original;
        }

        private System.Collections.IEnumerator FadeOut()
        {
            float duration = 0.5f;
            float elapsed = 0f;
            Color original = enemySprite.color;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = 1f - (elapsed / duration);
                enemySprite.color = new Color(original.r, original.g, original.b, alpha);
                yield return null;
            }
        }

        /// <summary>
        /// 点击事件
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (currentHealth > 0)
            {
                OnClicked?.Invoke(this);
            }
        }

        /// <summary>
        /// 是否存活
        /// </summary>
        public bool IsAlive()
        {
            return currentHealth > 0;
        }
    }
}
