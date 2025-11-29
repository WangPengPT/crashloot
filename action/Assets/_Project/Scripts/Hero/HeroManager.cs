using UnityEngine;
using System.Collections.Generic;


namespace Megaloot
{
    /// <summary>
    /// 英雄管理器 - 管理所有英雄和当前选择的英雄
    /// </summary>
    public class HeroManager : MonoBehaviour
    {
        public static HeroManager Instance { get; private set; }

        [Header("英雄数据")]
        public List<HeroData> availableHeroes = new List<HeroData>();
        
        [Header("当前英雄")]
        public Hero currentHero;
        
        [Header("UI")]
        public HeroUI HeroUI;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // 如果没有当前英雄，选择第一个
            if (currentHero == null && availableHeroes.Count > 0)
            {
                SelectHero(0);
            }
        }

        /// <summary>
        /// 选择英雄
        /// </summary>
        public void SelectHero(int index)
        {
            if (index < 0 || index >= availableHeroes.Count)
            {
                Debug.LogError($"无效的英雄索引: {index}");
                return;
            }

            // 销毁旧英雄
            if (currentHero != null)
            {
                Destroy(currentHero.gameObject);
            }

            // 创建新英雄
            GameObject heroGO = new GameObject($"Hero_{availableHeroes[index].heroName}");
            heroGO.transform.SetParent(transform);
            
            currentHero = heroGO.AddComponent<Hero>();
            currentHero.heroData = availableHeroes[index];
            currentHero.Initialize();

            // 更新 UI
            if (HeroUI != null)
            {
                HeroUI.SetHero(currentHero);
            }

            Debug.Log($"选择英雄: {currentHero.heroData.heroName}");
        }

        /// <summary>
        /// 通过 ID 选择英雄
        /// </summary>
        public void SelectHeroByID(string heroID)
        {
            int index = availableHeroes.FindIndex(h => h.heroID == heroID);
            if (index >= 0)
            {
                SelectHero(index);
            }
            else
            {
                Debug.LogError($"找不到英雄 ID: {heroID}");
            }
        }

        /// <summary>
        /// 获取当前英雄
        /// </summary>
        public Hero GetCurrentHero()
        {
            return currentHero;
        }

        /// <summary>
        /// 更新装备加成
        /// </summary>
        public void UpdateEquipmentBonus(EquipmentBonus bonus)
        {
            if (currentHero != null)
            {
                currentHero.UpdateEquipmentBonus(bonus);
            }
        }
    }
}
