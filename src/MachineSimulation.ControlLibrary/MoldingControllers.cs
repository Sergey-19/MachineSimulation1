namespace MachineSimulation.ControlLibrary;

/// <summary>
/// Lớp cơ sở dùng chung cho Bài 4 (Molding Inspection) và Bài 5 (Molding Auto Line),
/// cung cấp điều khiển song song 2 giá đỡ Y1/Y2 và quét 4 cạnh bằng 1 Camera Vision trục X.
/// </summary>
public abstract class MoldingBaseController : StationControllerBase
{
    /// <summary>Hành trình tối đa trục X Camera Vision (mm).</summary>
    public const double CameraMaxX = 600.0;

    /// <summary>Tọa độ Y khi giá đỡ ở vị trí nhận/trả hàng (mm).</summary>
    public const double LoadPosY = 0.0;

    /// <summary>Tọa độ Y khi cạnh trên của Panel nằm dưới tâm Camera Vision (mm).</summary>
    public const double InspectEntryY = 188.0;

    /// <summary>Tọa độ Y khi cạnh dưới của Panel nằm dưới tâm Camera Vision (mm).</summary>
    public const double InspectFarY = 252.0;

    /// <summary>Nửa chiều rộng Panel theo trục X (mm).</summary>
    public const double PanelHalfW = 17.0;

    /// <summary>Tâm X của JIG #1..#4 (mm).</summary>
    public static readonly double[] JigXCenters = [105.0, 195.0, 405.0, 495.0];

    private readonly int _visionTriggerDo;
    private readonly int _y1OutDi;
    private readonly int _y1InDi;
    private readonly int _y2OutDi;
    private readonly int _y2InDi;
    private readonly int _xHomeDi;
    private readonly int _jig1Di;
    private readonly SemaphoreSlim _visionLock = new(1, 1);

    /// <summary>Khởi tạo lớp điều khiển chung cho hệ Molding Inspection.</summary>
    protected MoldingBaseController(
        SimulatedMachine machineType,
        int axisCount,
        int visionTriggerDo,
        int y1OutDi,
        int y1InDi,
        int y2OutDi,
        int y2InDi,
        int xHomeDi,
        int jig1Di,
        string? pipeName = null)
        : base(machineType, axisCount, pipeName)
    {
        _visionTriggerDo = visionTriggerDo;
        _y1OutDi = y1OutDi;
        _y1InDi = y1InDi;
        _y2OutDi = y2OutDi;
        _y2InDi = y2InDi;
        _xHomeDi = xHomeDi;
        _jig1Di = jig1Di;
    }

    // ---- Homing & Giá đỡ Y1 / Y2 ----

    /// <summary>Home đồng thời Camera X và cả 2 giá đỡ Y1, Y2.</summary>
    public virtual bool Home_All(double speedX = 200.0, double speedY = 160.0) =>
        Card.Home(0, speedX) && Card.Home(1, speedY) && Card.Home(2, speedY);

    /// <summary>Chờ Camera X, Giá đỡ 1 (Y1) và Giá đỡ 2 (Y2) về xong.</summary>
    public bool Wait_Stages_And_Camera_Done(int timeoutMs = 15000, CancellationToken ct = default) =>
        WaitAxesDone(timeoutMs, ct, 0, 1, 2);

    /// <summary>Đưa Giá đỡ 1 (Y1) vào buồng kiểm tra.</summary>
    public bool Stage1_Move_In(double speed = 170.0) => Card.Move_Abs(1, InspectEntryY, speed);

    /// <summary>Đưa Giá đỡ 1 (Y1) ra vị trí nhận/trả hàng (0mm).</summary>
    public bool Stage1_Move_Out(double speed = 180.0) => Card.Move_Abs(1, LoadPosY, speed);

    /// <summary>Di chuyển Giá đỡ 1 (Y1) đến tọa độ tùy chọn (0..280mm).</summary>
    public bool Stage1_Move_Y(double yMm, double speed = 170.0) => Card.Move_Abs(1, yMm, speed);

    /// <summary>Chờ Giá đỡ 1 (Y1) chạy xong.</summary>
    public bool Wait_Stage1_Done(int timeoutMs = 15000, CancellationToken ct = default) => Card.Wait_Move_Done(1, timeoutMs, ct);

    /// <summary>Đọc tọa độ Giá đỡ 1 (Y1) hiện tại (mm).</summary>
    public double Get_Stage1_Y() => Card.Get_Pos(1);

    /// <summary>Đưa Giá đỡ 2 (Y2) vào buồng kiểm tra.</summary>
    public bool Stage2_Move_In(double speed = 170.0) => Card.Move_Abs(2, InspectEntryY, speed);

    /// <summary>Đưa Giá đỡ 2 (Y2) ra vị trí nhận/trả hàng (0mm).</summary>
    public bool Stage2_Move_Out(double speed = 180.0) => Card.Move_Abs(2, LoadPosY, speed);

    /// <summary>Di chuyển Giá đỡ 2 (Y2) đến tọa độ tùy chọn (0..280mm).</summary>
    public bool Stage2_Move_Y(double yMm, double speed = 170.0) => Card.Move_Abs(2, yMm, speed);

    /// <summary>Chờ Giá đỡ 2 (Y2) chạy xong.</summary>
    public bool Wait_Stage2_Done(int timeoutMs = 15000, CancellationToken ct = default) => Card.Wait_Move_Done(2, timeoutMs, ct);

    /// <summary>Đọc tọa độ Giá đỡ 2 (Y2) hiện tại (mm).</summary>
    public double Get_Stage2_Y() => Card.Get_Pos(2);

    // ---- Camera Vision (Trục X) & Đo SPEC ----

    /// <summary>Di chuyển Camera Vision theo trục X (0..600mm).</summary>
    public bool Camera_Move_X(double xMm, double speed = 260.0) => Card.Move_Abs(0, xMm, speed);

    /// <summary>Đưa Camera Vision tới tâm JIG chỉ định (jigNumber = 1..4).</summary>
    public bool Camera_Move_To_Jig(int jigNumber, double speed = 260.0)
    {
        if (jigNumber < 1 || jigNumber > 4) return false;
        return Camera_Move_X(JigXCenters[jigNumber - 1], speed);
    }

    /// <summary>Chờ Camera X di chuyển xong.</summary>
    public bool Wait_Camera_Done(int timeoutMs = 15000, CancellationToken ct = default) => Card.Wait_Move_Done(0, timeoutMs, ct);

    /// <summary>Đọc tọa độ trục X hiện tại của Camera Vision (mm).</summary>
    public double Get_Camera_X() => Card.Get_Pos(0);

    /// <summary>
    /// Kích hoạt Camera Vision chụp/đo đường keo tại JIG đang nằm dưới tâm và trả về kết quả (true = OK, false = NG).
    /// </summary>
    public bool Vision_Trigger_Measure(int settleMs = 350)
    {
        Card.Write_DO(_visionTriggerDo, true);
        Thread.Sleep(settleMs);
        Card.Write_DO(_visionTriggerDo, false);

        var start = Environment.TickCount64;
        while (Is_Vision_Scanning && Environment.TickCount64 - start < 2000)
        {
            Thread.Sleep(25);
        }
        return Is_Vision_Last_OK;
    }

    /// <summary>
    /// Tự động điều phối Camera X và Giá đỡ (Y1 hoặc Y2) quét 4 cạnh tấm Panel trên JIG #1..#4
    /// rồi kích hoạt Vision đo theo SPEC (thread-safe: 2 luồng Giá đỡ 1 và 2 gọi song song an toàn).
    /// </summary>
    /// <returns>true nếu đạt SPEC (OK), false nếu lỗi SPEC (NG) hoặc tham số sai.</returns>
    public bool Scan_Jig_Edges_And_Measure(int jigNumber, double scanSpeed = 110.0, int settleMs = 350)
    {
        if (jigNumber < 1 || jigNumber > 4) return false;

        int stageAxis = jigNumber <= 2 ? 1 : 2;
        double cx = JigXCenters[jigNumber - 1];
        double leftX = cx - PanelHalfW;
        double rightX = cx + PanelHalfW;

        _visionLock.Wait();
        try
        {
            if (!Card.Move_Abs(0, leftX, 260.0) || !Card.Move_Abs(stageAxis, InspectEntryY, 160.0)) return false;
            if (!Card.Wait_Move_Done(0) || !Card.Wait_Move_Done(stageAxis)) return false;

            // Quét 4 cạnh quanh đường keo: Trên (X+) -> Phải (Y+) -> Dưới (X-) -> Trái (Y-)
            if (!Card.Move_Abs(0, rightX, scanSpeed) || !Card.Wait_Move_Done(0)) return false;
            if (!Card.Move_Abs(stageAxis, InspectFarY, scanSpeed) || !Card.Wait_Move_Done(stageAxis)) return false;
            if (!Card.Move_Abs(0, leftX, scanSpeed) || !Card.Wait_Move_Done(0)) return false;
            if (!Card.Move_Abs(stageAxis, InspectEntryY, scanSpeed) || !Card.Wait_Move_Done(stageAxis)) return false;

            return Vision_Trigger_Measure(settleMs);
        }
        finally
        {
            _visionLock.Release();
        }
    }

    // ---- Cảm biến chung ----

    /// <summary>Giá đỡ 1 đang ở vị trí nhận/trả hàng.</summary>
    public bool Is_Stage1_At_Out => Card.Read_DI(_y1OutDi);

    /// <summary>Giá đỡ 1 đang ở trong buồng kiểm tra.</summary>
    public bool Is_Stage1_In_Chamber => Card.Read_DI(_y1InDi);

    /// <summary>Giá đỡ 2 đang ở vị trí nhận/trả hàng.</summary>
    public bool Is_Stage2_At_Out => Card.Read_DI(_y2OutDi);

    /// <summary>Giá đỡ 2 đang ở trong buồng kiểm tra.</summary>
    public bool Is_Stage2_In_Chamber => Card.Read_DI(_y2InDi);

    /// <summary>Camera Vision X đang ở gốc Home (0mm).</summary>
    public bool Is_X_Home => Card.Read_DI(_xHomeDi);

    /// <summary>Kiểm tra có tấm Panel trên JIG #1..#4 hay không.</summary>
    public bool Has_Jig_Panel(int jigNumber) =>
        jigNumber >= 1 && jigNumber <= 4 && Card.Read_DI(_jig1Di + jigNumber - 1);

    /// <summary>DI 12: Camera Vision đang thực hiện quét/đo.</summary>
    public bool Is_Vision_Scanning => Card.Read_DI(12);

    /// <summary>DI 13: Kết quả kiểm tra gần nhất đạt SPEC (OK).</summary>
    public bool Is_Vision_Last_OK => Card.Read_DI(13);

    /// <summary>DI 14: Kết quả kiểm tra gần nhất lỗi SPEC (NG).</summary>
    public bool Is_Vision_Last_NG => Card.Read_DI(14);

    /// <summary>Giải phóng khóa đồng bộ Vision và đóng kết nối.</summary>
    public override void Dispose()
    {
        _visionLock.Dispose();
        base.Dispose();
    }
}

/// <summary>
/// Bộ điều khiển cho Bài 4: Máy Molding Inspection (4 JIG, 2 Giá đỡ Y1/Y2 chạy song song + Camera Vision X).
/// </summary>
public sealed class MoldingInspectionController : MoldingBaseController
{
    /// <summary>Khởi tạo bộ điều khiển Bài 4.</summary>
    public MoldingInspectionController()
        : base(SimulatedMachine.MoldingInspection, axisCount: 3,
               visionTriggerDo: 0, y1OutDi: 3, y1InDi: 4, y2OutDi: 5, y2InDi: 6, xHomeDi: 7, jig1Di: 8) { }

    internal MoldingInspectionController(string pipeName)
        : base(SimulatedMachine.MoldingInspection, axisCount: 3,
               visionTriggerDo: 0, y1OutDi: 3, y1InDi: 4, y2OutDi: 5, y2InDi: 6, xHomeDi: 7, jig1Di: 8, pipeName) { }

    /// <summary>
    /// DO 3: Bật (true) hoặc tắt (false) chế độ Auto nội bộ của Simulator.
    /// Khi viết chương trình C# tự điều khiển toàn bộ trục và Vision, hãy gọi Set_Auto_Mode(false).
    /// </summary>
    public bool Set_Auto_Mode(bool enabled) => Card.Write_DO(3, enabled);

    /// <summary>DO 1: Bật/tắt đèn báo đang chạy.</summary>
    public bool Set_Run_Lamp(bool on) => Card.Write_DO(1, on);

    /// <summary>DO 2: Bật/tắt đèn cảnh báo lỗi NG.</summary>
    public bool Set_Ng_Alarm(bool on) => Card.Write_DO(2, on);

    /// <summary>DI 0: Trạng thái Button 1 (trái).</summary>
    public bool Is_Btn1_Pressed => Card.Read_DI(0);

    /// <summary>DI 1: Trạng thái Button 2 (giữa).</summary>
    public bool Is_Btn2_Pressed => Card.Read_DI(1);

    /// <summary>DI 2: Trạng thái Button 3 (phải).</summary>
    public bool Is_Btn3_Pressed => Card.Read_DI(2);

    /// <summary>Kiểm tra nhấn đồng thời Button 1 + Button 2 (yêu cầu chạy Giá đỡ 1).</summary>
    public bool Is_Btn12_Pressed => Is_Btn1_Pressed && Is_Btn2_Pressed;

    /// <summary>Kiểm tra nhấn đồng thời Button 2 + Button 3 (yêu cầu chạy Giá đỡ 2).</summary>
    public bool Is_Btn23_Pressed => Is_Btn2_Pressed && Is_Btn3_Pressed;
}

/// <summary>
/// Bộ điều khiển cho Bài 5: Molding Auto Line (Băng tải cặp Panel + Tay Robot kẹp đôi + 2 Giá đỡ Y1/Y2 + Vision X).
/// </summary>
public sealed class MoldingAutoLineController : MoldingBaseController
{
    /// <summary>Tọa độ X chờ an toàn của Tay Robot (mm).</summary>
    public const double RobotParkX = 300.0;

    /// <summary>Tọa độ Y chờ an toàn của Tay Robot (mm).</summary>
    public const double RobotParkY = -28.0;

    /// <summary>Tọa độ X điểm gắp cặp Panel trên băng tải cấp (mm).</summary>
    public const double InConvPickX = 235.0;

    /// <summary>Tọa độ X điểm đặt cặp Panel trên băng tải nhận (mm).</summary>
    public const double OutConvPlaceX = 375.0;

    /// <summary>Tọa độ Y của băng tải cấp và băng tải nhận (mm).</summary>
    public const double ConveyorY = -75.0;

    /// <summary>Khởi tạo bộ điều khiển Bài 5.</summary>
    public MoldingAutoLineController()
        : base(SimulatedMachine.MoldingAutoLine, axisCount: 5,
               visionTriggerDo: 5, y1OutDi: 2, y1InDi: 3, y2OutDi: 4, y2InDi: 5, xHomeDi: 6, jig1Di: 7) { }

    internal MoldingAutoLineController(string pipeName)
        : base(SimulatedMachine.MoldingAutoLine, axisCount: 5,
               visionTriggerDo: 5, y1OutDi: 2, y1InDi: 3, y2OutDi: 4, y2InDi: 5, xHomeDi: 6, jig1Di: 7, pipeName) { }

    // ---- Chế độ dây chuyền & Băng tải (DO 1..4) ----

    /// <summary>
    /// DO 3: Bật (true) hoặc tắt (false) chế độ Auto Line nội bộ.
    /// Khi viết chương trình C# tự điều phối Robot, Băng tải và Vision, hãy gọi Set_Auto_Line(false).
    /// </summary>
    public bool Set_Auto_Line(bool enabled) => Card.Write_DO(3, enabled);

    /// <summary>DO 1: Bật băng tải cấp cặp Panel.</summary>
    public bool In_Conveyor_Start() => Card.Write_DO(1, true);

    /// <summary>DO 1: Dừng băng tải cấp cặp Panel.</summary>
    public bool In_Conveyor_Stop() => Card.Write_DO(1, false);

    /// <summary>DO 2: Bật băng tải nhận cặp Panel sau khi kiểm tra xong.</summary>
    public bool Out_Conveyor_Start() => Card.Write_DO(2, true);

    /// <summary>DO 2: Dừng băng tải nhận cặp Panel.</summary>
    public bool Out_Conveyor_Stop() => Card.Write_DO(2, false);

    /// <summary>DO 4: Bật/tắt đèn cảnh báo NG.</summary>
    public bool Set_Ng_Alarm(bool on) => Card.Write_DO(4, on);

    // ---- Cảm biến băng tải & Tay Robot ----

    /// <summary>DI 0: Sensor đầu vào băng tải cấp có cặp Panel.</summary>
    public bool Is_Input_Pair_At_Entry => Card.Read_DI(0);

    /// <summary>DI 1: Sensor vị trí gắp trên băng tải cấp đã có cặp Panel sẵn sàng.</summary>
    public bool Is_Input_Pair_Ready => Card.Read_DI(1);

    /// <summary>DI 11: Tay Robot đang kẹp cặp Panel.</summary>
    public bool Robot_Has_Pair => Card.Read_DI(11);

    /// <summary>Chờ đến khi băng tải cấp có cặp Panel sẵn sàng tại điểm gắp (DI 1).</summary>
    public bool Wait_Input_Pair_Ready(int timeoutMs = 15000, CancellationToken ct = default)
    {
        var start = Environment.TickCount64;
        while (Environment.TickCount64 - start < timeoutMs)
        {
            if (ct.IsCancellationRequested) return false;
            if (Is_Input_Pair_Ready) return true;
            Thread.Sleep(25);
        }
        return false;
    }

    // ---- Điều khiển Tay Robot (Axis 3 = R_X, Axis 4 = R_Y, DO 0 = ROBOT_GRIPPER) ----

    /// <summary>Di chuyển đầu Tay Robot đến tọa độ (rxMm, ryMm) và chờ tới nơi.</summary>
    public bool Robot_Move(double rxMm, double ryMm, double speedX = 260.0, double speedY = 180.0, CancellationToken ct = default)
    {
        if (!Card.Move_Abs(3, rxMm, speedX) || !Card.Move_Abs(4, ryMm, speedY)) return false;
        return WaitAxesDone(15000, ct, 3, 4);
    }

    /// <summary>Đưa Tay Robot về vị trí chờ an toàn (giữa 2 giá đỡ).</summary>
    public bool Robot_Move_Park(CancellationToken ct = default) =>
        Robot_Move(RobotParkX, RobotParkY, ct: ct);

    /// <summary>Đưa Tay Robot tới điểm gắp cặp Panel trên băng tải cấp.</summary>
    public bool Robot_Move_To_Input_Pick(CancellationToken ct = default) =>
        Robot_Move(InConvPickX, ConveyorY, ct: ct);

    /// <summary>Đưa Tay Robot tới Giá đỡ 1 (stageIndex=1) hoặc Giá đỡ 2 (stageIndex=2).</summary>
    public bool Robot_Move_To_Stage(int stageIndex, CancellationToken ct = default)
    {
        if (stageIndex != 1 && stageIndex != 2) return false;
        double sx = stageIndex == 1 ? 150.0 : 450.0;
        return Robot_Move(sx, LoadPosY, ct: ct);
    }

    /// <summary>Đưa Tay Robot tới điểm thả cặp Panel trên băng tải nhận.</summary>
    public bool Robot_Move_To_Output_Place(CancellationToken ct = default) =>
        Robot_Move(OutConvPlaceX, ConveyorY, ct: ct);

    /// <summary>DO 0: Đóng kẹp đôi Tay Robot để gắp cặp Panel.</summary>
    public bool Robot_Grip() => Card.Write_DO(0, true);

    /// <summary>DO 0: Mở kẹp đôi Tay Robot để thả cặp Panel.</summary>
    public bool Robot_Release() => Card.Write_DO(0, false);

    /// <summary>DO 0: Điều khiển kẹp đôi Tay Robot.</summary>
    public bool Set_Robot_Gripper(bool close) => Card.Write_DO(0, close);

    /// <summary>Đọc tọa độ R_X hiện tại của Tay Robot (mm).</summary>
    public double Get_Robot_X() => Card.Get_Pos(3);

    /// <summary>Đọc tọa độ R_Y hiện tại của Tay Robot (mm).</summary>
    public double Get_Robot_Y() => Card.Get_Pos(4);

    /// <summary>Chờ Tay Robot (R_X và R_Y) di chuyển xong.</summary>
    public bool Wait_Robot_Done(int timeoutMs = 15000, CancellationToken ct = default) =>
        WaitAxesDone(timeoutMs, ct, 3, 4);

    /// <summary>
    /// Chu trình trọn gói: Tay Robot gắp cặp Panel từ băng tải cấp, đặt vào Giá đỡ 1 hoặc 2 rồi thu về vị trí chờ.
    /// </summary>
    public bool Robot_Load_Stage_From_Input(int stageIndex, int gripDelayMs = 150, CancellationToken ct = default)
    {
        if (stageIndex != 1 && stageIndex != 2) return false;
        if (!Robot_Move_To_Input_Pick(ct)) return false;
        if (!Robot_Grip()) return false;
        Thread.Sleep(gripDelayMs);
        if (!Robot_Move_To_Stage(stageIndex, ct)) return false;
        if (!Robot_Release()) return false;
        Thread.Sleep(gripDelayMs);
        return Robot_Move_Park(ct);
    }

    /// <summary>
    /// Chu trình trọn gói: Tay Robot gắp cặp Panel đã kiểm từ Giá đỡ 1 hoặc 2, đặt sang băng tải nhận rồi thu về vị trí chờ.
    /// </summary>
    public bool Robot_Unload_Stage_To_Output(int stageIndex, int gripDelayMs = 150, CancellationToken ct = default)
    {
        if (stageIndex != 1 && stageIndex != 2) return false;
        if (!Robot_Move_To_Stage(stageIndex, ct)) return false;
        if (!Robot_Grip()) return false;
        Thread.Sleep(gripDelayMs);
        if (!Robot_Move_To_Output_Place(ct)) return false;
        if (!Robot_Release()) return false;
        Thread.Sleep(gripDelayMs);
        return Robot_Move_Park(ct);
    }
}
