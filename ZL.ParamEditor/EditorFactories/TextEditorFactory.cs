using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 文本编辑器工厂
    /// </summary>
    public class TextEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Text;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var txt = new TextBox();
            ApplyTheme(txt, theme);
            SetValue(txt, value, descriptor);
            return txt;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is TextBox txt ? txt.Text : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is TextBox txt)
                txt.Text = value?.ToString() ?? string.Empty;
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is TextBox txt)
                txt.TextChanged += handler;
        }
    }

    /// <summary>
    /// 多行文本编辑器工厂
    /// </summary>
    public class MultiLineTextEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.MultiLineText;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var txt = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true
            };
            ApplyTheme(txt, theme);
            SetValue(txt, value, descriptor);
            return txt;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is TextBox txt ? txt.Text : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is TextBox txt)
                txt.Text = value?.ToString() ?? string.Empty;
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is TextBox txt)
                txt.TextChanged += handler;
        }
    }

}
