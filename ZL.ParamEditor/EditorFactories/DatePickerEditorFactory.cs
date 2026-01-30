using System;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 日期选择器编辑器工厂
    /// </summary>
    public class DatePickerEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.DatePicker;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var dtp = new DateTimePicker { Format = DateTimePickerFormat.Short };
            ApplyTheme(dtp, theme);
            SetValue(dtp, value, descriptor);
            return dtp;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is DateTimePicker dtp ? dtp.Value : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is DateTimePicker dtp && value is DateTime dt)
            {
                dtp.Value = dt;
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is DateTimePicker dtp)
                dtp.ValueChanged += handler;
        }
    }

}
