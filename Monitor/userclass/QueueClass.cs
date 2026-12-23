using Monitor.MES_Modules;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.AutoMotion;
using static Monitor.userclass.EquipmentClass;
using Monitor.userclass.Chamber;
using Tulpep.NotificationWindow;
using DeepL;

namespace Monitor.userclass
{
    public class QueueClass
    {
        public static Queue<bool> ChamberEnd = new Queue<bool>();
        public static Queue<int> ChamberSelectQueue = new Queue<int>();
        public static Queue<string> FWUpdateEndQueue = new Queue<string>();
        public static Queue<MESAlarmData> MESAlarmQueue = new Queue<MESAlarmData>();
        public static Queue<(int, TraceabilityRequest)> MESTraceReqQueue = new Queue<(int, TraceabilityRequest)>();

        public static Queue<string> ETCAlarmQueue = new Queue<string>();

        public static Queue<int> MESOutfeedReqQueue = new Queue<int>();
        public static Queue<int> MESInfeedReqQueue = new Queue<int>();
        public static Queue<int> MES_HA_RI_ReqQueue = new Queue<int>();
        public static Queue<SEARCH_DATA_TYPE> btnDataSearch_Pressed_Queue = new Queue<SEARCH_DATA_TYPE>();
        public static Queue<SEARCH_DATA_TYPE> btnLoadData_Pressed_Queue = new Queue<SEARCH_DATA_TYPE>();

        public static Queue<SEQ_STATE> ChamberState = new Queue<SEQ_STATE>();


        public static Queue<int> SBCAlarmCreate = new Queue<int>();
        public static Queue<PopupNotifier> PopupQueue = new Queue<PopupNotifier>();
        private static object popup_lock = new object();

        public static void PopupMsg(PopupNotifier popup)
        {
            lock (popup_lock)
            {
                PopupQueue.Enqueue(popup);
            }
        }

        #region 선행기 QueueClass
        public static Queue<bool> AutoSeqStart = new Queue<bool>();
        public static Queue<bool> AutoSeqStop = new Queue<bool>();
        public static Queue<MOTOR_STATE> TrayUpDownQueue = new Queue<MOTOR_STATE>();
        public static Queue<TrayAutoSeq> AutoSeqChange = new Queue<TrayAutoSeq>();
        public static Queue<bool> EmergencyStop = new Queue<bool>();
        public static Queue<AlarmPack> AlarmPackQueue = new Queue<AlarmPack>();
        public static Queue<string> ErrorMessage = new Queue<string>();
        public static Queue<string> LogMessage = new Queue<string>();
        public static Queue<ALARM_CODE> PreAlarmQueue = new Queue<ALARM_CODE>();

        #endregion

        #region MES Request
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct MESRequest
        {
            public ChamberProcessClass chamber;
            public MES_REQUEST_TYPE type;
        }

        public static Queue<MESRequest> MESRequestQueue = new Queue<MESRequest>();
        private static object mes_req_lock = new object();
        public static void MESRequestAdd(ChamberProcessClass cc, MES_REQUEST_TYPE type)
        {
            lock (mes_req_lock)
            {
                MESRequest mes_req = new MESRequest();
                mes_req.chamber = cc;
                mes_req.type = type;
                MESRequestQueue.Enqueue(mes_req);
            }
        }
        #endregion

        #region FMS Request
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct FMSRequest
        {
            public ChamberProcessClass chamber;
            public FMS_REQUEST_TYPE type;
        }
        public static Queue<FMSRequest> FMSRequestQueue = new Queue<FMSRequest>();
        private static object fms_req_lock = new object();
        public static void FMSRequestAdd(ChamberProcessClass cc, FMS_REQUEST_TYPE type)
        {
            lock (fms_req_lock)
            {
                FMSRequest fms_req = new FMSRequest();
                fms_req.chamber = cc;
                fms_req.type = type;
                FMSRequestQueue.Enqueue(fms_req);
            }
        }

        #endregion

        #region Debug & Error
        public static Queue<string> StatusMessage = new Queue<string>();

        private static object msg_lock = new object();
        public static void StatusMsgAdd(int bay, int floor, string str)
        {
            lock (msg_lock)
            {
                StatusMessage.Enqueue("STATUS:" + bay.ToString() + "-" + floor.ToString() + ": " + str);
            }
        }
        public static void StatusMsgAdd(string str)
        {
            lock (msg_lock)
            {
                StatusMessage.Enqueue("STATUS: " + str);
            }
        }
        public static void ErrorMsgAdd(int bay, int floor, ALARM_CODE code, string str)
        {
            lock (msg_lock)
            {
                if (str.Length > 0)
                    StatusMessage.Enqueue("ERROR:" + bay.ToString() + "-" + floor.ToString() + ": " + DescriptionClass.ALARM_CODE_DESCRIPTION[(int)code] + "(" + str + ")");
                else
                {
                    if (DescriptionClass.ALARM_CODE_DESCRIPTION.Length > (int)code)
                        StatusMessage.Enqueue("ERROR:" + bay.ToString() + "-" + floor.ToString() + ": " + DescriptionClass.ALARM_CODE_DESCRIPTION[(int)code]);
                    else StatusMessage.Enqueue("ERROR:" + bay.ToString() + "-" + floor.ToString() + ": " + "Unknown");

                }
            }
        }
        public static void ErrorMsgAdd(ALARM_CODE code, string str)
        {
            lock (msg_lock)
            {
                if (str.Length > 0) StatusMessage.Enqueue("ERROR: " + DescriptionClass.ALARM_CODE_DESCRIPTION[(int)code] + "(" + str + ")");
                else StatusMessage.Enqueue("ERROR: " + DescriptionClass.ALARM_CODE_DESCRIPTION[(int)code]);
            }
        }
        #endregion
    }

}
