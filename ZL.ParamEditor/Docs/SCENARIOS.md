# Demo Scenarios

本文档描述 Demo 中预置的行业场景（方便演示与客户演练）。当前 Demo 已包含以下场景：

- IoT Device Calibration
- Production Line - PID
- Building HVAC

每个场景包含：

- 一组参数描述符（ParameterDescriptor）
- 一组示例数据（Dictionary<string, object>）

## 使用方法

在 Demo 窗口顶部的工具栏中选择场景，然后点击 `Load Scenario`。Demo 会：

1. 显示短暂的遮罩（过渡提示）
2. 载入场景的参数描述符与示例数据
3. 将示例数据绑定到 Editor

## 场景详情

### IoT Device Calibration

适用场景：设备校准、传感器标定。
关键参数：CalibrationMode (Auto/Manual)、Gain、Offset、ApplyCalibration、CalibrationDate。
示例用途：展示如何在现场快速调整标定系数并应用到设备。

### Production Line - PID

适用场景：生产线 PID 控制器调参。
关键参数：P、I、D、Setpoint、AutoTune、MaxOutput。
示例用途：展示工程师如何微调 PID 参数以获得稳定性与响应速度的权衡。

### Building HVAC

适用场景：楼宇暖通空调配置。
关键参数：TemperatureSetpoint、Mode (Cool/Heat/Auto)、FanSpeed、Schedule（多行文本/行列表）。
示例用途：演示运营如何设定节能模式或定时策略。

---

建议：在与客户演示时，先选择一个场景，演示“角色切换（Guest -> Engineer -> Admin）如何影响参数可见性”，然后修改并 Apply，最后用 `View Data` 展示最终 Payload。
