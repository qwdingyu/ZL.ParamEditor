using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ZL.ParamEditor.Core;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 单选组编辑器工厂
    /// </summary>
    public class EnumRadioGroupEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.EnumRadioGroup;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var panel = CreateRadioGroupContainer(descriptor, theme);
            ApplyTheme(panel, theme);
            SetValue(panel, value, descriptor);
            return panel;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            foreach (var radio in GetRadioButtons(control))
            {
                if (radio.Checked)
                    return radio.Tag?.ToString();
            }
            return null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            var target = value?.ToString();
            foreach (var radio in GetRadioButtons(control))
            {
                radio.Checked = string.Equals(radio.Tag?.ToString(), target, StringComparison.OrdinalIgnoreCase);
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            foreach (var radio in GetRadioButtons(control))
                radio.CheckedChanged += handler;
        }
        private Control CreateRadioGroupContainer(ParameterDescriptor descriptor, ThemeConfiguration theme) // <-- 修改：接收 theme
        {
            var options = descriptor.Options ?? new Dictionary<string, string>();
            var columns = descriptor.RadioGroupColumns.HasValue && descriptor.RadioGroupColumns.Value > 0
                ? descriptor.RadioGroupColumns.Value
                : options.Count;

            var table = new TableLayoutPanel
            {
                ColumnCount = Math.Max(columns, 1),
                AutoSize = false,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill,
                MinimumSize = new Size(0, 0),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };

            for (var i = 0; i < table.ColumnCount; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / table.ColumnCount));

            var index = 0;
            var rowHeights = new List<int>();
            foreach (var option in options)
            {
                var row = index / table.ColumnCount;
                if (row >= table.RowCount)
                {
                    table.RowCount = row + 1;
                    table.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
                    rowHeights.Add(0);
                }
                var radio = new RadioButton
                {
                    Text = option.Value,
                    Tag = option.Key,
                    AutoSize = true, // 确保 RadioButton 自动调整大小以适应文本
                    // Dock = DockStyle.Left, // <-- 手术点 7b: 移除 DockStyle.Left
                    // RadioButton 在 TableLayoutPanel 中不需要 Dock，让 TableLayoutPanel 自身管理其位置
                    // 如果设置 Dock，可能会干扰 TableLayoutPanel 的 AutoSize 计算
                    Margin = new Padding(3, 3, 3, 3) // 确保有足够边距
                };
                ApplyTheme(radio, theme); // <-- 手术点 7c: 为每个 RadioButton 应用主题，这样字体才能正确影响其 PreferredSize
                radio.UseVisualStyleBackColor = false;
                table.Controls.Add(radio, index % table.ColumnCount, row);

                var preferredHeight = radio.PreferredSize.Height + radio.Margin.Vertical;
                if (preferredHeight > rowHeights[row])
                    rowHeights[row] = preferredHeight;
                index++;
            }

            var totalHeight = 0;
            for (var rowIndex = 0; rowIndex < table.RowCount; rowIndex++)
            {
                var height = rowIndex < rowHeights.Count && rowHeights[rowIndex] > 0 ? rowHeights[rowIndex] : 0;
                table.RowStyles[rowIndex].Height = height;
                totalHeight += height;
            }
            table.MinimumSize = new Size(0, Math.Max(0, totalHeight));
            table.Height = Math.Max(table.Height, totalHeight);
            
            return table;
        }

        private IEnumerable<RadioButton> GetRadioButtons(Control control)
        {
            // 如果 control 是 TableLayoutPanel，其子控件就是 RadioButton
            // 如果 control 是一个 Panel 包含 TableLayoutPanel，那么需要递归
            // 目前 CreateControl 直接返回 TableLayoutPanel，所以一层就够了
            foreach (Control child in control.Controls)
            {
                if (child is RadioButton radio)
                    yield return radio;
                // else if (child.HasChildren) // 如果 TableLayoutPanel 内部还有Panel等，才需要递归
                // {
                //    foreach (var nested in GetRadioButtons(child))
                //        yield return nested;
                // }
            }
        }
    }

}
