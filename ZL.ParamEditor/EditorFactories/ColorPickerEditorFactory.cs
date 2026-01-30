using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 颜色选择器编辑器工厂
    /// </summary>
    public class ColorPickerEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.ColorPicker;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var panel = new Panel
            {
                BorderStyle = BorderStyle.Fixed3D,
                Tag = "ColorPickerValue",
                AutoSize = false,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 28),
                Height = 28
            };
            ApplyTheme(panel, theme);
            SetValue(panel, value, descriptor);
            panel.Click += (sender, e) =>
            {
                using (var dialog = new ColorDialog())
                {
                    dialog.Color = panel.BackColor;
                    if (dialog.ShowDialog() == DialogResult.OK)
                        panel.BackColor = dialog.Color;
                }
            };
            return panel;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            if (control is Panel panel)
                return ColorTranslator.ToHtml(panel.BackColor);
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is Panel panel)
            {
                if (value is Color color)
                    panel.BackColor = color;
                else if (value is string text)
                    panel.BackColor = ColorTranslator.FromHtml(text);
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is Panel panel)
                panel.BackColorChanged += handler;
        }
    }

}
