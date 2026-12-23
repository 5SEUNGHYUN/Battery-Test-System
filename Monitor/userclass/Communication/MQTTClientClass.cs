using Microsoft.AspNetCore.Hosting;
using Monitor.MES_Modules;
using Monitor.Signalr;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Protocol;
using MQTTnet.Server;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.IO.Compression;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.GlobalClass;
using Microsoft.ML;
using Microsoft.ML.Data;
using HDF.PInvoke;
using System.Linq;
using Monitor.userclass;
using Monitor;
using Monitor.userclass.Chamber;
using System.Windows.Forms;
using System.Threading;
using System.Net;
using MySql.Data.MySqlClient;
using System.Globalization;

public class MQTTClientClass
{
    private IMqttClient m_MqttClient = null;
    private readonly List<string> subscribedTopics = new List<string>();
    private CALResultHead cal_head = new CALResultHead();
    private Stopwatch[] swEffDataWrite = new Stopwatch[GlobalClass.MAX_BOX_CNT];
    private Queue<ResultData> ResultDataQueue = new Queue<ResultData>();
    private TraceabilityRequest.Operation[] opdata = new TraceabilityRequest.Operation[GlobalClass.MAX_CHANNEL];
    private System.Windows.Forms.Timer timerResultDataQueueCheck;
    private System.Timers.Timer keep_alive = null;
    private bool keep_alive_enable = false;
    private Dictionary<(int Bay, int Floor), int> chamberIndex = new Dictionary<(int, int), int>();

    public struct AVGData
    {
        public UInt64 icnt;
        public double dsum;
    }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct AVGDatas
    {
        //global
        public AVGData sys_temp;
        //step
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public AVGData[] pvolt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public AVGData[] volt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public AVGData[] curr;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public AVGData[] res;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public AVGData[] ctemp;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public AVGData[] stemp;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = GlobalClass.MAX_CHANNEL)]
        public AVGData[] vacc;
    }

    public float[] sys_temp_min = new float[GlobalClass.MAX_BOX_CNT];
    public float[] sys_temp_max = new float[GlobalClass.MAX_BOX_CNT];
    public AVGDatas[] avg_datas = new AVGDatas[GlobalClass.MAX_BOX_CNT];
    ResultData[] step_result = new ResultData[GlobalClass.MAX_BOX_CNT];
    private WebCommunicationClass[] wcc = new WebCommunicationClass[GlobalClass.MAX_BOX_CNT];

    public MQTTClientClass(string broker, int port, int autoDownCount)
    {

        // MLContext mlContext = new MLContext();
        /*
        // 모델 로드
        ITransformer trainedModel = mlContext.Model.Load("trained_model.zip", out var modelInputSchema);

        // 예측 엔진 생성
        PredEngine = mlContext.Model.CreatePredictionEngine<BatteryData, BatteryPrediction>(trainedModel);
        */
        /*
        // HDF5 파일에서 학습 데이터 로드
        var (voltageData, currentData, remainingLifeData) = LoadTrainingData("algae.mat");

        // 학습 데이터를 IDataView로 변환
        var trainingData = voltageData.Zip(currentData, (v, c) => new BatteryData { Voltage = (float)v, Current = (float)c }).ToArray();
        var trainingDataView = mlContext.Data.LoadFromEnumerable(trainingData);

        // 데이터 프로세싱 파이프라인 정의 및 학습
        var pipeline = mlContext.Transforms.Concatenate("Features", new[] { "Voltage", "Current" })
            .Append(mlContext.Regression.Trainers.FastTree(labelColumnName: "RemainingLife", featureColumnName: "Features"));

        var model = pipeline.Fit(trainingDataView);
        PredEngine = mlContext.Model.CreatePredictionEngine<BatteryData, BatteryPrediction>(model);
        */

        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
        {
            opdata[i] = new TraceabilityRequest.Operation();
            opdata[i].measurements = new TraceabilityRequest.OPMeasurement();
        }
        
        for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
        {
            wcc[i] = new WebCommunicationClass();
            swEffDataWrite[i] = new Stopwatch();
            step_result[i] = new ResultData();
            step_result[i].step = new StepResultData[GlobalClass.MAX_RECIPE_STEP_CNT];

            for (int j = 0; j < step_result[i].step.Length; j++)
                step_result[i].step[j].ch = new StepResultChannelData[GlobalClass.MAX_CHANNEL];

            avg_datas[i].pvolt = new AVGData[GlobalClass.MAX_CHANNEL];
            avg_datas[i].volt = new AVGData[GlobalClass.MAX_CHANNEL];
            avg_datas[i].curr = new AVGData[GlobalClass.MAX_CHANNEL];
            avg_datas[i].res = new AVGData[GlobalClass.MAX_CHANNEL];
            avg_datas[i].ctemp = new AVGData[GlobalClass.MAX_CHANNEL];
            avg_datas[i].stemp = new AVGData[GlobalClass.MAX_CHANNEL];
            avg_datas[i].vacc = new AVGData[GlobalClass.MAX_CHANNEL];
        }
        InitializeMqttClient(broker, port);
#if false // 20250103 PC에서 XML 파일 남기지 않도록 변경   
        timerResultDataQueueCheck = new System.Windows.Forms.Timer();
        timerResultDataQueueCheck.Interval = 100; // 100ms마다 타이머 틱
        timerResultDataQueueCheck.Tick += new EventHandler(this.OnTimerTick);
        timerResultDataQueueCheck.Start();
#endif
        if (keep_alive == null)
        {
            keep_alive = new System.Timers.Timer();
            keep_alive.Interval = 3000;
            keep_alive.Elapsed += new System.Timers.ElapsedEventHandler(KeepAliveCheck);
            keep_alive.Enabled = true;
        }

        ThreadPool.SetMinThreads(autoDownCount, autoDownCount); // 24.12.09 threadpool use - yth
        ThreadPool.SetMaxThreads(autoDownCount, autoDownCount); 
    }

    public void KeepAliveCheckStart()
    {
        keep_alive_enable = true;
    }

    public void KeepAliveCheckStop()
    {
        keep_alive_enable = false;
    }

    private void KeepAliveCheck(object sender, System.Timers.ElapsedEventArgs e)
    {
        if (keep_alive_enable)
        {
            for (int i = 0; i < SettingInfoClass.BoxCount; i++)
            {
                var chamber = GlobalClass.Chamber[i];
                if (chamber.enable)
                {
                    // topic check
                    string topic = $"/mnt/{chamber.bay}/{chamber.floor}";
                    if (subscribedTopics.Contains(topic))
                    {
                        // connect check
                        if (chamber.MQTTRecvCnt > 0)
                        {
                            chamber.MQTTRecvCnt = 0;
                            chamber.sbc_connected = true;
                        }
                        else
                        {
                            if (chamber.MQTTReconnectCheck >= GlobalClass.MQTT_RETRY_LIMIT)
                            {
                                chamber.MQTTReconnectCheck = 0;
                                chamber.sbc_connected = false;
                                Task.Run(async () =>
                                {
                                    await UnsubscribeTopic(topic);
                                    await UnsubscribeTopic(topic + "/cal");
                                    await UnsubscribeTopic(topic + "/wire");
                                    await UnsubscribeTopic(topic + "/upload");
                                }).Wait();
                                chamberIndex.Remove((chamber.bay, chamber.floor));
                                Console.WriteLine($"Connect Check Fail : Unsubscribed from topic: {topic}");
                                // alarm?
                                //ConnectMsgQueue.Enqueue("SBC(" + wcc.BayId + "-" + wcc.FloorId + ") Network Link Down|" + DateTime.Now.ToString("HH:mm:ss:fff"));
                            }
                            else
                            {
                                chamber.MQTTReconnectCheck++;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Connect Retry Index : {i + 1}");
                        Client_Connect(i, chamber);
                    }
                }
            }
        }
    }

    private void OnTimerTick(object sender, EventArgs e)
    {
        if (ResultDataQueue.Count > 0)
        {
            Trace.WriteLine("11");
            ResultData data = ResultDataQueue.Dequeue();
            ResultDataWrite(data);
        }
    }

    private async void InitializeMqttClient(string broker, int port)
    {
        var factory = new MqttFactory();
        m_MqttClient = factory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithClientId(Guid.NewGuid().ToString())
            .WithTcpServer(broker, port)
            .Build();

        // 연결 및 재연결 핸들러 설정
        m_MqttClient.DisconnectedAsync += async (e) =>
        {
            Console.WriteLine("MQTT Client disconnected. Attempting to reconnect...");
            await Task.Delay(TimeSpan.FromSeconds(5)); // 재연결 시도 시간 조정 가능
            try
            {
                await m_MqttClient.ConnectAsync(options);
                Console.WriteLine("Reconnected to MQTT Broker.");
                await ResubscribeTopics();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Reconnection failed: {ex.Message}");
            }
        };

        try
        {
            var connectResult = await m_MqttClient.ConnectAsync(options);
            Console.WriteLine($"Connected to MQTT broker: {connectResult.ResultCode}");
            m_MqttClient.ApplicationMessageReceivedAsync += MqttClient_ApplicationMessageReceivedAsync;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to connect: {ex.Message}");
        }
    }

    private int SearchChamber(int bay, int floor)
    {
        if (chamberIndex.TryGetValue((bay, floor), out int index))
        {
            return index;
        }
        else
        {
            return -1;
        }
    }

    private (int bay, int floor) ParsingBayFloor(string topic)
    {
        // 메모리 사용 split > indexof, substring > span<T>
        // span<T> 하위 문자열에 대한 할당 없음
        int _bay = 0, _floor = 0;

        ReadOnlySpan<char> pathSpan = topic.AsSpan();
        int firstSplit = pathSpan.Slice(1).IndexOf('/') + 1;
        int secondSplit = pathSpan.Slice(firstSplit + 1).IndexOf('/') + firstSplit + 1;
        int endSplit = pathSpan.Slice(secondSplit + 1).IndexOf('/');
        if (endSplit != -1)
        {
            endSplit += secondSplit + 1;
        }
        else
        {
            endSplit = pathSpan.Length;
        }
        ReadOnlySpan<char> spanBay = pathSpan.Slice(firstSplit + 1, secondSplit - firstSplit - 1);
        ReadOnlySpan<char> spanFloor = pathSpan.Slice(secondSplit + 1, endSplit - secondSplit - 1);
        int.TryParse(spanBay.ToString(), out _bay);
        int.TryParse(spanFloor.ToString(), out _floor);
        spanBay = null;
        spanFloor = null;

        return (_bay, _floor);
    }

    private async Task ResubscribeTopics()
    {
        foreach (var topic in subscribedTopics)
        {
            await SubscribeTopic(topic);
        }
    }


    public async Task SubscribeTopic(string topic)
    {
        if (m_MqttClient == null || subscribedTopics.Contains(topic)) return;
        var subscribeResult = await m_MqttClient.SubscribeAsync(topic);
        subscribedTopics.Add(topic);
        Console.WriteLine($"Subscribed to topic: {topic}");
    }

    public async Task UnsubscribeTopic(string topic)
    {
        if (m_MqttClient == null || !subscribedTopics.Contains(topic)) return;

        await m_MqttClient.UnsubscribeAsync(topic);
        subscribedTopics.Remove(topic);
        Console.WriteLine($"Unsubscribed from topic: {topic}");
    }

    public async Task SubscribeTopics(List<string> topics)
    {
        foreach (var topic in topics)
        {
            await SubscribeTopic(topic);
        }
    }

    // 데이터 해제 함수
    private static byte[] Decompress(byte[] compressedData)
    {
        using (var compressedStream = new MemoryStream(compressedData))
        using (var zlibStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
        using (var resultStream = new MemoryStream())
        {
            zlibStream.CopyTo(resultStream);
            return resultStream.ToArray();
        }
    }

    private void StepResultClear(int index)
    {
        step_result[index].rcpid = string.Empty;
        step_result[index].step_count = 0;

        for (int i = 0; i < step_result[index].step.Length; i++)
        {
            step_result[index].step[i].opmode = 0;
            for (int j = 0; j < step_result[index].step[i].ch.Length; j++)
            {
                step_result[index].step[i].ch[j].time = string.Empty;
                step_result[index].step[i].ch[j].stop_cond = 0;
                step_result[index].step[i].ch[j].error_code = 0;
                step_result[index].step[i].ch[j].voltage = 0;
                step_result[index].step[i].ch[j].current = 0;
                step_result[index].step[i].ch[j].capacity = 0;
                step_result[index].step[i].ch[j].pmvoltage = 0;
                step_result[index].step[i].ch[j].board_temp = 0;
                step_result[index].step[i].ch[j].battery_temp = 0;
            }
        }

    }

    private DateTime time_t2DateTime(int time_t)
    {
        if (time_t > 0)
        {
            // 유효한 시간이면 기존 계산대로 변환합니다.
            DateTime dt = new DateTime(1970, 1, 1, 9, 0, 0); //한국은 GMT+9시간
            dt = dt.AddSeconds(time_t); //1970년1월1일9시0분0초 에서 time_t(초) 를 더함
            return dt;
        }
        else
        {
            // 유효한 시간이 아니면(0이거나 음수이면) 현재 시간을 반환
            return DateTime.Now;
        }
    }

    private void TraceAbilityData(MNTPayload payload, int m_index, ChamberProcessClass chamber)
    {
        if ((chamber.Box.mnt.state != (int)CURRENT_STATE.EXECUTE) && (payload.state == (int)CURRENT_STATE.EXECUTE))
        {
            sys_temp_min[m_index] = 200;
            sys_temp_max[m_index] = 0;
            DateTime startTime = time_t2DateTime(payload.st.time);

            float unit = GlobalFunctionClass.UnitValSet(SettingInfoClass.UnitTraceability);

            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                chamber.TraceabilityData.data[i].operations.rest.Clear();
                chamber.TraceabilityData.data[i].operations.rest.Clear();
                chamber.TraceabilityData.data[i].operations.cc.Clear();
                chamber.TraceabilityData.data[i].operations.cccv.Clear();
                chamber.TraceabilityData.data[i].operations.dc.Clear();
                chamber.TraceabilityData.data[i].operations.cv.Clear();
                chamber.TraceabilityData.data[i].operations.dcdv.Clear();
                chamber.TraceabilityData.data[i].operations.dv.Clear();
                chamber.TraceabilityData.data[i].operations.ocv.Clear();

                chamber.TraceabilityData.data[i].actorFBS = chamber.fbs;
                chamber.TraceabilityData.data[i].processPerformed = true;

                chamber.TraceabilityData.data[i].target.label = chamber.cell_id[i];
                chamber.TraceabilityData.data[i].error = string.Empty;
                chamber.TraceabilityData.data[i].errorID = 0;
                chamber.TraceabilityData.data[i].errorValue = 0;
                chamber.TraceabilityData.data[i].judgement = "OK";
                chamber.TraceabilityData.data[i].sampleTag = false;
                chamber.TraceabilityData.data[i].startTime = startTime.ToString("yyyy-MM-dd HH:mm:ss") + "." + payload.st.millitm.ToString("D3") + "Z";
                chamber.TraceabilityData.data[i].recipe = chamber.mes_info.RecipeID;
                chamber.TraceabilityData.data[i].measurements.trayCode = chamber.tray_id;
                chamber.TraceabilityData.data[i].measurements.channel = chamber.channel_fbs[i];
                chamber.TraceabilityData.data[i].measurements.minChamberTemperature = 200;
                chamber.TraceabilityData.data[i].measurements.maxChamberTemperature = 0;
                chamber.TraceabilityData.data[i].measurements.averageChamberTemperature = 0;

                float joules = ((float)payload.ch[i].voltage / unit) * ((float)payload.ch[i].current / unit) * (chamber.Box.response_time / 1000.0f);
                opdata[i].measurements.totalEnergy = (joules / 3600.0f);
                opdata[i].measurements.totalCapacity = (float)payload.ch[i].capacity / unit;
                opdata[i].measurements.startVoltage = (float)payload.ch[i].voltage / unit;
                opdata[i].measurements.startPowerModuleVoltage = (float)payload.ch[i].prevoltage / unit;
                opdata[i].measurements.startCellTemperature = payload.batttemperature[i];
                opdata[i].measurements.minCurrent = 100.0f;
                opdata[i].measurements.minContactRes = 100.0f;
                opdata[i].measurements.minChamberTemperature = 100.0f;
                opdata[i].measurements.minCellTemperature = 100.0f;
                opdata[i].measurements.minChamberVacuum = 0f;

                opdata[i].measurements.maxCurrent = 0f;
                opdata[i].measurements.maxContactRes = 0f;
                opdata[i].measurements.maxChamberTemperature = 0f;
                opdata[i].measurements.maxCellTemperature = 0f;
                opdata[i].measurements.maxChamberVacuum = -100.0f;
            }

            if ((payload.state == (int)CURRENT_STATE.EXECUTE) || (chamber.Box.mnt.state == (int)CURRENT_STATE.EXECUTE))
            {
                DateTime preEndTime = time_t2DateTime(chamber.Box.mnt.cur.time);
                preEndTime.AddMilliseconds(chamber.Box.mnt.cur.millitm);
                DateTime endTime = time_t2DateTime(payload.cur.time);
                endTime.AddMilliseconds(payload.cur.millitm);

                TimeSpan timeDifference = preEndTime - endTime;
                double msDifference = timeDifference.TotalMilliseconds;
                float system_temperature = 0;
                for (int i = 0; i < payload.system_temperature.Length; i++)
                {
                    system_temperature += payload.system_temperature[i];
                    if (sys_temp_min[m_index] > payload.system_temperature[i]) sys_temp_min[m_index] = payload.system_temperature[i];
                    if (sys_temp_max[m_index] < payload.system_temperature[i]) sys_temp_max[m_index] = payload.system_temperature[i];
                }
                avg_datas[m_index].sys_temp.dsum = system_temperature;
                avg_datas[m_index].sys_temp.icnt++;
                float sys_temp_avg = (float)(avg_datas[m_index].sys_temp.dsum / avg_datas[m_index].sys_temp.icnt);

                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                {
                    chamber.TraceabilityData.data[i].measurements.minChamberTemperature = sys_temp_min[m_index];
                    chamber.TraceabilityData.data[i].measurements.maxChamberTemperature = sys_temp_max[m_index];
                    chamber.TraceabilityData.data[i].measurements.averageChamberTemperature = sys_temp_avg;

                    if (payload.ch[i].complete == (int)SBC_CH_COMPLETE.RUN)
                    {
                        float volt = (payload.ch[i].voltage / unit);
                        float curr = (payload.ch[i].current / unit);
                        float pvolt = (payload.ch[i].prevoltage / unit);
                        float res = (payload.ch[i].interfacial_resistance / unit);
                        float Vacuum = 0f;

                        avg_datas[m_index].pvolt[i].icnt++;
                        avg_datas[m_index].pvolt[i].dsum += pvolt;
                        avg_datas[m_index].volt[i].icnt++;
                        avg_datas[m_index].volt[i].dsum += volt;
                        avg_datas[m_index].curr[i].icnt++;
                        avg_datas[m_index].curr[i].dsum += curr;
                        avg_datas[m_index].res[i].icnt++;
                        avg_datas[m_index].res[i].dsum += res;
                        avg_datas[m_index].ctemp[i].icnt++;
                        avg_datas[m_index].ctemp[i].dsum += payload.batttemperature[i];
                        avg_datas[m_index].stemp[i].icnt++;
                        avg_datas[m_index].stemp[i].dsum = system_temperature;
                        avg_datas[m_index].vacc[i].icnt++;

                        if (i < 24) Vacuum = payload.smc_value[0];
                        else if (i < 48) Vacuum = payload.smc_value[1];
                        else Vacuum = payload.smc_value[2];
                        avg_datas[m_index].vacc[i].dsum = Vacuum;

                        opdata[i].measurements.startChamberVacuum = Vacuum;

                        opdata[i].measurements.minCurrent = opdata[i].measurements.minCurrent > curr ? curr : opdata[i].measurements.minCurrent;
                        opdata[i].measurements.minContactRes = opdata[i].measurements.minContactRes > res ? curr : opdata[i].measurements.minCurrent;
                        opdata[i].measurements.minChamberTemperature = opdata[i].measurements.minChamberTemperature > sys_temp_avg ? sys_temp_avg : opdata[i].measurements.minChamberTemperature;
                        opdata[i].measurements.minCellTemperature = opdata[i].measurements.minCellTemperature > payload.batttemperature[i] ? payload.batttemperature[i] : opdata[i].measurements.minCellTemperature;
                        opdata[i].measurements.minChamberVacuum = opdata[i].measurements.minChamberVacuum > Vacuum ? Vacuum : opdata[i].measurements.minChamberVacuum;

                        opdata[i].measurements.maxCurrent = opdata[i].measurements.maxCurrent < curr ? curr : opdata[i].measurements.maxCurrent;
                        opdata[i].measurements.maxContactRes = opdata[i].measurements.maxContactRes < res ? curr : opdata[i].measurements.maxContactRes;
                        opdata[i].measurements.maxChamberTemperature = opdata[i].measurements.maxChamberTemperature < sys_temp_avg ? sys_temp_avg : opdata[i].measurements.maxChamberTemperature;
                        opdata[i].measurements.maxCellTemperature = opdata[i].measurements.maxCellTemperature < payload.batttemperature[i] ? payload.batttemperature[i] : opdata[i].measurements.maxCellTemperature;
                        opdata[i].measurements.maxChamberVacuum = opdata[i].measurements.maxChamberVacuum < Vacuum ? Vacuum : opdata[i].measurements.maxChamberVacuum;

                        double joules = volt * curr * (msDifference / 1000.0f);
                        opdata[i].measurements.totalEnergy += (float)(joules / 3600.0f);
                    }

                    if ((chamber.Box.mnt.ch[i].complete == (int)SBC_CH_COMPLETE.IDLE) || (chamber.Box.mnt.ch[i].complete == (int)SBC_CH_COMPLETE.DONE) || (chamber.Box.mnt.ch[i].complete == (int)SBC_CH_COMPLETE.COMPLETE))
                    {
                        if (payload.ch[i].complete == (int)SBC_CH_COMPLETE.RUN)
                        {
                            opdata[i].startTime = endTime.ToString("yyyy-MM-dd HH:mm:ss") + "." + payload.cur.millitm.ToString("D3") + "Z";
                        }
                    }
                    else if (chamber.Box.mnt.ch[i].complete == (int)SBC_CH_COMPLETE.RUN)
                    {
                        if ((payload.ch[i].complete == (int)SBC_CH_COMPLETE.DONE) || (payload.ch[i].complete == (int)SBC_CH_COMPLETE.COMPLETE))
                        {
                            chamber.TraceabilityData.data[i].endTime = endTime.ToString("yyyy-MM-dd HH:mm:ss") + "." + payload.cur.millitm.ToString("D3") + "Z";
                            opdata[i].endTime = endTime.ToString("yyyy-MM-dd HH:mm:ss") + "." + payload.cur.millitm.ToString("D3") + "Z";

                            if (payload.ch[i].error_code > 0)// 24.09.20 Judgement, error 추가
                            {
                                int alarmIndex = (int)(ALARM_CODE.SBC_FAIL + payload.ch[i].error_code);
                                if (GlobalClass.ErrorCodeConvert_NORTHVOLT.TryGetValue(alarmIndex, out (int id, int val, int cat) unitA))
                                {
                                    chamber.TraceabilityData.data[i].error = DescriptionClass.ALARM_CODE_DESCRIPTION[alarmIndex];//des
                                    chamber.TraceabilityData.data[i].errorID = unitA.id;
                                    chamber.TraceabilityData.data[i].errorValue = unitA.val;
                                }
                                opdata[i].judgement = "NG";
                                chamber.TraceabilityData.data[i].judgement = "NG";

                            }
                            else
                            {
                                opdata[i].judgement = "OK";
                                chamber.TraceabilityData.data[i].judgement = "OK";
                            }

                            opdata[i].sequenceNumber = payload.ch[i].step_num; // 24.09.20 SequenceNumber 추가
                            opdata[i].operationPerformed = true; // 24.09.20 operationPerformed 추가

                            float volt = (chamber.Box.mnt.ch[i].voltage / unit);
                            float pvolt = (chamber.Box.mnt.ch[i].prevoltage / unit);
                            float curr = (chamber.Box.mnt.ch[i].prevoltage / unit);
                            float capa = (chamber.Box.mnt.ch[i].capacity / unit);

                            float Vacuum = 0;
                            if (i < 24) Vacuum = chamber.Box.mnt.smc_value[0];
                            else if (i < 48) Vacuum = chamber.Box.mnt.smc_value[1];
                            else Vacuum = chamber.Box.mnt.smc_value[2];
                            //opdata[i].measurements.totalEnergy = ;

                            double joules = volt * curr * (msDifference / 1000.0f);
                            opdata[i].measurements.totalCapacity = capa;

                            opdata[i].measurements.endVoltage = volt;
                            opdata[i].measurements.endValue = 1;
                            opdata[i].measurements.endPowerModuleVoltage = pvolt;
                            opdata[i].measurements.endEnergy = (float)(joules / 3600.0f);
                            opdata[i].measurements.endCellTemperature = chamber.Box.mnt.batttemperature[i];
                            opdata[i].measurements.endCapacity = (float)((curr * (msDifference / 1000.0f)) / 3600.0f);
                            opdata[i].measurements.endCondition = GlobalClass.StopList[payload.ch[i].stop_condition];
                            opdata[i].measurements.endChamberVacuum = Vacuum;

                            opdata[i].measurements.averageVoltage = (float)(avg_datas[m_index].volt[i].dsum / avg_datas[m_index].volt[i].icnt);
                            opdata[i].measurements.averagePowerModuleVoltage = (float)(avg_datas[m_index].pvolt[i].dsum / avg_datas[m_index].pvolt[i].icnt);
                            opdata[i].measurements.averageCurrent = (float)(avg_datas[m_index].curr[i].dsum / avg_datas[m_index].curr[i].icnt);
                            opdata[i].measurements.averageContactRes = (float)(avg_datas[m_index].res[i].dsum / avg_datas[m_index].res[i].icnt);
                            opdata[i].measurements.averageChamberTemperature = (float)(avg_datas[m_index].stemp[i].dsum / avg_datas[m_index].stemp[i].icnt);
                            opdata[i].measurements.averageCellTemperature = (float)(avg_datas[m_index].ctemp[i].dsum / avg_datas[m_index].ctemp[i].icnt);
                            opdata[i].measurements.averageChamberVacuum = (float)(avg_datas[m_index].vacc[i].dsum / avg_datas[m_index].vacc[i].icnt);

                            var data = (TraceabilityRequest.Operation)opdata[i];
                            switch ((SBC_CH_OPER)chamber.Box.mnt.ch[i].operation_mode)
                            {

                                case SBC_CH_OPER.REST:
                                    data.operationTypeID = "OP001";
                                    data.operationID = "rest";
                                    chamber.TraceabilityData.data[i].operations.rest.Add(data);
                                    break;
                                case SBC_CH_OPER.CC_CHARGE:
                                    data.operationTypeID = "OP002";
                                    data.operationID = "cc";
                                    chamber.TraceabilityData.data[i].operations.cc.Add(data);
                                    break;
                                case SBC_CH_OPER.CCCV_CHARGE:
                                    data.operationTypeID = "OP003";
                                    data.operationID = "cccv";
                                    chamber.TraceabilityData.data[i].operations.cccv.Add(data);
                                    break;
                                case SBC_CH_OPER.CC_DISCHARGE:
                                    data.operationTypeID = "OP004";
                                    data.operationID = "dc";
                                    chamber.TraceabilityData.data[i].operations.dc.Add(data);
                                    break;
                                case SBC_CH_OPER.CCCV_DISCHARGE:
                                    data.operationTypeID = "OP006";
                                    data.operationID = "dcdv";
                                    chamber.TraceabilityData.data[i].operations.dcdv.Add(data);
                                    break;
                                case SBC_CH_OPER.OCV:
                                    data.operationTypeID = "OP008";
                                    data.operationID = "ocv";
                                    chamber.TraceabilityData.data[i].operations.ocv.Add(data);
                                    break;
                                default: // ?
                                    {
                                        data.operationID = "OP000";
                                        data.operationID = "NONE";
                                        chamber.TraceabilityData.data[i].operations.rest.Add(data);
                                    }
                                    break;
                            }
                            //clear
                            {
                                opdata[i].measurements.totalEnergy = 0;
                                opdata[i].measurements.totalCapacity = (float)payload.ch[i].capacity / unit;
                                opdata[i].measurements.startVoltage = (float)payload.ch[i].voltage / unit;
                                opdata[i].measurements.startPowerModuleVoltage = (float)payload.ch[i].prevoltage / unit;
                                opdata[i].measurements.startCellTemperature = payload.batttemperature[i];
                                opdata[i].measurements.minCurrent = 100.0f;
                                opdata[i].measurements.minContactRes = 100.0f;
                                opdata[i].measurements.minChamberTemperature = 100.0f;
                                opdata[i].measurements.minCellTemperature = 100.0f;
                                opdata[i].measurements.minChamberVacuum = 0f;

                                opdata[i].measurements.maxCurrent = 0f;
                                opdata[i].measurements.maxContactRes = 0f;
                                opdata[i].measurements.maxChamberTemperature = 0f;
                                opdata[i].measurements.maxCellTemperature = 0f;
                                opdata[i].measurements.maxChamberVacuum = -100.0f;
                            }
                        }
                    }
                }
            }
        }
    }

    private void StepData(MNTPayload payload, int m_index, ChamberProcessClass chamber)
    {
        if ((chamber.Box.mnt.state != (int)CURRENT_STATE.EXECUTE) && (payload.state == (int)CURRENT_STATE.EXECUTE))
        {
            swEffDataWrite[m_index].Restart();
            avg_datas[m_index].sys_temp.icnt = 0;
            avg_datas[m_index].sys_temp.dsum = 0;
            DateTime startTime = time_t2DateTime(payload.st.time);

            //step result init
            StepResultClear(m_index);
            step_result[m_index].bay = chamber.bay;
            step_result[m_index].floor = chamber.floor;
            step_result[m_index].start = startTime;
            step_result[m_index].trayid = chamber.tray_id;

            if (chamber.Box.recipe.recipe_file_load_check)
            {
                string rcpName = Path.GetFileNameWithoutExtension(GlobalClass.Chamber[m_index].Box.recipe.rcpname);
                step_result[m_index].rcpid = rcpName;
            }
            else
            {
                step_result[m_index].rcpid = chamber.mes_info.RecipeID;
            }

            // 24.09.13 결과xml파일 최초 생성 시 스텝 추가 - yth
            int cnt = chamber.Box.recipe.rcpinfo.recipe_cnt;
            step_result[m_index].step_count = chamber.Box.recipe.rcpinfo.recipe_cnt;
            for (int i = 0; i < cnt; i++)
            {
                switch (chamber.Box.recipe.rcpinfo.recipe[i].data[(int)RecipeIndex.MODE_COMMAND])
                {
                    // "-", "Rest", "CC Charge", "CCCV Charge", "CC Discharge", "CCCV Discharge", "OCV"
                    case "Rest":
                        step_result[m_index].step[i].opmode = (int)SBC_CH_OPER.REST;
                        break;
                    case "CC Charge":
                        step_result[m_index].step[i].opmode = (int)SBC_CH_OPER.CC_CHARGE;
                        break;
                    case "CCCV Charge":
                        step_result[m_index].step[i].opmode = (int)SBC_CH_OPER.CCCV_CHARGE;
                        break;
                    case "CC Discharge":
                        step_result[m_index].step[i].opmode = (int)SBC_CH_OPER.CC_DISCHARGE;
                        break;
                    case "CCCV Discharge":
                        step_result[m_index].step[i].opmode = (int)SBC_CH_OPER.CCCV_DISCHARGE;
                        break;
                    case "OCV":
                        step_result[m_index].step[i].opmode = (int)SBC_CH_OPER.OCV;
                        break;
                    default:
                        step_result[m_index].step[i].opmode = (int)SBC_CH_OPER.NONE;
                        break;
                }
                //int.TryParse(chamber.Box.recipe.rcpinfo.recipe[i].data[(int)RecipeIndex.MODE_COMMAND], out step_result[m_index].step[i].opmode);
            }

            //ResultDataWrite(step_result[m_index]);
            //ResultDataQueue.Enqueue(step_result[m_index]); // 20250103 PC에서 XML 파일 남기지 않도록 변경 

            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                avg_datas[m_index].pvolt[i].icnt = 0;
                avg_datas[m_index].pvolt[i].dsum = 0;
                avg_datas[m_index].volt[i].icnt = 0;
                avg_datas[m_index].volt[i].dsum = 0;
                avg_datas[m_index].curr[i].icnt = 0;
                avg_datas[m_index].curr[i].dsum = 0;
                avg_datas[m_index].res[i].icnt = 0;
                avg_datas[m_index].res[i].dsum = 0;
                avg_datas[m_index].ctemp[i].icnt = 0;
                avg_datas[m_index].ctemp[i].dsum = 0;
                avg_datas[m_index].stemp[i].icnt = 0;
                avg_datas[m_index].stemp[i].dsum = 0;
                avg_datas[m_index].vacc[i].icnt = 0;
                avg_datas[m_index].vacc[i].dsum = 0;
            }

            
        }

        if ((payload.state == (int)CURRENT_STATE.EXECUTE) || (chamber.Box.mnt.state == (int)CURRENT_STATE.EXECUTE))
        {
            DateTime endTime = time_t2DateTime(payload.cur.time);
            endTime.AddMilliseconds(payload.cur.millitm);

            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                if (chamber.Box.mnt.ch[i].complete == (int)SBC_CH_COMPLETE.RUN)
                {
                    if ((payload.ch[i].complete == (int)SBC_CH_COMPLETE.DONE) || (payload.ch[i].complete == (int)SBC_CH_COMPLETE.COMPLETE))
                    {
                        step_result[m_index].end = time_t2DateTime(payload.cur.time);
                        int step_num = chamber.Box.mnt.ch[i].step_num - 1;

                        step_result[m_index].step_index = chamber.Box.mnt.ch[i].step_num;
                        step_result[m_index].step[step_num].opmode = chamber.Box.mnt.ch[i].operation_mode;
                        step_result[m_index].step[step_num].ch[i].time = time_t2DateTime(chamber.Box.mnt.cur.time).ToString("THH:mm:ss.") + chamber.Box.mnt.cur.millitm.ToString("D3");
                        step_result[m_index].step[step_num].ch[i].voltage = payload.ch[i].voltage / 10.0;
                        step_result[m_index].step[step_num].ch[i].pmvoltage = payload.ch[i].prevoltage / 10.0;
                        step_result[m_index].step[step_num].ch[i].current = payload.ch[i].current / 10.0;
                        step_result[m_index].step[step_num].ch[i].capacity = payload.ch[i].capacity / 10.0;
                        step_result[m_index].step[step_num].ch[i].battery_temp = chamber.Box.mnt.batttemperature[i];
                        step_result[m_index].step[step_num].ch[i].board_temp = chamber.Box.mnt.ch[i].temperature / 10.0;
                        step_result[m_index].step[step_num].ch[i].error_code = chamber.Box.mnt.ch[i].error_code;
                        step_result[m_index].step[step_num].ch[i].stop_cond = chamber.Box.mnt.ch[i].stop_condition;
                    }
                }
            }
            if (SettingInfoClass.PowerEfficiencyLog)// 실행중일때, 
            {
                if (swEffDataWrite[m_index].ElapsedMilliseconds >= 1000) //1초 마다 저장
                {
                    swEffDataWrite[m_index].Restart();
                    string efficiencyData = "T" + endTime.ToString("HH:mm:ss") + "." + payload.cur.millitm.ToString("D3");
                    // insertedDate, ch1 step,opmode,efficiency
                    efficiencyData += "," + payload.ch[0].step_num.ToString() + "," + payload.ch[0].operation_mode.ToString() + "," + payload.hv_cal[0].eff.ToString()
                            + "," + payload.ch[8].step_num.ToString() + "," + payload.ch[8].operation_mode.ToString() + "," + payload.hv_cal[1].eff.ToString()
                            + "," + payload.ch[16].step_num.ToString() + "," + payload.ch[16].operation_mode.ToString() + "," + payload.hv_cal[2].eff.ToString()
                            + "," + payload.ch[24].step_num.ToString() + "," + payload.ch[24].operation_mode.ToString() + "," + payload.hv_cal[3].eff.ToString()
                            + "," + payload.ch[32].step_num.ToString() + "," + payload.ch[32].operation_mode.ToString() + "," + payload.hv_cal[4].eff.ToString()
                            + "," + payload.ch[40].step_num.ToString() + "," + payload.ch[40].operation_mode.ToString() + "," + payload.hv_cal[5].eff.ToString()
                            + "," + payload.ch[48].step_num.ToString() + "," + payload.ch[48].operation_mode.ToString() + "," + payload.hv_cal[6].eff.ToString()
                            + "," + payload.ch[56].step_num.ToString() + "," + payload.ch[56].operation_mode.ToString() + "," + payload.hv_cal[7].eff.ToString()
                            + "," + payload.ch[64].step_num.ToString() + "," + payload.ch[64].operation_mode.ToString() + "," + payload.hv_cal[8].eff.ToString();
                    PowerEffDataWrite(chamber.bay, chamber.floor, step_result[m_index].start, efficiencyData);
                }
            }
        }
        else
        {
            swEffDataWrite[m_index].Stop();
        }
    }

    private void AlarmCheck(MNTPayload payload, int m_index, ChamberProcessClass chamber)
    {
        if ((((payload.state == (int)CURRENT_STATE.EXECUTE) && (chamber.Box.mnt.state != (int)CURRENT_STATE.EXECUTE)) || ((payload.state == (int)CURRENT_STATE.HELD) && (chamber.Box.mnt.state != (int)CURRENT_STATE.HELD))))
        {
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++) chamber.Box.mnt.ch[i].error_code = 0;
        }

        //alarm check
        DateTime CurTime = time_t2DateTime(payload.cur.time);
        CurTime.AddMilliseconds(payload.cur.millitm);
        if ((payload.state == (int)CURRENT_STATE.EXECUTE) || (payload.state == (int)CURRENT_STATE.HELD))
        {
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                //SBC channel error 발생시 챔버 알람 추가
                ///*
                if ((chamber.Box.mnt.ch[i].error_code == 0) && (payload.ch[i].error_code > 0)) // else if - Remove 후 old err, current err가 같아서 아래 if문으로 안들어감
                {
                    GlobalClass.Chamber[m_index].AlarmAdd(ALARM_CODE.SBC_FAIL + payload.ch[i].error_code, (byte)(i + 1), CurTime);
                }
                else if ((chamber.Box.mnt.ch[i].error_code > 0) && (payload.ch[i].error_code == 0))
                {
                    GlobalClass.Chamber[m_index].RemoveAlarm(ALARM_CODE.SBC_FAIL + chamber.Box.mnt.ch[i].error_code, (byte)(i + 1), CurTime);
                }
               
            }
        }

        if ((payload.state == (int)CURRENT_STATE.EXECUTE) || (payload.state == (int)CURRENT_STATE.COMPLETE))
        {
            bool old_done = false;
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                if (chamber.Box.mnt.ch[i].complete == (int)SBC_CH_COMPLETE.DONE)
                {
                    if ((payload.ch[i].complete == (int)SBC_CH_COMPLETE.RUN) || (payload.ch[i].complete == (int)SBC_CH_COMPLETE.COMPLETE))
                    {
                        old_done = true;
                    }
                }
            }
            if (old_done)
            {
                //step_result[m_index].step_count += 1;

                //ResultDataWrite(step_result[m_index]);
                //ResultDataQueue.Enqueue(step_result[m_index]);  // 20250103 PC에서 XML 파일 남기지 않도록 변경 
            }
        }

        //SBC basic error 발생시 챔버 알람 추가
        if (payload.basic_error > 0)
        {
            ALARM_CODE ac = ALARM_CODE.SBC_FAIL + payload.basic_error;
            var alarms = GlobalClass.Chamber[m_index].CurrentAlarmsList();
            bool check_alarm = false;
            foreach (AlarmPack ap in alarms)
            {
                if (ap.index == (int)ac) check_alarm = true;
            }
            if (!check_alarm) GlobalClass.Chamber[m_index].AlarmAdd(ac, 0, time_t2DateTime(payload.cur.time));
        }

        GlobalClass.Chamber[m_index].Box.mnt = payload;
    }

    private void DataBaseUpdateCheck(ChamberProcessClass chamber)
    {
        if (SettingInfoClass.DataBaseUse)
        {
            var parameters = new DataInsertParams
            {
                Chamber = chamber
            };
            ThreadPool.QueueUserWorkItem(DataInsert, parameters);
        }
    }

    private class DataInsertParams
    {
        public ChamberProcessClass Chamber { get; set; }
    }

    private void DataInsert(object state)
    {
        var parameters = (DataInsertParams)state; // 매개변수 복원
        
        DateTime startTime = time_t2DateTime(parameters.Chamber.Box.mnt.st.time);
        string url = @"ftp://" + parameters.Chamber.ip_sbc + @"/run/media/mmcblk0p2/app/result/" + startTime.ToString("yyyyMMdd") + "/" + startTime.ToString("HHmmss") + ".dat";
        bool fileExists = FtpFileExists(url, "root", "root");
        bool isMagicNum = false;
        if (fileExists)
        {
            //Thread.Sleep(200);
            WriteTail tailInfo = new WriteTail();
            string step_info = string.Empty;
            byte[] fileBuffer = default;

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential("root", "root");
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                using (Stream ftpStream = response.GetResponseStream())
                using (MemoryStream ms = new MemoryStream())
                {
                    ftpStream.CopyTo(ms);
                    ms.Position = 0;

                    ms.Seek((GlobalClass.MAX_TAIL_LENGTH * -1), SeekOrigin.End);
                    byte[] tailBuffer = new byte[GlobalClass.MAX_TAIL_LENGTH];
                    int bytesRead = ms.Read(tailBuffer, 0, tailBuffer.Length);
                    tailInfo = (WriteTail)GlobalFunctionClass.ByteToStructure(tailBuffer, typeof(WriteTail));
                    // magic num tail 확인 필요 - 다른곳도 tail 쓰는곳 매칭하는거 추가 필요
                    string magic_num = new string(tailInfo.magic_number);
                    if (magic_num.CompareTo("TAIL") == 0)
                    {
                        for (int i = 0; i < tailInfo.total_step; i++)
                        {
                            Trace.WriteLine((i + 1) + "Step : " + GlobalClass.OpModeList[tailInfo.step[i].opmode]); // 여기서 에러
                            step_info += tailInfo.step[i].opmode + ",";
                        }

                        //if (parameters.IsStopCheck) step_info += "STOP,";
                        //else if (parameters.IsHeldCheck) step_info += "HELD,";

                        Trace.WriteLine("starttime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.st_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.st_time.millitm.ToString("D3"));
                        Trace.WriteLine("endtime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.end_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.end_time.millitm.ToString("D3"));

                        ms.Seek(0, SeekOrigin.Begin);

                        fileBuffer = new byte[ms.Length - GlobalClass.MAX_TAIL_LENGTH];
                        bytesRead = ms.Read(fileBuffer, 0, fileBuffer.Length);
                        isMagicNum = true;
                    }
                    else
                    {
                        Trace.WriteLine("MQTTClientClass DataInsert Magic Number Matching Fail(Magic Number : " + magic_num + ")");
                    }

                }
            }

            if (isMagicNum)
            {
                if (step_info.Length > 0) step_info = step_info.Remove(step_info.Length - 1);

                Console.WriteLine("Data inserted.(" + DateTime.Now.ToString("HH:mm:ss.fff") + ")");
                string connectString = string.Format("Server={0};Database={1};Uid ={2};Pwd={3};", "127.0.0.1", "total_result", "root", "root");
                using (MySqlConnection connection = new MySqlConnection(connectString))
                {
                    try
                    {
                        connection.Open();

                        string maxSetQuery = "SET GLOBAL max_allowed_packet=3*1024*1024*1024;";
                        MySqlCommand maxset = new MySqlCommand(maxSetQuery, connection);
                        maxset.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("An error occurred(max_allowed_packet): " + ex.Message);
                    }
                }
                using (MySqlConnection connection = new MySqlConnection(connectString))
                {
                    try
                    {
                        connection.Open();
                        string dataQuery = $"INSERT INTO data (bay_info, floor_info, step_count, step_info, start_time, end_time, data) " +
                                   $"VALUES (@bay_info, @floor_info, @step_count, @step_info, @start_time, @end_time, @data);";
                        MySqlCommand data = new MySqlCommand(dataQuery, connection);

                        data.Parameters.AddWithValue("@bay_info", parameters.Chamber.bay);
                        data.Parameters.AddWithValue("@floor_info", parameters.Chamber.floor);
                        data.Parameters.AddWithValue("@step_count", tailInfo.total_step);
                        data.Parameters.AddWithValue("@step_info", step_info);
                        data.Parameters.AddWithValue("@start_time", GlobalFunctionClass.time_t2DateTime(tailInfo.st_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.st_time.millitm.ToString("D3"));
                        data.Parameters.AddWithValue("@end_time", GlobalFunctionClass.time_t2DateTime(tailInfo.end_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.end_time.millitm.ToString("D3"));
                        data.Parameters.AddWithValue("@data", fileBuffer);
                        data.ExecuteNonQuery();
                        Console.WriteLine("Data inserted successfully.(" + DateTime.Now.ToString("HH:mm:ss.fff") + ")");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("An error occurred: " + ex.Message);
                    }
                }

            }                
        }

    }

    private bool FtpFileExists(string ftpPath, string username, string password)
    {
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpPath);
        request.Method = WebRequestMethods.Ftp.GetFileSize;
        request.Credentials = new NetworkCredential(username, password);

        try
        {
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            long fileLen = response.ContentLength;
            response.Close();


            if (fileLen > GlobalClass.MAX_TAIL_LENGTH)
            {
                return true;
            }
            else
            {
                Trace.WriteLine("Result File Length no enough(Length : " + fileLen + ")");
                return false;
            }
        }
        catch (WebException ex)
        {
            FtpWebResponse response = (FtpWebResponse)ex.Response;

            if (response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
            {
                response.Close();
                return false;
            }
            else
            {
                throw;
            }
        }
    }

    // old to new struct
    private MNTPayload ConvertMNTPayload(MNTPayload_OLD oldPayload)
    {
        MNTPayload ret = new MNTPayload();
        ret.ch_ver = new byte[GlobalClass.MAX_CHANNEL_BOARD];
        ret.smc_value = new float[GlobalClass.MAX_SMC];
        ret.fan_step = new byte[GlobalClass.MAX_FAN_CNT];
        ret.fan_fault = new byte[GlobalClass.MAX_FAN_CNT];
        ret.hv_status = new HVStatus[GlobalClass.MAX_HV_CNT];
        ret.hv_cal = new HVCal[GlobalClass.MAX_HV_CNT];
        ret.ch = new ChannelData[GlobalClass.MAX_CHANNEL];
        ret.system_temperature = new float[GlobalClass.MAX_AMBIENT_TEMP];
        ret.batttemperature = new float[GlobalClass.MAX_CHANNEL];

        ret.state = oldPayload.state;
        ret.basic_error = oldPayload.basic_error;
        ret.basic_error_channel = oldPayload.basic_error_channel;
        ret.st = oldPayload.st;
        ret.cur = oldPayload.cur;

        ret.ch_ver = oldPayload.ch_ver;
        ret.smc_value = oldPayload.smc_value;
        ret.fan_step = oldPayload.fan_step;
        ret.fan_fault = oldPayload.fan_fault;
        ret.hv_status = oldPayload.hv_status;
        ret.hv_cal = oldPayload.hv_cal;
        ret.ch = oldPayload.ch;
        
        ret.batttemperature = oldPayload.batttemperature;

        for (int i = 0; i < oldPayload.system_temperature.Length; i++)
        {
            ret.system_temperature[i] = oldPayload.system_temperature[i];
        }

        return ret;
    }


    private Task MqttClient_ApplicationMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs arg)
    {
        var topic = arg.ApplicationMessage.Topic;

        var (bay, floor) = ParsingBayFloor(topic);

        int m_index = SearchChamber(bay, floor);
        if (m_index > -1)
        {
            var chamber = GlobalClass.Chamber[m_index];
            MNTPayload payload = new MNTPayload();
            if (topic.Contains("cal"))
            {
                var cal_result_head = (CALResultHead)GlobalFunctionClass.ByteToStructure(arg.ApplicationMessage.Payload, 0, Marshal.SizeOf(new CALResultHead()), typeof(CALResultHead));
                int ch = cal_result_head.ch;
                if (ch < GlobalClass.MAX_CHANNEL)
                {
                    cal_head.ch = (byte)ch;
                    cal_head.data_type = cal_result_head.data_type;
                    cal_head.version = cal_result_head.version;
                    cal_head.state = cal_result_head.state;

                    chamber.Box.cal_head = cal_result_head;
                    switch (cal_result_head.data_type)
                    {
                        case (byte)CAL_RESULT_TYPE.CAL_RESULT_BEFORE:
                            chamber.Box.cal_before_ret[ch] = (CALRet)GlobalFunctionClass.ByteToStructure(arg.ApplicationMessage.Payload, Marshal.SizeOf(new CALResultHead()), Marshal.SizeOf(new CALRet()), typeof(CALRet));
                            break;

                        case (byte)CAL_RESULT_TYPE.CAL_RESULT_REAL:
                            {
                                var cal_realr = (CALReal_r)GlobalFunctionClass.ByteToStructure(arg.ApplicationMessage.Payload, Marshal.SizeOf(new CALResultHead()), Marshal.SizeOf(new CALReal_r()), typeof(CALReal_r));
                                byte p = cal_realr.point_index;//0~4
                                switch (cal_realr.range_index)//0: 전압,1: 충전 전류(0) ,2: 충전 전류(1) ,3: 충전 전류(2),4: 방전전류(0) ,5: 방전 전류(1) ,6: 방전 전류(2)  
                                {
                                    case (byte)CAL_REAL_RANGE_INDEX.VOLTAGE:
                                        {
                                            chamber.Box.cal_after_ret[ch].volt.ad[p] = cal_realr.ad;
                                            chamber.Box.cal_after_ret[ch].volt.ad_cnt = (byte)(Program.calSetting.rangeVolt[0].checkCPointCnt);
                                            chamber.Box.cal_after_ret[ch].volt.da[p] = cal_realr.da;
                                            chamber.Box.cal_after_ret[ch].volt.da_cnt = (byte)(Program.calSetting.rangeVolt[0].checkCPointCnt);
                                            chamber.Box.cal_after_ret[ch].volt.set[p] = (uint)(Program.calSetting.rangeVolt[0].checkCPoint[p] * 10.0f);
                                        }
                                        break;
                                    case (byte)CAL_REAL_RANGE_INDEX.CURRENT1:
                                    case (byte)CAL_REAL_RANGE_INDEX.CURRENT2:
                                    case (byte)CAL_REAL_RANGE_INDEX.CURRENT3:
                                        {
                                            int index = (cal_realr.range_index - (byte)CAL_REAL_RANGE_INDEX.CURRENT1);

                                            chamber.Box.cal_after_ret[ch].current_charge[index].ad[p] = cal_realr.ad;
                                            chamber.Box.cal_after_ret[ch].current_charge[index].ad_cnt = (byte)(Program.calSetting.rangeCurr[index].checkCPointCnt);
                                            chamber.Box.cal_after_ret[ch].current_charge[index].da[p] = cal_realr.da;
                                            chamber.Box.cal_after_ret[ch].current_charge[index].da_cnt = (byte)(Program.calSetting.rangeCurr[index].checkCPointCnt);
                                            chamber.Box.cal_after_ret[ch].current_charge[index].set[p] = (uint)(Program.calSetting.rangeCurr[index].checkCPoint[p] * 10.0f);
                                        }
                                        break;
                                    case (byte)CAL_REAL_RANGE_INDEX.CURRENT4: // discharge 1,2,3
                                    case (byte)CAL_REAL_RANGE_INDEX.CURRENT5:
                                    case (byte)CAL_REAL_RANGE_INDEX.CURRENT6:
                                        {
                                            int index = (cal_realr.range_index - (byte)CAL_REAL_RANGE_INDEX.CURRENT4);
                                            chamber.Box.cal_after_ret[ch].current_discharge[index].ad[p] = cal_realr.ad;
                                            chamber.Box.cal_after_ret[ch].current_discharge[index].ad_cnt = (byte)(Program.calSetting.rangeCurr[index].checkDcPointCnt);
                                            chamber.Box.cal_after_ret[ch].current_discharge[index].da[p] = cal_realr.da;
                                            chamber.Box.cal_after_ret[ch].current_discharge[index].da_cnt = (byte)(Program.calSetting.rangeCurr[index].checkDcPointCnt);
                                            chamber.Box.cal_after_ret[ch].current_discharge[index].set[p] = (uint)(Program.calSetting.rangeCurr[index].checkDcPoint[p] * 10.0f);
                                        }
                                        break;
                                }
                            }
                            break;
                        case (byte)CAL_RESULT_TYPE.CAL_RESULT_AFTER_CALI:
                        case (byte)CAL_RESULT_TYPE.CAL_RESULT_AFTER_CHECK:
                            chamber.Box.cal_after_ret[ch] = (CALRet)GlobalFunctionClass.ByteToStructure(arg.ApplicationMessage.Payload, Marshal.SizeOf(new CALResultHead()), Marshal.SizeOf(new CALRet()), typeof(CALRet));
                            chamber.Box.end_cal_time = DateTime.Now;
                            break;
                    }
                }

            }
            else if (topic.Contains("wire"))
            {
                chamber.Box.wire = (WireCheck)GlobalFunctionClass.ByteToStructure(arg.ApplicationMessage.Payload, typeof(WireCheck));
            }
            else if (topic.Contains("upload"))
            {
                Trace.WriteLine("Upload Receive");
                DataBaseUpdateCheck(chamber);
            }
            else
            {
                chamber.MQTTRecvCnt++;
                /*
                if(QueueClass.SBCAlarmCreate.Count>0)
                {
                    int chk = QueueClass.SBCAlarmCreate.Dequeue();
                    if(chk>0)
                    {
                        GlobalClass.Chamber[m_index].AlarmAdd(ALARM_CODE.SBC_FAIL + chk, 1, DateTime.Now);
                    }
                }*/

                byte[] decomp = Decompress(arg.ApplicationMessage.Payload);
                if (decomp[0] < 3)
                {
                    byte version = decomp[0];
                    if (version == 0x01)
                    {
                        //payload = (MNTPayload)GlobalFunctionClass.ByteToStructure(decomp, typeof(MNTPayload));
                        MNTPayload_OLD oldPayload = (MNTPayload_OLD)GlobalFunctionClass.ByteToStructure(decomp, typeof(MNTPayload_OLD));

                        // old to new struct
                        payload = ConvertMNTPayload(oldPayload);
                        //Trace.WriteLine("state : " + payload.state);
                        //start
                        StepData(payload, m_index, chamber);
                        TraceAbilityData(payload, m_index, chamber);
                        //DataBaseUpdateCheck(payload, m_index, chamber);
                        AlarmCheck(payload, m_index, chamber); // payload 최신화
                    }
                    else if (version == 0x02) // 25.01.17 선행기 Ambient온도센서 2개 추가(워터쿨링 IN/OUT 용)
                    {
                        payload = (MNTPayload)GlobalFunctionClass.ByteToStructure(decomp, typeof(MNTPayload));

                        //Trace.WriteLine("state : " + payload.state);
                        //start
                        StepData(payload, m_index, chamber);
                        TraceAbilityData(payload, m_index, chamber);
                        //DataBaseUpdateCheck(payload, m_index, chamber);
                        AlarmCheck(payload, m_index, chamber); // payload 최신화
                    }

                }

                decomp = null;
            }

            
        }
        else
        {
            Trace.WriteLine($"Chamber index not found.(bay:{bay},floor:{floor})");
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (m_MqttClient != null)
        {
            m_MqttClient.DisconnectAsync();
            m_MqttClient.Dispose();
        }
    }

    private void ResultDataWrite(ResultData data)
    {
        string st = SettingInfoClass.ResultPath + "Stage" + data.bay.ToString() + '_' + data.floor.ToString() + "\\" + data.start.ToString("yyyyMMdd");
        string path = st + "\\" + data.start.ToString("HHmmss") + ".xml";
        GlobalFunctionClass.FolderCreate(st);
        if (!File.Exists(path))
        {
            try
            {
                XmlWriterSettings xml = new XmlWriterSettings();
                XmlWriter xmlwriter = XmlWriter.Create(path);
                xml.Indent = true;
                xml.NewLineOnAttributes = true;
                xmlwriter.WriteStartDocument();
                xmlwriter.WriteStartElement("RcpInfo");
                xmlwriter.WriteElementString("TrayID", data.trayid);
                xmlwriter.WriteElementString("RcpID", data.rcpid);
                xmlwriter.WriteElementString("StartTime", data.start.ToString("yyyy-MM-dd HH:mm:ss"));
                xmlwriter.WriteElementString("EndTime", data.end.ToString("yyyy-MM-dd HH:mm:ss"));
                // 24.05.16 step 추가
                string step_str = string.Empty;
                for (int i = 0; i < data.step_count; i++)
                {
                    if (i != 0) step_str += ",";
                    step_str += (i + 1).ToString() + "." + OpModeList[data.step[i].opmode];
                }
                xmlwriter.WriteElementString("Step", step_str);
                xmlwriter.WriteElementString("ChannelData", "Time,StepNo,OpMode,Stop_Condition,Error_code,Voltage,Current,Capacity,PM_Voltage,Board_Temperature,Battery_Temperature");

                xmlwriter.WriteEndDocument();
                xmlwriter.Flush();
                xmlwriter.Close();
                Trace.WriteLine("xml save success");
            }
            catch (Exception ex)
            {
                Trace.WriteLine("xml save fail : " + ex.Message);
            }
        }
        else
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            if (data.step_count > 0)
            {
                XmlNode rcpInfoNode = doc.SelectSingleNode("/RcpInfo");
                if (rcpInfoNode != null)
                {
                    XmlNode endtime = rcpInfoNode.SelectSingleNode("EndTime");
                    endtime.InnerText = data.end.ToString("yyyy-MM-dd HH:mm:ss");

                    XmlElement stepElement = doc.CreateElement("Step" + (data.step_index).ToString());
                    int step_index = data.step_index - 1;

                    //if (step_index < 0) step_index = 0;

                    XmlElement[] ch = new XmlElement[GlobalClass.MAX_CHANNEL];
                    var step_data = data.step[step_index];
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {
                        string str = step_data.ch[i].time + "," + (step_index + 1).ToString() + "," +
                            step_data.opmode.ToString() + "," + step_data.ch[i].stop_cond.ToString() + "," +
                            step_data.ch[i].error_code.ToString() + "," + step_data.ch[i].voltage.ToString("F1") + "," +
                            step_data.ch[i].current.ToString("F1") + "," + step_data.ch[i].capacity.ToString("F1") + "," +
                            step_data.ch[i].pmvoltage.ToString("F1") + "," + step_data.ch[i].board_temp.ToString("F1") + "," +
                            step_data.ch[i].battery_temp.ToString("F1");

                        ch[i] = doc.CreateElement("Ch" + (i + 1).ToString());
                        ch[i].InnerText = str;
                        stepElement.AppendChild(ch[i]);
                    }

                    // Step 요소 추가
                    rcpInfoNode.AppendChild(stepElement);
                    // 변경된 XML 파일 저장
                    doc.Save(path);
                }
            }
        }
    }

    private void PowerEffDataWrite(int bay, int floor, DateTime st, string data)
    {
        string path = SettingInfoClass.ResultPath + "Stage" + bay.ToString() + '_' + floor.ToString() + "\\" + st.ToString("yyyyMMdd") + "\\" + "EfficiencyData_" + st.ToString("HHmmss") + ".csv";
        FileStream fs = null;
        StreamWriter sw = null;
        Encoding ec = null;
        try
        {
            bool createCheck = false;
            if (!File.Exists(path)) createCheck = true;
            fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
            ec = new UTF8Encoding(false);
            sw = new StreamWriter(fs, ec);
            if (createCheck)
            {
                string writeColumn = "InsertedDate";
                for (int i = 0; i < GlobalClass.MAX_HV_CNT; i++)
                {
                    writeColumn += ",Ch" + ((i * 8) + 1).ToString() + "_Step_num";
                    writeColumn += ",Ch" + ((i * 8) + 1).ToString() + "_Operation_mode";
                    writeColumn += ",Ch" + ((i * 8) + 1).ToString() + "_Efficiency(%)";
                }
                fs.Seek(0, SeekOrigin.End);
                sw.WriteLine(writeColumn);
            }
            else
            {
                fs.Seek(0, SeekOrigin.End);
                sw.WriteLine(data); // data는 ,로 구분
            }
            sw.Flush();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Csv Save fail : " + ex.Message);
        }
        finally
        {
            if (fs != null)
            {
                sw.Close();
                sw.Dispose();
            }
            if (sw != null)
            {
                fs.Close();
                fs.Dispose();
            }
        }
    }


    public int Client_Connect(int index, ChamberProcessClass chamber)
    {
        int ret = -1;
        try
        {
            //string topic = $"/mnt/{chamber.bay}/{chamber.floor}"; // test
            if ((chamber.ip_sbc != null) && chamber.ip_sbc.Length > 0)
            {
                if (wcc[index] != null && wcc[index].ConnectionCheck("http", chamber.ip_sbc, chamber.port_sbc))
                {
                    if (!wcc[index].Login("http", chamber.ip_sbc, chamber.port_sbc, SettingInfoClass.User_ID, SettingInfoClass.User_PASSWORD, index))
                    {
                        return -1;
                    }

                    //string topic = $"/mnt/{wcc[index].BayId}/{wcc[index].FloorId}";
                    string topic = $"/mnt/{chamber.bay}/{chamber.floor}";
                    Task.Run(async () =>
                    {
                        await SubscribeTopic(topic);
                        await SubscribeTopic(topic + "/cal");
                        await SubscribeTopic(topic + "/wire");
                        await SubscribeTopic(topic + "/upload");
                    }).Wait();

                    chamberIndex.Remove((chamber.bay, chamber.floor));
                    chamberIndex.Add((chamber.bay, chamber.floor), index);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Connection error: {ex.Message}");
            //connect_retry.Enabled = true;
        }
        return ret;
    }

    public int Client_Disconnect(int index)
    {
        int ret = -1;
        try
        {
            if (wcc[index] != null)
            {
                if ((wcc[index].BayId != "0") && (wcc[index].FloorId != "0"))
                {
                    string topic = $"/mnt/{wcc[index].BayId}/{wcc[index].FloorId}";
                    Task.Run(async () =>
                    {
                        await UnsubscribeTopic(topic);
                        await UnsubscribeTopic(topic + "/cal");
                        await UnsubscribeTopic(topic + "/wire");
                        await UnsubscribeTopic(topic + "/upload");
                    }).Wait();

                    int.TryParse(wcc[index].BayId, out int bay);
                    int.TryParse(wcc[index].FloorId, out int floor);
                    chamberIndex.Remove((bay, floor));
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ret;
    }

    public void PublishSBCAlarm(int bay, int floor, int count, AlarmInfoSBC[] alarm)
    {
        string topic = "/sbc/" + bay.ToString() + "/" + floor.ToString() + "/alarm";
        if (m_MqttClient != null)
        {
            if (m_MqttClient.IsConnected)
            {
                byte[] alarmCnt = new byte[2];
                byte[] alarmInfo = GlobalFunctionClass.StructArrayToBytes(alarm);
                byte[] sendData = new byte[alarmInfo.Length + 2];

                Array.Clear(alarmCnt, 0, alarmCnt.Length);
                alarmCnt = BitConverter.GetBytes((ushort)count);

                Array.Copy(alarmCnt, 0, sendData, 0, alarmCnt.Length);
                Array.Copy(alarmInfo, 0, sendData, 2, alarmInfo.Length);

                m_MqttClient.PublishAsync(new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(sendData)
                .WithQualityOfServiceLevel((MQTTnet.Protocol.MqttQualityOfServiceLevel)1)
                .WithRetainFlag(true)
                .Build());

                alarmCnt = null;
                alarmInfo = null;
                sendData = null;
            }
        }
    }

    public void PublishSBC(int bay, int floor, int mode, bool mode_req, bool mode_progress, int state, bool state_req, bool state_progress, bool cali_req = false)
    {
        string topic = "/sbc/" + bay.ToString() + "/" + floor.ToString();
        if (m_MqttClient != null)
        {
            if (m_MqttClient.IsConnected)
            {
                m_MqttClient.PublishAsync(new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                //.WithPayload($"{mode},{(mode_req ? "1" : "0")},{(mode_progress ? "1" : "0")}," + $"{state},{state_req},{(state_progress ? "1" : "0")}")
                .WithPayload($"{mode},{(mode_req ? "1" : "0")},{(mode_progress ? "1" : "0")}," + $"{state},{state_req},{(state_progress ? "1" : "0")},{(cali_req ? "1" : "0")}")
                .WithQualityOfServiceLevel((MQTTnet.Protocol.MqttQualityOfServiceLevel)1)
                .WithRetainFlag(true)
                .Build());
            }
        }
    }
}