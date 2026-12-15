namespace MachineSimulation.ControlLibrary;

/// <summary>
/// Bộ điều khiển chuyên biệt cho Bài 1: Trục Vitme Đơn (Ballscrew 0..300mm).
/// </summary>
public sealed class VitmeController : StationControllerBase
{
    /// <summary>Khởi tạo bộ điều khiển Bài 1.</summary>
    public VitmeController() : base(SimulatedMachine.VitmeSingleAxis, axisCount: 1) { }

    internal VitmeController(string pipeName) : base(SimulatedMachine.VitmeSingleAxis, axisCount: 1, pipeName) { }

    // ---- Servo & Homing ----

    /// <summary>Bật Servo trục X.</summary>
    public bool Servo_On() => Card.Servo_On(0);

    /// <summary>Tắt Servo trục X.</summary>
    public bool Servo_Off() => Card.Servo_Off(0);

    /// <summary>Bật (true) hoặc tắt (false) Servo trục X.</summary>
    public bool Servo(bool on) => Card.Servo(on, 0);

    /// <summary>Đưa máy về gốc Home (0mm).</summary>
    public bool Home_Machine(double speedMmPerSec = 80.0) => Card.Home_Machine(speedMmPerSec);

    // ---- JOG theo mm & Nhấn giữ ----

    /// <summary>JOG chiều dương (+) theo khoảng cách mm truyền vào.</summary>
    public bool JOG_PLUS(double distanceMm, double speedMmPerSec = 100.0) =>
        Card.JOG_PLUS(0, distanceMm, speedMmPerSec);

    /// <summary>JOG chiều âm (-) theo khoảng cách mm truyền vào.</summary>
    public bool JOG_MINUS(double distanceMm, double speedMmPerSec = 100.0) =>
        Card.JOG_MINUS(0, distanceMm, speedMmPerSec);

    /// <summary>Nhấn giữ JOG chiều dương (+): true = giữ chạy, false = nhả dừng.</summary>
    public bool JOG_PLUS(bool isPressed, double speedMmPerSec = 100.0) =>
        Card.JOG_PLUS(0, isPressed, speedMmPerSec);

    /// <summary>Nhấn giữ JOG chiều âm (-): true = giữ chạy, false = nhả dừng.</summary>
    public bool JOG_MINUS(bool isPressed, double speedMmPerSec = 100.0) =>
        Card.JOG_MINUS(0, isPressed, speedMmPerSec);

    /// <summary>Di chuyển đến tọa độ tuyệt đối (0..300mm).</summary>
    public bool Move_Abs(double targetMm, double speedMmPerSec = 100.0) =>
        Card.Move_Abs(0, targetMm, speedMmPerSec);

    /// <summary>Dừng trục ngay lập tức.</summary>
    public bool Stop() => Card.Stop(0);

    /// <summary>Chờ đến khi trục di chuyển xong.</summary>
    public bool Wait_Move_Done(int timeoutMs = 15000, CancellationToken ct = default) =>
        Card.Wait_Move_Done(0, timeoutMs, ct);

    /// <summary>Đọc tọa độ hiện tại của trục X (mm).</summary>
    public double Get_Pos() => Card.Get_Pos(0);

    /// <summary>Kiểm tra trục có đang chạy hay không.</summary>
    public bool Is_Moving => Card.Is_Moving(0);

    /// <summary>Kiểm tra trục đã Home hay chưa.</summary>
    public bool Is_Homed => Card.Is_Homed(0);

    // ---- Cảm biến & Đèn (DI / DO) ----

    /// <summary>DI 0: Cảm biến gốc X (0mm).</summary>
    public bool Is_Home_Sensor => Card.Read_DI(0);

    /// <summary>DI 1: Giới hạn âm (&lt;= 0.5mm).</summary>
    public bool Is_Neg_Limit => Card.Read_DI(1);

    /// <summary>DI 2: Giới hạn dương (&gt;= 299.5mm).</summary>
    public bool Is_Pos_Limit => Card.Read_DI(2);

    /// <summary>DI 3: Cảm biến vị trí 100mm (±2mm).</summary>
    public bool Is_At_100mm => Card.Read_DI(3);

    /// <summary>DI 4: Cảm biến vị trí 200mm (±2mm).</summary>
    public bool Is_At_200mm => Card.Read_DI(4);

    /// <summary>DI 5: Nút nhấn START trên máy.</summary>
    public bool Is_Start_Pressed => Card.Read_DI(5);

    /// <summary>DI 6: Nút nhấn STOP trên máy.</summary>
    public bool Is_Stop_Pressed => Card.Read_DI(6);

    /// <summary>DO 0: Bật/tắt đèn báo chạy (Xanh).</summary>
    public bool Set_Run_Lamp(bool on) => Card.Write_DO(0, on);

    /// <summary>DO 1: Bật/tắt đèn báo lỗi (Đỏ).</summary>
    public bool Set_Alarm_Lamp(bool on) => Card.Write_DO(1, on);
}
