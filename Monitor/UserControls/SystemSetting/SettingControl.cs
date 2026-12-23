using Monitor.form;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using Renci.SshNet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.SettingInfoClass;
using static Monitor.userclass.EquipmentClass;

namespace Monitor.UserControls
{
    public partial class SettingControl : UserControl
    {
        frmMain frm;
        private bool[] duplicate_check = new bool[GlobalClass.BOX_COUNT];
        public SettingControl(frmMain frm)
        {
            InitializeComponent();
            this.frm = frm;
            GlobalFunctionClass.DoubleBuffered(dgvChamberStatus,true);
        }

        private bool _refreshScreen = false;
        public bool RefreshScreen
        {
            get { return _refreshScreen; }
            set { _refreshScreen = value; }
        }

        private void SettingControl_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 30; i++) cbCalibrationSch.Items.Add(i + 1);
            nbIPCCount.Maximum = GlobalClass.MAX_BOX_CNT;
            nbIPCCount.Value = SettingInfoClass.BoxCount;
            nbRunCmdTimeout.Value = SettingInfoClass.RunCMDTimeout;
            cbChmodel.SelectedIndex = SettingInfoClass.System_Name;
            cbChartSamplingEnable.Checked = SettingInfoClass.ChartSamplingEnable;
            cbPLCConEn.Checked = SettingInfoClass.PLCConnectEnable;
            cbSBCConEn.Checked = SettingInfoClass.SBCConnectEnable;
            cbHVVoltCheck.Checked = SettingInfoClass.HVVoltageCheckEnable;
            cbHVAlarmEnable.Checked = SettingInfoClass.HVAlarmEnable;
            cbMaintVacuUseEnable.Checked = SettingInfoClass.MaintVacuUseEnable;
            cbLogPeriod.SelectedIndex = (int)SettingInfoClass.LogPeriodValue;
            cbHistoryLogLevel.SelectedIndex = (int)SettingInfoClass.HistoryLogLevelValue;
            cbCalibrationSch.SelectedIndex = (SettingInfoClass.CalibrationSchedule > 0 ? SettingInfoClass.CalibrationSchedule : 1) - 1;

            cbInterlockCheck.Checked= SettingInfoClass.InterLockCheck;
            cbPowerEfficiencyLog.Checked = SettingInfoClass.PowerEfficiencyLog;
            cbMonitoringEnable.Checked= SettingInfoClass.MonitoringEnable;
            cbIdleRun.Checked = SettingInfoClass.IdleRunCheck;
            cbChartDBUse.Checked = SettingInfoClass.DataBaseUse;
            //for (int i = 0; i < GlobalClass.BOX_COUNT; i++)
            //{
            //    //if(GlobalClass.Chamber[i].enable)
            //    {
            //        dgvChamberStatus.Rows.Add(new string[] { GlobalClass.Chamber[i].enable.ToString(), GlobalClass.Chamber[i].bay.ToString()+"-"+ GlobalClass.Chamber[i].floor.ToString(), GlobalClass.Chamber[i].station.ToString(), GlobalClass.Chamber[i].ip_sbc,GlobalClass.Chamber[i].ip_plc, "Disconnect"});
            //    }
                
            //}

            dgvChamberStatus.Rows.Add(new string[] { GlobalClass.Chamber[0].enable.ToString(), GlobalClass.Chamber[0].bay.ToString() + "-" + GlobalClass.Chamber[0].floor.ToString(), GlobalClass.Chamber[0].station.ToString(), GlobalClass.Chamber[0].ip_sbc, GlobalClass.Chamber[0].ip_plc, "Disconnect" });


            // 23.05.11 MES Mode 추가 : Manual Mode 시 Alarm -> 강제 Stop 해제
            cbMESMode.SelectedIndex = SettingInfoClass.MESMode;

            // 23.07.04 pcs version 변경 0.1.1
            //string version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(4);
            Version version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            string simpleVersion = $"{version.Minor}.{version.Build}.{version.Revision}"; // Major.Minor.Build.Revision 순임

            timerIPCStatus.Enabled = true;
            cbBay.SelectedIndex = 0;
            cbFloor.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LogClass.LogAdd("System Setting Saved by {ID : " + SettingInfoClass.User_ID + ", Grade : " + SettingInfoClass.User_Grade + "}", HISTORY_LEVEL.HIGH);

            // 23.05.03 dgv value null check 추가 -> message 출력 및 return
            /*
            for (int i = 0; i < dgvChamberStatus.Rows.Count; i++)
            {
                if(dgvChamberStatus.Rows[i].Cells["gvEnable"].Value.ToString().CompareTo("True")==0)
                {
                    if ((dgvChamberStatus.Rows[i].Cells["gvSBC"].Value == null) ||
                        (dgvChamberStatus.Rows[i].Cells["gvPLC"].Value == null))
                    {
                        MessageBox.Show("Value Empty Error");
                        return;
                    }
                }
            }*/

            bool connect_change_check = false;
            bool first_connect = false;
            IPCAccounnt acc = new IPCAccounnt();

            if (SettingInfoClass.BoxCount == 0) first_connect = true;

            if (SettingInfoClass.BoxCount != dgvChamberStatus.Rows.Count)
            {
                connect_change_check = true;
                SettingInfoClass.BoxCount = dgvChamberStatus.Rows.Count;
            }
            else
            {
                for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                {
                    acc.enable = (dgvChamberStatus.Rows[i].Cells["gvEnable"].Value.ToString().CompareTo("True") == 0) ? true : false;
                    if (dgvChamberStatus.Rows[i].Cells["gvSBC"].Value != null)
                        acc.sbc_ip = dgvChamberStatus.Rows[i].Cells["gvSBC"].Value.ToString();
                    else acc.sbc_ip = "127.0.0.0"; // 24.09.09 ip setting null exception 예외처리 추가 - yth
                    if (dgvChamberStatus.Rows[i].Cells["gvSBC"].Value != null && dgvChamberStatus.Rows[i].Cells["gvPLC"].Value != null)
                        acc.plc_ip = dgvChamberStatus.Rows[i].Cells["gvPLC"].Value.ToString();
                    else acc.plc_ip = "127.0.0.0";
                    if (SettingInfoClass.iPCAccounnts[i].enable.CompareTo(acc.enable) != 0) connect_change_check = true;
                    if (SettingInfoClass.iPCAccounnts[i].sbc_ip.CompareTo(acc.sbc_ip) != 0) connect_change_check = true;
                    if (SettingInfoClass.iPCAccounnts[i].plc_ip.CompareTo(acc.plc_ip) != 0) connect_change_check = true;
                    if (connect_change_check) break;
                }
            }

            // 23.11.14 Monitoring Broker IP 사용하는 경우 해당 BrokerIP로 다시 접속
            if (cbMonitoringEnable.Checked != SettingInfoClass.MonitoringEnable)
            {
                connect_change_check = true;
            }

            SettingInfoClass.MonitoringEnable = cbMonitoringEnable.Checked;
            if (SettingInfoClass.MonitoringEnable)
            {
                SettingInfoClass.MonitoringBrokerIP = tbMonitorBrokerIP.Text;
                IniClass.SetIniValue("INFO", "MONITORING_BROKER_IP", SettingInfoClass.MonitoringBrokerIP, SettingInfoClass.IniPath);
            }
            IniClass.SetIniValue("INFO", "MONITORING_BROKER_ENABLE", (SettingInfoClass.MonitoringEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);



            SettingInfoClass.iPCAccounnts.Clear();
            for (int i = 0; i < SettingInfoClass.BoxCount; i++)
            {
                string section = "CHAMBER" + (i + 1).ToString();
                acc.enable = (dgvChamberStatus.Rows[i].Cells["gvEnable"].Value.ToString().CompareTo("True")==0)?true:false;

                IniClass.SetIniValue(section, "ENABLE", acc.enable.ToString(), SettingInfoClass.IniPath);

                acc.bayfloor = dgvChamberStatus.Rows[i].Cells["gvBayFloor"].Value.ToString();
                IniClass.SetIniValue(section, "BAYFLOOR", acc.bayfloor.ToString(), SettingInfoClass.IniPath);

                acc.station = dgvChamberStatus.Rows[i].Cells["gvStation"].Value.ToString();
                IniClass.SetIniValue(section, "STATION", acc.station.ToString(), SettingInfoClass.IniPath);

                if (dgvChamberStatus.Rows[i].Cells["gvSBC"].Value != null)
                {
                    acc.sbc_ip = dgvChamberStatus.Rows[i].Cells["gvSBC"].Value.ToString();
                    IniClass.SetIniValue(section, "SBC_IP", acc.sbc_ip, SettingInfoClass.IniPath);
                }
                else
                {
                    acc.sbc_ip = "127.0.0.0";
                    IniClass.SetIniValue(section, "SBC_IP", acc.sbc_ip, SettingInfoClass.IniPath);
                }
                if (dgvChamberStatus.Rows[i].Cells["gvPLC"].Value != null)
                {
                    acc.plc_ip = dgvChamberStatus.Rows[i].Cells["gvPLC"].Value.ToString();
                    IniClass.SetIniValue(section, "PLC_IP", acc.plc_ip, SettingInfoClass.IniPath);
                }
                else
                {
                    acc.plc_ip = "127.0.0.0";
                    IniClass.SetIniValue(section, "PLC_IP", "127.0.0.0", SettingInfoClass.IniPath);
                }

                GlobalClass.Chamber[i].enable = acc.enable;
                if (acc.station.CompareTo(STATION.Formation.ToString()) == 0)
                    GlobalClass.Chamber[i].station = STATION.Formation;
                else if (acc.station.CompareTo(STATION.DMC.ToString()) == 0)
                    GlobalClass.Chamber[i].station = STATION.DMC;
                else if (acc.station.CompareTo(STATION.Manual.ToString()) == 0)
                    GlobalClass.Chamber[i].station = STATION.Manual;
                else if (acc.station.CompareTo(STATION.Storge.ToString()) == 0)
                    GlobalClass.Chamber[i].station = STATION.Storge;
                else GlobalClass.Chamber[i].station = STATION.Formation;

                GlobalClass.Chamber[i].ip_sbc = acc.sbc_ip;
                GlobalClass.Chamber[i].ip_plc = acc.plc_ip;
                SettingInfoClass.iPCAccounnts.Add(acc);

                var read = IniClass.GetIniValue(section, "ENABLE", SettingInfoClass.IniPath);
                if (read.CompareTo("True") == 0) IniClass.SetIniValue(section, "IdleRun_ENABLE", SettingInfoClass.IdleRunCheck ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }

            if (connect_change_check)
            {
                if (cbPLCConEn.Checked) frm.PLC_Connect();
                if (first_connect)
                {
                    frm.MQTT_Connect(true);
                }
                else frm.MQTT_Connect(false);
            }

            SettingInfoClass.RunCMDTimeout = (int)nbRunCmdTimeout.Value;
            SettingInfoClass.MESMode = cbMESMode.SelectedIndex;
            SettingInfoClass.System_Name = cbChmodel.SelectedIndex;
            SettingInfoClass.ChartSamplingEnable = cbChartSamplingEnable.Checked;
            SettingInfoClass.PLCConnectEnable = cbPLCConEn.Checked;
            SettingInfoClass.SBCConnectEnable = cbSBCConEn.Checked;
            SettingInfoClass.HVAlarmEnable = cbHVAlarmEnable.Checked;
            SettingInfoClass.HVVoltageCheckEnable = cbHVVoltCheck.Checked;
            SettingInfoClass.MaintVacuUseEnable = cbMaintVacuUseEnable.Checked;
            SettingInfoClass.LogPeriodValue = (LogPeriod)cbLogPeriod.SelectedIndex;
            SettingInfoClass.HistoryLogLevelValue= (HISTORY_LEVEL)cbHistoryLogLevel.SelectedIndex;
            SettingInfoClass.CalibrationSchedule = cbCalibrationSch.SelectedIndex + 1;
            SettingInfoClass.PowerEfficiencyLog = cbPowerEfficiencyLog.Checked;
            SettingInfoClass.InterLockCheck = cbInterlockCheck.Checked;
            SettingInfoClass.IdleRunCheck = cbIdleRun.Checked;
            // 24.11.27 DB 추가 - yth
            SettingInfoClass.DataBaseUse = cbChartDBUse.Checked;
            IniClass.SetIniValue("INFO", "CHAMBER_COUNT", SettingInfoClass.BoxCount.ToString(), SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "RUN_TIMEOUT", SettingInfoClass.RunCMDTimeout.ToString(), SettingInfoClass.IniPath);
            // 23.05.11 MES Mode 추가 : Manual Mode 시 Alarm -> 강제 Stop 해제
            IniClass.SetIniValue("INFO", "MES_MODE", (SettingInfoClass.MESMode == 0) ? "MANUAL" : "AUTO", SettingInfoClass.IniPath);
            // 23.05.16 Channel Bd Model 추가(80A, 120A - Range 설정)
            IniClass.SetIniValue("INFO", "CH_BD_MODEL", (SettingInfoClass.System_Name == (int)GlobalClass.System_Name.ECP1010) ? "ECP1010" : "ECP1020", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "CHART_SAMPLING_ENABLE", (SettingInfoClass.ChartSamplingEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "PLC_CONNECT_ENABLE", (SettingInfoClass.PLCConnectEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "SBC_CONNECT_ENABLE", (SettingInfoClass.SBCConnectEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "HV_VOLT_CHECK_ENABLE", (SettingInfoClass.HVVoltageCheckEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "HV_ALARM_ENABLE", (SettingInfoClass.HVAlarmEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "MAINT_VACUUM_USE_ENABLE", (SettingInfoClass.MaintVacuUseEnable) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "LOG_DELETION_SCHEDULE", ((int)SettingInfoClass.LogPeriodValue).ToString(), SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "HISTORY_LOG_LEVEL", ((int)SettingInfoClass.HistoryLogLevelValue).ToString(), SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "CALIBRATION_NEXT_SCHEDULE", (SettingInfoClass.CalibrationSchedule).ToString(), SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "POWER_EFFICIENCY_LOG", (SettingInfoClass.PowerEfficiencyLog) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("INFO", "DATABASE_ENABLE", (SettingInfoClass.DataBaseUse) ? "USE" : "UNUSE", SettingInfoClass.IniPath);
        }


        private void dataGridView1_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            nbIPCCount.Value = dgv.Rows.Count;
        }

        private void dataGridView1_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            nbIPCCount.Value = dgv.Rows.Count;
        }
        
        private void btnMasterBoardReboot_Click(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                if (dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value != null)
                {
                    string sbc_ip = dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value.ToString();
                    bool ret = false;
                    try
                    {
                        SshClient client = new SshClient(sbc_ip, 22, "root", "root");
                        client.Connect();
                        if (client.IsConnected == false) { return; }

                        SshCommand cmd = client.CreateCommand("/sbin/reboot -f > /dev/null 2>&1 &");
                        cmd.Execute();
                        Console.WriteLine(cmd.Result);
                        client.Disconnect();
                        client.Dispose();
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        ret = false;
                        System.Diagnostics.Trace.WriteLine("SBC Reboot Exception :" + ex.Message);
                    }
                    if (ret)
                    {
                        frmMessage fm = new frmMessage("Reboot Success!");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                else
                {
                    frmMessage fm = new frmMessage("Please enter SBC IP");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }       
        }

        private bool MasterBoardFileUpload(string filename, string fullpath, string ip, ref string msg)
        {
            bool ret = false;
            try
            {
                string[] zip_file = filename.Split('.');
                if ((zip_file.Length > 1) && (string.Compare(zip_file[zip_file.Length - 1], "zip") == 0))
                {
                    // 다른폴더에서도 되게끔 변경 필요 -> BinPath 고정 x
                    string filepath = fullpath;
                    string temppath = SettingInfoClass.BinPath + "temp\\";
                    SimpleUnZipper.UnZipTo(filepath, temppath);

                    DirectoryInfo dir = new DirectoryInfo(temppath);
                    int max = dir.GetFiles().Count();

                    foreach (FileInfo f in dir.GetFiles())
                    {
                        if ((string.Compare(f.Name, "BOOT.BIN", true) == 0) || (string.Compare(f.Name, "image.ub", true) == 0))
                        {
                            // kernel ftp 전송
                            using (var client = new SftpClient(ip, 22, "root", "root"))
                            {
                                client.KeepAliveInterval = TimeSpan.FromSeconds(60);
                                client.ConnectionInfo.Timeout = TimeSpan.FromMinutes(10);
                                client.OperationTimeout = TimeSpan.FromMinutes(180);
                                client.Connect();
                                if (client.IsConnected)
                                {
                                    client.ChangeDirectory("/run/media/mmcblk0p1/");

                                    using (var infile = File.Open(temppath + f.Name, FileMode.Open))
                                    {
                                        if (string.Compare(f.Name, "BOOT.BIN", true) == 0) client.UploadFile(infile, "BOOT.BIN", true);
                                        else client.UploadFile(infile, "image.ub", true);
                                        ret = true;
                                    }
                                    client.Disconnect();
                                }
                            }
                        }
                        else
                        {
                            if (string.Compare(f.Name, "encore", true) == 0)
                            {
                                // fw ftp 전송
                                using (var client = new SftpClient(ip, 22, "root", "root"))
                                {
                                    client.KeepAliveInterval = TimeSpan.FromSeconds(60);
                                    client.ConnectionInfo.Timeout = TimeSpan.FromMinutes(10);
                                    client.OperationTimeout = TimeSpan.FromMinutes(180);
                                    client.Connect();
                                    if (client.IsConnected)
                                    {
                                        client.ChangeDirectory("/run/media/mmcblk0p2/app/bin/");

                                        using (var infile = File.Open(temppath + f.Name, FileMode.Open))
                                        {
                                            client.UploadFile(infile, f.Name, true);
                                            ret = true;
                                        }
                                        client.Disconnect();
                                    }
                                }
                            }
                            else ret = false;
                        }
                    }
                    Directory.Delete(temppath, true);
                    dir = null;
                }
                else if ((filename.CompareTo("BOOT.BIN") == 0) || (filename.CompareTo("image.ub") == 0))
                {
                    // kernel ftp 전송
                    using (var client = new SftpClient(ip, 22, "root", "root"))
                    {
                        client.KeepAliveInterval = TimeSpan.FromSeconds(60);
                        client.ConnectionInfo.Timeout = TimeSpan.FromMinutes(10);
                        client.OperationTimeout = TimeSpan.FromMinutes(180);
                        client.Connect();
                        if (client.IsConnected)
                        {
                            client.ChangeDirectory("/run/media/mmcblk0p1/");

                            using (var infile = File.Open(fullpath, FileMode.Open))
                            {
                                if (string.Compare(filename, "BOOT.BIN", true) == 0) client.UploadFile(infile, "BOOT.BIN", true);
                                else client.UploadFile(infile, "image.ub", true);
                                ret = true;
                            }
                            client.Disconnect();
                        }
                    }
                }
                else // image file 아닌 경우 bin폴더에 업데이트
                {
                    // 24.01.12 encore 파일인지 검증 후 업데이트
                    if (string.Compare(filename, "encore", true) == 0)
                    {
                        // fw ftp 전송
                        using (var client = new SftpClient(ip, 22, "root", "root"))
                        {
                            client.KeepAliveInterval = TimeSpan.FromSeconds(60);
                            client.ConnectionInfo.Timeout = TimeSpan.FromMinutes(10);
                            client.OperationTimeout = TimeSpan.FromMinutes(180);
                            client.Connect();
                            if (client.IsConnected)
                            {
                                client.ChangeDirectory("/run/media/mmcblk0p2/app/bin/");

                                using (var infile = File.Open(fullpath, FileMode.Open))
                                {
                                    client.UploadFile(infile, filename, true);
                                    ret = true;
                                }
                                client.Disconnect();
                            }
                        }
                    }
                    else
                    {
                        msg = "SBC Firmware Upload NG(FW file name matching failed)";
                        ret = false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd("FW Update Fail(Exception:" + ex.Message + ")", HISTORY_LEVEL.LOW);
                msg = "FW Update Fail(Exception:" + ex.Message + ")";
                ret = false;
            }
            return ret;
        }

        private (bool isPermit, string msgErr) FWUpdateValidationPre()
        {
            bool ret = false;
            string msg = string.Empty;
            if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
            {
                double pos = Motion.stsMotion[0].dActualPos / Motion.m_uppValue;
                if (pos < 50)
                {
                    ret = true;
                }
                else
                {
                    msg = "Please move the tray down(Current position : " + pos.ToString("F1") + ")";
                }
            }
            else
            {
                ret = true;
            }
            return (ret, msg);
        }

        private void btnFWUpload_Click(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                if (dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value != null)
                {
                    // 25.03.04 선행기 FW 업데이트 시 조건 추가(tray positon 50 이하) - 노승환수석 요청
                    var validFW = FWUpdateValidationPre();
                    if (validFW.isPermit)
                    {
                        string sbc_ip = dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value.ToString();

                        OpenFileDialog ofd = new OpenFileDialog();
                        //ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                        ofd.InitialDirectory = SettingInfoClass.BinPath;
                        ofd.RestoreDirectory = true;
                        ofd.CheckFileExists = true;                  // 파일 존재하지 않을 경우 메시지 표시 여부
                        ofd.ValidateNames = true;                    // 파일명의 유효성 검증
                        ofd.SupportMultiDottedExtensions = true;     // 여러개의 확장자를 표시하는지 여부(저장시 또한)
                        if (ofd.ShowDialog() == DialogResult.OK)
                        {
                            QueueClass.FWUpdateEndQueue.Clear();
                            frmProgressbar pb = new frmProgressbar(true);
                            pb.TopMost = true;
                            pb.StartPosition = FormStartPosition.CenterScreen;
                            pb.Show();
                            Task.Run(() =>
                            {
                                string msg = string.Empty;
                                bool ret = MasterBoardFileUpload(Path.GetFileName(ofd.FileName), ofd.FileName, sbc_ip, ref msg);
                                QueueClass.FWUpdateEndQueue.Enqueue("End");

                                if (ret)
                                {
                                    frmMessage fm = new frmMessage("SBC Firmware Upload OK");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                                else
                                {
                                    if (msg != string.Empty)
                                    {
                                        frmMessage fm = new frmMessage(msg);
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                    else
                                    {
                                        frmMessage fm = new frmMessage("SBC Firmware Upload NG");
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                }
                            });
                        }
                        ofd.Dispose();
                    }
                    else
                    {
                        frmMessage fm = new frmMessage(validFW.msgErr);
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                else
                {
                    frmMessage fm = new frmMessage("Please enter SBC IP");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
        }

        private void btnChannelBoardReboot_Click(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                int index = dgvChamberStatus.SelectedRows[0].Index;
                if((index>=0)&&(GlobalClass.Chamber[index].enable))
                {
                    if (GlobalClass.Chamber[index].sbc_client.ChannelBoardRestart())
                    {
                        frmMessage fm = new frmMessage("Reboot Success!");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                else
                {
                    frmMessage fm = new frmMessage("SBC Enable NG");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
        }

        private void btnUserConfigEdit_Click(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                if (dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value != null)
                {
                    string sbc_ip = dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value.ToString();
                    frmSBCSetting fce = new frmSBCSetting(sbc_ip);
                    fce.ShowDialog();
                    fce.Dispose();
                }
                else
                {
                    frmMessage fm = new frmMessage("Please enter SBC IP");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
        }

        private bool BoardFileUpload(string filename, string diretory, string destfilename, string ip, string fullpath, int bdType, ref string msg)
        {
            bool ret = false;
            try
            {
                string[] zip_file = filename.Split('.');
                if ((zip_file.Length > 1) && (string.Compare(zip_file[zip_file.Length - 1], "zip") == 0))
                {
                    // 다른폴더에서도 되게끔 변경 필요 -> BinPath 고정 x
                    string filepath = fullpath;
                    string temppath = SettingInfoClass.BinPath + "temp\\";
                    SimpleUnZipper.UnZipTo(filepath, temppath);

                    DirectoryInfo dir = new DirectoryInfo(temppath);
                    int max = dir.GetFiles().Count();
                    bool pass = false;
                    foreach (FileInfo f in dir.GetFiles())
                    {
                        if (bdType == (int)FWtype.CH)
                        {
                            if (f.Name.IndexOf("LV", StringComparison.OrdinalIgnoreCase) >= 0)
                                pass = true;
                            else pass = false;

                        }
                        else if (bdType == (int)FWtype.HV)
                        {
                            if (f.Name.IndexOf("HV", StringComparison.OrdinalIgnoreCase) >= 0)
                                pass = true;
                            else pass = false;
                        }
                        else
                        {
                            pass = false;
                        }

                        if (pass)
                        {
                            using (var client = new SftpClient(ip, 22, "root", "root"))
                            {
                                client.KeepAliveInterval = TimeSpan.FromSeconds(60);
                                client.ConnectionInfo.Timeout = TimeSpan.FromMinutes(10);
                                client.OperationTimeout = TimeSpan.FromMinutes(180);
                                client.Connect();
                                if (client.IsConnected)
                                {
                                    client.ChangeDirectory(diretory);
                                    using (var infile = File.Open(temppath + f.Name, FileMode.Open))
                                    {
                                        client.UploadFile(infile, destfilename, true);
                                        ret = true;
                                    }
                                    client.Disconnect();
                                }
                            }
                        }
                        else
                        {
                            ret = false;
                            msg = "FW file name matching failed";
                            break;
                        }

                    }
                    Directory.Delete(temppath, true);
                    dir = null;
                }
                else
                {
                    bool pass = false;
                    if (bdType == (int)FWtype.CH)
                    {
                        if (filename.IndexOf("LV", StringComparison.OrdinalIgnoreCase) >= 0)
                            pass = true;
                        else pass = false;
                    }
                    else if (bdType == (int)FWtype.HV)
                    {
                        if (filename.IndexOf("HV", StringComparison.OrdinalIgnoreCase) >= 0)
                            pass = true;
                        else pass = false;
                    }
                    else
                    {
                        pass = true;
                    }

                    if (pass)
                    {
                        using (var client = new SftpClient(ip, 22, "root", "root"))
                        {
                            client.KeepAliveInterval = TimeSpan.FromSeconds(60);
                            client.ConnectionInfo.Timeout = TimeSpan.FromMinutes(10);
                            client.OperationTimeout = TimeSpan.FromMinutes(180);
                            client.Connect();
                            if (client.IsConnected)
                            {
                                //client.ChangeDirectory("/run/media/mmcblk0p2/app/fw/");
                                client.ChangeDirectory(diretory);

                                using (var infile = File.Open(fullpath, FileMode.Open))
                                {
                                    //client.UploadFile(infile, "ECP1010LV", true);
                                    client.UploadFile(infile, destfilename, true);
                                    ret = true;
                                }
                                client.Disconnect();
                            }
                        }
                    }
                    else
                    {
                        ret = false;
                        msg = "FW file name matching failed";
                    }

                }
            }
            catch
            {
                ret = false;
            }
            return ret;
        }

        private void btnChFWUpload_Click(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                if (dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value != null)
                {
                    var validFW = FWUpdateValidationPre();
                    if (validFW.isPermit)
                    {
                        int index = dgvChamberStatus.SelectedRows[0].Index;
                        string sbc_ip = dgvChamberStatus.SelectedRows[0].Cells["gvSBC"].Value.ToString();

                        string sub_board = string.Empty;
                        int bdType = 0;
                        if (rbCh.Checked)
                        {
                            sub_board = "channel";
                            bdType = (int)FWtype.CH;
                        }
                        else if (rbTemp.Checked)
                        {
                            sub_board = "temp";
                            bdType = (int)FWtype.ELSE;
                        }
                        else if (rbFan.Checked)
                        {
                            sub_board = "fan";
                            bdType = (int)FWtype.ELSE;
                        }
                        else
                        {
                            sub_board = "hv";
                            bdType = (int)FWtype.HV;
                        }

                        System.Diagnostics.Trace.WriteLine("subboard select:" + sub_board);

                        // bin폴더 아닌 fw폴더에 펌웨어 파일 넣고 수석님이 메일로 정의해둔 webrequest로 명령 던지기
                        QueueClass.FWUpdateEndQueue.Clear();
                        OpenFileDialog ofd = new OpenFileDialog();
                        ofd.InitialDirectory = SettingInfoClass.BinPath;
                        ofd.RestoreDirectory = true;
                        ofd.CheckFileExists = true;                  // 파일 존재하지 않을 경우 메시지 표시 여부
                        ofd.ValidateNames = true;                    // 파일명의 유효성 검증
                        ofd.SupportMultiDottedExtensions = true;     // 여러개의 확장자를 표시하는지 여부(저장시 또한)
                        if (ofd.ShowDialog() == DialogResult.OK)
                        {
                            string funcmsg = string.Empty;
                            bool ret = false;
                            ret = BoardFileUpload(Path.GetFileName(ofd.FileName), "/run/media/mmcblk0p2/app/fw/", sub_board, sbc_ip, ofd.FileName, bdType, ref funcmsg); // ecp1010lv -> channel 변경
                            System.Diagnostics.Trace.WriteLine("subboard upload:" + ret.ToString());

                            if (ret)
                            {
                                QueueClass.FWUpdateEndQueue.Clear();
                                frmProgressbar pb = new frmProgressbar(true);
                                pb.TopMost = true;
                                pb.StartPosition = FormStartPosition.CenterScreen;
                                pb.Show();
                                Task.Run(() =>
                                {
                                    // webrequest fw update cmd send
                                    string result_str = GlobalClass.Chamber[index].sbc_client.BoardFwUpdate((int)(nbFwUploadTimeout.Value * 1000), sub_board);
                                    QueueClass.FWUpdateEndQueue.Enqueue("End");
                                    if (result_str.CompareTo("SUCCESS") == 0)
                                    {
                                        frmMessage fm = new frmMessage("Firware Update Success");
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                    else
                                    {
                                        string msg = sub_board + " Board Firware Update Fail(" + result_str + ")";
                                        if (GlobalClass.Chamber[index].sbc_client.ErrorMsg != string.Empty) msg += "\n(Error:" + GlobalClass.Chamber[index].sbc_client.ErrorMsg + ")";
                                        frmMessage fm = new frmMessage(msg);
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                });
                            }
                            else
                            {
                                if (funcmsg != string.Empty)
                                {
                                    frmMessage fm = new frmMessage(sub_board + " Board Firmware Upload NG(" + funcmsg + ")");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                                else
                                {
                                    frmMessage fm = new frmMessage(sub_board + " Board Firmware Upload NG");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                            }
                        }
                        ofd.Dispose();
                    }
                    else
                    {
                        frmMessage fm = new frmMessage(validFW.msgErr);
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                else
                {
                    frmMessage fm = new frmMessage("Please enter SBC IP");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
        }

        private void Version_Request(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                int index = dgvChamberStatus.SelectedRows[0].Index;

                cbChBdFWVersion.SelectedIndex = -1;
                cbChBdFWVersion.Items.Clear();

                var chamber = GlobalClass.Chamber[index];

                int alive = 0;
                for (int i = 0; i < chamber.Box.mnt.ch_ver.Length; i++)
                {
                    alive= chamber.Box.mnt.ch_ver[i];
                    if (alive > 0)
                    {
                        cbChBdFWVersion.Items.Add("Channel Board" + ((i * 4) + 1).ToString() + " Version : " + (alive / 100.0).ToString("F2"));
                    }
                }
                if (cbChBdFWVersion.Items.Count > 0) cbChBdFWVersion.SelectedIndex = 0;
                

                // 23.07.06 HV Version 추가
                cbHVBdFWVersion.SelectedIndex = -1;
                cbHVBdFWVersion.Items.Clear();
                if (chamber.sbc_connected)
                {
                    for (int i = 0; i < chamber.Box.mnt.hv_status.Length; i++)
                    {
                        cbHVBdFWVersion.Items.Add("HV Board" + (i + 1).ToString() + " Version : " + (chamber.Box.mnt.hv_status[i].version / 10.0).ToString("F2"));
                    }
                    if (cbHVBdFWVersion.Items.Count > 0) cbHVBdFWVersion.SelectedIndex = 0;

                    string read_master = string.Empty, read_kernel = string.Empty, read_temp = string.Empty, read_fan = string.Empty;
                    lbMasBdFWVersion.Text = "SBC fw version";
                    lbTempBdFWVersion.Text = "Temp board fw version(Board1 / Board2 / Board3 / Board4)";
                    lbFanBdFWVersion.Text = "Fan board fw version";
                    string result_str = chamber.sbc_client.MasterBdFWVersionCheck(ref read_master, ref read_kernel, ref read_temp, ref read_fan);

                    if (result_str.CompareTo("SUCCESS") == 0)
                    {
                        if (read_master != string.Empty && read_kernel != string.Empty)
                            lbMasBdFWVersion.Text = read_master/* + " / " + read_kernel*/;
                        else lbMasBdFWVersion.Text = "Version check error";

                        if (read_temp != string.Empty) lbTempBdFWVersion.Text = read_temp.Replace(',', '/');
                        else lbTempBdFWVersion.Text = "Version check error";

                        if (read_fan != string.Empty) lbFanBdFWVersion.Text = read_fan;
                        else lbFanBdFWVersion.Text = "Version check error";
                        //GlobalFunctionClass.PopupSuccess("ServoValve Read Success");
                    }
                    else GlobalFunctionClass.PopupWarning("Version Check Fail(" + result_str + ")");
                }
                //else GlobalFunctionClass.PopupWarning("");
            }
        }


        private void btnFMSSet_Click(object sender, EventArgs e)
        {
            frmFMSSettings ffs = new frmFMSSettings();
            ffs.StartPosition = FormStartPosition.CenterScreen;
            ffs.ShowDialog();
            bool change = ffs.Change();
            ffs.Dispose();

            if (change)
            {
                frm.FMSConnect();
                frm.MESConnect();
            }
        }

        private void timerIPCStatus_Tick(object sender, EventArgs e)
        {
            int chamber_count = GlobalClass.Chamber.Length;
            var chambers = GlobalClass.Chamber;
            for (int i=0;i< chamber_count;i++)
            {
                if(i<dgvChamberStatus.Rows.Count)
                {
                    if(chambers[i]!=null)
                    {
                        dgvChamberStatus.Rows[i].Cells["gvBayFloor"].Value = chambers[i].bay.ToString() + "-" + chambers[i].floor.ToString();
                        int connect_cnt = 0;
                        if(chambers[i].enable)
                        {
                            if (chambers[i].sbc_connected)
                            {
                                dgvChamberStatus.Rows[i].Cells["gvSBC"].Style.BackColor = Color.Lime;
                                connect_cnt++;
                            }
                            else dgvChamberStatus.Rows[i].Cells["gvSBC"].Style.BackColor = Color.White;
                            if (chambers[i].plc_connected)
                            {
                                dgvChamberStatus.Rows[i].Cells["gvPLC"].Style.BackColor = Color.Lime;
                                connect_cnt++;
                            }
                            else dgvChamberStatus.Rows[i].Cells["gvPLC"].Style.BackColor = Color.White;
                        }
                        dgvChamberStatus.Rows[i].Cells["gvConnect"].Value = (connect_cnt > 0) ? "Connect(" + connect_cnt.ToString() + ")" : "Disconnect";
                    }
                }
            }
        }


        private void cbMonitoringEnable_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox c = sender as CheckBox;
            if (c.Checked)
            {
                tbMonitorBrokerIP.Enabled = true;
            }
            else
            {
                tbMonitorBrokerIP.Enabled = false;
            }
        }

        private void btnVacuSetting_Click(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                int index = dgvChamberStatus.SelectedRows[0].Index;
                frmVacuumSettings fvs = new frmVacuumSettings(index);
                fvs.StartPosition = FormStartPosition.CenterScreen;
                fvs.Show();
            }
        }

        private void btnVersion_Click(object sender, EventArgs e)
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

        private void btnUserBayFloorSet_Click(object sender, EventArgs e)
        {
            if (dgvChamberStatus.SelectedRows.Count > 0)
            {
                int index = dgvChamberStatus.SelectedRows[0].Index;
                int bay = cbBay.SelectedIndex + 1;
                int floor = cbFloor.SelectedIndex + 1;
                bool duplicate = false;
                foreach (ChamberProcessClass chamber in GlobalClass.Chamber)
                {
                    if ((chamber.bay == bay) && (chamber.floor == floor))
                    {
                        duplicate = true;
                        break;
                    }
                }
                if (!duplicate)
                {
                    GlobalClass.Chamber[index].bay = bay;
                    GlobalClass.Chamber[index].floor = floor;
                }
                else
                {
                    form.frmMessage msg = new form.frmMessage("overlap(bay&&floor)");
                    msg.Show();

                }
            }


        }

        private void cbIdelRun_CheckedChanged(object sender, EventArgs e)
        {
            bool check = cbIdleRun.Checked;
            for (int i=0; i<GlobalClass.Chamber.Length;i++)
            {
                GlobalClass.Chamber[i].IdleRun = check;
            }
        }

        private void label7_DoubleClick(object sender, EventArgs e)
        {
            if (label3.Visible)
            {
                label3.Visible = false;
                btnUserConfigEdit.Visible = false;
            }
            else
            {
                label3.Visible = true;
                btnUserConfigEdit.Visible = true;
            }
        }
    }
}
