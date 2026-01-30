using System;
using System.Globalization;
using System.Windows.Forms;
using ZL.ParamEditor.ConvertKit;

namespace ZL.ParamEditor.EditorFactories
{
    /// <summary>
    /// 数字编辑器工厂
    /// </summary>
    public class NumericEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Number;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var converter = ValueConverterRegistry.Get(descriptor.ValueConverterType);
            var decimalPlaces = (converter != null && descriptor.ValueConverterType == "MillisecondsToSeconds")
                ? 3
                : GetDecimalPlaces(descriptor.Increment ?? 1);
            var minValue = descriptor.MinValue ?? decimal.MinValue;
            var maxValue = descriptor.MaxValue ?? decimal.MaxValue;

            if (converter != null)
            {
                if (descriptor.MinValue.HasValue)
                    minValue = ConvertToDecimal(converter.Convert(descriptor.MinValue.Value, null), minValue);
                if (descriptor.MaxValue.HasValue)
                    maxValue = ConvertToDecimal(converter.Convert(descriptor.MaxValue.Value, null), maxValue);
            }

            var nud = new NumericUpDown
            {
                Minimum = minValue,
                Maximum = maxValue,
                Increment = descriptor.Increment ?? 1,
                DecimalPlaces = decimalPlaces
            };
            ApplyTheme(nud, theme);
            nud.MouseWheel += (sender, e) => { if (e is HandledMouseEventArgs he) he.Handled = true; };
            SetValue(nud, value, descriptor);
            return nud;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is NumericUpDown nud ? nud.Value : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is NumericUpDown nud)
            {
                var converter = ValueConverterRegistry.Get(descriptor.ValueConverterType);
                object valueToSet = converter != null ? converter.Convert(value, null) : value;
                if (decimal.TryParse(valueToSet?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var decValue))
                {
                    nud.Value = Math.Max(nud.Minimum, Math.Min(nud.Maximum, decValue));
                }
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is NumericUpDown nud)
                nud.ValueChanged += handler;
        }

        private int GetDecimalPlaces(decimal increment)
        {
            return BitConverter.GetBytes(decimal.GetBits(increment)[3])[2];
        }

        private decimal ConvertToDecimal(object value, decimal fallback)
        {
            if (value == null)
                return fallback;

            return decimal.TryParse(value.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var result) ? result : fallback;
        }
    }

}
