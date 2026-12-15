namespace MachineSimulation.ControlLibrary;

/// <summary>
/// Bộ điều khiển cho Bài 3: Băng Tải Phân Loại OK/NG (Conveyor + Pusher Cylinder).
/// </summary>
public sealed class ConveyorSorterController : StationControllerBase
{
    /// <summary>Khởi tạo bộ điều khiển Bài 3.</summary>
    public ConveyorSorterController() : base(SimulatedMachine.ConveyorSorter, axisCount: 1) { }

    internal ConveyorSorterController(string pipeName) : base(SimulatedMachine.ConveyorSorter, axisCount: 1, pipeName) { }

    // ---- Băng tải & Xi lanh đẩy (DO 0..2) ----

    /// <summary>DO 0: Bật động cơ băng tải.</summary>
    public bool Conveyor_Start() => Card.Write_DO(0, true);

    /// <summary>DO 0: Dừng động cơ băng tải.</summary>
    public bool Conveyor_Stop() => Card.Write_DO(0, false);

    /// <summary>DO 0: Bật/tắt động cơ băng tải.</summary>
    public bool Set_Conveyor(bool run) => Card.Write_DO(0, run);

    /// <summary>DO 1: Đẩy xi lanh loại bỏ hàng NG.</summary>
    public bool Pusher_Extend() => Card.Write_DO(1, true);

    /// <summary>DO 1: Thu xi lanh đẩy về vị trí ban đầu.</summary>
    public bool Pusher_Retract() => Card.Write_DO(1, false);

    /// <summary>DO 1: Điều khiển van xi lanh đẩy.</summary>
    public bool Set_Pusher(bool extend) => Card.Write_DO(1, extend);

    /// <summary>DO 2: Bật/tắt đèn báo chạy.</summary>
    public bool Set_Run_Lamp(bool on) => Card.Write_DO(2, on);

    // ---- Cảm biến (DI 0..6) ----

    /// <summary>DI 0: Cảm biến phát hiện phôi ở đầu vào băng tải (45mm).</summary>
    public bool Is_Part_At_Entry => Card.Read_DI(0);

    /// <summary>DI 1: Cảm biến phát hiện phôi tại vùng đẩy xi lanh (210mm).</summary>
    public bool Is_Part_At_Sort_Zone => Card.Read_DI(1);

    /// <summary>DI 2: Cảm biến nhận diện phôi lỗi (NG) tại vùng đẩy.</summary>
    public bool Is_Part_NG => Card.Read_DI(2);

    /// <summary>DI 3: Cảm biến xi lanh đẩy đã thu về hoàn toàn.</summary>
    public bool Is_Pusher_Retracted => Card.Read_DI(3);

    /// <summary>DI 4: Cảm biến xi lanh đẩy đã đẩy hết hành trình.</summary>
    public bool Is_Pusher_Extended => Card.Read_DI(4);

    /// <summary>DI 5: Cảm biến phôi OK đi tới cuối băng tải (365mm).</summary>
    public bool Is_Part_At_Good_Exit => Card.Read_DI(5);

    /// <summary>DI 6: Nút nhấn START.</summary>
    public bool Is_Start_Pressed => Card.Read_DI(6);

    // ---- Trục dẫn hướng phụ (Axis 0: 0..100mm) ----

    /// <summary>Bật Servo trục dẫn hướng (Axis 0).</summary>
    public bool Servo_On() => Card.Servo_On(0);

    /// <summary>Tắt Servo trục dẫn hướng (Axis 0).</summary>
    public bool Servo_Off() => Card.Servo_Off(0);

    /// <summary>Home trục dẫn hướng (Axis 0).</summary>
    public bool Home_Stopper(double speedMmPerSec = 80.0) => Card.Home(0, speedMmPerSec);

    /// <summary>Di chuyển trục dẫn hướng đến tọa độ (0..100mm).</summary>
    public bool Move_Stopper(double posMm, double speedMmPerSec = 80.0) => Card.Move_Abs(0, posMm, speedMmPerSec);

    /// <summary>Đọc vị trí trục dẫn hướng (mm).</summary>
    public double Get_Stopper_Pos() => Card.Get_Pos(0);

    /// <summary>Chờ trục dẫn hướng di chuyển xong.</summary>
    public bool Wait_Stopper_Done(int timeoutMs = 10000, CancellationToken ct = default) => Card.Wait_Move_Done(0, timeoutMs, ct);

    // ---- Hàm chờ & chu trình phân loại ----

    /// <summary>Chờ đến khi xi lanh đẩy hết hành trình (DI 4).</summary>
    public bool Wait_Pusher_Extended(int timeoutMs = 3000, CancellationToken ct = default) =>
        WaitCondition(() => Is_Pusher_Extended, timeoutMs, ct);

    /// <summary>Chờ đến khi xi lanh thu về hoàn toàn (DI 3).</summary>
    public bool Wait_Pusher_Retracted(int timeoutMs = 3000, CancellationToken ct = default) =>
        WaitCondition(() => Is_Pusher_Retracted, timeoutMs, ct);

    /// <summary>Thực hiện trọn vẹn 1 nhịp đẩy gạt phôi NG rồi thu xi lanh về.</summary>
    public bool Push_And_Retract(int timeoutMs = 3000, CancellationToken ct = default)
    {
        if (!Pusher_Extend()) return false;
        if (!Wait_Pusher_Extended(timeoutMs, ct)) return false;
        if (!Pusher_Retract()) return false;
        return Wait_Pusher_Retracted(timeoutMs, ct);
    }

    private static bool WaitCondition(Func<bool> predicate, int timeoutMs, CancellationToken ct)
    {
        var start = Environment.TickCount64;
        while (Environment.TickCount64 - start < timeoutMs)
        {
            if (ct.IsCancellationRequested) return false;
            if (predicate()) return true;
            Thread.Sleep(20);
        }
        return false;
    }
}
