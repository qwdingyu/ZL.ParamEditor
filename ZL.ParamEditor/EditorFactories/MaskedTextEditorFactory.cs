using System;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{
    /// <summary>
    /// MaskedText 编辑器工厂
    /// </summary>
    public class MaskedTextEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.MaskedText;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var masked = new MaskedTextBox
            {
                Mask = descriptor.MaskPattern ?? string.Empty
            };
            if (!string.IsNullOrEmpty(descriptor.MaskPromptChar))
                masked.PromptChar = descriptor.MaskPromptChar[0];
            ApplyTheme(masked, theme);
            SetValue(masked, value, descriptor);
            return masked;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is MaskedTextBox masked ? masked.Text : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is MaskedTextBox masked)
                masked.Text = value?.ToString() ?? string.Empty;
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is MaskedTextBox masked)
                masked.TextChanged += handler;
        }
    }

}
