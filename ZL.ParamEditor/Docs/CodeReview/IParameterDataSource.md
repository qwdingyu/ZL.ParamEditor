# Code Review — IParameterDataSource.cs

## 概要

- 文件路径: `ZL.ParamEditor/IParameterDataSource.cs`
- 目标: 审查数据源接口契约、线程与行为期望，并提出兼容性与扩展建议。

---

## 关键发现（要点）

1. 接口简洁明了：`TryGetValue`, `SetValue`, `UnderlyingDataSource` 提供了充分的基本读写能力，便于适配多种后端（Dictionary、JObject、POCO 对象等）。
2. 推荐明确线程/异常契约（中）：接口文档中应声明是否允许并发调用、`SetValue` 在写入失败时应如何处理（抛出异常或静默失败），并规范 `TryGetValue` 是否对大小写敏感或应由调用者自行处理。
3. 可选增强：考虑添加 `INotifyPropertyChanged` 的支持或 `event EventHandler<ParameterChangedEventArgs> ParameterChanged`，便于数据源主动通知 UI 更新（目前框架通过 `UnderlyingDataSource as INotifyPropertyChanged` 的方式做兼容，这很好，但若接口直接声明此契约会更明确）。
4. 异步支持（低优先级）：当前接口不包含异步操作。若未来需要支持远程/慢速数据源（例如异步加载下拉选项），可能需要扩展到 `Task<object> GetValueAsync(string key)` 或类似方法，或通过其他异步选项提供器来实现（目前仓库已有 `AsyncOptionsProviderRegistry`，因此可保持当前简洁接口）。

---

## 建议

- 在接口注释中明确线程安全与异常处理约束（例如：`SetValue` 在转换失败时应抛出 `InvalidCastException` 或返回 `bool` 表明成功）。
- 如果希望数据源能主动通知 UI，考虑扩展接口或在文档中强制 `UnderlyingDataSource` 的 `INotifyPropertyChanged` 支持（或提供可选接口 `INotifyParameterChanged`）。

---

## 单元测试建议

- 针对 `DictionaryDataSourceAdapter` 与 `JObjectDataSourceAdapter` 编写测试，验证 `TryGetValue` 对大小写的处理与 `SetValue` 的写入行为。
- 测试在并发场景下对 `SetValue`/`TryGetValue` 的调用是否按预期工作（如果需要线程安全支持）。

_分析者：GitHub Copilot（Raptor mini (Preview) 协助）_
