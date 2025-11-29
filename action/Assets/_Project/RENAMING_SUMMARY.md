# Megaloot 命名规范重构总结

## 完成时间
2024年完成所有文件和类的 Megaloot 前缀重命名

## 重命名范围

### 1. 文件重命名
所有 C# 脚本文件都已添加 `Megaloot` 前缀：

**核心系统**
- `GameManager.cs` → `MegalootGameManager.cs`
- `InputManager.cs` → `MegalootInputManager.cs`
- `StartupValidator.cs` → `MegalootStartupValidator.cs`

**英雄系统**
- `Hero.cs` → `MegalootHero.cs`
- `HeroData.cs` → `MegalootHeroData.cs`
- `HeroManager.cs` → `MegalootHeroManager.cs`

**战斗系统**
- `Combatant.cs` → `MegalootCombatant.cs`
- `CombatManager.cs` → `MegalootCombatManager.cs`
- `PlayerCombatant.cs` → `MegalootPlayerCombatant.cs`
- `EnemyCombatant.cs` → `MegalootEnemyCombatant.cs`

**物品系统**
- `ItemData.cs` → `MegalootItemData.cs`
- `InventoryItem.cs` → `MegalootInventoryItem.cs`
- `InventoryGrid.cs` → `MegalootInventoryGrid.cs`

**UI 系统**
- `HeroUI.cs` → `MegalootHeroUI.cs`
- `CombatUI.cs` → `MegalootCombatUI.cs`
- `InventoryUI.cs` → `MegalootInventoryUI.cs`

**其他系统**
- `SkillData.cs` → `MegalootSkillData.cs`
- `LootSystem.cs` → `MegalootLootSystem.cs`
- `EnemyData.cs` → `MegalootEnemyData.cs`
- `StageData.cs` → `MegalootStageData.cs`
- `TestController.cs` → `MegalootTestController.cs`

**编辑器工具**（20+ 个文件全部重命名）

### 2. 类名重命名
所有 public class 都已添加 `Megaloot` 前缀：

```csharp
// 之前
public class Hero : MonoBehaviour
public class HeroManager : MonoBehaviour
public class ItemData : ScriptableObject

// 之后
public class MegalootHero : MonoBehaviour
public class MegalootHeroManager : MonoBehaviour
public class MegalootItemData : ScriptableObject
```

### 3. 枚举类型重命名
所有 enum 都已添加 `Megaloot` 前缀：

```csharp
// 之前
public enum ItemType { Weapon, Armor, Accessory }
public enum ItemRarity { Common, Uncommon, Rare, Epic, Legendary }
public enum SkillType { Attack, Heal, Buff, Debuff }
public enum HeroClass { Warrior, Mage, Ranger }

// 之后
public enum MegalootItemType { Weapon, Armor, Accessory }
public enum MegalootItemRarity { Common, Uncommon, Rare, Epic, Legendary }
public enum MegalootSkillType { Attack, Heal, Buff, Debuff }
public enum MegalootHeroClass { Warrior, Mage, Ranger }
```

### 4. 结构体重命名
所有 struct 都已添加 `Megaloot` 前缀：

```csharp
// 之前
public struct HeroAttributes { ... }
public struct CombatStats { ... }
public struct EquipmentBonus { ... }

// 之后
public struct MegalootHeroAttributes { ... }
public struct MegalootCombatStats { ... }
public struct MegalootEquipmentBonus { ... }
```

### 5. 内部类重命名
所有内部类也已添加前缀：

```csharp
// 之前
public class InventoryCell { ... }
public class ActiveSkill { ... }
public class LootResult { ... }

// 之后
public class MegalootInventoryCell { ... }
public class MegalootActiveSkill { ... }
public class MegalootLootResult { ... }
```

## 命名规范

### 统一前缀
- 所有项目相关的类、结构体、枚举都使用 `Megaloot` 前缀
- 避免与 Unity 内置类型或第三方库冲突
- 提高代码可识别性和专业性

### 命名空间
所有类都在统一的 `Megaloot` 命名空间下：

```csharp
namespace Megaloot
{
    public class MegalootHero : MonoBehaviour
    {
        // ...
    }
}
```

### 文件组织
- 文件名与类名完全一致
- 保持清晰的文件夹结构
- 便于查找和维护

## 验证结果

✅ 所有 C# 文件已重命名
✅ 所有类定义已更新
✅ 所有类型引用已更新
✅ 所有枚举和结构体已更新
✅ 编译无错误
✅ 命名空间统一

## 注意事项

1. **Unity 元数据**：Unity 会自动处理 .meta 文件，无需手动修改
2. **ScriptableObject 资源**：现有的 ScriptableObject 资源可能需要重新创建或更新脚本引用
3. **场景引用**：场景中的组件引用会自动更新
4. **预制体**：预制体中的脚本引用会自动更新

## 后续工作

如果创建新的脚本，请遵循以下规范：
- 文件名：`Megaloot[ClassName].cs`
- 类名：`public class Megaloot[ClassName]`
- 命名空间：`namespace Megaloot`
- 枚举/结构体：也使用 `Megaloot` 前缀

## 示例

创建新的装备类型：

```csharp
// 文件名：MegalootEquipment.cs
using UnityEngine;

namespace Megaloot
{
    public class MegalootEquipment : MonoBehaviour
    {
        public MegalootItemData itemData;
        public MegalootItemType itemType;
        
        // ...
    }
}
```
