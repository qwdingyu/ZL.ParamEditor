using System;
using System.Windows.Forms;
using ZL.ParamEditor.ConvertKit;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 滑块编辑器工厂
    /// </summary>
    public class SliderEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Slider;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var slider = new TrackBar
            {
                Minimum = descriptor.SliderMin ?? 0,
                Maximum = descriptor.SliderMax ?? 100,
                TickFrequency = descriptor.SliderTickFrequency ?? 1,
                SmallChange = descriptor.SliderSmallChange ?? 1,
                LargeChange = descriptor.SliderLargeChange ?? 5
            };
            ApplyTheme(slider, theme);
            SetValue(slider, value, descriptor);
            return slider;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is TrackBar slider ? slider.Value : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is TrackBar slider)
            {
                var converterName = string.IsNullOrEmpty(descriptor.SliderValueConverterType)
                    ? descriptor.ValueConverterType
                    : descriptor.SliderValueConverterType;
                var converter = ValueConverterRegistry.Get(converterName);
                object valueToSet = converter != null ? converter.Convert(value, null) : value;
                if (int.TryParse(valueToSet?.ToString(), out var intValue))
                    slider.Value = Math.Max(slider.Minimum, Math.Min(slider.Maximum, intValue));
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is TrackBar slider)
                slider.ValueChanged += handler;
        }
    }

}
