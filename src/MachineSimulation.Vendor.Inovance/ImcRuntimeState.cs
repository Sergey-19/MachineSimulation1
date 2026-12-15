using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using MachineSimulation.ControlLibrary;

namespace Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi
{
#if HANDLETYPE_UINT64
    using HANDLETYPE = UInt64;
#else
    using HANDLETYPE = UInt32;
#endif

    /// <summary>
    /// Cấu hình bổ sung cho môi trường mô phỏng khi dùng Inovance ImcApi
    /// (không tồn tại trên card thật; dùng tùy chọn để chọn tab máy hoặc chỉnh hệ số xung/mm).
    /// </summary>
    public static class ImcSimConfig
    {
        internal static string PipeName = "MachineSimulationPipe";

        public static uint SelectMachine(HANDLETYPE cardHandle, SimulatedMachine machine)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var session)) return ImcRuntime.ERR_INVALID_HANDLE;
            return session.Controller.Select_Machine(machine) ? ImcApi.EXE_SUCCESS : ImcRuntime.MapControllerError(session.Controller);
        }

        public static uint ResetMachine(HANDLETYPE cardHandle)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var session)) return ImcRuntime.ERR_INVALID_HANDLE;
            return session.Controller.Reset_Machine() ? ImcApi.EXE_SUCCESS : ImcRuntime.MapControllerError(session.Controller);
        }

        public static uint SetPulsesPerMm(HANDLETYPE cardHandle, short axNo, double pulsesPerMm)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var session)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pulsesPerMm <= 0) return ImcRuntime.ERR_INVALID_PARAM;
            session.GetAxisState(axNo).Equiv = pulsesPerMm;
            return ImcApi.EXE_SUCCESS;
        }
    }

    internal sealed class ImcAxisConfigState
    {
        public short Active { get; set; } = 1;
        public double Equiv { get; set; } = 1.0; // default 1 user unit = 1 mm
        public double Vel { get; set; } = 100.0;
        public double Acc { get; set; } = 500.0;
        public double Dec { get; set; } = 500.0;
        public short VelType { get; set; }
        public double VelRatio { get; set; } = 0.5;
        public double PosOffsetMm { get; set; }
        public short CtrlMode { get; set; } = (short)ImcApi.CSP_OP_MODE;
        public double JogTgtVel { get; set; }
        public double PtpTgtPosUnits { get; set; }
        public ImcApi.TMtPara MaxMtPara { get; set; } = new() { maxVel = 1000, maxAcc = 5000, maxDec = 5000, stopDec = 5000, eStopDec = 10000 };
        public ImcApi.TAxAttriPara AttriPara { get; set; } = new() { arrivalBand = 10, arrivalTime = 5, errorLmt = 10000, softPosLimitPos = int.MaxValue, softNegLimitPos = int.MinValue };
        public ImcApi.TAxCheckEn CheckEn { get; set; } = new() { alarmEn = 1, hwLmtEn = 1 };
        public ImcApi.TGearParam GearParam { get; set; }
    }

    internal sealed class ImcCrdGroupState
    {
        public short[] MaskAxes { get; set; } = Array.Empty<short>();
        public double TrajVel { get; set; } = 120.0;
        public double TrajAcc { get; set; } = 500.0;
        public double TrajDec { get; set; } = 500.0;
        public double Ratio { get; set; } = 1.0;
        public short IncMode { get; set; }
        public short ZeroFlag { get; set; }
        public short FolVelMode { get; set; }
        public double UStartVel { get; set; }
        public double UEndVel { get; set; }
        public ImcApi.TCrdAdvParam AdvParam { get; set; }
        public int SmoothLevel { get; set; }
        public double SmoothTol { get; set; }
        public List<Action> PendingOps { get; } = new();
    }

    internal sealed class CardSession : IDisposable
    {
        public HANDLETYPE Handle { get; }
        public int CardNo { get; }
        public MachineController Controller { get; }
        public ConcurrentDictionary<int, ImcAxisConfigState> Axes { get; } = new();
        public ConcurrentDictionary<int, ImcCrdGroupState> CrdGroups { get; } = new();
        public ConcurrentDictionary<int, byte[]> UserData { get; } = new();
        public short EmgStopMode { get; set; }
        public short EmgFilter { get; set; }
        public short EmgTrigLevelInv { get; set; }
        public short EmgDoResetFlag { get; set; }
        public short LocalDiInverse { get; set; }
        public short LocalDoInverse { get; set; }
        public bool EcatLogEnabled { get; set; }

        public CardSession(HANDLETYPE handle, int cardNo, MachineController controller)
        {
            Handle = handle;
            CardNo = cardNo;
            Controller = controller;
        }

        public ImcAxisConfigState GetAxisState(int axNo) =>
            Axes.GetOrAdd(axNo, _ => new ImcAxisConfigState());

        public ImcCrdGroupState GetCrdGroup(int crdNo) =>
            CrdGroups.GetOrAdd(crdNo, _ => new ImcCrdGroupState());

        public double UnitsToMm(int axNo, double units)
        {
            double eq = Math.Max(1e-9, GetAxisState(axNo).Equiv);
            return units / eq;
        }

        public double MmToUnits(int axNo, double mm)
        {
            double eq = GetAxisState(axNo).Equiv;
            return mm * eq;
        }

        /// <summary>
        /// Quy đổi tốc độ của Inovance về mm/s:
        /// Nếu Equiv == 1.0 (mặc định user-unit = mm) coi vel là mm/s;
        /// Nếu Equiv &gt; 1.0 (pulse/mm) coi vel theo pulse/ms -> (vel * 1000 / equiv) mm/s.
        /// </summary>
        public double VelToMmPerSec(int axNo, double vel)
        {
            double eq = GetAxisState(axNo).Equiv;
            double absVel = Math.Abs(vel);
            if (absVel <= 0) return 100.0;
            return eq <= 1.0 + 1e-6 ? absVel : (absVel * 1000.0 / eq);
        }

        public void Dispose() => Controller.Dispose();
    }

    internal static class ImcRuntime
    {
        public const uint ERR_NONE = 0x00000000;
        public const uint ERR_INVALID_HANDLE = 0x80000001;
        public const uint ERR_NOT_CONNECTED = 0x80000002;
        public const uint ERR_INVALID_PARAM = 0x80000003;
        public const uint ERR_AXIS_ALARM_OR_ESTOP = 0x80000004;
        public const uint ERR_SERVO_OFF = 0x80000005;
        public const uint ERR_OUT_OF_RANGE = 0x80000006;

        private static readonly ConcurrentDictionary<HANDLETYPE, CardSession> SessionsByHandle = new();
        private static readonly ConcurrentDictionary<int, HANDLETYPE> HandleByCardNo = new();
        private static readonly object StandbyLock = new();
        private static MachineController? _standbyController;
        private static string? _standbyPipeName;
        private static long _nextHandleId = 100;

        public static int ProbeCardsCount()
        {
            foreach (var session in SessionsByHandle.Values)
            {
                if (session.Controller.IsConnected) return 1;
            }

            lock (StandbyLock)
            {
                if (_standbyController is not null &&
                    _standbyPipeName == ImcSimConfig.PipeName &&
                    _standbyController.IsConnected)
                {
                    return 1;
                }

                _standbyController?.Dispose();
                _standbyController = null;
                _standbyPipeName = null;

                var probe = new MachineController(ImcSimConfig.PipeName);
                if (probe.Connect(400))
                {
                    _standbyController = probe;
                    _standbyPipeName = ImcSimConfig.PipeName;
                    return 1;
                }

                probe.Dispose();
                return 0;
            }
        }

        public static uint OpenCard(int cardNo, ref HANDLETYPE pCardHandle)
        {
            if (cardNo < 0 || cardNo >= ImcApi.MAX_CARD_NUM) return ERR_INVALID_PARAM;

            if (HandleByCardNo.TryGetValue(cardNo, out var existingHandle) &&
                SessionsByHandle.TryGetValue(existingHandle, out var existingSession) &&
                existingSession.Controller.IsConnected)
            {
                pCardHandle = existingHandle;
                return ERR_NONE;
            }

            MachineController? ctrl = null;
            lock (StandbyLock)
            {
                if (_standbyController is not null &&
                    _standbyPipeName == ImcSimConfig.PipeName &&
                    _standbyController.IsConnected)
                {
                    ctrl = _standbyController;
                    _standbyController = null;
                    _standbyPipeName = null;
                }
            }

            if (ctrl is null)
            {
                ctrl = new MachineController(ImcSimConfig.PipeName);
                if (!ctrl.Connect(3000))
                {
                    ctrl.Dispose();
                    return ERR_NOT_CONNECTED;
                }
            }

            HANDLETYPE handle = (HANDLETYPE)Interlocked.Increment(ref _nextHandleId);
            var session = new CardSession(handle, cardNo, ctrl);
            SessionsByHandle[handle] = session;
            HandleByCardNo[cardNo] = handle;
            pCardHandle = handle;
            return ERR_NONE;
        }

        public static uint CloseCard(HANDLETYPE handle, bool disconnectPipe)
        {
            if (!SessionsByHandle.TryRemove(handle, out var session)) return ERR_INVALID_HANDLE;
            HandleByCardNo.TryRemove(session.CardNo, out _);
            if (disconnectPipe) session.Dispose();
            return ERR_NONE;
        }

        public static uint CloseCardByNo(short cardNo)
        {
            if (!HandleByCardNo.TryGetValue(cardNo, out var handle)) return ERR_INVALID_HANDLE;
            return CloseCard(handle, disconnectPipe: true);
        }

        public static bool TryGetSession(HANDLETYPE handle, out CardSession session) =>
            SessionsByHandle.TryGetValue(handle, out session!);

        public static uint MapControllerError(MachineController ctrl) =>
            ctrl.LastErrorCode switch
            {
                0 => ERR_NONE,
                100 => ERR_OUT_OF_RANGE,
                101 or 102 => ERR_AXIS_ALARM_OR_ESTOP,
                103 => ERR_SERVO_OFF,
                201 or 202 => ERR_OUT_OF_RANGE,
                -1 or -2 or -3 or -5 => ERR_NOT_CONNECTED,
                _ => ERR_INVALID_PARAM
            };
    }
}
