using System;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ZL.ParamEditor.Utilities;

namespace ZL.ParamEditor.EditorFactories
{
    public class IPAddressEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.IPAddress;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var txt = new TextBox { Width = 200 };
            ApplyTheme(txt, theme);

            // capture default background to restore when valid
            var defaultBack = txt.BackColor;

            var tip = new ToolTip();

            txt.TextChanged += (s, e) =>
            {
                try
                {
                    var text = txt.Text?.Trim();
                    if (IpAddressValidator.Validate(text, out var error))
                    {
                        txt.BackColor = defaultBack;
                        tip.Hide(txt);
                    }
                    else
                    {
                        txt.BackColor = System.Drawing.Color.LightPink;
                        tip.Show(error ?? "Invalid IP", txt, 2000);
                    }
                }
                catch { }
            };

            SetValue(txt, value, descriptor);
            return txt;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            if (control is TextBox txt)
            {
                var text = txt.Text?.Trim();
                return string.IsNullOrEmpty(text) ? string.Empty : text;
            }
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is TextBox txt)
            {
                txt.Text = value?.ToString() ?? string.Empty;
                try
                {
                    if (IpAddressValidator.Validate(txt.Text?.Trim(), out var error))
                    {
                        txt.BackColor = System.Drawing.SystemColors.Window;
                    }
                    else
                    {
                        txt.BackColor = System.Drawing.Color.LightPink;
                    }
                }
                catch { }
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is TextBox txt)
                txt.TextChanged += handler;
        }
    }
}
