using System;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{
    /// <summary>
    /// 基础编辑器工厂的抽象类
    /// </summary>
    public abstract class BaseControlEditorFactory : IControlEditorFactory
    {
        public abstract EditorType SupportedEditorType { get; }

        public abstract Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme);

        public abstract object GetValue(Control control, ParameterDescriptor descriptor);

        public abstract void SetValue(Control control, object value, ParameterDescriptor descriptor);

        public abstract void HookValueChanged(Control control, EventHandler handler);

        /// <summary>
        /// 应用主题到控件
        /// </summary>
        protected void ApplyTheme(Control control, Core.ThemeConfiguration theme)
        {
            if (theme != null)
            {
                control.BackColor = theme.BackgroundColor;
                control.ForeColor = theme.ForegroundColor;
                if (theme.CustomFont != null)
                    control.Font = theme.CustomFont;
            }
        }
    }

}
