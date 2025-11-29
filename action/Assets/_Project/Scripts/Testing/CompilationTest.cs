using UnityEngine;

namespace Megaloot
{
    /// <summary>
    /// 编译测试 - 验证所有类型都可以正确引用
    /// </summary>
    public class CompilationTest : MonoBehaviour
    {
        // 测试所有主要类型是否可以编译
        private Hero hero;
        private HeroData heroData;
        private HeroManager heroManager;
        private ItemData itemData;
        private InventoryItem inventoryItem;
        private InventoryGrid inventoryGrid;
        private Enemy enemy;
        private EnemyData enemyData;
        private BattleManager battleManager;
        private ShopUI shopUI;
        private Combatant combatant;
        private GameManager gameManager;
        
        private void Start()
        {
            Debug.Log("✅ 所有类型编译成功！");
        }
    }
}
