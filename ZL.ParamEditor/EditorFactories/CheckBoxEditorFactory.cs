using System;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 复选框编辑器工厂
    /// </summary>
    public class CheckBoxEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Checkbox;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var chk = new CheckBox();
            ApplyTheme(chk, theme);
            SetValue(chk, value, descriptor);
            return chk;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is CheckBox chk ? chk.Checked : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is CheckBox chk && bool.TryParse(value?.ToString(), out var boolValue))
                chk.Checked = boolValue;
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is CheckBox chk)
                chk.CheckedChanged += handler;
        }
    }

}
