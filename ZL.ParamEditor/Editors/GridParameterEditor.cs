using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace ZL.ParamEditor
{
    /*
     *
{
"command": "AutoSbrSensorCheck",
"description": "自动执行SBR电阻测试的步骤。",
"exposedProperties": [
"Enable",
"StepName",
"TimeoutMs"
],
"parameters": [
{
  "key": "SensorsSpec",
  "displayName": "传感器规格",
  "description": "定义测试中需要监控的各个传感器的上下限规格。",
  "editor": "Grid", // <-- 指定使用我们新的网格编辑器
  "bindingPath": "SensorsSpec", // 绑定到 StepConfig.Parameters["SensorsSpec"]
  "gridColumns": [ // <-- 定义表格的列
    {
      "headerText": "传感器名称",
      "dataPropertyName": "Name"
    },
    {
      "headerText": "下限 (LCL)",
      "dataPropertyName": "LCL"
    },
    {
      "headerText": "上限 (UCL)",
      "dataPropertyName": "UCL"
    },
    {
      "headerText": "单位",
      "dataPropertyName": "Unit"
    }
  ]
}
]
}
     */
    public partial class GridParameterEditor : UserControl
    {
        public event EventHandler ValueChanged;
        private DataGridView dgv;
        private Button btnAdd;
        private Button btnRemove;
        private Type _itemType; // 存储列表中对象的类型，例如 typeof(SensorSpec)
        // 若原始传入的数据源是 IList，该字段持有原始引用以便在 Apply/GetValues 时回写
        private object _originalDataSource;
        public GridParameterEditor()
        {
            InitializeComponent();
        }

        // 使用代码而不是设计器来创建控件，这样更容易分享和复用
        private void InitializeComponent()
        {
            this.dgv = new DataGridView();
            this.btnAdd = new Button();
            this.btnRemove = new Button();
            var panelButtons = new FlowLayoutPanel();

            // DataGridView
            this.dgv.Dock = DockStyle.Fill;
            this.dgv.AllowUserToAddRows = false; // 我们通过按钮来控制添加
            this.dgv.AllowUserToDeleteRows = false; // 我们通过按钮来控制删除
            this.dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.RowHeadersVisible = false; // 隐藏首列（行头），避免视觉干扰
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.RowTemplate.Resizable = DataGridViewTriState.False;
            this.dgv.CellValueChanged += (sender, e) => ValueChanged?.Invoke(this, EventArgs.Empty);
            this.dgv.RowsAdded += (sender, e) => ValueChanged?.Invoke(this, EventArgs.Empty);
            this.dgv.RowsRemoved += (sender, e) => ValueChanged?.Invoke(this, EventArgs.Empty);
            this.dgv.CellValidating += Dgv_CellValidating;
            this.dgv.RowValidating += Dgv_RowValidating;
            this.dgv.MouseWheel += Dgv_MouseWheel;

            // Add Button
            this.btnAdd.Text = "添加";
            this.btnAdd.AutoSize = true;
            this.btnAdd.Click += BtnAdd_Click;

            // Remove Button
            this.btnRemove.Text = "删除";
            this.btnRemove.AutoSize = true;
            this.btnRemove.Click += BtnRemove_Click;

            // Button Panel
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.FlowDirection = FlowDirection.RightToLeft;
            panelButtons.AutoSize = true;
            panelButtons.Controls.Add(this.btnRemove);
            panelButtons.Controls.Add(this.btnAdd);

            this.Controls.Add(this.dgv);
            this.Controls.Add(panelButtons);
            this.Height = 150; // 给一个默认高度
        }

        /// <summary>
        /// 核心方法：初始化编辑器并绑定数据
        /// </summary>
        /// <param name="dataSource">数据源，例如 List<SensorSpec></param>
        /// <param name="itemType">列表中对象的类型，例如 typeof(SensorSpec)</param>
        /// <param name="columns">列定义</param>
        public void BindData(object dataSource, Type itemType, List<GridColumnDescriptor> columns)
        {
            _itemType = itemType;
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            if (columns != null)
            {
                foreach (var colInfo in columns)
                {
                    dgv.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        HeaderText = colInfo.HeaderText,
                        DataPropertyName = colInfo.DataPropertyName
                    });
                }
            }

            if (dataSource is IEnumerable dataList)
            {
                // 若原始数据为 IList，则记录引用并尽量使用基于原始集合的 BindingList
                _originalDataSource = dataSource is System.Collections.IList ? dataSource : null;
                dgv.DataSource = CreateBindingList(dataList, itemType);
            }
        }

        /// <summary>
        /// 获取当前编辑器中的数据
        /// </summary>
        public object GetValues()
        {
            // 如果原始数据源是 IList，我们尽量把当前编辑结果回写到原始集合并返回它（保留原始引用以保持上层语义）
            if (_originalDataSource is System.Collections.IList orig && dgv.DataSource is System.Collections.IList current)
            {
                try
                {
                    // 如果当前引用与原始引用不同，则同步内容
                    if (!ReferenceEquals(orig, current))
                    {
                        orig.Clear();
                        foreach (var item in current)
                        {
                            orig.Add(item);
                        }
                    }
                    return orig;
                }
                catch
                {
                    // 同步失败时回退到返回当前绑定列表
                    return current;
                }
            }

            if (dgv.DataSource is System.Collections.IList list)
            {
                return list;
            }
            return null;
        }

        /// <summary>
        /// 为给定的数据源创建一个可绑定的列表（供 BindData 使用）
        /// 该方法被标记为 internal 以便于单元测试。
        /// </summary>
        internal static System.Collections.IList CreateBindingList(IEnumerable dataList, Type itemType)
        {
            if (dataList is System.ComponentModel.IBindingList bindingListExisting)
                return bindingListExisting;

            if (dataList is System.Collections.IList list && itemType != null)
            {
                try
                {
                    var bindingType = typeof(System.ComponentModel.BindingList<>).MakeGenericType(itemType);
                    var bindingList = (System.Collections.IList)Activator.CreateInstance(bindingType, list);
                    return bindingList;
                }
                catch
                {
                    var fallback = new BindingList<object>();
                    foreach (var item in dataList) fallback.Add(item);
                    return fallback;
                }
            }

            var binding = new BindingList<object>();
            foreach (var item in dataList) binding.Add(item);
            return binding;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (_itemType != null)
            {
                try
                {
                    // 创建一个该类型的新实例并添加到列表中
                    object newItem = Activator.CreateInstance(_itemType);

                    // 如果 DataSource 是非泛型的 IBindingList（例如 BindingList<T> 实现了此接口），优先使用它的 Add 方法
                    if (dgv.DataSource is System.ComponentModel.IBindingList bindingList)
                    {
                        bindingList.Add(newItem);
                    }
                    // 回退到 IList（兼容 List<T>、BindingList<object> 等）
                    else if (dgv.DataSource is System.Collections.IList list)
                    {
                        list.Add(newItem);
                    }
                    else if (dgv.DataSource == null)
                    {
                        // 如果尚未设置 DataSource，则创建一个新的绑定列表并设置回 DataGrid
                        dgv.DataSource = CreateBindingList(new[] { newItem }, _itemType);
                    }

                    // 通知外部值已改变
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法创建新行: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                var rowToRemove = dgv.SelectedRows[0];
                if (!rowToRemove.IsNewRow)
                {
                    dgv.Rows.Remove(rowToRemove);
                }
            }
        }

        private void Dgv_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var column = dgv.Columns[e.ColumnIndex];
            if (!IsMinColumn(column) && !IsMaxColumn(column))
                return;

            var text = e.FormattedValue?.ToString();
            if (string.IsNullOrWhiteSpace(text))
                return;

            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                dgv.Rows[e.RowIndex].ErrorText = "Min/Max 必须是数字。";
                e.Cancel = true;
            }
            else
            {
                dgv.Rows[e.RowIndex].ErrorText = string.Empty;
            }
        }

        private void Dgv_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgv.Rows[e.RowIndex];
            if (row.IsNewRow)
                return;

            double? minValue = null;
            double? maxValue = null;

            foreach (DataGridViewCell cell in row.Cells)
            {
                var column = dgv.Columns[cell.ColumnIndex];
                if (!IsMinColumn(column) && !IsMaxColumn(column))
                    continue;

                var text = cell.Value?.ToString();
                if (string.IsNullOrWhiteSpace(text))
                    continue;

                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                    continue;

                if (IsMinColumn(column))
                    minValue = parsed;
                if (IsMaxColumn(column))
                    maxValue = parsed;
            }

            if (minValue.HasValue && maxValue.HasValue && minValue.Value > maxValue.Value)
            {
                row.ErrorText = "Min 不能大于 Max。";
                e.Cancel = true;
            }
            else if (!string.IsNullOrEmpty(row.ErrorText))
            {
                row.ErrorText = string.Empty;
            }
        }

        private bool IsMinColumn(DataGridViewColumn column)
        {
            var key = (column?.DataPropertyName ?? column?.HeaderText ?? string.Empty).Trim();
            return key.Equals("Min", StringComparison.OrdinalIgnoreCase)
                || key.Equals("MinValue", StringComparison.OrdinalIgnoreCase)
                || key.Equals("LCL", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsMaxColumn(DataGridViewColumn column)
        {
            var key = (column?.DataPropertyName ?? column?.HeaderText ?? string.Empty).Trim();
            return key.Equals("Max", StringComparison.OrdinalIgnoreCase)
                || key.Equals("MaxValue", StringComparison.OrdinalIgnoreCase)
                || key.Equals("UCL", StringComparison.OrdinalIgnoreCase);
        }

        private void Dgv_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e is HandledMouseEventArgs handled)
                handled.Handled = true;

            var parent = FindScrollableParent();
            if (parent == null)
                return;

            var newValue = parent.VerticalScroll.Value - e.Delta;
            newValue = Math.Max(parent.VerticalScroll.Minimum,
                Math.Min(parent.VerticalScroll.Maximum - parent.VerticalScroll.LargeChange + 1, newValue));
            parent.VerticalScroll.Value = newValue;
            parent.PerformLayout();
        }

        private ScrollableControl FindScrollableParent()
        {
            Control current = Parent;
            while (current != null)
            {
                if (current is ScrollableControl scrollable && scrollable.AutoScroll)
                    return scrollable;
                current = current.Parent;
            }
            return null;
        }
    }
}
