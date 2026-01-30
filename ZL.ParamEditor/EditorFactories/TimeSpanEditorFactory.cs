using System;
using System.Windows.Forms;
using ZL.ParamEditor.ConvertKit;

namespace ZL.ParamEditor.EditorFactories
{
    /// <summary>
    /// TimeSpan 编辑器工厂
    /// </summary>
    public class TimeSpanEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.TimeSpanPicker;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var txt = new TextBox();
            ApplyTheme(txt, theme);
            SetValue(txt, value, descriptor);
            return txt;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            if (control is TextBox txt)
            {
                if (TimeSpan.TryParse(txt.Text, out var result))
                {
                    if (descriptor.TimeSpanMin.HasValue && result < descriptor.TimeSpanMin.Value)
                        result = descriptor.TimeSpanMin.Value;
                    if (descriptor.TimeSpanMax.HasValue && result > descriptor.TimeSpanMax.Value)
                        result = descriptor.TimeSpanMax.Value;
                    return result;
                }
                return txt.Text;
            }
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is TextBox txt)
            {
                var converter = ValueConverterRegistry.Get(descriptor.ValueConverterType);
                object valueToSet = converter != null ? converter.Convert(value, null) : value;
                if (valueToSet is TimeSpan span)
                    txt.Text = span.ToString(descriptor.TimeSpanFormat ?? "c");
                else if (valueToSet is IConvertible convertible && !(valueToSet is bool))
                    txt.Text = TimeSpan.FromSeconds(convertible.ToDouble(null)).ToString(descriptor.TimeSpanFormat ?? "c");
                else
                    txt.Text = valueToSet?.ToString() ?? string.Empty;
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is TextBox txt)
                txt.TextChanged += handler;
        }
    }

}
