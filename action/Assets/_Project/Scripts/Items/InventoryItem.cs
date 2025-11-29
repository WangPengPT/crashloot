using UnityEngine;
using UnityEngine.EventSystems;

namespace Megaloot
{
    /// <summary>
    /// 背包中的装备实例
    /// </summary>
    public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private ItemData _itemData;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private SpriteRenderer highlightRenderer;

        private Vector2Int gridPosition;
        private bool isRotated = false;
        private InventoryGrid inventoryGrid;
        private Vector3 dragOffset;
        private bool isDragging = false;
        private Vector3 originalPosition;
        private int originalSortingOrder;

        public ItemData itemData => _itemData;
        public Vector2Int GridPosition { get => gridPosition; set => gridPosition = value; }
        public bool IsRotated { get => isRotated; set => isRotated = value; }

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            // 创建高亮效果
            if (highlightRenderer == null)
            {
                GameObject highlightGO = new GameObject("Highlight");
                highlightGO.transform.SetParent(transform);
                highlightGO.transform.localPosition = Vector3.zero;
                highlightRenderer = highlightGO.AddComponent<SpriteRenderer>();
                highlightRenderer.sortingOrder = -1;
                highlightRenderer.color = new Color(1, 1, 1, 0.3f);
                highlightRenderer.enabled = false;
            }
        }

        public void Initialize(ItemData data, InventoryGrid grid)
        {
            _itemData = data;
            inventoryGrid = grid;

            if (spriteRenderer != null && data.icon != null)
            {
                spriteRenderer.sprite = data.icon;
                
                // 根据稀有度设置颜色
                spriteRenderer.color = GetRarityColor(data.rarity);
            }

            if (highlightRenderer != null && data.icon != null)
            {
                highlightRenderer.sprite = data.icon;
            }

            // 添加碰撞体用于鼠标检测
            BoxCollider2D collider = GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = gameObject.AddComponent<BoxCollider2D>();
            }

            UpdateVisuals();
        }

        private Color GetRarityColor(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Common: return Color.white;
                case ItemRarity.Uncommon: return new Color(0.3f, 1f, 0.3f);
                case ItemRarity.Rare: return new Color(0.3f, 0.5f, 1f);
                case ItemRarity.Epic: return new Color(0.8f, 0.3f, 1f);
                case ItemRarity.Legendary: return new Color(1f, 0.6f, 0f);
                default: return Color.white;
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            originalPosition = transform.position;
            
            if (spriteRenderer != null)
            {
                originalSortingOrder = spriteRenderer.sortingOrder;
                spriteRenderer.sortingOrder = 100; // 拖拽时显示在最上层
            }

            if (inventoryGrid != null)
            {
                inventoryGrid.RemoveItem(this);
            }

            // 计算拖拽偏移
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(eventData.position);
            mousePos.z = 0;
            dragOffset = transform.position - mousePos;

            // 显示拖拽效果
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0.7f);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(eventData.position);
            mousePos.z = 0;
            transform.position = mousePos + dragOffset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;

            // 恢复透明度
            if (spriteRenderer != null)
            {
                Color color = GetRarityColor(itemData.rarity);
                spriteRenderer.color = color;
                spriteRenderer.sortingOrder = originalSortingOrder;
            }

            if (inventoryGrid == null)
            {
                transform.position = originalPosition;
                return;
            }

            Vector2Int gridPos = inventoryGrid.GetGridPosition(transform.position);

            if (inventoryGrid.PlaceItem(this, gridPos.x, gridPos.y))
            {
                // 成功放置
                Vector2 worldPos = inventoryGrid.GetWorldPosition(gridPos.x, gridPos.y);
                transform.position = new Vector3(worldPos.x, worldPos.y, 0);
                Debug.Log($"装备 {itemData.itemName} 放置在 ({gridPos.x}, {gridPos.y})");
            }
            else
            {
                // 放置失败，返回原位置
                transform.position = originalPosition;
                
                // 尝试重新放置到原位置
                if (!inventoryGrid.PlaceItem(this, gridPosition.x, gridPosition.y))
                {
                    Debug.LogWarning($"无法将 {itemData.itemName} 放回原位置！");
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isDragging && highlightRenderer != null)
            {
                highlightRenderer.enabled = true;
            }

            // 可以在这里触发显示装备信息
            Debug.Log($"鼠标悬停: {itemData.itemName}");
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (highlightRenderer != null)
            {
                highlightRenderer.enabled = false;
            }
        }

        /// <summary>
        /// 旋转装备
        /// </summary>
        public void Rotate()
        {
            if (inventoryGrid != null)
            {
                inventoryGrid.RemoveItem(this);
            }

            isRotated = !isRotated;
            UpdateVisuals();

            if (inventoryGrid != null)
            {
                if (!inventoryGrid.PlaceItem(this, gridPosition.x, gridPosition.y))
                {
                    // 旋转后无法放置，恢复旋转
                    isRotated = !isRotated;
                    UpdateVisuals();
                    inventoryGrid.PlaceItem(this, gridPosition.x, gridPosition.y);
                }
            }
        }

        private void UpdateVisuals()
        {
            if (isRotated)
            {
                transform.rotation = Quaternion.Euler(0, 0, -90);
            }
            else
            {
                transform.rotation = Quaternion.identity;
            }
        }

        private void Update()
        {
            // 按 R 键旋转
            if (InputManager.GetKeyDown(KeyCode.R) && !isDragging)
            {
                Rotate();
            }
        }
    }
}
