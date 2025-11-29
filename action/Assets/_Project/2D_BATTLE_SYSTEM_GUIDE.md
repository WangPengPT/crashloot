# Megaloot 2D 战斗系统使用指南

## 🎮 系统概述

已实现完整的 2D 回合制战斗系统，包括：
- ✅ 2D 地牢风格战斗场景
- ✅ 可点击选中的敌人系统
- ✅ 玩家信息面板（血量、攻击力、金币）
- ✅ 副本楼层和回合信息
- ✅ 攻击按钮和战斗逻辑
- ✅ 回合结束后的商店系统
- ✅ 背包格子显示

## 🚀 快速开始

### 1. 创建战斗场景

在 Unity 编辑器中：
```
菜单栏 → Megaloot → 🎮 创建 2D 战斗场景
```

这会自动创建：
- 完整的 UI 布局（背包区域 + 战斗区域）
- 战斗管理器
- 商店系统
- 敌人预制体

### 2. 场景结构

```
BattleCanvas
├── MainContainer
│   ├── InventoryArea (左侧 40%)
│   │   ├── InventoryTitle
│   │   └── GridContainer (背包网格)
│   └── BattleArea (右侧 60%)
│       ├── TopBar (楼层和回合信息)
│       ├── PlayerPanel (玩家信息)
│       ├── EnemyArea (敌人显示区域)
│       └── BottomBar (攻击按钮)
└── ShopPanel (商店界面)

BattleManager (战斗管理器)
```

## 📋 核心组件说明

### 1. MegalootEnemy (敌人组件)

**功能**：
- 显示敌人精灵、血量、攻击力
- 可点击选中（显示黄色边框）
- 受击和死亡动画
- 自动触发死亡回调

**关键属性**：
```csharp
public MegalootEnemyData enemyData;  // 敌人数据
public int currentHealth;             // 当前血量
public int attack;                    // 攻击力
public bool isSelected;               // 是否被选中
```

**使用方法**：
```csharp
// 初始化敌人
enemy.Initialize(enemyData);

// 造成伤害
enemy.TakeDamage(damage);

// 检查存活
if (enemy.IsAlive()) { }

// 选中/取消选中
enemy.SetSelected(true);
```

### 2. MegalootBattleManager (战斗管理器)

**功能**：
- 管理整个战斗流程
- 生成和管理敌人
- 处理玩家和敌人的攻击
- 自动选择下一个敌人
- 战斗胜利后显示商店
- 楼层进度管理

**关键方法**：
```csharp
StartBattle()           // 开始新战斗
OnAttackButtonClicked() // 玩家攻击
NextFloor()             // 进入下一层
```

**战斗流程**：
1. 玩家点击攻击按钮
2. 对选中的敌人造成伤害
3. 所有存活敌人反击
4. 检查胜负条件
5. 所有敌人死亡 → 显示商店
6. 玩家死亡 → 游戏结束

### 3. MegalootShopUI (商店系统)

**功能**：
- 回合结束后显示
- 随机生成 3 个装备供购买
- 消耗金币购买装备
- 购买后添加到背包

**使用方法**：
```csharp
// 显示商店
shopUI.ShowShop(playerGold);

// 购买物品
bool success = shopUI.BuyItem(itemData, price);

// 关闭商店（进入下一层）
shopUI.CloseShop();
```

## 🎯 游戏机制

### 敌人选择机制

1. **默认选中**：战斗开始时自动选中第一个敌人
2. **点击选中**：点击任意敌人可切换选中目标
3. **自动切换**：
   - 选中的敌人死亡后，自动选择右边的敌人
   - 右边没有，则选择左边的敌人
   - 都没有则战斗胜利

### 战斗计算

**伤害计算**：
```csharp
实际伤害 = Max(1, 攻击力 - 防御力)
```

**敌人数量**：
```csharp
敌人数量 = Min(1 + 楼层 / 3, 3)
// 第1-2层：1个敌人
// 第3-5层：2个敌人
// 第6层+：3个敌人
```

**敌人属性**：
```csharp
生命值 = 50 + 楼层 × 10
攻击力 = 5 + 楼层 × 2
防御力 = 2 + 楼层
```

**金币奖励**：
```csharp
金币 = 10 + 楼层 × 5
```

### 商店机制

1. **触发时机**：击败所有敌人后
2. **物品数量**：每次显示 3 个随机装备
3. **价格计算**：
```csharp
价格 = 50 + 攻击力×5 + 防御力×3 + 生命×2
```
4. **购买限制**：金币不足时无法购买
5. **关闭商店**：点击"继续冒险"进入下一层

## 🎨 UI 布局

### 左侧：背包区域 (40%)
- 标题："背包"
- 7×N 网格布局
- 每个格子 80×80 像素
- 间距 5 像素

### 右侧：战斗区域 (60%)

**顶部信息栏 (10%)**
- 左侧：楼层信息 "第 X 层"
- 右侧：回合信息 "回合 X"

**玩家信息面板 (18%)**
- 玩家头像
- 生命值文本和血条
- 攻击力
- 金币数量

**敌人区域 (43%)**
- 地牢风格背景
- 横向排列敌人（最多3个）
- 每个敌人显示：
  - 精灵图像
  - 选中指示器（黄色边框）
  - 血量条和数值
  - 攻击力

**底部按钮区域 (20%)**
- 大型 ATTACK 按钮
- 居中显示

## 🔧 自定义配置

### 修改敌人生成规则

编辑 `MegalootBattleManager.cs`：
```csharp
private void SpawnEnemies()
{
    // 修改敌人数量计算
    int enemyCount = Mathf.Min(1 + currentFloor / 3, 3);
    
    // 修改敌人属性
    tempData.health = 50 + currentFloor * 10;
    tempData.attack = 5 + currentFloor * 2;
    tempData.defense = 2 + currentFloor;
}
```

### 修改商店物品数量

编辑 `MegalootShopUI.cs`：
```csharp
[Header("商店设置")]
public int itemsPerShop = 3;  // 改为你想要的数量
```

### 修改价格计算

编辑 `MegalootShopUI.cs`：
```csharp
private int CalculatePrice(MegalootItemData item)
{
    int basePrice = 50;
    basePrice += item.attack * 5;    // 攻击力权重
    basePrice += item.defense * 3;   // 防御力权重
    basePrice += item.health * 2;    // 生命值权重
    return basePrice;
}
```

## 📝 待完善功能

### 当前已实现
- ✅ 基础战斗系统
- ✅ 敌人选择和攻击
- ✅ 商店购买流程
- ✅ 楼层进度系统

### 待实现
- ⏳ 装备实际添加到背包
- ⏳ 装备效果应用到玩家属性
- ⏳ 敌人精灵图和动画
- ⏳ 地牢背景图
- ⏳ 音效和特效
- ⏳ 技能系统集成
- ⏳ 保存/加载系统

## 🐛 调试技巧

### 查看战斗日志
所有战斗事件都会输出到 Console：
```
选中敌人: 怪物 1
玩家攻击 怪物 1，造成 15 点伤害
怪物 1 死亡
第 1 层战斗胜利！
```

### 测试快捷键
可以在 `MegalootBattleManager` 中添加：
```csharp
private void Update()
{
    // 按 K 键直接胜利
    if (Input.GetKeyDown(KeyCode.K))
    {
        OnBattleWon();
    }
    
    // 按 N 键跳到下一层
    if (Input.GetKeyDown(KeyCode.N))
    {
        NextFloor();
    }
}
```

## 📚 相关文件

- `MegalootEnemy.cs` - 敌人组件
- `MegalootBattleManager.cs` - 战斗管理器
- `MegalootShopUI.cs` - 商店系统
- `Megaloot2DBattleSceneSetup.cs` - 场景生成工具
- `Enemy.prefab` - 敌人预制体

## 🎉 开始游戏

1. 运行 `Megaloot → 🎮 创建 2D 战斗场景`
2. 在 Hierarchy 中找到 `BattleManager`
3. 将玩家 Hero 拖到 `Player` 字段
4. 点击 Play 开始游戏！

祝你游戏愉快！🎮
