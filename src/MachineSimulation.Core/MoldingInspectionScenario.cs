namespace MachineSimulation.Core;

public enum JigInspectionStatus
{
    Empty = 0,
    Loaded = 1,
    Scanning = 2,
    Ok = 3,
    Ng = 4
}

public enum StageMotionState
{
    AtLoadPos = 0,
    MovingIn = 1,
    WaitingForVision = 2,
    Inspecting = 3,
    MovingOut = 4
}

public sealed class MoldingSpec
{
    public double HeightMinMm { get; set; } = 0.38;
    public double HeightMaxMm { get; set; } = 0.52;
    public double WidthMinMm { get; set; } = 1.00;
    public double WidthMaxMm { get; set; } = 1.40;
}

public sealed class MoldingJigState
{
    public int JigNumber { get; set; }
    public int StageIndex { get; set; }
    public double XCenterMm { get; set; }
    public bool HasPanel { get; set; }
    public JigInspectionStatus Status { get; set; }
    public double SimulatedHeightMm { get; set; }
    public double SimulatedWidthMm { get; set; }
    public double MeasuredHeightMm { get; set; }
    public double MeasuredWidthMm { get; set; }
    /// <summary>Bitmask of scanned edges: 1=Top, 2=Right, 4=Bottom, 8=Left.</summary>
    public int ScannedEdgesMask { get; set; }
    public string ResultNote { get; set; } = "Chưa kiểm";
}

public sealed class MoldingInspectionScenario : IMachineScenario
{
    public MachineType Type => MachineType.MoldingInspection;
    public string Title => "Bài 4: Máy Molding Inspection (2 Giá đỡ Y1/Y2 + Camera Vision X)";
    public string Description =>
        "Kiểm tra độ cao và độ rộng đường keo trên 4 JIG. Nhấn đồng thời BTN 1+2 (Giá đỡ 1) và BTN 2+3 (Giá đỡ 2) chạy song song; Camera X kết hợp Y1/Y2 quét 4 cạnh và đánh giá OK/NG theo SPEC.";

    public const double CameraMaxX = 600.0;
    public const double StageMaxY = 280.0;
    public const double LoadPosY = 0.0;
    public const double VisionCenterY = 220.0;
    public const double PanelHalfW = 17.0;
    public const double PanelHalfH = 32.0;
    public const double InspectEntryY = VisionCenterY - PanelHalfH; // 188mm: top edge at VisionCenterY
    public const double InspectFarY = VisionCenterY + PanelHalfH;   // 252mm: bottom edge at VisionCenterY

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
    public StageMotionState Stage1State { get; private set; }
    public StageMotionState Stage2State { get; private set; }
    public int ActiveVisionJigIndex { get; private set; } = -1; // 0..3 or -1
    public bool IsVisionScanning => ActiveVisionJigIndex >= 0 || _manualScanTimer > 0;

    private readonly Queue<int> _visionQueue = new();
    private int _visionSubStep;
    private double _manualScanTimer;
    private int _manualScanJigIndex = -1;
    private bool _prevBtn12;
    private bool _prevBtn23;
    private bool _prevVisionTrigger;
    private double _btn1PulseTimer;
    private double _btn2PulseTimer;
    private double _btn3PulseTimer;
    private readonly Random _rng = new(2026);
    private int _cycleCounter;

    public MoldingInspectionScenario()
    {
        Reset();
    }

    public void Reset()
    {
        Axes.Clear();
        Axes.Add(AxisKinematics.Create(0, "X - Camera Vision (600mm)", 0, CameraMaxX, 260));
        Axes.Add(AxisKinematics.Create(1, "Y1 - Giá đỡ 1 (280mm)", 0, StageMaxY, 170));
        Axes.Add(AxisKinematics.Create(2, "Y2 - Giá đỡ 2 (280mm)", 0, StageMaxY, 170));

        Cylinders.Clear();

        DigitalInputs.Clear();
        DigitalInputs.Add(new IoChannelInfo { Channel = 0, Name = "BTN_1", Description = "Nút nhấn Button 1 (trái)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 1, Name = "BTN_2", Description = "Nút nhấn Button 2 (giữa)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 2, Name = "BTN_3", Description = "Nút nhấn Button 3 (phải)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 3, Name = "Y1_OUT_POS", Description = "Sensor đỏ: Giá đỡ 1 ở vị trí nhận/trả hàng" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 4, Name = "Y1_IN_POS", Description = "Sensor đỏ: Giá đỡ 1 trong buồng kiểm tra" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 5, Name = "Y2_OUT_POS", Description = "Sensor đỏ: Giá đỡ 2 ở vị trí nhận/trả hàng" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 6, Name = "Y2_IN_POS", Description = "Sensor đỏ: Giá đỡ 2 trong buồng kiểm tra" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 7, Name = "X_HOME", Description = "Sensor gốc Camera Vision X (0mm)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 8, Name = "JIG1_PRESENT", Description = "Cảm biến phôi JIG #1" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 9, Name = "JIG2_PRESENT", Description = "Cảm biến phôi JIG #2" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 10, Name = "JIG3_PRESENT", Description = "Cảm biến phôi JIG #3" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 11, Name = "JIG4_PRESENT", Description = "Cảm biến phôi JIG #4" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 12, Name = "VISION_SCANNING", Description = "Camera Vision đang quét đo đường keo" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 13, Name = "VISION_LAST_OK", Description = "Kết quả đo gần nhất đạt SPEC (OK)" });
        DigitalInputs.Add(new IoChannelInfo { Channel = 14, Name = "VISION_LAST_NG", Description = "Kết quả đo gần nhất lỗi SPEC (NG)" });

        DigitalOutputs.Clear();
        DigitalOutputs.Add(new IoChannelInfo { Channel = 0, Name = "VISION_TRIGGER", Description = "Kích hoạt Camera Vision đo JIG dưới tâm" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 1, Name = "LAMP_RUN", Description = "Đèn báo đang kiểm tra" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 2, Name = "LAMP_NG_ALARM", Description = "Đèn báo phát hiện NG" });
        DigitalOutputs.Add(new IoChannelInfo { Channel = 3, Name = "AUTO_MODE", Description = "Chế độ tự động nội bộ khi nhấn BTN 1+2 / 2+3", Value = true });

        Jigs.Clear();
        for (int i = 0; i < 4; i++)
        {
            Jigs.Add(new MoldingJigState
            {
                JigNumber = i + 1,
                StageIndex = i < 2 ? 1 : 2,
                XCenterMm = JigXCenters[i]
            });
        }

        _visionQueue.Clear();
        ActiveVisionJigIndex = -1;
        _visionSubStep = 0;
        _manualScanTimer = 0;
        _manualScanJigIndex = -1;
        _prevBtn12 = false;
        _prevBtn23 = false;
        _prevVisionTrigger = false;
        _btn1PulseTimer = 0;
        _btn2PulseTimer = 0;
        _btn3PulseTimer = 0;
        Stage1State = StageMotionState.AtLoadPos;
        Stage2State = StageMotionState.AtLoadPos;
        GoodCount = 0;
        NgCount = 0;
        _cycleCounter = 0;

        LoadStagePanels(1, forceIncludeNg: false);
        LoadStagePanels(2, forceIncludeNg: false);
        StatusMessage = "Ready - Đã nạp panel lên 4 JIG. Nhấn BTN 1+2 (Giá đỡ 1) và BTN 2+3 (Giá đỡ 2).";
        UpdateSensors();
    }

    public void UpdateSpec(double hMin, double hMax, double wMin, double wMax)
    {
        Spec.HeightMinMm = Math.Min(hMin, hMax);
        Spec.HeightMaxMm = Math.Max(hMin, hMax);
        Spec.WidthMinMm = Math.Min(wMin, wMax);
        Spec.WidthMaxMm = Math.Max(wMin, wMax);
    }

    public void PressButtonsCombo(bool b1, bool b2, bool b3, double durationSec = 0.45)
    {
        if (b1)
        {
            DigitalInputs[0].Value = true;
            _btn1PulseTimer = Math.Max(_btn1PulseTimer, durationSec);
        }
        if (b2)
        {
            DigitalInputs[1].Value = true;
            _btn2PulseTimer = Math.Max(_btn2PulseTimer, durationSec);
        }
        if (b3)
        {
            DigitalInputs[2].Value = true;
            _btn3PulseTimer = Math.Max(_btn3PulseTimer, durationSec);
        }
    }

    public void LoadStagePanels(int stageIndex, bool forceIncludeNg)
    {
        int start = stageIndex == 1 ? 0 : 2;
        for (int i = start; i < start + 2; i++)
        {
            var jig = Jigs[i];
            jig.HasPanel = true;
            jig.Status = JigInspectionStatus.Loaded;
            jig.MeasuredHeightMm = 0;
            jig.MeasuredWidthMm = 0;
            jig.ScannedEdgesMask = 0;
            jig.ResultNote = "Chờ kiểm tra";

            _cycleCounter++;
            bool makeNg = forceIncludeNg && i == start + 1;
            if (!forceIncludeNg && (_cycleCounter % 4 == 0))
            {
                makeNg = true;
            }

            if (makeNg)
            {
                // Intentionally out of default SPEC (either too tall/thick or too thin)
                bool over = (_cycleCounter % 2 == 0);
                jig.SimulatedHeightMm = over
                    ? Math.Round(Spec.HeightMaxMm + 0.04 + _rng.NextDouble() * 0.04, 3)
                    : Math.Round(Math.Max(0.20, Spec.HeightMinMm - 0.04 - _rng.NextDouble() * 0.03), 3);
                jig.SimulatedWidthMm = over
                    ? Math.Round(Spec.WidthMaxMm + 0.06 + _rng.NextDouble() * 0.08, 3)
                    : Math.Round(Math.Max(0.60, Spec.WidthMinMm - 0.06 - _rng.NextDouble() * 0.06), 3);
            }
            else
            {
                double hMid = (Spec.HeightMinMm + Spec.HeightMaxMm) * 0.5;
                double hSpan = Math.Max(0.02, (Spec.HeightMaxMm - Spec.HeightMinMm) * 0.35);
                double wMid = (Spec.WidthMinMm + Spec.WidthMaxMm) * 0.5;
                double wSpan = Math.Max(0.04, (Spec.WidthMaxMm - Spec.WidthMinMm) * 0.35);

                jig.SimulatedHeightMm = Math.Round(hMid + (_rng.NextDouble() * 2 - 1) * hSpan, 3);
                jig.SimulatedWidthMm = Math.Round(wMid + (_rng.NextDouble() * 2 - 1) * wSpan, 3);
            }
        }
        UpdateSensors();
    }

    public void UnloadStagePanels(int stageIndex)
    {
        int start = stageIndex == 1 ? 0 : 2;
        for (int i = start; i < start + 2; i++)
        {
            var jig = Jigs[i];
            jig.HasPanel = false;
            jig.Status = JigInspectionStatus.Empty;
            jig.MeasuredHeightMm = 0;
            jig.MeasuredWidthMm = 0;
            jig.ScannedEdgesMask = 0;
            jig.ResultNote = "Trống";
        }
        UpdateSensors();
    }

    public void Step(double dtSeconds, bool eStopActive)
    {
        // Decay momentary UI button pulses
        if (_btn1PulseTimer > 0)
        {
            _btn1PulseTimer -= dtSeconds;
            if (_btn1PulseTimer <= 0) DigitalInputs[0].Value = false;
        }
        if (_btn2PulseTimer > 0)
        {
            _btn2PulseTimer -= dtSeconds;
            if (_btn2PulseTimer <= 0) DigitalInputs[1].Value = false;
        }
        if (_btn3PulseTimer > 0)
        {
            _btn3PulseTimer -= dtSeconds;
            if (_btn3PulseTimer <= 0) DigitalInputs[2].Value = false;
        }

        for (int i = 0; i < Axes.Count; i++)
        {
            AxisKinematics.Step(Axes[i], dtSeconds, eStopActive);
        }

        if (eStopActive)
        {
            UpdateSensors();
            return;
        }

        bool autoMode = DigitalOutputs[3].Value;
        if (autoMode)
        {
            StepAutoStages();
            StepAutoVision();
        }
        else
        {
            StepManualVisionTrigger(dtSeconds);
        }

        UpdateSensors();
    }

    private void StepAutoStages()
    {
        bool btn1 = DigitalInputs[0].Value;
        bool btn2 = DigitalInputs[1].Value;
        bool btn3 = DigitalInputs[2].Value;

        bool btn12 = btn1 && btn2;
        bool btn23 = btn2 && btn3;

        // Parallel Thread 1: Stage 1 (Y1) triggered by BTN 1 + BTN 2
        if (btn12 && !_prevBtn12)
        {
            if (Stage1State == StageMotionState.AtLoadPos)
            {
                bool anyLoaded = Jigs[0].Status == JigInspectionStatus.Loaded || Jigs[1].Status == JigInspectionStatus.Loaded;
                if (!anyLoaded)
                {
                    StatusMessage = "Giá đỡ 1 chưa có panel mới để kiểm! Nhấn 'Nạp Panel (4 JIG)' trước.";
                }
                else
                {
                    Axes[0].IsServoOn = true;
                    Axes[1].IsServoOn = true;
                    AxisKinematics.CommandMoveAbs(Axes[1], InspectEntryY, 170, false);
                    Stage1State = StageMotionState.MovingIn;
                    DigitalOutputs[1].Value = true;
                    StatusMessage = "Giá đỡ 1 (Y1) đang di chuyển vào buồng kiểm tra...";
                }
            }
        }

        // Parallel Thread 2: Stage 2 (Y2) triggered by BTN 2 + BTN 3 (can run while Stage 1 / Vision is busy!)
        if (btn23 && !_prevBtn23)
        {
            if (Stage2State == StageMotionState.AtLoadPos)
            {
                bool anyLoaded = Jigs[2].Status == JigInspectionStatus.Loaded || Jigs[3].Status == JigInspectionStatus.Loaded;
                if (!anyLoaded)
                {
                    StatusMessage = "Giá đỡ 2 chưa có panel mới để kiểm! Nhấn 'Nạp Panel (4 JIG)' trước.";
                }
                else
                {
                    Axes[0].IsServoOn = true;
                    Axes[2].IsServoOn = true;
                    AxisKinematics.CommandMoveAbs(Axes[2], InspectEntryY, 170, false);
                    Stage2State = StageMotionState.MovingIn;
                    DigitalOutputs[1].Value = true;
                    StatusMessage = "Giá đỡ 2 (Y2) đang di chuyển vào buồng kiểm tra song song...";
                }
            }
        }

        _prevBtn12 = btn12;
        _prevBtn23 = btn23;

        // Stage 1 arrival / return
        if (Stage1State == StageMotionState.MovingIn && !Axes[1].IsMoving && Axes[1].PositionMm >= 170.0)
        {
            Stage1State = StageMotionState.WaitingForVision;
            EnqueueStageJigs(1);
        }
        else if (Stage1State == StageMotionState.MovingOut && !Axes[1].IsMoving && Axes[1].PositionMm <= 1.0)
        {
            Stage1State = StageMotionState.AtLoadPos;
            StatusMessage = "Giá đỡ 1 đã ra vị trí trả hàng! Công nhân có thể lấy panel.";
        }

        // Stage 2 arrival / return
        if (Stage2State == StageMotionState.MovingIn && !Axes[2].IsMoving && Axes[2].PositionMm >= 170.0)
        {
            Stage2State = StageMotionState.WaitingForVision;
            EnqueueStageJigs(2);
        }
        else if (Stage2State == StageMotionState.MovingOut && !Axes[2].IsMoving && Axes[2].PositionMm <= 1.0)
        {
            Stage2State = StageMotionState.AtLoadPos;
            StatusMessage = "Giá đỡ 2 đã ra vị trí trả hàng! Công nhân có thể lấy panel.";
        }

        if (Stage1State == StageMotionState.AtLoadPos &&
            Stage2State == StageMotionState.AtLoadPos &&
            ActiveVisionJigIndex < 0 &&
            _visionQueue.Count == 0)
        {
            DigitalOutputs[1].Value = false;
        }
    }

    private void EnqueueStageJigs(int stageIndex)
    {
        int start = stageIndex == 1 ? 0 : 2;
        bool anyAdded = false;
        for (int i = start; i < start + 2; i++)
        {
            if (Jigs[i].HasPanel && Jigs[i].Status == JigInspectionStatus.Loaded && !_visionQueue.Contains(i) && ActiveVisionJigIndex != i)
            {
                _visionQueue.Enqueue(i);
                anyAdded = true;
            }
        }

        if (!anyAdded)
        {
            ReturnStageOut(stageIndex);
        }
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
            AxisKinematics.CommandMoveAbs(stageAxis, InspectEntryY, 170, false);
            _visionSubStep = 0;
            StatusMessage = $"Camera Vision đang di chuyển tới JIG #{jig.JigNumber}...";
            return;
        }

        var activeJig = Jigs[ActiveVisionJigIndex];
        var activeStageAxis = Axes[activeJig.StageIndex];

        if (camX.IsMoving || activeStageAxis.IsMoving) return;

        switch (_visionSubStep)
        {
            case 0: // Scan Top edge via X
                _visionSubStep = 1;
                activeJig.ScannedEdgesMask |= 1;
                AxisKinematics.CommandMoveAbs(camX, activeJig.XCenterMm + PanelHalfW, 95, false);
                StatusMessage = $"JIG #{activeJig.JigNumber}: Vision quét cạnh trên (trục X)...";
                break;

            case 1: // Scan Right edge via Y1/Y2
                _visionSubStep = 2;
                activeJig.ScannedEdgesMask |= 2;
                AxisKinematics.CommandMoveAbs(activeStageAxis, InspectFarY, 110, false);
                StatusMessage = $"JIG #{activeJig.JigNumber}: Vision quét cạnh phải (trục Y{activeJig.StageIndex})...";
                break;

            case 2: // Scan Bottom edge via X
                _visionSubStep = 3;
                activeJig.ScannedEdgesMask |= 4;
                AxisKinematics.CommandMoveAbs(camX, activeJig.XCenterMm - PanelHalfW, 95, false);
                StatusMessage = $"JIG #{activeJig.JigNumber}: Vision quét cạnh dưới (trục X)...";
                break;

            case 3: // Scan Left edge via Y1/Y2
                _visionSubStep = 4;
                activeJig.ScannedEdgesMask |= 8;
                AxisKinematics.CommandMoveAbs(activeStageAxis, InspectEntryY, 110, false);
                StatusMessage = $"JIG #{activeJig.JigNumber}: Vision quét cạnh trái (trục Y{activeJig.StageIndex})...";
                break;

            case 4: // Evaluate against SPEC
                EvaluateJigAgainstSpec(activeJig);
                int finishedStage = activeJig.StageIndex;
                ActiveVisionJigIndex = -1;
                _visionSubStep = 0;

                // Check if all loaded JIGs on finishedStage are done -> move stage back out immediately!
                int sStart = finishedStage == 1 ? 0 : 2;
                bool stageStillHasPending = false;
                for (int i = sStart; i < sStart + 2; i++)
                {
                    if (Jigs[i].Status == JigInspectionStatus.Loaded)
                    {
                        stageStillHasPending = true;
                        break;
                    }
                }
                if (!stageStillHasPending)
                {
                    ReturnStageOut(finishedStage);
                }
                break;
        }
    }

    private void StepManualVisionTrigger(double dtSeconds)
    {
        bool trig = DigitalOutputs[0].Value;
        if (trig && !_prevVisionTrigger && _manualScanTimer <= 0)
        {
            int jigIdx = FindJigUnderCamera();
            if (jigIdx >= 0)
            {
                _manualScanJigIndex = jigIdx;
                _manualScanTimer = 0.25;
                Jigs[jigIdx].Status = JigInspectionStatus.Scanning;
                StatusMessage = $"Vision đang đo JIG #{Jigs[jigIdx].JigNumber}...";
            }
            else
            {
                DigitalInputs[13].Value = false;
                DigitalInputs[14].Value = true;
                StatusMessage = "Cảnh báo: Không có JIG hợp lệ dưới tâm Camera Vision!";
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

    private int FindJigUnderCamera()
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
                return i;
            }
        }
        return -1;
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
            DigitalOutputs[2].Value = true;
            StatusMessage = $"JIG #{jig.JigNumber}: LỖI {reason} (NG) — Cao {jig.MeasuredHeightMm:F2}mm, Rộng {jig.MeasuredWidthMm:F2}mm";
        }
    }

    private void UpdateSensors()
    {
        double camX = Axes[0].PositionMm;
        double y1 = Axes[1].PositionMm;
        double y2 = Axes[2].PositionMm;

        DigitalInputs[3].Value = y1 <= 2.0;
        DigitalInputs[4].Value = y1 >= 170.0;
        DigitalInputs[5].Value = y2 <= 2.0;
        DigitalInputs[6].Value = y2 >= 170.0;
        DigitalInputs[7].Value = camX <= 2.0;

        DigitalInputs[8].Value = Jigs[0].HasPanel;
        DigitalInputs[9].Value = Jigs[1].HasPanel;
        DigitalInputs[10].Value = Jigs[2].HasPanel;
        DigitalInputs[11].Value = Jigs[3].HasPanel;
        DigitalInputs[12].Value = IsVisionScanning;
    }

    public void SetDigitalInputManual(int channel, bool value)
    {
        if (channel >= 0 && channel <= 2)
        {
            DigitalInputs[channel].Value = value;
        }
    }

    public void TriggerCustomAction(string actionName)
    {
        switch (actionName)
        {
            case "LoadAllJigs":
                LoadStagePanels(1, forceIncludeNg: false);
                LoadStagePanels(2, forceIncludeNg: false);
                DigitalOutputs[2].Value = false;
                StatusMessage = "Đã nạp panel mới lên cả 4 JIG (#1..#4).";
                break;

            case "LoadAllWithNg":
                LoadStagePanels(1, forceIncludeNg: true);
                LoadStagePanels(2, forceIncludeNg: true);
                DigitalOutputs[2].Value = false;
                StatusMessage = "Đã nạp panel lên 4 JIG (có mẫu lỗi NG để test SPEC).";
                break;

            case "UnloadAll":
                if (Stage1State == StageMotionState.AtLoadPos) UnloadStagePanels(1);
                if (Stage2State == StageMotionState.AtLoadPos) UnloadStagePanels(2);
                StatusMessage = "Đã lấy panel đã kiểm ra khỏi các giá đỡ ở vị trí trả hàng.";
                break;

            case "PressBtn12":
                PressButtonsCombo(true, true, false);
                break;

            case "PressBtn23":
                PressButtonsCombo(false, true, true);
                break;
        }
    }
}
