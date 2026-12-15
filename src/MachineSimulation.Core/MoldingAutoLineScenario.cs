namespace MachineSimulation.Core;

public sealed class PanelSampleData
{
    public double SimulatedHeightMm { get; set; }
    public double SimulatedWidthMm { get; set; }
    public double MeasuredHeightMm { get; set; }
    public double MeasuredWidthMm { get; set; }
    public JigInspectionStatus Status { get; set; } = JigInspectionStatus.Loaded;
    public string ResultNote { get; set; } = "Chờ kiểm";
}

public sealed class ConveyorPanelPair
{
    public int Id { get; set; }
    public double CenterXMm { get; set; }
    public PanelSampleData Left { get; set; } = new();
    public PanelSampleData Right { get; set; } = new();
}

public enum RobotTaskState
{
    Idle = 0,
    MoveToInputPick = 1,
    GripInputPair = 2,
    MoveToStageLoad = 3,
    PlaceStagePair = 4,
    MoveToStageUnload = 5,
    GripStagePair = 6,
    MoveToOutputPlace = 7,
    PlaceOutputPair = 8,
    ReturnPark = 9
}

public sealed class MoldingAutoLineScenario : IMachineScenario
{
    public MachineType Type => MachineType.MoldingAutoLine;
    public string Title => "Bài 5: Molding Auto Line (Băng tải cặp Panel + Tay Robot + Vision)";
    public string Description =>
        "Dây chuyền tự động nâng cấp từ Bài 4: Băng tải cấp từng cặp panel, Tay Robot gắp cặp panel vào JIG #1/#2 (Giá đỡ 1) và JIG #3/#4 (Giá đỡ 2) chạy song song, Vision X quét đo SPEC, rồi Robot trả sang băng tải đầu ra.";

    public const double CameraMaxX = 600.0;
    public const double StageMaxY = 280.0;
    public const double LoadPosY = 0.0;
    public const double VisionCenterY = 220.0;
    public const double PanelHalfW = 17.0;
    public const double PanelHalfH = 32.0;
    public const double InspectEntryY = VisionCenterY - PanelHalfH; // 188mm
    public const double InspectFarY = VisionCenterY + PanelHalfH;   // 252mm

    public const double RobotParkX = 300.0;
    public const double RobotParkY = -28.0;
    public const double InConvStartX = 25.0;
    public const double InConvEntrySensorX = 55.0;
    public const double InConvPickX = 235.0;
    public const double InConvEndX = 285.0;
    public const double OutConvPlaceX = 375.0;
    public const double OutConvEndX = 570.0;
    public const double ConveyorY = -75.0;

    public static readonly double[] JigXCenters = [105.0, 195.0, 405.0, 495.0];

    public List<AxisState> Axes { get; } = new();
    public List<CylinderState> Cylinders { get; } = new();
    public List<IoChannelInfo> DigitalInputs { get; } = new();
    public List<IoChannelInfo> DigitalOutputs { get; } = new();
    public int GoodCount { get; private set; }
    public int NgCount { get; private set; }
    public string StatusMessage { get; set; } = "Ready";

    public MoldingSpec Spec { get; } = new();
    public List<MoldingJigState> Jigs { get; } = new();
    public List<ConveyorPanelPair> InputPairs { get; } = new();
    public List<ConveyorPanelPair> OutputPairs { get; } = new();
    public ConveyorPanelPair? RobotHeldPair { get; private set; }

    public StageMotionState Stage1State { get; private set; }
    public StageMotionState Stage2State { get; private set; }
    public RobotTaskState RobotState { get; private set; }
    public int ActiveVisionJigIndex { get; private set; } = -1;
    public bool IsVisionScanning => ActiveVisionJigIndex >= 0 || _manualScanTimer > 0;
    public double InBeltOffsetVisual { get; private set; }
    public double OutBeltOffsetVisual { get; private set; }

    private readonly Queue<int> _visionQueue = new();
    private int _visionSubStep;
    private int _robotTargetStage = 1;
    private double _robotDwellTimer;
    private double _inSpawnCooldown;
    private int _nextPairId = 1;
    private double _manualScanTimer;
    private int _manualScanJigIndex = -1;
    private bool _prevGripperCmd;
    private bool _prevVisionTrigger;
    private readonly Random _rng = new(20265);

    public MoldingAutoLineScenario()
    {
        Reset();
    }

    public void Reset()
    {
        Axes.Clear();
        Axes.Add(AxisKinematics.Create(0, "X - Camera Vision (600mm)", 0, CameraMaxX, 280));
        Axes.Add(AxisKinematics.Create(1, "Y1 - Giá đỡ 1 (280mm)", 0, StageMaxY, 180));
        Axes.Add(AxisKinematics.Create(2, "Y2 - Giá đỡ 2 (280mm)", 0, StageMaxY, 180));
        Axes.Add(AxisKinematics.Create(3, "R_X - Tay Robot X (600mm)", 0, CameraMaxX, 260));
        Axes.Add(AxisKinematics.Create(4, "R_Y - Tay Robot Y (-100..60mm)", -100, 60, 180));

        // Park robot at center
        Axes[3].PositionMm = RobotParkX;
        Axes[3].TargetMm = RobotParkX;
        Axes[4].PositionMm = RobotParkY;
        Axes[4].TargetMm = RobotParkY;

        Cylinders.Clear();

        DigitalInputs.Clear();
        DigitalInputs.Add(new IoChannelInfo { Channel = 0, Name = "IN_CONV_ENTRY", Description = "Sensor đỏ đầu băng tải cấp" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 1, Name = "IN_CONV_PICK_READY", Description = "Sensor đỏ vị trí tay robot gắp cặp panel" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 2, Name = "Y1_OUT_POS", Description = "Giá đỡ 1 ở vị trí nhận/trả hàng" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 3, Name = "Y1_IN_POS", Description = "Sensor đỏ Giá đỡ 1 trong buồng kiểm tra" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 4, Name = "Y2_OUT_POS", Description = "Sensor đỏ Giá đỡ 2 ở vị trí nhận/trả hàng" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 5, Name = "Y2_IN_POS", Description = "Sensor đỏ Giá đỡ 2 trong buồng kiểm tra" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 6, Name = "X_HOME", Description = "Sensor gốc Camera Vision X (0mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 7, Name = "JIG1_PRESENT", Description = "Có panel trên JIG #1" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 8, Name = "JIG2_PRESENT", Description = "Có panel trên JIG #2" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 9, Name = "JIG3_PRESENT", Description = "Có panel trên JIG #3" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 10, Name = "JIG4_PRESENT", Description = "Có panel trên JIG #4" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 11, Name = "ROBOT_HAS_PAIR", Description = "Tay robot đang giữ cặp panel" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 12, Name = "VISION_SCANNING", Description = "Camera Vision đang quét đo" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 13, Name = "VISION_LAST_OK", Description = "Kết quả đo gần nhất OK" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 14, Name = "VISION_LAST_NG", Description = "Kết quả đo gần nhất NG" });

        DigitalOutputs.Clear();
        DigitalOutputs.Add(new IoChannelInfo { Channel = 0, Name = "ROBOT_GRIPPER", Description = "Đóng/mở kẹp đôi tay robot" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 1, Name = "IN_CONV_RUN", Description = "Chạy băng tải cấp cặp panel", Value = true });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 2, Name = "OUT_CONV_RUN", Description = "Chạy băng tải nhận cặp panel", Value = true });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 3, Name = "AUTO_LINE_RUN", Description = "Chế độ tự động toàn dây chuyền", Value = true });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 4, Name = "LAMP_NG_ALARM", Description = "Đèn cảnh báo phát hiện NG" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 5, Name = "VISION_TRIGGER", Description = "Kích hoạt Vision đo (dùng cho SDK)" });

        Jigs.Clear();
        for (int i = 0; i < 4; i++)
        {
            Jigs.Add(new MoldingJigState
            {
                JigNumber = i + 1,
                StageIndex = i < 2 ? 1 : 2,
                XCenterMm = JigXCenters[i],
                HasPanel = false,
                Status = JigInspectionStatus.Empty,
                ResultNote = "Trống"
            });
        }

        InputPairs.Clear();
        OutputPairs.Clear();
        RobotHeldPair = null;
        _visionQueue.Clear();
        ActiveVisionJigIndex = -1;
        _visionSubStep = 0;
        Stage1State = StageMotionState.AtLoadPos;
        Stage2State = StageMotionState.AtLoadPos;
        RobotState = RobotTaskState.Idle;
        _robotTargetStage = 1;
        _robotDwellTimer = 0;
        _inSpawnCooldown = 0.2;
        _nextPairId = 1;
        _manualScanTimer = 0;
        _manualScanJigIndex = -1;
        _prevGripperCmd = false;
        _prevVisionTrigger = false;
        GoodCount = 0;
        NgCount = 0;
        InBeltOffsetVisual = 0;
        OutBeltOffsetVisual = 0;

        // Pre-seed two panel pairs on input conveyor so simulation starts right away
        SpawnInputPair(forceNg: false, startX: InConvPickX - 35.0);
        SpawnInputPair(forceNg: false, startX: InConvStartX + 45.0);

        StatusMessage = "Ready - Dây chuyền Auto Line đang chạy: Băng tải cấp -> Tay Robot -> JIG #1..#4 -> Vision -> Băng tải nhận";
        UpdateSensors();
    }

    public void UpdateSpec(double hMin, double hMax, double wMin, double wMax)
    {
        Spec.HeightMinMm = Math.Min(hMin, hMax);
        Spec.HeightMaxMm = Math.Max(hMin, hMax);
        Spec.WidthMinMm = Math.Min(wMin, wMax);
        Spec.WidthMaxMm = Math.Max(wMin, wMax);
    }

    public void SpawnInputPair(bool forceNg, double? startX = null)
    {
        if (InputPairs.Count >= 4) return;
        double x = startX ?? InConvStartX;
        if (InputPairs.Any(p => Math.Abs(p.CenterXMm - x) < 72.0)) return;

        int id = _nextPairId++;
        bool rightNg = forceNg || (id % 3 == 0);
        InputPairs.Add(new ConveyorPanelPair
        {
            Id = id,
            CenterXMm = x,
            Left = CreateSamplePanel(isNg: false),
            Right = CreateSamplePanel(isNg: rightNg)
        });
    }

    private PanelSampleData CreateSamplePanel(bool isNg)
    {
        if (isNg)
        {
            bool over = (_rng.Next(2) == 0);
            return new PanelSampleData
            {
                SimulatedHeightMm = over
                    ? Math.Round(Spec.HeightMaxMm + 0.04 + _rng.NextDouble() * 0.04, 3)
                    : Math.Round(Math.Max(0.20, Spec.HeightMinMm - 0.04 - _rng.NextDouble() * 0.03), 3),
                SimulatedWidthMm = over
                    ? Math.Round(Spec.WidthMaxMm + 0.06 + _rng.NextDouble() * 0.07, 3)
                    : Math.Round(Math.Max(0.60, Spec.WidthMinMm - 0.06 - _rng.NextDouble() * 0.05), 3),
                Status = JigInspectionStatus.Loaded,
                ResultNote = "Chờ kiểm"
            };
        }

        double hMid = (Spec.HeightMinMm + Spec.HeightMaxMm) * 0.5;
        double hSpan = Math.Max(0.02, (Spec.HeightMaxMm - Spec.HeightMinMm) * 0.35);
        double wMid = (Spec.WidthMinMm + Spec.WidthMaxMm) * 0.5;
        double wSpan = Math.Max(0.04, (Spec.WidthMaxMm - Spec.WidthMinMm) * 0.35);

        return new PanelSampleData
        {
            SimulatedHeightMm = Math.Round(hMid + (_rng.NextDouble() * 2 - 1) * hSpan, 3),
            SimulatedWidthMm = Math.Round(wMid + (_rng.NextDouble() * 2 - 1) * wSpan, 3),
            Status = JigInspectionStatus.Loaded,
            ResultNote = "Chờ kiểm"
        };
    }

    public void Step(double dtSeconds, bool eStopActive)
    {
        for (int i = 0; i < Axes.Count; i++)
        {
            AxisKinematics.Step(Axes[i], dtSeconds, eStopActive);
        }

        if (eStopActive)
        {
            UpdateSensors();
            return;
        }

        StepConveyors(dtSeconds);

        bool autoLine = DigitalOutputs[3].Value;
        if (autoLine)
        {
            StepAutoRobot(dtSeconds);
            StepAutoStages();
            StepAutoVision();
        }
        else
        {
            StepManualSdkRobotAndVision(dtSeconds);
        }

        UpdateSensors();
    }

    private void StepConveyors(double dtSeconds)
    {
        const double beltSpeed = 72.0;

        bool pairAtPickStop = InputPairs.Any(p => p.CenterXMm >= InConvPickX - 2.0);
        bool inRunning = DigitalOutputs[1].Value && !pairAtPickStop;

        if (inRunning)
        {
            InBeltOffsetVisual = (InBeltOffsetVisual + beltSpeed * dtSeconds) % 24.0;
            for (int i = 0; i < InputPairs.Count; i++)
            {
                var p = InputPairs[i];
                double maxAllowedX = InConvPickX;
                // Keep spacing behind preceding pair on belt
                for (int j = 0; j < InputPairs.Count; j++)
                {
                    if (i != j && InputPairs[j].CenterXMm > p.CenterXMm)
                    {
                        maxAllowedX = Math.Min(maxAllowedX, InputPairs[j].CenterXMm - 74.0);
                    }
                }
                p.CenterXMm = Math.Min(maxAllowedX, p.CenterXMm + beltSpeed * dtSeconds);
            }
        }

        // Auto-spawn pairs on input conveyor when space is free
        if (DigitalOutputs[1].Value)
        {
            _inSpawnCooldown -= dtSeconds;
            if (_inSpawnCooldown <= 0 && InputPairs.Count < 3 && !InputPairs.Any(p => p.CenterXMm < InConvStartX + 75.0))
            {
                SpawnInputPair(forceNg: false);
                _inSpawnCooldown = 1.4;
            }
        }

        // Output conveyor carries inspected pairs off to the right
        if (DigitalOutputs[2].Value)
        {
            OutBeltOffsetVisual = (OutBeltOffsetVisual + beltSpeed * dtSeconds) % 24.0;
            for (int i = OutputPairs.Count - 1; i >= 0; i--)
            {
                OutputPairs[i].CenterXMm += beltSpeed * dtSeconds;
                if (OutputPairs[i].CenterXMm > OutConvEndX)
                {
                    OutputPairs.RemoveAt(i);
                }
            }
        }
    }

    private void StepAutoRobot(double dtSeconds)
    {
        var rx = Axes[3];
        var ry = Axes[4];
        rx.IsServoOn = true;
        ry.IsServoOn = true;

        if (_robotDwellTimer > 0)
        {
            _robotDwellTimer -= dtSeconds;
            return;
        }

        if (rx.IsMoving || ry.IsMoving) return;

        switch (RobotState)
        {
            case RobotTaskState.Idle:
            {
                // Priority 1: Unload inspected pair from a stage waiting at LoadPos
                int unloadStage = FindStageToUnload();
                if (unloadStage > 0)
                {
                    _robotTargetStage = unloadStage;
                    double sx = unloadStage == 1 ? 150.0 : 450.0;
                    AxisKinematics.CommandMoveAbs(rx, sx, 260, false);
                    AxisKinematics.CommandMoveAbs(ry, LoadPosY, 180, false);
                    RobotState = RobotTaskState.MoveToStageUnload;
                    StatusMessage = $"Tay Robot đang tới Giá đỡ {unloadStage} để gắp cặp panel đã kiểm...";
                    break;
                }

                // Priority 2: Load fresh pair from input conveyor onto an empty stage at LoadPos
                var pickPair = GetPickReadyPair();
                int loadStage = FindEmptyStageToLoad();
                if (pickPair != null && loadStage > 0)
                {
                    _robotTargetStage = loadStage;
                    AxisKinematics.CommandMoveAbs(rx, InConvPickX, 260, false);
                    AxisKinematics.CommandMoveAbs(ry, ConveyorY, 180, false);
                    RobotState = RobotTaskState.MoveToInputPick;
                    StatusMessage = $"Tay Robot đang tới băng tải cấp gắp cặp #{pickPair.Id} cho Giá đỡ {loadStage}...";
                }
                break;
            }

            case RobotTaskState.MoveToInputPick:
                RobotState = RobotTaskState.GripInputPair;
                _robotDwellTimer = 0.16;
                break;

            case RobotTaskState.GripInputPair:
            {
                var pickPair = GetPickReadyPair();
                if (pickPair != null)
                {
                    InputPairs.Remove(pickPair);
                    RobotHeldPair = pickPair;
                    DigitalOutputs[0].Value = true;
                    double sx = _robotTargetStage == 1 ? 150.0 : 450.0;
                    AxisKinematics.CommandMoveAbs(rx, sx, 260, false);
                    AxisKinematics.CommandMoveAbs(ry, LoadPosY, 180, false);
                    RobotState = RobotTaskState.MoveToStageLoad;
                    StatusMessage = $"Tay Robot đã gắp cặp #{pickPair.Id}, đưa vào Giá đỡ {_robotTargetStage}...";
                }
                else
                {
                    AxisKinematics.CommandMoveAbs(rx, RobotParkX, 260, false);
                    AxisKinematics.CommandMoveAbs(ry, RobotParkY, 180, false);
                    RobotState = RobotTaskState.ReturnPark;
                }
                break;
            }

            case RobotTaskState.MoveToStageLoad:
                RobotState = RobotTaskState.PlaceStagePair;
                _robotDwellTimer = 0.16;
                break;

            case RobotTaskState.PlaceStagePair:
                if (RobotHeldPair != null)
                {
                    PlacePairOnStage(RobotHeldPair, _robotTargetStage);
                    RobotHeldPair = null;
                    DigitalOutputs[0].Value = false;
                }
                // Retract robot safely to park before stage enters inspection chamber
                AxisKinematics.CommandMoveAbs(rx, RobotParkX, 260, false);
                AxisKinematics.CommandMoveAbs(ry, RobotParkY, 180, false);
                RobotState = RobotTaskState.ReturnPark;
                break;

            case RobotTaskState.MoveToStageUnload:
                RobotState = RobotTaskState.GripStagePair;
                _robotDwellTimer = 0.16;
                break;

            case RobotTaskState.GripStagePair:
                RobotHeldPair = PickPairFromStage(_robotTargetStage);
                DigitalOutputs[0].Value = RobotHeldPair != null;
                AxisKinematics.CommandMoveAbs(rx, OutConvPlaceX, 260, false);
                AxisKinematics.CommandMoveAbs(ry, ConveyorY, 180, false);
                RobotState = RobotTaskState.MoveToOutputPlace;
                StatusMessage = $"Tay Robot đang chuyển cặp đã kiểm từ Giá đỡ {_robotTargetStage} sang băng tải nhận...";
                break;

            case RobotTaskState.MoveToOutputPlace:
                RobotState = RobotTaskState.PlaceOutputPair;
                _robotDwellTimer = 0.16;
                break;

            case RobotTaskState.PlaceOutputPair:
                if (RobotHeldPair != null)
                {
                    RobotHeldPair.CenterXMm = OutConvPlaceX;
                    OutputPairs.Add(RobotHeldPair);
                    RobotHeldPair = null;
                }
                DigitalOutputs[0].Value = false;
                AxisKinematics.CommandMoveAbs(rx, RobotParkX, 260, false);
                AxisKinematics.CommandMoveAbs(ry, RobotParkY, 180, false);
                RobotState = RobotTaskState.ReturnPark;
                break;

            case RobotTaskState.ReturnPark:
                RobotState = RobotTaskState.Idle;
                break;
        }
    }

    private void StepAutoStages()
    {
        bool robotClearOfStage1 = Axes[4].PositionMm <= -18.0 || Math.Abs(Axes[3].PositionMm - 150.0) > 65.0;
        bool robotClearOfStage2 = Axes[4].PositionMm <= -18.0 || Math.Abs(Axes[3].PositionMm - 450.0) > 65.0;

        // Parallel Stage 1: automatically enter chamber once loaded and robot cleared
        if (Stage1State == StageMotionState.AtLoadPos &&
            robotClearOfStage1 &&
            Jigs[0].Status == JigInspectionStatus.Loaded &&
            Jigs[1].Status == JigInspectionStatus.Loaded)
        {
            Axes[0].IsServoOn = true;
            Axes[1].IsServoOn = true;
            AxisKinematics.CommandMoveAbs(Axes[1], InspectEntryY, 180, false);
            Stage1State = StageMotionState.MovingIn;
            StatusMessage = "Giá đỡ 1 (Y1) đưa JIG #1 & #2 vào buồng kiểm tra...";
        }

        // Parallel Stage 2: automatically enter chamber independently even while Stage 1 / Vision runs!
        if (Stage2State == StageMotionState.AtLoadPos &&
            robotClearOfStage2 &&
            Jigs[2].Status == JigInspectionStatus.Loaded &&
            Jigs[3].Status == JigInspectionStatus.Loaded)
        {
            Axes[0].IsServoOn = true;
            Axes[2].IsServoOn = true;
            AxisKinematics.CommandMoveAbs(Axes[2], InspectEntryY, 180, false);
            Stage2State = StageMotionState.MovingIn;
            StatusMessage = "Giá đỡ 2 (Y2) đưa JIG #3 & #4 vào buồng kiểm tra song song...";
        }

        if (Stage1State == StageMotionState.MovingIn && !Axes[1].IsMoving && Axes[1].PositionMm >= 170.0)
        {
            Stage1State = StageMotionState.WaitingForVision;
            EnqueueStageJigs(1);
        }
        else if (Stage1State == StageMotionState.MovingOut && !Axes[1].IsMoving && Axes[1].PositionMm <= 1.0)
        {
            Stage1State = StageMotionState.AtLoadPos;
        }

        if (Stage2State == StageMotionState.MovingIn && !Axes[2].IsMoving && Axes[2].PositionMm >= 170.0)
        {
            Stage2State = StageMotionState.WaitingForVision;
            EnqueueStageJigs(2);
        }
        else if (Stage2State == StageMotionState.MovingOut && !Axes[2].IsMoving && Axes[2].PositionMm <= 1.0)
        {
            Stage2State = StageMotionState.AtLoadPos;
        }
    }

    private void EnqueueStageJigs(int stageIndex)
    {
        int start = stageIndex == 1 ? 0 : 2;
        bool added = false;
        for (int i = start; i < start + 2; i++)
        {
            if (Jigs[i].HasPanel && Jigs[i].Status == JigInspectionStatus.Loaded && !_visionQueue.Contains(i) && ActiveVisionJigIndex != i)
            {
                _visionQueue.Enqueue(i);
                added = true;
            }
        }
        if (!added) ReturnStageOut(stageIndex);
    }

    private void ReturnStageOut(int stageIndex)
    {
        if (stageIndex == 1)
        {
            Stage1State = StageMotionState.MovingOut;
            AxisKinematics.CommandMoveAbs(Axes[1], LoadPosY, 180, false);
        }
        else
        {
            Stage2State = StageMotionState.MovingOut;
            AxisKinematics.CommandMoveAbs(Axes[2], LoadPosY, 180, false);
        }
    }

    private void StepAutoVision()
    {
        var camX = Axes[0];

        if (ActiveVisionJigIndex < 0)
        {
            if (_visionQueue.Count == 0) return;

            ActiveVisionJigIndex = _visionQueue.Dequeue();
            var jig = Jigs[ActiveVisionJigIndex];
            jig.Status = JigInspectionStatus.Scanning;
            jig.ScannedEdgesMask = 0;

            if (jig.StageIndex == 1) Stage1State = StageMotionState.Inspecting;
            else Stage2State = StageMotionState.Inspecting;

            var stageAxis = Axes[jig.StageIndex];
            camX.IsServoOn = true;
            stageAxis.IsServoOn = true;
            AxisKinematics.CommandMoveAbs(camX, jig.XCenterMm - PanelHalfW, 280, false);
            AxisKinematics.CommandMoveAbs(stageAxis, InspectEntryY, 180, false);
            _visionSubStep = 0;
            return;
        }

        var activeJig = Jigs[ActiveVisionJigIndex];
        var activeStageAxis = Axes[activeJig.StageIndex];
        if (camX.IsMoving || activeStageAxis.IsMoving) return;

        switch (_visionSubStep)
        {
            case 0:
                _visionSubStep = 1;
                activeJig.ScannedEdgesMask |= 1;
                AxisKinematics.CommandMoveAbs(camX, activeJig.XCenterMm + PanelHalfW, 110, false);
                StatusMessage = $"Vision quét JIG #{activeJig.JigNumber} (cạnh trên - trục X)...";
                break;

            case 1:
                _visionSubStep = 2;
                activeJig.ScannedEdgesMask |= 2;
                AxisKinematics.CommandMoveAbs(activeStageAxis, InspectFarY, 125, false);
                StatusMessage = $"Vision quét JIG #{activeJig.JigNumber} (cạnh phải - trục Y{activeJig.StageIndex})...";
                break;

            case 2:
                _visionSubStep = 3;
                activeJig.ScannedEdgesMask |= 4;
                AxisKinematics.CommandMoveAbs(camX, activeJig.XCenterMm - PanelHalfW, 110, false);
                StatusMessage = $"Vision quét JIG #{activeJig.JigNumber} (cạnh dưới - trục X)...";
                break;

            case 3:
                _visionSubStep = 4;
                activeJig.ScannedEdgesMask |= 8;
                AxisKinematics.CommandMoveAbs(activeStageAxis, InspectEntryY, 125, false);
                StatusMessage = $"Vision quét JIG #{activeJig.JigNumber} (cạnh trái - trục Y{activeJig.StageIndex})...";
                break;

            case 4:
                EvaluateJigAgainstSpec(activeJig);
                int finishedStage = activeJig.StageIndex;
                ActiveVisionJigIndex = -1;
                _visionSubStep = 0;

                int sStart = finishedStage == 1 ? 0 : 2;
                bool pending = Jigs[sStart].Status == JigInspectionStatus.Loaded ||
                               Jigs[sStart + 1].Status == JigInspectionStatus.Loaded;
                if (!pending)
                {
                    ReturnStageOut(finishedStage);
                }
                break;
        }
    }

    private void StepManualSdkRobotAndVision(double dtSeconds)
    {
        bool grip = DigitalOutputs[0].Value;
        double rx = Axes[3].PositionMm;
        double ry = Axes[4].PositionMm;

        if (grip && !_prevGripperCmd && RobotHeldPair == null)
        {
            if (Math.Abs(rx - InConvPickX) <= 25.0 && Math.Abs(ry - ConveyorY) <= 20.0)
            {
                var p = GetPickReadyPair();
                if (p != null)
                {
                    InputPairs.Remove(p);
                    RobotHeldPair = p;
                }
            }
            else if (Math.Abs(rx - 150.0) <= 30.0 && Math.Abs(ry - LoadPosY) <= 20.0 && Axes[1].PositionMm <= 5.0)
            {
                RobotHeldPair = PickPairFromStage(1);
            }
            else if (Math.Abs(rx - 450.0) <= 30.0 && Math.Abs(ry - LoadPosY) <= 20.0 && Axes[2].PositionMm <= 5.0)
            {
                RobotHeldPair = PickPairFromStage(2);
            }
        }
        else if (!grip && _prevGripperCmd && RobotHeldPair != null)
        {
            if (Math.Abs(rx - 150.0) <= 30.0 && Math.Abs(ry - LoadPosY) <= 20.0 && Axes[1].PositionMm <= 5.0)
            {
                PlacePairOnStage(RobotHeldPair, 1);
                RobotHeldPair = null;
            }
            else if (Math.Abs(rx - 450.0) <= 30.0 && Math.Abs(ry - LoadPosY) <= 20.0 && Axes[2].PositionMm <= 5.0)
            {
                PlacePairOnStage(RobotHeldPair, 2);
                RobotHeldPair = null;
            }
            else if (Math.Abs(rx - OutConvPlaceX) <= 35.0 && Math.Abs(ry - ConveyorY) <= 20.0)
            {
                RobotHeldPair.CenterXMm = OutConvPlaceX;
                OutputPairs.Add(RobotHeldPair);
                RobotHeldPair = null;
            }
        }
        _prevGripperCmd = grip;

        bool trig = DigitalOutputs[5].Value;
        if (trig && !_prevVisionTrigger && _manualScanTimer <= 0)
        {
            double camX = Axes[0].PositionMm;
            for (int i = 0; i < Jigs.Count; i++)
            {
                var jig = Jigs[i];
                if (!jig.HasPanel) continue;
                double stageY = Axes[jig.StageIndex].PositionMm;
                if (Math.Abs(camX - jig.XCenterMm) <= PanelHalfW + 8.0 &&
                    stageY >= InspectEntryY - 12.0 &&
                    stageY <= InspectFarY + 12.0)
                {
                    _manualScanJigIndex = i;
                    _manualScanTimer = 0.25;
                    jig.Status = JigInspectionStatus.Scanning;
                    break;
                }
            }
        }
        _prevVisionTrigger = trig;

        if (_manualScanTimer > 0)
        {
            _manualScanTimer -= dtSeconds;
            if (_manualScanTimer <= 0 && _manualScanJigIndex >= 0)
            {
                var jig = Jigs[_manualScanJigIndex];
                jig.ScannedEdgesMask = 15;
                EvaluateJigAgainstSpec(jig);
                _manualScanJigIndex = -1;
            }
        }
    }

    private ConveyorPanelPair? GetPickReadyPair() =>
        InputPairs.FirstOrDefault(p => p.CenterXMm >= InConvPickX - 4.0);

    private int FindStageToUnload()
    {
        if (Stage1State == StageMotionState.AtLoadPos && Axes[1].PositionMm <= 2.0 &&
            Jigs[0].HasPanel && Jigs[1].HasPanel &&
            IsDoneStatus(Jigs[0].Status) && IsDoneStatus(Jigs[1].Status))
            return 1;

        if (Stage2State == StageMotionState.AtLoadPos && Axes[2].PositionMm <= 2.0 &&
            Jigs[2].HasPanel && Jigs[3].HasPanel &&
            IsDoneStatus(Jigs[2].Status) && IsDoneStatus(Jigs[3].Status))
            return 2;

        return 0;
    }

    private int FindEmptyStageToLoad()
    {
        if (Stage1State == StageMotionState.AtLoadPos && Axes[1].PositionMm <= 2.0 &&
            !Jigs[0].HasPanel && !Jigs[1].HasPanel)
            return 1;

        if (Stage2State == StageMotionState.AtLoadPos && Axes[2].PositionMm <= 2.0 &&
            !Jigs[2].HasPanel && !Jigs[3].HasPanel)
            return 2;

        return 0;
    }

    private static bool IsDoneStatus(JigInspectionStatus st) =>
        st == JigInspectionStatus.Ok || st == JigInspectionStatus.Ng;

    private void PlacePairOnStage(ConveyorPanelPair pair, int stageIndex)
    {
        int start = stageIndex == 1 ? 0 : 2;
        ApplyPanelToJig(Jigs[start], pair.Left);
        ApplyPanelToJig(Jigs[start + 1], pair.Right);
    }

    private static void ApplyPanelToJig(MoldingJigState jig, PanelSampleData sample)
    {
        jig.HasPanel = true;
        jig.SimulatedHeightMm = sample.SimulatedHeightMm;
        jig.SimulatedWidthMm = sample.SimulatedWidthMm;
        jig.MeasuredHeightMm = sample.MeasuredHeightMm;
        jig.MeasuredWidthMm = sample.MeasuredWidthMm;
        jig.Status = sample.Status;
        jig.ScannedEdgesMask = 0;
        jig.ResultNote = sample.ResultNote;
    }

    private ConveyorPanelPair? PickPairFromStage(int stageIndex)
    {
        int start = stageIndex == 1 ? 0 : 2;
        if (!Jigs[start].HasPanel && !Jigs[start + 1].HasPanel) return null;

        var pair = new ConveyorPanelPair
        {
            Id = _nextPairId++,
            CenterXMm = stageIndex == 1 ? 150.0 : 450.0,
            Left = ExtractPanelFromJig(Jigs[start]),
            Right = ExtractPanelFromJig(Jigs[start + 1])
        };
        return pair;
    }

    private static PanelSampleData ExtractPanelFromJig(MoldingJigState jig)
    {
        var data = new PanelSampleData
        {
            SimulatedHeightMm = jig.SimulatedHeightMm,
            SimulatedWidthMm = jig.SimulatedWidthMm,
            MeasuredHeightMm = jig.MeasuredHeightMm,
            MeasuredWidthMm = jig.MeasuredWidthMm,
            Status = jig.Status,
            ResultNote = jig.ResultNote
        };
        jig.HasPanel = false;
        jig.Status = JigInspectionStatus.Empty;
        jig.MeasuredHeightMm = 0;
        jig.MeasuredWidthMm = 0;
        jig.ScannedEdgesMask = 0;
        jig.ResultNote = "Trống";
        return data;
    }

    private void EvaluateJigAgainstSpec(MoldingJigState jig)
    {
        jig.MeasuredHeightMm = jig.SimulatedHeightMm;
        jig.MeasuredWidthMm = jig.SimulatedWidthMm;

        bool heightOk = jig.MeasuredHeightMm >= Spec.HeightMinMm && jig.MeasuredHeightMm <= Spec.HeightMaxMm;
        bool widthOk = jig.MeasuredWidthMm >= Spec.WidthMinMm && jig.MeasuredWidthMm <= Spec.WidthMaxMm;

        if (heightOk && widthOk)
        {
            jig.Status = JigInspectionStatus.Ok;
            jig.ResultNote = $"OK (H={jig.MeasuredHeightMm:F2}, W={jig.MeasuredWidthMm:F2})";
            GoodCount++;
            DigitalInputs[13].Value = true;
            DigitalInputs[14].Value = false;
            StatusMessage = $"JIG #{jig.JigNumber}: Đạt SPEC (OK) — Cao {jig.MeasuredHeightMm:F2}mm, Rộng {jig.MeasuredWidthMm:F2}mm";
        }
        else
        {
            jig.Status = JigInspectionStatus.Ng;
            string reason = (!heightOk && !widthOk) ? "Cao & Rộng NG"
                : (!heightOk ? "Cao NG" : "Rộng NG");
            jig.ResultNote = $"NG [{reason}] (H={jig.MeasuredHeightMm:F2}, W={jig.MeasuredWidthMm:F2})";
            NgCount++;
            DigitalInputs[13].Value = false;
            DigitalInputs[14].Value = true;
            DigitalOutputs[4].Value = true;
            StatusMessage = $"JIG #{jig.JigNumber}: LỖI {reason} (NG) — Cao {jig.MeasuredHeightMm:F2}mm, Rộng {jig.MeasuredWidthMm:F2}mm";
        }
    }

    private void UpdateSensors()
    {
        DigitalInputs[0].Value = InputPairs.Any(p => Math.Abs(p.CenterXMm - InConvEntrySensorX) <= 22.0);
        DigitalInputs[1].Value = InputPairs.Any(p => p.CenterXMm >= InConvPickX - 4.0);
        DigitalInputs[2].Value = Axes[1].PositionMm <= 2.0;
        DigitalInputs[3].Value = Axes[1].PositionMm >= 170.0;
        DigitalInputs[4].Value = Axes[2].PositionMm <= 2.0;
        DigitalInputs[5].Value = Axes[2].PositionMm >= 170.0;
        DigitalInputs[6].Value = Axes[0].PositionMm <= 2.0;
        DigitalInputs[7].Value = Jigs[0].HasPanel;
        DigitalInputs[8].Value = Jigs[1].HasPanel;
        DigitalInputs[9].Value = Jigs[2].HasPanel;
        DigitalInputs[10].Value = Jigs[3].HasPanel;
        DigitalInputs[11].Value = RobotHeldPair != null;
        DigitalInputs[12].Value = IsVisionScanning;
    }

    public void SetDigitalInputManual(int channel, bool value) { }

    public void TriggerCustomAction(string actionName)
    {
        switch (actionName)
        {
            case "SpawnOkPair":
                SpawnInputPair(forceNg: false);
                break;

            case "SpawnNgPair":
                SpawnInputPair(forceNg: true);
                DigitalOutputs[4].Value = false;
                break;

            case "ToggleAutoLine":
                DigitalOutputs[3].Value = !DigitalOutputs[3].Value;
                StatusMessage = DigitalOutputs[3].Value
                    ? "Đã BẬT dây chuyền tự động (Auto Line)."
                    : "Đã TẠM DỪNG dây chuyền tự động.";
                break;
        }
    }
}
