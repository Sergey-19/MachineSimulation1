namespace MachineSimulation.Core;

public sealed class VitmeSingleAxisScenario : IMachineScenario
{
    public MachineType Type => MachineType.VitmeSingleAxis;
    public string Title => "Bài 1: Trục Vitme Đơn (Ballscrew 300mm)";
    public string Description =>
        "Thực hành Servo On, Homing, Move_Jog_Plus/Minus, Move_Abs và đọc cảm biến vị trí (DI 0..4).";

    public List<AxisState> Axes { get; } = new();
    public List<CylinderState> Cylinders { get; } = new();
    public List<IoChannelInfo> DigitalInputs { get; } = new();
    public List<IoChannelInfo> DigitalOutputs { get; } = new();
    public int GoodCount { get; private set; }
    public int NgCount { get; private set; }
    public string StatusMessage { get; set; } = "Ready - Call Servo_On(0), Home(0), Move_Jog_Plus(0, 200)";

    public VitmeSingleAxisScenario()
    {
        Reset();
    }

    public void Reset()
    {
        Axes.Clear();
        Axes.Add(AxisKinematics.Create(0, "X - Vitme 300mm", 0, 300, 100));

        Cylinders.Clear();

        DigitalInputs.Clear();
        DigitalInputs.Add(new IoChannelInfo { Channel = 0, Name = "X_HOME", Description = "Cảm biến gốc X (0mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 1, Name = "X_LIMIT_NEG", Description = "Giới hạn âm (<= 0.5mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 2, Name = "X_LIMIT_POS", Description = "Giới hạn dương (>= 299.5mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 3, Name = "POS_100MM", Description = "Cảm biến vị trí 100mm (±2mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 4, Name = "POS_200MM", Description = "Cảm biến vị trí 200mm (±2mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 5, Name = "START_BTN", Description = "Nút nhấn START trên máy" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 6, Name = "STOP_BTN", Description = "Nút nhấn STOP trên máy" });

        DigitalOutputs.Clear();
        DigitalOutputs.Add(new IoChannelInfo { Channel = 0, Name = "LAMP_RUN", Description = "Đèn báo chạy (Xanh)" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 1, Name = "LAMP_ALARM", Description = "Đèn báo lỗi (Đỏ)" });

        GoodCount = 0;
        NgCount = 0;
        StatusMessage = "Ready - Trục Vitme 300mm sẵn sàng";
        UpdateSensors();
    }

    public void Step(double dtSeconds, bool eStopActive)
    {
        AxisKinematics.Step(Axes[0], dtSeconds, eStopActive);
        UpdateSensors();
    }

    private void UpdateSensors()
    {
        var x = Axes[0];
        DigitalInputs[0].Value = x.HomeSensor;
        DigitalInputs[1].Value = x.NegLimitSensor;
        DigitalInputs[2].Value = x.PosLimitSensor;
        DigitalInputs[3].Value = Math.Abs(x.PositionMm - 100.0) <= 2.0;
        DigitalInputs[4].Value = Math.Abs(x.PositionMm - 200.0) <= 2.0;
    }

    public void SetDigitalInputManual(int channel, bool value)
    {
        if (channel >= 5 && channel < DigitalInputs.Count)
        {
            DigitalInputs[channel].Value = value;
        }
    }

    public void TriggerCustomAction(string actionName)
    {
        if (actionName == "CountCycle") GoodCount++;
    }
}
