using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 多文件选择编辑器工厂
    /// </summary>
    public class FileMultiSelectEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.FileMultiSelect;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var editor = new FilePathEditor
            {
                IsFolderBrowser = false,
                AllowMultiSelect = descriptor.AllowMultiSelect,
                Filter = descriptor.FileDialogFilter,
                DialogTitle = descriptor.DialogTitle
            };
            editor.AutoSize = true;
            editor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ApplyTheme(editor, theme);
            SetValue(editor, value, descriptor);
            return editor;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            if (control is FilePathEditor editor)
            {
                if (editor.AllowMultiSelect && editor.SelectedPaths != null && editor.SelectedPaths.Length > 0)
                    return editor.SelectedPaths.ToList();

                if (!string.IsNullOrWhiteSpace(editor.Text) && editor.Text.Contains(";"))
                    return editor.Text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(item => item.Trim())
                        .Where(item => !string.IsNullOrEmpty(item))
                        .ToList();

                return editor.Text;
            }
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is FilePathEditor editor)
            {
                if (value is IEnumerable<string> list)
                {
                    var paths = list.Where(item => !string.IsNullOrWhiteSpace(item)).ToList();
                    editor.Text = string.Join(";", paths);
                    return;
                }
                editor.Text = value?.ToString() ?? string.Empty;
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is FilePathEditor editor)
                editor.TextChanged += handler;
        }
    }

}
