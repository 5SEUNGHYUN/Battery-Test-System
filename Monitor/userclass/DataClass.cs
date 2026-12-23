using System;
using System.Drawing;
using System.Runtime.InteropServices;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;

namespace Monitor.userclass
{
    public struct BoxInfo
    {
        public string name;
        public int status1; // run
        public string status2; // error
        public int status3; // mode
        public bool select;
        public Point pos;
        public bool SBCconnectstate;
        public bool PLCconnectstate;
        public bool alarm;
        public bool interlock;
        public string info1; // battemp
        public string info2; // TrayID
        public string info3; // Step
        public double battemp;
        public int bay;
        public int floor;
        public bool duplication_check;
        public bool tray_detect;
        public bool tray_engage;
        public SENSOR_CHECK_TRAY_TYPE tray_type;
        public STATION station;
    }
    public struct BatInfo
    {
        public string temp;
        public int status;
        public string system_temp;
    }
    public struct FanInfo
    {
        public string step;
        public string fault;
    }

    public struct SafetyRecipeData
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 13)]
        public string[] data;
    }

    public struct RecipeData
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 183)]
        public string[] data;
    };
    public struct ContactData
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
        public string[] data;
    };
    public struct ProtectionData
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
        public string[] data;
    };

    public struct RecipePackData
    {
        public int recipe_cnt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_RECIPE_STEP_CNT)]
        public RecipeData[] recipe;
        public ContactData contact;
        public ProtectionData protection;
    };

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WireCH
    {
        public int plus;
        public int minus;
    };

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct WireCheck
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public WireCH[] ch;
    };


    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct timeb
    {
        public Int32 time;        /* Seconds since epoch, as from `time'.  */
        public ushort millitm; /* Additional milliseconds.  */
        public short timezone;     /* Minutes west of GMT.  */
        public short dstflag;		/* Nonzero if Daylight Savings Time used.  */
        public short dummy;		/* Nonzero if Daylight Savings Time used.  */
    };

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct HVStatus
    {
        public byte status;
        public ushort acdc_fault;
        public byte dcdc_fault;
        public ushort rs_voltage;
        public ushort st_voltage;
        public ushort rt_voltage;
        public ushort r_current;
        public ushort s_current;
        public ushort t_current;
        public ushort freq;
        public ushort dc_link;
        public ushort dcdc_output;
        public byte version;
    }
    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct HVCal
    {
        public float factor;
        public float power;
        public float eff;
        public float energy;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct ChannelData
    {
        public byte step_num;
        public byte operation_mode;
        public byte stop_condition;
        public byte error_code;
        public byte complete;
        public byte cur_operation_mode;
        public Int32 voltage;
        public Int32 current;
        public Int32 capacity;
        public Int32 prevoltage;
        public Int32 temperature;
        public Int32 interfacial_resistance;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MNTPayload
    {
        public byte version;
        public byte state;
        public byte basic_error;
        public byte basic_error_channel;

        public timeb st;
        public timeb cur;
        
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL_BOARD)]
        public byte[] ch_ver;
        
        public Int32 svr_value;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_SMC)]
        public float[] smc_value;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_FAN_CNT)]
        public byte[] fan_step;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_FAN_CNT)]
        public byte[] fan_fault;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_HV_CNT)]
        public HVStatus[] hv_status;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_HV_CNT)]
        public HVCal[] hv_cal;
		
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public ChannelData[] ch;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_AMBIENT_TEMP)]
        public float[] system_temperature;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public float[] batttemperature;

        public timeb cal_time; // 24.03.26 calibration date 추가
    };

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MNTPayload_OLD
    {
        public byte version;
        public byte state;
        public byte basic_error;
        public byte basic_error_channel;

        public timeb st;
        public timeb cur;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL_BOARD)]
        public byte[] ch_ver;

        public Int32 svr_value;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_SMC)]
        public float[] smc_value;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_FAN_CNT)]
        public byte[] fan_step;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_FAN_CNT)]
        public byte[] fan_fault;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_HV_CNT)]
        public HVStatus[] hv_status;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_HV_CNT)]
        public HVCal[] hv_cal;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public ChannelData[] ch;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public float[] system_temperature;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public float[] batttemperature;

        public timeb cal_time; // 24.03.26 calibration date 추가
    };


    enum CAL_RESULT_TYPE
    {
        CAL_RESULT_BEFORE = 0,
        CAL_RESULT_REAL,
        CAL_RESULT_AFTER_CALI,
        CAL_RESULT_AFTER_CHECK
    };


    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct SaveData
    {
        public byte fms_status;
        public byte fms_traytype;
        public byte fms_manualport;
        public ushort fms_acc_pin_count;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = DefineClass.MAX_TRAYID_LENGTH)]
        public char[] trayid;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = DefineClass.MAX_RCPID_LENGTH)]
        public char[] rcpid;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public byte[] use_ch;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public CellID[] cellid;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct CellID
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = DefineClass.MAX_CELLID_LENGTH)]
        public char[] cell_id;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CALCheck
    {
        public byte da_cnt;
        public byte ad_cnt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_CALI_POINT)]
        public UInt32[] da;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_CALI_POINT)]
        public UInt32[] ad;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_CALI_POINT)]
        public UInt32[] set; // before set 값 추가
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CALRet
    {
        public byte success;
        public CALCheck volt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT)]
        public CALCheck[] current_charge;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT)]
        public CALCheck[] current_discharge;
    }
    
    enum CAL_REAL_RANGE_INDEX
    {
        VOLTAGE = 0,
        CURRENT1,
        CURRENT2,
        CURRENT3,
        CURRENT4, // discharge 1
        CURRENT5, // discharge 2
        CURRENT6  // discharge 3
    };

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CALReal
    {
        public byte ch;
        public byte range_index; 
        public UInt32 da;
        public UInt32 ad;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CALReal_r
    {
        public byte range_index;
        public byte point_index;
        public UInt32 da;
        public UInt32 ad;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CALResultHead
    {
        public byte version;
        public byte ch;
        public byte state; // TBD 0:none, 1:run, 2:end
        public byte data_type;
    }

    enum CAL_HEAD_STATE_INDEX
    {
        NONE = 0,
        RUN,
        END
    };

    public struct CALRead
    {
        public float set;
        public float ad;
        public float da;
        public float ad_diff;
        public float da_diff;
        public float fb_diff;
    }

    public struct CALInfo
    {
        public CALRead min;
        public CALRead max;
        public CALRead avg;
        public CALRead stdev;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public CALRead[] ch;
    }

    [Serializable()]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct CALDatas
    {
        public byte cur_ch;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public byte[] success;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_VOLT_CALI_POINT)]
        public CALInfo[] volt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT* GlobalClass.MAX_CAL_VOLT_CALI_POINT)]
        public CALInfo[] curr_charge;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT* GlobalClass.MAX_CAL_VOLT_CALI_POINT)]
        public CALInfo[] curr_discharge;
    }

}
