namespace MachineSimulation.Core;

public sealed class PickAndPlaceScenario : IMachineScenario
{
    public MachineType Type => MachineType.PickAndPlace;
    public string Title => "Bài 2: Gắp & Đặt (2-Axis XZ + Vacuum + Cylinder)";
    public string Description =>
        "Thực hành điều khiển đồng bộ trục X (0..400mm), trục Z (0..150mm), hút chân không (DO 0) và đọc cảm biến phôi.";

    public const double PickX = 60.0;
    public const double PlaceX = 320.0;
    public const double WorkZ = 120.0;

    public List<AxisState> Axes { get; } = new();
    public List<CylinderState> Cylinders { get; } = new();
    public List<IoChannelInfo> DigitalInputs { get; } = new();
    public List<IoChannelInfo> DigitalOutputs { get; } = new();
    public int GoodCount { get; private set; }
    public int NgCount { get; private set; }
    public string StatusMessage { get; set; } = "Ready - Pick @ X=60,Z=120 -> Place @ X=320,Z=120";

    public bool PartAtPick { get; private set; } = true;
    public bool PartInGripper { get; private set; }
    public bool PartAtPlace { get; private set; }
    public double PartX { get; private set; } = PickX;
    public double PartZ { get; private set; } = WorkZ;

    private double _placeClearTimer;

    public PickAndPlaceScenario()
    {
        Reset();
    }

    public void Reset()
    {
        Axes.Clear();
        Axes.Add(AxisKinematics.Create(0, "X - Gantry (400mm)", 0, 400, 140));
        Axes.Add(AxisKinematics.Create(1, "Z - Vertical (150mm)", 0, 150, 100));

        Cylinders.Clear();
        Cylinders.Add(new CylinderState { Index = 0, Name = "CLAMP_CYL (DO 1)" });

        DigitalInputs.Clear();
        DigitalInputs.Add(new IoChannelInfo { Channel = 0, Name = "X_HOME", Description = "Cảm biến gốc X (0mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 1, Name = "Z_HOME", Description = "Cảm biến gốc Z (0mm - Trên cùng)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 2, Name = "PART_AT_PICK", Description = "Cảm biến có phôi tại vị trí gắp (X=60)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 3, Name = "VACUUM_OK", Description = "Cảm biến áp suất hút chân không (đã giữ phôi)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 4, Name = "PART_AT_PLACE", Description = "Cảm biến có phôi tại vị trí đặt (X=320)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 5, Name = "CYL_RETRACTED", Description = "Xi lanh kẹp mở (rút về)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 6, Name = "CYL_EXTENDED", Description = "Xi lanh kẹp đóng (đẩy ra)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 7, Name = "START_BTN", Description = "Nút nhấn START" });

        DigitalOutputs.Clear();
        DigitalOutputs.Add(new IoChannelInfo { Channel = 0, Name = "VACUUM_ON", Description = "Bật van hút chân không" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 1, Name = "CLAMP_CYL", Description = "Điều khiển xi lanh kẹp trạm đặt" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 2, Name = "LAMP_RUN", Description = "Đèn báo chạy" });

        PartAtPick = true;
        PartInGripper = false;
        PartAtPlace = false;
        PartX = PickX;
        PartZ = WorkZ;
        _placeClearTimer = 0;
        GoodCount = 0;
        NgCount = 0;
        StatusMessage = "Ready - Có phôi mới tại trạm Pick (X=60mm)";
        UpdateSensors();
    }

    public void Step(double dtSeconds, bool eStopActive)
    {
        var x = Axes[0];
        var z = Axes[1];

        AxisKinematics.Step(x, dtSeconds, eStopActive);
        AxisKinematics.Step(z, dtSeconds, eStopActive);

        Cylinders[0].CommandExtend = DigitalOutputs[1].Value;
        AxisKinematics.StepCylinder(Cylinders[0], dtSeconds, 0.35);

        bool vacuumOn = DigitalOutputs[0].Value && !eStopActive;

        // Pick logic
        if (PartAtPick && !PartInGripper && vacuumOn)
        {
            if (Math.Abs(x.PositionMm - PickX) <= 6.0 && z.PositionMm >= WorkZ - 6.0)
            {
                PartAtPick = false;
                PartInGripper = true;
                StatusMessage = "Đã hút phôi thành công! Nâng Z về 0 trước khi di chuyển X.";
            }
        }

        // Update carried part position
        if (PartInGripper)
        {
            PartX = x.PositionMm;
            PartZ = z.PositionMm;

            // Place logic
            if (!vacuumOn)
            {
                PartInGripper = false;
                if (Math.Abs(x.PositionMm - PlaceX) <= 8.0 && z.PositionMm >= WorkZ - 10.0)
                {
                    PartAtPlace = true;
                    PartX = PlaceX;
                    PartZ = WorkZ;
                    GoodCount++;
                    _placeClearTimer = 1.5;
                    StatusMessage = $"Đặt phôi thành công! Tổng sản phẩm: {GoodCount}";
                }
                else
                {
                    NgCount++;
                    PartAtPick = true;
                    PartX = PickX;
                    PartZ = WorkZ;
                    StatusMessage = "Cảnh báo: Thả phôi sai vị trí! Phôi mới đã được cấp lại.";
                }
            }
        }

        // Auto-clear placed part and respawn at pick station after 1.5s for continuous cycle practice
        if (PartAtPlace)
        {
            _placeClearTimer -= dtSeconds;
            if (_placeClearTimer <= 0)
            {
                PartAtPlace = false;
                PartAtPick = true;
                PartX = PickX;
                PartZ = WorkZ;
                StatusMessage = "Phôi mới sẵn sàng tại trạm Pick (X=60mm)";
            }
        }

        UpdateSensors();
    }

    private void UpdateSensors()
    {
        DigitalInputs[0].Value = Axes[0].HomeSensor;
        DigitalInputs[1].Value = Axes[1].HomeSensor;
        DigitalInputs[2].Value = PartAtPick;
        DigitalInputs[3].Value = PartInGripper && DigitalOutputs[0].Value;
        DigitalInputs[4].Value = PartAtPlace;
        DigitalInputs[5].Value = Cylinders[0].RetractedSensor;
        DigitalInputs[6].Value = Cylinders[0].ExtendedSensor;
    }

    public void SetDigitalInputManual(int channel, bool value)
    {
        if (channel == 7) DigitalInputs[7].Value = value;
    }

    public void TriggerCustomAction(string actionName)
    {
        if (actionName == "SpawnPart" && !PartInGripper)
        {
            PartAtPick = true;
            PartAtPlace = false;
            PartX = PickX;
            PartZ = WorkZ;
            StatusMessage = "Đã cấp phôi mới tại trạm Pick (X=60mm)";
            UpdateSensors();
        }
    }
}
