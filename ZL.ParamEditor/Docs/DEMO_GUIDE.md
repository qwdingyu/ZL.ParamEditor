# ZL.ParamEditor Demo

本 Demo 覆盖所有内置 EditorType，适用于快速演示与回归验证。

## 运行方式

```bash
dotnet run --project ZL.ParamEditor.Demo/ZL.ParamEditor.Demo.csproj
```

## Demo 覆盖的控件

- Text / Password / MultiLineText
- Number / Checkbox / Dropdown / StringArray
- DatePicker / ColorPicker
- FilePath / FolderPath / FileMultiSelect
- Slider / EnumRadioGroup / TimeSpanPicker / MaskedText
- Grid

## 关键演示点

- 异步下拉：`Mode` 使用 `AsyncOptionsProviderRegistry` 加载选项
- 异步容错：provider 失败时显示空列表，不阻塞 UI
- 条件显示：`AdvancedField` 依赖 `Mode` + `Enabled`
- TimeSpan 输入：限制最小/最大范围
- 多文件选择：返回字符串列表并展示
- 数据闭环：`View Data` 按钮展示 ApplyChanges 后的数据

## 备注

Demo 使用 `DictionaryDataSourceAdapter` 作为数据源，便于快速验证绑定与 ApplyChanges 流程。

---

## Smooth role switching & UX improvements ✅

- 在切换用户角色时建议显示简短的过渡提示（eg. 半透明遮罩 + `Marquee` 进度条），并保证最短显示时间（如 200~300ms），以避免闪烁并让用户感知到切换操作已被响应。
- 对于大量参数集（>200），采用“先渲染若干行，后分批异步添加剩余项”的策略可以显著减小首次渲染的卡顿感；Demo 已实现该方法。
- 建议在 Demo 中把角色切换做成“先展示过渡提示 → 异步在 UI 线程应用可见性/权限变化 → 隐藏过渡提示”的流程，这样用户体验更平滑并能留住注意力。

小贴士：保持提示文案友好、短小（例如“正在切换用户…”），并配合颜色/动画提示以带来更专业的感受。

## 场景演示（Scenarios）

Demo 顶部工具栏已新增场景选择器（Scenario）与 `Load Scenario` 按钮，当前内置场景详见 `Docs/SCENARIOS.md`。建议演示流程：

1. 选择场景（例如 IoT 校准）
2. 点击 `Load Scenario`，观察 overlay 与分批渲染效果
3. 切换用户角色以展示参数可见性变化
4. 修改参数并点击 `Apply` → `View Data` 验证最终载荷

## 正则验证演示（Regex Validator）

已新增 `Docs/REGEX_USAGE.md`，演示如何在 `ParameterDescriptor.ValidationRegex` 中声明验证规则，框架会对正则匹配进行超时保护（避免 ReDoS），并在超时或异常时以错误信息返回验证失败。
