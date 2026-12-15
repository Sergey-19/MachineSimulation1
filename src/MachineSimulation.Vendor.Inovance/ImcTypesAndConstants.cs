using System;
using System.Runtime.InteropServices;

namespace Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi
{
#if HANDLETYPE_UINT64
    using HANDLETYPE = UInt64;
#else
    using HANDLETYPE = UInt32;
#endif

    public partial class ImcApi
    {
#if MACHINE_X86
        public const string EtherCATConfigApiDllName = "IMC_API_x86.dll";
#else
        public const string EtherCATConfigApiDllName = "IMC_API_x64.dll";
#endif

        public const uint EXE_SUCCESS = 0x00000000;

        /******************板卡资源结构体定义***************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TRsouresNum
        {
            public Int16 terminalexist;
            public Int16 axNum;
            public Int16 diNum;
            public Int16 doNum;
            public Int16 adNum;
            public Int16 daNum;
            public Int16 encNum;
        };

        /***************轴运行安全参数结构体定义************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TMtPara
        {
            public double bgVel;
            public double maxVel;
            public double maxAcc;
            public double maxDec;
            public double maxJerk;
            public double stopDec;
            public double eStopDec;
        };

        /***************轴运行到位参数结构体定义************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TAxAttriPara
        {
            public Int16 arrivalBand;
            public Int16 arrivalTime;
            public Int32 errorLmt;
            public Int32 softPosLimitPos;
            public Int32 softNegLimitPos;
        };

        /***************轴安全检查参数结构体定义************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TAxCheckEn
        {
            public Int16 alarmEn;
            public Int16 softLmtEn;
            public Int16 hwLmtEn;
            public Int16 errorLmtEn;
        };

        /******************采样参数结构体定义***************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TSamplePara
        {
            public Int16 interval;
            public Int16 trigType;
            public Int16 delay;
            public Int16 diNo;
            public Int16 diLevel;
        };

        /******************回原功能参数结构体定义***************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct THomingPara
        {
            public Int16 homeMethod;
            public Int32 offset;
            public UInt32 highVel;
            public UInt32 lowVel;
            public UInt32 acc;
            public UInt32 overtime;
            public Int16 posSrc;
        };

        [StructLayout(LayoutKind.Sequential)]
        public struct THomingParaInUint
        {
            public Int16 homeMethod;
            public double offset;
            public double highVel;
            public double lowVel;
            public double acc;
            public UInt32 overtime;
            public Int16 posSrc;
        };

        /******************插补功能高级参数结构体定义***************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TCrdAdvParam
        {
            public Int16 userVelMode;
            public Int16 transMode;
            public Int16 noDataProtect;
            public Int16 circAccChangeEn;
            public Int16 noCoplaneCircOptm;
            public double turnCoef;
            public double tol;
        };

        /******************电子齿轮功能参数结构体定义***************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TGearParam
        {
            public double masterScale;
            public double slaveScale;
            public Int16 masterNo;
            public Int16 masterType;
            public Int16 dirMode;
            public Int32 masterSlopeDis;
        };

        /******************事件功能参数结构体定义***************************/
        [StructLayout(LayoutKind.Sequential)]
        public struct TEventIO
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
            public Int16[] inType;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
            public Int16[] inPortNo;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
            public Int16[] inInvert;
            public Int16 inOperator;
            public Int16 outType;
            public Int16 outPortNo;
            public Int16 outInvert;
            public Int16 activeType;
            public Int16 triggerType;
            public Int16 delayTime;
        };

        public struct TEventDiMotion
        {
            public Int16 inType;
            public Int16 inPortNo;
            public Int16 motionAxNo;
            public Int16 delay;
            public Int16 motionType;
            public Int16 triggerType;
            public Int16 invertBit;
            public double tgtPos;
            public double tgtVel;
            public double acc;
            public double dec;
        };

        public struct TEventCompareOut
        {
            public Int16 inType;
            public Int16 portNo;
            public Int16 outPortNo;
            public Int16 outVal;
            public Int16 outType;
            public Int16 cmpType;
            public Int16 pulseWidth;
            public double comparePos;
        };

        /*****************端子板多维位置比较参数结构体定义*************************/
        public struct TMultiCmpData
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public Int32[] compareData;
        };

        /*********************从站信息结构体定义****************************************/
        public struct TSlaveInfo
        {
            public UInt16 device_type;
            public UInt32 vendor_id;
            public UInt32 product_code;
            public UInt32 revisionNo;
            public UInt16 axis_num;
            public Int16 actStation;
            public UInt32 aliasNo;
            public UInt16 opMode;
        }

        /*********************主站信息结构体定义****************************************/
        public struct TMasterInfo
        {
            public UInt16 sysHwCfg;
            public UInt32 cycleTime;
            public UInt16 alias_mode;
            public UInt16 stationCnt;
            public UInt16 svCnt;
            public UInt16 ioCnt;
            public UInt16 aioCnt;
            public UInt16 ptCnt;
            public UInt16 glCnt;
            public UInt32 pdolen;
        }

        /**********************ECAT板卡资源定义*********************************/
        public const uint MAX_CARD_NUM = (4);

        /**********************ECAT板卡主站状态定义*******************************/
        public const uint EC_MASTER_IDLE = (0);
        public const uint EC_MASTER_INIT = (1);
        public const uint EC_MASTER_SCAN_SLAVE = (2);
        public const uint EC_MASTER_SCAN_SLAVE_END = (3);
        public const uint EC_MASTER_SCAN_MODULES = (4);
        public const uint EC_MASTER_SCAN_MODULES_END = (5);
        public const uint EC_MASTER_OP = (6);
        public const uint EC_MASTER_ERR = (7);

        /**********************ECAT板卡从站状态定义*******************************/
        public const uint EC_SLAVE_STATE_UNKNOWN = (0x00);
        public const uint EC_SLAVE_STATE_INIT = (0x01);
        public const uint EC_SLAVE_STATE_PREOP = (0x02);
        public const uint EC_SLAVE_STATE_BOOT = (0x03);
        public const uint EC_SLAVE_STATE_SAFEOP = (0x04);
        public const uint EC_SLAVE_STATE_OP = (0x08);
        public const uint EC_SLAVE_STATE_ACK_ERR = (0x10);

        /**********************EcatErrorCode定义*********************************/
        public const uint ERROR_CODE_NO_MASTER = (0x0001);
        public const uint ERROR_CODE_INVALID_DOMAIN = (0x0002);
        public const uint ERROR_CODE_NO_SUCH_SLAVE = (0x0003);
        public const uint ERROR_CODE_INVALID_PDO = (0x0004);
        public const uint ERROR_CODE_INVALID_SDO = (0x0005);
        public const uint ERROR_CODE_INVALID_ENTRY = (0x0006);
        public const uint ERROR_CODE_NOMEM = (0x0007);
        public const uint ERROR_CODE_MASTER_FAIL = (0x0008);
        public const uint ERROR_CODE_COMMON_FAIL = (0x0009);
        public const uint ERROR_CODE_CYCCOM_FAIL = (0x000A);
        public const uint ERROR_CODE_BUFFCFG_FAIL = (0x000B);
        public const uint ERROR_CODE_INITMODULFAIL = (0x000C);
        public const uint ERROR_CODE_PASECFGFAIL = (0x000D);
        public const uint ERROR_CODE_CFGECATDSPFAIL = (0x000E);
        public const uint ERROR_CODE_DOMAINREGFAIL = (0x000F);
        public const uint ERROR_CODE_CREATIMERFAIL = (0x0010);
        public const uint ERROR_CODE_STARTIMERFAIL = (0x0011);
        public const uint ERROR_CODE_CFGVERSELFAIL = (0x0012);
        public const uint ERROR_CODE_CFGMEMORYFAIL = (0x0013);
        public const uint ERROR_CODE_MEMWARNINFAIL = (0x0014);
        public const uint ERROR_CODE_CFGREGISTFAIL = (0x0015);
        public const uint ERROR_CODE_CFGDIFFONLINE = (0x0016);
        public const uint ERROR_CODE_AXIS_NUM_BEYOND = (0x0017);
        public const uint ERROR_CODE_SLAVE_OFFLINE = (0x001a);
        public const uint ERROR_CODE_SDOBF_NONECAT = (0x001b);
        public const uint ERROR_CODE_PORT0_NOTLINK = (0x001c);
        public const uint ERROR_CODE_SETIR_STARTIM_ERR = (0x001d);
        public const uint ERROR_CODE_SET_CYCLETIME_PARA_ERR = (0x001e);
        public const uint ERROR_CODE_COE_SDO_INIT_ERR = (0x001f);
        public const uint ERROR_CODE_SLAVE_STATE_ERR = (0x0020);
        public const uint ERROR_CODE_WR_STACMD_ERR = (0x0021);
        public const uint ERROR_CODE_RDSTS_REG_ERR = (0x0022);
        public const uint ERROR_CODE_RD_DLLERR_ERR = (0x0023);
        public const uint ERROR_CODE_RD_SDOBF_ERR = (0x0024);
        public const uint ERROR_CODE_RD_ERROR_CODE_SDOBF_LEN_ERR = (0x0025);
        public const uint ERROR_CODE_SDOBF_LEN_ERR = (0x0026);
        public const uint ERROR_CODE_SDOBF_RCV_ERR = (0x0027);
        public const uint ERROR_CODE_SDOBF_BUSY_ERR = (0x0028);
        public const uint ERROR_CODE_SDOBF_DATAGRAM = (0x0029);
        public const uint ERROR_CODE_RD_PDOBF_ERR = (0x002a);
        public const uint ERROR_CODE_RD_ERROR_CODE_PDOBF_LEN_ERR = (0x002b);
        public const uint ERROR_CODE_PDOBF_LEN_ERR = (0x002c);
        public const uint ERROR_CODE_PDOBF_RCV_ERR = (0x002d);
        public const uint ERROR_CODE_NETCARDOPEN_ERR = (0x002e);
        public const uint ERROR_CODE_GPMC_IOCTRL_ERR = (0x002f);
        public const uint ERROR_CODE_GPMC_ECATRD_ERR = (0x0030);
        public const uint ERROR_CODE_GPMC_ECATWR_ERR = (0x0031);
        public const uint ERROR_CODE_RD_TXTMSTMP_ERR = (0x0032);
        public const uint ERROR_CODE_RD_RXTMSTMP_ERR = (0x0033);
        public const uint ERROR_CODE_RD_PDOBFLFT_ERR = (0x0034);
        public const uint ERROR_CODE_RD_APPTIME_ERR = (0x0035);
        public const uint ERROR_CODE_WR_BUFF_ERR = (0x0036);
        public const uint ERROR_CODE_SLAVE_SII_ERR = (0x0037);

        /***********************AbortCode定义********************************/
        public const uint ABORT_CODE1 = (0x05030000);
        public const uint ABORT_CODE2 = (0x05040000);
        public const uint ABORT_CODE3 = (0x05040001);
        public const uint ABORT_CODE4 = (0x05040005);
        public const uint ABORT_CODE5 = (0x06010000);
        public const uint ABORT_CODE6 = (0x06010001);
        public const uint ABORT_CODE7 = (0x06010002);
        public const uint ABORT_CODE8 = (0x06020000);
        public const uint ABORT_CODE9 = (0x06040041);
        public const uint ABORT_CODE10 = (0x06040042);
        public const uint ABORT_CODE11 = (0x06040043);
        public const uint ABORT_CODE12 = (0x06040047);
        public const uint ABORT_CODE13 = (0x06060000);
        public const uint ABORT_CODE14 = (0x06070010);
        public const uint ABORT_CODE15 = (0x06070012);
        public const uint ABORT_CODE16 = (0x06070013);
        public const uint ABORT_CODE17 = (0x06090011);
        public const uint ABORT_CODE18 = (0x06090030);
        public const uint ABORT_CODE19 = (0x06090031);
        public const uint ABORT_CODE20 = (0x06090032);
        public const uint ABORT_CODE21 = (0x06090036);
        public const uint ABORT_CODE22 = (0x08000000);
        public const uint ABORT_CODE23 = (0x08000020);
        public const uint ABORT_CODE24 = (0x08000021);
        public const uint ABORT_CODE25 = (0x08000022);
        public const uint ABORT_CODE26 = (0x08000023);

        /***********************伺服操作模式定义*******************************/
        public const uint TQ_OP_MODE = (4);
        public const uint HM_OP_MODE = (6);
        public const uint CSP_OP_MODE = (8);
        public const uint CSV_OP_MODE = (9);
        public const uint CST_OP_MODE = (10);

        /***********************端子板轴回零方法定义**************************/
        public const uint HOME_NLIMT_ZINDEX = (1);
        public const uint HOME_PLIMT_ZINDEX = (2);
        public const uint HOME_PHOME_FEDGE_ZINDEX = (3);
        public const uint HOME_PHOME_REDGE_ZINDEX = (4);
        public const uint HOME_NHOME_FEDGE_ZINDEX = (5);
        public const uint HOME_NHOME_REDGE_ZINDEX = (6);
        public const uint HOME_PLIMT_PHOME_FEDGE_ZINDEX = (7);
        public const uint HOME_PLIMT_PHOME_REDGE_ZINDEX = (8);
        public const uint HOME_PLIMT_NHOME_REDGE_ZINDEX = (9);
        public const uint HOME_PLIMT_NHOME_FEDGE_ZINDEX = (10);
        public const uint HOME_NLIMT_NHOME_FEDGE_ZINDEX = (11);
        public const uint HOME_NLIMT_NHOME_REDGE_ZINDEX = (12);
        public const uint HOME_NLIMT_PHOME_REDGE_ZINDEX = (13);
        public const uint HOME_NLIMT_PHOME_FEDGE_ZINDEX = (14);
        public const uint HOME_NLIMT = (17);
        public const uint HOME_PLIMT = (18);
        public const uint HOME_PHOME_FEDGE = (19);
        public const uint HOME_PHOME_REDGE = (20);
        public const uint HOME_NHOME_FEDGE = (21);
        public const uint HOME_NHOME_REDGE = (22);
        public const uint HOME_PLIMT_PHOME_FEDGE = (23);
        public const uint HOME_PLIMT_PHOME_REDGE = (24);
        public const uint HOME_PLIMT_NHOME_REDGE = (25);
        public const uint HOME_PLIMT_NHOME_FEDGE = (26);
        public const uint HOME_NLIMT_NHOME_FEDGE = (27);
        public const uint HOME_NLIMT_NHOME_REDGE = (28);
        public const uint HOME_NLIMT_PHOME_REDGE = (29);
        public const uint HOME_NLIMT_PHOME_FEDGE = (30);
        public const uint HOME_NEGZINDEX = (33);
        public const uint HOME_POSZINDEX = (34);

        /******************回原运行状态定义*****************************/
        public const Int16 HOME_IN_PROGRESS = (0);
        public const Int16 HOME_INTERRUPTED_OR_NOT_START = (1);
        public const Int16 HOME_ATTAINED_BUT_NOT_REACH = (2);
        public const Int16 HOME_SUCESS = (3);
        public const Int16 HOME_ERR_VEL_NOT_ZERO = (4);
        public const Int16 HOME_ERR_VEL_ZERO = (5);

        /*********************资源类型宏定义*******************************/
        public const uint MC_ECAT_DO = (0);
        public const uint MC_LOCAL_DO = (1);
        public const uint MC_ECAT_DI = (11);
        public const uint MC_ECAT_AD = (12);
        public const uint MC_ECAT_DA = (13);
        public const uint MC_ECAT_PT = (14);
        public const uint MC_ECAT_AXIS = (15);
        public const uint RES_LOCAL_DO = (16);
        public const uint MC_AXIS = (30);
        public const uint MC_PROFILE = (31);
        public const uint MC_CRD_MAX_CNT = (60);
        public const uint MC_CRD_BUF_LEN = (61);

        /*********************轴DI停止类型定义******************************/
        public const uint CNST_DI_STOP_TYPE_ECATDI = (0);
        public const uint CNST_DI_STOP_TYPE_PROBLE1_RF = (1);
        public const uint CNST_DI_STOP_TYPE_PROBLE1_R = (2);
        public const uint CNST_DI_STOP_TYPE_PROBLE1_F = (3);

        /*********************轴状态位定义********************************/
        public const uint AX_ALARM_BIT = (0x00000001);
        public const uint AX_SVON_BIT = (0x00000002);
        public const uint AX_BUSY_BIT = (0x00000004);
        public const uint AX_ARRIVE_BIT = (0x00000008);
        public const uint AX_POSLMT_BIT = (0x00000010);
        public const uint AX_NEGLMT_BIT = (0x00000020);
        public const uint AX_SOFT_POSLMT_BIT = (0x00000040);
        public const uint AX_SOFT_NEGLMT_BIT = (0x00000080);
        public const uint AX_ERRPOS_BIT = (0x00000100);
        public const uint AX_EMG_STOP_BIT = (0x00000200);
        public const uint AX_ECAT_BIT = (0x00000400);

        /******************采样数据触发类型（trigType）定义**************/
        public const uint SAMPLE_TRIG_IMMEDIATE = (0);
        public const uint SAMPLE_TRIG_DELAY = (1);
        public const uint SAMPLE_TRIG_LOCAL_DI = (2);
        public const uint SAMPLE_TRIG_ECAT_DI = (3);

        /******************采样数据类型定义*****************************/
        public const uint SAMPLE_ADDRESS_TYPE_AX_PRF_POS = (0x01);
        public const uint SAMPLE_ADDRESS_TYPE_AX_ENC_POS = (0x02);
        public const uint SAMPLE_ADDRESS_TYPE_AX_PRF_VEL = (0x03);
        public const uint SAMPLE_ADDRESS_TYPE_AX_ENC_VEL = (0x04);
        public const uint SAMPLE_ADDRESS_TYPE_AX_PRF_ACC = (0x05);
        public const uint SAMPLE_ADDRESS_TYPE_AX_ENC_ACC = (0x06);
        public const uint SAMPLE_ADDRESS_TYPE_PRF_POS = (0x07);
        public const uint SAMPLE_ADDRESS_TYPE_PRF_POS1 = (0x08);
        public const uint SAMPLE_ADDRESS_TYPE_PRF_POS2 = (0x09);
        public const uint SAMPLE_ADDRESS_TYPE_AX_TORQ = (0x0a);

        public const uint SAMPLE_ADDRESS_TYPE_CRD1_POSX = (0x100);
        public const uint SAMPLE_ADDRESS_TYPE_CRD1_POSY = (0x101);
        public const uint SAMPLE_ADDRESS_TYPE_CRD1_POSZ = (0x102);
        public const uint SAMPLE_ADDRESS_TYPE_CRD1_VEL = (0x103);
        public const uint SAMPLE_ADDRESS_TYPE_CRD2_POSX = (0x150);
        public const uint SAMPLE_ADDRESS_TYPE_CRD2_POSY = (0x151);
        public const uint SAMPLE_ADDRESS_TYPE_CRD2_POSZ = (0x152);
        public const uint SAMPLE_ADDRESS_TYPE_CRD2_VEL = (0x153);
        public const uint SAMPLE_ADDRESS_TYPE_CRD3_POSX = (0x200);
        public const uint SAMPLE_ADDRESS_TYPE_CRD3_POSY = (0x201);
        public const uint SAMPLE_ADDRESS_TYPE_CRD3_POSZ = (0x202);
        public const uint SAMPLE_ADDRESS_TYPE_CRD3_VEL = (0x203);
        public const uint SAMPLE_ADDRESS_TYPE_CRD4_POSX = (0x250);
        public const uint SAMPLE_ADDRESS_TYPE_CRD4_POSY = (0x251);
        public const uint SAMPLE_ADDRESS_TYPE_CRD4_POSZ = (0x252);
        public const uint SAMPLE_ADDRESS_TYPE_CRD4_VEL = (0x253);

        /*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                    端子板探针捕获类型 定义
        ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/
        public const uint CAPT_MODE_INDEX = (0);
        public const uint CAPT_MODE_HOME = (1);
        public const uint CAPT_MODE_PROBE = (3);
        public const uint CAPT_MODE_LIMITP = (4);
        public const uint CAPT_MODE_LIMITN = (5);

        /************************端子板专用IO的定义***************************/
        public const uint SPECIAL_IO_RDY = (0);
        public const uint SPECIAL_IO_ARRIV = (1);
        public const uint SPECIAL_IO_ALARM = (2);
        public const uint SPECIAL_IO_POSLMT = (3);
        public const uint SPECIAL_IO_NEGLMT = (4);
        public const uint SPECIAL_IO_CLR = (5);
        public const uint SPECIAL_IO_SV = (6);
        public const uint SPECIAL_IO_HOME = (7);
        public const uint SPECIAL_IO_INDEX = (8);
    }
}
