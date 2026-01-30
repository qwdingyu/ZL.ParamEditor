using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{
    /// <summary>
    /// 网格编辑器工厂
    /// </summary>
    public class GridEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Grid;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var editor = new GridParameterEditor ();
            // GridParameterEditor 自身需要管理好 AutoSize 和 GetPreferredSize
            // 确保 GridParameterEditor 的构造函数或设计器中设置了 AutoSize = true 和 AutoSizeMode = GrowAndShrink
            // 如果 GridParameterEditor 内部有 DataGridView，DataGridVIew 的高度尤其需要关注。
            // 建议：在 GridParameterEditor 中设置其 MinimumSize 或重写 GetPreferredSize。
            editor.AutoSize = true;
            editor.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            ApplyTheme(editor, theme);
            SetValue(editor, value, descriptor);
            return editor;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is GridParameterEditor editor ? editor.GetValues() : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is GridParameterEditor editor)
            {
                var itemType = ResolveItemType(value, descriptor);
                var dataSource = NormalizeEnumerable(value);
                editor.BindData(dataSource, itemType, descriptor.GridColumns);
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is GridParameterEditor editor)
                editor.ValueChanged += handler;
        }

        private Type ResolveItemType(object value, ParameterDescriptor descriptor)
        {
            if (descriptor != null)
            {
                if (descriptor.GridItemType != null)
                    return descriptor.GridItemType;
                if (!string.IsNullOrWhiteSpace(descriptor.GridItemTypeName))
                {
                    var type = Type.GetType(descriptor.GridItemTypeName, throwOnError: false);
                    if (type != null)
                        return type;
                }
            }

            if (value == null)
                return null;

            var valueType = value.GetType();
            if (valueType.IsGenericType)
                return valueType.GetGenericArguments().FirstOrDefault();

            if (value is IEnumerable enumerable && !(value is string))
            {
                foreach (var item in enumerable)
                {
                    if (item != null)
                        return item.GetType();
                }
            }

            return null;
        }

        private IEnumerable NormalizeEnumerable(object value)
        {
            if (value == null)
                return new List<object>();

            if (value is Newtonsoft.Json.Linq.JArray jArray)
            {
                try
                {
                    var list = jArray.ToObject<List<object>>();
                    return list ?? new List<object>();
                }
                catch
                {
                    return new List<object>();
                }
            }

            if (value is IEnumerable enumerable && !(value is string))
            {
                // 如果传入的是 IList，那么直接返回它，避免不必要的复制，从而支持双向绑定
                if (value is System.Collections.IList)
                    return enumerable;

                var list = new List<object>();
                foreach (var item in enumerable)
                    list.Add(item);
                return list;
            }

            return new List<object>();
        }
    }

}
