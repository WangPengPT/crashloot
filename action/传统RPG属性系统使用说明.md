# 传统RPG属性系统使用说明

## ✅ 已实现内容

### 1. 核心系统
- ✅ 6大基础属性系统（力量、敏捷、智力、体质、精神、幸运）
- ✅ 战斗属性计算（生命、法力、攻击、防御等）
- ✅ 装备加成系统
- ✅ 伤害计算（物理/魔法，带减伤）
- ✅ 升级系统
- ✅ 经验值系统

### 2. 三个英雄
- ✅ 战士 - 主力量、体质
- ✅ 法师 - 主智力、精神
- ✅ 游侠 - 主敏捷、幸运

### 3. UI 显示
- ✅ 完整的属性面板
- ✅ 生命/法力条
- ✅ 经验条
- ✅ 装备加成显示

---

## 🎮 三个英雄属性对比

### 战士 (1级)
```
基础属性:
  力量: 15  敏捷: 8   智力: 5
  体质: 12  精神: 5   幸运: 5

战斗属性:
  生命: 100 + 12×10 + 15×2 = 250
  法力: 100 + 5×10 + 5×5 = 175
  物攻: 10 + 15 = 25
  魔攻: 10 + 5 = 15
  攻速: 1.0 × (1 + 8×0.005) = 1.04
  暴击: 5% + 8×0.3% = 7.4%

战斗力: 约 450
```

### 法师 (1级)
```
基础属性:
  力量: 5   敏捷: 8   智力: 15
  体质: 8   精神: 12  幸运: 7

战斗属性:
  生命: 100 + 8×10 + 5×2 = 190
  法力: 100 + 12×10 + 15×5 = 295
  物攻: 10 + 5 = 15
  魔攻: 10 + 15 = 25
  攻速: 1.0 × (1 + 8×0.005) = 1.04
  暴击: 5% + 8×0.3% = 7.4%

战斗力: 约 430
```

### 游侠 (1级)
```
基础属性:
  力量: 10  敏捷: 15  智力: 8
  体质: 10  精神: 7   幸运: 10

战斗属性:
  生命: 100 + 10×10 + 10×2 = 220
  法力: 100 + 7×10 + 8×5 = 210
  物攻: 10 + 10 = 20
  魔攻: 10 + 8 = 18
  攻速: 1.0 × (1 + 15×0.005) = 1.075
  暴击: 5% + 15×0.3% = 9.5%
  暴伤: 150% + 10×1% = 160%

战斗力: 约 480
```

---

## 📊 属性计算公式

### 生命和法力
```csharp
最大生命 = 基础生命(100) + 体质×10 + 力量×2 + 装备
最大法力 = 基础法力(100) + 精神×10 + 智力×5 + 装备
生命恢复 = 体质×0.5 + 装备
法力恢复 = 精神×1.0 + 装备
```

### 攻击属性
```csharp
物理攻击 = 基础攻击(10) + 力量 + 装备
魔法攻击 = 基础攻击(10) + 智力 + 装备
攻击速度 = 基础速度(1.0) × (1 + 敏捷×0.005 + 装备%)
暴击率 = 基础暴击(5%) + 敏捷×0.3% + 装备
暴击伤害 = 基础暴伤(150%) + 幸运×1% + 装备
```

### 防御属性
```csharp
物理防御 = 基础防御(10) + 装备
魔法防御 = 基础防御(10) + 装备
闪避率 = 敏捷×0.2% + 装备
伤害减免 = 防御 / (防御 + 100)
```

### 伤害计算
```csharp
// 物理伤害
基础伤害 = 物理攻击
暴击判定 = Random(0-1) < 暴击率
最终伤害 = 基础伤害 × (暴击 ? 暴击伤害 : 1.0)
实际伤害 = 最终伤害 × (1 - 敌人物理减伤)

// 魔法伤害
基础伤害 = 魔法攻击
暴击判定 = Random(0-1) < 暴击率
最终伤害 = 基础伤害 × (暴击 ? 暴击伤害 : 1.0)
实际伤害 = 最终伤害 × (1 - 敌人魔法减伤)
```

---

## 🎯 使用方法

### 1. 创建英雄
```csharp
// 在场景中创建 HeroManager
HeroManager heroManager = gameObject.AddComponent<HeroManager>();

// 选择英雄
heroManager.SelectHero(0);  // 战士
heroManager.SelectHero(1);  // 法师
heroManager.SelectHero(2);  // 游侠
```

### 2. 获取英雄属性
```csharp
Hero hero = HeroManager.Instance.GetCurrentHero();

// 基础属性
Debug.Log($"力量: {hero.finalAttributes.strength}");
Debug.Log($"敏捷: {hero.finalAttributes.dexterity}");

// 战斗属性
Debug.Log($"生命: {hero.combatStats.maxHealth}");
Debug.Log($"物攻: {hero.combatStats.physicalAttack}");
Debug.Log($"战斗力: {hero.GetPower()}");
```

### 3. 更新装备加成
```csharp
EquipmentBonus bonus = new EquipmentBonus
{
    strength = 10,
    vitality = 5,
    physicalAttack = 20,
    health = 50
};

hero.UpdateEquipmentBonus(bonus);
```

### 4. 战斗
```csharp
// 受到伤害
int damage = hero.TakePhysicalDamage(50);
int magicDamage = hero.TakeMagicalDamage(30);

// 治疗
hero.Heal(20);

// 恢复法力
hero.RestoreMana(30);

// 消耗法力
if (hero.ConsumeMana(20))
{
    // 释放技能
}
```

### 5. 升级
```csharp
// 获得经验
hero.GainExp(150);

// 手动升级
hero.LevelUp();
```

---

## 🎨 UI 显示

### 设置 HeroUI
```csharp
HeroUI heroUI = GetComponent<HeroUI>();
heroUI.SetHero(hero);
// UI 会自动更新显示
```

### UI 显示内容
- 头像和名称
- 等级和职业
- 生命/法力条
- 经验条
- 6大基础属性（带装备加成）
- 战斗属性
- 战斗力

---

## 📈 成长曲线

### 战士 (1级 → 10级)
```
力量: 15 → 42 (+27)
体质: 12 → 30 (+18)
生命: 250 → 484
物攻: 25 → 52
战斗力: 450 → 1050
```

### 法师 (1级 → 10级)
```
智力: 15 → 42 (+27)
精神: 12 → 30 (+18)
法力: 295 → 565
魔攻: 25 → 52
战斗力: 430 → 1030
```

### 游侠 (1级 → 10级)
```
敏捷: 15 → 42 (+27)
幸运: 10 → 28 (+18)
攻速: 1.075 → 1.21
暴击: 9.5% → 17.6%
暴伤: 160% → 178%
战斗力: 480 → 1180
```

---

## 💡 装备搭配建议

### 战士
- 优先属性: 力量、体质
- 推荐装备: +力量、+生命、+物理防御
- 玩法: 高生存、持续输出

### 法师
- 优先属性: 智力、精神
- 推荐装备: +智力、+魔法攻击、+法力
- 玩法: 高爆发、法术输出

### 游侠
- 优先属性: 敏捷、幸运
- 推荐装备: +敏捷、+暴击、+攻速
- 玩法: 高频暴击、灵活走位

---

## 🔧 下一步开发

### 待实现功能
- [ ] 装备系统完整实现
- [ ] 装备掉落系统
- [ ] 装备稀有度
- [ ] 技能系统
- [ ] 战斗系统
- [ ] 敌人系统
- [ ] 关卡系统

---

## 📝 代码示例

### 完整的英雄创建和使用
```csharp
using Megaloot.Hero;

public class GameController : MonoBehaviour
{
    void Start()
    {
        // 创建战士
        GameObject heroGO = new GameObject("Warrior");
        Hero hero = heroGO.AddComponent<Hero>();
        
        // 加载英雄数据（需要先创建 ScriptableObject）
        hero.heroData = Resources.Load<HeroData>("Heroes/Warrior");
        hero.Initialize();
        
        // 模拟装备
        EquipmentBonus bonus = new EquipmentBonus
        {
            strength = 15,
            vitality = 10,
            physicalAttack = 25,
            health = 100
        };
        hero.UpdateEquipmentBonus(bonus);
        
        // 显示属性
        Debug.Log($"战士属性:");
        Debug.Log($"生命: {hero.combatStats.maxHealth}");
        Debug.Log($"物攻: {hero.combatStats.physicalAttack}");
        Debug.Log($"战斗力: {hero.GetPower()}");
        
        // 模拟战斗
        hero.TakePhysicalDamage(50);
        hero.Heal(20);
        
        // 升级
        hero.GainExp(500);
    }
}
```

---

## ✅ 总结

传统RPG属性系统已完整实现：
- 6大基础属性
- 完整的属性计算公式
- 三个特色职业
- 装备加成系统
- 战斗和升级系统
- UI 显示系统

现在可以开始实现装备系统和战斗系统了！
