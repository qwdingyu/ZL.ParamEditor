using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 文件夹路径编辑器工厂
    /// </summary>
    public class FolderPathEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.FolderPath;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var editor = new FilePathEditor
            {
                IsFolderBrowser = true,
                AllowMultiSelect = false,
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
            return control is FilePathEditor editor ? editor.Text : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is FilePathEditor editor)
                editor.Text = value?.ToString() ?? string.Empty;
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is FilePathEditor editor)
                editor.TextChanged += handler;
        }
    }

}
