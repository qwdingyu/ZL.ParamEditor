using System;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 编辑器控件工厂的接口
    /// </summary>
    public interface IControlEditorFactory
    {
        /// <summary>
        /// 获取工厂支持的编辑器类型
        /// </summary>
        EditorType SupportedEditorType { get; }

        /// <summary>
        /// 创建编辑器控件
        /// </summary>
        /// <param name="descriptor">参数描述符</param>
        /// <param name="value">初始值</param>
        /// <param name="theme">主题配置</param>
        /// <returns>创建的编辑器控件</returns>
        Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme);

        /// <summary>
        /// 获取控件中的值
        /// </summary>
        object GetValue(Control control, ParameterDescriptor descriptor);

        /// <summary>
        /// 设置控件的值
        /// </summary>
        void SetValue(Control control, object value, ParameterDescriptor descriptor);

        /// <summary>
        /// 钩接值改变事件
        /// </summary>
        void HookValueChanged(Control control, EventHandler handler);
    }

}
