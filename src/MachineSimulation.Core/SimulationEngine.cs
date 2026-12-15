namespace MachineSimulation.Core;

public sealed class SimulationEngine
{
    private readonly object _sync = new();
    private readonly Dictionary<MachineType, IMachineScenario> _scenarios;
    private IMachineScenario _active;
    private bool _eStopActive;

    public event Action<string>? ApiLogged;

    public SimulationEngine()
    {
        _scenarios = new Dictionary<MachineType, IMachineScenario>
        {
            [MachineType.VitmeSingleAxis] = new VitmeSingleAxisScenario(),
            [MachineType.PickAndPlace] = new PickAndPlaceScenario(),
            [MachineType.ConveyorSorter] = new ConveyorSorterScenario(),
            [MachineType.MoldingInspection] = new MoldingInspectionScenario(),
            [MachineType.MoldingAutoLine] = new MoldingAutoLineScenario()
        };
        _active = _scenarios[MachineType.VitmeSingleAxis];
    }

    public IMachineScenario ActiveScenario
    {
        get { lock (_sync) return _active; }
    }

    public bool EStopActive
    {
        get { lock (_sync) return _eStopActive; }
    }

    public void SelectMachine(MachineType type)
    {
        lock (_sync)
        {
            if (_scenarios.TryGetValue(type, out var scenario))
            {
                _active = scenario;
            }
        }
    }

    public void ResetActiveMachine()
    {
        lock (_sync)
        {
            _eStopActive = false;
            _active.Reset();
        }
    }

    public void ToggleEStop(bool active)
    {
        lock (_sync)
        {
            _eStopActive = active;
            if (active)
            {
                foreach (var ax in _active.Axes)
                {
                    ax.IsMoving = false;
                    ax.IsServoOn = false;
                }
                _active.StatusMessage = "E-STOP ACTIVE! Nhả E-Stop và Reset/Servo On lại.";
            }
            else
            {
                _active.StatusMessage = "E-Stop đã được nhả.";
            }
        }
    }

    public void SetDigitalInputManual(int channel, bool value)
    {
        lock (_sync)
        {
            _active.SetDigitalInputManual(channel, value);
        }
    }

    public void TriggerCustomAction(string actionName)
    {
        lock (_sync)
        {
            _active.TriggerCustomAction(actionName);
        }
    }

    public void Step(double dtSeconds)
    {
        lock (_sync)
        {
            _active.Step(dtSeconds, _eStopActive);
        }
    }

    public MachineSnapshot GetSnapshot()
    {
        lock (_sync)
        {
            return new MachineSnapshot
            {
                ActiveMachine = _active.Type,
                MachineTitle = _active.Title,
                EStopActive = _eStopActive,
                GoodCount = _active.GoodCount,
                NgCount = _active.NgCount,
                StatusMessage = _active.StatusMessage,
                Axes = _active.Axes.Select(a => new AxisState
                {
                    AxisIndex = a.AxisIndex,
                    Name = a.Name,
                    PositionMm = a.PositionMm,
                    TargetMm = a.TargetMm,
                    MinMm = a.MinMm,
                    MaxMm = a.MaxMm,
                    VelocityMmPerSec = a.VelocityMmPerSec,
                    DefaultSpeedMmPerSec = a.DefaultSpeedMmPerSec,
                    IsServoOn = a.IsServoOn,
                    IsMoving = a.IsMoving,
                    IsHomed = a.IsHomed,
                    AlarmCode = a.AlarmCode,
                    HomeSensor = a.HomeSensor,
                    NegLimitSensor = a.NegLimitSensor,
                    PosLimitSensor = a.PosLimitSensor
                }).ToList(),
                Cylinders = _active.Cylinders.Select(c => new CylinderState
                {
                    Index = c.Index,
                    Name = c.Name,
                    PositionNormalized = c.PositionNormalized,
                    CommandExtend = c.CommandExtend
                }).ToList(),
                DigitalInputs = _active.DigitalInputs.Select(d => new IoChannelInfo
                {
                    Channel = d.Channel,
                    Name = d.Name,
                    Description = d.Description,
                    Value = d.Value
                }).ToList(),
                DigitalOutputs = _active.DigitalOutputs.Select(d => new IoChannelInfo
                {
                    Channel = d.Channel,
                    Name = d.Name,
                    Description = d.Description,
                    Value = d.Value
                }).ToList()
            };
        }
    }

    public MotionResponse ProcessRequest(MotionRequest req)
    {
        MotionResponse res;
        string? logLine = null;

        lock (_sync)
        {
            switch (req.Command)
            {
                case MotionCommand.Ping:
                    res = MotionResponse.Ok("Connected to MachineSimulation");
                    break;

                case MotionCommand.GetSnapshot:
                    res = MotionResponse.Ok();
                    res.Snapshot = GetSnapshot();
                    return res;

                case MotionCommand.SelectMachine:
                    if (Enum.IsDefined(typeof(MachineType), req.MachineIndex))
                    {
                        _active = _scenarios[(MachineType)req.MachineIndex];
                        res = MotionResponse.Ok($"Selected {_active.Title}");
                        logLine = $"SelectMachine({req.MachineIndex})";
                    }
                    else
                    {
                        res = MotionResponse.Fail(400, $"Invalid machine index {req.MachineIndex}");
                    }
                    break;

                case MotionCommand.ResetMachine:
                    _eStopActive = false;
                    _active.Reset();
                    res = MotionResponse.Ok("Machine reset");
                    logLine = "ResetMachine()";
                    break;

                case MotionCommand.ServoOn:
                    res = WithAxis(req.Axis, ax =>
                    {
                        if (_eStopActive) return MotionResponse.Fail(101, "E-Stop is active.");
                        ax.IsServoOn = true;
                        return MotionResponse.Ok($"Axis {ax.AxisIndex} Servo ON");
                    });
                    logLine = $"Servo_On({req.Axis})";
                    break;

                case MotionCommand.ServoOff:
                    res = WithAxis(req.Axis, ax =>
                    {
                        ax.IsServoOn = false;
                        ax.IsMoving = false;
                        return MotionResponse.Ok($"Axis {ax.AxisIndex} Servo OFF");
                    });
                    logLine = $"Servo_Off({req.Axis})";
                    break;

                case MotionCommand.Home:
                    res = WithAxis(req.Axis, ax => AxisKinematics.CommandHome(ax, req.Value1, _eStopActive));
                    logLine = $"Home({req.Axis})";
                    break;

                case MotionCommand.MoveAbs:
                    res = WithAxis(req.Axis, ax => AxisKinematics.CommandMoveAbs(ax, req.Value1, req.Value2, _eStopActive));
                    logLine = $"Move_Abs({req.Axis}, {req.Value1:F1}, {req.Value2:F1})";
                    break;

                case MotionCommand.MoveRel:
                    res = WithAxis(req.Axis, ax => AxisKinematics.CommandMoveRel(ax, req.Value1, req.Value2, _eStopActive));
                    logLine = $"Move_Rel({req.Axis}, {req.Value1:F1}, {req.Value2:F1})";
                    break;

                case MotionCommand.MoveJogPlus:
                    res = WithAxis(req.Axis, ax => AxisKinematics.CommandMoveRel(ax, Math.Abs(req.Value1), req.Value2, _eStopActive));
                    logLine = $"Move_Jog_Plus({req.Axis}, {Math.Abs(req.Value1):F1})";
                    break;

                case MotionCommand.MoveJogMinus:
                    res = WithAxis(req.Axis, ax => AxisKinematics.CommandMoveRel(ax, -Math.Abs(req.Value1), req.Value2, _eStopActive));
                    logLine = $"Move_Jog_Minus({req.Axis}, {Math.Abs(req.Value1):F1})";
                    break;

                case MotionCommand.Stop:
                    res = WithAxis(req.Axis, ax =>
                    {
                        ax.IsMoving = false;
                        ax.TargetMm = ax.PositionMm;
                        return MotionResponse.Ok($"Axis {ax.AxisIndex} stopped");
                    });
                    logLine = $"Stop({req.Axis})";
                    break;

                case MotionCommand.EStop:
                    ToggleEStop(true);
                    res = MotionResponse.Ok("E-Stop activated");
                    logLine = "EStop()";
                    break;

                case MotionCommand.ClearAlarm:
                    res = WithAxis(req.Axis, ax =>
                    {
                        ax.AlarmCode = 0;
                        return MotionResponse.Ok($"Axis {ax.AxisIndex} alarm cleared");
                    });
                    logLine = $"Clear_Alarm({req.Axis})";
                    break;

                case MotionCommand.GetPos:
                    res = WithAxis(req.Axis, ax => MotionResponse.Ok("OK", numericValue: ax.PositionMm));
                    break;

                case MotionCommand.IsMoving:
                    res = WithAxis(req.Axis, ax => MotionResponse.Ok("OK", boolValue: ax.IsMoving));
                    break;

                case MotionCommand.IsHomed:
                    res = WithAxis(req.Axis, ax => MotionResponse.Ok("OK", boolValue: ax.IsHomed));
                    break;

                case MotionCommand.GetAlarm:
                    res = WithAxis(req.Axis, ax => MotionResponse.Ok("OK", numericValue: ax.AlarmCode));
                    break;

                case MotionCommand.ReadDI:
                    if (req.Channel >= 0 && req.Channel < _active.DigitalInputs.Count)
                    {
                        res = MotionResponse.Ok("OK", boolValue: _active.DigitalInputs[req.Channel].Value);
                    }
                    else
                    {
                        res = MotionResponse.Fail(201, $"DI channel {req.Channel} out of range.");
                    }
                    break;

                case MotionCommand.ReadDO:
                    if (req.Channel >= 0 && req.Channel < _active.DigitalOutputs.Count)
                    {
                        res = MotionResponse.Ok("OK", boolValue: _active.DigitalOutputs[req.Channel].Value);
                    }
                    else
                    {
                        res = MotionResponse.Fail(202, $"DO channel {req.Channel} out of range.");
                    }
                    break;

                case MotionCommand.WriteDO:
                    if (req.Channel >= 0 && req.Channel < _active.DigitalOutputs.Count)
                    {
                        _active.DigitalOutputs[req.Channel].Value = req.BitValue;
                        res = MotionResponse.Ok($"DO {req.Channel} = {req.BitValue}");
                        logLine = $"Write_DO({req.Channel}, {req.BitValue})";
                    }
                    else
                    {
                        res = MotionResponse.Fail(202, $"DO channel {req.Channel} out of range.");
                    }
                    break;

                default:
                    res = MotionResponse.Fail(404, "Unknown command");
                    break;
            }
        }

        if (logLine != null)
        {
            ApiLogged?.Invoke($"{DateTime.Now:HH:mm:ss.fff}  {logLine} -> {(res.Success ? "OK" : $"ERR({res.ErrorCode}): {res.Message}")}");
        }

        return res;
    }

    private MotionResponse WithAxis(int axisIndex, Func<AxisState, MotionResponse> action)
    {
        if (axisIndex < 0 || axisIndex >= _active.Axes.Count)
        {
            return MotionResponse.Fail(100, $"Axis {axisIndex} does not exist on active machine.");
        }
        return action(_active.Axes[axisIndex]);
    }
}
