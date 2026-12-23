using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.GlobalClass;

namespace Monitor.userclass.Chamber
{
    public class FMSInfoClass
    {
        private object _lock = new object();

        public bool ProcessReady { get; set; }
        public string BufferTrayID { get; set; } // 24.09.25 FMS 요청 - 실물 Tray Infeed 시 Tray ID 사용, 그전에는 Buffer에만 담아두고 사용x - yth

        // TrayType이랑 Status는 세트, LoadRequest를 하는경우 Status를 LoadRequest로 바꾸고 어떤 트레이를 요청하는건지를 TrayType에 기입
        public CURRENT_STATUS_FMS Status { get; set; }
        public CURRENT_TRAYTYPE_FMS TrayType { get; set; }

        public int AccPinCount { get; set; }
        public int PinCount { get; set; }
        public double ChamberTemp { get; set; }
        public CURRENT_UNLOAD_TO_PORT UnloadToPort { get; set; }

        public int LeakMaxRetryCnt { get; set; }
        public int LeakRetryCnt { get; set; }
        public bool InfeedProcess { get; set; } // 24.09.25 FMS 요청 - Set Tray Information 후 실물 트레이 받기 전까지 다른 request 요청x - yth
        
        public string ManualCmdFrom { get; set; }
        public string ManualCmdTo { get; set; }

        private AlarmInfo _alarmInformation = new AlarmInfo();
        public AlarmInfo AlarmInformation
        {
            get { return _alarmInformation; }
            set { _alarmInformation = value; }
        }

        public string PowerBayfbs { get; set; }
        public string PowerBayValue { get; set; }

        public void AlarmSet(int alarmIndex, int floor)
        {
            lock (_lock)
            {
                /*
                if (GlobalClass.PLC_Alarm_Pack_MES.ContainsKey(alarmIndex))
                {
                    _alarmInformation.ID = GlobalClass.PLC_Alarm_Pack_MES[alarmIndex].id;
                    _alarmInformation.category = GlobalClass.PLC_Alarm_Pack_MES[alarmIndex].category;
                    switch (floor)
                    {
                        case 0: // 1F
                            _alarmInformation.value = GlobalClass.PLC_Alarm_Pack_MES[alarmIndex].value1F;
                            break;
                        case 1: // 2F
                            _alarmInformation.value = GlobalClass.PLC_Alarm_Pack_MES[alarmIndex].value2F;
                            break;
                        case 2: // 3F
                            _alarmInformation.value = GlobalClass.PLC_Alarm_Pack_MES[alarmIndex].value3F;
                            break;
                        case 3: // 4F
                            _alarmInformation.value = GlobalClass.PLC_Alarm_Pack_MES[alarmIndex].value4F;
                            break;
                        case 4: // 5F
                            _alarmInformation.value = GlobalClass.PLC_Alarm_Pack_MES[alarmIndex].value5F;
                            break;
                    }
                    _alarmInformation.timeEvent = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                    _alarmInformation.active = "Y";
                }*/
            }
        }
    }
}
