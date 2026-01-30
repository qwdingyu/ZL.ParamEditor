using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{
    public class ScheduleEditorControl : UserControl
    {
        private readonly ListBox _list;
        private readonly Button _btnAdd;
        private readonly Button _btnEdit;
        private readonly Button _btnRemove;
        private readonly FlowLayoutPanel _btnPanel; // 声明为 readonly 字段
        private readonly TableLayoutPanel _mainLayout; // 新增：声明主布局容器

        public event EventHandler ValueChanged;

        private static readonly Regex EntryRegex = new Regex(@"^(\d{2}):(\d{2})-(\d{2}):(\d{2})(:.*)?$", RegexOptions.Compiled);

        public ScheduleEditorControl()
        {
            this.AutoSize = false;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.Padding = new Padding(0);
            this.Margin = new Padding(0);
            this.MinimumSize = new Size(0, 120);
            this.Height = 120;

            _list = new ListBox
            {
                Dock = DockStyle.Fill,
                MinimumSize = new Size(0, 90), // 确保列表有足够高度显示多行
                IntegralHeight = false // 允许 ListBox 的高度不完全是项目行的整数倍
            };
            _btnAdd = new Button { Text = "Add", AutoSize = true };
            _btnEdit = new Button { Text = "Edit", AutoSize = true };
            _btnRemove = new Button { Text = "Remove", AutoSize = true };

            _btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false, // 强制横向排列，避免纵向堆叠
                Padding = new Padding(0, 5, 0, 0)
            };
            _btnPanel.Controls.Add(_btnAdd);
            _btnPanel.Controls.Add(_btnEdit);
            _btnPanel.Controls.Add(_btnRemove);
            _btnPanel.Height = Math.Max(_btnAdd.PreferredSize.Height, Math.Max(_btnEdit.PreferredSize.Height, _btnRemove.PreferredSize.Height)) + 6;

            _mainLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Fill, // 主布局容器填充 UserControl
                AutoSize = false,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); // 单列占据所有宽度
            _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // ListBox 占据大部分高度
            _mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, _btnPanel.Height)); // 按钮区固定高度
            _mainLayout.Controls.Add(_list, 0, 0); // ListBox 在第一行第一列
            _mainLayout.Controls.Add(_btnPanel, 0, 1); // 按钮面板在第二行第一列
            // 将主布局容器添加到 UserControl
            Controls.Add(_mainLayout);

            _btnAdd.Click += (s, e) => { AddItem(); };
            _btnEdit.Click += (s, e) => { EditSelected(); };
            _btnRemove.Click += (s, e) => { RemoveSelected(); };
            _list.DoubleClick += (s, e) => EditSelected();
            // --- 确保当 ListBox 内容变化时，通知父容器重新布局 ---
            // 这很重要，因为 ListBox 的尺寸可能随着 Items.Count 变化
            _list.Resize += (s, e) => this.PerformLayout();
            _list.Layout += (s, e) => this.PerformLayout(); // 也可以监听 Layout 事件
        }
        public override Size GetPreferredSize(Size proposedSize)
        {
            var listHeight = Math.Max(_list.MinimumSize.Height, _list.ItemHeight * Math.Max(3, Math.Min(6, _list.Items.Count + 1)) + 6);
            var buttonHeight = Math.Max(_btnPanel.Height, _btnPanel.PreferredSize.Height);
            var requiredHeight = listHeight + buttonHeight + Padding.Vertical + Margin.Vertical;
            requiredHeight = Math.Max(requiredHeight, MinimumSize.Height);

            var requiredWidth = proposedSize.Width > 0
                ? proposedSize.Width
                : Math.Max(_list.PreferredSize.Width, _btnPanel.PreferredSize.Width);
            requiredWidth = Math.Max(requiredWidth, MinimumSize.Width);

            return new Size(requiredWidth, requiredHeight);
        }
        private void AddItem()
        {
            var input = ShowInputDialog(string.Empty);
            if (string.IsNullOrWhiteSpace(input)) return;
            input = input.Trim();
            if (!IsValidEntry(input))
            {
                MessageBox.Show("无效的时间段格式。例: 06:00-22:00 或 06:00-22:00:22", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _list.Items.Add(input);
            OnValueChanged();
            this.PerformLayout();
        }

        private void EditSelected()
        {
            if (_list.SelectedIndex < 0) return;
            var current = _list.SelectedItem?.ToString() ?? string.Empty;
            var input = ShowInputDialog(current);
            if (input == null) return;
            input = input.Trim();
            if (!IsValidEntry(input))
            {
                MessageBox.Show("无效的时间段格式。例: 06:00-22:00 或 06:00-22:00:22", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _list.Items[_list.SelectedIndex] = input;
            OnValueChanged();
            this.PerformLayout();
        }

        private void RemoveSelected()
        {
            if (_list.SelectedIndex < 0) return;
            _list.Items.RemoveAt(_list.SelectedIndex);
            OnValueChanged();
            this.PerformLayout();
        }

        private void OnValueChanged()
        {
            try { ValueChanged?.Invoke(this, EventArgs.Empty); } catch { }
        }

        private bool IsValidEntry(string s)
        {
            var m = EntryRegex.Match(s);
            if (!m.Success) return false;
            if (!int.TryParse(m.Groups[1].Value, out var h1)) return false;
            if (!int.TryParse(m.Groups[2].Value, out var mm1)) return false;
            if (!int.TryParse(m.Groups[3].Value, out var h2)) return false;
            if (!int.TryParse(m.Groups[4].Value, out var mm2)) return false;
            if (h1 < 0 || h1 > 23 || h2 < 0 || h2 > 23) return false;
            if (mm1 < 0 || mm1 > 59 || mm2 < 0 || mm2 > 59) return false;
            return true;
        }

        private string ShowInputDialog(string initial)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Edit Schedule Entry";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Width = 360;
                dlg.Height = 140;
                dlg.MinimizeBox = false;
                dlg.MaximizeBox = false;

                var txt = new TextBox { Dock = DockStyle.Top, Text = initial };
                var help = new Label { Dock = DockStyle.Top, AutoSize = false, Height = 36, Text = "格式: HH:mm-HH:mm 或 HH:mm-HH:mm:Value", TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, AutoSize = true, Anchor = AnchorStyles.Right };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };

                var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
                panel.Controls.Add(ok);
                panel.Controls.Add(cancel);

                dlg.Controls.Add(txt);
                dlg.Controls.Add(help);
                dlg.Controls.Add(panel);
                dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;

                // --- 确保输入框在显示时获得焦点 ---
                dlg.Shown += (sender, e) => { txt.Focus(); };
                var res = dlg.ShowDialog();
                if (res == DialogResult.OK)
                    return txt.Text;
                return null;
            }
        }

        public List<string> GetEntries()
        {
            return _list.Items.Cast<string>().ToList();
        }

        public void SetEntries(IEnumerable<string> entries)
        {
            _list.Items.Clear();
            if (entries == null) return;
            foreach (var e in entries)
            {
                if (e == null) continue;
                var trimmed = e.ToString().Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;
                _list.Items.Add(trimmed);
            }
            this.PerformLayout();
        }
        public void ApplyTheme(Core.ThemeConfiguration theme)
        {
            if (theme != null)
            {
                this.BackColor = theme.BackgroundColor;
                this.ForeColor = theme.ForegroundColor;
                if (theme.CustomFont != null)
                    this.Font = theme.CustomFont;
                // 对内部关键控件应用主题
                _list.BackColor = theme.BackgroundColor;
                _list.ForeColor = theme.ForegroundColor;
                if (theme.CustomFont != null) _list.Font = theme.CustomFont;
                //_btnAdd.BackColor = theme.ButtonBackgroundColor; // 假设按钮有独立主题色
                //_btnAdd.ForeColor = theme.ButtonForegroundColor;
                if (theme.CustomFont != null) _btnAdd.Font = theme.CustomFont;
                //_btnEdit.BackColor = theme.ButtonBackgroundColor;
                //_btnEdit.ForeColor = theme.ButtonForegroundColor;
                if (theme.CustomFont != null) _btnEdit.Font = theme.CustomFont;
                //_btnRemove.BackColor = theme.ButtonBackgroundColor;
                //_btnRemove.ForeColor = theme.ButtonForegroundColor;
                if (theme.CustomFont != null) _btnRemove.Font = theme.CustomFont;
                // _btnPanel 作为一个 FlowLayoutPanel，它的颜色通常继承自父级或不显示
                // 但如果需要，也可以设置 _btnPanel.BackColor = theme.BackgroundColor;
            }
        }
    }
}
