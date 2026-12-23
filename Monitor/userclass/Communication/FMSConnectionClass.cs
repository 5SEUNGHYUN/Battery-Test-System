using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using Nancy.Hosting.Self;
using Newtonsoft.Json;
using RestSharp;
using Monitor.FMS_Modules;
using System.Timers;
using System.Diagnostics;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.QueueClass;
using Newtonsoft.Json.Linq;

namespace Monitor.userclass
{
    /* [REST API for SERVER]
     * 
     * Library Name : Nancy
     * 
     * NuGet 패키지 관리 필수 설치 항목 : 
     * - Nancy
     * - Nancy.Hosting.Self
     * - Newtonsoft.Json
     * 
     * <How to use>
     * 1. NancyHost 객체 선언
     * 2. HostConfiguration 설정 및 NancyHost 객체 생성(IP/Port설정)
     * 3. host.Start()
     * 4. NancyModule 상속 클래스 생성 후 생성자에 Post() 구현 
     */

    /* [REST API for CLIENT]
     * 
     * Library Name : RestSharp
     * 
     * NuGet 패키지 관리 필수 설치 항목 : 
     * - RestSharp
     * - Json.Net
     * - Newtonsoft.Json
     */
    class FMSConnectionClass
    {
#region private field
        private NancyHost nancyHost = null;
        private Timer StatusTimer = new Timer();

        public bool connectState = false;
        private bool oldconnectState = false;
        
        private int pingFailCount = 0;

        private int FMSSendCheckTime = 0;
        private int FMSKeepAliveCheckTime = 0;

        #endregion

        //oldCurrentMode oldStatus oldForkingAvailable
        public FMSConnectionClass()
        {
            if (nancyHost != null)
            {
                nancyHost.Dispose();
                nancyHost = null;
            }
            var hostConfigs = new HostConfiguration
            {
                AllowChunkedEncoding = false,
                UrlReservations = new UrlReservations()
                {
                    CreateAutomatically = true
                }
            };
            try
            {
                Uri uri = new Uri($@"http://localhost:{SettingInfoClass.FMS_SERVER_PORT}");
                nancyHost = new NancyHost(uri, new MyBootstrapper(), hostConfigs);
                nancyHost.Start();
                LogClass.LogAdd(SettingInfoClass.FMS_SERVER_URL + ":" + SettingInfoClass.FMS_SERVER_PORT + " FMS Server Started!", HISTORY_LEVEL.MIDDLE);
                StatusTimer.Interval = 100;
                StatusTimer.Elapsed += StatusTimer_Elapsed;
                StatusTimer.Start();
            }
            catch 
            {
                MessageBoxEx.Show("FMS server port is already in use.");
            }
        }

        private void StatusTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            StatusTimer.Enabled = false;
 
            #region Alive check
            FMSKeepAliveCheckTime++;
            if (FMSKeepAliveCheckTime >= (SettingInfoClass.FMS_Ping_Interval*10))
            {
                FMSKeepAliveCheckTime = 0;
                try
                {
                    var client = new RestClient($@"http://{SettingInfoClass.FMS_CLIENT_URL}:{SettingInfoClass.FMS_CLIENT_PORT}");
                    var request = new RestRequest("/fcs/ping", Method.Get);
                    request.Timeout = SettingInfoClass.MES_Ping_Timeout;
                    var response = client.Execute<ResponseBody>(request);
                    if ((HttpStatusCode)response.StatusCode == HttpStatusCode.OK)
                    {
                        pingFailCount = 0;
                        connectState = true;
                    }
                    else
                    {
                        pingFailCount++;
                        if (pingFailCount >= SettingInfoClass.MES_Ping_Retry_Limit)
                        {
                            pingFailCount = 0;
                            Trace.WriteLine("FMS Ping Check Exceed Check Count");
                            connectState = false;
                            QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, string.Empty);
                        }
                    }
                }
                catch
                {
                    QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, "server connect fail");
                    connectState = false;
                }
            }
            #endregion
            #region Eqp status
            FMSSendCheckTime++;
            if (FMSSendCheckTime >= (SettingInfoClass.FMS_SEND_INTERVAL * 10))
            {
                FMSSendCheckTime = 0;
                try
                {
                    var client = new RestClient($@"http://{SettingInfoClass.FMS_CLIENT_URL}:{SettingInfoClass.FMS_CLIENT_PORT}");
                    var request = new RestRequest("/fcs/eqp_status_all", Method.Post);
                    request.AddHeader("Content-Type", "application/json");

                    EqpStatusAll eqpStatusAll = new EqpStatusAll();
                    eqpStatusAll.actionID = "eqp_status_all";
                    eqpStatusAll.actionFBS = GlobalClass.FBS_FCS; // 1공장 기준 FCS FBS 코드로 일단 사용 24.03.13
                    eqpStatusAll.requestTime = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                    EqpStatus.AlarmInfo alarminfo = new EqpStatus.AlarmInfo
                    {
                        ID = "",
                        value = "",
                        category = "",
                        timeEvent = "",
                        timeReset = "",
                        active = ""
                    };

                    for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                    {
                        EqpStatus eqpStatus = new EqpStatus();

                        eqpStatus.FBS = GlobalClass.Chamber[i].fbs;
                        eqpStatus.mode = GlobalClass.Current_Mode_List_FMS[(int)GlobalClass.Chamber[i].Status.unit_mode];
                        eqpStatus.stateCurrent = GlobalFunctionClass.UpperFirstChar(GlobalClass.Chamber[i].Status.current_state.ToString().ToLower());
                        eqpStatus.trayID = GlobalClass.Chamber[i].tray_id;
                        eqpStatus.status = GlobalClass.Chamber[i].fms_info.Status.ToString();
                        eqpStatus.trayType = GlobalClass.Chamber[i].fms_info.TrayType.ToString();
                        eqpStatus.requestCalibrationTray = "N";
                        eqpStatus.unloadToPort = GlobalClass.Chamber[i].fms_info.UnloadToPort.ToString();
                        eqpStatus.trayLeakRetryCount = GlobalClass.Chamber[i].fms_info.LeakRetryCnt;
                        eqpStatus.accPinCount = GlobalClass.Chamber[i].fms_info.AccPinCount.ToString();
                        eqpStatus.pinCount = GlobalClass.Chamber[i].fms_info.PinCount.ToString();
                        eqpStatus.chamberTemp = GlobalClass.Chamber[i].fms_info.ChamberTemp / 10.0;

                        // fms - id, value, category value type int인데 example에는 string임, 일단 string으로
                        alarminfo.ID = GlobalClass.Chamber[i].fms_info.AlarmInformation.ID.ToString();
                        alarminfo.value = GlobalClass.Chamber[i].fms_info.AlarmInformation.value.ToString();
                        alarminfo.category = GlobalClass.Chamber[i].fms_info.AlarmInformation.category.ToString();
                        alarminfo.timeEvent = GlobalClass.Chamber[i].fms_info.AlarmInformation.timeEvent;
                        alarminfo.timeReset = GlobalClass.Chamber[i].fms_info.AlarmInformation.timeReset;
                        alarminfo.active = GlobalClass.Chamber[i].fms_info.AlarmInformation.active;
                        eqpStatus.alarmInformation = alarminfo;
                        eqpStatusAll.requestData.eqpInformation.Add(eqpStatus);
                        eqpStatus = null;
                    }

                    for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                    {
                        PowerPerBay powerPerBay = new PowerPerBay();
                        powerPerBay.FBS = GlobalClass.Chamber[i].power_meter_fbs;
                        powerPerBay.value = "12.3"; // 추가 필요
                        eqpStatusAll.requestData.powerPerBay.Add(powerPerBay);
                        powerPerBay = null;
                    }

                    string json = JsonConvert.SerializeObject(eqpStatusAll);
                    JObject Sendlogging = JObject.FromObject(eqpStatusAll);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                    var response = client.Execute<ResponseBody>(request);
                    LogClass.FMSLogAdd("/fcs/eqp_status_all", false, Sendlogging.ToString());
                    if ((HttpStatusCode)response.StatusCode == HttpStatusCode.OK)
                    {
                        ResponseBody responseBody = new ResponseBody();
                        responseBody = JsonConvert.DeserializeObject<ResponseBody>(response.Content);
                        JObject logging = JObject.FromObject(responseBody);
                        LogClass.FMSLogAdd("/fcs/eqp_status_all", true, logging.ToString());
                        logging = null;
                        responseBody = null;
                    }
                    else
                    {
                        ResponseBody responseBody = new ResponseBody();
                        responseBody = JsonConvert.DeserializeObject<ResponseBody>(response.Content);
                        JObject logging = JObject.FromObject(responseBody);
                        LogClass.FMSLogAdd("/fcs/eqp_status_all", true, logging.ToString());
                        logging = null;
                        responseBody = null;
                        //LogClass.FMSLogAdd("/fcs/eqp_status_all", true, "Fail Responses - status code: " + response.StatusCode);
                    }
                    request = null;
                    alarminfo = null;
                    eqpStatusAll = null;
                    Sendlogging = null;
                }
                catch
                {
                    QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, "server connect fail");
                }
            }
            #endregion

            if (connectState)
            {
               

                if (QueueClass.FMSRequestQueue.Count > 0)
                {
                    try
                    {
                        var client = new RestClient($@"http://{SettingInfoClass.FMS_CLIENT_URL}:{SettingInfoClass.FMS_CLIENT_PORT}");
                        var fms_req = QueueClass.FMSRequestQueue.Dequeue();
                        switch (fms_req.type)
                        {
                            case FMS_REQUEST_TYPE.Eqp_status:
                                {
                                    var request = new RestRequest("/fcs/eqp_status", Method.Post);
                                    request.AddHeader("Content-Type", "application/json");
                                    EqpStatusSingle eqpStatusSingle = new EqpStatusSingle();
                                    eqpStatusSingle.actionID = "eqp_status";
                                    eqpStatusSingle.actionFBS = GlobalClass.FBS_FCS;  // 24.03.06 FCS FBS는 현재 없음, Chamber FBS로 일단 대신하기 - MES 는 Chamber FBS로 하는 중
                                    eqpStatusSingle.requestTime = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                                    EqpStatus.AlarmInfo alarminfo = new EqpStatus.AlarmInfo
                                    {
                                        ID = "",
                                        value = "",
                                        category = "",
                                        timeEvent = "",
                                        timeReset = "",
                                        active = ""
                                    };

                                    EqpStatus eqpStatus = new EqpStatus();
                                    eqpStatus.FBS = fms_req.chamber.fbs;
                                    eqpStatus.mode = GlobalClass.Current_Mode_List_FMS[(int)fms_req.chamber.Status.unit_mode];
                                    eqpStatus.stateCurrent = GlobalFunctionClass.UpperFirstChar(fms_req.chamber.Status.current_state.ToString().ToLower());
                                    eqpStatus.trayID = fms_req.chamber.tray_id;
                                    eqpStatus.status = fms_req.chamber.fms_info.Status.ToString();
                                    eqpStatus.trayType = fms_req.chamber.fms_info.TrayType.ToString();
                                    eqpStatus.requestCalibrationTray = "N";

                                    eqpStatus.unloadToPort = fms_req.chamber.fms_info.UnloadToPort.ToString();
                                    eqpStatus.trayLeakRetryCount = fms_req.chamber.fms_info.LeakRetryCnt;
                                    eqpStatus.accPinCount = fms_req.chamber.fms_info.AccPinCount.ToString();
                                    eqpStatus.pinCount = fms_req.chamber.fms_info.PinCount.ToString();
                                    eqpStatus.chamberTemp = fms_req.chamber.fms_info.ChamberTemp / 10.0;


                                    alarminfo.ID = fms_req.chamber.fms_info.AlarmInformation.ID.ToString();
                                    alarminfo.value = fms_req.chamber.fms_info.AlarmInformation.value.ToString();
                                    alarminfo.category = fms_req.chamber.fms_info.AlarmInformation.category.ToString();
                                    alarminfo.timeEvent = fms_req.chamber.fms_info.AlarmInformation.timeEvent;
                                    alarminfo.timeReset = fms_req.chamber.fms_info.AlarmInformation.timeReset;
                                    alarminfo.active = fms_req.chamber.fms_info.AlarmInformation.active;
                                    eqpStatus.alarmInformation = alarminfo;
                                    eqpStatusSingle.requestData.eqpInformation.Add(eqpStatus);
                                    eqpStatus = null;



                                    string json = JsonConvert.SerializeObject(eqpStatusSingle);
                                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                                    var response = client.Execute<ResponseBody>(request);
                                    JObject Sendlogging = JObject.FromObject(eqpStatusSingle);
                                    LogClass.FMSLogAdd("/fcs/eqp_status", false, Sendlogging.ToString());
                                    Sendlogging = null;


                                    if ((HttpStatusCode)response.StatusCode == HttpStatusCode.OK)
                                    {
                                        ResponseBody responseBody = new ResponseBody();
                                        responseBody = JsonConvert.DeserializeObject<ResponseBody>(response.Content);
                                        JObject logging = JObject.FromObject(responseBody);
                                        LogClass.FMSLogAdd("/fcs/eqp_status", true, logging.ToString());
                                        logging = null;
                                        responseBody = null;
                                    }
                                    else
                                    {
                                        ResponseBody responseBody = new ResponseBody();
                                        responseBody = JsonConvert.DeserializeObject<ResponseBody>(response.Content);
                                        JObject logging = JObject.FromObject(responseBody);
                                        LogClass.FMSLogAdd("/fcs/eqp_status", true, logging.ToString());
                                        logging = null;
                                        responseBody = null;
                                        QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, "Fail response - status code: " + response.StatusCode);
                                    }
                                    request = null;
                                    eqpStatusSingle = null;
                                    alarminfo = null;
                                    eqpStatus = null;
                                }
                                break;
                            case FMS_REQUEST_TYPE.Jig_rack_status: // 안쓸듯?
                                {
                                    var request = new RestRequest("/fcs/jig_rack_status", Method.Post);
                                    request.AddHeader("Content-Type", "application/json");

                                    JigStatusSingle jigStatusSingle = new JigStatusSingle();
                                    jigStatusSingle.actionID = "jig_rack_status";
                                    jigStatusSingle.actionFBS = GlobalClass.FBS_FCS;
                                    jigStatusSingle.requestTime = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                                    int jigCount = 5; // -> 추 후 Jig Count 변수 필요
                                    List<JigStatus> jigStatus = new List<JigStatus>();
                                    for (int i = 0; i < jigCount; i++)
                                    {
                                        jigStatus.Add(new JigStatus
                                        {
                                            rackFBS = "RACK_FBS",
                                            jigID = $"JIG-{(i + 1)}",
                                            jigExist = "Y"
                                        });
                                    }

                                    jigStatusSingle.requestData = new JigStatusSingle.RequestData
                                    {
                                        jigInformation = jigStatus
                                    };

                                    string json = JsonConvert.SerializeObject(jigStatusSingle);
                                    request.AddParameter("application/json", json, ParameterType.RequestBody);

                                    var response = client.Execute<ResponseBody>(request);
                                    if ((HttpStatusCode)response.StatusCode == HttpStatusCode.OK)
                                    {
                                        ResponseBody responseBody = new ResponseBody();
                                        responseBody = JsonConvert.DeserializeObject<ResponseBody>(response.Content);

                                        LogClass.LogAdd($"FMS RECEIVE DATA - actionID:{responseBody.actionID}," +
                                            $"responseTime:{responseBody.responseTime}," +
                                            $"responseCode:{responseBody.responseCode}," +
                                            $"responseMessage:{responseBody.responseMessage}", HISTORY_LEVEL.MIDDLE);
                                        responseBody = null;
                                    }
                                    else
                                    {
                                        LogClass.LogAdd($"Jig rack status response error - status code::{response.StatusCode}", HISTORY_LEVEL.HIGH);
                                        QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, "Jig rack status response error - status code:" + response.StatusCode);
                                    }
                                    request = null;
                                    jigStatusSingle = null;
                                    jigStatus = null;
                                }
                                break;
                            case FMS_REQUEST_TYPE.Ping:
                                {
                                    var request = new RestRequest("/ping", Method.Get);
                                    request.AddHeader("Content-Type", "application/json");
                                }
                                break;
                            case FMS_REQUEST_TYPE.Manual_command:
                                {
                                    var request = new RestRequest("/fcs/manual_command", Method.Post);
                                    request.AddHeader("Content-Type", "application/json");
                                    ManualCommandSingle manualCmdSingle = new ManualCommandSingle();
                                    manualCmdSingle.actionID = "manual_command";
                                    manualCmdSingle.actionFBS = GlobalClass.FBS_FCS;  // 24.03.06 FCS FBS는 현재 없음, Chamber FBS로 일단 대신하기 - MES 는 Chamber FBS로 하는 중
                                    manualCmdSingle.requestTime = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                                    manualCmdSingle.requestData = new ManualCommandSingle.RequestData();
                                    manualCmdSingle.requestData.manualCommand = new ManualCommand();
                                    manualCmdSingle.requestData.manualCommand.fromFBS = fms_req.chamber.fms_info.ManualCmdFrom;
                                    manualCmdSingle.requestData.manualCommand.toFBS = fms_req.chamber.fms_info.ManualCmdTo;

                                    string json = JsonConvert.SerializeObject(manualCmdSingle);
                                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                                    var response = client.Execute<ResponseBody>(request);
                                    JObject Sendlogging = JObject.FromObject(manualCmdSingle);
                                    LogClass.FMSLogAdd("/fcs/manual_command", false, Sendlogging.ToString());
                                    Sendlogging = null;

                                    if ((HttpStatusCode)response.StatusCode == HttpStatusCode.OK)
                                    {
                                        ResponseBody responseBody = new ResponseBody();
                                        responseBody = JsonConvert.DeserializeObject<ResponseBody>(response.Content);
                                        JObject logging = JObject.FromObject(responseBody);
                                        LogClass.FMSLogAdd("/fcs/manual_command", true, logging.ToString());
                                        logging = null;
                                        responseBody = null;
                                    }
                                    else
                                    {
                                        ResponseBody responseBody = new ResponseBody();
                                        responseBody = JsonConvert.DeserializeObject<ResponseBody>(response.Content);
                                        JObject logging = JObject.FromObject(responseBody);
                                        LogClass.FMSLogAdd("/fcs/manual_command", true, logging.ToString());
                                        logging = null;
                                        responseBody = null;
                                        //LogClass.FMSLogAdd("/fcs/manual_command", true, "Fail Responses - status code: " + response.StatusCode);
                                    }
                                    request = null;
                                    manualCmdSingle = null;
                                }
                                break;
                        }
                    }
                    catch
                    {
                        QueueClass.FMSRequestQueue.Clear();
                        QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, "server connect fail");
                    }
                }
            }
            if (connectState != oldconnectState)
            {
                if (!connectState) GlobalClass.PCSAlarmsAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, DateTime.Now);
                else GlobalClass.PCSAlarmsRemove(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, DateTime.Now);
                oldconnectState = connectState;
            }
            StatusTimer.Enabled = true;
        }


        public void Dispose()
        {
            try
            {
                StatusTimer.Enabled = false;
                if (nancyHost != null)
                {
                    nancyHost.Dispose();
                    nancyHost = null;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("FMS Dispose Exception : " + ex.ToString());
            }
        }
    }
}
