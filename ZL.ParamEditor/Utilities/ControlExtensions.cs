using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ZL.ParamEditor
{
    /// <summary>
    /// Control 绘制控制扩展（仅在 Windows 平台生效）。
    ///
    /// 说明：此类使用 Win32 的 SendMessage(WM_SETREDRAW) 来允许在对大量子控件
    /// 进行批量更新时暂停/恢复控件绘制，从而减少闪烁和多次重绘带来的性能开销。
    ///
    /// 安全注意：
    /// - 该方法在非 Windows 平台上为 no-op（不会尝试 P/Invoke），以避免 DllNotFoundException。
    /// - 在调用之前，应确保控件的 Handle 已创建（Control.IsHandleCreated）；如果句柄不存在，方法会安全返回。
    /// - SuspendDrawing 必须与 ResumeDrawing 成对使用；若中间出现异常可能导致控件长时间处于暂停绘制状态。
    /// </summary>
    public static class ControlExtensions
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x0B;

        /// <summary>
        /// 暂停指定控件的绘制（Windows-only），如果当前不是 Windows 平台或控件尚未创建句柄则为 no-op。
        /// </summary>
        public static void SuspendDrawing(this Control control)
        {
            if (control == null) return;
            // 仅在 Windows 平台上执行 P/Invoke
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;

            // 如果句柄尚未创建，不要强制创建句柄以避免副作用
            if (!control.IsHandleCreated) return;

            try
            {
                SendMessage(control.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            }
            catch
            {
                // 安全吞掉异常：在极少数宿主环境下（例如远程 UI 或受限容器）P/Invoke 可能失败，
                // 我们不希望导致应用崩溃。
            }
        }

        /// <summary>
        /// 恢复控件绘制（Windows-only），并可选择是否立即刷新。
        /// </summary>
        public static void ResumeDrawing(this Control control, bool redraw = true)
        {
            if (control == null) return;
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;

            if (!control.IsHandleCreated) return;

            try
            {
                SendMessage(control.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                if (redraw)
                {
                    control.Refresh();
                }
            }
            catch
            {
                // 吞掉异常，确保 ResumeDrawing 的调用不会抛出导致清理流程中断
            }
        }
    }
}
