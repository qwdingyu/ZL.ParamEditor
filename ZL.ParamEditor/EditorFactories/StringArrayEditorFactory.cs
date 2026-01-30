using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 字符串数组编辑器工厂（多行文本）
    /// </summary>
    public class StringArrayEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.StringArray;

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
            if (control is TextBox txt)
            {
                return txt.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(line => line.Trim())
                    .Where(line => !string.IsNullOrEmpty(line))
                    .ToList();
            }
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is TextBox txt)
            {
                if (value is Newtonsoft.Json.Linq.JArray jArray)
                {
                    var values = jArray.ToObject<List<string>>();
                    txt.Text = string.Join(Environment.NewLine, values ?? new List<string>());
                    return;
                }
                if (value is System.Collections.IEnumerable enumerable && !(value is string))
                {
                    var values = new List<string>();
                    foreach (var item in enumerable)
                        values.Add(item?.ToString());
                    txt.Text = string.Join(Environment.NewLine, values);
                    return;
                }
                txt.Text = value?.ToString() ?? string.Empty;
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is TextBox txt)
                txt.TextChanged += handler;
        }
    }

}
