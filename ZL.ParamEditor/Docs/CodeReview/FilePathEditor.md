# Code Review — FilePathEditor.cs

## 概要

- 文件路径: `ZL.ParamEditor/FilePathEditor.cs`
- 目标: 审查文件选择控件实现，重点关注事件、资源和状态一致性问题。

---

## 关键发现（高风险优先）

1. **状态不一致风险（中-高）**：当用户通过对话框选择文件时，`SelectedPaths` 会更新；但当用户直接在 `TextBox` 中编辑路径（或粘贴路径）时，`SelectedPaths` 不会同步更新，导致 `Text` 与 `SelectedPaths` 可能不一致。  
   建议：监听 `txtPath.TextChanged` 并解析更新 `SelectedPaths`，或在 `Text` setter 中同时更新 `SelectedPaths`。同时对用户输入进行合法性校验（存在性、权限）。

2. **缺少变更事件（中）**：控件没有公开 `ValueChanged` 或 `PathChanged` 事件，外部无法方便地订阅值变化。建议添加 `public event EventHandler PathChanged;` 并在 `txtPath.TextChanged` 与选择对话框选择时触发。

3. **输入验证与安全（中）**：当前没有做任何路径合法性校验，例如路径是否存在、是否为文件/文件夹（取决于 `IsFolderBrowser`）、路径长度、非法字符或权限问题。建议提供可选的验证参数，并在 UI 层给出友好提示或 ErrorProvider 支持。

4. **UI 高度与字体同步（低）**：构造函数通过 `this.Height = txtPath.Height;` 固定高度，若字体在运行时改变或 `txtPath` 的默认高度变化，控件高度可能不同步。建议在 Font setter 中或布局事件里重新调整 `this.Height`，或使用更灵活的布局（如固定行高的 TableLayoutPanel）。

5. **多选文本分隔符（低）**：`SelectedPaths` 使用 `;` 作为文本显示分隔符，可能与 Windows 路径（带分号的路径极少见）冲突。建议使用更明确的分隔方式（例如 Path.PathSeparator 或换行符）并在解析时考虑转义或健壮解析。

6. **线程安全（低）**：Text getter/setter 没有做 `InvokeRequired` 检查。通常控件被 UI 线程访问，仍建议在外部代码调用时注意在 UI 线程访问，或在公开方法中提供 `BeginInvoke` 版本以便从非UI线程安全调用（视项目需求）。

---

## 建议修复（优先级）

1. 新增 `PathChanged` 事件并在 `SelectedPaths` 更新与 `txtPath.TextChanged` 时触发（中）。
2. 在 `txtPath.TextChanged` 中解析路径字符串更新 `SelectedPaths`，并提供 `bool ValidatePaths(out string message)` 方法供宿主验证（中）。
3. 将 `;` 分隔替换为 `Environment.NewLine` 或 `Path.PathSeparator`，并确保解析逻辑健壮（低）。
4. 在 `Font` setter 或布局时重新计算 `this.Height` 以保持与内部控件一致（低）。

---

## 建议的单元测试

- 选择单个文件并断言 `SelectedPaths` 与 `Text` 同步。
- 选择多文件并断言 `SelectedPaths` 长度与 `Text` 的解析一致。
- 手动编辑 `Text` 并断言 `SelectedPaths` 更新。
- 验证 `PathChanged` 事件在 UI 与代码修改时都被触发。

_分析者：GitHub Copilot（Raptor mini (Preview) 协助）_
