# Code Review — EditorFactories/ControlEditorFactory.cs

## 概要

- 文件路径: `ZL.ParamEditor/EditorFactories/ControlEditorFactory.cs`
- 目标: 着重检查工厂实现的高风险点：类型安全、数据一致性、跨线程与资源管理。

---

## 高风险发现（具体且明确）

- 发现：`NumericEditorFactory` 与 `CreateControl` 中对 `MouseWheel` 事件做了不安全的强制转换：`(sender, e) => ((HandledMouseEventArgs)e).Handled = true;`。这会在某些平台或环境下抛出 `InvalidCastException`（高）。建议改为 `if (e is HandledMouseEventArgs he) he.Handled = true;` 或使用显式的 `HandledMouseEventHandler`。
- 发现：`GridEditorFactory.ResolveItemType` + `NormalizeEnumerable` 将传入的 `value` 复制为 `List<object>` 并传入 `GridParameterEditor.BindData`，导致 UI 修改不会反写回原始集合（高）。建议支持直接绑定原始集合（如 `IList<T>`/`IList`），或在文档中明确 `GetValues()` 必须被调用以保存更改，并优先修复双向绑定以避免数据不一致。

---

## 其他重要问题与建议

1. 字符串分隔符一致性：`FileMultiSelectEditorFactory` 与 `FilePathEditorFactory` 使用 `;` 作为多文件文本表示的分隔符。建议改用 `Path.PathSeparator` 或 `Environment.NewLine`，并在解析时更加稳健以避免路径中包含 `;` 的罕见情况（中）。

2. 数值解析与文化敏感性：`NumericEditorFactory.SetValue` 与 `ConvertToDecimal` 使用 `decimal.TryParse(value.ToString(), ...)`，没有指定 CultureInfo，可能在不同区域设置下表现不同。推荐使用 `Convert.ToDecimal` 或显式使用 `CultureInfo.InvariantCulture`，并对非数字类型（像 `double`/`int`）直接转换以减少字符串解析。

3. 工厂注册表线程安全：`ControlEditorFactoryRegistry` 的静态字典 `_factories` 在 `Register` 时未加锁。如果运行时可能在多线程环境中注册自定义工厂，建议用 `ConcurrentDictionary` 或在 `Register`/`Get` 中加锁（低到中优先级，取决于是否在运行时注册）。

4. Dropdown 的 `LoadOptionsAsync` 实现整体稳健：它使用 `ConfigureAwait(false)`，在将结果赋值到 UI 前使用 `BeginInvoke`，并在控件 dispose/handle未创建时适当处理，这是良好异步 UI 更新实践。

5. Grid item type resolution：`ResolveItemType` 尝试通过 `descriptor.GridItemTypeName` 解析类型（`Type.GetType`），若用户传入未加载的类型或错误的 type name，将失败并回退到枚举第一个元素类型。建议在解析失败时记录警告并在文档中提醒用户提供完整类型名称（assembly qualified name）或直接使用 `GridItemType`。

6. HookValueChanged contract：自定义工厂必须调用 `HookValueChanged` 以确保事件能被编辑器捕获；建议在文档或接口注释中明确此契约（低优先级）。

---

## 优先修复建议（按严重性）

1. [高] 修复 NumericUpDown MouseWheel 事件的 Unsafe Cast，避免 InvalidCastException（必做）。
2. [高] 改进 Grid 绑定策略：避免复制原始集合，支持双向绑定或提供明确的文档/API 让上层负责同步（必做）。
3. [中] 将多文件路径分隔策略标准化并改进解析逻辑。
4. [中] 明确数值解析的 Culture 使用，优先采用 `Convert` 或 `InvariantCulture`。
5. [中] 考虑使 `_factories` 线程安全，以支持运行时注册（视项目需要）。

---

## 建议的单元测试

- 测试 NumericUpDown 在不同输入事件实现中是否安全处理 MouseWheel（无异常）。
- 测试 GridEditorFactory 对 `List<T>` 绑定：在 UI 修改后原集合是否更新；若实现 copy-to-back 方案，则测试 `GetValue()` 的返回与预期一致。
- 测试 FileMultiSelect 的文本解析/合成在包含特殊字符时的鲁棒性。

---

_分析者：GitHub Copilot（Raptor mini (Preview) 协助）_
