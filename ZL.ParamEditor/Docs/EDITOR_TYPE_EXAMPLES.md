# EditorType 示例与必填字段

本页只包含新增 EditorType 的最小示例与必填字段说明。

约定：所有编辑器的 Set/Get 接受 string/int/bool 等基础类型，必要时通过 `ValueConverterRegistry` 转换。

## Slider

必填字段：`SliderMin`, `SliderMax`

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

## EnumRadioGroup

必填字段：`Options`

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

## TimeSpanPicker

必填字段：无（建议提供 `TimeSpanMin/TimeSpanMax`）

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

## MaskedText

必填字段：`MaskPattern`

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

## FileMultiSelect

必填字段：无（可选 `FileDialogFilter`）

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

## Grid（空数据兜底）

必填字段：`GridColumns`，空数据时需提供 `GridItemType` 或 `GridItemTypeName`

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

## 异步下拉（最小容错）

当 provider 失败时，控件会显示空列表并继续使用，不阻塞 UI。

```csharp
AsyncOptionsProviderRegistry.Register("ModeProvider", async descriptor =>
{
    await Task.Delay(50);
    return new Dictionary<string, string>
    {
        { "Basic", "Basic" },
        { "Expert", "Expert" }
    };
});
```
