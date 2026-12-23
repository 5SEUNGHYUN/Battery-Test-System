using Microsoft.AspNet.SignalR.Client;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.GlobalFunctionClass;

namespace Monitor.Signalr
{
    public class SignalrClientManager
    {
        private WebCommunicationClass wcc = null;
        private HubConnection connection = null;
        public HubConnection Connection { get { return connection; } }
        private IHubProxy proxy = null;
        public delegate void DisplayEventHandler(string message);
        public event DisplayEventHandler Displayer;

        public delegate void DisplayDynamicEventHandler(dynamic obj);
        public event DisplayDynamicEventHandler DisplayerDynamic;

        public bool ApplicationClosed = false;
        public ConnectionState ConnectionState { get { return connectionState; } }
        private ConnectionState connectionState = ConnectionState.Disconnected;
        private Queue<List<MasterSTS_RealData>> _safetyack = new Queue<List<MasterSTS_RealData>>();
        public Queue<List<MasterSTS_RealData>> SafetyAck { get { return _safetyack; } }

        public WebCommunicationClass WebCommClient
        {
            get { return wcc; }
            set { wcc = value; }
        }

        private bool isConnectedServer = false;

        private string Scheme = string.Empty;
        private string Address = string.Empty;
        private int Port = 0;

        public int MasterRealTimeDatasCnt = 0;
        public int MasterRealTimeDatasNum = 0;
        private List<CurMasterRealTimeData> _MasterRealTimeDatas = null;
        public List<CurMasterRealTimeData> MasterRealTimeDatas
        {
            get
            {
                return _MasterRealTimeDatas;
            }
        }

        public int StatusRealTimeDatasNum = 0;
        private List<CurStatusData> _StatusRealTimeDatas = null;
        public List<CurStatusData> StatusRealTimeDatas
        {
            get
            {
                return _StatusRealTimeDatas;
            }
        }

        public int ContactRealTimeDatasNum = 0;
        private List<CurContactData> _ContactRealTimeDatas = null;
        public List<CurContactData> ContactRealTimeDatas
        {
            get
            {
                return _ContactRealTimeDatas;
            }
        }


        public int MasterCurInfoDatasNum = 0;
        private MasterCurInfoData _MasterCurInfoDatas;
        public MasterCurInfoData MasterCurInfoDatas
        {
            get
            {
                return _MasterCurInfoDatas;
            }
        }

        public int AnswerBackDatasNum = 0;
        List<CurAnswerBackData> _AnswerBackDatas = null;
        public List<CurAnswerBackData> AnswerBackDatas
        {
            get
            {
                return _AnswerBackDatas;
            }
        }


        private void Connection_StateChanged(StateChange obj)
        {
            connectionState = obj.NewState;

            //if ((obj.NewState == Microsoft.AspNet.SignalR.Client.ConnectionState.Disconnected) || (obj.NewState == Microsoft.AspNet.SignalR.Client.ConnectionState.Reconnecting) || (obj.NewState == Microsoft.AspNet.SignalR.Client.ConnectionState.Connecting))
            if (obj.NewState == Microsoft.AspNet.SignalR.Client.ConnectionState.Disconnected)
            {
                ConnectionClose();
            }
            //else if (obj.NewState == Microsoft.AspNet.SignalR.Client.ConnectionState.Reconnecting) RestartConnection();
        }


        List<MasterSTS_RealData> _recvdata;
        public void RealTimeRecvMessage(List<MasterSTS_RealData> data)
        {
            //_RealDatas = data;
            //System.Diagnostics.Trace.WriteLine("signalr Message : " + DateTime.Now.ToString("HH:MM:ss.fff")) ;
            _recvdata = data.ToList();
            if (_recvdata.Count > 0)
            {
                //for(int i=0;i< data.Count;i++)

                int i = 0;
                {
                    if ((_recvdata[i].AnswerInfoCount > 0) && (_recvdata[i].AnswerBackDatas != null))
                    {
                        _AnswerBackDatas = _recvdata[i].AnswerBackDatas;
                        if (AnswerBackDatasNum > GlobalClass.MAX_DATAS_NUM_CNT) AnswerBackDatasNum = 0;
                        AnswerBackDatasNum++;
                    }
                    if (_recvdata[i].MasterInfoCount > 0)
                    {
                        MasterRealTimeDatasCnt = _recvdata[i].MasterInfoCount;
                        if (_recvdata[i].MasterRealTimeDatas != null)
                        {
                            _MasterRealTimeDatas = _recvdata[i].MasterRealTimeDatas;
                            if (MasterRealTimeDatasNum > GlobalClass.MAX_DATAS_NUM_CNT) MasterRealTimeDatasNum = 0;
                            MasterRealTimeDatasNum++;
                        }
                        if (_recvdata[i].masterCurInfoData != null)
                        {
                            //_MasterCurInfoDatas = GlobalFunctionClass.DeepCopy<MasterCurInfoData>(data[i].masterCurInfoData);
                            //Array.Copy(data[i].masterCurInfoData, _MasterCurInfoDatas,sizeof(MasterCurInfoData));
                            _MasterCurInfoDatas = _recvdata[i].masterCurInfoData;
                            if (MasterCurInfoDatasNum > GlobalClass.MAX_DATAS_NUM_CNT) MasterCurInfoDatasNum = 0;
                            MasterCurInfoDatasNum++;
                        }
                    }
                    if (_recvdata[i].ContactRealTimeDatas != null)
                    {
                        _ContactRealTimeDatas = _recvdata[i].ContactRealTimeDatas;
                        if (ContactRealTimeDatasNum > GlobalClass.MAX_DATAS_NUM_CNT) ContactRealTimeDatasNum = 0;
                        ContactRealTimeDatasNum++;
                    }
                    if (_recvdata[i].StatusRealTimeDatas != null)
                    {
                        _StatusRealTimeDatas = _recvdata[i].StatusRealTimeDatas;
                        if (StatusRealTimeDatasNum > GlobalClass.MAX_DATAS_NUM_CNT) StatusRealTimeDatasNum = 0;
                        StatusRealTimeDatasNum++;
                    }
                    if (_recvdata[i].SafetyInfoCount > 0) _safetyack.Enqueue(_recvdata);
                }
            }
            data.Clear();
            data = null;
            //GC.Collect();
            //Thread.Sleep(100);
        }

        public void ConnectionClose()
        {
            if (connection != null)
            {
                connection.StateChanged -= Connection_StateChanged;
                //if (connection.State == ConnectionState.Connected)
                {
                    connection.Stop();
                    connection.Dispose();

                    if (proxy != null)
                    {
                        proxy = null;
                    }
                }
                connection = null;
            }
        }
    }
}
