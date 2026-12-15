namespace MachineSimulation.Core;

public static class AxisKinematics
{
    public static AxisState Create(int index, string name, double minMm, double maxMm, double defaultSpeed = 100.0)
    {
        return new AxisState
        {
            AxisIndex = index,
            Name = name,
            MinMm = minMm,
            MaxMm = maxMm,
            DefaultSpeedMmPerSec = defaultSpeed,
            PositionMm = 0,
            TargetMm = 0,
            IsServoOn = false,
            IsMoving = false,
            IsHomed = false
        };
    }

    public static MotionResponse CommandMoveAbs(AxisState axis, double targetMm, double speedMmPerSec, bool eStopActive)
    {
        if (eStopActive) return MotionResponse.Fail(101, "E-Stop is active.");
        if (axis.AlarmCode != 0) return MotionResponse.Fail(102, $"Axis {axis.AxisIndex} has alarm {axis.AlarmCode}.");
        if (!axis.IsServoOn) return MotionResponse.Fail(103, $"Axis {axis.AxisIndex} servo is OFF.");

        double clamped = Math.Clamp(targetMm, axis.MinMm, axis.MaxMm);
        double speed = speedMmPerSec > 0 ? speedMmPerSec : axis.DefaultSpeedMmPerSec;
        axis.TargetMm = clamped;
        axis.VelocityMmPerSec = speed;
        axis.IsMoving = Math.Abs(axis.TargetMm - axis.PositionMm) > 0.001;
        return MotionResponse.Ok($"Axis {axis.AxisIndex} moving to {clamped:F1}mm @ {speed:F1}mm/s");
    }

    public static MotionResponse CommandMoveRel(AxisState axis, double deltaMm, double speedMmPerSec, bool eStopActive)
    {
        return CommandMoveAbs(axis, axis.PositionMm + deltaMm, speedMmPerSec, eStopActive);
    }

    public static MotionResponse CommandHome(AxisState axis, double speedMmPerSec, bool eStopActive)
    {
        if (eStopActive) return MotionResponse.Fail(101, "E-Stop is active.");
        if (!axis.IsServoOn) return MotionResponse.Fail(103, $"Axis {axis.AxisIndex} servo is OFF.");
        axis.IsHomed = false;
        double speed = speedMmPerSec > 0 ? speedMmPerSec : axis.DefaultSpeedMmPerSec;
        axis.TargetMm = 0.0;
        axis.VelocityMmPerSec = speed;
        axis.IsMoving = Math.Abs(axis.PositionMm) > 0.001;
        if (!axis.IsMoving)
        {
            axis.PositionMm = 0.0;
            axis.IsHomed = true;
        }
        return MotionResponse.Ok($"Axis {axis.AxisIndex} homing...");
    }

    public static void Step(AxisState axis, double dtSeconds, bool eStopActive)
    {
        if (eStopActive || !axis.IsServoOn || axis.AlarmCode != 0)
        {
            axis.IsMoving = false;
            UpdateSensors(axis);
            return;
        }

        if (axis.IsMoving)
        {
            double diff = axis.TargetMm - axis.PositionMm;
            double maxStep = Math.Max(1.0, axis.VelocityMmPerSec) * dtSeconds;
            if (Math.Abs(diff) <= maxStep)
            {
                axis.PositionMm = axis.TargetMm;
                axis.IsMoving = false;
                if (Math.Abs(axis.PositionMm) < 0.01)
                {
                    axis.IsHomed = true;
                }
            }
            else
            {
                axis.PositionMm += Math.Sign(diff) * maxStep;
            }
        }

        UpdateSensors(axis);
    }

    public static void UpdateSensors(AxisState axis)
    {
        axis.HomeSensor = axis.PositionMm <= 1.0 && axis.PositionMm >= -1.0;
        axis.NegLimitSensor = axis.PositionMm <= axis.MinMm + 0.5;
        axis.PosLimitSensor = axis.PositionMm >= axis.MaxMm - 0.5;
    }

    public static void StepCylinder(CylinderState cyl, double dtSeconds, double strokeTimeSec = 0.45)
    {
        double rate = 1.0 / Math.Max(0.1, strokeTimeSec);
        if (cyl.CommandExtend)
        {
            cyl.PositionNormalized = Math.Min(1.0, cyl.PositionNormalized + rate * dtSeconds);
        }
        else
        {
            cyl.PositionNormalized = Math.Max(0.0, cyl.PositionNormalized - rate * dtSeconds);
        }
    }
}
