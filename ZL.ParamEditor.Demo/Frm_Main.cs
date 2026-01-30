using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Sunny.UI;
using ZL.ParamEditor.Core;
using ZL.ParamEditor.Utilities;

namespace ZL.ParamEditor.Demo
{
    public partial class Frm_Main : UIForm
    {
        private readonly GenericParameterEditor _editor;
        private readonly ErrorProvider _errorProvider;
        private Dictionary<string, object> _data;
        private UserRole _currentUserRole = UserRole.Guest;
        private string _currentUserName = "(not logged in)";
        public Frm_Main()
        {
            InitializeComponent();
            lblUser.Text = $"User: {_currentUserName} ({_currentUserRole})";
            cmbScenarios.DataSource = new System.Windows.Forms.BindingSource(DemoScenarios.GetScenarioNames(), null);
            BuildToolbar();
            _editor = GenericParameterEditorConfig.CreateBuilder()
                .WithTheme(ThemeConfiguration.CreateDefault())
                .Build();
            _editor.Dock = DockStyle.Fill;

            _errorProvider = new ErrorProvider();
            _data = CreateInitialData();

            RegisterAsyncOptions();
            // Prompt for login immediately in demo
            PromptLoginAndBind();
            this.splitContainer1.Panel2.Controls.Add(_editor);
        }

        private async void btnValidate_Click(object sender, EventArgs e)
        {
            var ok = await _editor.ValidateInputAsync(_errorProvider).ConfigureAwait(true);
            if (ok)
            {
                MessageBox.Show("All valid.", "Validation");
            }
            else
            {
                // Try to provide helpful hint for DeviceIP if present
                string hint = "Validation failed.";
                if (_data != null && _data.TryGetValue("DeviceIP", out var v) && v != null)
                {
                    var s = v.ToString();
                    if (!string.IsNullOrWhiteSpace(s) && !IpAddressValidator.Validate(s, out var ipErr))
                    {
                        hint += "\nDeviceIP error: " + ipErr + "\n示例: 192.168.1.100, 10.0.0.0/24, 2001:db8::1";
                    }
                    else
                    {
                        hint += "\n查看控件旁的错误提示以获得更多信息.";
                    }
                }
                MessageBox.Show(hint, "Validation");
            }
        }


        private void btnTheme_Click(object sender, EventArgs e)
        {
            var current = _editor.GetCurrentTheme();
            if (string.Equals(current.ThemeName, "Dark", StringComparison.OrdinalIgnoreCase))
                _editor.ApplyDefaultTheme();
            else
                _editor.ApplyDarkTheme();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            _editor.ApplyChanges();
            MessageBox.Show("Applied to data source.", "Apply");
        }

        private void btnViewData_Click(object sender, EventArgs e)
        {
            _editor.ApplyChanges();
            var payload = JsonConvert.SerializeObject(_data, Formatting.Indented);
            MessageBox.Show(payload, "Current Data");
        }

        private void btnLoadScenario_Click(object sender, EventArgs e)
        {
            var name = cmbScenarios.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(name)) return;
            try
            {
                try
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        var pair = DemoScenarios.CreateScenario(name);
                        _data = pair.data;
                        var descriptors = pair.descriptors;
                        EnsureDataDefaults(descriptors);
                        _editor.Bind(new DictionaryDataSourceAdapter(_data), descriptors, _currentUserRole);
                    }));
                }
                catch
                {
                    var pair = DemoScenarios.CreateScenario(name);
                    _data = pair.data;
                    var descriptors = pair.descriptors; EnsureDataDefaults(descriptors);
                    _editor.Bind(new DictionaryDataSourceAdapter(_data), descriptors, _currentUserRole);
                }
            }
            finally { }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            PromptLoginAndBind();
            lblUser.Text = $"User: {_currentUserName} ({_currentUserRole})";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _currentUserName = "(not logged in)";
            _currentUserRole = UserRole.Guest; BindEditor();
            lblUser.Text = $"User: {_currentUserName} ({_currentUserRole})";
        }

        private void btnIpExamples_Click(object sender, EventArgs e)
        {
            if (_data != null && _data.TryGetValue("DeviceIP", out var val) && val != null)
            {
                var text = val.ToString();
                if (IpAddressValidator.Validate(text, out var err))
                {
                    MessageBox.Show("DeviceIP 格式正确: " + text, "DeviceIP 检查");
                }
                else
                {
                    MessageBox.Show("DeviceIP 无效: " + err + "\n示例: 192.168.1.100, 10.0.0.0/24", "DeviceIP 检查");
                }
            }
            else
            {
                MessageBox.Show("当前数据中未设置 DeviceIP。示例: 192.168.1.100 或 10.0.0.0/24", "DeviceIP 检查");
            }
        }
        private void BuildToolbar()
        {
            var ipSamplesPanel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0, 10, 10, 10) };
            string[] ipSamples = new[] { "192.168.1.100", "10.0.0.0/24", "2001:db8::1" };
            foreach (var sample in ipSamples)
            {
                var b = new Button { Text = sample, AutoSize = true, Tag = sample, Margin = new Padding(4, 0, 4, 0) };
                b.Click += (s, e) =>
                {
                    var txt = (s as Button)?.Tag?.ToString() ?? string.Empty;
                    if (string.IsNullOrEmpty(txt)) return;
                    // set into data and rebind editor so UI reflects the value
                    _data ??= new Dictionary<string, object>();
                    _data["DeviceIP"] = txt;
                    try
                    {
                        try { this.BeginInvoke(new Action(() => { BindEditor(); })); }
                        catch { BindEditor(); }
                    }
                    finally { }
                };
                ipSamplesPanel.Controls.Add(b);
            }
        }

        private void BindEditor()
        {
            var descriptors = LoadConfigDescriptors();
            descriptors.AddRange(BuildExtraDescriptors());
            EnsureDataDefaults(descriptors);

            _editor.Bind(new DictionaryDataSourceAdapter(_data), descriptors, _currentUserRole);
        }

        private void PromptLoginAndBind()
        {
            using (var dlg = new Frm_Login())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var user = dlg.txtUserName.Text.Trim() ?? string.Empty;
                    var pass = dlg.txtPassword.Text ?? string.Empty;

                    // Simple hard-coded credential mapping for demo purposes
                    if (string.Equals(user, "admin", StringComparison.OrdinalIgnoreCase) && pass == "123")
                        _currentUserRole = UserRole.Admin;
                    else if (string.Equals(user, "engineer", StringComparison.OrdinalIgnoreCase) && pass == "123")
                        _currentUserRole = UserRole.Engineer;
                    else if (string.Equals(user, "operator", StringComparison.OrdinalIgnoreCase) && pass == "123")
                        _currentUserRole = UserRole.Operator;
                    else
                        _currentUserRole = UserRole.Guest;

                    _currentUserName = user;
                    try
                    {
                        // 使用 BeginInvoke 使 overlay 先行绘制
                        this.BeginInvoke(new Action(() => { BindEditor(); }));
                    }
                    catch { BindEditor(); }
                    finally
                    {
                    }
                }
                else
                {
                    // If user cancels, default to Guest
                    _currentUserRole = UserRole.Guest;
                    _currentUserName = "(not logged in)";
                    try { this.BeginInvoke(new Action(() => { BindEditor(); })); }
                    catch { BindEditor(); }
                    finally { }
                }
            }
        }

        private void RegisterAsyncOptions()
        {
            AsyncOptionsProviderRegistry.Register("ModeProvider", async descriptor =>
            {
                await Task.Delay(50).ConfigureAwait(false);
                return new Dictionary<string, string>
                {
                    { "Basic", "Basic" },
                    { "Expert", "Expert" },
                    { "Admin", "Admin" }
                };
            });
        }


        private Dictionary<string, object> CreateInitialData()
        {
            return new Dictionary<string, object>
            {
                { "AppTitile", "Demo App" },
                { "MesDeviceName", "装配F线静音房检测1" },
                { "MesType", "静音房: 5" },
                { "MesApiUrl", "https://example.local/api" },
                { "EnableMesUpload", true },
                { "MesUploadInterval", 10 },
                { "Station", "JYF" },
                { "Debug", false },
                { "TestStepInterval", 5 },
                { "UserName", "Alice" },
                { "Password", "" },
                { "Notes", "Line 1\nLine 2" },
                { "Timeout", 10 },
                { "Enabled", true },
                { "Mode", "Basic" },
                { "Tags", new List<string> { "tag-a", "tag-b" } },
                { "RunDate", DateTime.Today },
                { "ThemeColor", Color.SteelBlue },
                { "ConfigPath", "" },
                { "OutputFolder", "" },
                { "Files", new List<string>() },
                { "Level", 3 },
                { "Choice", "B" },
                { "Delay", TimeSpan.FromSeconds(10) },
                { "Phone", "123-456-7890" },
                { "AdvancedField", "Visible only in Expert/Admin" },
                { "SensorGrid", new List<SensorSpec>
                    {
                        new SensorSpec { Name = "S1", Min = 0.1, Max = 0.9 },
                        new SensorSpec { Name = "S2", Min = 1.0, Max = 2.0 }
                    }
                }
            };
        }

        private List<ParameterDescriptor> LoadConfigDescriptors()
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "config.editor.json");
            if (!File.Exists(filePath))
                return new List<ParameterDescriptor>();

            var settings = new JsonSerializerSettings();
            settings.Converters.Add(new StringEnumConverter());

            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<ParameterDescriptor>>(json, settings)
                ?? new List<ParameterDescriptor>();
        }

        private List<ParameterDescriptor> BuildExtraDescriptors()
        {
            return new List<ParameterDescriptor>
            {
                new ParameterDescriptor
                {
                    Key = "UserName",
                    DisplayName = "User Name",
                    Editor = EditorType.Text,
                    IsRequired = true,
                    Description = "Single-line text"
                },
                new ParameterDescriptor
                {
                    Key = "Password",
                    DisplayName = "Password",
                    Editor = EditorType.Password
                },
                new ParameterDescriptor
                {
                    Key = "Notes",
                    DisplayName = "Notes",
                    Editor = EditorType.MultiLineText,
                    EditorVisibleLines = 3
                },
                new ParameterDescriptor
                {
                    Key = "Timeout",
                    DisplayName = "Timeout",
                    Editor = EditorType.Number,
                    MinValue = 0,
                    MaxValue = 120,
                    Increment = 1,
                    Unit = "sec"
                },
                new ParameterDescriptor
                {
                    Key = "Enabled",
                    DisplayName = "Enabled",
                    Editor = EditorType.Checkbox
                },
                new ParameterDescriptor
                {
                    Key = "Mode",
                    DisplayName = "Mode",
                    Editor = EditorType.Dropdown,
                    OptionsProviderKey = "ModeProvider"
                },
                new ParameterDescriptor
                {
                    Key = "Tags",
                    DisplayName = "Tags",
                    Editor = EditorType.StringArray,
                    Description = "One tag per line"
                },
                new ParameterDescriptor
                {
                    Key = "RunDate",
                    DisplayName = "Run Date",
                    Editor = EditorType.DatePicker
                },
                //new ParameterDescriptor
                //{
                //    Key = "ThemeColor",
                //    DisplayName = "Theme Color",
                //    Editor = EditorType.ColorPicker
                //},
                //new ParameterDescriptor
                //{
                //    Key = "ConfigPath",
                //    DisplayName = "Config File",
                //    Editor = EditorType.FilePath,
                //    FileDialogFilter = "Config files (*.json)|*.json|All files (*.*)|*.*",
                //    RequiredLevel = UserRole.Admin
                //},
                //new ParameterDescriptor
                //{
                //    Key = "OutputFolder",
                //    DisplayName = "Output Folder",
                //    Editor = EditorType.FolderPath,
                //    RequiredLevel = UserRole.Admin
                //},
                //new ParameterDescriptor
                //{
                //    Key = "Files",
                //    DisplayName = "Input Files",
                //    Editor = EditorType.FileMultiSelect,
                //    AllowMultiSelect = true,
                //    FileDialogFilter = "All files (*.*)|*.*",
                //    RequiredLevel = UserRole.Admin
                //},
                //new ParameterDescriptor
                //{
                //    Key = "Level",
                //    DisplayName = "Level (Slider)",
                //    Editor = EditorType.Slider,
                //    SliderMin = 0,
                //    SliderMax = 10,
                //    SliderTickFrequency = 1
                //},
                //new ParameterDescriptor
                //{
                //    Key = "Choice",
                //    DisplayName = "Radio Choice",
                //    Editor = EditorType.EnumRadioGroup,
                //    RadioGroupColumns = 2,
                //    Options = new Dictionary<string, string>
                //    {
                //        { "A", "Option A" },
                //        { "B", "Option B" },
                //        { "C", "Option C" }
                //    }
                //},
                //new ParameterDescriptor
                //{
                //    Key = "Delay",
                //    DisplayName = "Delay (TimeSpan)",
                //    Editor = EditorType.TimeSpanPicker,
                //    TimeSpanMin = TimeSpan.FromSeconds(1),
                //    TimeSpanMax = TimeSpan.FromMinutes(5),
                //    TimeSpanFormat = "c"
                //},
                //new ParameterDescriptor
                //{
                //    Key = "Phone",
                //    DisplayName = "Masked Phone",
                //    Editor = EditorType.MaskedText,
                //    MaskPattern = "000-000-0000",
                //    MaskPromptChar = "_"
                //},
                //new ParameterDescriptor
                //{
                //    Key = "AdvancedField",
                //    DisplayName = "Advanced Field",
                //    Editor = EditorType.Text,
                //    VisibleWhenExpression = "Mode in ['Expert','Admin'] && Enabled == true",
                //    RequiredLevel = UserRole.Engineer
                //},
                //new ParameterDescriptor
                //{
                //    Key = "SensorGrid",
                //    DisplayName = "Sensors",
                //    Editor = EditorType.Grid,
                //    GridItemType = typeof(SensorSpec),
                //    GridColumns = new List<GridColumnDescriptor>
                //    {
                //        new GridColumnDescriptor { HeaderText = "Name", DataPropertyName = "Name" },
                //        new GridColumnDescriptor { HeaderText = "Min", DataPropertyName = "Min" },
                //        new GridColumnDescriptor { HeaderText = "Max", DataPropertyName = "Max" }
                //    }
                //}
            };
        }
        private void EnsureDataDefaults(IEnumerable<ParameterDescriptor> descriptors)
        {
            foreach (var descriptor in descriptors)
            {
                if (string.IsNullOrWhiteSpace(descriptor.Key))
                    continue;

                if (_data.ContainsKey(descriptor.Key))
                    continue;

                if (descriptor.DefaultValue != null)
                {
                    _data[descriptor.Key] = descriptor.DefaultValue;
                    continue;
                }

                _data[descriptor.Key] = descriptor.Editor switch
                {
                    EditorType.Checkbox => false,
                    EditorType.Number => 0,
                    EditorType.Dropdown => descriptor.Options?.Keys.FirstOrDefault() ?? string.Empty,
                    EditorType.StringArray => new List<string>(),
                    EditorType.DatePicker => DateTime.Today,
                    EditorType.ColorPicker => Color.LightSteelBlue,
                    EditorType.FileMultiSelect => new List<string>(),
                    EditorType.Slider => descriptor.SliderMin ?? 0,
                    EditorType.EnumRadioGroup => descriptor.Options?.Keys.FirstOrDefault() ?? string.Empty,
                    EditorType.TimeSpanPicker => TimeSpan.FromSeconds(1),
                    EditorType.Schedule => new List<string>(),
                    EditorType.Range => new List<decimal> { 0m, 0m },
                    _ => string.Empty
                };
            }
        }

    }
}
