namespace ZL.ParamEditor.Demo
{
    public static class DemoScenarios
    {
        public static IEnumerable<string> GetScenarioNames() => new[] { "IoT Device Calibration", "Production Line - PID", "Building HVAC" };

        public static (List<ParameterDescriptor> descriptors, Dictionary<string, object> data) CreateScenario(string name)
        {
            switch (name)
            {
                case "IoT Device Calibration":
                    return CreateIoTCalibration();
                case "Production Line - PID":
                    return CreatePIDScenario();
                case "Building HVAC":
                    return CreateHVACScenario();
                default:
                    return (new List<ParameterDescriptor>(), new Dictionary<string, object>());
            }
        }

        private static (List<ParameterDescriptor>, Dictionary<string, object>) CreateIoTCalibration()
        {
            var desc = new List<ParameterDescriptor>
            {
                new ParameterDescriptor { Key = "CalibrationMode", DisplayName = "Calibration Mode", Editor = EditorType.Dropdown, Options = new Dictionary<string,string> { { "Auto", "Auto" }, { "Manual", "Manual" } }, RequiredLevel = UserRole.Operator, DefaultValue = "Auto" },
                new ParameterDescriptor { Key = "Gain", DisplayName = "Gain", Editor = EditorType.Number, MinValue = -100, MaxValue = 100, Increment = 0.01m, RequiredLevel = UserRole.Engineer, DefaultValue = 1.0m },
                new ParameterDescriptor { Key = "Offset", DisplayName = "Offset", Editor = EditorType.Number, MinValue = -50, MaxValue = 50, Increment = 0.01m, RequiredLevel = UserRole.Engineer, DefaultValue = 0.0m },
                new ParameterDescriptor { Key = "SensorThreshold", DisplayName = "Sensor Threshold Range", Editor = EditorType.Range, RequiredLevel = UserRole.Engineer, DefaultValue = new List<decimal> { 0.1m, 0.9m } },
                new ParameterDescriptor { Key = "ApplyCalibration", DisplayName = "Apply Calibration", Editor = EditorType.Checkbox, RequiredLevel = UserRole.Operator, DefaultValue = false },
                new ParameterDescriptor { Key = "CalibrationDate", DisplayName = "Calibration Date", Editor = EditorType.DatePicker, RequiredLevel = UserRole.Operator, DefaultValue = DateTime.Today },
                new ParameterDescriptor { Key = "DeviceIP", DisplayName = "Device IP / CIDR", Editor = EditorType.IPAddress, RequiredLevel = UserRole.Engineer, DefaultValue = "192.168.1.100" }
            };

            var data = new Dictionary<string, object>
            {
                { "CalibrationMode", "Auto" },
                { "Gain", 1.0m },
                { "Offset", 0.0m },
                { "SensorThreshold", new List<decimal> { 0.1m, 0.9m } },
                { "ApplyCalibration", false },
                { "CalibrationDate", DateTime.Today },
                { "DeviceIP", "192.168.1.100" }
            };

            return (desc, data);
        }

        private static (List<ParameterDescriptor>, Dictionary<string, object>) CreatePIDScenario()
        {
            var desc = new List<ParameterDescriptor>
            {
                new ParameterDescriptor { Key = "P", DisplayName = "Proportional (P)", Editor = EditorType.Number, MinValue = 0, MaxValue = 1000, Increment = 0.1m, RequiredLevel = UserRole.Engineer, DefaultValue = 1.0m },
                new ParameterDescriptor { Key = "I", DisplayName = "Integral (I)", Editor = EditorType.Number, MinValue = 0, MaxValue = 1000, Increment = 0.01m, RequiredLevel = UserRole.Engineer, DefaultValue = 0.01m },
                new ParameterDescriptor { Key = "D", DisplayName = "Derivative (D)", Editor = EditorType.Number, MinValue = 0, MaxValue = 1000, Increment = 0.01m, RequiredLevel = UserRole.Engineer, DefaultValue = 0.001m },
                new ParameterDescriptor { Key = "OutputRange", DisplayName = "Output Range", Editor = EditorType.Range, RequiredLevel = UserRole.Engineer, DefaultValue = new List<decimal> { 0m, 100m } },
                new ParameterDescriptor { Key = "Setpoint", DisplayName = "Setpoint", Editor = EditorType.Number, MinValue = -10000, MaxValue = 10000, Increment = 0.1m, RequiredLevel = UserRole.Operator, DefaultValue = 0m },
                new ParameterDescriptor { Key = "AutoTune", DisplayName = "Enable AutoTune", Editor = EditorType.Checkbox, RequiredLevel = UserRole.Operator, DefaultValue = false },
                new ParameterDescriptor { Key = "MaxOutput", DisplayName = "Max Output", Editor = EditorType.Number, MinValue = 0, MaxValue = 100, Increment = 1m, RequiredLevel = UserRole.Engineer, DefaultValue = 100m }
            };

            var data = new Dictionary<string, object>
            {
                { "P", 1.0m },
                { "I", 0.01m },
                { "D", 0.001m },
                { "OutputRange", new List<decimal> { 0m, 100m } },
                { "Setpoint", 50m },
                { "AutoTune", false },
                { "MaxOutput", 100m }
            };

            return (desc, data);
        }

        private static (List<ParameterDescriptor>, Dictionary<string, object>) CreateHVACScenario()
        {
            var desc = new List<ParameterDescriptor>
            {
                new ParameterDescriptor { Key = "TemperatureSetpoint", DisplayName = "Temperature Setpoint (°C)", Editor = EditorType.Number, MinValue = 10, MaxValue = 30, Increment = 0.1m, RequiredLevel = UserRole.Operator, DefaultValue = 22.0m },
                new ParameterDescriptor { Key = "Mode", DisplayName = "Mode", Editor = EditorType.Dropdown, Options = new Dictionary<string,string> { { "Cool", "Cool" }, { "Heat", "Heat" }, { "Auto", "Auto" } }, RequiredLevel = UserRole.Operator, DefaultValue = "Auto" },
                new ParameterDescriptor { Key = "FanSpeed", DisplayName = "Fan Speed", Editor = EditorType.Dropdown, Options = new Dictionary<string,string> { { "Low", "Low" }, { "Medium", "Medium" }, { "High", "High" } }, RequiredLevel = UserRole.Operator, DefaultValue = "Medium" },
                new ParameterDescriptor { Key = "Schedule", DisplayName = "Schedule (Lines)", Editor = EditorType.Schedule, RequiredLevel = UserRole.Engineer, DefaultValue = new List<string> { "06:00-22:00:22", "22:00-06:00:18" } }
            };

            var data = new Dictionary<string, object>
            {
                { "TemperatureSetpoint", 22.0m },
                { "Mode", "Auto" },
                { "FanSpeed", "Medium" },
                { "Schedule", new List<string> { "06:00-22:00:22", "22:00-06:00:18" } }
            };

            return (desc, data);
        }
    }
}