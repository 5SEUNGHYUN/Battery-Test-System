using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonitorAnalysis.userclass
{
    class AnalysisSettingInfo
    {
        public static string LocalPath = string.Empty;
        public static string IniPath = string.Empty;

        public static string PlcIniPath = string.Empty;

        public static string IniSetPath = string.Empty;
        public static string RecipePath = string.Empty;
        public static string ChartPath = string.Empty;
        public static string ErrorHistoryPath = string.Empty;
        public static string BinPath = string.Empty;
        //public static string PLCAlarmHistoryPath = string.Empty;
        public static string LogPath = string.Empty;
        public static string ResultPath = string.Empty;
        public static string CResultPath = string.Empty;
        public static string ContactPath = string.Empty;

        public static string CurResultTime = string.Empty;
        
        public static string IPC_ID = "admin";
        public static string IPC_PASSWORD = "admin1234!@#$";
        public static int IPCCount = 0;

        public static bool DataBaseUse = false;
    }
}
