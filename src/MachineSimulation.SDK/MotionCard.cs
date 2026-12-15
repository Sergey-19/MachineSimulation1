using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using MachineSimulation.Core;

namespace MachineSimulation.SDK;

/// <summary>
/// Motion Card &amp; Digital I/O API client for C# PC-Control trainees.
/// Connects to the running MachineSimulation desktop application over a local Named Pipe.
/// </summary>
public sealed class MotionCard : IDisposable
{
    private readonly object _sync = new();
    private NamedPipeClientStream? _pipe;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    public bool IsConnected => _pipe is { IsConnected: true };

    public int LastErrorCode { get; private set; }
    public string LastErrorMessage { get; private set; } = string.Empty;

    public bool Connect(int timeoutMs = 3000)
    {
        lock (_sync)
        {
            DisconnectInternal();
            try
            {
                var pipe = new NamedPipeClientStream(".", IpcConstants.PipeName, PipeDirection.InOut, PipeOptions.None);
                pipe.Connect(timeoutMs);
                _pipe = pipe;
                var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
                _reader = new StreamReader(pipe, utf8NoBom, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
                _writer = new StreamWriter(pipe, utf8NoBom, leaveOpen: true) { AutoFlush = true };

                var ping = SendInternal(new MotionRequest { Command = MotionCommand.Ping });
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

    // ---- Machine / System ----

    public bool Select_Machine(MachineType machine) =>
        SendBool(new MotionRequest { Command = MotionCommand.SelectMachine, MachineIndex = (int)machine });

    public bool Reset_Machine() =>
        SendBool(new MotionRequest { Command = MotionCommand.ResetMachine });

    public bool EStop() =>
        SendBool(new MotionRequest { Command = MotionCommand.EStop });

    // ---- Servo & Homing ----

    public bool Servo_On(int axis = 0) =>
        SendBool(new MotionRequest { Command = MotionCommand.ServoOn, Axis = axis });

    public bool Servo_Off(int axis = 0) =>
        SendBool(new MotionRequest { Command = MotionCommand.ServoOff, Axis = axis });

    public bool Home(int axis = 0, double speedMmPerSec = 80.0) =>
        SendBool(new MotionRequest { Command = MotionCommand.Home, Axis = axis, Value1 = speedMmPerSec });

    public bool Clear_Alarm(int axis = 0) =>
        SendBool(new MotionRequest { Command = MotionCommand.ClearAlarm, Axis = axis });

    // ---- Motion Commands (Single-axis shorthand + Multi-axis overloads) ----

    public bool Move_Jog_Plus(double distanceMm, double speedMmPerSec = 100.0) =>
        Move_Jog_Plus(0, distanceMm, speedMmPerSec);

    public bool Move_Jog_Plus(int axis, double distanceMm, double speedMmPerSec = 100.0) =>
        SendBool(new MotionRequest
        {
            Command = MotionCommand.MoveJogPlus,
            Axis = axis,
            Value1 = distanceMm,
            Value2 = speedMmPerSec
        });

    public bool Move_Jog_Minus(double distanceMm, double speedMmPerSec = 100.0) =>
        Move_Jog_Minus(0, distanceMm, speedMmPerSec);

    public bool Move_Jog_Minus(int axis, double distanceMm, double speedMmPerSec = 100.0) =>
        SendBool(new MotionRequest
        {
            Command = MotionCommand.MoveJogMinus,
            Axis = axis,
            Value1 = distanceMm,
            Value2 = speedMmPerSec
        });

    public bool Move_Abs(double targetMm, double speedMmPerSec = 100.0) =>
        Move_Abs(0, targetMm, speedMmPerSec);

    public bool Move_Abs(int axis, double targetMm, double speedMmPerSec = 100.0) =>
        SendBool(new MotionRequest
        {
            Command = MotionCommand.MoveAbs,
            Axis = axis,
            Value1 = targetMm,
            Value2 = speedMmPerSec
        });

    public bool Move_Rel(double distanceMm, double speedMmPerSec = 100.0) =>
        Move_Rel(0, distanceMm, speedMmPerSec);

    public bool Move_Rel(int axis, double distanceMm, double speedMmPerSec = 100.0) =>
        SendBool(new MotionRequest
        {
            Command = MotionCommand.MoveRel,
            Axis = axis,
            Value1 = distanceMm,
            Value2 = speedMmPerSec
        });

    public bool Stop(int axis = 0) =>
        SendBool(new MotionRequest { Command = MotionCommand.Stop, Axis = axis });

    // ---- Motion Status ----

    public double Get_Pos(int axis = 0)
    {
        var res = SendInternal(new MotionRequest { Command = MotionCommand.GetPos, Axis = axis });
        return res.Success ? res.NumericValue : double.NaN;
    }

    public bool Is_Moving(int axis = 0)
    {
        var res = SendInternal(new MotionRequest { Command = MotionCommand.IsMoving, Axis = axis });
        return res.Success && res.BoolValue;
    }

    public bool Is_Homed(int axis = 0)
    {
        var res = SendInternal(new MotionRequest { Command = MotionCommand.IsHomed, Axis = axis });
        return res.Success && res.BoolValue;
    }

    public int Get_Alarm(int axis = 0)
    {
        var res = SendInternal(new MotionRequest { Command = MotionCommand.GetAlarm, Axis = axis });
        return res.Success ? (int)res.NumericValue : -1;
    }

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

    // ---- Digital I/O (Sensors & Cylinders / Valves) ----

    public bool Read_DI(int channel)
    {
        var res = SendInternal(new MotionRequest { Command = MotionCommand.ReadDI, Channel = channel });
        return res.Success && res.BoolValue;
    }

    public bool Read_DO(int channel)
    {
        var res = SendInternal(new MotionRequest { Command = MotionCommand.ReadDO, Channel = channel });
        return res.Success && res.BoolValue;
    }

    public bool Write_DO(int channel, bool value) =>
        SendBool(new MotionRequest { Command = MotionCommand.WriteDO, Channel = channel, BitValue = value });

    // ---- Transport ----

    private bool SendBool(MotionRequest req)
    {
        var res = SendInternal(req);
        return res.Success;
    }

    private MotionResponse SendInternal(MotionRequest req)
    {
        lock (_sync)
        {
            if (_pipe is null || !_pipe.IsConnected || _writer is null || _reader is null)
            {
                LastErrorCode = -2;
                LastErrorMessage = "Not connected to MachineSimulation.";
                return MotionResponse.Fail(-2, LastErrorMessage);
            }

            try
            {
                string json = JsonSerializer.Serialize(req);
                _writer.WriteLine(json);
                string? line = _reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    LastErrorCode = -3;
                    LastErrorMessage = "Empty response from simulator.";
                    return MotionResponse.Fail(-3, LastErrorMessage);
                }

                var res = JsonSerializer.Deserialize<MotionResponse>(line) ?? MotionResponse.Fail(-4, "Invalid JSON.");
                LastErrorCode = res.ErrorCode;
                LastErrorMessage = res.Message;
                return res;
            }
            catch (Exception ex)
            {
                LastErrorCode = -5;
                LastErrorMessage = ex.Message;
                return MotionResponse.Fail(-5, ex.Message);
            }
        }
    }

    public void Dispose()
    {
        Disconnect();
    }
}
