using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZL.ParamEditor
{
    /// <summary>
    /// 存放整个应用程序中统一的UI布局常量，消除魔法数字。
    /// </summary>
    public static class UIConstants
    {
        // --- 间距与边距 (Paddings and Margins) ---

        /// <summary>
        /// GroupBox与其父容器或其他GroupBox之间的外边距。
        /// 提供呼吸空间，避免控件紧贴。
        /// </summary>
        public static readonly Padding GroupMargin = new Padding(10, 10, 10, 0);

        /// <summary>
        /// GroupBox边框与其内部控件之间的内边距。
        /// </summary>
        public static readonly Padding GroupPadding = new Padding(10, 5, 10, 10);

        /// <summary>
        /// 通用编辑控件（如TextBox, NumericUpDown）的边距。
        /// </summary>
        public static readonly Padding ControlMargin = new Padding(1, 1, 1, 1);


        // --- 尺寸 (Sizes) ---

        /// <summary>
        /// GroupBox的最小宽度，相对于其父容器。
        /// 这里的 -40 是为了在有滚动条时也能保持美观。
        /// </summary>
        public const int GroupBoxMinimumWidthOffset = 40;
    }

}
