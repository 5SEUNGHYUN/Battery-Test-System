using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;   // Add
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml;
using static Monitor.userclass.EnumClass;

namespace Monitor.userclass
{
    public class IniClass
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section,
           string key, string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section,
            string key, string val, string filePath);

        // INI 값 읽기
        public static String GetIniValue(String Section, String Key, String iniPath)
        {
            StringBuilder temp = new StringBuilder(4096);
            int i = GetPrivateProfileString(Section, Key, "", temp, 4096, iniPath);
            return temp.ToString();
        }

        #region 선행기 IniClass GetIniValue
        public static string GetIniValue(string file, string section, string key, string def)
        {
            // C#에서는 포인터를 명시적으로 표현할 수 없기 때문 StringBuilder로 가져옵니다.
            StringBuilder temp = new StringBuilder(255);
            int ret = GetPrivateProfileString(section, key, def, temp, 255, file);
            return temp.ToString();
        }
        public static double GetIniValue(string file, string section, string key, double def)
        {
            // C#에서는 포인터를 명시적으로 표현할 수 없기 때문 StringBuilder로 가져옵니다.
            StringBuilder temp = new StringBuilder(255);
            int ret = GetPrivateProfileString(section, key, def.ToString("F3"), temp, 255, file);
            return double.Parse(temp.ToString());
        }
        #endregion

        // INI 값 설정
        public static void SetIniValue(String Section, String Key, String Value, String iniPath)
        {
            WritePrivateProfileString(Section, Key, Value, iniPath);
        }

        #region 선행기 IniClass SetIniValue, GetFile()
        /*public static void SetIniValue(string file, string section, string key, string val)  // 선행기용 SetIniValue
        {
            WritePrivateProfileString(section, key, val, GetFile(file));
        }*/

        public static void SetIniValue(string file, string section, string key, double val)
        {
            WritePrivateProfileString(section, key, val.ToString("F3"), file);
        }


        #endregion

        public static void IniInitValue()
        {
            SettingInfoClass.LocalPath = GlobalFunctionClass.GetApplicationDir();
            SettingInfoClass.IniPath = SettingInfoClass.LocalPath + "config.ini";
            SettingInfoClass.MESIniPath = SettingInfoClass.LocalPath + "configMES.ini";
            SettingInfoClass.PlcIniPath = SettingInfoClass.LocalPath + "configPLC.ini";
            SettingInfoClass.CaliConfigPath = SettingInfoClass.LocalPath + "configCali.dat";

            if (!File.Exists(SettingInfoClass.IniPath))
            {
                SettingInfoClass.RecipePath = SettingInfoClass.LocalPath + "recipe\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.RecipePath);

                SettingInfoClass.ChartPath = SettingInfoClass.LocalPath + "LocalChart\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.ChartPath);

                SettingInfoClass.ErrorHistoryPath = SettingInfoClass.LocalPath + "LocalErrorHistory\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.ErrorHistoryPath);

                SettingInfoClass.BinPath = SettingInfoClass.LocalPath + "bin\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.BinPath);

                SettingInfoClass.LogPath = SettingInfoClass.LocalPath + "log\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.LogPath);

                SettingInfoClass.ResultPath = SettingInfoClass.LocalPath + "result\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.ResultPath);

                SettingInfoClass.CResultPath = SettingInfoClass.LocalPath + "result_contact\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.CResultPath);

                SettingInfoClass.CaliPath = SettingInfoClass.LocalPath + "calibration\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.CaliPath);

                SetIniValue("INFO", "CHAMBER_COUNT", SettingInfoClass.BoxCount.ToString(), SettingInfoClass.IniPath);
                SetIniValue("INFO", "RUN_TIMEOUT", SettingInfoClass.RunCMDTimeout.ToString(), SettingInfoClass.IniPath);
                SetIniValue("INFO", "LANG", SettingInfoClass.LANG, SettingInfoClass.IniPath);

                SetIniValue("PATH", "RECIPE", SettingInfoClass.RecipePath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "CHART", SettingInfoClass.ChartPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "ERRORHISTORY", SettingInfoClass.ErrorHistoryPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "BIN", SettingInfoClass.BinPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "LOG", SettingInfoClass.LogPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "RESULT", SettingInfoClass.ResultPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "RESULT_CONTACT", SettingInfoClass.CResultPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "CALIBRATION", SettingInfoClass.CaliPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "CELL_ID", SettingInfoClass.CellIdPath, SettingInfoClass.IniPath);
                SetIniValue("PATH", "JASTECH_RESULT_PATH", SettingInfoClass.JasTech_Result_Path, SettingInfoClass.IniPath);
                

                // 23.06.20 SMC Offset 추가, 20일 기준 PC에서만 Offset 적용
                SetIniValue("OFFSET", "VACM1_OFFSET", SettingInfoClass.Vacm1_Offset.ToString(), SettingInfoClass.IniPath);
                SetIniValue("OFFSET", "VACM2_OFFSET", SettingInfoClass.Vacm2_Offset.ToString(), SettingInfoClass.IniPath);
                SetIniValue("OFFSET", "VACM3_OFFSET", SettingInfoClass.Vacm3_Offset.ToString(), SettingInfoClass.IniPath);
            }


            string read = GetIniValue("INFO", "CHAMBER_COUNT", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.BoxCount = int.Parse(read);
            else
            {
                read = GetIniValue("INFO", "IPC_COUNT", SettingInfoClass.IniPath);
                if (read.Length > 0)
                {
                    SettingInfoClass.BoxCount = int.Parse(read);
                    SetIniValue("INFO", "CHAMBER_COUNT", SettingInfoClass.BoxCount.ToString(), SettingInfoClass.IniPath);
                }
                else
                {
                    SettingInfoClass.BoxCount = 0;
                    SetIniValue("INFO", "CHAMBER_COUNT", SettingInfoClass.BoxCount.ToString(), SettingInfoClass.IniPath);
                }
            }
            read = GetIniValue("INFO", "RUN_TIMEOUT", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.RunCMDTimeout = int.Parse(read);
            else
            {
                SettingInfoClass.RunCMDTimeout = 5000;
                SetIniValue("INFO", "RUN_TIMEOUT", SettingInfoClass.RunCMDTimeout.ToString(), SettingInfoClass.IniPath);
            }

            // 23.05.11 MES Mode 추가 : Manual Mode 시 Alarm -> 강제 Stop 해제
            read = GetIniValue("INFO", "MES_MODE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.MESMode = (read.CompareTo("MANUAL") == 0 ? 0 : 1);
            else
            {
                SettingInfoClass.MESMode = 0;
                SetIniValue("INFO", "MES_MODE", "MANUAL", SettingInfoClass.IniPath);
            }
            // 23.05.16 Channel Bd Model 추가(80A, 120A - Range 설정)
            read = GetIniValue("INFO", "CH_BD_MODEL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.System_Name = (read.CompareTo("ECP1010") == (int)GlobalClass.System_Name.ECP1010 ? 0 : 1);
            else
            {
                SettingInfoClass.System_Name = 0;
                SetIniValue("INFO", "CH_BD_MODEL", "ECP1010", SettingInfoClass.IniPath);
            }
            // 23.08.09 Chart Sampling Algorithm Enable 추가 
            read = GetIniValue("INFO", "CHART_SAMPLING_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.ChartSamplingEnable = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.ChartSamplingEnable = true;
                SetIniValue("INFO", "CHART_SAMPLING_ENABLE", (SettingInfoClass.ChartSamplingEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }
            // 23.08.31 PLC Connect Enable 추가(PLC 없을 때 비동기 Block 걸리는 현상 방지)
            read = GetIniValue("INFO", "PLC_CONNECT_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.PLCConnectEnable = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.PLCConnectEnable = true;
                SetIniValue("INFO", "PLC_CONNECT_ENABLE", (SettingInfoClass.PLCConnectEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "SBC_CONNECT_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.SBCConnectEnable = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.SBCConnectEnable = true;
                SetIniValue("INFO", "SBC_CONNECT_ENABLE", (SettingInfoClass.SBCConnectEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            // 23.10.11 HV Enable Check 추가(HV Relay 제어 시 HV Volt 3가지(3상) 280V 이상일 때만 제어 - 이하일 땐 Alarm 및 Fail 처리)
            //IniClass.SetIniValue("INFO", "HV_VOLT_CHECK_ENABLE", (SettingInfoClass.HVVoltageCheckEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            read = GetIniValue("INFO", "HV_VOLT_CHECK_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.HVVoltageCheckEnable = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SetIniValue("INFO", "HV_VOLT_CHECK_ENABLE", (SettingInfoClass.HVVoltageCheckEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "HV_ALARM_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.HVAlarmEnable = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SetIniValue("INFO", "HV_ALARM_ENABLE", (SettingInfoClass.HVAlarmEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "MAINT_VACUUM_USE_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.MaintVacuUseEnable = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SetIniValue("INFO", "MAINT_VACUUM_USE_ENABLE", (SettingInfoClass.MaintVacuUseEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }


            read = GetIniValue("INFO", "POWER_EFFICIENCY_LOG", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.PowerEfficiencyLog = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SetIniValue("INFO", "POWER_EFFICIENCY_LOG", (SettingInfoClass.PowerEfficiencyLog) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "DATABASE_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.DataBaseUse = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SetIniValue("INFO", "DATABASE_ENABLE", (SettingInfoClass.DataBaseUse) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "AUTO_DOWN_COUNT", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.AutoDownCount = int.Parse(read);
            else
            {
                SetIniValue("INFO", "AUTO_DOWN_COUNT", SettingInfoClass.AutoDownCount.ToString(), SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "LOG_DELETION_SCHEDULE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.LogPeriodValue = (LogPeriod)int.Parse(read);
            else
            {
                SetIniValue("INFO", "LOG_DELETION_SCHEDULE", ((int)SettingInfoClass.LogPeriodValue).ToString(), SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "HISTORY_LOG_LEVEL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.HistoryLogLevelValue = (HISTORY_LEVEL)int.Parse(read);
            else
            {
                SetIniValue("INFO", "HISTORY_LOG_LEVEL", ((int)SettingInfoClass.HistoryLogLevelValue).ToString(), SettingInfoClass.IniPath);
            }

            read = GetIniValue("INFO", "CALIBRATION_NEXT_SCHEDULE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.CalibrationSchedule = int.Parse(read);
            else
            {
                SetIniValue("INFO", "CALIBRATION_NEXT_SCHEDULE", (SettingInfoClass.CalibrationSchedule).ToString(), SettingInfoClass.IniPath);
            }
            /*
            read = GetIniValue("INFO", "IPC_USED_SIGNALR", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.USED_SIGNALR = int.Parse(read) == 1;
            else
            {
                SettingInfoClass.USED_SIGNALR = true;
                SetIniValue("INFO", "IPC_USED_SIGNALR", SettingInfoClass.USED_SIGNALR ? "1" : "0", SettingInfoClass.IniPath);
            }
            */
            read = GetIniValue("INFO", "LANG", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.LANG = read;

            read = GetIniValue("INFO", "FMS_ENABLE", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.FMS_ENABLE = read.CompareTo("USE") == 0? true : false;
            else SetIniValue("INFO", "FMS_ENABLE", SettingInfoClass.FMS_ENABLE ? "USE" : "UNUSE", SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "FMS_SERVER_URL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.FMS_SERVER_URL = read;
            else SetIniValue("INFO", "FMS_SERVER_URL", SettingInfoClass.FMS_SERVER_URL, SettingInfoClass.MESIniPath);
            
            read = GetIniValue("INFO", "FMS_SERVER_PORT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.FMS_SERVER_PORT = read;
            else SetIniValue("INFO", "FMS_SERVER_PORT", SettingInfoClass.FMS_SERVER_PORT, SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "FMS_CLIENT_URL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.FMS_CLIENT_URL = read;
            else SetIniValue("INFO", "FMS_CLIENT_URL", SettingInfoClass.FMS_CLIENT_URL, SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "FMS_CLIENT_PORT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.FMS_CLIENT_PORT = read;
            else SetIniValue("INFO", "FMS_CLIENT_PORT", SettingInfoClass.FMS_CLIENT_PORT, SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "FMS_SEND_INTERVAL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.FMS_SEND_INTERVAL = int.Parse(read);
            else SetIniValue("INFO", "FMS_SEND_INTERVAL", SettingInfoClass.FMS_SEND_INTERVAL.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "FMS_PING_INTERVAL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.FMS_Ping_Interval = int.Parse(read);
            else SetIniValue("INFO", "FMS_PING_INTERVAL", SettingInfoClass.FMS_Ping_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_ENABLE", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_ENABLE = read.CompareTo("USE") == 0 ? true : false;
            else SetIniValue("INFO", "MES_ENABLE", SettingInfoClass.MES_ENABLE ? "USE" : "UNUSE", SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_SERVER_URL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_SERVER_URL = read;
            else SetIniValue("INFO", "MES_SERVER_URL", SettingInfoClass.MES_SERVER_URL, SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_SERVER_PORT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_SERVER_PORT = read;
            else SetIniValue("INFO", "MES_SERVER_PORT", SettingInfoClass.MES_SERVER_PORT, SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_CLIENT_URL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_CLIENT_URL = read;
            else SetIniValue("INFO", "MES_CLIENT_URL", SettingInfoClass.MES_CLIENT_URL, SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_CLIENT_PORT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_CLIENT_PORT = read;
            else SetIniValue("INFO", "MES_CLIENT_PORT", SettingInfoClass.MES_CLIENT_PORT, SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_API_VERSION", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_API_VERSION = read;
            else SetIniValue("INFO", "MES_API_VERSION", SettingInfoClass.MES_API_VERSION, SettingInfoClass.MESIniPath);

            // 23.12.10 MES timeout 관련 세팅 추가
            read = GetIniValue("INFO", "MES_HEALTH_INTERVAL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Health_Interval = int.Parse(read);
            else SetIniValue("INFO", "MES_HEALTH_INTERVAL", SettingInfoClass.MES_Health_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_PING_INTERVAL", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Ping_Interval = int.Parse(read);
            else SetIniValue("INFO", "MES_PING_INTERVAL", SettingInfoClass.MES_Ping_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("INFO", "MES_SENDER_FBS", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Sender_FBS = read;
            else SetIniValue("INFO", "MES_SENDER_FBS", SettingInfoClass.MES_Sender_FBS, SettingInfoClass.MESIniPath);

            read = GetIniValue("HEALTH", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Health_Timeout = int.Parse(read);
            else SetIniValue("HEALTH", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MES_Health_Timeout.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("HEALTH", "RETRY_INTERVAL(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Health_Retry_Interval = int.Parse(read);
            else SetIniValue("HEALTH", "RETRY_INTERVAL(ms)", SettingInfoClass.MES_Health_Retry_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("HEALTH", "RETRY_LIMIT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Health_Retry_Limit = int.Parse(read);
            else SetIniValue("HEALTH", "RETRY_LIMIT", SettingInfoClass.MES_Health_Retry_Limit.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("PING", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Ping_Timeout = int.Parse(read);
            else SetIniValue("PING", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MES_Ping_Timeout.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("PING", "RETRY_INTERVAL(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Ping_Retry_Interval = int.Parse(read);
            else SetIniValue("PING", "RETRY_INTERVAL(ms)", SettingInfoClass.MES_Ping_Retry_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("PING", "RETRY_LIMIT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Ping_Retry_Limit = int.Parse(read);
            else SetIniValue("PING", "RETRY_LIMIT", SettingInfoClass.MES_Ping_Retry_Limit.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("HOLDER_AUTHORIZATION", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Holder_Timeout = int.Parse(read);
            else SetIniValue("HOLDER_AUTHORIZATION", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MES_Holder_Timeout.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("HOLDER_AUTHORIZATION", "RETRY_INTERVAL(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Holder_Retry_Interval = int.Parse(read);
            else SetIniValue("HOLDER_AUTHORIZATION", "RETRY_INTERVAL(ms)", SettingInfoClass.MES_Holder_Retry_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("HOLDER_AUTHORIZATION", "RETRY_LIMIT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Holder_Retry_Limit = int.Parse(read);
            else SetIniValue("HOLDER_AUTHORIZATION", "RETRY_LIMIT", SettingInfoClass.MES_Holder_Retry_Limit.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("RECIPE_INFORMATION", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Recipe_Timeout = int.Parse(read);
            else SetIniValue("RECIPE_INFORMATION", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MES_Recipe_Timeout.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("RECIPE_INFORMATION", "RETRY_INTERVAL(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Recipe_Retry_Interval = int.Parse(read);
            else SetIniValue("RECIPE_INFORMATION", "RETRY_INTERVAL(ms)", SettingInfoClass.MES_Recipe_Retry_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("RECIPE_INFORMATION", "RETRY_LIMIT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Recipe_Retry_Limit = int.Parse(read);
            else SetIniValue("RECIPE_INFORMATION", "RETRY_LIMIT", SettingInfoClass.MES_Recipe_Retry_Limit.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("TRACEABILITY", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Trace_Timeout = int.Parse(read);
            else SetIniValue("TRACEABILITY", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MES_Trace_Timeout.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("TRACEABILITY", "RETRY_INTERVAL(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Trace_Retry_Interval = int.Parse(read);
            else SetIniValue("TRACEABILITY", "RETRY_INTERVAL(ms)", SettingInfoClass.MES_Trace_Retry_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("TRACEABILITY", "RETRY_LIMIT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Trace_Retry_Limit = int.Parse(read);
            else SetIniValue("TRACEABILITY", "RETRY_LIMIT", SettingInfoClass.MES_Trace_Retry_Limit.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("INFEED", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Infeed_Timeout = int.Parse(read);
            else SetIniValue("INFEED", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MES_Infeed_Timeout.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("INFEED", "RETRY_INTERVAL(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Infeed_Retry_Interval = int.Parse(read);
            else SetIniValue("INFEED", "RETRY_INTERVAL(ms)", SettingInfoClass.MES_Infeed_Retry_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("INFEED", "RETRY_LIMIT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Infeed_Retry_Limit = int.Parse(read);
            else SetIniValue("INFEED", "RETRY_LIMIT", SettingInfoClass.MES_Infeed_Retry_Limit.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("OUTFEED", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Outfeed_Timeout = int.Parse(read);
            else SetIniValue("OUTFEED", "REQUEST_TIMEOUT(ms)", SettingInfoClass.MES_Outfeed_Timeout.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("OUTFEED", "RETRY_INTERVAL(ms)", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Outfeed_Retry_Interval = int.Parse(read);
            else SetIniValue("OUTFEED", "RETRY_INTERVAL(ms)", SettingInfoClass.MES_Outfeed_Retry_Interval.ToString(), SettingInfoClass.MESIniPath);

            read = GetIniValue("OUTFEED", "RETRY_LIMIT", SettingInfoClass.MESIniPath);
            if (read.Length > 0) SettingInfoClass.MES_Outfeed_Retry_Limit = int.Parse(read);
            else SetIniValue("OUTFEED", "RETRY_LIMIT", SettingInfoClass.MES_Outfeed_Retry_Limit.ToString(), SettingInfoClass.MESIniPath);


            read = GetIniValue("INFO", "MONITORING_BROKER_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.MonitoringEnable = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("INFO", "MONITORING_BROKER_ENABLE", (SettingInfoClass.MonitoringEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("INFO", "MONITORING_BROKER_IP", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.MonitoringBrokerIP = read;
            else SetIniValue("INFO", "MONITORING_BROKER_IP", SettingInfoClass.MonitoringBrokerIP, SettingInfoClass.IniPath);



            read = GetIniValue("PATH", "RECIPE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.RecipePath = read;
            else
            {
                SettingInfoClass.RecipePath = SettingInfoClass.LocalPath + "recipe\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.RecipePath);
                SetIniValue("PATH", "RECIPE", SettingInfoClass.RecipePath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "CHAMBER_RECIPE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.ChamberRecipePath = read;
            else
            {
                SettingInfoClass.ChamberRecipePath = SettingInfoClass.LocalPath + "recipe\\StageRecipe\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.ChamberRecipePath);
                SetIniValue("PATH", "CHAMBER_RECIPE", SettingInfoClass.ChamberRecipePath, SettingInfoClass.IniPath);
            }


            read = GetIniValue("PATH", "CHART", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.ChartPath = read;
            else
            {
                SettingInfoClass.ChartPath = SettingInfoClass.LocalPath + "LocalChart\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.ChartPath);
                SetIniValue("PATH", "CHART", SettingInfoClass.ChartPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "ERRORHISTORY", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.ErrorHistoryPath = read;
            else
            {
                SettingInfoClass.ErrorHistoryPath = SettingInfoClass.LocalPath + "LocalErrorHistory\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.ErrorHistoryPath);
                SetIniValue("PATH", "ERRORHISTORY", SettingInfoClass.ErrorHistoryPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "BIN", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.BinPath = read;
            else
            {
                SettingInfoClass.BinPath = SettingInfoClass.LocalPath + "bin\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.BinPath);
                SetIniValue("PATH", "BIN", SettingInfoClass.BinPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "LOG", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.LogPath = read;
            else
            {
                SettingInfoClass.LogPath = SettingInfoClass.LocalPath + "log\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.LogPath);
                SetIniValue("PATH", "LOG", SettingInfoClass.LogPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "LOG_OLD", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.LogOldPath = read;
            else
            {
                SettingInfoClass.LogOldPath = SettingInfoClass.LogPath + "old\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.LogOldPath);
                SetIniValue("PATH", "LOG_OLD", SettingInfoClass.LogOldPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "RESULT", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.ResultPath = read;
            else
            {
                SettingInfoClass.ResultPath = SettingInfoClass.LocalPath + "result\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.ResultPath);
                SetIniValue("PATH", "RESULT", SettingInfoClass.ResultPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "RESULT_CONTACT", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.CResultPath = read;
            else
            {
                SettingInfoClass.CResultPath = SettingInfoClass.LocalPath + "result_contact\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.CResultPath);
                SetIniValue("PATH", "RESULT_CONTACT", SettingInfoClass.CResultPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "CALIBRATION", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.CaliPath = read;
            else
            {
                SettingInfoClass.CaliPath = SettingInfoClass.LocalPath + "calibration\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.CaliPath);
                SetIniValue("PATH", "CALIBRATION", SettingInfoClass.CaliPath, SettingInfoClass.IniPath);
            }

            read = GetIniValue("PATH", "CELL_ID", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.CellIdPath = read;
            else
            {
                SettingInfoClass.CellIdPath = @"\\10.0.1.112\IR_OCV\Tray ID";
                SetIniValue("PATH", "CELL_ID", SettingInfoClass.CellIdPath, SettingInfoClass.IniPath);
            }
            SetIniValue("PATH", "CELL_ID", SettingInfoClass.CellIdPath, SettingInfoClass.IniPath);

            read = GetIniValue("PATH", "JASTECH_RESULT_PATH", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.JasTech_Result_Path = read;
            else
            {
                SettingInfoClass.JasTech_Result_Path = @"Z:\10.0.1.122\Charge\";/*@"\\10.0.1.122\Charge\"*/;
                SetIniValue("PATH", "JASTECH_RESULT_PATH", SettingInfoClass.JasTech_Result_Path, SettingInfoClass.IniPath);
            }
            SetIniValue("PATH", "JASTECH_RESULT_PATH", SettingInfoClass.JasTech_Result_Path, SettingInfoClass.IniPath);
            

            // 23.06.20 SMC Offset 추가, 20일 기준 PC에서만 Offset 적용
            read = GetIniValue("OFFSET", "VACM1_OFFSET", SettingInfoClass.IniPath);
            if (read.Length > 0)
            {
                if (double.TryParse(read, out double value)) SettingInfoClass.Vacm1_Offset = value;
            }
            else SetIniValue("OFFSET", "VACM1_OFFSET", SettingInfoClass.Vacm1_Offset.ToString(), SettingInfoClass.IniPath);
            read = GetIniValue("OFFSET", "VACM2_OFFSET", SettingInfoClass.IniPath);
            if (read.Length > 0)
            {
                if (double.TryParse(read, out double value)) SettingInfoClass.Vacm2_Offset = value;
            }
            else SetIniValue("OFFSET", "VACM2_OFFSET", SettingInfoClass.Vacm2_Offset.ToString(), SettingInfoClass.IniPath);
            read = GetIniValue("OFFSET", "VACM3_OFFSET", SettingInfoClass.IniPath);
            if (read.Length > 0)
            {
                if (double.TryParse(read, out double value)) SettingInfoClass.Vacm3_Offset = value;
            }
            else SetIniValue("OFFSET", "VACM3_OFFSET", SettingInfoClass.Vacm3_Offset.ToString(), SettingInfoClass.IniPath);


            // 23.11.28 plc settings value save
            for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
            {
                SettingInfoClass.sbcSettings[i] = new SBCSetting();
                SettingInfoClass.plcSettings[i] = new PLCSetting();
            }
            for (int i = 0; i < SettingInfoClass.BoxCount; i++)
            {
                string section = "CHAMBER" + (i + 1).ToString();
                read = GetIniValue(section, "processtype", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].processtype = read; else SettingInfoClass.sbcSettings[i].processtype = "1";
                read = GetIniValue(section, "processno", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].processno = read; else SettingInfoClass.sbcSettings[i].processno = "1";
                read = GetIniValue(section, "DrivePosMin", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DrivePosMin = read; else SettingInfoClass.sbcSettings[i].DrivePosMin = "0";
                read = GetIniValue(section, "DrivePosMax", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DrivePosMax = read; else SettingInfoClass.sbcSettings[i].DrivePosMax = "0";
                read = GetIniValue(section, "DriveManSpdPer", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DriveManSpdPer = read; else SettingInfoClass.sbcSettings[i].DriveManSpdPer = "0";
                read = GetIniValue(section, "DriveAutoSpdPer", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DriveAutoSpdPer = read; else SettingInfoClass.sbcSettings[i].DriveAutoSpdPer = "0";


                // 23.12.18 추가
                read = GetIniValue(section, "UPHoldingTime", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].UPHoldingTime = read; else SettingInfoClass.sbcSettings[i].UPHoldingTime = "0";
                read = GetIniValue(section, "DownHoldingTime", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DownHoldingTime = read; else SettingInfoClass.sbcSettings[i].DownHoldingTime = "0";
                read = GetIniValue(section, "UpDownCount", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].UpDownCount = read; else SettingInfoClass.sbcSettings[i].UpDownCount = "0";
                //read = GetIniValue(section, "UpDownTime", SettingInfoClass.IniPath);
                //if (read.Length > 0) SettingInfoClass.sbcSettings[i].UpDownTime = read; else SettingInfoClass.sbcSettings[i].UpDownTime = "0"; //삭제됨
                read = GetIniValue(section, "EndHoldingTime", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].EndHoldingTime = read; else SettingInfoClass.sbcSettings[i].EndHoldingTime = "0";
                read = GetIniValue(section, "DriveTargetPos1", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DriveTargetPos1 = read; else SettingInfoClass.sbcSettings[i].DriveTargetPos1 = "0";
                read = GetIniValue(section, "DriveTargetPos2", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DriveTargetPos2 = read; else SettingInfoClass.sbcSettings[i].DriveTargetPos2 = "0";
                read = GetIniValue(section, "DriveTargetPos3", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.sbcSettings[i].DriveTargetPos3 = read; else SettingInfoClass.sbcSettings[i].DriveTargetPos3 = "0";

                //FA3
                read = GetIniValue(section, "TrayDownPos", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayDownPos = read; else SettingInfoClass.plcSettings[i].TrayDownPos = "0";
                read = GetIniValue(section, "TrayUpPos1", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayUpPos1 = read; else SettingInfoClass.plcSettings[i].TrayUpPos1 = "0";
                read = GetIniValue(section, "TrayUpPos2", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayUpPos2 = read; else SettingInfoClass.plcSettings[i].TrayUpPos2 = "0";
                read = GetIniValue(section, "TrayUpPos3", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayUpPos3 = read; else SettingInfoClass.plcSettings[i].TrayUpPos3 = "0";
                read = GetIniValue(section, "TrayUpPos4", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayUpPos4 = read; else SettingInfoClass.plcSettings[i].TrayUpPos4 = "0";
                read = GetIniValue(section, "TrayUpPos5", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayUpPos5 = read; else SettingInfoClass.plcSettings[i].TrayUpPos5 = "0";
                read = GetIniValue(section, "CylSpdProd", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].CylSpdProd = read; else SettingInfoClass.plcSettings[i].CylSpdProd = "0";
                read = GetIniValue(section, "CylSpdMan", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].CylSpdMan = read; else SettingInfoClass.plcSettings[i].CylSpdMan = "0";
                read = GetIniValue(section, "Velocity", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].Velocity = read; else SettingInfoClass.plcSettings[i].Velocity = "0";
                read = GetIniValue(section, "TrayUpTimeOut", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayUpTimeOut = read; else SettingInfoClass.plcSettings[i].TrayUpTimeOut = "0";
                read = GetIniValue(section, "TrayDownTimeOut", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].TrayDownTimeOut = read; else SettingInfoClass.plcSettings[i].TrayDownTimeOut = "0";
                read = GetIniValue(section, "SeqDelay", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].SeqDelay = read; else SettingInfoClass.plcSettings[i].SeqDelay = "0";
                read = GetIniValue(section, "IdleRun_ENABLE", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.IdleRunCheck = read.CompareTo("USE") == 0 ? true : false; else SettingInfoClass.IdleRunCheck = false;

                //DryRunSetting 20240718
                read = GetIniValue(section, "IdleRunUpPosition", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunUpPosition = read; else SettingInfoClass.plcSettings[i].IdleRunUpPosition = "0";
                read = GetIniValue(section, "IdleRunUpTime", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunUpTime = read; else SettingInfoClass.plcSettings[i].IdleRunUpTime = "0";
                read = GetIniValue(section, "IdleRunDwPosition", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunDwPosition = read; else SettingInfoClass.plcSettings[i].IdleRunDwPosition = "0";
                read = GetIniValue(section, "IdleRunDwTime", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunDwTime = read; else SettingInfoClass.plcSettings[i].IdleRunDwTime = "0";
                read = GetIniValue(section, "IdleRunCount", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunCount = read; else SettingInfoClass.plcSettings[i].IdleRunCount = "0";
                read = GetIniValue(section, "IdleRunTime", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunTime = read; else SettingInfoClass.plcSettings[i].IdleRunTime = "0";
                read = GetIniValue(section, "IdleRunSpd", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunSpd = read; else SettingInfoClass.plcSettings[i].IdleRunSpd = "0";
                read = GetIniValue(section, "IdleRunTimeout", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].IdleRunTimeout = read; else SettingInfoClass.plcSettings[i].IdleRunTimeout = "0";
                read = GetIniValue(section, "CheckCountOrTime", SettingInfoClass.IniPath);
                if (read.Length > 0) SettingInfoClass.plcSettings[i].CheckCountOrTime = read; //else SettingInfoClass.plcSettings[i].CheckCountOrTime = "Co";
            }

            IPCAccounnt acc = new IPCAccounnt();
            SettingInfoClass.iPCAccounnts.Clear();
            for (int i = 0; i < SettingInfoClass.BoxCount; i++)
            {
                string section = "CHAMBER" + (i + 1).ToString();
                read = GetIniValue(section, "ENABLE", SettingInfoClass.IniPath);
                if (read.Length > 0) acc.enable = read.Contains("True") ? true : false;
                else
                {
                    SetIniValue(section, "ENABLE", "False", SettingInfoClass.IniPath);
                }

                read = GetIniValue(section, "BAYFLOOR", SettingInfoClass.IniPath);
                if (read.Length > 0) acc.bayfloor = read;
                else
                {
                    acc.bayfloor = "0-0";
                }

                read = GetIniValue(section, "STATION", SettingInfoClass.IniPath);
                if (read.Length > 0) acc.station = read;
                else
                {
                    acc.station = "PreCharge";
                }
                read = GetIniValue(section, "SBC_IP", SettingInfoClass.IniPath);
                if (read.Length > 0) acc.sbc_ip = read;
                else
                {
                    acc.sbc_ip = GlobalClass.MASTER_IP;
                }
                read = GetIniValue(section, "PLC_IP", SettingInfoClass.IniPath);
                if (read.Length > 0) acc.plc_ip = read;
                else
                {
                    acc.plc_ip = GlobalClass.PLC_IP;
                }
                //read = GetIniValue(section, "FLOOR", SettingInfoClass.IniPath);
                //if (read.Length > 0) acc.floor = read; else acc.floor = GlobalClass.init_floor.ToString();
              
                SettingInfoClass.iPCAccounnts.Add(acc);
            }

            read = GetIniValue("TEST", "PLC_ALARM_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.PLCAlarmUse = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.PLCAlarmUse = true;
                SetIniValue("TEST", "PLC_ALARM_ENABLE", (SettingInfoClass.PLCAlarmUse) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("TEST", "FAN_ALARM_CHECK", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.FANAlarmCheckUse = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.FANAlarmCheckUse = true;
                SetIniValue("TEST", "FAN_ALARM_CHECK", (SettingInfoClass.FANAlarmCheckUse) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }


            // 24.01.02 스태커 크레인 테스트용 - 전원부 스킵 변수
            read = GetIniValue("TEST", "PLC_POWERSKIP_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.TestPowerSkip = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.TestPowerSkip = false;
                SetIniValue("TEST", "PLC_POWERSKIP_ENABLE", (SettingInfoClass.TestPowerSkip) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("TEST", "INTERLOCK_TEST_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.InterlockTest = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.InterlockTest = false;
                SetIniValue("TEST", "INTERLOCK_TEST_ENABLE", (SettingInfoClass.InterlockTest) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }



            read = GetIniValue("TEST", "HVWaitTime", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.HVWaitTime = int.Parse(read);
            else
            {
                SetIniValue("TEST", "HVWaitTime", SettingInfoClass.HVWaitTime.ToString(), SettingInfoClass.IniPath);
            }

            read = GetIniValue("TEST", "SAFETY_LOCAL_TEST_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.SafetyLocalTest = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.SafetyLocalTest = true;
                SetIniValue("TEST", "SAFETY_LOCAL_TEST_ENABLE", (SettingInfoClass.SafetyLocalTest) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("TEST", "PLC_ALIVE_CHECK", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.PLCAliveCheck = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                SettingInfoClass.PLCAliveCheck = false;
                SetIniValue("TEST", "PLC_ALIVE_CHECK", (SettingInfoClass.PLCAliveCheck) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            read = GetIniValue("TEST", "DATA_CHUNK_SIZE", SettingInfoClass.IniPath);
            if (read.Length > 0) int.TryParse(read, out SettingInfoClass.DataChunkSize);
            else SetIniValue("TEST", "DATA_CHUNK_SIZE", SettingInfoClass.DataChunkSize.ToString(), SettingInfoClass.IniPath);

            read = GetIniValue("TEST", "MES_RCP_VALIDATOIN_SKIP_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.MES_RecipeValidationSkip = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("TEST", "MES_RCP_VALIDATOIN_SKIP_ENABLE", (SettingInfoClass.MES_RecipeValidationSkip) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            // 24.01.08 Blockage, Leakage Check 변수
            read = GetIniValue("VACUUM", "BLOCKAGE_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Blockage_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("VACUUM", "BLOCKAGE_ENABLE", (SettingInfoClass.Blockage_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "BLOCKAGE_SET_VALUE", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.BlockageSetValue);
            else SetIniValue("VACUUM", "BLOCKAGE_SET_VALUE", SettingInfoClass.BlockageSetValue.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "BLOCKAGE_UPPER_LIMIT", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.BlockageUpperLimit);
            else SetIniValue("VACUUM", "BLOCKAGE_UPPER_LIMIT", SettingInfoClass.BlockageUpperLimit.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "BLOCKAGE_LOWER_LIMIT", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.BlockageLowerLimit);
            else SetIniValue("VACUUM", "BLOCKAGE_LOWER_LIMIT", SettingInfoClass.BlockageLowerLimit.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "BLOCKAGE_CHECK_TIME", SettingInfoClass.IniPath);
            if (read.Length > 0) int.TryParse(read, out SettingInfoClass.BlockageCheckTime);
            else SetIniValue("VACUUM", "BLOCKAGE_CHECK_TIME", SettingInfoClass.BlockageCheckTime.ToString(), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "LEAKAGE_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Leakage_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("VACUUM", "LEAKAGE_ENABLE", (SettingInfoClass.Leakage_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "LEAKAGE_SET_VALUE", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.LeakageSetValue);
            else SetIniValue("VACUUM", "LEAKAGE_SET_VALUE", SettingInfoClass.LeakageSetValue.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "LEAKAGE_RANGE", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.LeakageCheckRange_SMC);
            else SetIniValue("VACUUM", "LEAKAGE_RANGE", SettingInfoClass.LeakageCheckRange_SMC.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "LEAKAGE_CHECK_TIME", SettingInfoClass.IniPath);
            if (read.Length > 0) int.TryParse(read, out SettingInfoClass.LeakageCheckTimeout_SMC);
            else SetIniValue("VACUUM", "LEAKAGE_CHECK_TIME", SettingInfoClass.LeakageCheckTimeout_SMC.ToString(), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "LEAKAGE_CHECK_TIMEOUT", SettingInfoClass.IniPath);
            if (read.Length > 0) int.TryParse(read, out SettingInfoClass.LeakageCheckTimeout_SVR);
            else SetIniValue("VACUUM", "LEAKAGE_CHECK_TIMEOUT", SettingInfoClass.LeakageCheckTimeout_SVR.ToString(), SettingInfoClass.IniPath);

            read = GetIniValue("VACUUM", "LEAKAGE_CHECK_RANGE", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.LeakageCheckRange_SVR);
            else SetIniValue("VACUUM", "LEAKAGE_CHECK_RANGE", SettingInfoClass.LeakageCheckRange_SVR.ToString("F1"), SettingInfoClass.IniPath);

            #region SaveSettings

            #endregion

            #region Monitoring Color
            read = GetIniValue("MONITOR_COLOR", "VOLT_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_Volt_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("MONITOR_COLOR", "VOLT_ENABLE", (SettingInfoClass.Color_Volt_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "CURR_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_Curr_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("MONITOR_COLOR", "CURR_ENABLE", (SettingInfoClass.Color_Curr_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "TEMP_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_Temp_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("MONITOR_COLOR", "TEMP_ENABLE", (SettingInfoClass.Color_Temp_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "VOLT_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_VoltMin_Val);
            else SetIniValue("MONITOR_COLOR", "VOLT_MIN_VAL", SettingInfoClass.Color_VoltMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "VOLT_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_VoltMid_Val);
            else SetIniValue("MONITOR_COLOR", "VOLT_MID_VAL", SettingInfoClass.Color_VoltMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "VOLT_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_VoltMax_Val);
            else SetIniValue("MONITOR_COLOR", "VOLT_MAX_VAL", SettingInfoClass.Color_VoltMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "CURR_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_CurrMin_Val);
            else SetIniValue("MONITOR_COLOR", "CURR_MIN_VAL", SettingInfoClass.Color_CurrMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "CURR_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_CurrMid_Val);
            else SetIniValue("MONITOR_COLOR", "CURR_MID_VAL", SettingInfoClass.Color_CurrMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "CURR_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_CurrMax_Val);
            else SetIniValue("MONITOR_COLOR", "CURR_MAX_VAL", SettingInfoClass.Color_CurrMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "TEMP_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_TempMin_Val);
            else SetIniValue("MONITOR_COLOR", "TEMP_MIN_VAL", SettingInfoClass.Color_TempMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "TEMP_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_TempMid_Val);
            else SetIniValue("MONITOR_COLOR", "TEMP_MID_VAL", SettingInfoClass.Color_TempMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "TEMP_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_TempMax_Val);
            else SetIniValue("MONITOR_COLOR", "TEMP_MAX_VAL", SettingInfoClass.Color_TempMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "VOLT_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_VoltStart_Col = read;
            else SetIniValue("MONITOR_COLOR", "VOLT_START_COL", SettingInfoClass.Color_VoltStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "VOLT_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_VoltMid_Col = read;
            else SetIniValue("MONITOR_COLOR", "VOLT_MID_COL", SettingInfoClass.Color_VoltMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "VOLT_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_VoltEnd_Col = read;
            else SetIniValue("MONITOR_COLOR", "VOLT_END_COL", SettingInfoClass.Color_VoltEnd_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "CURR_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_CurrStart_Col = read;
            else SetIniValue("MONITOR_COLOR", "CURR_START_COL", SettingInfoClass.Color_CurrStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "CURR_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_CurrMid_Col = read;
            else SetIniValue("MONITOR_COLOR", "CURR_MID_COL", SettingInfoClass.Color_CurrMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "CURR_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_CurrEnd_Col = read;
            else SetIniValue("MONITOR_COLOR", "CURR_END_COL", SettingInfoClass.Color_CurrEnd_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "TEMP_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_TempStart_Col = read;
            else SetIniValue("MONITOR_COLOR", "TEMP_START_COL", SettingInfoClass.Color_TempStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "TEMP_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_TempMid_Col = read;
            else SetIniValue("MONITOR_COLOR", "TEMP_MID_COL", SettingInfoClass.Color_TempMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("MONITOR_COLOR", "TEMP_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_TempEnd_Col = read;
            else SetIniValue("MONITOR_COLOR", "TEMP_END_COL", SettingInfoClass.Color_TempEnd_Col, SettingInfoClass.IniPath);

            // result
            read = GetIniValue("RESULT_COLOR", "VOLT_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rVolt_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("RESULT_COLOR", "VOLT_ENABLE", (SettingInfoClass.Color_rVolt_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "CURR_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rCurr_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("RESULT_COLOR", "CURR_ENABLE", (SettingInfoClass.Color_rCurr_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "TEMP_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rTemp_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("RESULT_COLOR", "TEMP_ENABLE", (SettingInfoClass.Color_rTemp_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "VOLT_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rVoltMin_Val);
            else SetIniValue("RESULT_COLOR", "VOLT_MIN_VAL", SettingInfoClass.Color_rVoltMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "VOLT_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rVoltMid_Val);
            else SetIniValue("RESULT_COLOR", "VOLT_MID_VAL", SettingInfoClass.Color_rVoltMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "VOLT_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rVoltMax_Val);
            else SetIniValue("RESULT_COLOR", "VOLT_MAX_VAL", SettingInfoClass.Color_rVoltMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "CURR_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rCurrMin_Val);
            else SetIniValue("RESULT_COLOR", "CURR_MIN_VAL", SettingInfoClass.Color_rCurrMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "CURR_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rCurrMid_Val);
            else SetIniValue("RESULT_COLOR", "CURR_MID_VAL", SettingInfoClass.Color_rCurrMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "CURR_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rCurrMax_Val);
            else SetIniValue("RESULT_COLOR", "CURR_MAX_VAL", SettingInfoClass.Color_rCurrMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "TEMP_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rTempMin_Val);
            else SetIniValue("RESULT_COLOR", "TEMP_MIN_VAL", SettingInfoClass.Color_rTempMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "TEMP_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rTempMid_Val);
            else SetIniValue("RESULT_COLOR", "TEMP_MID_VAL", SettingInfoClass.Color_rTempMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "TEMP_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_rTempMax_Val);
            else SetIniValue("RESULT_COLOR", "TEMP_MAX_VAL", SettingInfoClass.Color_rTempMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "VOLT_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rVoltStart_Col = read;
            else SetIniValue("RESULT_COLOR", "VOLT_START_COL", SettingInfoClass.Color_rVoltStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "VOLT_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rVoltMid_Col = read;
            else SetIniValue("RESULT_COLOR", "VOLT_MID_COL", SettingInfoClass.Color_rVoltMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "VOLT_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rVoltEnd_Col = read;
            else SetIniValue("RESULT_COLOR", "VOLT_END_COL", SettingInfoClass.Color_rVoltEnd_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "CURR_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rCurrStart_Col = read;
            else SetIniValue("RESULT_COLOR", "CURR_START_COL", SettingInfoClass.Color_rCurrStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "CURR_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rCurrMid_Col = read;
            else SetIniValue("RESULT_COLOR", "CURR_MID_COL", SettingInfoClass.Color_rCurrMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "CURR_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rCurrEnd_Col = read;
            else SetIniValue("RESULT_COLOR", "CURR_END_COL", SettingInfoClass.Color_rCurrEnd_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "TEMP_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rTempStart_Col = read;
            else SetIniValue("RESULT_COLOR", "TEMP_START_COL", SettingInfoClass.Color_rTempStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "TEMP_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rTempMid_Col = read;
            else SetIniValue("RESULT_COLOR", "TEMP_MID_COL", SettingInfoClass.Color_rTempMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("RESULT_COLOR", "TEMP_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_rTempEnd_Col = read;
            else SetIniValue("RESULT_COLOR", "TEMP_END_COL", SettingInfoClass.Color_rTempEnd_Col, SettingInfoClass.IniPath);

            // contact
            read = GetIniValue("CONTACT_COLOR", "VOLT_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cVolt_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("CONTACT_COLOR", "VOLT_ENABLE", (SettingInfoClass.Color_cVolt_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "CURR_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cCurr_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("CONTACT_COLOR", "CURR_ENABLE", (SettingInfoClass.Color_cCurr_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "TEMP_ENABLE", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cTemp_Use = (read.CompareTo("USE") == 0 ? true : false);
            else SetIniValue("CONTACT_COLOR", "TEMP_ENABLE", (SettingInfoClass.Color_cTemp_Use) ? "USE" : "UNUSE", SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "VOLT_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cVoltMin_Val);
            else SetIniValue("CONTACT_COLOR", "VOLT_MIN_VAL", SettingInfoClass.Color_cVoltMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "VOLT_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cVoltMid_Val);
            else SetIniValue("CONTACT_COLOR", "VOLT_MID_VAL", SettingInfoClass.Color_cVoltMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "VOLT_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cVoltMax_Val);
            else SetIniValue("CONTACT_COLOR", "VOLT_MAX_VAL", SettingInfoClass.Color_cVoltMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "CURR_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cCurrMin_Val);
            else SetIniValue("CONTACT_COLOR", "CURR_MIN_VAL", SettingInfoClass.Color_cCurrMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "CURR_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cCurrMid_Val);
            else SetIniValue("CONTACT_COLOR", "CURR_MID_VAL", SettingInfoClass.Color_cCurrMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "CURR_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cCurrMax_Val);
            else SetIniValue("CONTACT_COLOR", "CURR_MAX_VAL", SettingInfoClass.Color_cCurrMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "TEMP_MIN_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cTempMin_Val);
            else SetIniValue("CONTACT_COLOR", "TEMP_MIN_VAL", SettingInfoClass.Color_cTempMin_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "TEMP_MID_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cTempMid_Val);
            else SetIniValue("CONTACT_COLOR", "TEMP_MID_VAL", SettingInfoClass.Color_cTempMid_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "TEMP_MAX_VAL", SettingInfoClass.IniPath);
            if (read.Length > 0) double.TryParse(read, out SettingInfoClass.Color_cTempMax_Val);
            else SetIniValue("CONTACT_COLOR", "TEMP_MAX_VAL", SettingInfoClass.Color_cTempMax_Val.ToString("F1"), SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "VOLT_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cVoltStart_Col = read;
            else SetIniValue("CONTACT_COLOR", "VOLT_START_COL", SettingInfoClass.Color_cVoltStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "VOLT_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cVoltMid_Col = read;
            else SetIniValue("CONTACT_COLOR", "VOLT_MID_COL", SettingInfoClass.Color_cVoltMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "VOLT_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cVoltEnd_Col = read;
            else SetIniValue("CONTACT_COLOR", "VOLT_END_COL", SettingInfoClass.Color_cVoltEnd_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "CURR_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cCurrStart_Col = read;
            else SetIniValue("CONTACT_COLOR", "CURR_START_COL", SettingInfoClass.Color_cCurrStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "CURR_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cCurrMid_Col = read;
            else SetIniValue("CONTACT_COLOR", "CURR_MID_COL", SettingInfoClass.Color_cCurrMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "CURR_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cCurrEnd_Col = read;
            else SetIniValue("CONTACT_COLOR", "CURR_END_COL", SettingInfoClass.Color_cCurrEnd_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "TEMP_START_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cTempStart_Col = read;
            else SetIniValue("CONTACT_COLOR", "TEMP_START_COL", SettingInfoClass.Color_cTempStart_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "TEMP_MID_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cTempMid_Col = read;
            else SetIniValue("CONTACT_COLOR", "TEMP_MID_COL", SettingInfoClass.Color_cTempMid_Col, SettingInfoClass.IniPath);

            read = GetIniValue("CONTACT_COLOR", "TEMP_END_COL", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.Color_cTempEnd_Col = read;
            else SetIniValue("CONTACT_COLOR", "TEMP_END_COL", SettingInfoClass.Color_cTempEnd_Col, SettingInfoClass.IniPath);

            #endregion

            
            /*
            read = GetIniValue("PATH", "ALARMHISTORY", SettingInfoClass.IniPath);
            if (read.Length > 0) SettingInfoClass.PLCAlarmHistoryPath = read;
            else
            {
                SettingInfoClass.PLCAlarmHistoryPath = SettingInfoClass.LocalPath + "PLCAlarmHistroy\\";
                GlobalFunctionClass.FolderCreate(SettingInfoClass.PLCAlarmHistoryPath);
                SetIniValue("PATH", "ALARMHISTORY", SettingInfoClass.PLCAlarmHistoryPath, SettingInfoClass.IniPath);
            }
            */
            read = GetIniValue("SITE", "MODE(FA2, PreFA3, FA3)", SettingInfoClass.IniPath);
            if (read.Length > 0)
            {
                if (read.CompareTo("FA2") == 0)
                    SettingInfoClass.SiteSelect = SITE_SELECT.FA2;
                else if (read.CompareTo("PreFA3") == 0)
                    SettingInfoClass.SiteSelect = SITE_SELECT.PRE_FA3;
                else
                    SettingInfoClass.SiteSelect = SITE_SELECT.FA3;
            }
            else
            {   // 2024.07.10 추가 -> 250418 PreFA3로 변경
                SettingInfoClass.SiteSelect = SITE_SELECT.PRE_FA3;
                SetIniValue("SITE", "MODE(FA2, PreFA3, FA3)", "PreFA3", SettingInfoClass.IniPath);
            }
            #region calibration setting value
            // 23.10.31 calibration setting value
            Program.calSetting.rangeVolt = new List<CalibrationSetValueClass.ErrorRange>();
            Program.calSetting.rangeCurr = new List<CalibrationSetValueClass.ErrorRange>();
            Program.calSetting.theoreticalOhm = new List<double>();
            Program.calSetting.actualOhm = new List<double>();
            Program.calSetting.serialNum = new List<int>();
            CalibrationSetValueClass.ErrorRange errVRange1 = new CalibrationSetValueClass.ErrorRange();
            CalibrationSetValueClass.ErrorRange errCRange1 = new CalibrationSetValueClass.ErrorRange();
            CalibrationSetValueClass.ErrorRange errCRange2 = new CalibrationSetValueClass.ErrorRange();
            CalibrationSetValueClass.ErrorRange errCRange3 = new CalibrationSetValueClass.ErrorRange();

            Program.calSetting.rangeVolt_Before = new List<CalibrationSetValueClass.ErrorRange>();
            Program.calSetting.rangeCurr_Before = new List<CalibrationSetValueClass.ErrorRange>();
            CalibrationSetValueClass.ErrorRange errVRange1_Before = new CalibrationSetValueClass.ErrorRange();
            CalibrationSetValueClass.ErrorRange errCRange1_Before = new CalibrationSetValueClass.ErrorRange();
            CalibrationSetValueClass.ErrorRange errCRange2_Before = new CalibrationSetValueClass.ErrorRange();
            CalibrationSetValueClass.ErrorRange errCRange3_Before = new CalibrationSetValueClass.ErrorRange();

            // point 30/30 추가, ini -> binary 변경
            // load
            SettingInfoClass.CaliConfigPath = SettingInfoClass.LocalPath + "configCali.dat";
            // initial
            CalibrationConfig readData = new CalibrationConfig();
            readData.shunt = new double[GlobalClass.MAX_CAL_SHUNT_POINT];
            readData.shuntActual = new double[GlobalClass.MAX_CAL_SHUNT_POINT];
            readData.serialNum = new int[GlobalClass.MAX_CAL_SHUNT_POINT];
            readData.rangeVolt = new CaliVoltageRange[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
            readData.rangeCurr = new CaliCurrentRange[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
            readData.rangeVoltBefore = new CaliBeforeRange[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
            readData.rangeCurrBefore = new CaliBeforeRange[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
            for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_RANGE_COUNT; i++)
            {
                readData.rangeVolt[i].calCPoint = new double[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                readData.rangeVolt[i].checkCPoint = new double[GlobalClass.MAX_CAL_VOLT_CHECK_POINT];
            }
            for (int i = 0; i < GlobalClass.MAX_CAL_CURR_RANGE_COUNT; i++)
            {
                readData.rangeCurr[i].calCPoint = new double[GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT];
                readData.rangeCurr[i].checkCPoint = new double[GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT];
                readData.rangeCurr[i].calDcPoint = new double[GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT];
                readData.rangeCurr[i].checkDcPoint = new double[GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT];
            }
            try
            {
                // load - deserialize
                using (FileStream fileStream = new FileStream(SettingInfoClass.CaliConfigPath, FileMode.Open))
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter();
                    readData = (CalibrationConfig)binaryFormatter.Deserialize(fileStream);
                }
                // load - volt data
                errVRange1.rangeDA = readData.rangeVolt[0].rangeDA;
                errVRange1.rangeAD = readData.rangeVolt[0].rangeAD;
                errVRange1.rangeFB = readData.rangeVolt[0].rangeFB;
                errVRange1.calCPointCnt = readData.rangeVolt[0].calCPointCnt;
                errVRange1.checkCPointCnt = readData.rangeVolt[0].checkCPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++)
                    errVRange1.calCPoint.Add(readData.rangeVolt[0].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CHECK_POINT; i++)
                    errVRange1.checkCPoint.Add(readData.rangeVolt[0].checkCPoint[i]);
                Program.calSetting.rangeVolt.Add(errVRange1);
                // load - curr data1
                errCRange1.rangeDA = readData.rangeCurr[0].rangeDA;
                errCRange1.rangeAD = readData.rangeCurr[0].rangeAD;
                errCRange1.rangeFB = readData.rangeCurr[0].rangeFB;
                errCRange1.calCPointCnt = readData.rangeCurr[0].calCPointCnt;
                errCRange1.checkCPointCnt = readData.rangeCurr[0].checkCPointCnt;
                errCRange1.calDcPointCnt = readData.rangeCurr[0].calDcPointCnt;
                errCRange1.checkDcPointCnt = readData.rangeCurr[0].checkDcPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                    errCRange1.calCPoint.Add(readData.rangeCurr[0].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                    errCRange1.calDcPoint.Add(readData.rangeCurr[0].calDcPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                    errCRange1.checkCPoint.Add(readData.rangeCurr[0].checkCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                    errCRange1.checkDcPoint.Add(readData.rangeCurr[0].checkDcPoint[i]);
                Program.calSetting.rangeCurr.Add(errCRange1);
                // load - curr data2
                errCRange2.rangeDA = readData.rangeCurr[1].rangeDA;
                errCRange2.rangeAD = readData.rangeCurr[1].rangeAD;
                errCRange2.rangeFB = readData.rangeCurr[1].rangeFB;
                errCRange2.calCPointCnt = readData.rangeCurr[1].calCPointCnt;
                errCRange2.checkCPointCnt = readData.rangeCurr[1].checkCPointCnt;
                errCRange2.calDcPointCnt = readData.rangeCurr[1].calDcPointCnt;
                errCRange2.checkDcPointCnt = readData.rangeCurr[1].checkDcPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                    errCRange2.calCPoint.Add(readData.rangeCurr[1].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                    errCRange2.calDcPoint.Add(readData.rangeCurr[1].calDcPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                    errCRange2.checkCPoint.Add(readData.rangeCurr[1].checkCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                    errCRange2.checkDcPoint.Add(readData.rangeCurr[1].checkDcPoint[i]);
                Program.calSetting.rangeCurr.Add(errCRange2);
                // load - curr data3
                errCRange3.rangeDA = readData.rangeCurr[2].rangeDA;
                errCRange3.rangeAD = readData.rangeCurr[2].rangeAD;
                errCRange3.rangeFB = readData.rangeCurr[2].rangeFB;
                errCRange3.calCPointCnt = readData.rangeCurr[2].calCPointCnt;
                errCRange3.checkCPointCnt = readData.rangeCurr[2].checkCPointCnt;
                errCRange3.calDcPointCnt = readData.rangeCurr[2].calDcPointCnt;
                errCRange3.checkDcPointCnt = readData.rangeCurr[2].checkDcPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                    errCRange3.calCPoint.Add(readData.rangeCurr[2].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                    errCRange3.calDcPoint.Add(readData.rangeCurr[2].calDcPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                    errCRange3.checkCPoint.Add(readData.rangeCurr[2].checkCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                    errCRange3.checkDcPoint.Add(readData.rangeCurr[2].checkDcPoint[i]);
                Program.calSetting.rangeCurr.Add(errCRange3);
                // shunt
                for (int i = 0; i < GlobalClass.MAX_CAL_SHUNT_POINT; i++)
                {
                    Program.calSetting.theoreticalOhm.Add(readData.shunt[i]);
                    Program.calSetting.actualOhm.Add(readData.shuntActual[i]);
                    Program.calSetting.serialNum.Add(readData.serialNum[i]);
                }
                // before data
                errVRange1_Before.rangeDA = readData.rangeVoltBefore[0].rangeDA;
                errVRange1_Before.rangeAD = readData.rangeVoltBefore[0].rangeAD;
                errVRange1_Before.rangeFB = readData.rangeVoltBefore[0].rangeFB;
                Program.calSetting.rangeVolt_Before.Add(errVRange1_Before);
                errCRange1_Before.rangeDA = readData.rangeCurrBefore[0].rangeDA;
                errCRange1_Before.rangeAD = readData.rangeCurrBefore[0].rangeAD;
                errCRange1_Before.rangeFB = readData.rangeCurrBefore[0].rangeFB;
                Program.calSetting.rangeCurr_Before.Add(errCRange1_Before);
                errCRange2_Before.rangeDA = readData.rangeCurrBefore[1].rangeDA;
                errCRange2_Before.rangeAD = readData.rangeCurrBefore[1].rangeAD;
                errCRange2_Before.rangeFB = readData.rangeCurrBefore[1].rangeFB;
                Program.calSetting.rangeCurr_Before.Add(errCRange2_Before);
                errCRange3_Before.rangeDA = readData.rangeCurrBefore[2].rangeDA;
                errCRange3_Before.rangeAD = readData.rangeCurrBefore[2].rangeAD;
                errCRange3_Before.rangeFB = readData.rangeCurrBefore[2].rangeFB;
                Program.calSetting.rangeCurr_Before.Add(errCRange3_Before);
                Trace.WriteLine($"데이터가 성공적으로 로드되었습니다. 경로: {SettingInfoClass.CaliConfigPath}");
            }
            catch (FileNotFoundException)
            {
                Trace.WriteLine($"저장된 파일이 없습니다. 새로운 파일을 생성합니다. 경로: {SettingInfoClass.CaliConfigPath}");
                readData.version = 0;
                // initial - volt data
                errVRange1.rangeDA = readData.rangeVolt[0].rangeDA;
                errVRange1.rangeAD = readData.rangeVolt[0].rangeAD;
                errVRange1.rangeFB = readData.rangeVolt[0].rangeFB;
                errVRange1.calCPointCnt = readData.rangeVolt[0].calCPointCnt;
                errVRange1.checkCPointCnt = readData.rangeVolt[0].checkCPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++)
                    errVRange1.calCPoint.Add(readData.rangeVolt[0].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CHECK_POINT; i++)
                    errVRange1.checkCPoint.Add(readData.rangeVolt[0].checkCPoint[i]);
                Program.calSetting.rangeVolt.Add(errVRange1);
                // initial - curr data1
                errCRange1.rangeDA = readData.rangeCurr[0].rangeDA;
                errCRange1.rangeAD = readData.rangeCurr[0].rangeAD;
                errCRange1.rangeFB = readData.rangeCurr[0].rangeFB;
                errCRange1.calCPointCnt = readData.rangeCurr[0].calCPointCnt;
                errCRange1.checkCPointCnt = readData.rangeCurr[0].checkCPointCnt;
                errCRange1.calDcPointCnt = readData.rangeCurr[0].calDcPointCnt;
                errCRange1.checkDcPointCnt = readData.rangeCurr[0].checkDcPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                    errCRange1.calCPoint.Add(readData.rangeCurr[0].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                    errCRange1.calDcPoint.Add(readData.rangeCurr[0].calDcPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                    errCRange1.checkCPoint.Add(readData.rangeCurr[0].checkCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                    errCRange1.checkDcPoint.Add(readData.rangeCurr[0].checkDcPoint[i]);
                Program.calSetting.rangeCurr.Add(errCRange1);
                // initial - curr data2
                errCRange2.rangeDA = readData.rangeCurr[1].rangeDA;
                errCRange2.rangeAD = readData.rangeCurr[1].rangeAD;
                errCRange2.rangeFB = readData.rangeCurr[1].rangeFB;
                errCRange2.calCPointCnt = readData.rangeCurr[1].calCPointCnt;
                errCRange2.checkCPointCnt = readData.rangeCurr[1].checkCPointCnt;
                errCRange2.calDcPointCnt = readData.rangeCurr[1].calDcPointCnt;
                errCRange2.checkDcPointCnt = readData.rangeCurr[1].checkDcPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                    errCRange2.calCPoint.Add(readData.rangeCurr[1].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                    errCRange2.calDcPoint.Add(readData.rangeCurr[1].calDcPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                    errCRange2.checkCPoint.Add(readData.rangeCurr[1].checkCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                    errCRange2.checkDcPoint.Add(readData.rangeCurr[1].checkDcPoint[i]);
                Program.calSetting.rangeCurr.Add(errCRange2);
                // initial - curr data3
                errCRange3.rangeDA = readData.rangeCurr[2].rangeDA;
                errCRange3.rangeAD = readData.rangeCurr[2].rangeAD;
                errCRange3.rangeFB = readData.rangeCurr[2].rangeFB;
                errCRange3.calCPointCnt = readData.rangeCurr[2].calCPointCnt;
                errCRange3.checkCPointCnt = readData.rangeCurr[2].checkCPointCnt;
                errCRange3.calDcPointCnt = readData.rangeCurr[2].calDcPointCnt;
                errCRange3.checkDcPointCnt = readData.rangeCurr[2].checkDcPointCnt;
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                    errCRange3.calCPoint.Add(readData.rangeCurr[2].calCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                    errCRange3.calDcPoint.Add(readData.rangeCurr[2].calDcPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                    errCRange3.checkCPoint.Add(readData.rangeCurr[2].checkCPoint[i]);
                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                    errCRange3.checkDcPoint.Add(readData.rangeCurr[2].checkDcPoint[i]);
                Program.calSetting.rangeCurr.Add(errCRange3);
                // shunt
                for (int i = 0; i < GlobalClass.MAX_CAL_SHUNT_POINT; i++)
                {
                    Program.calSetting.theoreticalOhm.Add(readData.shunt[i]);
                    Program.calSetting.actualOhm.Add(readData.shuntActual[i]);
                    Program.calSetting.serialNum.Add(readData.serialNum[i]);
                }
                // before data
                errVRange1_Before.rangeDA = readData.rangeVoltBefore[0].rangeDA;
                errVRange1_Before.rangeAD = readData.rangeVoltBefore[0].rangeAD;
                errVRange1_Before.rangeFB = readData.rangeVoltBefore[0].rangeFB;
                Program.calSetting.rangeVolt_Before.Add(errVRange1_Before);
                errCRange1_Before.rangeDA = readData.rangeCurrBefore[0].rangeDA;
                errCRange1_Before.rangeAD = readData.rangeCurrBefore[0].rangeAD;
                errCRange1_Before.rangeFB = readData.rangeCurrBefore[0].rangeFB;
                Program.calSetting.rangeCurr_Before.Add(errCRange1_Before);
                errCRange2_Before.rangeDA = readData.rangeCurrBefore[1].rangeDA;
                errCRange2_Before.rangeAD = readData.rangeCurrBefore[1].rangeAD;
                errCRange2_Before.rangeFB = readData.rangeCurrBefore[1].rangeFB;
                Program.calSetting.rangeCurr_Before.Add(errCRange2_Before);
                errCRange3_Before.rangeDA = readData.rangeCurrBefore[2].rangeDA;
                errCRange3_Before.rangeAD = readData.rangeCurrBefore[2].rangeAD;
                errCRange3_Before.rangeFB = readData.rangeCurrBefore[2].rangeFB;
                Program.calSetting.rangeCurr_Before.Add(errCRange3_Before);
                try
                {
                    using (FileStream fileStream = new FileStream(SettingInfoClass.CaliConfigPath, FileMode.Create))
                    {
                        BinaryFormatter binaryFormatter = new BinaryFormatter();
                        binaryFormatter.Serialize(fileStream, readData);
                    }
                    Trace.WriteLine($"데이터가 성공적으로 저장되었습니다. 경로: {SettingInfoClass.CaliConfigPath}");
                }
                catch (Exception ex)
                {
                    Trace.WriteLine($"데이터 저장 중 오류 발생: {ex.Message}");
                }
            }
            errVRange1 = null;
            errCRange1 = null;
            errCRange2 = null;
            errCRange3 = null;
            errVRange1_Before = null;
            errCRange1_Before = null;
            errCRange2_Before = null;
            errCRange3_Before = null;
            #endregion

            GlobalFunctionClass.FolderCreate(SettingInfoClass.IniSetPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.RecipePath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.ChamberRecipePath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.ChartPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.ErrorHistoryPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.LogOldPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.ResultPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.CResultPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.ContactPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.CaliPath);
            GlobalFunctionClass.FolderCreate(SettingInfoClass.LogPath + "\\alarm");
            GlobalFunctionClass.FolderCreate(SettingInfoClass.LogPath + "\\mes");
            GlobalFunctionClass.FolderCreate(SettingInfoClass.LogPath + "\\fms");
            GlobalFunctionClass.FolderCreate(SettingInfoClass.LogPath + "\\sys");
            for (int i=0;i<GlobalClass.BAY_COUNT;i++)
            {
                for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                {
                    string st=SettingInfoClass.ResultPath + "Stage" + (i + 1).ToString() + '_' + (j+1).ToString();
                    GlobalFunctionClass.FolderCreate(st);
                }
            }
        }
    }
}
