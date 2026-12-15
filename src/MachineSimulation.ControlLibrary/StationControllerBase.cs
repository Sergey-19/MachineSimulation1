namespace MachineSimulation.ControlLibrary;

/// <summary>
/// Lớp cơ sở dùng chung cho các bộ điều khiển từng bài máy mô phỏng (Bài 1..5).
/// </summary>
public abstract class StationControllerBase : IDisposable
{
    private readonly SimulatedMachine _machineType;
    private readonly int _axisCount;

    /// <summary>Đối tượng giao tiếp lõi (dùng khi cần gọi lệnh mức thấp).</summary>
    public MachineController Card { get; }

    /// <summary>Trạng thái kết nối tới ứng dụng MachineSimulation.</summary>
    public bool IsConnected => Card.IsConnected;

    /// <summary>Mã lỗi gần nhất (0 = thành công).</summary>
    public int LastErrorCode => Card.LastErrorCode;

    /// <summary>Thông báo lỗi gần nhất.</summary>
    public string LastErrorMessage => Card.LastErrorMessage;

    /// <summary>Khởi tạo bộ điều khiển trạm máy theo loại máy chỉ định.</summary>
    protected StationControllerBase(SimulatedMachine machineType, int axisCount, string? pipeName = null)
    {
        _machineType = machineType;
        _axisCount = axisCount;
        Card = pipeName is null ? new MachineController() : new MachineController(pipeName);
    }

    /// <summary>Kết nối tới ứng dụng MachineSimulation và tự động chọn đúng tab máy tương ứng.</summary>
    public bool Connect(int timeoutMs = 3000) => Card.Connect(_machineType, timeoutMs);

    /// <summary>Ngắt kết nối khỏi phần mềm mô phỏng.</summary>
    public void Disconnect() => Card.Disconnect();

    /// <summary>Reset máy về trạng thái ban đầu và nhả E-Stop.</summary>
    public bool Reset_Machine() => Card.Reset_Machine();

    /// <summary>Kích hoạt dừng khẩn cấp (E-Stop).</summary>
    public bool EStop() => Card.EStop();

    /// <summary>Bật Servo cho toàn bộ các trục của máy.</summary>
    public bool Servo_On_All()
    {
        for (int i = 0; i < _axisCount; i++)
        {
            if (!Card.Servo_On(i)) return false;
        }
        return true;
    }

    /// <summary>Tắt Servo cho toàn bộ các trục của máy.</summary>
    public bool Servo_Off_All()
    {
        for (int i = 0; i < _axisCount; i++)
        {
            if (!Card.Servo_Off(i)) return false;
        }
        return true;
    }

    /// <summary>Chờ đến khi danh sách các trục chỉ định di chuyển xong.</summary>
    protected bool WaitAxesDone(int timeoutMs, CancellationToken cancellationToken, params int[] axes)
    {
        foreach (int ax in axes)
        {
            if (!Card.Wait_Move_Done(ax, timeoutMs, cancellationToken)) return false;
        }
        return true;
    }

    /// <summary>Giải phóng tài nguyên và đóng kết nối Named Pipe.</summary>
    public virtual void Dispose()
    {
        Card.Dispose();
        GC.SuppressFinalize(this);
    }
}
