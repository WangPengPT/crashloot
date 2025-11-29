using UnityEngine;
using System.Collections.Generic;

namespace Megaloot
{
    /// <summary>
    /// 背包网格系统 - 管理装备放置
    /// </summary>
    public class InventoryGrid : MonoBehaviour
    {
        [Header("网格设置")]
        [SerializeField] private int gridWidth = 10;
        [SerializeField] private int gridHeight = 8;
        [SerializeField] private float cellSize = 64f;

        [Header("视觉设置")]
        [SerializeField] private GameObject cellPrefab;
        [SerializeField] private Transform gridContainer;

        private InventoryCell[,] grid;
        private List<InventoryItem> placedItems = new List<InventoryItem>();

        private void Awake()
        {
            InitializeGrid();
        }

        private void InitializeGrid()
        {
            grid = new InventoryCell[gridWidth, gridHeight];

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    grid[x, y] = new InventoryCell(x, y, true);
                }
            }
        }

        /// <summary>
        /// 检查物品是否可以放置在指定位置
        /// </summary>
        public bool CanPlaceItem(ItemData itemData, int startX, int startY, bool rotated = false)
        {
            Vector2Int[] shape = rotated ? itemData.GetRotatedShape() : itemData.shape;

            foreach (Vector2Int offset in shape)
            {
                int x = startX + offset.x;
                int y = startY + offset.y;

                if (!IsValidPosition(x, y) || !grid[x, y].IsEmpty)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 放置物品到网格
        /// </summary>
        public bool PlaceItem(InventoryItem item, int startX, int startY)
        {
            if (!CanPlaceItem(item.ItemData, startX, startY, item.IsRotated))
            {
                return false;
            }

            Vector2Int[] shape = item.IsRotated ? item.ItemData.GetRotatedShape() : item.ItemData.shape;

            foreach (Vector2Int offset in shape)
            {
                int x = startX + offset.x;
                int y = startY + offset.y;
                grid[x, y].IsEmpty = false;
                grid[x, y].OccupyingItem = item;
            }

            item.GridPosition = new Vector2Int(startX, startY);
            placedItems.Add(item);

            return true;
        }

        /// <summary>
        /// 从网格移除物品
        /// </summary>
        public void RemoveItem(InventoryItem item)
        {
            Vector2Int[] shape = item.IsRotated ? item.ItemData.GetRotatedShape() : item.ItemData.shape;
            Vector2Int pos = item.GridPosition;

            foreach (Vector2Int offset in shape)
            {
                int x = pos.x + offset.x;
                int y = pos.y + offset.y;

                if (IsValidPosition(x, y))
                {
                    grid[x, y].IsEmpty = true;
                    grid[x, y].OccupyingItem = null;
                }
            }

            placedItems.Remove(item);
        }

        private bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
        }

        public Vector2 GetWorldPosition(int x, int y)
        {
            return new Vector2(x * cellSize, y * cellSize);
        }

        public Vector2Int GetGridPosition(Vector2 worldPos)
        {
            int x = Mathf.FloorToInt(worldPos.x / cellSize);
            int y = Mathf.FloorToInt(worldPos.y / cellSize);
            return new Vector2Int(x, y);
        }

        public List<InventoryItem> GetAllItems() => placedItems;
    }

    [System.Serializable]
    public class InventoryCell
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public bool IsEmpty { get; set; }
        public InventoryItem OccupyingItem { get; set; }

        public InventoryCell(int x, int y, bool isEmpty)
        {
            X = x;
            Y = y;
            IsEmpty = isEmpty;
        }
    }
}
