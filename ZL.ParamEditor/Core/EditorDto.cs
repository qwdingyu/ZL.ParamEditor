using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace ZL.ParamEditor
{

    public enum EditorType
    {
        Text,
        Password,
        MultiLineText,
        Number,
        Checkbox,
        Dropdown,
        StringArray,
        Range,
        Schedule,
        IPAddress,
        Grid,
        FilePath,   // 新增：文件路径选择
        FolderPath, // 新增：文件夹路径选择
        DatePicker, // 新增：日期选择
        ColorPicker, // 新增：颜色选择
        Slider,
        EnumRadioGroup,
        TimeSpanPicker,
        MaskedText,
        FileMultiSelect
    }
    public class GridColumnDescriptor
    {
        /// <summary>
        /// 表格中显示的列标题，例如 "传感器名称"。
        /// </summary>
        public string HeaderText { get; set; }

        /// <summary>
        /// 此列绑定到的数据模型属性名，例如 "Name"。必须与 SensorSpec 类中的属性名完全匹配。
        /// </summary>
        public string DataPropertyName { get; set; }
    }
    /// <summary>
    /// 代表一个命令的完整UI元数据，对应一个JSON配置文件。
    /// 好比一张完整的“菜谱卡”。
    /// </summary>
    public class CommandMetadata
    {
        /// <summary>
        /// 命令的唯一标识符，例如 "UserInteractionStep"。
        /// </summary>
        public string Command { get; set; }
        /// <summary>
        /// 对该命令的简短描述。
        /// </summary>
        public string Description { get; set; }
        private List<string> _exposedProperties = new List<string>();
        /// <summary>
        /// 声明此命令需要暴露哪些在 StepConfig 基类中定义的通用属性。
        /// 例如 ["Enable", "TimeoutMs"]。
        /// </summary>
        public List<string> ExposedProperties
        {
            get => _exposedProperties;
            set
            {
                _exposedProperties = value?.Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? new List<string>();
            }
        }
        private List<ParameterDescriptor> _descriptors = new List<ParameterDescriptor>();

        /// <summary>
        /// 此命令特有的参数描述列表。
        /// JsonProperty特性确保JSON文件中的 "parameters" 字段能正确映射到这里。
        /// </summary>
        [JsonProperty("parameters")]
        public List<ParameterDescriptor> Descriptors
        {
            get => _descriptors;
            set
            {
                //_descriptors = value?.DistinctBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToList() ?? new List<ParameterDescriptor>();
                // 使用 GroupBy 和 First 来模拟 DistinctBy 的效果
                _descriptors = value?
                               .GroupBy(p => p.Key, StringComparer.OrdinalIgnoreCase)
                               .Select(group => group.First())
                               .ToList()
                               ?? new List<ParameterDescriptor>();
            }
        }
    }
    public class ParameterDescriptor
    {
        public string Key { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public EditorType Editor { get; set; }
        [DefaultValue(UserRole.Engineer)]
        public UserRole RequiredLevel { get; set; } = UserRole.Engineer;
        public object DefaultValue { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public decimal? Increment { get; set; }
        public string ValidationRegex { get; set; }
        public bool IsRequired { get; set; } = false;
        public Dictionary<string, string> Options { get; set; }
        public string Unit { get; set; }
        public string DependsOn { get; set; }
        public object VisibleWhenValueIs { get; set; }
        public string VisibleWhenExpression { get; set; }
        // P2 NEW: 绑定路径。如果为空，则绑定到 Parameters 字典；否则，绑定到对象的同名属性。
        public string BindingPath { get; set; }

        /// <summary>
        /// 当 Editor 类型为 Grid 时，此属性用于定义表格的列。
        /// </summary>
        public List<GridColumnDescriptor> GridColumns { get; set; }
        /// <summary>
        /// 当 Grid 数据为空时的项类型（优先使用）。
        /// </summary>
        public Type GridItemType { get; set; }
        /// <summary>
        /// 当 Grid 数据为空时的项类型名称（备用）。
        /// </summary>
        public string GridItemTypeName { get; set; }
        /// <summary>
        /// 【新增】指定编辑器控件可见的文本行数。
        /// 对于单行编辑器，此值默认为 1。
        /// 对于多行TextBox，可以设置为 3, 4, 5 等，以动态计算其合适的高度。
        /// </summary>
        public int EditorVisibleLines { get; set; } = 1; // 默认值为1，不影响现有单行
        ///// <summary>
        ///// 【新增】指定用于值转换的转换器类型名称。
        ///// 例如: "MillisecondsToSecondsConverter"
        ///// </summary>
        //[JsonConverter(typeof(TypeNameHandlingConverter))] // 用于支持接口/抽象类的序列化
        //public Type ValueConverterType { get; set; }
        [JsonProperty("ValueConverterType")]
        public string ValueConverterType { get; set; }
        /// <summary>
        /// 用于 FilePath 编辑器，定义文件对话框的过滤器。
        /// 例如: "Text files (*.txt)|*.txt|All files (*.*)|*.*"
        /// </summary>
        public string FileDialogFilter { get; set; }

        /// <summary>
        /// 用于 FilePath 或 FolderPath，定义对话框的标题。
        /// </summary>
        public string DialogTitle { get; set; }

        /// <summary>
        /// 异步选项提供器标识，用于 Dropdown 异步加载选项。
        /// </summary>
        public string OptionsProviderKey { get; set; }

        /// <summary>
        /// Slider 最小值
        /// </summary>
        public int? SliderMin { get; set; }

        /// <summary>
        /// Slider 最大值
        /// </summary>
        public int? SliderMax { get; set; }

        /// <summary>
        /// Slider 刻度频率
        /// </summary>
        public int? SliderTickFrequency { get; set; }

        /// <summary>
        /// Slider 小步进
        /// </summary>
        public int? SliderSmallChange { get; set; }

        /// <summary>
        /// Slider 大步进
        /// </summary>
        public int? SliderLargeChange { get; set; }

        /// <summary>
        /// Slider 值转换器类型（可选）
        /// </summary>
        public string SliderValueConverterType { get; set; }

        /// <summary>
        /// 单选组列数（>0 时启用多列布局）
        /// </summary>
        public int? RadioGroupColumns { get; set; }

        /// <summary>
        /// TimeSpan 格式化字符串
        /// </summary>
        public string TimeSpanFormat { get; set; }

        /// <summary>
        /// TimeSpan 最小值
        /// </summary>
        public TimeSpan? TimeSpanMin { get; set; }

        /// <summary>
        /// TimeSpan 最大值
        /// </summary>
        public TimeSpan? TimeSpanMax { get; set; }

        /// <summary>
        /// MaskedText 的输入掩码
        /// </summary>
        public string MaskPattern { get; set; }

        /// <summary>
        /// MaskedText 的提示字符（例如 '_'）
        /// </summary>
        public string MaskPromptChar { get; set; }

        /// <summary>
        /// 是否允许多文件选择
        /// </summary>
        public bool AllowMultiSelect { get; set; } = true;
    }
}
