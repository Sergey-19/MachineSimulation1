namespace MachineSimulation.Core;

public sealed class ConveyorPart
{
    public int Id { get; set; }
    /// <summary>0..400mm along conveyor.</summary>
    public double XMm { get; set; }
    /// <summary>0mm = on belt, >0 = pushed into NG bin.</summary>
    public double YOffsetMm { get; set; }
    public bool IsNg { get; set; }
    public bool Pushed { get; set; }
}

public sealed class ConveyorSorterScenario : IMachineScenario
{
    public MachineType Type => MachineType.ConveyorSorter;
    public string Title => "Bài 3: Băng Tải Phân Loại (Conveyor + Pusher Cylinder)";
    public string Description =>
        "Thực hành điều khiển băng tải (DO 0), xi lanh đẩy khí nén (DO 1) dựa theo cảm biến phát hiện phôi OK/NG.";

    public const double BeltLengthMm = 400.0;
    public const double EntrySensorX = 45.0;
    public const double SortZoneX = 210.0;
    public const double ExitSensorX = 365.0;

    public List<AxisState> Axes { get; } = new();
    public List<CylinderState> Cylinders { get; } = new();
    public List<IoChannelInfo> DigitalInputs { get; } = new();
    public List<IoChannelInfo> DigitalOutputs { get; } = new();
    public int GoodCount { get; private set; }
    public int NgCount { get; private set; }
    public string StatusMessage { get; set; } = "Ready - Bật DO 0 (CONVEYOR_RUN) để chạy băng tải";

    public List<ConveyorPart> Parts { get; } = new();
    public double BeltOffsetVisual { get; private set; }

    private int _nextPartId = 1;
    private double _spawnCooldown;

    public ConveyorSorterScenario()
    {
        Reset();
    }

    public void Reset()
    {
        Axes.Clear();
        // Optional auxiliary stopper/guide axis so motion API still works on this tab too
        Axes.Add(AxisKinematics.Create(0, "Stopper / Guide (0..100mm)", 0, 100, 80));

        Cylinders.Clear();
        Cylinders.Add(new CylinderState { Index = 0, Name = "PUSHER_CYL (DO 1)" });

        DigitalInputs.Clear();
        DigitalInputs.Add(new IoChannelInfo { Channel = 0, Name = "SENSOR_ENTRY", Description = "Cảm biến đầu vào băng tải (45mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 1, Name = "SENSOR_SORT_ZONE", Description = "Cảm biến vùng đẩy xi lanh (210mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 2, Name = "SENSOR_IS_NG", Description = "Cảm biến nhận diện hàng NG tại vùng đẩy" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 3, Name = "PUSHER_RETRACTED", Description = "Cảm biến xi lanh đẩy đã thu về" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 4, Name = "PUSHER_EXTENDED", Description = "Cảm biến xi lanh đẩy đã đẩy hết hành trình" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 5, Name = "SENSOR_GOOD_EXIT", Description = "Cảm biến cuối băng tải (365mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 6, Name = "START_BTN", Description = "Nút nhấn START" });

        DigitalOutputs.Clear();
        DigitalOutputs.Add(new IoChannelInfo { Channel = 0, Name = "CONVEYOR_RUN", Description = "Chạy động cơ băng tải" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 1, Name = "PUSHER_EXTEND", Description = "Van điện từ đẩy xi lanh loại NG" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 2, Name = "LAMP_RUN", Description = "Đèn báo chạy" });

        Parts.Clear();
        _nextPartId = 1;
        _spawnCooldown = 0.2;
        GoodCount = 0;
        NgCount = 0;
        BeltOffsetVisual = 0;
        SpawnPart(isNg: false);
        StatusMessage = "Ready - Bật DO 0 (CONVEYOR_RUN) để chạy băng tải";
        UpdateSensors();
    }

    private void SpawnPart(bool isNg)
    {
        Parts.Add(new ConveyorPart
        {
            Id = _nextPartId++,
            XMm = 15.0,
            YOffsetMm = 0,
            IsNg = isNg,
            Pushed = false
        });
    }

    public void Step(double dtSeconds, bool eStopActive)
    {
        AxisKinematics.Step(Axes[0], dtSeconds, eStopActive);

        Cylinders[0].CommandExtend = !eStopActive && DigitalOutputs[1].Value;
        AxisKinematics.StepCylinder(Cylinders[0], dtSeconds, 0.30);

        bool beltRunning = !eStopActive && DigitalOutputs[0].Value;
        const double beltSpeedMmPerSec = 75.0;

        if (beltRunning)
        {
            BeltOffsetVisual = (BeltOffsetVisual + beltSpeedMmPerSec * dtSeconds) % 24.0;
            _spawnCooldown -= dtSeconds;
            if (_spawnCooldown <= 0 && Parts.Count < 4 && !Parts.Any(p => p.XMm < 95.0))
            {
                bool nextNg = (_nextPartId % 2 == 0);
                SpawnPart(nextNg);
                _spawnCooldown = 2.0;
            }
        }

        double pusherStrokeMm = Cylinders[0].PositionNormalized * 65.0;

        for (int i = Parts.Count - 1; i >= 0; i--)
        {
            var part = Parts[i];

            if (!part.Pushed && beltRunning)
            {
                part.XMm += beltSpeedMmPerSec * dtSeconds;
            }

            // Check pusher collision at SortZoneX
            if (!part.Pushed && Math.Abs(part.XMm - SortZoneX) <= 22.0 && pusherStrokeMm >= 20.0)
            {
                part.YOffsetMm = Math.Max(part.YOffsetMm, pusherStrokeMm);
                if (pusherStrokeMm >= 52.0)
                {
                    part.Pushed = true;
                    if (part.IsNg)
                    {
                        NgCount++;
                        StatusMessage = $"Đã đẩy phôi NG #{part.Id} vào khay NG! (NG: {NgCount})";
                    }
                    else
                    {
                        StatusMessage = $"Cảnh báo: Đẩy nhầm phôi OK #{part.Id} vào khay NG!";
                    }
                }
            }

            if (part.Pushed)
            {
                part.YOffsetMm += 90.0 * dtSeconds;
                if (part.YOffsetMm > 110.0)
                {
                    Parts.RemoveAt(i);
                    continue;
                }
            }
            else if (part.XMm >= BeltLengthMm)
            {
                if (!part.IsNg)
                {
                    GoodCount++;
                    StatusMessage = $"Phôi OK #{part.Id} vào khay GOOD! (OK: {GoodCount})";
                }
                else
                {
                    StatusMessage = $"Cảnh báo: Phôi NG #{part.Id} bị lọt vào khay GOOD!";
                }
                Parts.RemoveAt(i);
            }
        }

        UpdateSensors();
    }

    private void UpdateSensors()
    {
        DigitalInputs[0].Value = Parts.Any(p => !p.Pushed && Math.Abs(p.XMm - EntrySensorX) <= 14.0);
        var atSort = Parts.FirstOrDefault(p => !p.Pushed && Math.Abs(p.XMm - SortZoneX) <= 16.0);
        DigitalInputs[1].Value = atSort != null;
        DigitalInputs[2].Value = atSort != null && atSort.IsNg;
        DigitalInputs[3].Value = Cylinders[0].RetractedSensor;
        DigitalInputs[4].Value = Cylinders[0].ExtendedSensor;
        DigitalInputs[5].Value = Parts.Any(p => !p.Pushed && Math.Abs(p.XMm - ExitSensorX) <= 14.0);
    }

    public void SetDigitalInputManual(int channel, bool value)
    {
        if (channel == 6) DigitalInputs[6].Value = value;
    }

    public void TriggerCustomAction(string actionName)
    {
        if (actionName == "SpawnOK") SpawnPart(false);
        else if (actionName == "SpawnNG") SpawnPart(true);
    }
}
