using Monitor.MES_Modules;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.GlobalClass;
using static Monitor.userclass.PLCAddressMapClass;


namespace Monitor.userclass.Chamber
{
    public class ChamberProcessClass : ChamberClass
    {
        //NV States FA2 v2.0 - 2024.04.04
        private BoxInfoClass box = new BoxInfoClass();
        private PLCInfoClass plc = new PLCInfoClass();
        private readonly object plclock = new object();
        private readonly object boxlock = new object();
        private object lockObject = new object(); // 상태 동기화에 사용
        private Thread ChamberThread;
        private bool EndThread = false;
        private int old_bay = 0;
        private int old_floor = 0;

        private ALARM_STATE[] plc_alarms_state = new ALARM_STATE[GlobalClass.MAX_PLC_ALARM];

        public ALARM_STATE[] PLCArarms
        {
            get
            {
                return plc_alarms_state;
            }
        }
        private Queue<AlarmPack> remove_alarms = new Queue<AlarmPack>();
        private object remove_alarm_lock = new object();
        private AlarmPack alarm_cat_check = new AlarmPack();

        public void RemoveAlarm(ALARM_CODE alarm_index, byte channel, DateTime dt)
        {
            lock (remove_alarm_lock)
            {
                var alarm = new AlarmPack();
                alarm.clear_time = dt;
                alarm.bay = (byte)base.bay;
                alarm.floor = (byte)base.floor;
                alarm.channel = channel;
                alarm.index = (int)alarm_index;
                remove_alarms.Enqueue(alarm);
            }
        }

        private List<AlarmPack> CurrentAlarms = new List<AlarmPack>();
        private object current_alarm_lock = new object();
        public HashSet<ALARM_CODE> PreEmsAlarmHashSet = new HashSet<ALARM_CODE>(); //제이스텍 선행기용 알람리스트

        public bool CurrentAlarmsRemove(AlarmPack ap)
        {
            bool ret = false;
            lock (current_alarm_lock)
            {
                if ((ap.index >= (int)ALARM_CODE.PLC_FAIL) && (ap.index < (int)ALARM_CODE.UNKNOWN))
                {
                    plc_alarms_state[ap.index - (int)ALARM_CODE.PLC_FAIL] = ALARM_STATE.NONE;
                }


                if (CurrentAlarms.Remove(ap))
                    ret = true;
                Debug.WriteLine("CurrentAlarms.count=" + CurrentAlarms.Count.ToString());

            }
            return ret;
        }

        public List<AlarmPack> CurrentAlarmsList()
        {
            List<AlarmPack> alarmPacks = new List<AlarmPack>();
            lock (current_alarm_lock)
            {
                alarmPacks = CurrentAlarms;
            }
            return alarmPacks;
        }

        public bool CurrentAlarmHighLevelCheck_34()
        {
            bool alarm_34_occur = false;
            lock (current_alarm_lock)
            {
                var alarms = CurrentAlarms.ToArray();
                foreach (AlarmPack ap in alarms)
                {
                    if ((ap.category == 3) || (ap.category == 4))
                    {
                        alarm_34_occur = true;
                        break;
                    }
                }
            }
            return alarm_34_occur;
        }

        public Queue<bool> process_interlock_check = new Queue<bool>();
        private Queue<OPERATION_COMMAND> OperationCommandQueue = new Queue<OPERATION_COMMAND>();
        private Queue<ControlCommandData> ControlCommandQueue = new Queue<ControlCommandData>();
        private Queue<UNIT_MODE> UnitModeChangeQueue = new Queue<UNIT_MODE>();


        private TraceabilityRequest tcdata = new TraceabilityRequest();

        public TraceabilityRequest TraceabilityData
        {
            set
            {
                tcdata = value;
            }
            get
            {
                return tcdata;
            }
        }

        private ProcessStatus _Status = new ProcessStatus();
        public ProcessStatus Status
        {
            get
            {
                lock (lockObject)
                {
                    return _Status;
                }
            }
        }
        private static bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];
        public string CaliStartTime { get; set; }

        // 24.09.10 Nozzle Count 추가 - yth
        public int _NozzleCount = 0;
        public int NozzleCount
        {
            get 
            {
                return _NozzleCount;
            }
        }

        private SEQ_STATE process_state = SEQ_STATE.Stopped;
        public SEQ_STATE ProcessState
        {
            get
            {
                return process_state;
            }
        }

        private MES_REQUEST_SEQ MESReqSeq = MES_REQUEST_SEQ.NONE;


        private bool use_idle_run = false;
        private bool interlock_occur = false;
        private Stopwatch MESInterval = new Stopwatch();
        private bool[] error_plc = new bool[GlobalClass.MAX_PLC_ALARM];

        public bool IdleRun
        {
            set
            {
                use_idle_run = value;
            }
        }
        public bool InterlockOccur
        {
            get
            {
                return interlock_occur;
            }
        }
        public int CaliCtrlOption { get; set; } // 4:cal+check,5:cal,6:check - cal+check 인 경우 real에 check만 올라옴, cal만 있는 경우 real에 cal만 올라옴
        public bool CaliEnd { get; set; } = false;
        public bool CaliRunning { get; set; }

        public int MQTTRecvCnt { get; set; }
        public int MQTTReconnectCheck { get; set; }

        private int Align_Cnt = 0;

        private void RecipeReset()
        {
            Box.recipe.Clear();
        }

        public ChamberProcessClass()
        {
            _Status.cmd = OPERATION_COMMAND.NONE;
            _Status.current_state = CURRENT_STATE.STOPPED;
            _Status.state_change_in_progress = false;
            _Status.state_request = false;
            _Status.unit_mode = UNIT_MODE.NONE;
            _Status.unit_mode_change_in_progress = false;
            _Status.unit_mode_request = false;
            _Status.key_mode = KEY_MODE.NONE;
            _Status.site_sel = SettingInfoClass.SiteSelect;
            _Status.lamp_status = (int)LAMP_COLOR.NONE;
            _Status.tray_type = SENSOR_CHECK_TRAY_TYPE.Production_Tray;
            _Status.leakage_check_seq = LEAKAGE_CHECK_SEQ.NONE;
            _Status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.NONE;
            _Status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
            _Status.interlock_check_show = false;
            
            tcdata.Init();

            plc.PLC_Alarm.AlarmCount = 0;
            plc.PLC_Alarm.Alarms = new RegAlarmData[100];
            for (int i = 0; i < plc.PLC_Alarm.Alarms.Length; i++)
            {
                plc.PLC_Alarm.Alarms[i] = new RegAlarmData();
            }
            Array.Clear(error_plc, 0, error_plc.Length);

            #region recipe 초기화

            RecipeReset();
            #endregion
        }
        
        private Queue<ALARM_STATE> AlarmSBCSendQueue = new Queue<ALARM_STATE>();
        public void AlarmAdd(ALARM_CODE alarm_index, byte channel, DateTime dt) //channel None==0
        {
            lock (current_alarm_lock)
            {
                ProcessStatus status = new ProcessStatus();
                AlarmPack alarm = new AlarmPack();
                alarm.occur_time = dt;
                alarm.bay = (byte)base.bay;
                alarm.floor = (byte)base.floor;
                alarm.channel = channel;
                alarm.index = (int)alarm_index;


                if (GlobalClass.ErrorCodeConvert_NORTHVOLT.TryGetValue((int)alarm_index, out (int id, int val, int cat) unit))
                {
                    alarm.id = unit.id;
                    alarm.value = unit.val;
                    alarm.category = unit.cat;
                }
                if (alarm_index < ALARM_CODE.SBC_FAIL)
                {
                    if (!status.old_sbc_check)
                    {
                        alarm.bay = (byte)old_bay;
                        alarm.floor = (byte)old_floor;
                        alarm.id = 0;
                        alarm.value = 0;
                        alarm.category = 0;
                    }
                    alarm.source = ALARM_SOURCE.PCS;
                    if (DescriptionClass.ALARM_CODE_DESCRIPTION.Length <= (int)alarm_index)
                    {
                        alarm.description = "unknown alarm : " + alarm_index.ToString() + "(" + ((int)alarm_index).ToString() + ")";
                    }
                    else alarm.description = DescriptionClass.ALARM_CODE_DESCRIPTION[(int)alarm_index];
                }
                else if ((alarm_index >= ALARM_CODE.SBC_FAIL) && (alarm_index < ALARM_CODE.PLC_FAIL))
                {
                    alarm.source = ALARM_SOURCE.SBC;
                    int sel_index = (int)alarm_index - (int)ALARM_CODE.SBC_FAIL;
                    if (sel_index == 6 || sel_index == 7 || sel_index == 10 || sel_index == 11 || sel_index == 12 || sel_index == 16 || // 시스템 에러코드에 따른 장비 운영 상세 내역 문서 반영 250915
                        sel_index == 18 || sel_index == 19 || sel_index == 20 || sel_index == 91 || sel_index == 92 || sel_index == 95 ||
                        (sel_index >= 123 && sel_index <= 128) || sel_index == 161 || sel_index == 165 || sel_index == 166 || sel_index == 184 ||
                        sel_index == 185 || sel_index == 186)
                    {
                        return;
                    }

                    if (DescriptionClass.SBC_ALARM_DESCRIPTION.TryGetValue((int)sel_index, out (string str, int policy) aunit))
                    {
                        //alarm.description = aunit.policy > 0 ? aunit.str + "(stop)" : aunit.str; //기존 policy가 1일때 (stop)을 추가하는 이유는 채널스탑임을 보여주려고 했으나 제거 250730
                        alarm.description = aunit.str;
                    }
                }
                else if ((alarm_index >= ALARM_CODE.PLC_FAIL) && (alarm_index < ALARM_CODE.UNKNOWN))
                {
                    int sel_index = (int)alarm_index - (int)ALARM_CODE.PLC_FAIL;
                    plc_alarms_state[sel_index] = ALARM_STATE.OCCUR;
                    alarm.source = ALARM_SOURCE.PLC;
                    if(GlobalClass.ERROR_PACK_PLC.TryGetValue(sel_index, out (string des, string trou) unit_plc))
                    {
                        alarm.description = unit_plc.des;
                        alarm.troubleshooting = unit_plc.trou;
                    }
                    else
                    {
                        alarm.description = "unknown alarm index: " + sel_index.ToString();
                    }
                    if (sel_index==GlobalClass.PLC_INTERLOCK_ALARM) process_interlock_check.Enqueue(true);
                }
                
                CurrentAlarms.Add(alarm);
                AlarmStateQueue.Enqueue(ALARM_STATE.OCCUR);
                AlarmSBCSendQueue.Enqueue(ALARM_STATE.OCCUR);
                Debug.WriteLine("ALARM"+ dt.ToString()+"  Occur:"+ AlarmStateQueue.Count.ToString());
            }
        }

        
        public void JasTechAlarmAdd(ALARM_CODE alarm_index, byte channel, DateTime dt) //channel None==0
        {//제이스텍 선행기 EMS용 로그에만 알람추가
            lock (current_alarm_lock)
            {
                ProcessStatus status = new ProcessStatus();
                AlarmPack alarm = new AlarmPack();
                alarm.occur_time = dt;
                alarm.bay = (byte)base.bay;
                alarm.floor = (byte)base.floor;
                alarm.channel = channel;
                alarm.index = (int)alarm_index;

                if (alarm_index < ALARM_CODE.SBC_FAIL)
                {
                    if (!status.old_sbc_check)
                    {
                        alarm.bay = (byte)old_bay;
                        alarm.floor = (byte)old_floor;
                        alarm.id = 0;
                        alarm.value = 0;
                        alarm.category = 0;
                    }
                    alarm.source = ALARM_SOURCE.PCS;
                    if (DescriptionClass.ALARM_CODE_DESCRIPTION.Length <= (int)alarm_index)
                    {
                        alarm.description = "unknown alarm : " + alarm_index.ToString() + "(" + ((int)alarm_index).ToString() + ")";
                    }
                    else alarm.description = DescriptionClass.ALARM_CODE_DESCRIPTION[(int)alarm_index];
                }

                CurrentAlarms.Add(alarm);
            }
        }

        public void ProcStart()
        {
            ChamberThread = new Thread(Func);
            ChamberThread.Start();
        }

        public void ProcDispose()
        {
            if (ChamberThread != null)
            {
                ChamberThread.Join(100);
            }
        }

        public BoxInfoClass Box
        {
            get
            {
                lock (boxlock) return box;
            }
            set
            {
                lock (boxlock) box = value;
            }
        }
        public PLCInfoClass Plc
        {
            get
            {
                lock (plclock) return plc;
            }
            set
            {
                lock (plclock) plc = value;
            }
        }

        public void CellSelect(bool[] sel)
        {
            Array.Copy(sel, cell_sel, sel.Length);
        }

        public bool[] GetCellSelect()
        {
            return cell_sel;
        }

        public void OperCommand(OPERATION_COMMAND oc)
        {
            OperationCommandQueue.Enqueue(oc);
        }

        public void PLCCommand(ControlCommandData ccd)
        {
            ControlCommandQueue.Enqueue(ccd);
        }


        public void UnitModeChange(UNIT_MODE um)
        {
            UnitModeChangeQueue.Enqueue(um);
        }


        private bool FanFaultCheck()
        {
            bool ret = true;
            for (int i = 0; i < box.mnt.fan_fault.Length; i++)
            {
                if (box.mnt.fan_fault[i] > 0)
                {
                    ret = false;
                    break;
                }
            }
            return ret;
        }

        private void Job_Init(int selFloor)
        {
            int floor = selFloor;
            switch (SettingInfoClass.SiteSelect)
            {
                case SITE_SELECT.FA3: //수정필요
                    if ((base.plc_connected == true) && (base.plc_client != null))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DriveCtrl, true);

                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayPowerCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl, true);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane1Ctrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane2Ctrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane3Ctrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorSideCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorCenterCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DamperCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_WaterCooling1Ctrl, true);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_WaterCooling2Ctrl, true);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_Buzzer, false);

                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ServoValveOn, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ServoValveOff, true);

                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, true);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
                    }
                    break;
            }
        }

        private void StateChangeReq(ref ProcessStatus status)
        {
            if ((!status.state_request) && (!status.state_change_in_progress))
            {
                status.state_request = true;
                LogClass.LogAdd($"{base.bay}, {base.floor} - {status.unit_mode} Process - State = <{status.current_state}>, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                if (base.sbc_connected)
                {
                    box_client.PublishSBC(base.bay,base.floor,(int)status.unit_mode, status.unit_mode_request, status.unit_mode_change_in_progress, (int)status.current_state, status.state_request, status.state_change_in_progress);
                }
                if (base.plc_connected)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.C_StateChangeInProgress, status.state_request); //확인필요
                }
            }
        }

        private bool StateChanging(ref ProcessStatus status)
        {
            if (status.state_request && (!status.state_change_in_progress))
            {
                status.state_change_in_progress = true;
                status.state_request = false;
                LogClass.LogAdd($"{base.bay}, {base.floor} - {status.unit_mode} Process - State Changing <{status.current_state}>, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                if (base.sbc_connected)
                {
                    box_client.PublishSBC(base.bay, base.floor, (int)status.unit_mode, status.unit_mode_request, status.unit_mode_change_in_progress, (int)status.current_state, status.state_request, status.state_change_in_progress);
                }
                if (base.plc_connected)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_StateChangeInProgress, status.state_change_in_progress); //확인필요
                }
                return true;
            }
            return false;
        }

        private void StateChanged(ref ProcessStatus status, CURRENT_STATE next_state)
        {
            if (status.state_change_in_progress)
            {
                status.current_state = next_state;
                status.state_change_in_progress = false;
                status.retry_cnt = 0;
                LogClass.LogAdd($"{base.bay}, {base.floor} - {status.unit_mode} Process - State = <{next_state}>, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                if (base.sbc_connected)
                {
                    box_client.PublishSBC(base.bay, base.floor, (int)status.unit_mode, status.unit_mode_request, status.unit_mode_change_in_progress, (int)status.current_state, status.state_request, status.state_change_in_progress);
                }
                if (base.plc_connected)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_StateCurrent, (int)status.current_state); //확인필요
                }
            }
        }

        public bool MESResponse(Object obj, MES_REQUEST_TYPE type)
        {
            bool pass = false;
            /*
            RequestBody holderbody = new RequestBody();
            holderbody.label = base.tray_id;  // abcdefg가 tray id 넣는 부분임
            holerReq.targets.Add(holderbody);

            StringBuilder Sendlogging = new StringBuilder();
            Sendlogging.AppendLine("target-label: " + holderbody.label);
            LogClass.MESLogAdd(holderApi, false, Sendlogging);
            Sendlogging = null;
            */
            RestResponse res = (RestResponse)obj;
            ALARM_CODE code = ALARM_CODE.NONE;
            string msg_type = string.Empty;
            int retry_cnt = 0;
            switch (type)
            {
                case MES_REQUEST_TYPE.HOLDER_AUTHORIZATION:
                    msg_type = "api/" + SettingInfoClass.MES_API_VERSION + "/product-information/holder-authorization";
                    code = ALARM_CODE.MES_HOLDERAUTHORIZED_NO_CELL;
                    retry_cnt = SettingInfoClass.MES_Holder_Retry_Limit;
                    break;
                case MES_REQUEST_TYPE.RECIPE_INFORMATION:
                    msg_type = "api/" + SettingInfoClass.MES_API_VERSION + "/product-information/recipe-information";
                    //code = ALARM_CODE.MES_RECIPE_SETTING_FAIL; // index matching fail, check the DescriptionClass.cs ALARM_CODE_DESCRIPTION array
                    code = ALARM_CODE.MES_RECIPE_INFORMATION_VALIDATION_FAIL;
                    retry_cnt = SettingInfoClass.MES_Recipe_Retry_Limit;
                    break;
                case MES_REQUEST_TYPE.TRACEABILITY:
                    msg_type = "api/" + SettingInfoClass.MES_API_VERSION + "/traceability-information/pris-cell-precharged-v2";
                    code = ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400;
                    retry_cnt = SettingInfoClass.MES_Trace_Retry_Limit;
                    break;
            }
            bool holder_validation = true;
            switch (res.StatusCode)
            {
                case HttpStatusCode.OK:
                    {
                        switch (type)
                        {
                            case MES_REQUEST_TYPE.HOLDER_AUTHORIZATION:
                                {
                                    HolderAuthorizationResponse responsebody = new HolderAuthorizationResponse();
                                    responsebody = JsonConvert.DeserializeObject<HolderAuthorizationResponse>(res.Content);

                                    for (int i = 0; i < responsebody.data.Count; i++)
                                    {
                                        base.tray_id = responsebody.data[i].target.label; // tray id
                                        if (responsebody.data[i].items != null)
                                        {
                                            for (int j = 0; j < responsebody.data[i].items.Count; j++) // items - cell
                                            {
                                                if ((responsebody.data[i].items[j].position >= 1) && (responsebody.data[i].items[j].position <= 72) && (responsebody.data[i].items[j].authorized))
                                                {
                                                    base.mes_info.CellID[j] = "nvlt.co/label/" + responsebody.data[i].items[j].target.label;
                                                    base.mes_info.SelCh += responsebody.data[i].items[j].position.ToString() + ",";
                                                    base.mes_info.UseCh[j] = true;
                                                    base.mes_info.RunCellCnt++;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            // error
                                            holder_validation = false;
                                        }
                                        // pass result
                                        if (i == 0) pass = responsebody.data[i].authorized;
                                        else pass &= responsebody.data[i].authorized;
                                    }
                                    JObject logging = JObject.FromObject(responsebody);
                                    LogClass.MESLogAdd(msg_type, true, logging.ToString());
                                    logging = null;
                                    responsebody = null;
                                    if (!holder_validation)
                                    {
                                        LogClass.LogAdd($"MES Holder-Authorized items missing", HISTORY_LEVEL.HIGH);
                                        pass = false;
                                        base.mes_info.State = MES_STATE.FAIL;
                                    }
                                    if (!pass)
                                    {
                                        base.mes_info.holderResultFail = true;
                                        QueueClass.ErrorMsgAdd(base.bay, base.floor, code, "FAIL-RESPONSE" + "|" + "No cells authorized - check the cell status" + "|" + DateTime.Now.ToString("HH:mm:ss:fff"));
                                        base.mes_info.State = MES_STATE.FAIL;
                                    }
                                    else base.mes_info.State = MES_STATE.OK;
                                }
                                break;
                            case MES_REQUEST_TYPE.RECIPE_INFORMATION:
                                {
                                    RecipeInformationResponse responsebody = new RecipeInformationResponse();
                                    responsebody = JsonConvert.DeserializeObject<RecipeInformationResponse>(res.Content);                                    
                                    int globalUnitConversionValue = ((SettingInfoClass.UnitRecipeGlobal == RECIPE_UNIT.V) ? 1000 : 1);
                                    int contactUnitConversionValue = ((SettingInfoClass.UnitRecipeContact == RECIPE_UNIT.V) ? 1000 : 1);
                                    int operationUnitConversionValue = ((SettingInfoClass.UnitRecipeOperation == RECIPE_UNIT.V) ? 1000 : 1);
                                    bool[] gspCheck = new bool[GlobalClass.MAX_GLOBAL_PROTECTION_LIST];
                                    bool rcp_validation_gsp = true; // default:true -> false &연산해서 하나라도 validation fail 시 fail 처리
                                    bool rcp_validation_osp = true; // default:true -> false &연산해서 하나라도 validation fail 시 fail 처리
                                    bool rcp_validation_sp = true; // default:true -> false &연산해서 하나라도 validation fail 시 fail 처리
                                    Array.Clear(gspCheck, 0, gspCheck.Length);
                                    RecipePackData rcpinfo = new RecipePackData();
                                    rcpinfo.recipe = new RecipeData[GlobalClass.MAX_RECIPE_STEP_CNT];
                                    rcpinfo.recipe_cnt = 0;
                                    rcpinfo.contact.data = new string[GlobalClass.MAX_CONTACT_LIST];
                                    rcpinfo.protection.data = new string[GlobalClass.MAX_PROTECTION_LIST];
                                    for (int j = 0; j < GlobalClass.MAX_RECIPE_STEP_CNT; j++)
                                    {
                                        rcpinfo.recipe[j].data = new string[GlobalClass.MAX_RECIPE_LIST];
                                    }
                                    for (int i = 0; i < responsebody.data.Count; i++)
                                    {
                                        base.mes_info.RecipeID = responsebody.data[i].id;
                                        if (responsebody.data[i].globalSetpoints != null)
                                        {
                                            for (int j = 0; j < responsebody.data[i].globalSetpoints.Count; j++)
                                            {
#if true // rcp recive 일단 제거
                                                if (!SettingInfoClass.MES_RecipeValidationSkip)
                                                {
                                                    string numericPart = new string(responsebody.data[i].globalSetpoints[j].id.Where(char.IsDigit).ToArray());
                                                    int gspnum = -1;
                                                    int.TryParse(numericPart, out gspnum);
                                                    if (gspnum > 0) gspnum -= 1;
                                                    if (j < GlobalClass.MAX_MES_CONTACT_LIST)// GSP01 ~ GSP8 Contact Check
                                                    {
                                                        int index = j;
                                                        //gspCheck[j] = true;

                                                        // contact 레시피 내려오는 순서
                                                        //GP1 Contact check Time
                                                        //GP2 Contact check Current upper limit
                                                        //GP3 Contact check Current lower limit
                                                        //GP4 Contact check Voltage upper limit
                                                        //GP5 Contact check Voltage lower limit
                                                        //GP6 Contact check delta voltage
                                                        //GP7 Contact check Current set point
                                                        //GP8 Contact check Start voltage

                                                        // contact 레시피 저장 순서 (index:name)
                                                        //0:ContactEnable; // dummy enable
                                                        //1:ContactTime; // dummy time
                                                        //2:ContactSetPoint;
                                                        //3:ContactCurrUpLimit;
                                                        //4:ContactCurrLowLimit;
                                                        //5:ContactStartVolt;
                                                        //6:ContactDeltaVolt;
                                                        //7:ContactVoltUpLimit;
                                                        //8:ContactVoltLowLimit;
                                                        if (index >= 0 && index <= GlobalClass.GlobalSetpointContactItem.Length)
                                                        {
                                                            // rcp.contact.data[0]:ContactEnable 은 위에 초기화 시 이미 1로 정의
                                                            switch (index)
                                                            {
                                                                case 0: // name : "Contact check Time" == rcp:ContactTime (index:1)
                                                                    rcpinfo.contact.data[1] = responsebody.data[i].globalSetpoints[j].value.ToString();
                                                                    break;
                                                                case 1: // name : "Contact check Current upper limit" == rcp:ContactCurrUpLimit (index:3)
                                                                    rcpinfo.contact.data[3] = (responsebody.data[i].globalSetpoints[j].value * contactUnitConversionValue).ToString();
                                                                    break;
                                                                case 2: // name : "Contact check Current lower limit" == rcp:ContactCurrLowLimit (index:4)
                                                                    rcpinfo.contact.data[4] = (responsebody.data[i].globalSetpoints[j].value * contactUnitConversionValue).ToString();
                                                                    break;
                                                                case 3: // name : "Contact check Voltage upper limit" == rcp:ContactVoltUpLimit (index:7)
                                                                    rcpinfo.contact.data[7] = (responsebody.data[i].globalSetpoints[j].value * contactUnitConversionValue).ToString();
                                                                    break;
                                                                case 4: // name : "Contact check Voltage lower limit" == rcp:ContactVoltLowLimit (index:8)
                                                                    rcpinfo.contact.data[8] = (responsebody.data[i].globalSetpoints[j].value * contactUnitConversionValue).ToString();
                                                                    break;
                                                                case 5: // name : "Contact check delta voltage" == rcp:ContactDeltaVolt (index:6)
                                                                    rcpinfo.contact.data[6] = (responsebody.data[i].globalSetpoints[j].value * contactUnitConversionValue).ToString();
                                                                    break;
                                                                case 6: // name : "Contact check Current set point" == rcp:ContactSetPoint (index:2)
                                                                    rcpinfo.contact.data[2] = (responsebody.data[i].globalSetpoints[j].value * contactUnitConversionValue).ToString();
                                                                    break;
                                                                case 7: // name : "Contact check Start voltage" == rcp:ContactStartVolt (index:5)
                                                                    rcpinfo.contact.data[5] = (responsebody.data[i].globalSetpoints[j].value * contactUnitConversionValue).ToString();
                                                                    break;
                                                            }
                                                            if (gspCheck.Length > gspnum) gspCheck[gspnum] = true;
                                                            //gspCheck[j] = true;
                                                        }
                                                    }
                                                    // 23.12.13 contact 부분 추가 필요
                                                    else if (j < GlobalClass.MAX_GLOBAL_PROTECTION_LIST) 
                                                    {
                                                        int index = j - GlobalClass.MAX_MES_CONTACT_LIST;
                                                        // 실제 global setpoint랑 같은지 검증 어떻게? name, value값이 min보다 크고 max보다 작은지
                                                        // name 체크도 일단 삭제 - missing case에는 name 구분은 없음 - 24.03.19
                                                        if (gspCheck.Length > gspnum) gspCheck[gspnum] = true;

                                                        // mV, mA, mAh 변환 - 제외 GSP 7,8,9 (index : 6,7,8)
                                                        if (index > 5 && index < 9)
                                                        {
                                                            rcpinfo.protection.data[index] = responsebody.data[i].globalSetpoints[index].value.ToString();
                                                        }
                                                        else
                                                        {
                                                            // 1,2,3,4,5,6 -> 1,3,5,2,4,6 순서로 넣기
                                                            if (index == 1) rcpinfo.protection.data[index + 1] = (responsebody.data[i].globalSetpoints[index].value * globalUnitConversionValue).ToString();
                                                            else if (index == 2) rcpinfo.protection.data[index + 2] = (responsebody.data[i].globalSetpoints[index].value * globalUnitConversionValue).ToString();
                                                            else if (index == 3) rcpinfo.protection.data[index - 2] = (responsebody.data[i].globalSetpoints[index].value * globalUnitConversionValue).ToString();
                                                            else if (index == 4) rcpinfo.protection.data[index - 1] = (responsebody.data[i].globalSetpoints[index].value * globalUnitConversionValue).ToString();
                                                            else
                                                            {
                                                                rcpinfo.protection.data[index] = (responsebody.data[i].globalSetpoints[index].value * globalUnitConversionValue).ToString();
                                                                if (index == 10) // emergency stop lower limit voltage - sp205
                                                                {
                                                                    for (int k = 0; k < responsebody.data[i].operations.Count; k++)
                                                                    {
                                                                        rcpinfo.recipe[k].data[(int)RecipeIndex.OP2_Value] = (responsebody.data[i].globalSetpoints[index].value * globalUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[k].data[(int)RecipeIndex.OP2_Enable] = "1";

                                                                        // test
                                                                        //rcp.recipe[k].data[(int)RecipeIndex.OP16_Value] = "10";
                                                                        //rcp.recipe[k].data[(int)RecipeIndex.OP16_Enable] = "1";
                                                                    }
                                                                }
                                                                else if (index == 11) // emergency stop upper limit voltage - sp204
                                                                {
                                                                    for (int k = 0; k < responsebody.data[i].operations.Count; k++)
                                                                    {
                                                                        rcpinfo.recipe[k].data[(int)RecipeIndex.OP1_Value] = (responsebody.data[i].globalSetpoints[j].value * globalUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[k].data[(int)RecipeIndex.OP1_Enable] = "1";
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
#endif
                                            }
                                        }
                                        else
                                        {
                                            rcp_validation_gsp = false;
                                            LogClass.LogAdd("MES Recipe-Information global setpoint validation fail(NULL)", HISTORY_LEVEL.HIGH);
                                        }

                                        for (int j = 0; j < responsebody.data[i].operations.Count; j++) // items - cell
                                        {
#if true // rcp recive 일단 제거
                                            int opnum = -1;
                                            if (!SettingInfoClass.MES_RecipeValidationSkip)
                                            {
                                                // validation case 1: 내려온 Id, name이 일치하는가? OP1~OP7까지 존재, OP1인경우 name은 Rest여 야함
                                                if (responsebody.data[i].operations[j].id.Contains("OP"))
                                                {
                                                    string numericPart = new string(responsebody.data[i].operations[j].id.Where(char.IsDigit).ToArray());
                                                    int.TryParse(numericPart, out opnum);
                                                    if (opnum > 0 && opnum < 8)
                                                    {
                                                        rcpinfo.recipe_cnt = 1;
                                                        //rcp.recipe[j].data = new string[GlobalClass.MAX_RECIPE_LIST];
                                                        //rcp.recipe[j].data[(int)RecipeIndex.NUM] = responsebody.data[i].operations[j].sequenceNumber.ToString();
                                                        switch (opnum)
                                                        {
                                                            case (int)MES_OPERATION_INDEX.REST: // rest - rest
                                                                                                //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "Rest";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "rest", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "1";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                            case (int)MES_OPERATION_INDEX.CC: // cc - cc charge
                                                                                              //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "CC Charge";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "cc", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "2";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                            case (int)MES_OPERATION_INDEX.CCCV: // cccv - cccv charge
                                                                                                //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "CCCV Charge";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "cccv", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "3";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                            case (int)MES_OPERATION_INDEX.DC: // dc - cc discharge
                                                                                              //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "CC Discharge";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "dc", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "4";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                            case (int)MES_OPERATION_INDEX.DCDV: // dcdv - cccv discharge
                                                                                                //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "CCCV Discharge";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "dcdv", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "5";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                            case (int)MES_OPERATION_INDEX.DV: // dv - cccv discharge
                                                                                              //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "CCCV Discharge";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "dv", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "5";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                            case (int)MES_OPERATION_INDEX.CV: // cv - cccv charge
                                                                                              //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "CCCV Charge";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "cv", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "3";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                            case (int)MES_OPERATION_INDEX.OCV: // ocv - ocv
                                                                                              //rcp.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "CCCV Charge";
                                                                if (string.Compare(responsebody.data[i].operations[j].name, "ocv", true) == 0)
                                                                    rcpinfo.recipe[j].data[(int)RecipeIndex.MODE_COMMAND] = "8";
                                                                else rcp_validation_osp = false;
                                                                break;
                                                        }

                                                        if (!rcp_validation_osp) LogClass.LogAdd($"MES Recipe-Information operation do not match(id:{responsebody.data[i].operations[j].id},name:{responsebody.data[i].operations[j].name})", HISTORY_LEVEL.HIGH);
                                                    }
                                                    else
                                                    {
                                                        rcp_validation_osp = false;
                                                        LogClass.LogAdd($"MES Recipe-Information operation do not match(id:{responsebody.data[i].operations[j].id},name:{responsebody.data[i].operations[j].name})", HISTORY_LEVEL.HIGH);
                                                    }
                                                    numericPart = null;
                                                }
                                                else
                                                {
                                                    rcp_validation_osp = false;
                                                    LogClass.LogAdd($"MES Recipe-Information operation do not match(id:{responsebody.data[i].operations[j].id},name:{responsebody.data[i].operations[j].name})", HISTORY_LEVEL.HIGH);
                                                }
                                            }
#endif
                                            bool timeCheck = false;
                                            for (int k = 0; k < responsebody.data[i].operations[j].setpoints.Count; k++)
                                            {
#if true // rcp recive 일단 제거
                                                if (!SettingInfoClass.MES_RecipeValidationSkip)
                                                {
                                                    // operation validation 추가 필요 23.12.13~ + global set point contact쪽 매칭해서 추가 필요
                                                    if (rcp_validation_osp)
                                                    {
                                                        if (responsebody.data[i].operations[j].setpoints[k].id.Contains("SP"))
                                                        {
                                                            int spnum = -1;
                                                            string numericPart = new string(responsebody.data[i].operations[j].setpoints[k].id.Where(char.IsDigit).ToArray());
                                                            // name 체크도 일단 삭제 - missing case에는 name 구분은 없음 - 24.03.19
                                                            if (int.TryParse(numericPart, out spnum) /*&& OperationSetpointMatch(opnum, spnum)*/)  // + op에 맞는 sp인지 검사 추가
                                                            {
                                                                // Upper Energy Limit Lower Energy Limit SP 누락, OP3 value(volt fluctuation), OP20 value(curr upper limit), OP21 value(current lower limit) 누락
                                                                // 24.03.10 레시피 확정나면 해당 모드에 SP가 전부 들어왔는지 체크하는 부분도 추가 필요
                                                                // 어떻게 ? 되게 애매함...
                                                                switch (spnum)  // 24.09.05 하한값 = value1, 상한값 = value2에 넣고 OP LIST 통합
                                                                {
                                                                    case 1: // set vacuum
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.SET_VACUUM] = GlobalFunctionClass.GetMV(responsebody.data[i].operations[j].setpoints[k].value).ToString();
                                                                        // test
                                                                        //rcp.recipe[j].data[(int)RecipeIndex.VACUUM] = "0";
                                                                        break;
                                                                    case 2: // set voltage
                                                                            // 작년 12월 Litmus는 V 단위로 내려옴, 협의된 문서상엔 mV임
                                                                            //rcp.recipe[j].data[(int)RecipeIndex.SET_VOLTAGE] = (responsebody.data[i].operations[j].setpoints[k].value * 1000).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.SET_VOLTAGE] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        break;
                                                                    case 3: // set current
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.SET_CURRENT] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        break;
                                                                    case 4: // cutoff voltage
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.STOP_VOLTAGE] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        break;
                                                                    case 5: // cutoff current 
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.STOP_CURRENT] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        break;
                                                                    case 6: // cutoff time
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.STOP_TIME] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        // test
                                                                        //rcp.recipe[j].data[(int)RecipeIndex.STOP_TIME] = "120";
                                                                        timeCheck = true;
                                                                        break;
                                                                    case 7: // air pressure protection lower limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP18_Value] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP18_Enable] = "1";
                                                                        break;
                                                                    case 8: // air pressure protection upper limit - cccv charge
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP19_Value] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP19_Enable] = "1";
                                                                        break;
                                                                    case 101: // voltage upper limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP1_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP1_Enable] = "1";
                                                                        break;
                                                                    case 102: // voltage lower limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP2_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP2_Enable] = "1";
                                                                        break;
                                                                    case 103: // Rest leakage current 
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP9_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP9_Enable] = "1";
                                                                        break;
                                                                    case 104: // voltage fluctuation
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP3_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP3_Enable] = "1";
                                                                        break;
                                                                    case 105: // voltage fluctuation Count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP3_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP3_Enable] = "1";
                                                                        break;
                                                                    case 106: // temperature rise
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP16_Value] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP16_Enable] = "1";
                                                                        break;
                                                                    case 107: // temperature rise trend - value1
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP17_Value1] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP17_Enable] = "1";
                                                                        break;
                                                                    case 108: // temperature rise trend - value2 : time(sec)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP17_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP17_Enable] = "1";
                                                                        break;
                                                                    case 201: // capacity upper limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP12_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP12_Enable] = "1";
                                                                        break;
                                                                    case 202: // capacity lower limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP13_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP13_Enable] = "1";
                                                                        break;
                                                                    case 203: // energy upper limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP14_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP14_Enable] = "1";
                                                                        break;
                                                                    case 204: // energy lower limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP15_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP15_Enable] = "1";
                                                                        break;
                                                                    case 205: // Continous Voltage drop -> Continous Voltage (pne문서 기준)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP6_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP6_Enable] = "1";
                                                                        break;
                                                                    case 206: // Continous Voltage rise -> Continous Voltage Count (pne문서 기준)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP7_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP7_Enable] = "1";
                                                                        break;
                                                                    case 207: // Charge to set voltage within specified time - Time
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Enable] = "1";
                                                                        break;
                                                                    case 208: // Charge to set voltage within specified time - Volt
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Enable] = "1";
                                                                        break;
                                                                    case 209: // Set voltage exceeded within specified time - Time
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Enable] = "1";
                                                                        break;
                                                                    case 210: // Set voltage exceeded within specified time - Volt
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Enable] = "1";
                                                                        break;
                                                                    case 211: // Voltage change rate with in a specified time Ltime
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Value1] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Enable] = "1";
                                                                        break;
                                                                    case 212: // Voltage change rate with in a specified time Utime
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Value2] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Enable] = "1";
                                                                        break;
                                                                    case 213: // Voltage change rate within a specified time - Volt
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Enable] = "1";
                                                                        break;
                                                                    case 214: // Current absolute tolerance
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP10_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP10_Enable] = "1";
                                                                        break;
                                                                    case 215: // Current absolute tolerance Count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP10_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP10_Enable] = "1";
                                                                        break;
                                                                    case 216: // Voltage absolute fluctation Lcapacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Enable] = "1";
                                                                        break;
                                                                    case 217:// Voltage absolute fluctation Ucapacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Enable] = "1";
                                                                        break;
                                                                    case 218:// Voltage absolute fluctation
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Enable] = "1";
                                                                        break;
                                                                    case 219:// Abnormal point fluctuation of CC / DC voltage Lcapacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 220:// Abnormal point fluctuation of CC / DC voltage Ucapcacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 221:// Abnormal point fluctuation of CC / DC voltage
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 222:// Abnormal point fluctuation of CC / DC voltage Count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 223:// Voltage absolute tolerance
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP4_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP4_Enable] = "1";
                                                                        break;
                                                                    case 224:// Voltage absolute tolerance Count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP4_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP4_Enable] = "1";
                                                                        break;
                                                                    case 225:// Current absolute fluctation Lcapacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Enable] = "1";
                                                                        break;
                                                                    case 226:// Current absolute fluctation Ucapacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Enable] = "1";
                                                                        break;
                                                                    case 227:// Current absolute fluctation
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Enable] = "1";
                                                                        break;
                                                                    case 228:// CV current abnormal point fluctuation Lcapacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
                                                                    case 229:// CV current abnormal point fluctuation Ucapacity
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
                                                                    case 230:// CV current abnormal point fluctuation
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
                                                                    case 231:// CV current abnormal point fluctuation Count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
                                                                    case 232:// Undercurrent
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP26_Value] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP26_Enable] = "1";
                                                                        break;
                                                                    case 233:// Current Upper Limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP20_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP20_Enable] = "1";
                                                                        break;
                                                                    case 234:// Current Lower Limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP21_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP21_Enable] = "1";
                                                                        break;
                                                                    case 235:// Realtime Capacity Upper Limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP27_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP27_Enable] = "1";
                                                                        break;
                                                                    case 236:// IDLE Voltage Upper limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP28_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP28_Enable] = "1";
                                                                        break;
                                                                    case 237:// IDLE Voltage Lower Limit
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP29_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP29_Enable] = "1";
                                                                        break;
                                                                    case 238:// IDLE Rest Leakage Current
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP30_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP30_Enable] = "1";
                                                                        break;
                                                                    case 239:// IDLE Voltage fluctuation
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP31_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP31_Enable] = "1";
                                                                        break;
                                                                    case 240:// IDLE Voltage fluctuation Count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP31_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP31_Enable] = "1";
                                                                        break;
                                                                    case 241:// IDLE temperature rise - value
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP32_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP32_Enable] = "1";
                                                                        break;
                                                                    case 242:// IDLE Temperature rise trend
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP33_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP33_Enable] = "1";
                                                                        break;
                                                                    case 243:// IDLE Temperature rise trend Time
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP33_Count] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP33_Enable] = "1";
                                                                        break;


#if false
                                                                    case 501: // continuous voltage drop - count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP6_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP6_Enable] = "1";
                                                                        break;
                                                                    case 502: // continuous voltage drop
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP6_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP6_Enable] = "1";
                                                                        break;
                                                                    case 503: // set voltage exceeded within specified time - value1 : time(sec)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Value1] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Enable] = "1";
                                                                        break;
                                                                    case 504: // set voltage exceeded within specified time
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP23_Enable] = "1";
                                                                        break;
                                                                    case 505: // voltage absolute fluctuation - value1 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Enable] = "1";
                                                                        break;
                                                                    case 506: // voltage absolute fluctuation - value2 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP5_Enable] = "1";
                                                                        break;
                                                                    
                                                                    case 508: // abnormal point fluctuation of CC/ DC voltage - value1 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 509: // abnormal point fluctuation of CC/ DC voltage - value2 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 510: // abnormal point fluctuation of CC/ DC voltage
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 511: // abnormal point fluctuation of CC/ DC voltage
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP24_Enable] = "1";
                                                                        break;
                                                                    case 512: // current absolute tolerance (delta current)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP10_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP10_Enable] = "1";
                                                                        break;
                                                                    case 513: // voltage change rate with in a specified time - value1 : time(sec)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Value1] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Enable] = "1";
                                                                        break;
                                                                    case 514: // voltage change rate with in a specified time - value2 : time(sec)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Value2] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Enable] = "1";
                                                                        break;
                                                                    case 515: // voltage change rate with in a specified time
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP8_Enable] = "1";
                                                                        break;
                                                                    case 601: // continuous voltage rise - count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP7_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP7_Enable] = "1";
                                                                        break;
                                                                    case 602: // continuous voltage rise
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP7_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP7_Enable] = "1";
                                                                        break;
                                                                    case 701: // charge to set voltage within specified time - value1 : time(sec)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Value1] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Enable] = "1";
                                                                        break;
                                                                    case 702: // charge to set voltage within specified time
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP22_Enable] = "1";
                                                                        break;
                                                                    case 801: // voltage absolute tolerance
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP4_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP4_Enable] = "1";
                                                                        break;
                                                                    case 802: // current absolute fluctation - value1 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Enable] = "1";
                                                                        break;
                                                                    case 803: // current absolute fluctation - value2 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Enable] = "1";
                                                                        break;
                                                                    case 804: // current absolute fluctation
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP11_Enable] = "1";
                                                                        break;
                                                                    case 805: // CV current abnormal point fluctuation - value1 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Value1] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
                                                                    case 806: // CV current abnormal point fluctuation - value2 : capacity(mAh)
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Value2] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
                                                                    case 807: // CV current abnormal point fluctuation
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Value] = (responsebody.data[i].operations[j].setpoints[k].value * operationUnitConversionValue).ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
                                                                    case 808: // CV current abnormal point fluctuation - count
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Count] = responsebody.data[i].operations[j].setpoints[k].value.ToString();
                                                                        rcpinfo.recipe[j].data[(int)RecipeIndex.OP25_Enable] = "1";
                                                                        break;
#endif
                                                                }
                                                            }
                                                            else
                                                            {
                                                                rcp_validation_sp = false;
                                                                LogClass.LogAdd($"MES Recipe-Information operation setpoint do not match(id:${responsebody.data[i].operations[j].setpoints[k].id},name:${responsebody.data[i].operations[j].setpoints[k].name})", HISTORY_LEVEL.HIGH);
                                                            }


                                                            numericPart = null;
                                                        }
                                                        else
                                                        {
                                                            rcp_validation_sp = false;
                                                            LogClass.LogAdd($"MES Recipe-Information operation setpoint do not match(id:${responsebody.data[i].operations[j].setpoints[k].id},name:${responsebody.data[i].operations[j].setpoints[k].name})", HISTORY_LEVEL.HIGH);
                                                        }
                                                    }
                                                }
#endif
                                            }

                                            if (!timeCheck)
                                            {
                                                rcp_validation_sp &= false;
                                                LogClass.LogAdd($"MES Recipe-Information operation setpoint missing(SP103)", HISTORY_LEVEL.HIGH);
                                            }
                                        }
                                    }

                                    if (!SettingInfoClass.MES_RecipeValidationSkip)
                                    {
                                        for (int i = 0; i < GlobalClass.MAX_GLOBAL_PROTECTION_LIST; i++)
                                        {
                                            if (!gspCheck[i])
                                            {
                                                rcp_validation_gsp &= false;
                                                LogClass.LogAdd($"MES Recipe-Information global setpoint missing(GSP{(i + 1)})", HISTORY_LEVEL.HIGH);
                                                break;
                                            }
                                        }
                                    }

                                    Box.recipe.rcpinfo = rcpinfo;
                                    JObject logging = JObject.FromObject(responsebody);
                                    LogClass.MESLogAdd(msg_type, true, logging.ToString());
                                    logging = null;
                                    responsebody = null;
                                    if (!rcp_validation_gsp || !rcp_validation_osp || !rcp_validation_sp || Box.recipe.rcpinfo.recipe_cnt == 0) // pass = false인 경우 - 4xx, 5xx 인 경우 - 위 쪽에서 이미 alarm 발생
                                    {
                                        base.mes_info.recipeResultFail = false;
                                        QueueClass.ErrorMsgAdd(base.bay, base.floor, code, "FAIL-VALIDATION" + "|" + "Recipe validation failed  - Check the configured recipe for this tray" + "|" + DateTime.Now.ToString("HH:mm:ss:fff"));
                                        base.mes_info.State = MES_STATE.FAIL;
                                    }
                                    else
                                    {
                                        pass = true;
                                        base.mes_info.State = MES_STATE.OK;
                                        base.mes_info.recipeResultFail = true;
                                    }
                                }
                                break;
                        }
                    }
                    break;

                case HttpStatusCode.NoContent:
                    LogClass.MESLogAdd(msg_type, true, res.StatusCode.ToString());
                    base.mes_info.State = MES_STATE.OK;
                    break;
                case HttpStatusCode.BadRequest:
                case HttpStatusCode.MethodNotAllowed:
                case HttpStatusCode.NotFound:
                    {
                        ErrorResponseBody responsebody = new ErrorResponseBody();
                        responsebody = JsonConvert.DeserializeObject<ErrorResponseBody>(res.Content);

                        JObject logging = JObject.FromObject(responsebody);
                        LogClass.MESLogAdd(msg_type, true, logging.ToString());
                        if (responsebody.errors != null)
                        {
                            if (responsebody.errors.Count > 0)
                            {
                                int err_index = (responsebody.errors.Count - 1);
                                QueueClass.ErrorMsgAdd(base.bay, base.floor, code, responsebody.errors[err_index].code + "|" + responsebody.errors[err_index].message + "|" + DateTime.Now.ToString("HH:mm:ss:fff"));
                            }
                        }
                        logging = null;
                        responsebody = null;
                        base.mes_info.State = MES_STATE.ALARM400;
                    }
                    break;
                case HttpStatusCode.InternalServerError:
                    {
                        ErrorResponseBody responsebody = new ErrorResponseBody();
                        responsebody = JsonConvert.DeserializeObject<ErrorResponseBody>(res.Content);

                        JObject logging = JObject.FromObject(responsebody);
                        LogClass.MESLogAdd(msg_type, true, logging.ToString());
                        logging = null;
                        /*
                        base.mes_info.RetryCount++;
                        if (base.mes_info.RetryCount > retry_cnt)
                        {
                            if (responsebody.errors.Count > 0)
                            {
                                int err_index = (responsebody.errors.Count - 1);
                                QueueClass.ErrorMsgAdd(base.bay, base.floor, code, responsebody.errors[err_index].code + "|" + responsebody.errors[err_index].message + "|" + DateTime.Now.ToString("HH:mm:ss:fff"));
                                base.mes_info.State = MES_STATE.FAIL;
                            }
                        }
                        */
                        base.mes_info.State = MES_STATE.ALARM500;
                        responsebody = null;
                    }
                    break;
            }

            return pass;
        }

        #region FA3_Process

        private Stopwatch swPlcProcessCheck = new Stopwatch();
        private Stopwatch swTrayProcessCheck = new Stopwatch();
        private Stopwatch swBlockageCheck = new Stopwatch();
        private Stopwatch swSeqDelay = new Stopwatch();
        private Stopwatch swStateDelay = new Stopwatch();

        private MAINT_STATE maint_state = MAINT_STATE.NONE;
        private PRODUCT_STATE product_state = PRODUCT_STATE.NONE;
        private MAINT_CALI_STATE maint_cali_state = MAINT_CALI_STATE.NONE;
        private bool maint_cali_manual= false;
        private bool maint_cali_run_screen = false;

        private StressTestSetData StressTestAlignData = new StressTestSetData();
        private StressTestSetData StressTestCalData = new StressTestSetData();
        private StressTestSetData StressTestLiftData = new StressTestSetData();
        private StressTestSetData StressTestShutterData = new StressTestSetData();
        private StressTestSetData StressTestDamperData = new StressTestSetData();
        public void SetStressTestAlignData(StressTestSetData data)
        {
            StressTestAlignData = data;
        }
        public void SetStressTestCalData(StressTestSetData data)
        {
            StressTestCalData = data;
        }
        public void SetStressTestLiftData(StressTestSetData data)
        {
            StressTestLiftData = data;
        }
        public void SetStressTestShutterData(StressTestSetData data)
        {
            StressTestShutterData = data;
        }
        public void SetStressTestDamperData(StressTestSetData data)
        {
            StressTestDamperData = data;
        }
        private StressTestData StressData = new StressTestData();
        public StressTestData GetStressTestData()
        {
            return StressData;
        }

        public bool MaintCaliRunScreen
        {
            get
            { return maint_cali_run_screen; }
            set
            { maint_cali_run_screen = value; }
        }

        public bool MaintCaliManual
        {
            get
            { return maint_cali_manual; }
            set
            { maint_cali_manual = value; }
        }

        private bool CalibrationStart()
        {
            string ch = "1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52,53,54,55,56,57,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72";

            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                box.cal_after_ret[i].success = (byte)EnumClass.CALI_CHANNEL_STATE.NONE;    // before data는 건드리면 안된다 하심 2024.06.03
                cell_sel[i] = true;
            }
            string result_str = base.sbc_client.calibrationControl(4, ch, Program.calSetting.chargeIndex, base.cell_id, 0, 10, false);
            if (result_str.CompareTo("SUCCESS") == 0)
                return true;
            return false;
        }

        private void JigReset(ref ProcessStatus status)
        {
            if (StateChanging(ref status))
            {
                switch(status.unit_mode)
                {

                    case UNIT_MODE.PRODUCT:
                        if ((status.current_state == CURRENT_STATE.STOPPING) && (status.current_state == CURRENT_STATE.CLEARING))
                        {
                            //if (sbc_client != null)
                            
                                //sbc_client.Stop();
                        }
                        if (!use_idle_run) status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                        else status.op_seq_check = OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE;
                        swPlcProcessCheck.Restart();
                        break;

                    case UNIT_MODE.MAINT:
                        if ((status.current_state == CURRENT_STATE.STOPPING) && (status.current_state == CURRENT_STATE.CLEARING))
                        {
                            //if (sbc_client != null)
                                //sbc_client.Stop();
                        }
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE;
                        break;
                }
            }

            switch (status.op_seq_check)
            {
                case OPERATION_SEQUENCE_CHECK.NONE:
                    if (!use_idle_run)
                    {
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                        swPlcProcessCheck.Restart();
                        status.retry_cnt = 0;
                        status.mes_uuid_not_refresh = false;
                    }
                    else status.op_seq_check = OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE;
                    break;
                case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                    switch (base.mes_info.State)
                    {
                        case MES_STATE.NONE:
                            base.mes_info.State = MES_STATE.REQUEST;
                            base.mes_info.SelCh = string.Empty;
                            base.mes_info.holderResultFail = false;
                            base.mes_info.RunCellCnt = 0;
                            Array.Clear(base.mes_info.CellID, 0, GlobalClass.MAX_CHANNEL);
                            Array.Clear(base.mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
                            //++base.mes_info.Traceability_Attemp;
                            base.MESResponseQueue.Clear();
                            QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.TRACEABILITY);
                            base.mes_info.State = MES_STATE.RESPONSE;
                            break;
                        case MES_STATE.RESPONSE:
                            if (base.MESResponseQueue.Count > 0)
                            {
                                if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.TRACEABILITY))
                                {
                                    base.mes_info.recipeResultFail = false;
                                    MESReqSeq = MES_REQUEST_SEQ.COMPLETE;
                                    swSeqDelay.Restart();
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE;
                                }
                            }
                            break;
                        case MES_STATE.ALARM400:
                            base.mes_info.Traceability_Attemp = 0;
                            AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400, 0, DateTime.Now);
                            mes_info.State = MES_STATE.WAIT;
                            break;
                        case MES_STATE.ALARM500:
                            if (status.retry_cnt >= SettingInfoClass.MES_Trace_Retry_Limit)
                            {
                                base.mes_info.Traceability_Attemp = 0;
                                AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500, 0, DateTime.Now);
                                mes_info.State = MES_STATE.WAIT;
                            }
                            else
                            {
                                mes_info.State = MES_STATE.RETRY;
                                status.mes_uuid_not_refresh = true;
                            }
                            break;
                        case MES_STATE.WAIT:
                            bool no_alarm_clear = false;
                            foreach (AlarmPack ap in CurrentAlarms)
                            {
                                if ((ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400) ||
                                    (ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500)) no_alarm_clear = true;
                            }
                            if (!no_alarm_clear)
                            {
                                status.mes_uuid_not_refresh = false;
                                status.retry_cnt = 0;
                                mes_info.State = MES_STATE.RETRY;
                            }
                            break;
                        case MES_STATE.RETRY:
                            base.mes_info.State = MES_STATE.NONE;
                            status.retry_cnt++;
                            break;
                        case MES_STATE.FAIL:
                            AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_TIMEOUT, 0, DateTime.Now);
                            swPlcProcessCheck.Stop();
                            status.retry_cnt++;
                            status.mes_test = false;
                            break;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE:
                    sbc_client.ServoValveWrite("0");
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_OPEN;
                    break;
                case OPERATION_SEQUENCE_CHECK.VENT_OPEN:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_OPEN);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_OPEN_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.VENT_OPEN_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)|| status.retry_cnt>0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_OPEN_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_SMC_CHECK;
                            swPlcProcessCheck.Restart();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VENT_CONTROL_ERROR, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;
                case OPERATION_SEQUENCE_CHECK.Vacuum_SMC_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)|| status.retry_cnt > 0)
                    {
                        if ((plc.PLC_Feedback_Data.VacuumLane1> (-0.5)) && (plc.PLC_Feedback_Data.VacuumLane2> (-0.5)) && (plc.PLC_Feedback_Data.VacuumLane3 > (-0.5)))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_DOWN;
                            swPlcProcessCheck.Restart();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VACUUM_SMC_CHECK_ERROR, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.TRAY_DOWN:
                    if (swPlcProcessCheck.ElapsedMilliseconds >= 1000)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MoveSpeed, plc.PLC_Setting_Value.MoveSpeed); //확인필요
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 1);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_Position_1, 0f); //확인필요
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);

                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_DOWN_CHECK;
                        swPlcProcessCheck.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.TRAY_DOWN_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.TrayDownTimeOut) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_DOWN_CHECK))
                        {
                            if (plc.PLC_Motor_Drive_Read_Bit.Fault && (status.retry_cnt==0))
                            {
                                status.retry_cnt++;
                                AlarmAdd(ALARM_CODE.PLC_DRIVER_FAULT, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                            }
                            else status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_MOVE_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;
                case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)|| status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE_CHECK) && FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.DETECT_WRONG_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE;
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.VENT_CLOSE:
                    if (swSeqDelay.ElapsedMilliseconds >= SettingInfoClass.SeqDelay)
                    {
                        FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE);
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK;
                        swPlcProcessCheck.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)|| status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_POWER_OFF;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VENT_CONTROL_ERROR, 0, DateTime.Now);
                        swSeqDelay.Stop();
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_POWER_OFF:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_POWER_OFF);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_BW);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_BW_CHECK))
                        {
                            swPlcProcessCheck.Stop();
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;
                case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK:
                    if((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)|| status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)|| status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK))
                        {
                            swPlcProcessCheck.Stop();
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.DONE;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;


                case OPERATION_SEQUENCE_CHECK.DONE:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.HV_POWER_OFF);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                    switch (status.current_state)
                    {
                        case CURRENT_STATE.COMPLETING:
                            StateChanged(ref status, CURRENT_STATE.COMPLETE);
                            break;
                        case CURRENT_STATE.STOPPING:
                            Job_Init(base.floor);
                            StateChanged(ref status, CURRENT_STATE.STOPPED);
                            break;
                        case CURRENT_STATE.CLEARING:
                            Job_Init(base.floor);
                            StateChanged(ref status, CURRENT_STATE.RESETTING);
                            break;
                            
                    }
                    break;
            }
        }

        private void JigReset_New(ref ProcessStatus status)
        {
            if (StateChanging(ref status))
            {
                switch (status.unit_mode)
                {

                    case UNIT_MODE.PRODUCT:
                        if ((status.current_state == CURRENT_STATE.STOPPING) && (status.current_state == CURRENT_STATE.CLEARING))
                        {
                            //if (sbc_client != null)
                            //    sbc_client.Stop();
                        }
                        if (!use_idle_run) status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                        break;

                    case UNIT_MODE.MAINT:
                        if ((status.current_state == CURRENT_STATE.STOPPING) && (status.current_state == CURRENT_STATE.CLEARING))
                        {
                            //if (sbc_client != null)
                            //    sbc_client.Stop();
                        }
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                        break;
                }
            }

            switch (status.op_seq_check)
            {
                case OPERATION_SEQUENCE_CHECK.NONE:
                    swPlcProcessCheck.Restart();
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE;
                    status.jigreset_check = false;
                    break;

                case OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE:
                    sbc_client.ServoValveWrite("0");

                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_OPEN;
                    break;

                case OPERATION_SEQUENCE_CHECK.VENT_OPEN:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_OPEN);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_OPEN_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.VENT_OPEN_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_OPEN_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_SMC_CHECK;
                            swPlcProcessCheck.Restart();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VENT_CONTROL_ERROR, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.Vacuum_SMC_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if ((plc.PLC_Feedback_Data.VacuumLane1 > (-0.5)) && (plc.PLC_Feedback_Data.VacuumLane2 > (-0.5)) && (plc.PLC_Feedback_Data.VacuumLane3 > (-0.5)))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_DOWN;
                            swPlcProcessCheck.Restart();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VACUUM_SMC_CHECK_ERROR, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.TRAY_DOWN:
                    if (swPlcProcessCheck.ElapsedMilliseconds >= 1000)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MoveSpeed, plc.PLC_Setting_Value.MoveSpeed);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 1);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_Position_1, 0f);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);

                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_DOWN_CHECK;
                        swPlcProcessCheck.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.TRAY_DOWN_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.TrayDownTimeOut) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_DOWN_CHECK))
                        {
                            if (plc.PLC_Motor_Drive_Read_Bit.Fault && (status.retry_cnt == 0))
                            {
                                status.retry_cnt++;
                                AlarmAdd(ALARM_CODE.PLC_DRIVER_FAULT, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                            }
                            else status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_MOVE_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;
                case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE_CHECK) && FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.DETECT_WRONG_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE;
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.VENT_CLOSE:
                    if (swSeqDelay.ElapsedMilliseconds >= SettingInfoClass.SeqDelay)
                    {
                        FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE);
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK;
                        swPlcProcessCheck.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_POWER_OFF;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_VENT_CONTROL_ERROR, 0, DateTime.Now);
                        swSeqDelay.Stop();
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_POWER_OFF:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_POWER_OFF);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_BW);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_BW_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_BW_CHECK))
                        {
                            swPlcProcessCheck.Stop();
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;
                case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK))
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK;
                    swPlcProcessCheck.Restart();
                    break;

                case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK:
                    if ((swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout) || status.retry_cnt > 0)
                    {
                        if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK))
                        {
                            swPlcProcessCheck.Stop();
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.DONE;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                        swPlcProcessCheck.Stop();
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.retry_cnt++;
                    }
                    break;


                case OPERATION_SEQUENCE_CHECK.DONE:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.HV_POWER_OFF);
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                    status.jigreset_check = true;
                    Job_Init(base.floor);
                    break;
            }
        }

        private void FA3_ProductionProc(ref ProcessStatus status)
        {
            //유지관리 키가 원격
            switch (status.cmd)
            {
                case OPERATION_COMMAND.START:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production  Process - (Start), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    break;

                case OPERATION_COMMAND.HOLD:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Hold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);

                    break;

                case OPERATION_COMMAND.UNHOLD:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (UnHold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                   
                    switch(status.current_state)
                    {
                        case CURRENT_STATE.HELD:
                            StateChangeReq(ref status);
                            StateChanging(ref status);
                            StateChanged(ref status, CURRENT_STATE.UNHOLDING);
                            break;
                        case CURRENT_STATE.SUSPENDED:
                            StateChangeReq(ref status);
                            StateChanging(ref status);
                            StateChanged(ref status, CURRENT_STATE.UNSUSPENDING);
                            break;
                        default:
                            AlarmAdd(ALARM_CODE.CANNOT_OPERATE_ERROR, 0, DateTime.Now);
                            break;
                    }
                    break;

                case OPERATION_COMMAND.STOP:
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.STOPPING); 
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Stop), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    break;

                case OPERATION_COMMAND.RESET:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Clear), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);

                    //챔버가 비워져있을경우
                    if (plc.PLC_Input.pre.TrayDetectIn && plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.ForkDetect && plc.PLC_Input.pre.ShutterDown)
                    {
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.CLEARING);
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.PLC_TRAY_NOT_EMPTY, 0, DateTime.Now);
                    }
                    break;
            }

            //생산 대기중 Door Close일 경우 생산 트레이 요청
            //Tray ID "N"가 컨베이어의 로딩 위치에 도착하고 Tray ID가 읽힙니다.
            //FMS가 Tray ID 정보를 받아들이고 Chamber X FBS(특정 챔버)를 선택하고, Chamber X를 잠그고 FCS에 챔버 ID(X) 및 Tray ID 정보를 제공하여 요청을 보냅니다.
            //FCS가 정보를 챔버에 전송하고 PLC가 챔버 X 문을 엽니다.
            //FMS가 스택 크레인에게 트레이를 집고 챔버 X에 넣도록 작업을 생성합니다.
            //챔버 X가 트레이를 받고 스택 크레인이 로딩 작업을 완료하고 / traceability - information / movement - product - infed 호출을 FMS에서 호출합니다.
            //PLC가 문을 닫습니다.
            //FCS가 Chamber X 트레이 ID N에 대한 / product - information / holder - authorization를 호출합니다.
            //       FCS가 / product - information / recipe - information을 호출합니다.
            //FCS가 레시피를 유효성 검사합니다.
            //FCS가 프로세스를 시작할 명령을 SBC - PLC로 전송합니다.
            //프로세스 플로우가 시작됩니다.
            //SBC가 텔레메트리 데이터를 MES에 전송합니다(MQTT, OPCUA).
            //프로세스 플로우가 종료됩니다.
            //FCS가 / traceability - information / pris - cell - processed - v2를 호출합니다.
            //FCS가 FMS에게 트레이를 픽업하도록 요청합니다.
            //FMS가 스택 크레인에게 트레이를 픽업하도록 작업을 생성합니다.
            //스택 크레인이 접근하고 챔버 X가 문을 엽니다.
            //스택 크레인이 트레이를 제거합니다.
            //FCS가 / traceability - information / movement - product - oufed를 호출합니다.
            //PLC가 챔버가 비어 있는 상태를 받아들이고 문을 닫습니다.
            //스택 크레인이 컨베이어의 언로드 위치에 트레이를 놓습니다.
            //챔버 "정지됨" 문 닫힘 "대기 중" 상태를 FMS에 보냅니다 "생산 - 대기 중"
            //수동 또는 유지보수 중지에서, 유닛은 수동으로 생산으로 설정할 수 있습니다.
            //참고: 예를 들어, 4개의 다른 정지 버튼이 있습니다(1개의 FCS, 1개의 HMI, 1개의 챔버, 1개의 전원 장치).이러한 4개의 버튼이 PackML에서 다르게 작동합니까 ?



            //• 케이스 시나리오(실행 → 보류): 실행 중에 비상 정지 버튼을 누름 → 기계가 멈추고(트레이가 내려감 -수정 예정 ?) 보류 및 유지 상태로 전환됨.다시 기계를 켜고 유지 해제 명령을 눌러 실행 상태로 돌아갑니다. 참고: 보류 상태에서 재설정을 시도하면 재설정할 수 없습니다.
            //• 케이스 시나리오(실행 → 중단):
            switch (status.current_state)
            {
                case CURRENT_STATE.UNDEFINED:
                    break;

                case CURRENT_STATE.STOPPED:
                    //다음 조건 중 하나가 충족되는 경우
                    //• FCS 초기 상태
                    //• 프로세스가 중지됨
                    //• 휴식 상태에서 알람이 발생함

                    //resetting 상태로 전환
                    //• 시설을 초기화할 때
                    process_state = SEQ_STATE.Stopped;
                    StateChangeReq(ref status);
                    if (plc.PLC_Motor_Drive_Read_Bit.Ready && (plc.PLC_Alarm.AlarmCount == 0))
                    {
                        StateChanging(ref status);
                        if (plc.PLC_Input.pre.ServoTrayZaxisHome && !plc.PLC_Input.pre.TrayDetectIn && !plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.TrayAlignCylBwd_Center1 && plc.PLC_Input.pre.TrayAlignCylBwd_Center2 && plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && plc.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        {
                            if (!use_idle_run)
                            {
                                base.mes_info.State = MES_STATE.NONE;
                                base.mes_info.RetryCount = 0;
                                MESReqSeq = MES_REQUEST_SEQ.HOLDER_AUTHRIZED;
                            }
                            StateChanged(ref status, CURRENT_STATE.RESETTING);
                        }
                    }
                    break;

                case CURRENT_STATE.RESETTING:
                    //챔버가 비어 있음
                    //챔버가 "정지" 상태이며 셔터가 닫혀 있음
                    //FCS가 FMS에 상태 "생산 - 대기 중"을 보냅니다.
                    //트레이 ID N이 컨베이어의 로딩 위치에 도착하고 트레이 ID가 읽힙니다.
                    //FMS가 트레이 ID 정보를 받아들이고 챔버 FBS(특정 챔버)를 선택하고 챔버 ID(X)와 함께 트레이 ID N 정보를 제공하여 FCS에 요청을 보냅니다.
                    //FCS가 해당 정보를 챔버로 전송하고 PLC가 챔버 X 셔터를 엽니다.
                    //FMS가 스택 크레인에게 트레이를 집고 챔버 X에 넣도록 작업을 생성합니다.
                    //챔버 X가 트레이를 받고 스택 크레인이 로딩 작업을 완료하면, FCS가 / traceability - information / movement - product - infed를 호출합니다.
                    //트레이를 받은 후 셔터를 닫습니다.
                    //FCS가 챔버 X 트레이 ID N에 대한 / product - information / holder - authorization를 호출합니다.
                    //FCS가 / product - information / recipe - information을 호출합니다.
                    //FCS가 레시피를 유효성 검사합니다.
                    //생산에 관한 모든 정보가 내부적으로 설정됩니다(FCS).

                    //• 센서(위치 스위치)가 챔버에 트레이가 있는 것을 감지합니다.
                    //• FMS가 트레이 ID N을 수신했습니다.
                    //
                    //IDLE 상태로 진입(모든 정보가 정상입니다)
                    //• FCS 소유자 승인 응답 확인
                    //• FCS 레시피 정보 응답이 정상이며 FCS가 유효한 레시피를 수신합니다.
                    //• FCS가 현재 레시피로 레시피를 설정합니다.
                    //
                    //Stopping 상태로 진입
                    //• FCS 소유자에게 승인이 없습니다.
                    //• 오류가 발생하면 정지 상태로 돌아갑니다.

                    StateChangeReq(ref status);

                    if ((plc.PLC_Alarm.AlarmCount == 0))
                    {
                        if (!plc.PLC_Input.pre.TrayDetectIn && !plc.PLC_Input.pre.TrayDetectOut  && plc.PLC_Input.pre.ForkDetect && plc.PLC_Input.pre.ShutterDown)
                        {
                            if (!use_idle_run)
                            {
                                //Tray in
                                if (StateChanging(ref status))
                                {
                                    process_state = SEQ_STATE.TrayIn;
                                    QueueClass.FMSRequestAdd(this, FMS_REQUEST_TYPE.Eqp_status);
                                }

                                switch (MESReqSeq)
                                {
                                    case MES_REQUEST_SEQ.HOLDER_AUTHRIZED:
                                        #region 홀더인증
                                        //request
                                        switch (base.mes_info.State)
                                        {
                                            case MES_STATE.NONE:
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Start, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                base.mes_info.State = MES_STATE.REQUEST;
                                                base.mes_info.SelCh = string.Empty;
                                                base.mes_info.holderResultFail = false;
                                                base.mes_info.RunCellCnt = 0;
                                                Array.Clear(base.mes_info.CellID, 0, GlobalClass.MAX_CHANNEL);
                                                Array.Clear(base.mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
                                                //++base.mes_info.Holder_Attemp;
                                                base.MESResponseQueue.Clear();
                                                QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.HOLDER_AUTHORIZATION);
                                                base.mes_info.State = MES_STATE.RESPONSE;
                                                break;
                                            case MES_STATE.RESPONSE:
                                                //response
                                                if (base.MESResponseQueue.Count > 0)
                                                {
                                                    if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.HOLDER_AUTHORIZATION))
                                                    {
                                                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                        //홀더 인증 완료 
                                                        //Recipe 요청
                                                        base.mes_info.recipeResultFail = false;
                                                        MESReqSeq = MES_REQUEST_SEQ.RECIPE_INFORMATION;
                                                    }
                                                }
                                                break;
                                            case MES_STATE.ALARM400:
                                                base.mes_info.Holder_Attemp = 0;
                                                AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_400, 0, DateTime.Now);
                                                mes_info.State = MES_STATE.WAIT;
                                                break;
                                            case MES_STATE.ALARM500:
                                                if (status.retry_cnt >= SettingInfoClass.MES_Holder_Retry_Limit)
                                                {
                                                    base.mes_info.Holder_Attemp = 0;
                                                    AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_500, 0, DateTime.Now);
                                                    mes_info.State = MES_STATE.WAIT;
                                                }
                                                else
                                                {
                                                    mes_info.State = MES_STATE.RETRY;
                                                    status.mes_uuid_not_refresh = true;
                                                }
                                                break;
                                            case MES_STATE.WAIT:
                                                bool no_alarm_clear = false;
                                                foreach (AlarmPack ap in CurrentAlarms)
                                                {
                                                    if ((ap.index == (int)ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_400) ||
                                                        (ap.index == (int)ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_500)) no_alarm_clear = true;
                                                }
                                                if (!no_alarm_clear)
                                                {
                                                    status.mes_uuid_not_refresh = false;
                                                    status.retry_cnt = 0;
                                                    mes_info.State = MES_STATE.RETRY;
                                                }
                                                break;
                                            case MES_STATE.RETRY:
                                                base.mes_info.State = MES_STATE.NONE;
                                                status.retry_cnt++;
                                                break;
                                            case MES_STATE.FAIL:
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Fail!, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                //홀더 인증 실패
                                                AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_NO_CELL, 0, DateTime.Now);
                                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                                break;
                                        }
                                        #endregion
                                        break;
                                    case MES_REQUEST_SEQ.RECIPE_INFORMATION:
                                        #region 레시피
                                        switch (base.mes_info.State)
                                        {
                                            case MES_STATE.NONE:
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Start, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                RecipeReset();
                                                base.mes_info.RetryCount = 0;
                                                base.mes_info.State = MES_STATE.REQUEST;
                                                //++base.mes_info.Recipe_Attemp;
                                                base.MESResponseQueue.Clear();
                                                QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.RECIPE_INFORMATION);
                                                base.mes_info.State = MES_STATE.RESPONSE;
                                                break;
                                            case MES_STATE.RESPONSE:
                                                //response
                                                if (base.MESResponseQueue.Count > 0)
                                                {
                                                    if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.RECIPE_INFORMATION))
                                                    {
                                                        //레시피 적용 완료 
                                                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                        base.mes_info.recipeResultFail = false;
                                                        MESReqSeq = MES_REQUEST_SEQ.COMPLETE;
                                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK;
                                                        StateChanged(ref status, CURRENT_STATE.IDLE);
                                                    }
                                                }
                                                break;
                                            case MES_STATE.ALARM400: // 24.09.10 레시피 인포메이션 4xx Error : 홀더인증부터 다시, 5xx는 RI Retry 후 Reset 시 홀더인증부터 다시 - yth
                                                base.mes_info.Recipe_Attemp = 0;
                                                AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_400, 0, DateTime.Now);
                                                mes_info.State = MES_STATE.WAIT;
                                                break;
                                            case MES_STATE.ALARM500:
                                                if (status.retry_cnt >= SettingInfoClass.MES_Recipe_Retry_Limit)
                                                {
                                                    base.mes_info.Recipe_Attemp = 0;
                                                    AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_500, 0, DateTime.Now);
                                                    mes_info.State = MES_STATE.WAIT;
                                                }
                                                else
                                                {
                                                    status.mes_uuid_not_refresh = true;
                                                    mes_info.State = MES_STATE.RETRY;
                                                }
                                                break;
                                            case MES_STATE.WAIT:
                                                {
                                                    bool no_alarm_clear = false;
                                                    foreach (AlarmPack ap in CurrentAlarms)
                                                    {
                                                        if ((ap.index == (int)ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_400) ||
                                                            (ap.index == (int)ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_500)) no_alarm_clear = true;
                                                    }
                                                    if (!no_alarm_clear)
                                                    {
                                                        status.mes_uuid_not_refresh = false;
                                                        status.retry_cnt = 0;
                                                        mes_info.State = MES_STATE.NONE;
                                                        MESReqSeq = MES_REQUEST_SEQ.HOLDER_AUTHRIZED;
                                                    }
                                                }
                                                break;
                                            case MES_STATE.RETRY:
                                                base.mes_info.State = MES_STATE.NONE;
                                                status.retry_cnt++;
                                                break;
                                            case MES_STATE.FAIL:
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                //레시피 실패
                                                AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_VALIDATION_FAIL, 0, DateTime.Now);
                                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                                break;
                                        }
                                        #endregion
                                        break;
                                }
                            }
                            else
                            {
                                if (StateChanging(ref status))
                                {
                                    process_state = SEQ_STATE.TrayIn;
                                }
                                StateChanged(ref status, CURRENT_STATE.IDLE);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK;
                            }
                        }
                    }
                    else
                    {
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        AlarmAdd(ALARM_CODE.PLC_ALARM_CHECK_OCCUR, 0, DateTime.Now);
                    }


                    break;

                case CURRENT_STATE.IDLE:

                    //시작 준비 완료
                    //FCS가 SBC 및 PLC에 프로세스를 시작하기 위한 명령을 전송합니다.
                    //PLC가 셀을 연결하기 위한 명령을 전송합니다.
                    //SBC가 프로세스 레시피를 수신합니다.


                    //시작 상태로 진입
                    //프로세스 명령을 전송한 후 FCS가 시작 상태로 전환합니다.
                    //정지 상태로 진입
                    //오류가 발생하고 프로세스를 시작할 수 없는 경우 정지 상태로 전환합니다.


                    switch (status.op_seq_check)
                    {
                        case OPERATION_SEQUENCE_CHECK.NONE:
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK;
                            break;

                        case OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK:
                            StateChangeReq(ref status);
                            StateChanging(ref status);
                            string cellsel = string.Empty;
                            for (int i = 0; i < cell_sel.Length; i++)
                            {
                                if (cell_sel[i])
                                {
                                    if (cellsel.Length > 0) cellsel += "," + (i + 1).ToString();
                                    else cellsel += (i + 1).ToString();
                                }
                            }

                            string ret = base.sbc_client.RecipeWrite(box.recipe.rcpinfo, cellsel);
                            if (ret.CompareTo("SUCCESS") == 0)
                            {
                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Write Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                            }
                            else
                            {
                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Write Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                MESReqSeq = MES_REQUEST_SEQ.FAIL;
                                base.mes_info.State = MES_STATE.FAIL;
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                AlarmAdd(ALARM_CODE.SBC_RECIPE_SETTING_FAIL, 0, DateTime.Now);
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_FW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_FW_CHECK))
                                {
                                    if (Align_Cnt == 1)
                                    {
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW;
                                    }
                                    else status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_FW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_FW_CHECK))
                                {
                                    if (Align_Cnt == 1)
                                    {
                                        Align_Cnt = 0;
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN;
                                    }
                                    else status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK))
                                {
                                    Align_Cnt += 1;
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                                    swPlcProcessCheck.Restart();
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN:

                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_TYPE_CHECK;
                                    swSeqDelay.Restart();
                                }
                            }
                            else
                            {
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                AlarmAdd(ALARM_CODE.PLC_MAIN_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;
                        case OPERATION_SEQUENCE_CHECK.TRAY_TYPE_CHECK:
                            if (swSeqDelay.ElapsedMilliseconds > 1000)
                            {
                                if(!use_idle_run)
                                {
                                    if (FMS_TRAY_TYPE_FEED(ref status.tray_type))
                                    {
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP;
                                        swSeqDelay.Stop();
                                    }
                                    else
                                    {
                                        //FMS_TRAY_TYPE_FEED에서 알람처리는 되어 있음
                                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                                    }
                                }
                                else
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP;
                                    swSeqDelay.Stop();
                                }
                               
                            }
                            break;


                        case OPERATION_SEQUENCE_CHECK.TRAY_UP:
                            Byte Tray_Type_Check = 0;
                            Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType1 ? 1 : 0) << 2);
                            Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType2 ? 1 : 0) << 1);
                            Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType3 ? 1 : 0) << 0);
                            status.tray_type = (SENSOR_CHECK_TRAY_TYPE)Tray_Type_Check;

                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_UP);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP_CHECK;
                            swPlcProcessCheck.Restart();

                            process_state = SEQ_STATE.TrayUp;
                            break;

                        case OPERATION_SEQUENCE_CHECK.TRAY_UP_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.TrayUpTimeOut)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_UP_CHECK))
                                {
                                    swPlcProcessCheck.Stop();
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.DONE;
                                    if (plc.PLC_Motor_Drive_Value.MovePosIndex == 2)
                                    {
                                        _NozzleCount++; // 24.09.10 Maint, Production mode/Cell Tray Up Check true - Nozzle Count 증가 - yth
                                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_NozzleCount, _NozzleCount);
                                    }
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_MOVE_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.VENT_CLOSE:

                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN;
                                }
                            }
                            else
                            {
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                AlarmAdd(ALARM_CODE.PLC_VENT_CONTROL_ERROR, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN_CHECK) && FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.DETECT_WRONG_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.DONE:
                            
                            bool ch_error = plc.PLC_Alarm.AlarmCount > 0 ? true : false;
                            if (!ch_error)
                            {
                                status.leakage_check_seq = LEAKAGE_CHECK_SEQ.NONE;
                                status.starting_seq = STARTING_STATE.HV_ON;
                                StateChanged(ref status, CURRENT_STATE.STARTING);
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_SBC_ALARM_OCCUR, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                            }
                            break;
                    }
                    break;

                case CURRENT_STATE.STARTING:
                    {
                        //시작 준비 채널(PLC 센서, 한계 스위치에서 "셀 연결"을 기다립니다)
                        //SBC가 사전 점검을 수행합니다.
                        //온도 제어가 실행 중입니다.
                        //누설 점검이 수행됩니다(프리차지).

                        //base.sbc_client.Fan_Control(FAN_CONTROL,false);

                        StateChangeReq(ref status);
                        
                        if (plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            switch (status.starting_seq)
                            {
                                case STARTING_STATE.HV_ON:
                                    if (StateChanging(ref status))
                                    {
                                        FA3_Control_Command(ref status, CONTROL_COMMAND.HV_POWER_ON);
                                        swPlcProcessCheck.Restart();
                                    }
                                    status.starting_seq = STARTING_STATE.LEAK_CHECK;
                                    break;

                                case STARTING_STATE.LEAK_CHECK:
                                    process_state = SEQ_STATE.LeakageCheck;
                                    LeakageCheckSeq(ref status);
                                    if (status.leakage_check_seq == LEAKAGE_CHECK_SEQ.COMPLETE)
                                    {
                                        status.starting_seq = STARTING_STATE.WIRE_CHECK;
                                    }
                                    break;

                                case STARTING_STATE.WIRE_CHECK:
                                    if (!use_idle_run && (status.tray_type == SENSOR_CHECK_TRAY_TYPE.Production_Tray))
                                    {
                                        bool wire_check_error = false;

                                        for (int i = 0; i < box.wire.ch.Length; i++)
                                        {
                                            if (box.wire.ch[i].plus > 2500)
                                            {//범위를 벗어 났을경우
                                                wire_check_error = true;
                                            }
                                            if (box.wire.ch[i].minus > 2500)
                                            {
                                                wire_check_error = true;
                                            }
                                        }
                                        if (!wire_check_error) status.starting_seq = STARTING_STATE.FAN_ON;
                                        else
                                        {
                                            AlarmAdd(ALARM_CODE.SBC_WIRE_CHECK_ERROR, 0, DateTime.Now);
                                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                                        }
                                    }
                                    else status.starting_seq = STARTING_STATE.FAN_ON;
                                    break;

                                case STARTING_STATE.FAN_ON:
                                    string result_str = base.sbc_client.Fan_IndexControl((int)FAN_CONTROL_INDEX.ON, 0);
                                    string read_index = string.Empty;
                                    
                                    base.sbc_client.Fan_IndexRead(ref read_index);
                                    if (read_index == "1")
                                    {
                                    }
                                    

                                        if (result_str.CompareTo("SUCCESS") == 0)
                                    {
                                        status.starting_seq = STARTING_STATE.ALARM_CHECK;
                                    }
                                    else
                                    {
                                        AlarmAdd(ALARM_CODE.SBC_FAN_CONTROL_FAIL, 0, DateTime.Now);
                                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                                    }
                                    break;

                                case STARTING_STATE.ALARM_CHECK:
                                    if ((plc.PLC_Alarm.AlarmCount == 0))
                                    {
                                        status.starting_seq = STARTING_STATE.HV_ON_CHECK;
                                        swPlcProcessCheck.Restart();
                                    }
                                    else
                                    {
                                        AlarmAdd(ALARM_CODE.PLC_ALARM_CHECK_OCCUR, 0, DateTime.Now);
                                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                                    }
                                    break;

                                case STARTING_STATE.HV_ON_CHECK:
                                    bool hv_ready = true;

                                    process_state = SEQ_STATE.ProcessRun;
                                    if (SettingInfoClass.HVVoltageCheckEnable)
                                    {
                                        for (int i = 0; i < box.mnt.hv_status.Length; i++)
                                        {
                                            if (cell_sel[0 + (i * 8)] ||
                                                cell_sel[1 + (i * 8)] ||
                                                cell_sel[2 + (i * 8)] ||
                                                cell_sel[3 + (i * 8)] ||
                                                cell_sel[4 + (i * 8)] ||
                                                cell_sel[5 + (i * 8)] ||
                                                cell_sel[6 + (i * 8)] ||
                                                cell_sel[7 + (i * 8)])
                                            {
                                                if (box.mnt.hv_status[i].status != (byte)HV_STATUS_INDEX.Run) hv_ready = false;
                                            }
                                        }

                                        if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.SBCHVReadyTimout)
                                        {
                                            if (hv_ready)
                                            {
                                                status.starting_seq = STARTING_STATE.RUN_CHECK;
                                            }
                                        }
                                        else
                                        {
                                            AlarmAdd(ALARM_CODE.SBC_HV_READY_TIMEOUT, 0, DateTime.Now);
                                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                                        }
                                    }
                                    else status.starting_seq = STARTING_STATE.RUN_CHECK;
                                    break;

                                case STARTING_STATE.RUN_CHECK:
                                    switch (status.tray_type)
                                    {
                                        case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                                            string cellsel = string.Empty;
                                            for (int i = 0; i < cell_sel.Length; i++)
                                            {
                                                if (cell_sel[i])
                                                {
                                                    if (cellsel.Length > 0) cellsel += "," + (i + 1).ToString();
                                                    else cellsel += (i + 1).ToString();
                                                }
                                            }

                                            if (base.sbc_client.Run(cellsel, mes_info.CellID).CompareTo("SUCCESS") == 0) // 충전 시작 피드백
                                            {
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                StateChanged(ref status, CURRENT_STATE.EXECUTE);
                                            }
                                            else
                                            {
                                                AlarmAdd(ALARM_CODE.SBC_RUN_COMMAND_ERROR, 0, DateTime.Now);
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                            }
                                            break;

                                        case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                                            string ch_enable = string.Empty;
                                            for (int i = 0; i < cell_sel.Length; i++)
                                            {
                                                if (cell_sel[i])
                                                {
                                                    if (ch_enable.Length > 0)
                                                        ch_enable += "," + (i + 1).ToString();
                                                    else ch_enable += (i + 1).ToString();
                                                }
                                            }

                                            if (CalibrationStart())
                                            {
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                StateChanged(ref status, CURRENT_STATE.EXECUTE);
                                            }
                                            else
                                            {
                                                AlarmAdd(ALARM_CODE.SBC_CALIBRATION_COMMAND_ERROR, 0, DateTime.Now);
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                            }
                                            break;

                                        case SENSOR_CHECK_TRAY_TYPE.Setting_Jig:
                                            StateChanged(ref status, CURRENT_STATE.COMPLETING);
                                            break;
                                    }
                                    break;
                            }
                        }
                        else if (plc.PLC_Alarm.AlarmCount > 0)    // 중단 에러 추가해야함
                        {
                            AlarmAdd(ALARM_CODE.PLC_SBC_ALARM_OCCUR, 0, DateTime.Now);
                            StateChanging(ref status);
                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                        }


                        //전환
                        //실행 상태로 진입(시작 명령 실행)
                        //PLC로부터 측정 위치에 도달했음을 알리는 신호를 SBC가 수신합니다.
                        //사전 점검이 완료되고 프로세스가 시작되었음을 피드백으로 SBC가 보냅니다.
                        //파워 모듈 피드백이 성공적으로 실행됨
                        //정지 상태로 전환:
                        //오류가 발생하여 프로세스를 시작할 수 없는 경우 정지 상태로 전환합니다.
                    }
                    break;

                //상태를 정상으로 되돌리기
                //프로세스를 재개하라는 명령입니다.
                case CURRENT_STATE.EXECUTE:
                    //프로세스 실행(전원 모듈에 의해 수행)

                    StateChangeReq(ref status);
                    bool Holding_Check = false;
                    bool Suspending_Check = false;
                    int Holding_count = 0;

                    StateChanging(ref status);

                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)   // ALL CHANNEL STOP
                    {
                        if (box.mnt.ch[i].error_code > 0)
                        {
                            Holding_count++;
                        }

                        // 중지 알람 발생시
                        if (box.mnt.ch[i].error_code == 9 || box.mnt.ch[i].error_code == 12 || box.mnt.ch[i].error_code == 13 || box.mnt.ch[i].error_code == 15
                            || box.mnt.ch[i].error_code == 16 || box.mnt.ch[i].error_code == 19 || box.mnt.ch[i].error_code == 20 || box.mnt.ch[i].error_code == 81
                            || box.mnt.ch[i].error_code == 82 || box.mnt.ch[i].error_code == 83 || box.mnt.ch[i].error_code == 84 || box.mnt.ch[i].error_code == 85
                            || box.mnt.ch[i].error_code == 86 || box.mnt.ch[i].error_code == 87 || box.mnt.ch[i].error_code == 88 || box.mnt.ch[i].error_code == 89
                            || box.mnt.ch[i].error_code == 90 || box.mnt.ch[i].error_code == 91 || box.mnt.ch[i].error_code == 92 || box.mnt.ch[i].error_code == 93
                            || box.mnt.ch[i].error_code == 94 || box.mnt.ch[i].error_code == 95 || box.mnt.ch[i].error_code == 161 || box.mnt.ch[i].error_code == 165
                            || box.mnt.ch[i].error_code == 166 || box.mnt.ch[i].error_code == 167 || box.mnt.ch[i].error_code == 169 || box.mnt.ch[i].error_code == 170
                            || box.mnt.ch[i].error_code == 171 || box.mnt.ch[i].error_code == 172 || box.mnt.ch[i].error_code == 173 || box.mnt.ch[i].error_code == 174
                            || box.mnt.ch[i].error_code == 175 || box.mnt.ch[i].error_code == 176 || box.mnt.ch[i].error_code == 177 || box.mnt.ch[i].error_code == 178
                            || box.mnt.ch[i].error_code == 183 || box.mnt.ch[i].error_code == 184 || box.mnt.ch[i].error_code == 185 || box.mnt.ch[i].error_code == 186
                            || box.mnt.ch[i].error_code == 186 || box.mnt.ch[i].error_code == 189)
                        {
                            Holding_Check = true;
                        }
                    }

                    if (Holding_count == 72 || box.mnt.basic_error > 0 || box.mnt.state == (byte)CURRENT_STATE.HELD)
                    {
                        Holding_Check = true;
                    }
                    
                    //전원 관련 알람 발생 시, 확인필요
                    if (!base.sbc_connected || (plc.PLC_Alarm.AlarmCount > 0))
                    {
                        Suspending_Check = true;
                    }

                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)   // 진공 에러
                    {
                        if (box.mnt.ch[i].error_code == 113 || box.mnt.ch[i].error_code == 114) // (OP18, OP19(진공) ERROR 발생 시)
                        {
                            Suspending_Check = true;
                        }
                    }

                    if (Suspending_Check) StateChanged(ref status, CURRENT_STATE.SUSPENDING);
                    else  if (Holding_Check) StateChanged(ref status, CURRENT_STATE.HOLDING);
                    else
                    {
                        if (box.mnt.state == (byte)CURRENT_STATE.COMPLETE) // Process Complete 시
                        {
                            bool success = false;

                            switch (status.tray_type)
                            {
                                case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                                    success = true;
                                    break;
                                case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                                    success = true;
                                    
                                    string result_str = base.sbc_client.calibrationApply((int)CaliApply.Apply);
                                    if (result_str.CompareTo("SUCCESS") == 0)
                                    {
                                        success = true; 
                                    }
                                    else
                                    {
                                        AlarmAdd(ALARM_CODE.SBC_CALIBRATION_APPLY_ERROR, 0, DateTime.Now);
                                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                        StateChanged(ref status, CURRENT_STATE.HOLDING);
                                    }
                                    
                                    break;
                            }
                            if (success)
                            {
                                process_state = SEQ_STATE.ProcessEnd;
                                base.mes_info.State = MES_STATE.NONE;
                                base.mes_info.RetryCount = 0;
                                MESReqSeq = MES_REQUEST_SEQ.NONE;       //홀더 인증 초기화

                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                                swPlcProcessCheck.Restart();
                                StateChanged(ref status, CURRENT_STATE.COMPLETING);
                            }
                        }
                    }

                    //Holding 상태로 전환되는 조건:
                    //내부 장애로 모든 채널이 중지됨.
                    //모든 채널이 완료되기 전에 파워 모듈이 프로세스를 일시 중지함(예: 파워 모듈 꺼짐).
                    //모든 채널을 중지시키는 알람이 활성화됨(예: 연기 센서, 긴급 정지).
                    //셀이 충전 또는 방전을 중지시키는 알람이 있으면 a운영자는 알람을 해제하여 프로세스를 재개할지 여부를 결정하거나 알람을 유지하고 프로세스를 계속하지 않을지 결정할 수 있습니다. 트레이의 프로세스는 완료될 때까지 계속됩니다.
                    //지연 시간을 최소화하기 위해 경고를 검토하고 자동으로 인식 및 확인할 수 있는 경고를 확인합니다.
                    //내부 경고(예: 연기 센서, 긴급 정지, 고온) (경고 목록 참조)

                    //Suspending 상태로 전환:
                    //작동 중에 압축 건조 공기(CDA)가 부족함.
                    //작동 중에 진공 공급이 충분하지 않음.
                    //전원 공급이 꺼지면 기계가 중단 상태로 전환됩니다.
                    //공기 공급이 차단된 경우 프로세스가 완료되고 전환이 완료될 때까지 Suspend로만 이동합니다.
                    //FCS와 SBC 간의 통신 손실(검토 중)(시간 제한)

                    //Completing 상태로 전환:
                    //프로세스 완료됨.
                    //파워 모듈이 FCS에 Completing 상태를 전송함(FCS는 모든 셀이 프로세스를 완료할 때까지 기다립니다).
                    break;

                case CURRENT_STATE.STOPPING:
                    //프로세스 중지
                    //• FCS는 PLC에 "셀 연결 끊기" 명령을 보냅니다.
                    //• PLC는 "셀 연결 해제" 피드백을 보냅니다.

                    StateChangeReq(ref status);
                    JigReset(ref status);

                    // 프로세스를 재개할 수 없습니다
                    break;
                case CURRENT_STATE.ABORTING:
                    //화재 경보dj
                    //• 전원 꺼짐(400V)
                    //• 셀 연결 해제
                    //• 화재 진압 시작
                    //• 화재 발생 정보를 트레이 / WMS 및 MES에 전송
                    //• 일정 시간 후 연기 배출 팬 시작
                    //MES 명령 중단
                    //• 프로세스 중지
                    //• 파워 모듈 정지
                    //• FCS가 PLC에 "셀 연결 해제" 명령을 보냅니다.
                    //• PLC가 "셀 연결 해제됨" 피드백을 보냅니다.

                    //모든 상태들에 if(MES 명령 중단 || 화재 경보 발생)
                    //  { ABORTING으로 상태 변화) 추가


                    //• 화재 진압 기능 완료
                    //• 대기
                    break;
                case CURRENT_STATE.ABORTED:
                    //• FCS가 WMS에 "trade out" 요청을 전송합니다.
                    //• FCS가 / traceability - information / pris - cell - processed - v2를 호출합니다.
                    //• 챔버가 비워질 때까지 대기합니다.
                    //명령 클리어를 기다립니다.
                    if (plc.PLC_Input.pre.TrayDetectIn && plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.ForkDetect && plc.PLC_Input.pre.ShutterDown)
                    {
                        StateChangeReq(ref status);
                    }
                    //PLC가 "트레이 위치 이탈" 피드백을 보냅니다
                    //= 챔버가 비어 있음
                    //수동 점검
                    //수동 클리어 명령
                    break;

                case CURRENT_STATE.CLEARING:
                    //System reset

                    JigReset(ref status);//To Reseting
                    //All systems OK
                    break;

                case CURRENT_STATE.HOLDING:
                    //• 파워 모듈이 꺼짐(연결 유지할 필요 없음)
                    //• 내부 장애로 인해 모든 채널이 중지됨
                    //• 모든 채널이 완료되기 전에 파워 모듈이 프로세스를 일시 중지함(예: 파워 모듈 꺼짐)
                    //• 모든 채널을 중지시키는 알람이 활성화됨(예: 연기 센서, 긴급 정지)
                    //• 셀이 충전 또는 방전을 중지시키는 알람이 있으면 운영자는 알람을 해제하여 프로세스를 재개할지 여부를 결정하거나 알람을 유지하고 프로세스를 계속하지 않을지 결정할 수 있습니다. 트레이의 프로세스는 완료될 때까지 계속됩니다.
                    //• 경고를 검토하고 어떤 경고가 자동으로 인식되고 자동으로 확인될 수 있는지 확인하여 프로세스 완료 지연을 최소화합니다.
                    //• FCS가 PLC에 "셀 연결 해제" 명령을 보냅니다.
                    //• PLC가 "셀 연결 해제됨" 피드백을 보냅니다.
                    //• 프로세스 일시 중지

                    StateChangeReq(ref status);
                    if (sbc_client != null) sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.HELD);
                    break;
                //•	Process paused

                case CURRENT_STATE.HELD:
                    //Wait state

                    //StateChangeReq(ref status);
                    //StateChanging(ref status);
                    //StateChanged(ref status, CURRENT_STATE.UNHOLDING);

                    //상태를 정상으로 되돌리기
                    //프로세스를 재개하라는 명령입니다.
                    break;

                case CURRENT_STATE.UNHOLDING:

                    //• FCS는 "셀 연결" 명령을 PLC로 보냅니다.
                    //• PLC는 "셀 연결" 피드백을 보냅니다.
                    //resume 프로세스

                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.EXECUTE);
                    break;


                //• 프로세스 실행 피드백
                case CURRENT_STATE.SUSPENDING:

                    //• 작동 중에 충분하지 않은 압축 건조 공기(CDA).
                    //• 작동 중에 충분하지 않은 진공 공급.
                    //• FCS와 SBC 간의 통신 손실
                    //셀 / 채널 경보(일시 중지됨)
                    //• 프로세스를 일시 중지시킬 수 있는 모든 외부 조건.
                    //• FCS가 PLC에 "셀 연결 해제" 명령을 보냅니다.
                    //• PLC가 "셀 연결 해제됨" 피드백을 보냅니다.
                    //• 프로세스 일시 중지

                    if (sbc_client != null) sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.SUSPENDED);
                    break;
                //Process paused

                case CURRENT_STATE.SUSPENDED:
                    //Wait state
                    // if(사용자 UI버튼 UNHOLD 클릭 시)
                    break;
                    

                case CURRENT_STATE.UNSUSPENDING:

                    //• FCS는 "셀 연결" 명령을 PLC로 보냅니다.
                    //• PLC는 "셀 연결" 피드백을 보냅니다.
                    //resume 프로세스
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.EXECUTE);

                    //• 프로세스 실행 피드백
                    break;

                case CURRENT_STATE.COMPLETING:

                    //FCS는 PLC에 "셀 연결 끊기" 명령을 보냅니다.
                    //PLC는 "셀 연결 해제" 피드백을 보냅니다.
                    //SBC는 프로세스 데이터를 FCS로 보냅니다.
                    //FCS는 / traceability - information / pris - cell - processed - v2를 호출합니다.

                    //완전한 상태로 들어가기
                    //축이 Home 위치로 이동하고 PLC의 Home Bit가 On인 경우

                    StateChangeReq(ref status);
                    JigReset(ref status);
                    break;

                case CURRENT_STATE.COMPLETE:
                    //FCS는 FMS에게 트레이를 가져가도록 요청합니다.
                    //FMS는 스태커 크레인을 위한 작업을 생성합니다.
                    //스태커 크레인이 접근하고 챔버 X가 셔터를 엽니다.
                    //스태커 크레인이 트레이를 제거합니다. FCS는 / traceability - information / movement - product - oufed를 호출합니다.
                    //챔버가 비워질 때까지 기다립니다.
                    StateChangeReq(ref status);
                    if (plc.PLC_Input.pre.ServoTrayZaxisHome)
                    {
                        if(StateChanging(ref status))
                        {
                            if(base.fms_info!=null)
                            {
                                if (base.fms_info.Status != CURRENT_STATUS_FMS.UnloadRequest)
                                {
                                    base.fms_info.Status = CURRENT_STATUS_FMS.UnloadRequest;
                                    QueueClass.FMSRequestAdd(this, FMS_REQUEST_TYPE.Eqp_status);
                                }
                            }
                        }
                        if (use_idle_run)
                            StateChanged(ref status, CURRENT_STATE.RESETTING);
                        else
                        {

                            process_state = SEQ_STATE.WaitingforJigOpen;
                            if (plc.PLC_Input.pre.TrayDetectIn && plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.ForkDetect && plc.PLC_Input.pre.ShutterDown)
                            {
                                process_state = SEQ_STATE.WaitingForTrayOut;
                                StateChanged(ref status, CURRENT_STATE.RESETTING);     // 완료 후 RESETTING으로
                            }
                        }
                    }
                    if (plc.PLC_Alarm.AlarmCount > 0) // 알람 NG 체크 다시 봐야 할듯
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALARM_CHECK_OCCUR, 0, DateTime.Now);
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                    }
                    //PLC는 "트레이가 제 위치에 있지 않음" 피드백을 보냅니다.
                    //FCS는 스태커 크레인에서 운반된 트레이를 받습니다.
                    //챔버가 비어 있습니다
                    break;
            }
        }

        private void FA3_ProductionProc_New(ref ProcessStatus status)
        {
            switch (status.cmd)
            {
                case OPERATION_COMMAND.START:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production  Process - (Start), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.START;
                    break;

                case OPERATION_COMMAND.HOLD:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Hold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.HOLD;
                    break;

                case OPERATION_COMMAND.UNHOLD:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (UnHold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.UNHOLD;
                    break;

                case OPERATION_COMMAND.STOP:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Stop), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.STOP;
                    break;

                case OPERATION_COMMAND.RESET:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Reset), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.RESET;
                    if (sbc_client != null) sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE_TO_START);
                    break;

                case OPERATION_COMMAND.COMPLETE:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Complete), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.COMPLETE;
                    break;

                case OPERATION_COMMAND.ABORT:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Abort), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.ABORT;
                    break;

                case OPERATION_COMMAND.CLEARING:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - (Clearing), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    product_state = PRODUCT_STATE.CLEARING;
                    break;
            }

            switch (status.current_state)
            {
                case CURRENT_STATE.UNDEFINED:
                    break;

                case CURRENT_STATE.STOPPING:
                    //swStateDelay.Restart(); //stopping으로 보내는 곳 마다 넣어줘야함

                    if (swStateDelay.ElapsedMilliseconds >= 2000)
                    {
                        swStateDelay.Stop();
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.STOPPED);
                    }
                    break;

                case CURRENT_STATE.STOPPED:
                    process_state = SEQ_STATE.Stopped;

                    if (product_state == PRODUCT_STATE.RESET)
                    {
                        status.product_command = PRODUCT_COMMAND.NONE;

                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.RESETTING);
                    }
                    break;

                case CURRENT_STATE.RESETTING:
                    JigReset_New(ref status);

                    StateChangeReq(ref status);
                    StateChanging(ref status);

                    if (CurrentAlarmHighLevelCheck_34()) StateChanged(ref status, CURRENT_STATE.STOPPED);
                    else StateChanged(ref status, CURRENT_STATE.IDLE);
                    break;

                case CURRENT_STATE.IDLE:
                    StateChangeReq(ref status);
                    StateChanging(ref status);

                    if (CurrentAlarmHighLevelCheck_34()) StateChanged(ref status, CURRENT_STATE.STOPPED);
                    else if (product_state == PRODUCT_STATE.START) StateChanged(ref status, CURRENT_STATE.STARTING);
                    break;

                case CURRENT_STATE.STARTING:
                    StateChangeReq(ref status);
                    StateChanging(ref status);

                    if (CurrentAlarmHighLevelCheck_34()) StateChanged(ref status, CURRENT_STATE.STOPPED);
                    else
                    {
                        status.execute_state = EXECUTE_STATE.NONE;
                        StateChanged(ref status, CURRENT_STATE.EXECUTE);
                    }
                    break;

                case CURRENT_STATE.EXECUTE:
                    FA3_ProductionProc_New_Execute(ref status);

                    bool holding_check = false;

                    var alarms = CurrentAlarms.ToArray();
                    foreach (AlarmPack ap in alarms)
                    {
                        if ((ap.index >= 2000) || (ap.index <= 2072) || (ap.index <= 1087) || (ap.index <= 1088))
                        {
                            holding_check = true;
                        }
                    }

                    if (box.mnt.basic_error > 0 || box.mnt.state == (byte)CURRENT_STATE.HELD)
                    {
                        holding_check = true;
                    }

                    if ((box.mnt.state == (byte)CURRENT_STATE.EXECUTE)||
                        (box.mnt.state == (byte)CURRENT_STATE.COMPLETE)||
                        (box.mnt.state == (byte)CURRENT_STATE.HELD))
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);

                        if (product_state == PRODUCT_STATE.COMPLETE)
                        {
                            StateChanged(ref status, CURRENT_STATE.COMPLETING);
                        }
                        if (product_state == PRODUCT_STATE.STOP)
                        {
                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                            swStateDelay.Restart();
                        }
                        if (holding_check)
                        {
                            StateChanged(ref status, CURRENT_STATE.HOLDING);
                            swStateDelay.Restart();
                        }
                        if (status.execute_state == EXECUTE_STATE.SUSPENDING_CHECK)
                        {
                            StateChanged(ref status, CURRENT_STATE.SUSPENDING);
                            swStateDelay.Restart();
                        }
                    }

                    if (status.op_seq_check == OPERATION_SEQUENCE_CHECK.STOPPTING_SEND)
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                    }

                    if (status.execute_state == EXECUTE_STATE.STOPPING_CHECK)
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        status.execute_state = EXECUTE_STATE.NONE;
                    }
                    break;

                case CURRENT_STATE.COMPLETING:
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    
                    if (plc.PLC_Alarm.AlarmCount == 0) StateChanged(ref status, CURRENT_STATE.COMPLETE);
                    break;

                case CURRENT_STATE.COMPLETE:
                    if(product_state == PRODUCT_STATE.RESET)
                    {
                        status.product_command = PRODUCT_COMMAND.NONE;

                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.RESETTING);
                    }
                    break;

                case CURRENT_STATE.HOLDING:
                    if (sbc_client != null) sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
                    if (swStateDelay.ElapsedMilliseconds >= 2000)
                    {
                        swStateDelay.Stop();
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.HELD);
                    }
                    break;

                case CURRENT_STATE.HELD:
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    if (product_state == PRODUCT_STATE.ABORT)
                    {
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                        StateChanged(ref status, CURRENT_STATE.ABORTING);
                    }
                    else if (product_state == PRODUCT_STATE.RESET)
                    {
                        StateChanged(ref status, CURRENT_STATE.UNHOLDING);
                    }
                    break;

                case CURRENT_STATE.UNHOLDING:
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.EXECUTE);
                    break;

                case CURRENT_STATE.ABORTING:
                    switch (status.op_seq_check)
                    {
                        case OPERATION_SEQUENCE_CHECK.NONE:
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                            swPlcProcessCheck.Restart();
                            base.mes_info.State = MES_STATE.NONE;
                            status.retry_cnt = 0;
                            status.mes_uuid_not_refresh = false;
                            break;

                        case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                            switch (base.mes_info.State)
                            {
                                case MES_STATE.NONE:
                                    base.mes_info.State = MES_STATE.REQUEST;
                                    base.mes_info.SelCh = string.Empty;
                                    base.mes_info.holderResultFail = false;
                                    base.mes_info.RunCellCnt = 0;
                                    Array.Clear(base.mes_info.CellID, 0, GlobalClass.MAX_CHANNEL);
                                    Array.Clear(base.mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
                                    //++base.mes_info.Traceability_Attemp;
                                    base.MESResponseQueue.Clear();
                                    if (tcdata.data.Length > 0)
                                    {
                                        for (int i = 0; i < tcdata.data.Length; i++)
                                        {
                                            tcdata.data[i].judgement = "NG";
                                        }

                                    }
                                    QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.TRACEABILITY);
                                    base.mes_info.State = MES_STATE.RESPONSE;
                                    break;

                                case MES_STATE.RESPONSE:
                                    if (base.MESResponseQueue.Count > 0)
                                    {
                                        if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.TRACEABILITY))
                                        {
                                            base.mes_info.recipeResultFail = false;
                                            swSeqDelay.Restart();
                                            //응답 확인하고 다음 액션은 없어도 되는지 확인필요
                                        }
                                    }
                                    break;

                                case MES_STATE.ALARM400:
                                    base.mes_info.Traceability_Attemp = 0;
                                    AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400, 0, DateTime.Now);
                                    mes_info.State = MES_STATE.WAIT;
                                    break;

                                case MES_STATE.ALARM500:
                                    if (status.retry_cnt >= SettingInfoClass.MES_Trace_Retry_Limit)
                                    {
                                        base.mes_info.Traceability_Attemp = 0;
                                        AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500, 0, DateTime.Now); // 24.09.24 500 error 알람 발생 조건 수정, retry_cnt 만족시에만 - yth
                                        mes_info.State = MES_STATE.WAIT;
                                    }
                                    else
                                    {
                                        mes_info.State = MES_STATE.RETRY;
                                        status.mes_uuid_not_refresh = true;
                                    }
                                    break;

                                case MES_STATE.WAIT:
                                    bool no_alarm_clear = false;
                                    foreach (AlarmPack ap in CurrentAlarms)
                                    {
                                        if ((ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400) ||
                                            (ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500)) no_alarm_clear = true;
                                    }
                                    if (!no_alarm_clear)
                                    {
                                        status.mes_uuid_not_refresh = false;
                                        status.retry_cnt = 0;
                                        mes_info.State = MES_STATE.RETRY;
                                    }
                                    break;

                                case MES_STATE.RETRY:
                                    base.mes_info.State = MES_STATE.NONE;
                                    status.retry_cnt++;
                                    break;

                                case MES_STATE.FAIL:
                                    status.mes_test = false;
                                    AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_TIMEOUT, 0, DateTime.Now);
                                    swPlcProcessCheck.Stop();
                                    status.retry_cnt++;
                                    status.mes_test = false;
                                    break;
                            }
                            break;
                    }

                    if (sbc_client != null) sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.HV_POWER_OFF);
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_CLOSE);
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE);
                    JigReset_New(ref status);

                    //화재진압완료, 안전정지 확인 후 ABORTED로
                    break;

                case CURRENT_STATE.ABORTED:
                    if (product_state == PRODUCT_STATE.CLEARING) //+모든 중단사유 삭제??
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.CLEARING);
                    }
                    break;

                case CURRENT_STATE.CLEARING:
                    break;

                case CURRENT_STATE.SUSPENDING:
                    //plc,sbc 일시정지
                    if (swStateDelay.ElapsedMilliseconds >= 2000)
                    {
                        swStateDelay.Stop();
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.SUSPENDED);
                    }
                    break;

                case CURRENT_STATE.SUSPENDED:
                   
                    if (plc.PLC_Alarm.AlarmCount > 0)
                    {
                        if (product_state == PRODUCT_STATE.RESET)
                        {
                            StateChangeReq(ref status);
                            StateChanging(ref status);
                            StateChanged(ref status, CURRENT_STATE.RESETTING);
                        }
                        else
                        {
                            if(status.starvation_check || status.blocked_check)
                            {
                                bool test = true;
                                StateChangeReq(ref status);
                                StateChanging(ref status);
                                StateChanged(ref status, CURRENT_STATE.UNSUSPENDING);
                            }
                        }
                    }
                    else
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.UNSUSPENDING);
                    }
                    
                    break;

                case CURRENT_STATE.UNSUSPENDING:
                    if (plc.PLC_Alarm.AlarmCount == 0)
                    {
                        if (status.starvation_check == false && status.blocked_check == false)
                        {
                            StateChangeReq(ref status);
                            StateChanging(ref status);
                            StateChanged(ref status, CURRENT_STATE.EXECUTE);
                            status.execute_state = EXECUTE_STATE.NONE;
                            // 초기화 할 상태들 다시 한번 봐야 할 듯
                        }
                    }
                    break;
            }
        }

        private void FA3_ProductionProc_New_Execute(ref ProcessStatus status)
        {
            switch (status.execute_state)
            {
                case EXECUTE_STATE.NONE:
                    status.execute_state = EXECUTE_STATE.LOAD_TRAY_REQ;
                    status.starvation_check = false;
                    status.blocked_check = false;
                    break;

                case EXECUTE_STATE.LOAD_TRAY_REQ:
                    swPlcProcessCheck.Restart();

                    if(use_idle_run)
                    {
                        status.execute_state = EXECUTE_STATE.SHUTTER_CLOSE_AND_CHECK_TRAY;
                    }
                    else
                    {

                        if (base.fms_info != null)
                        {
                            if (base.fms_info.Status != CURRENT_STATUS_FMS.LoadRequest)
                            {
                                base.fms_info.Status = CURRENT_STATUS_FMS.LoadRequest;
                                QueueClass.FMSRequestAdd(this, FMS_REQUEST_TYPE.Eqp_status);

                                status.execute_state = EXECUTE_STATE.SHUTTER_CLOSE_AND_CHECK_TRAY;
                            }
                        }
                    }
                    break;

                case EXECUTE_STATE.SHUTTER_CLOSE_AND_CHECK_TRAY:
                    if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.FMS_Tray_Starvation_Interval) // 일단 30초로 줬는데 기본값 얼마로 줄지 여쭤봐야 할 듯 240927
                    {
                        if (plc.PLC_Input.pre.ShutterDown && !plc.PLC_Input.pre.TrayDetectIn && !plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.ForkDetect)
                        {
                            // 24.09.25 실물트레이 Infeed 후 BufferTrayID -> TrayID 저장 - yth
                            base.tray_id = base.fms_info.BufferTrayID;

                            status.execute_state = EXECUTE_STATE.HOLDER_AUTHORIZATION;
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                            
                        }
                    }
                    else
                    {
                        status.execute_state = EXECUTE_STATE.SUSPENDING_CHECK;
                        status.starvation_check = true;
                        //status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                    }
                    


                    break;

                case EXECUTE_STATE.HOLDER_AUTHORIZATION:
                    #region 홀더인증
                    {
                       

                        //if (status.mes_test)
                        {
                            //if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.MES_Trace_Timeout)
                            {

                                // holder
                                {
                                    switch (status.op_seq_check)
                                    {
                                        case OPERATION_SEQUENCE_CHECK.NONE:
                                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                                            base.mes_info.State = MES_STATE.NONE;
                                            swPlcProcessCheck.Restart();
                                            status.mes_uuid_not_refresh = false;
                                            status.retry_cnt = 0;
                                            break;
                                        case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                                            switch (base.mes_info.State)
                                            {
                                                case MES_STATE.NONE:
                                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Start, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                    base.mes_info.State = MES_STATE.REQUEST;
                                                    base.mes_info.SelCh = string.Empty;
                                                    base.mes_info.holderResultFail = false;
                                                    base.mes_info.RunCellCnt = 0;
                                                    Array.Clear(base.mes_info.CellID, 0, GlobalClass.MAX_CHANNEL);
                                                    Array.Clear(base.mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
                                                    //++base.mes_info.Holder_Attemp;
                                                    base.MESResponseQueue.Clear();
                                                    QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.HOLDER_AUTHORIZATION);
                                                    base.mes_info.State = MES_STATE.RESPONSE;
                                                    break;
                                                case MES_STATE.RESPONSE:
                                                    //response
                                                    if (base.MESResponseQueue.Count > 0)
                                                    {
                                                        if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.HOLDER_AUTHORIZATION))
                                                        {
                                                            LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                            //홀더 인증 완료 
                                                            //Recipe 요청
                                                            base.mes_info.recipeResultFail = false;

                                                            status.execute_state = EXECUTE_STATE.RECIPE_RECIEVE_AND_VERIFICATION;
                                                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                                                        }
                                                    }
                                                    break;
                                                case MES_STATE.ALARM400:
                                                    base.mes_info.Holder_Attemp = 0;
                                                    AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_400, 0, DateTime.Now);
                                                    mes_info.State = MES_STATE.WAIT;
                                                    break;
                                                case MES_STATE.ALARM500:
                                                    if (status.retry_cnt >= SettingInfoClass.MES_Holder_Retry_Limit)
                                                    {
                                                        base.mes_info.Holder_Attemp = 0;
                                                        AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_500, 0, DateTime.Now);
                                                        mes_info.State = MES_STATE.WAIT;
                                                    }
                                                    else
                                                    {
                                                        mes_info.State = MES_STATE.RETRY;
                                                        status.mes_uuid_not_refresh = true;
                                                    }
                                                    break;
                                                case MES_STATE.WAIT:
                                                    bool no_alarm_clear = false;
                                                    foreach (AlarmPack ap in CurrentAlarms)
                                                    {
                                                        if ((ap.index == (int)ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_400) ||
                                                            (ap.index == (int)ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_500)) no_alarm_clear = true;
                                                    }
                                                    if (!no_alarm_clear)
                                                    {
                                                        status.retry_cnt = 0;
                                                        status.mes_uuid_not_refresh = false;
                                                        mes_info.State = MES_STATE.RETRY;
                                                    }
                                                    break;
                                                case MES_STATE.RETRY:
                                                    base.mes_info.State = MES_STATE.NONE;
                                                    status.retry_cnt++;
                                                    break;
                                                case MES_STATE.FAIL:
                                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Fail!, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                    //홀더 인증 실패
                                                    AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_NO_CELL, 0, DateTime.Now);

                                                    status.execute_state = EXECUTE_STATE.UNLOAD_TRAY_REQ;   // 홀더 인증 실패 시 배출
                                                    break;
                                            }
                                            break;
                                    }
                                }
                            }
                        }
                    }
                    #endregion

                    break;

                case EXECUTE_STATE.RECIPE_RECIEVE_AND_VERIFICATION:
                    #region 레시피
                    {
                        {
                            //if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.MES_Trace_Timeout)
                            {
                                switch (status.op_seq_check)
                                {
                                    case OPERATION_SEQUENCE_CHECK.NONE:
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                                        base.mes_info.State = MES_STATE.NONE;
                                        swPlcProcessCheck.Restart();
                                        status.retry_cnt = 0;
                                        status.mes_uuid_not_refresh = false;
                                        break;
                                    case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                                        switch (base.mes_info.State)
                                        {
                                            case MES_STATE.NONE:
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Start, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                RecipeReset();
                                                base.mes_info.State = MES_STATE.REQUEST;
                                                //++base.mes_info.Recipe_Attemp;
                                                base.MESResponseQueue.Clear();
                                                QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.RECIPE_INFORMATION);
                                                base.mes_info.State = MES_STATE.RESPONSE;
                                                break;
                                            case MES_STATE.RESPONSE:
                                                //response
                                                if (base.MESResponseQueue.Count > 0)
                                                {
                                                    if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.RECIPE_INFORMATION))
                                                    {
                                                        //레시피 적용 완료 
                                                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                        base.mes_info.recipeResultFail = false;
                                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                                                        status.execute_state = EXECUTE_STATE.SBC_SETTING_AND_TRAY_UP;
                                                        status.BlockageStart = false;
                                                    }
                                                }
                                                break;
                                            case MES_STATE.ALARM400: // 24.09.10 레시피 인포메이션 4xx Error : 홀더인증부터 다시, 5xx는 RI Retry 후 Reset 시 홀더인증부터 다시 - yth
                                                base.mes_info.Recipe_Attemp = 0;
                                                AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_400, 0, DateTime.Now);
                                                mes_info.State = MES_STATE.WAIT;
                                                break;
                                            case MES_STATE.ALARM500:
                                                if (status.retry_cnt >= SettingInfoClass.MES_Recipe_Retry_Limit)
                                                {
                                                    base.mes_info.Recipe_Attemp = 0;
                                                    AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_500, 0, DateTime.Now);
                                                    mes_info.State = MES_STATE.WAIT;
                                                }
                                                else
                                                {
                                                    status.mes_uuid_not_refresh = true;
                                                    mes_info.State = MES_STATE.RETRY;
                                                }
                                                break;
                                            case MES_STATE.WAIT:
                                                {
                                                    bool no_alarm_clear = false;
                                                    foreach (AlarmPack ap in CurrentAlarms)
                                                    {
                                                        if ((ap.index == (int)ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_400) ||
                                                            (ap.index == (int)ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_500)) no_alarm_clear = true;
                                                    }
                                                    if (!no_alarm_clear)
                                                    {
                                                        status.retry_cnt = 0;
                                                        mes_info.State = MES_STATE.NONE;
                                                        status.execute_state = EXECUTE_STATE.HOLDER_AUTHORIZATION;
                                                        MES_TEST_type = 0;
                                                        status.mes_uuid_not_refresh = false;
                                                    }
                                                }
                                                break;
                                            case MES_STATE.RETRY:
                                                base.mes_info.State = MES_STATE.NONE;
                                                status.retry_cnt++;
                                                break;
                                            case MES_STATE.FAIL:
                                                status.mes_test = false;
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                //레시피 실패
                                                AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_VALIDATION_FAIL, 0, DateTime.Now);
                                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                                break;
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    }
                        #endregion

                case EXECUTE_STATE.SBC_SETTING_AND_TRAY_UP:
                    if (status.BlockageStart) BlockageCheckSeq(ref status);

                    switch (status.op_seq_check)
                    {
                        case OPERATION_SEQUENCE_CHECK.NONE:
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK;
                            break;

                        case OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK:
                            string cellsel = string.Empty;
                            for (int i = 0; i < cell_sel.Length; i++)
                            {
                                if (cell_sel[i])
                                {
                                    if (cellsel.Length > 0) cellsel += "," + (i + 1).ToString();
                                    else cellsel += (i + 1).ToString();
                                }
                            }

                            string ret = base.sbc_client.RecipeWrite(box.recipe.rcpinfo, cellsel);
                            if (ret.CompareTo("SUCCESS") == 0)
                            {
                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Write Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                                status.BlockageStart = true;
                            }
                            else
                            {
                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Write Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                base.mes_info.State = MES_STATE.FAIL;
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                AlarmAdd(ALARM_CODE.SBC_RECIPE_SETTING_FAIL, 0, DateTime.Now);
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_FW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_FW_CHECK))
                                {
                                    if (Align_Cnt == 1)
                                    {
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW;
                                    }
                                    else status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW;
                                }
                            }
                            else
                            {
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_FW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_FW_CHECK))
                                {
                                    if (Align_Cnt == 1)
                                    {
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.BLOCKAGE_WAIT;
                                    }
                                    else status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK))
                                {
                                    Align_Cnt += 1;
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                                    swPlcProcessCheck.Restart();
                                }
                            }
                            else
                            {
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;
                        case OPERATION_SEQUENCE_CHECK.BLOCKAGE_WAIT:
                            if (status.blockage_check_seq == BLOCKAGE_CHECK_SEQ.COMPLETE)
                            {
                                Align_Cnt = 0;
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN;
                            }
                            break;
                        case OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK:
                            if (status.blockage_check_seq == BLOCKAGE_CHECK_SEQ.COMPLETE)
                            {
                                swStateDelay.Restart();
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_SEND;
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.STOPPTING_SEND:
                            //state change to stoppting
                            break;

                        case OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN:

                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_TYPE_CHECK;
                                    swSeqDelay.Restart();
                                }
                            }
                            else
                            {
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                AlarmAdd(ALARM_CODE.PLC_MAIN_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;
                        case OPERATION_SEQUENCE_CHECK.TRAY_TYPE_CHECK:
                            if (swSeqDelay.ElapsedMilliseconds > 1000)
                            {
                                if (!use_idle_run)
                                {
                                    if (FMS_TRAY_TYPE_FEED(ref status.tray_type))
                                    {
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP;
                                        swSeqDelay.Stop();
                                    }
                                    else
                                    {
                                        //FMS_TRAY_TYPE_FEED에서 알람처리는 되어 있음 (PackML 상태 변화 코드는 없음)
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                    }
                                }
                                else
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP;
                                    swSeqDelay.Stop();
                                }
                            }
                            break;


                        case OPERATION_SEQUENCE_CHECK.TRAY_UP:
                            Byte Tray_Type_Check = 0;
                            Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType1 ? 1 : 0) << 2);
                            Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType2 ? 1 : 0) << 1);
                            Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType3 ? 1 : 0) << 0);
                            status.tray_type = (SENSOR_CHECK_TRAY_TYPE)Tray_Type_Check;

                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_UP);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP_CHECK;
                            swPlcProcessCheck.Restart();

                            process_state = SEQ_STATE.TrayUp;
                            break;

                        case OPERATION_SEQUENCE_CHECK.TRAY_UP_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.TrayUpTimeOut)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_UP_CHECK))
                                {
                                    swPlcProcessCheck.Stop();
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.DONE;
                                    if (status.tray_type == SENSOR_CHECK_TRAY_TYPE.Production_Tray)
                                    {
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE;
                                        _NozzleCount++; // 24.09.10 Maint, Production mode/Cell Tray Up Check true - Nozzle Count 증가 - yth
                                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_NozzleCount, _NozzleCount);
                                    }
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_MOVE_TIMEOUT, 0, DateTime.Now);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.VENT_CLOSE:

                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN;
                                }
                            }
                            else
                            {
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                AlarmAdd(ALARM_CODE.PLC_VENT_CONTROL_ERROR, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN_CHECK) && FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.DETECT_WRONG_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.DONE;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.DONE:

                            bool ch_error = plc.PLC_Alarm.AlarmCount > 0 ? true : false;
                            if (!ch_error)
                            {
                                status.leakage_check_seq = LEAKAGE_CHECK_SEQ.NONE;
                                status.starting_seq = STARTING_STATE.HV_ON;
                                status.execute_state = EXECUTE_STATE.CELL_CONNECT_CHECK;
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_SBC_ALARM_OCCUR, 0, DateTime.Now);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                            }

                            break;
                    }

                    break;

                case EXECUTE_STATE.CELL_CONNECT_CHECK:
                    // Wire Check에서 정상 범위 내 값 올라오는지 여부로 확인해야함. POS 값으로 비교 XXX
                    // Wire Check
                    if (!use_idle_run && (status.tray_type == SENSOR_CHECK_TRAY_TYPE.Production_Tray))
                    {
                        bool wire_check_error = false;

                        for (int i = 0; i < this.box.wire.ch.Length; i++)
                        {
                            if (this.box.wire.ch[i].plus > 2500)
                            {//범위를 벗어 났을경우
                                wire_check_error = true;
                            }
                            if (this.box.wire.ch[i].minus > 2500)
                            {
                                wire_check_error = true;
                            }
                        }
                        if (!wire_check_error)
                        {
                            status.execute_state = EXECUTE_STATE.SBC_PRE_CHECK;
                            status.starting_seq = STARTING_STATE.NONE;
                            status.hv_on_cnt = 0;
                        }
                        else
                        {
                            AlarmAdd(ALARM_CODE.SBC_WIRE_CHECK_ERROR, 0, DateTime.Now);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                        }
                    }
                    else status.starting_seq = STARTING_STATE.FAN_ON;   // Fan ON으로 가는게 맞는지 한번 더 확인하기 240927
                    break;

                case EXECUTE_STATE.SBC_PRE_CHECK:   // HV ON, Leak Check

                    switch (status.starting_seq)    // HV 재시도 시 HV 꺼야 함
                    {
                        case STARTING_STATE.NONE:
                            status.hv_on_cnt = 0;
                            status.starting_seq = STARTING_STATE.HV_ON;
                            break;
                        case STARTING_STATE.HV_ON:

                            FA3_Control_Command(ref status, CONTROL_COMMAND.HV_POWER_ON);
                            status.hv_on_cnt++;
                            swPlcProcessCheck.Restart();
                            status.starting_seq = STARTING_STATE.HV_ON_CHECK;
                            break;

                        case STARTING_STATE.HV_ON_CHECK:
                            bool hv_ready = true;

                            if (SettingInfoClass.HVVoltageCheckEnable)
                            {
                                for (int i = 0; i < this.box.mnt.hv_status.Length; i++)
                                {
                                    if (cell_sel[0 + (i * 8)] ||
                                        cell_sel[1 + (i * 8)] ||
                                        cell_sel[2 + (i * 8)] ||
                                        cell_sel[3 + (i * 8)] ||
                                        cell_sel[4 + (i * 8)] ||
                                        cell_sel[5 + (i * 8)] ||
                                        cell_sel[6 + (i * 8)] ||
                                        cell_sel[7 + (i * 8)])
                                    {
                                        if (this.box.mnt.hv_status[i].status != (byte)HV_STATUS_INDEX.Run) hv_ready = false;
                                    }
                                }

                                if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.SBCHVReadyTimout)
                                {
                                    if (hv_ready)
                                    {
                                        status.starting_seq = STARTING_STATE.LEAK_CHECK;

                                    }
                                }
                                else
                                {
                                    swPlcProcessCheck.Stop();
                                    if (status.hv_on_cnt < 3)
                                    {
                                        status.starting_seq = STARTING_STATE.HV_OFF;
                                    }
                                    else
                                    {
                                        AlarmAdd(ALARM_CODE.SBC_HV_READY_TIMEOUT, 0, DateTime.Now);
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                    }
                                }
                            }
                            else status.starting_seq = STARTING_STATE.LEAK_CHECK;
                            break;

                        case STARTING_STATE.HV_OFF:
                            FA3_Control_Command(ref status, CONTROL_COMMAND.HV_POWER_OFF);
                            status.starting_seq = STARTING_STATE.HV_ON;
                            break;

                        case STARTING_STATE.LEAK_CHECK:
                            process_state = SEQ_STATE.LeakageCheck;
                            LeakageCheckSeq(ref status);
                            if (status.leakage_check_seq == LEAKAGE_CHECK_SEQ.COMPLETE)
                            {
                                status.execute_state = EXECUTE_STATE.TEMP_CONTROL_OPERATION;
                            }
                            break;
                    }

                    break;

                case EXECUTE_STATE.TEMP_CONTROL_OPERATION:  // Fan On, Fan Fault Check
                    string result_str = base.sbc_client.Fan_IndexControl((int)FAN_CONTROL_INDEX.ON, 0);
                    if (result_str.CompareTo("SUCCESS") == 0)
                    {
                        bool fan_fault_occured = false;
                        for (int i = 0; i < GlobalClass.MAX_FAN; i++)
                        {
                            if (i < box.mnt.fan_fault.Length)
                            {
                                int fault = box.mnt.fan_fault[i];
                                if (fault >= 101)
                                {
                                    fan_fault_occured = true;
                                    break;
                                }
                            }
                        }

                        if (fan_fault_occured)
                        {
                            status.execute_state = EXECUTE_STATE.STOPPING_CHECK;
                        }
                        else
                        {
                            status.execute_state = EXECUTE_STATE.CHARGE_DISCHARGE_START;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.SBC_FAN_CONTROL_FAIL, 0, DateTime.Now);
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                    }
                    break;

                case EXECUTE_STATE.CHARGE_DISCHARGE_START:

                    if (plc.PLC_Motor_Drive_Read_Bit.StandStill)
                    {
                        switch (status.tray_type)
                        {
                            case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                                string cellsel = string.Empty;
                                for (int i = 0; i < cell_sel.Length; i++)
                                {
                                    if (cell_sel[i])
                                    {
                                        if (cellsel.Length > 0) cellsel += "," + (i + 1).ToString();
                                        else cellsel += (i + 1).ToString();
                                    }
                                }

                                if (base.sbc_client.Run(cellsel, mes_info.CellID).CompareTo("SUCCESS") == 0) // 충전 시작 피드백
                                {
                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                    status.execute_state = EXECUTE_STATE.CHARGE_DISCHARGE_COMPLETE;
                                }
                                else
                                {
                                    AlarmAdd(ALARM_CODE.SBC_RUN_COMMAND_ERROR, 0, DateTime.Now);
                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                }
                                break;

                            case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                                string ch_enable = string.Empty;
                                for (int i = 0; i < cell_sel.Length; i++)
                                {
                                    if (cell_sel[i])
                                    {
                                        if (ch_enable.Length > 0)
                                            ch_enable += "," + (i + 1).ToString();
                                        else ch_enable += (i + 1).ToString();
                                    }
                                }

                                if (CalibrationStart())
                                {
                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                }
                                else
                                {
                                    AlarmAdd(ALARM_CODE.SBC_CALIBRATION_COMMAND_ERROR, 0, DateTime.Now);
                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                                }
                                break;

                            case SENSOR_CHECK_TRAY_TYPE.Setting_Jig: // Leak Check Tray
                                break;
                        }

                    }
                    else if (plc.PLC_Alarm.AlarmCount > 0)    // 중단 에러 추가해야함
                    {
                        AlarmAdd(ALARM_CODE.PLC_SBC_ALARM_OCCUR, 0, DateTime.Now);
                        StateChanging(ref status);
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                    }
                    break;

                case EXECUTE_STATE.CHARGE_DISCHARGE_COMPLETE:
                    if (box.mnt.state == (byte)CURRENT_STATE.COMPLETE)
                    {
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                        status.execute_state = EXECUTE_STATE.TRACEABILITY_REPORT;
                    }
                    break;

                case EXECUTE_STATE.TRACEABILITY_REPORT:
                    // Traceability
                    switch (status.op_seq_check)
                    {
                        case OPERATION_SEQUENCE_CHECK.NONE:
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                            swPlcProcessCheck.Restart();
                            status.retry_cnt = 0;
                            status.mes_uuid_not_refresh = false;
                            base.mes_info.State = MES_STATE.NONE;
                            break;

                        case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                            switch (base.mes_info.State)
                            {
                                case MES_STATE.NONE:
                                    base.mes_info.State = MES_STATE.REQUEST;
                                    base.mes_info.SelCh = string.Empty;
                                    base.mes_info.holderResultFail = false;
                                    base.mes_info.RunCellCnt = 0;
                                    Array.Clear(base.mes_info.CellID, 0, GlobalClass.MAX_CHANNEL);
                                    Array.Clear(base.mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
                                    //++base.mes_info.Traceability_Attemp;
                                    base.MESResponseQueue.Clear();
                                    QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.TRACEABILITY);
                                    base.mes_info.State = MES_STATE.RESPONSE;
                                    break;

                                case MES_STATE.RESPONSE:
                                    if (base.MESResponseQueue.Count > 0)
                                    {
                                        if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.TRACEABILITY))
                                        {
                                            base.mes_info.recipeResultFail = false;
                                            swSeqDelay.Restart();
                                            status.execute_state = EXECUTE_STATE.UNLOAD_TRAY_REQ;
                                        }
                                    }
                                    break;

                                case MES_STATE.ALARM400:
                                    base.mes_info.Traceability_Attemp = 0;
                                    AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400, 0, DateTime.Now);
                                    mes_info.State = MES_STATE.WAIT;
                                    break;
                                case MES_STATE.ALARM500:
                                    if (status.retry_cnt >= SettingInfoClass.MES_Trace_Retry_Limit)
                                    {
                                        base.mes_info.Traceability_Attemp = 0;
                                        AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500, 0, DateTime.Now); // 24.09.24 500 error 알람 발생 조건 수정, retry_cnt 만족시에만 - yth
                                        mes_info.State = MES_STATE.WAIT;
                                    }
                                    else
                                    {
                                        mes_info.State = MES_STATE.RETRY;
                                        status.mes_uuid_not_refresh = true;
                                    }
                                    break;

                                case MES_STATE.WAIT:
                                    bool no_alarm_clear = false;
                                    foreach (AlarmPack ap in CurrentAlarms)
                                    {
                                        if ((ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400) ||
                                            (ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500)) no_alarm_clear = true;
                                    }
                                    if (!no_alarm_clear)
                                    {
                                        status.mes_uuid_not_refresh = false;
                                        status.retry_cnt = 0;
                                        mes_info.State = MES_STATE.RETRY;
                                    }
                                    break;

                                case MES_STATE.RETRY:
                                    base.mes_info.State = MES_STATE.NONE;
                                    status.retry_cnt++;
                                    break;

                                case MES_STATE.FAIL:
                                    status.mes_test = false;
                                    AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_TIMEOUT, 0, DateTime.Now);
                                    swPlcProcessCheck.Stop();
                                    status.retry_cnt++;
                                    status.mes_test = false;
                                    break;
                            }
                            break;
                    }

                    break;

                case EXECUTE_STATE.FACILITY_INIT:
                    JigReset_New(ref status);
                    if(status.jigreset_check)
                    {
                        status.execute_state = EXECUTE_STATE.UNLOAD_TRAY_REQ;
                    }
                    break;

                case EXECUTE_STATE.UNLOAD_TRAY_REQ:
                    if (base.fms_info != null)
                    {
                        if (base.fms_info.Status != CURRENT_STATUS_FMS.UnloadRequest)
                        {
                            base.fms_info.Status = CURRENT_STATUS_FMS.UnloadRequest;
                            QueueClass.FMSRequestAdd(this, FMS_REQUEST_TYPE.Eqp_status);
                        }
                    }
                    if (use_idle_run)
                        status.execute_state = EXECUTE_STATE.NONE;
                    else
                    {

                        process_state = SEQ_STATE.WaitingforJigOpen;
                        if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.FMS_Tray_Blocked_Interval)
                        {
                            if (plc.PLC_Input.pre.TrayDetectIn && plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.ForkDetect && plc.PLC_Input.pre.ShutterDown)
                            {
                                // 24.09.25 Unload 후 TrayID 초기화 - yth
                                base.tray_id = string.Empty;
                                process_state = SEQ_STATE.WaitingForTrayOut;
                                status.execute_state = EXECUTE_STATE.NONE;
                            }
                        }
                        else
                        {
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                            status.blocked_check = true;
                        }
                    }
                    break;

                

                case EXECUTE_STATE.SUSPENDING_CHECK:
                    StateChanged(ref status, CURRENT_STATE.SUSPENDING);
                    break;

                case EXECUTE_STATE.STOPPING_CHECK:
                    swStateDelay.Restart();
                    break;
            }
        }

        private void FA3_MaintProc(ref ProcessStatus status)
        {
            //유지관리 키가 원격
            switch (status.cmd)
            {
                case OPERATION_COMMAND.START:
                    maint_state=MAINT_STATE.START;
                    maint_cali_state = MAINT_CALI_STATE.NONE;
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Start), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    break;
                case OPERATION_COMMAND.CAL_START_CALPCHECK:
                    maint_state = MAINT_STATE.START;
                    maint_cali_state = MAINT_CALI_STATE.CAL_CHECK;
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Start), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    break;
                case OPERATION_COMMAND.CAL_START_CAL:
                    maint_state = MAINT_STATE.START;
                    maint_cali_state = MAINT_CALI_STATE.CAL;
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Start), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    break;
                case OPERATION_COMMAND.CAL_START_CHECK:
                    maint_state = MAINT_STATE.START;
                    maint_cali_state = MAINT_CALI_STATE.CHECK;
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Start), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    break;

                case OPERATION_COMMAND.HOLD:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Hold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);

                    StateChangeReq(ref status);
                    if (status.current_state == CURRENT_STATE.EXECUTE)
                    {
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.HOLDING);
                    }
                    break;

                case OPERATION_COMMAND.UNHOLD:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (UnHold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    StateChangeReq(ref status);

                    if (status.current_state == CURRENT_STATE.HELD)
                    {
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.UNHOLDING);
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.CANNOT_OPERATE_ERROR, 0, DateTime.Now);
                    }
                    break;

                case OPERATION_COMMAND.STOP:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Stop), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.STOPPING);
                    maint_state = MAINT_STATE.NONE;
                    maint_cali_state = MAINT_CALI_STATE.NONE;
                    break;

                case OPERATION_COMMAND.RESET:
                    AlarmAdd(ALARM_CODE.CANNOT_OPERATE_ERROR, 0, DateTime.Now);
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Reset), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    break;

                case OPERATION_COMMAND.NEXT:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - (Next), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    if (status.current_state == CURRENT_STATE.EXECUTE)
                    {
                        base.sbc_client.StartControl((int)SBC_CONTROL_CMD.NEXT);
                    }
                    else AlarmAdd(ALARM_CODE.CANNOT_OPERATE_ERROR, 0, DateTime.Now);
                    break;
            }

            //생산 대기중 Door Close일 경우 생산 트레이 요청
            //Tray ID "N"가 컨베이어의 로딩 위치에 도착하고 Tray ID가 읽힙니다.
            //FMS가 Tray ID 정보를 받아들이고 Chamber X FBS(특정 챔버)를 선택하고, Chamber X를 잠그고 FCS에 챔버 ID(X) 및 Tray ID 정보를 제공하여 요청을 보냅니다.
            //FCS가 정보를 챔버에 전송하고 PLC가 챔버 X 문을 엽니다.
            //FMS가 스택 크레인에게 트레이를 집고 챔버 X에 넣도록 작업을 생성합니다.
            //챔버 X가 트레이를 받고 스택 크레인이 로딩 작업을 완료하고 / traceability - information / movement - product - infed 호출을 FMS에서 호출합니다.
            //PLC가 문을 닫습니다.
            //FCS가 Chamber X 트레이 ID N에 대한 / product - information / holder - authorization를 호출합니다.
            //       FCS가 / product - information / recipe - information을 호출합니다.
            //FCS가 레시피를 유효성 검사합니다.
            //FCS가 프로세스를 시작할 명령을 SBC - PLC로 전송합니다.
            //프로세스 플로우가 시작됩니다.
            //SBC가 텔레메트리 데이터를 MES에 전송합니다(MQTT, OPCUA).
            //프로세스 플로우가 종료됩니다.
            //FCS가 / traceability - information / pris - cell - processed - v2를 호출합니다.
            //FCS가 FMS에게 트레이를 픽업하도록 요청합니다.
            //FMS가 스택 크레인에게 트레이를 픽업하도록 작업을 생성합니다.
            //스택 크레인이 접근하고 챔버 X가 문을 엽니다.
            //스택 크레인이 트레이를 제거합니다.
            //FCS가 / traceability - information / movement - product - oufed를 호출합니다.
            //PLC가 챔버가 비어 있는 상태를 받아들이고 문을 닫습니다.
            //스택 크레인이 컨베이어의 언로드 위치에 트레이를 놓습니다.
            //챔버 "정지됨" 문 닫힘 "대기 중" 상태를 FMS에 보냅니다 "생산 - 대기 중"
            //수동 또는 유지보수 중지에서, 유닛은 수동으로 생산으로 설정할 수 있습니다.
            //참고: 예를 들어, 4개의 다른 정지 버튼이 있습니다(1개의 FCS, 1개의 HMI, 1개의 챔버, 1개의 전원 장치).이러한 4개의 버튼이 PackML에서 다르게 작동합니까 ?



            //• 케이스 시나리오(실행 → 보류): 실행 중에 비상 정지 버튼을 누름 → 기계가 멈추고(트레이가 내려감 -수정 예정 ?) 보류 및 유지 상태로 전환됨.다시 기계를 켜고 유지 해제 명령을 눌러 실행 상태로 돌아갑니다. 참고: 보류 상태에서 재설정을 시도하면 재설정할 수 없습니다.
            //• 케이스 시나리오(실행 → 중단):
            switch (status.current_state)
            {
                case CURRENT_STATE.UNDEFINED:
                    break;

                case CURRENT_STATE.STOPPED:
                    //다음 조건 중 하나가 충족되는 경우
                    //• FCS 초기 상태
                    //• 프로세스가 중지됨
                    //• 휴식 상태에서 알람이 발생함

                    //resetting 상태로 전환
                    //• 시설을 초기화할 때
                    process_state = SEQ_STATE.Stopped;
                    StateChangeReq(ref status);
                    if (plc.PLC_Motor_Drive_Read_Bit.Ready && (plc.PLC_Alarm.AlarmCount== 0))
                    {
                        StateChanging(ref status);
                        if (plc.PLC_Input.pre.ServoTrayZaxisHome && !plc.PLC_Input.pre.TrayDetectIn && !plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.TrayAlignCylBwd_Center1 && plc.PLC_Input.pre.TrayAlignCylBwd_Center2 && plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && plc.PLC_Input.pre.TrayAlignCylBwd_Outlet && plc.PLC_Input.pre.ForkDetect)
                        {
                            StateChanged(ref status, CURRENT_STATE.RESETTING);
                        }              
                    }
                    break;

                case CURRENT_STATE.RESETTING:
                    //챔버가 비어 있음
                    //챔버가 "정지" 상태이며 셔터가 닫혀 있음
                    //FCS가 FMS에 상태 "생산 - 대기 중"을 보냅니다.
                    //트레이 ID N이 컨베이어의 로딩 위치에 도착하고 트레이 ID가 읽힙니다.
                    //FMS가 트레이 ID 정보를 받아들이고 챔버 FBS(특정 챔버)를 선택하고 챔버 ID(X)와 함께 트레이 ID N 정보를 제공하여 FCS에 요청을 보냅니다.
                    //FCS가 해당 정보를 챔버로 전송하고 PLC가 챔버 X 셔터를 엽니다.
                    //FMS가 스택 크레인에게 트레이를 집고 챔버 X에 넣도록 작업을 생성합니다.
                    //챔버 X가 트레이를 받고 스택 크레인이 로딩 작업을 완료하면, FCS가 / traceability - information / movement - product - infed를 호출합니다.
                    //트레이를 받은 후 셔터를 닫습니다.
                    //FCS가 챔버 X 트레이 ID N에 대한 / product - information / holder - authorization를 호출합니다.
                    //FCS가 / product - information / recipe - information을 호출합니다.
                    //FCS가 레시피를 유효성 검사합니다.
                    //생산에 관한 모든 정보가 내부적으로 설정됩니다(FCS).

                    StateChangeReq(ref status);

                    if ((plc.PLC_Alarm.AlarmCount == 0))
                    {
                        if (!plc.PLC_Input.pre.TrayDetectIn && !plc.PLC_Input.pre.TrayDetectOut && plc.PLC_Input.pre.ForkDetect)
                        {
                            //Tray in
                            process_state = SEQ_STATE.TrayIn;
                            StateChanging(ref status);
                            if(maint_state == MAINT_STATE.START)
                            {
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK;
                                StateChanged(ref status, CURRENT_STATE.IDLE);
                                maint_state = MAINT_STATE.NONE;
                            }
                        }
                    }
                    else
                    {
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                        AlarmAdd(ALARM_CODE.PLC_ALARM_CHECK_OCCUR, 0, DateTime.Now);
                    }

                    //• 센서(위치 스위치)가 챔버에 트레이가 있는 것을 감지합니다.
                    //• FMS가 트레이 ID N을 수신했습니다.
                    //
                    //IDLE 상태로 진입(모든 정보가 정상입니다)
                    //• FCS 소유자 승인 응답 확인
                    //• FCS 레시피 정보 응답이 정상이며 FCS가 유효한 레시피를 수신합니다.
                    //• FCS가 현재 레시피로 레시피를 설정합니다.
                    //
                    //Stopping 상태로 진입
                    //• FCS 소유자에게 승인이 없습니다.
                    //• 오류가 발생하면 정지 상태로 돌아갑니다.

                    break;

                case CURRENT_STATE.IDLE:

                    //시작 준비 완료
                    //FCS가 SBC 및 PLC에 프로세스를 시작하기 위한 명령을 전송합니다.
                    //PLC가 셀을 연결하기 위한 명령을 전송합니다.
                    //SBC가 프로세스 레시피를 수신합니다.


                    //시작 상태로 진입
                    //프로세스 명령을 전송한 후 FCS가 시작 상태로 전환합니다.
                    //정지 상태로 진입
                    //오류가 발생하고 프로세스를 시작할 수 없는 경우 정지 상태로 전환합니다.


                    switch (status.op_seq_check)
                    {
                        case OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK:
                            StateChangeReq(ref status);
                            StateChanging(ref status);
                            string cellsel = string.Empty;
                            for (int i = 0; i < cell_sel.Length; i++)
                            {
                                if (cell_sel[i])
                                {
                                    if (cellsel.Length > 0) cellsel += "," + (i + 1).ToString();
                                    else cellsel += (i + 1).ToString();
                                }
                            }
                            string ret = base.sbc_client.RecipeWrite(Box.recipe.rcpinfo, cellsel);
                            if (ret.CompareTo("SUCCESS") == 0)
                            {
                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Recipe Write Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                            }
                            else
                            {
                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Recipe Write Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                MESReqSeq = MES_REQUEST_SEQ.FAIL;
                                base.mes_info.State = MES_STATE.FAIL;
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                AlarmAdd(ALARM_CODE.SBC_RECIPE_SETTING_FAIL, 0, DateTime.Now);
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_FW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_FW_CHECK))
                                {
                                    if (Align_Cnt == 1)
                                    {
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW;
                                    }
                                    else status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_BW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_FW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_FW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_FW_CHECK))
                                {
                                    if (Align_Cnt == 1)
                                    {
                                        Align_Cnt = 0;

                                        Byte Tray_Type_Check = 0;
                                        Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType1 ? 1 : 0) << 2);
                                        Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType2 ? 1 : 0) << 1);
                                        Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType3 ? 1 : 0) << 0);
                                        status.tray_type = (SENSOR_CHECK_TRAY_TYPE)Tray_Type_Check;

                                        switch(status.tray_type)
                                        {
                                            case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN;
                                                break;
                                            case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_FW;
                                                break;
                                        }

                                    }
                                    else status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_FW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_FW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_FW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_FW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_FW_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CAL_POWER_ON;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;
                        case OPERATION_SEQUENCE_CHECK.ALIGN_CAL_POWER_ON:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CAL_POWER_ON);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.ALIGN_CENTER_BW_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK))
                                {
                                    Align_Cnt += 1;
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                                    swPlcProcessCheck.Restart();
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_ALIGN_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN:

                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.MAIN_VACUUM_OPEN_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP;
                                    swSeqDelay.Restart();
                                }
                            }
                            else
                            {
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                AlarmAdd(ALARM_CODE.PLC_MAIN_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.TRAY_UP:
                            if (swSeqDelay.ElapsedMilliseconds > 1000)
                            {
                                /*
                                Byte Tray_Type_Check = 0;
                                Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType1 ? 1 : 0) << 2);
                                Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType2 ? 1 : 0) << 1);
                                Tray_Type_Check |= (Byte)((plc.PLC_Input.pre.TrayType3 ? 1 : 0) << 0);
                                status.tray_type = (SENSOR_CHECK_TRAY_TYPE)Tray_Type_Check;
                                */
                                FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_UP);
                                status.op_seq_check = OPERATION_SEQUENCE_CHECK.TRAY_UP_CHECK;
                                swPlcProcessCheck.Restart();
                                swSeqDelay.Stop();

                                process_state = SEQ_STATE.TrayUp;
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.TRAY_UP_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.TrayUpTimeOut)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_UP_CHECK))
                                {
                                    swPlcProcessCheck.Stop();
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.DONE;
                                    if (plc.PLC_Motor_Drive_Value.MovePosIndex == 2)
                                    {
                                        _NozzleCount++; // 24.09.10 Maint, Production mode/Cell Tray Up Check true - Nozzle Count 증가 - yth
                                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_NozzleCount, _NozzleCount);
                                    }
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_MOVE_TIMEOUT, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.VENT_CLOSE:
                     
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.VENT_CLOSE_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VENT_CLOSE_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN;
                                }
                            }
                            else
                            {
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                AlarmAdd(ALARM_CODE.PLC_VENT_CONTROL_ERROR, 0, DateTime.Now);
                                swPlcProcessCheck.Stop();
                            }
                            break;

                        case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN:
                            FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN);
                            status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN_CHECK;
                            swPlcProcessCheck.Restart();
                            break;

                        case OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_OPEN_CHECK:
                            if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.PLCProcessTimout)
                            {
                                if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN_CHECK) && FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.DETECT_WRONG_CHECK))
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.ALIGN_SIDE_FW;
                                }
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_VACUUM_CONTROL_ERROR, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                swPlcProcessCheck.Stop();
                            }
                            break;



                        case OPERATION_SEQUENCE_CHECK.DONE:
                            Debug.WriteLine(OPERATION_SEQUENCE_CHECK.DONE.ToString()+"alarm cnt=" + plc.PLC_Alarm.AlarmCount.ToString());
                            bool ch_error = plc.PLC_Alarm.AlarmCount > 0 ? true : false;
                            /*for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                            {
                                if (box.mnt.ch[i].error_code > 0) ch_error = true;
                            }*/
                            
                            if (!ch_error)
                            {
                                status.leakage_check_seq = LEAKAGE_CHECK_SEQ.NONE;
                                status.starting_seq = STARTING_STATE.HV_ON;
                                StateChanged(ref status, CURRENT_STATE.STARTING);
                            }
                            else
                            {
                                AlarmAdd(ALARM_CODE.PLC_SBC_ALARM_OCCUR, 0, DateTime.Now);
                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                            }
                            break;
                    }
                    break;

                case CURRENT_STATE.STARTING:
                    {
                        //시작 준비 채널(PLC 센서, 한계 스위치에서 "셀 연결"을 기다립니다)
                        //SBC가 사전 점검을 수행합니다.
                        //온도 제어가 실행 중입니다.
                        //누설 점검이 수행됩니다(프리차지).

                        //base.sbc_client.Fan_Control(FAN_CONTROL,false);

                        StateChangeReq(ref status);
                        if (plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            switch(status.starting_seq)
                            {
                                case STARTING_STATE.HV_ON:
                                    if (StateChanging(ref status))
                                    {
                                        FA3_Control_Command(ref status, CONTROL_COMMAND.HV_POWER_ON);
                                        swPlcProcessCheck.Restart();
                                    }
                                    status.starting_seq = STARTING_STATE.LEAK_CHECK;
                                    break;
                                case STARTING_STATE.LEAK_CHECK:
                                    process_state = SEQ_STATE.LeakageCheck;
                                    LeakageCheckSeq(ref status);
                                    if (status.leakage_check_seq == LEAKAGE_CHECK_SEQ.COMPLETE)
                                    {
                                        status.starting_seq = STARTING_STATE.WIRE_CHECK;
                                    }
                                    break;
                                case STARTING_STATE.WIRE_CHECK:
                                    if (!use_idle_run && (status.tray_type == SENSOR_CHECK_TRAY_TYPE.Production_Tray))
                                    {
                                        bool wire_check_error = false;
                                        for (int i = 0; i < box.wire.ch.Length; i++)
                                        {
                                            if (box.wire.ch[i].plus > 2500)
                                            {//범위를 벗어 났을경우
                                                wire_check_error = true;
                                            }
                                            if (box.wire.ch[i].minus > 2500)
                                            {
                                                wire_check_error = true;
                                            }
                                        }
                                        if(!wire_check_error) status.starting_seq = STARTING_STATE.FAN_ON;
                                        else
                                        {
                                            AlarmAdd(ALARM_CODE.SBC_WIRE_CHECK_ERROR, 0, DateTime.Now);
                                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                                        }    
                                    }
                                    else status.starting_seq = STARTING_STATE.FAN_ON;
                                    break;

                                case STARTING_STATE.FAN_ON:
                                    string result_str = base.sbc_client.Fan_IndexControl((int)FAN_CONTROL_INDEX.ON, 0);
                                    if (result_str.CompareTo("SUCCESS") == 0)
                                    {
                                        status.starting_seq = STARTING_STATE.ALARM_CHECK;
                                    }
                                    else
                                    {
                                        AlarmAdd(ALARM_CODE.SBC_FAN_CONTROL_FAIL, 0, DateTime.Now);
                                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                                    }

                                    break;
                                case STARTING_STATE.ALARM_CHECK:
                                    if ((plc.PLC_Alarm.AlarmCount == 0))
                                    {
                                        status.starting_seq = STARTING_STATE.HV_ON_CHECK;
                                        swPlcProcessCheck.Restart();
                                    }
                                    else
                                    {
                                        AlarmAdd(ALARM_CODE.PLC_ALARM_CHECK_OCCUR, 0, DateTime.Now);
                                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                                    }
                                    break; 
                                case STARTING_STATE.HV_ON_CHECK:
                                    bool hv_ready = true;

                                    process_state = SEQ_STATE.ProcessRun;
                                    if (SettingInfoClass.HVVoltageCheckEnable)
                                    {
                                        for (int i = 0; i < box.mnt.hv_status.Length; i++)
                                        {
                                            if (cell_sel[0 + (i * 8)] ||
                                                cell_sel[1 + (i * 8)] ||
                                                cell_sel[2 + (i * 8)] ||
                                                cell_sel[3 + (i * 8)] ||
                                                cell_sel[4 + (i * 8)] ||
                                                cell_sel[5 + (i * 8)] ||
                                                cell_sel[6 + (i * 8)] ||
                                                cell_sel[7 + (i * 8)])
                                            {
                                                if (box.mnt.hv_status[i].status != (byte)HV_STATUS_INDEX.Run)
                                                    hv_ready = false;
                                            }

                                        }

                                        if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.SBCHVReadyTimout)
                                        {
                                            if (hv_ready)
                                            {
                                                status.starting_seq = STARTING_STATE.RUN_CHECK;
                                            }
                                        }
                                        else
                                        {
                                            AlarmAdd(ALARM_CODE.SBC_HV_READY_TIMEOUT, 0, DateTime.Now);
                                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                                        }
                                    }
                                    else status.starting_seq = STARTING_STATE.RUN_CHECK;
                                    break;
                                case STARTING_STATE.RUN_CHECK:
                                    switch (status.tray_type)
                                    {
                                        case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                                            {
                                                string cellsel = string.Empty;
                                                for (int i = 0; i < cell_sel.Length; i++)
                                                {
                                                    if (cell_sel[i])
                                                    {
                                                        if (cellsel.Length > 0) cellsel += "," + (i + 1).ToString();
                                                        else cellsel += (i + 1).ToString();
                                                    }
                                                }
                                                    
                                                if (base.sbc_client.Run(cellsel, mes_info.CellID).CompareTo("SUCCESS") == 0) // 충전 시작 피드백
                                                {
                                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                    StateChanged(ref status, CURRENT_STATE.EXECUTE);
                                                }
                                                else
                                                {
                                                    AlarmAdd(ALARM_CODE.SBC_RUN_COMMAND_ERROR, 0, DateTime.Now);
                                                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                                    StateChanged(ref status, CURRENT_STATE.STOPPING);
                                                }
                                            }
                                            break;
                                        case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                                            string ch_enable = string.Empty;
                                            for (int i = 0; i < cell_sel.Length; i++)
                                            {
                                                if (cell_sel[i])
                                                {
                                                    if (ch_enable.Length > 0)
                                                        ch_enable += "," + (i + 1).ToString();
                                                    else ch_enable += (i + 1).ToString();
                                                }
                                            }
                                            switch (maint_cali_state)
                                            {
                                                case MAINT_CALI_STATE.CAL_CHECK:
                                                case MAINT_CALI_STATE.CAL:
                                                case MAINT_CALI_STATE.CHECK:
                                                    {
                                                        string retstr = base.sbc_client.calibrationControl((int)maint_cali_state, ch_enable, Program.calSetting.chargeIndex, base.cell_id, Program.calSetting.useCurrRange, Program.calSetting.remesureCnt, Program.calSetting.multiMode);
                                                        if (retstr.CompareTo("SUCCESS") == 0)
                                                        {
                                                            LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                            StateChanged(ref status, CURRENT_STATE.EXECUTE);
                                                        }
                                                        else
                                                        {
                                                            AlarmAdd(ALARM_CODE.SBC_CALIBRATION_COMMAND_ERROR, 0, DateTime.Now);
                                                            LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                                                        }
                                                    }
                                                    break;
                                                case MAINT_CALI_STATE.NONE:
                                                    {
                                                        if (CalibrationStart()) // 충전 시작 피드백
                                                        {
                                                            LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                            StateChanged(ref status, CURRENT_STATE.EXECUTE);
                                                        }
                                                        else
                                                        {
                                                            AlarmAdd(ALARM_CODE.SBC_CALIBRATION_COMMAND_ERROR, 0, DateTime.Now);
                                                            LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                                                        }
                                                    }
                                                    break;
                                            }
                                            break;
                                        case SENSOR_CHECK_TRAY_TYPE.Setting_Jig:
                                            StateChanged(ref status, CURRENT_STATE.COMPLETING);
                                            break;
                                    }
                                    break;
                            }
                        }
                        else if (plc.PLC_Alarm.AlarmCount > 0)    // 중단 에러 추가해야함
                        {
                            AlarmAdd(ALARM_CODE.PLC_SBC_ALARM_OCCUR, 0, DateTime.Now);
                            StateChanging(ref status);
                            StateChanged(ref status, CURRENT_STATE.STOPPING);
                        }
                     

                        //전환
                        //실행 상태로 진입(시작 명령 실행)
                        //PLC로부터 측정 위치에 도달했음을 알리는 신호를 SBC가 수신합니다.
                        //사전 점검이 완료되고 프로세스가 시작되었음을 피드백으로 SBC가 보냅니다.
                        //파워 모듈 피드백이 성공적으로 실행됨
                        //정지 상태로 전환:
                        //오류가 발생하여 프로세스를 시작할 수 없는 경우 정지 상태로 전환합니다.
                    }
                    break;

                //상태를 정상으로 되돌리기
                //프로세스를 재개하라는 명령입니다.
                case CURRENT_STATE.EXECUTE:
                    //프로세스 실행(전원 모듈에 의해 수행)

                    StateChangeReq(ref status);
                    bool Holding_Check = false;
                    int Holding_count = 0;

                    StateChanging(ref status);

                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)   // ALL CHANNEL STOP
                    {
                        if (box.mnt.ch[i].error_code > 0)
                        {
                            Holding_count++;
                        }

                        // 중지 알람 발생시
                        if (box.mnt.ch[i].error_code == 9 || box.mnt.ch[i].error_code == 12 || box.mnt.ch[i].error_code == 13 || box.mnt.ch[i].error_code == 15
                            || box.mnt.ch[i].error_code == 16 || box.mnt.ch[i].error_code == 19 || box.mnt.ch[i].error_code == 20 || box.mnt.ch[i].error_code == 81
                            || box.mnt.ch[i].error_code == 82 || box.mnt.ch[i].error_code == 83 || box.mnt.ch[i].error_code == 84 || box.mnt.ch[i].error_code == 85
                            || box.mnt.ch[i].error_code == 86 || box.mnt.ch[i].error_code == 87 || box.mnt.ch[i].error_code == 88 || box.mnt.ch[i].error_code == 89
                            || box.mnt.ch[i].error_code == 90 || box.mnt.ch[i].error_code == 91 || box.mnt.ch[i].error_code == 92 || box.mnt.ch[i].error_code == 93
                            || box.mnt.ch[i].error_code == 94 || box.mnt.ch[i].error_code == 95 || box.mnt.ch[i].error_code == 161 || box.mnt.ch[i].error_code == 165
                            || box.mnt.ch[i].error_code == 166 || box.mnt.ch[i].error_code == 167 || box.mnt.ch[i].error_code == 169 || box.mnt.ch[i].error_code == 170
                            || box.mnt.ch[i].error_code == 171 || box.mnt.ch[i].error_code == 172 || box.mnt.ch[i].error_code == 173 || box.mnt.ch[i].error_code == 174
                            || box.mnt.ch[i].error_code == 175 || box.mnt.ch[i].error_code == 176 || box.mnt.ch[i].error_code == 177 || box.mnt.ch[i].error_code == 178
                            || box.mnt.ch[i].error_code == 183 || box.mnt.ch[i].error_code == 184 || box.mnt.ch[i].error_code == 185 || box.mnt.ch[i].error_code == 186
                            || box.mnt.ch[i].error_code == 186 || box.mnt.ch[i].error_code == 189)
                        {
                            Holding_Check = true;
                        }
                    }

                    if (Holding_count == 72 || box.mnt.basic_error > 0 || box.mnt.state == (byte)CURRENT_STATE.HELD)
                    {
                        Holding_Check = true;
                    }
                    /*
                    //전원 관련 알람 발생 시, 확인필요
                    if (!base.sbc_connected || (plc.PLC_Alarm.AlarmCount > 0))
                    {
                        Suspending_Check = true;
                    }

                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)   // 진공 에러
                    {
                        if (box.mnt.ch[i].error_code == 113 || box.mnt.ch[i].error_code == 114) // (OP18, OP19(진공) ERROR 발생 시)
                        {
                            Suspending_Check = true;
                        }
                    }*/


                    if (Holding_Check) StateChanged(ref status, CURRENT_STATE.HOLDING);
                    else
                    {
                        if (box.mnt.state == (byte)CURRENT_STATE.COMPLETE) // Process Complete 시
                        {
                            bool success = false;
                            
                            switch (status.tray_type)
                            {
                                case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                                    success = true;
                                    break;
                                case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                                    success = true;
                                    /*
                                    string result_str = base.sbc_client.calibrationApply((int)CaliApply.Apply);
                                    if (result_str.CompareTo("SUCCESS") == 0)
                                    {
                                        success = true; 
                                    }
                                    else
                                    {
                                        AlarmAdd(ALARM_CODE.SBC_CALIBRATION_APPLY_ERROR, 0, DateTime.Now);
                                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Maint Process - Charge Start Feedback Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                                        StateChanged(ref status, CURRENT_STATE.HOLDING);
                                    }
                                    */
                                    break;
                            }
                            if(success)
                            {
                                process_state = SEQ_STATE.ProcessEnd;
                                base.mes_info.State = MES_STATE.NONE;
                                base.mes_info.RetryCount = 0;
                                MESReqSeq = MES_REQUEST_SEQ.NONE;       //홀더 인증 초기화


                                if ((status.tray_type == SENSOR_CHECK_TRAY_TYPE.Calibration_Tray) && maint_cali_manual)
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.DONE;
                                }
                                else
                                {
                                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.Vacuum_ALL_LANE_CLOSE;
                                }
                                swPlcProcessCheck.Restart();
                                StateChanged(ref status, CURRENT_STATE.COMPLETING);
                            }
                        }
                    }

                    //Holding 상태로 전환되는 조건:
                    //내부 장애로 모든 채널이 중지됨.
                    //모든 채널이 완료되기 전에 파워 모듈이 프로세스를 일시 중지함(예: 파워 모듈 꺼짐).
                    //모든 채널을 중지시키는 알람이 활성화됨(예: 연기 센서, 긴급 정지).
                    //셀이 충전 또는 방전을 중지시키는 알람이 있으면 a운영자는 알람을 해제하여 프로세스를 재개할지 여부를 결정하거나 알람을 유지하고 프로세스를 계속하지 않을지 결정할 수 있습니다. 트레이의 프로세스는 완료될 때까지 계속됩니다.
                    //지연 시간을 최소화하기 위해 경고를 검토하고 자동으로 인식 및 확인할 수 있는 경고를 확인합니다.
                    //내부 경고(예: 연기 센서, 긴급 정지, 고온) (경고 목록 참조)

                    //Suspending 상태로 전환:
                    //작동 중에 압축 건조 공기(CDA)가 부족함.
                    //작동 중에 진공 공급이 충분하지 않음.
                    //전원 공급이 꺼지면 기계가 중단 상태로 전환됩니다.
                    //공기 공급이 차단된 경우 프로세스가 완료되고 전환이 완료될 때까지 Suspend로만 이동합니다.
                    //FCS와 SBC 간의 통신 손실(검토 중)(시간 제한)

                    //Completing 상태로 전환:
                    //프로세스 완료됨.
                    //파워 모듈이 FCS에 Completing 상태를 전송함(FCS는 모든 셀이 프로세스를 완료할 때까지 기다립니다).
                    break;

                case CURRENT_STATE.STOPPING:
                    //프로세스 중지
                    //• FCS는 PLC에 "셀 연결 끊기" 명령을 보냅니다.
                    //• PLC는 "셀 연결 해제" 피드백을 보냅니다.

                    StateChangeReq(ref status);
                    JigReset(ref status);

                    // 프로세스를 재개할 수 없습니다
                    break;
                case CURRENT_STATE.ABORTING:
                    //화재 경보dj
                    //• 전원 꺼짐(400V)
                    //• 셀 연결 해제
                    //• 화재 진압 시작
                    //• 화재 발생 정보를 트레이 / WMS 및 MES에 전송
                    //• 일정 시간 후 연기 배출 팬 시작
                    //MES 명령 중단
                    //• 프로세스 중지
                    //• 파워 모듈 정지
                    //• FCS가 PLC에 "셀 연결 해제" 명령을 보냅니다.
                    //• PLC가 "셀 연결 해제됨" 피드백을 보냅니다.

                    //모든 상태들에 if(MES 명령 중단 || 화재 경보 발생)
                    //  { ABORTING으로 상태 변화) 추가


                    //• 화재 진압 기능 완료
                    //• 대기
                    break;
                case CURRENT_STATE.ABORTED:
                    //• FCS가 WMS에 "trade out" 요청을 전송합니다.
                    //• FCS가 / traceability - information / pris - cell - processed - v2를 호출합니다.
                    //• 챔버가 비워질 때까지 대기합니다.
                    //명령 클리어를 기다립니다.

                    if (plc.PLC_Input.pre.TrayDetectIn && plc.PLC_Input.pre.TrayDetectOut)
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.CLEARING);
                    }

                    //PLC가 "트레이 위치 이탈" 피드백을 보냅니다
                    //= 챔버가 비어 있음
                    //수동 점검
                    //수동 클리어 명령
                    break;

                case CURRENT_STATE.CLEARING:
                    //System reset

                    //All systems OK
                    break;

                case CURRENT_STATE.HOLDING:
                    //• 파워 모듈이 꺼짐(연결 유지할 필요 없음)
                    //• 내부 장애로 인해 모든 채널이 중지됨
                    //• 모든 채널이 완료되기 전에 파워 모듈이 프로세스를 일시 중지함(예: 파워 모듈 꺼짐)
                    //• 모든 채널을 중지시키는 알람이 활성화됨(예: 연기 센서, 긴급 정지)
                    //• 셀이 충전 또는 방전을 중지시키는 알람이 있으면 운영자는 알람을 해제하여 프로세스를 재개할지 여부를 결정하거나 알람을 유지하고 프로세스를 계속하지 않을지 결정할 수 있습니다. 트레이의 프로세스는 완료될 때까지 계속됩니다.
                    //• 경고를 검토하고 어떤 경고가 자동으로 인식되고 자동으로 확인될 수 있는지 확인하여 프로세스 완료 지연을 최소화합니다.
                    //• FCS가 PLC에 "셀 연결 해제" 명령을 보냅니다.
                    //• PLC가 "셀 연결 해제됨" 피드백을 보냅니다.
                    //• 프로세스 일시 중지

                    if (sbc_client != null) sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.HELD);
                    break;
                //•	Process paused

                case CURRENT_STATE.HELD:
                    //Wait state

                    //StateChangeReq(ref status);
                    //StateChanging(ref status);
                    //StateChanged(ref status, CURRENT_STATE.UNHOLDING);

                    //상태를 정상으로 되돌리기
                    //프로세스를 재개하라는 명령입니다.
                    break;

                case CURRENT_STATE.UNHOLDING:

                    //• FCS는 "셀 연결" 명령을 PLC로 보냅니다.
                    //• PLC는 "셀 연결" 피드백을 보냅니다.
                    //resume 프로세스

                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.EXECUTE);
                    break;


                //• 프로세스 실행 피드백
                case CURRENT_STATE.SUSPENDING:

                    //• 작동 중에 충분하지 않은 압축 건조 공기(CDA).
                    //• 작동 중에 충분하지 않은 진공 공급.
                    //• FCS와 SBC 간의 통신 손실
                    //셀 / 채널 경보(일시 중지됨)
                    //• 프로세스를 일시 중지시킬 수 있는 모든 외부 조건.
                    //• FCS가 PLC에 "셀 연결 해제" 명령을 보냅니다.
                    //• PLC가 "셀 연결 해제됨" 피드백을 보냅니다.
                    //• 프로세스 일시 중지

                    if (sbc_client != null) sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.SUSPENDED);
                    break;
                //Process paused

                case CURRENT_STATE.SUSPENDED:
                    //Wait state
                    // if(사용자 UI버튼 UNHOLD 클릭 시)
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.UNSUSPENDING);
                        break;
                    }

                case CURRENT_STATE.UNSUSPENDING:

                    //• FCS는 "셀 연결" 명령을 PLC로 보냅니다.
                    //• PLC는 "셀 연결" 피드백을 보냅니다.
                    //resume 프로세스
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.EXECUTE);

                    //• 프로세스 실행 피드백
                    break;

                case CURRENT_STATE.COMPLETING:

                    //FCS는 PLC에 "셀 연결 끊기" 명령을 보냅니다.
                    //PLC는 "셀 연결 해제" 피드백을 보냅니다.
                    //SBC는 프로세스 데이터를 FCS로 보냅니다.
                    //FCS는 / traceability - information / pris - cell - processed - v2를 호출합니다.

                    //완전한 상태로 들어가기
                    //축이 Home 위치로 이동하고 PLC의 Home Bit가 On인 경우

                    StateChangeReq(ref status);

                    JigReset(ref status);
                    break;

                case CURRENT_STATE.COMPLETE:
                    //FCS는 FMS에게 트레이를 가져가도록 요청합니다.
                    //FMS는 스태커 크레인을 위한 작업을 생성합니다.
                    //스태커 크레인이 접근하고 챔버 X가 셔터를 엽니다.
                    //스태커 크레인이 트레이를 제거합니다. FCS는 / traceability - information / movement - product - oufed를 호출합니다.
                    //챔버가 비워질 때까지 기다립니다.
                    StateChangeReq(ref status);
                    if (plc.PLC_Input.pre.ServoTrayZaxisHome)
                    {
                        StateChanging(ref status);
                        if (use_idle_run)
                            StateChanged(ref status, CURRENT_STATE.RESETTING);
                        else
                        {

                            process_state = SEQ_STATE.WaitingforJigOpen;
                            if (plc.PLC_Input.pre.TrayDetectIn && plc.PLC_Input.pre.TrayDetectOut)
                            {
                                process_state = SEQ_STATE.WaitingForTrayOut;
                                StateChanged(ref status, CURRENT_STATE.RESETTING);     // 완료 후 RESETTING으로
                            }
                        }
                    }
                    if (plc.PLC_Alarm.AlarmCount > 0) // 알람 NG 체크 다시 봐야 할듯
                    {
                        AlarmAdd(ALARM_CODE.PLC_ALARM_CHECK_OCCUR, 0, DateTime.Now); 
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                    }
                    //PLC는 "트레이가 제 위치에 있지 않음" 피드백을 보냅니다.
                    //FCS는 스태커 크레인에서 운반된 트레이를 받습니다.
                    //챔버가 비어 있습니다
                    break;
            }
        }

        private int MES_TEST_type = 0; // 0:holder, 1: recipe, 2:trace // test
        private void FA3_ManualProc(ref ProcessStatus status,ref StressTestData stress)
        {
            switch (status.cmd)
            {
                case OPERATION_COMMAND.START:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Manual Process - (Start), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);

                    string ch_enable = string.Empty;
                    for (int i = 0; i < cell_sel.Length; i++)
                    {
                        if (cell_sel[i])
                        {
                            if (ch_enable.Length > 0)
                                ch_enable += "," + (i + 1).ToString();
                            else ch_enable += (i + 1).ToString();
                        }
                    }

                    for(int i=0;i< box.mnt.ch.Length;i++)
                    {
                        box.mnt.ch[i].error_code = 0;
                    }

                    base.sbc_client.RecipeWrite(Box.recipe.rcpinfo, ch_enable);

                    if (base.sbc_client.Run(ch_enable, mes_info.CellID).CompareTo("SUCCESS") == 0) // 충전 시작 피드백
                    {
                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Manual Process - Charge Start Feedback Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                        StateChanged(ref status, CURRENT_STATE.EXECUTE);
                    }
                    else StateChanged(ref status, CURRENT_STATE.HELD);
                    break;

                case OPERATION_COMMAND.HOLD:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Manual Process - (Hold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);

                    base.sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
                    StateChanged(ref status, CURRENT_STATE.UNHOLDING);
                    break;

                case OPERATION_COMMAND.UNHOLD:

                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Manual Process - (UnHold), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    base.sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE_TO_START);
                    StateChanged(ref status, CURRENT_STATE.EXECUTE);
                    break;

                case OPERATION_COMMAND.STOP:

                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Manual Process - (Stop), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    //base.sbc_client.Stop();
                    //Job_Init(base.floor);
                    StateChanged(ref status, CURRENT_STATE.STOPPED);
                    break;

                case OPERATION_COMMAND.RESET:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Manual Process - (Reset), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    StateChanged(ref status, CURRENT_STATE.RESETTING);
                    break;

                case OPERATION_COMMAND.NEXT:
                    LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Manual Process - (Next), ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.HIGH);
                    base.sbc_client.StartControl((int)SBC_CONTROL_CMD.NEXT);
                    break;

                case OPERATION_COMMAND.CAL_START_CALPCHECK:
                    if (Program.calSetting.ch.Length > 0)
                    {
                        ch_enable = string.Empty;
                        for (int i = 0; i < cell_sel.Length; i++)
                        {
                            if (cell_sel[i])
                            {
                                if (ch_enable.Length > 0)
                                    ch_enable += "," + (i + 1).ToString();
                                else ch_enable += (i + 1).ToString();
                            }
                        }

                        string result_str = base.sbc_client.calibrationControl(Program.calSetting.controlOption, ch_enable, Program.calSetting.chargeIndex, base.cell_id, Program.calSetting.useCurrRange, Program.calSetting.remesureCnt, Program.calSetting.multiMode);
                        if (result_str.CompareTo("SUCCESS") == 0)
                        {
                            GlobalFunctionClass.PopupSuccess("Calibration Start Success");
                        }
                        else GlobalFunctionClass.PopupWarning("Calibration Start Fail(" + result_str + ")");
                    }
                    else
                    {
                        GlobalFunctionClass.PopupWarning("Select Channel Fail");
                    }
                    break;

                case OPERATION_COMMAND.CAL_START_CAL:
                    if (Program.calSetting.ch.Length > 0)
                    {
                        ch_enable = string.Empty;
                        for (int i = 0; i < cell_sel.Length; i++)
                        {
                            if (cell_sel[i])
                            {
                                if (ch_enable.Length > 0)
                                    ch_enable += "," + (i + 1).ToString();
                                else ch_enable += (i + 1).ToString();
                            }
                        }

                        string result_str = base.sbc_client.calibrationControl(Program.calSetting.controlOption, ch_enable, Program.calSetting.chargeIndex, base.cell_id, Program.calSetting.useCurrRange, Program.calSetting.remesureCnt, Program.calSetting.multiMode);
                        if (result_str.CompareTo("SUCCESS") == 0)
                        {
                            GlobalFunctionClass.PopupSuccess("Calibration Start Success");
                        }
                        else GlobalFunctionClass.PopupWarning("Calibration Start Fail(" + result_str + ")");
                    }
                    else
                    {
                        GlobalFunctionClass.PopupWarning("Select Channel Fail");
                    }
                    break;

                case OPERATION_COMMAND.CAL_START_CHECK:
                    if (Program.calSetting.ch.Length > 0)
                    {
                        ch_enable = string.Empty;
                        for (int i = 0; i < cell_sel.Length; i++)
                        {
                            if (cell_sel[i])
                            {
                                if (ch_enable.Length > 0)
                                    ch_enable += "," + (i + 1).ToString();
                                else ch_enable += (i + 1).ToString();
                            }
                        }
                        string result_str = base.sbc_client.calibrationControl(Program.calSetting.controlOption, ch_enable, Program.calSetting.chargeIndex, base.cell_id, Program.calSetting.useCurrRange, Program.calSetting.remesureCnt, Program.calSetting.multiMode);
                        if (result_str.CompareTo("SUCCESS") == 0)
                        {
                            GlobalFunctionClass.PopupSuccess("Calibration Start Success");
                        }
                        else GlobalFunctionClass.PopupWarning("Calibration Start Fail(" + result_str + ")");
                    }
                    else
                    {
                        GlobalFunctionClass.PopupWarning("Select Channel Fail");
                    }
                    break;
                case OPERATION_COMMAND.STRESS_TEST_ALIGN:
                    switch (StressTestAlignData.state)
                    {
                        case STRESS_TEST_STATE.STOP:
                            stress.align.delay.Stop();
                            stress.align.sw.Stop();
                            status.stress_align = false;
                            break;
                        case STRESS_TEST_STATE.START:
                            stress.align.cnt = 0;
                            stress.align.state = false;
                            stress.align.set_type = StressTestAlignData.set_type;
                            stress.align.set_delay_milli = StressTestAlignData.set_delay_milli;
                            stress.align.set_min = StressTestAlignData.set_min;
                            stress.align.set_cnt = StressTestAlignData.set_cnt;
                            stress.align.set_timeout_sec = StressTestAlignData.set_timeout_sec;
                            
                            stress.align.timeout.Restart();
                            stress.align.delay.Restart();
                            stress.align.sw.Restart();
                            status.stress_align = true;
                            break;
                        case STRESS_TEST_STATE.PAUSE_TO_START:
                            stress.align.delay.Start();
                            stress.align.sw.Start();
                            status.stress_align = true;
                            break;
                        case STRESS_TEST_STATE.PAUSE:
                            stress.align.delay.Stop();
                            stress.align.sw.Stop();
                            status.stress_align = false;
                            break;
                    }
                    break;
                case OPERATION_COMMAND.STRESS_TEST_CAL:
                    switch (StressTestCalData.state)
                    {
                        case STRESS_TEST_STATE.STOP:
                            stress.cal.delay.Stop();
                            stress.cal.sw.Stop();
                            status.stress_cal = false;
                            break;
                        case STRESS_TEST_STATE.START:
                            stress.cal.cnt = 0;
                            stress.cal.state = false;
                            stress.cal.set_type = StressTestCalData.set_type;
                            stress.cal.set_delay_milli = StressTestCalData.set_delay_milli;
                            stress.cal.set_min = StressTestCalData.set_min;
                            stress.cal.set_cnt = StressTestCalData.set_cnt;
                            stress.cal.set_timeout_sec = StressTestCalData.set_timeout_sec;
                            stress.cal.timeout.Restart();
                            stress.cal.delay.Restart();
                            stress.cal.sw.Restart();
                            status.stress_cal = true;
                            break;

                        case STRESS_TEST_STATE.PAUSE_TO_START:
                            stress.cal.delay.Start();
                            stress.cal.sw.Start();
                            status.stress_cal = true;
                            break;
                        case STRESS_TEST_STATE.PAUSE:
                            stress.cal.delay.Stop();
                            stress.cal.sw.Stop();
                            status.stress_cal = false;
                            break;
                    }
                    break;
                case OPERATION_COMMAND.STRESS_TEST_LIFT:
                    switch (StressTestLiftData.state)
                    {
                        case STRESS_TEST_STATE.STOP:
                            stress.lift.delay.Stop();
                            stress.lift.sw.Stop();
                            status.stress_lift = false;
                            break;
                        case STRESS_TEST_STATE.START:
                            stress.lift.cnt = 0;
                            stress.lift.state = false;
                            stress.lift.set_type = StressTestLiftData.set_type;
                            stress.lift.set_delay_milli = StressTestLiftData.set_delay_milli;
                            stress.lift.set_min = StressTestLiftData.set_min;
                            stress.lift.set_cnt = StressTestLiftData.set_cnt;
                            stress.lift.set_timeout_sec = StressTestLiftData.set_timeout_sec;
                            stress.lift.timeout.Restart();
                            stress.lift.delay.Restart();
                            stress.lift.sw.Restart();
                            status.stress_lift = true;
                            break;

                        case STRESS_TEST_STATE.PAUSE_TO_START:
                            stress.shutter.delay.Start();
                            stress.shutter.sw.Start();
                            status.stress_lift = true;
                            break;
                        case STRESS_TEST_STATE.PAUSE:
                            stress.shutter.delay.Stop();
                            stress.shutter.sw.Stop();
                            status.stress_lift = false;
                            break;
                    }
                    break;
                case OPERATION_COMMAND.STRESS_TEST_SHUTTER:
                    switch (StressTestShutterData.state)
                    {
                        case STRESS_TEST_STATE.STOP:
                            stress.shutter.delay.Stop();
                            stress.shutter.sw.Stop();
                            status.stress_shutter = false;
                            break;
                        case STRESS_TEST_STATE.START:
                            stress.shutter.cnt = 0;
                            stress.shutter.state = false;
                            stress.shutter.set_type = StressTestShutterData.set_type;
                            stress.shutter.set_delay_milli = StressTestShutterData.set_delay_milli;
                            stress.shutter.set_min = StressTestShutterData.set_min;
                            stress.shutter.set_cnt = StressTestShutterData.set_cnt;
                            stress.shutter.set_timeout_sec = StressTestShutterData.set_timeout_sec;
                            stress.shutter.timeout.Restart();
                            stress.shutter.delay.Restart();
                            stress.shutter.sw.Restart();
                            status.stress_shutter = true;
                            break;

                        case STRESS_TEST_STATE.PAUSE_TO_START:
                            stress.shutter.delay.Start();
                            stress.shutter.sw.Start();
                            status.stress_shutter = true;
                            break;
                        case STRESS_TEST_STATE.PAUSE:
                            stress.shutter.delay.Stop();
                            stress.shutter.sw.Stop();
                            status.stress_shutter = false;
                            break;
                    }
                    break;
                case OPERATION_COMMAND.STRESS_TEST_DEMPER:
                    switch (StressTestDamperData.state)
                    {
                        case STRESS_TEST_STATE.STOP:
                            stress.damper.delay.Stop();
                            stress.damper.sw.Stop();
                            status.stress_damper = false;
                            break;
                        case STRESS_TEST_STATE.START:
                            stress.damper.cnt = 0;
                            stress.damper.state = false;
                            stress.damper.set_type = StressTestDamperData.set_type;
                            stress.damper.set_delay_milli = StressTestDamperData.set_delay_milli;
                            stress.damper.set_min = StressTestDamperData.set_min;
                            stress.damper.set_cnt = StressTestDamperData.set_cnt;
                            stress.damper.set_timeout_sec = StressTestDamperData.set_timeout_sec;
                            stress.damper.timeout.Restart();
                            stress.damper.delay.Restart();
                            stress.damper.sw.Restart();
                            status.stress_damper = true;
                            break;

                        case STRESS_TEST_STATE.PAUSE_TO_START:
                            stress.damper.delay.Start();
                            stress.damper.sw.Start();
                            status.stress_damper = true;
                            break;
                        case STRESS_TEST_STATE.PAUSE:
                            stress.damper.delay.Stop();
                            stress.damper.sw.Stop();
                            status.stress_damper = false;
                            break;
                    }
                    break;
#if true
                    // Manual Test
                case OPERATION_COMMAND.MES_HOLDER_MANUAL_TEST:
                    {
                        MES_TEST_type = 0;
                        base.mes_info.State = MES_STATE.NONE;
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                        status.mes_test = true; // test
                    }
                    break;
                case OPERATION_COMMAND.MES_RECIPE_MANUAL_TEST:
                    {
                        MES_TEST_type = 1;
                        base.mes_info.State = MES_STATE.NONE;
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                        status.mes_test = true; // test

                    }
                    break;
                case OPERATION_COMMAND.MES_TRACE_MANUAL_TEST:
                    {
                        MES_TEST_type = 2;
                        base.mes_info.State = MES_STATE.NONE;
                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                        status.mes_test = true; // test
                    }
                    break;
#endif
            }

            StressTest(ref status, ref stress);

#if true //test traceability, holder, recipe
            CURRENT_STATE box_state = (CURRENT_STATE)box.mnt.state;
            
            //base.mes_info.State = MES_STATE.RESPONSE;
            if (box_state != status.manual_current_state)
            {
                if((status.manual_current_state== CURRENT_STATE.EXECUTE) &&(box_state == CURRENT_STATE.COMPLETE))
                {
                    base.mes_info.State = MES_STATE.NONE;
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
                    status.mes_test = true;
                    swPlcProcessCheck.Restart();
                    MES_TEST_type = 2;
                }
                status.manual_current_state = box_state;
            }

            if(status.mes_test)
            {
                //if (swPlcProcessCheck.ElapsedMilliseconds < SettingInfoClass.MES_Trace_Timeout)
                {
                    switch (MES_TEST_type) // 0:holder, 1: recipe, 2:trace
                    {
                        case 0: // holder
                            {
                                switch (status.op_seq_check)
                                {
                                    case OPERATION_SEQUENCE_CHECK.NONE:
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                                        swPlcProcessCheck.Restart();
                                        status.mes_uuid_not_refresh = false;
                                        status.retry_cnt = 0;
                                        break;
                                    case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                                        switch (base.mes_info.State)
                                        {
                                            case MES_STATE.NONE:
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Start, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                base.mes_info.State = MES_STATE.REQUEST;
                                                base.mes_info.SelCh = string.Empty;
                                                base.mes_info.holderResultFail = false;
                                                base.mes_info.RunCellCnt = 0;
                                                Array.Clear(base.mes_info.CellID, 0, GlobalClass.MAX_CHANNEL);
                                                Array.Clear(base.mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
                                                //++base.mes_info.Holder_Attemp;
                                                base.MESResponseQueue.Clear();
                                                QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.HOLDER_AUTHORIZATION);
                                                base.mes_info.State = MES_STATE.RESPONSE;
                                                break;
                                            case MES_STATE.RESPONSE:
                                                //response
                                                if (base.MESResponseQueue.Count > 0)
                                                {
                                                    if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.HOLDER_AUTHORIZATION))
                                                    {
                                                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                        //홀더 인증 완료 
                                                        //Recipe 요청
                                                        base.mes_info.recipeResultFail = false;
                                                        MESReqSeq = MES_REQUEST_SEQ.RECIPE_INFORMATION;
                                                    }
                                                }
                                                break;
                                            case MES_STATE.ALARM400:
                                                base.mes_info.Holder_Attemp = 0;
                                                AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_400, 0, DateTime.Now);
                                                mes_info.State = MES_STATE.WAIT;
                                                break;
                                            case MES_STATE.ALARM500:
                                                if (status.retry_cnt >= SettingInfoClass.MES_Holder_Retry_Limit)
                                                {
                                                    base.mes_info.Holder_Attemp = 0;
                                                    AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_500, 0, DateTime.Now);
                                                    mes_info.State = MES_STATE.WAIT;
                                                }
                                                else
                                                {
                                                    mes_info.State = MES_STATE.RETRY;
                                                    status.mes_uuid_not_refresh = true;
                                                }
                                                break;
                                            case MES_STATE.WAIT:
                                                bool no_alarm_clear = false;
                                                foreach (AlarmPack ap in CurrentAlarms)
                                                {
                                                    if ((ap.index == (int)ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_400) ||
                                                        (ap.index == (int)ALARM_CODE.MES_HOLDERAUTHORIZED_FAIL_500)) no_alarm_clear = true;
                                                }
                                                if (!no_alarm_clear)
                                                {
                                                    status.retry_cnt = 0;
                                                    status.mes_uuid_not_refresh = false;
                                                    mes_info.State = MES_STATE.RETRY;
                                                }
                                                break;
                                            case MES_STATE.RETRY:
                                                base.mes_info.State = MES_STATE.NONE;
                                                status.retry_cnt++;
                                                break;
                                            case MES_STATE.FAIL:
                                                status.mes_test = false;
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - HOLDER_AUTHRIZE Fail!, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                //홀더 인증 실패
                                                AlarmAdd(ALARM_CODE.MES_HOLDERAUTHORIZED_NO_CELL, 0, DateTime.Now);
                                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                                break;
                                        }
                                        break;
                                }
                            }
                            break;
                        case 1: // recipe
                            {
                                switch (status.op_seq_check)
                                {
                                    case OPERATION_SEQUENCE_CHECK.NONE:
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                                        swPlcProcessCheck.Restart();
                                        status.retry_cnt = 0;
                                        status.mes_uuid_not_refresh = false;
                                        break;
                                    case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                                        switch (base.mes_info.State)
                                        {
                                            case MES_STATE.NONE:
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Start, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                RecipeReset();
                                                base.mes_info.State = MES_STATE.REQUEST;
                                                //++base.mes_info.Recipe_Attemp;
                                                base.MESResponseQueue.Clear();
                                                QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.RECIPE_INFORMATION);
                                                base.mes_info.State = MES_STATE.RESPONSE;
                                                break;
                                            case MES_STATE.RESPONSE:
                                                //response
                                                if (base.MESResponseQueue.Count > 0)
                                                {
                                                    if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.RECIPE_INFORMATION))
                                                    {
                                                        //레시피 적용 완료 
                                                        LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Success, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                        base.mes_info.recipeResultFail = false;
                                                        MESReqSeq = MES_REQUEST_SEQ.COMPLETE;
                                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.SBC_RECIPE_WRITE_SUCCESS_CHECK;
                                                        StateChanged(ref status, CURRENT_STATE.IDLE);
                                                    }
                                                }
                                                break;
                                            case MES_STATE.ALARM400: // 24.09.10 레시피 인포메이션 4xx Error : 홀더인증부터 다시, 5xx는 RI Retry 후 Reset 시 홀더인증부터 다시 - yth
                                                base.mes_info.Recipe_Attemp = 0;
                                                AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_400, 0, DateTime.Now);
                                                mes_info.State = MES_STATE.WAIT;
                                                break;
                                            case MES_STATE.ALARM500:
                                                if (status.retry_cnt >= SettingInfoClass.MES_Recipe_Retry_Limit)
                                                {
                                                    base.mes_info.Recipe_Attemp = 0;
                                                    AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_500, 0, DateTime.Now);
                                                    mes_info.State = MES_STATE.WAIT;
                                                }
                                                else
                                                {
                                                    status.mes_uuid_not_refresh = true;
                                                    mes_info.State = MES_STATE.RETRY;
                                                }
                                                break;
                                            case MES_STATE.WAIT:
                                                {
                                                    bool no_alarm_clear = false;
                                                    foreach (AlarmPack ap in CurrentAlarms)
                                                    {
                                                        if ((ap.index == (int)ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_400) ||
                                                            (ap.index == (int)ALARM_CODE.MES_RECIPE_INFORMATION_FAIL_500)) no_alarm_clear = true;
                                                    }
                                                    if (!no_alarm_clear)
                                                    {
                                                        status.retry_cnt = 0;
                                                        mes_info.State = MES_STATE.NONE;
                                                        MESReqSeq = MES_REQUEST_SEQ.HOLDER_AUTHRIZED;
                                                        MES_TEST_type = 0;
                                                        status.mes_uuid_not_refresh = false;
                                                    }
                                                }
                                                break;
                                            case MES_STATE.RETRY:
                                                base.mes_info.State = MES_STATE.NONE;
                                                status.retry_cnt++;
                                                break;
                                            case MES_STATE.FAIL:
                                                status.mes_test = false;
                                                LogClass.LogAdd($"{base.bay}, {base.floor} - FA3 Production Process - Recipe Apply Fail !, ID = {SettingInfoClass.User_ID}", HISTORY_LEVEL.MIDDLE);
                                                //레시피 실패
                                                AlarmAdd(ALARM_CODE.MES_RECIPE_INFORMATION_VALIDATION_FAIL, 0, DateTime.Now);
                                                StateChanged(ref status, CURRENT_STATE.STOPPING);
                                                break;
                                        }
                                        break;
                                }
                            }
                            break;
                        case 2: // trace
                            {
                                switch (status.op_seq_check)
                                {
                                    case OPERATION_SEQUENCE_CHECK.NONE:
                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK;
                                        swPlcProcessCheck.Restart();
                                        status.retry_cnt = 0;
                                        status.mes_uuid_not_refresh = false;
                                        break;
                                    case OPERATION_SEQUENCE_CHECK.MES_STATE_CHECK:
                                        switch (base.mes_info.State)
                                        {
                                            case MES_STATE.NONE:
                                                base.mes_info.State = MES_STATE.REQUEST;
                                                base.mes_info.SelCh = string.Empty;
                                                base.mes_info.holderResultFail = false;
                                                base.mes_info.RunCellCnt = 0;
                                                Array.Clear(base.mes_info.CellID, 0, GlobalClass.MAX_CHANNEL);
                                                Array.Clear(base.mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
                                                //++base.mes_info.Traceability_Attemp;
                                                base.MESResponseQueue.Clear();
                                                /*if(tcdata.data.Length>0)
                                                {
                                                    for(int i=0;i< tcdata.data.Length; i++)
                                                    {
                                                        tcdata.data[i].judgement = "NG";
                                                    }
                                                        
                                                }*/
                                                QueueClass.MESRequestAdd(this, MES_REQUEST_TYPE.TRACEABILITY);
                                                base.mes_info.State = MES_STATE.RESPONSE;
                                                break;

                                            case MES_STATE.RESPONSE:
                                                if (base.MESResponseQueue.Count > 0)
                                                {
                                                    if (MESResponse(MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.TRACEABILITY))
                                                    {
                                                        base.mes_info.recipeResultFail = false;
                                                        MESReqSeq = MES_REQUEST_SEQ.COMPLETE;
                                                        swSeqDelay.Restart();
                                                        status.op_seq_check = OPERATION_SEQUENCE_CHECK.SERVO_VALVE_CLOSE;
                                                    }
                                                }
                                                break;

                                            case MES_STATE.ALARM400:
                                                base.mes_info.Traceability_Attemp = 0;
                                                AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400, 0, DateTime.Now);
                                                mes_info.State = MES_STATE.WAIT;
                                                break;
                                            case MES_STATE.ALARM500:
                                                if (status.retry_cnt >= SettingInfoClass.MES_Trace_Retry_Limit)
                                                {
                                                    base.mes_info.Traceability_Attemp = 0;
                                                    AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500, 0, DateTime.Now); // 24.09.24 500 error 알람 발생 조건 수정, retry_cnt 만족시에만 - yth
                                                    mes_info.State = MES_STATE.WAIT;
                                                }
                                                else
                                                {
                                                    mes_info.State = MES_STATE.RETRY;
                                                    status.mes_uuid_not_refresh = true;
                                                }
                                                break;

                                            case MES_STATE.WAIT:
                                                bool no_alarm_clear = false;
                                                foreach (AlarmPack ap in CurrentAlarms)
                                                {
                                                    if ((ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_400) ||
                                                        (ap.index == (int)ALARM_CODE.MES_TRACEABILITY_INFORMATION_FAIL_500)) no_alarm_clear = true;
                                                }
                                                if (!no_alarm_clear)
                                                {
                                                    status.mes_uuid_not_refresh = false;
                                                    status.retry_cnt = 0;
                                                    mes_info.State = MES_STATE.RETRY;
                                                }
                                                break;

                                            case MES_STATE.RETRY:
                                                base.mes_info.State = MES_STATE.NONE;
                                                status.retry_cnt++;
                                                break;

                                            case MES_STATE.FAIL:
                                                status.mes_test = false;
                                                AlarmAdd(ALARM_CODE.MES_TRACEABILITY_INFORMATION_TIMEOUT, 0, DateTime.Now);
                                                swPlcProcessCheck.Stop();
                                                status.retry_cnt++;
                                                status.mes_test = false;
                                                break;
                                        }
                                        break;
                                }
                            }
                            break;
                    }
                    
                }
            }

#endif

                            }
 
        private void StressTest(ref ProcessStatus status, ref StressTestData stress)
        {
            if (status.stress_align)
            {
                if (plc.PLC_Input.pre.TrayAlignCylFwd_Center1&& plc.PLC_Input.pre.TrayAlignCylFwd_Center2&& 
                    plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 && plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2
                    && plc.PLC_Input.pre.TrayAlignCylFwd_Outlet)//FWD
                {
                    if (stress.align.delay.Elapsed.TotalMilliseconds >= stress.align.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, false);
                        if (stress.align.state) stress.align.cnt++;
                        stress.align.state = false;
                        stress.align.delay.Restart();
                        stress.align.timeout.Restart();
                    }
                }
                else if (plc.PLC_Input.pre.TrayAlignCylBwd_Center1 && 
                    plc.PLC_Input.pre.TrayAlignCylBwd_Center2 &&
                    plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && 
                    plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && 
                    plc.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                {
                    if (stress.align.delay.Elapsed.TotalMilliseconds >= stress.align.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, true);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, true);
                        stress.align.state = true;
                        stress.align.delay.Restart();
                        stress.align.timeout.Restart();
                    }
                }
                if (stress.align.timeout.Elapsed.TotalSeconds >= stress.align.set_timeout_sec)
                {
                    stress.align.timeout.Stop();
                    AlarmAdd(ALARM_CODE.FATIGUE_CYLINDER_TIMEOUT, 0, DateTime.Now);
                    status.stress_align = false;
                    stress.align.sw.Stop();
                }
                switch (stress.align.set_type)
                {
                    case STRESS_TEST_END_TYPE.COUNT:
                        if (stress.align.cnt >= stress.align.set_cnt)
                        {
                            status.stress_align = false;
                            stress.align.sw.Stop();
                        }
                        break;
                    case STRESS_TEST_END_TYPE.TIME:
                        if (stress.align.sw.Elapsed.TotalMinutes >= stress.align.set_min)
                        {
                            status.stress_align = false;
                            stress.align.sw.Stop();
                        }
                        break;
                }
            }

            if (status.stress_cal)
            {
                if (plc.PLC_Input.pre.AutoCalCylFwd)//FWD
                {
                    if (stress.cal.delay.Elapsed.TotalMilliseconds >= stress.cal.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, false);
                        if (stress.cal.state) stress.cal.cnt++;
                        stress.cal.state = false;
                        stress.cal.delay.Restart();
                        stress.cal.timeout.Restart();
                    }
                }
                else if (plc.PLC_Input.pre.AutoCalCylBwd)
                {
                    if (stress.cal.delay.Elapsed.TotalMilliseconds >= stress.cal.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, true);
                        stress.cal.state = true;
                        stress.cal.delay.Restart();
                        stress.cal.timeout.Restart();
                    }
                }
                if (stress.cal.timeout.Elapsed.TotalSeconds >= stress.cal.set_timeout_sec)
                {
                    stress.cal.timeout.Stop();
                    AlarmAdd(ALARM_CODE.FATIGUE_CALCYLINDER_TIMEOUT, 0, DateTime.Now);
                    status.stress_cal = false;
                    stress.cal.sw.Stop();
                }
                switch (stress.cal.set_type)
                {
                    case STRESS_TEST_END_TYPE.COUNT:
                        if (stress.cal.cnt >= stress.cal.set_cnt)
                        {
                            status.stress_cal = false;
                            stress.cal.sw.Stop();
                        }
                        break;
                    case STRESS_TEST_END_TYPE.TIME:
                        if (stress.cal.sw.Elapsed.TotalMinutes >= stress.cal.set_min)
                        {
                            status.stress_cal = false;
                            stress.cal.sw.Stop();
                        }
                        break;
                }
            }

            if (status.stress_lift)
            {
                float pos = plc.PLC_Motor_Drive_Read_Value.ActualPosition;
                if ((pos >= (plc.PLC_Motor_Drive_Value.Position_1-1))&& (pos <= (plc.PLC_Motor_Drive_Value.Position_1 + 1)) && (!plc.PLC_Motor_Drive_Bit.MoveOn) && plc.PLC_Motor_Drive_Read_Bit.StandStill && (!stress.lift.state))
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 2);
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                    stress.lift.state = true;
                    stress.lift.timeout.Restart();
                }
                else if ((pos >= (plc.PLC_Motor_Drive_Value.Position_2 -1)) && (pos <= (plc.PLC_Motor_Drive_Value.Position_2 +1)) && (!plc.PLC_Motor_Drive_Bit.MoveOn) &&plc.PLC_Motor_Drive_Read_Bit.StandStill && (!stress.lift.state))
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 1);
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                    stress.lift.state = true;
                    stress.lift.cnt++;
                    stress.lift.timeout.Restart();
                }
                if (stress.lift.timeout.Elapsed.TotalSeconds >= stress.lift.set_timeout_sec)
                {
                    stress.lift.timeout.Stop();
                    AlarmAdd(ALARM_CODE.FATIGUE_UPDOWN_TIMEOUT, 0, DateTime.Now);
                    status.stress_lift = false;
                    stress.lift.sw.Stop();
                }
                if (!plc.PLC_Motor_Drive_Read_Bit.StandStill)
                {
                    stress.lift.state = false;
                }
                switch (stress.lift.set_type)
                {
                    case STRESS_TEST_END_TYPE.COUNT:
                        if (stress.lift.cnt >= stress.lift.set_cnt)
                        {
                            status.stress_lift = false;
                            stress.lift.sw.Stop();
                        }
                        break;
                    case STRESS_TEST_END_TYPE.TIME:
                        if (stress.lift.sw.Elapsed.TotalMinutes >= stress.lift.set_min)
                        {
                            status.stress_lift = false;
                            stress.lift.sw.Stop();
                        }
                        break;
                }
            }

            if (status.stress_shutter)
            {
                if (plc.PLC_Input.pre.ShutterUp)//open
                {
                    if (stress.shutter.delay.Elapsed.TotalMilliseconds >= stress.shutter.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl, false);
                        if (stress.shutter.state) stress.shutter.cnt++;
                        stress.shutter.state = false;
                        stress.shutter.delay.Restart();
                        stress.shutter.timeout.Restart();
                    }
                }
                else if (plc.PLC_Input.pre.ShutterDown)//close
                {
                    if (stress.shutter.delay.Elapsed.TotalMilliseconds >= stress.shutter.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl, true);
                        stress.shutter.state = true;
                        stress.shutter.delay.Restart();
                        stress.shutter.timeout.Restart();
                    }
                }
                if (stress.shutter.timeout.Elapsed.TotalSeconds >= stress.shutter.set_timeout_sec)
                {
                    stress.shutter.timeout.Stop();
                    AlarmAdd(ALARM_CODE.FATIGUE_SHUTTER_TIMEOUT, 0, DateTime.Now);
                    status.stress_shutter = false;
                    stress.lift.sw.Stop();
                }
                switch (stress.shutter.set_type)
                {
                    case STRESS_TEST_END_TYPE.COUNT:
                        if (stress.shutter.cnt >= stress.shutter.set_cnt)
                        {
                            status.stress_shutter = false;
                            stress.lift.sw.Stop();
                        }
                        break;
                    case STRESS_TEST_END_TYPE.TIME:
                        if (stress.shutter.sw.Elapsed.TotalMinutes >= stress.shutter.set_min)
                        {
                            status.stress_shutter = false;
                            stress.lift.sw.Stop();
                        }
                        break;
                }
            }

            if (status.stress_damper)
            {
                if (plc.PLC_Input.pre.AutoDamperOnFeedback1)//open
                {
                    if (stress.damper.delay.Elapsed.TotalMilliseconds >= stress.damper.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DamperCtrl, false);
                        if (stress.damper.state) stress.damper.cnt++;
                        stress.damper.state = false;
                        stress.damper.delay.Restart();
                        stress.damper.timeout.Restart();
                    }
                }
                if (plc.PLC_Input.pre.AutoDamperOnFeedback2)//close
                {
                    if (stress.damper.delay.Elapsed.TotalMilliseconds >= stress.damper.set_delay_milli)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DamperCtrl, true);
                        stress.damper.state = true;
                        stress.damper.delay.Restart();
                        stress.damper.timeout.Restart();
                    }
                }


                if (stress.damper.timeout.Elapsed.TotalSeconds >= stress.damper.set_timeout_sec)
                {
                    stress.damper.timeout.Stop();
                    AlarmAdd(ALARM_CODE.FATIGUE_DEMPER_TIMEOUT, 0, DateTime.Now);
                    status.stress_damper = false;
                    stress.damper.sw.Stop();
                }
                switch (stress.damper.set_type)
                {
                    case STRESS_TEST_END_TYPE.COUNT:
                        if (stress.damper.cnt >= stress.damper.set_cnt)
                        {
                            status.stress_damper = false;
                            stress.damper.sw.Stop();
                        }
                        break;
                    case STRESS_TEST_END_TYPE.TIME:
                        if (stress.damper.sw.Elapsed.TotalMinutes >= stress.damper.set_cnt)
                        {
                            status.stress_damper = false;
                            stress.damper.sw.Stop();
                        }
                        break;
                }
            }
            stress.align.status = status.stress_align;
            stress.cal.status = status.stress_cal;
            stress.lift.status = status.stress_lift;
            stress.shutter.status = status.stress_shutter;
            stress.damper.status = status.stress_damper;
            StressData = stress;
        }

        private bool FA3_Control_Command(ref ProcessStatus status, CONTROL_COMMAND con_cmd, float data =0)
        {
            bool cmd_check = true;

            switch (con_cmd)
            {
                case CONTROL_COMMAND.SIDE_ALIGN_FWD:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Alignment))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, true);
                    }
                    break;

                case CONTROL_COMMAND.SIDE_ALIGN_BWD:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Alignment))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, false);
                    }
                    break;

                case CONTROL_COMMAND.CENTER_ALIGN_FWD:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Alignment))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, true);
                    }
                    break;

                case CONTROL_COMMAND.CENTER_ALIGN_BWD:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Alignment))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, false);
                    }
                    break;

                case CONTROL_COMMAND.CAl_CYLINDER_FWD:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Alignment))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, true);
                    }
                    break;

                case CONTROL_COMMAND.CAl_CYLINDER_BWD:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Alignment))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, false);
                    }
                    
                    break;

                case CONTROL_COMMAND.HV_POWER_ON:
                    base.sbc_client.HVControl(true);
                    //base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_HVInverterCtrl, true);
                    break;

                case CONTROL_COMMAND.HV_POWER_OFF:
                    base.sbc_client.HVControl(false);
                    //base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_HVInverterCtrl, false);
                    break;

                case CONTROL_COMMAND.CAL_POWER_ON:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Calibration_Power))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayPowerCtrl, true);
                    }
                    break;

                case CONTROL_COMMAND.CAL_POWER_OFF:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Calibration_Power))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayPowerCtrl, false);
                        
                    }
                    break;

                case CONTROL_COMMAND.JOG_CONTROL_ENABLE:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Setting))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, true);
                    }
                    break;

                case CONTROL_COMMAND.JOG_CONTORL_DISABLE:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Setting))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, true);
                    }
                    break;

                case CONTROL_COMMAND.JOG_TRAY_UP:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Up))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Product_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                            {
                                cmd_check = false;
                                return cmd_check;
                            }
                            else
                            {
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogDir, true);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, true);
                            }
                        }
                    }
                    break;

                case CONTROL_COMMAND.JOG_TRAY_DN:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Down))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Product_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                            {
                                cmd_check = false;
                                return cmd_check;
                            }
                            else
                            {
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogDir, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, true);
                            }
                        }
                    }
                    break;

                case CONTROL_COMMAND.JOG_HOME:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Home))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Product_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                            {
                                cmd_check = false;
                                return cmd_check;
                            }
                            else
                            {
                                Tray_Position(TRAY_TYPE.TRAY_HOME);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                                if (Math.Truncate(plc.PLC_Motor_Drive_Read_Value.ActualPosition) == 0)
                                {
                                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
                                }
                            }
                        }
                    }
                    break;

                case CONTROL_COMMAND.MANUAL_TRAY_UP:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Up))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            if (plc.PLC_Motor_Drive_Bit.JogOn)
                            {
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, true);
                            }

                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
                            {
                                switch ((int)data)
                                {
                                    case 2:
                                        Tray_Position(TRAY_TYPE.TRAY_TYPE_1);
                                        break;
                                    case 3:
                                        Tray_Position(TRAY_TYPE.TRAY_TYPE_2);
                                        break;
                                    case 4:
                                        Tray_Position(TRAY_TYPE.TRAY_TYPE_3);
                                        break;
                                    case 5:
                                        Tray_Position(TRAY_TYPE.TRAY_TYPE_4);
                                        break;
                                    case 6:
                                        Tray_Position(TRAY_TYPE.TRAY_TYPE_5);
                                        break;
                                }
                                switch (status.tray_type)
                                {
                                    case SENSOR_CHECK_TRAY_TYPE.Fixture_Block_Transport_Tool:
                                        Debug.WriteLine("MANUAL_TRAY_UP" + SENSOR_CHECK_TRAY_TYPE.Fixture_Block_Transport_Tool.ToString());
                                        break;
                                    case SENSOR_CHECK_TRAY_TYPE.Nozzle_Insert_Jig:
                                        Debug.WriteLine("MANUAL_TRAY_UP" + SENSOR_CHECK_TRAY_TYPE.Nozzle_Insert_Jig.ToString());
                                        break;
                                    case SENSOR_CHECK_TRAY_TYPE.DMC_Cleaning_Jig:
                                        Debug.WriteLine("MANUAL_TRAY_UP" + SENSOR_CHECK_TRAY_TYPE.DMC_Cleaning_Jig.ToString());
                                        break;
                                    case SENSOR_CHECK_TRAY_TYPE.Nozzle_Extract_Jig:
                                        Debug.WriteLine("MANUAL_TRAY_UP" + SENSOR_CHECK_TRAY_TYPE.Nozzle_Extract_Jig.ToString());
                                        break;
                                    case SENSOR_CHECK_TRAY_TYPE.Setting_Jig:
                                        Debug.WriteLine("MANUAL_TRAY_UP" + SENSOR_CHECK_TRAY_TYPE.Setting_Jig.ToString());
                                        break;
                                    case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                                        Debug.WriteLine("MANUAL_TRAY_UP" + SENSOR_CHECK_TRAY_TYPE.Calibration_Tray.ToString());
                                        break;
                                    case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                                        Debug.WriteLine("MANUAL_TRAY_UP" + SENSOR_CHECK_TRAY_TYPE.Production_Tray.ToString());
                                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MoveSpeed, plc.PLC_Setting_Value.MoveSpeed); //확인필요
                                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 2);
                                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_Position_2, plc.PLC_Motor_Drive_Read_Value.Position_2_Feed); //확인필요
                                        break;
                                }
                                /*
                                //fms 비교
                                switch (base.fms_info.TrayType)
                                {
                                    case CURRENT_TRAYTYPE_FMS.Production_Tray:
                                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Production_Tray);
                                        break;
                                    case CURRENT_TRAYTYPE_FMS.Calibration_Tray:
                                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Calibration_Tray);
                                        break;
                                    case CURRENT_TRAYTYPE_FMS.Setting_Jig:
                                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Setting_Jig);
                                        break;
                                    case CURRENT_TRAYTYPE_FMS.DMC_Cleaning_Jig:
                                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.DMC_Cleaning_Jig);
                                        break;
                                    case CURRENT_TRAYTYPE_FMS.Fixture_Block_Transport_Tool:
                                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Fixture_Block_Transport_Tool);
                                        break;
                                    case CURRENT_TRAYTYPE_FMS.Nozzle_Extract_Jig:
                                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Nozzle_Extract_Jig);
                                        break;
                                    case CURRENT_TRAYTYPE_FMS.Nozzle_Insert_Jig:
                                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Nozzle_Insert_Jig);
                                        break;
                                }
                                */
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                            }
                        }
                    }
                    break;

                case CONTROL_COMMAND.MANUAL_TRAY_CENTER:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Home))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                            if (plc.PLC_Motor_Drive_Bit.JogOn)
                            {
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, true);
                            }
                            Tray_Position(TRAY_TYPE.TRAY_HOME);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                        }
                    }
                    break;

                case CONTROL_COMMAND.MANUAL_TRAY_DN:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Tray_Down))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Tray_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);

                            if (plc.PLC_Motor_Drive_Bit.JogOn)
                            {
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, false);
                                base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, true);
                            }

                            Tray_Position(TRAY_TYPE.TRAY_DOWN);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                        }
                    }
                    break;

                case CONTROL_COMMAND.DRIVE_USE:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DriveCtrl, true);
                    break;

                case CONTROL_COMMAND.DRIVE_UNUSED:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DriveCtrl, false);
                    break;

                case CONTROL_COMMAND.ALARM_RESET:

                    if (plc.PLC_Motor_Drive_Bit.MoveOn)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
                    }

                    if (plc.PLC_Motor_Drive_Bit.JogOn)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, false);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, true);
                    }

                    if((plc.PLC_Input.pre.AutoCalCylFwd)&& (!plc.PLC_Output.pre.CalibrationTrayCylinderCtrl))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, true);
                    }
                    if ((plc.PLC_Input.pre.AutoCalCylBwd) && (plc.PLC_Output.pre.CalibrationTrayCylinderCtrl))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, false);
                    }

                    if ((plc.PLC_Input.pre.TrayAlignCylFwd_Center1) && (!plc.PLC_Output.pre.AlignFrontCtrl))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, true);
                    }
                    if ((plc.PLC_Input.pre.TrayAlignCylBwd_Center1) && (plc.PLC_Output.pre.AlignFrontCtrl))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, false);
                    }

                    if ((plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1&& plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2&& plc.PLC_Input.pre.TrayAlignCylFwd_Outlet) && (!plc.PLC_Output.pre.AlignSideCtrl))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, true); ;
                    }
                    if ((plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && plc.PLC_Input.pre.TrayAlignCylBwd_Outlet) && (plc.PLC_Output.pre.AlignSideCtrl))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, false); ;
                    }
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlarmResetOff, false);
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlarmResetOn, true);
                    break;

                case CONTROL_COMMAND.MAIN_VACUUM_CLOSE:
                    if (status.unit_mode == UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl, false);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl, false);
                        }
                    }
                    break;

                case CONTROL_COMMAND.MAIN_VACUUM_OPEN:
                    if(status.unit_mode==UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl, true);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else
                        {
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl, true);
                        }
                    }
                    break;

                case CONTROL_COMMAND.VACUUM_LANE1_OPEN:
                    if (status.unit_mode == UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane1Ctrl, true);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane1Ctrl, true);
                    }
                    break;

                case CONTROL_COMMAND.VACUUM_LANE1_CLOSE:
                    if (status.unit_mode == UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane1Ctrl, false);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane1Ctrl, false);
                    }
                    break;

                case CONTROL_COMMAND.VACUUM_LANE2_OPEN:
                    if (status.unit_mode == UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane2Ctrl, true);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane2Ctrl, true);
                    }
                    break;

                case CONTROL_COMMAND.VACUUM_LANE2_CLOSE:
                    if (status.unit_mode == UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane2Ctrl, false);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane2Ctrl, false);
                    }
                    break;

                case CONTROL_COMMAND.VACUUM_LANE3_OPEN:
                    if (status.unit_mode == UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane3Ctrl, true);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane3Ctrl, true);
                    }
                    break;

                case CONTROL_COMMAND.VACUUM_LANE3_CLOSE:
                    if (status.unit_mode == UNIT_MODE.MANUAL)
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane3Ctrl, false);
                    }
                    else
                    {
                        if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Maint_Vacuum_Control))
                        {
                            cmd_check = false;
                            return cmd_check;
                        }
                        else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VacuumLane3Ctrl, false);
                    }
                    break;

                case CONTROL_COMMAND.VENT_LANE1_OPEN:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane1Ctrl, true);
                    break;

                case CONTROL_COMMAND.VENT_LANE1_CLOSE:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane1Ctrl, false);
                    break;

                case CONTROL_COMMAND.VENT_LANE2_OPEN:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane2Ctrl, true);
                    break;

                case CONTROL_COMMAND.VENT_LANE2_CLOSE:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane2Ctrl, false);
                    break;

                case CONTROL_COMMAND.VENT_LANE3_OPEN:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane3Ctrl, true);
                    break;

                case CONTROL_COMMAND.VENT_LANE3_CLOSE:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane3Ctrl, false);
                    break;

                case CONTROL_COMMAND.CENTER_DOOR1_OPEN:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Door))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorCenterCtrl, true);
                    break;

                case CONTROL_COMMAND.CENTER_DOOR1_CLOSE:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Door))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorCenterCtrl, false);
                    break;

                case CONTROL_COMMAND.INLET_DOOR_OPEN:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Door))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorSideCtrl, true);
                    break;

                case CONTROL_COMMAND.INLET_DOOR_CLOSE:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Door))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorSideCtrl, false);
                    break;

                case CONTROL_COMMAND.SHUTTER_OPEN:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Shutter))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl, true);
                    break;

                case CONTROL_COMMAND.SHUTTER_CLOSE:
                    if (FA3_Process_Interlock(status, FA3_INTERLOCK_CASE.Shutter))
                    {
                        cmd_check = false;
                        return cmd_check;
                    }
                    else base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl, false);
                    break;

                case CONTROL_COMMAND.DAMPER_OPEN:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DamperCtrl, true);
                    break;

                case CONTROL_COMMAND.DAMPER_CLOSE:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DamperCtrl, false);
                    break;

                case CONTROL_COMMAND.FORCE_STOP_ON:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_E_STOP, true);
                    break;
                case CONTROL_COMMAND.FORCE_STOP_OFF:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_E_STOP, false);
                    break;
            }
            return cmd_check;
        }
        
        private bool FA3_Operation_Sequence(ref ProcessStatus status, OPERATION_SEQUENCE op_seq)
        {
            bool check = false;
            float target_pos = 0;

            //체크일때 불값 변화
            switch (op_seq)
            {
                case OPERATION_SEQUENCE.TRAY_IN_CHECK:
                    if (!plc.PLC_Input.pre.TrayDetectIn && !plc.PLC_Input.pre.TrayDetectOut) check = true;
                    break;

                case OPERATION_SEQUENCE.VENT_OPEN:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VENT_LANE1_OPEN);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VENT_LANE2_OPEN);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VENT_LANE3_OPEN); 
                    check = true;

                    break;

                case OPERATION_SEQUENCE.VENT_OPEN_CHECK:
                    check = true;
                    break;

                case OPERATION_SEQUENCE.VENT_CLOSE:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VENT_LANE1_CLOSE);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VENT_LANE2_CLOSE);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VENT_LANE3_CLOSE);
                    check = true;
                    break;

                case OPERATION_SEQUENCE.VENT_CLOSE_CHECK:
                    check = true;
                    break;

                case OPERATION_SEQUENCE.VACUUM_MAIN_OPEN:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.MAIN_VACUUM_OPEN);
                    check = true;
                    break;

                case OPERATION_SEQUENCE.VACUUM_MAIN_OPEN_CHECK:
                    if (plc.PLC_Input.pre.MainVacValveOpen && !plc.PLC_Input.pre.MainVacValveClose) check = true;
                    break;

                case OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VACUUM_LANE1_OPEN);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VACUUM_LANE2_OPEN);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VACUUM_LANE3_OPEN);
                    check = true;
                    break;

                case OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN_CHECK:
                    check = true;
                    break;

                case OPERATION_SEQUENCE.DETECT_WRONG_CHECK:
                    if (plc.PLC_Input.pre.TrayDetectWrong1 && plc.PLC_Input.pre.TrayDetectWrong2) check = true;
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_FW:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.SIDE_ALIGN_FWD);
                    check = false;
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_FW_CHECK:
                    if (plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 && plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2 && plc.PLC_Input.pre.TrayAlignCylFwd_Outlet) check = true;
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_BW:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.SIDE_ALIGN_BWD);
                    check = false;
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK:
                    if (plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && plc.PLC_Input.pre.TrayAlignCylBwd_Outlet) check = true;
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_FW:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.CENTER_ALIGN_FWD);
                    check = false;
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_FW_CHECK:
                    if (plc.PLC_Input.pre.TrayAlignCylFwd_Center1 && plc.PLC_Input.pre.TrayAlignCylFwd_Center2) check = true;
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_BW:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.CENTER_ALIGN_BWD);
                    check = false;
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK:
                    if (plc.PLC_Input.pre.TrayAlignCylBwd_Center1 && plc.PLC_Input.pre.TrayAlignCylBwd_Center2) check = true;
                    break;
                case OPERATION_SEQUENCE.ALIGN_CAL_POWER_ON:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.CAL_POWER_ON);
                    break;
                case OPERATION_SEQUENCE.ALIGN_CAL_POWER_OFF:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.CAL_POWER_OFF);
                    break;
                case OPERATION_SEQUENCE.ALIGN_CAL_BW_CHECK:
                    if (plc.PLC_Input.pre.AutoCalCylBwd) check = true;
                    break;
                case OPERATION_SEQUENCE.ALIGN_CAL_BW:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.CAl_CYLINDER_BWD);
                    break;
                case OPERATION_SEQUENCE.ALIGN_CAL_FW:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.CAl_CYLINDER_FWD);
                    break;
                case OPERATION_SEQUENCE.ALIGN_CAL_FW_CHECK:
                    if (plc.PLC_Input.pre.AutoCalCylFwd) check = true;
                    break;
                    
                case OPERATION_SEQUENCE.TRAY_UP:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.MANUAL_TRAY_UP);
                    check = false;
                    break;

                case OPERATION_SEQUENCE.TRAY_UP_CHECK:
                    switch(plc.PLC_Motor_Drive_Value.MovePosIndex)
                    {
                        case 1: target_pos = plc.PLC_Motor_Drive_Value.Position_1; break;
                        case 2: target_pos = plc.PLC_Motor_Drive_Value.Position_2; break;
                        case 3: target_pos = plc.PLC_Motor_Drive_Value.Position_3; break;
                        case 4: target_pos = plc.PLC_Motor_Drive_Value.Position_4; break;
                        case 5: target_pos = plc.PLC_Motor_Drive_Value.Position_5; break;
                        case 6: target_pos = plc.PLC_Motor_Drive_Value.Position_6; break;
                    }
                    if (((target_pos - 1) <= plc.PLC_Motor_Drive_Read_Value.ActualPosition) && ((target_pos + 1) >= plc.PLC_Motor_Drive_Read_Value.ActualPosition))
                    {
                        //StandStill ==true 멈춰있는경우 
                        if (plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                    }
                    break;

                case OPERATION_SEQUENCE.TRAY_DOWN:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.MANUAL_TRAY_DN);
                    check = false;
                    break;

                case OPERATION_SEQUENCE.TRAY_DOWN_CHECK:
                    switch (plc.PLC_Motor_Drive_Value.MovePosIndex)
                    {
                        case 1: target_pos = plc.PLC_Motor_Drive_Value.Position_1; break;
                        case 2: target_pos = plc.PLC_Motor_Drive_Value.Position_2; break;
                        case 3: target_pos = plc.PLC_Motor_Drive_Value.Position_3; break;
                        case 4: target_pos = plc.PLC_Motor_Drive_Value.Position_4; break;
                        case 5: target_pos = plc.PLC_Motor_Drive_Value.Position_5; break;
                        case 6: target_pos = plc.PLC_Motor_Drive_Value.Position_6; break;
                    }
                    if (((target_pos - 1) <= plc.PLC_Motor_Drive_Read_Value.ActualPosition) && ((target_pos + 1) >= plc.PLC_Motor_Drive_Read_Value.ActualPosition))
                    {
                        if (plc.PLC_Motor_Drive_Read_Bit.StandStill) check = true;
                    }
                    break;

                case OPERATION_SEQUENCE.VACUUM_MAIN_CLOSE:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.MAIN_VACUUM_CLOSE);
                    check = false;
                    break;

                case OPERATION_SEQUENCE.VACUUM_MAIN_CLOSE_CHECK:
                    if (!plc.PLC_Input.pre.MainVacValveOpen && plc.PLC_Input.pre.MainVacValveClose) check = true;
                    break;

                case OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE:
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VACUUM_LANE1_CLOSE);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VACUUM_LANE2_CLOSE);
                    FA3_Control_Command(ref status, CONTROL_COMMAND.VACUUM_LANE3_CLOSE);
                    check = true;
                    break;

                case OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE_CHECK:
                    check = true;
                    break;
            }
            return check;
        }

        private object lock_interlock = new object();

        public bool FA3_Process_Interlock(ProcessStatus status, FA3_INTERLOCK_CASE interlockcase)
        {
            bool interlock_check = false;
            if (!SettingInfoClass.InterLockCheck) return interlock_check;
            
            lock (lock_interlock)
            {
                switch (interlockcase)
                {
                    case FA3_INTERLOCK_CASE.Tray_Alignment:
                        if (!plc.PLC_Motor_Drive_Read_Bit.StandStill || ((int)Math.Truncate(plc.PLC_Motor_Drive_Read_Value.ActualVelocity) > 0))
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Moving);
                        }
                        if ((!((plc.PLC_Motor_Drive_Read_Value.ActualPosition >= -1) && (plc.PLC_Motor_Drive_Read_Value.ActualPosition <= 1))) || !plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Up);
                        }
                        if ( plc.PLC_Input.pre.ShutterUp || !plc.PLC_Input.pre.ShutterDown)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Front_Shutter_Open);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Tray_Up:
                        if (plc.PLC_Input.pre.TrayAlignCylBwd_Center1 || plc.PLC_Input.pre.TrayAlignCylBwd_Center2 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 || plc.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Not_Aligned_Up);
                        }
                        if (plc.PLC_Input.pre.ShutterUp || !plc.PLC_Input.pre.ShutterDown)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Front_Shutter_Open_Up);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Tray_Down:
                        if (plc.PLC_Input.pre.TrayAlignCylBwd_Center1 || plc.PLC_Input.pre.TrayAlignCylBwd_Center2 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 || plc.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Not_Aligned_Down);
                        }
                        if ( plc.PLC_Input.pre.ShutterUp || !plc.PLC_Input.pre.ShutterDown)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Front_Shutter_Open_Down);
                        }
                        if (plc.PLC_Motor_Drive_Read_Value.ActualPosition < -1)                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Lower_Limit);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Tray_Home:
                        if (plc.PLC_Input.pre.TrayAlignCylBwd_Center1 || plc.PLC_Input.pre.TrayAlignCylBwd_Center2 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 || plc.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Not_Aligned_Home);
                        }
                        if (plc.PLC_Input.pre.ShutterUp || !plc.PLC_Input.pre.ShutterDown)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Front_Shutter_Open_Home);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Calibration_Power:
                        if (plc.PLC_Input.pre.TrayAlignCylBwd_Center1 || plc.PLC_Input.pre.TrayAlignCylBwd_Center2 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 || plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2
                            || plc.PLC_Input.pre.TrayAlignCylBwd_Outlet || !plc.PLC_Input.pre.AutoCalCylFwd || plc.PLC_Input.pre.AutoCalCylBwd)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.TRAY_Not_Aligned_Calibration);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Door:
                        if (status.unit_mode == UNIT_MODE.PRODUCT || status.key_mode == KEY_MODE.LOCAL) //유지보수모드일때만, 키가 로컬 상태일때 ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 조건 확인필요 
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.DOOR_Control);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Shutter:
                        if (!plc.PLC_Input.pre.ForkDetect)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.DOOR_Shutter_Control_ForkDetection);
                        }
                        if (!plc.PLC_Motor_Drive_Read_Bit.StandStill || (Math.Truncate(plc.PLC_Motor_Drive_Read_Value.ActualVelocity) > 0))
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.DOOR_Shutter_Control_Tray_Moving);
                        }
                        if ((!((plc.PLC_Motor_Drive_Read_Value.ActualPosition >= -1) && (plc.PLC_Motor_Drive_Read_Value.ActualPosition <= 1))) || !plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.DOOR_Shutter_Control_Tray_Up);
                        }
                        if (plc.PLC_Input.pre.TrayAlignCylFwd_Center1 || plc.PLC_Input.pre.TrayAlignCylFwd_Center2 || plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 || plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2 || plc.PLC_Input.pre.TrayAlignCylFwd_Outlet)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.DOOR_Shutter_Control_Tray_Aligned);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Tray_Setting:

                        if (!plc.PLC_Motor_Drive_Read_Bit.StandStill || (Math.Truncate(plc.PLC_Motor_Drive_Read_Value.ActualVelocity) > 0))
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Tray_Moving);
                        }
                        if ((!((plc.PLC_Motor_Drive_Read_Value.ActualPosition >= -1) && (plc.PLC_Motor_Drive_Read_Value.ActualPosition <= 1))) || !plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Tray_Up);
                        }
                        if (plc.PLC_Input.pre.TrayAlignCylFwd_Center1 || plc.PLC_Input.pre.TrayAlignCylFwd_Center2 || plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 || plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2 || plc.PLC_Input.pre.TrayAlignCylFwd_Outlet)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Tray_Aligned);
                        }
                        if ( !plc.PLC_Input.pre.ShutterUp || plc.PLC_Input.pre.ShutterDown)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Front_Shutter_Closed);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Cleaning_Setting:
                        if (!plc.PLC_Motor_Drive_Read_Bit.StandStill || (Math.Truncate(plc.PLC_Motor_Drive_Read_Value.ActualVelocity) > 0))
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Tray_Moving_Cleaning);
                        }
                        if ((!((plc.PLC_Motor_Drive_Read_Value.ActualPosition >= -1) && (plc.PLC_Motor_Drive_Read_Value.ActualPosition <= 1))) || !plc.PLC_Motor_Drive_Read_Bit.Ready || plc.PLC_Motor_Drive_Read_Bit.Fault)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Tray_Up_Cleaning);
                        }
                        if (plc.PLC_Input.pre.TrayAlignCylFwd_Center1 || plc.PLC_Input.pre.TrayAlignCylFwd_Center2 || plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 || plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2 || plc.PLC_Input.pre.TrayAlignCylFwd_Outlet)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Tray_Aligned_Cleaning);
                        }
                        if (!plc.PLC_Input.pre.ShutterUp || plc.PLC_Input.pre.ShutterDown)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Front_Shutter_Closed_Cleaning);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Product_Tray_Control:
                        if (status.unit_mode == UNIT_MODE.PRODUCT)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_Tray_Control);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Product_Vacuum_Control:
                        if (status.unit_mode == UNIT_MODE.PRODUCT)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_Vacuum_Control);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Product_Vacuum_Setting:
                        if (status.unit_mode == UNIT_MODE.PRODUCT)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_Vacuum_Setting);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Product_Equipment_Operation:
                        if (status.unit_mode == UNIT_MODE.PRODUCT)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_Equipment_Control);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Product_Fan:
                        Byte pm_fan_status = 0;
                        bool pm_fan_status_check;
                        for (int i = 0; i < Box.mnt.hv_status.Length; i++)
                        {
                            pm_fan_status = Box.mnt.hv_status[i].dcdc_fault;
                        }
                        pm_fan_status_check = (pm_fan_status & 0x80) > 0 ? true : false;

                        if (!FanFaultCheck())
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_Chamber_Fan_Status);
                        }
                        if (pm_fan_status_check)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_PM_Fan_Status);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Product_Calibration:
                        int ch_count = 0;
                        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                        {
                            if (box.mnt.ch[i].error_code > 0)
                            {
                                ch_count++;
                            }
                        }
                        if (ch_count > 0)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_Channel_Board_Status);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Product_Alarm:
                        if ((plc.PLC_Alarm.AlarmCount > 0) || (box.mnt.basic_error > 0))
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.PRODUCTION_Alarm_Triggered);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Maint_Tray_Control:
                        if (status.current_state == CURRENT_STATE.EXECUTE)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.MAINTENANCE_Tray_Control);
                        }
                        break;

                    case FA3_INTERLOCK_CASE.Maint_Vacuum_Control:
                        if (status.current_state == CURRENT_STATE.EXECUTE)
                        {
                            InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.MAINTENANCE_Vacuum_Control);
                        }
                        break;
                }

                if (InterlockQueue.Count > 0)
                {
                    ProcessInterlockList.Clear();
                    int cnt = InterlockQueue.Count;
                    for (int j = 0; j < cnt; j++)
                    {
                        ProcessInterlockList.Add(InterlockQueue.Dequeue());
                    }
                    interlock_check = true;
                    process_interlock_check.Enqueue(true);
                    interlock_occur = true;
                }
                else interlock_occur = false;
            }
            return interlock_check;
        }

        private bool FMS_TRAY_TYPE_FEED(ref SENSOR_CHECK_TRAY_TYPE tray_type_chamber)
        {
            bool Tray_Sensor1 = plc.PLC_Input.pre.TrayType1;
            bool Tray_Sensor2 = plc.PLC_Input.pre.TrayType2;
            bool Tray_Sensor3 = plc.PLC_Input.pre.TrayType3;
            bool check = false;
            var tray_type_fms = base.fms_info.TrayType;

            Byte Tray_Type_Check = 0;
            Tray_Type_Check |= (Byte)((Tray_Sensor1 ? 1 : 0) << 2);
            Tray_Type_Check |= (Byte)((Tray_Sensor2 ? 1 : 0) << 1);
            Tray_Type_Check |= (Byte)((Tray_Sensor3 ? 1 : 0) << 0);
            /*
            트레이 타입 이름에 따른 위치 확인 필요
            센서1,센서2,센서3
            ooo-7 Formation Tray
            oox-6 Calibration Tray
            oxo-5 Setting Jig
            oxx-4 Nozzle Extract Jig
            xoo-3 DMC Cleaning Jig
            없음-2
            xxo-1 Fixture Block Transport Tool
            xxx-0 Nozzle Insert Jig
            */

            switch (tray_type_fms)
            {
                case CURRENT_TRAYTYPE_FMS.NONE:
                    AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_UNKNOWN_TRAY_NG, 0, DateTime.Now);
                    break;
                case CURRENT_TRAYTYPE_FMS.Production_Tray:
                    if (Tray_Type_Check == 7)
                    {
                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Production_Tray);
                        tray_type_chamber = SENSOR_CHECK_TRAY_TYPE.Production_Tray;
                        check = true;
                    }
                    else AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_PRODUCTION_TRAY_NG, 0, DateTime.Now);
                    break;

                case CURRENT_TRAYTYPE_FMS.Calibration_Tray:
                    if (Tray_Type_Check == 6)
                    {
                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Calibration_Tray);
                        tray_type_chamber = SENSOR_CHECK_TRAY_TYPE.Calibration_Tray;
                        check = true;
                    }
                    else AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_CALIBRATION_TRAY_NG, 0, DateTime.Now);
                    break;

                case CURRENT_TRAYTYPE_FMS.Setting_Jig:
                    if (Tray_Type_Check == 5)
                    {
                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Setting_Jig);
                        tray_type_chamber = SENSOR_CHECK_TRAY_TYPE.Setting_Jig;
                        check = true;
                    }
                    else AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_SETTING_JIG_NG, 0, DateTime.Now);
                    break;

                case CURRENT_TRAYTYPE_FMS.Nozzle_Extract_Jig:
                    if (Tray_Type_Check == 4)
                    {
                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Nozzle_Extract_Jig);
                        tray_type_chamber = SENSOR_CHECK_TRAY_TYPE.Nozzle_Extract_Jig;
                        check = true;
                    }
                    else AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_NOZZLE_EXTRACT_JIG_NG, 0, DateTime.Now);
                    break;

                case CURRENT_TRAYTYPE_FMS.DMC_Cleaning_Jig:
                    if (Tray_Type_Check == 3)
                    {
                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.DMC_Cleaning_Jig);
                        tray_type_chamber = SENSOR_CHECK_TRAY_TYPE.DMC_Cleaning_Jig;
                        check = true;
                        _NozzleCount = 0; // 24.09.10 Cleaning Tray 인식, Nozzle Count Reset - yth
                    }
                    else AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_DMC_CLEANING_JIG_NG, 0, DateTime.Now);
                    break;

                case CURRENT_TRAYTYPE_FMS.Fixture_Block_Transport_Tool:
                    if (Tray_Type_Check == 1)
                    {
                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Fixture_Block_Transport_Tool);
                        tray_type_chamber = SENSOR_CHECK_TRAY_TYPE.Fixture_Block_Transport_Tool;
                        check = true;
                    }
                    else AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_FIXTURE_BLOCK_TRANSPORT_NG, 0, DateTime.Now);
                    break;

                case CURRENT_TRAYTYPE_FMS.Nozzle_Insert_Jig:
                    if (Tray_Type_Check == 0)
                    {
                        SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE.Nozzle_Insert_Jig);
                        tray_type_chamber = SENSOR_CHECK_TRAY_TYPE.Nozzle_Insert_Jig;
                        check = true;
                    }
                    else AlarmAdd(ALARM_CODE.FCS_TRAYTYPE_NOZZLE_INSERT_JIG_NG, 0, DateTime.Now);
                    break;
            }
            return check;
        }

        private void Tray_Position(TRAY_TYPE tray_type)
        {
            switch (tray_type)
            {
                case TRAY_TYPE.TRAY_TYPE_1:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 2);
                    break;
                case TRAY_TYPE.TRAY_TYPE_2:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 3);
                    break;
                case TRAY_TYPE.TRAY_TYPE_3:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 4);
                    break;
                case TRAY_TYPE.TRAY_TYPE_4:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 5);
                    break;
                case TRAY_TYPE.TRAY_TYPE_5:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 6);
                    break;
                case TRAY_TYPE.TRAY_DOWN:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 1);
                    break;
                case TRAY_TYPE.TRAY_HOME:
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_Position_1, 0);
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 1);
                    break;
            }
        }

        private void SensorCheckTrayPosition(SENSOR_CHECK_TRAY_TYPE sc_tray_type)
        {
            switch (sc_tray_type)
            {
                //트레이타입
                //타입별로 트레이 위치 설정해줘야함
                case SENSOR_CHECK_TRAY_TYPE.Nozzle_Insert_Jig:
                    break;
                case SENSOR_CHECK_TRAY_TYPE.Fixture_Block_Transport_Tool:
                    break;
                case SENSOR_CHECK_TRAY_TYPE.DMC_Cleaning_Jig:
                    break;
                case SENSOR_CHECK_TRAY_TYPE.Nozzle_Extract_Jig:
                    break;
                case SENSOR_CHECK_TRAY_TYPE.Setting_Jig:
                    break;
                case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                    break;
                case SENSOR_CHECK_TRAY_TYPE.Production_Tray:
                    break;
            }
        }

        private void LeakageCheckSeq(ref ProcessStatus status)
        {
            var smc_lane1 = plc.PLC_Feedback_Data.VacuumLane1;
            var smc_lane2 = plc.PLC_Feedback_Data.VacuumLane2;
            var smc_lane3 = plc.PLC_Feedback_Data.VacuumLane3;
            var svr = plc.PLC_Feedback_Data.ServoValve;
            var svr_set_value = SettingInfoClass.LeakageSetValue;

            switch (status.leakage_check_seq)
            {
                case LEAKAGE_CHECK_SEQ.NONE:
                    {
                        if (SettingInfoClass.Leakage_Use)
                        {
                            if ((status.tray_type == SENSOR_CHECK_TRAY_TYPE.Setting_Jig) || (status.tray_type == SENSOR_CHECK_TRAY_TYPE.Production_Tray))
                            {
                                FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN);
                                process_state = SEQ_STATE.LeakageCheck;
                                status.leakage_check_seq = LEAKAGE_CHECK_SEQ.START_SVR_VALUE_SET;
                            }
                            else status.leakage_check_seq = LEAKAGE_CHECK_SEQ.COMPLETE;
                        }
                        else status.leakage_check_seq = LEAKAGE_CHECK_SEQ.COMPLETE;
                    }
                    break;

                case LEAKAGE_CHECK_SEQ.START_SVR_VALUE_SET:
                     if (base.sbc_connected)
                    {
                        base.sbc_client.ServoValveWrite((svr_set_value * -100).ToString());
                    }
                    status.leakage_check_seq = LEAKAGE_CHECK_SEQ.START_SVR_CHECK;
                    swTrayProcessCheck.Restart();
                    break;
                case LEAKAGE_CHECK_SEQ.START_SVR_CHECK:
                    if (swTrayProcessCheck.ElapsedMilliseconds <= (SettingInfoClass.LeakageCheckTimeout_SVR * 1000))
                    {
                        if (((svr_set_value - SettingInfoClass.LeakageCheckRange_SVR) <= svr) && ((svr_set_value + SettingInfoClass.LeakageCheckRange_SVR) >= svr))
                        {
                            status.leakage_check_seq = LEAKAGE_CHECK_SEQ.START_SMC_OPEN;
                        }
                    }
                    else
                    {
                        //timeout
                        AlarmAdd(ALARM_CODE.FCS_LEAKAGE_SVR_CHECK_NG, 0, DateTime.Now);
                        status.leakage_check_seq = LEAKAGE_CHECK_SEQ.FAIL;
                    }
                    break;
                case LEAKAGE_CHECK_SEQ.START_SMC_OPEN:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN);
                    swTrayProcessCheck.Restart();
                    status.leakage_check_seq = LEAKAGE_CHECK_SEQ.START_SMC_CHECK;
                    break;
                case LEAKAGE_CHECK_SEQ.START_SMC_CHECK:
                    if (swTrayProcessCheck.ElapsedMilliseconds <= (SettingInfoClass.LeakageCheckTimeout_SMC * 1000))
                    {
                        var sensing_val_down = svr_set_value - SettingInfoClass.LeakageCheckRange_SMC;
                        var sensing_val_up = svr_set_value + SettingInfoClass.LeakageCheckRange_SMC;
                        if (((sensing_val_down <= smc_lane1) && (sensing_val_up >= smc_lane1)) &&
                        ((sensing_val_down <= smc_lane2) && (sensing_val_up >= smc_lane2)) &&
                        ((sensing_val_down <= smc_lane3) && (sensing_val_up >= smc_lane3)))
                        {
                            status.leakage_check_seq = LEAKAGE_CHECK_SEQ.START_SMC_CLOSE;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.FCS_LEAKAGE_SMC_CHECK_NG, 0, DateTime.Now);
                        status.leakage_check_seq = LEAKAGE_CHECK_SEQ.FAIL;
                    }
                    break;
                case LEAKAGE_CHECK_SEQ.START_SMC_CLOSE:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE);
                    status.leakage_check_seq = LEAKAGE_CHECK_SEQ.SMC_LEAKCHECK;
                    break;
                case LEAKAGE_CHECK_SEQ.SMC_LEAKCHECK:
                    if (swTrayProcessCheck.ElapsedMilliseconds <= (SettingInfoClass.LeakageCheckTimeout_SMC * 1000))
                    {
                        var sensing_val_down = svr_set_value - SettingInfoClass.LeakageCheckRange_SMC;
                        var sensing_val_up = svr_set_value + SettingInfoClass.LeakageCheckRange_SMC;
                        if (((sensing_val_down > smc_lane1) || (sensing_val_up < smc_lane1)) ||
                        ((sensing_val_down > smc_lane2) || (sensing_val_up < smc_lane2)) ||
                        ((sensing_val_down > smc_lane3) || (sensing_val_up < smc_lane3)))
                        {
                            AlarmAdd(ALARM_CODE.FCS_LEAKAGE_SMC_CHECK_NG, 0, DateTime.Now);
                            status.leakage_check_seq = LEAKAGE_CHECK_SEQ.FAIL;
                        }
                    }
                    else
                    {
                        status.leakage_check_seq = LEAKAGE_CHECK_SEQ.END_SMC_OPEN;
                    }
                    break;
                case LEAKAGE_CHECK_SEQ.END_SMC_OPEN:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN);
                    break;
                case LEAKAGE_CHECK_SEQ.END_SVR_VALUE_SET:
                    if (base.sbc_connected)
                    {
                        base.sbc_client.ServoValveWrite("0");
                    }
                    status.leakage_check_seq = LEAKAGE_CHECK_SEQ.END_SMC_CHECK;
                    break;
                case LEAKAGE_CHECK_SEQ.END_SMC_CHECK:
                    if (swTrayProcessCheck.ElapsedMilliseconds <= (SettingInfoClass.LeakageCheckTimeout_SMC * 1000))
                    {
                        var sensing_val_down = 0 - SettingInfoClass.LeakageCheckRange_SMC;
                        var sensing_val_up = 0 + SettingInfoClass.LeakageCheckRange_SMC;
                        if (((sensing_val_down <= smc_lane1) && (sensing_val_up >= smc_lane1)) &&
                        ((sensing_val_down <= smc_lane2) && (sensing_val_up >= smc_lane2)) &&
                        ((sensing_val_down <= smc_lane3) && (sensing_val_up >= smc_lane3)))
                        {
                            status.leakage_check_seq = LEAKAGE_CHECK_SEQ.START_SMC_CLOSE;
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.FCS_LEAKAGE_SMC_CHECK_NG, 0, DateTime.Now);
                        status.leakage_check_seq = LEAKAGE_CHECK_SEQ.FAIL;
                    }
                    break;
                case LEAKAGE_CHECK_SEQ.END_SMC_CLOSE:
                    FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE);
                    status.leakage_check_seq = LEAKAGE_CHECK_SEQ.COMPLETE;
                    break;
                case LEAKAGE_CHECK_SEQ.COMPLETE:
                    break;
                case LEAKAGE_CHECK_SEQ.FAIL:
                    status.op_seq_check = OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK;
                    break;
            }
        }

        private void BlockageCheckSeq(ref ProcessStatus status)
        {
            if (status.op_seq_check == OPERATION_SEQUENCE_CHECK.STOPPTING_CHECK)
            {
                status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.SVR_SMC_CLOSE;
            }

            var smc_lane1 = plc.PLC_Feedback_Data.VacuumLane1;
            var smc_lane2 = plc.PLC_Feedback_Data.VacuumLane2;
            var smc_lane3 = plc.PLC_Feedback_Data.VacuumLane3;
            var svr_set_value = SettingInfoClass.BlockageSetValue;
            var val_min = SettingInfoClass.BlockageLowerLimit;
            var val_max = SettingInfoClass.BlockageUpperLimit;

            switch (status.blockage_check_seq)
            {
                case BLOCKAGE_CHECK_SEQ.NONE:
                    if (SettingInfoClass.Blockage_Use) status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.SVR_SMC_OPEN;
                    else status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.COMPLETE;
                    break;

                case BLOCKAGE_CHECK_SEQ.SVR_SMC_OPEN:
                    if ((status.tray_type == SENSOR_CHECK_TRAY_TYPE.Setting_Jig) || (status.tray_type == SENSOR_CHECK_TRAY_TYPE.Production_Tray))
                    {
                        FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_OPEN);
                        FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_OPEN);
                        process_state = SEQ_STATE.BlockageCheck;
                        status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.START_SVR_VALUE_SET;
                    }
                    else status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.COMPLETE;
                    break;

                case BLOCKAGE_CHECK_SEQ.START_SVR_VALUE_SET:
                    if (base.sbc_connected)
                    {
                        base.sbc_client.ServoValveWrite((svr_set_value * -100).ToString());
                        status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.START_SMC_CHECK;
                        swBlockageCheck.Restart();
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.FCS_BLOCKAGE_SBC_SET_NG, 0, DateTime.Now);
                        status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.FAIL;
                    }
                    break;

                case BLOCKAGE_CHECK_SEQ.START_SMC_CHECK:
                    if (swBlockageCheck.ElapsedMilliseconds <= (SettingInfoClass.BlockageCheckTime * 1000))
                    {
                        if ((-10 >= smc_lane1) && (-10 >= smc_lane2) && (-10 >= smc_lane3))
                        {
                            status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.PASS_SMC_CHECK;
                            swBlockageCheck.Restart();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.FCS_BLOCKAGE_SMC_CHECK_NG, 0, DateTime.Now);
                        status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.FAIL;
                        swBlockageCheck.Stop();
                    }
                    break;

                case BLOCKAGE_CHECK_SEQ.PASS_SMC_CHECK:
                    if (swBlockageCheck.ElapsedMilliseconds <= (SettingInfoClass.BlockageCheckTime * 1000))
                    {
                        if (((val_max >= smc_lane1) && (val_min <= smc_lane1)) &&
                        ((val_max >= smc_lane2) && (val_min <= smc_lane2)) &&
                        ((val_max >= smc_lane3) && (val_min <= smc_lane3)))
                        {
                            status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.PASS_SVR_VALUE_SET_END;
                            swBlockageCheck.Stop();
                        }
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.FCS_BLOCKAGE_SMC_CHECK_NG, 0, DateTime.Now);
                        status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.FAIL;
                        swBlockageCheck.Stop();
                    }
                    break;

                case BLOCKAGE_CHECK_SEQ.PASS_SVR_VALUE_SET_END:
                    if (base.sbc_connected)
                    {
                        base.sbc_client.ServoValveWrite("0".ToString());
                        status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.SVR_SMC_CLOSE;
                    }
                    else
                    {
                        AlarmAdd(ALARM_CODE.FCS_BLOCKAGE_SBC_SET_NG, 0, DateTime.Now);
                        status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.FAIL;
                    }
                    break;

                case BLOCKAGE_CHECK_SEQ.SVR_SMC_CLOSE:
                    if ((status.tray_type == SENSOR_CHECK_TRAY_TYPE.Setting_Jig) || (status.tray_type == SENSOR_CHECK_TRAY_TYPE.Production_Tray))
                    {
                        FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_MAIN_CLOSE);
                        FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.VACUUM_ALL_LANE_CLOSE);
                    }
                    status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.COMPLETE;
                    break;

                case BLOCKAGE_CHECK_SEQ.COMPLETE:
                    status.BlockageStart = false;
                    //얼라인 시작 -> 트레이 업 -> 리키지체크
                    break;

                case BLOCKAGE_CHECK_SEQ.FAIL:
                    StateChangeReq(ref status);
                    StateChanging(ref status);
                    StateChanged(ref status, CURRENT_STATE.STOPPING);
                    break;
            }
        }

        int old_lc = (int)LAMP_COLOR.NONE;

        private void LampCheckSequence(int lc)
        {
            if (base.plc_connected)
            {
                if (old_lc == lc) return;
                //old_lc = old_lc & (~lc);
                //off
                if ((old_lc & (int)LAMP_COLOR.RED_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp1_Solid, false);
                }

                if ((old_lc & (int)LAMP_COLOR.RED_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp1_Blink, false);
                }

                if ((old_lc & (int)LAMP_COLOR.YELLOW_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp2_Solid, false);
                }

                if ((old_lc & (int)LAMP_COLOR.YELLOW_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp2_Blink, false);
                }

                if ((old_lc & (int)LAMP_COLOR.GREEN_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp3_Solid, false);
                }

                if ((old_lc & (int)LAMP_COLOR.GREEN_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp3_Blink, false);
                }

                if ((old_lc & (int)LAMP_COLOR.BLUE_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp4_Solid, false);
                }

                if ((old_lc & (int)LAMP_COLOR.BLUE_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp4_Blink, false);
                }

                if ((old_lc & (int)LAMP_COLOR.WHITE_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp5_Solid, false);
                }

                if ((old_lc & (int)LAMP_COLOR.WHITE_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp5_Blink, false);
                }
                //on
                if ((lc & (int)LAMP_COLOR.RED_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp1_Solid, true);
                }

                if ((lc & (int)LAMP_COLOR.RED_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp1_Blink, true);
                }

                if ((lc & (int)LAMP_COLOR.YELLOW_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp2_Solid, true);
                }

                if ((lc & (int)LAMP_COLOR.YELLOW_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp2_Blink, true);
                }

                if ((lc & (int)LAMP_COLOR.GREEN_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp3_Solid, true);
                }

                if ((lc & (int)LAMP_COLOR.GREEN_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp3_Blink, true);
                }

                if ((lc & (int)LAMP_COLOR.BLUE_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp4_Solid, true);
                }

                if ((lc & (int)LAMP_COLOR.BLUE_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp4_Blink, true);
                }

                if ((lc & (int)LAMP_COLOR.WHITE_SOLID) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp5_Solid, true);
                }

                if ((lc & (int)LAMP_COLOR.WHITE_BLINK) > 0)
                {
                    base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_SignalTowerLamp5_Blink, true);
                }

                old_lc = lc;
            }
        }

        private int LampColorCheck(ref ProcessStatus status)
        {
            int col = (int)LAMP_COLOR.NONE;

            if (status.current_state == CURRENT_STATE.STOPPING || status.current_state == CURRENT_STATE.HELD || status.current_state == CURRENT_STATE.HOLDING || plc.PLC_Motor_Drive_Read_Bit.Fault)
            {
                //폴트일때
                //생산을 방해하는 기술적인 문제나 경보가 발생할때
                //예 : 저유량, 설비의 낮은 압력, 모터의 트립
                //설비 내부 조건에 대한 경우일때
                //HELD 상태 일때

                if (status.current_state == CURRENT_STATE.SUSPENDING || status.current_state == CURRENT_STATE.SUSPENDED)
                {
                    col = (int)LAMP_COLOR.RED_SOLID | (int)LAMP_COLOR.YELLOW_SOLID;
                }

                else if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_IN_CHECK))
                {
                    if (status.current_state == CURRENT_STATE.SUSPENDING || status.current_state == CURRENT_STATE.SUSPENDED)
                    {
                        col = (int)LAMP_COLOR.RED_SOLID | (int)LAMP_COLOR.WHITE_BLINK | (int)LAMP_COLOR.YELLOW_SOLID;
                    }

                    else col = (int)LAMP_COLOR.RED_SOLID | (int)LAMP_COLOR.WHITE_BLINK;
                }

                else col = (int)LAMP_COLOR.RED_SOLID;
            }

            if (status.current_state == CURRENT_STATE.ABORTING || status.current_state == CURRENT_STATE.ABORTED || plc.PLC_Input.pre.WaterCoolLeak/*<-B접, 수정필요*/ ||
                /*plc.PLC_Input.DcMcbTripTotal_Main || plc.PLC_Input.DcMcbTripTotal_Power || plc.PLC_Input.DcMcbTripTotal_Remote ||
                plc.PLC_Input.GpsMcbTripTotal_Main || plc.PLC_Input.GpsMcbTripTotal_Power || plc.PLC_Input.GpsMcbTripTotal_Remote ||
                plc.PLC_Input.UpsMcbTripTotal_Main || plc.PLC_Input.UpsMcbTripTotal_Power || plc.PLC_Input.UpsMcbTripTotal_Remote ||
                */
                plc.PLC_Input.pre.TempState_Main || plc.PLC_Input.pre.TempState_Power || plc.PLC_Input.pre.TempState_Remote)
            {
                //세이프티 스탑일때
                //생산을 방해하는 비상 정지 또는 위험한 상황이 발생할때
                //예 : 비상 정지, 세이프티 관련 트립, 리크 감지, 고온 감지

                if (status.current_state == CURRENT_STATE.SUSPENDING || status.current_state == CURRENT_STATE.SUSPENDED)
                {
                    col = (int)LAMP_COLOR.RED_BLINK | (int)LAMP_COLOR.YELLOW_SOLID;
                }

                else if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_IN_CHECK))
                {
                    if (status.current_state == CURRENT_STATE.SUSPENDING || status.current_state == CURRENT_STATE.SUSPENDED)
                    {
                        col = (int)LAMP_COLOR.RED_BLINK | (int)LAMP_COLOR.YELLOW_SOLID | (int)LAMP_COLOR.WHITE_BLINK;
                    }

                    else col = (int)LAMP_COLOR.RED_BLINK | (int)LAMP_COLOR.WHITE_BLINK;
                }

                else col = (int)LAMP_COLOR.RED_BLINK;
            }

            if (status.current_state == CURRENT_STATE.SUSPENDING || status.current_state == CURRENT_STATE.SUSPENDED)
            {
                //대기 중 일때
                //예 : 공급트랙이 비어있음, 트랙이 가득 참, 재료 버퍼가 비어있음
                //외부 조건에 대한 경우일때
                //SUSPENDED 상태 일때

                if (status.unit_mode == UNIT_MODE.PRODUCT && old_lc != (int)LAMP_COLOR.RED_SOLID && old_lc != (int)LAMP_COLOR.RED_BLINK)
                {
                    col = (int)LAMP_COLOR.YELLOW_SOLID | (int)LAMP_COLOR.GREEN_SOLID;
                }

                else if ((status.unit_mode == UNIT_MODE.PRODUCT || status.unit_mode == UNIT_MODE.MAINT) && status.current_state == CURRENT_STATE.EXECUTE && old_lc != (int)LAMP_COLOR.RED_BLINK && old_lc != (int)LAMP_COLOR.RED_SOLID)
                {
                    if (status.unit_mode == UNIT_MODE.PRODUCT && old_lc != (int)LAMP_COLOR.RED_SOLID && old_lc != (int)LAMP_COLOR.RED_BLINK)
                    {
                        col = (int)LAMP_COLOR.YELLOW_SOLID | (int)LAMP_COLOR.GREEN_SOLID | (int)LAMP_COLOR.WHITE_SOLID;
                    }

                    else col = (int)LAMP_COLOR.YELLOW_SOLID | (int)LAMP_COLOR.WHITE_SOLID;
                }

                else if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_IN_CHECK))
                {
                    if (status.unit_mode == UNIT_MODE.PRODUCT && old_lc != (int)LAMP_COLOR.RED_SOLID && old_lc != (int)LAMP_COLOR.RED_BLINK)
                    {
                        col = (int)LAMP_COLOR.YELLOW_SOLID | (int)LAMP_COLOR.GREEN_SOLID | (int)LAMP_COLOR.WHITE_BLINK;
                    }

                    else col = (int)LAMP_COLOR.YELLOW_SOLID | (int)LAMP_COLOR.WHITE_BLINK;
                }

                else col = (int)LAMP_COLOR.YELLOW_SOLID;
            }
            /*
            if (조건 확인 필요)
            {
                //경고일때
                //정지가 예상될때
                //예 : 재료 버퍼가 거의 비어있음, 저유량 경고, 생산중지 요청, 교정 경고
                //내부 또는 외부 조건으로 인해 예상되는 정지일때 (노란색 또는 빨간색(solid 또는 blink)으로 전환될 수 있습니다)

                col = (int)LAMP_COLOR.YELLOW_BLINK;
            }
            */
            if (status.unit_mode == UNIT_MODE.PRODUCT && old_lc != (int)LAMP_COLOR.RED_SOLID && old_lc != (int)LAMP_COLOR.RED_BLINK)
            {
                //생산 모드일때
                //빨간색 램프가 꺼져 있을때

                if ((status.unit_mode == UNIT_MODE.PRODUCT || status.unit_mode == UNIT_MODE.MAINT) && status.current_state == CURRENT_STATE.EXECUTE && old_lc != (int)LAMP_COLOR.RED_BLINK && old_lc != (int)LAMP_COLOR.RED_SOLID)
                {
                    col = (int)LAMP_COLOR.GREEN_SOLID | (int)LAMP_COLOR.WHITE_SOLID;
                }

                else if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_IN_CHECK))
                {
                    col = (int)LAMP_COLOR.GREEN_SOLID | (int)LAMP_COLOR.WHITE_BLINK;
                }

                else col = (int)LAMP_COLOR.GREEN_SOLID;
            }
            /*
            if (true)
            {
                //미사용

                col = (int)LAMP_COLOR.GREEN_BLINK;
            }
            
            if (조건 확인 필요)
            {
                //필수적인 작업을 필수로 해야할떄(교정상태 경고)
                //예 : 교정 필요, 설비의 부품이나 재료는 생산을 시작하기 전에 품질 검사가 필요
                //파란색(solid)은 설비가 계속 작동하는 동안 발생할 수 있거나, 설비를 정지해야 할 수도 있습니다. 그러나 이로인해 빨간색(solid)은 켜지지 않습니다.

                col = (int)LAMP_COLOR.BLUE_SOLID;
            }
            
            if (조건 확인 필요)
            {
                //필수적인 작업이 임박하였을때(교정상태 경고)
                //정상적인 작업자 절차가 필요함을 나타낼때
                //예 : x시간 내에 교정이 필요함, 품질 검사를 위한 부품이 곧 검사소에 도착함, 생산을 계속하기 전에 작업자의 시각적인 확인이 필요함(일반작업을 할때)

                col = (int)LAMP_COLOR.BLUE_BLINK;
            }
            */
            if ((status.unit_mode == UNIT_MODE.PRODUCT || status.unit_mode == UNIT_MODE.MAINT) && status.current_state == CURRENT_STATE.EXECUTE && old_lc != (int)LAMP_COLOR.RED_BLINK && old_lc != (int)LAMP_COLOR.RED_SOLID)
            {
                //레시피가 실행 중 일때 (모드 : 프로덕트/메인트, 상태 : Execute 일때)
                //빨간색 램프가 꺼져 있을때

                col = (int)LAMP_COLOR.WHITE_SOLID;
            }

            if (FA3_Operation_Sequence(ref status, OPERATION_SEQUENCE.TRAY_IN_CHECK))
            {
                //챔버에 트레이가 들어있을때 (모든 모드에서)

                col = (int)LAMP_COLOR.WHITE_BLINK;
            }

            return col;
        }

#endregion

        private KEY_MODE KeyCheck()
        {
            bool local1 = false;
            bool local2 = false;
            switch(base.station)
            {
                case STATION.Formation:
                    local1 = plc.PLC_Input.pre.ModeLocal1_Jig;
                    local2 = plc.PLC_Input.pre.ModeLocal2_Jig;
                    break;
                case STATION.DMC:
                    local1 = plc.PLC_Input.dmc.ModeLocal1_Jig;
                    local2 = plc.PLC_Input.dmc.ModeLocal2_Jig;
                    break;
                case STATION.Manual:
                    local1 = plc.PLC_Input.manu.ModeLocal1_Jig;
                    local2 = plc.PLC_Input.manu.ModeLocal2_Jig;
                    break;
            }
            if (base.plc_connected)
            {
                if (local1 && local2) 
                    return KEY_MODE.REMOTE;
                else return KEY_MODE.LOCAL;
            }
            else return KEY_MODE.REMOTE;
        }

        private (int time, ushort millitm) time_t2DateTime(DateTime time_t)
        {
            DateTime dt = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            int seconds = (int)(time_t - dt).TotalSeconds;
            ushort milliseconds = (ushort)time_t.Millisecond;
            return (seconds, milliseconds);
        }

        private void InitializeStressTest(ref StressTestInfo data)
        {
            data.sw = new Stopwatch();
            data.delay = new Stopwatch();
            data.timeout = new Stopwatch();
            data.set_cnt = 0;
            data.set_min = 0;
            data.set_delay_milli = 0;
            data.set_timeout_sec = 0;
            data.set_type = STRESS_TEST_END_TYPE.COUNT;
            data.cnt = 0;
            data.state = true;
        }


        private bool ClearOperationQueues()
        {
            bool alarmCheck = false;

            if (OperationCommandQueue.Count > 0)
            {
                OperationCommandQueue.Clear();
                alarmCheck = true;
            }
            if (UnitModeChangeQueue.Count > 0)
            {
                UnitModeChangeQueue.Clear();
                alarmCheck = true;
            }
            if (ControlCommandQueue.Count > 0)
            {
                ControlCommandQueue.Clear();
                alarmCheck = true;
            }

            return alarmCheck;
        }

        private void UpdateStatus(ProcessStatus status)
        {
            lock (lockObject)
            {
                _Status = status;
            }
        }

        private void HandleOperationCommands(ref ProcessStatus status)
        {
            if (OperationCommandQueue.Count > 0)
            {
                status.cmd = OperationCommandQueue.Dequeue();
            }
        }

        private void HandleUnitModeChangeRequests(ref ProcessStatus status)
        {
            if (UnitModeChangeQueue.Count > 0)
            {
                UNIT_MODE in_mode = UnitModeChangeQueue.Dequeue();

                if (SettingInfoClass.InterLockCheck)
                {
                    if ((status.current_state != CURRENT_STATE.STOPPED) && (status.current_state != CURRENT_STATE.RESETTING) && (status.current_state != CURRENT_STATE.HELD) && (status.unit_mode == UNIT_MODE.MAINT))
                    {
                        AlarmAdd(ALARM_CODE.FCS_LOCAL_MODE_TO_PRODUCT_FAIL, 0, DateTime.Now);
                        QueueClass.ErrorMsgAdd(base.bay, base.floor, ALARM_CODE.FCS_LOCAL_MODE_TO_PRODUCT_FAIL, string.Empty);
                    }

                    else if ((status.current_state != CURRENT_STATE.STOPPED) && (status.current_state != CURRENT_STATE.RESETTING) && (status.current_state != CURRENT_STATE.HELD)
                    && (status.current_state != CURRENT_STATE.ABORTED) && (status.current_state != CURRENT_STATE.SUSPENDED) && (status.unit_mode == UNIT_MODE.PRODUCT))
                    {
                        AlarmAdd(ALARM_CODE.FCS_LOCAL_MODE_TO_MAINT_FAIL, 0, DateTime.Now);
                        QueueClass.ErrorMsgAdd(base.bay, base.floor, ALARM_CODE.FCS_LOCAL_MODE_TO_MAINT_FAIL, string.Empty);
                    }
                    else
                    {
                        QueueClass.StatusMsgAdd(base.bay, base.floor, "Status:Change unit mode " + status.unit_mode.ToString() + "->" + in_mode.ToString());
                        status.unit_mode = in_mode;
                        ControlCommandQueue.Clear();
                        if (base.sbc_connected)
                        {
                            box_client.PublishSBC(base.bay, base.floor, (int)status.unit_mode, status.unit_mode_request, status.unit_mode_change_in_progress, (int)status.current_state, status.state_request, status.state_change_in_progress);
                        }
                        if ((base.plc_connected) && (plc_client != null))
                        {
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_StateCurrent, (int)status.current_state);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_StateRequested, status.state_request ? 1 : 0);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.C_StateChangeInProgress, status.state_change_in_progress ? 1 : 0);

                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_UnitModeCurent, (int)status.unit_mode);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.C_UnitModeRequested, status.unit_mode_request ? 1 : 0);
                            base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.C_UnitModeChangeInProgress, status.unit_mode_change_in_progress ? 1 : 0);
                        }
                    }
                }
                else
                {
                    QueueClass.StatusMsgAdd(base.bay, base.floor, "Status:Change unit mode " + status.unit_mode.ToString() + "->" + in_mode.ToString());
                    status.unit_mode = in_mode;
                    ControlCommandQueue.Clear();
                    if (base.sbc_connected)
                    {
                        box_client.PublishSBC(base.bay, base.floor, (int)status.unit_mode, status.unit_mode_request, status.unit_mode_change_in_progress, (int)status.current_state, status.state_request, status.state_change_in_progress);
                    }
                    if ((base.plc_connected) && (plc_client != null))
                    {
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_StateCurrent, (int)status.current_state);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_StateRequested, status.state_request ? 1 : 0);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.C_StateChangeInProgress, status.state_change_in_progress ? 1 : 0);

                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_UnitModeCurent, (int)status.unit_mode);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.C_UnitModeRequested, status.unit_mode_request ? 1 : 0);
                        base.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.C_UnitModeChangeInProgress, status.unit_mode_change_in_progress ? 1 : 0);
                    }
                }

                if (in_mode != status.unit_mode)
                {
                    if (status.current_state != CURRENT_STATE.STOPPED)
                    {
                        StateChangeReq(ref status);
                        StateChanging(ref status);
                        StateChanged(ref status, CURRENT_STATE.STOPPING);
                    }
                }
            }
        }

        private void HandleControlCommands(ref ProcessStatus status)
        {
            if (ControlCommandQueue.Count > 0)
            {
                if (status.unit_mode == UNIT_MODE.MANUAL)
                {
                    var control_cmd_data = ControlCommandQueue.Dequeue();
                    FA3_Control_Command(ref status, control_cmd_data.cmd, control_cmd_data.data);
                }
                else if (status.unit_mode == UNIT_MODE.MAINT)
                {
                    switch (status.current_state)
                    {
                        case CURRENT_STATE.STOPPED:
                        case CURRENT_STATE.HELD:
                        case CURRENT_STATE.RESETTING:
                            var control_cmd_data = ControlCommandQueue.Dequeue();
                            FA3_Control_Command(ref status, control_cmd_data.cmd, control_cmd_data.data);
                            break;
                        default:
                            ControlCommandQueue.Clear();
                            AlarmAdd(ALARM_CODE.CANNOT_OPERATE_ERROR, 0, DateTime.Now);
                            QueueClass.StatusMsgAdd(base.bay, base.floor, "maint is not supported :" + status.current_state.ToString());
                            break;
                    }
                }
                else if (status.unit_mode == UNIT_MODE.PRODUCT)
                {
                    switch (status.current_state)
                    {
                        case CURRENT_STATE.STOPPED:
                        case CURRENT_STATE.SUSPENDED:
                        case CURRENT_STATE.ABORTED:
                        case CURRENT_STATE.HELD:
                        case CURRENT_STATE.RESETTING:
                            var control_cmd_data = ControlCommandQueue.Dequeue();
                            FA3_Control_Command(ref status, control_cmd_data.cmd, control_cmd_data.data);
                            break;
                        default:
                            ControlCommandQueue.Clear();
                            AlarmAdd(ALARM_CODE.CANNOT_OPERATE_ERROR, 0, DateTime.Now);
                            QueueClass.StatusMsgAdd(base.bay, base.floor, "Product is not supported :" + status.current_state.ToString());
                            break;
                    }
                }
                else
                {
                    ControlCommandQueue.Clear();
                    QueueClass.StatusMsgAdd(base.bay, base.floor, "operation is manual only");
                }
            }
        }

        private void HandleAlarmProcessing(ref ProcessStatus status, ref AlarmPack[] old_alarm)
        {
            #region alarm
            bool alarm_send_sbc = false;
            if (remove_alarms.Count > 0)
            {
                List<AlarmPack> remove_items = new List<AlarmPack>();
                List<AlarmPack> remove_items_cleaartime = new List<AlarmPack>();
                List<AlarmInfoSBC> alarms_pack = new List<AlarmInfoSBC>();
                int cnt = remove_alarms.Count;
                int cntAlarm = 0;
                for (int i = 0; i < cnt; i++)
                {
                    var alarm = remove_alarms.Dequeue();
                    var current_alarms = CurrentAlarms;
                    for (int j = 0; j < current_alarms.Count; j++)
                    {
                        if ((current_alarms[j].channel == alarm.channel) && (current_alarms[j].index == alarm.index))
                        {
                            var item = current_alarms[j];
                            remove_items.Add(item);
                            remove_items_cleaartime.Add(alarm);
                        }
                    }
                }

                for (int j = 0; j < remove_items.Count; j++)
                {
                    var item = remove_items[j];
                    CurrentAlarmsRemove(remove_items[j]);
                    item.clear_time = remove_items_cleaartime[j].clear_time;
                    // 24.09.19 채널알람 채널 표기 추가 - yth
                    if (item.channel > 0) item.description = "(ch" + item.channel.ToString("D2") + ")" + item.description;
                    LogClass.AlarmSave(item);

                    if (item.id != 0)
                    {
                        var index = GlobalClass.ErrorCodeConvert_NORTHVOLT.FirstOrDefault(x => ((x.Value.id == item.id) && (x.Value.cat == item.category) && (x.Value.val == item.value))).Key;
                        var alarm_info = new AlarmInfoSBC();
                        alarm_info.index = (ushort)index;
                        var occurt = time_t2DateTime(item.occur_time);
                        var cleart = time_t2DateTime(item.clear_time);
                        alarm_info.time_event.time = occurt.time;
                        alarm_info.time_event.millitm = occurt.millitm;
                        alarm_info.time_reset.time = occurt.time;
                        alarm_info.time_reset.millitm = cleart.millitm;
                        // 24.09.23 index 값만 비교하여 리스트에 존재하는지 확인
                        if (!alarms_pack.Any(x => x.index == alarm_info.index))
                        {
                            alarms_pack.Add(alarm_info);
                            cntAlarm++;
                        }
                    }
                }
                if (box_client != null && cntAlarm > 0)
                {
                    box_client.PublishSBCAlarm(bay, floor, alarms_pack.Count, alarms_pack.ToArray());
                    old_alarm = CurrentAlarmsList().ToArray();
                }
                alarms_pack.Clear();
                alarms_pack = null;
            }

            if (QueueClass.ChamberEnd.Count > 0)
            {
                EndThread = QueueClass.ChamberEnd.Peek();
                var current_alarms = CurrentAlarms;
                var dt = DateTime.Now;
                for (int j = 0; j < current_alarms.Count; j++)
                {
                    var item = current_alarms[j];
                    item.clear_time = dt;
                    LogClass.AlarmSave(item);
                }
            }

            var alarms = CurrentAlarmsList().ToArray();
            if ((old_alarm != null) && (!Enumerable.SequenceEqual(alarms, old_alarm)))
            {
                int cntAlarm = 0;
                List<AlarmInfoSBC> alarms_pack = new List<AlarmInfoSBC>();
                foreach (AlarmPack alp in alarms)
                {
                    if (alp.id != 0)
                    {
                        var index = GlobalClass.ErrorCodeConvert_NORTHVOLT.FirstOrDefault(x => ((x.Value.id == alp.id) && (x.Value.cat == alp.category) && (x.Value.val == alp.value))).Key;
                        Trace.WriteLine("Occur Alarm Index : " + index.ToString() + " , Src Index : " + alp.index);
                        var alarm_info = new AlarmInfoSBC();

                        alarm_info.index = (ushort)index;
                        var occurt = time_t2DateTime(alp.occur_time);
                        var cleart = time_t2DateTime(alp.clear_time);
                        alarm_info.time_event.time = occurt.time;
                        alarm_info.time_event.millitm = occurt.millitm;
                        alarm_info.time_reset.time = occurt.time;
                        alarm_info.time_reset.millitm = cleart.millitm;
                        // 24.09.23 index 값만 비교하여 리스트에 존재하는지 확인
                        if (!alarms_pack.Any(x => x.index == alarm_info.index))
                        {
                            alarms_pack.Add(alarm_info);
                            cntAlarm++;
                        }
                    }
                }
                if (cntAlarm > 0) box_client.PublishSBCAlarm(bay, floor, alarms_pack.Count, alarms_pack.ToArray());
                alarms_pack.Clear();
                alarms_pack = null;
                alarm_send_sbc = false;
                old_alarm = alarms;
            }
            else if (old_alarm == null)
            {
                old_alarm = alarms;
            }
            #endregion
        }

        private void PerformSiteSpecificProcessing(ref ProcessStatus status, ref StressTestData stress)
        {
            switch (status.site_sel)
            {
                case SITE_SELECT.FA3:
                    switch (status.unit_mode)
                    {
                        case UNIT_MODE.PRODUCT:
                            FA3_ProductionProc(ref status);
                            break;
                        case UNIT_MODE.MAINT:
                            FA3_MaintProc(ref status);
                            break;
                        case UNIT_MODE.MANUAL:
                            FA3_ManualProc(ref status, ref stress);
                            break;
                    }
                    status.cmd = OPERATION_COMMAND.NONE;// 누락 추가
                    status.lamp_status = LampColorCheck(ref status);
                    LampCheckSequence(status.lamp_status);
                    break;
            }
        }

        bool SBCconnectCheck = false;

        private void Func()
        {
            bool plc_first_connect = false;
            bool sbc_first_connect = false;
            ProcessStatus status = new ProcessStatus();
            StressTestData stress = new StressTestData();
            AlarmPack[] old_alarm=null;

            status.cmd = OPERATION_COMMAND.NONE;
            status.current_state = CURRENT_STATE.STOPPED;
            status.state_change_in_progress=false;
            status.state_request = false;
            status.unit_mode = UNIT_MODE.NONE;
            status.unit_mode_change_in_progress=false;
            status.unit_mode_request = false;
            status.key_mode = KEY_MODE.NONE;
            status.site_sel = SettingInfoClass.SiteSelect;
            status.lamp_status = (int)LAMP_COLOR.NONE;
            status.tray_type = SENSOR_CHECK_TRAY_TYPE.Production_Tray;
            status.leakage_check_seq = LEAKAGE_CHECK_SEQ.NONE;
            status.blockage_check_seq = BLOCKAGE_CHECK_SEQ.NONE;
            status.op_seq_check = OPERATION_SEQUENCE_CHECK.NONE;
            status.interlock_check_show = false;
            status.mes_enable = SettingInfoClass.MES_ENABLE;
            status.fms_enable = SettingInfoClass.FMS_ENABLE;
            status.starting_seq = STARTING_STATE.NONE;

            InitializeStressTest(ref stress.damper);
            InitializeStressTest(ref stress.align);
            InitializeStressTest(ref stress.shutter);
            InitializeStressTest(ref stress.lift);
            InitializeStressTest(ref stress.cal);

            while (!EndThread)
            {
                
                if(plc_connected&&(!plc_first_connect))
                {
                    if(plc.PLC_Data_recv)
                    {
                        status.state_change_in_progress = plc.PLC_Setting_Bit.StateChangeInProgress;
                        //status.state_request = plc.PLC_Setting_Bit.st;
                        status.unit_mode_change_in_progress = plc.PLC_Setting_Bit.UnitModeChangeInProgress;
                        status.unit_mode_request = plc.PLC_Setting_Bit.UnitModeRequested;
                        status.unit_mode = (UNIT_MODE)plc.PLC_Setting_Value.UnitModeCurent;
                        status.current_state = (CURRENT_STATE)plc.PLC_Setting_Value.StateCurrent;
                        _NozzleCount = plc.PLC_Setting_Value.NozzleCount;
                        plc_first_connect = true;
                    }
                }
                if (plc_connected && (!sbc_first_connect) && (box_client!=null))
                {
                    sbc_first_connect = true;
                    box_client.PublishSBC(base.bay, base.floor, (int)status.unit_mode, status.unit_mode_request, status.unit_mode_change_in_progress, (int)status.current_state, status.state_request, status.state_change_in_progress, true);
                }

                if (sbc_connected)
                {
                    status.old_sbc_check = sbc_connected;
                    old_bay = base.bay;
                    old_floor = base.floor;

                    if (!SBCconnectCheck)
                    {
                        SBCconnectCheck = true;
                        GlobalFunctionClass.PopupSuccess("SBC Connect Success"); //SBC 연결 성공 팝업
                    }
                }

                if (status.old_sbc_check && !sbc_connected)
                {
                    SBCconnectCheck = false;
                    status.old_sbc_check = sbc_connected;
                    AlarmAdd(ALARM_CODE.SBC_COMMUNICATION_LOSS, 0, DateTime.Now);
                    //AlarmAdd(ALARM_CODE.IO_BOARD_CONNET_ERROR, 0, DateTime.Now); //해당알람은 임시제거, 양산시 다시 살리기 250910
                }

                status.key_mode = KeyCheck();

                if (status.key_mode == KEY_MODE.LOCAL)
                {
                    if (ClearOperationQueues())
                    {
                        AlarmAdd(ALARM_CODE.LOCAL_SELECT_KEY, 0, DateTime.Now);
                    }
                    UpdateStatus(status);

                    Thread.Sleep(1000);
                    continue;
                }

                HandleOperationCommands(ref status);

                HandleUnitModeChangeRequests(ref status);

                PerformSiteSpecificProcessing(ref status, ref stress);

                HandleControlCommands(ref status);

                HandleAlarmProcessing(ref status ,ref old_alarm);

                UpdateStatus(status);
                Thread.Sleep(100);
                //Application.DoEvents();
            }
        }
    }
}
