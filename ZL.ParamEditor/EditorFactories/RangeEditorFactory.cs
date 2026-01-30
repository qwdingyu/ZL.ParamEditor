using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{
    public class RangeEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Range;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var control = new RangeEditorControl();
            ApplyTheme(control, theme);
            SetValue(control, value, descriptor);
            return control;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            if (control is RangeEditorControl rec)
            {
                var r = rec.GetRange();
                return new List<decimal> { r.Min, r.Max };
            }
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (!(control is RangeEditorControl rec)) return;

            decimal min = 0m, max = 0m;
            decimal? increment = descriptor?.Increment;

            if (value is Newtonsoft.Json.Linq.JArray jArray)
            {
                var list = jArray.ToObject<List<decimal>>();
                if (list?.Count >= 2)
                {
                    min = list[0]; max = list[1];
                }
            }
            else if (value is System.Collections.IEnumerable enumerable && !(value is string))
            {
                var list = new List<decimal>();
                foreach (var item in enumerable)
                {
                    if (decimal.TryParse(item?.ToString(), out var d)) list.Add(d);
                }
                if (list.Count >= 2) { min = list[0]; max = list[1]; }
            }
            else if (value is string s)
            {
                var parts = s.Split(new[] { ':', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    decimal.TryParse(parts[0], out min);
                    decimal.TryParse(parts[1], out max);
                }
            }
            else if (value is decimal d)
            {
                min = d; max = d;
            }
            else if (descriptor != null && descriptor.DefaultValue is System.Collections.IEnumerable defEnum && !(descriptor.DefaultValue is string))
            {
                var list = new List<decimal>();
                foreach (var item in defEnum)
                    if (decimal.TryParse(item?.ToString(), out var dd)) list.Add(dd);
                if (list.Count >= 2) { min = list[0]; max = list[1]; }
            }

            // fallback: if descriptor has MinValue/MaxValue
            if (descriptor != null)
            {
                if (descriptor.MinValue.HasValue && min == 0m && max == 0m)
                {
                    min = descriptor.MinValue.Value;
                }
                if (descriptor.MaxValue.HasValue && (max == 0m && min == 0m))
                {
                    max = descriptor.MaxValue.Value;
                }
            }

            // ensure sensible defaults
            if (min == 0m && max == 0m)
            {
                max = 1m;
            }

            rec.SetRange(min, max, increment);
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is RangeEditorControl rec)
                rec.ValueChanged += handler;
        }
    }
}
