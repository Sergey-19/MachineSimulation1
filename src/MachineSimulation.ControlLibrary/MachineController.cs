using System.IO.Pipes;
using System.Text;
using System.Text.Json;

namespace MachineSimulation.ControlLibrary;

/// <summary>
/// Danh sách các máy mô phỏng trong ứng dụng MachineSimulation.
/// </summary>
public enum SimulatedMachine
{
    /// <summary>Bài 1: Trục Vitme Đơn (300mm).</summary>
    VitmeSingleAxis = 0,
    /// <summary>Bài 2: Gắp &amp; Đặt (2 trục X/Z + Hút chân không + Xi lanh).</summary>
    PickAndPlace = 1,
    /// <summary>Bài 3: Băng Tải Phân Loại OK/NG.</summary>
    ConveyorSorter = 2,
    /// <summary>Bài 4: Máy Molding Inspection (2 giá đỡ Y1/Y2 + Vision X).</summary>
    MoldingInspection = 3,
    /// <summary>Bài 5: Molding Auto Line (Băng tải cặp + Tay Robot + Vision).</summary>
    MoldingAutoLine = 4
}

/// <summary>
/// Thư viện điều khiển máy tự động mô phỏng dành cho lập trình viên C#.
/// Giao tiếp trực tiếp với ứng dụng MachineSimulation qua Named Pipe (không phụ thuộc DLL ngoài).
/// </summary>
public sealed class MachineController : IDisposable
{
    private const string PipeName = "MachineSimulationPipe";
    private const double ContinuousJogSpanMm = 100000.0;

    private readonly string _pipeName;
    private readonly object _sync = new();
    private NamedPipeClientStream? _pipe;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    /// <summary>Khởi tạo bộ điều khiển máy mô phỏng.</summary>
    public MachineController() : this(PipeName) { }

    internal MachineController(string pipeName)
    {
        _pipeName = pipeName;
    }

    /// <summary>Trạng thái kết nối tới phần mềm mô phỏng.</summary>
    public bool IsConnected => _pipe is { IsConnected: true };

    /// <summary>Mã lỗi gần nhất (0 = thành công).</summary>
    public int LastErrorCode { get; private set; }

    /// <summary>Thông báo lỗi gần nhất.</summary>
    public string LastErrorMessage { get; private set; } = string.Empty;

    /// <summary>Kết nối tới ứng dụng MachineSimulation đang chạy.</summary>
    public bool Connect(int timeoutMs = 3000)
    {
        lock (_sync)
        {
            DisconnectInternal();
            try
            {
                var pipe = new NamedPipeClientStream(".", _pipeName, PipeDirection.InOut, PipeOptions.None);
                pipe.Connect(timeoutMs);
                var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
                _pipe = pipe;
                _reader = new StreamReader(pipe, utf8NoBom, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
                _writer = new StreamWriter(pipe, utf8NoBom, leaveOpen: true) { AutoFlush = true };

                var ping = SendInternal(new WireRequest { Command = WireCommand.Ping });
                return ping.Success;
            }
            catch (Exception ex)
            {
                LastErrorCode = -1;
                LastErrorMessage = $"Cannot connect to MachineSimulation: {ex.Message}";
                DisconnectInternal();
                return false;
            }
        }
    }

    /// <summary>Kết nối và chọn ngay bài tập máy chỉ định.</summary>
    public bool Connect(SimulatedMachine machine, int timeoutMs = 3000) =>
        Connect(timeoutMs) && Select_Machine(machine);

    /// <summary>Ngắt kết nối khỏi phần mềm mô phỏng.</summary>
    public void Disconnect()
    {
        lock (_sync)
        {
            DisconnectInternal();
        }
    }

    private void DisconnectInternal()
    {
        _reader?.Dispose();
        _writer?.Dispose();
        _pipe?.Dispose();
        _reader = null;
        _writer = null;
        _pipe = null;
    }

    // ---- Hệ thống / Chọn máy / Reset ----

    /// <summary>Chọn tab máy cần điều khiển trên phần mềm mô phỏng.</summary>
    public bool Select_Machine(SimulatedMachine machine) =>
        SendBool(new WireRequest { Command = WireCommand.SelectMachine, MachineIndex = (int)machine });

    /// <summary>Reset máy hiện tại về trạng thái ban đầu và nhả E-Stop.</summary>
    public bool Reset_Machine() =>
        SendBool(new WireRequest { Command = WireCommand.ResetMachine });

    /// <summary>Kích hoạt dừng khẩn cấp (E-Stop).</summary>
    public bool EStop() =>
        SendBool(new WireRequest { Command = WireCommand.EStop });

    // ---- Servo & Homing ----

    /// <summary>Bật Servo cho trục chỉ định (mặc định trục 0).</summary>
    public bool Servo_On(int axis = 0) =>
        SendBool(new WireRequest { Command = WireCommand.ServoOn, Axis = axis });

    /// <summary>Tắt Servo cho trục chỉ định (mặc định trục 0).</summary>
    public bool Servo_Off(int axis = 0) =>
        SendBool(new WireRequest { Command = WireCommand.ServoOff, Axis = axis });

    /// <summary>Bật (true) hoặc tắt (false) Servo cho trục chỉ định.</summary>
    public bool Servo(bool on, int axis = 0) => on ? Servo_On(axis) : Servo_Off(axis);

    /// <summary>Đưa trục chỉ định về gốc Home (0mm). Yêu cầu Servo đã ON.</summary>
    public bool Home(int axis = 0, double speedMmPerSec = 80.0) =>
        SendBool(new WireRequest { Command = WireCommand.Home, Axis = axis, Value1 = speedMmPerSec });

    /// <summary>Home máy (đưa trục chính về gốc 0mm). Yêu cầu Servo đã ON.</summary>
    public bool Home_Machine(double speedMmPerSec = 80.0) =>
        Home(0, speedMmPerSec);

    /// <summary>Xóa cảnh báo lỗi (Alarm) trên trục.</summary>
    public bool Clear_Alarm(int axis = 0) =>
        SendBool(new WireRequest { Command = WireCommand.ClearAlarm, Axis = axis });

    // ---- JOG theo mm & JOG nhấn giữ ----

    /// <summary>JOG chiều dương (+) theo khoảng cách truyền vào (đơn vị: mm).</summary>
    public bool JOG_PLUS(double distanceMm, double speedMmPerSec = 100.0) =>
        JOG_PLUS(0, distanceMm, speedMmPerSec);

    /// <summary>JOG chiều dương (+) trục chỉ định theo khoảng cách truyền vào (đơn vị: mm).</summary>
    public bool JOG_PLUS(int axis, double distanceMm, double speedMmPerSec = 100.0) =>
        SendBool(new WireRequest
        {
            Command = WireCommand.MoveJogPlus,
            Axis = axis,
            Value1 = Math.Abs(distanceMm),
            Value2 = speedMmPerSec
        });

    /// <summary>JOG chiều âm (-) theo khoảng cách truyền vào (đơn vị: mm).</summary>
    public bool JOG_MINUS(double distanceMm, double speedMmPerSec = 100.0) =>
        JOG_MINUS(0, distanceMm, speedMmPerSec);

    /// <summary>JOG chiều âm (-) trục chỉ định theo khoảng cách truyền vào (đơn vị: mm).</summary>
    public bool JOG_MINUS(int axis, double distanceMm, double speedMmPerSec = 100.0) =>
        SendBool(new WireRequest
        {
            Command = WireCommand.MoveJogMinus,
            Axis = axis,
            Value1 = Math.Abs(distanceMm),
            Value2 = speedMmPerSec
        });

    /// <summary>
    /// Nhấn giữ để JOG chiều dương (+): truyền true khi bắt đầu giữ (MouseDown),
    /// truyền false khi nhả nút (MouseUp) để dừng ngay lập tức.
    /// </summary>
    public bool JOG_PLUS(bool isPressed, double speedMmPerSec = 100.0) =>
        JOG_PLUS(0, isPressed, speedMmPerSec);

    /// <summary>Nhấn giữ để JOG chiều dương (+) cho trục chỉ định: true = giữ chạy, false = nhả dừng.</summary>
    public bool JOG_PLUS(int axis, bool isPressed, double speedMmPerSec = 100.0) =>
        isPressed
            ? JOG_PLUS(axis, ContinuousJogSpanMm, speedMmPerSec)
            : Stop(axis);

    /// <summary>
    /// Nhấn giữ để JOG chiều âm (-): truyền true khi bắt đầu giữ (MouseDown),
    /// truyền false khi nhả nút (MouseUp) để dừng ngay lập tức.
    /// </summary>
    public bool JOG_MINUS(bool isPressed, double speedMmPerSec = 100.0) =>
        JOG_MINUS(0, isPressed, speedMmPerSec);

    /// <summary>Nhấn giữ để JOG chiều âm (-) cho trục chỉ định: true = giữ chạy, false = nhả dừng.</summary>
    public bool JOG_MINUS(int axis, bool isPressed, double speedMmPerSec = 100.0) =>
        isPressed
            ? JOG_MINUS(axis, ContinuousJogSpanMm, speedMmPerSec)
            : Stop(axis);

    /// <summary>Bắt đầu giữ JOG chiều dương (+), gọi JOG_Stop() khi nhả nút.</summary>
    public bool JOG_PLUS_Start(int axis = 0, double speedMmPerSec = 100.0) => JOG_PLUS(axis, true, speedMmPerSec);

    /// <summary>Bắt đầu giữ JOG chiều âm (-), gọi JOG_Stop() khi nhả nút.</summary>
    public bool JOG_MINUS_Start(int axis = 0, double speedMmPerSec = 100.0) => JOG_MINUS(axis, true, speedMmPerSec);

    /// <summary>Dừng JOG ngay lập tức.</summary>
    public bool JOG_Stop(int axis = 0) => Stop(axis);

    // ---- Chuyển động vị trí & Dừng ----

    /// <summary>Di chuyển đến tọa độ tuyệt đối (mm).</summary>
    public bool Move_Abs(double targetMm, double speedMmPerSec = 100.0) =>
        Move_Abs(0, targetMm, speedMmPerSec);

    /// <summary>Di chuyển trục chỉ định đến tọa độ tuyệt đối (mm).</summary>
    public bool Move_Abs(int axis, double targetMm, double speedMmPerSec = 100.0) =>
        SendBool(new WireRequest
        {
            Command = WireCommand.MoveAbs,
            Axis = axis,
            Value1 = targetMm,
            Value2 = speedMmPerSec
        });

    /// <summary>Di chuyển tương đối một đoạn delta (mm).</summary>
    public bool Move_Rel(double distanceMm, double speedMmPerSec = 100.0) =>
        Move_Rel(0, distanceMm, speedMmPerSec);

    /// <summary>Di chuyển tương đối trục chỉ định một đoạn delta (mm).</summary>
    public bool Move_Rel(int axis, double distanceMm, double speedMmPerSec = 100.0) =>
        SendBool(new WireRequest
        {
            Command = WireCommand.MoveRel,
            Axis = axis,
            Value1 = distanceMm,
            Value2 = speedMmPerSec
        });

    /// <summary>Dừng trục ngay lập tức tại vị trí hiện tại.</summary>
    public bool Stop(int axis = 0) =>
        SendBool(new WireRequest { Command = WireCommand.Stop, Axis = axis });

    // ---- Trạng thái & Cảm biến I/O ----

    /// <summary>Đọc tọa độ hiện tại của trục (mm).</summary>
    public double Get_Pos(int axis = 0)
    {
        var res = SendInternal(new WireRequest { Command = WireCommand.GetPos, Axis = axis });
        return res.Success ? res.NumericValue : double.NaN;
    }

    /// <summary>Kiểm tra trục có đang di chuyển hay không.</summary>
    public bool Is_Moving(int axis = 0)
    {
        var res = SendInternal(new WireRequest { Command = WireCommand.IsMoving, Axis = axis });
        return res.Success && res.BoolValue;
    }

    /// <summary>Kiểm tra trục đã được Home hay chưa.</summary>
    public bool Is_Homed(int axis = 0)
    {
        var res = SendInternal(new WireRequest { Command = WireCommand.IsHomed, Axis = axis });
        return res.Success && res.BoolValue;
    }

    /// <summary>Đọc mã lỗi Alarm của trục (0 = không lỗi).</summary>
    public int Get_Alarm(int axis = 0)
    {
        var res = SendInternal(new WireRequest { Command = WireCommand.GetAlarm, Axis = axis });
        return res.Success ? (int)res.NumericValue : -1;
    }

    /// <summary>Chờ đến khi trục di chuyển xong.</summary>
    public bool Wait_Move_Done(int axis = 0, int timeoutMs = 15000, CancellationToken cancellationToken = default)
    {
        var start = Environment.TickCount64;
        while (Environment.TickCount64 - start < timeoutMs)
        {
            if (cancellationToken.IsCancellationRequested) return false;
            if (!Is_Moving(axis)) return true;
            Thread.Sleep(25);
        }
        return false;
    }

    /// <summary>Đọc trạng thái cảm biến / tín hiệu đầu vào số (DI).</summary>
    public bool Read_DI(int channel)
    {
        var res = SendInternal(new WireRequest { Command = WireCommand.ReadDI, Channel = channel });
        return res.Success && res.BoolValue;
    }

    /// <summary>Đọc trạng thái ngõ ra số (DO).</summary>
    public bool Read_DO(int channel)
    {
        var res = SendInternal(new WireRequest { Command = WireCommand.ReadDO, Channel = channel });
        return res.Success && res.BoolValue;
    }

    /// <summary>Ghi tín hiệu điều khiển ngõ ra số (DO).</summary>
    public bool Write_DO(int channel, bool value) =>
        SendBool(new WireRequest { Command = WireCommand.WriteDO, Channel = channel, BitValue = value });

    internal WireSnapshot? GetSnapshotInternal()
    {
        var res = SendInternal(new WireRequest { Command = WireCommand.GetSnapshot });
        return res.Success ? res.Snapshot : null;
    }

    // ---- IPC Transport ----

    private bool SendBool(WireRequest req) => SendInternal(req).Success;

    private WireResponse SendInternal(WireRequest req)
    {
        lock (_sync)
        {
            if (_pipe is null || !_pipe.IsConnected || _writer is null || _reader is null)
            {
                LastErrorCode = -2;
                LastErrorMessage = "Not connected to MachineSimulation.";
                return new WireResponse { Success = false, ErrorCode = -2, Message = LastErrorMessage };
            }

            try
            {
                _writer.WriteLine(JsonSerializer.Serialize(req));
                string? line = _reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    LastErrorCode = -3;
                    LastErrorMessage = "Empty response from simulator.";
                    return new WireResponse { Success = false, ErrorCode = -3, Message = LastErrorMessage };
                }

                var res = JsonSerializer.Deserialize<WireResponse>(line)
                    ?? new WireResponse { Success = false, ErrorCode = -4, Message = "Invalid JSON." };
                LastErrorCode = res.ErrorCode;
                LastErrorMessage = res.Message;
                return res;
            }
            catch (Exception ex)
            {
                LastErrorCode = -5;
                LastErrorMessage = ex.Message;
                return new WireResponse { Success = false, ErrorCode = -5, Message = ex.Message };
            }
        }
    }

    /// <summary>Giải phóng tài nguyên và đóng kết nối Named Pipe.</summary>
    public void Dispose() => Disconnect();

    private enum WireCommand
    {
        Ping = 0,
        GetSnapshot = 1,
        SelectMachine = 2,
        ResetMachine = 3,
        ServoOn = 4,
        ServoOff = 5,
        Home = 6,
        MoveAbs = 7,
        MoveRel = 8,
        MoveJogPlus = 9,
        MoveJogMinus = 10,
        Stop = 11,
        EStop = 12,
        ClearAlarm = 13,
        GetPos = 14,
        IsMoving = 15,
        IsHomed = 16,
        GetAlarm = 17,
        ReadDI = 18,
        ReadDO = 19,
        WriteDO = 20
    }

    private sealed class WireRequest
    {
        public WireCommand Command { get; set; }
        public int Axis { get; set; }
        public double Value1 { get; set; }
        public double Value2 { get; set; }
        public int Channel { get; set; }
        public bool BitValue { get; set; }
        public int MachineIndex { get; set; }
    }

    private sealed class WireResponse
    {
        public bool Success { get; set; }
        public int ErrorCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public double NumericValue { get; set; }
        public bool BoolValue { get; set; }
        public WireSnapshot? Snapshot { get; set; }
    }

    internal sealed class WireSnapshot
    {
        public int ActiveMachine { get; set; }
        public bool EStopActive { get; set; }
        public List<WireAxis> Axes { get; set; } = new();
        public List<WireIo> DigitalInputs { get; set; } = new();
        public List<WireIo> DigitalOutputs { get; set; } = new();
    }

    internal sealed class WireAxis
    {
        public int AxisIndex { get; set; }
        public double PositionMm { get; set; }
        public double TargetMm { get; set; }
        public double MinMm { get; set; }
        public double MaxMm { get; set; }
        public double VelocityMmPerSec { get; set; }
        public bool IsServoOn { get; set; }
        public bool IsMoving { get; set; }
        public bool IsHomed { get; set; }
        public int AlarmCode { get; set; }
        public bool HomeSensor { get; set; }
        public bool NegLimitSensor { get; set; }
        public bool PosLimitSensor { get; set; }
    }

    internal sealed class WireIo
    {
        public int Channel { get; set; }
        public bool Value { get; set; }
    }
}
