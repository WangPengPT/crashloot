using UnityEngine;
using System.Collections.Generic;

namespace Megaloot
{
    /// <summary>
    /// 测试控制器 - 用于快速测试游戏功能
    /// </summary>
    public class TestController : MonoBehaviour
    {
        [Header("引用")]
        [SerializeField] private InventoryGrid InventoryGrid;
        [SerializeField] private PlayerCombatant player;
        [SerializeField] private CombatManager CombatManager;

        [Header("测试装备")]
        [SerializeField] private ItemData[] testItems;
        [SerializeField] private GameObject itemPrefab;

        [Header("测试设置")]
        [SerializeField] private bool autoSpawnItems = true;
        [SerializeField] private int itemsToSpawn = 5;

        private List<InventoryItem> spawnedItems = new List<InventoryItem>();

        private void Start()
        {
            if (autoSpawnItems)
            {
                SpawnTestItems();
            }
        }

        private void Update()
        {
            // 快捷键测试
            if (InputManager.GetKeyDown(KeyCode.Space))
            {
                SpawnRandomItem();
            }

            if (InputManager.GetKeyDown(KeyCode.C))
            {
                StartTestCombat();
            }

            if (InputManager.GetKeyDown(KeyCode.X))
            {
                ClearAllItems();
            }

            if (InputManager.GetKeyDown(KeyCode.I))
            {
                ToggleInventory();
            }

            // 显示帮助
            if (InputManager.GetKeyDown(KeyCode.H))
            {
                ShowHelp();
            }
        }

        private void SpawnTestItems()
        {
            if (testItems == null || testItems.Length == 0)
            {
                Debug.LogWarning("没有测试装备数据！");
                return;
            }

            for (int i = 0; i < Mathf.Min(itemsToSpawn, testItems.Length); i++)
            {
                SpawnItem(testItems[i], new Vector3(i * 1.5f - 3, 3, 0));
            }
        }

        private void SpawnRandomItem()
        {
            if (testItems == null || testItems.Length == 0) return;

            ItemData randomItem = testItems[Random.Range(0, testItems.Length)];
            Vector3 randomPos = new Vector3(Random.Range(-4f, 4f), Random.Range(2f, 4f), 0);
            
            SpawnItem(randomItem, randomPos);
        }

        private void SpawnItem(ItemData ItemData, Vector3 position)
        {
            if (itemPrefab == null)
            {
                Debug.LogError("Item Prefab 未设置！");
                return;
            }

            GameObject itemGO = Instantiate(itemPrefab, position, Quaternion.identity);
            InventoryItem item = itemGO.GetComponent<InventoryItem>();
            
            if (item != null)
            {
                item.Initialize(ItemData, InventoryGrid);
                spawnedItems.Add(item);
                Debug.Log($"生成装备: {ItemData.itemName}");
            }
        }

        private void StartTestCombat()
        {
            if (CombatManager == null)
            {
                Debug.LogWarning("CombatManager 未设置！");
                return;
            }

            // 获取场景中的所有敌人
            EnemyCombatant[] enemies = FindObjectsOfType<EnemyCombatant>();
            List<EnemyCombatant> enemyList = new List<EnemyCombatant>(enemies);

            if (enemyList.Count == 0)
            {
                Debug.LogWarning("场景中没有敌人！");
                return;
            }

            CombatManager.StartCombat(enemyList);
            Debug.Log($"开始战斗！敌人数量: {enemyList.Count}");
        }

        private void ClearAllItems()
        {
            foreach (var item in spawnedItems)
            {
                if (item != null)
                {
                    Destroy(item.gameObject);
                }
            }
            spawnedItems.Clear();
            Debug.Log("清除所有装备");
        }

        private void ToggleInventory()
        {
            // 切换游戏状态
            if (GameManager.Instance != null)
            {
                var currentState = GameManager.Instance.GetCurrentState();
                if (currentState == GameState.Inventory)
                {
                    GameManager.Instance.ChangeState(GameState.Combat);
                }
                else
                {
                    GameManager.Instance.ChangeState(GameState.Inventory);
                }
            }
        }

        private void ShowHelp()
        {
            Debug.Log("=== 测试控制器快捷键 ===\n" +
                     "Space - 生成随机装备\n" +
                     "C - 开始战斗\n" +
                     "X - 清除所有装备\n" +
                     "I - 切换背包/战斗状态\n" +
                     "R - 旋转选中的装备\n" +
                     "H - 显示帮助");
        }

        private void OnGUI()
        {
            // 显示简单的调试信息
            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Box("测试控制器");
            
            GUILayout.Label($"装备数量: {spawnedItems.Count}");
            
            if (CombatManager != null)
            {
                GUILayout.Label($"战斗状态: {(CombatManager.IsCombatActive() ? "进行中" : "未开始")}");
            }

            if (player != null)
            {
                GUILayout.Label($"玩家生命: {player.GetCurrentHealth()}/{player.GetMaxHealth()}");
                GUILayout.Label($"玩家攻击: {player.GetAttack()}");
                GUILayout.Label($"玩家防御: {player.GetDefense()}");
            }

            GUILayout.Label("\n按 H 查看快捷键");
            
            GUILayout.EndArea();
        }
    }
}
