using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Megaloot
{
    /// <summary>
    /// 商店 UI - 回合结束后购买装备
    /// </summary>
    public class ShopUI : MonoBehaviour
    {
        [Header("UI 引用")]
        public GameObject shopPanel;
        public Transform itemsContainer;
        public GameObject shopItemPrefab;
        public Button closeButton;
        public Text goldText;
        
        [Header("商店设置")]
        public int itemsPerShop = 3;
        public List<ItemData> availableItems = new List<ItemData>();
        
        private List<GameObject> currentShopItems = new List<GameObject>();
        private int playerGold = 0;

        private void Start()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseShop);
            }
            
            shopPanel?.SetActive(false);
        }

        /// <summary>
        /// 显示商店
        /// </summary>
        public void ShowShop(int gold)
        {
            playerGold = gold;
            shopPanel?.SetActive(true);
            
            GenerateShopItems();
            UpdateGoldDisplay();
        }

        /// <summary>
        /// 生成商店物品
        /// </summary>
        private void GenerateShopItems()
        {
            // 清除旧物品
            ClearShopItems();
            
            // 生成新物品
            for (int i = 0; i < itemsPerShop; i++)
            {
                CreateShopItem();
            }
        }

        /// <summary>
        /// 创建商店物品
        /// </summary>
        private void CreateShopItem()
        {
            if (shopItemPrefab == null || itemsContainer == null) return;
            
            GameObject itemGO = Instantiate(shopItemPrefab, itemsContainer);
            ShopItem shopItem = itemGO.GetComponent<ShopItem>();
            
            if (shopItem != null)
            {
                // 随机选择一个物品
                ItemData randomItem = GetRandomItem();
                int price = CalculatePrice(randomItem);
                
                shopItem.Initialize(randomItem, price, this);
                currentShopItems.Add(itemGO);
            }
        }

        /// <summary>
        /// 获取随机物品
        /// </summary>
        private ItemData GetRandomItem()
        {
            if (availableItems.Count == 0)
            {
                // 创建临时物品
                ItemData tempItem = ScriptableObject.CreateInstance<ItemData>();
                tempItem.itemName = "临时装备";
                tempItem.attack = Random.Range(5, 20);
                tempItem.defense = Random.Range(2, 10);
                return tempItem;
            }
            
            return availableItems[Random.Range(0, availableItems.Count)];
        }

        /// <summary>
        /// 计算价格
        /// </summary>
        private int CalculatePrice(ItemData item)
        {
            int basePrice = 50;
            basePrice += item.attack * 5;
            basePrice += item.defense * 3;
            basePrice += item.health * 2;
            
            return basePrice;
        }

        /// <summary>
        /// 购买物品
        /// </summary>
        public bool BuyItem(ItemData item, int price)
        {
            if (playerGold >= price)
            {
                playerGold -= price;
                UpdateGoldDisplay();
                
                // TODO: 将物品添加到背包
                Debug.Log($"购买了 {item.itemName}，花费 {price} 金币");
                
                return true;
            }
            else
            {
                Debug.Log("金币不足！");
                return false;
            }
        }

        /// <summary>
        /// 更新金币显示
        /// </summary>
        private void UpdateGoldDisplay()
        {
            if (goldText != null)
            {
                goldText.text = $"金币: {playerGold}";
            }
        }

        /// <summary>
        /// 关闭商店
        /// </summary>
        public void CloseShop()
        {
            shopPanel?.SetActive(false);
            
            // 通知战斗管理器进入下一层
            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.NextFloor();
            }
        }

        /// <summary>
        /// 清除商店物品
        /// </summary>
        private void ClearShopItems()
        {
            foreach (var item in currentShopItems)
            {
                Destroy(item);
            }
            currentShopItems.Clear();
        }
    }

    /// <summary>
    /// 商店物品
    /// </summary>
    public class ShopItem : MonoBehaviour
    {
        [Header("UI 引用")]
        public Image itemIcon;
        public Text itemNameText;
        public Text itemStatsText;
        public Text priceText;
        public Button buyButton;
        
        private ItemData itemData;
        private int price;
        private ShopUI shopUI;

        /// <summary>
        /// 初始化
        /// </summary>
        public void Initialize(ItemData data, int itemPrice, ShopUI shop)
        {
            itemData = data;
            price = itemPrice;
            shopUI = shop;
            
            UpdateDisplay();
            
            if (buyButton != null)
            {
                buyButton.onClick.AddListener(OnBuyClicked);
            }
        }

        /// <summary>
        /// 更新显示
        /// </summary>
        private void UpdateDisplay()
        {
            if (itemIcon != null && itemData.icon != null)
            {
                itemIcon.sprite = itemData.icon;
            }
            
            if (itemNameText != null)
            {
                itemNameText.text = itemData.itemName;
            }
            
            if (itemStatsText != null)
            {
                itemStatsText.text = $"攻击: +{itemData.attack}\n防御: +{itemData.defense}\n生命: +{itemData.health}";
            }
            
            if (priceText != null)
            {
                priceText.text = $"{price} 金币";
            }
        }

        /// <summary>
        /// 购买按钮点击
        /// </summary>
        private void OnBuyClicked()
        {
            if (shopUI != null && shopUI.BuyItem(itemData, price))
            {
                // 购买成功，禁用按钮
                if (buyButton != null)
                {
                    buyButton.interactable = false;
                    buyButton.GetComponentInChildren<Text>().text = "已购买";
                }
            }
        }
    }
}
