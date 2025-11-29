# 预制体设置指南

## 必需的预制体

### 1. InventoryItem Prefab

**路径**: `Assets/_Project/Prefabs/InventoryItem.prefab`

**组件设置**:
```
GameObject: InventoryItem
├── Transform
├── SpriteRenderer
│   ├── Sprite: (装备图标)
│   ├── Sorting Layer: Default
│   └── Order in Layer: 10
├── BoxCollider2D
│   └── Is Trigger: true
└── InventoryItem (Script)
    ├── Item Data: (拖拽 ItemData)
    └── Sprite Renderer: (自动引用)
```

**子对象**:
```
└── Highlight
    └── SpriteRenderer
        ├── Sprite: (同父对象)
        ├── Color: White (Alpha: 0.3)
        ├── Sorting Layer: Default
        └── Order in Layer: 9
```

### 2. GridCell Prefab

**路径**: `Assets/_Project/Prefabs/GridCell.prefab`

**组件设置**:
```
GameObject: GridCell
├── RectTransform
│   ├── Width: 64
│   └── Height: 64
└── Image
    ├── Sprite: GridCell sprite
    └── Color: (0.2, 0.2, 0.25, 1)
```

### 3. Enemy Prefab

**路径**: `Assets/_Project/Prefabs/Enemy.prefab`

**组件设置**:
```
GameObject: Enemy
├── Transform
├── SpriteRenderer
│   ├── Sprite: (敌人图标)
│   └── Color: Red
├── EnemyCombatant (Script)
│   ├── Max Health: 50
│   ├── Attack: 10
│   ├── Defense: 5
│   └── Attack Speed: 1.0
└── HealthBar (子对象)
    └── Canvas
        └── Slider (生命条)
```

## 快速创建预制体

### 使用编辑器工具

1. 打开 `Megaloot > 预制体生成器`
2. 点击 "生成所有预制体"
3. 预制体将自动创建在 `Assets/_Project/Prefabs/` 文件夹

### 手动创建步骤

#### InventoryItem Prefab

1. 创建空 GameObject，命名为 "InventoryItem"
2. 添加 SpriteRenderer 组件
3. 添加 BoxCollider2D 组件，勾选 Is Trigger
4. 添加 InventoryItem 脚本
5. 创建子对象 "Highlight"，添加 SpriteRenderer
6. 拖拽到 Prefabs 文件夹保存

#### GridCell Prefab

1. 在 Canvas 下创建 Image
2. 设置 RectTransform 大小为 64x64
3. 设置背景颜色
4. 拖拽到 Prefabs 文件夹保存

#### Enemy Prefab

1. 创建空 GameObject，命名为 "Enemy"
2. 添加 SpriteRenderer 组件
3. 添加 EnemyCombatant 脚本
4. 创建生命条 UI（可选）
5. 拖拽到 Prefabs 文件夹保存

## 预制体使用

### 在场景中使用

1. **InventoryItem**: 由 TestController 动态生成
2. **GridCell**: 由 InventoryUI 在初始化时生成
3. **Enemy**: 手动放置或由关卡系统生成

### 在代码中实例化

```csharp
// 生成装备
GameObject itemGO = Instantiate(itemPrefab, position, Quaternion.identity);
InventoryItem item = itemGO.GetComponent<InventoryItem>();
item.Initialize(itemData, inventoryGrid);

// 生成敌人
GameObject enemyGO = Instantiate(enemyPrefab, position, Quaternion.identity);
EnemyCombatant enemy = enemyGO.GetComponent<EnemyCombatant>();
```

## 预制体变体

### 装备预制体变体

可以为不同稀有度创建预制体变体：

- `InventoryItem_Common.prefab`
- `InventoryItem_Rare.prefab`
- `InventoryItem_Epic.prefab`
- `InventoryItem_Legendary.prefab`

每个变体使用不同的视觉效果（光晕、粒子等）

### 敌人预制体变体

- `Enemy_Normal.prefab` - 普通敌人
- `Enemy_Elite.prefab` - 精英敌人
- `Enemy_Boss.prefab` - Boss

## 注意事项

1. **Sorting Order**: 确保拖拽时装备显示在最上层
2. **Collider**: 装备需要 Collider 才能响应鼠标事件
3. **Canvas**: UI 元素需要在 Canvas 下
4. **引用**: 预制体中的引用需要在实例化后设置

## 测试预制体

1. 将预制体拖入场景
2. 运行游戏
3. 测试交互功能
4. 检查视觉效果
5. 调整参数后更新预制体
