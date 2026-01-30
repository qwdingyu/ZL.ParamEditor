# ZL.ParamEditor - 改进功能使用指南

本文档介绍了 ZL.ParamEditor 的新增功能和改进，以及如何使用它们。

## 📚 目录

1. [主题系统](#主题系统)
2. [验证框架](#验证框架)
3. [编辑器工厂](#编辑器工厂)
4. [事件系统](#事件系统)
5. [状态管理](#状态管理)
6. [使用示例](#使用示例)
7. [新增控件实践建议](#新增控件实践建议)

---

## 主题系统

### 概述

新的 `ThemeConfiguration` 类提供了集中的主题管理，替代了之前分散的 `_backColor`, `_fontColor`, `_customFont` 属性。

### 预设主题

```csharp
// 使用预设主题
var editor = GenericParameterEditorConfig.CreateDefault();        // 浅色主题
var editor = GenericParameterEditorConfig.CreateDark();           // 深色主题
var editor = GenericParameterEditorConfig.CreateBlue();           // 蓝色主题
var editor = GenericParameterEditorConfig.CreateGreen();          // 绿色主题

// 或者使用扩展方法
var editor = new GenericParameterEditor(Color.White, Color.Black, null);
editor.ApplyDarkTheme();
editor.ApplyBlueTheme();
```

### 自定义主题

```csharp
// 创建自定义主题
var customTheme = ThemeConfiguration.CreateCustom(
    themeName: "My Custom Theme",
    backgroundColor: Color.FromArgb(240, 240, 245),
    foregroundColor: Color.FromArgb(40, 40, 60),
    customFont: new Font("Microsoft YaHei", 10f)
);

var editor = GenericParameterEditorConfig.CreateWithTheme(customTheme);
```

### 高级主题配置

```csharp
// 克隆并修改现有主题
var theme = ThemeConfiguration.CreateDark();
var modifiedTheme = theme.Clone();
modifiedTheme.ErrorBackgroundColor = Color.DarkRed;
modifiedTheme.WarningBackgroundColor = Color.DarkOrange;

editor.ApplyTheme(modifiedTheme);
```

### 流式 API 构建编辑器

```csharp
var editor = GenericParameterEditorConfig.CreateBuilder()
    .WithTheme(ThemeConfiguration.CreateDark())
    .WithBackgroundColor(Color.FromArgb(45, 45, 48))
    .WithForegroundColor(Color.FromArgb(220, 220, 220))
    .WithFont(new Font("Consolas", 10f))
    .Configure(e => e.Dock = DockStyle.Fill)
    .Build();
```

---

## 验证框架

### 概述

新的验证框架提供了强大的参数验证能力，支持链式验证器组合。

### 内置验证器

#### 1. RequiredFieldValidator - 必填字段验证

```csharp
var descriptor = new ParameterDescriptor
{
    Key = "Name",
    DisplayName = "用户名",
    IsRequired = true  // 触发必填验证
};
```

#### 2. RegexValidator - 正则表达式验证

```csharp
var descriptor = new ParameterDescriptor
{
    Key = "Email",
    DisplayName = "电子邮件",
    ValidationRegex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
};
```

#### 3. RangeValidator - 范围验证

```csharp
var descriptor = new ParameterDescriptor
{
    Key = "Age",
    DisplayName = "年龄",
    MinValue = 18,
    MaxValue = 120
};
```

### 组合验证器

```csharp
var validator = new CompositeValidator()
    .Add(new RequiredFieldValidator())
    .Add(new RegexValidator())
    .Add(new RangeValidator());

var result = validator.Validate(userInput, descriptor);
if (!result.IsValid)
{
    MessageBox.Show(result.ErrorMessage, "验证失败");
}
```

### 自定义验证器

```csharp
// 方法1：实现 IParameterValidator 接口
public class EmailValidator : IParameterValidator
{
    public string ValidatorName => "Email Validator";

    public ValidationResult Validate(object value, ParameterDescriptor descriptor)
    {
        string email = value?.ToString() ?? string.Empty;
        if (!email.Contains("@"))
        {
            return ValidationResult.Failure("电子邮件格式不正确", "INVALID_EMAIL");
        }
        return ValidationResult.Success();
    }
}

// 方法2：使用委托验证器
var validator = new DelegateValidator(
    (value, descriptor) =>
    {
        if (value is int age && age < 18)
            return ValidationResult.Failure("必须年满18岁");
        return ValidationResult.Success();
    },
    "Age Validator"
);
```

### 使用验证器管理器

```csharp
var manager = new ParameterValidatorManager();

// 注册全局验证器（应用到所有参数）
manager.RegisterGlobalValidator(new RequiredFieldValidator());

// 注册特定参数的验证器
manager.RegisterParameterValidator("Email", new DelegateValidator(
    (value, descriptor) => {
        string email = value?.ToString() ?? string.Empty;
        if (!email.Contains("@"))
            return ValidationResult.Failure("无效的电子邮件");
        return ValidationResult.Success();
    }
));

// 验证参数
var result = manager.ValidateParameter("Email", userEmail, emailDescriptor);

// 验证多个参数
var values = new Dictionary<string, object>
{
    { "Name", "John" },
    { "Email", "john@example.com" },
    { "Age", 25 }
};

var allResults = manager.ValidateParameters(values, descriptors);
if (!manager.AreAllValid(allResults))
{
    var failed = manager.GetFailedParameters(allResults);
    MessageBox.Show($"验证失败: {string.Join(", ", failed)}");
}
```

---

## 编辑器工厂

### 概述

编辑器工厂模式提供了灵活的控件创建机制，支持扩展新的编辑器类型。

### 内置工厂

```csharp
// 所有编辑器类型都已有对应的工厂
var textFactory = ControlEditorFactoryRegistry.Get(EditorType.Text);
var numberFactory = ControlEditorFactoryRegistry.Get(EditorType.Number);
var dateFactory = ControlEditorFactoryRegistry.Get(EditorType.DatePicker);

var theme = ThemeConfiguration.CreateDark();
var textControl = textFactory.CreateControl(descriptor, initialValue, theme);
```

### 创建自定义编辑器工厂

```csharp
// 创建自定义编辑器工厂
public class JsonEditorFactory : BaseControlEditorFactory
{
    public override EditorType SupportedEditorType => EditorType.Grid; // 暂用

    public override Control CreateControl(ParameterDescriptor descriptor, object value, ThemeConfiguration theme)
    {
        var textBox = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Both,
            Height = 200,
            Font = new Font("Courier New", 10f)
        };

        if (value is string json)
            textBox.Text = PrettyPrintJson(json);

        return textBox;
    }

    public override object GetValue(Control control, ParameterDescriptor descriptor)
    {
        return control is TextBox tb ? tb.Text : null;
    }

    public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
    {
        if (control is TextBox tb && value is string json)
            tb.Text = json;
    }

    public override void HookValueChanged(Control control, EventHandler handler)
    {
        if (control is TextBox tb)
            tb.TextChanged += handler;
    }

    private string PrettyPrintJson(string json)
    {
        // JSON格式化逻辑
        return json;
    }
}

// 注册自定义工厂
ControlEditorFactoryRegistry.Register(EditorType.Grid, new JsonEditorFactory());
```

---

## 事件系统

### 概述

新的事件系统提供了参数编辑生命周期的更细粒度控制。

### 事件类型

#### 1. ParameterChangedEventArgs

```csharp
// 参数值改变前可以拦截
public class ParameterChangedEventArgs : ParameterEventArgs
{
    public object OldValue { get; set; }
    public object NewValue { get; set; }
    public bool Cancel { get; set; }  // 设置为true可以取消这次改变
}
```

#### 2. ValidationErrorEventArgs

```csharp
public class ValidationErrorEventArgs : ParameterEventArgs
{
    public ValidationResult ValidationResult { get; set; }
    public object Value { get; set; }
    public bool Handled { get; set; }
}
```

#### 3. ApplyingChangesEventArgs

```csharp
public class ApplyingChangesEventArgs : EventArgs
{
    public int ChangedParameterCount { get; set; }
    public bool Cancel { get; set; }
}
```

### 使用事件（未来版本）

```csharp
// 这些事件将在下一个版本中集成到 GenericParameterEditor
editor.ParameterChanged += (sender, e) =>
{
    Console.WriteLine($"参数 {e.ParameterDisplayName} 从 {e.OldValue} 改为 {e.NewValue}");

    // 可以在这里进行额外的处理
    if (e.NewValue is int value && value < 0)
    {
        e.Cancel = true; // 取消这次改变
    }
};

editor.ValidationError += (sender, e) =>
{
    MessageBox.Show(e.ValidationResult.ErrorMessage);
    e.Handled = true;
};

editor.ApplyingChanges += (sender, e) =>
{
    Console.WriteLine($"即将应用 {e.ChangedParameterCount} 个参数的改变");
};
```

---

## 状态管理

### 参数状态跟踪器

用于跟踪参数值的改变，支持撤销/重做功能。

```csharp
var tracker = new ParameterStateTracker();

// 记录参数改变
tracker.RecordChange("Name", oldValue: "John", newValue: "Jane");
tracker.RecordChange("Age", oldValue: 25, newValue: 26);

// 检查是否可以撤销/重做
if (tracker.CanUndo)
{
    var state = tracker.Undo();
    Console.WriteLine($"撤销: {state.ParameterKey} 从 {state.NewValue} 恢复为 {state.OldValue}");
}

if (tracker.CanRedo)
{
    var state = tracker.Redo();
    Console.WriteLine($"重做: {state.ParameterKey} 改为 {state.NewValue}");
}

// 查看历史
Console.WriteLine($"可撤销次数: {tracker.UndoStackDepth}");
Console.WriteLine($"可重做次数: {tracker.RedoStackDepth}");
```

---

## 使用示例

### 完整示例：构建参数编辑表单

```csharp
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ZL.ParamEditor;
using ZL.ParamEditor.Core;

public class ParameterEditForm : Form
{
    private GenericParameterEditor _editor;
    private ParameterValidatorManager _validatorManager;
    private ParameterStateTracker _stateTracker;
    private Button _btnSave;
    private Button _btnCancel;
    private Button _btnUndo;
    private Button _btnRedo;

    public ParameterEditForm()
    {
        InitializeComponent();
        SetupEditor();
        SetupValidators();
        SetupEventHandlers();
    }

    private void InitializeComponent()
    {
        this.Text = "参数编辑器";
        this.Width = 600;
        this.Height = 500;

        // 创建编辑器
        _editor = GenericParameterEditorConfig.CreateBuilder()
            .WithTheme(ThemeConfiguration.CreateBlue())
            .Build();
        _editor.Dock = DockStyle.Fill;
        this.Controls.Add(_editor);

        // 创建按钮面板
        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            Padding = new Padding(10)
        };

        _btnSave = new Button { Text = "保存", Width = 100 };
        _btnCancel = new Button { Text = "取消", Width = 100 };
        _btnUndo = new Button { Text = "撤销", Width = 100 };
        _btnRedo = new Button { Text = "重做", Width = 100 };

        buttonPanel.Controls.Add(_btnSave);
        buttonPanel.Controls.Add(_btnCancel);
        buttonPanel.Controls.Add(_btnUndo);
        buttonPanel.Controls.Add(_btnRedo);

        this.Controls.Add(buttonPanel);
    }

    private void SetupEditor()
    {
        _stateTracker = new ParameterStateTracker();

        // 定义参数
        var descriptors = new List<ParameterDescriptor>
        {
            new ParameterDescriptor
            {
                Key = "UserName",
                DisplayName = "用户名",
                Editor = EditorType.Text,
                IsRequired = true,
                ValidationRegex = @"^[a-zA-Z0-9_]{3,20}$"
            },
            new ParameterDescriptor
            {
                Key = "Email",
                DisplayName = "电子邮件",
                Editor = EditorType.Text,
                IsRequired = true
            },
            new ParameterDescriptor
            {
                Key = "Age",
                DisplayName = "年龄",
                Editor = EditorType.Number,
                MinValue = 18,
                MaxValue = 120
            },
            new ParameterDescriptor
            {
                Key = "Active",
                DisplayName = "是否激活",
                Editor = EditorType.Checkbox
            }
        };

        // 准备数据源
        var data = new Dictionary<string, object>
        {
            { "UserName", "john_doe" },
            { "Email", "john@example.com" },
            { "Age", 30 },
            { "Active", true }
        };

        // 绑定编辑器
        _editor.Bind(data, descriptors, UserRole.Engineer);
    }

    private void SetupValidators()
    {
        _validatorManager = new ParameterValidatorManager();

        // 添加自定义电子邮件验证器
        var emailValidator = new DelegateValidator(
            (value, descriptor) =>
            {
                string email = value?.ToString() ?? string.Empty;
                if (!email.Contains("@"))
                    return ValidationResult.Failure("电子邮件格式不正确", "INVALID_EMAIL_FORMAT");
                return ValidationResult.Success();
            },
            "Email Validator"
        );

        _validatorManager.RegisterParameterValidator("Email", emailValidator);
    }

    private void SetupEventHandlers()
    {
        _editor.ValueChanged += (sender, e) =>
        {
            // 记录改变以支持撤销/重做
            // 这里需要获取旧值和新值
        };

        _btnSave.Click += (sender, e) =>
        {
            // 验证所有参数
            var values = new Dictionary<string, object>
            {
                { "UserName", "john_doe" },
                { "Email", "john@example.com" },
                { "Age", 30 },
                { "Active", true }
            };

            var validationResults = _validatorManager.ValidateParameters(
                values,
                _editor.GetDescriptors() // 需要添加此方法
            );

            if (_validatorManager.AreAllValid(validationResults))
            {
                _editor.ApplyChanges();
                MessageBox.Show("保存成功");
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                var failed = _validatorManager.GetFailedParameters(validationResults);
                MessageBox.Show($"验证失败: {string.Join(", ", failed)}", "错误");
            }
        };

        _btnCancel.Click += (sender, e) =>
        {
            this.DialogResult = DialogResult.Cancel;
        };

        _btnUndo.Click += (sender, e) =>
        {
            if (_stateTracker.CanUndo)
            {
                _stateTracker.Undo();
                MessageBox.Show("已撤销");
            }
        };

        _btnRedo.Click += (sender, e) =>
        {
            if (_stateTracker.CanRedo)
            {
                _stateTracker.Redo();
                MessageBox.Show("已重做");
            }
        };
    }
}
```

---

## 新增控件实践建议

以下建议适用于新增的 `Slider`、`EnumRadioGroup`、`TimeSpanPicker`、`MaskedText`、`FileMultiSelect`：

1) **保持参数最小化**  
   - 只启用必填字段与核心参数，避免让使用者配置过多细节。  

2) **值类型一致性**  
   - 统一接受 `string/int/bool` 基础类型，必要时通过 `ValueConverterRegistry` 做转换。  

3) **空值与默认值**  
   - 对空值给出明确默认行为，例如 Slider 取 `SliderMin`，RadioGroup 默认不选。  

4) **Grid 空数据兜底**  
   - 空集合时提供 `GridItemType` 或 `GridItemTypeName`，避免运行时类型推断失败。  

5) **异步下拉容错**  
   - provider 失败时显示空列表，不阻塞 UI，必要时提示日志而非弹窗。  

### 主题切换示例

```csharp
// 创建主题切换菜单
var themeMenu = new ToolStripDropDown();
themeMenu.Items.Add("浅色主题", null, (sender, e) =>
{
    _editor.ApplyDefaultTheme();
});
themeMenu.Items.Add("深色主题", null, (sender, e) =>
{
    _editor.ApplyDarkTheme();
});
themeMenu.Items.Add("蓝色主题", null, (sender, e) =>
{
    _editor.ApplyBlueTheme();
});
themeMenu.Items.Add("绿色主题", null, (sender, e) =>
{
    _editor.ApplyGreenTheme();
});
```

---

## 最佳实践

1. **使用主题配置** - 不要直接使用 `_backColor`, `_fontColor` 等属性，而是使用 `ThemeConfiguration`
2. **链式验证** - 使用 `CompositeValidator` 组合多个验证器
3. **状态跟踪** - 对于复杂的表单，使用 `ParameterStateTracker` 提供撤销/重做功能
4. **工厂模式** - 扩展新编辑器类型时，实现 `IControlEditorFactory` 接口
5. **事件处理** - 利用事件系统进行自定义业务逻辑处理

---

## 向后兼容性

所有改进都保持了与现有代码的向后兼容性：

- ✓ 原有的 `_backColor`, `_fontColor`, `_customFont` 仍然可用
- ✓ 现有的验证逻辑仍然有效
- ✓ 所有新功能是可选的

---

## 版本信息

- 框架版本：2.0+
- 最后更新：2026 年 1 月 16 日
- 兼容性：.NET 4.8 和 .NET 7.0+
