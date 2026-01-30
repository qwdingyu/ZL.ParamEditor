using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{
    public class ScheduleEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Schedule;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var control = new ScheduleEditorControl();
            ApplyTheme(control, theme);
            control.ApplyTheme(theme);
            SetValue(control, value, descriptor);
            return control;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            if (control is ScheduleEditorControl sec)
                return sec.GetEntries();
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is ScheduleEditorControl sec)
            {
                if (value is Newtonsoft.Json.Linq.JArray jArray)
                {
                    var values = jArray.ToObject<List<string>>();
                    sec.SetEntries(values);
                    return;
                }
                if (value is System.Collections.IEnumerable enumerable && !(value is string))
                {
                    var list = new List<string>();
                    foreach (var item in enumerable)
                        list.Add(item?.ToString() ?? string.Empty);
                    sec.SetEntries(list);
                    return;
                }
                if (value is string s)
                {
                    sec.SetEntries(new[] { s });
                    return;
                }
                sec.SetEntries(null);
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is ScheduleEditorControl sec)
                sec.ValueChanged += handler;
        }
    }
}

