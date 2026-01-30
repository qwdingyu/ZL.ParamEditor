
namespace ZL.ParamEditor
{
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using ZL.ParamEditor.ConvertKit;
    using ZL.ParamEditor.Core;
    using ZL.ParamEditor.EditorFactories;

    /// <summary>
    /// Defines the <see cref="GenericParameterEditor" />
    /// </summary>
    public partial class GenericParameterEditor : UserControl
    {
        public event EventHandler? ValueChanged;
        public event EventHandler<ParameterChangedEventArgs> ParameterValueChanged;
        public event EventHandler<ValidationErrorEventArgs> ValidationError;
        public event EventHandler<ApplyingChangesEventArgs> ApplyingChanges;
        public event EventHandler<EditorInitializedEventArgs> EditorInitialized;

        // Helper: 安全触发事件（捕获订阅者异常，防止单个订阅者导致整个 UI 崩溃）
        private void SafeRaiseEvent(EventHandler handler, EventArgs args)
        {
            if (handler == null) return;
            foreach (Delegate d in handler.GetInvocationList())
            {
                try
                {
                    ((EventHandler)d)?.Invoke(this, args);
                }
                catch (Exception ex)
                {
                    // 记录并吞掉异常，避免外部订阅者的错误导致编辑器流程中断
                    Console.WriteLine($"Event handler threw: {ex.Message}");
                }
            }
        }

        private void SafeRaiseEvent<T>(EventHandler<T> handler, T args) where T : EventArgs
        {
            if (handler == null) return;
            foreach (Delegate d in handler.GetInvocationList())
            {
                try
                {
                    ((EventHandler<T>)d)?.Invoke(this, args);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Event handler threw: {ex.Message}");
                }
            }
        }
        private IParameterDataSource _dataSource;
        private List<ParameterDescriptor> _descriptors;
        private UserRole _currentUserRole;
        private readonly Dictionary<string, Control> _controls = new Dictionary<string, Control>();
        private readonly Dictionary<Control, ParameterDescriptor> _controlDescriptors = new Dictionary<Control, ParameterDescriptor>();
        private Panel _contentPanel;
        private readonly List<ParameterRow> _rows = new List<ParameterRow>();
        private readonly Dictionary<string, ParameterRow> _rowsByKey = new Dictionary<string, ParameterRow>(StringComparer.OrdinalIgnoreCase);
        private ThemeConfiguration _theme;
        /// <summary>
        /// 公共的只读属性来获取当前主题
        /// </summary>
        public ThemeConfiguration CurrentTheme => _theme;
        private ParameterValidatorManager _validatorManager;
        private ParameterStateTracker _stateTracker;
        private INotifyPropertyChanged _notifySource;
        private bool _layoutUpdatePending;
        private Timer _layoutTimer;
        private IMessageFilter _mouseWheelFilter;
        private readonly HashSet<DateTimePicker> _openDatePickers = new HashSet<DateTimePicker>();
        private readonly HashSet<DateTimePicker> _registeredDatePickers = new HashSet<DateTimePicker>();
        private ToolTip _sharedToolTip;
        private Control _resizeOwner; // 监控父容器尺寸变化以在恢复窗口或 resize 时触发布局更新
        private int _lastKnownContentWidth = -1; // 用于检测显著宽度变化，避免 layout 闪烁
        private int _immediateRowRenderThreshold = 200; // 超过此阈值将采用分批渲染以减少 UI 卡顿
 
        private const int StandardRowMinHeight = 28;
        private static readonly Padding StandardCellMargin = new Padding(3);
        private const int RowPadding = 6;
        private const int ControlPadding = 6;
        private const int LabelWidth = 120;
        private const int UnitWidth = 50;

        private class ParameterRow
        {
            public ParameterDescriptor Descriptor { get; set; }
            public Label Label { get; set; }
            public Control Editor { get; set; }
            public Label Unit { get; set; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericParameterEditor"/> class.
        /// </summary>
        public GenericParameterEditor(Color backColor, Color fontColor, Font customFont)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.AutoScroll = false;
            this.AutoSize = false;
            _theme = ThemeConfiguration.CreateCustom("Custom Theme", backColor, fontColor, customFont);
            this.BackColor = _theme.BackgroundColor;
            this.ForeColor = _theme.ForegroundColor;
            this.Font = (Font)_theme.CustomFont.Clone();
            _validatorManager = new ParameterValidatorManager();
            _stateTracker = new ParameterStateTracker();
            InitializeContentPanel();
            InitializeLayoutTimer();
            InitializeMouseWheelFilter();
            // Shared tooltip instance to avoid allocating one per label
            _sharedToolTip = new ToolTip();
            SizeChanged += (sender, e) => RequestLayoutUpdate();
        }

        internal void SetTheme(ThemeConfiguration theme)
        {
            if (theme == null)
                return;

            // 释放旧主题的资源
            _theme?.Dispose();
            _theme = theme;
            BackColor = _theme.BackgroundColor;
            ForeColor = _theme.ForegroundColor;
            // 为编辑器自身的字体也克隆一份，因为它也可能被Dispose
            this.Font = (Font)_theme.CustomFont.Clone();
            if (_contentPanel != null)
                _contentPanel.BackColor = _theme.BackgroundColor;
            ApplyThemeToControls();
        }

        private void InitializeContentPanel()
        {
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = _theme.BackgroundColor,
                Padding = new Padding(0)
            };
            _contentPanel.SizeChanged += (sender, e) => RequestLayoutUpdate();
            _contentPanel.HandleCreated += (sender, e) => RequestLayoutUpdate();
            Controls.Add(_contentPanel);
        }

        private void InitializeLayoutTimer()
        {
            _layoutTimer = new Timer { Interval = 60 };
            _layoutTimer.Tick += (sender, args) =>
            {
                _layoutTimer.Stop();
                if (IsHandleCreated && !Disposing && !IsDisposed)
                    PerformCustomLayout();
            };
        }

        private void InitializeMouseWheelFilter()
        {
            if (_mouseWheelFilter != null)
                return;

            _mouseWheelFilter = new MouseWheelRedirectFilter(this);
            Application.AddMessageFilter(_mouseWheelFilter);
        }
        /// <summary>
        /// 获取一个值，该值指示此编辑器当前是否包含任何已生成的参数控件。
        /// </summary>
        public bool HasContent
        {
            // 如果 TableLayoutPanel 中有超过0行，就说明它有内容。
            // 这是最准确的判断方式。
            get { return _rows.Count > 0; }
        }
        public void Bind(IParameterDataSource dataSource, List<ParameterDescriptor> descriptors, UserRole currentUserRolel)
        {
            InternalBind(dataSource, descriptors, currentUserRolel);
        }
        /// <summary>
        /// Binds the editor to a data source and a set of descriptors.
        /// </summary>
        protected virtual void InternalBind(IParameterDataSource dataSource, List<ParameterDescriptor> descriptors, UserRole currentUserRole)
        {
            if (_notifySource != null)
                _notifySource.PropertyChanged -= OnDataSourcePropertyChanged;

            _dataSource = dataSource;
            _descriptors = descriptors ?? new List<ParameterDescriptor>();
            _currentUserRole = currentUserRole;
            //_theme = ThemeConfiguration.CreateCustom("Current Theme", _backColor, _fontColor, _customFont);
            _validatorManager = _validatorManager ?? new ParameterValidatorManager();
            _stateTracker = _stateTracker ?? new ParameterStateTracker();

            DisposeOldControls();
            _controls.Clear();
            _controlDescriptors.Clear();
            _rows.Clear();
            _rowsByKey.Clear();

            _notifySource = _dataSource?.UnderlyingDataSource as INotifyPropertyChanged;
            if (_notifySource != null)
                _notifySource.PropertyChanged += OnDataSourcePropertyChanged;
            if (_contentPanel == null)
                InitializeContentPanel();

            // 如果参数很多，优先渲染前若干行并异步分批渲染其余行，避免 UI 卡顿
            if (_descriptors.Count > _immediateRowRenderThreshold)
            {
                int immediate = _immediateRowRenderThreshold;
                int index = 0;
                for (; index < _descriptors.Count && index < immediate; index++)
                {
                    AddRowForDescriptor(_descriptors[index]);
                }
                // 异步分批渲染剩余项，使用小延迟以便让 UI 线程处理用户交互和重绘
                var remaining = _descriptors.Skip(index).ToList();
                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    foreach (var desc in remaining)
                    {
                        try
                        {
                            // 在 UI 线程上创建控件并添加
                            if (IsHandleCreated)
                                BeginInvoke(new Action(() => AddRowForDescriptor(desc)));
                            else
                                ExecuteOnInitThreadSafe(() => AddRowForDescriptor(desc));
                        }
                        catch { }
                        await System.Threading.Tasks.Task.Delay(2).ConfigureAwait(false);
                    }
                });
            }
            else
            {
                foreach (var desc in _descriptors)
                {
                    AddRowForDescriptor(desc);
                }
            }
            UpdateParameterVisibility();
            RequestLayoutUpdate();
            // 安全触发 EditorInitialized
            SafeRaiseEvent(EditorInitialized, new EditorInitializedEventArgs(_controls.Count));
        }
        /// <summary>
        /// 【便利重载】直接使用 JObject 作为数据源进行绑定
        /// </summary>
        public void Bind(JObject jObject, List<ParameterDescriptor> descriptors, UserRole currentUserRole)
        {
            // 自动创建适配器并调用核心 Bind 方法
            InternalBind(new JObjectDataSourceAdapter(jObject), descriptors, currentUserRole);
        }
        /// <summary>
        /// 【便利重载】直接使用 Dictionary<string, object> 作为数据源进行绑定
        /// </summary>
        public void Bind(IDictionary<string, object> dictionary, List<ParameterDescriptor> descriptors, UserRole currentUserRole)
        {
            // 自动创建适配器并调用核心 Bind 方法
            InternalBind(new DictionaryDataSourceAdapter(dictionary), descriptors, currentUserRole);
        }
        private Control CreateControlForDescriptor(ParameterDescriptor desc, object value)
        {
            Control ctrl;
            var activeTheme = _theme ?? ThemeConfiguration.CreateDefault();
            IValueConverter converter = ValueConverterRegistry.Get(desc.ValueConverterType);

            if (ControlEditorFactoryRegistry.HasFactory(desc.Editor))
            {
                var factory = ControlEditorFactoryRegistry.Get(desc.Editor);
                ctrl = factory.CreateControl(desc, value, activeTheme);
                if (activeTheme.CustomFont != null)
                    ctrl.Font = (Font)activeTheme.CustomFont.Clone();
                factory.HookValueChanged(ctrl, OnParameterChanged);
                return ctrl;
            }

            switch (desc.Editor)
            {
                case EditorType.Number:
                    var nud = new NumericUpDown
                    {
                        Minimum = desc.MinValue ?? decimal.MinValue,
                        Maximum = desc.MaxValue ?? decimal.MaxValue,
                        Increment = desc.Increment ?? 1,
                        DecimalPlaces = (converter != null && desc.ValueConverterType == "MillisecondsToSeconds") ? 3 : GetDecimalPlaces(desc.Increment ?? 1),
                        BackColor = activeTheme.BackgroundColor, // 从主题获取颜色
                        ForeColor = activeTheme.ForegroundColor  // 从主题获取颜色
                    };
                    // 附加事件处理程序以“吞掉”鼠标滚轮事件（使用安全的类型检查以避免 InvalidCastException）
                    nud.MouseWheel += (sender, e) => { if (e is HandledMouseEventArgs he) he.Handled = true; }; 
                    if (converter != null)
                    {
                        if (desc.MinValue.HasValue) nud.Minimum = (decimal)converter.Convert(desc.MinValue.Value, null);
                        if (desc.MaxValue.HasValue) nud.Maximum = (decimal)converter.Convert(desc.MaxValue.Value, null);
                    }
                    SetControlValue(nud, value, desc);
                    ctrl = nud;
                    break;
                case EditorType.Checkbox:
                    var chk = new CheckBox();
                    SetControlValue(chk, value, desc);
                    chk.CheckedChanged += OnParameterChanged;
                    ctrl = chk;
                    break;
                case EditorType.Dropdown:
                    var cmb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, BackColor = activeTheme.BackgroundColor, ForeColor = activeTheme.ForegroundColor };
                    if (desc.Options != null) { cmb.DataSource = new BindingSource(desc.Options, null); cmb.DisplayMember = "Value"; cmb.ValueMember = "Key"; }
                    SetControlValue(cmb, value, desc);
                    cmb.SelectedIndexChanged += OnParameterChanged;
                    ctrl = cmb;
                    break;
                case EditorType.MultiLineText:
                    var txtMulti = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 40, BackColor = activeTheme.BackgroundColor, ForeColor = activeTheme.ForegroundColor };
                    //var txtMulti = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
                    //// 根据声明的行数，动态计算高度
                    //if (desc.EditorVisibleLines > 1)
                    //{
                    //    // 计算高度：(字体高度 * 行数) + 控件的垂直边框和内边距的额外空间
                    //    // Font.Height 已经包含了行间距，是一个非常好的基准
                    //    // 额外增加一点像素(例如 5px)来容纳上下边框和内边距，使文本不紧贴边框
                    //    int desiredHeight = (txtMulti.Font.Height * desc.EditorVisibleLines) + 5;
                    //    txtMulti.Height = desiredHeight;
                    //}
                    SetControlValue(txtMulti, value, desc);
                    ctrl = txtMulti;
                    break;
                //case EditorType.Grid:
                //    var gridEditor = new GridParameterEditor { Height = 150 };
                //    Type itemType = typeof(SensorSpec);
                //    List<SensorSpec> gridData = new List<SensorSpec>();
                //    if (value is JArray jArray) gridData = jArray.ToObject<List<SensorSpec>>();
                //    else if (value is IEnumerable enumerable && !(value is string))
                //    {
                //        try { gridData = (enumerable as IEnumerable<object>).Cast<SensorSpec>().ToList(); } catch { }
                //    }
                //    gridEditor.BindData(gridData, itemType, desc.GridColumns);
                //    ctrl = gridEditor;
                //    break;

                case EditorType.Password:
                    var txtPassword = new TextBox { PasswordChar = '*', BackColor = activeTheme.BackgroundColor, ForeColor = activeTheme.ForegroundColor };
                    SetControlValue(txtPassword, value, desc);
                    ctrl = txtPassword;
                    break;
                case EditorType.DatePicker:
                    var datePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, BackColor = activeTheme.BackgroundColor, ForeColor = activeTheme.ForegroundColor };
                    SetControlValue(datePicker, value, desc);
                    ctrl = datePicker;
                    break;
                default: // Text
                    var txt = new TextBox() { BackColor = activeTheme.BackgroundColor, ForeColor = activeTheme.ForegroundColor };
                    SetControlValue(txt, value, desc);
                    ctrl = txt;
                    break;
            }
            // 在返回控件之前，统一应用自定义字体
            if (activeTheme.CustomFont != null)
            {
                ctrl.Font = (Font)activeTheme.CustomFont.Clone(); 
            }
            HookValueChanged(ctrl);
            return ctrl;
        }

        private object GetValueFromDataSource(ParameterDescriptor desc)
        {
            if (_dataSource == null) return desc.DefaultValue;
            //// 新增：支持 JObject 作为数据源
            //if (_dataSource is JObject jObject)
            //{
            //    return jObject.TryGetValue(desc.Key, StringComparison.OrdinalIgnoreCase, out var token)
            //           ? token.ToObject<object>()
            //           : desc.DefaultValue;
            //}
            //// 新增：支持 Dictionary 作为数据源
            //if (_dataSource is IDictionary<string, object> dict)
            //{
            //    return dict.TryGetValue(desc.Key, out var value) ? value : desc.DefaultValue;
            //}

            if (!string.IsNullOrEmpty(desc.BindingPath))
            {
                try
                {
                    object sourceObject = _dataSource.UnderlyingDataSource;
                    var property = sourceObject.GetType().GetProperty(desc.BindingPath);
                    if (property != null)
                    {
                        return property.GetValue(sourceObject);
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error getting value via reflection for '{desc.BindingPath}': {ex.Message}"); }
            }
            if (_dataSource.TryGetValue(desc.Key, out object _rawValue))
            {
                return _rawValue;
            }
            return desc.DefaultValue;
        }

        public void ApplyChanges()
        {
            if (_dataSource == null) return;
            var changedCount = 0;
            foreach (var desc in _descriptors)
            {
                if (_controls.TryGetValue(desc.Key, out var control))
                {
                    var currentValue = GetControlValue(control, desc);
                    var trackedValue = _stateTracker.GetCurrentValue(desc.Key);
                    if (!ParameterValueComparer.AreEqual(trackedValue, currentValue))
                        changedCount++;
                }
            }

            var applyingArgs = new ApplyingChangesEventArgs(changedCount);
                // 安全触发 ApplyingChanges，以便外部订阅者的异常不会影响我们内部流程
                SafeRaiseEvent(ApplyingChanges, applyingArgs);
                if (applyingArgs.Cancel) return;

            foreach (var desc in _descriptors)
            {
                if (_controls.TryGetValue(desc.Key, out var control))
                {
                    var valueFromControl = GetControlValue(control, desc);
                    SetValueToDataSource(desc, valueFromControl);
                    _stateTracker.SetCurrentValue(desc.Key, valueFromControl);
                }
            }
        }

        private void SetValueToDataSource(ParameterDescriptor desc, object valueFromControl)
        {
            if (_dataSource == null) return;
            try
            {
                object valueToSet = valueFromControl;
                var converter = ValueConverterRegistry.Get(desc.ValueConverterType);
                if (converter != null) valueToSet = converter.ConvertBack(valueFromControl, null);

                //// 新增：支持 JObject
                //if (_dataSource is JObject jObject)
                //{
                //    jObject[desc.Key] = JToken.FromObject(valueToSet);
                //    return; // 处理完成，直接返回
                //}
                //// 新增：支持 Dictionary
                //if (_dataSource is IDictionary<string, object> dict)
                //{
                //    dict[desc.Key] = valueToSet;
                //    return; // 处理完成，直接返回
                //}

                if (!string.IsNullOrEmpty(desc.BindingPath))
                {
                    object sourceObject = _dataSource.UnderlyingDataSource;
                    var property = sourceObject.GetType().GetProperty(desc.BindingPath);
                    if (property != null && property.CanWrite)
                    {
                        object convertedValue = System.Convert.ChangeType(valueToSet, property.PropertyType);
                        property.SetValue(sourceObject, convertedValue);
                        return;
                    }
                }
                _dataSource?.SetValue(desc.Key, valueToSet);
            }
            catch (Exception ex) { Console.WriteLine($"Data conversion/validation failed for '{desc.DisplayName}': {ex.Message}"); }
        }
        private void SetControlValue(Control control, object value, ParameterDescriptor desc)
        {
            if (control == null) return;
            if (control.InvokeRequired)
            {
                control.BeginInvoke(new Action(() => SetControlValue(control, value, desc)));
                return;
            }
            if (value is JValue jValue) value = jValue.Value;
            if (value == null)
            {
                try
                {
                    if (control is NumericUpDown nud) { nud.Value = nud.Minimum; return; }
                    if (control is CheckBox chk) { chk.Checked = false; return; }
                    if (control is ComboBox cmb) { cmb.SelectedIndex = -1; return; }
                    if (control is TextBox txt) { txt.Text = string.Empty; return; }
                    if (control is Panel panel) { panel.BackColor = Color.Transparent; return; }
                }
                catch (Exception ex) { Console.WriteLine($"Failed to clear control value for '{desc.DisplayName}': {ex.Message}"); return; }
            }
            try
            {
                if (ControlEditorFactoryRegistry.HasFactory(desc.Editor))
                {
                    var factory = ControlEditorFactoryRegistry.Get(desc.Editor);
                    factory.SetValue(control, value, desc);
                    return;
                }
                if (control is NumericUpDown nud)
                {
                    IValueConverter converter = ValueConverterRegistry.Get(desc.ValueConverterType);
                    object valueToSet = converter != null ? converter.Convert(value, null) : value;
                    if (decimal.TryParse(valueToSet?.ToString(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var decValue))
                    {
                        nud.Value = Math.Max(nud.Minimum, Math.Min(nud.Maximum, decValue));
                    }
                }
                else if (control is CheckBox chk) { if (bool.TryParse(value.ToString(), out var boolValue)) chk.Checked = boolValue; }
                else if (control is ComboBox cmb)
                {
                    IValueConverter converter = ValueConverterRegistry.Get(desc.ValueConverterType);
                    object valueToSet = converter != null ? converter.Convert(value, null) : value;
                    try
                    {
                        cmb.SelectedValue = valueToSet;
                        bool matched = object.Equals(cmb.SelectedValue, valueToSet);
                        if (!matched)
                        {
                            for (int i = 0; i < cmb.Items.Count; i++)
                            {
                                var item = cmb.Items[i];
                                try
                                {
                                    var prop = item.GetType().GetProperty(cmb.ValueMember);
                                    var candidate = prop != null ? prop.GetValue(item) : item;
                                    if (object.Equals(candidate, valueToSet) || (candidate?.ToString() == valueToSet?.ToString()))
                                    {
                                        cmb.SelectedIndex = i;
                                        matched = true;
                                        break;
                                    }
                                }
                                catch { }
                            }
                        }
                        if (!matched && valueToSet != null)
                        {
                            for (int i = 0; i < cmb.Items.Count; i++)
                            {
                                var item = cmb.GetItemText(cmb.Items[i]);
                                if (string.Equals(item, valueToSet.ToString(), StringComparison.OrdinalIgnoreCase))
                                {
                                    cmb.SelectedIndex = i;
                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to set ComboBox value for '{desc.DisplayName}': {ex.Message}");
                    }
                }
                else if (control is TextBox stringArray && desc.Editor == EditorType.StringArray)
                {
                    List<string> values = new List<string>();
                    if (value is JArray jArray)
                    {
                        values = jArray.ToObject<List<string>>();
                    }
                    else if (value is IEnumerable ienum && !(value is string))
                    {
                        values = ienum.Cast<object>().Select(o => o.ToString()).ToList();
                    }
                    stringArray.Text = string.Join(Environment.NewLine, values);
                }
                else if (control is FilePathEditor pathEditor) { pathEditor.Text = value?.ToString(); }
                else if (control is DateTimePicker dtp)
                {
                    if (DateTime.TryParse(value?.ToString(), out var date))
                    {
                        if (date < dtp.MinDate) date = dtp.MinDate;
                        if (date > dtp.MaxDate) date = dtp.MaxDate;
                        dtp.Value = date;
                    }
                }
                else if (control is Panel colorPanel)
                {
                    if (value is Color c) colorPanel.BackColor = c;
                    else if (value is string s) colorPanel.BackColor = ColorTranslator.FromHtml(s);
                }
                else if (control is TextBox txt) { txt.Text = value.ToString(); }
            }
            catch (Exception ex) { Console.WriteLine($"Failed to set control value for '{desc.DisplayName}': {ex.Message}"); }
        }

        private object GetControlValue(Control control, ParameterDescriptor desc)
        {
            if (ControlEditorFactoryRegistry.HasFactory(desc.Editor))
            {
                var factory = ControlEditorFactoryRegistry.Get(desc.Editor);
                return factory.GetValue(control, desc);
            }

            if (control is NumericUpDown nud) return nud.DecimalPlaces == 0 ? (object)Convert.ToInt64(nud.Value) : nud.Value;
            if (control is CheckBox chk) return chk.Checked;
            if (control is FilePathEditor pathEditor) return pathEditor.Text;
            if (control is DateTimePicker dtp) return dtp.Value;
            if (control is Panel colorPanel) return ColorTranslator.ToHtml(colorPanel.BackColor); // 保存为HTML颜色字符串，如 #FFFFFF
            if (control is TextBox stringArray && desc.Editor == EditorType.StringArray)
            {
                // 将多行字符串按换行符拆分，并移除空行和首尾空格
                return stringArray.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                               .Select(line => line.Trim())
                               .ToList();
            }
            if (control is TextBox txt) return txt.Text;
            if (control is ComboBox cmb) return cmb.SelectedValue;
            if (control is StringArrayEditor sae) return sae.GetValues();
            if (control is GridParameterEditor gpe) return gpe.GetValues();
            return null;
        }

        // 创建单行参数行并添加到面板
        private void AddRowForDescriptor(ParameterDescriptor desc)
        {
            if (desc == null) return;
            try
            {
                if (_controls.ContainsKey(desc.Key))
                    return;

                var value = GetValueFromDataSource(desc);
                var control = CreateControlForDescriptor(desc, value);
                ApplyStandardControlLayout(control);

                var label = new Label
                {
                    Text = string.IsNullOrEmpty(desc.DisplayName) ? desc.Key : desc.DisplayName,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = StandardCellMargin,
                    Font = (Font)_theme.CustomFont.Clone()
                };
                var unit = new Label
                {
                    Text = desc.Unit ?? string.Empty,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = StandardCellMargin,
                    Font = (Font)_theme.CustomFont.Clone()
                };

                var row = new ParameterRow { Descriptor = desc, Label = label, Editor = control, Unit = unit };
                _rows.Add(row);
                _rowsByKey[desc.Key] = row;
                _controls[desc.Key] = control;
                _controlDescriptors[control] = desc;

                bool visible = _currentUserRole >= desc.RequiredLevel;
                label.Visible = visible;
                control.Visible = visible;
                unit.Visible = visible;

                if (_contentPanel != null)
                {
                    _contentPanel.Controls.Add(label);
                    _contentPanel.Controls.Add(control);
                    _contentPanel.Controls.Add(unit);
                }

                _stateTracker.SetCurrentValue(desc.Key, GetControlValue(control, desc));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to add row for descriptor '{desc.Key}': {ex.Message}");
            }
        }

        // 如果控件尚未创建句柄，确保在句柄创建后在 UI 线程上执行动作
        private void ExecuteOnInitThreadSafe(Action action)
        {
            if (action == null) return;
            if (IsHandleCreated)
            {
                try { BeginInvoke(action); } catch { }
                return;
            }

            EventHandler handler = null;
            handler = (s, e) =>
            {
                try { BeginInvoke(action); } catch { }
                finally { this.HandleCreated -= handler; }
            };
            this.HandleCreated += handler;
        }

        private void OnParameterChanged(object sender, EventArgs e)
        {
            if (sender is Control control && _controlDescriptors.TryGetValue(control, out var descriptor))
            {
                var oldValue = _stateTracker.GetCurrentValue(descriptor.Key);
                var newValue = GetControlValue(control, descriptor);
                var args = new ParameterChangedEventArgs(descriptor, oldValue, newValue);
                // 安全触发 ParameterValueChanged
                SafeRaiseEvent(ParameterValueChanged, args);
                if (args.Cancel)
                {
                    SetControlValue(control, oldValue, descriptor);
                    return;
                }
                _stateTracker.RecordChange(descriptor.Key, oldValue, newValue);
            }
            UpdateParameterVisibility();
            RaiseValueChanged();
        }

        private void RaiseValueChanged()
        {
            // 使用安全触发器以隔离订阅者异常
            SafeRaiseEvent(ValueChanged, EventArgs.Empty);
        }

        private void HookValueChanged(Control control)
        {
            if (control is NumericUpDown nud)
            {
                nud.ValueChanged += OnParameterChanged;
            }
            else if (control is TextBox txt)
            {
                txt.TextChanged += OnParameterChanged;
            }
            else if (control is DateTimePicker dtp)
            {
                dtp.ValueChanged += OnParameterChanged;
            }
            else if (control is FilePathEditor)
            {
                control.TextChanged += OnParameterChanged;
            }
            else if (control is StringArrayEditor)
            {
                control.TextChanged += OnParameterChanged;
            }
        }

        private void UpdateParameterVisibility()
        {
            var layoutChanged = false;
            foreach (var desc in _descriptors.Where(d => !string.IsNullOrEmpty(d.DependsOn) || !string.IsNullOrEmpty(d.VisibleWhenExpression)))
            {
                if (!string.IsNullOrEmpty(desc.VisibleWhenExpression))
                {
                    if (_controls.TryGetValue(desc.Key, out var control))
                    {
                        var shouldBeVisible = EvaluateVisibilityExpression(desc.VisibleWhenExpression);
                        if (control.Visible != shouldBeVisible)
                            layoutChanged = true;
                        control.Visible = shouldBeVisible;
                        if (_rowsByKey.TryGetValue(desc.Key, out var row))
                        {
                            row.Label.Visible = shouldBeVisible;
                            row.Unit.Visible = shouldBeVisible;
                        }
                    }
                    continue;
                }

                if (_controls.TryGetValue(desc.Key, out var dependentControl) && _controls.TryGetValue(desc.DependsOn, out var parentControl))
                {
                    var parentDesc = _descriptors.First(d => d.Key == desc.DependsOn);
                    var parentValue = GetControlValue(parentControl, parentDesc);
                    bool shouldBeVisible = ParameterValueComparer.AreEqual(parentValue, desc.VisibleWhenValueIs);
                    if (dependentControl.Visible != shouldBeVisible)
                        layoutChanged = true;
                    dependentControl.Visible = shouldBeVisible;
                    if (_rowsByKey.TryGetValue(desc.Key, out var row))
                    {
                        row.Label.Visible = shouldBeVisible;
                        row.Unit.Visible = shouldBeVisible;
                    }
                }
            }
            if (layoutChanged)
                RequestLayoutUpdate();
        }

        private void OnDataSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // Ensure UI updates happen on the UI thread
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => OnDataSourcePropertyChanged(sender, e))); } catch { }
                return;
            }

            if (string.IsNullOrEmpty(e.PropertyName) || _descriptors == null)
                return;

            var descriptor = _descriptors.FirstOrDefault(d =>
                !string.IsNullOrEmpty(d.BindingPath) &&
                d.BindingPath.Equals(e.PropertyName, StringComparison.OrdinalIgnoreCase));
            if (descriptor == null)
                return;

            if (_controls.TryGetValue(descriptor.Key, out var control))
            {
                var newValue = GetValueFromDataSource(descriptor);
                SetControlValue(control, newValue, descriptor);
                _stateTracker.SetCurrentValue(descriptor.Key, GetControlValue(control, descriptor));
            }
            RequestLayoutUpdate();
        }

        private bool EvaluateVisibilityExpression(string expression)
        {
            return VisibilityExpressionEvaluator.Evaluate(expression, GetParameterValue);
        }

        private void ApplyStandardControlLayout(Control control)
        {
            if (control == null)
                return;

            // Keep consistent padding and minimum height across controls to reduce alignment drift.
            control.Margin = StandardCellMargin;
            control.MinimumSize = new Size(0, StandardRowMinHeight);
            if (control is DateTimePicker datePicker)
                RegisterDatePicker(datePicker);
            AttachMouseWheelRedirect(control);

            // Single-line text boxes auto-size to font height; normalize them to the row height.
            if (control is TextBoxBase textBox && !textBox.Multiline)
            {
                textBox.AutoSize = false;
                if (textBox.Height < StandardRowMinHeight)
                    textBox.Height = StandardRowMinHeight;
            }
        }

        private void AttachMouseWheelRedirect(Control control)
        {
            control.MouseWheel -= OnControlMouseWheel;
            control.MouseWheel += OnControlMouseWheel;
            foreach (Control child in control.Controls)
                AttachMouseWheelRedirect(child);
        }

        private void OnControlMouseWheel(object sender, MouseEventArgs e)
        {
            if (e is HandledMouseEventArgs handled)
                handled.Handled = true;

            if (_contentPanel == null)
                return;

            var newValue = _contentPanel.VerticalScroll.Value - e.Delta;
            newValue = Math.Max(_contentPanel.VerticalScroll.Minimum,
                Math.Min(_contentPanel.VerticalScroll.Maximum - _contentPanel.VerticalScroll.LargeChange + 1, newValue));
            _contentPanel.VerticalScroll.Value = newValue;
            _contentPanel.PerformLayout();
        }

        private void RegisterDatePicker(DateTimePicker picker)
        {
            if (picker == null || _registeredDatePickers.Contains(picker))
                return;

            _registeredDatePickers.Add(picker);
            picker.DropDown += (sender, args) => _openDatePickers.Add(picker);
            picker.CloseUp += (sender, args) => _openDatePickers.Remove(picker);
            picker.Disposed += (sender, args) =>
            {
                _openDatePickers.Remove(picker);
                _registeredDatePickers.Remove(picker);
            };
        }

        private bool IsDatePickerDroppedDown(DateTimePicker picker)
        {
            return picker != null && _openDatePickers.Contains(picker);
        }

        private void DisposeOldControls()
        {
            if (_contentPanel == null)
                return;

            while (_contentPanel.Controls.Count > 0)
            {
                var control = _contentPanel.Controls[0];
                _contentPanel.Controls.RemoveAt(0);
                control.Dispose();
            }
        }

        private void RequestLayoutUpdate()
        {
            if (_layoutUpdatePending)
                return;

            _layoutUpdatePending = true;
            if (!IsHandleCreated)
            {
                _layoutUpdatePending = false;
                PerformCustomLayout();
                return;
            }

            _layoutTimer?.Stop();
            _layoutTimer?.Start();
        }

        /// <summary>
        /// 对外接口：切换当前用户角色并立即刷新可见性。
        /// 用于在用户登录或切换角色时，立即让 UI 反映权限变化。
        /// </summary>
        public void SetUserRole(UserRole role)
        {
            _currentUserRole = role;
            UpdateParameterVisibility();
            RequestLayoutUpdate();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            // 取消订阅旧的父容器尺寸事件
            if (_resizeOwner != null)
            {
                try { _resizeOwner.SizeChanged -= ResizeOwner_SizeChanged; } catch { }
                _resizeOwner = null;
            }
            // 订阅新的父容器尺寸事件，以便在最大化/还原或容器 resize 时立即触发布局刷新
            if (Parent != null)
            {
                _resizeOwner = Parent;
                try { _resizeOwner.SizeChanged += ResizeOwner_SizeChanged; } catch { }
            }
        }

        private void ResizeOwner_SizeChanged(object sender, EventArgs e)
        {
            // 如果宽度发生变化，直接执行布局以避免恢复后仍为最大宽度的情况
            int currentWidth = _contentPanel?.ClientSize.Width ?? -1;
            if (currentWidth > 0 && currentWidth != _lastKnownContentWidth)
            {
                _lastKnownContentWidth = currentWidth;
                RequestLayoutUpdate();
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            // 确保取消订阅父容器事件，避免句柄销毁后仍收到回调
            if (_resizeOwner != null)
            {
                try { _resizeOwner.SizeChanged -= ResizeOwner_SizeChanged; } catch { }
                _resizeOwner = null;
            }
            base.OnHandleDestroyed(e);
        }
        private void PerformCustomLayout()
        {
            if (_contentPanel == null || _rows.Count == 0)
                return;

            _layoutUpdatePending = false;

            var display = _contentPanel.DisplayRectangle;
            var availableWidth = _contentPanel.ClientSize.Width;
            if (availableWidth <= 0)
            {
                if (_contentPanel.IsHandleCreated)
                    availableWidth = _contentPanel.Width;
                if (availableWidth <= 0)
                    return;
            }

            var baseFont = _theme?.CustomFont ?? Font;
            var minRowHeight = Math.Max(StandardRowMinHeight, (int)Math.Ceiling(baseFont.Height * 1.4));

            var editorWidth = Math.Max(50, availableWidth - LabelWidth - UnitWidth - (ControlPadding * 2) - 2);

            _contentPanel.SuspendLayout();
            var yPos = RowPadding;
            var tabIndex = 0;

            foreach (var row in _rows)
            {
                if (!row.Editor.Visible)
                {
                    row.Label.Visible = false;
                    row.Unit.Visible = false;
                    continue;
                }

                row.Label.Visible = true;
                row.Unit.Visible = true;

                // --- 极限思考模式下的关键修改 ---
                // 1. Label 和 Unit 的内容高度：使用其 GetPreferredSize 来获取最准确的高度。
                int labelContentHeight = Math.Max(minRowHeight, row.Label.GetPreferredSize(new Size(LabelWidth, 0)).Height);
                int unitContentHeight = Math.Max(minRowHeight, row.Unit.GetPreferredSize(new Size(UnitWidth, 0)).Height);

                // 2. Editor 的实际所需高度：先确保宽度，再取可靠的 PreferredSize/Height。
                int editorRequiredHeight = GetEditorRequiredHeight(row.Editor, editorWidth, minRowHeight);

                // --- 极限思考模式下的关键修改结束 ---

                // 3. 确定整个行的最终高度 (currentRowHeight)
                // 这是 Label、Unit 和 Editor 的实际内容高度中的最大值，确保所有内容都能容纳。
                var currentRowHeight = Math.Max(minRowHeight, labelContentHeight);
                currentRowHeight = Math.Max(currentRowHeight, unitContentHeight);
                currentRowHeight = Math.Max(currentRowHeight, editorRequiredHeight);

                // 4. 根据 currentRowHeight 和各自的实际内容高度，计算每个控件的 Top 坐标以实现垂直居中
                int labelTop = yPos + (currentRowHeight - labelContentHeight) / 2;
                int editorTop = yPos + (currentRowHeight - editorRequiredHeight) / 2;
                int unitTop = yPos + (currentRowHeight - unitContentHeight) / 2;

                // 5. 设置控件的 Bounds 
                // 注意：这里我们使用 calculated content height for label/unit, but full editorRequiredHeight for editor
                row.Label.SetBounds(display.X, display.Y + labelTop, LabelWidth, labelContentHeight);
                row.Editor.SetBounds(display.X + LabelWidth + ControlPadding, display.Y + editorTop, editorWidth, editorRequiredHeight);
                row.Unit.SetBounds(display.X + LabelWidth + ControlPadding + editorWidth + ControlPadding, display.Y + unitTop, UnitWidth, unitContentHeight);

                row.Editor.TabIndex = tabIndex++;
                yPos += currentRowHeight + RowPadding;
            }

            _contentPanel.AutoScrollMinSize = new Size(availableWidth, yPos);
            _contentPanel.ResumeLayout(true);

            _lastKnownContentWidth = availableWidth;
        }

        private int GetEditorRequiredHeight(Control editor, int editorWidth, int minRowHeight)
        {
            if (editor == null)
                return minRowHeight;

            if (editor.Width != editorWidth)
                editor.Width = editorWidth;

            editor.PerformLayout();

            var preferredHeight = editor.GetPreferredSize(new Size(editorWidth, 0)).Height;
            if (preferredHeight <= 0)
                preferredHeight = editor.PreferredSize.Height;
            if (preferredHeight <= 0)
                preferredHeight = editor.Height;

            preferredHeight = Math.Max(preferredHeight, minRowHeight);
            preferredHeight = Math.Max(preferredHeight, editor.MinimumSize.Height);
            preferredHeight = Math.Max(preferredHeight, editor.Height);

            return preferredHeight;
        }

        internal void ApplyThemeToControls()
        {
            if (_theme == null)
                return;

            ApplyThemeRecursive(this, _theme);
            RequestLayoutUpdate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_layoutTimer != null)
                {
                    _layoutTimer.Stop();
                    _layoutTimer.Dispose();
                    _layoutTimer = null;
                }
                if (_mouseWheelFilter != null)
                {
                    Application.RemoveMessageFilter(_mouseWheelFilter);
                    _mouseWheelFilter = null;
                }
                // 取消数据源的事件订阅，避免回调到已释放的控件
                if (_notifySource != null)
                {
                    _notifySource.PropertyChanged -= OnDataSourcePropertyChanged;
                    _notifySource = null;
                }
                // 释放设计器生成的 components（如果存在）
                components?.Dispose();
                _theme?.Dispose();
                _theme = null;
                // 释放并清理内容面板及其子控件
                if (_contentPanel != null)
                {
                    _contentPanel.Controls.Clear();
                    _contentPanel.Dispose();
                    _contentPanel = null;
                }
                // 释放共享的 ToolTip
                _sharedToolTip?.Dispose();
                _sharedToolTip = null;
            }
            base.Dispose(disposing);
        }

        private void ApplyThemeRecursive(Control control, ThemeConfiguration theme)
        {
            if (control == null || theme == null)
                return;

            if (control.Tag is string tag && tag == "ColorPickerValue")
                return;

            var inputBackColor = GetInputBackground(theme);
            control.BackColor = IsInputControl(control) ? inputBackColor : theme.BackgroundColor;
            control.ForeColor = theme.ForegroundColor;

            // **关键：给每个控件设置克隆的字体**
            // 避免 ArgumentException，确保每个控件都有自己的 Font 实例
            if (theme.CustomFont != null)
            {
                // 只有当当前控件的字体与新主题字体不相同时才更新，减少不必要的字体创建和事件触发
                if (control.Font == null || !control.Font.Equals(theme.CustomFont))
                {
                    try
                    {
                        // 控件的 Font 属性在被赋值时会尝试 Dispose 掉旧的 Font 对象。
                        // 通过克隆，我们确保每个控件拥有一个独立的 Font 实例，
                        // 其生命周期由控件自身管理，避免了共享 Font 被重复 Dispose 的问题。
                        control.Font?.Dispose(); // 显式 Dispose 旧的 Font 实例，如果它不是系统字体
                        control.Font = (Font)theme.CustomFont.Clone();
                    }
                    catch (Exception ex)
                    {
                        // 记录错误，但不阻止UI更新继续进行
                        Console.WriteLine($"Error assigning font to control '{control.Name}' ({control.GetType().Name}): {ex.Message}");
                    }
                }
            }
            else // 如果主题没有自定义字体，则设置回系统默认字体或当前控件的默认字体
            {
                // 考虑是否应该强制设置回系统默认字体，或者什么都不做
                // control.Font = SystemFonts.DefaultFont; // 如果需要统一设置回系统默认字体
            }

            if (control is DataGridView grid)
            {
                grid.EnableHeadersVisualStyles = false;
                grid.BackgroundColor = theme.BackgroundColor;
                grid.ForeColor = theme.ForegroundColor;
                grid.DefaultCellStyle.BackColor = inputBackColor;
                grid.DefaultCellStyle.ForeColor = theme.ForegroundColor;
                grid.ColumnHeadersDefaultCellStyle.BackColor = theme.BackgroundColor;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = theme.ForegroundColor;
                grid.AlternatingRowsDefaultCellStyle.BackColor = inputBackColor;
                if ((theme.ThemeName ?? string.Empty).IndexOf("Dark", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 110, 160);
                    grid.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }

            foreach (Control child in control.Controls)
                ApplyThemeRecursive(child, theme);
        }

        private bool IsInputControl(Control control)
        {
            return control is TextBoxBase
                || control is ComboBox
                || control is NumericUpDown
                || control is DateTimePicker
                || control is MaskedTextBox;
        }

        private Color GetInputBackground(ThemeConfiguration theme)
        {
            if (theme == null)
                return SystemColors.Window;

            var name = theme.ThemeName ?? string.Empty;
            if (name.IndexOf("Dark", StringComparison.OrdinalIgnoreCase) >= 0)
                return Color.FromArgb(60, 60, 63);

            return theme.BackgroundColor;
        }

        private sealed class MouseWheelRedirectFilter : IMessageFilter
        {
            private const int WM_MOUSEWHEEL = 0x020A;
            private readonly GenericParameterEditor _owner;

            public MouseWheelRedirectFilter(GenericParameterEditor owner)
            {
                _owner = owner;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != WM_MOUSEWHEEL || _owner == null || _owner._contentPanel == null)
                    return false;

                var target = Control.FromHandle(m.HWnd);
                if (target == null)
                {
                    var focused = GetFocusedControl();
                    if (focused != null
                        && IsDescendantOf(focused, _owner._contentPanel)
                        && IsWheelSensitiveControl(focused))
                    {
                        // Allow wheel scrolling inside an expanded ComboBox/DateTimePicker dropdown.
                        if ((focused is ComboBox combo && combo.DroppedDown)
                            || (focused is DateTimePicker picker && _owner.IsDatePickerDroppedDown(picker)))
                            return false;

                        var focusedDelta = (short)((m.WParam.ToInt64() >> 16) & 0xffff);
                        _owner.ScrollContent(focusedDelta);
                        return true;
                    }
                    return false;
                }

                if (!IsDescendantOf(target, _owner._contentPanel))
                    return false;

                if (!IsWheelSensitiveControl(target))
                    return false;

                // Allow wheel scrolling inside an expanded ComboBox/DateTimePicker dropdown.
                if ((target is ComboBox dropDownCombo && dropDownCombo.DroppedDown)
                    || (target is DateTimePicker dropDownPicker && _owner.IsDatePickerDroppedDown(dropDownPicker)))
                    return false;

                var wheelDelta = (short)((m.WParam.ToInt64() >> 16) & 0xffff);
                _owner.ScrollContent(wheelDelta);
                return true;
            }

            private Control GetFocusedControl()
            {
                var form = _owner.FindForm();
                Control focused = form?.ActiveControl;
                while (focused is ContainerControl container && container.ActiveControl != null)
                    focused = container.ActiveControl;
                return focused;
            }

            private bool IsWheelSensitiveControl(Control control)
            {
                return control is ComboBox
                    || control is DateTimePicker
                    || control is TrackBar
                    || control is NumericUpDown;
            }

            private bool IsDescendantOf(Control control, Control ancestor)
            {
                var current = control;
                while (current != null)
                {
                    if (current == ancestor)
                        return true;
                    current = current.Parent;
                }
                return false;
            }
        }

        private void ScrollContent(int delta)
        {
            if (_contentPanel == null)
                return;

            var newValue = _contentPanel.VerticalScroll.Value - delta;
            newValue = Math.Max(_contentPanel.VerticalScroll.Minimum,
                Math.Min(_contentPanel.VerticalScroll.Maximum - _contentPanel.VerticalScroll.LargeChange + 1, newValue));
            _contentPanel.VerticalScroll.Value = newValue;
            _contentPanel.PerformLayout();
        }

        private object GetParameterValue(string key)
        {
            if (string.IsNullOrEmpty(key) || _descriptors == null)
                return null;

            var descriptor = _descriptors.FirstOrDefault(d => d.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (descriptor == null)
                return null;

            return _controls.TryGetValue(descriptor.Key, out var control)
                ? GetControlValue(control, descriptor)
                : null;
        }

        public bool ValidateInput(ErrorProvider errorProvider)
        {
            bool allValid = true;
            if (_descriptors == null) return true;
            errorProvider.Clear();
            foreach (var desc in _descriptors.Where(d => _currentUserRole >= d.RequiredLevel && _controls.ContainsKey(d.Key) && _controls[d.Key].Visible))
            {
                var control = _controls[desc.Key];
                var value = GetControlValue(control, desc);
                var result = _validatorManager.ValidateParameter(desc.Key, value, desc);
                if (!result.IsValid)
                {
                    errorProvider.SetError(control, result.ErrorMessage);
                    allValid = false;
                    // 安全触发 ValidationError
                    SafeRaiseEvent(ValidationError, new ValidationErrorEventArgs(desc, value, result));
                }
            }
            return allValid;
        }

        public async Task<bool> ValidateInputAsync(ErrorProvider errorProvider)
        {
            bool allValid = true;
            if (_descriptors == null) return true;
            errorProvider.Clear();
            foreach (var desc in _descriptors.Where(d => _currentUserRole >= d.RequiredLevel && _controls.ContainsKey(d.Key) && _controls[d.Key].Visible))
            {
                var control = _controls[desc.Key];
                var value = GetControlValue(control, desc);
                var result = _validatorManager.ValidateParameter(desc.Key, value, desc);
                if (result.IsValid)
                    result = await _validatorManager.ValidateParameterAsync(desc.Key, value, desc).ConfigureAwait(false);

                if (!result.IsValid)
                {
                    SetErrorSafe(errorProvider, control, result.ErrorMessage);
                    allValid = false;
                    // 安全触发 ValidationError
                    SafeRaiseEvent(ValidationError, new ValidationErrorEventArgs(desc, value, result));
                }
            }
            return allValid;
        }

        private void SetErrorSafe(ErrorProvider errorProvider, Control control, string message)
        {
            if (errorProvider == null || control == null)
                return;

            if (control.InvokeRequired)
            {
                control.BeginInvoke(new Action(() => errorProvider.SetError(control, message)));
                return;
            }

            errorProvider.SetError(control, message);
        }
        /// <summary>
        /// 获取小数位
        /// </summary>
        /// <param name="increment"></param>
        /// <returns></returns>
        private int GetDecimalPlaces(decimal increment) => BitConverter.GetBytes(decimal.GetBits(increment)[3])[2];
        private int GetDecimalPlaces_Readable(decimal n)
        {
            n = Math.Abs(n); // 去掉负号
            n -= (int)n;     // 去掉整数部分
            int decimalPlaces = 0;
            while (n > 0)
            {
                decimalPlaces++;
                n *= 10;
                n -= (int)n;
            }
            return decimalPlaces;
        }

    }
}
