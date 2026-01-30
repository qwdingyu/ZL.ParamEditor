# Regex Validator Usage

本节说明如何在参数中使用 `ValidationRegex` 以及框架中对正则的安全考虑。

## 在 `ParameterDescriptor` 中使用

在 `ParameterDescriptor` 上设置 `ValidationRegex` 字段，例如：

```
new ParameterDescriptor { Key = "Email", DisplayName = "Email", Editor = EditorType.Text, IsRequired = true, ValidationRegex = "^[\\w.-]+@\\w+\\.[a-z]{2,}$" }
```

当用户输入后，`RegexValidator` 会对字段进行匹配验证。

## 安全性：防止 ReDoS（正则退化）

- 框架中默认给 `RegexValidator` 设置了一个超时（例如 1 秒）以防止复杂正则在恶意或边界输入上导致长时间阻塞。若匹配超时，验证将返回失败并带有 `REGEX_TIMEOUT` 错误码。
- 建议：对于来自非受信任输入的正则或用户可编辑正则，提供更小的超时或限制表达式复杂度。

## 错误处理

`RegexValidator` 在超时或内部异常发生时，会把验证结果标记为失败，并返回可理解的错误消息（例如: "Regex match timeout"），同时给出错误码用于上层逻辑判断。

---

演示建议：在 Demo 中加入一个参数示例，使用 `ValidationRegex` 来验证 Email / SerialNumber 等字段，并演示在超长或畸形输入上系统如何优雅地返回超时/失败。
