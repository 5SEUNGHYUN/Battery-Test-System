using Monitor.UserControls.subcontrol;
using Monitor.MES_Modules;
using Monitor.userclass.Chamber;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tulpep.NotificationWindow;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.EquipmentClass;
using System.Xml;
using System.Threading.Tasks;
using DeepL;
using System.IO.Compression;

namespace Monitor.userclass
{
    public enum BoxMouseState : byte
    {
        NONE = 0,
        DOWN,
        UP,
        CTRL
    }

    public enum STEP_STATE
    {
        NONE = 0,
        RUNNING,
        READY,
        END,
        ERROR
    }

    public enum LogPeriod : byte
    {
        INFINITY = 0,
        WEEK,
        MONTH,
        YEAR
    }
    public enum LV_REVERSE_MODE
    {
        CABLE_DEFAULT = 0,
        CABLE_LV_REVERSE,
        CABLE_MISS_DEFAULT,
    };
    public enum INTERLOCK_CASE
    {
        PRODUCTION_MODE = 0,
        PROCESS_START
    }
    public enum LOCAL_TYPE_INDEX
    {
        NONE = 0,
        COUNT,
        TIME
    }

    public enum LOCAL_TYPE_STATUS
    {
        STOPPED = 0,
        RUNNING,
        COMPLETE,
        ERROR
    }

    public enum FAN_CONTROL_INDEX
    {
        OFF = 0,
        ON,
        DEFAULT
    }

    public enum LOCAL_JOB_STOP
    {
        NORMAL = 0,
        BLOCKAGE,
        LEAKAGE
    }

    public enum ACCOUNT_GRADE_OBJECT
    {
        STAGE_STATUS = 0,
        REALTIME_CHANNEL,
        MAINTENANCE,
        MANAGEMENT,
        PACKML,
        DATA_VIEW,
        RESULT_DATA,
        CONTACT_DATA,
        RECIPE_EDIT,
        START_STOP,
        ERROR_LOG,
        EQUIPMENT_MANAGEMENT,
        CALIBRATION,
        FAN_CONTROL,
        SETTING,
        ACCOUNT
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct TimeLineData
    {
        public int id;
        public int bay;
        public int floor;
        public int step_count;
        public string step_info;
        public DateTime start_time;
        public DateTime end_time;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct StagePayload
    {
        public byte version;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_BOX_CNT)]
        public SaveFMSData[] fms_data;
    };

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct SaveFMSData
    {
        public int fms_status;
        public int fms_traytype;
        public int fms_unload_port;
        public int fms_pin_count;
        public int fms_leak_max_retry_cnt;
        public int fms_leak_retry_cnt;
        public string trayid;
        public string rcpid;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public bool[] use_ch;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public string[] cellid;
    }

    // 24.08.30 MQTT PCS->SBC alarm 추가 - yth
    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AlarmInfoSBC
    {
        public UInt16 index;
        public timeb time_event;
        public timeb time_reset;
    };

    [Serializable]
    public struct UserAccountData
    {
        public string ID;
        public string Password; // password는 보안해서 저장
        public string Name;
        public string Department;
        public string Grade;
    }

    [Serializable]
    public struct UserAccountGrade
    {
        public string Name;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_GRADE_OBJECT)]
        public bool[] UsedObject;
    }

    [Serializable]
    public struct CalibrationConfig
    {
        public byte version;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_SHUNT_POINT)]
        public double[] shunt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_SHUNT_POINT)]
        public double[] shuntActual;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_SHUNT_POINT)]
        public int[] serialNum;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_RANGE_COUNT)]
        public CaliVoltageRange[] rangeVolt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURR_RANGE_COUNT)]
        public CaliCurrentRange[] rangeCurr;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_RANGE_COUNT)]
        public CaliBeforeRange[] rangeVoltBefore;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURR_RANGE_COUNT)]
        public CaliBeforeRange[] rangeCurrBefore;
    }


    [Serializable]
    public struct CaliVoltageRange
    {
        public int calCPointCnt;
        public int checkCPointCnt;
        public int calDcPointCnt;
        public int checkDcPointCnt;
        public int rangeDA;
        public int rangeAD;
        public int rangeFB;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_CALI_POINT)]
        public double[] calCPoint;      // volt는 discharge 없으니 calCPoint만 사용
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_CHECK_POINT)]
        public double[] checkCPoint;
    }

    [Serializable]
    public struct CaliCurrentRange
    {
        public int calCPointCnt;
        public int checkCPointCnt;
        public int calDcPointCnt;
        public int checkDcPointCnt;
        public int rangeDA;
        public int rangeAD;
        public int rangeFB;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT)]
        public double[] calCPoint;      // volt는 discharge 없으니 calCPoint만 사용
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT)]
        public double[] checkCPoint;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT)]
        public double[] calDcPoint;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT)]
        public double[] checkDcPoint;
    }

    [Serializable]
    public struct CaliBeforeRange
    {
        public int rangeDA;
        public int rangeAD;
        public int rangeFB;
    }

    enum ColorChangeIndex
    {
        RealTime = 0,
        Result,
        Contact
    }

    enum PageIndex
    {
        StageStatus = 0,
        DataView,
        ChartView
    }
    enum StageSubPageIndex
    {
        RealChannel = 0,
        Maint,
        Operation
    }
    enum DataSubPageIndex
    {
        Result = 0,
        Contact
    }

    enum FWtype
    {
        SBC = 0,
        CH,
        HV,
        ELSE
    }

    public enum ChannelComplete
    {
        CHANNEL_COMPLETE_IDLE = 0x00,
        CHANNEL_COMPLETE_ING,
        CHANNEL_COMPLETE_DONE,
        CHANNEL_COMPLETE_END
    }

    enum TempType
    {
        Celsius = 0,
        Fahrenheit
    }
    enum UserCSVValueType
    {
        VOLTAGE_CURRENT = 0,
        TEMP
    }
    enum BoxState
    {
        NORMAL = 0,
        STOP,
        WARNING,
        IDLE
    }
    enum RecipeIndex
    {
        NUM = 0,
        MODE_COMMAND,
        SET_VACUUM,
        SET_VOLTAGE,
        SET_CURRENT,
        STOP_VOLTAGE,
        STOP_CURRENT,
        STOP_TIME,
        STOP_CAPA,

        OP1_Enable,
        OP1_Value,
        OP1_Count,
        OP1_Value1,
        OP1_Value2,

        OP2_Enable,
        OP2_Value,
        OP2_Count,
        OP2_Value1,
        OP2_Value2,

        OP3_Enable,
        OP3_Value,
        OP3_Count,
        OP3_Value1,
        OP3_Value2,

        OP4_Enable,
        OP4_Value,
        OP4_Count,
        OP4_Value1,
        OP4_Value2,

        OP5_Enable,
        OP5_Value,
        OP5_Count,
        OP5_Value1,
        OP5_Value2,

        OP6_Enable,
        OP6_Value,
        OP6_Count,
        OP6_Value1,
        OP6_Value2,

        OP7_Enable,
        OP7_Value,
        OP7_Count,
        OP7_Value1,
        OP7_Value2,

        OP8_Enable,
        OP8_Value,
        OP8_Count,
        OP8_Value1,
        OP8_Value2,

        OP9_Enable,
        OP9_Value,
        OP9_Count,
        OP9_Value1,
        OP9_Value2,

        OP10_Enable,
        OP10_Value,
        OP10_Count,
        OP10_Value1,
        OP10_Value2,

        OP11_Enable,
        OP11_Value,
        OP11_Count,
        OP11_Value1,
        OP11_Value2,

        OP12_Enable,
        OP12_Value,
        OP12_Count,
        OP12_Value1,
        OP12_Value2,

        OP13_Enable,
        OP13_Value,
        OP13_Count,
        OP13_Value1,
        OP13_Value2,

        OP14_Enable,
        OP14_Value,
        OP14_Count,
        OP14_Value1,
        OP14_Value2,

        OP15_Enable,
        OP15_Value,
        OP15_Count,
        OP15_Value1,
        OP15_Value2,

        OP16_Enable,
        OP16_Value,
        OP16_Count,
        OP16_Value1,
        OP16_Value2,

        OP17_Enable,
        OP17_Value,
        OP17_Count,
        OP17_Value1,
        OP17_Value2,

        OP18_Enable,
        OP18_Value,
        OP18_Count,
        OP18_Value1,
        OP18_Value2,

        OP19_Enable,
        OP19_Value,
        OP19_Count,
        OP19_Value1,
        OP19_Value2,

        OP20_Enable,
        OP20_Value,
        OP20_Count,
        OP20_Value1,
        OP20_Value2,

        OP21_Enable,
        OP21_Value,
        OP21_Count,
        OP21_Value1,
        OP21_Value2,

        OP22_Enable,
        OP22_Value,
        OP22_Count,
        OP22_Value1,
        OP22_Value2,

        OP23_Enable,
        OP23_Value,
        OP23_Count,
        OP23_Value1,
        OP23_Value2,

        OP24_Enable,
        OP24_Value,
        OP24_Count,
        OP24_Value1,
        OP24_Value2,

        OP25_Enable,
        OP25_Value,
        OP25_Count,
        OP25_Value1,
        OP25_Value2,

        OP26_Enable,
        OP26_Value,
        OP26_Count,
        OP26_Value1,
        OP26_Value2,

        OP27_Enable,
        OP27_Value,
        OP27_Count,
        OP27_Value1,
        OP27_Value2,

        OP28_Enable,
        OP28_Value,
        OP28_Count,
        OP28_Value1,
        OP28_Value2,

        OP29_Enable,
        OP29_Value,
        OP29_Count,
        OP29_Value1,
        OP29_Value2,

        OP30_Enable,
        OP30_Value,
        OP30_Count,
        OP30_Value1,
        OP30_Value2,

        OP31_Enable,
        OP31_Value,
        OP31_Count,
        OP31_Value1,
        OP31_Value2,

        OP32_Enable,
        OP32_Value,
        OP32_Count,
        OP32_Value1,
        OP32_Value2,

        OP33_Enable,
        OP33_Value,
        OP33_Count,
        OP33_Value1,
        OP33_Value2,

        OP34_Enable,  // not exist (spare)
        OP34_Value,
        OP34_Count,
        OP34_Value1,
        OP34_Value2,

        OP35_Enable,  // not exist (spare)
        OP35_Value,
        OP35_Count,
        OP35_Value1,
        OP35_Value2,
    }
    public enum Result
    {
        FAIL,
        SUCCESS,
        EMPTY,
        DELETED,
        EXPIRED,
        UNAUTHORIZED,
        DATABASE_ERROR,
        DUPLICATION_USER,
        NOT_FOUND_DATETIME,
        DUPLICATION_CUSTOMER,
    }

    public enum Role
    {
        ADMIN_ROLE,
        DEVEL_ROLE,
        OPERATOR_ROLE,
        CUSTOMER_ROLE
    }

    enum ReadRecipeIndex
    {
        RECIPE = 0,
        CONTACT,
        PROTECT
    }
    public enum CurveDirection
    {
        Upward,
        Downward,
        Flat
    }
    public enum CaliApply
    {
        NotApply = 0,
        Apply
    }

    // 23.08.21 
    public enum ControlOption
    {
        PauseToStart = 1,
        Pause,
        Next,
        CaliStart_Cal_Check,
        CaliStart_Cal,
        CaliStart_Check,
        CaliPTS,
        CaliPause
    }

    public enum MeasureIndex
    {
        OpStatus = 0,
        Volt,
        PreVolt,
        Curr,
        Capa,
        BatTemp,
        OpMode,
        BdTemp,
        Fault,
        Time,
        StopCon,
        Cell_ID,
        Pv,          //interfatial resistance
        CellEffiency, // 23.12.07 pc에서 계산
        Vacuum,
    }

    public enum ResultViewIndex
    {
        Volt = 0,
        PreVolt,
        Curr,
        Capa,
        Time,
        OpMode,
        BatTemp,
        BdTemp,
        StopCon,
        Fault,
        Cell_ID,
    }

    public enum CResultViewIndex
    {
        Volt = 0,
        DeltaVolt,
        Curr,
        Capa,
        BatTemp,
        BdTemp,
        Fault,
        Time
    }

    public enum ResultIndex
    {
        Inserteddate,
        Stepno,
        Opmode,
        Stopc,
        Fault,
        Volt,
        Curr,
        Capa,
        Prevolt,
        Bdtemp,
        Battemp,
        Cell_ID,
    }

    public enum ChartLoadDataIndex
    {
        Volt = 0,
        Curr,
        Capa,
        PVolt,
        BdTemp,
        BatTemp
    }
    public enum ChartVisual
    {
        Volt = 0,
        Temp,
        Curr,
        Vacc
    }

    public enum ViewCheckList
    {
        Vacc = 0,
        Volt,
        Prevolt,
        Curr,
        Capa,
        BdTemp,
        BatTemp
    }

    public enum FMS_REQUEST_TYPE
    {
        Eqp_status = 0,
        Jig_rack_status,
        Ping,
        Manual_command
    }

    public enum StateStatusTabIndex
    {
        RealTimeChannel = 0,
        Maintenance,
        EquipmentManagement,
        PackML
    }

    public enum HV_STATUS_INDEX
    {
        None = 0,
        Stop,
        Ready,
        Run,
        Fault
    }

    public enum MODBUS_FUNCTION_INDEX
    {
        read = 0,
        writeCoil,
        writeWord,
        writeDword,
        readCoil
    }

    public class AlarmInfo
    {
        // fms - id, value, category value type int인데 example에는 string임, 일단 string으로
        public int ID { get; set; }              // 알람 ID
        public int value { get; set; }           // 알람 Value
        public int category { get; set; }        // 알람 Category
        public string timeEvent { get; set; }       // 알람 발생 시간 UTC, format : 2022-12-21t09:15:58.294z
        public string timeReset { get; set; }       // 알람 리셋 시간 UTC, format : 2022-12-21t09:15:58.294z
        public string active { get; set; }          // 알람 발생 여부 "Y", "N"
    }

    /// <summary>
    /// 네트워크 드라이브 에러코드 Class
    /// </summary>
    public class NETWORK_DRIVER_ERROR_CODE
    {
        public const int NO_ERROR = 0;
        public const int ERROR_NO_NET_OR_BAD_SERVER = 53;
        public const int ERROR_BAD_USER_OR_PASSWORD = 1326;
        public const int ERROR_ACCESS_DENIED = 5;
        public const int ERROR_ALREADY_ASSIGNED = 85;
        public const int ERROR_BAD_DEV_TYPE = 66;
        public const int ERROR_BAD_DEVICE = 1200;
        public const int ERROR_BAD_NET_NAME = 67;
        public const int ERROR_BAD_PROFILE = 1206;
        public const int ERROR_BAD_PROVIDER = 1204;
        public const int ERROR_BUSY = 170;
        public const int ERROR_CANCELLED = 1223;
        public const int ERROR_CANNOT_OPEN_PROFILE = 1205;
        public const int ERROR_DEVICE_ALREADY_REMEMBERED = 1202;
        public const int ERROR_EXTENDED_ERROR = 1208;
        public const int ERROR_INVALID_PASSWORD = 86;
        public const int ERROR_NO_NET_OR_BAD_PATH = 1203;
        public const int ERROR_INVALID_ADDRESS = 487;
        public const int ERROR_NETWORK_BUSY = 54;
        public const int ERROR_UNEXP_NET_ERR = 59;
        public const int ERROR_INVALID_PARAMETER = 87;
        public const int ERROR_MULTIPLE_CONNECTION = 1219;
    }

    public enum MES_REQUEST_TYPE
    {
        HOLDER_AUTHORIZATION = 0,
        RECIPE_INFORMATION,
        TRACEABILITY,
        INFEED,
        OUTFEED
    }


    public enum MES_OPERATION_INDEX
    {
        REST = 1,   //rest
        CC,         //cc charge
        CCCV,       //cccv charge
        DC,         //cc discharge 
        DCDV,       //cccv discharge
        DV,         //cccv discharge
        CV,          //cccv charge
        OCV
    }

    public enum MES_SETPOINT_INDEX
    {
        REST = 1,
        CC,
        CCCV,
        DC,
        DCDV,
        DV,
        CV
    }


    public enum RECIPE_INDEX
    {
        NONE = 0,
        CCCV_Charge,
        CC_Charge,
        CC_Discharge,
        CCCV_Discharge,
        OCV,
        Rest
    }
    public struct FAN_CONTROL
    {
        public int GroupEnable;
        public int BatteryAutoEnable;
        public int AmbientAutoEnable;
        public FAN_GROUP_DATA BatteryGroupData1;
        public FAN_GROUP_DATA BatteryGroupData2;
        public FAN_GROUP_DATA BatteryGroupData3;
        public FAN_GROUP_DATA AmbientGroupData1;
        public FAN_GROUP_DATA AmbientGroupData2;
        public int ControlListCnt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_FAN_CONTROL_LIST)]
        public string[] ControlList;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_FAN)]
        public int[] Manualvalue;
        public int AControlListCnt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_FAN_CONTROL_LIST)]
        public string[] AControlList;
    }

    public struct FAN_GROUP_DATA
    {
        public int SensorNumLow;
        public int SensorNumHigh;
        public int Condition;
    }

    public struct WATERCOOLING_CONTROL
    {
        public int AutoEnable;
        public int ControlListCnt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_WATERCOOLING_CONTROL_LIST)]
        public string[] ControlList;
        public int Manualvalue;
    }

    public struct COPYDATASTRUCT
    {
        public IntPtr DataHandle;
        public uint DataCount;

        [MarshalAs(UnmanagedType.LPStr)]
        public string Data;
    }

    // 24.10.30 timeline info test
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct TailInfo
    {
        public byte opmode; // 24.11.20 Tail Info 추가 Step Info - Opmode 추가
        public UInt32 data_cnt;
        public UInt32 start_address;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WriteTail
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_MAGIC_NUMBER)]
        public char[] magic_number;
        public timeb st_time;
        public timeb end_time;
        public byte total_step;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_RECIPE_STEP_CNT)]
        public TailInfo[] step;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WriteDataTotal
    {
        public WriteHead writehead;
        public TrayIdData trayiddata;
        public List<WriteData> writedata;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WriteHead
    {
        public byte version; // 24.01.03 version : 1 (분위기 온도 센서 추가)
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL_BIT)]
        public UInt32[] channel_bit;
    }

    public struct TrayIdData
    {
        public string trayId; // 80 Byte
        public string[] cellId; // 80 Byte
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WriteData
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_SMC_COUNT)]
        public float[] smc_Vacuum;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_SYSTEM_TEMP_CNT)] // 23.01.03 분위기 온도 센서 추가
        public float[] system_temp;
        public InsertedTimeData insertedtime;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public WriteChannelData[] data;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WriteChannelData
    {
        public byte step_num;
        public byte operation_mode;
        public byte stop_condition;
        public byte error_code;  // 23.07.07 fault-safety -> error로 통합 errorpack 문서 참고
        public byte complete;
        public byte cur_operation_mode;
        public int voltage;
        public int current;
        public int capacity;
        public int prevoltage;
        public Int16 board_temperature;
        public Int16 battery_temperature;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WriteData_Old
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_SMC_COUNT)]
        public float[] smc_Vacuum;
        public InsertedTimeData insertedtime;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public WriteChannelData[] data;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ContactResultDataTotal
    {
        public ContactResultHead writeChead;
        public List<ContactResultData> writeCdata;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ContactResultHead
    {
        public byte version;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL_BIT)]
        public UInt32[] channel_bit;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ContactResultData
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL_BIT)]
        public float[] smc_Vacuum;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_SYSTEM_TEMP_CNT)] // 23.01.03 분위기 온도 센서 추가
        public float[] system_temp;
        public InsertedTimeData insertedtime;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public ContactResultChannelData[] data;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ContactResultChannelData
    {
        public byte step_num;
        public byte operation_mode;
        public byte stop_condition;
        public byte error_code;
        public byte complete;
        public byte cur_operation_mode;
        public int voltage;
        public int current;
        public int capacity;
        //public int prevoltage;
        public int deltavoltage;
        public Int16 board_temperature;
        public Int16 battery_temperature;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct InsertedTimeData
    {
        public byte hour;
        public byte minute;
        public byte second;
        public UInt16 millisecond;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct IndexRange
    {
        public double start;
        public double end;
        public int start_index;
        public int end_index;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ChartIndexRange
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public IndexRange[] item;

    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct MESAlarmData
    {
        public string msg;          // msg - alarmtype(holder,recipe..) / boxindex / error code | error message | current time
        public string holderInfo; // 예정
        public string recipeInfo;
        public TraceabilityRequest traceData;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct AlarmPack
    {
        public ALARM_SOURCE source;
        public int index;
        public int id;
        public int value;
        public int category;
        public byte bay;
        public byte floor;
        public byte channel; //channel 번호
        public string fbs;
        public string description;
        public string troubleshooting;
        public DateTime occur_time; //발생 시간
        public DateTime clear_time; //알람 제거 시간
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ControlCommandData
    {
        public CONTROL_COMMAND cmd;
        public float data;
    }


    #region Manual_Port_AddressMap
    public struct Manual_Port_AddressMap_Connect
    {
        public int PCS_Heartbeat;
        public int PLC_Heartbeat;
    }
    public struct Manual_Port_AddressMap_Input
    {
        public bool SystemOnSw_Power; // OP panel system on S/W (Power box)
        public bool SystemOffSw_Power; // OP panel system off S/W (Power box)
        public bool SystemOnSw_Jig; // OP panel system on S/W (Jig unit)
        public bool SystemOffSw_Jig; // OP panel system off S/W (Jig unit)
        public bool MainCdaPressure; // Main CDA pressure sensor
        public bool ShutterUp; // Tray loading shutter up1
        public bool ShutterDown; // Tray loading shutter down1
        public bool ForkDetect; // Fork detection sensor
        public bool TrayDetectIn; // Tray detection in sensor
        public bool TrayDetectOut; // Tray detection out sensor
        public bool TrayDetectWrong1; // Tray detection wrong1 sensor
        public bool TrayDetectWrong2; // Tray detection wrong2 sensor
        public bool TrayType1; // Tray type1 sensor
        public bool TrayType2; // Tray type2 sensor
        public bool TrayType3; // Tray type3 sensor
        public bool TrayAlignCylBwd_Inlet1; // Tray align cylinder1 backward sensor (Side Inlet1)
        public bool TrayAlignCylFwd_Inlet1; // Tray align cylinder1 forward sensor (Side Inlet1)
        public bool TrayAlignCylBwd_Center1; // Tray align cylinder2 backward sensor (Center1)
        public bool TrayAlignCylFwd_Center1; // Tray align cylinder2 forward sensor (Center1)
        public bool TrayAlignCylBwd_Inlet2; // Tray align cylinder5 backward sensor (Side Inlet2)
        public bool TrayAlignCylFwd_Inlet2; // Tray align cylinder5 forward sensor (Side Inlet2)
        public bool TrayAlignCylBwd_Center2; // Tray align cylinder3 backward sensor (Center2)
        public bool TrayAlignCylFwd_Center2; // Tray align cylinder3 forward sensor (Center2)
        public bool TrayAlignCylBwd_Outlet; // Tray align cylinder4 backward sensor (Side outlet)
        public bool TrayAlignCylFwd_Outlet; // Tray align cylinder4 forward sensor (Side outlet)
        public bool TrayShiftBwd; // Tray Shift Backword Sensor
        public bool TrayShiftFwd; // Tray Shift Forword Sensor
        public bool GpsMcbOnState_Power; // GPS MCB on state (Power box)
        public bool GpsMcbIndicatorState_Power; // GPS Status Indicator MCB State (Power box)
        public bool GpsRcboLEDState_Power; // GPS LED Light RCBO State (Power box)
        public bool GpsMcbCoolingFanState_Power; // GPS Cooling Fan MCB State (Power box)
        public bool GpsMcbTempCtrlState_Power; // GPS Temperature Control MCB State (Power box)
        public bool UpsMcbIndicatorState_Power; // UPS Status Indicator MCB State (Power Box)
        public bool UpsRcboSoketOutletState_Power; // UPS Socket Outlet RCBO State (Power Box)
        public bool UpsSafetyDC24VSmpsState_Power; // UPS Safety DC24V SMPS MCB State (Power Box)
        public bool SafetySmpsState_Power; // Safety SMPS state (Power box)
        public bool McbSafetyDC24VState_Power; // Safety DC24V MCB State (Power box)
        public bool McbPLCOutputDC24VState_Power; // PLC Output DC24V MCB State (Power box)
        public bool McbHmiDC24VState_Power; // HMI DC24V MCB State (Power box)
        public bool McbAmbientFanDC24VState_Power; // Chamber Ambient Fan DC24V MCB State (Power box)
        public bool GpsRcboLEDState_Remote; // GPS LED Light RCBO State (Remote box)
        public bool GpsMcbCoolingFanState_Remote; // GPS Cooling Fan MCB State (Remote box)
        public bool GpsMcbTempCtrlState_Remote; // GPS Temperature Control MCB State (Remote box)
        public bool GpsMcbAmbientSmpsState_Remote; // GPS Ambient Fan SMPS MCB State (Remote box)
        public bool GpsAmbientFanSmpsState_Remote; // GPS Ambient Fan SMPS State (Remote box)
        public bool McbAmbientFanDC24VState_Remote; // Ambient Fan DC24V MCB State (Remote box)
        public bool UpsRcboSocketOutletState_Remote; // UPS Socket Outlet RCBO State (Remote box)
        public bool GpsMcbOnState_Main; // GPS MCB on state (Main box)
        public bool GpsMcbRcdState_Main; // GPS MCB RCD state (Main box)
        public bool GpsMcbSpdState_Main; // GPS MCB SPD state (Main box)
        public bool GpsMcbIndicatorState_Main; // GPS Status Indicator MCB State (Main box)
        public bool GpsRcboLedState_Main; // GPS LED Light RCBO State (Main box)
        public bool GpsMcbCoolingFanState_Main; // GPS Cooling Fan MCB State (Main box)
        public bool GpsMcbPowerMeterState_Main; // GPS Power Meter 400V MCB State (Main box)
        public bool GpsMcbPowerMeterCtrlState_Main; // GPS Power Meter Control MCB State (Main box)
        public bool GpsMcbTempCtrlState_Main; // GPS Temperature Control MCB State (Main box)
        public bool UpsMcbSpdState_Main; // UPS MCCB RCD State (Main box)
        public bool UpsMcbIndicatorState_Main; // UPS Status Indicator MCB State (Main box)
        public bool UpsMcbHub24VSmpsState_Main; // UPS Hub DC24V SMPS MCB State (Main box)
        public bool UpsMcbGw24VSmpsState_Main; // UPS Gateway DC24V SMPS MCB State (Main box)
        public bool UpsRcboSoketOutletState_Main; // UPS Socket Outlet RCBO State (Main box)
        public bool HubSmpsState_Main; // Hub SMPS state (Main box)
        public bool GwSmpsState_Main; // Gateway SMPS state (Main box)
        public bool HubMcbDC24VState_Main; // Hub DC24V MCB State (Main box)
        public bool Gw1McbDC24VState_Main; // Gateway [1] DC24V MCB State (Main box)
        public bool Gw2McbDC24VState_Main; // Gateway [2] DC24V MCB State (Main box)
        public bool HubState_Main; // Hub state (Main box)
        public bool TempState_Power; // Temp 40c State (Power box)
        public bool TempState_Remote; // Temp 40c State (Remote box)
        public bool TempState_Main; // Temp 40c State (Main box)
        public bool DoorOpenState_PowBox; // Door open state (Power box)
        public bool DoorOpenState_Remote; // Door open state (Remote box)
        public bool DoorOpenState_Main; // Door open State (Main Box)
        public bool EmsSw_Power; // OP panel EMS S/W (Power box)
        public bool EmsSw_Jig; // OP panel EMS S/W (Jig unit)
        public bool ModeLocal1_Jig; // Mode(Product) selection S/W (Jig unit)
        public bool ResetSw_Power; // OP panel reset S/W (Power box)
        public bool ModeLocal2_Jig; // Mode(Maint.) selection S/W (Jig unit)
        public bool ResetSw_Jig; // OP panel reset S/W (Jig unit)
        public bool MainCdaPressureOpen1; // Main CDA residual pressure open1
        public bool AutoDamperOnFeedback1; // Auto damper on feedback1
        public bool PowerOff_Power; // Power off (Power box)
        public bool MainCdaPressureOpen2; // Main CDA residual pressure open2
        public bool AutoDamperOnFeedback2; // Auto damper on feedback2
        public bool SafetyDoorLockCenter; // Safety door lock (Center)
        public bool SafetyDoorLockSide; // Safety door lock (Side)
        public bool DoorCoolFanRun1_Power; // Door Cooling Fan [1] Run State (Power box)
        public bool DoorCoolFanRun2_Power; // Door Cooling Fan [2] Run State (Power box)
        public bool DoorCoolFanRun1_Remote; // Door Cooling Fan [1] Run State (Remote box)
        public bool DoorCoolFanRun2_Remote; // Door Cooling Fan [2] Run State (Remote box)
        public bool DoorCoolFanRun1_Main; // Door Cooling Fan [1] Run State (Main box)
        public bool DoorCoolFanRun2_Main; // Door Cooling Fan [2] Run State (Main box)
        public bool AmbientInletFan1_Chamber; // Chamber Ambient Inlet Fan [1] Run State
        public bool AmbientInletFan2_Chamber; // Chamber Ambient Inlet Fan [2] Run State
        public bool AmbientInletFan3_Chamber; // Chamber Ambient Inlet Fan [3] Run State
        public bool AmbientOutlentFan1_Chamber; // Chamber Ambient Outlet Fan [1] Run State
        public bool AmbientOutlentFan2_Chamber; // Chamber Ambient Outlet Fan [2] Run State
        public bool AmbientOutlentFan3_Chamber; // Chamber Ambient Outlet Fan [3] Run State
        public bool HandHMI_Connected; // HandHMI Connected (Not actual input)
    }
    public struct Manual_Port_AddressMap_Output
    {
        public bool ShutterCtrl; // Shutter
        public bool AlignSideCtrl; // Align Side
        public bool AlignFrontCtrl; // Align Front
        public bool TrayShiftCtrl; // DMC Supply Pipe Y Cylinder
        public bool DoorCenterCtrl; // Door Center
        public bool DoorSideCtrl; // Door Side
        public bool DamperCtrl; // Damper
        public bool SignalTowerLamp1_Solid; // Signal Tower Lamp (red)
        public bool SignalTowerLamp2_Solid; // Signal Tower Lamp (yellow)
        public bool SignalTowerLamp3_Solid; // Signal Tower Lamp (green)
        public bool SignalTowerLamp4_Solid; // Signal Tower Lamp (blue)
        public bool SignalTowerLamp5_Solid; // Signal Tower Lamp (White)
        public bool Buzzer; // Buzzer
        public bool ResetSwitchLamp; // Reset switch Lamp
        public bool SystemOffSwitchLamp; // System off switch Lamp
        public bool AlarmLamp; // Alarm Lamp
        public bool E_STOP; // Emergency Stop from PCS
        public bool SignalTowerLamp1_Blink; // Signal Tower Lamp (red)
        public bool SignalTowerLamp2_Blink; // Signal Tower Lamp (yellow)
        public bool SignalTowerLamp3_Blink; // Signal Tower Lamp (green)
        public bool SignalTowerLamp4_Blink; // Signal Tower Lamp (blue)
        public bool SignalTowerLamp5_Blink; // Signal Tower Lamp (White)
        public bool Interlock_Bypass; // Bypass PLC Interlock
    }
    public struct Manual_Port_AddressMap_Interlock
    {
        public ushort AlignSideFWD_Interlock;
        public ushort AlignSideBWD_Interlock;
        public ushort AlignFrontFWD_Interlock;
        public ushort AlignFrontBWD_Interlock;
        public ushort TrayShiftFWD_Interlock;
        public ushort TrayShiftBWD_Interlock;
        public ushort ShutterOpen_Interlock;
        public ushort ShutterClose_Interlock;
        public ushort SafetyDoor_Interlock;
    }

    public struct Manual_Port_AddressMap_Cell_Status_PCS
    {
        public bool Cell1_Status;   // Cell1 NG Status
        public bool Cell2_Status;
        public bool Cell3_Status;
        public bool Cell4_Status;
        public bool Cell5_Status;
        public bool Cell6_Status;
        public bool Cell7_Status;
        public bool Cell8_Status;
        public bool Cell9_Status;
        public bool Cell10_Status;
        public bool Cell11_Status;
        public bool Cell12_Status;
        public bool Cell13_Status;
        public bool Cell14_Status;
        public bool Cell15_Status;
        public bool Cell16_Status;
        public bool Cell17_Status;
        public bool Cell18_Status;
        public bool Cell19_Status;
        public bool Cell20_Status;
        public bool Cell21_Status;
        public bool Cell22_Status;
        public bool Cell23_Status;
        public bool Cell24_Status;
        public bool Cell25_Status;
        public bool Cell26_Status;
        public bool Cell27_Status;
        public bool Cell28_Status;
        public bool Cell29_Status;
        public bool Cell30_Status;
        public bool Cell31_Status;
        public bool Cell32_Status;
        public bool Cell33_Status;
        public bool Cell34_Status;
        public bool Cell35_Status;
        public bool Cell36_Status;
        public bool Cell37_Status;
        public bool Cell38_Status;
        public bool Cell39_Status;
        public bool Cell40_Status;
        public bool Cell41_Status;
        public bool Cell42_Status;
        public bool Cell43_Status;
        public bool Cell44_Status;
        public bool Cell45_Status;
        public bool Cell46_Status;
        public bool Cell47_Status;
        public bool Cell48_Status;
        public bool Cell49_Status;
        public bool Cell50_Status;
        public bool Cell51_Status;
        public bool Cell52_Status;
        public bool Cell53_Status;
        public bool Cell54_Status;
        public bool Cell55_Status;
        public bool Cell56_Status;
        public bool Cell57_Status;
        public bool Cell58_Status;
        public bool Cell59_Status;
        public bool Cell60_Status;
        public bool Cell61_Status;
        public bool Cell62_Status;
        public bool Cell63_Status;
        public bool Cell64_Status;
        public bool Cell65_Status;
        public bool Cell66_Status;
        public bool Cell67_Status;
        public bool Cell68_Status;
        public bool Cell69_Status;
        public bool Cell70_Status;
        public bool Cell71_Status;
        public bool Cell72_Status;
    }

    public struct Manual_Port_AddressMap_Cell_Status_PLC
    {
        public bool Cell1_Status;   // Cell1 NG Status
        public bool Cell2_Status;
        public bool Cell3_Status;
        public bool Cell4_Status;
        public bool Cell5_Status;
        public bool Cell6_Status;
        public bool Cell7_Status;
        public bool Cell8_Status;
        public bool Cell9_Status;
        public bool Cell10_Status;
        public bool Cell11_Status;
        public bool Cell12_Status;
        public bool Cell13_Status;
        public bool Cell14_Status;
        public bool Cell15_Status;
        public bool Cell16_Status;
        public bool Cell17_Status;
        public bool Cell18_Status;
        public bool Cell19_Status;
        public bool Cell20_Status;
        public bool Cell21_Status;
        public bool Cell22_Status;
        public bool Cell23_Status;
        public bool Cell24_Status;
        public bool Cell25_Status;
        public bool Cell26_Status;
        public bool Cell27_Status;
        public bool Cell28_Status;
        public bool Cell29_Status;
        public bool Cell30_Status;
        public bool Cell31_Status;
        public bool Cell32_Status;
        public bool Cell33_Status;
        public bool Cell34_Status;
        public bool Cell35_Status;
        public bool Cell36_Status;
        public bool Cell37_Status;
        public bool Cell38_Status;
        public bool Cell39_Status;
        public bool Cell40_Status;
        public bool Cell41_Status;
        public bool Cell42_Status;
        public bool Cell43_Status;
        public bool Cell44_Status;
        public bool Cell45_Status;
        public bool Cell46_Status;
        public bool Cell47_Status;
        public bool Cell48_Status;
        public bool Cell49_Status;
        public bool Cell50_Status;
        public bool Cell51_Status;
        public bool Cell52_Status;
        public bool Cell53_Status;
        public bool Cell54_Status;
        public bool Cell55_Status;
        public bool Cell56_Status;
        public bool Cell57_Status;
        public bool Cell58_Status;
        public bool Cell59_Status;
        public bool Cell60_Status;
        public bool Cell61_Status;
        public bool Cell62_Status;
        public bool Cell63_Status;
        public bool Cell64_Status;
        public bool Cell65_Status;
        public bool Cell66_Status;
        public bool Cell67_Status;
        public bool Cell68_Status;
        public bool Cell69_Status;
        public bool Cell70_Status;
        public bool Cell71_Status;
        public bool Cell72_Status;
    }

    public struct Manual_Port_AddressMap_Setting
    {
        public bool StateChangeInProgress;
        public bool UnitModeRequested;
        public bool UnitModeChangeInProgress;
        public int UnitModeCurrent; //Mode Index
        public int StateCurrent;    //NVStateData(PACKML)
        public int StateRequested;  //NVStateData
    }
    #endregion
    public struct Cal_Ad_Da_Diff
    {
        public double min_ad;
        public double min_da;
        public double max_ad;
        public double max_da;
        public double avg_ad;
        public double avg_da;
        public double sum_ad;
        public double sum_da;
        public double avg_cnt;
        public double deviation_ad; // ad 편차
        public double deviation_da; // da 편차
        public double stdev_ad;
        public double stdev_da;
    }

    public struct StepResultChannelData
    {
        public string time;
        public int stop_cond;
        public int error_code;
        public double voltage;
        public double current;
        public double capacity;
        public double pmvoltage;
        public double board_temp;
        public double battery_temp;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct StepResultData
    {
        public int opmode;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public StepResultChannelData[] ch;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ResultData
    {
        public int bay;
        public int floor;
        public DateTime start;
        public DateTime end;
        public string trayid;
        public string rcpid;
        public int step_count;
        public int step_index;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public StepResultData[] step;
    }

    class DefineClass
    {
        public const string RECIPE_EXTENSION = ".ini";
        public const string CONFIG_EXTENSION = ".txt";

        public const int MAX_TRAYID_LENGTH = 32;
        public const int MAX_CELLID_LENGTH = 32;
        public const int MAX_RCPID_LENGTH = 32;
    }


    class PLCInfo
    {
        public BAY_CONNECT_STATE connect { get; set; }
        public string ip { get; set; }

    }

    public class PLCWriteData
    {
        public int type { get; set; }
        public ushort setAddress { get; set; }
        public object data { get; set; }
    }

    public class GlobalClass
    {
        public const int MQTT_RETRY_LIMIT = 3;

        public const int MAX_BOX_CNT = 78; // 24.03.06 150 -> 30 변경

        public const int WireOpenValue = 3300;
        public const int WireErrorValue = 100;
        private static object index_lock = new object();
        private static Int32 CurrentChamberIndex = -1;
        public static Int32 GetChamberIndex()
        {
            lock (index_lock)
            {
                return CurrentChamberIndex;
            }
        }
        public static void SetChamberIndex(int index)
        {
            lock (index_lock)
            {
                CurrentChamberIndex = index;
            }
        }

        public static ChamberProcessClass[] Chamber = new ChamberProcessClass[MAX_BOX_CNT];

        private static object mes_lock = new object();
        public static void SetFMSStatus(bool connect)
        {
            lock (fms_lock)
            {
                FMSConnect = connect;
            }
        }

        private static object fms_lock = new object();
        public static void SetMESStatus(bool connect)
        {
            lock (mes_lock)
            {
                MESConnect = connect;
            }
        }
        public static bool MESConnect = false;
        public static bool FMSConnect = false;
        // FBS
        public static string FBS_FCS = "F1.F1.PX3.PFC101"; // 1공장 기준 FCS FBS 코드로 일단 사용 24.03.13
        public static string FBS_POWER_METER = ".AK1.JIT1";
        public static string FBS_FA2_PRECHARGE = "F1.F2.PX.PPM";
        public static string FBS_PLC_CPU = ".LC1.KEB1";
        public static string FBS_POWER_SYSTEM = ".QA"; // QA101,201,301 ... 501 - 1~5F
        public static string FBS_POWER_MODULE = ".QAC"; // QAC101,201,301 ... 501 - 1~5F
        public static string FBS_POWER_CHANNEL = ".BUA";
        public static int FBS_Bay_Offset = 18; // 19 부터 시작

        #region Monitoring Color
        public const double Color_VoltMin_Val = 0;
        public const double Color_VoltMid_Val = 3000;
        public const double Color_VoltMax_Val = 4500;
        public const double Color_CurrMin_Val = 0;
        public const double Color_CurrMid_Val = 40000;
        public const double Color_CurrMax_Val = 100000;
        public const double Color_TempMin_Val = 0;
        public const double Color_TempMid_Val = 40;
        public const double Color_TempMax_Val = 100;
        public const string Color_VoltStart_Col = "#F9CE06";
        public const string Color_VoltMid_Col = "#06CEF9";
        public const string Color_VoltEnd_Col = "#87cefa";
        public const string Color_CurrStart_Col = "#00FF80";
        public const string Color_CurrMid_Col = "#80FF00";
        public const string Color_CurrEnd_Col = "#FFFF80";
        public const string Color_TempStart_Col = "#87cefa";
        public const string Color_TempMid_Col = "#00FF40";
        public const string Color_TempEnd_Col = "#fd7b6f";
        #endregion

        public static bool m_bContactSensorCheck = false; // 25.09.25 제이스텍 선행기 컨택 센서로 체크
        //public static bool m_bTickUpLimitCountOk = false; //제이스텍 선행기 틱 카운트 사용유무
        public static bool MainCtl_allChStop = false; //제이스텍 선행기 메인화면 전체 채널 상태 확인
        //public static bool IsCellIdSet = false; //제이스텍 선행기 셀ID 선택 유무
        public static string JasTechTrayID = string.Empty; //제이스텍 선행기 메인컨트롤 트레이ID
        public static string JasTechEquipCode = string.Empty; //제이스텍 선행기 메인컨트롤 장비코드
        public static string JasTechCycleCode = string.Empty; //제이스텍 선행기 메인컨트롤 공정코드
        public static string[] JastTechCellIds = new string[MAX_CHANNEL]; //제이스텍 선행기 셀아이디
        public static bool autoSeqErrorCheck = false; //제이스텍 오토시퀀스 중 에러 확인용
        
        public const int PLC_HEARTBEAT_ALARM_INDEX = 256;

        public const int PLC_INTERLOCK_ALARM_BUFFER = 1000;

        public const int resultDgvWidth = 100;
        public const int contactDgvWidth = 149;

        public const int PLC_RETRY_COUNT = 5;

        public const int MAX_FAN_GROUP = 5;
        public static int BOX_COUNT = 54;
        public static int BAY_COUNT = 9;
        public static int FLOOR_COUNT = 6;

        public const float MAX_GSP1 = 5000;
        public const float MAX_GSP2 = 5000;
        public const float MAX_GSP3 = 88000; // 25.01.08 120A 대응 변경요청, 최대 10% 마진 - 안준영선임 -> 250609 안전상의 이유로 80A로 다시변경
        public const float MAX_GSP4 = 88000;
        public const float MAX_GSP5 = 1000000;
        public const float MAX_GSP6 = 1000000;
        public const float MAX_GSP7 = 200;
        public const float MAX_GSP8 = 200;
        public const float MAX_GSP9 = 100000; // 미정
        //( PV - cell voltage )/current
        public const float MAX_GSP10 = 5000;
        public const float MAX_GSP11 = 5000;
        public const float MAX_GSP12 = 5000;
        public const float MAX_GSP13 = 10000000; // 24.09.19 limit 변경 100만 -> 1000만
        public const float MAX_GSP14 = 100;
        public const float MAX_GSP15 = 100;

        public const float MAX_CONTACT_CURR = 132000;
        public const float MAX_CONTACT_VOLT = 5000;
        public const int MAX_CONTACT_TIME = 10000;

        public const float MIN_RECIPE_VACUUM = -100;



        public static bool[] JobSetEnable = new bool[MAX_CHANNEL];
        public static string[,] rcp_buffer = new string[MAX_RECIPE_STEP_CNT, MAX_RECIPE_LIST]; // rcp step copy paste용 변수

        // 24.09.10 nozzle count load buffer - yth
        public static int[,] nozzleCnt_buffer = new int[MAX_BAY_CNT, MAX_FLOOR_CNT]; // xml 파일 사용해야 하는 경우 사용, PLC 정상동작 시 삭제

        public const int SafetyRemove = 2;

        public const int SafetyMaxIndex = 130;
        public static int JigFlowComlete = 0; // 0 : stop, 1:run, 2: end, 3:pass, 4: fail
        public static string LeakCheckResult = "Stop";
        public static bool VaccTestStop = false;

        public const int MAX_FLOOR_CNT = 6;
        public const int MAX_BAY_CNT = 14;
        public const int modbusPort = 502;
        //public const int modbusPort = 503;
        public static ushort modbusReadLength = 261;
        public static ushort modbusCoilLength = 7; // read, write, bool (21)
        public static ushort modbusWordLength = 30; // read, write, dummyread, dummywrite (120)
        public static ushort modbusDWordLength = 60; // read, write (120) - total:261

        public static ushort modbusReadStep1Length = 80; // coil r/w, word r/w - 74
        public static ushort modbusReadStep2Length = 120; // dword r/w - 120
        public static ushort modbusReadStep3Length = 60; // word(dummy) r/w - 60

        public static ushort s7CoilLength = 100;
        public static ushort s7WordLength = 30;
        public static ushort s7DwordLength = 30;
        public static ushort s7WriteUnitLength = 261;

        //test
        public static ushort modbusReadStep1LengthT = 1; // coil r/w, word r/w - 74
        public static ushort modbusReadStep2LengthT = 10; // dword r/w - 120
        public static ushort modbusReadStep3LengthT = 24; // word(dummy) r/w - 60
        public static ushort modbusReadStep4LengthT = 16; // word(dummy) r/w - 60

        public static ushort modbusWriteCoilLength = 44; // coil r/w, word r/w - 74
        //public static ushort modbusWriteStep1LengthT = 4; // coil r/w, word r/w - 74
        public static ushort modbusWriteStep1LengthT = 7; // coil r/w, word r/w - 74
        //public static ushort modbusWriteStep2LengthT = 2; // dword r/w - 120
        public static ushort modbusWriteStep2LengthT = 30; // dword r/w - 120
        //public static ushort modbusWriteStep3LengthT = 12; // word(dummy) r/w - 60
        public static ushort modbusWriteStep3LengthT = 60; // word(dummy) r/w - 60

        public static int init_bay = 1;
        public static int init_floor = 1;
        public static int current_floor = 1;
        public static bool TESTMODE = false;
        public const string KEY = "03138131";
        public const string MASTER_IP = "127.0.0.1";
        public const string PLC_IP = "127.0.0.2";
        //public static bool USED_SIGNALR = true;
        public static Color COLOR_BACKGROUND = Color.White;
        public static Color COLOR_BANNER = Color.FromArgb(41, 41, 41);
        public static Color COLOR_SUBBANNER = Color.FromArgb(78, 78, 78);

        public static Color COLOR_EMPTY = Color.LightGray;

        public static Color COLOR_NORMAL = Color.Green;
        public static Color COLOR_STOP = Color.Red;
        public static Color COLOR_WARNING = Color.Orange;
        public static Color COLOR_IDLE = Color.Blue;

        // Northvolt PackML – State Machine Mapping and Definition 1.0.pdf 참고하여 STATE COLOR 추가 필요
        // IDLE-COMPLETE-STOPPED(BLUE), EXECUTE(GREEN), HELD-ABORTED(RED), SUSPENDED(ORANGE)
        public static Color STATE_COLOR_NORMAL = Color.White;
        public static Color STATE_COLOR_IDLE = Color.Blue;
        public static Color STATE_COLOR_COMPLETE = Color.Blue;
        public static Color STATE_COLOR_STOPPED = Color.Blue;
        public static Color STATE_COLOR_EXECUTE = Color.Green;
        public static Color STATE_COLOR_HELD = Color.Red;
        public static Color STATE_COLOR_ABORTED = Color.Red;
        public static Color STATE_COLOR_SUSPENDED = Color.Orange;

        public static Color COLOR_BLACK = Color.Black;
        public static Color COLOR_GREEN = Color.Green;
        public static Color COLOR_WHITE = Color.White;

        public static Color COLOR_PACKML_BLUE = System.Drawing.ColorTranslator.FromHtml("#3ba5dd");
        public static Color COLOR_PACKML_RED = System.Drawing.ColorTranslator.FromHtml("#fd8f80");
        public static Color COLOR_PACKML_GREEN = System.Drawing.ColorTranslator.FromHtml("#a2d877");
        public static Color COLOR_PACKML_ORANGE = System.Drawing.ColorTranslator.FromHtml("#fcc472");
        public static Color COLOR_PACKML_YELLOW = System.Drawing.ColorTranslator.FromHtml("#ffff00");

        public const int MAX_USERCONFIG_ENABLE_MAX = 12;

        public const int MAX_SYSTEM_BATTEMP = 6;
        public const int MAX_TEMP_CNT = 102;
        public const int MAX_FAN = 24; // 24.07.22 변경 - Cell Fan(18개) + Ambient Fan(8개) = 26개.  총 2개 추가됨 // 24.09.09 원복 - Ambient Fan 추가된 2개 Fan - PLC 제어, On/Off/Fault만 표시 - yth

        public const int FAN_GROUP_CNT = 5;
        public const int FAN_GROUP_INSERT_CNT = 6;
        public const int MAX_BATTERY_FAN = 18; // 24.07.03 FA2에서 가져옴
        public const int MAX_AMBIENT_FAN = 6; // 24.07.22 변경 - Cell Fan(18개) + Ambient Fan(8개) = 26개.  총 2개 추가됨 // 24.09.09 원복 - Ambient Fan 추가된 2개 Fan - PLC 제어, On/Off/Fault만 표시 - yth
        public const int MAX_AMBIENT_TEMP = 8; // 25.01.17 선행기 Ambient온도센서 2개 추가(워터쿨링 IN/OUT 용) 6->8
        public const int MAX_CHANNEL = 96; //제이스텍 96, sfa 72
        public const int MAX_CHANNEL_BOARD = 24; //제이스텍 24, sfa 18
        public const int MAX_SMC = 3;
        public const int MAX_FAN_CNT = 36;


        public const int MAX_TAIL_LENGTH = 929;
        public const int MAX_MAGIC_NUMBER = 4;

        public const int MAX_RECIPE_STEP_CNT = 100; // 23.12.09 max count 변경 200->100
        public const int MAX_DATAS_NUM_CNT = 2000000000;
        public const int MAX_FAN_STEP = 100;
        public const int MAX_HV_CNT = 12; //제이스텍 12, sfa 9
        public static string USER_AGENT = "684ea931-0cf2-4d9f-a9a9-7427695105ab";
        public static int skip_index = 0;

        public static int servo_set = 0;

        public static string RECIPE_VERSION = "3"; // 3: mv변경

        public const int PLC_INTERLOCK_ALARM = 105;

        public const int MAX_PLC_ALARM = 250;
        public const int MAX_PLC_MODBUS_ALARM = 101; // interlock 2,3 - 101번으로 사용(fcs영역) 추가
        public const int MAX_OLD_CONTACT_LIST = 9;

        public const int MAX_CONTACT_LIST = 9;

        public const int MAX_RECIPE_SETVALUE = 9; // 251020 기존 8에서 stop capa 추가로 인해 9로 변경


        public const int MAX_OPERATION_PROTECTION_LIST = 25;

        //public const int MAX_GLOBAL_PROTECTION_LIST = 23;
        public const int MAX_GLOBAL_PROTECTION_LIST = 21; // 24.03.19 GSP 14,15 제외 - 알렉스 요청(fat 기간 중), 추 후 추가 예정(GSP22,23으로)
        //public const int MAX_PROTECTION_LIST = 15;
        public const int MAX_PROTECTION_LIST = 15;
        // 24.03.19 GSP 14,15 제외 - 알렉스 요청(fat 기간 중), 추 후 추가 예정(GSP22,23으로)
        public const int MAX_MES_PROTECTION_LIST = 13;
        public const int MAX_MES_CONTACT_LIST = 8;
        public const int MAX_RECIPE_LIST = 179; // 8(start volt, stop capa, rest time 삭제 - 프로토콜 까지) + 140 -> 251020 기존 178에서 stop capa 추가로 인해 179로 변경


        public const int MAX_PROCESS_TYPE_CNT = 36;
        public const int MAX_PROCESS_NO_CNT = 100;

        public const string SERVO_VALVE_ON = "10001";
        public const string SERVO_VALVE_OFF = "10002";

        public const int MAX_FAN_CONTROL_LIST = 8;
        public const int MAX_WATERCOOLING_CONTROL_LIST = 8;

        public const int MAX_SMC_COUNT = 3;
        public const int MAX_CHANNEL_BIT = 3;
        public const int MAX_SMC_CNT = 3;
        public const int MAX_SYSTEM_TEMP_CNT = 6;
        public const int MAX_COMPRESS_FILE_LENGTH = 4;

        public const int MAX_CAL_SET_POINT = 5; // real  time count
        public const int MAX_CAL_CURRENT_POINT = 10;  // ?
        // 24.03.07 Volt cali 5,check 5, Curr cali 15, check 5
        public const int MAX_CAL_VOLTAGE_RANGE_COUNT = 1;
        public const int MAX_CAL_CURRENT_RANGE_COUNT = 3;
        public const int MAX_CAL_VOLT_CALI_POINT = 30;
        public const int MAX_CAL_VOLT_CHECK_POINT = 30;
        public const int MAX_CAL_CURRENT_CHARGE_CALI_POINT = 30; // charge(30) + discharge(30)
        public const int MAX_CAL_CURRENT_DISCHARGE_CALI_POINT = 30; // charge(30) + discharge(30)
        public const int MAX_CAL_CURRENT_TOTAL_CALI_POINT = MAX_CAL_CURRENT_CHARGE_CALI_POINT + MAX_CAL_CURRENT_DISCHARGE_CALI_POINT;
        public const int MAX_CAL_CURRENT_CHARGE_CHECK_POINT = 30;
        public const int MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT = 30;
        public const int MAX_CAL_CURRENT_TOTAL_CHECK_POINT = MAX_CAL_CURRENT_CHARGE_CHECK_POINT + MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT;

        public const int MAX_CAL_VOLT_RANGE_COUNT = 1;
        public const int MAX_CAL_CURR_RANGE_COUNT = 3;

        // 24.04.18 limit 추가 - 24.04.04 10:35 문두현과장 메일 참고
        public const double VOLT_RANGE1_LOW_LIMIT = -1;
        public const double VOLT_RANGE1_HIGH_LIMIT = 5000;

        public const double CURR_CALI_RANGE1_LOW_LIMIT = 50000;
        public const double CURR_CALI_RANGE1_HIGH_LIMIT = 80000;
        public const double CURR_CALI_RANGE2_LOW_LIMIT = 25000;
        public const double CURR_CALI_RANGE2_HIGH_LIMIT = 50000;
        public const double CURR_CALI_RANGE3_LOW_LIMIT = 0;
        public const double CURR_CALI_RANGE3_HIGH_LIMIT = 25000;

        public const double CURR_CHECK_RANGE1_LOW_LIMIT = 50001;
        public const double CURR_CHECK_RANGE1_HIGH_LIMIT = 80000;
        public const double CURR_CHECK_RANGE2_LOW_LIMIT = 25001;
        public const double CURR_CHECK_RANGE2_HIGH_LIMIT = 50000;
        public const double CURR_CHECK_RANGE3_LOW_LIMIT = 0;
        public const double CURR_CHECK_RANGE3_HIGH_LIMIT = 25000;

        // 24.02.30 10->2개로 변경
        public const int MAX_CAL_SHUNT_POINT = 2;


        public static string StageNo = "001";

        public const int PLC_DELAY = 200;

        public const int MAX_GRADE_OBJECT = 30;

        public static List<UserAccountData> UserAccountInfo = new List<UserAccountData>();
        public static List<UserAccountGrade> UserAccountGradeInfo = new List<UserAccountGrade>();
        public static Queue<ALARM_STATE> PCSAlarmsQueue = new Queue<ALARM_STATE>();
        public static List<AlarmPack> PCSAlarms = new List<AlarmPack>();

        private static object PCSAlarms_lock = new object();

        public static MQTTClientClass mqtt_client { get; set; }

        public static void PCSAlarmsAdd(ALARM_CODE alarm_index, DateTime dt)
        {
            lock (PCSAlarms_lock)
            {
                AlarmPack alarm = new AlarmPack();
                alarm.occur_time = dt;
                alarm.index = (int)alarm_index;
                alarm.source = ALARM_SOURCE.PCS;
                if (DescriptionClass.ALARM_CODE_DESCRIPTION.Length <= (int)alarm_index)
                {
                    alarm.description = "unknown alarm : " + alarm_index.ToString() + "(" + ((int)alarm_index).ToString() + ")";
                }
                else alarm.description = DescriptionClass.ALARM_CODE_DESCRIPTION[(int)alarm_index];


                if (GlobalClass.ErrorCodeConvert_NORTHVOLT.TryGetValue((int)alarm_index, out (int id, int val, int cat) unit))
                {
                    alarm.id = unit.id;
                    alarm.value = unit.val;
                    alarm.category = unit.cat;
                }
                bool occur_alarm = false;
                for (int i = 0; i < PCSAlarms.Count; i++)
                {
                    if (PCSAlarms[i].index == (int)alarm_index)
                        occur_alarm = true;
                }
                if (!occur_alarm)
                {
                    PCSAlarms.Add(alarm);
                    PCSAlarmsQueue.Enqueue(ALARM_STATE.OCCUR);
                }
            }
        }

        public static bool PCSAlarmsRemove(ALARM_CODE alarm_index, DateTime dt)
        {
            bool ret = false;
            lock (PCSAlarms_lock)
            {
                int sel = -1;
                for (int i = 0; i < PCSAlarms.Count; i++)
                {
                    if (PCSAlarms[i].index == (int)alarm_index)
                    {
                        sel = i;
                    }
                }
                if (sel >= 0)
                {
                    AlarmPack ap = PCSAlarms[sel];
                    ap.clear_time = dt;
                    LogClass.AlarmSave(PCSAlarms[sel]);
                    PCSAlarms.RemoveAt(sel);
                    ret = true;
                }
            }
            return ret;
        }

        public static int PCSAlarmsCount()
        {
            int cnt = 0;
            lock (PCSAlarms_lock)
            {
                cnt = PCSAlarms.Count;
            }
            return cnt;
        }

        public static List<AlarmPack> PCSAlarmsList()
        {
            List<AlarmPack> alarmPacks = new List<AlarmPack>();
            lock (PCSAlarms_lock)
            {
                alarmPacks = PCSAlarms;
            }
            return alarmPacks;
        }

        public enum Sequence_Index
        {
            Stopped = 0,
            trayIn,
            reportTrayID,
            waitingCellInfo,
            waitingJigClose,
            blockageCheck,
            trayUp,
            leakageCheck,
            processRun,
            processEnd,
            waitingResultReport,
            waitingJigOpen,
            waitingCompleteReport,
            waitingTrayout
        }

        public enum System_Name
        {
            ECP1010,
            ECP1020
        }

        public enum Alarm_Type
        {
            Safety,
            PLC,
            BasicFault,
            PC,
            MES,
            HV,
            ETC,
            PLC_INTERLOCK
        }

        public enum MES_Mode
        {
            MANUAL,
            AUTO
        }

        public static int[] WirePlusRange = {
            3000,
            2600,
            2200,
            1800,
            1400,
            1000,
            600,
            200
        };

        public static int[] WireMinusRange = {
            200,
            600,
            1000,
            1400,
            1800,
            2200,
            2600,
            3000
        };


        public static string[] ResultComboList = {
            "Voltage(mV)",      // 24.09.09 ComboList 수정 - yth
            "PM Voltage(mV)",
            "Current(mA)",
            "Capacity(mAh)",
            "Time",
            "OpMode",
            "BatTemp(℃)",
            "BdTemp(℃)",
            "StopCondition",
            "Fault",
            "Cell ID",
        };

        public static string[] RealComboList = {
            "Status",
            "Voltage(mV)",
            "PM Voltage(mV)",
            "Current(mA)",
            "Capacity(mAh)",
            "BatTemp(℃)",
            "OpMode",
            "BdTemp(℃)",
            "Fault",
            "Time",
            "StopCondition",
            "Cell ID",
            /*"Pv",
            "CellEffiency",
            "Vacuum"*/
        };

        public static string[] ContactComboList = {
             "Voltage(mV)", "Delta Voltage(mV)" ,"Current(mA)" , "Capacity(mAh)" ,
                "BatTemp(℃)", "BdTemp(℃)" ,"Fault", "Time"
        };

        public static string[] ChartVisualStr = {
            "Volt",
            "Temp",
            "Curr",
            "Vacc"
        };

        public static string[] ChartVisualUnitStr = {
            "mV",
            "℃",
            "mA",
            "Kpa"
        };

        public static string[] HVFaultACDCList = { 
            // L1_L2 OV, L2_L3 OV, L1_L3 OV, L1_L2 UV, L2_L3 UV, L3_L1 UV
                                    // PHASE MISS, OVER FREQ, UNDER FREQ, BLACK OUT, PLL ASYNC
                                    // R OC, S OC, T OC, PHASE DIR

            "R_S_LINE OVER_VOLTAGE",
            "S_T_LINE OVER_VOLTAGE",
            "T_R_LINE OVER_VOLTAGE",
            "R_S_LINE UNDER_VOLTAGE",
            "S_T_LINE UNDER_VOLTAGE",
            "T_R_LINE UNDER_VOLTAGE",
            "PHASE MISSING",
            "OVER FREQUENCE",
            "UNDER FREQUENCE",
            "BLACK OUT",
            "PLL ASYNCHRONOUS",
            "R_PHASE OVER_CURRENT",
            "S_PHASE OVER_CURRENT",
            "T_PHASE OVER_CURRENT",
            "PHASE DIRECTION"
        };

        public static string[] HVFaultDCDCList = {
        };

        // 23.11.18 Sensor IO Status
        public static string[] sensorIOList = {
            "1,EMS S/W_Power Panel OP",
            "1,EMS S/W_JIG OP",
            "1,Prechrger Power / MC01 (EDM)",
            "1,Reset S/W",
            "1,EMS S/W_Power Panel OP",
            "1,EMS S/W_JIG OP",
            "1,Prechrger Power / MC02 (EDM)",
            "2,Mode Select S/W (PRODUCT)_JIG",
            "2,Main CDA Feedback1",
            "2,Mode Select S/W (MAINT)_JIG",
            "3,Safety door1 lock [Center 1]",
            "3,Safety door2 lock [Center 2]",
            "3,Safety door3 lock [Side Inlet]",
            "3,Safety door4 lock [Side Outlet]",
            "3,Safety door1 lock [Center 1]",
            "3,Safety door2 lock [Center 2]",
            "3,Safety door3 lock [Side Inlet]",
            "3,Safety door4 lock [Side Outlet]",
            "4,Prechrger Power / MC01",
            "4,Prechrger Power / MC02",
            "4,Main CDA On Sol",
            "5,Safety door1 Unlock[Center 1]",
            "5,Safety door2 Unlock[Center 2]",
            "5,Safety door3 Unlock[Side Inlet]",
            "5,Safety door4 Unlock[Side Outlet]",
            "6,Charge/discharge BOX GPS Trip Total",
            "6,Charge/discharge BOX UPS Trip Total",
            "6,Charge/discharge BOX GPS SPD & Fuse State",
            "6,Charge/discharge BOX TEMP.State",
            "6,Charge/discharge BOX SMPS 1 State",
            "6,Charge/discharge BOX SMPS 2 State",
            "6,Precharger BOX DOOR State",
            "6,DRIVER BOX GPS Trip Total",
            "6,DRIVER BOX DOOR State",
            "6,REMOTE BOX Trip Total",
            "6,REMOTE BOX DOOR State",
            "7,Power On S/W",
            "7,Power Off S/W",
            "7,System On/Off S/W",
            "7,EMS 1 S/W[Power BOX]",
            "7,EMS 2 S/W[Chamber]",
            "7,Safety door1 open[Center 1]",
            "7,Safety door2 open[Center 2]",
            "7,Safety door3 open[Side Inlet]",
            "7,Safety door4 open[Side Outlet]",
            "8,Smoke Detect 1",
            "8,Smoke Detect 2",
            "8,Damper",
            // 24.01.19 전장 문재열 차장 요청 - FA2 BETTERCELL 모든 설비 Shutter 센서 반대로 되어있어서 - 프로그램에서 변경 요청
            "8,Tray Loading Shutter Open",
            "8,Tray Loading Shutter Close",
            "8,Fork Detection Sensor",
            // 24.01.29 비플러스 요청 Tray Detection<> Error 위치 변경
            // Error는 상시 0 감지 시 1 - A접점
            //"8,Tray Detection Error In",
            //"8,Tray Detection Error Out",
            "8,Tray Tilt Detection 1",
            "8,Tray Tilt Detection 2",
            
            // Detection은 상시 1, Tray 감지 시 0 - B접점
            //"8,Tray Detection In",
            //"8,Tray Detection Out",
            "8,Tray Detection 1", // 24.01.11 문두현 과장 요청 1,2로 변경
            "8,Tray Detection 2",

            "8,Tray type classification sensor 1",
            "8,Tray type classification sensor 2",
            "8,Tray type classification sensor 3",
            "9,Tray Align Cylinder1 Backward[Side Inlet1]",
            "9,Tray Align Cylinder1 Forward[Side Inlet1]",
            "9,Tray Align Cylinder2 Backward[Center 1]",
            "9,Tray Align Cylinder2 Forward[Center 1]",
            "9,Tray Align Cylinder5 Backward[Side Inlet2]",
            "9,Tray Align Cylinder5 Forward[Side Inlet2]",
            "9,Tray Align Cylinder3 Backward[Center 2]",
            "9,Tray Align Cylinder3 Forward[Center 2]",
            "9,Tray Align Cylinder4 Backward[Side Outlet]",
            "9,Tray Align Cylinder4 Forward[Side Outlet]",
            "9,Auto Cal.Cylinder Backward",
            "9,Auto Cal.Cylinder Forward",
            "10,Main Vacuum Air Valve Close",
            "10,Main Vacuum Air Valve Open",
            "10,JIG 1Lane Vacuum Sensor Low",
            "10,JIG 1Lane Vacuum Sensor High",
            "10,JIG 2Lane Vacuum Sensor Low",
            "10,JIG 2Lane Vacuum Sensor High",
            "10,JIG 3Lane Vacuum Sensor Low",
            "10,JIG 3Lane Vacuum Sensor High",
            "10,Tray Up/Down Fls [Servo Motor]",
            "10,Tray Up/Down Rls [Servo Motor]",
            "10,Tray Up/Down Home [Servo Motor]",
            "11,Power On Lamp",
            "11,Reset Lamp",
            "11,ECU Remote On Relay",
            "11,Cal Tray Power On Relay",
            "11,Signal Tower Lamp(Red)",
            "11,Signal Tower Lamp(Yellow)",
            "11,Signal Tower Lamp(Green)",
            "11,Signal Tower Lamp(Blue)",
            "11,Signal Tower Lamp(White)",
            "11,Signal Buzzer",
            "11,OP Panel Alarm Lamp(Red)",
            "12,Air Damper On",
            "12,Pendent On Relay",
            "12,JIG 1Lane Vacuum On Sol.",
            "12,JIG 2Lane Vacuum On Sol.",
            "12,JIG 3Lane Vacuum On Sol.",
            "12,JIG 1Lane Vent On Sol.",
            "12,JIG 2Lane Vent On Sol.",
            "12,JIG 3Lane Vent On Sol.",
            "13,Main Vacuum Air Valve Close Sol.",
            "13,Main Vacuum Air Valve Open Sol.",
            "13,Tray Loading Shutter Close (Up) Sol.",
            "13,Tray Loading Shutter Open (Down) Sol.",
            "13,Tray Align Cylinder1,4,5 Backward[Side] Sol.",
            "13,Tray Align Cylinder1,4,5 Forward[Side] Sol.",
            "13,Tray Align Cylinder2,3 Backward[Center] Sol.",
            "13,Tray Align Cylinder2,3 Forward[Center] Sol.",
            "13,Auto Cal. Cylinder Backward Sol.",
            "13,Auto Cal. Cylinder Forward Sol.",
            "14,JIG 1Lane Vacuum Sensor",
            "14,JIG 2Lane Vacuum Sensor",
            "14,JIG 3Lane Vacuum Sensor",
            "15,Main BOX GPS Trip Total",
            "15,Main BOX UPS Trip Total",
            "15,Main BOX UPS SPD & Fuse State",
            "15,Main BOX TEMP.State",
            "15,Main BOX SMPS 1",
            "15,Main BOX SMPS 2",
            "15,Main BOX SMPS 3",
            "15,CISCO HUB State",
            "15,GATEWAY 1 State",
            "15,GATEWAY 2 State",
            "15,Main BOX DOOR State",
            "16,1F 1 Storge Tray Detect1 Sensor",
            "16,1F 1 Storge Tray Detect2 Sensor",
            "16,1F 2 Storge Tray Detect1 Sensor",
            "16,1F 2 Storge Tray Detect2 Sensor",
            "16,2F 1 Storge Tray Detect1 Sensor",
            "16,2F 1 Storge Tray Detect2 Sensor",
            "16,2F 2 Storge Tray Detect1 Sensor",
            "16,2F 2 Storge Tray Detect2 Sensor",
            "16,2F 3 Storge Tray Detect1 Sensor",
            "16,2F 3 Storge Tray Detect2 Sensor"
        };

        public enum CURRENT_MODE
        {
            LOCAL = 0,
            PRODUCT,
            MAINT,
            MANUAL,
            CALIBRATION
        };

        public enum CURRENT_STATUS_FMS
        {
            Down = 0,
            Idle,
            Running,
            Trouble,
            Pause,
            Stop,
            LoadRequest,
            UnloadRequest
        };

        public enum CURRENT_TRAYTYPE_FMS
        {
            NONE,
            /*
            //기존에 있었음.
            Production = 0,
            Calibration,
            Leak,
            Setting,
            Fixture,
            Dmc,
            DmcLeak
            */
            Production_Tray,
            Calibration_Tray,
            Setting_Jig,
            DMC_Cleaning_Jig,
            Fixture_Block_Transport_Tool,
            Nozzle_Extract_Jig,
            Nozzle_Insert_Jig,
        };

        public enum FORKING_AVAILABLE_FMS
        {
            INPUT = 0,
            OUTPUT,
            UNAVAILABLE
        };

        public enum CURRENT_UNLOAD_TO_PORT
        {
            Output = 0,     // 정상출고
            Chamber,        // Leak 시 다른 Chamber - FA1P
            NG,             // NG Port
            Manual,         // Manual Port
            DmcChute        // Dmc 보충
        };

        public static string[] Current_Mode_List = {
            "LOCAL",
            "PRODUCTION",
            "MAINT",
            "MANUAL"
        };

        public static string[] Current_Mode_List_FMS = {
            "", // 최초 FMS 전송 시 maint로 전송
            "Production",
            "Maintenance",
            "Manual"
        };

        public static string[] Forking_Available_List = {
            "Input",
            "Output",
            "Unavilable"
        };
        public static Color[] Current_Mode_Color_List ={
            Color.LightGray,
            Color.Blue, // 일단 아무렇게나 해둠
            Color.Orange,
            Color.OrangeRed,
            Color.Blue
        };


        public static Color[] Current_State_Color_List ={
            Color.DimGray,
            COLOR_PACKML_BLUE,
            COLOR_PACKML_BLUE,
            COLOR_PACKML_BLUE,
            COLOR_PACKML_BLUE,
            COLOR_PACKML_ORANGE,
            COLOR_PACKML_GREEN,
            COLOR_PACKML_BLUE,
            COLOR_PACKML_RED,
            COLOR_PACKML_RED,
            COLOR_PACKML_RED,
            COLOR_PACKML_RED,
            COLOR_PACKML_RED,
            COLOR_PACKML_ORANGE,
            COLOR_PACKML_ORANGE,
            COLOR_PACKML_BLUE,
            COLOR_PACKML_BLUE,
            COLOR_PACKML_BLUE
        };

        public enum CURRENT_STATE
        {
            UNDEFINED = 0,
            CLEARING,
            STOPPED,           // 사용자 중지
            STARTING,
            IDLE,              // IDLE 상태
            SUSPENDED,
            EXECUTE,           // 실행중
            STOPPING,
            ABORTING,
            ABORTED,
            HOLDING,
            HELD,              // fault 때 Held로 줌
            UNHOLDING,
            SUSPENDING,
            UNSUSPENDING,
            RESETTING,
            COMPLETING,
            COMPLETE           // Run 끝났을때
        };


        // PreCharge=0, DMC=1,Manual=2,Storge=3,
        public static int[,] PLC_S7_Address_Section ={
            {0,0,0,0}, //connect
            { 12,12,12,12 }, //input
            { 30,32,28,30 }, //output
            { 36,42,34,36 }, //interlock
            
            { 0,0,82,0 }, //cell status pcs
            { 0,0,92,0 }, //cell status plc

            { 98,150,98,98 }, //servo valve _ bit
            { 100,152,100,100 }, //servo valve _ dword
            { 128,180,128,128 }, //water cooling
            { 156,208,156,156 }, //feedback data
            { 272,316,272,272 }, //motor drive _ bit
            { 274,318,274,274 }, //motor drive _ real
            { 318,362,318,318 }, //motor drive read _ bit
            { 320,364,320,320 }, //motor drive read _ real
            { 364,408,102,364 }, //setting _ bit
            { 366,410,104,366 }, //setting _ real
            { 490,530,176,490 }, //IP Status
            { 570,610,256,570 }, //IP Change _ bit
            { 572,612,258,572 }, //IP Change _ word
            { 652,692,338,652 }, //alarm
            { 656,696,342,656 }, //alarm data
        };

        //byte
        public static int[,] PLC_S7_Section_Length ={
            { 12,12,12,0 }, //connect
            { 15,20,13,0 }, //input
            { 5,10,3,0 }, //output
            { 32,78,18,0 }, //interlock
            { 0,0,10,0 }, //cell status pcs
            { 0,0,10,0 }, //cell status plc

            { 2,2,0,0 }, //servo valve _ bit
            { 4,4,0,0 }, //servo valve _ dword
            { 4,0,0,0 }, //water cooling
            { 96,48,0,0 }, //feedback data
            { 2,2,0,0 }, //motor drive _ bit
            { 44,44,0,0 }, //motor drive _ real
            { 2,2,0,0 }, //motor drive read _ bit
            { 44,44,0,0 }, //motor drive read _ real
            { 1,1,1,0 }, //setting _ bit
            { 104,60,12,0 }, //setting _ real
            { 80,80,80,0 }, //IP Status
            { 1,1,1,0 }, //IP Change _ bit
            { 80,80,80,0 }, //IP Change _ word
            { 4,4,4,0 }, //alarm
            { 0,0,0,0 } //alarm data
        };



        public static string[] MESTypeString = {
            "holder-authorization",
            "recipe-information",
            "pris-cell-precharged-v2",
            "empty",
            "infeed",
            "outfeed"
        };

        public static string[] UserConfigList = {
            "device_serial_used",
            "device_tcpclient_used",
            "device_tcpserver_used",
            "device_tcpserverai_used",
            "device_opcuaserver_used",
            "device_opcuaclient_used",
            "device_sdwrite_used",
            "device_hv_auto_reset_used", // 23.10.26 HV Reboot 기능 enable 추가
            "device_svr_used",
            "device_ai_mqtt_used", // 23.07.04 MQTT 추가
            "device_mnt_mqtt_used",
            "device_mes_mqtt_used", // 23.10.26 MES MQTT 추가
            "port_mqtt_broker_ai",
            "port_mqtt_broker_mnt",
            "port_mqtt_broker_mes",
            "ip_mqtt_broker_ai",
            "ip_mqtt_broker_mnt",
            "ip_mqtt_broker_mes",
            "bay_id",
            "floor_id",
            "app_id",
            "app_key",
            "device_serial",
            "baudrate",
            "device_tcpclient",
            "port_tcpclient",
            "port_tcpserver",
            "port_tcpserverai",
            //"port_mqtt_broker",
            //"ip_mqtt_broker",
            "opcua_server_port",
            "opcua_client_plc_ip",
            "opcua_client_plc_port",
            "opcua_nodeset", // 23.11.03 추가
            "timezone",
            "dhcp0",
            "mac0",
            "ip0",
            "netmask0",
            "gw0",
            "dhcp1",
            "mac1",
            "ip1",
            "netmask1",
            "gw1",
            "fan_control_temp_max",
            "fan_control_temp_min",
            "status_reporting_time_interval",
            "device_lv_reverse_used"
        };

        public static string[] UserConfigList_UI = {
            "Serial Use",
            "TcpClient Use",
            "TcpServer Use",
            "TcpServerAI Use",
            "OPCUA Server Use",
            "OPCUA Client Use",
            "SD Write Use",
            "HV Auto Reset Use",
            "ServoValve Use",
            "MQTT(AI) Use", // 23.07.04 MQTT 추가
            "MQTT(MNT) Use",
            "MQTT(MES) Use",
            "MQTT(AI) Broker Port",
            "MQTT(MNT) Broker Port",
            "MQTT(MES) Broker Port",
            "MQTT(AI) Broker IP",
            "MQTT(MNT) Broker IP",
            "MQTT(MES) Broker IP",
            "BayID",
            "FloorID",
            "LineNo",
            "EQPID",
            "Serial",
            "Baudrate",
            "TcpClient IP",
            "TcpClient Port",
            "TcpServer Port",
            "TcpServerAI Port",
            //"MQTT Broker Port",
            //"MQTT Broker IP",
            "OPCUA Server Port",
            "OPCUA Client PLC IP",
            "OPCUA Client PLC Port",
            "OPCUA NodeSet",
            "TimeZone",
            "DHCP0",
            "MAC Address0",
            "IP0",
            "netmask0",
            "Gateway0",
            "DHCP1(AI)",
            "MAC Address1(AI)",
            "IP1(AI)",
            "netmask1(AI)",
            "Gateway1(AI)",
            "Fan Temp Max",
            "Fan Temp Min",
            "Status Reporting Time Interval",
            "LV Reverse Use", // 24.03.08 LV Reverse 추가 - 진화수 수석님 요청
        };

        // 23.10.17 프로토콜 수정 
        // 23.10.18 프로토콜 수정 - index 1부터 시작 0은 None으로 해두기
        public static string[] HV_Status = { "None", "Stop", "Ready", "Run", "Fault" };
        //"Run", "Stop", "Fault" -> "Stop", "Ready", "Run" Ready 추가

        public static string[] IdleRunStatus = { "Stopped", "Running", "Complete", "Error" };

        public static Dictionary<int, (int id, int val, int cat)> ErrorCodeConvert_NORTHVOLT = new Dictionary<int, (int id, int val, int cat)>() //(int id, int val, int cat)
        {
            {1,      (201, 1, 3)},        //    alarm array index 1
            {2,      (201, 2, 3)},        //    alarm array index 2
            {3,      (201, 3, 3)},        //    alarm array index 3
            {4,      (201, 4, 3)},        //    alarm array index 4
            {5,      (201, 5, 3)},        //    alarm array index 5
            {6,      (201, 6, 3)},        //    alarm array index 6
            {7,      (201, 7, 3)},        //    alarm array index 7
            {8,      (201, 8, 3)},        //    alarm array index 8
            {9,      (201, 9, 3)},        //    alarm array index 9
            {10,     (264, 101, 2)},      //    alarm array index 10
            {11,     (264, 102, 2)},      //    alarm array index 11
            {12,     (264, 103, 2)},      //    alarm array index 12
            {13,     (264, 104, 3)},      //    alarm array index 13
            {14,     (264, 105, 2)},      //    alarm array index 14
            {15,     (264, 106, 2)},      //    alarm array index 15
            {16,     (264, 107, 2)},      //    alarm array index 16
            {17,     (264, 108, 3)},      //    alarm array index 17
            {18,     (264, 109, 3)},      //    alarm array index 18
            {19,     (264, 110, 3)},      //    alarm array index 19
            {20,     (264, 111, 3)},      //    alarm array index 20
            {21,     (265, 1, 3)},        //    alarm array index 21
            {22,     (265, 2, 3)},        //    alarm array index 22
            {23,     (265, 3, 3)},        //    alarm array index 23
            {24,     (265, 4, 3)},        //    alarm array index 24
            {25,     (265, 5, 3)},        //    alarm array index 25
            {26,     (265, 6, 3)},        //    alarm array index 26
            {27,     (265, 7, 3)},        //    alarm array index 27
            {28,     (265, 8, 3)},        //    alarm array index 28
            {29,     (265, 9, 3)},        //    alarm array index 29
            {30,     (266, 10, 3)},       //    alarm array index 30
            {31,     (266, 11, 3)},       //    alarm array index 31
            {32,     (266, 1, 3)},        //    alarm array index 32
            {33,     (266, 2, 3)},        //    alarm array index 33
            {34,     (268, 1, 3)},        //    alarm array index 34
            {35,     (268, 2, 3)},        //    alarm array index 35
            {36,     (268, 3, 3)},        //    alarm array index 36
            {37,     (268, 4, 3)},        //    alarm array index 37
            {38,     (268, 5, 3)},        //    alarm array index 38
            {39,     (268, 6, 3)},        //    alarm array index 39
            {40,     (268, 7, 3)},        //    alarm array index 40
            {41,     (268, 8, 3)},        //    alarm array index 41
            {42,     (268, 9, 3)},        //    alarm array index 42
            {43,     (268, 10, 3)},       //    alarm array index 43
            {44,     (268, 11, 3)},       //    alarm array index 44
            {45,     (268, 12, 3)},       //    alarm array index 45
            {46,     (268, 13, 3)},       //    alarm array index 46
            {47,     (268, 14, 3)},       //    alarm array index 47
            {48,     (268, 15, 3)},       //    alarm array index 48
            {49,     (268, 16, 3)},       //    alarm array index 49
            {50,     (268, 17, 3)},       //    alarm array index 50
            {51,     (268, 18, 3)},       //    alarm array index 51
            {52,     (269, 1, 3)},        //    alarm array index 52
            {53,     (269, 2, 3)},        //    alarm array index 53
            {54,     (269, 3, 3)},        //    alarm array index 54
            {55,     (269, 4, 3)},        //    alarm array index 55
            {56,     (269, 5, 3)},        //    alarm array index 56
            {57,     (269, 6, 3)},        //    alarm array index 57
            {58,     (284, 1, 3)},        //    alarm array index 58
            {59,     (281, 1, 3)},        //    alarm array index 59
            {60,     (281, 2, 3)},        //    alarm array index 60
            {61,     (281, 3, 3)},        //    alarm array index 61
            {62,     (281, 4, 3)},        //    alarm array index 62
            {63,     (281, 5, 3)},        //    alarm array index 63
            {64,     (281, 6, 3)},        //    alarm array index 64
            {65,     (281, 7, 3)},        //    alarm array index 65
            {66,     (281, 8, 3)},        //    alarm array index 66
            {67,     (281, 9, 3)},        //    alarm array index 67
            {68,     (282, 1, 3)},        //    alarm array index 68
            {69,     (282, 2, 3)},        //    alarm array index 69
            {70,     (282, 3, 3)},        //    alarm array index 70
            {71,     (282, 4, 3)},        //    alarm array index 71
            {72,     (282, 5, 3)},        //    alarm array index 72
            {73,     (282, 6, 3)},        //    alarm array index 73
            {74,     (282, 7, 3)},        //    alarm array index 74
            {75,     (282, 8, 3)},        //    alarm array index 75   
            {76,     (283, 1, 3)},        //    alarm array index 76
            {77,     (283, 2, 3)},        //    alarm array index 77
            {78,     (283, 3, 3)},        //    alarm array index 78
            {79,     (283, 4, 3)},        //    alarm array index 79
            {80,     (283, 5, 3)},        //    alarm array index 80
            {81,     (283, 6, 3)},        //    alarm array index 81
            {82,     (283, 7, 3)},        //    alarm array index 82
            {83,     (283, 8, 3)},        //    alarm array index 83
            {84,     (283, 9, 3)},        //    alarm array index 84
            {85,     (283, 10, 3)},       //    alarm array index 85
            {86,     (283, 11, 3)},       //    alarm array index 86
            {87,     (283, 12, 3)},       //    alarm array index 87
            {88,     (283, 13, 3)},       //    alarm array index 88
            {89,     (283, 14, 3)},       //    alarm array index 89
            {90,     (283, 15, 3)},       //    alarm array index 90
            {91,     (283, 16, 3)},       //    alarm array index 91
            {92,     (283, 17, 3)},       //    alarm array index 92
            {93,     (283, 18, 3)},       //    alarm array index 93
            {94,     (283, 19, 3)},       //    alarm array index 94
            {95,     (283, 20, 3)},       //    alarm array index 95
            {96,     (283, 21, 3)},       //    alarm array index 96
            {97,     (283, 22, 3)},       //    alarm array index 97
            {98,     (283, 23, 3)},       //    alarm array index 98
            {99,     (283, 24, 3)},       //    alarm array index 99
            {100,    (283, 25, 3)},       //    alarm array index 100
            {101,    (283, 26, 3)},       //    alarm array index 101
            {102,    (283, 27, 3)},       //    alarm array index 102
            {103,    (283, 28, 3)},       //    alarm array index 103
            {104,    (283, 29, 3)},       //    alarm array index 104
            {105,    (283, 30, 3)},       //    alarm array index 105
            {106,    (283, 31, 3)},       //    alarm array index 106
            {107,    (283, 32, 3)},       //    alarm array index 107
            {108,    (283, 33, 3)},       //    alarm array index 108
            {109,    (283, 34, 3)},       //    alarm array index 109
            {110,    (283, 35, 3)},       //    alarm array index 110
            {111,    (283, 36, 3)},       //    alarm array index 111
            {112,    (283, 37, 3)},       //    alarm array index 112
            {113,    (283, 38, 3)},       //    alarm array index 113
            {114,    (283, 39, 3)},       //    alarm array index 114
            {115,    (283, 40, 3)},       //    alarm array index 115
            {116,    (283, 41, 3)},       //    alarm array index 116
            {117,    (283, 42, 3)},       //    alarm array index 117
            {118,    (283, 43, 3)},       //    alarm array index 118
            {119,    (283, 44, 3)},       //    alarm array index 119
            {120,    (1400, 100, 3)},     //    alarm array index 120
            {121,    (1500, 100, 3)},     //    alarm array index 121
            {122,    (1500, 200, 3)},     //    alarm array index 122
            {123,    (1500, 300, 3)},     //    alarm array index 123
            {124,    (1600, 100, 3)},     //    alarm array index 124
            {125,    (1400, 101, 3)},     //    alarm array index 125
            {126,    (1500, 101, 3)},     //    alarm array index 126
            {127,    (1500, 201, 3)},     //    alarm array index 127
            {128,    (1500, 301, 3)},     //    alarm array index 128
            {129,    (1600, 101, 3)},     //    alarm array index 129
            {130,    (1400, 102, 3)},     //    alarm array index 130
            {131,    (1500, 102, 3)},     //    alarm array index 131
            {132,    (1500, 202, 3)},     //    alarm array index 132
            {133,    (1500, 302, 3)},     //    alarm array index 133
            {134,    (1400, 103, 3)},     //    alarm array index 134
            {135,    (1500, 103, 3)},     //    alarm array index 135
            {136,    (1500, 203, 3)},     //    alarm array index 136
            {137,    (1500, 303, 3)},     //    alarm array index 137
            // ~~여기까지 F1.F3.PX.PPM1111_Alarm List_Precharge_V1.2_240902.xlsx - Precharge Alarm 추가


            //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ0910
            //SBC
            // 24.09.20 SBC alarm index 수정 및 최신화 - yth
            // Basic Fault
            {1001,    (264, 104, 3)},
            {1002,    (264, 105, 2)},
            {1003,    (264, 105, 2)},
            {1004,    (264, 105, 2)},
            {1005,    (264, 105, 2)},
            {1006,    (264, 106, 2)},
            {1007,    (264, 108, 3)},
            {1008,    (283, 1  , 3)},
            {1009,    (264, 109, 3)},
            {1010,    (264, 109, 3)},
            {1011,    (283, 2  , 3)},
            {1012,    (0  , 0  , 0)},
            {1013,    (0  , 0  , 0)},
            {1014,    (283, 3  , 3)},
            {1015,    (0  , 0  , 0)},
            {1016,    (283, 14 , 3)},
            {1017,    (264, 110, 3)},
            {1018,    (283, 7  , 3)},
            {1019,    (283, 5  , 3)},
            {1020,    (283, 6  , 3)},
            {1021,    (283, 4  , 3)},

            // GP, OP
            {1081,    (268, 1  , 3)},
            {1082,    (268, 2  , 3)},
            {1083,    (281, 1  , 3)},
            {1084,    (281, 2  , 3)},
            {1085,    (282, 1  , 3)},
            {1086,    (282, 2  , 3)},
            {1087,    (269, 1  , 3)},
            {1088,    (269, 2  , 3)},
            {1089,    (284, 1  , 3)},
            {1090,    (268, 3  , 3)},
            {1091,    (268, 4  , 3)},
            {1092,    (268, 5  , 3)},
            {1093,    (282, 3  , 3)},
            {1094,    (0  , 0  , 0)},
            {1095,    (0  , 0  , 0)},
            {1096,    (268, 6  , 3)},
            {1097,    (268, 7  , 3)},
            {1098,    (268, 8  , 3)},
            {1099,    (268, 9  , 3)},
            {1100,    (268, 10 , 3)},
            {1101,    (268, 11 , 3)},
            {1102,    (268, 11 , 3)},
            {1103,    (268, 12 , 3)},
            {1104,    (281, 3  , 3)},
            {1105,    (281, 4  , 3)},
            {1106,    (281, 5  , 3)},
            {1107,    (282, 4  , 3)},
            {1108,    (282, 5  , 3)},
            {1109,    (282, 7  , 3)},
            {1110,    (282, 8  , 3)},
            {1111,    (269, 3  , 3)},
            {1112,    (269, 4  , 3)},
            {1113,    (266, 1  , 3)},
            {1114,    (266, 2  , 3)},
            {1115,    (281, 6  , 3)},
            {1116,    (281, 7  , 3)},
            {1117,    (268, 13 , 3)},
            {1118,    (268, 14 , 3)},
            {1119,    (268, 15 , 3)},
            {1120,    (281, 8  , 3)},
            {1121,    (0  , 0  , 0)},
            {1122,    (282, 6  , 3)},
            {1123,    (268, 16 , 3)},
            {1124,    (268, 17 , 3)},
            {1125,    (281, 9  , 3)},
            {1126,    (268, 18 , 3)},
            {1127,    (269, 5  , 3)},
            {1128,    (269, 6  , 3)},
            // Ch Fault
            {1160,    (283, 15 , 3)},
            {1161,    (283, 16 , 3)},
            {1162,    (283, 17 , 3)},
            {1163,    (283, 18 , 3)},
            {1164,    (283, 19 , 3)},
            {1165,    (283, 20 , 3)},
            {1166,    (283, 21 , 3)},
            {1167,    (283, 22 , 3)},
            {1168,    (283, 23 , 3)},
            {1169,    (283, 24 , 3)},
            {1170,    (283, 25 , 3)},
            {1171,    (283, 26 , 3)},
            {1172,    (283, 27 , 3)},
            {1173,    (283, 28 , 3)},
            {1174,    (283, 29 , 3)},
            {1175,    (283, 30 , 3)},
            {1176,    (283, 31 , 3)},
            {1177,    (283, 32 , 3)},
            {1178,    (283, 33 , 3)},
            {1179,    (283, 34 , 3)},
            {1180,    (283, 35 , 3)},
            {1181,    (283, 36 , 3)},
            {1182,    (283, 37 , 3)},
            {1183,    (283, 38 , 3)},
            {1184,    (283, 39 , 3)},
            {1185,    (283, 40 , 3)},
            {1186,    (283, 41 , 3)},
            {1187,    (283, 42 , 3)},
            {1188,    (283, 43 , 3)},
            {1189,    (283, 44 , 3)},

            /*     //확인필요
            {1,    (1400, 100, 3)},  //    alarm array index 80
            {1,    (1500, 100, 3)},  //    alarm array index 81
            {1,    (1500, 200, 3)},  //    alarm array index 82
            {1,    (1500, 300, 3)},  //    alarm array index 83
            {1,    (1400, 101, 3)},  //    alarm array index 84
            {1,    (1500, 101, 3)},  //    alarm array index 85
            {1,    (1500, 201, 3)},  //    alarm array index 86
            {1,    (1500, 301, 3)},  //    alarm array index 87
            {1,    (1400, 102, 3)},  //    alarm array index 88
            {1,    (1500, 102, 3)},  //    alarm array index 89
            {1,    (1500, 202, 3)},  //    alarm array index 90
            {1,    (1500, 302, 3)},  //    alarm array index 91
            {1,    (1400, 103, 3)},  //    alarm array index 92
            {1,    (1500, 103, 3)},  //    alarm array index 93
            {1,    (1500, 203, 3)},  //    alarm array index 94
            {1,    (1500, 303, 3)},  //    alarm array index 95*/

            //PLC
            {2000,    (1, 1, 4)},    //    alarm array index 0
            {2001,    (1, 2, 4)},    //    alarm array index 1
            {2002,    (1, 3, 4)},    //    alarm array index 2
            {2003,    (1, 4, 4)},    //    alarm array index 3
            {2004,    (1, 5, 4)},    //    alarm array index 4
            {2005,    (2, 1, 4)},    //    alarm array index 5
            {2006,    (2, 2, 4)},    //    alarm array index 6
            {2007,    (3, 1, 4)},    //    alarm array index 7
            {2008,    (4, 1, 4)},    //    alarm array index 8
            {2009,    (4, 2, 4)},    //    alarm array index 9
            {2010,    (5, 1, 4)},    //    alarm array index 10
            {2011,    (5, 2, 4)},    //    alarm array index 11
            {2012,    (6, 1, 4)},    //    alarm array index 12
            {2013,    (6, 2, 4)},    //    alarm array index 13
            {2014,    (6, 3, 4)},    //    alarm array index 14
            {2015,    (6, 4, 4)},    //    alarm array index 15
            {2016,    (6, 5, 4)},    //    alarm array index 16
            {2017,    (6, 6, 4)},    //    alarm array index 17
            {2018,    (6, 7, 4)},    //    alarm array index 18
            {2019,    (6, 8, 4)},    //    alarm array index 19
            {2020,    (6, 9, 4)},    //    alarm array index 20
            {2021,    (6, 10, 4)},    //    alarm array index 21
            {2022,    (6, 11, 4)},    //    alarm array index 22
            {2023,    (6, 12, 4)},    //    alarm array index 23
            {2024,    (6, 13, 4)},    //    alarm array index 24
            {2025,    (6, 14, 4)},    //    alarm array index 25
            {2026,    (6, 15, 4)},    //    alarm array index 26
            {2027,    (6, 16, 4)},    //    alarm array index 27
            {2028,    (6, 17, 4)},    //    alarm array index 28
            {2029,    (6, 18, 4)},    //    alarm array index 29
            {2030,    (6, 19, 4)},    //    alarm array index 30
            {2031,    (6, 20, 4)},    //    alarm array index 31
            {2032,    (6, 21, 4)},    //    alarm array index 32
            {2033,    (6, 22, 4)},    //    alarm array index 33
            {2034,    (6, 23, 4)},    //    alarm array index 34
            {2035,    (6, 24, 4)},    //    alarm array index 35
            {2036,    (6, 25, 4)},    //    alarm array index 36
            {2037,    (6, 26, 4)},    //    alarm array index 37
            {2038,    (6, 27, 4)},    //    alarm array index 38
            {2039,    (6, 28, 4)},    //    alarm array index 39
            {2040,    (6, 29, 4)},    //    alarm array index 40
            {2041,    (6, 30, 4)},    //    alarm array index 41
            {2042,    (6, 31, 4)},    //    alarm array index 42
            {2043,    (6, 32, 4)},    //    alarm array index 43
            {2044,    (6, 33, 4)},    //    alarm array index 44
            {2045,    (6, 34, 4)},    //    alarm array index 45
            {2046,    (6, 35, 4)},    //    alarm array index 46
            {2047,    (6, 36, 4)},    //    alarm array index 47
            {2048,    (6, 37, 4)},    //    alarm array index 48
            {2049,    (6, 38, 4)},    //    alarm array index 49
            {2050,    (6, 39, 4)},    //    alarm array index 50
            {2051,    (7, 1, 4)},    //    alarm array index 51
            {2052,    (7, 2, 4)},    //    alarm array index 52
            {2053,    (7, 3, 4)},    //    alarm array index 53
            {2054,    (7, 4, 4)},    //    alarm array index 54
            {2055,    (7, 5, 4)},    //    alarm array index 55
            {2056,    (7, 6, 4)},    //    alarm array index 56
            {2057,    (8, 1, 4)},    //    alarm array index 57
            {2058,    (8, 2, 4)},    //    alarm array index 58
            {2059,    (9, 1, 4)},    //    alarm array index 59
            {2060,    (9, 2, 4)},    //    alarm array index 60
            {2061,    (9, 3, 4)},    //    alarm array index 61
            {2062,    (10, 1, 4)},    //    alarm array index 62
            {2063,    (11, 1, 4)},    //    alarm array index 63
            {2064,    (11, 2, 4)},    //    alarm array index 64
            {2065,    (11, 3, 4)},    //    alarm array index 65
            {2066,    (268, 1, 3)},    //    alarm array index 66
            {2067,    (268, 2, 3)},    //    alarm array index 67
            {2068,    (269, 1, 3)},    //    alarm array index 68
            {2069,    (269, 2, 3)},    //    alarm array index 69
            {2070,    (269, 3, 3)},    //    alarm array index 70
            {2071,    (269, 4, 3)},    //    alarm array index 71
            {2072,    (270, 1, 3)},    //    alarm array index 72
            {2073,    (271, 1, 3)},    //    alarm array index 73
            {2074,    (271, 2, 3)},    //    alarm array index 74
            {2075,    (271, 3, 3)},    //    alarm array index 75
            {2076,    (271, 4, 3)},    //    alarm array index 76
            {2077,    (271, 5, 3)},    //    alarm array index 77
            {2078,    (271, 6, 3)},    //    alarm array index 78
            {2079,    (271, 7, 3)},    //    alarm array index 79
            {2080,    (271, 8, 3)},    //    alarm array index 80
            {2081,    (271, 9, 3)},    //    alarm array index 81
            {2082,    (271, 10, 3)},    //    alarm array index 82
            {2083,    (271, 11, 3)},    //    alarm array index 83
            {2084,    (271, 12, 3)},    //    alarm array index 84
            {2085,    (271, 13, 3)},    //    alarm array index 85
            {2086,    (271, 14, 3)},    //    alarm array index 86
            {2087,    (271, 15, 3)},    //    alarm array index 87
            {2088,    (271, 16, 3)},    //    alarm array index 88
            {2089,    (272, 1, 3)},    //    alarm array index 89
            {2090,    (267, 1, 3)},    //    alarm array index 90
            {2091,    (267, 2, 3)},    //    alarm array index 91
            {2092,    (267, 3, 3)},    //    alarm array index 92
            {2093,    (267, 4, 3)},    //    alarm array index 93
            {2094,    (267, 5, 3)},    //    alarm array index 94
            {2095,    (267, 6, 3)},    //    alarm array index 95
            {2096,    (267, 7, 3)},    //    alarm array index 96
            {2097,    (267, 8, 3)},    //    alarm array index 97
            {2098,    (267, 9, 3)},    //    alarm array index 98
            {2099,    (267, 10, 3)},    //    alarm array index 99
            {2100,    (267, 11, 3)},    //    alarm array index 100
            {2101,    (267, 12, 3)},    //    alarm array index 101
            {2102,    (267, 13, 3)},    //    alarm array index 102
            {2103,    (267, 14, 3)},    //    alarm array index 103
            {2104,    (267, 15, 3)},    //    alarm array index 104
            {2105,    (273, 1, 3)},    //    alarm array index 105
            {2106,    (274, 1, 3)},    //    alarm array index 106
            {2107,    (275, 1, 3)},    //    alarm array index 107
            {2108,    (276, 1, 3)},    //    alarm array index 108
            {2109,    (277, 1, 3)},    //    alarm array index 109
            {2110,    (277, 2, 3)},    //    alarm array index 110
            {2130,    (300, 1, 3)},    //    alarm array index 130
            {2131,    (300, 2, 3)},    //    alarm array index 131
            {2132,    (300, 3, 3)},    //    alarm array index 132
            {2133,    (300, 4, 3)},    //    alarm array index 133
            {2134,    (300, 5, 3)},    //    alarm array index 134
            {2135,    (300, 6, 3)},    //    alarm array index 135
            {2136,    (300, 7, 3)},    //    alarm array index 136
            {2137,    (300, 8, 3)},    //    alarm array index 137
            {2138,    (300, 9, 3)},    //    alarm array index 138
            {2139,    (300, 10, 3)},    //    alarm array index 139
            {2140,    (300, 11, 3)},    //    alarm array index 140
            {2141,    (300, 12, 3)},    //    alarm array index 141
            {2142,    (300, 13, 3)},    //    alarm array index 142
            {2143,    (300, 14, 3)},    //    alarm array index 143
            {2144,    (300, 15, 3)},    //    alarm array index 144
            {2145,    (300, 16, 3)},    //    alarm array index 145
            {2146,    (301, 1, 3)},    //    alarm array index 146
            {2147,    (301, 2, 3)},    //    alarm array index 147
            {2148,    (301, 3, 3)},    //    alarm array index 148
            {2149,    (301, 4, 3)},    //    alarm array index 149
            {2150,    (301, 5, 3)},    //    alarm array index 150
            {2151,    (301, 6, 3)},    //    alarm array index 151
            {2152,    (302, 1, 3)},    //    alarm array index 152
            {2153,    (302, 2, 3)},    //    alarm array index 153
            {2170,    (320, 1, 3)},    //    alarm array index 170
            {2171,    (320, 2, 3)},    //    alarm array index 171
            {2200,    (65, 1, 2)},    //    alarm array index 200
            {2201,    (33, 1, 2)},    //    alarm array index 201
            {2202,    (33, 2, 2)},    //    alarm array index 202
            {2203,    (33, 3, 2)},    //    alarm array index 203
            {2204,    (34, 1, 2)},    //    alarm array index 204
            {2205,    (34, 2, 2)},    //    alarm array index 205
            {2206,    (34, 3, 2)},    //    alarm array index 206
            {2207,    (34, 4, 2)},    //    alarm array index 207
            {2208,    (34, 5, 2)},    //    alarm array index 208
            {2209,    (34, 6, 2)},    //    alarm array index 209
            {2210,    (34, 7, 2)},    //    alarm array index 210
            {2211,    (34, 8, 2)},    //    alarm array index 211
            {2212,    (35, 1, 2)},    //    alarm array index 212
            {2213,    (35, 2, 2)},    //    alarm array index 213
            {2214,    (35, 3, 2)}    //    alarm array index 214
           
        };
        /*
        public static Dictionary<int, string> ERROR_PACK = new Dictionary<int, string>()
        {
            // 23.12.13 basic fault - 팀장님 정리해주신 추천 description으로 변경
            {1, "no communication with the LV board" },
            {2, "no communication with the temperature board1" },
            {3, "no communication with the temperature board2" },
            {4, "no communication with the temperature board3" },
            {5, "no communication with the temperature ambient board" },
            {6, "no communication with the fan board" },
            {7, "no communication with the hv board" },
            {8, "writing to the storage device does not work" },
            {9, "ethernet link down1" },
            {10, "ethernet link down2" },
            {11, "over_range_recipe" },
            {12, "no response(contact channel check)" }, // 23.12.13 현재 안쓰는 basic fault
            {13, "no response(contact)" }, // 23.12.13 현재 안쓰는 basic fault
            {14, "firmware update fail" },
            {15, "smc check fail" },
            {16, "hv fail" },
            {17, "no communication with the PLC" },
            {18, "fan is not operating" },
            {19, "servo valve is not operating"}, // svr alarm 추가
            {20, "calibration is not operating"}, // calibration 추가
            {21, "power module fan is not operating"},
            

            {81, "GP01:over charge voltage" },
            {82, "GP02:over discharge voltage" },
            {83, "GP03:over charge current" },
            {84, "GP04:over discharge current" },
            {85, "GP05:over charge capacity" },
            {86, "GP06:over discharge capacity" },
            {87, "GP07:upper battery temperature" },
            {88, "GP08:lower battery temperature" },
            {89, "GP09:contact resistance" },
            {90, "GP10:poor contact voltage" },
            {91, "GP11:emergency stop lower limit" },
            {92, "GP12:emergency stop upper limit" },
            {93, "GP13:total charge and discharge capacity upper limit" },
            {94, "GP14:temperature deviation between batteries" },
            {95, "GP15:ambient temperature deviation" },
            {96, "OP01:voltage upper limit" },
            {97, "OP02:voltage lower limit" },
            {98, "OP03:voltage fluctuation" },
            {99, "OP04:voltage absolute tolerance" },
            {100, "OP05:voltage absolute fluctuation" },
            {101, "OP06:continous voltage drop" },
            {102, "OP07:continous voltage rise" },
            {103, "OP08:voltage change rate with in a specified time" },
            {104, "OP09:leakage current" },
            {105, "OP10:current absolute tolerance" },
            {106, "OP11:current absolute fluctuation" },
            {107, "OP12:capacity upper limit" },
            {108, "OP13:capacity lower limit" },
            {109, "OP14:energy upper limit" },
            {110, "OP15:energy lower limit" },
            {111, "OP16:temperature rise" },
            {112, "OP17:temperature trend" },
            {113, "OP18:air pressure protection lower limit" },
            {114, "OP19:air pressure protection upper limit" },
            {115, "OP20:current upper limit" },
            {116, "OP21:current lower limit" },
            {117, "OP22:charge to set voltage within specified time" },
            {118, "OP23:set voltage exceeded within specified time" },
            {119, "OP24:abnormal point fluctuation of cc / dc voltage" },
            {120, "OP25:cv current abnormal point fluctuation" },
            {121, "OP26:undercurrent" },
            {122, "OP27:realtime capacity upper limit" },
            {123, "OP28:IDLE voltage upper limit" },
            {124, "OP29:IDLE voltage lower limit" },
            {125, "OP30:IDLE leakage current" },
            {126, "OP31:IDLE voltage fluctuation" },
            {127, "OP32:IDLE temperature rise" },
            {128, "OP33:IDLE temperature rise trend" },
            //{115, "Voltage Deviation between Channels|channel stop" },
            //{116, "Reverse Insertion|channel stop" },
            //{117, "Abnormal Current|channel stop" },
            //{118, "Instantaneous Current Rise|channel stop" },
            //{119, "Continuous Current Rise|channel stop" },
            //{120, "Current Rise after Process Ends|channel stop" },
            //{121, "Current Fluctuation between Channels|channel stop" },
            //{122, "Temperature Deviation between Batteries|channel stop" },
            //{123, "Ambient Temperature Deviation|channel stop" },

            {161, "contact HW fault(stop)" },
            {162, "contact battery reverse voltage" },
            {163, "contact none cell" },
            {164, "contact abnormal delta voltage" },
            {165, "contact cable connect error(stop)" },
            {166, "contact cable open(stop)" },
            {167, "contact HW VOut" },
            {168, "contact HW OCP" },
            {169, "contact HW VBAT" },
            {170, "contact Voltage Upper Limit(stop)" },
            {171, "contact Voltage Lower Limit(stop)" },
            {172, "contact Current Upper Limit(stop)" },
            {173, "contact Current Lower Limit(stop)" },
            {174, "input over voltage(stop)" },
            {175, "input under voltage(stop)" },
            {176, "output over voltage(stop)" },
            {177, "battery over voltage(stop)" },
            {178, "battery under voltage(stop)" },
            {179, "battery over current" },
            {180, "battery over capacity" },
            {181, "CC FLOAT" },
            {182, "CV FLOAT" },
            {183, "PCB over temperature(stop)" },
            {184, "HW FAULT(stop)" },
            {185, "cable connect error(stop)" },
            {186, "cable open(stop)" },
            {187, "HW VOut" },
            {188, "HW OCP" },
            {189, "HW VBAT" }
        };*/

        public static Dictionary<int, (string, string)> ERROR_PACK_PLC = new Dictionary<int, (string, string)>()
        {
            //INDEX             DESCRIPTION                                                                                 Troubleshooting
            {0,       ("E-STOP - Power Box OP",                                             "Physical emergency stop button has been pressed in power panel op please check..")},
            {1,       ("E-STOP - Jig unit OP",                                              "Physical emergency stop button has been pressed in jig op please check.")},
            {2,       ("E-STOP - Hand HMI",                                                 "Physical emergency stop button has been pressed in Hand HMI please check.")},
            {3,       ("E-STOP - PCS",                                                      "Emergency stop button has been pressed in PCS UI")},
            {4,       ("E-STOP - Stacker crane",                                            "Emergency stop pressed during interface with Stacker Crane. Please check the status of Stacker Crane" )},
            {5,       ("Operation timeout - Main CDA Residual Pressure",                    "Residual pressure valve applied, no feedback detected, check the condition or wiring of the valve" )},
            {6,       ("Operation timeout - Precharger Power MC",                           "Magnetic contactor has exceeded its operating time. Check wiring. It may need to be replaced." )},
            {7,       ("Interface fail - Stacker crane",                                    "Timeout for interface with Stacker Crane. Please check the status of Stacker Crane" )},
            {8,       ("Safety door open - Center door",                                    "Safety door is not closed. Please close the safety door. If it is, wiring needs to be checked" )},
            {9,       ("Safety door open - Side door",                                      "Safety door is not closed. Please close the safety door. If it is, wiring needs to be checked" )},
            {10,      ("Short circuit detection - Main Box GPS Main MCCB RCD",              "Short circuit has been detected please check the wiring." )},
            {11,      ("Short circuit detection - Main Box UPS MCCB RCD",                   "Short circuit has been detected please check the wiring." )},
            {12,      ("Trip - Main Box GPS Main MCCB",                                     "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {13,      ("Trip - Main Box GPS Main MCCB RCD",                                 "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {14,      ("Trip - Main Box GPS Status Indicator MCB",                          "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {15,      ("Trip - Main Box GPS LED Light RCBO",                                "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {16,      ("Trip - Main Box GPS Cooling Fan MCB",                               "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {17,      ("Trip - Main Box GPS Power Meter 400V MCB",                          "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {18,      ("Trip - Main Box GPS Power Meter Control MCB",                       "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {19,      ("Trip - Main Box GPS Temperature Control MCB",                       "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {20,      ("Trip - Main Box UPS Status Indicator MCB",                          "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {21,      ("Trip - Main Box UPS Hub DC24V SMPS MCB",                            "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {22,      ("Trip - Main Box UPS Gateway DC24V SMPS MCB",                        "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {23,      ("Trip - Main Box UPS Socket Outlet RCBO",                            "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {24,      ("Trip - Main Box Hub DC24V MCB",                                     "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {25,      ("Trip - Main Box Gateway 1 DC24V MCB",                               "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {26,      ("Trip - Main Box Gateway 2 DC24V MCB",                               "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {27,      ("Trip - Power Box GPS MCCB",                                         "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {28,      ("Trip - Power Box GPS Status Indicator MCB",                         "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {29,      ("Trip - Power Box GPS LED Light RCBO",                               "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {30,      ("Trip - Power Box GPS Cooling Fan MCB",                              "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {31,      ("Trip - Power Box GPS Power Module 400V MCB",                        "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {32,      ("Trip - Power Box GPS Temperature Control MCB",                      "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {33,      ("Trip - Power Box GPS Interface Board 220V MCB",                     "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {34,      ("Trip - Power Box GPS Cooler Fan DC24V SMPS MCB ",                   "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {35,      ("Trip - Power Box UPS Status Indicator MCB",                         "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {36,      ("Trip - Power Box UPS Socket Outlet RCBO",                           "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {37,      ("Trip - Power Box UPS Interface Board 220V MCB",                     "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {38,      ("Trip - Power Box UPS Safety DC24V SMPS MCB",                        "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {39,      ("Trip - Power Box Water Cooler Fan DC24V MCB",                       "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {40,      ("Trip - Power Box Safety DC24V MCB",                                 "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {41,      ("Trip - Power Box PLC Output DC24V MCB",                             "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {42,      ("Trip - Power Box Servo Control DC24V MCB",                          "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {43,      ("Trip - Remote Box GPS LED Light RCBO",                              "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {44,      ("Trip - Remote Box GPS Cooling Fan MCB",                             "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {45,      ("Trip - Remote Box GPS Temperature Control MCB",                     "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {46,      ("Trip - Remote Box GPS Fan Control Board DC24V SMPS MCB",            "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {47,      ("Trip - Remote Box GPS Calibration Tray MCB",                        "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {48,      ("Trip - Remote Box GPS Tray Z-Axis Servo Amp MPS",                   "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {49,      ("Trip - Remote Box Fan Control Board DC24V MCB",                     "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {50,      ("Trip - Remote Box UPS Socket Outlet RCBO",                          "MCCB or MCB or RCBO has been triped, check overload factors and wiring" )},
            {51,      ("Cabinet cooling fan stop - Power Box inlet",                        "Cabinet cooling fan has stopped. If the cabinet door is closed, it is defective. Do a replacement or wiring check" )},
            {52,      ("Cabinet cooling fan stop - Power Box outlet",                       "Cabinet cooling fan has stopped. If the cabinet door is closed, it is defective. Do a replacement or wiring check" )},
            {53,      ("Cabinet cooling fan stop - Main Box 1",                             "Cabinet cooling fan has stopped. If the cabinet door is closed, it is defective. Do a replacement or wiring check" )},
            {54,      ("Cabinet cooling fan stop - Main Box 2",                             "Cabinet cooling fan has stopped. If the cabinet door is closed, it is defective. Do a replacement or wiring check" )},
            {55,      ("Cabinet cooling fan stop - Remote Box 1",                           "Cabinet cooling fan has stopped. If the cabinet door is closed, it is defective. Do a replacement or wiring check" )},
            {56,      ("Cabinet cooling fan stop - Remote Box 2",                           "Cabinet cooling fan has stopped. If the cabinet door is closed, it is defective. Do a replacement or wiring check" )},
            {57,      ("SPD Fault - Main Box GPS SPD",                                      "Fault is present in surge protection; check wiring and may need replacement." )},
            {58,      ("SPD Fault - Main Box UPS SPD",                                      "Fault is present in surge protection; check wiring and may need replacement." )},
            {59,      ("Cabinet temperature exceeded  - Main Box",                          "The temperature inside the electrical cabinet has exceeded the set temperature, an immediate check" )},
            {60,      ("Cabinet temperature exceeded  - Power Box",                         "The temperature inside the electrical cabinet has exceeded the set temperature, an immediate check" )},
            {61,      ("Cabinet temperature exceeded  - Remote Box",                        "The temperature inside the electrical cabinet has exceeded the set temperature, an immediate check" )},
            {62,      ("Leak detection - Water cooling unit",                               "A leak has been detected in the water-cooled unit. Check the water-cooled unit" )},
            {63,      ("Cabinet Door Open - Power Box",                                     "The door of the electric cabinet has opened. Please close the door" )},
            {64,      ("Cabinet Door Open - Remote Box",                                    "The door of the electric cabinet has opened. Please close the door" )},
            {65,      ("Cabinet Door Open - Main Box",                                      "The door of the electric cabinet has opened. Please close the door" )},
            {66,      ("Gateway Fault - Main Box Gateway 1",                                "A signal has been detected that the gateway is defective. Check the gateway" )},
            {67,      ("Gateway Fault - Main Box Gateway 2",                                "A signal has been detected that the gateway is defective. Check the gateway" )},
            {68,      ("SMPS Fault - Main Box Gateway SMPS",                                "There is a defect in the DC output of the SMPS. Check the wiring" )},
            {69,      ("SMPS Fault - Main Box Hub SMPS",                                    "There is a defect in the DC output of the SMPS. Check the wiring" )},
            {70,      ("SMPS Fault - Power Box Safety SMPS",                                "There is a defect in the DC output of the SMPS. Check the wiring" )},
            {71,      ("SMPS Fault - Power Box Water Cooling Fan SMPS",                     "There is a defect in the DC output of the SMPS. Check the wiring" )},
            {72,      ("Hub Fault - Main Box Hub",                                          "A signal has been detected that the switching hub is defective, check the hub" )},
            {73,      ("Operation timeout - Tray Align 1 Open",                             "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {74,      ("Operation timeout - Tray Align 1 Close",                            "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {75,      ("Operation timeout - Tray Align 2 Open",                             "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {76,      ("Operation timeout - Tray Align 2 Close",                            "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {77,      ("Operation timeout - Tray Align 3 Open",                             "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {78,      ("Operation timeout - Tray Align 3 Close",                            "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {79,      ("Operation timeout - Tray Align 4 Open ",                            "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {80,      ("Operation timeout - Tray Align 4 Close",                            "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {81,      ("Operation timeout - Tray Align 5 open",                             "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {82,      ("Operation timeout - Tray Align 5 Close",                            "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {83,      ("Operation timeout - Tray Calibration Open",                         "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {84,      ("Operation timeout - Tray Calibration Close",                        "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {85,      ("Operation timeout - Vacuum Main Open",                              "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {86,      ("Operation timeout - Vacuum Main Close",                             "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {87,      ("Operation timeout - Shutter Open",                                  "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {88,      ("Operation timeout - Shutter Close",                                 "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {89,      ("Servo value fault - Retry count exceeded",                          "Failed to communicate with servo valve Check the status of servo valve and communication Cable. It can be needed to change Servo valve." )},
            {90,      ("Drive fault - System Fault",                                        "Drive Fault - A system-internal error has occurred." )},
            {91,      ("Drive fault - Config Fault",                                        "Drive Fault - One or more configuration parameters are inconsistent or invalid." )},
            {92,      ("Drive fault - User Fault",                                          "Drive Fault - Error in user program at a Motion Control instruction or its use" )},
            {93,      ("Drive fault - Command Not Accepted",                                "Drive Fault - A Motion Control instruction cannot be executed because necessary requirements have not been met." )},
            {94,      ("Drive fault - Drive Fault",                                         "Drive Fault - Error in drive, please check the hardware" )},
            {95,      ("Drive fault - Sensor Fault",                                        "Drive Fault - Error in encoder system, please check the encoder" )},
            {96,      ("Drive fault - Dynamic Error",                                       "Drive Fault - Specified dynamic values are limited to permissible values." )},
            {97,      ("Drive fault - Communication Fault",                                 "Drive Fault - Communication error, Missing or faulty communication." )},
            {98,      ("Drive fault - SW Limit",                                            "Drive Fault - Software limit switch reached or overtraveled." )},
            {99,      ("Drive fault - HW Limit",                                            "Drive Fault - Hardware limit switch reached or overtraveled." )},
            {100,     ("Drive fault - Homing Error",                                       "Drive Fault - Error during homing operation, The homing cannot be completed." )},
            {101,     ("Drive fault - Following Error Fault",                               "Drive Fault - Following error limits exceeded" )},
            {102,     ("Drive fault - Positioning Fault",                                   "Drive Fault - Positioning error" )},
            {103,     ("Drive fault - Peripheral Error",                                    "Drive Fault - Error accessing a logical address" )},
            {104,     ("Drive fault - Adaption Error",                                      "Drive Fault - Error in automatic data transfer" )},
            {105,     ("Interlock Fail Error",                                              "Check the Unit Interlcock Screen" )},
            {106,     ("Fork Detect Error",                                                 "Check The Fork Detect Sensor Status" )},
            {107,     ("Tray Tilt Error",                                                   "Check the Tray Tilt Status and Sensor Status" )},
            {108,     ("Tray Detection Error",                                              "Check the Tray Align Status and Sensor Stauts" )},
            {109,     ("Ambient Inlet Fan Error",                                           "Check the Ambient Inlet Fan Status" )},
            {110,     ("Ambient Outlet Fan Error",                                          "Check the Ambient Outlet Fan Status" )},

            {130,     ("DMC Operation timeout - Tray Auto Coupler N2 Valve Open",           "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {131,     ("DMC Operation timeout - Tray Auto Coupler N2 Valve Close",          "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {132,     ("DMC Operation timeout - Supply Main Valve Open",                    "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {133,     ("DMC Operation timeout - Supply Main Valve Close",                   "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {134,     ("DMC Operation timeout - Supply Vent Valve Open",                    "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {135,     ("DMC Operation timeout - Supply Vent Valve Close",                   "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {136,     ("DMC Operation timeout - Supply N2  Valve Open",                     "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {137,     ("DMC Operation timeout - Supply N2 Valve Close",                     "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {138,     ("DMC Operation timeout - Supply Tray Valve Open",                    "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {139,     ("DMC Operation timeout - Supply Tray Valve Close",                   "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {140,     ("DMC Operation timeout - Drain Vent Valve Open",                     "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {141,     ("DMC Operation timeout - Drain Vent Valve Close",                    "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {142,     ("DMC Operation timeout - Drain N2 Valve Open",                       "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {143,     ("DMC Operation timeout - Drain N2 Valve Close",                      "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {144,     ("DMC Operation timeout - Drain Out Valve Open",                      "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {145,     ("DMC Operation timeout - Drain Out Valve Close",                     "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {146,     ("DMC Operation timeout - Supply Pipe Y Cylinder FWD",                "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {147,     ("DMC Operation timeout - Supply Pipe Y Cylinder BWD",                "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {148,     ("DMC Operation timeout - Supply Pipe Z Cylinder FWD",                "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {149,     ("DMC Operation timeout - Supply Pipe Z Cylinder BWD",                "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {150,     ("DMC Operation timeout - Drain Pipe Y Cylinder FWD",                 "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {151,     ("DMC Operation timeout - Drain Pipe Y Cylinder BWD",                 "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {152,     ("DMC Operation timeout - Leak Check Nozzle FWD",                     "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {153,     ("DMC Operation timeout - Leak Check Nozzle BWD",                     "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},

            {170,     ("M-Port Operation timeout - Tray Shift Open",                        "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},
            {171,     ("M-Port Operation timeout - Tray Shift Close",                       "Pneumatic cylinder exceeded operating time, adjust sensor, check wiring" )},

            {200,     ("Warning - Vacuum Trap Water Level",                                 "The water level of the Vacuum Trap has reached its limit, please check." )},
            {201,     ("PLC Exception - Failed to scale the value of analog ch0",           "Analog value of \"JIG 1 Lane Vacuum Sensor\" failed to scale beyond processable range, possibly due to faulty sensor or noise." )},
            {202,     ("PLC Exception - Failed to scale the value of analog ch1",           "Analog value of \"JIG 2 Lane Vacuum Sensor\" failed to scale beyond processable range, possibly due to faulty sensor or noise." )},
            {203,     ("PLC Exception - Failed to scale the value of analog ch2",           "Analog value of \"JIG 3 Lane Vacuum Sensor\" failed to scale beyond processable range, possibly due to faulty sensor or noise." )},
            {204,     ("PLC Exception - Failed to power on servo drive",                    "Failed to turn on the servo drive, usually occurs when you try to turn it on with a hardware fault" )},
            {205,     ("PLC Exception - Failed to reset servo drive",                       "Failed to reset the servo drive, usually occurs when attempting with a hardware fault." )},
            {206,     ("PLC Exception - Failed to axis homming",                            "Homming failed, usually occurs when the Home sensor is defective." )},
            {207,     ("PLC Exception - Failed to move Jog",                                "Jog move failed, usually occurs when attempted with a hardware fault." )},
            {208,     ("PLC Exception - Failed to move absolute",                           "Absolute Move failed, usually when attempted with a hardware fault." )},
            {209,     ("PLC Exception - Position Index is out of range",                    "Position Index is out of range. Check the input value" )},
            {210,     ("PLC Exception - Move command was duplicated",                       "The servo drive is already executing a command. Please try when the command is finished" )},
            {211,     ("PLC Exception - Servo drive is not ready",                          "Servo drive is not ready to execute the command. Check the power status" )},
            {212,     ("PLC Exception - Bad communication with SVR",                        "RS-485 Modbus ASCII communication with SVR is bad. Check the wiring, check the condition of the SVR" )},
            {213,     ("PLC Exception - SVR Value is out of range",                         "SVR Value is out of range. Check the input value" )},
            {214,     ("PLC Exception - Failed to interpret response from SVR",             "Unable to interpret frame answered by SVR. There may also be hardware fault." )},
            };

        public static Dictionary<int, (string, string)> ERROR_PACK_SBC = new Dictionary<int, (string, string)>()
        {
            //INDEX             DESCRIPTION                                                           Troubleshooting
            {1,       ("PCS - Tray Detection Failure",                                      "Check the Tray Detection Sensor")},

        };

        public static string[] OpModeList = { "-", "Rest", "CC Charge", "CCCV Charge", "CC Discharge", "CCCV Discharge", "OCV" };
        public static string[] OpModeShortList = { "-", "Rest", "CC", "CCCV", "DC", "DCDV", "OCV" };
        public static Color[] OpModeColorList = { Color.FromArgb(0x00, 0x00, 0x00),
                                                    Color.FromArgb(0x80, 0x80, 0x80),
                                                    Color.FromArgb(0x4C, 0xAF, 0x50),
                                                    Color.FromArgb(0x00, 0xBC, 0xD4),
                                                    Color.FromArgb(0xFF, 0x98, 0x00),
                                                    Color.FromArgb(0xF4, 0x43, 0x36),
                                                    Color.FromArgb(0x21, 0x96, 0xF3)};

        public static string[] StopList = { "-", "Time", "Volt", "Curr", "Capa" };
        public static string[] StopToOpModeList = { "-", "Rest", "CC Charge", "CV Charge", "CC Discharge", "CV Discharge", "OCV" };
        // 23.07.05 Ch Fault -> Error Pack 기준으로 변경 (13->17개)
        //public static string[] FaultList = {"Normal", "In OV", "In LV", "Out OV", "OVP", "UVP", "OCP" ,"OCapa", "CC FLOAT", "CV FLOAT", "OT", "HW Fault", "CableError", "CableOpen"};

        public static string[] FaultList =
        {
            "None",
            "Contact HW Fault",
            "Contact Battery Reverse Voltage",
            "Contact None Cell",
            "Contact Delta Voltage Overrange",
            "Contact Cable Connection Error",
            "Contact Cable Open",
            "Contact HW VOUT",
            "Contact HW OCP",
            "Contact HW VBAT",
            "Contact Voltage Upper Limit",
            "Contact Voltage Lower Limit",
            "Contact Current Upper Limit",
            "Contact Current Lower Limit",
            "Input Over Voltage",
            "Input Under Voltage",
            "Output Under Voltage",
            "Battery Over Voltage",
            "Battery Under Voltage",
            "Battery Over Current",
            "Battery Over Capacity",
            "CC Float",
            "CV Float",
            "PCB Over Temperature",
            "HW Fault",
            "Cable Connection Error",
            "Cable Connection Open",
            "HW VOUT",
            "HW OCP",
            "HW VBAT"
        };

        public static string[] CompleteList = { "Waiting", "Operating", "Completed", "Rcp Completed" };
        // 23.07.05 Basic Fault PC에서 Message 생성으로 변경
        // 23.11.24 PC에서 index 매칭해서 보냄(MQTT로 변경 후)
        public static string[] BasicFaultList = {
                "-",
                "Bad Channel Communication",
                "Bad Battery Temperature Board1 Communication",
                "Bad Battery Temperature Board2 Communication",
                "Bad Battery Temperature Board3 Communication",
                "Bad Battery Temperature Board4 Communication",
                "Bad FAN Communication",
                "Bad HV Communication",
                "Bad Storage Device",
                "Ethernet Link Down1",
                "Ethernet Link Down2",
                "Over range recipe",
                "Contact Fail(Channel Board)",
                "Contact Fail(Response Time Out)",
                "Channel Board Firmware Update Fail",
                "SMC Vacuum Check Fail",
                "HV Fail",
                // 23.11.24 PLC Comm, Fan Fault
                "Bad PLC Communication",
                "Fan Fault",
                "ServoValve Fault",
                "Calibration Fault"};
        public static string[] GlobalSetpointItem = {
#if false
            "Over Charge Voltage",
            "Over Discharge Voltage",
            "Over Charge Current",
            "Over Discharge Current",
            "Over Charge Capacity",
            "Over Discharge Capacity",
            "Upper battery temperature",
            "Lower battery temperature",
            "Contact resistance : ( PV - cell voltage )/current",
            "Poor contact voltage : PV - cell voltage",
            "Emergency stop lower limit voltage",
            "Emergency stop upper limit voltage",
            "Total charge and discharge capacity upper limit",
            //"Probe Pin cycle count",
            //"Vacuum Nozzle cycle count"
            "Temperature Deviation Between Batteries",
            "Ambient Temperature Deviation"
#else
            "Over Charge Voltage",
            "Over Discharge Voltage",
            "Over Charge Current",
            "Over Discharge Current",
            "Over Charge Capacity",
            "Over Discharge Capacity",
            "Upper Battery Temperature",
            "Lower Battery Temperature",
            "Contact Resistance : (PV - cell voltage) / current",
            "Poor Contact Voltage : PV - cell voltage",
            "Emergency Stop Lower Limit Voltage",
            "Emergency Stop Upper Limit Voltage",
            "Total Charge and Discharge Capacity Upper Limit",
            "Temperature Deviation Between Batteries",
            "Ambient Temperature Deviation"
#endif
        };
        // 24.03.19 MES 순서 다름 - MES 전용
        public static string[] GlobalSetpointItem_MES = {
#if false
            "Over Charge Voltage",
            "Over Charge Current",
            "Over Charge Capacity",
            "Over Discharge Voltage",
            "Over Discharge Current",
            "Over Discharge Capacity",
            "Upper battery temperature",
            "Lower battery temperature",
            "Contact resistance : ( PV - cell voltage )/current",
            "Poor contact voltage : PV - cell voltage",
            "Emergency stop lower limit voltage",
            "Emergency stop upper limit voltage",
            "Total charge and discharge capacity upper limit",
            //"Probe Pin cycle count",
            //"Vacuum Nozzle cycle count"
            "Temperature Deviation Between Batteries",
            "Ambient Temperature Deviation"
#else
            "Over Charge Voltage",
            "Over Discharge Voltage",
            "Over Charge Current",
            "Over Discharge Current",
            "Over Charge Capacity",
            "Over Discharge Capacity",
            "Upper Battery Temperature",
            "Lower Battery Temperature",
            "Contact Resistance : (PV - cell voltage) / current",
            "Poor Contact Voltage : PV - cell voltage",
            "Emergency Stop Lower Limit Voltage",
            "Emergency Stop Upper Limit Voltage",
            "Total Charge and Discharge Capacity Upper Limit",
            "Temperature Deviation Between Batteries",
            "Ambient Temperature Deviation"
#endif
        };
        public static string[] GlobalSetpointID = {
                "GSP1",
                "GSP2",
                "GSP3",
                "GSP4",
                "GSP5",
                "GSP6",
                "GSP7",
                "GSP8",
                "GSP9",
                "GSP10",
                "GSP11",
                "GSP12",
                "GSP13",
                "GSP14",
                "GSP15"
        };
        public static string[] GlobalSetpointContactItem = {
                "Contact check Time",               // operation time (index:1)
                "Contact check Current upper limit", // x
                "Contact check Current lower limit", // operation current (index:0)
                "Contact check Voltage upper limit", // x
                "Contact check Voltage lower limit", // x
                "Contact check delta voltage",      // delta max (min은 0으로 내리기) (index:5,6)
                "Contact check Current set point",  //x
                "Contact check Start voltage"       // pass voltage (index:3)
                // retime = 0(전류인가후 그다음 스텝 사이 rest time), (index:2)
                // reverse voltage  = 0(id체크안할때 사용했던 항목 - 삭제예정), (index:4)
        };
        public static string[] GlobalSetpointContactID = {
                "GSP16",
                "GSP17",
                "GSP18",
                "GSP19",
                "GSP20",
                "GSP21",
                "GSP22",
                "GSP23"
        };
        public static string[] RcpContactIndex = {
            "Ct_Enable", // 0:false, 1:true
            "Ct_Time",
            "Ct_CurrentSetPoint",
            "Ct_CurrentUpperLimit",
            "Ct_CurrentLowerLimit",
            "Ct_StartVoltage",
            "Ct_DeltaVoltage",
            "Ct_VoltageUpperLimit",
            "Ct_VoltageLowerLimit"
        };
        public static string[] ContactDefaultValue = {
                "0",    // Contact Check Time
                "1000", // Current Set Point
                "3000", // Current Upper Limit
                "0",    // Current Lower Limit
                "4200", // Start Voltage
                "2000", // Delta Voltage
                "4200", // Voltage Upper Limit
                "2900", // Voltage Lower Limit
                "0"     // 인덱스 맞추기
        };
        public static string[] GlobalSetpointDefaultValue = {
                "4205",     // RS1
                "2995",     // RS2
                "88000",    // RS3
                "88000",    // RS4
                "88000",    // RS5
                "88000",    // RS6
                "50",       // RS7
                "0",        // RS8
                "50",       // RS9
                "1000",     // RS10
                "0",        // RS11 (사용 X)
                "4900",     // RS12 (사용 X)
                "999999",   // RS13
                "20",       // RS14
                "100"       // RS15 (사용 X)
        };

        public static string[] SafetyEnable = {
#if false
            // 0-none,1-cccv,2-cc,3-dc,4-dv,5-ocv,6-rest
            // 0, 5는 모든 항목에 포함
            "0,1,2,3,4,5,6",//CV1/CC2/DC3/DV4/REST6
            "0,1,2,3,4,5,6",//CV1/CC2/DC3/DV4/REST6
            "0,5,6",//REST6
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,5",//CV1/CC2
            "0,3,4,5",//DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,5,6",//REST6
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5,6",//CV1/CC2/DC3/DV4/REST6
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5,6",//CV1/CC2/DC3/DV4/REST6
            "0,1,2,3,4,5,6",//CV1/CC2/DC3/DV4/REST6
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            "0,1,2,3,4,5",//CV1/CC2/DC3/DV4
            // "0,1,2,3,4,5"//CC/CV/DC/DV // 23.12.14 임시보류, 주변 온도편차는 채널별 설정이 아님, basic에 추가하려했으나 값을 넣는 방식이 필요해서 못넣음, 보류
#else
            // 0-none,1-cv(cccv),2-cc,3-dc,4-dv(dcdv),5-ocv,6-rest
            "0,1,2,3,4,5,6",
            "0,1,2,3,4,5,6",
            "0,6",
            "0,1,4",
            "0,1,2,3,4", //5
            "0,1,2",
            "0,3,4",
            "0,1,2,3,4",
            "0,6",
            "0,1,2,3,4", //10

            "0,1,4",
            "0,1,2,3,4",
            "0,1,2,3,4",
            "0,1,2,3,4",
            "0,1,2,3,4", //15
            "0,1,2,3,4,6",
            "0,1,2,3,4,6",
            ""/*"0,1,2,3,4,6"*/,
            ""/*"0,1,2,3,4,6"*/,
            "0,1,2,3,4", //20

            "0,1,2,3,4",
            "0,1,2,3,4",
            "0,1,2,3,4",
            "0,1,2,3,4",
            "0,1,4", //25
            "0,1,2,3,4",
            "0,1,2,3,4,6",
            ""/*"0,1,2,3,4"*/,
            ""/*"0,1,2,3,4"*/,
            ""/*"0,1,2,3,4"*/,

            ""/*"0,1,2,3,4"*/,
            ""/*"0,1,2,3,4"*/,
            ""/*"0,1,2,3,4"*/
#endif
        };

        // operation num별 setpoint num 포함 여부
        public static int[][] OperationSetpointEnable = { 
            //new int[] { 3 ,103, 201, 202, 203, 204, 205, 301 }, // rest
            new int[] { 3 , 4, 103, 201, 202, 203, 205, 206, 207, 301 }, // rest - 실제 레시피 내려오는 기준
            // cc(cc charge)
            new int[] { 2, 3, 101 ,103, 201, 202, 203, 204, 205, 206, 207, 401, 402, 501, 502, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512, 513, 514, 515, 701, 702, 801, 802, 803, 804, 805, 806, 807, 808 },
            // cccv (cccv charge)
            new int[] { 1, 2, 3, 102 ,103, 201, 202, 203, 204, 205, 206, 207, 401, 402, 501, 502, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512, 513, 514, 515, 701, 702, 801, 802, 803, 804, 805, 806, 807, 808 },
            // dc (cc discharge)
            new int[] { 2, 3, 101 ,103, 201, 202, 203, 204, 205, 206, 207, 401, 402, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512, 513, 514, 515, 601, 602, 701, 702, 801, 802, 803, 804, 805, 806, 807, 808 },
            // dcdv (cccv discharge)
            new int[] { 1, 2, 3, 102 ,103, 201, 202, 203, 204, 205, 206, 207, 401, 402, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512, 513, 514, 515, 601, 602, 701, 702, 801, 802, 803, 804, 805, 806, 807, 808 },
            // dv (cccv discharge)
            new int[] { 1, 2, 3, 102 ,103, 201, 202, 203, 204, 205, 206, 207, 401, 402, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512, 513, 514, 515, 601, 602, 701, 702, 801, 802, 803, 804, 805, 806, 807, 808 },
            // cv (cccv charge)
            new int[] { 1, 2, 3, 102 ,103, 201, 202, 203, 204, 205, 206, 207, 401, 402, 501, 502, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512, 513, 514, 515, 701, 702, 801, 802, 803, 804, 805, 806, 807, 808 },
        };

        public static int[][] SafetyItemEnable = {
#if false //기존
            // 4,5,6,7 min, max, time, count - 음영처리할 index만 적기
            // 4,5,6,7 value, count, value1(time), value2(min) - 음영처리할 index만 적기
            // 값, 범위(%), 온도 -> max에만 적기
            new int[]{5,6,7},//value                     "1.Voltage Upper limit",
            new int[]{5,6,7},//value                     "2.Voltage Lower Limit",
            new int[]{5,6,7},//value                       "3.Voltage fluctuation",
            new int[]{5,6,7},//value                  "4.Voltage absolute tolerance",
            new int[]{5},//value value1 value2    "5.Voltage absolute fluctuation",
            new int[]{6,7},//value count        "6.Continous Voltage drop",
            new int[]{6,7},//value count        "7.Continous Voltage rise",
            new int[]{5},//value value1 value2             "8.Voltage change rate with in a specified time",
            new int[]{5,6,7},//value                       "9.Leakage Current",
            new int[]{5,6,7},//value                   "10.Current absolute tolerance (delta current)",
            new int[]{5},//value value1 value2     "11.Current absolute fluctation (delta current)",
            new int[]{5,6,7},//value              "12.Capacity Upper Limit",
            new int[]{5,6,7},//value              "13.Capacity Lower limit",
            new int[]{5,6,7},//value            "14.Energy Upper limit",
            new int[]{5,6,7},//value            "15.Energy Lower limit",
            new int[]{5,6,7},//value           "16.Temperature rise",//시간(sec),기울기(min,max)   
            new int[]{5,7},//value value1        "17.Temperature rise trend",
            new int[]{5,6,7},//value                        "18.Air pressure protection lower limit",
            new int[]{5,6,7},//value                  "19.Air pressure protection upper limit",
            new int[]{5,6,7},//value                  "20.Current Upper Limit",
            new int[]{5,6,7},//value                    "21.Current Lower Limit",
            new int[]{5,7},//value value1                  "22.Abnormal Current",
            new int[]{5,7},//value value1                  "23.Instantaneous Current Rise",
            new int[]{},//value count value1 value2                  "24.Continuous Current Rise",
            new int[]{},//value count value1 value2                    "25.Current Rise after Process Ends",
            new int[]{4,6,7},//범위(%)                "26.Current Fluctuation between Channels",
            new int[]{ 4, 6, 7 }//온도(°C)max                "27.Temperature Deviation between Batteries",
            // 28 삭제
#else
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5},
            new int[]{6,7},
            new int[]{6,7},
            new int[]{5},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{6,7},
            new int[]{6,7},
            new int[]{},
            new int[]{},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{5,6,7},
            new int[]{6,7},
            new int[]{5,6,7},
            new int[]{6,7}
#endif
        };

        public static string[] SafetyTestItem = {
#if false //기존
            "SS1. Voltage upper limit",
            "SS2. Voltage lower limit",
            "SS3. Voltage fluctuation",
            "SS4. Voltage absolute tolerance",
            "SS5. Voltage absolute fluctation",
            "SS6. Continous voltage drop",
            "SS7. Continous voltage rise",
            "SS8. Voltage change rate with in a specified time",
            "SS9. Leakage current",
            "SS10. Current absolute tolerance (CC / DC)",
            "SS11. Current absolute fluctuation (CV)",
            "SS12. Capacity upper limit",
            "SS13. Capacity lower limit",
            "SS14. Energy upper limit",
            "SS15. Energy lower limit",
            "SS16. Temperature rise",
            "SS17. Temperature rise trend",
            "SS18. Air pressure protection lower limit", //사용안함
            "SS19. Air pressure protection upper limit ", //사용안함
            "SS20. Current upper limit",
            "SS21. Current lower limit",
            "SS22. Charge to set voltage within specified time",
            "SS23. Set voltage exceeded within specified time",
            "SS24. Abnormal point fluctuation of CC / DC voltage",
            "SS25. CV current abnormal point fluctuation",
            "SS26. Undercurrent",
            "SS27. Realtime capacity upper limit",
            "SS28. IDLE Voltage upper limit", //사용안함
            "SS29. IDLE Voltage lower limit", //사용안함
            "SS30. IDLE Leakage current", //사용안함
            "SS31. IDLE Voltage fluctuation", //사용안함
            "SS32. IDLE Temperature rise", //사용안함
            "SS33. IDLE Temperature rise trend" //사용안함
#else //신규 250901
            "SS1.Voltage upper limit",
            "SS2.Voltage lower limit",
            "SS3.Voltage fluctuation",
            "SS4.Voltage absolute tolerance",
            "SS5.Voltage absolute fluctation",
            "SS6.Continous voltage drop",
            "SS7.Continous voltage rise",
            "SS8.Voltage change rate with in a specified time",
            "SS9.Leakage current",
            "SS10.Current absolute tolerance (CC / DC)",
            "SS11.Current absolute fluctuation (CV)",
            "SS12.Capacity upper limit",
            "SS13.Capacity lower limit",
            "SS14.Energy upper limit",
            "SS15.Energy lower limit",
            "SS16.Temperature rise",
            "SS17.Temperature rise trend",
            "SS18.Air pressure protection lower limit", //사용안함
            "SS19.Air pressure protection upper limit ", //사용안함
            "SS18.Current upper limit",
            "SS19.Current lower limit",
            "SS20.Charge to set voltage within specified time",
            "SS21.Set voltage exceeded within specified time",
            "SS22.Abnormal point fluctuation of CC / DC voltage",
            "SS23.CV current abnormal point fluctuation",
            "SS24.Undercurrent",
            "SS25.Realtime capacity upper limit",
            "SS28.IDLE Voltage upper limit", //사용안함
            "SS29.IDLE Voltage lower limit", //사용안함
            "SS30.IDLE Leakage current", //사용안함
            "SS31.IDLE Voltage fluctuation", //사용안함
            "SS32.IDLE Temperature rise", //사용안함
            "SS33.IDLE Temperature rise trend" //사용안함
#endif
        };

        public static string[] SafetyTestDefaultValue = {
            //default 값 재정의 필요
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1",
            "1"
        };

        public static string[] SafetyTestDefaultUnit = {
#if false
            "mV", //1
            "mV", //2
            "△mV", //3
            "mV", //4
            "mV", //5
            "mV", //6
            "mV", //7
            "mV/S", //8
            "mA", //9
            "mA", //10
            "mA", //11
            "mAh", //12
            "mAh", //13
            "mWh", //14
            "mWh", //15
            "△℃", //16
            "△℃", //17
            "kPa", //18
            "kPa", //19
            "mA", // 23.12.18 20, 21번 V->A 변경
            "mA", //21
            "mV", //22
            "mV", //23
            "mV", //24
            "mA", //25
            "mA", //26
            "℃", //27
            "℃" //28
#else
            "mV",
            "mV",
            "mV",
            "mV",
            "mV",
            "mV",
            "mV",
            "mV",
            "mA",
            "mA",
            "mA",
            "mAh",
            "mAh",
            "mAh",
            "mAh",
            "℃",
            "℃",
            "kPa",
            "kPa",
            "mA",
            "mA",
            "mV",
            "mV",
            "mV",
            "mA",
            "%",
            "mAh",
            "mV",
            "mV",
            "mA",
            "mV",
            "℃",
            "℃"
#endif
        };

        public static string[,] boxstatus_testdatalist = {
            {//1
                "Battery current fluctuation detection",
                "± 0.3% of set current"
                //"+- 0.3% of set current"
            },
            {//2
                "Battery overcurrent detection",
                "10% or more of the set current"
            },
            {//3
                "Battery overvoltage detection",
                "0.3% or more of the set voltage"
            },
            {//4
                "Battery undervoltage detection",
                "not more than 0.3% of the set voltage"
            },
            {//5
                "Continuous drop detection of battery voltage",
                "-25mV cumulative 5 times/1 second interval"
            },
            {//6
                "Instantaneous current rise detection",
                "Rise over 500mA"
            },
            {//7
                "Continuous current rise detection",
                "Over 100mA accumulated 5 times/second"
            },
            {//8
                "Detect voltage rise in Rest section",
                "100mV or higher"
            },
            {//9
                "Detect voltage instantaneous rise",
                "±50mV or higher"
            },
            {//10
                "Detect voltage changes",
                "5mV 1 min or less"
            },
            {//11
                "Detect voltage deviation between channels",
                "50mV less than the overall average voltage"
            },
            {//12
                "Current sensing after process end",
                "20mA/20 seconds after process completion"
            },
            {//13
                "Detect reverse-inserted cells",
                "-100mV or higher"
            },
            {//14
                "Detect excess battery temperature",
                ""
            },
            {//15
                "Smoke detection",
                ""
            },
            {//16
                "Check emergency switch operation",
                ""
            },
            {//17
                "Check to save setup time interval",
                ""
            },
            {//18
                "Detect short circuit",
                ""
            },
            {//19
                "Check tray for reverse insertion",
                ""
            },
            {//20
                "Detect excess battery capacity",
                "5% of set capacity"
            },
            {//21
                "Detect battery temperature deviation",
                ""
            },
            {//22
                "Detect ambient temperature deviation",
                ""
            },
            {//23
                "Check abnormal temperature sensor",
                ""
            },
            // 23.07.13 Safety 추가 및 기존항목(1~11번) 변경
            {//24
                "Detect lower limit battery capacity",
                "5% of set stop capacity"
            },
            {//25
                "Detect current in Rest section",
                "100mA or higher"
            },
            {//26
                "Battery low current detection",
                "10% or more of the set current"
            },
            {//27
                "Detect of current fluctuations between channels",
                ""
            },
            {//28
                "Detect lower limit battery temperature",
                ""
            },
            {//29
                "Continuous rise detection of battery voltage",
                "25mV cumulative 5 times/1 second interval"
            },
            {//30
                "Detect voltage instantaneous drop",
                "-100mV or higher"
            },
            // 23.11.27 접촉저항/전압 항목 추가
            {//31
                "Detect interfacial resistance",
                "0.0125Ω or higher"
            },
            {//32
                "Detect interfacial voltage",
                "1000mV or higher"
            },
            {//33
                "Continuous Temperature Change Detection",
                "22℃,30%,10sec"
            },
            {//34
                "Exceed Vacuum Detection",
                "±3kPa"
            }

        };
        public static Color GetRandColor(int index)
        {

            index += skip_index;
            byte red = 0;
            byte green = 0;
            byte blue = 0;

            for (int t = 0; t <= index / 8; t++)
            {
                int index_a = (index + t) % 8;
                int index_b = index_a / 2;

                //Color writers, take on values of 0 and 1
                int color_red = index_a % 2;
                int color_blue = index_b % 2;
                int color_green = ((index_b + 1) % 3) % 2;

                int add = 255 / (t + 1);

                red = (byte)(red + color_red * add);
                green = (byte)(green + color_green * add);
                blue = (byte)(blue + color_blue * add);
            }

            if (red > 200 && green > 200)
            {
                skip_index++;
                return GetRandColor(index);
            }

            Color color = Color.FromArgb(red, green, blue);
            return color;
        }

        // 23.06.08 Ch fix Color 추가
        public static Color[] CHART_COLOR = {
            Color.FromArgb(0xff,0x45,0x69), // ch1
            Color.FromArgb(0x48,0xd1,0xcc), // ch2
            Color.FromArgb(0x69,0x69,0x69), // ch3
            Color.FromArgb(0x2f,0x4f,0x4f), // ch4
            Color.FromArgb(0x55,0x6b,0x2f), // ch5
            Color.FromArgb(0x8b,0x45,0x13), // ch6
            Color.FromArgb(0x6b,0x8e,0x23), // ch7
            Color.FromArgb(0x2e,0x8e,0x23), // ch8
            Color.FromArgb(0x7f,0,0),       // ch9
            Color.FromArgb(0x19,0x19,0x70), // ch10
            Color.FromArgb(0x80,0x80,0),    // ch11
            Color.FromArgb(0x48,0x3d,0x8b), // ch12
            Color.FromArgb(0xb2,0x22,0x22), // ch13
            Color.FromArgb(0x5f,0x9e,0xa0), // ch14
            Color.FromArgb(0x77,0x88,0x99), // ch15
            Color.FromArgb(0,0x80,0),       // ch16
            Color.FromArgb(0x3c,0xb3,0x71), // ch17
            Color.FromArgb(0xbc,0x8f,0x8f), // ch18
            Color.FromArgb(0x66,0x33,0x99), // ch19
            Color.FromArgb(0xbd,0xb7,0x6b), // ch20
            Color.FromArgb(0x46,0x82,0xb4), // ch21
            Color.FromArgb(0xd2,0x69,0x1e), // ch22
            Color.FromArgb(0x9a,0xcd,0x32), // ch23
            Color.FromArgb(0x20,0xb2,0xaa), // ch24
            Color.FromArgb(0,0,0x8b),       // ch25
            Color.FromArgb(0x4b,0,0x82),    // ch26
            Color.FromArgb(0x32,0xcd,0x32), // ch27
            Color.FromArgb(0xda,0xa5,0x20), // ch28
            Color.FromArgb(0x8f,0xbc,0x8f), // ch29
            Color.FromArgb(0x80,0,0x80),    // ch30
            Color.FromArgb(0xb0,0x30,0x60), // ch31
            Color.FromArgb(0xd2,0xb4,0x8c), // ch32
            Color.FromArgb(0x66,0xcd,0xaa), // ch33
            Color.FromArgb(0x99,0x32,0xcc), // ch34
            Color.FromArgb(0xff,0,0),       // ch35
            Color.FromArgb(0xff,0xa5,0),    // ch36
            Color.FromArgb(0xff,0xd7,0),    // ch37
            Color.FromArgb(0xff,0xff,0),    // ch38
            Color.FromArgb(0xc7,0x15,0x85), // ch39
            Color.FromArgb(0,0,0xcd),       // ch40
            Color.FromArgb(0x7f,0xff,0),    // ch41
            Color.FromArgb(0,0xff,0),       // ch42
            Color.FromArgb(0xba,0x55,0xd3), // ch43
            Color.FromArgb(0,0xff,0x7f),    // ch44
            Color.FromArgb(0xe9,0x96,0x7a), // ch45
            Color.FromArgb(0xdc,0x14,0x3c), // ch46
            Color.FromArgb(0,0xff,0xff),    // ch47
            Color.FromArgb(0,0xbf,0xff),    // ch48
            Color.FromArgb(0xf4,0xa4,0x60), // ch49
            Color.FromArgb(0x93,0x70,0xdb), // ch50
            Color.FromArgb(0,0,0xff),       // ch51
            Color.FromArgb(0xa0,0x20,0xf0), // ch52
            Color.FromArgb(0xf0,0x80,0x80), // ch53
            Color.FromArgb(0xad,0xff,0x2f), // ch54
            Color.FromArgb(0xd8,0xbf,0xd8), // ch55
            Color.FromArgb(0xff,0x7f,0x50), // ch56
            Color.FromArgb(0xff,0,0xff),    // ch57
            Color.FromArgb(0xdb,0x70,0x93), // ch58
            Color.FromArgb(0xf0,0xe6,0x8c), // ch59
            Color.FromArgb(0xff,0xff,0x54), // ch60
            Color.FromArgb(0x64,0x95,0xed), // ch61
            Color.FromArgb(0xdd,0xa0,0xdd), // ch62
            Color.FromArgb(0xad,0xd8,0xe6), // ch63
            Color.FromArgb(0xff,0x14,0x93), // ch64
            Color.FromArgb(0x7b,0x68,0xee), // ch65
            Color.FromArgb(0xee,0x82,0xee), // ch66
            Color.FromArgb(0x98,0xfb,0x98), // ch67
            Color.FromArgb(0x87,0xce,0xfa), // ch68
            Color.FromArgb(0x7f,0xff,0xd4), // ch69
            Color.FromArgb(0xff,0x69,0xb4), // ch70
            Color.FromArgb(0xff,0xe4,0xc4), // ch71
            Color.FromArgb(0xff,0xc0,0xcb), // ch72

            // 73~96 ch 색상 재정의 필요
            Color.FromArgb(0xff,0x45,0x69), // ch73
            Color.FromArgb(0x48,0xd1,0xcc), // ch74
            Color.FromArgb(0x69,0x69,0x69), // ch75
            Color.FromArgb(0x2f,0x4f,0x4f), // ch76
            Color.FromArgb(0x55,0x6b,0x2f), // ch77
            Color.FromArgb(0x8b,0x45,0x13), // ch78
            Color.FromArgb(0x6b,0x8e,0x23), // ch79
            Color.FromArgb(0x2e,0x8e,0x23), // ch80
            Color.FromArgb(0x7f,0,0),       // ch81
            Color.FromArgb(0x19,0x19,0x70), // ch82
            Color.FromArgb(0x80,0x80,0),    // ch83
            Color.FromArgb(0x48,0x3d,0x8b), // ch84
            Color.FromArgb(0xb2,0x22,0x22), // ch85
            Color.FromArgb(0x5f,0x9e,0xa0), // ch86
            Color.FromArgb(0x77,0x88,0x99), // ch87
            Color.FromArgb(0,0x80,0),       // ch88
            Color.FromArgb(0x3c,0xb3,0x71), // ch89
            Color.FromArgb(0xbc,0x8f,0x8f), // ch90
            Color.FromArgb(0x66,0x33,0x99), // ch91
            Color.FromArgb(0xbd,0xb7,0x6b), // ch92
            Color.FromArgb(0x46,0x82,0xb4), // ch93
            Color.FromArgb(0xd2,0x69,0x1e), // ch94
            Color.FromArgb(0x9a,0xcd,0x32), // ch95
            Color.FromArgb(0x20,0xb2,0xaa), // ch96
        };

        public static Color[] CHAMBER_COLOR = {
            Color.FromArgb(0xff,0x45,0x69), // chamber1
            Color.FromArgb(0x48,0xd1,0xcc), // chamber2
            Color.FromArgb(0x69,0x69,0x69), // chamber3
            Color.FromArgb(0x2f,0x4f,0x4f), // chamber4
            Color.FromArgb(0x55,0x6b,0x2f), // chamber5
            Color.FromArgb(0x8b,0x45,0x13), // chamber6
            Color.FromArgb(0x6b,0x8e,0x23), // chamber7
            Color.FromArgb(0x2e,0x8e,0x23), // chamber8
            Color.FromArgb(0x7f,0,0),       // chamber9
            Color.FromArgb(0x19,0x19,0x70), // chamber10
            Color.FromArgb(0x80,0x80,0),    // chamber11
            Color.FromArgb(0x48,0x3d,0x8b), // chamber12
            Color.FromArgb(0xb2,0x22,0x22), // chamber13
            Color.FromArgb(0x5f,0x9e,0xa0), // chamber14
            Color.FromArgb(0x77,0x88,0x99), // chamber15
            Color.FromArgb(0,0x80,0),       // chamber16
            Color.FromArgb(0x3c,0xb3,0x71), // chamber17
            Color.FromArgb(0xbc,0x8f,0x8f), // chamber18
            Color.FromArgb(0x66,0x33,0x99), // chamber19
            Color.FromArgb(0xbd,0xb7,0x6b), // chamber20
            Color.FromArgb(0x46,0x82,0xb4), // chamber21
            Color.FromArgb(0xd2,0x69,0x1e), // chamber22
            Color.FromArgb(0x9a,0xcd,0x32), // chamber23
            Color.FromArgb(0x20,0xb2,0xaa), // chamber24
            Color.FromArgb(0,0,0x8b),       // chamber25
            Color.FromArgb(0x4b,0,0x82),    // chamber26
            Color.FromArgb(0x32,0xcd,0x32), // chamber27
            Color.FromArgb(0xda,0xa5,0x20), // chamber28
            Color.FromArgb(0x8f,0xbc,0x8f), // chamber29
            Color.FromArgb(0x80,0,0x80),    // chamber30
            Color.FromArgb(0xb0,0x30,0x60), // chamber31
            Color.FromArgb(0xd2,0xb4,0x8c), // chamber32
            Color.FromArgb(0x66,0xcd,0xaa), // chamber33
            Color.FromArgb(0x99,0x32,0xcc), // chamber34
            Color.FromArgb(0xff,0,0),       // chamber35
            Color.FromArgb(0xff,0xa5,0),    // chamber36
            Color.FromArgb(0xff,0xd7,0),    // chamber37
            Color.FromArgb(0xff,0xff,0),    // chamber38
            Color.FromArgb(0xc7,0x15,0x85), // chamber39
            Color.FromArgb(0,0,0xcd),       // chamber40
            Color.FromArgb(0x7f,0xff,0),    // chamber41
            Color.FromArgb(0,0xff,0),       // chamber42
            Color.FromArgb(0xba,0x55,0xd3), // chamber43
            Color.FromArgb(0,0xff,0x7f),    // chamber44
            Color.FromArgb(0xe9,0x96,0x7a), // chamber45
            Color.FromArgb(0xdc,0x14,0x3c), // chamber46
            Color.FromArgb(0,0xff,0xff),    // chamber47
            Color.FromArgb(0,0xbf,0xff),    // chamber48
            Color.FromArgb(0xf4,0xa4,0x60), // chamber49
            Color.FromArgb(0x93,0x70,0xdb), // chamber50
            Color.FromArgb(0,0,0xff),       // chamber51
            Color.FromArgb(0xa0,0x20,0xf0), // chamber52
            Color.FromArgb(0xf0,0x80,0x80), // chamber53
            Color.FromArgb(0xad,0xff,0x2f), // chamber54
            Color.FromArgb(0xd8,0xbf,0xd8), // chamber55
            Color.FromArgb(0xff,0x7f,0x50), // chamber56
            Color.FromArgb(0xff,0,0xff),    // chamber57
            Color.FromArgb(0xdb,0x70,0x93), // chamber58
            Color.FromArgb(0xf0,0xe6,0x8c), // chamber59
            Color.FromArgb(0xff,0xff,0x54), // chamber60
            Color.FromArgb(0x64,0x95,0xed), // chamber61
            Color.FromArgb(0xdd,0xa0,0xdd), // chamber62
            Color.FromArgb(0xad,0xd8,0xe6), // chamber63
            Color.FromArgb(0xff,0x14,0x93), // chamber64
            Color.FromArgb(0x7b,0x68,0xee), // chamber65
            Color.FromArgb(0xee,0x82,0xee), // chamber66
            Color.FromArgb(0x98,0xfb,0x98), // chamber67
            Color.FromArgb(0x87,0xce,0xfa), // chamber68
            Color.FromArgb(0x7f,0xff,0xd4), // chamber69
            Color.FromArgb(0xff,0x69,0xb4), // chamber70
            Color.FromArgb(0xff,0xe4,0xc4), // chamber71
            Color.FromArgb(0xff,0xc0,0xcb), // chamber72

            // 73~78 chamber 색상 재정의 필요
            Color.FromArgb(0xff,0xc0,0xcb), // chamber73
            Color.FromArgb(0xff,0xc0,0xcb), // chamber74
            Color.FromArgb(0xff,0xc0,0xcb), // chamber75
            Color.FromArgb(0xff,0xc0,0xcb), // chamber76
            Color.FromArgb(0xff,0xc0,0xcb), // chamber77
            Color.FromArgb(0xff,0xc0,0xcb), // chamber78
        };

        public static UNIT_MODE current_mode = UNIT_MODE.NONE;

        public static Dictionary<int, (string, string)> INTERLOCK_PACK_PCS = new Dictionary<int, (string, string)>()
        {
            //INDEX             DESCRIPTION                                                                                             Troubleshooting
            {1, ("Tray alignment cannot be used when tray is moving.",                                                            "Proceed after tray has finished moving")},
            {2, ("Tray alignment cannot be used when tray is up or down.",                                                        "Proceed after tray has been lowered")},
            {3, ("Tray alignment cannot be used when front shutter is open.",                                                     "Proceed after front shutter has closed")},
            {4, ("Tray Up cannot be used when tray is not aligned.",                                                              "Proceed after tray is aligned")},
            {5, ("Tray Up cannot be used when front shutter is open.",                                                            "Proceed after front shutter has closed")},
            {6, ("Tray Up cannot be used when tray is at the upper limit position.",                                              "Check the upper limit sensor")},
            {7, ("Tray Down cannot be used when tray is not aligned.",                                                            "Proceed after tray is aligned")},
            {8, ("Tray Down cannot be used when front shutter is open.",                                                          "Proceed after front shutter has closed")},
            {9, ("Tray Down cannot be used when tray is at the lower limit position.",                                            "Check the lower limit sensor")},
            {10,("Tray Home cannot be used when tray is not aligned.",                                                           "Proceed after tray is aligned")},
            {11,("Tray Home cannot be used when front shutter is open.",                                                         "Proceed after front shutter has closed")},
            {12,("Calibration power cannot be used when tray is not aligned.",                                                   "Proceed after tray is aligned")},
            {13,("Door cannot be used in any mode except maintenance or when the key is in local mode.",                         "Check the current mode and key")},
            {14,("Shutter cannot be used during fork detection.",                                                                "Check the fork detection sensor")},
            {15,("Shutter cannot be used when tray is moving.",                                                                  "Proceed after tray has finished moving")},
            {16,("Shutter cannot be used when tray is up.",                                                                      "Proceed after tray has been lowered")},
            {17,("Shutter cannot be used when tray is aligned.",                                                                 "Proceed after tray is aligned")},
            {18,("Tray setting cannot be used when tray is moving.",                                                             "Proceed after tray has finished moving")},
            {19,("Tray setting cannot be used when tray is up.",                                                                 "Proceed after tray has been lowered")},
            {20,("Tray setting cannot be used when tray is aligned.",                                                            "Proceed after tray is aligned")},
            {21,("Tray setting cannot be used when front shutter is closed.",                                                    "Proceed after front shutter has opened")},
            {22,("Cleaning setting cannot be used when tray is moving.",                                                         "Proceed after tray has finished moving")},
            {23,("Cleaning setting cannot be used when tray is up.",                                                             "Proceed after tray has been lowered")},
            {24,("Cleaning setting cannot be used when tray is aligned.",                                                        "Proceed after tray is aligned")},
            {25,("Cleaning setting cannot be used when front shutter is closed.",                                                "Proceed after front shutter has opened")},
            {26,("Tray control cannot be used in Production mode.",                                                              "Proceed in the Maint or Manual mode")},
            {27,("Vacuum control cannot be used in Production mode.",                                                            "Proceed in the Maint or Manual mode")},
            {28,("Vacuum setting cannot be used in Production mode.",                                                            "Proceed in the Maint or Manual mode")},
            {29,("Equipment control cannot be used in Production mode.",                                                         "Proceed in the Maint or Manual mode")},
            {30,("Auto production cannot proceed when any cell or chamber fan is broken.",                                       "Check broken cell or chamber fan")},
            {31,("Auto production cannot proceed when X amount of PM fan is broken.",                                            "Check broken PM fan")},
            {32,("Auto production cannot proceed when any PM channel board is broken or without valid calibration coefficient.", "Check broken PM channel board or calibration valid")},
            {33,("Auto production cannot proceed when mechanical alarm is triggered.",                                           "Check mechanical alarm")},
            {34,("Tray control cannot be used when PACKML state is Execute.",                                                    "Proceed after the process is end")},
            {35,("Vacuum control cannot be used when PACKML state is Execute.",                                                  "Proceed after the process is end")}
        };

        public static string[,] LeakCheckAlarmList =
        {
            { "Setting Jig or Calibration Tray", "SVR_LEAKAGE_CHECK Error"},
            { "Setting Jig or Calibration Tray", "SMC_LEAKAGE_CHECK Error"}
        };

        public static string[] CurrentTrayTypeAlarmList =
        {
            "Production Tray",
            "Calibration Tray",
            "Setting Jig",
            "DMC Cleaning Jig",
            "Fixture Block Transport Tool",
            "Nozzle Extract Jig",
            "Nozzle Insert Jig",
        };

        #region 선행기 GlobalClass
        public static LogPeriod logPeriod = LogPeriod.INFINITY;
        public static string[] InputList =
        {
            /*
            //SFA
            "EMERGENCY STOP",
            "Power On(Moter,Driver)",
            "Servo Power MC(확인용 IO)",
            "",
            "Tray Align Side Cylinder1 BW Sensor",
            "Tray Align Side Cylinder1 FW Sensor",
            "Tray Align Center Cylinder1 BW Sensor",
            "Tray Align Center Cylinder1 FW Sensor",
            "Tray Align Side Cylinder2 BW Sensor",
            "Tray Align Side Cylinder2 FW Sensor",
            "Tray Align Center Cylinder2 BW Sensor",
            "Tray Align Center Cylinder2 FW Sensor",
            "Tray Align Side Outlet Cylinder BW Sensor",
            "Tray Align Side Outlet Cylinder FW Sensor",
            "Calibration Cylinder BW Sensor",
            "Calibration Cylinder FW Sensor",
            "Tray Loading Shutter Close1(Down)",
            "Tray Loading Shutter Open1(Up)",
            "Tray Loading Shutter Close2(Down)",
            "Tray Loading Shutter Open2(Up)",
            "Fork Detection Sensor(default:high)",
            "Tray Up Limit Sensor(default:high)",
            "Tray Down Limit Sensor(default:high)",
            "Tray Home Sensor(default:low)",
            "Tray Detection In",
            "Tray Detection Out",
            "Tray Detection Error In",
            "Tray Detection Error Out",
            "Reset(default : low)",
            "Power Off(default : low)",
            "Mode Selector Manual(default : low)",
            "Mode Selector Product(default : low)",
            */

            //제이스텍
            "FAN #1 (Left)",
            "FAN #2 (Left)",
            "FAN #3 (Left)",
            "FAN #4 (Left)",
            "FAN #5 (Left)",
            "FAN #6 (Left)",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "Z-Axis FLS #2",
            "Doorlock1 Contact1",
            "Doorlock1 Contact2",
            "Doorlock2 Contact1",
            "Doorlock2 Contact2",
            "EMS Contact1",
            "Air Pressure Check",
            "C-Box Temp 40℃ Alarm", // A접
            "C-Box Smoke Detect Error", // A접
            "Z-Axis FLS", // B접
            "Z-Axis Home", // A접 A접 A접 A접 A접 A접 
            "Z-Axis RLS", // B접
            "Z-Axis Pulse Check2",
            "Z-Axis Contact", // 25.09.30 조우제 프로 - 틱 센서를 컨택 센서로 옮김
            "Z-Axis Pulse Check3",
        };

        public static string[] OutputList =
        {
            /*
            //SFA
            "Power On(Moter,Driver Control Enable)",
            "Fan ON/OFF(High=ON)",
            "Signal Tower Lamp(Red)",
            "Signal Tower Lamp(Yellow)",
            "Signal Tower Lamp(Green)",
            "Signal Tower Lamp(Blue)",
            "Signal Tower Lamp(White)",
            "Signal Buzzer",
            "Shutter Close(High:닫힘)",
            "Shutter Open(High:열림)",
            "",
            "",
            "Tray Align Cylinder BW (실린더 센서1,2,아울렛)",
            "Tray Align Cylinder FW (실린더 센서1,2,아울렛",
            "Tray Align Cylinder Center 1,2 BW",
            "Tray Align Cylinder Center 1,2 FW",
            "",
            "",
            "",
            "Remote On(High:ON)",
            "워터 쿨링 냉각수1 Open/Close",
            "워터 쿨링 냉각수2 Open/Close",
            "워터 쿨링 FAN ON/OFF",
            "",
            "",
            "",
            "",
            "",
            "Reset Switch Lamp",
            "System Off Switch Lamp",
            "Error Alarm Lamp",
            "",
            */


            //제이스텍
            "Tower Lamp - RED",
            "Tower Lamp - YELLOW",
            "Tower Lamp - GREEN",
            "Buzzer1",
            "Buzzer2",
            "Buzzer3",
            "Buzzer4",
            "",
            "",
            "",
            "Tray Side Guide1, 2 FWD",
            "Tray Side Guide1, 2 BWD",
            "Tray Guide Up",
            "Tray Guide Down",
            "Tray Push FWD",
            "Tray Push BWD",
            "",
            "",
            "Z-Axis Up MC On",
            "Z-Axis Down MC On",
            "Charge Module MC On",
            "Reset S/W Lamp ON",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
        };

        public static string[] Input2List =
        {
            //제이스텍
            "Local Temp 40℃ Alarm", // A접
            "Local Smoke Detect Error", // A접
            "Reset S/W",
            "Z-Axis Up MC On",
            "Z-Axis Down MC On",
            "Charge Module MC On",
            "Z-Axis EOCR Overload",
            "",
            "",
            "",
            "Teach Mode S/W",
            "Auto Mode S/w",
            "",
            "",
            "",
            "",
            "Tray Side Guide1 FWD",
            "Tray Side Guide1 BWD",
            "Tray Side Guide2 FWD",
            "Tray Side Guide2 BWD",
            "Tray Guide UP",
            "Tray Guide DOWN",
            "Tray Push FWD",
            "Tray Push BWD",
            "",
            "",
            "Tray Detect Check",
            "Tray Direction Check",
            "",
            "",
            "",
            "",
        };

        public static string[] InputFanList =
        {
            "FAN #7 (Right)",
            "FAN #8 (Right)",
            "FAN #9 (Right)",
            "FAN #10 (Right)",
            "FAN #11 (Right)",
            "FAN #12 (Right)",
            "FAN #13 (Middle)",
            "FAN #14 (Middle)",
            "FAN #15 (Middle)",
            "FAN #16 (Middle)",
            "FAN #17 (Middle)",
            "FAN #18 (Middle)",
            "FAN #19 (Middle)",
            "FAN #20 (Middle)",
            "FAN #21 (Middle)",
            "FAN #22 (Middle)",
            "FAN #23 (Middle)",
            "FAN #24 (Middle)",
            "FAN #25 (Middle)",
            "FAN #26 (Middle)",
            "FAN #27 (Middle)",
            "FAN #28 (Middle)",
            "FAN #29 (Middle)",
            "FAN #30 (Middle)",
            "FAN #31 (Middle)",
            "FAN #32 (Middle)",
            "",
            "",
            "",
            "",
            "",
            "",
        };

        public static string[] AxisList =
        {
            "AXIS_NAME",
            "DRIVER_TYPE",
            "AXIS_NO",
            "1CYCLE_COUNT",
            "PULSE",
            "SERVO_LOGIC",
            "HOME_LOGIC",
            "EL_LOGIC",
            "AL_LOGIC",
            "ZPHASE_LOGIC",
            "MOTOR_IN_MODE",
            "MOTOR_IN_MODE_REVERSE",
            "MOTOR_OUT_MODE",
            "HOME_MODE",
            "HOME_OFFSET",
            "HOME_DIR",
            "HOME_Z_PHASE",
            "HOME_VEL",
            "HOME_ACC",
            "HOME_DEC",
            "HOME_REVERS",
            "HOME_ESCAPE_DISTANCE",
            "RUN_MOVE_VEL",
            "RUN_MOVE_ACC",
            "RUN_MOVE_DEC",
            "SW_INTERLOCK",
            "POS_MAX",
            "MIN_POS",
            "MAX_VEL",
            "MIN_VEL",
            "MAX_ACC",
            "MIN_ACC",
            "MAX_DEC",
            "MIN_DEC"
        };

        public static string[][] PreAlarmCodeList =
        {
            //           CODE CATEGORY LEVEL            NAME                    DESCRIPTION
            new string[] {"1", "JIG", "Fault", "TRAY_IN_DETECTION_ERROR","트레이 Error In 센서 감지"},
            new string[] {"2", "JIG", "Fault", "TRAY_OUT_DETECTION_ERROR", "트레이 Error Out 센서 감지"},
            new string[] {"3", "JIG", "Fault", "TRAY_CHECK_TIMEOUT","Auto 동작시 Tray가 설정된 시간 동안 감지 되지 않을 경우 발생"},
            new string[] {"4", "JIG", "Fault", "SHUTTER_CLOSE_TIMEOUT","Auto 동작시 Shutter Close 명령 후 설정된 시간 동안 동작 하지 않을 경우 발생"},
            new string[] {"5", "JIG", "Fault", "TRAY_ALIGN_TIMEOUT", "Auto 동작시 Align Cylinder가 설정된 시간 동안 동작 하지 않을 경우 발생"},
            new string[] {"6", "JIG", "Fault", "TRAY_UP_TIMEOUT" , "서보 모터 동작이 설정된 시간 동안 목표 지점까지 동작하지 않을 경우 발생"},
            new string[] {"7", "JIG", "Fault", "TRAY_DOWN_TIMEOUT", "서보 모터 동작이 설정된 시간 동안 목표 지점까지 동작하지 않을 경우 발생"},
            new string[] {"8", "JIG", "Fault", "SHUTTER_OPEN_TIMEOUT" , "Auto 동작시 Shutter Open 명령 후 설정된 시간 동안 동작 하지 않을 경우 발생"},
        };


        public static AlarmList[] alarm = new AlarmList[PreAlarmCodeList.GetLength(0)];

        public static Dictionary<int, string> PreAlarm_List = new Dictionary<int, string>()
        {
            {1, "TRAY IN DETECTION Error(Tray를 확인 하세요)" },
            {2, "TRAY OUT DETECTION Error(Tray를 확인 하세요)"},
            {3, "TRAY IN CHECK Fail(Over Time)"},
            {4, "SHUTTER CLOSE Fail(Over Time)"},
            {5, "TRAY ALIGN Fail(Over Time)"},
            {6, "TRAY UP Fail(Over Time)"},
            {7, "TRAY DOWN Fail(Over Time)"},
            {8, "SHUTTER_OPEN Fail(Over Time)"},
        };

        public static string SetPath(string path)
        {
            string ret = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            DirectoryInfo f = new DirectoryInfo(ret);
            if (!Directory.Exists(ret)) f.Create();

            return ret;
        }

        public static void ErrorExecute(ERROR_CODE ec)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];

            string err_msg = string.Empty;
            switch (ec)
            {
                case ERROR_CODE.TRAY_IN_DETECTION_ERROR:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_IN_DETECTION_ERROR, 0, DateTime.Now);
                    err_msg = "Tray In Detection Error";
                    break;
                case ERROR_CODE.TRAY_CHECK_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_CHECK_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Check TimeOut";
                    break;
                case ERROR_CODE.TRAY_ALIGN_SIDE_GUIDE_FWD_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_ALIGN_SIDE_GUIDE_FWD_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Align Side Guide FWD TimeOut";
                    break;
                case ERROR_CODE.TRAY_ALIGN_SIDE_GUIDE_BWD_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_ALIGN_SIDE_GUIDE_BWD_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Align Side Guide BWD TimeOut";
                    break;
                case ERROR_CODE.TRAY_ALIGN_GUIDE_UP_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_ALIGN_GUIDE_UP_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Align Guide Up TimeOut";
                    break;
                case ERROR_CODE.TRAY_ALIGN_GUIDE_DOWN_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_ALIGN_GUIDE_DOWN_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Align Guide Down TimeOut";
                    break;
                case ERROR_CODE.TRAY_PUSH_FWD_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_ALIGN_PUSH_FWD_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Align Push FWD TimeOut";
                    break;
                case ERROR_CODE.TRAY_PUSH_BWD_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_ALIGN_PUSH_BWD_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Align Push BWD TimeOut";
                    break;
                case ERROR_CODE.TRAY_ALIGN_RELEASE_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_ALIGN_RELEASE_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Align Release TimeOut";
                    break;
                case ERROR_CODE.TRAY_UP_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_UP_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Up TimeOut";
                    break;
                case ERROR_CODE.TRAY_DOWN_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_DOWN_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Down TimeOut";
                    break;
                case ERROR_CODE.TRAY_RESET_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_RESET_TIMEOUT, 0, DateTime.Now);
                    err_msg = "Tray Reset TimeOut";
                    break;
                case ERROR_CODE.EMERGENCY_STOP:
                    chamber.JasTechAlarmAdd(ALARM_CODE.EMERGENCY_STOP, 0, DateTime.Now);
                    err_msg = "Emergency Stop";
                    break;
                case ERROR_CODE.HV_ON_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.HV_ON_TIMEOUT, 0, DateTime.Now);
                    err_msg = "HV On TimeOut";
                    break;
                case ERROR_CODE.HV_OFF_TIMEOUT:
                    chamber.JasTechAlarmAdd(ALARM_CODE.HV_OFF_TIMEOUT, 0, DateTime.Now);
                    err_msg = "HV Off TimeOut";
                    break;
                case ERROR_CODE.CHARGE_MODULE_MC_ERROR:
                    chamber.JasTechAlarmAdd(ALARM_CODE.CHARGE_MODULE_MC_ERROR, 0, DateTime.Now);
                    err_msg = "Charge Module MC Error";
                    break;
                case ERROR_CODE.CHARGE_DISCHARGE_ERROR:
                    chamber.JasTechAlarmAdd(ALARM_CODE.CHARGE_DISCHARGE_ERROR, 0, DateTime.Now);
                    err_msg = "SBC Status Error";
                    break;
            }
            LogClass.LogAdd(err_msg, HISTORY_LEVEL.HIGH);
            //LogClass.AlarmAdd(err_msg);
            QueueClass.ErrorMessage.Enqueue(err_msg);
        }

        public static string LogPath = "log";
        #endregion

        public struct ProcessStatus
        {
            public OPERATION_COMMAND cmd;

            public CURRENT_STATE current_state;
            public bool state_change_in_progress;
            public bool state_request;
            public UNIT_MODE unit_mode;
            public bool unit_mode_change_in_progress;
            public bool unit_mode_request;
            public EXECUTE_STATE execute_state;

            public KEY_MODE key_mode;
            public SITE_SELECT site_sel;
            public int lamp_status;
            public SENSOR_CHECK_TRAY_TYPE tray_type;
            public LEAKAGE_CHECK_SEQ leakage_check_seq;
            public BLOCKAGE_CHECK_SEQ blockage_check_seq;
            public OPERATION_SEQUENCE_CHECK op_seq_check;
            public STARTING_STATE starting_seq;
            public bool interlock_check_show;
            public bool mes_enable;
            public bool fms_enable;
            public int retry_cnt;
            public bool mes_uuid_not_refresh;
            public bool BlockageStart;
            public int hv_on_cnt;
            public bool jigreset_check;
            public bool starvation_check;
            public bool blocked_check;
            public bool old_sbc_check;

            public CURRENT_STATE manual_current_state;
            public bool mes_test;

            public PRODUCT_COMMAND product_command;


            public bool stress_align;
            public bool stress_cal;
            public bool stress_lift;
            public bool stress_shutter;
            public bool stress_damper;
        }

        public struct StressTestSetData
        {
            public STRESS_TEST_STATE state;
            public UInt32 set_cnt;
            public UInt32 set_min;
            public UInt32 set_delay_milli;
            public UInt32 set_timeout_sec;
            public STRESS_TEST_END_TYPE set_type;
        }
        public struct StressTestInfo
        {
            public Stopwatch sw;
            public Stopwatch delay;
            public Stopwatch timeout;
            public UInt32 set_cnt;
            public UInt32 set_min;
            public UInt32 set_delay_milli;
            public UInt32 set_timeout_sec;
            public STRESS_TEST_END_TYPE set_type;
            public UInt32 cnt;
            public bool state;
            public bool status; // ui 표기용
        }

        public struct StressTestData
        {
            public StressTestInfo align;
            public StressTestInfo cal;
            public StressTestInfo lift;
            public StressTestInfo shutter;
            public StressTestInfo damper;
        }
    }


    public static class GlobalFunctionClass
    {
        // 데이터 압축 함수
        public static byte[] Compress(byte[] data)
        {
            using (var compressedStream = new MemoryStream())
            using (var zlibStream = new DeflateStream(compressedStream, CompressionMode.Compress))
            {
                zlibStream.Write(data, 0, data.Length);
                zlibStream.Close();
                return compressedStream.ToArray();
            }
        }

        // 데이터 해제 함수
        public static byte[] Decompress(byte[] compressedData)
        {
            try
            {
                using (var compressedStream = new MemoryStream(compressedData))
                using (var zlibStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
                using (var resultStream = new MemoryStream())
                {
                    zlibStream.CopyTo(resultStream);
                    return resultStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("압축 해제 실패: " + ex.Message);
                return null;
            }
        }

        public static List<LAMPCOLOR> BlinkLampList = new List<LAMPCOLOR>();
        public static void StartLampBlink(LAMPCOLOR col)
        {
            if (!BlinkLampList.Contains(col))
                BlinkLampList.Add(col);
        }
        public static void StopLampBlink(LAMPCOLOR col)
        {
            BlinkLampList.Remove(col);
            string str = "OUT_TOWERLAMP_" + col.ToString();
            OUTPUT Color = (OUTPUT)Enum.Parse(typeof(OUTPUT), str);
            Motion.SetDO(Color, 0);
        }

        public static void RcpSave(RecipePackData rcp, string rcp_path)
        {
            try
            {
                string recipe_data = string.Empty;
                // recipe
                for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
                {
                    recipe_data = string.Empty;
                    for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                    {
                        if (j == 1)
                        {
                            if (int.TryParse(rcp.recipe[i].data[j], out int step))
                            {
                                //OpModeList = { "-", "Rest", "CC Charge", "CCCV Charge", "CC Discharge", "CCCV Discharge", "OCV" };
                                if (step == 0) recipe_data += "NONE" + ",";
                                else recipe_data += GlobalClass.OpModeList[step] + ",";
                            }
                            else recipe_data += rcp.recipe[i].data[j] + ",";
                        }
                        else if (j == 7)
                        {
                            double temp = 0;
                            double.TryParse(rcp.recipe[i].data[j], out temp);
                            if (temp > 0) // mV to kpa
                            {
                                recipe_data += GetKPA(temp).ToString() + ",";
                            }
                            else recipe_data += rcp.recipe[i].data[j] + ",";
                        }
                        else
                        {
                            recipe_data += rcp.recipe[i].data[j] + ",";
                        }
                    }
                    recipe_data += "}";
                    recipe_data = recipe_data.Replace(",}", "");
                    IniClass.SetIniValue("RECIPE", "RECIPECELL" + (i + 1).ToString(), recipe_data, rcp_path);
                }
                // contact
                for (int i = 0; i < GlobalClass.MAX_CONTACT_LIST; i++)
                {
                    IniClass.SetIniValue("CONTACT", "CONTACTCELL_" + (i + 1).ToString(), rcp.contact.data[i], rcp_path);
                }
                // protection
                for (int i = 0; i < GlobalClass.MAX_PROTECTION_LIST; i++)
                {
                    IniClass.SetIniValue("PROTECTION", "PROTECTIONCELL_" + (i + 1).ToString(), rcp.protection.data[i], rcp_path);
                }
                IniClass.SetIniValue("VERSION", "RECIPE_VERSION", GlobalClass.RECIPE_VERSION, rcp_path);
            }
            catch (Exception ex)
            {
                Trace.Write($"RecipeInfoClass Save Fail(ex:{ex.Message})");
            }
        }

        public static Color InterpolateBetweenThreeColors(bool valueCheck, double minValue, double midValue, double maxValue, double value, Color start, Color middle, Color end, double percentage)
        {
            if (valueCheck)
            {
                if (value < minValue)
                    return start;
                else if (value > maxValue)
                    return end;
                else if (value <= midValue)
                {
                    double m_percentage = 0;
                    if ((midValue - minValue) > 0) m_percentage = (value - minValue) / (midValue - minValue);
                    int r = (int)(start.R + (middle.R - start.R) * m_percentage);
                    int g = (int)(start.G + (middle.G - start.G) * m_percentage);
                    int b = (int)(start.B + (middle.B - start.B) * m_percentage);
                    return Color.FromArgb(r, g, b);
                }
                else
                {
                    double m_percentage = 0;
                    if ((maxValue - midValue) > 0) m_percentage = (value - midValue) / (maxValue - midValue);
                    int r = (int)(middle.R + (end.R - middle.R) * m_percentage);
                    int g = (int)(middle.G + (end.G - middle.G) * m_percentage);
                    int b = (int)(middle.B + (end.B - middle.B) * m_percentage);
                    return Color.FromArgb(r, g, b);
                }
            }
            else
            {
                if (percentage < 0.5)
                {
                    double adjustedPercentage = percentage / 0.5;
                    int r = (int)(start.R + (middle.R - start.R) * adjustedPercentage);
                    int g = (int)(start.G + (middle.G - start.G) * adjustedPercentage);
                    int b = (int)(start.B + (middle.B - start.B) * adjustedPercentage);
                    return Color.FromArgb(r, g, b);
                }
                else
                {
                    double adjustedPercentage = (percentage - 0.5) / 0.5;
                    int r = (int)(middle.R + (end.R - middle.R) * adjustedPercentage);
                    int g = (int)(middle.G + (end.G - middle.G) * adjustedPercentage);
                    int b = (int)(middle.B + (end.B - middle.B) * adjustedPercentage);
                    return Color.FromArgb(r, g, b);
                }
            }
        }

        //GlobalFunctionClass.DGV_Shading(2, new int[] { 4, 5, 6 } ,dgvRecipeSetting);
        public static void DGV_Shading(int row, int[] col, DataGridView dgv)
        {
            dgv.SuspendLayout();
            if (row >= 0 && row < dgv.Rows.Count)
            {
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (col != null && Array.IndexOf(col, i) != -1)
                    {
                        dgv[i, row].Style.BackColor = Color.Black;
                        dgv[i, row].Style.SelectionBackColor = Color.Black;
                        dgv[i, row].Style.SelectionForeColor = Color.Black;
                        dgv[i, row].ReadOnly = true;
                    }
                    else
                    {
                        dgv[i, row].Style.BackColor = Color.White;
                        dgv[i, row].Style.SelectionBackColor = SystemColors.Highlight;
                        dgv[i, row].Style.SelectionForeColor = Color.White;
                        dgv[i, row].ReadOnly = false;
                    }
                    if (i == 0) dgv[i, row].ReadOnly = true;
                }
            }
            dgv.ResumeLayout();
        }
        public static void DgvCopyFunc(KeyEventArgs e, DataGridView dgv)
        {
            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.C)
            {
                Clipboard.SetText(dgv.CurrentCell.Value.ToString());
            }

            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.V)
            {
                dgv.CurrentCell.Value = Clipboard.GetText();
            }
        }

        public static void DgvRcpCopyFunc(KeyEventArgs e, DataGridView dgv, int min, int max, int step, RecipeInfoClass rcp)
        {
            // rcp_buffer [100,148] 사용
            // 스텝 정보 얻어오기
            for (int i = 0; i < dgv.SelectedRows.Count; i++)
            {

            }
            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.C)
            {
                Clipboard.SetText(dgv.CurrentCell.Value.ToString());
            }

            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.V)
            {
                dgv.CurrentCell.Value = Clipboard.GetText();
            }
        }




        public static void ResizeRedraw(this Panel control, bool enabled)
        {
            var prop = control.GetType().GetProperty("ResizeRedraw", BindingFlags.Instance | BindingFlags.NonPublic);
            prop.SetValue(control, enabled, null);
        }

        public static void DoubleBuffered(this Panel dgv, bool setting)
        {
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                  BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(dgv, setting, null);
        }
        public static void DoubleBuffered(this DataGridView dgv, bool setting)
        {
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                  BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(dgv, setting, null);
        }
        public static void DoubleBuffered(this TableLayoutPanel dgv, bool setting)
        {
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                  BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(dgv, setting, null);
        }
        public static void DoubleBuffered(this GroupBox dgv, bool setting)
        {
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                  BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(dgv, setting, null);
        }
        public static void DoubleBuffered(this Chart tc, bool setting)
        {
            Type tcType = tc.GetType();
            PropertyInfo pi = tcType.GetProperty("DoubleBuffered",
                  BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(tc, setting, null);
        }

        public static double GetKPA(double MV)
        {
            return (MV / -100.0);
        }
        public static double GetKPA(int MV)
        {
            return (MV / -100.0);
        }

        public static int GetMV(double KPA)
        {
            return (int)(KPA * -100);
        }

        public static string PathToName(string path)
        {
            string FilePath = "";
            string FileName = "";
            // 문자열을 \ 문자 단위로 자릅니다.
            string[] tmpStr = path.Split(new char[] { '\\' });

            // 마지막 잘린 문자열을 제외하고 이어 붙이면 경로가 됩니다.
            int i = 0;
            for (i = 0; i < tmpStr.Length - 1; ++i)
            {
                FilePath += tmpStr[i];
                // 경로의 끝에는 \ 문자를 빼야합니다.
                if (i < tmpStr.Length - 2) FilePath += '\\';
            }

            // 마지막 잘린 문자열은 파일 이름이 됩니다.
            FileName = tmpStr[tmpStr.Length - 1];
            return FileName;
        }

        public static void AppendPathSeparator(ref string dir)
        {
            if (!dir.EndsWith("\\") && !dir.EndsWith("/"))

                dir += "\\";
        }

        public static string GetApplicationDir()
        {

            string application_path = Assembly.GetExecutingAssembly().Location;

            application_path = Path.GetDirectoryName(application_path);

            AppendPathSeparator(ref application_path);

            return application_path;

        }

        public static void FolderCreate(string path)
        {
            if (path.Length > 0)
            {
                DirectoryInfo di = new DirectoryInfo(path);
                // 만약 폴더가 존재하지 않으면
                if (di.Exists == false) di.Create();
            }
        }


        public static string HexToDoubleString(string msg)
        {
            string str = "";
            string[] msg_parse = msg.Replace("\0", string.Empty).Split(',');

            for (int i = 0; i < msg_parse.Length; i++)
            {
                uint num = uint.Parse(msg_parse[i], System.Globalization.NumberStyles.AllowHexSpecifier);

                byte[] floatVals = BitConverter.GetBytes(num);
                float f = BitConverter.ToSingle(floatVals, 0);
                str += (Math.Round(f, 8).ToString() + ",");

                floatVals = null;
            }
            if (str.Length > 0) return str.Remove(str.Length - 1);

            return str;
        }

        public static string CharToString(char[] cc)
        {
            string s = new string(cc);
            return s.Replace("\0", string.Empty);
        }

        public static char[] StringToChar(string s, int CharLength)
        {
            char[] c = new char[CharLength];
            char[] cc = s.ToCharArray(0, s.Length);
            Array.Clear(c, 0, c.Length);
            Array.Copy(cc, c, cc.Length);
            return c;
        }

        public static byte[] stringToByte(string str) // string을 바이트 배열로 변환합니다
        {
            byte[] strByte = Encoding.UTF8.GetBytes(str);
            return strByte;
        }

        //- 구조체 -> 바이트[]
        public static Byte[] StructureToByte(Object obj)
        {
            //구조체에 할당된 메모리의 크기를 구한다.
            int dataSize = Marshal.SizeOf(obj);
            //구조체가 복사될 배열 
            Byte[] data = new Byte[dataSize];
            //배열의 크기 만큼 비관리 메모리 영역에 메모리 할당
            IntPtr buff = Marshal.AllocHGlobal(dataSize);
            //obj의 내용을 buff매개 변수가 가리키는 미리 할당된
            //비관리 메모리 블록으로 복사 합니다.
            Marshal.StructureToPtr(obj, buff, true);
            //관리되지 않은 메모리 사이즈 만큼 byte에 저장한다 
            Marshal.Copy(buff, data, 0, dataSize);
            //비관리 메모리 할당을 해제 합니다.
            Marshal.FreeHGlobal(buff);
            return data;
        }

        public static byte[] StructArrayToBytes<T>(T[] structArray) where T : struct
        {
            int structSize = Marshal.SizeOf(typeof(T));
            byte[] byteArray = new byte[structSize * structArray.Length];

            for (int i = 0; i < structArray.Length; i++)
            {
                byte[] structBytes = StructureToByte(structArray[i]);
                Buffer.BlockCopy(structBytes, 0, byteArray, i * structSize, structSize);
            }

            return byteArray;
        }

        //- 바이트[ ] -> 구조체
        public static object ByteToStructure(byte[] data, Type type)
        {
            //배열의 크기만큼 비관리 메모리 영역에 메모리를 할당한다.
            IntPtr buff = Marshal.AllocHGlobal(data.Length);
            //byte 사이즈 만큼 비관리 buff에 복사한다. 
            Marshal.Copy(data, 0, buff, data.Length);
            //관리되지 않는 메모리 블록의 데이터를 지정된 형식의 새로 할당된
            //객체로 마샬링합니다.
            object obj = Marshal.PtrToStructure(buff, type);
            // 비관리 메모리 영역에 할당했던 메모리를 해제함
            Marshal.FreeHGlobal(buff);
            // 오브젝트 크기와 원래의 데이터의 크기 비교
            if (Marshal.SizeOf(obj) != data.Length)
                return null;
            return obj;
        }
        public static object ByteToStructure(byte[] data, int index, int size, Type type)
        {
            //배열의 크기만큼 비관리 메모리 영역에 메모리를 할당한다.
            IntPtr buff = Marshal.AllocHGlobal(size);
            //byte 사이즈 만큼 비관리 buff에 복사한다. 
            Marshal.Copy(data, index, buff, size);
            //관리되지 않는 메모리 블록의 데이터를 지정된 형식의 새로 할당된
            //객체로 마샬링합니다.
            object obj = Marshal.PtrToStructure(buff, type);
            // 비관리 메모리 영역에 할당했던 메모리를 해제함
            Marshal.FreeHGlobal(buff);
            // 오브젝트 크기와 원래의 데이터의 크기 비교
            if (Marshal.SizeOf(obj) != size)
                return null;
            return obj;
        }
        static public T DeepCopy<T>(T obj)
        {
            BinaryFormatter s = new BinaryFormatter();
            using (MemoryStream ms = new MemoryStream())
            {
                s.Serialize(ms, obj);
                ms.Position = 0;
                T t = (T)s.Deserialize(ms);

                return t;
            }
        }

        //- 바이트[ ] -> ushort
        public static ushort ByteToUShort(byte[] data, int startindex)
        {
            ushort us = (ushort)data[startindex];
            us += (ushort)(data[startindex + 1] * 256);
            return us;
        }

        public static void PopupSuccess(string content)
        {
            PopupNotifier popup = new PopupNotifier();
            popup.BodyColor = Color.FromArgb(40, 167, 69);
            popup.TitleText = "Success";
            popup.TitleColor = Color.White;
            popup.TitleFont = new Font("Calibri", 15, FontStyle.Bold);

            popup.ContentText = content;
            popup.ContentColor = Color.White;
            popup.ContentFont = new Font("Calibri", 12);
            QueueClass.PopupMsg(popup);
            //popup.Popup();
            //popup.Dispose();

            // 23.05.17 Popup Log 추가
            LogClass.LogAdd(content, HISTORY_LEVEL.MIDDLE);
        }

        public static void PopupInfo(string content)
        {
            PopupNotifier popup = new PopupNotifier();
            popup.BodyColor = Color.FromArgb(23, 162, 184);
            popup.TitleText = "Info ";
            popup.TitleColor = Color.White;
            popup.TitleFont = new Font("Calibri", 15, FontStyle.Bold);

            popup.ContentText = content;
            popup.ContentColor = Color.White;
            popup.ContentFont = new Font("Calibri", 12);

            QueueClass.PopupMsg(popup);
            //popup.Popup();
            //popup.Dispose();

            // 23.05.17 Popup Log 추가
            LogClass.LogAdd(content, HISTORY_LEVEL.MIDDLE);
        }

        public static void PopupWarning(string content)
        {
            PopupNotifier popup = new PopupNotifier();
            popup.BodyColor = Color.FromArgb(255, 193, 7);
            popup.TitleText = "Warning !!";
            popup.TitleColor = Color.White;
            popup.TitleFont = new Font("Calibri", 15, FontStyle.Bold);

            popup.ContentText = content;
            popup.ContentColor = Color.White;
            popup.ContentFont = new Font("Calibri", 12);

            QueueClass.PopupMsg(popup);
            //popup.Popup();

            // 23.05.17 Popup Log 추가
            LogClass.LogAdd(content, HISTORY_LEVEL.MIDDLE);
        }

        public static void PopupError(string content)
        {
            PopupNotifier popup = new PopupNotifier();
            popup.BodyColor = Color.FromArgb(220, 53, 69);
            popup.TitleText = "Error ";
            popup.TitleColor = Color.White;
            popup.TitleFont = new Font("Calibri", 15, FontStyle.Bold);

            popup.ContentText = content;
            popup.ContentColor = Color.White;
            popup.ContentFont = new Font("Calibri", 12);

            QueueClass.PopupMsg(popup);
            //popup.Popup();

            // 23.05.17 Popup Log 추가
            LogClass.LogAdd(content, HISTORY_LEVEL.MIDDLE);
        }
        public static Bitmap ChangeOpacity(Image img, float opacityvalue)
        {
            Bitmap bmp = new Bitmap(img.Width, img.Height);
            Graphics graphics = Graphics.FromImage(bmp);
            ColorMatrix colormatrix = new ColorMatrix();
            colormatrix.Matrix33 = opacityvalue;
            ImageAttributes imgAttribute = new ImageAttributes();
            imgAttribute.SetColorMatrix(colormatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            graphics.DrawImage(img, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttribute);
            graphics.Dispose();
            colormatrix = null;
            imgAttribute.Dispose();
            return bmp;
        }

        public static object _delay_lock = new object();
        public static DateTime Delay(int ms)
        {
            DateTime ThisMoment = DateTime.Now;
            TimeSpan duration = new TimeSpan(0, 0, 0, 0, ms);
            DateTime AfterWards = ThisMoment.Add(duration);
            while (AfterWards >= ThisMoment)
            {
                System.Windows.Forms.Application.DoEvents();
                ThisMoment = DateTime.Now;
                Thread.Sleep(1);
            }
            return DateTime.Now;
        }

        public static DateTime time_t2DateTime(int time_t)
        {
            DateTime dt = new DateTime(1970, 1, 1, 9, 0, 0); // 한국은 GMT+9시간
            dt = dt.AddSeconds(time_t);//1970년1월1일9시0분0초 에서 time_t(초) 를 더한다.
            return dt;
        }

        public static int SearchChamber(int bay, int floor)
        {
            int sel = -1;
            for (int i = 0; i < GlobalClass.Chamber.Length; i++)
            {
                if ((GlobalClass.Chamber[i].bay == bay) && (GlobalClass.Chamber[i].floor == floor))
                {
                    sel = i;
                    break;
                }
            }
            return sel;
        }


        public static float UnitValSet(RECIPE_UNIT unit)
        {
            float unit_val = 1;
            switch (unit)
            {
                case RECIPE_UNIT.V:
                    unit_val = 10000.0f;
                    break;
                case RECIPE_UNIT.mV:
                    unit_val = 10.0f;
                    break;
            }
            return unit_val;
        }

        public static string FindLongestString(string str1, string str2, string str3)
        {
            string longest = str1;

            if (str2.Length > longest.Length)
            {
                longest = str2;
            }

            if (str3.Length > longest.Length)
            {
                longest = str3;
            }

            return longest;
        }

        public static Font AutoFontSize(Graphics g, Font font, float w, float h, string text)
        {

            // 현재 폰트 설정
            Font currentFont = font;

            // 전체 문자열의 크기 측정 (공백 포함)
            SizeF textSize = g.MeasureString(text, currentFont);

            // 라벨의 너비와 높이
            float labelWidth = w;
            float labelHeight = h;

            // 너비와 높이 비율 계산
            float widthFactor = labelWidth / textSize.Width;
            float heightFactor = labelHeight / textSize.Height;

            // 보다 작은 비율 선택 (너비와 높이가 라벨에 맞게 들어갈 수 있는 비율)
            float scaleFactor = Math.Min(widthFactor, heightFactor);

            // 새로운 폰트 크기 계산
            float newSize = currentFont.SizeInPoints * scaleFactor;

            if (newSize > 20) newSize = 20;
            if (newSize <= 0) newSize = 1;
            //Trace.WriteLine("label.Width:" + label.Width.ToString() + " textSize.Width:" + textSize.Width.ToString() + " scaleFactor:" + scaleFactor.ToString() + " font newSize:" + newSize.ToString());
            // 새로운 폰트 생성
            Font newFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);

            return newFont;
        }

        public static Font AutoFontSize(Label label, string text)
        {
            if (label == null || text == null)
            {
                throw new ArgumentNullException("Label and text parameters cannot be null.");
            }

            // 현재 폰트 설정
            Font currentFont = label.Font;

            // 폰트 크기 계산을 위한 그래픽 객체 생성
            using (Graphics g = label.CreateGraphics())
            {
                // 전체 문자열의 크기 측정 (공백 포함)
                SizeF textSize = g.MeasureString(text, currentFont);

                // 라벨의 너비와 높이
                float labelWidth = label.Width;
                float labelHeight = label.Height;

                // 너비와 높이 비율 계산
                float widthFactor = labelWidth / textSize.Width;
                float heightFactor = labelHeight / textSize.Height;

                // 보다 작은 비율 선택 (너비와 높이가 라벨에 맞게 들어갈 수 있는 비율)
                float scaleFactor = Math.Min(widthFactor, heightFactor);

                // 새로운 폰트 크기 계산
                float newSize = currentFont.SizeInPoints * scaleFactor;

                //Trace.WriteLine("label.Width:" + label.Width.ToString() + " textSize.Width:" + textSize.Width.ToString() + " scaleFactor:" + scaleFactor.ToString() + " font newSize:" + newSize.ToString());
                // 새로운 폰트 생성
                Font newFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);

                return newFont;
            }
        }
        public static Font AutoFontSize(Button label, string text)
        {
            if (label == null || text == null)
            {
                throw new ArgumentNullException("Label and text parameters cannot be null.");
            }

            // 현재 폰트 설정
            Font currentFont = label.Font;

            // 폰트 크기 계산을 위한 그래픽 객체 생성
            using (Graphics g = label.CreateGraphics())
            {
                // 전체 문자열의 크기 측정 (공백 포함)
                SizeF textSize = g.MeasureString(text, currentFont);

                // 라벨의 너비와 높이
                float labelWidth = label.Width;
                float labelHeight = label.Height;

                // 너비와 높이 비율 계산
                float widthFactor = labelWidth / textSize.Width;
                float heightFactor = labelHeight / textSize.Height;

                // 보다 작은 비율 선택 (너비와 높이가 라벨에 맞게 들어갈 수 있는 비율)
                float scaleFactor = Math.Min(widthFactor, heightFactor);

                // 새로운 폰트 크기 계산
                float newSize = currentFont.SizeInPoints * scaleFactor;

                //Trace.WriteLine("label.Width:" + label.Width.ToString() + " textSize.Width:" + textSize.Width.ToString() + " scaleFactor:" + scaleFactor.ToString() + " font newSize:" + newSize.ToString());
                // 새로운 폰트 생성
                Font newFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);

                return newFont;
            }
        }

        public static string AddSpacesBetweenCapitalLetters(string text)
        {
            string pattern = "(?<![A-Z])(?=[A-Z])";
            string replacement = " ";

            // 정규식 사용하여 대문자 앞에 공백 추가
            string result = Regex.Replace(text, pattern, replacement);

            return result;
        }

        public static string UpperFirstChar(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return null;
            }

            return char.ToUpper(input[0]) + input.Substring(1);
        }


        internal static void PopupWarning(object p)
        {
            throw new NotImplementedException();
        }


        // XML에 항목을 추가하는 함수
        public static void AddEntryToXml(string filePath, string name, string english, string korean, string swedish)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlElement rootElement = doc.DocumentElement;

            // <Entry> 엘리먼트 생성
            XmlElement entryElement = doc.CreateElement("Entry");

            // <Name> 엘리먼트 생성 및 값 설정
            XmlElement nameElement = doc.CreateElement("Name");
            nameElement.InnerText = name;
            entryElement.AppendChild(nameElement);

            // <English> 엘리먼트 생성 및 값 설정
            XmlElement englishElement = doc.CreateElement("English");
            englishElement.InnerText = english;
            entryElement.AppendChild(englishElement);

            // <Korean> 엘리먼트 생성 및 값 설정
            XmlElement koreanElement = doc.CreateElement("Korean");
            koreanElement.InnerText = korean;
            entryElement.AppendChild(koreanElement);

            // <Swedish> 엘리먼트 생성 및 값 설정
            XmlElement swedishElement = doc.CreateElement("Swedish");
            swedishElement.InnerText = swedish;
            entryElement.AppendChild(swedishElement);

            // 루트 엘리먼트에 <Entry> 추가
            rootElement.AppendChild(entryElement);

            // XML 파일 저장
            doc.Save(filePath);
        }

        public static bool GetEntryByName(string filePath, string name, ref string eng, ref string kor, ref string swe)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            // XPath를 사용하여 <Name>이 특정 값을 가진 <Entry> 엘리먼트를 찾음
            XmlNode entryNode = doc.SelectSingleNode($"/Entries/Entry[English='{name}' or Korean='{name}' or Swedish='{name}']");

            if (entryNode != null)
            {
                // 해당 Entry의 정보를 문자열로 반환
                eng = entryNode.SelectSingleNode("English").InnerText;
                kor = entryNode.SelectSingleNode("Korean").InnerText;
                swe = entryNode.SelectSingleNode("Swedish").InnerText;

                return true;
            }

            return false;  // 찾을 수 없는 경우
        }

    }


    #region 선행기 GlobalClass


    enum IOViewState
    {
        IN = 0,
        OUT,
        IN2,
        IN_FAN,
    };

    public struct AlarmList
    {
        public int Code;
        public string Category;
        public string Level;
        public string Name;
        public string Description;
    }






    public static class AutoMotion
    {
        public enum TrayAutoSeq
        {
            NONE = 0,
            STOP,
            TRAY_IN_CHECK,
            ALIGN,
            ALIGN_CHECK,
            TRAY_UP,
            TRAY_UP_CHECK,
            HV_ON,
            HV_ON_CHECK,
            HV_OFF,
            CHARGE_DISCHARGE,
            CHARGE_DISCHARGE_CHECK,
            CHARGE_DISCHARGE_EXEC,
            TRAY_RESET, //트레이 업 전 리셋용으로 사용
            TRAY_RESET_CHECK,
            TRAY_DOWN, //공정이 끝난 후 사용
            TRAY_DOWN_CHECK,
            ALIGN_RELEASE,
            ALIGN_RELEASE_CHECK,
            ERROR,
        };

        public enum ALIGN_SEQ
        {
            NONE = 0,
            SIDE_FW,
            SIDE_BW,
            SIDE_FW2,
            GUIDE_UP,
            GUIDE_DOWN,
            PUSH_FW,
            PUSH_BW,
        };
        public enum SequenceList
        {
            STOP = 0,
            TRAY_IN_CHECK,
            ALIGN,
            TRAY_UP,
            CHARGE_DISCHARGE,
            TRAY_DOWN,
            ALIGN_RELEASE
        }
        public static string ServoDelayTime = string.Empty;
        public static string AlignCynliderDelayTime = string.Empty;
        public static string TrayDetectDelayTime = string.Empty;
        public static string ShutterDelayTime = string.Empty;

        public static bool EmptyLimitSensor = false;

        public static double LimitHome = 0;

        public static double TrayMaxUp = 0;
        public static double TrayMaxDown = 0;
        public static double TrayJogSpeed = 0;


    }



    #endregion
}

