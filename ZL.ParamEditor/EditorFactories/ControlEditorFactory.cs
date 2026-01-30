using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;
using ZL.ParamEditor.ConvertKit;

namespace ZL.ParamEditor.EditorFactories
{
    
    
    /// <summary>
    /// 控件编辑器工厂注册表
    /// </summary>
    public class ControlEditorFactoryRegistry
    {
        private static readonly Dictionary<EditorType, IControlEditorFactory> _factories =
            new Dictionary<EditorType, IControlEditorFactory>();

        static ControlEditorFactoryRegistry()
        {
            Initialize();
        }

        /// <summary>
        /// 初始化默认工厂
        /// </summary>
        public static void Initialize()
        {
            _factories.Clear();
            Register(EditorType.Text, new TextEditorFactory());
            Register(EditorType.MultiLineText, new MultiLineTextEditorFactory());
            Register(EditorType.Password, new PasswordEditorFactory());
            Register(EditorType.StringArray, new StringArrayEditorFactory());
            Register(EditorType.Number, new NumericEditorFactory());
            Register(EditorType.Checkbox, new CheckBoxEditorFactory());
            Register(EditorType.Dropdown, new DropdownEditorFactory());
            Register(EditorType.FilePath, new FilePathEditorFactory());
            Register(EditorType.FileMultiSelect, new FileMultiSelectEditorFactory());
            Register(EditorType.FolderPath, new FolderPathEditorFactory());
            Register(EditorType.DatePicker, new DatePickerEditorFactory());
            Register(EditorType.ColorPicker, new ColorPickerEditorFactory());
            // 新增：Schedule / IPAddress 编辑器
            Register(EditorType.Range, new RangeEditorFactory());
            Register(EditorType.Schedule, new ScheduleEditorFactory());
            Register(EditorType.IPAddress, new IPAddressEditorFactory());
            Register(EditorType.Grid, new GridEditorFactory());
            Register(EditorType.Slider, new SliderEditorFactory());
            Register(EditorType.EnumRadioGroup, new EnumRadioGroupEditorFactory());
            Register(EditorType.TimeSpanPicker, new TimeSpanEditorFactory());
            Register(EditorType.MaskedText, new MaskedTextEditorFactory());
        }

        /// <summary>
        /// 注册自定义工厂
        /// </summary>
        public static void Register(EditorType editorType, IControlEditorFactory factory)
        {
            if (factory != null)
                _factories[editorType] = factory;
        }

        /// <summary>
        /// 获取指定编辑器类型的工厂
        /// </summary>
        public static IControlEditorFactory Get(EditorType editorType)
        {
            return _factories.TryGetValue(editorType, out var factory) ? factory : null;
        }

        /// <summary>
        /// 检查是否有指定编辑器类型的工厂
        /// </summary>
        public static bool HasFactory(EditorType editorType)
        {
            return _factories.ContainsKey(editorType);
        }
    }
}
