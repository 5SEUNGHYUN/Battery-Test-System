using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using Nancy.Extensions;
using Newtonsoft.Json;
using Monitor.FMS_Modules;
using Monitor.userclass;
using System.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Monitor.FMS_Modules
{
    public class FmsModule : NancyModule
    {
        public FmsModule()
        {
            // 23.09.20 기준
            // receive : jig_status_request 추가
            // send : jig_rack_status 추가
            // 추 후 데이터 받아올곳 생기면 eqpStatus, jigStatus 등 실 데이터 넣는 작업 필요

            // 24.03.08 Ping 추가
            Get("/ping", args => "Pong");

            Post("/eqp_status_request", args =>
            {
                // Request Data
                //byte[] data = new byte[Request.Body.Length];
                //Request.Body.Read(data, 0, (int)Request.Body.Length);
                ////Request.Headers.Values;
                ////string requestBody = Encoding.Default.GetString(data);
                //string requestBody = Encoding.UTF8.GetString(data);
                // 아래 방법처럼 하면 됨, 
                string requestBody = Context.Request.Body.AsString().Replace(Environment.NewLine, "");
                //LogClass.LogAdd("FMS RECEIVE DATA : " + requestBody);

                EqpStatus.AlarmInfo alarminfo = new EqpStatus.AlarmInfo
                {
                    ID = "",
                    value = "",
                    category = "",
                    timeEvent = "",
                    timeReset = "",
                    active = ""
                };
                List<EqpStatus> eqpStatus = new List<EqpStatus>();
                
                EqpStatusRequest eqpStatusRequest = new EqpStatusRequest();
                eqpStatusRequest = JsonConvert.DeserializeObject<EqpStatusRequest>(requestBody);

                bool[] sendCheck = new bool[SettingInfoClass.BoxCount];
                Array.Clear(sendCheck, 0, sendCheck.Length);
#if true
                for (int i = 0; i < eqpStatusRequest.requestData.requestFBS.Count; i++)
                {
                    // 아래와 같이 받아와서 쓸 수 있음
                    //trayInfomationRequest.REQUEST_DATA.TRAY_INFO[i].FBS
                    //trayInfomationRequest.REQUEST_DATA.TRAY_INFO[i].TRAY_ID
                    // 23.09.20 기준 TestProgram Formation.Rest.Test_20230323_v1 에서는 TrayId로 오긴함(문서는 TRAY_ID로 되어있음)
                    string fbs = eqpStatusRequest.requestData.requestFBS[i].fbs;

                    for (int j = 0; j < SettingInfoClass.BoxCount; j++)
                    {
                        if (GlobalClass.Chamber[j].fbs.CompareTo(fbs) == 0)
                        {
                            sendCheck[j] = true;

                            alarminfo.ID = GlobalClass.Chamber[j].fms_info.AlarmInformation.ID.ToString();
                            alarminfo.value = GlobalClass.Chamber[j].fms_info.AlarmInformation.value.ToString();
                            alarminfo.category = GlobalClass.Chamber[j].fms_info.AlarmInformation.category.ToString();
                            alarminfo.timeEvent = GlobalClass.Chamber[j].fms_info.AlarmInformation.timeEvent;
                            alarminfo.timeReset = GlobalClass.Chamber[j].fms_info.AlarmInformation.timeReset;
                            alarminfo.active = GlobalClass.Chamber[j].fms_info.AlarmInformation.active;

                            eqpStatus.Add(new EqpStatus
                            {
                                FBS = GlobalClass.Chamber[j].fbs,
                                mode = GlobalClass.Current_Mode_List_FMS[(int)GlobalClass.Chamber[j].Status.unit_mode],
                                stateCurrent = GlobalFunctionClass.UpperFirstChar(GlobalClass.Chamber[j].Status.current_state.ToString().ToLower()),
                                trayID = GlobalClass.Chamber[j].tray_id,
                                status = GlobalClass.Chamber[j].fms_info.Status.ToString(),

                                trayType = GlobalClass.Chamber[j].fms_info.TrayType.ToString(),
                                requestCalibrationTray = "N",
                                unloadToPort = GlobalClass.Chamber[j].fms_info.UnloadToPort.ToString(),
                                trayLeakRetryCount = GlobalClass.Chamber[j].fms_info.LeakRetryCnt,
                                accPinCount = GlobalClass.Chamber[j].fms_info.AccPinCount.ToString(),
                                pinCount = GlobalClass.Chamber[j].fms_info.PinCount.ToString(),
                                chamberTemp = GlobalClass.Chamber[j].fms_info.ChamberTemp / 10.0,


                                // 23.10.25 문서(011.02 (REST) MCS-FCS_20231025_V1_Camel.pdf)엔 alarmInfo로 되어있긴함, request쪽은 alarmInformation으로 되어있음
                                alarmInformation = alarminfo
                            });
                            break;
                        }
                    }
                    Trace.WriteLine($"FBS{i + 1}:{eqpStatusRequest.requestData.requestFBS[i].fbs}");
                }
                JObject Sendlogging = JObject.FromObject(eqpStatusRequest);
                LogClass.FMSLogAdd("/eqp_status_request", true, Sendlogging.ToString());
                Sendlogging = null;
                eqpStatusRequest = null;
#endif

                EqpStatusResponse responseBody = new EqpStatusResponse
                {
                    actionID = "eqp_status_request",
                    responseTime = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fffZ"),
                    responseCode = "200",
                    responseMessage = "OK",

                    responseData = new EqpStatusResponse.ResponseData
                    {
                        eqpInformation = eqpStatus
                    }
                };
                JObject logging = JObject.FromObject(responseBody);
                LogClass.FMSLogAdd("/eqp_status_request", false, logging.ToString());
                logging = null;
                eqpStatusRequest = null;
                sendCheck = null;
                // 24.09.09 응답 방식 변경, Test완료 - yth
                //Response.Context.Response.StatusCode = HttpStatusCode.OK;
                //return Response.AsJson(responseBody);
                return Negotiate.WithStatusCode(HttpStatusCode.OK).WithModel(responseBody);
            });

            Post("/set_tray_information", args =>
            {
                // Request Data
                //byte[] data = new byte[Request.Body.Length];
                //Request.Body.Read(data, 0, (int)Request.Body.Length);
                //string requestBody = Encoding.Default.GetString(data);
                string requestBody = Context.Request.Body.AsString().Replace(Environment.NewLine, "");

                //LogClass.LogAdd("FMS RECEIVE DATA : " + requestBody);

                TrayInformatioin trayInformationRequest = new TrayInformatioin();
                trayInformationRequest = JsonConvert.DeserializeObject<TrayInformatioin>(requestBody);
                //{"actionID":"SET_TRAY_INFORMATION","actionFBS":"F2.D2.MC.01","requestTime":"2024-03-14T02:27:24.931Z","requestData":{"trayInfo":[{"fbs":"F1.F2.PX.PPD20114","trayID":"nvlt.co/TEST-Formation-1"}]}}
         
                // example엔 count가 1이 었음 대괄호가 있는걸 봐선 여러개 있을 가능성 있음
                for (int i = 0; i < trayInformationRequest.requestData.trayInfo.Count; i++)
                {
                    // 아래와 같이 받아와서 쓸 수 있음
                    //trayInfomationRequest.REQUEST_DATA.TRAY_INFO[i].FBS
                    //trayInfomationRequest.REQUEST_DATA.TRAY_INFO[i].TRAY_ID
                    // 23.09.20 기준 TestProgram Formation.Rest.Test_20230323_v1 에서는 TrayId로 오긴함(문서는 TRAY_ID로 되어있음)
                    string fbs = trayInformationRequest.requestData.trayInfo[i].FBS;

                    for (int j = 0; j < SettingInfoClass.BoxCount; j++)
                    {
                        if (GlobalClass.Chamber[j].fbs.CompareTo(fbs) == 0)
                        {
                            GlobalClass.Chamber[j].fms_info.BufferTrayID = trayInformationRequest.requestData.trayInfo[i].trayID;

                            // 24.09.25 TrayInformation 이후에는 다른 리퀘스트 불가 인터락 추가 요청, 해제는 Tray 왔을 때 or Straving Timeout으로 Suspend로 변경된 경우 - Nova soft
                            GlobalClass.Chamber[j].fms_info.InfeedProcess = true;
                            GlobalClass.Chamber[j].fms_info.LeakMaxRetryCnt = trayInformationRequest.requestData.trayInfo[i].trayLeakMaxRetryCount;
                            GlobalClass.Chamber[j].fms_info.LeakRetryCnt = trayInformationRequest.requestData.trayInfo[i].trayLeakCount;

                            //LogClass.LogAdd($"Stage{GlobalClass.chamber[j].StageNum.ToString("D3")}(FBS:{fbs})(TrayID:{trayInformationRequest.requestData.trayInfo[i].trayID})");
                            break;
                        }
                        //else LogClass.LogAdd($"Chamber FBS code not found(FBS:{fbs})");
                    }
                    Trace.WriteLine($"FBS{i + 1}:{trayInformationRequest.requestData.trayInfo[i].FBS},TRAYID{i + 1}:{trayInformationRequest.requestData.trayInfo[i].trayID}");
                }
                JObject Sendlogging = JObject.FromObject(trayInformationRequest);
                LogClass.FMSLogAdd("/set_tray_information", true, Sendlogging.ToString());
                Sendlogging = null;
                trayInformationRequest = null;

                // Response Data
                ResponseBody responseBody = new ResponseBody
                {
                    actionID = "set_tray_information",
                    responseTime = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fffZ"),
                    responseCode = "200",
                    responseMessage = "OK"
                };
                JObject logging = JObject.FromObject(responseBody);
                LogClass.FMSLogAdd("/set_tray_information", false, logging.ToString());
                logging = null;
                // 24.09.09 응답 방식 변경, Test완료 - yth
                //Response.Context.Response.StatusCode = HttpStatusCode.OK;
                //return Response.AsJson(responseBody);
                return Negotiate.WithStatusCode(HttpStatusCode.OK).WithModel(responseBody);
            });

            // 23.09.20 FMS 추가 Jig status request
            Post("/jig_status_request", args =>
            {
                // Request Data
                //byte[] data = new byte[Request.Body.Length];
                //Request.Body.Read(data, 0, (int)Request.Body.Length);
                //string requestBody = Encoding.Default.GetString(data);

                string requestBody = Context.Request.Body.AsString().Replace(Environment.NewLine, "");

                LogClass.LogAdd("FMS RECEIVE DATA : " + requestBody, EnumClass.HISTORY_LEVEL.MIDDLE);

                RequestBody JigInformationrequest = new RequestBody();
                JigInformationrequest = JsonConvert.DeserializeObject<RequestBody>(requestBody);

                System.Diagnostics.Trace.WriteLine($"ACTION_ID:{JigInformationrequest.ACTION_ID}, ACTION_FBS:{JigInformationrequest.ACTION_FBS}, REQUEST_TIME:{JigInformationrequest.REQUEST_TIME}");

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

                // Response Data
                JigStatusResponse responseBody = new JigStatusResponse
                {
                    actionID = "jig_status_request",
                    responseTime = DateTime.UtcNow.ToString("yyyy-MM-ddThh:mm:ss.fff"),
                    responseCode = "200",
                    responseMessage = "OK",
                    
                    responseData = new JigStatusResponse.ResponseData
                    {
                        jigInformation = jigStatus
                    }
                };
                // 24.09.09 응답 방식 변경, Test완료 - yth
                //Response.Context.Response.StatusCode = HttpStatusCode.OK;
                //return Response.AsJson(responseBody);
                return Negotiate.WithStatusCode(HttpStatusCode.OK).WithModel(responseBody);
            });
        }
    }
}
