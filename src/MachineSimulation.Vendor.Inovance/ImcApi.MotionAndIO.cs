using System;

namespace Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi
{
#if HANDLETYPE_UINT64
    using HANDLETYPE = UInt64;
#else
    using HANDLETYPE = UInt32;
#endif

    public partial class ImcApi
    {
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~              轴参数设置接口                         ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_SetAxActive(HANDLETYPE cardHandle, Int16 axNo, Int16 active)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetAxisState(axNo).Active = active;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxActive(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pActive)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pActive = s.GetAxisState(axNo).Active;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxMaxMtPara(HANDLETYPE cardHandle, Int16 axNo, ref TMtPara pMtPara)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetAxisState(axNo).MaxMtPara = pMtPara;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxMaxMtPara(HANDLETYPE cardHandle, Int16 axNo, ref TMtPara pMtPara)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pMtPara = s.GetAxisState(axNo).MaxMtPara;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxEquiv(HANDLETYPE cardHandle, Int16 axNo, double[] pAxEquArray, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pAxEquArray is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(count, pAxEquArray.Length);
            for (int i = 0; i < n; i++)
            {
                if (pAxEquArray[i] <= 0) return ImcRuntime.ERR_INVALID_PARAM;
                s.GetAxisState(axNo + i).Equiv = pAxEquArray[i];
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxEquiv(HANDLETYPE cardHandle, Int16 axNo, double[] pAxEquArray, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pAxEquArray is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(count, pAxEquArray.Length);
            for (int i = 0; i < n; i++) pAxEquArray[i] = s.GetAxisState(axNo + i).Equiv;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxBondCfg(HANDLETYPE cardHandle, Int16 axNo, Int16 axType, Int16 outputChn, Int16 loaclEncSrc) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxBondCfg(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pAxType, ref Int16 pOutputChn, ref Int16 pLoaclEncSrc)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pAxType = 0; pOutputChn = axNo; pLoaclEncSrc = axNo;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ResetAxBondCfg(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetAxAttriPara(HANDLETYPE cardHandle, Int16 axNo, ref TAxAttriPara pAxAttriPara)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetAxisState(axNo).AttriPara = pAxAttriPara;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxAttriPara(HANDLETYPE cardHandle, Int16 axNo, ref TAxAttriPara pAxAttriPara)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pAxAttriPara = s.GetAxisState(axNo).AttriPara;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxSoftLimit(HANDLETYPE cardHandle, Int16 axNo, Int32 softPosLimitPos, Int32 softNegLimitPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var p = s.GetAxisState(axNo).AttriPara;
            p.softPosLimitPos = softPosLimitPos;
            p.softNegLimitPos = softNegLimitPos;
            s.GetAxisState(axNo).AttriPara = p;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxSoftLimit(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pSoftPosLimitPos, ref Int32 pSoftNegLimitPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var p = s.GetAxisState(axNo).AttriPara;
            pSoftPosLimitPos = p.softPosLimitPos;
            pSoftNegLimitPos = p.softNegLimitPos;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxArrivalBand(HANDLETYPE cardHandle, Int16 axNo, Int16 arrivalBand, Int16 arrivalTime)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var p = s.GetAxisState(axNo).AttriPara;
            p.arrivalBand = arrivalBand;
            p.arrivalTime = arrivalTime;
            s.GetAxisState(axNo).AttriPara = p;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxArrivalBand(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pArrivalBand, ref Int16 pArrivalTime)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var p = s.GetAxisState(axNo).AttriPara;
            pArrivalBand = p.arrivalBand;
            pArrivalTime = p.arrivalTime;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxErrorPos(HANDLETYPE cardHandle, Int16 axNo, Int32 errorPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var p = s.GetAxisState(axNo).AttriPara;
            p.errorLmt = errorPos;
            s.GetAxisState(axNo).AttriPara = p;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxErrorPos(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pErrorPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pErrorPos = s.GetAxisState(axNo).AttriPara.errorLmt;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxBacklash(HANDLETYPE cardHandle, Int16 axNo, Int32 wholeCmpVal, Int32 cmpVel, Int16 cmpDir) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxBacklash(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pWholeCmpVal, ref Int32 pCmpVel, ref Int16 pCmpDir)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pWholeCmpVal = 0; pCmpVel = 0; pCmpDir = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_AxSafeCheckEnable(HANDLETYPE cardHandle, Int16 axNo, ref TAxCheckEn pAxCheckEn)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetAxisState(axNo).CheckEn = pAxCheckEn;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_AxSafeCheckSts(HANDLETYPE cardHandle, Int16 axNo, ref TAxCheckEn pAxCheckEn)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pAxCheckEn = s.GetAxisState(axNo).CheckEn;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_AxAlarmEnable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.alarmEn = v; return c; }, 1);

        public static UInt32 IMC_AxAlarmDisable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.alarmEn = v; return c; }, 0);

        public static UInt32 IMC_AxSoftLmtsEnable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.softLmtEn = v; return c; }, 1);

        public static UInt32 IMC_AxSoftLmtsDisable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.softLmtEn = v; return c; }, 0);

        public static UInt32 IMC_AxHwLmtsEnable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.hwLmtEn = v; return c; }, 1);

        public static UInt32 IMC_AxHwLmtsDisable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.hwLmtEn = v; return c; }, 0);

        public static UInt32 IMC_AxErrPosEnable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.errorLmtEn = v; return c; }, 1);

        public static UInt32 IMC_AxErrPosDisable(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1) =>
            SetCheckFlag(cardHandle, axNo, count, (c, v) => { c.errorLmtEn = v; return c; }, 0);

        private static UInt32 SetCheckFlag(HANDLETYPE cardHandle, Int16 axNo, Int16 count, Func<TAxCheckEn, Int16, TAxCheckEn> updater, Int16 val)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            for (int i = 0; i < count; i++)
            {
                var st = s.GetAxisState(axNo + i);
                st.CheckEn = updater(st.CheckEn, val);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatAxProbeMaskBit(HANDLETYPE cardHandle, Int16 axNo, Int16 prbDiBitNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxProbeMaskBit(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pPrbDiBitNo)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPrbDiBitNo = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxStopDec(HANDLETYPE cardHandle, Int16 axNo, double decSmoothStop, double decAbruptStop)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var p = s.GetAxisState(axNo).MaxMtPara;
            p.stopDec = decSmoothStop;
            p.eStopDec = decAbruptStop;
            s.GetAxisState(axNo).MaxMtPara = p;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxStopDec(HANDLETYPE cardHandle, ref double decSmoothStop, ref double decAbruptStop)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var p = s.GetAxisState(0).MaxMtPara;
            decSmoothStop = p.stopDec;
            decAbruptStop = p.eStopDec;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxEmgMaxDecLmt(HANDLETYPE cardHandle, Int16 axNo, ref UInt16 pDecLmtTime)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pDecLmtTime = 100;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxEmgMaxDecLmt(HANDLETYPE cardHandle, Int16 axNo, UInt16 decLmtTime) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~                回原点功能接口                       ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_StartHomingInUnit(HANDLETYPE cardHandle, Int16 axNo, ref THomingParaInUint pHomingPara)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            double speed = pHomingPara.highVel > 0 ? pHomingPara.highVel : 80.0;
            return s.Controller.Home(axNo, speed) ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_StartHoming(HANDLETYPE cardHandle, Int16 axNo, ref THomingPara pHomingPara)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            double speed = s.VelToMmPerSec(axNo, pHomingPara.highVel);
            return s.Controller.Home(axNo, speed) ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_StopHoming(HANDLETYPE cardHandle, Int16 axNo, Int16 stopType) =>
            IMC_AxMoveStop(cardHandle, axNo, stopType);

        public static UInt32 IMC_GetHomingStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pStatus)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (s.Controller.Get_Alarm(axNo) != 0)
            {
                pStatus = HOME_ERR_VEL_ZERO;
            }
            else if (s.Controller.Is_Moving(axNo))
            {
                pStatus = HOME_IN_PROGRESS;
            }
            else if (s.Controller.Is_Homed(axNo))
            {
                pStatus = HOME_SUCESS;
            }
            else
            {
                pStatus = HOME_INTERRUPTED_OR_NOT_START;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_FinishHoming(HANDLETYPE cardHandle, Int16 axNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_StartEcatAxCSPHoming(HANDLETYPE cardHandle, Int16 axNo, Int16 method, Int16 dir, Int16 level, double hVel, double lVel, double acc, double offset)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            return s.Controller.Home(axNo, s.VelToMmPerSec(axNo, hVel)) ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_StopEcatAxCSPHoming(HANDLETYPE cardHandle, Int16 axNo, Int16 stopMode) =>
            IMC_AxMoveStop(cardHandle, axNo, stopMode);

        public static UInt32 IMC_GetEcatAxCSPHomingSts(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pHomingMethod, ref Int16 pSts) =>
            IMC_GetHomingStatus(cardHandle, axNo, ref pSts);

        public static UInt32 IMC_FinishEcatAxCSPHoming(HANDLETYPE cardHandle, Int16 axNo) =>
            IMC_FinishHoming(cardHandle, axNo);

        public static UInt32 IMC_CloseAutoHomingFinish(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_StartAxTorqHoming(HANDLETYPE cardHandle, Int16 axNo, Int16 tgtTorq, Int16 torqSlopeTime, UInt32 maxVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            return s.Controller.Home(axNo, s.VelToMmPerSec(axNo, maxVel)) ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_StopAxTorqHoming(HANDLETYPE cardHandle, Int16 axNo, Int16 stopTime) =>
            IMC_AxMoveStop(cardHandle, axNo, 0);

        public static UInt32 IMC_GetAxTorqHomingSts(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pStatus) =>
            IMC_GetHomingStatus(cardHandle, axNo, ref pStatus);

        public static UInt32 IMC_FinishAxTorqHoming(HANDLETYPE cardHandle, Int16 axNo) =>
            IMC_FinishHoming(cardHandle, axNo);

        public static UInt32 IMC_StartGantryHoming(HANDLETYPE cardHandle, Int16 axNo, Int16 method, Int16 dir, Int16 level, double hVel, double lVel, double acc, double offset) =>
            IMC_StartEcatAxCSPHoming(cardHandle, axNo, method, dir, level, hVel, lVel, acc, offset);

        public static UInt32 IMC_StopGantryHoming(HANDLETYPE cardHandle, Int16 axNo, Int16 stopMode) =>
            IMC_AxMoveStop(cardHandle, axNo, stopMode);

        public static UInt32 IMC_GetGantryHomingSts(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pHomingMethod, ref Int16 pSts) =>
            IMC_GetHomingStatus(cardHandle, axNo, ref pSts);

        public static UInt32 IMC_FinishGantryHoming(HANDLETYPE cardHandle, Int16 axNo) =>
            IMC_FinishHoming(cardHandle, axNo);

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~           单轴伺服、运动、状态、PTP、Jog              ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_AxServoOn(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            for (int i = 0; i < count; i++)
            {
                if (!s.Controller.Servo_On(axNo + i)) return ImcRuntime.MapControllerError(s.Controller);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_AxServoOff(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            for (int i = 0; i < count; i++)
            {
                if (!s.Controller.Servo_Off(axNo + i)) return ImcRuntime.MapControllerError(s.Controller);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_AxMoveStop(HANDLETYPE cardHandle, Int16 axNo, Int16 stopType)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            return s.Controller.Stop(axNo) ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_AxStopInBits(HANDLETYPE cardHandle, Int32 axMask, Int32 stopTypeBits)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            for (int i = 0; i < 16; i++)
            {
                if ((axMask & (1 << i)) != 0) s.Controller.Stop(i);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetSingleAxMvPara(HANDLETYPE cardHandle, Int16 axNo, double vel, double acc, double dec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            st.Vel = vel;
            st.Acc = acc;
            st.Dec = dec;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetSingleAxMvPara(HANDLETYPE cardHandle, Int16 axNo, ref double pVel, ref double pAcc, ref double pDec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            pVel = st.Vel;
            pAcc = st.Acc;
            pDec = st.Dec;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetSingleAxVelType(HANDLETYPE cardHandle, Int16 axNo, Int16 velType, double ratio)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            st.VelType = velType;
            st.VelRatio = ratio;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetSingleAxVelType(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pVelType, ref double pRatio)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            pVelType = st.VelType;
            pRatio = st.VelRatio;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxCurPos(HANDLETYPE cardHandle, Int16 axNo, double setPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            double realPosMm = s.Controller.Get_Pos(axNo);
            if (double.IsNaN(realPosMm)) return ImcRuntime.MapControllerError(s.Controller);
            s.GetAxisState(axNo).PosOffsetMm = s.UnitsToMm(axNo, setPos) - realPosMm;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SyncAxPos(HANDLETYPE cardHandle, Int16 axNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetEcatAxDirInv(HANDLETYPE cardHandle, Int16 chn, Int16 inverse) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxDirInv(HANDLETYPE cardHandle, Int16 chn, ref Int16 pInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pInverse = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxCompenPos(HANDLETYPE cardHandle, Int16 axNo, double cmpPos, double cmpTime, Int16 posType) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxCompenPos(HANDLETYPE cardHandle, Int16 axNo, ref double pCmpPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCmpPos = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxCtrlMode(HANDLETYPE cardHandle, Int16 axNo, Int16 ctrlMode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetAxisState(axNo).CtrlMode = ctrlMode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxCtrlMode(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pCtrlMode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCtrlMode = s.GetAxisState(axNo).CtrlMode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxErrCode(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pErrorCode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            int alm = s.Controller.Get_Alarm(axNo);
            if (alm < 0) return ImcRuntime.MapControllerError(s.Controller);
            pErrorCode = (Int16)alm;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxEcatDigitalInput(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pDigitalInput)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null || axNo < 0 || axNo >= snap.Axes.Count) return ImcRuntime.ERR_OUT_OF_RANGE;
            var ax = snap.Axes[axNo];
            int bits = 0;
            if (ax.NegLimitSensor) bits |= 0x01;
            if (ax.PosLimitSensor) bits |= 0x02;
            if (ax.HomeSensor) bits |= 0x04;
            pDigitalInput = bits;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxBacklashCmpVal(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pCmpVal)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCmpVal = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatAxDo(HANDLETYPE cardHandle, Int16 axNo, Int32 axDoVal) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxDo(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pAxDoVal)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pAxDoVal = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_AxSetStopTrigPara(HANDLETYPE cardHandle, Int16 axNo, Int16 uselessFlag, Int16 bitNo, Int16 stopType, Int16 diType) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AxGetStopTrigPara(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pUselessFlag, ref Int16 pBitNo, ref Int16 pStopType, ref Int16 pDiType)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pUselessFlag = 0; pBitNo = 0; pStopType = 0; pDiType = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxPrfMode(HANDLETYPE cardHandle, Int16 axNo, Int16[] pPrfMode, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pPrfMode is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(count, pPrfMode.Length);
            for (int i = 0; i < n; i++) pPrfMode[i] = s.GetAxisState(axNo + i).CtrlMode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxSts(HANDLETYPE cardHandle, Int16 axNo, Int32[] pAxSts, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pAxSts is null) return ImcRuntime.ERR_INVALID_PARAM;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null) return ImcRuntime.ERR_NOT_CONNECTED;

            int n = Math.Min(count, pAxSts.Length);
            for (int i = 0; i < n; i++)
            {
                int idx = axNo + i;
                if (idx < 0 || idx >= snap.Axes.Count) return ImcRuntime.ERR_OUT_OF_RANGE;
                var ax = snap.Axes[idx];
                uint sts = AX_ECAT_BIT;
                if (ax.AlarmCode != 0) sts |= AX_ALARM_BIT;
                if (ax.IsServoOn) sts |= AX_SVON_BIT;
                if (ax.IsMoving) sts |= AX_BUSY_BIT;
                else if (ax.IsServoOn && ax.AlarmCode == 0) sts |= AX_ARRIVE_BIT;
                if (ax.PosLimitSensor) sts |= AX_POSLMT_BIT;
                if (ax.NegLimitSensor) sts |= AX_NEGLMT_BIT;
                if (snap.EStopActive) sts |= AX_EMG_STOP_BIT;
                pAxSts[i] = unchecked((Int32)sts);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ClrAxSts(HANDLETYPE cardHandle, Int16 axNo, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            for (int i = 0; i < count; i++) s.Controller.Clear_Alarm(axNo + i);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxPrfPos(HANDLETYPE cardHandle, Int16 axNo, double[] pPrfPos, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pPrfPos is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(count, pPrfPos.Length);
            for (int i = 0; i < n; i++)
            {
                int idx = axNo + i;
                double mm = s.Controller.Get_Pos(idx);
                if (double.IsNaN(mm)) return ImcRuntime.MapControllerError(s.Controller);
                pPrfPos[i] = s.MmToUnits(idx, mm + s.GetAxisState(idx).PosOffsetMm);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxPrfVel(HANDLETYPE cardHandle, Int16 axNo, double[] pPrfVel, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pPrfVel is null) return ImcRuntime.ERR_INVALID_PARAM;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null) return ImcRuntime.ERR_NOT_CONNECTED;
            int n = Math.Min(count, pPrfVel.Length);
            for (int i = 0; i < n; i++)
            {
                int idx = axNo + i;
                if (idx < 0 || idx >= snap.Axes.Count) return ImcRuntime.ERR_OUT_OF_RANGE;
                var ax = snap.Axes[idx];
                pPrfVel[i] = ax.IsMoving ? s.MmToUnits(idx, ax.VelocityMmPerSec) : 0.0;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxPrfAcc(HANDLETYPE cardHandle, Int16 axNo, double[] pPrfAcc, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pPrfAcc != null) Array.Clear(pPrfAcc, 0, Math.Min(count, pPrfAcc.Length));
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxEncPos(HANDLETYPE cardHandle, Int16 axNo, double[] pEncPos, Int16 count = 1) =>
            IMC_GetAxPrfPos(cardHandle, axNo, pEncPos, count);

        public static UInt32 IMC_GetAxOrgEncPos(HANDLETYPE cardHandle, Int16 axNo, Int32[] pOrgEncPos, Int16 count = 1)
        {
            if (pOrgEncPos is null) return ImcRuntime.ERR_INVALID_PARAM;
            var tmp = new double[Math.Min(count, pOrgEncPos.Length)];
            uint res = IMC_GetAxPrfPos(cardHandle, axNo, tmp, (Int16)tmp.Length);
            if (res == EXE_SUCCESS)
            {
                for (int i = 0; i < tmp.Length; i++) pOrgEncPos[i] = (Int32)Math.Round(tmp[i]);
            }
            return res;
        }

        public static UInt32 IMC_GetAxEncVel(HANDLETYPE cardHandle, Int16 axNo, double[] pEncVel, Int16 count = 1) =>
            IMC_GetAxPrfVel(cardHandle, axNo, pEncVel, count);

        public static UInt32 IMC_GetAxEncAcc(HANDLETYPE cardHandle, Int16 axNo, double[] pEncAcc, Int16 count = 1) =>
            IMC_GetAxPrfAcc(cardHandle, axNo, pEncAcc, count);

        public static UInt32 IMC_GetPrfPos(HANDLETYPE cardHandle, Int16 axNo, double[] pPrfPos, Int16 count = 1) =>
            IMC_GetAxPrfPos(cardHandle, axNo, pPrfPos, count);

        public static UInt32 IMC_GetAxType(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pAxType, ref Int16 pOutChn)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pAxType = 0;
            pOutChn = axNo;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetMultiAxArrivalSts(HANDLETYPE cardHandle, Int32 axMask, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null) return ImcRuntime.ERR_NOT_CONNECTED;
            bool allArrived = true;
            for (int i = 0; i < snap.Axes.Count && i < 31; i++)
            {
                if ((axMask & (1 << i)) != 0 && snap.Axes[i].IsMoving)
                {
                    allArrived = false;
                    break;
                }
            }
            pSts = (Int16)(allArrived ? 1 : 0);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxStsEx(HANDLETYPE cardHandle, Int16 axNo, Int32[] AxStsEx, Int16 count = 1) =>
            IMC_GetAxSts(cardHandle, axNo, AxStsEx, count);

        public static UInt32 IMC_GetAxPrfPosEx(HANDLETYPE cardHandle, Int16 axNo, double[] pPrfPos, Int16 count = 1) =>
            IMC_GetAxPrfPos(cardHandle, axNo, pPrfPos, count);

        public static UInt32 IMC_GetAxEncPosEx(HANDLETYPE cardHandle, Int16 axNo, double[] pEncPos, Int16 count = 1) =>
            IMC_GetAxEncPos(cardHandle, axNo, pEncPos, count);

        public static UInt32 IMC_StartPtpMove(HANDLETYPE cardHandle, Int16 axNo, double tgtPos, Int16 posType = 0)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            st.PtpTgtPosUnits = tgtPos;
            double speed = s.VelToMmPerSec(axNo, st.Vel);
            double distOrTargetMm = s.UnitsToMm(axNo, tgtPos);

            bool ok = posType == 0
                ? s.Controller.Move_Abs(axNo, distOrTargetMm - st.PosOffsetMm, speed)
                : s.Controller.Move_Rel(axNo, distOrTargetMm, speed);

            return ok ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_StartMultiPtpMove(HANDLETYPE cardHandle, Int16 axNum, Int16[] pAxNo, double[] pTgtPos, Int16[] pPosType)
        {
            if (pAxNo is null || pTgtPos is null || pPosType is null) return ImcRuntime.ERR_INVALID_PARAM;
            for (int i = 0; i < axNum; i++)
            {
                uint res = IMC_StartPtpMove(cardHandle, pAxNo[i], pTgtPos[i], pPosType[i]);
                if (res != EXE_SUCCESS) return res;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_UpdatePtpTgtPos(HANDLETYPE cardHandle, Int16 axNo, double tgtPos) =>
            IMC_StartPtpMove(cardHandle, axNo, tgtPos, 0);

        public static UInt32 IMC_UpdatePtpMvPara(HANDLETYPE cardHandle, Int16 axNo, double tgtVel, double acc, double dec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            st.Vel = tgtVel;
            st.Acc = acc;
            st.Dec = dec;
            if (s.Controller.Is_Moving(axNo))
            {
                return IMC_StartPtpMove(cardHandle, axNo, st.PtpTgtPosUnits, 0);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_UpdatePtpTgtVel(HANDLETYPE cardHandle, Int16 axNo, double tgtVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            st.Vel = tgtVel;
            if (s.Controller.Is_Moving(axNo))
            {
                return IMC_StartPtpMove(cardHandle, axNo, st.PtpTgtPosUnits, 0);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_PauseMove(HANDLETYPE cardHandle, Int16 axNo) =>
            IMC_AxMoveStop(cardHandle, axNo, 0);

        public static UInt32 IMC_ResumeMove(HANDLETYPE cardHandle, Int16 axNo)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            return IMC_StartPtpMove(cardHandle, axNo, s.GetAxisState(axNo).PtpTgtPosUnits, 0);
        }

        public static UInt32 IMC_GetAxPtpTgtPos(HANDLETYPE cardHandle, Int16 axNo, ref double pTgtPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pTgtPos = s.GetAxisState(axNo).PtpTgtPosUnits;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_StartPtpMove_Ex(HANDLETYPE cardHandle, Int16 axNo, double tgtPos, Int16 posType = 0) =>
            IMC_StartPtpMove(cardHandle, axNo, tgtPos, posType);

        public static UInt32 IMC_GetAxStopReason(HANDLETYPE cardHandle, Int16 axNo, Int16[] pAxStopReason, Int16 count = 1)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pAxStopReason is null) return ImcRuntime.ERR_INVALID_PARAM;
            var snap = s.Controller.GetSnapshotInternal();
            int n = Math.Min(count, pAxStopReason.Length);
            for (int i = 0; i < n; i++)
            {
                int idx = axNo + i;
                if (snap != null && idx >= 0 && idx < snap.Axes.Count)
                {
                    var ax = snap.Axes[idx];
                    if (snap.EStopActive) pAxStopReason[i] = 1;
                    else if (ax.PosLimitSensor) pAxStopReason[i] = 4;
                    else if (ax.NegLimitSensor) pAxStopReason[i] = 5;
                    else if (ax.AlarmCode != 0) pAxStopReason[i] = 9;
                    else pAxStopReason[i] = 0;
                }
                else
                {
                    pAxStopReason[i] = 0;
                }
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_StartJogMove(HANDLETYPE cardHandle, Int16 axNo, double tgVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetAxisState(axNo).JogTgtVel = tgVel;
            if (Math.Abs(tgVel) < 1e-6) return s.Controller.Stop(axNo) ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
            double speed = s.VelToMmPerSec(axNo, tgVel);
            bool ok = tgVel > 0
                ? s.Controller.JOG_PLUS(axNo, isPressed: true, speedMmPerSec: speed)
                : s.Controller.JOG_MINUS(axNo, isPressed: true, speedMmPerSec: speed);
            return ok ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_StartMultiJogMove(HANDLETYPE cardHandle, Int16 axNum, Int16[] pAxNo, double[] pTgtVel)
        {
            if (pAxNo is null || pTgtVel is null) return ImcRuntime.ERR_INVALID_PARAM;
            for (int i = 0; i < axNum; i++)
            {
                uint res = IMC_StartJogMove(cardHandle, pAxNo[i], pTgtVel[i]);
                if (res != EXE_SUCCESS) return res;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_UpdateJogTgtVel(HANDLETYPE cardHandle, Int16 axNo, double tgVel) =>
            IMC_StartJogMove(cardHandle, axNo, tgVel);

        public static UInt32 IMC_UpdateJogMvPara(HANDLETYPE cardHandle, Int16 axNo, double tgVel, double acc, double dec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var st = s.GetAxisState(axNo);
            st.Acc = acc;
            st.Dec = dec;
            return IMC_StartJogMove(cardHandle, axNo, tgVel);
        }

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~       ECAT总线 & 本地端子板 DI/DO/AI/AO 操作          ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_SetEcatGrpDiInverse(HANDLETYPE cardHandle, Int16 groupNo, Int16 inverse) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatGrpDiInverse(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pInverse = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatGrpDoInverse(HANDLETYPE cardHandle, Int16 groupNo, Int16 inverse) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatGrpDoInverse(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pInverse = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatDoBit(HANDLETYPE cardHandle, Int16 doNo, Int16 Value)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            return s.Controller.Write_DO(doNo, Value != 0) ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller);
        }

        public static UInt32 IMC_GetEcatDoBit(HANDLETYPE cardHandle, Int16 doNo, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            bool v = s.Controller.Read_DO(doNo);
            if (s.Controller.LastErrorCode != 0) return ImcRuntime.MapControllerError(s.Controller);
            pValue = (Int16)(v ? 1 : 0);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatGrpDo(HANDLETYPE cardHandle, Int16 groupNo, Int16 Value)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null) return ImcRuntime.ERR_NOT_CONNECTED;
            int baseCh = groupNo * 8;
            for (int b = 0; b < 8; b++)
            {
                int ch = baseCh + b;
                if (ch >= 0 && ch < snap.DigitalOutputs.Count)
                {
                    s.Controller.Write_DO(ch, (Value & (1 << b)) != 0);
                }
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatGrpDo(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null) return ImcRuntime.ERR_NOT_CONNECTED;
            int baseCh = groupNo * 8;
            int mask = 0;
            for (int b = 0; b < 8; b++)
            {
                int ch = baseCh + b;
                if (ch >= 0 && ch < snap.DigitalOutputs.Count && snap.DigitalOutputs[ch].Value) mask |= (1 << b);
            }
            pValue = (Int16)mask;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatPackDo(HANDLETYPE cardHandle, Int16 startGrpNo, Int16[] pValue, Int16 grpCnt)
        {
            if (pValue is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(grpCnt, pValue.Length);
            for (int i = 0; i < n; i++)
            {
                Int16 v = 0;
                uint r = IMC_GetEcatGrpDo(cardHandle, (Int16)(startGrpNo + i), ref v);
                if (r != EXE_SUCCESS) return r;
                pValue[i] = v;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatDiBit(HANDLETYPE cardHandle, Int16 diNo, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            bool v = s.Controller.Read_DI(diNo);
            if (s.Controller.LastErrorCode != 0) return ImcRuntime.MapControllerError(s.Controller);
            pValue = (Int16)(v ? 1 : 0);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatGrpDi(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null) return ImcRuntime.ERR_NOT_CONNECTED;
            int baseCh = groupNo * 8;
            int mask = 0;
            for (int b = 0; b < 8; b++)
            {
                int ch = baseCh + b;
                if (ch >= 0 && ch < snap.DigitalInputs.Count && snap.DigitalInputs[ch].Value) mask |= (1 << b);
            }
            pValue = (Int16)mask;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatPackDi(HANDLETYPE cardHandle, Int16 startGrpNo, Int16[] pValue, Int16 grpCnt)
        {
            if (pValue is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(grpCnt, pValue.Length);
            for (int i = 0; i < n; i++)
            {
                Int16 v = 0;
                uint r = IMC_GetEcatGrpDi(cardHandle, (Int16)(startGrpNo + i), ref v);
                if (r != EXE_SUCCESS) return r;
                pValue[i] = v;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatDoInvDelay(HANDLETYPE cardHandle, Int16 doNo, Int16 doVal, Int16 delay) =>
            IMC_SetEcatDoBit(cardHandle, doNo, doVal);

        public static UInt32 IMC_SetEcatDoStsHold(HANDLETYPE cardHandle, Int16 isHold) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAdVal(HANDLETYPE cardHandle, Int16 adNo, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pValue = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatDaVal(HANDLETYPE cardHandle, Int16 daNo, Int16 Value) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatDaVal(HANDLETYPE cardHandle, Int16 daNo, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pValue = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatPtVal(HANDLETYPE cardHandle, Int16 ptNo, ref double pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pValue = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatGrpDiEx(HANDLETYPE cardHandle, Int16 grpIndex, Byte[] pValue, Int16 grpCnt)
        {
            if (pValue is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(grpCnt, pValue.Length);
            for (int i = 0; i < n; i++)
            {
                Int16 v = 0;
                uint r = IMC_GetEcatGrpDi(cardHandle, (Int16)(grpIndex + i), ref v);
                if (r != EXE_SUCCESS) return r;
                pValue[i] = (Byte)(v & 0xFF);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatGrpDoEx(HANDLETYPE cardHandle, Int16 grpIndex, Byte[] pValue, Int16 grpCnt)
        {
            if (pValue is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(grpCnt, pValue.Length);
            for (int i = 0; i < n; i++)
            {
                Int16 v = 0;
                uint r = IMC_GetEcatGrpDo(cardHandle, (Int16)(grpIndex + i), ref v);
                if (r != EXE_SUCCESS) return r;
                pValue[i] = (Byte)(v & 0xFF);
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatGrpDoEx(HANDLETYPE cardHandle, Int16 grpIndex, Byte[] pValue, Int16 grpCnt)
        {
            if (pValue is null) return ImcRuntime.ERR_INVALID_PARAM;
            int n = Math.Min(grpCnt, pValue.Length);
            for (int i = 0; i < n; i++)
            {
                uint r = IMC_SetEcatGrpDo(cardHandle, (Int16)(grpIndex + i), pValue[i]);
                if (r != EXE_SUCCESS) return r;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetBoardVersion(HANDLETYPE cardHandle, ref Int16 pVersion, ref Int16 pMonth, ref Int16 pYear)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pVersion = 102; pMonth = 12; pYear = 2026;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetBoardWorkSts(HANDLETYPE cardHandle, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pValue = (Int16)(s.Controller.IsConnected ? 1 : 0);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetLocalDiFilterTime(HANDLETYPE cardHandle, Int16 diIndex, UInt16[] pFilterTime, Int16 count = 1) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetLocalDiFilterTime(HANDLETYPE cardHandle, Int16 diIndex, UInt16[] pFilterTime, Int16 count = 1) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetLocalHmLmtPrbFilterTime(HANDLETYPE cardHandle, Int16 homeFltTime, Int16 limitFltTime, Int16 probeFltTime) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetLocalHmLmtPrbFilterTime(HANDLETYPE cardHandle, ref Int16 pHomeFltTime, ref Int16 pLimitFltTime, ref Int16 pProbeFltTime)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pHomeFltTime = 2; pLimitFltTime = 2; pProbeFltTime = 1;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetLocalSpecialIOInverse(HANDLETYPE cardHandle, Int16 type, Int16 inverse) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetLocalSpecialIOInverse(HANDLETYPE cardHandle, Int16 type, ref Int16 pInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pInverse = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetLocalDiInverse(HANDLETYPE cardHandle, Int16 inverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.LocalDiInverse = inverse;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetLocalDiInverse(HANDLETYPE cardHandle, ref Int16 pInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pInverse = s.LocalDiInverse;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetLocalDoInverse(HANDLETYPE cardHandle, Int16 inverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.LocalDoInverse = inverse;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetLocalDoInverse(HANDLETYPE cardHandle, ref Int16 pInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pInverse = s.LocalDoInverse;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_EnableDoBitPulse(HANDLETYPE cardHandle, Int16 doType, Int16 doIndex, UInt16 highLevelTime, UInt16 lowLevelTime, Int32 pulseNum, Int16 firstLevel) =>
            IMC_SetEcatDoBit(cardHandle, doIndex, firstLevel);

        public static UInt32 IMC_DisableDoBitPulse(HANDLETYPE cardHandle, Int16 doType, Int16 doIndex) =>
            IMC_SetEcatDoBit(cardHandle, doIndex, 0);

        public static UInt32 IMC_SetLocalEncDir(HANDLETYPE cardHandle, Int16 index, Int16[] pDirArray, Int16 count = 1) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetLocalEncDir(HANDLETYPE cardHandle, Int16 index, Int16[] pDirArray, Int16 count = 1) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetLocalPulseMode(HANDLETYPE cardHandle, Int16 plsIndex, Int16 mode, Int16 dirInverse) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetLocalPulseMode(HANDLETYPE cardHandle, Int16 plsIndex, ref Int16 pMode, ref Int16 pDirInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pMode = 0; pDirInverse = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetLocalSpecialDi(HANDLETYPE cardHandle, Int16 type, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pValue = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetLocalSpecialDiBit(HANDLETYPE cardHandle, Int16 index, Int16 type, ref Int16 pValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            if (snap is null || index < 0 || index >= snap.Axes.Count) return ImcRuntime.ERR_OUT_OF_RANGE;
            var ax = snap.Axes[index];
            bool bit = (uint)type switch
            {
                SPECIAL_IO_RDY => ax.IsServoOn && ax.AlarmCode == 0,
                SPECIAL_IO_ARRIV => !ax.IsMoving && ax.IsServoOn,
                SPECIAL_IO_ALARM => ax.AlarmCode != 0,
                SPECIAL_IO_POSLMT => ax.PosLimitSensor,
                SPECIAL_IO_NEGLMT => ax.NegLimitSensor,
                SPECIAL_IO_SV => ax.IsServoOn,
                SPECIAL_IO_HOME => ax.HomeSensor,
                _ => false
            };
            pValue = (Int16)(bit ? 1 : 0);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEncFilterPara(HANDLETYPE cardHandle, Int16 index, Int16 filterDepth, Int16 filterCoef) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEncFilterPara(HANDLETYPE cardHandle, Int16 index, ref Int16 pFilterDepth, ref Int16 pFilterCoef)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pFilterDepth = 0; pFilterCoef = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetLocalDoBit(HANDLETYPE cardHandle, Int16 doNo, Int16 value) =>
            IMC_SetEcatDoBit(cardHandle, doNo, value);

        public static UInt32 IMC_GetLocalDoBit(HANDLETYPE cardHandle, Int16 doNo, ref Int16 pValue) =>
            IMC_GetEcatDoBit(cardHandle, doNo, ref pValue);

        public static UInt32 IMC_SetLocalDo(HANDLETYPE cardHandle, Int16 value) =>
            IMC_SetEcatGrpDo(cardHandle, 0, value);

        public static UInt32 IMC_GetLocalDo(HANDLETYPE cardHandle, ref Int16 pValue) =>
            IMC_GetEcatGrpDo(cardHandle, 0, ref pValue);

        public static UInt32 IMC_GetLocalDiBit(HANDLETYPE cardHandle, Int16 diNo, ref Int16 pValue) =>
            IMC_GetEcatDiBit(cardHandle, diNo, ref pValue);

        public static UInt32 IMC_GetLocalDi(HANDLETYPE cardHandle, ref Int16 pValue) =>
            IMC_GetEcatGrpDi(cardHandle, 0, ref pValue);

        public static UInt32 IMC_GetLocalCntPos(HANDLETYPE cardHandle, Int16 index, Int32[] pCntPos, Int16 count = 1) =>
            IMC_GetAxOrgEncPos(cardHandle, index, pCntPos, count);

        public static UInt32 IMC_GetLocalCntVel(HANDLETYPE cardHandle, Int16 index, Int32[] pCntVel, Int16 count = 1)
        {
            if (pCntVel is null) return ImcRuntime.ERR_INVALID_PARAM;
            var tmp = new double[Math.Min(count, pCntVel.Length)];
            uint r = IMC_GetAxPrfVel(cardHandle, index, tmp, (Int16)tmp.Length);
            if (r == EXE_SUCCESS)
            {
                for (int i = 0; i < tmp.Length; i++) pCntVel[i] = (Int32)Math.Round(tmp[i]);
            }
            return r;
        }

        public static UInt32 IMC_GetLocalEncPos(HANDLETYPE cardHandle, Int16 index, Int32[] pEncPos, Int16 count = 1) =>
            IMC_GetAxOrgEncPos(cardHandle, index, pEncPos, count);

        public static UInt32 IMC_GetLocalEncVel(HANDLETYPE cardHandle, Int16 index, Int32[] pEncVel, Int16 count = 1) =>
            IMC_GetLocalCntVel(cardHandle, index, pEncVel, count);

        public static UInt32 IMC_SetLocalCntPos(HANDLETYPE cardHandle, Int16 index, Int32 cntPos) =>
            IMC_SetAxCurPos(cardHandle, index, cntPos);

        public static UInt32 IMC_SetLocalEncPos(HANDLETYPE cardHandle, Int16 index, Int32 encPos) =>
            IMC_SetAxCurPos(cardHandle, index, encPos);
    }
}
