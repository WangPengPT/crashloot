using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using Megaloot.Inventory;

namespace Megaloot
{
    /// <summary>
    /// Excel 配置导入器 - 从 CSV 导入装备和技能数据
    /// </summary>
    public class ExcelImporter : EditorWindow
    {
        private string itemsCsvPath = "Assets/_Project/Config/Items.csv";
        private string skillsCsvPath = "Assets/_Project/Config/Skills.csv";
        private string enemiesCsvPath = "Assets/_Project/Config/Enemies.csv";
        private string heroesCsvPath = "Assets/_Project/Config/Heroes.csv";
        private string stagesCsvPath = "Assets/_Project/Config/Stages.csv";

        // [MenuItem("Megaloot/一键配置/1. 从配置导入数据")]
        public static void ShowWindow()
        {
            GetWindow<ExcelImporter>("配置导入器");
        }

        private void OnGUI()
        {
            GUILayout.Label("从 CSV 配置导入数据", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox("将 Excel 另存为 CSV 格式，然后导入", MessageType.Info);
            EditorGUILayout.Space();

            itemsCsvPath = EditorGUILayout.TextField("装备配置", itemsCsvPath);
            skillsCsvPath = EditorGUILayout.TextField("技能配置", skillsCsvPath);
            enemiesCsvPath = EditorGUILayout.TextField("敌人配置", enemiesCsvPath);
            heroesCsvPath = EditorGUILayout.TextField("英雄配置", heroesCsvPath);
            stagesCsvPath = EditorGUILayout.TextField("关卡配置", stagesCsvPath);

            EditorGUILayout.Space();

            if (GUILayout.Button("生成配置模板", GUILayout.Height(30)))
            {
                GenerateConfigTemplates();
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("导入装备数据", GUILayout.Height(40)))
            {
                ImportItems();
            }

            if (GUILayout.Button("导入技能数据", GUILayout.Height(40)))
            {
                ImportSkills();
            }

            if (GUILayout.Button("导入敌人数据", GUILayout.Height(40)))
            {
                ImportEnemies();
            }

            if (GUILayout.Button("导入英雄数据", GUILayout.Height(40)))
            {
                ImportHeroes();
            }

            if (GUILayout.Button("导入关卡数据", GUILayout.Height(40)))
            {
                ImportStages();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
            EditorGUILayout.Space();

            if (GUILayout.Button("一键导入所有数据", GUILayout.Height(50)))
            {
                ImportAll();
            }
        }

        private void GenerateConfigTemplates()
        {
            // 创建配置文件夹
            string configDir = "Assets/_Project/Config";
            if (!Directory.Exists(configDir))
            {
                Directory.CreateDirectory(configDir);
            }

            // 生成装备配置模板
            string itemsTemplate = "ID,Name,Description,Type,Rarity,Shape,Attack,Defense,Health,AttackSpeed,Skills\n" +
                                  "sword_basic,基础长剑,一把普通的长剑,Weapon,Common,\"0,0;0,1\",10,0,0,1.0,BasicAttack\n" +
                                  "dagger_quick,快速短剑,攻速极快的小型武器,Weapon,Uncommon,\"0,0\",6,0,0,1.5,BasicAttack\n" +
                                  "bow_hunter,猎人之弓,可以同时攻击多个目标,Weapon,Rare,\"0,0;1,0;0,1\",15,0,0,1.2,MultiShot\n" +
                                  "staff_fire,火焰法杖,充满火焰力量的法杖,Weapon,Epic,\"0,0;0,1;0,2\",8,0,0,0.8,FireBall\n" +
                                  "hammer_heavy,重锤,沉重的战锤,Weapon,Rare,\"0,0;1,0;0,1;1,1;0,2\",25,0,0,0.6,BasicAttack\n" +
                                  "armor_leather,皮甲,轻便的皮质护甲,Armor,Common,\"0,0;1,0;2,0;1,1\",0,8,20,1.0,\n" +
                                  "shield_iron,铁盾,坚固的铁盾,Armor,Uncommon,\"0,0;1,0;0,1;1,1\",0,15,50,1.0,\n" +
                                  "amulet_health,生命护符,定期恢复生命值,Accessory,Rare,\"0,0\",0,5,30,1.0,Heal";

            File.WriteAllText(Path.Combine(configDir, "Items.csv"), itemsTemplate);

            // 生成技能配置模板
            string skillsTemplate = "ID,Name,Description,Type,Trigger,Cooldown,Damage,TargetCount\n" +
                                   "BasicAttack,基础攻击,对敌人造成伤害,Attack,OnCooldown,2,15,1\n" +
                                   "MultiShot,多重射击,同时攻击多个敌人,Attack,OnCooldown,4,20,3\n" +
                                   "FireBall,火球术,发射火球造成大量伤害,Attack,OnCooldown,5,40,1\n" +
                                   "Heal,治疗,恢复生命值,Heal,OnCooldown,8,30,1";

            File.WriteAllText(Path.Combine(configDir, "Skills.csv"), skillsTemplate);

            // 生成敌人配置模板
            string enemiesTemplate = "ID,Name,Description,Type,BaseHealth,BaseAttack,BaseDefense,AttackSpeed,HealthGrowth,AttackGrowth,DefenseGrowth,GoldMin,GoldMax,ItemDropChance\n" +
                                    "slime,史莱姆,最弱的怪物,Normal,30,5,2,1.0,1.2,1.15,1.1,5,15,0.2\n" +
                                    "goblin,哥布林,狡猾的小怪,Normal,50,8,3,1.2,1.2,1.15,1.1,10,25,0.3\n" +
                                    "orc,兽人,强壮的战士,Elite,100,15,8,0.9,1.25,1.2,1.15,30,60,0.5\n" +
                                    "dragon,巨龙,强大的Boss,Boss,300,30,15,0.8,1.3,1.25,1.2,100,200,0.9";

            File.WriteAllText(Path.Combine(configDir, "Enemies.csv"), enemiesTemplate);

            // 生成英雄配置模板
            string heroesTemplate = "ID,Name,Description,BaseHealth,BaseAttack,BaseDefense,BaseAttackSpeed,HealthPerLevel,AttackPerLevel,DefensePerLevel,StartingItems\n" +
                                   "warrior,战士,近战战士,120,12,8,1.0,15,3,2,\"sword_basic,armor_leather\"\n" +
                                   "archer,弓箭手,远程射手,80,15,3,1.3,10,4,1,\"bow_hunter,dagger_quick\"\n" +
                                   "mage,法师,魔法使用者,70,18,2,0.8,8,5,1,\"staff_fire,amulet_health\"";

            File.WriteAllText(Path.Combine(configDir, "Heroes.csv"), heroesTemplate);

            // 生成关卡配置模板
            string stagesTemplate = "StageNumber,Name,Description,Type,Enemies,GoldMin,GoldMax,ItemDropCount,RarityWeights,RecommendedLevel,DifficultyMultiplier\n" +
                                   "1,第一关,新手关卡,Normal,\"slime:3:1\",20,40,1,\"Common:60;Uncommon:30;Rare:10\",1,1.0\n" +
                                   "2,第二关,哥布林巢穴,Normal,\"goblin:2:1;slime:1:1\",30,60,1,\"Common:50;Uncommon:35;Rare:15\",2,1.2\n" +
                                   "3,第三关,兽人营地,Normal,\"orc:1:2;goblin:2:2\",50,80,2,\"Uncommon:40;Rare:40;Epic:20\",3,1.4\n" +
                                   "4,第四关,精英挑战,Normal,\"orc:2:3\",70,100,2,\"Uncommon:30;Rare:50;Epic:20\",4,1.6\n" +
                                   "5,第五关,最终试炼,Normal,\"orc:1:4;goblin:3:4\",90,120,2,\"Rare:40;Epic:40;Legendary:20\",5,1.8\n" +
                                   "6,Boss关,巨龙之巢,Boss,\"dragon:1:5\",200,300,3,\"Rare:20;Epic:50;Legendary:30\",5,2.0";

            File.WriteAllText(Path.Combine(configDir, "Stages.csv"), stagesTemplate);

            AssetDatabase.Refresh();
            Debug.Log("✓ 配置模板已生成！\n" +
                     $"装备配置: {configDir}/Items.csv\n" +
                     $"技能配置: {configDir}/Skills.csv\n" +
                     $"敌人配置: {configDir}/Enemies.csv\n" +
                     $"英雄配置: {configDir}/Heroes.csv\n" +
                     $"关卡配置: {configDir}/Stages.csv");
        }

        private void ImportAll()
        {
            GenerateConfigTemplates();
            ImportSkills();
            ImportItems();
            ImportEnemies();
            ImportHeroes();
            ImportStages();
            Debug.Log("✓ 所有数据导入完成！");
        }

        private void ImportSkills()
        {
            if (!File.Exists(skillsCsvPath))
            {
                Debug.LogError($"技能配置文件不存在: {skillsCsvPath}");
                return;
            }

            string skillsDir = "Assets/_Project/ScriptableObjects/Skills";
            if (!Directory.Exists(skillsDir))
            {
                Directory.CreateDirectory(skillsDir);
            }

            string[] lines = File.ReadAllLines(skillsCsvPath);
            int imported = 0;

            for (int i = 1; i < lines.Length; i++) // 跳过标题行
            {
                string[] values = ParseCSVLine(lines[i]);
                if (values.Length < 8) continue;

                string id = values[0];
                string skillName = values[1];
                string description = values[2];
                SkillType SkillType = ParseEnum<SkillType>(values[3]);
                SkillTrigger triggerType = ParseEnum<SkillTrigger>(values[4]);
                float cooldown = float.Parse(values[5]);
                float damage = float.Parse(values[6]);
                int targetCount = int.Parse(values[7]);

                // 创建或更新 ScriptableObject
                string path = $"{skillsDir}/{id}.asset";
                SkillData skill = AssetDatabase.LoadAssetAtPath<SkillData>(path);
                
                if (skill == null)
                {
                    skill = ScriptableObject.CreateInstance<SkillData>();
                    AssetDatabase.CreateAsset(skill, path);
                }

                skill.skillName = skillName;
                skill.description = description;
                skill.skillType = SkillType;
                skill.triggerType = triggerType;
                skill.cooldown = cooldown;
                skill.damage = damage;
                skill.targetCount = targetCount;

                EditorUtility.SetDirty(skill);
                imported++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"✓ 导入了 {imported} 个技能");
        }

        private void ImportItems()
        {
            if (!File.Exists(itemsCsvPath))
            {
                Debug.LogError($"装备配置文件不存在: {itemsCsvPath}");
                return;
            }

            string itemsDir = "Assets/_Project/ScriptableObjects/Items";
            if (!Directory.Exists(itemsDir))
            {
                Directory.CreateDirectory(itemsDir);
            }

            string[] lines = File.ReadAllLines(itemsCsvPath);
            int imported = 0;

            for (int i = 1; i < lines.Length; i++) // 跳过标题行
            {
                string[] values = ParseCSVLine(lines[i]);
                if (values.Length < 11) continue;

                string id = values[0];
                string itemName = values[1];
                string description = values[2];
                ItemType ItemType = ParseEnum<ItemType>(values[3]);
                ItemRarity rarity = ParseEnum<ItemRarity>(values[4]);
                Vector2Int[] shape = ParseShape(values[5]);
                int attack = int.Parse(values[6]);
                int defense = int.Parse(values[7]);
                int health = int.Parse(values[8]);
                float attackSpeed = float.Parse(values[9]);
                string[] skillIds = values[10].Split(',');

                // 创建或更新 ScriptableObject
                string path = $"{itemsDir}/{id}.asset";
                ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(path);
                
                if (item == null)
                {
                    item = ScriptableObject.CreateInstance<ItemData>();
                    AssetDatabase.CreateAsset(item, path);
                }

                item.itemName = itemName;
                item.description = description;
                item.itemType = ItemType;
                item.rarity = rarity;
                item.shape = shape;
                item.attack = attack;
                item.defense = defense;
                item.health = health;
                item.attackSpeed = attackSpeed;

                // 关联技能
                List<SkillData> skills = new List<SkillData>();
                foreach (string skillId in skillIds)
                {
                    if (string.IsNullOrEmpty(skillId.Trim())) continue;
                    
                    string skillPath = $"Assets/_Project/ScriptableObjects/Skills/{skillId.Trim()}.asset";
                    SkillData skill = AssetDatabase.LoadAssetAtPath<SkillData>(skillPath);
                    if (skill != null)
                    {
                        skills.Add(skill);
                    }
                }
                item.skills = skills.ToArray();

                EditorUtility.SetDirty(item);
                imported++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"✓ 导入了 {imported} 个装备");
        }

        private string[] ParseCSVLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            string current = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current.Trim());
                    current = "";
                }
                else
                {
                    current += c;
                }
            }

            result.Add(current.Trim());
            return result.ToArray();
        }

        private Vector2Int[] ParseShape(string shapeStr)
        {
            List<Vector2Int> shape = new List<Vector2Int>();
            string[] pairs = shapeStr.Split(';');

            foreach (string pair in pairs)
            {
                string[] coords = pair.Split(',');
                if (coords.Length == 2)
                {
                    int x = int.Parse(coords[0].Trim());
                    int y = int.Parse(coords[1].Trim());
                    shape.Add(new Vector2Int(x, y));
                }
            }

            return shape.ToArray();
        }

        private T ParseEnum<T>(string value) where T : System.Enum
        {
            try
            {
                return (T)System.Enum.Parse(typeof(T), value.Trim(), true);
            }
            catch
            {
                return default(T);
            }
        }

        private void ImportEnemies()
        {
            if (!File.Exists(enemiesCsvPath))
            {
                Debug.LogError($"敌人配置文件不存在: {enemiesCsvPath}");
                return;
            }

            string enemiesDir = "Assets/_Project/ScriptableObjects/Enemies";
            if (!Directory.Exists(enemiesDir))
            {
                Directory.CreateDirectory(enemiesDir);
            }

            string[] lines = File.ReadAllLines(enemiesCsvPath);
            int imported = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = ParseCSVLine(lines[i]);
                if (values.Length < 14) continue;

                string id = values[0];
                string enemyName = values[1];
                string description = values[2];
                Megaloot.Data.EnemyType enemyType = ParseEnum<Megaloot.Data.EnemyType>(values[3]);
                int baseHealth = int.Parse(values[4]);
                int baseAttack = int.Parse(values[5]);
                int baseDefense = int.Parse(values[6]);
                float attackSpeed = float.Parse(values[7]);
                float healthGrowth = float.Parse(values[8]);
                float attackGrowth = float.Parse(values[9]);
                float defenseGrowth = float.Parse(values[10]);
                int goldMin = int.Parse(values[11]);
                int goldMax = int.Parse(values[12]);
                float itemDropChance = float.Parse(values[13]);

                string path = $"{enemiesDir}/{id}.asset";
                Megaloot.Data.enemyData enemy = AssetDatabase.LoadAssetAtPath<Megaloot.Data.enemyData>(path);
                
                if (enemy == null)
                {
                    enemy = ScriptableObject.CreateInstance<Megaloot.Data.enemyData>();
                    AssetDatabase.CreateAsset(enemy, path);
                }

                enemy.enemyID = id;
                enemy.enemyName = enemyName;
                enemy.description = description;
                enemy.enemyType = enemyType;
                enemy.baseHealth = baseHealth;
                enemy.baseAttack = baseAttack;
                enemy.baseDefense = baseDefense;
                enemy.attackSpeed = attackSpeed;
                enemy.healthGrowth = healthGrowth;
                enemy.attackGrowth = attackGrowth;
                enemy.defenseGrowth = defenseGrowth;
                enemy.goldMin = goldMin;
                enemy.goldMax = goldMax;
                enemy.itemDropChance = itemDropChance;

                EditorUtility.SetDirty(enemy);
                imported++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"✓ 导入了 {imported} 个敌人");
        }

        private void ImportHeroes()
        {
            if (!File.Exists(heroesCsvPath))
            {
                Debug.LogError($"英雄配置文件不存在: {heroesCsvPath}");
                return;
            }

            string heroesDir = "Assets/_Project/ScriptableObjects/Heroes";
            if (!Directory.Exists(heroesDir))
            {
                Directory.CreateDirectory(heroesDir);
            }

            string[] lines = File.ReadAllLines(heroesCsvPath);
            int imported = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = ParseCSVLine(lines[i]);
                if (values.Length < 11) continue;

                string id = values[0];
                string heroName = values[1];
                string description = values[2];
                int baseHealth = int.Parse(values[3]);
                int baseAttack = int.Parse(values[4]);
                int baseDefense = int.Parse(values[5]);
                float baseAttackSpeed = float.Parse(values[6]);
                int healthPerLevel = int.Parse(values[7]);
                int attackPerLevel = int.Parse(values[8]);
                int defensePerLevel = int.Parse(values[9]);
                string[] startingItems = values[10].Split(',');

                string path = $"{heroesDir}/{id}.asset";
                HeroData Hero = AssetDatabase.LoadAssetAtPath<HeroData>(path);
                
                if (Hero == null)
                {
                    Hero = ScriptableObject.CreateInstance<HeroData>();
                    AssetDatabase.CreateAsset(Hero, path);
                }

                Hero.heroID = id;
                Hero.heroName = heroName;
                Hero.description = description;
                Hero.baseHealth = baseHealth;
                Hero.baseAttack = baseAttack;
                Hero.baseDefense = baseDefense;
                Hero.baseAttackSpeed = baseAttackSpeed;
                Hero.healthPerLevel = healthPerLevel;
                Hero.attackPerLevel = attackPerLevel;
                Hero.defensePerLevel = defensePerLevel;
                Hero.startingItems = startingItems;

                EditorUtility.SetDirty(Hero);
                imported++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"✓ 导入了 {imported} 个英雄");
        }

        private void ImportStages()
        {
            if (!File.Exists(stagesCsvPath))
            {
                Debug.LogError($"关卡配置文件不存在: {stagesCsvPath}");
                return;
            }

            string stagesDir = "Assets/_Project/ScriptableObjects/Stages";
            if (!Directory.Exists(stagesDir))
            {
                Directory.CreateDirectory(stagesDir);
            }

            string[] lines = File.ReadAllLines(stagesCsvPath);
            int imported = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = ParseCSVLine(lines[i]);
                if (values.Length < 11) continue;

                int stageNumber = int.Parse(values[0]);
                string stageName = values[1];
                string description = values[2];
                Megaloot.Data.stageType StageType = ParseEnum<Megaloot.Data.stageType>(values[3]);
                string enemiesStr = values[4];
                int goldMin = int.Parse(values[5]);
                int goldMax = int.Parse(values[6]);
                int itemDropCount = int.Parse(values[7]);
                string rarityWeightsStr = values[8];
                int recommendedLevel = int.Parse(values[9]);
                float difficultyMultiplier = float.Parse(values[10]);

                string path = $"{stagesDir}/Stage_{stageNumber:D2}.asset";
                StageData stage = AssetDatabase.LoadAssetAtPath<StageData>(path);
                
                if (stage == null)
                {
                    stage = ScriptableObject.CreateInstance<StageData>();
                    AssetDatabase.CreateAsset(stage, path);
                }

                stage.stageNumber = stageNumber;
                stage.stageName = stageName;
                stage.description = description;
                stage.stageType = StageType;
                stage.goldRewardMin = goldMin;
                stage.goldRewardMax = goldMax;
                stage.itemDropCount = itemDropCount;
                stage.recommendedLevel = recommendedLevel;
                stage.difficultyMultiplier = difficultyMultiplier;

                // 解析敌人配置
                stage.enemies = ParseEnemySpawns(enemiesStr);

                // 解析稀有度权重
                stage.itemRarityWeights = ParseRarityWeights(rarityWeightsStr);

                EditorUtility.SetDirty(stage);
                imported++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"✓ 导入了 {imported} 个关卡");
        }

        private System.Collections.Generic.List<EnemySpawn> ParseEnemySpawns(string spawnsStr)
        {
            var spawns = new System.Collections.Generic.List<EnemySpawn>();
            string[] spawnPairs = spawnsStr.Split(';');

            foreach (string pair in spawnPairs)
            {
                string[] parts = pair.Split(':');
                if (parts.Length == 3)
                {
                    string enemyId = parts[0].Trim();
                    int count = int.Parse(parts[1].Trim());
                    int level = int.Parse(parts[2].Trim());

                    string enemyPath = $"Assets/_Project/ScriptableObjects/Enemies/{enemyId}.asset";
                    Megaloot.Data.enemyData EnemyData = AssetDatabase.LoadAssetAtPath<Megaloot.Data.enemyData>(enemyPath);

                    if (EnemyData != null)
                    {
                        spawns.Add(new EnemySpawn
                        {
                            EnemyData = EnemyData,
                            count = count,
                            level = level
                        });
                    }
                }
            }

            return spawns;
        }

        private ItemRarityWeight[] ParseRarityWeights(string weightsStr)
        {
            var weights = new System.Collections.Generic.List<ItemRarityWeight>();
            string[] weightPairs = weightsStr.Split(';');

            foreach (string pair in weightPairs)
            {
                string[] parts = pair.Split(':');
                if (parts.Length == 2)
                {
                    ItemRarity rarity = ParseEnum<ItemRarity>(parts[0].Trim());
                    float weight = float.Parse(parts[1].Trim());

                    weights.Add(new ItemRarityWeight
                    {
                        rarity = rarity,
                        weight = weight
                    });
                }
            }

            return weights.ToArray();
        }
    }
}
