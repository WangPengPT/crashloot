# Megaloot Clone - Unity 6.2 项目

一个基于 Unity 6.2 和 URP 的 Megaloot 风格 roguelike 游戏原型。

## 🎮 游戏概念

Megaloot 是一个创新的 roguelike 游戏，核心玩法是：
- **网格化背包管理** - 类似俄罗斯方块的装备摆放
- **自动战斗** - 装备会自动触发战斗技能
- **策略性组合** - 通过优化装备布局创造强大的 build

## ⚡ 快速开始（两步启动）

### 第一步：导入配置
菜单栏 → `Megaloot > 一键配置 > 1. 从配置导入数据`

### 第二步：一键运行
菜单栏 → `Megaloot > 一键配置 > 2. 一键配置并运行 ⚡`

**就这么简单！** 详细说明查看 `一键启动.md`

## 📚 文档导航

### 新手必读
- **SETUP_CHECKLIST.md** - 完整设置检查清单 ⭐⭐⭐
- **Assets/_Project/QUICK_START.md** - 5分钟快速启动 ⭐⭐

### 开发文档
- **Assets/_Project/README.md** - 项目详细说明
- **Assets/_Project/DATA_OVERVIEW.md** - 装备和技能数据
- **Assets/_Project/SCENE_SETUP_GUIDE.md** - 场景设置指南
- **Assets/_Project/PREFAB_SETUP.md** - 预制体配置
- **Assets/_Project/IMPLEMENTATION_SUMMARY.md** - 实现总结

### 设计文档
- **.kiro/steering/game-design.md** - 游戏设计文档
- **.kiro/steering/product.md** - 产品概述
- **.kiro/steering/tech.md** - 技术栈
- **.kiro/steering/structure.md** - 项目结构

## 🎯 已实现功能

### ✅ 核心系统
- 网格化背包系统 (10x8)
- 装备拖拽和旋转
- 自动战斗系统
- 基于装备的属性计算
- 技能系统框架
- 装备稀有度系统

### ✅ 编辑器工具
- 装备数据可视化编辑器
- 精灵图生成器
- 预制体生成器
- 场景自动设置工具
- 项目验证器

### ✅ 示例内容
- 8 种装备（不同形状和属性）
- 4 种技能（攻击、治疗等）
- 完整的测试场景

## 🎮 快捷键

| 按键 | 功能 |
|------|------|
| **Space** | 生成随机装备 |
| **C** | 开始战斗 |
| **X** | 清除所有装备 |
| **I** | 切换背包/战斗状态 |
| **R** | 旋转选中的装备 |
| **H** | 显示帮助信息 |

## 🛠️ 编辑器菜单

- `Megaloot > 编辑器工具` - 快速创建装备和技能
- `Megaloot > 精灵图生成器` - 生成测试用图标
- `Megaloot > 预制体生成器` - 生成预制体
- `Megaloot > 场景设置` - 自动设置场景
- `Megaloot > 验证项目设置` - 检查项目结构

## 📦 项目结构

```
action/
├── Assets/
│   ├── _Project/                    # 主项目文件夹
│   │   ├── Scripts/                 # 所有脚本
│   │   │   ├── Core/               # 核心系统
│   │   │   ├── Inventory/          # 背包系统
│   │   │   ├── Items/              # 装备系统
│   │   │   ├── Skills/             # 技能系统
│   │   │   ├── Combat/             # 战斗系统
│   │   │   ├── UI/                 # UI 系统
│   │   │   ├── Testing/            # 测试工具
│   │   │   └── Editor/             # 编辑器工具
│   │   ├── ScriptableObjects/      # 数据资源
│   │   │   ├── Items/              # 装备数据 (8个)
│   │   │   └── Skills/             # 技能数据 (4个)
│   │   ├── Prefabs/                # 预制体
│   │   ├── Sprites/                # 精灵图
│   │   └── Scenes/                 # 场景文件
│   ├── Scenes/                     # Unity 场景
│   ├── Settings/                   # URP 设置
│   └── TutorialInfo/               # 教程信息
├── Packages/                       # Unity 包
├── ProjectSettings/                # 项目设置
└── .kiro/                         # Kiro 配置
    └── steering/                   # 设计文档
```

## 🔧 技术栈

- **引擎**: Unity 6.2
- **渲染**: Universal Render Pipeline (URP) 17.2.0
- **输入**: New Input System 1.14.2
- **UI**: Unity UI (uGUI) 2.0.0
- **脚本**: C# (.NET Standard 2.1)

## 🎨 装备示例

### 武器
- **基础长剑** (1x2) - 攻击 +10
- **快速短剑** (1x1) - 攻击 +6, 攻速 x1.5
- **猎人之弓** (L形) - 攻击 +15, 多目标
- **火焰法杖** (1x3) - 攻击 +8, 火球术
- **重锤** (2x3) - 攻击 +25, 攻速 x0.6

### 防具
- **皮甲** (T形) - 防御 +8, 生命 +20
- **铁盾** (2x2) - 防御 +15, 生命 +50

### 饰品
- **生命护符** (1x1) - 防御 +5, 生命 +30, 治疗技能

## 🚀 开发路线图

### Phase 1 - 核心原型 ✅ (已完成)
- [x] 背包网格系统
- [x] 装备拖拽和放置
- [x] 基础装备数据
- [x] 简单的战斗演示

### Phase 2 - 战斗系统 🔄 (进行中)
- [x] 完整的战斗逻辑
- [x] 技能系统框架
- [x] 敌人 AI (基础)
- [ ] 战斗 UI 完善
- [ ] 战斗动画

### Phase 3 - 内容和平衡 ⏳ (计划中)
- [ ] 更多装备类型
- [ ] 关卡系统
- [ ] 进度系统
- [ ] 平衡调整

### Phase 4 - 润色 ⏳ (计划中)
- [ ] 音效和音乐
- [ ] 视觉效果
- [ ] UI 优化
- [ ] 性能优化

## 📊 项目统计

- **脚本文件**: 15 个
- **装备数据**: 8 个
- **技能数据**: 4 个
- **文档**: 10+ 个
- **开发时间**: ~1 天
- **代码行数**: ~2000+ 行

## 🎓 学习价值

这个项目展示了：
- Unity ScriptableObject 数据管理
- 自定义编辑器开发
- 网格系统实现
- 拖拽交互系统
- 自动战斗系统
- 模块化架构设计

## 🤝 贡献

这是一个学习项目，欢迎：
- 报告 Bug
- 提出改进建议
- 分享你的实现
- 创建新的装备和技能

## 📄 许可

本项目仅用于学习和研究目的。

## 🙏 致谢

- 灵感来源: [Megaloot](https://megaloot.fandom.com/wiki/Megaloot)
- 类似游戏: Backpack Hero, Inscryption
- Unity 社区的支持

---

## 🎯 立即开始

1. 打开 Unity 6.2
2. 打开本项目
3. 阅读 `SETUP_CHECKLIST.md`
4. 按照步骤设置
5. 开始游戏开发！

**祝你开发愉快！** 🚀
