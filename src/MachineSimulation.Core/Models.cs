namespace MachineSimulation.Core;

public enum MachineType
{
    VitmeSingleAxis = 0,
    PickAndPlace = 1,
    ConveyorSorter = 2,
    MoldingInspection = 3,
    MoldingAutoLine = 4
}

public sealed class AxisState
{
    public int AxisIndex { get; set; }
    public string Name { get; set; } = string.Empty;
    public double PositionMm { get; set; }
    public double TargetMm { get; set; }
    public double MinMm { get; set; }
    public double MaxMm { get; set; } = 300.0;
    public double VelocityMmPerSec { get; set; }
    public double DefaultSpeedMmPerSec { get; set; } = 100.0;
    public bool IsServoOn { get; set; }
    public bool IsMoving { get; set; }
    public bool IsHomed { get; set; }
    public int AlarmCode { get; set; }
    public bool HomeSensor { get; set; }
    public bool NegLimitSensor { get; set; }
    public bool PosLimitSensor { get; set; }
}

public sealed class CylinderState
{
    public int Index { get; set; }
    public string Name { get; set; } = string.Empty;
    /// <summary>0.0 = fully retracted, 1.0 = fully extended.</summary>
    public double PositionNormalized { get; set; }
    public bool CommandExtend { get; set; }
    public bool RetractedSensor => PositionNormalized <= 0.05;
    public bool ExtendedSensor => PositionNormalized >= 0.95;
}

public sealed class IoChannelInfo
{
    public int Channel { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Value { get; set; }
}

public sealed class MachineSnapshot
{
    public MachineType ActiveMachine { get; set; }
    public string MachineTitle { get; set; } = string.Empty;
    public bool EStopActive { get; set; }
    public int GoodCount { get; set; }
    public int NgCount { get; set; }
    public string StatusMessage { get; set; } = "Ready";
    public List<AxisState> Axes { get; set; } = new();
    public List<CylinderState> Cylinders { get; set; } = new();
    public List<IoChannelInfo> DigitalInputs { get; set; } = new();
    public List<IoChannelInfo> DigitalOutputs { get; set; } = new();
}
