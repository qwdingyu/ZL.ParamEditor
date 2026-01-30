using System.Windows.Forms;

namespace ZL.ParamEditor
{
    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            // 设置此类支持双缓冲
            this.DoubleBuffered = true;

            // 可选：这些设置可以进一步优化绘制性能
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
    }
}
