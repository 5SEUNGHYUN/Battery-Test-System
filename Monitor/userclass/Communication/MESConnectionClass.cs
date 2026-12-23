using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using Nancy.Hosting.Self;
using Newtonsoft.Json;
using RestSharp;
using Monitor.MES_Modules;
using System.Diagnostics;
using System.Timers;
using static Monitor.userclass.EnumClass;
using Newtonsoft.Json.Linq;
using Monitor.userclass.Chamber;

namespace Monitor.userclass
{
    // 여러대 문제 생겼을때 여러대에 대한 데이터로 나눠서 관리가 필요 - 현재 traceability 빼곤(trace는 정보가 박스별로 전달되므로, fbs제외) 다 공통으로 들어감
    class MESConnectionClass
    {
        private NancyHost nancyHost = null;
        //private RestClient client = null;
        private Timer StatusTimer = new Timer();
        public bool connectState = false;
        private bool oldconnectState = false;
        public bool keepAliveCheck = false;


        private string traceabilityApi = string.Empty;
        private string holderApi = string.Empty;
        private string recipeApi = string.Empty;
        private string infedApi = string.Empty;
        private string outfedApi = string.Empty;
        private int KeepAliveHealthTime = 0;
        private int KeepAlivePingTime = 0;
        private int healthFailCount = 0;
        private int pingFailCount = 0;

        public MESConnectionClass()
        {
            traceabilityApi = "api/" + SettingInfoClass.MES_API_VERSION + "/traceability-information/pris-cell-precharged-v2";
            holderApi = "api/" + SettingInfoClass.MES_API_VERSION + "/product-information/holder-authorization";
            recipeApi = "api/" + SettingInfoClass.MES_API_VERSION + "/product-information/recipe-information";
            infedApi = "api/" + SettingInfoClass.MES_API_VERSION + "/traceability-information/movement-product-infed";
            outfedApi = "api/" + SettingInfoClass.MES_API_VERSION + "/traceability-information/pris-cell-precharged-v2";


            // host는 최초한번만 connect, reconnect 시도 시 연결 안 됨
            if (nancyHost != null)
            {
                nancyHost.Stop();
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
                Uri uri = new Uri($@"http://localhost:{SettingInfoClass.MES_SERVER_PORT}");
            //Uri uri = new Uri($@"http://localhost:{SettingInfoClass.MES_SERVER_PORT}/api/" + SettingInfoClass.MES_API_VERSION + "/"); // 24.03.13 api version 까지 붙여야함, 환경설정 추가 필요
            //Uri uri = new Uri("http://" + SettingInfoClass.MES_CLIENT_URL + ":" + SettingInfoClass.MES_SERVER_PORT);
            
                //var builder = new UriBuilder("https://58584f53-e5e0-4743-b693-91576fe2a0a2.mock.pstmn.io");
                //var builder = new UriBuilder(SettingInfoClass.MES_CLIENT_URL + ":" + SettingInfoClass.MES_SERVER_PORT);
                nancyHost = new NancyHost(uri, new MyBootstrapper(), hostConfigs);
                nancyHost.Start();
                LogClass.LogAdd(SettingInfoClass.MES_SERVER_URL + ":" + SettingInfoClass.MES_SERVER_PORT + " MES Server Started!", HISTORY_LEVEL.HIGH);
                //ClientStart();
                StatusTimer.Interval = 100;
                StatusTimer.Elapsed += StatusTimer_Elapsed;
                StatusTimer.Start();
            }
            catch
            {
                MessageBoxEx.Show("MES server port is already in use.");
            }
        }

        public struct ResponseBody
        {
            public bool ret;
        };

        private void TraceAbilityTestData(ChamberProcessClass chamber,ref TraceabilityRequest tdata)
        {
            TraceabilityRequest.Operation[] opdata = new TraceabilityRequest.Operation[GlobalClass.MAX_CHANNEL];
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                tdata.data[i].target = new TraceabilityRequest.Target();
                tdata.data[i].target.label = "nvlt.co/label/12345";
                tdata.data[i].actorFBS = chamber.fbs;
                tdata.data[i].error = ""; // Noerror -> No, ID/value - 0(null) -> 에러 없는 경우 -> No(x) null로 처리
                tdata.data[i].errorID = 0;
                tdata.data[i].errorValue = 0;
                tdata.data[i].judgement = "OK";
                tdata.data[i].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                tdata.data[i].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                tdata.data[i].recipe = "Recipe1";
                tdata.data[i].sampleTag = false;
                tdata.data[i].measurements = new TraceabilityRequest.Measurement();
                tdata.data[i].measurements.trayCode = "nvlt.co/e/trayCode";
                tdata.data[i].measurements.channel = chamber.channel_fbs[i]; // 1st channel?
                tdata.data[i].measurements.minChamberTemperature = 1.23f;
                tdata.data[i].measurements.maxChamberTemperature = 1.23f;
                tdata.data[i].measurements.averageChamberTemperature = 1.23f;
            }
            opdata[0] = new TraceabilityRequest.Operation();
            opdata[0].operationTypeID = "OP002"; // OP1:Rest, OP2:cc, OP3:cccv,OP4:dc,OP5:dcdv,OP6:dv,OP7:cv,OP8:ocv
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements = new TraceabilityRequest.OPMeasurement();
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations = new TraceabilityRequest.Operations();
            tdata.data[0].operations.cc = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.cc.Add(opdata[0]);

            opdata[0].operationTypeID = "OP003";
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations.cccv = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.cccv.Add(opdata[0]);


            opdata[0].operationTypeID = "OP007";
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations.cv = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.cv.Add(opdata[0]);


            opdata[0].operationTypeID = "OP004";
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations.dc = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.dc.Add(opdata[0]);

            opdata[0].operationTypeID = "OP005";
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations.dcdv = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.dcdv.Add(opdata[0]);

            opdata[0].operationTypeID = "OP006";
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations.dv = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.dv.Add(opdata[0]);

            opdata[0].operationTypeID = "OP001";
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations.rest = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.rest.Add(opdata[0]);

            opdata[0].operationTypeID = "OP008";
            opdata[0].operationID = "NO";
            opdata[0].sequenceNumber = 1;
            opdata[0].startTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].endTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            opdata[0].judgement = "OK";
            opdata[0].measurements.totalEnergy = 1.23f;
            opdata[0].measurements.totalCapacity = 1.23f;
            opdata[0].measurements.startVoltage = 1.23f;
            opdata[0].measurements.startPowerModuleVoltage = 1.23f;
            opdata[0].measurements.startCellTemperature = 1.23f;
            opdata[0].measurements.minCurrent = 1.23f;
            opdata[0].measurements.minContactRes = 1.23f;
            opdata[0].measurements.minCellTemperature = 1.23f;
            opdata[0].measurements.maxCurrent = 1.23f;
            opdata[0].measurements.maxContactRes = 1.23f;
            opdata[0].measurements.maxCellTemperature = 1.23f;
            opdata[0].measurements.endVoltage = 1.23f;
            opdata[0].measurements.endValue = 1;
            opdata[0].measurements.endPowerModuleVoltage = 1.23f;
            opdata[0].measurements.endEnergy = 1.23f;
            opdata[0].measurements.endCellTemperature = 1.23f;
            opdata[0].measurements.endCapacity = 1.23f;
            opdata[0].measurements.endCondition = "endCondition";
            opdata[0].measurements.averageVoltage = 1.23f;
            opdata[0].measurements.averagePowerModuleVoltage = 1.23f;
            opdata[0].measurements.averageCurrent = 1.23f;
            opdata[0].measurements.averageContactRes = 1.23f;
            opdata[0].measurements.averageCellTemperature = 1.23f;
            opdata[0].measurements.startChamberVacuum = 1;
            opdata[0].measurements.minChamberVacuum = 1;
            opdata[0].measurements.averageChamberVacuum = 1;
            opdata[0].measurements.maxChamberVacuum = 1;
            opdata[0].measurements.endChamberVacuum = 1;
            tdata.data[0].operations.ocv = new List<TraceabilityRequest.Operation>();
            tdata.data[0].operations.ocv.Add(opdata[0]);
        }

        private void StatusTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            StatusTimer.Enabled = false;
     
            KeepAliveHealthTime++;
            KeepAlivePingTime++;
            if (KeepAliveHealthTime >= (SettingInfoClass.MES_Health_Interval * 10))
            {
                KeepAliveHealthTime = 0;
                try
                {
                    var client = new RestClient($@"http://{SettingInfoClass.MES_CLIENT_URL}:{SettingInfoClass.MES_CLIENT_PORT}");

                    // 단일버튼으로 테스트 해보기
                    var healthRequest = new RestRequest("api/v1/health", Method.Post);

                    healthRequest.AddHeader("X-Northvolt-Request-Attempt", "1");
                    healthRequest.AddHeader("X-Northvolt-Request-Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                    healthRequest.AddHeader("X-Northvolt-Request-Uuid", Guid.NewGuid().ToString());
                    healthRequest.AddHeader("X-Northvolt-Sender-Fbs", SettingInfoClass.MES_Sender_FBS);
                    healthRequest.AddHeader("X-Northvolt-Sender-Hwaddr", SettingInfoClass.MACAddress);
                    healthRequest.Timeout = SettingInfoClass.MES_Health_Timeout;

                    HealthRequest healthReq = new HealthRequest();
                    healthReq.data = new HealthRequest.Data();
                    healthReq.data.time = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                    healthReq.data.osVersion = "windows";
                    healthReq.data.iniSize = 32;
                    healthReq.data.cpuCount = Environment.ProcessorCount;
                    healthReq.data.cpuLoad1Min = 1;
                    healthReq.data.cpuLoad5Min = 1;
                    healthReq.data.cpuLoad15Min = 1;
                    healthReq.data.memAvail = 1;
                    healthReq.data.memFree = 1;
                    healthReq.data.memSwap = 0;
                    string json = JsonConvert.SerializeObject(healthReq);
                    healthReq = null;
                    healthRequest.AddParameter("application/json", json, ParameterType.RequestBody);
                    var response = client.Execute<ResponseBody>(healthRequest);
                    if ((HttpStatusCode)response.StatusCode == HttpStatusCode.NoContent)
                    {
                        healthFailCount = 0;
                        connectState = true;
                    }
                    else
                    {
                        healthFailCount++;
                        if (healthFailCount >= SettingInfoClass.MES_Ping_Retry_Limit)
                        {
                            healthFailCount = 0;
                            Trace.WriteLine("MES health check exceed check Count");
                            connectState = false;
                            QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_MES_COMMUNICATE_NG, "MES health check exceed check Count");
                        }
                    }
                    client.Dispose();
                }
                catch 
                { 
                    QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_MES_COMMUNICATE_NG, "server connect fail");
                    connectState = false;
                }
            }
            if (KeepAlivePingTime >= (SettingInfoClass.MES_Ping_Interval * 10))
            {
                KeepAlivePingTime = 0;
                try
                {
                    var client = new RestClient($@"http://{SettingInfoClass.MES_CLIENT_URL}:{SettingInfoClass.MES_CLIENT_PORT}");

                    var request = new RestRequest("api/v1/ping", Method.Get);
                    request.AddHeader("X-Northvolt-Request-Attempt", "1");
                    request.AddHeader("X-Northvolt-Request-Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                    request.AddHeader("X-Northvolt-Request-Uuid", Guid.NewGuid().ToString());
                    request.AddHeader("X-Northvolt-Sender-Fbs", SettingInfoClass.MES_Sender_FBS); // fcs fbs?, chamber fbs? - chamber index? - VFAT : chamber FBS로 넣으라는데 어떤 챔버로? - 일단 첫번째 챔버로..
                    request.AddHeader("X-Northvolt-Sender-Hwaddr", SettingInfoClass.MACAddress);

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
                        if (healthFailCount >= SettingInfoClass.MES_Ping_Retry_Limit)
                        {
                            pingFailCount = 0;
                            Trace.WriteLine("MES ping check exceed check count");
                            connectState = false;
                            QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_MES_COMMUNICATE_NG, "MES ping check exceed check count");
                        }
                    }
                    client.Dispose();
                }
                catch 
                {
                    QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_MES_COMMUNICATE_NG, "server connect fail");
                    connectState = false;
                }
            }
           
            if (QueueClass.MESRequestQueue.Count > 0)
            {
                try
                {
                    var client = new RestClient($@"http://{SettingInfoClass.MES_CLIENT_URL}:{SettingInfoClass.MES_CLIENT_PORT}");
                    var mes_req = QueueClass.MESRequestQueue.Dequeue();
                    switch (mes_req.type)
                    {
                        case MES_REQUEST_TYPE.HOLDER_AUTHORIZATION:
                            {
                                // 23.10.12 MES Test 완료 - holder인증, rcp info
                                if (!mes_req.chamber.Status.mes_uuid_not_refresh) 
                                    mes_req.chamber.mes_info.Holder_UUID = Guid.NewGuid().ToString();
                                var request = new RestRequest(holderApi, Method.Post);
                                request.AddHeader("X-Northvolt-Request-Attempt", (++mes_req.chamber.mes_info.Holder_Attemp).ToString());
                                request.AddHeader("X-Northvolt-Request-Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                                request.AddHeader("X-Northvolt-Request-Uuid", mes_req.chamber.mes_info.Holder_UUID);
                                request.AddHeader("X-Northvolt-Sender-Fbs", mes_req.chamber.fbs);
                                request.AddHeader("X-Northvolt-Sender-Hwaddr", SettingInfoClass.MACAddress);
                                request.Timeout = SettingInfoClass.MES_Holder_Timeout;

                                //HolderAuthorizationResponse holderReq = new HolderAuthorizationResponse();
                                HolderAuthorizationRequest holderReq = new HolderAuthorizationRequest();
                                RequestBody temp = new RequestBody();
                                temp.label = mes_req.chamber.tray_id;
                                temp.nvid = "";

                                holderReq.targets = new List<RequestBody>();
                                holderReq.targets.Add(temp);

                                string json = JsonConvert.SerializeObject(holderReq);
                                request.AddParameter("application/json", json, ParameterType.RequestBody);
                                var response = client.Execute<HolderAuthorizationResponse>(request);
                                JObject Sendlogging = JObject.FromObject(holderReq);
                                LogClass.MESLogAdd(holderApi, false, Sendlogging.ToString());
                                mes_req.chamber.MESResponseQueue.Enqueue(response);
                                holderReq = null;
                                Sendlogging = null;
                            }
                            break;
                        case MES_REQUEST_TYPE.RECIPE_INFORMATION:
                            {
                                if (!mes_req.chamber.Status.mes_uuid_not_refresh)
                                    mes_req.chamber.mes_info.Recipe_UUID = Guid.NewGuid().ToString();
                                var request = new RestRequest(recipeApi, Method.Post);
                                request.AddHeader("X-Northvolt-Request-Attempt", (++mes_req.chamber.mes_info.Recipe_Attemp).ToString());
                                request.AddHeader("X-Northvolt-Request-Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                                request.AddHeader("X-Northvolt-Request-Uuid", mes_req.chamber.mes_info.Recipe_UUID);
                                request.AddHeader("X-Northvolt-Sender-Fbs", mes_req.chamber.fbs);
                                request.AddHeader("X-Northvolt-Sender-Hwaddr", SettingInfoClass.MACAddress);
                                request.Timeout = SettingInfoClass.MES_Recipe_Timeout;

                                RecipeInformationRequest rcpReq = new RecipeInformationRequest();
                                rcpReq.targets = new List<RequestBody>();
                                RequestBody rcpbody = new RequestBody();
                                rcpbody.label = mes_req.chamber.tray_id;  // abcdefg가 tray id 넣는 부분임
                                rcpReq.targets.Add(rcpbody);

                                string json = JsonConvert.SerializeObject(rcpReq);
                                request.AddParameter("application/json", json, ParameterType.RequestBody);
                                var response = client.Execute<RecipeInformationResponse>(request);
                                JObject Sendlogging = JObject.FromObject(rcpReq);
                                LogClass.MESLogAdd(recipeApi, false, Sendlogging.ToString());
                                Sendlogging = null;
                                rcpReq = null;
                                mes_req.chamber.MESResponseQueue.Enqueue(response);
                            }
                            break;
                        case MES_REQUEST_TYPE.TRACEABILITY:
                            {
                                if (!mes_req.chamber.Status.mes_uuid_not_refresh)
                                    mes_req.chamber.mes_info.Traceability_UUID = Guid.NewGuid().ToString();
                                var request = new RestRequest(traceabilityApi, Method.Post);
                                request.AddHeader("X-Northvolt-Request-Attempt", (++mes_req.chamber.mes_info.Traceability_Attemp).ToString());
                                request.AddHeader("X-Northvolt-Request-Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                                request.AddHeader("X-Northvolt-Request-UUID", mes_req.chamber.mes_info.Traceability_UUID);
                                //request.AddHeader("X-Northvolt-Sender-Fbs", mes_req.chamber.fbs);
                                request.AddHeader("X-Northvolt-Sender-Fbs", "F1.F3.PX.PPD16116");
                                request.AddHeader("X-Northvolt-Sender-Hwaddr", SettingInfoClass.MACAddress);

                                request.Timeout = SettingInfoClass.MES_Trace_Timeout;
                                //TraceabilityRequest tdata;
                                
                                TraceabilityRequest tdata = mes_req.chamber.TraceabilityData;
                                string json = JsonConvert.SerializeObject(tdata);
                                request.AddParameter("application/json", json, ParameterType.RequestBody);

                                JObject Sendlogging = JObject.FromObject(tdata);
                                LogClass.MESLogAdd(traceabilityApi, false, Sendlogging.ToString());
                                Sendlogging = null;
                             
                                var response = client.Execute<RecipeInformationResponse>(request);
                                mes_req.chamber.MESResponseQueue.Enqueue(response);

                            }
                            break;

                        case MES_REQUEST_TYPE.INFEED:
                            {
                                mes_req.chamber.mes_info.Infeed_UUID = Guid.NewGuid().ToString();

                                ///traceability-information/movement-product-infed"
                                //"api/v1/traceability-information/movement-product-infed
                                //var request = new RestRequest("api/v1/product-information/infed", Method.Post); // 추후 수정 필요
                                var request = new RestRequest(infedApi, Method.Post);
                                request.AddHeader("X-Northvolt-Sender-Fbs", SettingInfoClass.MES_Sender_FBS);
                                request.AddHeader("X-Northvolt-Sender-Hwaddr", SettingInfoClass.MACAddress);
                                request.AddHeader("X-Northvolt-Request-UUID", mes_req.chamber.mes_info.Infeed_UUID);
                                request.AddHeader("X-Northvolt-Request-Attempt", mes_req.chamber.mes_info.Infeed_Attemp.ToString());
                                request.AddHeader("X-Northvolt-Request-Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                                request.Timeout = SettingInfoClass.MES_Infeed_Timeout;

                                InfeedRequest infdReq = new InfeedRequest();
                                infdReq.data = new List<InfeedRequest.Data>();
                                InfeedRequest.Data data = new InfeedRequest.Data();
                                data.target = new InfeedRequest.Data.Target();
                                data.target.label = mes_req.chamber.tray_id;
                                data.infeedTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                                data.fromEquipmentFBS = "F1.F2.PR.MLC01"; // performed by a stacker crane
                                data.toLocationFBS = mes_req.chamber.fbs;

                                infdReq.data.Add(data);
                                string json = JsonConvert.SerializeObject(infdReq);
                                request.AddParameter("application/json", json, ParameterType.RequestBody);

                                var response = client.Execute<RecipeInformationResponse>(request);
                                mes_req.chamber.MESResponseQueue.Enqueue(response);

                                JObject Sendlogging = JObject.FromObject(data);
                                LogClass.MESLogAdd(infedApi, false, Sendlogging.ToString());
                                Sendlogging = null;
                            }
                            break;
                        case MES_REQUEST_TYPE.OUTFEED:
                            {
                                mes_req.chamber.mes_info.Infeed_UUID = Guid.NewGuid().ToString();

                                //var request = new RestRequest("api/v1/product-information/outfeed", Method.Post); // 추후 수정 필요
                                var request = new RestRequest(outfedApi, Method.Post);
                                request.AddHeader("X-Northvolt-Sender-Fbs", SettingInfoClass.MES_Sender_FBS);
                                request.AddHeader("X-Northvolt-Sender-Hwaddr", SettingInfoClass.MACAddress);
                                request.AddHeader("X-Northvolt-Request-UUID", mes_req.chamber.mes_info.Outfeed_UUID);
                                request.AddHeader("X-Northvolt-Request-Attempt", mes_req.chamber.mes_info.Outfeed_Attemp.ToString());
                                request.AddHeader("X-Northvolt-Request-Timestamp", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                                request.Timeout = SettingInfoClass.MES_Outfeed_Timeout;

                                OutfeedRequest outfdReq = new OutfeedRequest();
                                outfdReq.data = new List<OutfeedRequest.Data>();
                                OutfeedRequest.Data data = new OutfeedRequest.Data();
                                data.target = new OutfeedRequest.Data.Target();
                                data.target.label = mes_req.chamber.tray_id;
                                data.outfeedTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                                data.fromLocationFBS = mes_req.chamber.fbs;
                                data.toEquipmentFBS = "F1.F2.PR.MLC01";


                                outfdReq.data.Add(data);
                                string json = JsonConvert.SerializeObject(outfdReq);
                                request.AddParameter("application/json", json, ParameterType.RequestBody);

                                var response = client.Execute<RecipeInformationResponse>(request);
                                mes_req.chamber.MESResponseQueue.Enqueue(response);

                                JObject Sendlogging = JObject.FromObject(data);
                                LogClass.MESLogAdd(infedApi, false, Sendlogging.ToString());
                                Sendlogging = null;
                            }
                            break;
                    }
                    client.Dispose();
                }
                catch
                {
                    QueueClass.MESRequestQueue.Clear();
                    QueueClass.ErrorMsgAdd(ALARM_CODE.FCS_MES_COMMUNICATE_NG, "server connect fail");
                }
            }

            if (connectState != oldconnectState)
            {
                if(!connectState) GlobalClass.PCSAlarmsAdd(ALARM_CODE.FCS_MES_COMMUNICATE_NG, DateTime.Now);
                else GlobalClass.PCSAlarmsRemove(ALARM_CODE.FCS_MES_COMMUNICATE_NG, DateTime.Now);
                oldconnectState = connectState;
            }
            
            StatusTimer.Enabled = true;
        }

        public void Dispose()
        {
            try
            {
                if(StatusTimer!=null)
                    StatusTimer.Enabled = false;
                keepAliveCheck = false;
                if (nancyHost != null)
                {
                    nancyHost.Dispose();
                    nancyHost = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("MES Dispose Exception : " + ex.ToString());
            }
        }
    }
}
