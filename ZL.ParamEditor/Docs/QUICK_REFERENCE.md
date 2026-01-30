# ZL.ParamEditor - 快速参考指南

## 📌 命名空间映射

```
ZL.ParamEditor
├── Core/
│   ├── ThemeConfiguration (主题)
│   ├── ValidationFramework (验证)
│   └── ParameterEditorEvents (事件)
├── EditorFactories/
│   └── ControlEditorFactory (工厂)
└── ParameterValidatorManager (验证管理)
    └── ParameterStateTracker (状态管理)
```

---

## 🎨 主题系统速查

### 快速创建编辑器

```csharp
// 1. 使用预设主题（推荐）
var editor = GenericParameterEditorConfig.CreateDark();
var editor = GenericParameterEditorConfig.CreateDefault();
var editor = GenericParameterEditorConfig.CreateBlue();
var editor = GenericParameterEditorConfig.CreateGreen();

// 2. 使用流式API
var editor = GenericParameterEditorConfig.CreateBuilder()
    .WithTheme(ThemeConfiguration.CreateDark())
    .Configure(e => e.Dock = DockStyle.Fill)
    .Build();

// 3. 创建自定义主题
var customTheme = ThemeConfiguration.CreateCustom(
    "My Theme",
    Color.White,
    Color.Black,
    new Font("Arial", 10f)
);
var editor = GenericParameterEditorConfig.CreateWithTheme(customTheme);
```

### 主题颜色属性

```csharp
var theme = ThemeConfiguration.CreateDark();
theme.BackgroundColor           // 背景色
theme.ForegroundColor           // 文字色
theme.ErrorBackgroundColor      // 错误背景
theme.ErrorForegroundColor      // 错误文字
theme.WarningBackgroundColor    // 警告背景
theme.WarningForegroundColor    // 警告文字
theme.RequiredFieldMarkerColor  // 必填标记色
theme.BorderColor               // 边框色
theme.DisabledBackgroundColor   // 禁用背景
theme.DisabledForegroundColor   // 禁用文字
```

### 主题应用

```csharp
// 应用主题
editor.ApplyTheme(theme);

// 快速切换
editor.ApplyDarkTheme();
editor.ApplyBlueTheme();
editor.ApplyGreenTheme();
editor.ApplyDefaultTheme();

// 获取当前主题
var current = editor.GetCurrentTheme();
```

---

## ✔️ 验证框架速查

### 快速验证

```csharp
// 1. 单个验证
var validator = new RequiredFieldValidator();
var result = validator.Validate(value, descriptor);
if (!result.IsValid)
    MessageBox.Show(result.ErrorMessage);

// 2. 链式验证
var validator = new CompositeValidator()
    .Add(new RequiredFieldValidator())
    .Add(new RangeValidator())
    .Add(new RegexValidator());
var result = validator.Validate(value, descriptor);

// 3. 自定义验证
var validator = new DelegateValidator(
    (value, descriptor) => {
        if (value is int v && v < 0)
            return ValidationResult.Failure("不能为负数");
        return ValidationResult.Success();
    },
    "Positive Number Validator"
);
```

### 验证结果

```csharp
var result = validator.Validate(value, descriptor);
result.IsValid              // 验证成功
result.HasError             // 有错误
result.HasWarning           // 有警告
result.Status               // 状态（Valid/Invalid/Warning）
result.ErrorMessage         // 错误消息
result.ErrorCode            // 错误代码（用于i18n）
result.WarningMessage       // 警告消息
result.Metadata             // 附加数据
```

### 验证管理器

```csharp
var manager = new ParameterValidatorManager();

// 注册全局验证器
manager.RegisterGlobalValidator(new RequiredFieldValidator());

// 注册特定参数验证器
manager.RegisterParameterValidator("Email", emailValidator);

// 验证单个参数
var result = manager.ValidateParameter("Email", value, descriptor);

// 验证多个参数
var results = manager.ValidateParameters(values, descriptors);
var allValid = manager.AreAllValid(results);
var failed = manager.GetFailedParameters(results);
```

---

## 🏭 编辑器工厂速查

### 获取工厂

```csharp
var factory = ControlEditorFactoryRegistry.Get(EditorType.Text);
if (ControlEditorFactoryRegistry.HasFactory(EditorType.Number))
    // 支持数字编辑器
```

### 创建控件

```csharp
var theme = ThemeConfiguration.CreateDark();
var control = factory.CreateControl(descriptor, initialValue, theme);
```

### 获取/设置值

```csharp
var value = factory.GetValue(control, descriptor);
factory.SetValue(control, newValue, descriptor);
```

### 钩接事件

```csharp
factory.HookValueChanged(control, (sender, e) =>
{
    Console.WriteLine("值已改变");
});
```

### 创建自定义工厂

```csharp
public class CustomEditorFactory : BaseControlEditorFactory
{
    public override EditorType SupportedEditorType => EditorType.Grid;

    public override Control CreateControl(
        ParameterDescriptor descriptor,
        object value,
        ThemeConfiguration theme)
    {
        var control = new CustomControl();
        ApplyTheme(control, theme);  // 应用主题
        SetValue(control, value, descriptor);
        return control;
    }

    public override object GetValue(Control control, ParameterDescriptor descriptor)
        => (control as CustomControl)?.Value;

    public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
    {
        if (control is CustomControl cc)
            cc.Value = value;
    }

    public override void HookValueChanged(Control control, EventHandler handler)
    {
        if (control is CustomControl cc)
            cc.ValueChanged += handler;
    }
}

// 注册
ControlEditorFactoryRegistry.Register(EditorType.Grid, new CustomEditorFactory());
```

---

## ⚡ 异步与条件表达式速查

### 异步下拉选项

```csharp
// 注册异步选项提供器
AsyncOptionsProviderRegistry.Register("DeviceList", async descriptor =>
{
    await Task.Delay(50); // 模拟异步加载
    return new Dictionary<string, string>
    {
        { "A", "Device A" },
        { "B", "Device B" }
    };
});

// 描述符中指定 OptionsProviderKey
new ParameterDescriptor
{
    Key = "Device",
    DisplayName = "设备",
    Editor = EditorType.Dropdown,
    OptionsProviderKey = "DeviceList"
};
```

### 条件表达式显示

```csharp
new ParameterDescriptor
{
    Key = "AdvancedField",
    DisplayName = "高级参数",
    Editor = EditorType.Text,
    VisibleWhenExpression = "(Mode == 'Expert' || Mode == 'Admin') && Enable == 'true'"
};
```

```csharp
// 支持 in 语法
new ParameterDescriptor
{
    Key = "TuneMode",
    DisplayName = "调参模式",
    Editor = EditorType.Text,
    VisibleWhenExpression = "Mode in ['Expert','Admin']"
};
```

### 异步验证

```csharp
var ok = await editor.ValidateInputAsync(errorProvider);
if (ok)
{
    editor.ApplyChanges();
}
```

---

## 🧩 新增控件速查

### Slider

```csharp
new ParameterDescriptor
{
    Key = "Level",
    DisplayName = "Level",
    Editor = EditorType.Slider,
    SliderMin = 0,
    SliderMax = 10,
    SliderTickFrequency = 1
};
```

### EnumRadioGroup

```csharp
new ParameterDescriptor
{
    Key = "Mode",
    DisplayName = "Mode",
    Editor = EditorType.EnumRadioGroup,
    RadioGroupColumns = 2,
    Options = new Dictionary<string, string>
    {
        { "A", "Option A" },
        { "B", "Option B" }
    }
};
```

### TimeSpanPicker

```csharp
new ParameterDescriptor
{
    Key = "Delay",
    DisplayName = "Delay",
    Editor = EditorType.TimeSpanPicker,
    TimeSpanMin = TimeSpan.FromSeconds(1),
    TimeSpanMax = TimeSpan.FromMinutes(5),
    TimeSpanFormat = "c"
};
```

### MaskedText

```csharp
new ParameterDescriptor
{
    Key = "Phone",
    DisplayName = "Phone",
    Editor = EditorType.MaskedText,
    MaskPattern = "000-000-0000",
    MaskPromptChar = "_"
};
```

### FileMultiSelect

```csharp
new ParameterDescriptor
{
    Key = "Files",
    DisplayName = "Input Files",
    Editor = EditorType.FileMultiSelect,
    AllowMultiSelect = true,
    FileDialogFilter = "All files (*.*)|*.*"
};
```

### Grid（空数据兜底）

```csharp
new ParameterDescriptor
{
    Key = "SensorGrid",
    DisplayName = "Sensors",
    Editor = EditorType.Grid,
    GridItemType = typeof(SensorSpec),
    GridColumns = new List<GridColumnDescriptor>
    {
        new GridColumnDescriptor { HeaderText = "Name", DataPropertyName = "Name" },
        new GridColumnDescriptor { HeaderText = "Min", DataPropertyName = "Min" },
        new GridColumnDescriptor { HeaderText = "Max", DataPropertyName = "Max" }
    }
};
```

---

## 📊 事件类型速查

### ValidationStatus

```csharp
ValidationStatus.Valid      // 验证通过
ValidationStatus.Invalid    // 验证失败
ValidationStatus.Warning    // 验证警告
```

### 创建验证结果

```csharp
ValidationResult.Success()                      // 成功
ValidationResult.Success("警告信息")            // 带警告的成功
ValidationResult.Failure("错误信息")            // 失败
ValidationResult.Failure("错误", "ERROR_CODE")  // 带错误码的失败
ValidationResult.WithWarning("警告信息")        // 纯警告
```

### 事件参数

```csharp
// ParameterEventArgs (基类)
eventArgs.ParameterDescriptor    // 参数描述符
eventArgs.ParameterKey           // 参数键
eventArgs.ParameterDisplayName   // 参数显示名

// ParameterChangedEventArgs
eventArgs.OldValue               // 旧值
eventArgs.NewValue               // 新值
eventArgs.Cancel                 // 是否取消改变

// ValidationErrorEventArgs
eventArgs.ValidationResult       // 验证结果
eventArgs.Value                  // 当前值
eventArgs.Handled                // 是否已处理

// ApplyingChangesEventArgs
eventArgs.ChangedParameterCount  // 改变数量
eventArgs.Cancel                 // 是否取消应用
```

---

## 💾 状态管理速查

### 记录改变

```csharp
var tracker = new ParameterStateTracker();
tracker.RecordChange("FieldName", oldValue, newValue);
```

### 撤销/重做

```csharp
if (tracker.CanUndo)
{
    var state = tracker.Undo();
    // state.ParameterKey, state.OldValue, state.NewValue
}

if (tracker.CanRedo)
{
    var state = tracker.Redo();
}
```

### 查询状态

```csharp
tracker.CanUndo              // 是否可撤销
tracker.CanRedo              // 是否可重做
tracker.UndoStackDepth       // 撤销堆栈深度
tracker.RedoStackDepth       // 重做堆栈深度
tracker.GetCurrentValue("Key")  // 获取当前值
```

### 清除历史

```csharp
tracker.Clear();
```

---

## 🔗 常见组合

### 完整的参数编辑流程

```csharp
// 1. 创建编辑器
var editor = GenericParameterEditorConfig.CreateBuilder()
    .WithTheme(ThemeConfiguration.CreateDark())
    .Build();

// 2. 创建验证管理器
var validatorManager = new ParameterValidatorManager();
validatorManager.RegisterGlobalValidator(new RequiredFieldValidator());

// 3. 创建状态跟踪器
var stateTracker = new ParameterStateTracker();

// 4. 定义参数和数据
var descriptors = new List<ParameterDescriptor> { ... };
var data = new Dictionary<string, object> { ... };

// 5. 绑定编辑器
editor.Bind(data, descriptors, UserRole.Engineer);

// 6. 保存前验证
if (saveButtonClicked)
{
    var results = validatorManager.ValidateParameters(data, descriptors);
    if (validatorManager.AreAllValid(results))
    {
        editor.ApplyChanges();
        // 保存数据
    }
}

// 7. 支持撤销
if (undoButtonClicked)
{
    if (stateTracker.CanUndo)
        stateTracker.Undo();
}
```

---

## 🎯 使用建议

### ✅ 推荐做法

- 使用 `ThemeConfiguration` 而非直接设置颜色属性
- 链式组合验证器而非编写复杂的验证方法
- 使用工厂模式添加新编辑器类型
- 为复杂表单使用状态跟踪器
- 使用流式 API 构建编辑器

### ❌ 避免做法

- 不要直接修改 `_backColor`, `_fontColor` 等属性
- 不要在编辑器中硬编码验证逻辑
- 不要在 `GenericParameterEditor` 中添加新编辑器类型支持
- 不要创建无限多层的编辑器嵌套
- 不要忽视错误码国际化

---

## 📚 相关文档

- `ARCHITECTURE_ANALYSIS.md` - 详细的架构分析
- `IMPROVEMENT_GUIDE.md` - 完整的功能指南
- `IMPLEMENTATION_SUMMARY.md` - 实施详情

---

**提示：此文档保持更新。最后更新：2026-01-16**
