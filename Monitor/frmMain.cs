using EnsisFormation.Controls;
using Monitor.UserControls;
using Monitor.UserControls.subcontrol;
using Monitor.UserControls.StageStatus.SubControl;
using Monitor.form;
using Monitor.MES_Modules;
using Monitor.Signalr;
using Monitor.userclass;
using MQTTnet;
using MQTTnet.Server;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Renci.SshNet;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.IO.Compression;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.EquipmentClass;
using Monitor.UserControls.SearchData;
using Monitor.UserControls.ManageEquipment;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using static Monitor.userclass.GlobalClass;
using DeepL;
using System.Text;
using System.Net;
using Monitor.userclass.Chamber;
using MySql.Data.MySqlClient;
using Monitor.UserControls.Cell_ID_JasTech;

namespace Monitor
{
    delegate void add_msg();          // 디버깅 정보 출력 
    public partial class frmMain : Form
    {
        //System.Diagnostics.Trace.WriteLine("data value change:" + DateTime.Now.ToString("HH:mm:ss:fff"));

        List<PLCS7LinknetClass> _plc = new List<PLCS7LinknetClass>();

        //PLCInfo[] _bayInfo = new PLCInfo[GlobalClass.MAX_BAY_CNT];

        RecipeControl _recipe;
        BoxViewControl _boxstatus;
        SensorStatusControl _sensorstatus;
        //SettingControl _setting;
        SystemSettingControl _setting;
        FacilityManagementControl _facilitymanagement;
        FacilityManagementControl_New _facilitymanagement_new;
        DataViewControl _dataview;
        EnsisFormation.Controls.PreErrorLogControl _preerrorlog;

        DataViewControl_New _dataViewControl;

        // 23.08.21 Error Log control 추가
        Monitor.UserControls.ErrorLogControl _errorlog;


        Thread TimeThread = null;

        delegate void SetTimeCallback(string text);
        delegate void SetDateCallback(string text);

        private string startTime = string.Empty;
        private string buildTime = string.Empty;


        private string strAddMsg = null;                  // 디버깅 문자열

        public void Add_MSG(string msg)
        {
            try
            {
                this.strAddMsg = msg;
                add_msg addmsg = new add_msg(AddMSG);
                this.Invoke(addmsg);
            }
            catch { }
        }

        private void AddMSG()
        {
            try
            {
                if (this.txtDebug.TextLength > 100000)
                {
                    this.txtDebug.Select(0, 1000);
                    this.txtDebug.SelectedText = string.Empty;
                }

                this.txtDebug.AppendText(Environment.NewLine + "[" + DateTime.Now.ToString() + "] " + this.strAddMsg.TrimEnd('\r', '\n'));
                this.txtDebug.ScrollToCaret();
            }
            catch { }
        }

        #region 선행기 frmMotion

        EnsisFormation.Controls.PreMaintControl m_MaintControl;
        EnsisFormation.Controls.PreProductControl m_ProductControl;
        EnsisFormation.Controls.SettingControl m_SettingControl;
        EnsisFormation.Controls.PreErrorLogControl m_ErrorLogControl;

        private bool isTrayDetected = false;
        private bool LampOn = false;


        public static void ReadConfig()
        {
            string str;

            string strFile = SettingInfoClass.IniPath;
            string strSection;
            for (int i = 0; i < (int)AXIS.AXIS_MAX; i++)
            {
                strSection = string.Format("AXIS{0}", i);
                str = IniClass.GetIniValue(strFile, strSection, "AXIS_NAME", "Spare");
                Motion.cfgMotion[i].name = str;
                Motion.stsMotion[i].name = str;
                str = IniClass.GetIniValue(strFile, strSection, "DRIVER_TYPE", "0");
                Motion.cfgMotion[i].uDriverType = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "AXIS_NO", "0");
                Motion.cfgMotion[i].nAxisNo = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "1CYCLE_COUNT", "1");
                Motion.cfgMotion[i].dUnit = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "PULSE", "1");
                Motion.cfgMotion[i].dPulse = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "SERVO_LOGIC", "0");
                Motion.cfgMotion[i].nServo_Logic = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_LOGIC", "0");
                Motion.cfgMotion[i].nHome_Logic = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "EL_LOGIC", "0");
                Motion.cfgMotion[i].nEL_Logic = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "AL_LOGIC", "0");
                Motion.cfgMotion[i].nAL_Logic = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "ZPHASE_LOGIC", "0");
                Motion.cfgMotion[i].nZPhase_Logic = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "MOTOR_IN_MODE", "0");
                Motion.cfgMotion[i].nMotorInMode = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "MOTOR_IN_MODE_REVERSE", "0");
                Motion.cfgMotion[i].nMotorInModeReverse = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "MOTOR_OUT_MODE", "4");
                Motion.cfgMotion[i].nMotorOutMode = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_MODE", "0");
                Motion.cfgMotion[i].nHomeMode = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_OFFSET", "0");
                Motion.cfgMotion[i].dHomeOffSet = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_DIR", "0");
                Motion.cfgMotion[i].nHomeDir = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_Z_PHASE", "0");
                Motion.cfgMotion[i].nHomeZPhase = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_VEL", "5000");
                Motion.cfgMotion[i].dHomeVel = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_ACC", "100000");
                Motion.cfgMotion[i].dHomeAcc = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_DEC", "100000");
                Motion.cfgMotion[i].dHomeDec = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_REVERS", "5000");
                Motion.cfgMotion[i].dHomeReversVel = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "HOME_ESCAPE_DISTANCE", "10");
                Motion.cfgMotion[i].dHomeEscapeDistance = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "RUN_MOVE_VEL", "20000");
                Motion.cfgMotion[i].dRunMoveVel = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "RUN_MOVE_ACC", "100000");
                Motion.cfgMotion[i].dRunMoveAcc = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "RUN_MOVE_DEC", "100000");
                Motion.cfgMotion[i].dRunMoveDec = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "SW_INTERLOCK", "0");
                Motion.cfgMotion[i].nSWInterlock = Convert.ToInt32(str);
                str = IniClass.GetIniValue(strFile, strSection, "POS_MAX", "99999999");
                Motion.cfgMotion[i].dMaxPos = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "MIN_POS", "-99999999");
                Motion.cfgMotion[i].dMinPos = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "MAX_VEL", "655350");
                Motion.cfgMotion[i].dMaxVel = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "MIN_VEL", "0.1");
                Motion.cfgMotion[i].dMinVel = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "MAX_ACC", "655350");
                Motion.cfgMotion[i].dMaxAcc = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "MIN_ACC", "1");
                Motion.cfgMotion[i].dMinAcc = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "MAX_DEC", "655350");
                Motion.cfgMotion[i].dMaxDec = Convert.ToDouble(str);
                str = IniClass.GetIniValue(strFile, strSection, "MIN_DEC", "1");
                Motion.cfgMotion[i].dMinDec = Convert.ToDouble(str);
            }
            strSection = "SEQ";
            AutoMotion.ServoDelayTime = IniClass.GetIniValue(strFile, strSection, "MotionDelay", "1000");
            AutoMotion.AlignCynliderDelayTime = IniClass.GetIniValue(strFile, strSection, "AlignCylinderDelay", "1000");
            AutoMotion.TrayDetectDelayTime = IniClass.GetIniValue(strFile, strSection, "TrayDetectDelay", "1000");
            AutoMotion.ShutterDelayTime = IniClass.GetIniValue(strFile, strSection, "ShutterDelay", "1000");

            strSection = "TRAY";
            //AutoMotion.TrayMaxUp = IniClass.GetIniValue(strFile, strSection, "TrayMaxUp", 0);
            //AutoMotion.TrayMaxDown = IniClass.GetIniValue(strFile, strSection, "TrayMaxDown", 0);
            //AutoMotion.TrayJogSpeed = IniClass.GetIniValue(strFile, strSection, "TrayJogSpeed", 0);
            Motion.Tray_Up_Tick_Limit_Count = IniClass.GetIniValue(strFile, strSection, "Tray_Up_Tick_Limit_Count", 0);

            strSection = "LogPeriod";
            str = IniClass.GetIniValue(strFile, strSection, "Period", "INFINITY");
            Enum.TryParse<LogPeriod>(str, out LogPeriod selectedLogPeriod);
            GlobalClass.logPeriod = selectedLogPeriod;

            strSection = "Limit";
            str = IniClass.GetIniValue(strFile, strSection, "EmptySensor", "0");
            AutoMotion.EmptyLimitSensor = (int.Parse(str) > 0 ? true : false);
            AutoMotion.LimitHome = IniClass.GetIniValue(strFile, strSection, "Home", 0);


        }


        #endregion

        private static string Macformat(string str)
        {
            string mac = "";
            if (str != null)
            {
                char[] chrArr = str.ToCharArray();
                for (int i = 0; i < chrArr.Length; i++)
                {
                    if (i % 2 == 0)
                    {
                        mac += chrArr[i].ToString();
                    }
                    else
                    {
                        mac += chrArr[i].ToString();
                        if (i != chrArr.Length - 1)
                            mac += ":";
                    }
                }
            }
            return mac;
        }

        public frmMain()
        {
            InitializeComponent();
            txtDebug.Visible = false;
            tableLayoutPanel1.RowCount = 3;

            GlobalClass.LogPath = GlobalClass.SetPath("log");
            IniClass.IniInitValue();

            if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
                panel1.BackgroundImage = Properties.Resources.Jastech_logo;
            LogClass.LogStart();

            Array.Clear(SettingInfoClass.plcBayIndex, 0, GlobalClass.MAX_BOX_CNT);
            Array.Clear(GlobalClass.JobSetEnable, 0, GlobalClass.MAX_CHANNEL);

            startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            buildTime = getBuildDateTime().ToString("yyyy-MM-dd HH:mm:ss");

            // PLC Alarm History Folder 최신화 추가

            Motion.Initialize();
            ReadConfig();

            if (NetworkInterface.GetAllNetworkInterfaces().Length > 0)
            {
                try
                {
                    SettingInfoClass.MACAddress = Macformat(NetworkInterface.GetAllNetworkInterfaces()
                    .Where(nic => nic.OperationalStatus == OperationalStatus.Up && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    .Select(nic => nic.GetPhysicalAddress().ToString()).FirstOrDefault());
                }
                catch
                {
                    frmMessage fm = new frmMessage("GetPhysicalAddress() - Failed (Network Driver check)");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                    SettingInfoClass.MACAddress = "01:24:45:67:89:AB";
                }
            }
            else SettingInfoClass.MACAddress = "01:24:45:67:89:AB";

            for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
            {
                GlobalClass.Chamber[i] = new userclass.Chamber.ChamberProcessClass();
                if (i < SettingInfoClass.iPCAccounnts.Count)
                {
                    GlobalClass.Chamber[i].enable = SettingInfoClass.iPCAccounnts[i].enable;
                    if (SettingInfoClass.iPCAccounnts[i].station.CompareTo(STATION.Formation.ToString()) == 0)
                        GlobalClass.Chamber[i].station = STATION.Formation;
                    else if (SettingInfoClass.iPCAccounnts[i].station.CompareTo(STATION.DMC.ToString()) == 0)
                        GlobalClass.Chamber[i].station = STATION.DMC;
                    else if (SettingInfoClass.iPCAccounnts[i].station.CompareTo(STATION.Manual.ToString()) == 0)
                        GlobalClass.Chamber[i].station = STATION.Manual;
                    else if (SettingInfoClass.iPCAccounnts[i].station.CompareTo(STATION.Storge.ToString()) == 0)
                        GlobalClass.Chamber[i].station = STATION.Storge;
                    else GlobalClass.Chamber[i].station = STATION.Formation;
                    switch (GlobalClass.Chamber[i].station)
                    {
                        case STATION.Formation:
                            {
                                GlobalClass.Chamber[i].ip_sbc = SettingInfoClass.iPCAccounnts[i].sbc_ip;
                                GlobalClass.Chamber[i].port_sbc = 7900;

                                // test
                                //string[] sp = SettingInfoClass.iPCAccounnts[i].bayfloor.Split('-');
                                //int bay = 0, floor = 0;
                                //if (int.TryParse(sp[0], out bay))
                                //    GlobalClass.Chamber[i].bay = bay;
                                //if (int.TryParse(sp[1], out floor))
                                //    GlobalClass.Chamber[i].floor = floor;
                            }
                            break;
                        default:
                            {
                                // test
                                //GlobalClass.Chamber[i].ip_sbc = SettingInfoClass.iPCAccounnts[i].sbc_ip;
                                //GlobalClass.Chamber[i].port_sbc = 7900;

                                string[] sp = SettingInfoClass.iPCAccounnts[i].bayfloor.Split('-');
                                int bay = 0, floor = 0;
                                if (int.TryParse(sp[0], out bay))
                                    GlobalClass.Chamber[i].bay = bay;
                                if (int.TryParse(sp[1], out floor))
                                    GlobalClass.Chamber[i].floor = floor;
                            }
                            break;
                    }
                    GlobalClass.Chamber[i].ip_plc = SettingInfoClass.iPCAccounnts[i].plc_ip;
                }
                else
                {
                    GlobalClass.Chamber[i].enable = false;
                    GlobalClass.Chamber[i].port_sbc = 7900;
                }
                GlobalClass.Chamber[i].ProcStart();
            }
            if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
            {
                PreTimerStatus.Enabled = true;
            }
            else
            {
                labelMode.Visible = false;
                lblMode.Visible = false;
            }

            timerStatus.Enabled = true;

            LogClass.LogStart();
            _setting = new SystemSettingControl(this);
        }

        #region 선행기

        MODE CurrentMode = MODE.NULL;
        MODE OldMode = MODE.NULL;
        int m_iAxis = 0; // PlcControl.cs에서 가져옴
        bool isEmgStopRunning = false;
        bool error_inval = false;
        private void PreTimerStatus_Tick(object sender, EventArgs e)
        {
            if (QueueClass.ErrorMessage.Count > 0)
            {
                string str = QueueClass.ErrorMessage.Dequeue();
                //MessageBox.Show(str, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                Add_MSG(str);
                if (!error_inval)
                {
                    frmError FrmError = new frmError();
                    FrmError.lblError.Text = str;
                    FrmError.Show();
                    //activateForm(FrmError);
                    error_inval = true;
                }
                Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 1);
                Motion.SetDO(OUTPUT.OUT_BUZZER4, 1);
            }
            if (QueueClass.ErrorMessage.Count == 0) error_inval = false;

            //    if (Motion.stsIn[(int)INPUT.IN_MODE_MANUAL].on)
            //{
            //    //OldMode = (MODE)Enum.Parse(typeof(MODE), labelMode.Text);
            //    if (!Enum.TryParse(labelMode.Text, out OldMode))    // 2025.02.11 선행기 - 스웨덴어 변경 시 모드 스웨던어로 Parse 안되어서 수정
            //    {
            //        OldMode = MODE.NULL;
            //    }
            //    CurrentMode = MODE.MANUAL;

            //}
            //else if (Motion.stsIn[(int)INPUT.IN_MODE_PRODUCT].on)
            //{
            //    //OldMode = (MODE)Enum.Parse(typeof(MODE), labelMode.Text);
            //    if (!Enum.TryParse(labelMode.Text, out OldMode))
            //    {
            //        OldMode = MODE.NULL;
            //    }
            //    CurrentMode = MODE.PRODUCT;
            //}
            //else
            //{
            //OldMode = (MODE)Enum.Parse(typeof(MODE), labelMode.Text);
            if (!Enum.TryParse(labelMode.Text, out OldMode))
            {
                OldMode = MODE.NULL;
            }
            CurrentMode = MODE.MAINT;
            //}

            if (OldMode != CurrentMode)
            {
                labelMode.Text = CurrentMode.ToString();
                OldMode = CurrentMode;
            }
            if (!Motion.stsIn[(int)INPUT.IN_EMS_CONTACT1].on && !isEmgStopRunning)
            {
                isEmgStopRunning = true;
                //QueueClass.EmergencyStop.Enqueue(true); //ems 접점 미결정으로 인해 임시 주석처리
            }
            //if (Motion.stsIn[(int)INPUT.IN_RESET].on)           // 지그부 Reset 버튼으로 눌렀을 경우
            //{
            //    //Motion.stsIn[(int)INPUT.IN_RESET].on = false;
            //    isEmgStopRunning = false;
            //    Motion.AlarmReset(m_iAxis);
            //    GlobalFunctionClass.StopLampBlink(LAMPCOLOR.RED);
            //    GlobalFunctionClass.StopLampBlink(LAMPCOLOR.YELLOW);
            //}

            if ((Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DETECT_CHECK].on && !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DIRECTION_CHECK].on) && !isTrayDetected)
            {
                isTrayDetected = true;
                //GlobalFunctionClass.StartLampBlink(LAMPCOLOR.GREEN); //임시제거
            }
            if (!Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DETECT_CHECK].on && !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DIRECTION_CHECK].on && isTrayDetected) // 이 줄에서의 isTrayDetected는 무한반복 없애기 용도로 사용함(로직과 무관)
            {
                isTrayDetected = false;
                //GlobalFunctionClass.StopLampBlink(LAMPCOLOR.GREEN);
            }

            if (GlobalFunctionClass.BlinkLampList.Count > 0)
                timerBlinkLamp.Enabled = true;
            else
                timerBlinkLamp.Enabled = false;

        }
#if false
        bool activateFormExist = false;

        private void activateForm(Form activateForm)
        {
            if (activateFormExist == false)
            {
                activateFormExist = true;
                activateForm.Show();
                activateForm.TopMost = true; // 해당 폼을 맨 위로

                activateForm.FormClosing += formClosingEvent;
            }
        }
        private void formClosingEvent(object sender, EventArgs e)
        {
            activateFormExist = false;
        }
#endif
        int HourCount = 0;
        private void timerBlinkLamp_Tick(object sender, EventArgs e)
        {
            if (!LampOn)
            {
                LampOn = true;
                foreach (LAMPCOLOR col in GlobalFunctionClass.BlinkLampList.ToList())
                {
                    string str = "OUT_TOWERLAMP_" + col.ToString();
                    OUTPUT Color = (OUTPUT)Enum.Parse(typeof(OUTPUT), str);
                    Motion.SetDO(Color, 1);

                }
            }
            else
            {
                LampOn = false;
                foreach (LAMPCOLOR col in GlobalFunctionClass.BlinkLampList.ToList())
                {
                    string str = "OUT_TOWERLAMP_" + col.ToString();
                    OUTPUT Color = (OUTPUT)Enum.Parse(typeof(OUTPUT), str);
                    Motion.SetDO(Color, 0);
                }
            }
        }
        #endregion

        #region MQTT Broker
        // 23.07.04 MQTT Broker 추가 - 1개만 생성하면 됨 (Class 내부 x)
        private int m_port = 1884;

        public void Process_Broker_Disconnect()
        {
            Process[] processList = Process.GetProcessesByName("MonitorMQTTBroker");
            try
            {
                if (processList.Length > 0)
                {
                    for (int i = 0; i < processList.Length; i++)
                        processList[i].Kill();
                }
                Trace.WriteLine("Process Broker Disconnect Complete");
            }
            catch
            {
                Trace.WriteLine("Process Broker Disconnect Fail");
            }
            processList = null;
        }
        public void Process_Broker_Connect()
        {
#if false // 기존 - 관리자 권한으로 실행
            Process ps = new Process();
            ps.StartInfo.Verb = "runas";
            ps.StartInfo.FileName = SettingInfoClass.LocalPath + @"\MonitorMQTTBroker.exe";
            try
            {
                ps.Start();
                ps.WaitForExit(1000);
            }
            catch
            {
                LogClass.LogAdd("Monitor Broker Start error! There is no excution module to run!", HISTORY_LEVEL.LOW);
            }
            ps.Dispose();
#else // 신규 - 관리자 권한으로 1번 실행 후 일반실행
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string companyAppPath = Path.Combine(appDataPath, "LadyBug");
            string flagFilePath = Path.Combine(companyAppPath, "admin_run1.flag");

            Directory.CreateDirectory(companyAppPath);
            Process ps = new Process();

            try
            {
                ps.StartInfo.FileName = SettingInfoClass.LocalPath + @"\MonitorMQTTBroker.exe";

                if (!File.Exists(flagFilePath))
                {
                    ps.StartInfo.Verb = "runas";
                    ps.Start();
                    ps.WaitForExit(1000);
                    File.Create(flagFilePath).Dispose();
                }
                else
                {
                    ps.Start();
                    ps.WaitForExit(1000);
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd($"Monitor Broker Start error! {ex.Message}", HISTORY_LEVEL.LOW);
            }
            finally
            {
                ps.Dispose();
            }
#endif
        }
        private async Task<MqttServer> MqttBroker()
        {
            MqttServerOptionsBuilder options = new MqttServerOptionsBuilder()
                                                 .WithDefaultEndpoint()
                                                 .WithDefaultEndpointPort(m_port); // I know this is the default, but if port number isn't 1883 I would specify it here

            MqttServer mqttServer = new MqttFactory().CreateMqttServer(options.Build());

            // 23.07.04 broker 쪽에서 메시지 처리할거아니면 필요 없을 듯 - 주석처리
            //mqttServer.ValidatingConnectionAsync += MqttServer_ValidatingConnectionAsync;
            //mqttServer.InterceptingPublishAsync += MqttServer_InterceptingPublishAsync;

            await mqttServer.StartAsync();
            return mqttServer;
        }

#endregion

#region PLC(S7) & SBC(MQTT)
        HashSet<string> connectedIPs = new HashSet<string>();
        public void PLC_Connect()
        {

            HashSet<string> IPs = new HashSet<string>();
            HashSet<string> removeIPs = new HashSet<string>();
            for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
            {
                if (GlobalClass.Chamber[i].enable)
                {
                    var ip = GlobalClass.Chamber[i].ip_plc;
                    if (!IPs.Contains(ip)) IPs.Add(ip);
                }
            }
            if (connectedIPs.Count > 0)
            {
                foreach (string ip in connectedIPs)
                {
                    if (!IPs.Contains(ip))
                    {
                        removeIPs.Add(ip);

                        foreach (PLCS7LinknetClass plc in _plc)
                        {
                            if (plc.GetIp.CompareTo(ip) == 0)
                            {
                                plc.Disconnect();
                                break;
                            }
                        }
                    }
                }
            }

            foreach (string ip in removeIPs)
            {
                connectedIPs.Remove(ip);
            }
            removeIPs.Clear();

            for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
            {
                if (GlobalClass.Chamber[i].enable && (GlobalClass.Chamber[i].ip_plc.Length > 0))
                {
                    var ip = GlobalClass.Chamber[i].ip_plc;
                    // 현재 연결된 IP가 14개 미만이거나, 이미 연결된 IP일 경우
                    if (connectedIPs.Count < GlobalClass.MAX_BAY_CNT)
                    {
                        // 중복된 IP가 아닌 경우에만 연결 추가
                        if (!connectedIPs.Contains(ip))
                        {
                            connectedIPs.Add(ip);
                            _plc.Add(new PLCS7LinknetClass(ip, SettingInfoClass.rack, SettingInfoClass.slot));
                            //_bayInfo[i].connect = BAY_CONNECT_STATE.CONNECTED;
                            GlobalClass.Chamber[i].plc_client = _plc[_plc.Count - 1];
                            Add_MSG($"IP 연결됨: {ip}");
                        }
                        else
                        {
                            foreach (PLCS7LinknetClass plc in _plc)
                            {
                                if (plc.GetIp.CompareTo(ip) == 0)
                                {
                                    GlobalClass.Chamber[i].plc_client = plc;
                                    break;
                                }
                            }
                            Add_MSG($"이미 연결된 IP: {ip}");
                        }
                    }
                    else
                    {
                        Add_MSG($"PLC Bay 최대 연결 수 초과로 {ip} 연결 실패");
                    }
                }
            }
        }

        public void MQTT_Connect(bool first_connect)
        {
            try
            {
                if (GlobalClass.mqtt_client != null) GlobalClass.mqtt_client.KeepAliveCheckStop();

                for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
                {
                    if (GlobalClass.Chamber[i].box_client != null)
                    {
                        GlobalClass.Chamber[i].box_client.Client_Disconnect(i);
                        GlobalClass.Chamber[i].bay = 0;
                        GlobalClass.Chamber[i].floor = 0;
                    }
                    GlobalClass.Chamber[i].sbc_connected = false;
                }

                // 23.07.04 MQTT Broker 추가 - 1개만 생성하면 됨
                // 23.11.14 Monitoring에서 Broker 필요한지?
                if (first_connect && !SettingInfoClass.MonitoringEnable)
                {
                    //Broker_Disconnect();
                    //Broker_Connect();
                    // broker 분리
                    Process_Broker_Disconnect();
                    Process_Broker_Connect();
                    GlobalFunctionClass.Delay(100);
                }
                if (GlobalClass.mqtt_client == null)
                {
                    if (SettingInfoClass.MonitoringEnable) GlobalClass.mqtt_client = new MQTTClientClass(SettingInfoClass.MonitoringBrokerIP, m_port, SettingInfoClass.AutoDownCount); // BrokerIP 따로 설정
                    else GlobalClass.mqtt_client = new MQTTClientClass("localhost", m_port, SettingInfoClass.AutoDownCount); // BrokerIP 따로 설정
                }
                //System.Diagnostics.Trace.WriteLine("MQTT_Connect Start (" + DateTime.Now.ToString("HH:mm:ss.fff") + ")");
                if (SettingInfoClass.MonitoringEnable) // 23.11.14 Cloud PC말고 Monitoring PC로 접속 시
                {
                    // webrequest(restapi) 도 연결하는건지?
                    for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                    {
                        string scheme = "http";

                        if (GlobalClass.Chamber[i].enable && (GlobalClass.Chamber[i].ip_sbc != null) && (GlobalClass.Chamber[i].ip_sbc.Length > 0))
                        {
                            if (GlobalClass.Chamber[i].box_client == null)
                            {
                                GlobalClass.Chamber[i].box_client = GlobalClass.mqtt_client;
                            }
                            if (SettingInfoClass.SBCConnectEnable)
                            {
                                if (GlobalClass.Chamber[i].box_client.Client_Connect(i, GlobalClass.Chamber[i]) > 0)
                                {
                                    GlobalClass.Chamber[i].sbc_connected = true;
                                }
                                else GlobalClass.Chamber[i].sbc_connected = false;
                            }
                            else GlobalClass.Chamber[i].sbc_connected = false;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                    {
                        string scheme = "http";
                        if (GlobalClass.Chamber[i].enable && (GlobalClass.Chamber[i].ip_sbc != null) && (GlobalClass.Chamber[i].ip_sbc.Length > 0))
                        {
                            if (GlobalClass.Chamber[i].box_client == null) GlobalClass.Chamber[i].box_client = GlobalClass.mqtt_client;

                            if (SettingInfoClass.SBCConnectEnable)
                            {
                                if (GlobalClass.Chamber[i].box_client.Client_Connect(i, GlobalClass.Chamber[i]) > 0)
                                {
                                    GlobalClass.Chamber[i].sbc_connected = true;

                                    LoadBackupDataXml(i); // 24.09.26 MES, FMS Data Load - yth
                                }
                                else GlobalClass.Chamber[i].sbc_connected = false;
                            }
                            else GlobalClass.Chamber[i].sbc_connected = false;
                        }

                    }
                    //System.Diagnostics.Trace.WriteLine("MQTT_Connect End (" + DateTime.Now.ToString("HH:mm:ss.fff") + ")");
                }

                GlobalClass.mqtt_client.KeepAliveCheckStart();
                // 23.05.08 task test 용 주석 처리
                timerSafetyCheck.Enabled = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("MQTT_Connect Function Exception :" + ex.Message);
            }
            finally
            {
                timerSafetyCheck.Enabled = true;
            }
            //System.Diagnostics.Trace.WriteLine("MQTT_Connect End (" + DateTime.Now.ToString("HH:mm:ss.fff") + ")");
        }



#endregion

        private bool already_login = false;
        public void LoginSuccess()
        {
            tableLayoutPanel1.Visible = true;
            if (!already_login)
            {
                // 23.11.15 test
                if (SettingInfoClass.PLCConnectEnable) PLC_Connect();
                try
                {
                    MQTT_Connect(true);
                }
                catch { }
            }

            // 23.05.25 setting control bay, floor value edit
            already_login = true;

            labelLoginIDName.Text = SettingInfoClass.User_ID;
            lbGrade.Text = SettingInfoClass.User_ID + "(" + SettingInfoClass.User_Grade + ")";
            // Grade 별 권한 설정
            UserAccountGrade grade = GlobalClass.UserAccountGradeInfo.FirstOrDefault(g => g.Name == SettingInfoClass.User_Grade);
            if (!grade.Equals(default(UserAccountGrade)))
            {
                // stage status
                btnStageStatus.Enabled = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.STAGE_STATUS];
                btnSearchData.Enabled = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.DATA_VIEW];
                btnRecipeEdit.Enabled = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RECIPE_EDIT];
                btnErrorLog.Enabled = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ERROR_LOG];
                btnManageEquipment.Enabled = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.EQUIPMENT_MANAGEMENT];
                btnSystem.Enabled = grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.SETTING];

                // equipment management
                //_facilitymanagement.AccountEnable((int)ACCOUNT_GRADE_OBJECT.CALIBRATION, grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CALIBRATION]);
                //_facilitymanagement.AccountEnable((int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL, grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL]);
                _facilitymanagement_new.AccountEnable((int)ACCOUNT_GRADE_OBJECT.CALIBRATION, grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CALIBRATION]);
                _facilitymanagement_new.AccountEnable((int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL, grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL]);
                _setting.AccountEnable((int)ACCOUNT_GRADE_OBJECT.ACCOUNT, grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.ACCOUNT]);
                _dataview.AccountEnable((int)ACCOUNT_GRADE_OBJECT.RESULT_DATA, grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.RESULT_DATA]);
                _dataview.AccountEnable((int)ACCOUNT_GRADE_OBJECT.CONTACT_DATA, grade.UsedObject[(int)ACCOUNT_GRADE_OBJECT.CONTACT_DATA]);

            }
        }

        FMSConnectionClass fms;
        MESConnectionClass mes;
        private void frmMain_Load(object sender, EventArgs e)
        {
            Version version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            string simpleVersion = $"{version.Minor}.{version.Build}.{version.Revision}"; // Major.Minor.Build.Revision 순임
            lbVersion.Text = "Version " + simpleVersion;
            lbBuildDate.Text = "Build Date : " + buildTime;
            lbStartDate.Text = "Start Date : " + startTime;

            DriveInfo[] allDrives = DriveInfo.GetDrives();//정보를 배열에 저장.
            List<string> drivename = new List<string>();
            for (int i = 65; i <= 90; i++)
            {
                drivename.Add(Convert.ToChar(i).ToString());
            }
            foreach (DriveInfo drive in allDrives)
            {
                drivename.Remove(drive.Name.Replace(":\\", string.Empty));
            }
            allDrives = null;
            SettingInfoClass.ShareDrive = drivename.Last();
            drivename.Clear();
            drivename = null;
            System.Diagnostics.Trace.WriteLine(this.Text + " Program Start");
            LogClass.LogAdd(this.Text + " Program Start" + lbVersion.Text, HISTORY_LEVEL.HIGH);
            //IniClass.IniInitValue();
            //LogClass.LogStart();

#region 배너 컨트롤

            _recipe = new RecipeControl(this);
            _recipe.SuspendLayout();
            _recipe.Visible = false;
            _recipe.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_recipe, 0, 2);

            _dataViewControl = new DataViewControl_New();
            _dataViewControl.SuspendLayout();
            _dataViewControl.Visible = false;
            _dataViewControl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_dataViewControl, 0, 2);


            _boxstatus = new BoxViewControl(this);
            _boxstatus.SuspendLayout();
            _boxstatus.Visible = false;
            _boxstatus.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_boxstatus, 0, 2);

            _sensorstatus = new SensorStatusControl();
            _sensorstatus.SuspendLayout();
            _sensorstatus.Visible = false;
            _sensorstatus.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_sensorstatus, 0, 2);


            _setting.SuspendLayout();
            _setting.Visible = false;
            _setting.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_setting, 0, 2);

            _errorlog = new Monitor.UserControls.ErrorLogControl(this);
            _errorlog.SuspendLayout();
            _errorlog.Visible = false;
            _errorlog.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_errorlog, 0, 2);

            _preerrorlog = new EnsisFormation.Controls.PreErrorLogControl();
            _preerrorlog.SuspendLayout();
            _preerrorlog.Visible = false;
            _preerrorlog.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_preerrorlog, 0, 2);

            _facilitymanagement = new FacilityManagementControl(this);
            _facilitymanagement.SuspendLayout();
            _facilitymanagement.Visible = false;
            _facilitymanagement.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_facilitymanagement, 0, 2);

            _facilitymanagement_new = new FacilityManagementControl_New(this);
            _facilitymanagement_new.SuspendLayout();
            _facilitymanagement_new.Visible = false;
            _facilitymanagement_new.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_facilitymanagement_new, 0, 2);

            _dataview = new DataViewControl(this);
            _dataview.SuspendLayout();
            _dataview.Visible = false;
            _dataview.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_dataview, 0, 2);

            TimeThread = new Thread(new ThreadStart(this.SystemTimeThread));
            TimeThread.IsBackground = true;
            TimeThread.Start();

            //AlarmTask = new Task(AlarmCheckTask);
            //AlarmTask.Start();

#endregion
#region 언어 설정
            if (SettingInfoClass.LANG.CompareTo("en") == 0) pbGB_Click(pbGB, null);
            else if (SettingInfoClass.LANG.CompareTo("ko") == 0) pbGB_Click(pbKR, null);
            else if (SettingInfoClass.LANG.CompareTo("sv") == 0) pbGB_Click(pbSE, null);
#endregion

#region 로그인
#if true
            //if(!GlobalClass.TESTMODE)
            {
                tableLayoutPanel1.Visible = false;
            }
#else
            //IPCConnect();

#endif
#endregion

            // 23.05.24 FMS 추가
            // 23.09.22 FMS 수정 - 추 후 테스트 시 풀기
            // 23.10.12 MES Test 완료 - holder인증, rcp info
            MESConnect();
            FMSConnect();

            //Menu_Click(btnMeasureData, null);
            //Menu_Click(btnStageStatus, null);
            Menu_Click(btnStageStatus, null);


            _recipe.ResumeLayout();
            _boxstatus.ResumeLayout();
            _sensorstatus.ResumeLayout();
            //_chartview.ResumeLayout();
            _setting.ResumeLayout();
            _errorlog.ResumeLayout();
            _facilitymanagement.ResumeLayout();
            _facilitymanagement_new.ResumeLayout();
            _dataview.ResumeLayout();
            _preerrorlog.ResumeLayout();
            _dataViewControl.ResumeLayout();

            frmLogin loginForm = new frmLogin();
            loginForm.ShowDialog();
            // 로그인 성공 시 MainForm 보이기
            if (loginForm.DialogResult == DialogResult.OK)
            {
                this.Show();
                LoginSuccess();
            }
            else
            {
                this.Close();// Application.Exit();
            }

            /*
            var task = Task.Run(async () => await runTranslator("Hello, World!!", LanguageCode.English, LanguageCode.Korean));
            task.Wait();  // 기다림. 이거 없으면 코드 계속 실행
            MessageBox.Show(task.Result);*/
        }


        private void frmMain_Shown(object sender, EventArgs e)
        {
            /*
            tableLayoutPanel1.Visible = false;
            _login = new LoginControl(this);
            this.Controls.Add(_login);
            _login.Dock = DockStyle.Fill;
            */
        }

        public void FMSConnect()
        {
            if (SettingInfoClass.FMS_ENABLE)
            {
                if (fms != null)
                {
                    fms.Dispose();
                    fms = null;
                }
                fms = new FMSConnectionClass();
            }
        }

        public void MESConnect()
        {
            if (SettingInfoClass.MES_ENABLE)
            {
                if (mes != null)
                {
                    mes.Dispose();
                    mes = null;
                }
                mes = new MESConnectionClass();
            }
        }

#region thread timer
        private void SetTime(string text)
        {
            // InvokeRequired required compares the thread ID of the
            // calling thread to the thread ID of the creating thread.
            // If these threads are different, it returns true.
            if (this.lableSystemTime.InvokeRequired)
            {
                SetTimeCallback d = new SetTimeCallback(SetTime);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.lableSystemTime.Text = text;
            }
        }
        private void SetDate(string text)
        {
            // InvokeRequired required compares the thread ID of the
            // calling thread to the thread ID of the creating thread.
            // If these threads are different, it returns true.
            if (this.lableSystemDate.InvokeRequired)
            {
                SetDateCallback d = new SetDateCallback(SetDate);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.lableSystemDate.Text = text;
            }
        }

        private void SystemTimeThread()
        {
            while (true)
            {
                try
                {
                    SetDate(DateTime.Now.ToString("yyyy/MM/dd"));
                    CultureInfo culture;
                    if (SettingInfoClass.LANG.CompareTo("ko") == 0) culture = new CultureInfo("ko-KR");
                    else culture = new CultureInfo("en-US");
                    SetTime(DateTime.Now.ToString("HH:mm:ss tt", culture));
                    culture = null;

                    // 24.03.18 자정에 로그 폴더 정리 - 삭제 및 날짜폴더생성
                    if ((DateTime.Now.Hour == 0) && (DateTime.Now.Minute == 0) && (DateTime.Now.Second == 0))
                    {
                        LogClass.LogPeriodSummery(SettingInfoClass.LogPeriodValue);
                    }
                }
                catch { }
                Thread.Sleep(1000);
            }
        }
#endregion

        bool toggle = false; // false:boxstatus,true:statestatus
        bool page_change = false;
        int current_button = 0;
        private void Menu_Click(object sender, EventArgs e)
        {
            _recipe.SuspendLayout();
            _boxstatus.SuspendLayout();
            _sensorstatus.SuspendLayout();
            _setting.SuspendLayout();
            _errorlog.SuspendLayout();
            _facilitymanagement.SuspendLayout();
            _facilitymanagement_new.SuspendLayout();
            _dataview.SuspendLayout();
            _dataViewControl.SuspendLayout();

            Button b = sender as Button;
            btnSearchData.BackColor = Color.White;
            btnRecipeEdit.BackColor = Color.White;
            btnManageEquipment.BackColor = Color.White;
            btnStageStatus.BackColor = Color.White;
            btnErrorLog.BackColor = Color.White;
            btnSystem.BackColor = Color.White;

            btnSearchData.ForeColor = GlobalClass.COLOR_BANNER;
            btnRecipeEdit.ForeColor = GlobalClass.COLOR_BANNER;
            btnManageEquipment.ForeColor = GlobalClass.COLOR_BANNER;
            btnStageStatus.ForeColor = GlobalClass.COLOR_BANNER;
            btnErrorLog.ForeColor = GlobalClass.COLOR_BANNER;
            btnSystem.ForeColor = GlobalClass.COLOR_BANNER;
            //toggle
            b.BackColor = Color.MediumTurquoise;
            b.ForeColor = GlobalClass.COLOR_BACKGROUND;

            switch (b.Name)
            {
                case nameof(btnStageStatus):
                    _dataview.Visible = false;
                    _recipe.Visible = false;
                    _facilitymanagement.Visible = false;
                    _facilitymanagement_new.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_Off();
                    _errorlog.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_On();
                    //_chartview.Visible = false;
                    _setting.Visible = false;
                    _facilitymanagement.RefreshScreen = false;
                    _facilitymanagement_new.RefreshScreen = false;
                    _setting.RefreshScreen = false;
                    _preerrorlog.Visible = false;
                    _dataViewControl.Visible = false;
                    if (current_button < 1 && e != null)
                    {
                        toggle = false;
                        current_button = 0;
                    }
                    // 24.01.12 무조건 boxstatus로 표시 - PNE 표준화
                    //_boxstatus.Visible = true;
                    //_sensorstatus.Visible = false;
                    if (page_change)
                    {
                        page_change = false;
                        _boxstatus.Visible = false;
                        _sensorstatus.Visible = true;
                        toggle = true;
                    }
                    else
                    {
                        if (toggle)
                        {
                            //toggle = false;
                            _boxstatus.Visible = false;
                            _sensorstatus.Visible = true;
                        }
                        else
                        {
                            _sensorstatus.Visible = true;
                            _boxstatus.Visible = false; //250422 선행기는 제거 후 양산시에 다시 원복예정, 제이스텍 요청
                        }
                    }
                    current_button = 0;
                    break;
                case nameof(btnSearchData):
                    _recipe.Visible = false;
                    _facilitymanagement.Visible = false;
                    _facilitymanagement_new.Visible = false;
                    _sensorstatus.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_Off();
                    _errorlog.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_On();
                    //_chartview.Visible = true;
                    _setting.Visible = false;
                    _boxstatus.Visible = false;
                    //_dataview.Visible = true;
                    current_button = 1;
                    _facilitymanagement.RefreshScreen = false;
                    _facilitymanagement_new.RefreshScreen = false;
                    _setting.RefreshScreen = false;
                    _preerrorlog.Visible = false;

                    _dataViewControl.Visible = true;
                    break;
                case nameof(btnRecipeEdit):
                    _dataview.Visible = false;
                    _facilitymanagement.Visible = false;
                    _facilitymanagement_new.Visible = false;
                    _sensorstatus.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_Off();
                    _errorlog.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_On();
                    //_chartview.Visible = false;
                    _setting.Visible = false;
                    _boxstatus.Visible = false;
                    _recipe.Visible = true;
                    current_button = 2;
                    _facilitymanagement.RefreshScreen = false;
                    _facilitymanagement_new.RefreshScreen = false;
                    _setting.RefreshScreen = false;
                    _preerrorlog.Visible = false;
                    _dataViewControl.Visible = false;
                    break;
                case nameof(btnErrorLog):
                    _dataview.Visible = false;
                    _recipe.Visible = false;
                    _facilitymanagement.Visible = false;
                    _facilitymanagement_new.Visible = false;
                    _sensorstatus.Visible = false;
                    //_chartview.Visible = false;
                    _setting.Visible = false;
                    _boxstatus.Visible = false;
                    current_button = 3;
                    _facilitymanagement.RefreshScreen = false;
                    _facilitymanagement_new.RefreshScreen = false;
                    _setting.RefreshScreen = false;
                    _errorlog.Dgv_Virtual_Mode_Off();
                    _errorlog.Visible = true;
                    _errorlog.Dgv_Virtual_Mode_On();
                    _dataViewControl.Visible = false;
                    //_preerrorlog.Visible = true;

                    break;
                case nameof(btnManageEquipment):
                    _dataview.Visible = false;
                    _recipe.Visible = false;
                    _sensorstatus.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_Off();
                    _errorlog.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_On();
                    //_chartview.Visible = false;
                    _setting.Visible = false;
                    _boxstatus.Visible = false;
                    if (current_button == 4 && e != null)
                    {
                        //_facilitymanagement.MenuChage(false, 0, 0, false, (int)PageIndex.StageStatus, 0, false, DateTime.Now, string.Empty);
                        _facilitymanagement_new.MenuChage(false, 0, 0, false, (int)PageIndex.StageStatus, 0, false, DateTime.Now, string.Empty);
                    }
                    //_facilitymanagement.Visible = true;
                    _facilitymanagement_new.Visible = true;
                    current_button = 4;
                    //_facilitymanagement.RefreshScreen = true;
                    _facilitymanagement_new.RefreshScreen = true;
                    _setting.RefreshScreen = false;
                    _preerrorlog.Visible = false;
                    _dataViewControl.Visible = false;
                    break;
                case nameof(btnSystem):
                    _dataview.Visible = false;
                    _recipe.Visible = false;
                    _facilitymanagement.Visible = false;
                    _facilitymanagement_new.Visible = false;

                    _sensorstatus.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_Off();
                    _errorlog.Visible = false;
                    _errorlog.Dgv_Virtual_Mode_On();
                    //_chartview.Visible = false;
                    _boxstatus.Visible = false;
                    _setting.Visible = true;
                    current_button = 5;
                    _facilitymanagement.RefreshScreen = false;
                    _facilitymanagement_new.RefreshScreen = false;
                    _setting.RefreshScreen = true;
                    _preerrorlog.Visible = false;
                    _dataViewControl.Visible = false;
                    break;
            }
            _recipe.ResumeLayout();
            _boxstatus.ResumeLayout();
            _sensorstatus.ResumeLayout();
            _setting.ResumeLayout();
            _errorlog.ResumeLayout();
            _facilitymanagement.ResumeLayout();
            _facilitymanagement_new.ResumeLayout();
            _dataview.ResumeLayout();
            _dataViewControl.ResumeLayout();
        }


        public void Menu_Change(bool stagestatus, int col, int row, bool boxviewcontrolCall, int pageIndex, int subpageIndex, bool dataview, DateTime viewdate, string viewfilename)
        {
            switch (pageIndex)
            {
                case (int)PageIndex.StageStatus:
                    {
                        page_change = stagestatus;
                        Menu_Click(btnStageStatus, null);

                        switch (subpageIndex)
                        {
                            case (int)StageSubPageIndex.RealChannel:
                                _sensorstatus.Select(SENSOR_STATUS.REALTIME_CHANNEL);
                                break;
                            case (int)StageSubPageIndex.Operation:
                                _sensorstatus.Select(SENSOR_STATUS.OPERATE_EQUIPMENT);
                                break;
                            case (int)StageSubPageIndex.Maint:
                                _sensorstatus.Select(SENSOR_STATUS.MAINTENANCE);
                                break;
                        }
                    }
                    break;
                case (int)PageIndex.DataView:
                    {
                        Menu_Click(btnSearchData, null);
                        _dataview.BoxSel_Function(col, row, subpageIndex, dataview, viewdate, viewfilename);
                    }
                    break;
                case (int)PageIndex.ChartView:
                    {
                        bool fail = false;
                        Process ps = new Process();
                        ps.StartInfo.FileName = SettingInfoClass.LocalPath + @"\MonitorAnalysis.exe";
                        //GraphPath
                        try
                        {
                            ps.Start();
                            ps.WaitForExit(1000);
                        }
                        catch
                        {
                            LogClass.LogAdd("Analysis module error! There is no excution module to run!", HISTORY_LEVEL.LOW);
                            fail = true;
                        }
                        ps.Dispose();
                        if (fail)
                        {
                            frmMessage fm = new frmMessage("Analysis module error! There is no excution module to run!");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                    }
                    break;
            }

        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            QueueClass.ChamberEnd.Enqueue(true);
            Thread.Sleep(200);
            for (int i = 0; i < GlobalClass.Chamber.Length; i++)
            {
                if (GlobalClass.Chamber[i].box_client != null)
                {
                    GlobalClass.Chamber[i].box_client.Client_Disconnect(i);
                    GlobalClass.Chamber[i].box_client = null;
                }
            }

            foreach (PLCS7LinknetClass plc in _plc)
            {
                plc.Disconnect();
            }

            if (fms != null)
            {
                fms.Dispose();
                fms = null;
            }
            if (mes != null)
            {
                mes.Dispose();
                mes = null;
            }
            // 23.07.04 MQTT Broker 추가 - 1개만 생성하면 됨
            //Broker_Disconnect();
            Process_Broker_Disconnect();

            for (int i = 0; i < GlobalClass.Chamber.Length; i++)
            {
                GlobalClass.Chamber[i].ProcDispose();
            }

            LogClass.LogStop();

            // 24.09.26 MES, FMS Data Backup - yth
            BackupXml();

#region 선행기 frmMotion FormClosed 이벤트
            PreTimerStatus.Enabled = false;
            GlobalFunctionClass.BlinkLampList.Remove(LAMPCOLOR.GREEN);
            Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 0);
            Motion.SetDO(OUTPUT.OUT_TOWERLAMP_YELLOW, 0);
            Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);
            Motion.SetDO(OUTPUT.OUT_BUZZER1, 0);
            Motion.SetDO(OUTPUT.OUT_BUZZER2, 0);
            Motion.SetDO(OUTPUT.OUT_BUZZER3, 0);
            Motion.SetDO(OUTPUT.OUT_BUZZER4, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_00, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_01, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_02, 0);
            //Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 0); // 25.09.24 얼라인들은 순서 안맞으면 파손 우려때문에 현상태 유지(사용자가 직접 해제)
            //Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 0);
            //Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_UP, 0);
            //Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_DOWN, 0);
            //Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_FWD, 0);
            //Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_BWD, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_03, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_04, 0);
            Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
            Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
            //Motion.SetDO(OUTPUT.OUT_CHARGE_MODULE_MC_ON, 0); // 25.09.24 이건 안껐던 것 같아서 일단 주석처리
            Motion.SetDO(OUTPUT.OUT_RESET_SW_LAMP_ON, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_05, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_06, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_07, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_08, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_09, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_10, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_11, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_12, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_13, 0);
            //Motion.SetDO(OUTPUT.OUT_SPARE_14, 0);
            #endregion
        }
        #region Data BackUp & Load
        private void BackupXml()
        {
            string path = SettingInfoClass.LocalPath + "backupData.xml";
            if (!File.Exists(path))
            {
                XmlWriterSettings xml = new XmlWriterSettings();
                XmlWriter xmlwriter = XmlWriter.Create(path);
                try
                {
                    xml.Indent = true;
                    xml.NewLineOnAttributes = true;
                    xmlwriter.WriteStartDocument();
                    xmlwriter.WriteStartElement("BackupData");

                    for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                    {
                        for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                        {
                            xmlwriter.WriteStartElement($"Stage{i + 1}_{j + 1}");
                            xmlwriter.WriteStartElement("MES_FMS_Information");
                            xmlwriter.WriteStartElement("Use_Channel");
                            for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                            {
                                xmlwriter.WriteElementString("Ch" + (k + 1), "0");
                            }
                            xmlwriter.WriteEndElement();
                            xmlwriter.WriteStartElement("CellID");
                            for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                            {
                                xmlwriter.WriteElementString("Ch" + (k + 1), "");
                            }
                            xmlwriter.WriteEndElement();
                            xmlwriter.WriteElementString("Status", "0");
                            xmlwriter.WriteElementString("TrayType", "0");
                            xmlwriter.WriteElementString("Unload_To_Port", "0");
                            xmlwriter.WriteElementString("Leak_Max_Retry_Count", "0");
                            xmlwriter.WriteElementString("Leak_Retry_Count", "0");
                            xmlwriter.WriteElementString("Pin_Count", "0");
                            xmlwriter.WriteElementString("TrayID", "");
                            xmlwriter.WriteElementString("RcpID", "");
                            xmlwriter.WriteEndElement();
                            xmlwriter.WriteEndDocument();
                        }
                    }
                    xmlwriter.WriteEndDocument();
                    xmlwriter.Flush();
                    xmlwriter.Close();
                    Trace.WriteLine("xml save success");
                }
                catch (Exception ex)
                {
                    Trace.WriteLine("xml save fail : " + ex.Message);
                }
                xml = null;
                xmlwriter.Dispose();
                xmlwriter = null;
            }

            // 챔버별 정보 기입
            XmlDocument xmlDoc = new XmlDocument();
            try
            {
                xmlDoc.Load(path);
                XmlNode backUpNode = xmlDoc.SelectSingleNode("/BackupData");
                if (backUpNode != null)
                {
                    for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                    {
                        var chamber = GlobalClass.Chamber[i];
                        if (chamber.enable)
                        {
                            XmlNode chamberNode = backUpNode.SelectSingleNode($"Stage{chamber.bay}_{chamber.floor}/MES_FMS_Information");
                            if (chamberNode != null)
                            {
                                for (int j = 0; j < GlobalClass.MAX_CHANNEL; j++)
                                {
                                    XmlNode useCh = chamberNode.SelectSingleNode("Use_Channel/Ch" + (j + 1));
                                    if (useCh != null) useCh.InnerText = chamber.mes_info.UseCh[j] ? "1" : "0";
                                    XmlNode cellID = chamberNode.SelectSingleNode("CellID/Ch" + (j + 1));
                                    if (cellID != null) cellID.InnerText = chamber.mes_info.CellID[j];
                                }
                                XmlNode status = backUpNode.SelectSingleNode("Status");
                                if (status != null) status.InnerText = chamber.fms_info.Status.ToString();

                                XmlNode trayType = backUpNode.SelectSingleNode("TrayType");
                                if (trayType != null) trayType.InnerText = chamber.fms_info.TrayType.ToString();

                                XmlNode unloadPort = backUpNode.SelectSingleNode("Unload_To_Port");
                                if (unloadPort != null) unloadPort.InnerText = ((int)chamber.fms_info.UnloadToPort).ToString();

                                XmlNode leakMaxCnt = backUpNode.SelectSingleNode("Leak_Max_Retry_Count");
                                if (leakMaxCnt != null) leakMaxCnt.InnerText = chamber.fms_info.LeakMaxRetryCnt.ToString();

                                XmlNode leakCnt = backUpNode.SelectSingleNode("Leak_Retry_Count");
                                if (leakCnt != null) leakCnt.InnerText = chamber.fms_info.LeakRetryCnt.ToString();

                                XmlNode pinCnt = backUpNode.SelectSingleNode("Pin_Count");
                                if (pinCnt != null) pinCnt.InnerText = chamber.fms_info.PinCount.ToString();

                                XmlNode trayID = backUpNode.SelectSingleNode("TrayID");
                                if (trayID != null) trayID.InnerText = chamber.tray_id;

                                XmlNode rcpID = backUpNode.SelectSingleNode("RcpID");
                                if (rcpID != null) rcpID.InnerText = chamber.mes_info.RecipeID;
                            }
                        }
                    }
                    xmlDoc.Save(path);
                    Console.WriteLine("XML value edit complete");
                }
                else
                {
                    Console.WriteLine("BackupData Node not found");
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("xml save fail : " + ex.Message);
            }
            finally
            {
                xmlDoc = null;
            }
        }

        private static void LoadBackupDataXml(int index)
        {
            string path = SettingInfoClass.LocalPath + "backupData.xml";
            if (File.Exists(path))
            {
                XmlDocument xmlDoc = new XmlDocument();
                try
                {
                    xmlDoc.Load(path);
                    XmlNode backUpNode = xmlDoc.SelectSingleNode("/BackupData");
                    if (backUpNode != null)
                    {
                        var chamber = GlobalClass.Chamber[index];
                        XmlNode chamberNode = backUpNode.SelectSingleNode($"Stage{chamber.bay}_{chamber.floor}/MES_FMS_Information");
                        if (chamberNode != null)
                        {
                            for (int j = 0; j < GlobalClass.MAX_CHANNEL; j++)
                            {
                                XmlNode useCh = chamberNode.SelectSingleNode("Use_Channel/Ch" + (j + 1));
                                if (useCh != null) chamber.mes_info.UseCh[j] = useCh.Value == "1" ? true : false;
                                XmlNode cellID = chamberNode.SelectSingleNode("CellID/Ch" + (j + 1));
                                if (cellID != null) chamber.mes_info.CellID[j] = cellID.Value;
                            }
                            XmlNode status = backUpNode.SelectSingleNode("Status");
                            if (status != null)
                            {
                                if (int.TryParse(status.Value, out int fms_status)) chamber.fms_info.Status = (CURRENT_STATUS_FMS)fms_status;
                            }

                            XmlNode trayType = backUpNode.SelectSingleNode("TrayType");
                            if (trayType != null)
                            {
                                if (int.TryParse(trayType.Value, out int fms_traytype)) chamber.fms_info.TrayType = (CURRENT_TRAYTYPE_FMS)fms_traytype;
                            }

                            XmlNode unloadPort = backUpNode.SelectSingleNode("Unload_To_Port");
                            if (unloadPort != null)
                            {
                                if (int.TryParse(unloadPort.Value, out int fms_unloadport)) chamber.fms_info.UnloadToPort = (CURRENT_UNLOAD_TO_PORT)fms_unloadport;
                            }

                            XmlNode leakMaxCnt = backUpNode.SelectSingleNode("Leak_Max_Retry_Count");
                            if (leakMaxCnt != null)
                            {
                                if (int.TryParse(leakMaxCnt.Value, out int fms_leakmax)) chamber.fms_info.LeakMaxRetryCnt = fms_leakmax;
                            }

                            XmlNode leakCnt = backUpNode.SelectSingleNode("Leak_Retry_Count");
                            if (leakCnt != null)
                            {
                                if (int.TryParse(leakCnt.Value, out int fms_leakcnt)) chamber.fms_info.LeakRetryCnt = fms_leakcnt;
                            }

                            XmlNode pinCnt = backUpNode.SelectSingleNode("Pin_Count");
                            if (pinCnt != null)
                            {
                                if (int.TryParse(pinCnt.Value, out int fms_pincnt)) chamber.fms_info.PinCount = fms_pincnt;
                            }

                            XmlNode trayID = backUpNode.SelectSingleNode("TrayID");
                            if (trayID != null) chamber.tray_id = trayID.Value;

                            XmlNode rcpID = backUpNode.SelectSingleNode("RcpID");
                            if (rcpID != null) chamber.mes_info.RecipeID = rcpID.Value;
                        }

                        Trace.WriteLine("BackUp Load Success");
                    }
                }
                catch (Exception ex)
                {
                    Trace.WriteLine("xml load fail : " + ex.Message);
                }
                xmlDoc = null;
            }
        }
#endregion

        private void pbGB_Click(object sender, EventArgs e)
        {
            if (((PictureBox)sender).Name.CompareTo("pbGB") == 0)
            {
                pbGB.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.US, 1.0f);
                pbKR.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.KR, 0.5f);
                pbSE.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.SE, 0.5f);
                //Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                SettingInfoClass.LANG = "en";
            }
            else if (((PictureBox)sender).Name.CompareTo("pbKR") == 0)
            {
                pbGB.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.US, 0.5f);
                pbKR.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.KR, 1.0f);
                pbSE.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.SE, 0.5f);
                SettingInfoClass.LANG = "ko";
                //Thread.CurrentThread.CurrentCulture = new CultureInfo("ko-KR");
            }
            else if (((PictureBox)sender).Name.CompareTo("pbSE") == 0)
            {
                pbGB.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.US, 0.5f);
                pbKR.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.KR, 0.5f);
                pbSE.Image = GlobalFunctionClass.ChangeOpacity(global::Monitor.Properties.Resources.SE, 1.0f);
                SettingInfoClass.LANG = "sv";
            }
            IniClass.SetIniValue("INFO", "LANG", SettingInfoClass.LANG, SettingInfoClass.IniPath);

            ChangeLanguage(SettingInfoClass.LANG); // 28sec 소요 - 문제 없는지?
            GC.Collect();
        }


        private void ChangeLanguage(string culture)
        {
            Application.CurrentCulture = new CultureInfo(culture);

            UpdateControlTexts(this.Controls, culture);
        }

        // XML 파일이 없으면 생성
        private void InitializeXmlFile(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
            {
                XmlDocument doc = new XmlDocument();
                XmlElement rootElement = doc.CreateElement("Entries");
                doc.AppendChild(rootElement);
                doc.Save(filePath);
            }
        }

        async public Task<string> runTranslator(string text, string from, string to)
        {
            try
            {
                //var options = new TranslatorOptions { sendPlatformInfo = false };
                var translator = new Translator(SettingInfoClass.DEEPL_AI_API);
                DeepL.Model.TextResult textResult = await translator.TranslateTextAsync(text, from, to);
                return textResult.Text;
            }
            catch (Exception ex)
            {
                // 오류처리는 self
                throw new Exception($"deepL error : {ex.Message}");
            }
        }

        private void UpdateControlTexts(Control.ControlCollection controls, string culture)
        {
            var filePath = @"AITranslator.xml";

            InitializeXmlFile(filePath);
            foreach (Control control in controls)
            {
                if (control is Button || control is Label || control is CheckBox || control is RadioButton || control is BCCustomControls.BCControls.BCToggleButton || control is DataGridView)
                {
                    if (control is BCCustomControls.BCControls.BCToggleButton)
                    {
                        string key1 = control.Name + "On";
                        string key2 = control.Name + "Off";
                        //control.Text = ResourceManagerHelper.GetString(key, culture);


                        string text1 = ResourceManagerHelper.GetString(key1, culture);
                        string text2 = ResourceManagerHelper.GetString(key2, culture);
                        if (text1 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OnText = text1;
                        if (text2 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OffText = text2;
                    }
                    else
                    {
                        string key = control.Name;
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text = ResourceManagerHelper.GetString(key, culture);
                        if (text != null) control.Text = text;
                        else if ((key.CompareTo("lableSystemDate") != 0) &&
                            (key.CompareTo("lableSystemTime") != 0) &&
                            (key.CompareTo("lbModified") != 0) &&
                            (key.CompareTo("lbBuildDate") != 0) &&
                            (key.CompareTo("lbStartDate") != 0) &&
                            (key.CompareTo("lbGrade") != 0) &&
                            (key.CompareTo("labelVal1") != 0) &&
                            (key.CompareTo("labelVal2") != 0) &&
                            (key.CompareTo("labelVal4") != 0) &&
                            (key.CompareTo("labelVal6") != 0) &&
                            (key.CompareTo("labelVal3") != 0) &&
                            (key.CompareTo("labelVal7") != 0) &&
                            (key.CompareTo("lbOperationStatus") != 0) &&
                            (key.CompareTo("lbOperationMode") != 0) &&
                            (key.CompareTo("labelLoginIDName") != 0) &&
                            (key.CompareTo("lbMasBdFWVersion") != 0) &&
                            (key.CompareTo("lbTempBdFWVersion") != 0) &&
                            (key.CompareTo("lbFanBdFWVersion") != 0) &&
                            (key.CompareTo("lblBoxNo") != 0) &&
                            (key.CompareTo("labelLoginID") != 0)

                            )
                        {
                            if (control.Text.Length > 0)
                            {
                                //AI 번역
                                string control_text = control.Text;
                                string eng = string.Empty;
                                string kor = string.Empty;
                                string swe = string.Empty;


                                if (GlobalFunctionClass.GetEntryByName(filePath, control_text, ref eng, ref kor, ref swe))
                                {
                                    if (culture.CompareTo(LanguageCode.Korean) == 0) control.Text = kor;
                                    else if (culture.CompareTo(LanguageCode.Swedish) == 0) control.Text = swe;
                                    else if (culture.CompareTo(LanguageCode.English) == 0) control.Text = eng;
                                }
                                else
                                {
                                    // 24.11.04 AI 번역 UI 업데이트 시 사용, 평소엔 전처리기 처리
#if false
                                    var task = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Korean));
                                    task.Wait();  // 기다림. 이거 없으면 코드 계속 실행

                                    var task1 = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Swedish));
                                    task1.Wait();  // 기다림. 이거 없으면 코드 계속 실행
                                    if (task.Result != null)
                                    {
                                        GlobalFunctionClass.AddEntryToXml(filePath, key, control_text, task.Result, task1.Result);
                                        if (culture.CompareTo(LanguageCode.Korean) == 0) control.Text = task.Result;
                                        else if (culture.CompareTo(LanguageCode.Swedish) == 0) control.Text = task1.Result;
                                    }
#endif
                                }
                            }
                        }
                    }
                }
                else if (control is DateTimePicker)
                {
                    ((DateTimePicker)control).Format = DateTimePickerFormat.Custom;
                    ((DateTimePicker)control).CustomFormat = "yyyy-MM-dd hh:mm:ss";//Application.CurrentCulture.DateTimeFormat.FullDateTimePattern;
                                                                                   //((DateTimePicker)control).CalendarIdentifier = Windows.Globalization.CalendarIdentifiers.Gregorian;

                }

                if (control.Controls.Count > 0)
                {
                    UpdateControlTexts(control.Controls, culture);
                }
            }
        }

        private bool logout = false;
        private void btnLogout_Click(object sender, EventArgs e)
        {
            //tableLayoutPanel1.Visible = false;
            //_login.Visible = true;

            // 로그아웃 버튼 클릭 시 MainForm을 숨기고 로그인 폼을 띄움
            // 로그아웃 시 알람 오프
            logout = true;
            this.Hide();
            frmLogin loginForm = new frmLogin();
            loginForm.ShowDialog();
            if (loginForm.DialogResult == DialogResult.OK)
            {
                LoginSuccess();
                this.Show();
            }
            else
            {
                // NG 버튼을 눌렀을 때 프로그램 종료
                Application.Exit();
            }
            logout = false;
            // GlobalClass.Chamber[0].InterlockQueue.Enqueue(FA3_INTERLOCK_NAME.JIGSET_Tray_Up); // 20240718 PCS 인터락 테스트
        }

        public DateTime getBuildDateTime()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            return File.GetLastWriteTime(assembly.Location);
        }

        private void lbVersion_Click(object sender, EventArgs e)
        {
            string path = SettingInfoClass.LocalPath + "Version.txt";
            if (File.Exists(path))
            {
                frmVersionLog fvl = new frmVersionLog(path);
                fvl.StartPosition = FormStartPosition.CenterScreen;
                fvl.Show();
            }
            else
            {
                frmMessage fm = new frmMessage("Version Log File does not exist.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void timerStatus_Tick(object sender, EventArgs e)
        {
            if (mes != null)
            {
                if (mes.connectState) lbMESConn.BackColor = Color.Lime;
                else lbMESConn.BackColor = Color.Red;
            }

            if (fms != null)
            {
                if (fms.connectState) lbFMSConn.BackColor = Color.Lime;
                else lbFMSConn.BackColor = Color.Red;
            }

            if (QueueClass.StatusMessage.Count > 0)
            {
                string str = QueueClass.StatusMessage.Dequeue();
                //MessageBox.Show(str, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                Add_MSG(str);
            }

            bool alarm_occur = false;
            for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
            {
                if (GlobalClass.Chamber[i].enable)
                {
                    int cnt = GlobalClass.Chamber[i].AlarmStateQueue.Count;
                    if (cnt > 0)
                    {
                        for (int j = 0; j < cnt; j++)
                        {
                            var state = GlobalClass.Chamber[i].AlarmStateQueue.Dequeue();
                            switch (state)
                            {
                                case ALARM_STATE.OCCUR:
                                    alarm_occur = true;
                                    Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 1);
                                    Motion.SetDO(OUTPUT.OUT_BUZZER4, 1);
                                    break;
                            }
                        }
                    }
                }
            }

            if (GlobalClass.PCSAlarmsQueue.Count > 0)
            {
                int cnt = GlobalClass.PCSAlarmsQueue.Count;
                for (int j = 0; j < cnt; j++)
                {
                    var state = GlobalClass.PCSAlarmsQueue.Dequeue();
                    switch (state)
                    {
                        case ALARM_STATE.OCCUR:
                            alarm_occur = true;
                            break;
                    }
                }
            }

            if (alarm_occur)
            {
                Form fc = Application.OpenForms["frmAlarm"];
                if (fc != null)
                {
                    fc.Refresh();
                    fc.Focus();
                }
                else
                {
                    frmAlarm AlarmMessageViewer = new frmAlarm();
                    AlarmMessageViewer.StartPosition = FormStartPosition.CenterScreen;
                    AlarmMessageViewer.Show();
                }

            }

        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void frmMain_SizeChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void timerLogPeriod_Tick(object sender, EventArgs e)
        {
            if (HourCount >= 24)
            {
                LogClass.LogPeriodDelete(GlobalClass.logPeriod);
                HourCount = 0;
            }
            else HourCount++;
        }

        private void lbBuildDate_DoubleClick(object sender, EventArgs e)
        {
            if (txtDebug.Visible)
            {
                txtDebug.Visible = false;
                tableLayoutPanel1.RowCount = 3;
            }
            else
            {
                tableLayoutPanel1.RowCount = 4;
                txtDebug.Visible = true;
            }
        }

        // 데이터 압축 함수
        public static byte[] Compress(byte[] data)
        {
            using (var compressedStream = new MemoryStream())
            using (var zlibStream = new DeflateStream(compressedStream, CompressionMode.Compress))
            {
                zlibStream.Write(data, 0, data.Length);
                zlibStream.Close();
                return compressedStream.ToArray();
            }
        }

        // 데이터 해제 함수
        public static byte[] Decompress(byte[] compressedData)
        {
            using (var compressedStream = new MemoryStream(compressedData))
            using (var zlibStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            using (var resultStream = new MemoryStream())
            {
                zlibStream.CopyTo(resultStream);
                return resultStream.ToArray();
            }
        }
        private void lbGrade_Click(object sender, EventArgs e)
        {
            //GlobalClass.Chamber[1].AlarmAdd(ALARM_CODE.SBC_FAIL+91, 0, DateTime.Now);
            //GlobalClass.Chamber[1].AlarmAdd(ALARM_CODE.PLC_FAIL, 0, DateTime.Now);
            //FCS_TRAY_DETECT_CHECK_NG
            /*
            for(int i=0;i<72;i++)
            {
                GlobalClass.Chamber[1].AlarmAdd(ALARM_CODE.SBC_FAIL + 10, (byte)(i + 1), DateTime.Now);
            }*/
            //QueueClass.SBCAlarmCreate.Enqueue(10);
            string originalString = "This is the original data that we want to compress and decompress using zlib in C#.";
            byte[] originalData = Encoding.UTF8.GetBytes(originalString);

            // 데이터 압축
            byte[] compressedData = Compress(originalData);
            Console.WriteLine("Original Data Size: {0} bytes", originalData.Length);
            Console.WriteLine("Compressed Data Size: {0} bytes", compressedData.Length);

            // 압축 해제
            byte[] decompressedData = Decompress(compressedData);
            string decompressedString = Encoding.UTF8.GetString(decompressedData);
            Console.WriteLine("Decompressed String: {0}", decompressedString);

        }

        private void label1_Click(object sender, EventArgs e)
        {
            //GlobalClass.PCSAlarmsAdd(ALARM_CODE.FCS_FMS_COMMUNICATE_NG, DateTime.Now);
            //GlobalClass.Chamber[1].AlarmAdd(ALARM_CODE.SBC_FAIL + 92, 0, DateTime.Now);
        }

        private void InterlockPopup(FA3_INTERLOCK_NAME interlock_index, byte bay, byte floor)
        {
            AlarmPack alarm = new AlarmPack();
            alarm.index = 0;
            alarm.source = ALARM_SOURCE.PCS_INTERLOCK;
            alarm.id = 0;
            alarm.value = 0;
            alarm.category = 0;
            alarm.bay = bay;
            alarm.floor = floor;
            alarm.channel = 0;
            GlobalClass.INTERLOCK_PACK_PCS.TryGetValue((int)interlock_index, out (string des, string trou) unit);
            alarm.description = unit.des;
            alarm.occur_time = DateTime.Now;
            LogClass.AlarmSave(alarm);
            GlobalFunctionClass.PopupWarning("Stage :" + bay.ToString() + "-" + floor.ToString() + " : " + unit.des + "\r\n" + "TroubleShooting : " + unit.trou);
        }

        private void timerSafetyCheck_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < GlobalClass.Chamber.Length; i++)
            {
                if (GlobalClass.Chamber[i].enable)
                {
                    var chamber = GlobalClass.Chamber[i];
                    FA3_INTERLOCK_NAME[] chamber_interlock_list = new FA3_INTERLOCK_NAME[0];
                    bool interlock_check = false;

                    if (chamber.process_interlock_check.Count > 0)
                    {
                        if (chamber.process_interlock_check.Dequeue())
                        {
                            chamber_interlock_list = chamber.ProcessInterlockList.ToArray();

                            foreach (var interlock_item in chamber_interlock_list)
                            {
                                GlobalClass.INTERLOCK_PACK_PCS.TryGetValue((int)interlock_item, out (string des, string trou) unit);
                                QueueClass.StatusMsgAdd(chamber.bay, chamber.floor, "Interlock : " + interlock_item.ToString() + "\r\nDescription: " + unit.des + "\r\nTroubleshooting: " + unit.trou);
                            }

                            interlock_check = true;
                        }
                    }

                    if (interlock_check)
                    {
                        frmPLCInterLock fpil = new frmPLCInterLock(chamber, chamber_interlock_list, chamber.bay, chamber.floor);
                        fpil.Show();
                    }


                }
            }
            if (QueueClass.PopupQueue.Count > 0)
            {
                var popup = QueueClass.PopupQueue.Dequeue();
                popup.Popup();
            }
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtDebug.Text = String.Empty;
        }

        private void lableSystemTime_DoubleClick(object sender, EventArgs e)
        {
            if (btnManageEquipment.Visible)
            {
                btnManageEquipment.Visible = false;
                pbGB.Visible = false;
                pbKR.Visible = false;
                labelEN.Visible = false;
                labelKO.Visible = false;
            }
            else
            {
                btnManageEquipment.Visible = true;
                pbGB.Visible = true;
                pbKR.Visible = true;
                labelEN.Visible = true;
                labelKO.Visible = true;
            }
        }

        private void lableSystemTime_Click(object sender, EventArgs e)
        {
            //에러 테스트용
            //GlobalClass.Chamber[0].JasTechAlarmAdd(ALARM_CODE.CHARGE_DISCHARGE_ERROR, 0, DateTime.Now);
            //GlobalClass.Chamber[0].AlarmAdd(ALARM_CODE.AIR_PRESS_ERROR, 0, DateTime.Now);
        }

        private void lableSystemDate_Click(object sender, EventArgs e)
        {
            //에러 테스트용
            //GlobalClass.Chamber[0].JasTechAlarmAdd(ALARM_CODE.CHARGE_MODULE_MC_ERROR, 0, DateTime.Now);
            //GlobalClass.Chamber[0].AlarmAdd(ALARM_CODE.CHARGE_DISCHARGE_ERROR, 0, DateTime.Now);
        }
    }
}




