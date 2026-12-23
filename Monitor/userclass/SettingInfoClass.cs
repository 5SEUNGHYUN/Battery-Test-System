using System;
using System.Collections.Generic;
using System.Drawing;
using static Monitor.userclass.EnumClass;

namespace Monitor.userclass
{
    public struct IPCAccounnt
    {
        public bool enable;
        public string station;
        public string bayfloor;
        public string sbc_ip;
        public string plc_ip;
    };

    public struct SBCSetting
    {
        public string processtype;
        public string processno;
        public string DrivePosMin;
        public string DrivePosMax;
        public string DriveManSpdPer;
        public string DriveAutoSpdPer;
        // 23.12.18 추가
        public string UPHoldingTime;
        public string DownHoldingTime;
        public string UpDownCount;
        //public string UpDownTime;
        public string EndHoldingTime;
        public string DriveTargetPos1;
        public string DriveTargetPos2;
        public string DriveTargetPos3;
    };

    public struct PLCSetting
    {
        public string TrayDownPos;
        public string TrayUpPos1;
        public string TrayUpPos2;
        public string TrayUpPos3;
        public string TrayUpPos4;
        public string TrayUpPos5;
        public string CylSpdProd;
        public string CylSpdMan;
        public string Velocity;
        public string TrayUpTimeOut;
        public string TrayDownTimeOut;
        public string SeqDelay;

        // DryRunSetting 추가 20240718
        public string IdleRunUpPosition;
        public string IdleRunUpTime;
        public string IdleRunDwPosition;
        public string IdleRunDwTime;
        public string IdleRunCount;
        public string IdleRunTime;
        public string IdleRunSpd;
        public string IdleRunTimeout;
        public string CheckCountOrTime;

        //DMC
        public string DMC_MoveTime;
        public string DMC_JogSpd;
        public string DMC_MoveSpd;
        public string DMC_Velocity;
    };

    class SettingInfoClass
    {
        public const string DEEPL_AI_API= "fca1928c-69a9-4245-b536-056f777110fc:fx";//서치홍 개인의 API입니다. 복사 사용 금지 
        public static bool RealTimefrmFocus = true;

        public static string MACAddress = string.Empty;
        public static bool MES_RecipeValidationSkip = false; // MES rcp validation check

        public static int DataChunkSize = 4096;

        public static bool Blockage_Use = false;
        public static double BlockageSetValue = -80;
        public static double BlockageUpperLimit = -25;
        public static double BlockageLowerLimit = -35;
        public static int BlockageCheckTime = 10;

        public static bool Leakage_Use = false;
        public static double LeakageSetValue = -80;
        public static int LeakageCheckTimeout_SVR = 10;
        public static double LeakageCheckRange_SVR = 1;
        public static double LeakageCheckRange_SMC = 0.5;
        public static int LeakageCheckTimeout_SMC = 30;

        public static bool PLCAliveCheck = false;

        public static bool InterlockTest = false;
        public static bool SafetyLocalTest = false;
        public static bool TestPowerSkip = false;
        public static int HVWaitTime = 2;
        public static bool PLCAlarmUse = false;
        public static bool FANAlarmCheckUse = false;
        public static string LocalPath = string.Empty;
        public static string IniPath = string.Empty;
        public static string MESIniPath = string.Empty;

        public static string CaliConfigPath = string.Empty;
        public static string PlcIniPath = string.Empty;

        public static string IniSetPath = string.Empty;
        public static string RecipePath = string.Empty;
        public static string ChamberRecipePath = string.Empty;
        public static string ChartPath = string.Empty;
        public static string ErrorHistoryPath = string.Empty;
        public static string BinPath = string.Empty;
        //public static string PLCAlarmHistoryPath = string.Empty;
        public static string LogPath = string.Empty;
        public static string LogOldPath = string.Empty;
        public static string ResultPath = string.Empty;
        public static string CResultPath = string.Empty;
        public static string ContactPath = string.Empty;
        public static string CaliPath = string.Empty;

        //public static string CellIdPath = @"\\10.0.1.112\IR_OCV\Tray ID\";
        // \\BC_SW5\TEST Share Folder
        public static string CellIdPath = @"D:\JasTech\Source\";
        public static string JasTech_Result_Path = @"\\10.0.1.122\Charge\";

        public static string User_ID = "admin";
        public static string User_PASSWORD = "admin";
        public static string User_Grade = "admin";

        public static int BoxCount = 0;
        // 23.05.18 강일씨 요청 - RunTimeout Default 변경(5000 -> 10000)
        public static int RunCMDTimeout = 10000;
        public static int WebCommTimeout = 5000;
        public static string ShareDrive = "Z";
        public static int Celsius_Fahrenheit = (int)TempType.Celsius;

        // 23.05.16 Channel Bd Model 추가(80A, 120A - Range 설정)
        public static int System_Name = 0; // 0:ECP1010, 1:ECP1020

        // 23.08.09 Chart Sampling Algorithm Enable 추가 
        public static bool ChartSamplingEnable = true;
        // 23.08.31 PLC Connect Enable 추가(PLC 없을 때 비동기 Block 걸리는 현상 방지)
        public static bool PLCConnectEnable = true;
        public static bool SBCConnectEnable = true;
        public static bool HVAlarmEnable = false;
        // 24.01.20 Maint Mode에서 진공(Blockage, Leakage Check) 사용 여부 추가 - 테스트용
        public static bool MaintVacuUseEnable = false;

        public static bool PowerEfficiencyLog = false;

        public static LogPeriod LogPeriodValue = LogPeriod.INFINITY;

        public static int CalibrationSchedule = 12;

        // 23.10.11 HV Enable Check 추가(HV Relay 제어 시 HV Volt 3가지(3상) 280V 이상일 때만 제어 - 이하일 땐 Alarm 및 Fail 처리)
        public static bool HVVoltageCheckEnable = false;

        // 23.11.14 모니터링 PC 전용 Broker IP 설정 추가
        public static bool MonitoringEnable = false;
        public static string MonitoringBrokerIP = "192.168.1.111";
        //public static string MonitoringBrokerIP = "192.168.0.173";

        //public static bool USED_SIGNALR = true;

        // 23.05.11 MES Mode 추가 : Manual Mode 시 Alarm -> 강제 Stop 해제
        public static int MESMode = 0;

        public static string OPCUA_URL = "opc.tcp://";
        public static string OPCUA_ID = "admin";
        public static string OPCUA_PW = "admin1234!@#$";
        public static string OPCUA_PORT = "4840";

        public static string LANG = "ko";
        public static List<IPCAccounnt> iPCAccounnts = new List<IPCAccounnt>();

        public static SBCSetting[] sbcSettings = new SBCSetting[GlobalClass.MAX_BOX_CNT];
        public static PLCSetting[] plcSettings = new PLCSetting[GlobalClass.MAX_BOX_CNT];

        public static int[] plcBayIndex = new int[GlobalClass.MAX_BOX_CNT];

        public static short rack = 0;
        public static short slot = 1;
        public static int S7DB_Num = 10000;


        // 23.05.23 FMS Settings 추가
        #region FMS & MES
        public static bool FMS_ENABLE = false;
        public static string FMS_SERVER_URL = "http://localhost";
        public static string FMS_SERVER_PORT = "30001";
        public static string FMS_CLIENT_URL = "http://localhost";
        public static string FMS_CLIENT_PORT = "30000";
        public static int FMS_SEND_INTERVAL = 10;
        public static int FMS_Ping_Interval = 10;
        public static int FMS_Tray_Starvation_Interval = 30;
        public static int FMS_Tray_Blocked_Interval = 30;


        public static bool MES_ENABLE = false;
        // 23.10.06 MES Settings 추가
        public static string MES_SERVER_URL = "http://localhost";
        public static string MES_SERVER_PORT = "40001";
        public static string MES_CLIENT_URL = "http://localhost";
        public static string MES_CLIENT_PORT = "40000";

        public static string MES_API_VERSION = "v1";

        
        public static string MES_Sender_FBS = "F1.F2.PX.PPD19111";

        public static int MES_Ping_Interval = 10;
        public static int MES_Ping_Timeout = 3000;
        public static int MES_Ping_Retry_Interval = 1000;
        public static int MES_Ping_Retry_Limit = 3;

        public static int MES_Health_Interval = 10;
        public static int MES_Health_Timeout = 3000;
        public static int MES_Health_Retry_Interval = 1000;
        public static int MES_Health_Retry_Limit = 3;

        public static int MES_Holder_Timeout = 3000;
        public static int MES_Holder_Retry_Interval = 1000;
        public static int MES_Holder_Retry_Limit = 3;

        public static int MES_Recipe_Timeout = 3000;
        public static int MES_Recipe_Retry_Interval = 1000;
        public static int MES_Recipe_Retry_Limit = 3;

        public static int MES_Trace_Timeout = 3000;
        public static int MES_Trace_Retry_Interval = 1000;
        public static int MES_Trace_Retry_Limit = 3;

        public static int MES_Infeed_Timeout = 3000;
        public static int MES_Infeed_Retry_Interval = 1000;
        public static int MES_Infeed_Retry_Limit = 3;

        public static int MES_Outfeed_Timeout = 3000;
        public static int MES_Outfeed_Retry_Interval = 1000;
        public static int MES_Outfeed_Retry_Limit = 3;
        #endregion

        // 23.06.20 SMC Offset 추가, 20일 기준 PC에서만 Offset 적용
        // 24.01.23 SMC Offset PLC write 추가, PLC에서 읽어와서 적용
        public static double Vacm1_Offset = 0;
        public static double Vacm2_Offset = 0;
        public static double Vacm3_Offset = 0;

        public static ulong MAX_CHART_POINT = 8000000;
        //public static ulong MAX_CHART_POINT = 1000000;

        public static double Color_VoltMin_Val = 3000;
        public static double Color_VoltMid_Val = 3500;
        public static double Color_VoltMax_Val = 4500;
        public static double Color_CurrMin_Val = 0;
        public static double Color_CurrMid_Val = 0;
        public static double Color_CurrMax_Val = 100000;
        public static double Color_TempMin_Val = 0;
        public static double Color_TempMid_Val = 40;
        public static double Color_TempMax_Val = 50;

        public static bool Color_Volt_Use = false;
        public static bool Color_Curr_Use = false;
        public static bool Color_Temp_Use = false;

        public static string Color_VoltStart_Col = "#fd7b6f";
        public static string Color_VoltMid_Col = "#faf500";
        public static string Color_VoltEnd_Col = "#87cefa";

        public static string Color_CurrStart_Col = "#fd7b6f";
        public static string Color_CurrMid_Col = "#faf500";
        public static string Color_CurrEnd_Col = "#87cefa";

        public static string Color_TempStart_Col = "#87cefa";
        public static string Color_TempMid_Col = "#faf500";
        public static string Color_TempEnd_Col = "#fd7b6f";

        // 24.02.17 result, contact 추가
        public static double Color_rVoltMin_Val = 3000;
        public static double Color_rVoltMid_Val = 3500;
        public static double Color_rVoltMax_Val = 4500;
        public static double Color_rCurrMin_Val = 0;
        public static double Color_rCurrMid_Val = 0;
        public static double Color_rCurrMax_Val = 100000;
        public static double Color_rTempMin_Val = 0;
        public static double Color_rTempMid_Val = 40;
        public static double Color_rTempMax_Val = 50;

        public static bool Color_rVolt_Use = false;
        public static bool Color_rCurr_Use = false;
        public static bool Color_rTemp_Use = false;

        public static string Color_rVoltStart_Col = "#fd7b6f";
        public static string Color_rVoltMid_Col = "#faf500";
        public static string Color_rVoltEnd_Col = "#87cefa";

        public static string Color_rCurrStart_Col = "#fd7b6f";
        public static string Color_rCurrMid_Col = "#faf500";
        public static string Color_rCurrEnd_Col = "#87cefa";

        public static string Color_rTempStart_Col = "#87cefa";
        public static string Color_rTempMid_Col = "#faf500";
        public static string Color_rTempEnd_Col = "#fd7b6f";


        public static double Color_cVoltMin_Val = 3000;
        public static double Color_cVoltMid_Val = 3500;
        public static double Color_cVoltMax_Val = 4500;
        public static double Color_cCurrMin_Val = 0;
        public static double Color_cCurrMid_Val = 0;
        public static double Color_cCurrMax_Val = 100000;
        public static double Color_cTempMin_Val = 0;
        public static double Color_cTempMid_Val = 40;
        public static double Color_cTempMax_Val = 50;

        public static bool Color_cVolt_Use = false;
        public static bool Color_cCurr_Use = false;
        public static bool Color_cTemp_Use = false;

        public static string Color_cVoltStart_Col = "#fd7b6f";
        public static string Color_cVoltMid_Col = "#faf500";
        public static string Color_cVoltEnd_Col = "#87cefa";

        public static string Color_cCurrStart_Col = "#fd7b6f";
        public static string Color_cCurrMid_Col = "#faf500";
        public static string Color_cCurrEnd_Col = "#87cefa";

        public static string Color_cTempStart_Col = "#87cefa";
        public static string Color_cTempMid_Col = "#faf500";
        public static string Color_cTempEnd_Col = "#fd7b6f";

        public static RECIPE_UNIT UnitRecipeGlobal = RECIPE_UNIT.V;
        public static RECIPE_UNIT UnitRecipeContact = RECIPE_UNIT.mV;
        public static RECIPE_UNIT UnitRecipeOperation = RECIPE_UNIT.mV;

        public static RECIPE_UNIT UnitTraceability = RECIPE_UNIT.V;
        public static RECIPE_UNIT UnitCurr = RECIPE_UNIT.mV;

        public static SITE_SELECT SiteSelect = SITE_SELECT.FA3;

        // 24.05.10 History Level CheckBox에 따른 Level 추가
        public static HISTORY_LEVEL HistoryLogLevelValue; // = HISTORY_LEVEL.LOW;

        public static UInt32 PLCProcessTimout = 5000; //ms
        public static UInt32 SBCHVReadyTimout = 10000; //ms
        public static UInt32 SeqDelay = 1000;
        public static UInt32 TrayUpTimeOut = 20000;
        public static UInt32 TrayDownTimeOut = 20000;

        public static bool InterLockCheck= true;
        public static bool IdleRunCheck = false;
        public static bool DataBaseUse = false;
        public static int AutoDownCount = 5; // threadpool min, max count
    }
}
