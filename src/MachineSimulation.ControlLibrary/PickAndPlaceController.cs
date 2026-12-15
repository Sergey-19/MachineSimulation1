namespace MachineSimulation.ControlLibrary;

/// <summary>
/// Bộ điều khiển cho Bài 2: Máy Gắp &amp; Đặt (2 trục X/Z + Hút chân không + Xi lanh kẹp).
/// </summary>
public sealed class PickAndPlaceController : StationControllerBase
{
    /// <summary>Tọa độ X trạm gắp phôi (mm).</summary>
    public const double PickX = 60.0;

    /// <summary>Tọa độ X trạm đặt phôi (mm).</summary>
    public const double PlaceX = 320.0;

    /// <summary>Tọa độ Z làm việc khi gắp/đặt phôi (mm).</summary>
    public const double WorkZ = 120.0;

    /// <summary>Khởi tạo bộ điều khiển Bài 2.</summary>
    public PickAndPlaceController() : base(SimulatedMachine.PickAndPlace, axisCount: 2) { }

    internal PickAndPlaceController(string pipeName) : base(SimulatedMachine.PickAndPlace, axisCount: 2, pipeName) { }

    // ---- Servo & Homing ----

    /// <summary>Bật/tắt Servo cho trục X (0) hoặc Z (1).</summary>
    public bool Servo(bool on, int axis) => Card.Servo(on, axis);

    /// <summary>Về gốc Home đồng thời cả trục X và trục Z.</summary>
    public bool Home_All(double speedMmPerSec = 100.0) =>
        Card.Home(0, speedMmPerSec) && Card.Home(1, speedMmPerSec);

    /// <summary>Chờ cả trục X và trục Z hoàn thành chuyển động.</summary>
    public bool Wait_All_Done(int timeoutMs = 15000, CancellationToken ct = default) =>
        WaitAxesDone(timeoutMs, ct, 0, 1);

    // ---- Trục X (0..400mm) & Trục Z (0..150mm) ----

    /// <summary>Di chuyển trục X đến tọa độ tuyệt đối (mm).</summary>
    public bool Move_X(double xMm, double speedMmPerSec = 160.0) => Card.Move_Abs(0, xMm, speedMmPerSec);

    /// <summary>Di chuyển trục Z đến tọa độ tuyệt đối (mm).</summary>
    public bool Move_Z(double zMm, double speedMmPerSec = 120.0) => Card.Move_Abs(1, zMm, speedMmPerSec);

    /// <summary>Di chuyển đồng thời trục X và Z đến tọa độ tuyệt đối (mm).</summary>
    public bool Move_XZ(double xMm, double zMm, double speedX = 160.0, double speedZ = 120.0) =>
        Move_X(xMm, speedX) && Move_Z(zMm, speedZ);

    /// <summary>JOG trục X theo mm (+ hoặc -).</summary>
    public bool JOG_X_PLUS(double distanceMm, double speedMmPerSec = 120.0) => Card.JOG_PLUS(0, distanceMm, speedMmPerSec);

    /// <summary>JOG trục X chiều âm theo mm.</summary>
    public bool JOG_X_MINUS(double distanceMm, double speedMmPerSec = 120.0) => Card.JOG_MINUS(0, distanceMm, speedMmPerSec);

    /// <summary>JOG trục Z theo mm (+ xuống, - lên).</summary>
    public bool JOG_Z_PLUS(double distanceMm, double speedMmPerSec = 100.0) => Card.JOG_PLUS(1, distanceMm, speedMmPerSec);

    /// <summary>JOG trục Z chiều âm theo mm.</summary>
    public bool JOG_Z_MINUS(double distanceMm, double speedMmPerSec = 100.0) => Card.JOG_MINUS(1, distanceMm, speedMmPerSec);

    /// <summary>Nhấn giữ JOG trục X (+).</summary>
    public bool JOG_X_PLUS(bool isPressed, double speedMmPerSec = 120.0) => Card.JOG_PLUS(0, isPressed, speedMmPerSec);

    /// <summary>Nhấn giữ JOG trục X (-).</summary>
    public bool JOG_X_MINUS(bool isPressed, double speedMmPerSec = 120.0) => Card.JOG_MINUS(0, isPressed, speedMmPerSec);

    /// <summary>Nhấn giữ JOG trục Z (+).</summary>
    public bool JOG_Z_PLUS(bool isPressed, double speedMmPerSec = 100.0) => Card.JOG_PLUS(1, isPressed, speedMmPerSec);

    /// <summary>Nhấn giữ JOG trục Z (-).</summary>
    public bool JOG_Z_MINUS(bool isPressed, double speedMmPerSec = 100.0) => Card.JOG_MINUS(1, isPressed, speedMmPerSec);

    /// <summary>Chờ trục X chạy xong.</summary>
    public bool Wait_X_Done(int timeoutMs = 15000, CancellationToken ct = default) => Card.Wait_Move_Done(0, timeoutMs, ct);

    /// <summary>Chờ trục Z chạy xong.</summary>
    public bool Wait_Z_Done(int timeoutMs = 15000, CancellationToken ct = default) => Card.Wait_Move_Done(1, timeoutMs, ct);

    /// <summary>Đọc tọa độ trục X hiện tại (mm).</summary>
    public double Get_X() => Card.Get_Pos(0);

    /// <summary>Đọc tọa độ trục Z hiện tại (mm).</summary>
    public double Get_Z() => Card.Get_Pos(1);

    // ---- Cơ cấu chấp hành (DO 0..2) ----

    /// <summary>DO 0: Bật van hút chân không để giữ phôi.</summary>
    public bool Vacuum_On() => Card.Write_DO(0, true);

    /// <summary>DO 0: Tắt van hút chân không để nhả phôi.</summary>
    public bool Vacuum_Off() => Card.Write_DO(0, false);

    /// <summary>DO 0: Bật/tắt van hút chân không.</summary>
    public bool Set_Vacuum(bool on) => Card.Write_DO(0, on);

    /// <summary>DO 1: Đẩy xi lanh kẹp trạm đặt (đóng kẹp).</summary>
    public bool Clamp_Extend() => Card.Write_DO(1, true);

    /// <summary>DO 1: Thu xi lanh kẹp trạm đặt (mở kẹp).</summary>
    public bool Clamp_Retract() => Card.Write_DO(1, false);

    /// <summary>DO 1: Điều khiển xi lanh kẹp.</summary>
    public bool Set_Clamp(bool extend) => Card.Write_DO(1, extend);

    /// <summary>DO 2: Bật/tắt đèn báo chạy.</summary>
    public bool Set_Run_Lamp(bool on) => Card.Write_DO(2, on);

    // ---- Cảm biến (DI 0..7) ----

    /// <summary>DI 0: Cảm biến gốc X (0mm).</summary>
    public bool Is_X_Home => Card.Read_DI(0);

    /// <summary>DI 1: Cảm biến gốc Z (0mm - trên cùng).</summary>
    public bool Is_Z_Home => Card.Read_DI(1);

    /// <summary>DI 2: Có phôi sẵn sàng tại trạm Pick (X=60).</summary>
    public bool Has_Part_At_Pick => Card.Read_DI(2);

    /// <summary>DI 3: Áp suất hút chân không đạt (đã giữ được phôi).</summary>
    public bool Is_Vacuum_Ok => Card.Read_DI(3);

    /// <summary>DI 4: Có phôi tại trạm Place (X=320).</summary>
    public bool Has_Part_At_Place => Card.Read_DI(4);

    /// <summary>DI 5: Xi lanh kẹp đã rút về (mở).</summary>
    public bool Is_Clamp_Retracted => Card.Read_DI(5);

    /// <summary>DI 6: Xi lanh kẹp đã đẩy ra (đóng).</summary>
    public bool Is_Clamp_Extended => Card.Read_DI(6);

    /// <summary>DI 7: Nút nhấn START.</summary>
    public bool Is_Start_Pressed => Card.Read_DI(7);

    // ---- Quy trình thao tác nhanh ----

    /// <summary>Chờ đến khi có phôi tại trạm Pick (DI 2).</summary>
    public bool Wait_Part_At_Pick(int timeoutMs = 10000, CancellationToken ct = default)
    {
        var start = Environment.TickCount64;
        while (Environment.TickCount64 - start < timeoutMs)
        {
            if (ct.IsCancellationRequested) return false;
            if (Has_Part_At_Pick) return true;
            Thread.Sleep(25);
        }
        return false;
    }

    /// <summary>Thực hiện 1 chu trình gắp phôi tại (PickX, WorkZ) rồi nâng Z về safeZ.</summary>
    public bool Pick_Part(double safeZ = 0.0, double speedX = 160.0, double speedZ = 120.0)
    {
        if (!Move_Z(safeZ, speedZ) || !Wait_Z_Done()) return false;
        if (!Move_X(PickX, speedX) || !Wait_X_Done()) return false;
        if (!Move_Z(WorkZ, speedZ) || !Wait_Z_Done()) return false;
        if (!Vacuum_On()) return false;
        Thread.Sleep(150);
        return Move_Z(safeZ, speedZ) && Wait_Z_Done();
    }

    /// <summary>Thực hiện 1 chu trình đặt phôi tại (PlaceX, WorkZ) rồi nâng Z về safeZ.</summary>
    public bool Place_Part(double safeZ = 0.0, double speedX = 160.0, double speedZ = 120.0)
    {
        if (!Move_Z(safeZ, speedZ) || !Wait_Z_Done()) return false;
        if (!Move_X(PlaceX, speedX) || !Wait_X_Done()) return false;
        if (!Move_Z(WorkZ, speedZ) || !Wait_Z_Done()) return false;
        if (!Vacuum_Off()) return false;
        Thread.Sleep(150);
        return Move_Z(safeZ, speedZ) && Wait_Z_Done();
    }
}
