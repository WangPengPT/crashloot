# 场景设置完整指南

## 快速开始（推荐）

### 自动设置

1. 打开 Unity 编辑器
2. 菜单栏选择 `Megaloot > 场景设置 > 创建完整测试场景`
3. 等待自动创建完成
4. 按照下方"手动配置引用"部分设置引用
5. 运行测试

### 生成资源

在创建场景前，先生成必需的资源：

1. `Megaloot > 精灵图生成器` → 点击"生成所有装备图标"
2. `Megaloot > 预制体生成器` → 点击"生成所有预制体"

## 场景结构

```
TestScene
├── GameManager
├── Main Camera
├── Canvas (UI)
│   ├── InventoryPanel
│   │   └── GridContainer
│   └── ItemInfoPanel
├── InventoryGrid
├── CombatManager
├── Player
├── Enemies
│   ├── Enemy_1
│   ├── Enemy_2
│   └── Enemy_3
└── TestController
```

## 详细设置步骤

### 1. 基础场景对象

#### GameManager
```
GameObject: GameManager
└── GameManager (Script)
    └── Current State: MainMenu
```

#### Main Camera
```
GameObject: Main Camera
├── Tag: MainCamera
└── Camera
    ├── Projection: Orthographic
    ├── Size: 5
    ├── Background: (0.1, 0.1, 0.15)
    └── Position: (0, 0, -10)
```

### 2. UI 系统

#### Canvas
```
GameObject: Canvas
├── Canvas
│   └── Render Mode: Screen Space - Overlay
├── Canvas Scaler
│   ├── UI Scale Mode: Scale With Screen Size
│   └── Reference Resolution: 1920x1080
├── Graphic Raycaster
└── InventoryUI (Script)
```

#### InventoryPanel
```
GameObject: InventoryPanel (Canvas 的子对象)
├── RectTransform
│   ├── Anchor: Center
│   ├── Size: (800, 600)
│   └── Position: (0, 0)
├── Image
│   └── Color: (0.1, 0.1, 0.15, 0.95)
└── GridContainer (子对象)
    ├── RectTransform
    │   ├── Anchor: Stretch
    │   └── Offset: (20, 20, -20, -20)
    └── Grid Layout Group
        ├── Cell Size: (64, 64)
        ├── Spacing: (2, 2)
        ├── Constraint: Fixed Column Count
        └── Constraint Count: 10
```

#### ItemInfoPanel
```
GameObject: ItemInfoPanel (Canvas 的子对象)
├── RectTransform
│   ├── Anchor: Right Center
│   ├── Pivot: (0, 0.5)
│   ├── Position: (20, 0)
│   └── Size: (300, 400)
├── Image
│   └── Color: (0.15, 0.15, 0.2, 0.95)
└── 子对象:
    ├── ItemName (TextMeshProUGUI)
    ├── ItemDescription (TextMeshProUGUI)
    └── ItemStats (TextMeshProUGUI)
```

### 3. 背包系统

#### InventoryGrid
```
GameObject: InventoryGrid
└── InventoryGrid (Script)
    ├── Grid Width: 10
    ├── Grid Height: 8
    ├── Cell Size: 64
    ├── Cell Prefab: (拖拽 GridCell 预制体)
    └── Grid Container: (拖拽 Canvas/InventoryPanel/GridContainer)
```

### 4. 战斗系统

#### CombatManager
```
GameObject: CombatManager
└── CombatManager (Script)
    ├── Combat Tick Rate: 0.5
    ├── Player: (拖拽 Player 对象)
    └── Enemy Container: (拖拽 Enemies 对象)
```

#### Player
```
GameObject: Player
├── Transform
│   └── Position: (-3, 0, 0)
├── SpriteRenderer
│   ├── Sprite: (玩家图标)
│   ├── Color: Cyan
│   └── Sorting Order: 5
└── PlayerCombatant (Script)
    ├── Max Health: 100
    ├── Attack: 10
    ├── Defense: 5
    ├── Attack Speed: 1.0
    └── Inventory Grid: (拖拽 InventoryGrid)
```

#### Enemies Container
```
GameObject: Enemies
├── Transform
│   └── Position: (3, 0, 0)
└── 子对象:
    ├── Enemy_1 (Position: 0, 1.5, 0)
    ├── Enemy_2 (Position: 0, 0, 0)
    └── Enemy_3 (Position: 0, -1.5, 0)
```

每个 Enemy:
```
GameObject: Enemy_X
├── SpriteRenderer
│   ├── Sprite: (敌人图标)
│   ├── Color: Red
│   └── Sorting Order: 5
└── EnemyCombatant (Script)
    ├── Max Health: 50
    ├── Attack: 10
    ├── Defense: 5
    └── Attack Speed: 1.0
```

### 5. 测试控制器

#### TestController
```
GameObject: TestController
└── TestController (Script)
    ├── Inventory Grid: (拖拽 InventoryGrid)
    ├── Player: (拖拽 Player)
    ├── Combat Manager: (拖拽 CombatManager)
    ├── Test Items: (拖拽装备 ScriptableObject 数组)
    │   ├── Element 0: Sword_Basic
    │   ├── Element 1: Dagger_Quick
    │   ├── Element 2: Bow_Hunter
    │   ├── Element 3: Staff_Fire
    │   └── Element 4: Shield_Iron
    ├── Item Prefab: (拖拽 InventoryItem 预制体)
    ├── Auto Spawn Items: true
    └── Items To Spawn: 5
```

## 手动配置引用

自动创建场景后，需要手动设置以下引用：

### InventoryUI 组件
1. 选中 Canvas 对象
2. 在 Inspector 中找到 InventoryUI 组件
3. 设置引用：
   - Inventory Panel → InventoryPanel
   - Grid Container → InventoryPanel/GridContainer
   - Item Info Panel → ItemInfoPanel
   - Cell Prefab → GridCell 预制体

### CombatManager 组件
1. 选中 CombatManager 对象
2. 设置引用：
   - Player → Player 对象
   - Enemy Container → Enemies 对象

### PlayerCombatant 组件
1. 选中 Player 对象
2. 设置引用：
   - Inventory Grid → InventoryGrid 对象

### TestController 组件
1. 选中 TestController 对象
2. 设置引用：
   - Inventory Grid → InventoryGrid 对象
   - Player → Player 对象
   - Combat Manager → CombatManager 对象
   - Item Prefab → InventoryItem 预制体
3. 添加测试装备到 Test Items 数组

## 测试流程

### 1. 基础测试

1. 运行场景
2. 应该看到 5 个装备自动生成在屏幕上方
3. 尝试拖拽装备到背包网格
4. 按 R 键旋转装备
5. 观察装备是否正确放置

### 2. 战斗测试

1. 将装备放入背包
2. 按 C 键开始战斗
3. 观察战斗日志
4. 查看玩家和敌人的生命值变化

### 3. 快捷键测试

- **Space**: 生成随机装备
- **C**: 开始战斗
- **X**: 清除所有装备
- **I**: 切换背包/战斗状态
- **R**: 旋转选中的装备
- **H**: 显示帮助信息

## 常见问题

### 装备无法拖拽
- 检查 InventoryItem 是否有 BoxCollider2D
- 检查 Camera 是否正确设置
- 检查 EventSystem 是否存在

### 装备无法放置
- 检查 InventoryGrid 的 Cell Size 设置
- 检查装备的 Shape 定义是否正确
- 查看 Console 日志

### 战斗不开始
- 检查 CombatManager 的引用是否设置
- 确保场景中有敌人对象
- 检查 Player 和 Enemy 的 Combatant 组件

### UI 不显示
- 检查 Canvas 的 Render Mode
- 确保 EventSystem 存在
- 检查 UI 元素的 Active 状态

## 优化建议

### 性能优化
1. 使用对象池管理装备实例
2. 减少每帧的碰撞检测
3. 优化 UI 更新频率

### 视觉优化
1. 添加装备拖拽动画
2. 添加放置成功/失败的反馈
3. 添加战斗特效
4. 添加音效

### 功能扩展
1. 添加装备详情面板
2. 添加装备比较功能
3. 添加背包排序功能
4. 添加装备过滤功能

## 下一步

完成基础测试后，可以：

1. 创建更多装备数据
2. 设计更复杂的装备形状
3. 实现技能系统
4. 添加关卡系统
5. 实现保存/加载功能
