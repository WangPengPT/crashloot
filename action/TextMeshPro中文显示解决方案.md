# TextMeshPro 中文显示解决方案

## 问题原因

TextMeshPro 默认使用 LiberationSans SDF 字体，该字体**不包含中文字符**，所以中文显示为方块 □。

TextMeshPro 完全支持中文，只需要创建包含中文字符的字体资源即可。

---

## ⚡ 快速解决方案（推荐 - 支持所有中文）

### 步骤 1：下载中文字体

推荐使用 **思源黑体**（免费开源，支持所有中文字符）

下载地址：https://github.com/adobe-fonts/source-han-sans/releases

下载文件：`SourceHanSansCN-Regular.otf`（简体中文）

### 步骤 2：导入字体到 Unity

1. 将下载的 `.otf` 文件拖入 Unity 项目
2. 保存位置：`Assets/_Project/Fonts/`

### 步骤 3：打开字体创建工具

Unity 菜单 → **Megaloot** → **⚡ 快速修复中文（推荐）**

这会打开两个窗口：
- Font Asset Creator（字体创建器）
- Unicode 范围说明窗口

### 步骤 4：配置字体创建器

在 Font Asset Creator 窗口中：

1. **Source Font File**: 选择刚导入的思源黑体
   - 点击右侧的圆圈图标
   - 选择 `SourceHanSansCN-Regular`

2. **Sampling Point Size**: 32-48

3. **Padding**: 5

4. **Packing Method**: Optimum

5. **Atlas Resolution**: **4096 x 4096**（重要！支持更多字符）

6. **Character Set**: 选择 **Unicode Range (Hex)**

7. **Character Sequence (Hex)**: 
   ```
   4E00-9FFF, 0020-007E, 3000-303F, FF00-FFEF
   ```
   
   在 Unicode 范围说明窗口中点击"复制此范围"，然后粘贴到这里

8. 点击 **Generate Font Atlas** 按钮

9. 等待生成完成（可能需要 1-5 分钟）

10. 点击 **Save as...**
    - 保存位置：`Assets/_Project/Fonts/`
    - 文件名：`ChineseFont_SDF`

### 步骤 5：应用字体

Unity 菜单 → **Megaloot** → **🈶 创建 TMP 中文字体** → 点击 **"应用字体到所有文本"**

选择刚才创建的字体，确认应用。

### 步骤 6：测试

运行游戏，现在可以显示**任何中文字符**了！包括：
- ✅ 所有常用汉字（20000+ 字符）
- ✅ 生僻字
- ✅ 取名、输入任意文本
- ✅ 中文标点符号

---

## 📋 Unicode 范围说明

### 推荐配置（完整中文支持）
```
4E00-9FFF, 0020-007E, 3000-303F, FF00-FFEF
```

包含：
- **4E00-9FFF**: CJK 统一汉字（20992 个常用汉字）
- **0020-007E**: 基本拉丁字母和数字
- **3000-303F**: CJK 符号和标点
- **FF00-FFEF**: 全角字符

图集大小：4096 x 4096 或 8192 x 8192

### 精简配置（常用汉字）
```
4E00-62FF, 6300-77FF, 7800-9FFF, 0020-007E, 3000-303F
```

包含约 3500 个常用汉字
图集大小：2048 x 2048

### 游戏专用（最小）
```
0020-007E, 3000-303F
```

仅包含英文和标点，需手动添加游戏中使用的汉字
图集大小：1024 x 1024

---

## 🎯 为什么使用 Unicode 范围？

### ❌ 旧方法（手动列举字符）
```
"开始战斗结束背包装备..."
```
- 只能显示列举的字符
- 取名时无法使用其他汉字
- 需要不断添加新字符

### ✅ 新方法（Unicode 范围）
```
4E00-9FFF
```
- 包含所有常用汉字（20000+ 字符）
- 支持任意中文输入
- 一次设置，永久使用

---

## 🎨 推荐中文字体

### 1. 思源黑体 (Source Han Sans) ⭐ 推荐
- 免费开源
- 支持所有中文字符
- 现代、清晰
- 下载：https://github.com/adobe-fonts/source-han-sans/releases

### 2. 思源宋体 (Source Han Serif)
- 免费开源
- 传统、优雅
- 下载：https://github.com/adobe-fonts/source-han-serif/releases

### 3. 文泉驿微米黑
- 免费开源
- 轻量级
- 下载：http://wenq.org/wqy2/index.cgi?MicroHei

---

## 🔧 高级设置

### 优化字体图集大小

如果字体文件太大：

1. **减少 Unicode 范围**
   - 只包含常用汉字：`4E00-62FF`
   - 或使用精简配置

2. **降低 Atlas Resolution**
   - 2048 x 2048（约 3500 字符）
   - 1024 x 1024（约 1000 字符）

3. **使用多个字体资源**
   - 主字体：常用字符
   - 备用字体：生僻字

### 设置为默认字体

1. Edit → Project Settings → TextMesh Pro → Settings
2. Default Font Asset: 选择创建的中文字体
3. 新创建的文本会自动使用该字体

### 字体回退（Fallback）

如果某些字符缺失：

1. 选中 TMP 字体资源
2. Inspector → Font Asset → Fallback Font Assets
3. 添加其他字体作为备用

---

## ❓ 常见问题

### Q: 生成字体时报错或卡住？

A: 
- 减少 Unicode 范围
- 降低 Atlas Resolution
- 关闭其他程序释放内存
- 重启 Unity
- 使用更强大的电脑

### Q: 某些中文字符仍然显示为方块？

A: 
- 检查 Unicode 范围是否包含该字符
- 使用完整范围：`4E00-9FFF`
- 或添加 Fallback 字体

### Q: 字体模糊或锯齿？

A: 
- 增加 Sampling Point Size（48-64）
- 增加 Atlas Resolution（8192 x 8192）
- 调整 Render Mode（SDFAA 或 SMOOTH）

### Q: 字体文件太大？

A: 
- 使用精简的 Unicode 范围
- 降低 Atlas Resolution
- 使用压缩（Build Settings → Compression）

### Q: 生成时间太长？

A: 
- 正常现象，20000+ 字符需要 1-5 分钟
- 可以先用精简配置测试
- 最终版本再用完整配置

---

## 🎮 备用方案

如果 TextMeshPro 方案不适合，可以使用 Legacy Text：

Unity 菜单 → **Megaloot** → **💬 中文显示问题？** → 选择 **Legacy Text**

Legacy Text 使用动态字体，自动支持所有中文字符，但功能较少。

---

## ✅ 验证成功

修复成功的标志：
- ✓ 按钮显示中文文字而不是方块
- ✓ 所有 UI 文本正常显示
- ✓ 可以输入和显示任意中文字符
- ✓ 取名时可以使用任何汉字
- ✓ Console 没有字体相关警告
- ✓ 游戏运行流畅

---

## 📚 参考资源

- TextMeshPro 官方文档：https://docs.unity3d.com/Packages/com.unity.textmeshpro@latest
- 思源黑体：https://github.com/adobe-fonts/source-han-sans
- Unicode 汉字范围：https://www.unicode.org/charts/PDF/U4E00.pdf
- Unity 中文社区：https://unity.cn/
