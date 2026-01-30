using System;

namespace ZL.ParamEditor
{
    /// <summary>
    /// EditorKit 是 GenericParameterEditor 的包装器，负责持有编辑器实例并管理其生命周期（例如安全 Dispose）。
    /// 在框架中用于将 Editor 与更高一级的管理器（ParameterEditorManager）耦合。
    /// </summary>
    public class EditorKit : IDisposable
    {
        /// <summary>
        /// GenericParameterEditor 的实例。
        /// </summary>
        private GenericParameterEditor _editor;
        public GenericParameterEditor Editor
        {
            get => _editor;
            set
            {
                if (_editor != null && _editor != value)
                {
                    try { _editor.Dispose(); } catch { }
                }
                _editor = value ?? throw new ArgumentNullException(nameof(value));
            }
        }
        private bool _disposed = false;
        public EditorKit(GenericParameterEditor editor)
        {
            Editor = editor ?? throw new ArgumentNullException(nameof(editor));
        }
        /// <summary>
        /// 释放由编辑器控件占用的资源。
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 释放托管资源，即 UI 控件
                    // 捕获并吞掉异常，确保 Dispose 总是安全完成，避免在 Dispose 时抛出异常导致上层资源回收中断。
                    try
                    {
                        _editor?.Dispose();
                    }
                    catch { }
                    // 断开对 Editor 的引用，支持重复 Dispose 的幂等性
                    _editor = null;
                }
                _disposed = true;
            }
        }
    }
}
