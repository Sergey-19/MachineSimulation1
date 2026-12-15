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
        /*~~~            PWM、位置比较、PSO、手轮、捕获             ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_SetPwmPara(HANDLETYPE cardHandle, Int16 chn, Int16 pwmMode, Int32 frequency, double dutyRatio) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetPwmPara(HANDLETYPE cardHandle, Int16 chn, ref Int16 pPwmMode, ref Int32 pFrequency, ref double pDutyRatio)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPwmMode = 0; pFrequency = 1000; pDutyRatio = 0.5;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetPwmFrq(HANDLETYPE cardHandle, Int16 chn, Int32 frequency) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetPwmDuty(HANDLETYPE cardHandle, Int16 chn, double dutyRatio) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetPwmOnOff(HANDLETYPE cardHandle, Int16 chn, Int16 onOff) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetPwmOnDelay(HANDLETYPE cardHandle, Int16 chn, UInt16 onDelay) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetPwmOffDelay(HANDLETYPE cardHandle, Int16 chn, UInt16 offDelay) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CompareSrcConfig(HANDLETYPE cardHandle, Int16 portNo, Int16 dimension, Int16[] pCompSrc, Int16[] pCmpType) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CompareOutputConfig(HANDLETYPE cardHandle, Int16 portNo, Int16 ctrlMode, Int16 stLevel, Int16 outputType, Int16 pulseWidth) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetCompareStatus(HANDLETYPE cardHandle, Int16 portNo, ref Int16 pCmpSts, ref Int32 pCmpCount)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCmpSts = 0; pCmpCount = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_StopCompareOut(HANDLETYPE cardHandle, Int16 portNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_StartCompareOut(HANDLETYPE cardHandle, Int16 portNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CompareManualOutput(HANDLETYPE cardHandle, Int16 portNo, Int16 outVal) =>
            IMC_SetEcatDoBit(cardHandle, portNo, outVal);

        public static UInt32 IMC_CompareManualOutputNumPul(HANDLETYPE cardHandle, Int16 portNo, Int16 pulseNum, Int16 pulseCycle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_LinearCompare(HANDLETYPE cardHandle, Int16 portNo, Int32 intervalLen, Int32 compTimes) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetCompareData(HANDLETYPE cardHandle, Int16 portNo, Int16 compCount, Int32[] pPosBuf) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetCompareDataType(HANDLETYPE cardHandle, Int16 portNo, Int16 type) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetCompareDataType(HANDLETYPE cardHandle, Int16 portNo, ref Int16 pType)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pType = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetComparePosType(HANDLETYPE cardHandle, Int16 portNo, Int16 type) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetComparePosType(HANDLETYPE cardHandle, Int16 portNo, ref Int16 pType)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pType = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetLocalGpoUseType(HANDLETYPE cardHandle, Int16 index, Int16 type) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetLocalGpoUseType(HANDLETYPE cardHandle, Int16 index, ref Int16 pType)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pType = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetMultiDimensComparePara(HANDLETYPE cardHandle, Int16 portNo, Int16 error, Int16 outpinType) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetMultiDimensComparePara(HANDLETYPE cardHandle, Int16 portNo, ref Int16 pError, ref Int16 pOutPinTyp)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pError = 0; pOutPinTyp = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetMultiDimensCompareData(HANDLETYPE cardHandle, Int16 portNo, TMultiCmpData[] pComparaData, Int16 count) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetPSOMode0Para(HANDLETYPE cardHandle, Int16 portNo, Int16 dimension, Int16 posType, Int16 pinType, Int16[] pPsoPosIndexArray, double outPlsWidth, Int32 syncDeltaPos) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetPSOMode0Para(HANDLETYPE cardHandle, Int16 portNo, ref Int16 pDimension, ref Int16 pPosType, ref Int16 pPinType, ref Int16 pPsoPosIndexArray, ref double pOutPlsWidth, ref Int32 pSyncDeltaPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pDimension = 1; pPosType = 0; pPinType = 0; pPsoPosIndexArray = 0; pOutPlsWidth = 0; pSyncDeltaPos = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_StartPSO(HANDLETYPE cardHandle, Int16 portNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_StopPSO(HANDLETYPE cardHandle, Int16 portNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_EnterHandWheelMode(HANDLETYPE cardHandle, Int16 axNo, Int16 masterType, Int16 masterIndex, double ratio, double acc, double vel) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_ExitHandWheelMode(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SwitchHandWheelRatio(HANDLETYPE cardHandle, double ratio) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetAxCaptMode(HANDLETYPE cardHandle, Int16 axNo, Int16 trigType, Int16 captSrc, Int16 sns) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxCaptMode(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pTrigType, ref Int16 pCaptSrc, ref Int16 pSns)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pTrigType = 0; pCaptSrc = 0; pSns = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxCaptStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pSts, ref Int32 pCaptPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0; pCaptPos = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxDbEdgCaptStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pSts, Int32[] pCaptPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxCaptRepeat(HANDLETYPE cardHandle, Int16 axNo, Int16 count) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxCaptRepeatStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pCaptCount, ref Int16 pRestCount, ref Int16 pCaptErr)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCaptCount = 0; pRestCount = 0; pCaptErr = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetTouchProbeFunction(HANDLETYPE cardHandle, Int16 axNo, Int16 probeFunction) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetTouchProbeFunction(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pProbeFunction)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pProbeFunction = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetTouchProbeStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pProbeStatus, ref Int32 pProbe1PosValue, ref Int32 pProbe1NegValue, ref Int32 pProbe2PosValue, ref Int32 pProbe2NegValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pProbeStatus = 0; pProbe1PosValue = 0; pProbe1NegValue = 0; pProbe2PosValue = 0; pProbe2NegValue = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetLocalCaptRepeatMode(HANDLETYPE cardHandle, Int16 axNo, Int16 trigType, Int16 captSrc, Int16 trigSns, Int16 captCount) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetLocalCaptRepeatMode(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pTrigType, ref Int16 pCaptSrc, ref Int16 pTrigSns, ref Int16 pCaptCount)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pTrigType = 0; pCaptSrc = 0; pTrigSns = 0; pCaptCount = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetLocalCaptRepeatStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pCaptSts, ref Int16 pCaptCount)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCaptSts = 0; pCaptCount = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetLocalCaptRepeatPos(HANDLETYPE cardHandle, Int16 axNo, Int16 count, Int32[] pCaptPosArray) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~       PTP连续运动、周期运动、CST转矩、CSV速度          ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_PTPCAddFixTData(HANDLETYPE cardHandle, Int16 axNo, double tgtPos, double acc, double dec, double T, double finalVel, Int16 posType) =>
            IMC_StartPtpMove(cardHandle, axNo, tgtPos, posType);

        public static UInt32 IMC_PTPCAddFixVmData(HANDLETYPE cardHandle, Int16 axNo, double tgtPos, double acc, double dec, double tgtVel, double finalVel, Int16 posType)
        {
            IMC_SetSingleAxMvPara(cardHandle, axNo, tgtVel, acc, dec);
            return IMC_StartPtpMove(cardHandle, axNo, tgtPos, posType);
        }

        public static UInt32 IMC_PTPCInterruptData(HANDLETYPE cardHandle, Int16 axNo, double tgtPos, double acc, double dec, double tgtVel, double finalVel, Int16 posType) =>
            IMC_PTPCAddFixVmData(cardHandle, axNo, tgtPos, acc, dec, tgtVel, finalVel, posType);

        public static UInt32 IMC_PTPCStart(HANDLETYPE cardHandle, Int16 axNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_PTPCGetSpace(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pSpace)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSpace = 256;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_PTPCClrData(HANDLETYPE cardHandle, Int16 axNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetCycleMovePara(HANDLETYPE cardHandle, Int16 axNo, Int32 cycleDis) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetCycleMovePara(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pCycleDis)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCycleDis = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_StartCycleMove(HANDLETYPE cardHandle, Int16 axNo, Int32 tgtPos, Int16 posType) =>
            IMC_StartPtpMove(cardHandle, axNo, tgtPos, posType);

        public static UInt32 IMC_StopCycleMove(HANDLETYPE cardHandle, Int16 axNo, Int16 stopType) =>
            IMC_AxMoveStop(cardHandle, axNo, stopType);

        public static UInt32 IMC_GetCycleMovePrfPos(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pPrfPos)
        {
            var arr = new Int32[1];
            uint r = IMC_GetAxOrgEncPos(cardHandle, axNo, arr, 1);
            pPrfPos = arr[0];
            return r;
        }

        public static UInt32 IMC_GetCycleMoveEncPos(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pEncPos) =>
            IMC_GetCycleMovePrfPos(cardHandle, axNo, ref pEncPos);

        public static UInt32 IMC_SetCycleMoveCurPos(HANDLETYPE cardHandle, Int16 axNo, Int32 setPos) =>
            IMC_SetAxCurPos(cardHandle, axNo, setPos);

        public static UInt32 IMC_PrfAxTorq(HANDLETYPE cardHandle, Int16 axNo, Int16 tgtTrq, Int16 time) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxActTorq(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pActTrq)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pActTrq = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxActTorq32(HANDLETYPE cardHandle, Int16 axNo, Int16[] pActTrq, Int16 count = 1) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxActTorqEx(HANDLETYPE cardHandle, Int16 axNo, Int16[] pActTrq, Int16 count = 1) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetAxTorqSlope(HANDLETYPE cardHandle, Int16 axNo, Int32 trqSlope) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxTorqSlope(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pTrqSlope)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pTrqSlope = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxTgtTorq(HANDLETYPE cardHandle, Int16 axNo, Int16 tgtTrq) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxTgtTorq(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pTgtTrq)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pTgtTrq = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatAxMaxVelLmt(HANDLETYPE cardHandle, Int16 axNo, Int32 maxVel) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxMaxVelLmt(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pMaxVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pMaxVel = 10000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatAxPosTorqLmt(HANDLETYPE cardHandle, Int16 axNo, Int16 posTorqLmt) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxPosTorqLmt(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pPosTorqLmt)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPosTorqLmt = 1000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatAxNegTorqLmt(HANDLETYPE cardHandle, Int16 axNo, Int16 negTorqLmt) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxNegTorqLmt(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pNegTorqLmt)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pNegTorqLmt = -1000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatAxMaxTorqLmt(HANDLETYPE cardHandle, Int16 axNo, Int16 maxTorqLmt) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxMaxTorqLmt(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pMaxTorqLmt)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pMaxTorqLmt = 1000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_StartAxCsvPrf(HANDLETYPE cardHandle, Int16 axNo, Int32 tgtVel, Int32 acc, Int16 prfType) =>
            IMC_StartJogMove(cardHandle, axNo, tgtVel);

        public static UInt32 IMC_StopAxCsvPrf(HANDLETYPE cardHandle, Int16 axNo, Int32 dec) =>
            IMC_AxMoveStop(cardHandle, axNo, 0);

        public static UInt32 IMC_EstopAxCsvPrf(HANDLETYPE cardHandle, Int16 axNo) =>
            IMC_AxMoveStop(cardHandle, axNo, 1);

        public static UInt32 IMC_UpdateAxCsvPrf(HANDLETYPE cardHandle, Int16 axNo, Int32 tgtVel) =>
            IMC_StartJogMove(cardHandle, axNo, tgtVel);

        public static UInt32 IMC_GetAxCsvPrfStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pStatus)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pStatus = (Int16)(s.Controller.Is_Moving(axNo) ? 1 : 0);
            return EXE_SUCCESS;
        }

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~           缓冲区插补运动模式接口 (Crd)                ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_CrdSetMtSys(HANDLETYPE cardHandle, Int16 crdNo, Int16[] pMaskAxNo, Int16 lookAheadLen, double estopDec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pMaskAxNo is null) return ImcRuntime.ERR_INVALID_PARAM;
            var g = s.GetCrdGroup(crdNo);
            g.MaskAxes = (short[])pMaskAxNo.Clone();
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetMtSysParam(HANDLETYPE cardHandle, Int16 crdNo, Int16[] pMaskAxNo, ref Int16 pLookAheadLen, ref double pEstopDec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            if (pMaskAxNo != null) Array.Copy(g.MaskAxes, pMaskAxNo, Math.Min(pMaskAxNo.Length, g.MaskAxes.Length));
            pLookAheadLen = 64;
            pEstopDec = g.TrajDec;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdDeleteMtSys(HANDLETYPE cardHandle, Int16 crdNo)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.CrdGroups.TryRemove(crdNo, out _);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetAdvParam(HANDLETYPE cardHandle, Int16 crdNo, ref TCrdAdvParam pCrdAdvParam)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).AdvParam = pCrdAdvParam;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetAdvParam(HANDLETYPE cardHandle, Int16 crdNo, ref TCrdAdvParam pCrdAdvParam)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCrdAdvParam = s.GetCrdGroup(crdNo).AdvParam;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetSmoothParam(HANDLETYPE cardHandle, Int16 crdNo, Int32 smoothLevel, double smoothTol)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            g.SmoothLevel = smoothLevel;
            g.SmoothTol = smoothTol;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetSmoothParam(HANDLETYPE cardHandle, Int16 crdNo, ref Int32 pSmoothLevel, ref double pSmoothTol)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            pSmoothLevel = g.SmoothLevel;
            pSmoothTol = g.SmoothTol;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetTrajVel(HANDLETYPE cardHandle, Int16 crdNo, double tgtVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).TrajVel = tgtVel;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetTrajAcc(HANDLETYPE cardHandle, Int16 crdNo, double tgtAcc)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).TrajAcc = tgtAcc;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetTrajAccAndDec(HANDLETYPE cardHandle, Int16 crdNo, double tgtAcc, double tgtdec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            g.TrajAcc = tgtAcc;
            g.TrajDec = tgtdec;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetZeroFlag(HANDLETYPE cardHandle, Int16 crdNo, Int16 ZeroFlag)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).ZeroFlag = ZeroFlag;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetIncMode(HANDLETYPE cardHandle, Int16 crdNo, Int16 mode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).IncMode = mode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdUserVelPlan(HANDLETYPE cardHandle, Int16 crdNo, double uStartVel, double uEndVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            g.UStartVel = uStartVel;
            g.UEndVel = uEndVel;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetFolVelMode(HANDLETYPE cardHandle, Int16 crdNo, Int16 mode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).FolVelMode = mode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetFolVelMode(HANDLETYPE cardHandle, Int16 crdNo, ref Int16 pMode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pMode = s.GetCrdGroup(crdNo).FolVelMode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetTrajVel(HANDLETYPE cardHandle, Int16 crdNo, ref double pTgtVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pTgtVel = s.GetCrdGroup(crdNo).TrajVel;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetTrajAccAndDec(HANDLETYPE cardHandle, Int16 crdNo, ref double pTgtAcc, ref double pTgtdec)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            pTgtAcc = g.TrajAcc;
            pTgtdec = g.TrajDec;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetZeroFlag(HANDLETYPE cardHandle, Int16 crdNo, ref Int16 pZeroFlag)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pZeroFlag = s.GetCrdGroup(crdNo).ZeroFlag;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetIncMode(HANDLETYPE cardHandle, Int16 crdNo, ref Int16 pMode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pMode = s.GetCrdGroup(crdNo).IncMode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetUserVelPlan(HANDLETYPE cardHandle, Int16 crdNo, ref double pUStartVel, ref double pUEndVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            pUStartVel = g.UStartVel;
            pUEndVel = g.UEndVel;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetTrajTol(HANDLETYPE cardHandle, Int16 crdNo, double tol) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdSetTrajTurnCoef(HANDLETYPE cardHandle, Int16 crdNo, double turnCoef) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        private static UInt32 EnqueueCrdMove(HANDLETYPE cardHandle, Int16 crdNo, int[] axisSlots, double[] pEndPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pEndPos is null) return ImcRuntime.ERR_INVALID_PARAM;
            var g = s.GetCrdGroup(crdNo);
            var endCopy = (double[])pEndPos.Clone();
            g.PendingOps.Add(() =>
            {
                for (int i = 0; i < axisSlots.Length && i < endCopy.Length; i++)
                {
                    int axNo = (g.MaskAxes.Length > axisSlots[i]) ? g.MaskAxes[axisSlots[i]] : axisSlots[i];
                    double speed = s.VelToMmPerSec(axNo, g.TrajVel * g.Ratio);
                    double mm = s.UnitsToMm(axNo, endCopy[i]);
                    if (g.IncMode == 0) s.Controller.Move_Abs(axNo, mm, speed);
                    else s.Controller.Move_Rel(axNo, mm, speed);
                }
            });
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdLineXYZ(HANDLETYPE cardHandle, Int16 crdNo, double[] pEndPos, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_CrdLineXYZEx(HANDLETYPE cardHandle, Int16 crdNo, double[] pEndPos, Int32 userID = 0) =>
            IMC_CrdLineXYZ(cardHandle, crdNo, pEndPos, userID);

        public static UInt32 IMC_CrdLineXY(HANDLETYPE cardHandle, Int16 crdNo, double[] pEndPos, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 0, 1 }, pEndPos);

        public static UInt32 IMC_CrdLineXYEx(HANDLETYPE cardHandle, Int16 crdNo, double[] pEndPos, Int32 userID = 0) =>
            IMC_CrdLineXY(cardHandle, crdNo, pEndPos, userID);

        public static UInt32 IMC_CrdLineZX(HANDLETYPE cardHandle, Int16 crdNo, double[] pEndPos, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 2, 0 }, pEndPos);

        public static UInt32 IMC_CrdLineYZ(HANDLETYPE cardHandle, Int16 crdNo, double[] pEndPos, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 1, 2 }, pEndPos);

        public static UInt32 IMC_CrdArcThreePoint(HANDLETYPE cardHandle, Int16 crdNo, double[] pMidPos, double[] pEndPos, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_Crd3DArcCenterNormal(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double[] pEndPos, double[] pNormal, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_Crd3DArcRadiusNormal(HANDLETYPE cardHandle, Int16 crdNo, double radius, double[] pEndPos, double[] pNormal, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_Crd3DArcAngleNormal(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double angle, double[] pNormal, double height = 0, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdArcCenterXYPlane(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double[] pEndPos, Int16 dir, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 0, 1 }, pEndPos);

        public static UInt32 IMC_CrdArcCenterYZPlane(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double[] pEndPos, Int16 dir, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 1, 2 }, pEndPos);

        public static UInt32 IMC_CrdArcCenterZXPlane(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double[] pEndPos, Int16 dir, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 2, 0 }, pEndPos);

        public static UInt32 IMC_CrdArcRadiusXYPlane(HANDLETYPE cardHandle, Int16 crdNo, double radius, double[] pEndPos, Int16 dir, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 0, 1 }, pEndPos);

        public static UInt32 IMC_CrdArcRadiusYZPlane(HANDLETYPE cardHandle, Int16 crdNo, double radius, double[] pEndPos, Int16 dir, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 1, 2 }, pEndPos);

        public static UInt32 IMC_CrdArcRadiusZXPlane(HANDLETYPE cardHandle, Int16 crdNo, double radius, double[] pEndPos, Int16 dir, double height = 0, Int32 turn = 0, Int32 userID = 0) =>
            EnqueueCrdMove(cardHandle, crdNo, new[] { 2, 0 }, pEndPos);

        public static UInt32 IMC_CrdArcAngleXYPlane(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double angle, double height = 0, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdArcAngleXYPlaneEx(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double angle, double height = 0, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdArcAngleYZPlane(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double angle, double height = 0, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdArcAngleZXPlane(HANDLETYPE cardHandle, Int16 crdNo, double[] pCenter, double angle, double height = 0, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdWaitTime(HANDLETYPE cardHandle, Int16 crdNo, Int32 waitPeriod, Int32 userID = 0)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).PendingOps.Add(() => System.Threading.Thread.Sleep(Math.Max(0, waitPeriod)));
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdWaitDI(HANDLETYPE cardHandle, Int16 crdNo, Int16 diNO, Int16 diType, Int16 diLevel, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdSetDO(HANDLETYPE cardHandle, Int16 crdNo, Int16 doNO, Int16 doType, Int16 doLevel, Int32 userID = 0)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).PendingOps.Add(() => s.Controller.Write_DO(doNO, doLevel != 0));
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetDOEx(HANDLETYPE cardHandle, Int16 crdNo, Int16 doNO, Int16 doType, Int16 doLevel, Int32 userID = 0) =>
            IMC_CrdSetDO(cardHandle, crdNo, doNO, doType, doLevel, userID);

        public static UInt32 IMC_CrdSetDistanceDO(HANDLETYPE cardHandle, Int16 crdNo, double waiPos, Int16 doNO, Int16 doType, Int16 doLevel, Int32 userID = 0) =>
            IMC_CrdSetDO(cardHandle, crdNo, doNO, doType, doLevel, userID);

        public static UInt32 IMC_CrdSetDistanceDOEx(HANDLETYPE cardHandle, Int16 crdNo, double waiPos, Int16 doNO, Int16 doType, Int16 doLevel, Int32 userID = 0) =>
            IMC_CrdSetDO(cardHandle, crdNo, doNO, doType, doLevel, userID);

        public static UInt32 IMC_CrdSetTimeDO(HANDLETYPE cardHandle, Int16 crdNo, int waitPeriod, Int16 doNO, Int16 doType, Int16 doLevel, Int32 userID = 0) =>
            IMC_CrdSetDO(cardHandle, crdNo, doNO, doType, doLevel, userID);

        public static UInt32 IMC_CrdPTPMove(HANDLETYPE cardHandle, Int16 crdNo, Int16 axNo, double tgtPos, double tgtVel, double acc, Int16 mvType, Int16 waitFlag, Int32 userID = 0)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).PendingOps.Add(() =>
            {
                IMC_SetSingleAxMvPara(cardHandle, axNo, tgtVel, acc, acc);
                IMC_StartPtpMove(cardHandle, axNo, tgtPos, mvType);
                if (waitFlag != 0) s.Controller.Wait_Move_Done(axNo);
            });
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSyncMove(HANDLETYPE cardHandle, Int16 crdNo, Int16 axNo, double syncPos, Int32 userID = 0) =>
            IMC_CrdPTPMove(cardHandle, crdNo, axNo, syncPos, 100, 500, 1, 0, userID);

        public static UInt32 IMC_CrdSyncMoveAbs(HANDLETYPE cardHandle, Int16 crdNo, Int16 axNo, double syncPos, Int32 userID = 0) =>
            IMC_CrdPTPMove(cardHandle, crdNo, axNo, syncPos, 100, 500, 0, 0, userID);

        public static UInt32 IMC_CrdMultiSyncMove(HANDLETYPE cardHandle, Int16 crdNo, Int16 axNum, Int16[] axNo, double[] tgtPos, double vel, double acc, Int16 contiflag, Int32 userID = 0)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (axNo is null || tgtPos is null) return ImcRuntime.ERR_INVALID_PARAM;
            var axesCopy = (Int16[])axNo.Clone();
            var posCopy = (double[])tgtPos.Clone();
            s.GetCrdGroup(crdNo).PendingOps.Add(() =>
            {
                for (int i = 0; i < axNum && i < axesCopy.Length && i < posCopy.Length; i++)
                {
                    IMC_SetSingleAxMvPara(cardHandle, axesCopy[i], vel, acc, acc);
                    IMC_StartPtpMove(cardHandle, axesCopy[i], posCopy[i], 0);
                }
            });
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdWaitInPos(HANDLETYPE cardHandle, Int16 crdNo, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdMultiSyncMove(HANDLETYPE cardHandle, Int16 crdNo, Int16 axNum, Int16[] pAxNo, double[] pTgtPos, double tgtVel, double tgtAcc, Int16 contiFlag) =>
            IMC_CrdMultiSyncMove(cardHandle, crdNo, axNum, pAxNo, pTgtPos, tgtVel, tgtAcc, contiFlag, 0);

        public static UInt32 IMC_CrdEndData(HANDLETYPE cardHandle, Int16 crdNo, ref Int16 pIsFinished)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pIsFinished = 1;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdEndDataEx(HANDLETYPE cardHandle, Int16 crdNo, ref Int16 pIsFinished, ref Int16 pSeg)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pIsFinished = 1; pSeg = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdStart(HANDLETYPE cardHandle, Int16 crdNo)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            foreach (var op in g.PendingOps) op();
            g.PendingOps.Clear();
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdStop(HANDLETYPE cardHandle, Int16 crdNo, Int16 stopType)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            foreach (short ax in g.MaskAxes) s.Controller.Stop(ax);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetStatus(HANDLETYPE cardHandle, Int16 crdNo, ref Int16 pStatus)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(crdNo);
            bool moving = false;
            foreach (short ax in g.MaskAxes)
            {
                if (s.Controller.Is_Moving(ax)) { moving = true; break; }
            }
            pStatus = (Int16)(moving ? 1 : 0);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdSetRatio(HANDLETYPE cardHandle, Int16 crdNo, double ratio)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).Ratio = ratio;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetRatio(HANDLETYPE cardHandle, Int16 crdNo, ref double pRatio)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pRatio = s.GetCrdGroup(crdNo).Ratio;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetPos(HANDLETYPE cardHandle, Int16 crdNo, double[] pCrdPos)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pCrdPos is null) return ImcRuntime.ERR_INVALID_PARAM;
            var g = s.GetCrdGroup(crdNo);
            for (int i = 0; i < pCrdPos.Length && i < g.MaskAxes.Length; i++)
            {
                pCrdPos[i] = s.MmToUnits(g.MaskAxes[i], s.Controller.Get_Pos(g.MaskAxes[i]));
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetVel(HANDLETYPE cardHandle, Int16 crdNo, ref double pCrdVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCrdVel = s.GetCrdGroup(crdNo).TrajVel;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetUserID(HANDLETYPE cardHandle, Int16 crdNo, ref Int32 pUserID)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pUserID = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetSpace(HANDLETYPE cardHandle, Int16 crdNo, ref Int32 pSpace)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSpace = 1024;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetSpaceEx(HANDLETYPE cardHandle, Int16 crdNo, ref Int32 pSpace, ref Int32 lookAheadSpace)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSpace = 1024; lookAheadSpace = 1024;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdGetBufSpace(HANDLETYPE cardHandle, Int16 crdNo, ref Int32 pBufSpace) =>
            IMC_CrdGetSpace(cardHandle, crdNo, ref pBufSpace);

        public static UInt32 IMC_CrdGetLookAheadSpace(HANDLETYPE cardHandle, Int16 crdNo, ref Int32 pLookAheadSpace) =>
            IMC_CrdGetSpace(cardHandle, crdNo, ref pLookAheadSpace);

        public static UInt32 IMC_CrdClrData(HANDLETYPE cardHandle, Int16 crdNo)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetCrdGroup(crdNo).PendingOps.Clear();
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CrdClrError(HANDLETYPE cardHandle, Int16 crdNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CrdGetTargetPos(HANDLETYPE cardHandle, Int16 crdNo, double[] pPos) =>
            IMC_CrdGetPos(cardHandle, crdNo, pPos);

        public static UInt32 IMC_CrdGetPausePos(HANDLETYPE cardHandle, Int16 crdNo, double[] pPos) =>
            IMC_CrdGetPos(cardHandle, crdNo, pPos);

        public static UInt32 IMC_CrdGetArrivalSts(HANDLETYPE cardHandle, Int16 crdNo, ref Int16 pSts)
        {
            Int16 busy = 0;
            uint r = IMC_CrdGetStatus(cardHandle, crdNo, ref busy);
            pSts = (Int16)(busy == 0 ? 1 : 0);
            return r;
        }

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~       多轴插补、立即插补、同步运动、PT、电子齿轮         ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_MultiSetupSys(HANDLETYPE cardHandle, Int16 groupNo, Int16[] pMaskAxNo, Int16 maxAxNum) =>
            IMC_CrdSetMtSys(cardHandle, (Int16)(10 + groupNo), pMaskAxNo, 64, 1000);

        public static UInt32 IMC_MultiDeleteSys(HANDLETYPE cardHandle, Int16 groupNo) =>
            IMC_CrdDeleteMtSys(cardHandle, (Int16)(10 + groupNo));

        public static UInt32 IMC_MultiLineMove(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, double trajVel, double trajAcc, double trajdec, short blendType, double blendRatio, int userID = 0)
        {
            IMC_CrdSetTrajVel(cardHandle, (Int16)(10 + groupNo), trajVel);
            return EnqueueCrdMove(cardHandle, (Int16)(10 + groupNo), new[] { 0, 1, 2 }, pEndPos);
        }

        public static UInt32 IMC_MultiSetDO(HANDLETYPE cardHandle, Int16 groupNo, Int16 doIndex, Int16 doType, Int16 doLevel, Int32 waitTime, Int32 userID = 0) =>
            IMC_CrdSetDO(cardHandle, (Int16)(10 + groupNo), doIndex, doType, doLevel, userID);

        public static UInt32 IMC_MultiSetTimeDO(HANDLETYPE cardHandle, Int16 groupNo, Int16 doIndex, Int16 doType, Int16 doLevel, Int32 waitTime, Int32 userID = 0) =>
            IMC_CrdSetDO(cardHandle, (Int16)(10 + groupNo), doIndex, doType, doLevel, userID);

        public static UInt32 IMC_MultiSetReverseDO(HANDLETYPE cardHandle, Int16 groupNo, Int16 doIndex, Int16 doType, Int16 doLevel, Int32 waitTime, Int32 userID = 0) =>
            IMC_CrdSetDO(cardHandle, (Int16)(10 + groupNo), doIndex, doType, doLevel, userID);

        public static UInt32 IMC_MultiWaitDI(HANDLETYPE cardHandle, Int16 groupNo, Int16 diIndex, Int16 diType, Int16 diLevel, Int32 waitTime, Int32 userID = 0) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_MultiWaitTime(HANDLETYPE cardHandle, Int16 groupNo, Int32 waitTime, Int32 userID = 0) =>
            IMC_CrdWaitTime(cardHandle, (Int16)(10 + groupNo), waitTime, userID);

        public static UInt32 IMC_MultiStart(HANDLETYPE cardHandle, Int16 groupNo) =>
            IMC_CrdStart(cardHandle, (Int16)(10 + groupNo));

        public static UInt32 IMC_MultiStop(HANDLETYPE cardHandle, Int16 groupNo, Int16 stopType) =>
            IMC_CrdStop(cardHandle, (Int16)(10 + groupNo), stopType);

        public static UInt32 IMC_MultiGetSpace(HANDLETYPE cardHandle, Int16 groupNo, ref Int32 pSpace) =>
            IMC_CrdGetSpace(cardHandle, (Int16)(10 + groupNo), ref pSpace);

        public static UInt32 IMC_MultiClrData(HANDLETYPE cardHandle, Int16 groupNo) =>
            IMC_CrdClrData(cardHandle, (Int16)(10 + groupNo));

        public static UInt32 IMC_MultiClrError(HANDLETYPE cardHandle, Int16 groupNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_MultiSetPosType(HANDLETYPE cardHandle, Int16 groupNo, Int16 posType) =>
            IMC_CrdSetIncMode(cardHandle, (Int16)(10 + groupNo), posType);

        public static UInt32 IMC_MultiGetPosType(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pPosType) =>
            IMC_CrdGetIncMode(cardHandle, (Int16)(10 + groupNo), ref pPosType);

        public static UInt32 IMC_MultiGetUserID(HANDLETYPE cardHandle, Int16 groupNo, ref Int32 pUserID) =>
            IMC_CrdGetUserID(cardHandle, (Int16)(10 + groupNo), ref pUserID);

        public static UInt32 IMC_MultiGetStatus(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pStatus, ref Int16 pErrcode)
        {
            pErrcode = 0;
            return IMC_CrdGetStatus(cardHandle, (Int16)(10 + groupNo), ref pStatus);
        }

        public static UInt32 IMC_MultiGetArrivalSts(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pArrivalSts) =>
            IMC_CrdGetArrivalSts(cardHandle, (Int16)(10 + groupNo), ref pArrivalSts);

        public static UInt32 IMC_MultiSetRatio(HANDLETYPE cardHandle, Int16 groupNo, double ratio) =>
            IMC_CrdSetRatio(cardHandle, (Int16)(10 + groupNo), ratio);

        public static UInt32 IMC_MultiGetRatio(HANDLETYPE cardHandle, Int16 groupNo, ref double pRatio) =>
            IMC_CrdGetRatio(cardHandle, (Int16)(10 + groupNo), ref pRatio);

        public static UInt32 IMC_MultiGetTrajPos(HANDLETYPE cardHandle, Int16 groupNo, double[] pPos) =>
            IMC_CrdGetPos(cardHandle, (Int16)(10 + groupNo), pPos);

        public static UInt32 IMC_MultiGetTrajVel(HANDLETYPE cardHandle, Int16 groupNo, ref double pVel) =>
            IMC_CrdGetVel(cardHandle, (Int16)(10 + groupNo), ref pVel);

        public static UInt32 IMC_ImmediateLineMoveInSynVelAcc(HANDLETYPE cardHandle, Int16[] pMaskAxNo, Int16 axNum, double[] pEndPos, double trajVel, double trajAcc, double trajDec, double smoothCoef, Int16 type)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pMaskAxNo is null || pEndPos is null) return ImcRuntime.ERR_INVALID_PARAM;
            for (int i = 0; i < axNum && i < pMaskAxNo.Length && i < pEndPos.Length; i++)
            {
                IMC_SetSingleAxMvPara(cardHandle, pMaskAxNo[i], trajVel, trajAcc, trajDec);
                uint r = IMC_StartPtpMove(cardHandle, pMaskAxNo[i], pEndPos[i], type);
                if (r != EXE_SUCCESS) return r;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ImmediateLineMoveInAxisVelAcc(HANDLETYPE cardHandle, Int16[] pMaskAxNo, Int16 axNum, double[] pEndPos, double[] pAxVel, double[] pAxAcc, double[] pAxDec, double smoothCoef, Int16 type)
        {
            if (pMaskAxNo is null || pEndPos is null || pAxVel is null) return ImcRuntime.ERR_INVALID_PARAM;
            for (int i = 0; i < axNum && i < pMaskAxNo.Length && i < pEndPos.Length; i++)
            {
                double v = i < pAxVel.Length ? pAxVel[i] : 100;
                double a = (pAxAcc != null && i < pAxAcc.Length) ? pAxAcc[i] : 500;
                double d = (pAxDec != null && i < pAxDec.Length) ? pAxDec[i] : 500;
                IMC_SetSingleAxMvPara(cardHandle, pMaskAxNo[i], v, a, d);
                uint r = IMC_StartPtpMove(cardHandle, pMaskAxNo[i], pEndPos[i], type);
                if (r != EXE_SUCCESS) return r;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ImmediateArcThreePointMove(HANDLETYPE cardHandle, Int16[] pMaskAxNo, Int16 axNum, double[] pMidPos, double[] pEndPos, double trajVel, double trajAcc, double trajDec, double smoothCoef, Int16 type) =>
            IMC_ImmediateLineMoveInSynVelAcc(cardHandle, pMaskAxNo, axNum, pEndPos, trajVel, trajAcc, trajDec, smoothCoef, type);

        public static UInt32 IMC_ImmediateArcCenterMove(HANDLETYPE cardHandle, Int16[] pMaskAxNo, Int16 axNum, double[] pCenter, double[] pEndPos, Int16 dir, double height, int turn, double trajVel, double trajAcc, double trajDec, double smoothCoef, Int16 type) =>
            IMC_ImmediateLineMoveInSynVelAcc(cardHandle, pMaskAxNo, axNum, pEndPos, trajVel, trajAcc, trajDec, smoothCoef, type);

        public static UInt32 IMC_ImmediateArcRadiusMove(HANDLETYPE cardHandle, Int16[] pMaskAxNo, Int16 axNum, double radius, double[] pEndPos, Int16 dir, double height, int turn, double trajVel, double trajAcc, double trajDec, double smoothCoef, Int16 type) =>
            IMC_ImmediateLineMoveInSynVelAcc(cardHandle, pMaskAxNo, axNum, pEndPos, trajVel, trajAcc, trajDec, smoothCoef, type);

        public static UInt32 IMC_ImmediateArcAngleMove(HANDLETYPE cardHandle, Int16[] pMaskAxNo, Int16 axNum, double[] pCenter, double angle, double height, double trajVel, double trajAcc, double trajDec, double smoothCoef) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_ImmediateMoveGetVel(HANDLETYPE cardHandle, Int16 axNo, ref double pTrajVel)
        {
            var arr = new double[1];
            uint r = IMC_GetAxPrfVel(cardHandle, axNo, arr, 1);
            pTrajVel = arr[0];
            return r;
        }

        public static UInt32 IMC_ImmediateMoveStop(HANDLETYPE cardHandle, Int16 axNo) =>
            IMC_AxMoveStop(cardHandle, axNo, 0);

        public static UInt32 IMC_ImmediateMoveEStop(HANDLETYPE cardHandle, Int16 axNo, double estopDec) =>
            IMC_AxMoveStop(cardHandle, axNo, 1);

        public static UInt32 IMC_SetupMutiSyncSys(HANDLETYPE cardHandle, Int16 groupNo, Int16[] pMaskAxNo, Int16 maxAxNum) =>
            IMC_CrdSetMtSys(cardHandle, (Int16)(20 + groupNo), pMaskAxNo, 64, 1000);

        public static UInt32 IMC_GetMutiSyncSysInfo(HANDLETYPE cardHandle, Int16 groupNo, Int16[] pMaskAxNo, ref Int16 pMaxAxNum)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var g = s.GetCrdGroup(20 + groupNo);
            if (pMaskAxNo != null) Array.Copy(g.MaskAxes, pMaskAxNo, Math.Min(pMaskAxNo.Length, g.MaskAxes.Length));
            pMaxAxNum = (Int16)g.MaskAxes.Length;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_DeleteMutiSyncSys(HANDLETYPE cardHandle, Int16 groupNo) =>
            IMC_CrdDeleteMtSys(cardHandle, (Int16)(20 + groupNo));

        public static UInt32 IMC_MutiSyncMotion(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, short[] pVelRatio, short[] pAccRatio, double blendRatio, Int32 userID = 1) =>
            EnqueueCrdMove(cardHandle, (Int16)(20 + groupNo), new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_MutiSyncMotionInRatio(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, short[] pVelRatio, short[] pAccRatio, double blendRatio, Int32 userID = 1) =>
            IMC_MutiSyncMotion(cardHandle, groupNo, pEndPos, pVelRatio, pAccRatio, blendRatio, userID);

        public static UInt32 IMC_MutiSyncMotionLookaheadInRatio(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, short[] pVelRatio, short[] pAccRatio, double cornerRatio, Int32 userID = 1) =>
            IMC_MutiSyncMotion(cardHandle, groupNo, pEndPos, pVelRatio, pAccRatio, cornerRatio, userID);

        public static UInt32 IMC_MutiSyncMotionInAxVelAcc(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, double[] pTrajVel, double[] pTrajAcc, double[] pTrajdec, double blendRatio, Int32 userID = 1) =>
            EnqueueCrdMove(cardHandle, (Int16)(20 + groupNo), new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_MutiSyncMotionLookaheadInAxVelAcc(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, double[] pTrajVel, double[] pTrajAcc, double[] pTrajdec, double cornerRatio, Int32 userID = 1) =>
            EnqueueCrdMove(cardHandle, (Int16)(20 + groupNo), new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_MutiSyncMotionInSynVelAcc(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPosArray, double trajVel, double trajAcc, double trajdec, double blendRatio, Int32 userID)
        {
            IMC_CrdSetTrajVel(cardHandle, (Int16)(20 + groupNo), trajVel);
            return EnqueueCrdMove(cardHandle, (Int16)(20 + groupNo), new[] { 0, 1, 2 }, pEndPosArray);
        }

        public static UInt32 IMC_MutiSyncMotionLookaheadInSynVelAcc(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPosArray, double trajVel, double trajAcc, double trajdec, double cornerRatio, Int32 userID) =>
            IMC_MutiSyncMotionInSynVelAcc(cardHandle, groupNo, pEndPosArray, trajVel, trajAcc, trajdec, cornerRatio, userID);

        public static UInt32 IMC_MutiSyncMotionInAccDecTime(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, double[] pTrajVel, double accTime, double decTime, double blendRatio, Int32 userID = 1) =>
            EnqueueCrdMove(cardHandle, (Int16)(20 + groupNo), new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_MutiSyncMotionInRunTime(HANDLETYPE cardHandle, Int16 groupNo, double[] pEndPos, double runTime, double accTime, double decTime, double blendRatio, Int32 userID = 1) =>
            EnqueueCrdMove(cardHandle, (Int16)(20 + groupNo), new[] { 0, 1, 2 }, pEndPos);

        public static UInt32 IMC_MutiSyncStart(HANDLETYPE cardHandle, Int16 groupNo) =>
            IMC_CrdStart(cardHandle, (Int16)(20 + groupNo));

        public static UInt32 IMC_MutiSyncStop(HANDLETYPE cardHandle, Int16 groupNo, Int16 stopType) =>
            IMC_CrdStop(cardHandle, (Int16)(20 + groupNo), stopType);

        public static UInt32 IMC_MutiSyncGetStatus(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pStatus) =>
            IMC_CrdGetStatus(cardHandle, (Int16)(20 + groupNo), ref pStatus);

        public static UInt32 IMC_MutiSyncSetRatio(HANDLETYPE cardHandle, Int16 groupNo, double ratio) =>
            IMC_CrdSetRatio(cardHandle, (Int16)(20 + groupNo), ratio);

        public static UInt32 IMC_MutiSyncGetRatio(HANDLETYPE cardHandle, Int16 groupNo, ref double pRatio) =>
            IMC_CrdGetRatio(cardHandle, (Int16)(20 + groupNo), ref pRatio);

        public static UInt32 IMC_MutiSyncGetUserID(HANDLETYPE cardHandle, Int16 groupNo, ref Int32 pUserID) =>
            IMC_CrdGetUserID(cardHandle, (Int16)(20 + groupNo), ref pUserID);

        public static UInt32 IMC_MutiSyncGetSpace(HANDLETYPE cardHandle, Int16 groupNo, ref Int32 pSpace) =>
            IMC_CrdGetSpace(cardHandle, (Int16)(20 + groupNo), ref pSpace);

        public static UInt32 IMC_MutiSyncClrData(HANDLETYPE cardHandle, Int16 groupNo) =>
            IMC_CrdClrData(cardHandle, (Int16)(20 + groupNo));

        public static UInt32 IMC_MutiSyncClrError(HANDLETYPE cardHandle, Int16 groupNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_MutiSyncSetType(HANDLETYPE cardHandle, Int16 groupNo, Int16 type) =>
            IMC_CrdSetIncMode(cardHandle, (Int16)(20 + groupNo), type);

        public static UInt32 IMC_MutiSyncGetType(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 type) =>
            IMC_CrdGetIncMode(cardHandle, (Int16)(20 + groupNo), ref type);

        public static UInt32 IMC_MutiSyncGetTrajVel(HANDLETYPE cardHandle, Int16 groupNo, double[] pVel) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_MutiSyncGetArrivalSts(HANDLETYPE cardHandle, Int16 groupNo, Int16[] pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pSts != null && pSts.Length > 0)
            {
                Int16 arrived = 0;
                IMC_CrdGetArrivalSts(cardHandle, (Int16)(20 + groupNo), ref arrived);
                for (int i = 0; i < pSts.Length; i++) pSts[i] = arrived;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetupPtPackSys(HANDLETYPE cardHandle, Int16 sysNo, Int16[] pMaskAxNo, Int16 maxAxNum) =>
            IMC_CrdSetMtSys(cardHandle, (Int16)(30 + sysNo), pMaskAxNo, 64, 1000);

        public static UInt32 IMC_AddMotionPointPtPack(HANDLETYPE cardHandle, Int16 sysNo, Int32[] pPos, Int16[] pType, double T, Int16 dataNum) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AddDoPointPtPack(HANDLETYPE cardHandle, Int16 sysNo, Int16 doNo, Int16 doType, Int16 doLevel) =>
            IMC_CrdSetDO(cardHandle, (Int16)(30 + sysNo), doNo, doType, doLevel);

        public static UInt32 IMC_StartPtPack(HANDLETYPE cardHandle, Int16 sysNo) =>
            IMC_CrdStart(cardHandle, (Int16)(30 + sysNo));

        public static UInt32 IMC_StopPtPack(HANDLETYPE cardHandle, Int16 sysNo, Int16 type) =>
            IMC_CrdStop(cardHandle, (Int16)(30 + sysNo), type);

        public static UInt32 IMC_GetPtPackRestSpace(HANDLETYPE cardHandle, Int16 sysNo, ref Int16 pSpace)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSpace = 1024;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetPtPackStatus(HANDLETYPE cardHandle, Int16 sysNo, ref Int16 pStatus) =>
            IMC_CrdGetStatus(cardHandle, (Int16)(30 + sysNo), ref pStatus);

        public static UInt32 IMC_DeletePtPackSys(HANDLETYPE cardHandle, Int16 sysNo) =>
            IMC_CrdDeleteMtSys(cardHandle, (Int16)(30 + sysNo));

        public static UInt32 IMC_ClrPtPackData(HANDLETYPE cardHandle, Int16 sysNo) =>
            IMC_CrdClrData(cardHandle, (Int16)(30 + sysNo));

        public static UInt32 IMC_SetPtPackIncMode(HANDLETYPE cardHandle, Int16 sysNo, Int16 incMode) =>
            IMC_CrdSetIncMode(cardHandle, (Int16)(30 + sysNo), incMode);

        public static UInt32 IMC_GetPtPackIncMode(HANDLETYPE cardHandle, Int16 sysNo, ref Int16 pIncMode) =>
            IMC_CrdGetIncMode(cardHandle, (Int16)(30 + sysNo), ref pIncMode);

        public static UInt32 IMC_EnablePtPackNoDataProtect(HANDLETYPE cardHandle, Int16 sysNo, double[] pThresholdVel) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_DisablePtPackNoDataProtect(HANDLETYPE cardHandle, Int16 sysNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetPtPackNoDataProtectStatus(HANDLETYPE cardHandle, Int16 sysNo, Int16[] pEnSts, double[] pThresholdVel) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_ClrPtPackError(HANDLETYPE cardHandle, Int16 sysNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetPtPackError(HANDLETYPE cardHandle, Int16 sysNo, ref Int16 pErr)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pErr = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_PtPackGetArrivalSts(HANDLETYPE cardHandle, Int16 sysNo, ref Int16 pSts) =>
            IMC_CrdGetArrivalSts(cardHandle, (Int16)(30 + sysNo), ref pSts);

        public static UInt32 IMC_GearSetParam(HANDLETYPE cardHandle, Int16 axNo, ref TGearParam pGearParam)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.GetAxisState(axNo).GearParam = pGearParam;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GearGetParam(HANDLETYPE cardHandle, Int16 axNo, ref TGearParam pGearParam)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pGearParam = s.GetAxisState(axNo).GearParam;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GearUpdateScale(HANDLETYPE cardHandle, Int16 axNo, double masterScale, double slaveScale, Int32 masterDis) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GearSetMasterZone(HANDLETYPE cardHandle, Int16 axNo, Int32 masterDis) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GearStart(HANDLETYPE cardHandle, Int16 axNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GearStop(HANDLETYPE cardHandle, Int16 axNo, Int16 type) =>
            IMC_AxMoveStop(cardHandle, axNo, type);

        public static UInt32 IMC_GearGetStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pStatus)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pStatus = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GearDestroy(HANDLETYPE cardHandle, Int16 axNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~       数据采集、事件管理、龙门、螺距补偿、510压合       ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_ConfigSamplePara(HANDLETYPE cardHandle, ref TSamplePara pSamplePara) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_ConfigSampleData(HANDLETYPE cardHandle, Int16 count, Int16[] pDataType, Int16[] pDataIndex) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_ConfigSampleEnable(HANDLETYPE cardHandle, Int16 enable) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetSampleStatus(HANDLETYPE cardHandle, ref Int16 pStatus, ref Int32 pLen, ref Int32 pLeakageCount)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pStatus = 0; pLen = 0; pLeakageCount = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetSampleData(HANDLETYPE cardHandle, ref Int16 pPackNum, Int16[] pData)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPackNum = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEventIO(HANDLETYPE cardHandle, Int16 group, ref TEventIO pEventIOPara) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventIO(HANDLETYPE cardHandle, Int16 group, ref TEventIO pEventIOPara) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_EnableEventIO(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_DisableEventIO(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventIOEnSts(HANDLETYPE cardHandle, Int16 group, ref Int16 enSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            enSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_DestroyEventIO(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventIOSetupSts(HANDLETYPE cardHandle, Int16 group, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEventDiMotion(HANDLETYPE cardHandle, Int16 group, ref TEventDiMotion pEventDiMotionPara) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventDiMotion(HANDLETYPE cardHandle, Int16 group, ref TEventDiMotion pEventDiMotionPara) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_EnableEventDiMotion(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_DisableEventDiMotion(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventDiMotionSts(HANDLETYPE cardHandle, Int16 group, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ClearEventDiMotionSts(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventDiMotionEnSts(HANDLETYPE cardHandle, Int16 group, ref Int16 enSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            enSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_DestroyEventDiMotion(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventDiMotionSetupSts(HANDLETYPE cardHandle, Int16 group, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEventCompareOut(HANDLETYPE cardHandle, Int16 group, ref TEventCompareOut pEventCompareOutPara) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventCompareOut(HANDLETYPE cardHandle, Int16 group, ref TEventCompareOut pEventCompareOutPara) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_EnableEventCompareOut(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_DisableEventCompareOut(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventCompareOutEnSts(HANDLETYPE cardHandle, Int16 group, ref Int16 enSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            enSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_DestroyEventCompareOut(HANDLETYPE cardHandle, Int16 group) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventCompareOutSetupSts(HANDLETYPE cardHandle, Int16 group, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEventVirtualIOVal(HANDLETYPE cardHandle, Int16 port, Int16 val) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventVirtualIOVal(HANDLETYPE cardHandle, Int16 port, ref Int16 pVal)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pVal = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEventVirtualIOUseSts(HANDLETYPE cardHandle, Int16 port, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_EnableEventVirtualIO(HANDLETYPE cardHandle, Int16 port, Int16 en) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEventVirtualIOEnableSts(HANDLETYPE cardHandle, Int16 port, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetupAxGantry(HANDLETYPE cardHandle, Int16 groupNo, Int16 masterAxNo, Int16 slaveAxNo, Int32 errorLmt) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AbortAxGantry(HANDLETYPE cardHandle, Int16 groupNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxGantrySts(HANDLETYPE cardHandle, Int16 groupNo, ref Int16 pMasterAxNo, ref Int16 pSlaveAxNo, ref Int32 pErrorLmt, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pMasterAxNo = 0; pSlaveAxNo = 1; pErrorLmt = 0; pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ClrAxGantrySts(HANDLETYPE cardHandle, Int16 groupNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AxSetScrewCompTable(HANDLETYPE cardHandle, Int16 axNo, Int16 dir, Int16 paraNum, Int32[] pCompValArray) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AxGetScrewCompTable(HANDLETYPE cardHandle, Int16 axNo, Int16 dir, ref Int16 paraNum, Int32[] pCompValArray) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AxEnableScrewComp(HANDLETYPE cardHandle, Int16 axNo, Int32 posStartPos, Int32 posEndPos, Int16 pointNum) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AxDisableScrewComp(HANDLETYPE cardHandle, Int16 axNo) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_AxGetScrewCompStatus(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_AxGetScrewCompValue(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pCompVal)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCompVal = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxPressFitCtrlWord(HANDLETYPE cardHandle, Int16 axNo, UInt16 ctrlword) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetAxPressTgtVal(HANDLETYPE cardHandle, Int16 axNo, Int16 pressVal) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxPressFitSts(HANDLETYPE cardHandle, Int16 axNo, ref UInt16 pSts)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSts = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxAIInputVal(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pA1Volt, ref Int16 pA2Volt)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pA1Volt = 0; pA2Volt = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxPressFeedback(HANDLETYPE cardHandle, Int16 axNo, ref Int16 pPressVal)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPressVal = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_MutiAxCmpCfg(HANDLETYPE cardHandle, Int16[] pCompSrcArray, Int16[] pPulseWidth, UInt32 errorValue, Int16 mutiSrcType) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_MutiAxCmpDataIn(HANDLETYPE cardHandle, Int32[] pCmpData, Int16 portMask, ref Int16 pSpace)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pSpace = 1024;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_MutiAxCmpClrData(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_MutiAxCmpGetSpace(HANDLETYPE cardHandle, ref Int16 pBufSpace)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pBufSpace = 1024;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_MutiAxCmpEnable(HANDLETYPE cardHandle, Int16 enable) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_MutiAxCmpGetSts(HANDLETYPE cardHandle, ref Int16 pCmpSts, ref Int16 pCmpCount, ref Int16 pCmpIndex)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCmpSts = 0; pCmpCount = 0; pCmpIndex = 0;
            return EXE_SUCCESS;
        }
    }
}
