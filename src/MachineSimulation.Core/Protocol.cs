namespace MachineSimulation.Core;

public static class IpcConstants
{
    public const string PipeName = "MachineSimulationPipe";
}

public enum MotionCommand
{
    Ping,
    GetSnapshot,
    SelectMachine,
    ResetMachine,
    ServoOn,
    ServoOff,
    Home,
    MoveAbs,
    MoveRel,
    MoveJogPlus,
    MoveJogMinus,
    Stop,
    EStop,
    ClearAlarm,
    GetPos,
    IsMoving,
    IsHomed,
    GetAlarm,
    ReadDI,
    ReadDO,
    WriteDO
}

public sealed class MotionRequest
{
    public MotionCommand Command { get; set; }
    public int Axis { get; set; }
    public double Value1 { get; set; }
    public double Value2 { get; set; }
    public int Channel { get; set; }
    public bool BitValue { get; set; }
    public int MachineIndex { get; set; }
}

public sealed class MotionResponse
{
    public bool Success { get; set; }
    public int ErrorCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public double NumericValue { get; set; }
    public bool BoolValue { get; set; }
    public MachineSnapshot? Snapshot { get; set; }

    public static MotionResponse Ok(string message = "OK", double numericValue = 0, bool boolValue = false) =>
        new() { Success = true, ErrorCode = 0, Message = message, NumericValue = numericValue, BoolValue = boolValue };

    public static MotionResponse Fail(int errorCode, string message) =>
        new() { Success = false, ErrorCode = errorCode, Message = message };
}
