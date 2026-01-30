# Code Review — EditorRegistry.cs

## 概要

- 文件路径: `ZL.ParamEditor/EditorRegistry.cs`
- 目标: 逐行审查 `CommonPropertyRegistry` 的定义、默认值与可扩展性，提出改进建议。

---

## 关键发现（要点）

1. `CommonPropertyRegistry` 是静态且可写的 `Dictionary<string, ParameterDescriptor>`，这允许运行时修改，但也带来线程安全和意外修改的风险（建议：改为 `ReadOnlyDictionary` 或提供只读访问并通过明确 API 注册/移除项）。【优先级：中】
2. 多处 `ParameterDescriptor` 使用 `BindingPath` 指向对象属性（合理），但 `StepName` 的 `Key` 使用了 `_StepName`（下划线前缀）而 `CommonPropertyRegistry` 的字典 key 为 `StepName`，这一不一致可能导致混淆或键名冲突（建议：统一命名约定并在文档里说明 key 与 Descriptor.Key 的关系）。【优先级：低】
3. 有注释掉的 `MultiLineText` 版本的 `PromptString1/2`（改为 `Text`），表明曾考虑多行支持。若恢复多行使用场景，建议保留 `EditorVisibleLines` 配置并启用对应逻辑（见 `GenericParameterEditor` 中的注释）。【优先级：低】
4. `TimeoutMs` 指定 `ValueConverterType = "MillisecondsToSeconds"` 的字符串方式依赖硬编码标识符；建议改为使用类型或枚举常量，或提供 `IValueConverter` 注册表，避免易错的字符串引用。 【优先级：中】

---

## 逐项审查与建议

- Dictionary 的暴露性：`public static Dictionary<string, ParameterDescriptor> CommonPropertyRegistry` 允许任意代码在运行时添加/修改/移除条目，存在不可控的副作用。建议将其改为：
  - `private static readonly Dictionary<...> _commonPropertyRegistry = new Dictionary<...>();` 并暴露 `public static IReadOnlyDictionary<string, ParameterDescriptor> CommonPropertyRegistry => new ReadOnlyDictionary<string, ParameterDescriptor>(_commonPropertyRegistry);` 或
  - 提供 `RegisterCommonProperty(string key, ParameterDescriptor descriptor)` 与 `UnregisterCommonProperty(string key)` 管理 API。

- Descriptor Key 命名一致性：统一 `dictionary key`（用于查找）与 `ParameterDescriptor.Key`（实际参数 Key）之间的命名规范，最好两者一致或明确映射策略。

- ValueConverterType 字符串常量化：若继续使用字符串用于查找转换器，建议在代码中定义常量或使用枚举/Type，以避免 magic string 引发错误。

- 注释与示例：保留被注释的多行文本实现为示例，或在 Docs 中说明为何选择单行/多行，提升团队协作理解。

---

## 建议的单元测试与验收用例

1. 验证 `CommonPropertyRegistry` 在改为只读接口后仍能正确返回内置项。
2. 若实现 Register/Unregister API，测试在并发环境下的安全性（并发注册/注销）。
3. 测试 ValueConverterType 字符串反查是否始终能找到对应转换器。

---

## 结论

`EditorRegistry` 当前实现简单直接，适合用于内置通用属性的集中管理。但出于安全性、可维护性和团队协作考虑，建议将静态可写字典改为只读暴露并通过 API 管理注册操作，同时消除 magic string 以提高健壮性。

_分析者：GitHub Copilot（使用 Raptor mini (Preview) 协助）_
