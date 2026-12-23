using Monitor.MES_Modules;
using Monitor.Signalr;
using Monitor.userclass.Chamber;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.GlobalClass;

namespace Monitor.userclass
{
    public class ChamberClass
    {
        public bool enable { get; set; }
        public bool plc_connected { get; set; }
        public bool sbc_connected { get; set; }

        public Int32 floor { get; set; }
        public Int32 bay { get; set; }
        public Int32 stage_num { get; set; }
        public STATION station { get; set; }

        public string fbs { get; set; }
        public string sbc_fbs { get; set; }
        public string plc_fbs { get; set; }
        public string power_meter_fbs { get; set; }
        private string[] _channel_fbs = new string[GlobalClass.MAX_CHANNEL];

        public float temperature { get; set; }

        public string[] channel_fbs
        {
            get
            {
                return _channel_fbs;
            }
            set
            {
                _channel_fbs = value;
            }
        }
        private bool _mainCtlRunCheck;
        public bool MainCtlRunCheck
        {
            get
            {
                return _mainCtlRunCheck;
            }
            set
            {
                _mainCtlRunCheck = value;
            }
        }

        private string[] _cell_id = new string[GlobalClass.MAX_CHANNEL];
        public string[] cell_id
        {
            get
            {
                return _cell_id;
            }
            set
            {
                _cell_id = value;
            }
        }

        private string[] JasTech_tray_id = new string[GlobalClass.MAX_CHANNEL + 1]; //제이스텍 트레이id 프로토콜 추가
        public string[] jastech_tray_id
        {
            get
            {
                return JasTech_tray_id;
            }
            set
            {
                JasTech_tray_id = value;
            }
        }

        private bool _iscellIdSet;
        public bool isCellIdSet
        {
            get
            {
                return _iscellIdSet;
            }
            set
            {
                _iscellIdSet = value;
            }
        }

        public string mac { get; set; }

        public string name { get; set; }
        public string ip_plc { get; set; }
        public string ip_sbc { get; set; }
        public Int32 port_plc { get; set; }
        public Int32 port_sbc { get; set; }
        public string tray_id { get; set; }

        public int plc_comm_index { get; set; }

        public WebCommunicationClass sbc_client { get; set; }

        public PLCS7LinknetClass plc_client { get; set; }


        public MQTTClientClass box_client { get; set; }

        public FMSInfoClass fms_info;
        public MESInfoClass mes_info;

        public Queue<Object> MESResponseQueue = new Queue<Object>();
        public Queue<ALARM_STATE> AlarmStateQueue = new Queue<ALARM_STATE>();
        public Queue<FA3_INTERLOCK_NAME> InterlockQueue = new Queue<FA3_INTERLOCK_NAME>();
        public List<FA3_INTERLOCK_NAME> ProcessInterlockList = new List<FA3_INTERLOCK_NAME>();

        #region PACKML
        /*
        public CURRENT_STATE current_state = CURRENT_STATE.STOPPED;
        public bool state_change_in_progress = false;
        public bool state_request = false;
        public UNIT_MODE unit_mode = UNIT_MODE.NONE;
        public bool unit_mode_change_in_progress = false;
        public bool unit_mode_request = false;
        */
        #endregion

        public ChamberClass()
        {
            //tray_id = "nvlt.co/TEST-Precharge-2";
            tray_id = "TEST-Formation";
            fms_info = new FMSInfoClass();
            mes_info = new MESInfoClass();
            mac = SettingInfoClass.MACAddress;
            /*
            if(NetworkInterface.GetAllNetworkInterfaces().Length>0)
            {
                mac = NetworkInterface.GetAllNetworkInterfaces()[0].GetPhysicalAddress().ToString();
            }
            else mac = "01:24:45:67:89:AB";*/

        }

        public ChamberClass GetChamber()
        {
            return this;
        }
    }
}
