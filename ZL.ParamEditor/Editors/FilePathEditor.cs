using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZL.ParamEditor
{
    public partial class FilePathEditor : UserControl
    {
        private TextBox txtPath;
        private Button btnBrowse;
        private TableLayoutPanel tlp;
        /// <summary>
        /// 用于区分是选文件还是文件夹
        /// </summary>
        public bool IsFolderBrowser { get; set; }
        public bool AllowMultiSelect { get; set; }
        public string[] SelectedPaths { get; private set; }
        public string Filter { get; set; }
        public string DialogTitle { get; set; }

        public override string Text
        {
            get => txtPath.Text;
            set => txtPath.Text = value;
        }

        public FilePathEditor()
        {
            // 初始化主布局面板
            tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            // 定义列样式：文本框占满剩余空间，按钮固定宽度
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F)); // 按钮宽度35像素

            // 初始化子控件
            txtPath = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0) };
            btnBrowse = new Button { Text = "...", Dock = DockStyle.Fill, Margin = new Padding(1, 0, 0, 0) }; // Margin微调间距
            btnBrowse.Click += BtnBrowse_Click;

            // 将子控件添加到布局面板的单元格中
            tlp.Controls.Add(txtPath, 0, 0);
            tlp.Controls.Add(btnBrowse, 1, 0);

            // 将布局面板添加到用户控件
            this.Controls.Add(tlp);

            // 确保用户控件的高度由其内容决定，并提供最小高度避免被压缩
            this.AutoSize = false;
            this.MinimumSize = new Size(0, Math.Max(28, txtPath.Height));
            this.Height = Math.Max(this.MinimumSize.Height, txtPath.Height);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var buttonWidth = btnBrowse?.Width > 0 ? btnBrowse.Width : 35;
            var contentHeight = Math.Max(28, txtPath?.PreferredSize.Height ?? 28);
            var width = proposedSize.Width > 0 ? proposedSize.Width : buttonWidth + (txtPath?.PreferredSize.Width ?? 100);
            return new Size(width, contentHeight);
        }
        // 重写 Font 属性，确保字体能传递给子控件
        public override Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                if (txtPath != null) txtPath.Font = value;
                if (btnBrowse != null) btnBrowse.Font = value;
            }
        }
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            if (IsFolderBrowser)
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    dialog.Description = this.DialogTitle ?? "请选择文件夹";
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        txtPath.Text = dialog.SelectedPath;
                    }
                }
            }
            else
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Filter = this.Filter ?? "所有文件 (*.*)|*.*";
                    dialog.Title = this.DialogTitle ?? "请选择文件";
                    dialog.Multiselect = AllowMultiSelect;
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        SelectedPaths = AllowMultiSelect ? dialog.FileNames : new[] { dialog.FileName };
                        txtPath.Text = string.Join(";", SelectedPaths ?? Array.Empty<string>());
                    }
                }
            }
        }
    }
}
