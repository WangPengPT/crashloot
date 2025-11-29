# Megaloot Clone - Unity 项目

## 项目概述

这是一个基于 Unity 6.2 和 URP 的 Megaloot 风格 roguelike 游戏。核心玩法是网格化背包管理与自动战斗的结合。

## 已实现的核心系统

### 1. 背包系统 (Inventory System)
- **InventoryGrid.cs** - 网格管理，处理装备放置和碰撞检测
- **InventoryItem.cs** - 装备实例，支持拖拽和旋转
- **ItemData.cs** - 装备数据 ScriptableObject

**功能：**
- 10x8 网格背包
- 装备占据不同形状（通过 Vector2Int[] 定义）
- 拖拽放置装备
- 按 R 键旋转装备
- 碰撞检测防止重叠

### 2. 战斗系统 (Combat System)
- **CombatManager.cs** - 战斗流程管理
- **Combatant.cs** - 战斗单位基类
- **PlayerCombatant.cs** - 玩家战斗逻辑（基于装备）
- **EnemyCombatant.cs** - 敌人战斗逻辑

**功能：**
- 自动战斗机制
- 基于装备的属性计算
- 技能系统框架
- 生命值、攻击、防御系统

### 3. 技能系统 (Skill System)
- **SkillData.cs** - 技能数据 ScriptableObject

**功能：**
- 多种技能类型（攻击、治疗、增益等）
- 多种触发方式（冷却、命中、击杀等）
- 技能冷却系统

### 4. UI 系统
- **InventoryUI.cs** - 背包界面管理
- 装备信息面板
- 网格可视化

### 5. 核心管理
- **GameManager.cs** - 游戏状态管理（单例）

## 项目结构

```
Assets/_Project/
├── Scripts/
│   ├── Core/
│   │   └── GameManager.cs          # 游戏主管理器
│   ├── Inventory/
│   │   └── InventoryGrid.cs        # 背包网格系统
│   ├── Items/
│   │   ├── ItemData.cs             # 装备数据定义
│   │   └── InventoryItem.cs        # 装备实例
│   ├── Skills/
│   │   └── SkillData.cs            # 技能数据定义
│   ├── Combat/
│   │   ├── CombatManager.cs        # 战斗管理器
│   │   ├── Combatant.cs            # 战斗单位基类
│   │   ├── PlayerCombatant.cs      # 玩家战斗单位
│   │   └── EnemyCombatant.cs       # 敌人战斗单位
│   └── UI/
│       └── InventoryUI.cs          # 背包UI
├── Prefabs/                        # 预制体（待创建）
├── ScriptableObjects/              # 数据资源（待创建）
│   ├── Items/                      # 装备数据
│   └── Skills/                     # 技能数据
├── Sprites/                        # 精灵图（待添加）
└── Scenes/                         # 场景文件
```

## 🚀 快速开始

**完整指南请查看**: `QUICK_START.md`

### 5分钟快速启动

1. **生成资源**: `Megaloot > 精灵图生成器` → "生成所有装备图标"
2. **生成预制体**: `Megaloot > 预制体生成器` → "生成所有预制体"
3. **创建场景**: `Megaloot > 场景设置 > 创建完整测试场景`
4. **配置引用**: 设置 TestController、CombatManager、PlayerCombatant 的引用
5. **运行测试**: 点击 Play ▶️

### 快捷键
- **Space**: 生成随机装备
- **C**: 开始战斗
- **X**: 清除所有装备
- **R**: 旋转装备
- **H**: 显示帮助

---

## 📚 文档导航

- **QUICK_START.md** - 5分钟快速启动指南 ⭐
- **DATA_OVERVIEW.md** - 装备和技能数据概览
- **SCENE_SETUP_GUIDE.md** - 详细场景设置指南
- **PREFAB_SETUP.md** - 预制体配置指南
- **IMPLEMENTATION_SUMMARY.md** - 项目实现总结

---

## 创建装备数据

1. 右键点击 Project 窗口
2. 选择 `Create > Megaloot > Item Data`
3. 配置装备属性：
   - 名称、描述、图标
   - 类型和稀有度
   - 形状定义（Vector2Int 数组）
   - 属性加成
   - 关联技能

**装备形状示例：**
```csharp
// 1x1 方块
shape = { (0,0) }

// 2x1 横条
shape = { (0,0), (1,0) }

// L 形
shape = { (0,0), (0,1), (1,0) }

// T 形
shape = { (0,0), (1,0), (2,0), (1,1) }
```

### 创建技能数据

1. 右键点击 Project 窗口
2. 选择 `Create > Megaloot > Skill Data`
3. 配置技能：
   - 技能类型（攻击、治疗等）
   - 触发方式
   - 冷却时间、伤害值等参数

### 设置场景

1. 创建空物体并添加 `GameManager` 组件
2. 创建 Canvas 并添加 `InventoryUI` 组件
3. 创建空物体并添加 `InventoryGrid` 组件
4. 创建玩家对象并添加 `PlayerCombatant` 组件
5. 创建敌人对象并添加 `EnemyCombatant` 组件
6. 创建空物体并添加 `CombatManager` 组件

## 下一步开发

### Phase 1 完善
- [ ] 创建网格可视化预制体
- [ ] 添加装备拖拽的视觉反馈
- [ ] 创建示例装备数据
- [ ] 测试背包系统

### Phase 2 - 战斗系统完善
- [ ] 完善技能执行逻辑
- [ ] 添加战斗动画
- [ ] 创建战斗 UI
- [ ] 添加音效

### Phase 3 - 关卡系统
- [ ] 关卡生成器
- [ ] 奖励系统
- [ ] 商店系统
- [ ] Boss 战

### Phase 4 - 内容
- [ ] 更多装备类型
- [ ] 更多技能
- [ ] 更多敌人类型
- [ ] 平衡调整

## 技术要点

### 装备形状系统
装备使用相对坐标数组定义形状，支持旋转。旋转算法：
```csharp
// 90度顺时针旋转: (x, y) -> (y, -x)
rotated = new Vector2Int(shape[i].y, -shape[i].x);
```

### 网格碰撞检测
在放置装备前检查所有占据的格子是否为空：
```csharp
foreach (Vector2Int offset in shape)
{
    int x = startX + offset.x;
    int y = startY + offset.y;
    if (!IsValidPosition(x, y) || !grid[x, y].IsEmpty)
        return false;
}
```

### 装备属性累加
玩家属性由所有装备属性累加而成：
```csharp
foreach (var item in equippedItems)
{
    attack += item.ItemData.attack;
    defense += item.ItemData.defense;
    // ...
}
```

## 注意事项

1. 所有脚本使用命名空间（Megaloot.XXX）
2. 装备数据使用 ScriptableObject
3. 遵循 Unity 命名规范（PascalCase）
4. 不要手动删除 .meta 文件
5. 使用 URP 渲染管线

## 参考资源

- [Megaloot Wiki](https://megaloot.fandom.com/wiki/Megaloot)
- Unity Input System 文档
- Unity URP 文档
