using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 装备数据 ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "New Item", menuName = "Megaloot/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("基础信息")]
        public string itemName = "新装备";
        public string description = "装备描述";
        public Sprite icon;
        public ItemType ItemType;
        public ItemRarity rarity;

        [Header("形状定义")]
        [Tooltip("装备占据的网格形状，相对于起始点的偏移")]
        public Vector2Int[] shape = new Vector2Int[] { Vector2Int.zero };

        [Header("属性")]
        public int attack = 0;
        public int defense = 0;
        public int health = 0;
        public float attackSpeed = 1f;

        [Header("技能")]
        public SkillData[] skills;

        /// <summary>
        /// 获取旋转后的形状
        /// </summary>
        public Vector2Int[] GetRotatedShape()
        {
            Vector2Int[] rotated = new Vector2Int[shape.Length];
            for (int i = 0; i < shape.Length; i++)
            {
                // 90度顺时针旋转: (x, y) -> (y, -x)
                rotated[i] = new Vector2Int(shape[i].y, -shape[i].x);
            }
            return rotated;
        }

        /// <summary>
        /// 获取形状的边界大小
        /// </summary>
        public Vector2Int GetShapeSize()
        {
            int minX = 0, maxX = 0, minY = 0, maxY = 0;

            foreach (Vector2Int cell in shape)
            {
                minX = Mathf.Min(minX, cell.x);
                maxX = Mathf.Max(maxX, cell.x);
                minY = Mathf.Min(minY, cell.y);
                maxY = Mathf.Max(maxY, cell.y);
            }

            return new Vector2Int(maxX - minX + 1, maxY - minY + 1);
        }
    }

    public enum ItemType
    {
        Weapon,     // 武器
        Armor,      // 护甲
        Accessory,  // 饰品
        Consumable  // 消耗品
    }

    public enum ItemRarity
    {
        Common,     // 普通 - 白色
        Uncommon,   // 罕见 - 绿色
        Rare,       // 稀有 - 蓝色
        Epic,       // 史诗 - 紫色
        Legendary   // 传说 - 橙色
    }
}
