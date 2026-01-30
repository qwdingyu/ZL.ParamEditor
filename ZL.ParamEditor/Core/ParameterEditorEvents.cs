using System;

namespace ZL.ParamEditor.Core
{
    /// <summary>
    /// 参数编辑器事件的基类，包含通用事件数据
    /// </summary>
    public class ParameterEventArgs : EventArgs
    {
        /// <summary>
        /// 触发事件的参数描述符
        /// </summary>
        public ParameterDescriptor ParameterDescriptor { get; set; }

        /// <summary>
        /// 参数的键
        /// </summary>
        public string ParameterKey => ParameterDescriptor?.Key;

        /// <summary>
        /// 参数的显示名称
        /// </summary>
        public string ParameterDisplayName => ParameterDescriptor?.DisplayName;

        public ParameterEventArgs(ParameterDescriptor descriptor)
        {
            ParameterDescriptor = descriptor;
        }
    }

    /// <summary>
    /// 参数值改变事件的事件数据
    /// </summary>
    public class ParameterChangedEventArgs : ParameterEventArgs
    {
        /// <summary>
        /// 旧值
        /// </summary>
        public object OldValue { get; set; }

        /// <summary>
        /// 新值
        /// </summary>
        public object NewValue { get; set; }

        /// <summary>
        /// 是否取消这次改变
        /// </summary>
        public bool Cancel { get; set; }

        public ParameterChangedEventArgs(ParameterDescriptor descriptor, object oldValue, object newValue)
            : base(descriptor)
        {
            OldValue = oldValue;
            NewValue = newValue;
        }
    }

    /// <summary>
    /// 验证失败事件的事件数据
    /// </summary>
    public class ValidationErrorEventArgs : ParameterEventArgs
    {
        /// <summary>
        /// 验证结果
        /// </summary>
        public ValidationResult ValidationResult { get; set; }

        /// <summary>
        /// 当前的参数值
        /// </summary>
        public object Value { get; set; }

        /// <summary>
        /// 是否已处理此验证错误
        /// </summary>
        public bool Handled { get; set; }

        public ValidationErrorEventArgs(ParameterDescriptor descriptor, object value, ValidationResult validationResult)
            : base(descriptor)
        {
            Value = value;
            ValidationResult = validationResult;
        }
    }

    /// <summary>
    /// 应用改变事件的事件数据
    /// </summary>
    public class ApplyingChangesEventArgs : EventArgs
    {
        /// <summary>
        /// 改变的数量
        /// </summary>
        public int ChangedParameterCount { get; set; }

        /// <summary>
        /// 是否取消应用改变
        /// </summary>
        public bool Cancel { get; set; }

        public ApplyingChangesEventArgs(int changedCount)
        {
            ChangedParameterCount = changedCount;
        }
    }

    /// <summary>
    /// 编辑器初始化完成事件的事件数据
    /// </summary>
    public class EditorInitializedEventArgs : EventArgs
    {
        /// <summary>
        /// 初始化的参数数量
        /// </summary>
        public int ParameterCount { get; set; }

        public EditorInitializedEventArgs(int parameterCount)
        {
            ParameterCount = parameterCount;
        }
    }
}
