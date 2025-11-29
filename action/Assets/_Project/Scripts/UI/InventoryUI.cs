using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Megaloot
{
    /// <summary>
    /// 背包UI管理器
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("UI引用")]
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Transform gridContainer;
        [SerializeField] private GameObject cellPrefab;

        [Header("装备信息面板")]
        [SerializeField] private GameObject itemInfoPanel;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI itemDescriptionText;
        [SerializeField] private TextMeshProUGUI itemStatsText;
        [SerializeField] private Image itemIconImage;

        [Header("设置")]
        [SerializeField] private int gridWidth = 10;
        [SerializeField] private int gridHeight = 8;
        [SerializeField] private float cellSize = 64f;

        private InventoryGrid InventoryGrid;

        private void Start()
        {
            CreateGridVisuals();
            HideItemInfo();
        }

        private void CreateGridVisuals()
        {
            if (cellPrefab == null || gridContainer == null) return;

            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    GameObject cell = Instantiate(cellPrefab, gridContainer);
                    RectTransform rect = cell.GetComponent<RectTransform>();
                    
                    if (rect != null)
                    {
                        rect.anchoredPosition = new Vector2(x * cellSize, -y * cellSize);
                        rect.sizeDelta = new Vector2(cellSize, cellSize);
                    }
                }
            }
        }

        public void ShowInventory()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(true);
            }
        }

        public void HideInventory()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(false);
            }
        }

        public void ShowItemInfo(ItemData itemData)
        {
            if (itemInfoPanel == null || itemData == null) return;

            itemInfoPanel.SetActive(true);

            if (itemNameText != null)
                itemNameText.text = itemData.itemName;

            if (itemDescriptionText != null)
                itemDescriptionText.text = itemData.description;

            if (itemStatsText != null)
            {
                string stats = $"攻击: +{itemData.attack}\n" +
                              $"防御: +{itemData.defense}\n" +
                              $"生命: +{itemData.health}\n" +
                              $"攻速: x{itemData.attackSpeed}";
                itemStatsText.text = stats;
            }

            if (itemIconImage != null && itemData.icon != null)
            {
                itemIconImage.sprite = itemData.icon;
            }
        }

        public void HideItemInfo()
        {
            if (itemInfoPanel != null)
            {
                itemInfoPanel.SetActive(false);
            }
        }

        public void SetInventoryGrid(InventoryGrid grid)
        {
            InventoryGrid = grid;
        }
    }
}
