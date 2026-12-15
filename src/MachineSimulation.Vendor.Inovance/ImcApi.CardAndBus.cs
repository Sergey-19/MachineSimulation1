using System;
using System.Text;
using MachineSimulation.ControlLibrary;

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
        /*~~~         板卡的操作以及资源获取接口                  ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_GetCardsNum(ref Int32 cardsNum)
        {
            cardsNum = ImcRuntime.ProbeCardsCount();
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_OpenCard(Int32 cardNo, ref HANDLETYPE pCardHandle, Int32 blockFlag) =>
            ImcRuntime.OpenCard(cardNo, ref pCardHandle);

        public static UInt32 IMC_CloseCard(HANDLETYPE cardHandle) =>
            ImcRuntime.CloseCard(cardHandle, disconnectPipe: true);

        public static UInt32 IMC_CloseCardNo(Int16 cardNo) =>
            ImcRuntime.CloseCardByNo(cardNo);

        public static UInt32 IMC_OpenCardHandle(Int32 cardNo, ref HANDLETYPE pCardHandle) =>
            ImcRuntime.OpenCard(cardNo, ref pCardHandle);

        public static UInt32 IMC_CloseCardHandle(HANDLETYPE cardHandle) =>
            ImcRuntime.CloseCard(cardHandle, disconnectPipe: false);

        public static UInt32 IMC_ScanCardECAT(HANDLETYPE cardHandle, Int32 blockFlag) =>
            ImcRuntime.TryGetSession(cardHandle, out var s) && s.Controller.IsConnected
                ? EXE_SUCCESS
                : ImcRuntime.ERR_NOT_CONNECTED;

        public static UInt32 IMC_ScanCard(HANDLETYPE cardHandle, Int32 blockFlag) =>
            IMC_ScanCardECAT(cardHandle, blockFlag);

        public static UInt32 IMC_GetECATMasterSts(HANDLETYPE cardHandle, ref UInt32 pStatus)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pStatus = s.Controller.IsConnected ? EC_MASTER_OP : EC_MASTER_IDLE;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetECATMasterStsEx(HANDLETYPE cardHandle, ref UInt32 pStatus) =>
            IMC_GetECATMasterSts(cardHandle, ref pStatus);

        public static UInt32 IMC_GetCardSts(HANDLETYPE cardHandle, ref UInt32 pStatus)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            pStatus = snap is { EStopActive: true } ? 1u : 0u;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetCardResource(HANDLETYPE cardHandle, ref TRsouresNum pRsouresNum)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            pRsouresNum.terminalexist = 1;
            pRsouresNum.axNum = (Int16)(snap?.Axes.Count ?? 0);
            pRsouresNum.diNum = (Int16)(snap?.DigitalInputs.Count ?? 0);
            pRsouresNum.doNum = (Int16)(snap?.DigitalOutputs.Count ?? 0);
            pRsouresNum.adNum = 0;
            pRsouresNum.daNum = 0;
            pRsouresNum.encNum = pRsouresNum.axNum;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_UpLoadDeviceConfig(HANDLETYPE cardHandle, string pathName) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_DownLoadDeviceConfig(HANDLETYPE cardHandle, string pathName) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_DownLoadSystemConfig(HANDLETYPE cardHandle, string pathName) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~          控制卡系统安全运行参数设置操作             ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_WriteUserCode(HANDLETYPE cardHandle, string pCodeArray, Int16 len) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CheckUserCode(HANDLETYPE cardHandle, string pCodeArray, Int16 len) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_WriteUserData(HANDLETYPE cardHandle, Int16 offset, string pCodeArray, Int16 len)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.UserData[offset] = Encoding.UTF8.GetBytes(pCodeArray ?? string.Empty);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ReadUserData(HANDLETYPE cardHandle, Int16 offset, string pCodeArray, Int16 len) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetEmgStopMode(HANDLETYPE cardHandle, Int16 stopMode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.EmgStopMode = stopMode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEmgStopMode(HANDLETYPE cardHandle, ref Int16 pStopMode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pStopMode = s.EmgStopMode;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEmgFilter(HANDLETYPE cardHandle, Int16 filter)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.EmgFilter = filter;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEmgFilter(HANDLETYPE cardHandle, ref Int16 pFilter)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pFilter = s.EmgFilter;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEmgTrigLevelInv(HANDLETYPE cardHandle, Int16 inverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.EmgTrigLevelInv = inverse;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEmgTrigLevelInv(HANDLETYPE cardHandle, ref Int16 pInverse)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pInverse = s.EmgTrigLevelInv;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEmgDiLevel(HANDLETYPE cardHandle, ref Int16 pLevel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            pLevel = (Int16)(snap is { EStopActive: true } ? 1 : 0);
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEmgDoResetFlag(HANDLETYPE cardHandle, Int16 enable)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.EmgDoResetFlag = enable;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEmgDoResetFlag(HANDLETYPE cardHandle, ref Int16 pEnFlag)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            pEnFlag = s.EmgDoResetFlag;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEmgSvOffVelThreshold(HANDLETYPE cardHandle, Int16 axNo, Int32 thrVel) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEmgSvOffVelThreshold(HANDLETYPE cardHandle, Int16 axNo, ref Int32 pThrVel)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pThrVel = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_EnableCheckEcatErrCode(HANDLETYPE cardHandle, Int16 flag) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_OpenWatchDog(HANDLETYPE cardHandle, Int32 feedTime) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_FeedWatchDog(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_CloseWatchDog(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~          EtherCAT总线操作以及状态查询               ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_GetSlaveCurSts(HANDLETYPE cardHandle, UInt16 Station_id, UInt16 cnt, Int16[] pStatus)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pStatus is null) return ImcRuntime.ERR_INVALID_PARAM;
            Int16 st = (Int16)(s.Controller.IsConnected ? EC_SLAVE_STATE_OP : EC_SLAVE_STATE_INIT);
            int n = Math.Min(cnt, pStatus.Length);
            for (int i = 0; i < n; i++) pStatus[i] = st;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetSlaveCurStsEx(HANDLETYPE cardHandle, UInt16 Station_id, UInt16 cnt, Int16[] pStatus) =>
            IMC_GetSlaveCurSts(cardHandle, Station_id, cnt, pStatus);

        public static UInt32 IMC_GetSlaveReqSts(HANDLETYPE cardHandle, UInt16 Station_id, UInt16 cnt, Int16[] pStatus) =>
            IMC_GetSlaveCurSts(cardHandle, Station_id, cnt, pStatus);

        public static UInt32 IMC_GetEcatErrCode(HANDLETYPE cardHandle, ref UInt32 pErrCode)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pErrCode = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatErrCodeEx(HANDLETYPE cardHandle, ref UInt32 pErrCode) =>
            IMC_GetEcatErrCode(cardHandle, ref pErrCode);

        public static UInt32 IMC_GetEcatSlaveInfo(HANDLETYPE cardHandle, UInt16 slaveIndex, ref TSlaveInfo ptSlaveInfo)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            ptSlaveInfo.axis_num = (UInt16)(snap?.Axes.Count ?? 0);
            ptSlaveInfo.actStation = (Int16)(slaveIndex + 1);
            ptSlaveInfo.vendor_id = 0x00100000;
            ptSlaveInfo.product_code = 0x00010000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatMasterInfo(HANDLETYPE cardHandle, ref TMasterInfo ptMasterInfo)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            ptMasterInfo.cycleTime = 1000;
            ptMasterInfo.stationCnt = 1;
            ptMasterInfo.svCnt = (UInt16)(snap?.Axes.Count ?? 0);
            ptMasterInfo.ioCnt = 1;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_EtherCATLogEnable(HANDLETYPE cardHandle, Int16 enable, Int16 time)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            s.EcatLogEnabled = enable != 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_UploadEtherCATLog(HANDLETYPE cardHandle, string pathName) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetEcatAxisOnThresHold(HANDLETYPE cardHandle, Int16 axNo, UInt16 waitTime) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxisOnThresHold(HANDLETYPE cardHandle, Int16 axNo, ref UInt16 waitTime)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            waitTime = 50;
            return EXE_SUCCESS;
        }

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~              EtherCAT PDO / SDO 操作功能            ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_GetEcatPdoCfgInfo(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatFreePdoData(HANDLETYPE cardHandle, Int16 station_id, UInt16 index, UInt16 subindex, Byte[] data, UInt32 data_size) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetEcatFreePdoData(HANDLETYPE cardHandle, Int16 station_id, UInt16 index, UInt16 subindex, Byte[] data, UInt32 data_size) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatAxisPdoData(HANDLETYPE cardHandle, Int16 axNo, UInt16 index, Byte[] data) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetEcatAxisPdoData(HANDLETYPE cardHandle, Int16 axNo, UInt16 index, Byte[] data) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetEcatSlavePdoData(HANDLETYPE cardHandle, Int16 station_id, UInt16 index, UInt16 subindex, Byte[] data) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_SetEcatSlavePdoData(HANDLETYPE cardHandle, Int16 station_id, UInt16 index, UInt16 subindex, Byte[] data) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetAxEcatStation(HANDLETYPE cardHandle, UInt16 virAxNo, ref Int16 pPhyStation_id, ref Int16 pPhySlot_id)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPhyStation_id = (Int16)(virAxNo + 1);
            pPhySlot_id = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxEcatPidVid(HANDLETYPE cardHandle, UInt16 virAxNo, ref UInt32 pPid, ref UInt32 pVid)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPid = 0x00010000;
            pVid = 0x00100000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatStationPidVid(HANDLETYPE cardHandle, UInt16 Station_id, ref UInt32 pPid, ref UInt32 pVid)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pPid = 0x00010000;
            pVid = 0x00100000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetEcatSdo(HANDLETYPE cardHandle, Int16 station_id, UInt16 index, UInt16 subindex, Byte[] target, UInt32 target_size, ref UInt32 result_size, ref UInt32 abort_code)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            result_size = 0;
            abort_code = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetEcatSdo(HANDLETYPE cardHandle, Int16 station_id, UInt16 index, UInt16 subindex, Byte[] data, UInt32 data_size, ref UInt32 abort_code)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            abort_code = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetAxSdo(HANDLETYPE cardHandle, Int16 virAxNo, UInt16 index, UInt16 subindex, Byte[] target, UInt32 target_size, ref UInt32 result_size, ref UInt32 abort_code)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            result_size = 0;
            abort_code = 0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_SetAxSdo(HANDLETYPE cardHandle, Int16 virAxNo, UInt16 index, UInt16 subindex, Byte[] data, UInt32 data_size, ref UInt32 abort_code)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            abort_code = 0;
            return EXE_SUCCESS;
        }

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        /*~~~              控制卡系统监控操作                     ~~~*/
        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

        public static UInt32 IMC_GetHwSysPara(HANDLETYPE cardHandle, ref Int16 pCycleTime, ref Int16 pHwType)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pCycleTime = 1000;
            pHwType = 1;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ResetSysPara(HANDLETYPE cardHandle) =>
            ImcRuntime.TryGetSession(cardHandle, out var s)
                ? (s.Controller.Reset_Machine() ? EXE_SUCCESS : ImcRuntime.MapControllerError(s.Controller))
                : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetCalcLoadRatio(HANDLETYPE cardHandle, ref double pLoadRatio)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pLoadRatio = 5.0;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetVersion(HANDLETYPE cardHandle, Int16[] pVersion)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            if (pVersion != null && pVersion.Length >= 4)
            {
                pVersion[0] = 1; pVersion[1] = 12; pVersion[2] = 0; pVersion[3] = 0;
            }
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetVersionEx(HANDLETYPE cardHandle, Int16[] pVersion) =>
            IMC_GetVersion(cardHandle, pVersion);

        public static UInt32 IMC_GetResMax(HANDLETYPE cardHandle, Int16 type, ref Int16 pResMaxValue) =>
            IMC_GetResCount(cardHandle, type, ref pResMaxValue);

        public static UInt32 IMC_SetEcatLinkStsIgnoreFlag(HANDLETYPE cardHandle, Int16 flag) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetIMC30G_VER(HANDLETYPE cardHandle, string pathName) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetHwVer(HANDLETYPE cardHandle, ref Int16 pVer)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pVer = 1;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetFactoryCode(HANDLETYPE cardHandle, string pCode) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetImcCardVersion(HANDLETYPE cardHandle, UInt16 type, string pVersion) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetResCount(HANDLETYPE cardHandle, Int16 type, ref Int16 pResCountValue)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out var s)) return ImcRuntime.ERR_INVALID_HANDLE;
            var snap = s.Controller.GetSnapshotInternal();
            pResCountValue = (uint)type switch
            {
                MC_ECAT_AXIS or MC_AXIS or MC_PROFILE => (Int16)(snap?.Axes.Count ?? 0),
                MC_ECAT_DI => (Int16)(snap?.DigitalInputs.Count ?? 0),
                MC_ECAT_DO or MC_LOCAL_DO or RES_LOCAL_DO => (Int16)(snap?.DigitalOutputs.Count ?? 0),
                MC_CRD_MAX_CNT => 4,
                MC_CRD_BUF_LEN => 1024,
                _ => 0
            };
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_GetTime(HANDLETYPE cardHandle, Int16 timeType, ref UInt32 pTime, ref UInt32 pMaxTime)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pTime = 100;
            pMaxTime = 1000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_ClearTime(HANDLETYPE cardHandle, Int16 timeType) =>
            ImcRuntime.TryGetSession(cardHandle, out _) ? EXE_SUCCESS : ImcRuntime.ERR_INVALID_HANDLE;

        public static UInt32 IMC_GetArmClock(HANDLETYPE cardHandle, ref UInt16 pClock1, ref UInt16 pClock2)
        {
            if (!ImcRuntime.TryGetSession(cardHandle, out _)) return ImcRuntime.ERR_INVALID_HANDLE;
            pClock1 = 1000;
            pClock2 = 1000;
            return EXE_SUCCESS;
        }

        public static UInt32 IMC_CardSystemReset(HANDLETYPE cardHandle, Int16 type) =>
            IMC_ResetSysPara(cardHandle);
    }
}
