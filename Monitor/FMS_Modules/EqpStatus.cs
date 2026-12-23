using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.FMS_Modules
{
    public class EqpStatus
    {
        public string FBS { get; set; }
        public string mode { get; set; }
        //public PackMl PACKML { get; set; }
        public string stateCurrent { get; set; } // 23.09.20 PACKML -> STATE_CURRENT 변경, PackMl->string 변경
        public string trayID { get; set; }
        public string status { get; set; }
        // 23.09.20 type, manual port, pin count, chamber temp 추가
        public string trayType { get; set; }
        // 24.05.21 추가 
        public string requestCalibrationTray { get; set; }  // DCIR,IR/OCV 전용 "N" 고정
        public string unloadToPort { get; set; }            // Precharge 전용 : UnloadRequest 시 사용, Output,Chamber,NG,Manual,DmcChute
        public int trayLeakRetryCount { get; set; }         // Precharge 전용 : Tray의 누적 Leak Count - FA1P용(?)

        public string accPinCount { get; set; }
        public string pinCount { get; set; }
        public double chamberTemp { get; set; }

        //public string TROUBLE_CODE { get; set; } // trouble code -> alarm info 변경
        public AlarmInfo alarmInformation { get; set; }

        public EqpStatus()
        {
            alarmInformation = new AlarmInfo();
        }

        // 23.09.20 AlarmInfo 추가
        public class AlarmInfo
        {
            public string ID { get; set; }
            public string value { get; set; }
            public string category { get; set; }
            public string timeEvent { get; set; }
            public string timeReset { get; set; }
            public string active { get; set; }
        }
    }
}
