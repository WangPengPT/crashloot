using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace Megaloot
{
    /// <summary>
    /// 战斗管理器 - 2D 回合制战斗
    /// </summary>
    public class BattleManager : MonoBehaviour
    {
        public static BattleManager Instance { get; private set; }

        [Header("战斗区域")]
        public Transform enemySpawnParent;
        public GameObject enemyPrefab;
        
        [Header("玩家信息")]
        public Hero player;
        public Text playerHealthText;
        public Text playerAttackText;
        public Text playerGoldText;
        public Slider playerHealthBar;
        
        [Header("副本信息")]
        public Text floorText;
        public Text turnText;
        
        [Header("战斗按钮")]
        public Button attackButton;
        public Text attackButtonText;
        
        [Header("战斗状态")]
        public int currentFloor = 1;
        public int currentTurn = 1;
        public int playerGold = 0;
        
        private List<Enemy> currentEnemies = new List<Enemy>();
        private Enemy selectedEnemy;
        private bool isBattleActive = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (attackButton != null)
            {
                attackButton.onClick.AddListener(OnAttackButtonClicked);
            }
            
            UpdatePlayerUI();
            UpdateFloorUI();
            
            // 开始第一场战斗
            StartBattle();
        }

        /// <summary>
        /// 开始战斗
        /// </summary>
        public void StartBattle()
        {
            isBattleActive = true;
            currentTurn = 1;
            
            // 清除旧敌人
            ClearEnemies();
            
            // 生成新敌人
            SpawnEnemies();
            
            UpdateFloorUI();
        }

        /// <summary>
        /// 生成敌人
        /// </summary>
        private void SpawnEnemies()
        {
            // 根据楼层生成敌人数量
            int enemyCount = Mathf.Min(1 + currentFloor / 3, 3);
            
            for (int i = 0; i < enemyCount; i++)
            {
                SpawnEnemy(i);
            }
            
            // 默认选中第一个敌人
            if (currentEnemies.Count > 0)
            {
                SelectEnemy(currentEnemies[0]);
            }
        }

        /// <summary>
        /// 生成单个敌人
        /// </summary>
        private void SpawnEnemy(int index)
        {
            if (enemyPrefab == null || enemySpawnParent == null) return;
            
            GameObject enemyGO = Instantiate(enemyPrefab, enemySpawnParent);
            Enemy enemy = enemyGO.GetComponent<Enemy>();
            
            if (enemy != null)
            {
                // 创建临时敌人数据（实际应该从配置加载）
                EnemyData tempData = ScriptableObject.CreateInstance<EnemyData>();
                tempData.enemyName = $"怪物 {index + 1}";
                tempData.baseHealth = 50 + currentFloor * 10;
                tempData.baseAttack = 5 + currentFloor * 2;
                tempData.baseDefense = 2 + currentFloor;
                
                enemy.Initialize(tempData);
                enemy.OnClicked += SelectEnemy;
                enemy.OnDeath += OnEnemyDeath;
                
                currentEnemies.Add(enemy);
            }
        }

        /// <summary>
        /// 选中敌人
        /// </summary>
        private void SelectEnemy(Enemy enemy)
        {
            // 取消之前的选中
            if (selectedEnemy != null)
            {
                selectedEnemy.SetSelected(false);
            }
            
            // 选中新敌人
            selectedEnemy = enemy;
            selectedEnemy.SetSelected(true);
            
            Debug.Log($"选中敌人: {enemy.enemyData.enemyName}");
        }

        /// <summary>
        /// 攻击按钮点击
        /// </summary>
        private void OnAttackButtonClicked()
        {
            if (!isBattleActive || selectedEnemy == null || !selectedEnemy.IsAlive())
            {
                Debug.Log("无法攻击：没有选中的敌人或战斗未激活");
                return;
            }
            
            // 玩家攻击
            PlayerAttack();
            
            // 检查是否所有敌人都死了
            if (currentEnemies.All(e => !e.IsAlive()))
            {
                OnBattleWon();
                return;
            }
            
            // 敌人反击
            EnemiesAttack();
            
            // 检查玩家是否死亡
            if (player != null && !player.IsAlive())
            {
                OnBattleLost();
                return;
            }
            
            currentTurn++;
            UpdateFloorUI();
        }

        /// <summary>
        /// 玩家攻击
        /// </summary>
        private void PlayerAttack()
        {
            if (player == null || selectedEnemy == null) return;
            
            int damage = player.CombatStats.physicalAttack;
            selectedEnemy.TakeDamage(damage);
            
            Debug.Log($"玩家攻击 {selectedEnemy.enemyData.enemyName}，造成 {damage} 点伤害");
        }

        /// <summary>
        /// 敌人攻击
        /// </summary>
        private void EnemiesAttack()
        {
            if (player == null) return;
            
            foreach (var enemy in currentEnemies)
            {
                if (enemy.IsAlive())
                {
                    int damage = enemy.attack;
                    player.TakePhysicalDamage(damage);
                    Debug.Log($"{enemy.enemyData.enemyName} 攻击玩家，造成 {damage} 点伤害");
                }
            }
            
            UpdatePlayerUI();
        }

        /// <summary>
        /// 敌人死亡回调
        /// </summary>
        private void OnEnemyDeath(Enemy deadEnemy)
        {
            Debug.Log($"{deadEnemy.enemyData.enemyName} 死亡");
            
            // 获得金币
            int goldReward = 10 + currentFloor * 5;
            playerGold += goldReward;
            UpdatePlayerUI();
            
            // 如果死亡的是选中的敌人，自动选择下一个
            if (selectedEnemy == deadEnemy)
            {
                SelectNextEnemy();
            }
        }

        /// <summary>
        /// 选择下一个敌人
        /// </summary>
        private void SelectNextEnemy()
        {
            // 找到当前选中敌人的索引
            int currentIndex = currentEnemies.IndexOf(selectedEnemy);
            
            // 先尝试选择右边的
            for (int i = currentIndex + 1; i < currentEnemies.Count; i++)
            {
                if (currentEnemies[i].IsAlive())
                {
                    SelectEnemy(currentEnemies[i]);
                    return;
                }
            }
            
            // 再尝试选择左边的
            for (int i = currentIndex - 1; i >= 0; i--)
            {
                if (currentEnemies[i].IsAlive())
                {
                    SelectEnemy(currentEnemies[i]);
                    return;
                }
            }
            
            // 没有存活的敌人了
            selectedEnemy = null;
        }

        /// <summary>
        /// 战斗胜利
        /// </summary>
        private void OnBattleWon()
        {
            isBattleActive = false;
            Debug.Log($"第 {currentFloor} 层战斗胜利！");
            
            // 显示商店界面
            ShowShop();
        }

        /// <summary>
        /// 战斗失败
        /// </summary>
        private void OnBattleLost()
        {
            isBattleActive = false;
            Debug.Log("战斗失败！");
            
            // TODO: 显示失败界面
        }

        /// <summary>
        /// 显示商店
        /// </summary>
        private void ShowShop()
        {
            // TODO: 实现商店界面
            Debug.Log("显示商店界面，玩家可以购买装备");
            
            // 临时：直接进入下一层
            Invoke("NextFloor", 2f);
        }

        /// <summary>
        /// 进入下一层
        /// </summary>
        public void NextFloor()
        {
            currentFloor++;
            
            // 恢复玩家部分生命
            if (player != null)
            {
                player.Heal(player.CombatStats.maxHealth / 4);
                UpdatePlayerUI();
            }
            
            StartBattle();
        }

        /// <summary>
        /// 清除敌人
        /// </summary>
        private void ClearEnemies()
        {
            foreach (var enemy in currentEnemies)
            {
                if (enemy != null)
                {
                    Destroy(enemy.gameObject);
                }
            }
            currentEnemies.Clear();
            selectedEnemy = null;
        }

        /// <summary>
        /// 更新玩家 UI
        /// </summary>
        private void UpdatePlayerUI()
        {
            if (player == null) return;
            
            if (playerHealthText != null)
            {
                playerHealthText.text = $"{player.currentHealth}/{player.CombatStats.maxHealth}";
            }
            
            if (playerHealthBar != null)
            {
                playerHealthBar.maxValue = player.CombatStats.maxHealth;
                playerHealthBar.value = player.currentHealth;
            }
            
            if (playerAttackText != null)
            {
                playerAttackText.text = $"ATK: {player.CombatStats.physicalAttack}";
            }
            
            if (playerGoldText != null)
            {
                playerGoldText.text = $"金币: {playerGold}";
            }
        }

        /// <summary>
        /// 更新楼层 UI
        /// </summary>
        private void UpdateFloorUI()
        {
            if (floorText != null)
            {
                floorText.text = $"第 {currentFloor} 层";
            }
            
            if (turnText != null)
            {
                turnText.text = $"回合 {currentTurn}";
            }
        }
    }
}
