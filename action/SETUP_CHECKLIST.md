# Megaloot Clone - 设置检查清单

## 📋 完整设置步骤

### ✅ 第一步：生成资源

- [ ] 打开 Unity 编辑器
- [ ] 菜单 → `Megaloot > 精灵图生成器`
- [ ] 点击 "生成所有装备图标"
- [ ] 确认 Console 显示成功消息
- [ ] 检查 `Assets/_Project/Sprites/Items/` 文件夹有 8 个图标
- [ ] 检查 `Assets/_Project/Sprites/UI/` 文件夹有 GridCell.png

### ✅ 第二步：生成预制体

- [ ] 菜单 → `Megaloot > 预制体生成器`
- [ ] 点击 "生成所有预制体"
- [ ] 确认 `Assets/_Project/Prefabs/` 文件夹包含：
  - [ ] InventoryItem.prefab
  - [ ] Enemy.prefab
  - [ ] GridCell.prefab

### ✅ 第三步：创建测试场景

- [ ] 菜单 → `Megaloot > 场景设置 > 创建完整测试场景`
- [ ] 等待场景对象创建完成
- [ ] 保存场景为 `TestScene.unity`
- [ ] 确认场景包含以下对象：
  - [ ] GameManager
  - [ ] Main Camera
  - [ ] Canvas (带 InventoryUI)
  - [ ] InventoryGrid
  - [ ] CombatManager
  - [ ] Player
  - [ ] Enemies (带 3 个子对象)
  - [ ] TestController

### ✅ 第四步：配置 TestController

选中 `TestController` 对象，在 Inspector 中设置：

- [ ] **Inventory Grid**: 拖拽 `InventoryGrid` 对象
- [ ] **Player**: 拖拽 `Player` 对象
- [ ] **Combat Manager**: 拖拽 `CombatManager` 对象
- [ ] **Item Prefab**: 拖拽 `Prefabs/InventoryItem.prefab`
- [ ] **Test Items** 数组设置为 5 个元素：
  - [ ] Element 0: `ScriptableObjects/Items/Sword_Basic`
  - [ ] Element 1: `ScriptableObjects/Items/Dagger_Quick`
  - [ ] Element 2: `ScriptableObjects/Items/Bow_Hunter`
  - [ ] Element 3: `ScriptableObjects/Items/Staff_Fire`
  - [ ] Element 4: `ScriptableObjects/Items/Shield_Iron`
- [ ] **Auto Spawn Items**: 勾选 ✓
- [ ] **Items To Spawn**: 设置为 5

### ✅ 第五步：配置 CombatManager

选中 `CombatManager` 对象，在 Inspector 中设置：

- [ ] **Combat Tick Rate**: 0.5
- [ ] **Player**: 拖拽 `Player` 对象
- [ ] **Enemy Container**: 拖拽 `Enemies` 对象

### ✅ 第六步：配置 PlayerCombatant

选中 `Player` 对象，在 Inspector 中设置：

- [ ] **Max Health**: 100
- [ ] **Attack**: 10
- [ ] **Defense**: 5
- [ ] **Attack Speed**: 1.0
- [ ] **Inventory Grid**: 拖拽 `InventoryGrid` 对象

### ✅ 第七步：配置 InventoryUI (可选)

选中 `Canvas` 对象，在 Inspector 中的 InventoryUI 组件：

- [ ] **Inventory Panel**: 拖拽 `Canvas/InventoryPanel`
- [ ] **Grid Container**: 拖拽 `Canvas/InventoryPanel/GridContainer`
- [ ] **Item Info Panel**: 拖拽 `Canvas/ItemInfoPanel`
- [ ] **Cell Prefab**: 拖拽 `Prefabs/GridCell.prefab`
- [ ] **Grid Width**: 10
- [ ] **Grid Height**: 8
- [ ] **Cell Size**: 64

### ✅ 第八步：验证设置

- [ ] 菜单 → `Megaloot > 验证项目设置`
- [ ] 确认 Console 显示 "✓ 项目结构验证通过！"
- [ ] 如有警告，根据提示修复

### ✅ 第九步：运行测试

- [ ] 点击 Play 按钮 ▶️
- [ ] 确认看到 5 个装备出现在屏幕上方
- [ ] 确认左上角显示调试信息
- [ ] 确认背包网格正确显示

### ✅ 第十步：功能测试

#### 装备拖拽测试
- [ ] 拖拽一个装备
- [ ] 装备跟随鼠标移动
- [ ] 放置到背包网格
- [ ] 装备正确对齐到网格

#### 装备旋转测试
- [ ] 拖拽一个 1x2 装备
- [ ] 按 R 键旋转
- [ ] 装备形状变为 2x1
- [ ] 可以正常放置

#### 碰撞检测测试
- [ ] 放置一个装备到背包
- [ ] 尝试在同一位置放置另一个装备
- [ ] 第二个装备无法放置
- [ ] 第二个装备返回原位

#### 属性计算测试
- [ ] 将多个装备放入背包
- [ ] 查看左上角的玩家属性
- [ ] 攻击、防御、生命值正确累加

#### 战斗系统测试
- [ ] 按 C 键开始战斗
- [ ] 观察 Console 战斗日志
- [ ] 玩家和敌人互相攻击
- [ ] 生命值正确减少
- [ ] 战斗结束时有提示

#### 快捷键测试
- [ ] Space - 生成随机装备
- [ ] C - 开始战斗
- [ ] X - 清除所有装备
- [ ] I - 切换状态
- [ ] R - 旋转装备
- [ ] H - 显示帮助

---

## 🐛 故障排除

### 问题：装备无法拖拽

**检查项**:
- [ ] 场景中有 EventSystem 对象
- [ ] InventoryItem 预制体有 BoxCollider2D 组件
- [ ] BoxCollider2D 的 Is Trigger 已勾选
- [ ] Camera 的 Tag 是 "MainCamera"
- [ ] InventoryItem 脚本正确附加

**解决方案**:
```
1. 检查 Hierarchy 中是否有 EventSystem
2. 如果没有，右键 → UI → Event System
3. 检查 InventoryItem 预制体的组件
```

### 问题：装备放置后消失

**检查项**:
- [ ] InventoryGrid 的 Cell Size 设置正确 (64)
- [ ] 装备的 Sorting Order 正确 (10)
- [ ] 装备的 Z 坐标为 0
- [ ] Console 没有错误信息

**解决方案**:
```
1. 选中 InventoryGrid 对象
2. 确认 Cell Size = 64
3. 检查装备的 SpriteRenderer 设置
```

### 问题：战斗不开始

**检查项**:
- [ ] CombatManager 的 Player 引用已设置
- [ ] CombatManager 的 Enemy Container 引用已设置
- [ ] 场景中有 Enemy 对象
- [ ] Enemy 对象有 EnemyCombatant 组件
- [ ] Enemy 对象是 Enemies 的子对象

**解决方案**:
```
1. 选中 CombatManager
2. 确认所有引用都已设置
3. 检查 Enemies 对象下是否有子对象
```

### 问题：UI 不显示

**检查项**:
- [ ] Canvas 的 Render Mode 是 Screen Space - Overlay
- [ ] Canvas 有 Canvas Scaler 组件
- [ ] UI 元素的 Active 状态为 true
- [ ] UI 元素不在屏幕外

**解决方案**:
```
1. 选中 Canvas 对象
2. 检查 Render Mode 设置
3. 确认所有 UI 元素都是 Active 的
```

### 问题：装备数据为空

**检查项**:
- [ ] ScriptableObjects/Items 文件夹存在
- [ ] 装备数据文件存在
- [ ] TestController 的 Test Items 数组已填充
- [ ] 装备数据的 Shape 数组不为空

**解决方案**:
```
1. 检查 ScriptableObjects/Items 文件夹
2. 如果为空，需要创建装备数据
3. 使用 Megaloot > 编辑器工具 创建新装备
```

---

## ✅ 完成确认

全部完成后，你应该能够：

- [x] 看到装备自动生成
- [x] 拖拽装备到背包
- [x] 旋转装备
- [x] 开始战斗
- [x] 看到战斗效果
- [x] 使用所有快捷键

**恭喜！设置完成！** 🎉

---

## 📞 需要帮助？

查看以下文档：
- `Assets/_Project/QUICK_START.md` - 快速启动指南
- `Assets/_Project/README.md` - 项目概述
- `Assets/_Project/SCENE_SETUP_GUIDE.md` - 详细场景设置

或者：
- 按 H 键查看游戏内帮助
- 查看 Console 日志获取错误信息
- 使用 `Megaloot > 验证项目设置` 检查配置
