# Code Review — GridParameterEditor.cs

## 概要

- 文件路径: `ZL.ParamEditor/GridParameterEditor.cs`
- 目标: 审查网格编辑器的双向绑定、数据一致性、事件处理与验证逻辑，识别高风险点并提出修复建议。

---

## 关键发现（高风险优先）

1. **数据一致性风险（高）**：`BindData` 中将传入的 `dataSource` 复制到新的 `BindingList<object>`（逐项添加），并将 `dgv.DataSource` 指向该临时 `BindingList<object>`。这会导致对网格所做修改并不会回写到原始集合（例如 `List<SensorSpec>`），从而造成数据不一致或意外替换。  
   建议：若 `dataSource` 为 `IList<T>` 或 `IList`，应尝试转换并使用该原始集合（或创建 `BindingList<T>` 基于原集合），以保证原始集合能反映 UI 更改；或者在文档中明确说明网格编辑返回的类型（通过 `GetValues()`）并要求调用方取回并保存该值。

2. **返回类型笨拙（中）**：`GetValues()` 返回 `BindingList<object>`，这对上层使用者不够直观。建议返回 `IList` 或 `IEnumerable`，并提供 `GetValuesAsList()` 强类型转换版本（例如 `IList<T>`）。此外，考虑返回一个新的 `List<T>`（按 `_itemType` 转换）以避免外部误修改内部绑定列表的并发问题。

3. **缺少可注入的行创建工厂（中）**：`BtnAdd_Click` 使用 `Activator.CreateInstance(_itemType)` 来创建新行实例。若类型没有无参数构造函数或需要额外初始化（例如默认值），会抛异常（当前捕获并弹出对话框）。建议允许注入 `Func<object>` 行工厂或 `Func<Type, object>` 以支持自定义初始化逻辑。

4. **校验逻辑健全性（低）**：`Dgv_CellValidating` 和 `Dgv_RowValidating` 的验证基本正确，但在行校验中对解析失败仅 `continue`，未明确设置单元格或行错误信息以提示用户具体列的问题（可增强 UX）。

5. **类型检查不足（低）**：Bind 时没有确保 `dataList` 中的元素与 `_itemType` 一致，若传入 `IEnumerable` 包含错误类型会在数据编辑或反射绑定时抛异常。建议在绑定或添加时验证类型并提供清晰错误信息。

6. **事件资源管理（低）**：DataGridView 事件在控件 Dispose 时应自动解除，但如果外部在运行时直接替换 `DataSource`，有必要确保老数据源不会残留事件订阅。建议在 BindData 前对旧 DataSource 做清理（如检查 `dgv.DataSource` 并取消绑定相关事件，如果有的话）。

---

## 建议修复（按优先级）

1. [高] 修改 `BindData`：若 `dataSource` 实现 `IList<T>` 或 `IList`，直接使用该集合或基于它创建强类型 `BindingList<T>`，避免创建独立的 `BindingList<object>` 导致原数据不同步。
2. [中] 提供 `GetValues()` 强类型变体（例如 `IList ToList()`）并文档化返回值的语义（是否为原始集合或副本）。
3. [中] 支持注入行工厂以创建新元素，替代对 `Activator.CreateInstance` 的直接依赖。
4. [低] 在验证失败时提供更细粒度的错误信息（指明列名/单元格）。
5. [低] 在 `BindData` 前清理可能存在的旧 DataSource 和事件订阅。

---

## 建议的单元测试

- 绑定 `List<T>` 数据源并在 UI 中添加/删除/修改行，断言原始 `List<T>` 发生相应更改（或验证 `GetValues()` 文档化行为）。
- 测试 `BtnAdd_Click` 在目标类型无无参构造或抛异常时的行为与错误提示。
- 测试数值类型列（Min/Max）的行/单元格级别验证，确保错误信息明确且阻止保存。

---

## 结论

`GridParameterEditor` 的核心交互和验证实现合理，但数据绑定策略存在显著风险：当前实现将数据复制到一个独立的 `BindingList<object>`，导致对 UI 的修改不会反映到原始数据集合。建议优先修复数据绑定策略并提供更直观的 API。

_分析者：GitHub Copilot（Raptor mini (Preview) 协助）_
