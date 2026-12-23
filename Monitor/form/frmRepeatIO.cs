using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.GlobalClass;

namespace Monitor.form
{
    public partial class frmRepeatIO : Form
    {
        #region 멤버변수
        private int row = 0;
        private int stateIdleRun = 0;
        private int stateIdleRunCnt = 0;
        private int stateIdleRunTarget = 0;
        private int stateIdleRunType = 0;
        private int stateShutter = 0;
        private int stateShutterType = 0;
        private int stateShutterTarget = 0;
        private int stateShutterCnt = 0;
        private Stopwatch swShutter = new Stopwatch();
        private int stateDamper = 0;
        private int stateDamperType = 0;
        private int stateDamperTarget = 0;
        private int stateDamperCnt = 0;
        private Stopwatch swDamper = new Stopwatch();
        private int timeout = 8000;
        private bool set = true, reset = false;
        private bool timerShutterstop = false;
        private bool timerDamperstop = false;
        private int stateCleanTrayCnt = 0;
        private int stateCleanTrayTarget = 0;
        private Stopwatch swCleanTray = new Stopwatch();
        private int cleanUpHoldingTime = 10000;
        private int cleanDwHoldingTime = 10000;
        private float targetCleanUpPosition = 200;
        private float targetCleanDwPosition = 0;
        private bool timerCleanTraystop = false;
        private int stateCleanTray = 0;
        private int timeoutClean = 20000;
        private short cleanTraySpeed = 30;
        private int stateCylinder = 0;
        private bool plc_control_enable = false;
        private ushort old_idle_status = 0;
        private Stopwatch swIdleRun = new Stopwatch();
        private bool FMSLoadingCheck = false;
        private bool EquipmentInit = false;
        private RecipeInfoClass rcpclass = new RecipeInfoClass();

        enum FatigueItem
        {
            Shutter = 0,
            Damper
        }
        enum FatigueType
        {
            Count = 0,
            Time
        }
        enum FatigueSate
        {
            Stop = 0,
            Run,
            Complete,
            Held
        }
        #endregion
        private int chamber_index = -1;
        #region form
        public frmRepeatIO(int index)
        {
            InitializeComponent();
            chamber_index = index;
            cbMesTestItem.DataSource = Enum.GetValues(typeof(MES_REQUEST_TYPE));
            UpdateControlTexts(this.Controls, SettingInfoClass.LANG);

            bcTabControl1.TabPages.Remove(this.tabPage1);
            bcTabControl1.TabPages.Remove(this.tabPage2);
            bcTabControl1.TabPages.Remove(this.tabPage3);
        }

        private void UpdateControlTexts(Control.ControlCollection controls, string culture)
        {
            foreach (Control control in controls)
            {
                if (control is Button || control is Label || control is CheckBox || control is RadioButton || control is BCCustomControls.BCControls.BCToggleButton)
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
                    }
                }

                if (control.Controls.Count > 0)
                {
                    UpdateControlTexts(control.Controls, culture);
                }
            }
        }

        private void frmRepeatIO_Load(object sender, EventArgs e)
        {
            int index = chamber_index;
            if (index < 0) return;
            var chamber = GlobalClass.Chamber[index];
            this.Text = ("Chamber " + chamber.bay + " - " + chamber.floor).ToString();

            for (int i = 0; i < GlobalClass.MAX_PROCESS_TYPE_CNT; i++) cbProcessType.Items.Add(i + 1);
            for (int i = 0; i < GlobalClass.MAX_PROCESS_NO_CNT; i++) cbProcessNo.Items.Add(i + 1);
            cbProcessType.SelectedIndex = 0;
            cbProcessNo.SelectedIndex = 0;

            //groupBox3.Visible = SettingInfoClass.SafetyLocalTest;
            groupBox3.Visible = true;

            cbSafetyTestItem.Items.Clear();
            cbSafetyTestItem.Items.AddRange(GlobalClass.SafetyTestItem);
            cbSafetyTestItem.SelectedIndex = 0;

            cbChannel.Items.Clear();
            string name = string.Empty;
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                name = (i + 1).ToString();
                cbChannel.Items.Add(name);
            }
            if (cbChannel.Items.Count > 0) cbChannel.SelectedIndex = 0;

            timerRealData.Enabled = true;

            //lbChamber.Text = "Stage" + GlobalClass.chamber[boxsel].StageNum.ToString("D3") + " status";
            if (SettingInfoClass.plcSettings[index].CheckCountOrTime == "Count")
            {
                rbIdleRunCount.Checked = true;
                rbIdleRunTime.Checked = false;
            }
            else if (SettingInfoClass.plcSettings[index].CheckCountOrTime == "Time")
            {
                rbIdleRunCount.Checked = false;
                rbIdleRunTime.Checked = true;
            }

            Fatigue_Initial();
        }

        private void frmRepeatIO_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (timerRealData != null)
            {
                timerRealData.Enabled = false;
                timerRealData.Stop();
                timerRealData = null;
            }
            if (timerFatigueShutter != null)
            {
                timerFatigueShutter.Enabled = false;
                timerFatigueShutter.Stop();
                timerFatigueShutter = null;
            }
            if (timerFatigueDamper != null)
            {
                timerFatigueDamper.Enabled = false;
                timerFatigueDamper.Stop();
                timerFatigueDamper = null;
            }
            if (timerFatigueCleanTray != null)
            {
                timerFatigueCleanTray.Enabled = false;
                timerFatigueCleanTray.Stop();
                timerFatigueCleanTray = null;
            }
        }

        private void frmRepeatIO_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 종료 시 run check
            bool repeatCheck = false;
            string type = string.Empty;
            int sel = chamber_index;
            if (sel >= 0)
            {
                var chamber = GlobalClass.Chamber[sel];
                StressTestData stressData = chamber.GetStressTestData();

                if (stressData.align.status)
                {
                    repeatCheck = true;
                    type = "Cylinder";
                }
                else if (stressData.cal.status)
                {
                    repeatCheck = true;
                    type = "Calibration Cylinder";
                }
                else if (stressData.lift.status)
                {
                    repeatCheck = true;
                    type = "Driver Up&Down";
                }
                else if (stressData.shutter.status)
                {
                    repeatCheck = true;
                    type = "Shutter";
                }
                else if (stressData.damper.status)
                {
                    repeatCheck = true;
                    type = "Damper";
                }
            }

            if (repeatCheck)
            {
                frmMessage fm = new frmMessage($"Please stop the ongoing {type} fatigue test.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
                e.Cancel = true;
            }
        }
        #endregion

       

        #region timer event
        private void timerRealData_Tick(object sender, EventArgs e)
        {
#if false
            timerRealData.Enabled = false;
            #region PLC Status
                        object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                        object[] writedata = frm.PLC_Write_Data_View(boxsel, row);
                        if ((readdata != null) && (readdata.Length > 0))
                        {
                            ushort ioCard02 = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.Dummy_Card_02]);
                            if ((ioCard02 & 0x02) > 0) // product
                            {
                                plc_control_enable = false;
                            }
                            else if ((ioCard02 & 0x20) > 0) // maint
                            {
                                plc_control_enable = false;
                            }
                            else // remote일 때만 Mode 변경 가능
                            {
                                plc_control_enable = true;
                            }

                            if (Convert.ToBoolean(readdata[(int)GlobalClass.PLC_Read_Index.C_LocalInitialJob_Comp]))
                            {
                                btnIdleInitial.BackColor = btnFmsLoadReq.BackColor = Color.LimeGreen;
                                EquipmentInit = true;
                            }
                            else
                            {
                                btnIdleInitial.BackColor = btnFmsLoadReq.BackColor = Color.FromArgb(78, 78, 78);
                                EquipmentInit = false;
                            }
                
                            // idle run state 최신화 부분
                            // count
                            ushort CylinderTrayCnt = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.W_Cylinder_Tray_Count_Feedback]);
                            ushort ShutterDamperCnt = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.W_Shutter_Damper_Count_Feedback]);
                            lbIdleRunTrayCount.Text = lbIdleRunCylinderCount.Text = CylinderTrayCnt.ToString();
                            lbIdleRunShutterCount.Text = lbIdleRunDamperCount.Text = ShutterDamperCnt.ToString();
                            // time - local sw? - 생각해보기

                            // state - 0: Stopped,1: Running,2: Complete,3: Error(Timeout)
                            ushort IdleRunStatus = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.W_LocalTypeJob_Status]);
                            if (IdleRunStatus == (ushort)LOCAL_TYPE_STATUS.COMPLETE || IdleRunStatus == (ushort)LOCAL_TYPE_STATUS.ERROR) // complete                
                                old_idle_status = IdleRunStatus;
                            if (IdleRunStatus == (ushort)LOCAL_TYPE_STATUS.COMPLETE || IdleRunStatus == (ushort)LOCAL_TYPE_STATUS.ERROR) // complete or error
                            {
                                if (swIdleRun.IsRunning) swIdleRun.Stop();
                            }                
                            if (old_idle_status == (ushort)LOCAL_TYPE_STATUS.COMPLETE || old_idle_status == (ushort)LOCAL_TYPE_STATUS.ERROR)
                                lbIdleRunState.Text = GlobalClass.IdleRunStatus[old_idle_status];
                            else lbIdleRunState.Text = GlobalClass.IdleRunStatus[IdleRunStatus];

                            if (swIdleRun.IsRunning)
                            {
                                lbIdleRunTime.Text = string.Format("{0:00}:{1:00}:{2:00}", swIdleRun.Elapsed.Hours, swIdleRun.Elapsed.Minutes, swIdleRun.Elapsed.Seconds);
                                lbIdleRunActPos.Text = readdata[(int)GlobalClass.PLC_Read_Index.DW_DriveActPos].ToString();
                            }
                        }
            
                        if ((writedata != null) && (writedata.Length > 0))
                        {
                            if (Convert.ToBoolean(writedata[(int)GlobalClass.PLC_Write_Index.C_LocalTypeJob_Abort]))
                            {
                                lbIdleRunState.Text = "Stopping";
                            }
                        }
                        readdata = null;
                        writedata = null;
            #endregion

            #region Fatigue Test for FAT 23.11.18 
                        if (stateShutter == (int)FatigueSate.Stop) lbFatShutterState.Text = "Stop";
                        else if (stateShutter == (int)FatigueSate.Run) lbFatShutterState.Text = "Run";
                        else if (stateShutter == (int)FatigueSate.Complete) lbFatShutterState.Text = "Complete";
                        else lbFatShutterState.Text = "Held";

                        if (stateDamper == (int)FatigueSate.Stop) lbFatDamperState.Text = "Stop";
                        else if (stateDamper == (int)FatigueSate.Run) lbFatDamperState.Text = "Run";
                        else if (stateDamper == (int)FatigueSate.Complete) lbFatDamperState.Text = "Complete";
                        else lbFatDamperState.Text = "Held";

                        if (stateCleanTray == (int)FatigueSate.Stop) lbFatCleanTrayState.Text = "Stop";
                        else if (stateCleanTray == (int)FatigueSate.Run) lbFatCleanTrayState.Text = "Run";
                        else if (stateCleanTray == (int)FatigueSate.Complete) lbFatCleanTrayState.Text = "Complete";
                        else lbFatCleanTrayState.Text = "Held";

                        lbFatShutterCount.Text = stateShutterCnt.ToString();
                        if (swShutter.IsRunning)
                            lbFatShutterTime.Text = string.Format("{0:00}:{1:00}:{2:00}", swShutter.Elapsed.Hours, swShutter.Elapsed.Minutes, swShutter.Elapsed.Seconds);

                        lbFatDamperCount.Text = stateDamperCnt.ToString();
                        if (swDamper.IsRunning)
                            lbFatDamperTime.Text = string.Format("{0:00}:{1:00}:{2:00}", swDamper.Elapsed.Hours, swDamper.Elapsed.Minutes, swDamper.Elapsed.Seconds);

                        ltbCleanFatCount.Text = stateCleanTrayCnt.ToString();
                        if (swCleanTray.IsRunning)
                        {
                            lbFatCleanTrayTime.Text = string.Format("{0:00}:{1:00}:{2:00}", swCleanTray.Elapsed.Hours, swCleanTray.Elapsed.Minutes, swCleanTray.Elapsed.Seconds);
                
                            if ((readdata != null) && (readdata.Length > 0))
                            {
                                lbActPos.Text = readdata[(int)GlobalClass.PLC_Read_Index.DW_DriveActPos].ToString();
                            }
                        }
            #endregion

            #region MES & FMS
                        if (frm.MES_Connect_Check()) lbMesConn.Text = "Connected";
                        else lbMesConn.Text = "Disconnected";

                        if (frm.FMS_Connect_Check()) lbFmsConn.Text = "Connected";
                        else lbFmsConn.Text = "Disconnected";

                        if (FMSLoadingCheck) lbCurState.Text = "Checking tray loading status";            
                        else lbCurState.Text = "Stopped";

                        /*
                        if (SettingInfoClass.FMS_ENABLE)
                        {
                            lbFMSChamberStatus.Text = GlobalClass.Current_Status_List_FMS[GlobalClass.chamber[boxsel].mes_info.Status];
                            lbFMSChamberTrayType.Text = GlobalClass.Current_TrayType_List_FMS[GlobalClass.chamber[boxsel].mes_info.TrayType];
                            lbFMSChamber
                            L.Text = GlobalClass.Current_State_List[GlobalClass.chamber[boxsel].packML_info.Get()];
                        }
                        */
            #endregion
            timerRealData.Enabled = true;
#endif
            // 24.09.10 Fatigue 추가 - yth
            int sel = chamber_index;
            if (sel >= 0)
            {
                var chamber = GlobalClass.Chamber[sel];
                StressTestData stressData = chamber.GetStressTestData();

                if (stressData.align.sw != null)
                {
                    lbCylCount.Text = stressData.align.cnt.ToString();
                    lbCylTime.Text = string.Format("{0:00}:{1:00}:{2:00}", stressData.align.sw.Elapsed.Hours, stressData.align.sw.Elapsed.Minutes, stressData.align.sw.Elapsed.Seconds);
                    lbCylState.Text = stressData.align.status ? "Run" : "Stop";

                    lbCaliCount.Text = stressData.cal.cnt.ToString();
                    lbCaliTime.Text = string.Format("{0:00}:{1:00}:{2:00}", stressData.cal.sw.Elapsed.Hours, stressData.cal.sw.Elapsed.Minutes, stressData.cal.sw.Elapsed.Seconds);
                    lbCaliState.Text = stressData.cal.status ? "Run" : "Stop";

                    lbTrayCount.Text = stressData.lift.cnt.ToString();
                    lbTrayTime.Text = string.Format("{0:00}:{1:00}:{2:00}", stressData.lift.sw.Elapsed.Hours, stressData.lift.sw.Elapsed.Minutes, stressData.lift.sw.Elapsed.Seconds);
                    lbTrayState.Text = stressData.lift.status ? "Run" : "Stop";

                    lbShutterCount.Text = stressData.shutter.cnt.ToString();
                    lbShutterTime.Text = string.Format("{0:00}:{1:00}:{2:00}", stressData.shutter.sw.Elapsed.Hours, stressData.shutter.sw.Elapsed.Minutes, stressData.shutter.sw.Elapsed.Seconds);
                    lbShutterState.Text = stressData.shutter.status ? "Run" : "Stop";

                    lbDamperCount.Text = stressData.damper.cnt.ToString();
                    lbDamperTime.Text = string.Format("{0:00}:{1:00}:{2:00}", stressData.damper.sw.Elapsed.Hours, stressData.damper.sw.Elapsed.Minutes, stressData.damper.sw.Elapsed.Seconds);
                    lbDamperState.Text = stressData.damper.status ? "Run" : "Stop";
                }

                lbTrayPosition.Text = chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition.ToString("F1");
            }
        }

        private void timerFatigueShutter_Tick(object sender, EventArgs e)
        {
        }

        private void timerFatigueDamper_Tick(object sender, EventArgs e)
        {
        }

        private void timerFatigueCleanTray_Tick(object sender, EventArgs e)
        {
        }
#endregion

#region button click
       

        private void btnCleaningTrayControl_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnCleanRun):
                    {
                        if (!int.TryParse(tbCleanCount.Text, out stateCleanTrayTarget))
                        {
                            frmMessage fm = new frmMessage("Failed to enter the Count!");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            break;
                        }
                        timerCleanTraystop = false;
                        stateCleanTrayCnt = 0;

                        // tray up setting
                        if (int.TryParse(tbCleanUpTime.Text, out int upval)) cleanUpHoldingTime = upval * 1000;
                        if (int.TryParse(tbCleanDwTime.Text, out int dwval)) cleanDwHoldingTime = dwval * 1000;
                        if (int.TryParse(tbCleanTimeout.Text, out int timeout)) timeoutClean = timeout * 1000;
                        if (short.TryParse(tbCleanSpd.Text, out short speed)) cleanTraySpeed = speed;
                        float.TryParse(tbCleanUpPosition.Text, out targetCleanUpPosition);
                        float.TryParse(tbCleanDwPosition.Text, out targetCleanDwPosition);

                        lbFatCleanTrayType.Text = $"Count ({stateCleanTrayTarget})";
                        stateCleanTray = (int)FatigueSate.Run;
                        timerFatigueCleanTray.Enabled = true;
                        swCleanTray.Restart();
                        LogClass.LogAdd("Cleaning Tray Repeat Test Start", HISTORY_LEVEL.MIDDLE);
                    }
                    break;
                case nameof(btnCleanStop):
                    {
                        timerCleanTraystop = true;
                        timerFatigueCleanTray.Stop();
                        swCleanTray.Stop();
                        stateCleanTray = (int)FatigueSate.Stop;
                        LogClass.LogAdd("Cleaning Tray Repeat Test Stop", HISTORY_LEVEL.MIDDLE);
                    }
                    break;
            }
        }


        private void timerTrayLoadingCheck_Tick(object sender, EventArgs e)
        {
#if false
            timerTrayLoadingCheck.Enabled = false;
            if (FMSLoadingCheck)
            {
                // 조건(셔터 Close, Tray Engage, Tray Tilt Error 없을 시) 만족 시 Timer 종료 및 Job Set 실행
                object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                ushort ioCard08 = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.Dummy_Card_08]);
                //GlobalClass.chamber[boxsel].mes_info.ProcessReady = false;

                if ((ioCard08 & 0x100) < 1 && (ioCard08 & 0x200) < 1 && (ioCard08 & 0x400) > 0 && (ioCard08 & 0x800) > 0 && (ioCard08 & 0x40) < 1)
                {
                    //홀더인증하고 홀더인증 응답 OK시 수행
                    if (SettingInfoClass.MES_ENABLE)
                    {
                        if (frm.MES_Connect_Check())
                        {
                            if (GlobalClass.chamber[boxsel].mes_info.ProcessReady)
                            {
                                bool pass = false;
                                Stopwatch messw = new Stopwatch();
                                frm.MES_Request(boxsel, (int)MES_REQUEST_INDEX.INFEED, null);
                                messw.Restart();
                                while (true)
                                {
                                    if (GlobalClass.chamber[boxsel].mes_info.infedOkRes)
                                    {
                                        pass = true;
                                        break;
                                    }

                                    if (messw.ElapsedMilliseconds > 10000)
                                    {
                                        LogClass.LogAdd("Job Set Fail(MES Infed Fail)");
                                        break;
                                    }
                                    Application.DoEvents();
                                    Thread.Sleep(1);
                                }
                                messw.Stop();
                                messw = null;
                                /*
                                if (pass)
                                {
                                    GlobalClass.chamber[boxsel].mes_info.manualRun = false;
                                    GlobalClass.chamber[boxsel].mes_info.Holder_UUID = Guid.NewGuid().ToString();
                                    GlobalClass.chamber[boxsel].mes_info.Holder_Attemp = 0;
                                    //frm.MES_Request(boxsel, (int)MES_REQUEST_INDEX.HOLDER_AUTHORIZATION, null);
                                    frm.MES_Request(boxsel, (int)MES_REQUEST_INDEX.HOLDER_AND_RECIPE, null);
                                    messw.Restart();
                                    while (true)
                                    {
                                        if (GlobalClass.chamber[boxsel].mes_info.recipeOkRes)
                                        {
                                            break;
                                        }

                                        if (messw.ElapsedMilliseconds > 10000)
                                        {
                                            LogClass.LogAdd("Job Set Fail(MES Holder Authorization Fail)");
                                            break;
                                        }
                                        Application.DoEvents();
                                        Thread.Sleep(1);
                                    }
                                    messw.Stop();

                                }
                                messw = null;
                                */
                            }
                            else
                            {
                                timerTrayLoadingCheck.Enabled = true; // 조건 불만족 시 반복
                                Trace.WriteLine("Checking Tray Ready status : NG");
                            }
                            
                        }
                        else
                        {
                            LogClass.LogAdd("Job Set Fail(MES Connection Check Fail)");
                        }
                    }
                    else
                    {
                        // 수취 준비 후 start
                        frm.PLC_JobSet(boxsel, cbProcessType.SelectedItem.ToString(), cbProcessNo.SelectedItem.ToString(), row);
                    }



                    // job set
                    //frm.PLC_JobSet(boxsel, "1", "1", row);
                    //Trace.WriteLine("Checking Tray Loading status : OK, JobSet Start");
                }
                else
                {
                    timerTrayLoadingCheck.Enabled = true; // 조건 불만족 시 반복
                    Trace.WriteLine("Checking Tray Loading status : NG");
                }
                readdata = null;
            }   
#endif
        }

    

        private void rbIdleRunCount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbIdleRunCount.Checked)
            {
                tbIdleRunCount.Enabled = true;
                tbIdleRunTime.Enabled = false;
            }
            else
            {
                tbIdleRunCount.Enabled = false;
                tbIdleRunTime.Enabled = true;
            }
        }
#endregion

#region user function


        private void btnFMSChamber_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
#if false
            switch(b.Name)
            {
                case nameof(btnFMSChamberGet):
                    if (GlobalClass.chamber[boxsel].mes_info.Status < cbFMSChamberStatus.Items.Count)
                        cbFMSChamberStatus.SelectedIndex = GlobalClass.chamber[boxsel].mes_info.Status;

                    if (GlobalClass.chamber[boxsel].mes_info.TrayType < cbFMSChamberTrayType.Items.Count)
                        cbFMSChamberTrayType.SelectedIndex = GlobalClass.chamber[boxsel].mes_info.TrayType;

                    if (cbFMSChamberManualP.Items.Contains(GlobalClass.chamber[boxsel].mes_info.ToManualPort))
                    {
                        cbFMSChamberManualP.SelectedIndex = cbFMSChamberManualP.Items.IndexOf(GlobalClass.chamber[boxsel].mes_info.ToManualPort);
                    }
                    GlobalFunctionClass.PopupSuccess("FMS Chamber Status Get Success");
                    break;
                case nameof(btnFMSChamberSet):

                    GlobalClass.chamber[boxsel].mes_info.Status = cbFMSChamberStatus.SelectedIndex;
                    GlobalClass.chamber[boxsel].mes_info.TrayType = cbFMSChamberTrayType.SelectedIndex;
                    GlobalClass.chamber[boxsel].mes_info.ToManualPort = cbFMSChamberManualP.SelectedItem.ToString();
                    GlobalFunctionClass.PopupSuccess("FMS Chamber Status Set Success");
                    break;
                case nameof(btnMESChamberGet):
                    tbMESChamberTrayID.Text = GlobalClass.chamber[boxsel].mes_info.TrayID;
                    tbMESChamberRecipe.Text = GlobalClass.chamber[boxsel].mes_info.RcpID;
                    GlobalFunctionClass.PopupSuccess("MES Chamber Status Get Success");
                    break;
                case nameof(btnMESChamberSet):
                    GlobalClass.chamber[boxsel].mes_info.TrayID = tbMESChamberTrayID.Text;
                    GlobalClass.chamber[boxsel].mes_info.BufferTrayID = tbMESChamberTrayID.Text;
                    GlobalClass.chamber[boxsel].mes_info.RcpID = tbMESChamberRecipe.Text;
                    GlobalFunctionClass.PopupSuccess("MES Chamber Status Set Success");
                    break;
                case nameof(btnMESChamberRcpSet):
                    bool pass = false;
                    bool old_version = false;
                    RecipePackData rcp = new RecipePackData();
                    rcp.recipe = new RecipeData[GlobalClass.MAX_RECIPE_STEP_CNT];
                    rcp.recipe_cnt = 0;
                    try
                    {
                        string rcp_path = SettingInfoClass.RecipePath + cbProcessType.SelectedItem.ToString() + "-" + cbProcessNo.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;

                        string read_data = string.Empty;
                        // file 검사
                        if (!File.Exists(rcp_path)) throw new Exception("File not found");

                        // recipe format 검사 
                        read_data = IniClass.GetIniValue("RECIPE", "RECIPECELL1", rcp_path);
                        if (read_data == string.Empty) throw new Exception("File format does not match ");


                        // recipe
                        rcpclass.Load(rcp_path);
                        for (int i = 0; i < GlobalClass.MAX_RECIPE_STEP_CNT; i++)
                        {
                            if (rcpclass.rcpinfo.recipe[i].data[1].CompareTo("NONE") != 0) rcp.recipe_cnt++;
                            rcp.recipe[i].data = new string[GlobalClass.MAX_RECIPE_LIST];
                            for (int j = 0; j < GlobalClass.MAX_RECIPE_LIST; j++)
                            {
                                if (j == 1 && !old_version)
                                {
                                    switch (rcpclass.rcpinfo.recipe[i].data[j])
                                    {
                                        case "NONE": rcp.recipe[i].data[j] = "0"; break;
                                        case "Rest": rcp.recipe[i].data[j] = "1"; break;
                                        case "CC Charge": rcp.recipe[i].data[j] = "2"; break;
                                        case "CCCV Charge": rcp.recipe[i].data[j] = "3"; break;
                                        case "CC Discharge": rcp.recipe[i].data[j] = "4"; break;
                                        case "CCCV Discharge": rcp.recipe[i].data[j] = "5"; break;
                                        case "OCV": rcp.recipe[i].data[j] = "6"; break;
                                    }
                                }
                                else if (j == 7)
                                {
                                    if (rcpclass.rcpinfo.recipe[i].data[j] != string.Empty)
                                        rcp.recipe[i].data[j] = GlobalFunctionClass.GetMV(double.Parse(rcpclass.rcpinfo.recipe[i].data[j])).ToString();
                                    else rcp.recipe[i].data[j] = string.Empty;
                                }
                                else rcp.recipe[i].data[j] = rcpclass.rcpinfo.recipe[i].data[j];
                            }
                        }
                        // contact
                        rcp.contact.data = new string[GlobalClass.MAX_CONTACT_LIST];
                        for (int j = 0; j < GlobalClass.MAX_CONTACT_LIST; j++)
                        {
                            rcp.contact.data[j] = rcpclass.rcpinfo.contact.data[j];
                        }
                        // protectoin
                        rcp.protection.data = new string[GlobalClass.MAX_PROTECTION_LIST];
                        for (int j = 0; j < GlobalClass.MAX_PROTECTION_LIST; j++)
                        {
                            rcp.protection.data[j] = rcpclass.rcpinfo.protection.data[j];
                        }
                        pass = true;
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine("MES Rcp Write Exception:" + ex.Message);
                    }
                    if (pass)
                    {
                        GlobalClass.chamber[boxsel].mes_info.rcp = rcp;
                        GlobalFunctionClass.PopupSuccess("MES Chamber Rcp Set Success");
                    }
                    break;
            }
#endif
        }

        private void btnProcessInfo_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel >= 0)
            {
                frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[sel].Box.recipe);
                frc.StartPosition = FormStartPosition.CenterScreen;
                frc.ShowDialog();
                frc.Dispose();
                frc = null;
            }
            else GlobalFunctionClass.PopupError("Please select a chamber");
        }

        private void btnMESChamberRcpSet_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel >= 0)
            {
                string rcp_path = SettingInfoClass.RecipePath + cbProcessType.SelectedItem.ToString() + "-" + cbProcessNo.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                GlobalClass.Chamber[sel].Box.recipe.Load(rcp_path);
            }
            else GlobalFunctionClass.PopupError("Please select a chamber");
        }

        private void btnSafetyRun_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel >= 0)
            {
                if (GlobalClass.Chamber[sel].sbc_client.SafetyRun((cbSafetyTestItem.SelectedIndex + 1).ToString(), string.Empty, (cbChannel.SelectedIndex + 1).ToString()))
                {
                    GlobalFunctionClass.PopupSuccess("Safety Run Success");
                }
                else
                {
                    GlobalFunctionClass.PopupWarning("Safety Run Fail");
                }
            }
            else GlobalFunctionClass.PopupError("Please select a chamber");
        }

        private void btnMESChamberGet_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel >= 0)
            {
                tbMESChamberTrayID.Text = GlobalClass.Chamber[sel].tray_id;
                tbMESChamberRecipe.Text = GlobalClass.Chamber[sel].mes_info.RecipeID;
                GlobalFunctionClass.PopupSuccess("MES Chamber Status Get Success");
            }
            else GlobalFunctionClass.PopupError("Please select a chamber");
        }

        private void btnMESChamberSet_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel >= 0)
            {
                GlobalClass.Chamber[sel].tray_id = tbMESChamberTrayID.Text;
                GlobalClass.Chamber[sel].mes_info.RecipeID = tbMESChamberRecipe.Text;
                GlobalFunctionClass.PopupSuccess("MES Chamber Status Set Success");
            }
            else GlobalFunctionClass.PopupError("Please select a chamber");
        }
        private void btnMesTest_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel >= 0)
            {

                OPERATION_COMMAND type = OPERATION_COMMAND.MES_HOLDER_MANUAL_TEST;
                if ((MES_REQUEST_TYPE)cbMesTestItem.SelectedIndex == MES_REQUEST_TYPE.HOLDER_AUTHORIZATION)
                {
                    GlobalClass.Chamber[sel].mes_info.Holder_UUID = Guid.NewGuid().ToString();
                    GlobalClass.Chamber[sel].mes_info.Holder_Attemp = 0;
                    type = OPERATION_COMMAND.MES_HOLDER_MANUAL_TEST;
                }
                else if ((MES_REQUEST_TYPE)cbMesTestItem.SelectedIndex == MES_REQUEST_TYPE.RECIPE_INFORMATION)
                {
                    GlobalClass.Chamber[sel].mes_info.Recipe_UUID = Guid.NewGuid().ToString();
                    GlobalClass.Chamber[sel].mes_info.Recipe_Attemp = 0;
                    type = OPERATION_COMMAND.MES_RECIPE_MANUAL_TEST;
                }
                else
                {
                    GlobalClass.Chamber[sel].mes_info.Traceability_UUID = Guid.NewGuid().ToString();
                    GlobalClass.Chamber[sel].mes_info.Traceability_Attemp= 0;
                    type = OPERATION_COMMAND.MES_TRACE_MANUAL_TEST;
                }

                GlobalClass.Chamber[sel].MESResponseQueue.Clear();
#if false
                QueueClass.MESRequestAdd(GlobalClass.Chamber[sel], (MES_REQUEST_TYPE)cbMesTestItem.SelectedIndex);
#else
                // test - Manual Mode Test(ChamberProcessClass - Manual)          
                GlobalClass.Chamber[sel].OperCommand(type);
#endif
            }
            else GlobalFunctionClass.PopupError("Please select a chamber");
        }

        private void btnMESManualRun_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }
            GlobalClass.Chamber[sel].mes_info.RunCellCnt = 0;
            Array.Clear(GlobalClass.Chamber[sel].mes_info.UseCh, 0, GlobalClass.MAX_CHANNEL);
            GlobalClass.Chamber[sel].mes_info.recipeOkRes = false;
            GlobalClass.Chamber[sel].mes_info.infedOkRes = false;

            GlobalClass.Chamber[sel].mes_info.manualRun = true;
            GlobalClass.Chamber[sel].mes_info.Holder_UUID = Guid.NewGuid().ToString();
            GlobalClass.Chamber[sel].mes_info.Holder_Attemp = 0;

            {
                
                GlobalClass.Chamber[sel].mes_info.rcp = GlobalClass.Chamber[sel].Box.recipe.rcpinfo;
                GlobalClass.Chamber[sel].mes_info.recipeRetry = false;
                GlobalClass.Chamber[sel].MESResponseQueue.Clear();
                QueueClass.MESRequestAdd(GlobalClass.Chamber[sel], MES_REQUEST_TYPE.HOLDER_AUTHORIZATION);
                bool mes_res_complete = false;
                Stopwatch timeout_check = new Stopwatch();
                timeout_check.Start();
                while (!mes_res_complete)
                {
                    if (GlobalClass.Chamber[sel].MESResponseQueue.Count > 0)
                    {
                        if (GlobalClass.Chamber[sel].MESResponse(GlobalClass.Chamber[sel].MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.HOLDER_AUTHORIZATION))
                        {
                            mes_res_complete = true;
                            GlobalFunctionClass.PopupSuccess("MES Response HOLDER_AUTHORIZATION");
                        }
                    }
                    if (timeout_check.ElapsedMilliseconds >= 5000)
                    {
                        GlobalFunctionClass.PopupError("MES Response HOLDER_AUTHORIZATION ");
                        break;
                    }
                    Thread.Sleep(1000);
                    Application.DoEvents();
                }
                if(mes_res_complete)
                {
                    QueueClass.MESRequestAdd(GlobalClass.Chamber[sel], MES_REQUEST_TYPE.RECIPE_INFORMATION);
                    timeout_check.Restart();
                    mes_res_complete = false;
                    while (!mes_res_complete)
                    {
                        if (GlobalClass.Chamber[sel].MESResponseQueue.Count > 0)
                        {
                            if (GlobalClass.Chamber[sel].MESResponse(GlobalClass.Chamber[sel].MESResponseQueue.Dequeue(), MES_REQUEST_TYPE.RECIPE_INFORMATION))
                            {
                                mes_res_complete = true;
                                GlobalFunctionClass.PopupSuccess("MES Response RECIPE_INFORMATION");
                            }
                        }
                        if (timeout_check.ElapsedMilliseconds >= 5000)
                        {
                            GlobalFunctionClass.PopupError("MES Response RECIPE_INFORMATION ");
                            break;
                        }
                        Thread.Sleep(1000);
                        Application.DoEvents();
                    }
                }
            }

        }

        private void btnFmsTest_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }
            if (GlobalClass.Chamber[sel].enable)
            {
                if(cbFmsTestItem.SelectedIndex==(int)FMS_REQUEST_TYPE.Manual_command)
                {
                    GlobalClass.Chamber[sel].fms_info.ManualCmdFrom = tbFrom.Text;
                    GlobalClass.Chamber[sel].fms_info.ManualCmdTo = tbTo.Text;
                }
                QueueClass.FMSRequestAdd(GlobalClass.Chamber[sel], (FMS_REQUEST_TYPE)cbFmsTestItem.SelectedIndex);
            }
            else
            {
                frmMessage fm = new frmMessage("MES disconnected");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }

        }

        private void btnFmsUnloadReq_Click(object sender, EventArgs e)
        {
            if (!GlobalClass.FMSConnect)
            {
                GlobalFunctionClass.PopupError("FMS is not connected.");
                return;
            }
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }


            GlobalClass.Chamber[sel].fms_info.Status = GlobalClass.CURRENT_STATUS_FMS.UnloadRequest;
            GlobalClass.Chamber[sel].fms_info.UnloadToPort = GlobalClass.CURRENT_UNLOAD_TO_PORT.Output;
        }

        private void btnFmsLoadReq_Click_1(object sender, EventArgs e)
        {
            if (!GlobalClass.FMSConnect)
            {
                GlobalFunctionClass.PopupError("FMS is not connected.");
                return;
            }
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }

            //GlobalClass.Chamber[sel].packML_info.Set(GlobalClass.CURRENT_STATE.RESETTING); // load request는 resetting에서 진행
                                                                                                            // 여기서 status를 LoadRequest 로 바꾸기? - 어디선가는 바꿔놔야 eqp_status_all에서도 알아서 바뀔텐데 어디서?
                                                                                                            //bool ret = frm.FMS_Request(boxsel, (int)FMS_REQUEST_TYPE.Eqp_status); // eqp status
            GlobalClass.Chamber[sel].fms_info.Status = GlobalClass.CURRENT_STATUS_FMS.LoadRequest;
            GlobalClass.Chamber[sel].fms_info.TrayType = GlobalClass.CURRENT_TRAYTYPE_FMS.Production_Tray;
        
            {
                // Timer 동작, 조건(셔터 Close, Tray Engage, Tray Tilt Error 없을 시) 만족 시 Timer 종료 및 Job Set 실행
                GlobalClass.Chamber[sel].fms_info.ProcessReady = false;
                timerTrayLoadingCheck.Enabled = true;
                FMSLoadingCheck = true;
            }

            
        }

        private void btnFmsLoadStop_Click(object sender, EventArgs e)
        {

        }


        private void btnIdleInitial_Click(object sender, EventArgs e)
        {
            int sel_index = chamber_index;
            var chamber = GlobalClass.Chamber[sel_index];
            {
                int floor = chamber.floor;
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DriveCtrl, true);

                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayCylinderCtrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_CalibrationTrayPowerCtrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MainVacuumCtrl, true);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane1Ctrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane2Ctrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_VentLane3Ctrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorSideCtrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DoorCenterCtrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_DamperCtrl, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_WaterCooling1Ctrl, true);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_WaterCooling2Ctrl, true);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_Buzzer, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ServoValveOn, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ServoValveOff, true);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOn, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_JogOff, true);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, false);
                chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, true);
            }
        }
        // 24.09.10 Fatigue 추가 - yth
#region Fatigue 
        private void Fatigue_Initial()
        {
            btnCylStop.BackColor = Color.LimeGreen;
            btnCaliStop.BackColor = Color.LimeGreen;
            btnTrayStop.BackColor = Color.LimeGreen;
            btnShutterStop.BackColor = Color.LimeGreen;
            btnDamperStop.BackColor = Color.LimeGreen;
        }

        private void rbType_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            switch (rb.Name)
            {
                case nameof(rbCylCount):
                    {
                        tbCylCount.Enabled = rbCylCount.Checked;
                        tbCylTime.Enabled = !rbCylCount.Checked;
                    }
                    break;
                case nameof(rbCaliCount):
                    {
                        tbCaliCount.Enabled = rbCaliCount.Checked;
                        tbCaliTime.Enabled = !rbCaliCount.Checked;
                    }
                    break;
                case nameof(rbTrayCount):
                    {
                        tbTrayCount.Enabled = rbTrayCount.Checked;
                        tbTrayTime.Enabled = !rbTrayCount.Checked;
                    }
                    break;
                case nameof(rbShutterCount):
                    {
                        tbShutterCount.Enabled = rbShutterCount.Checked;
                        tbShutterTime.Enabled = !rbShutterCount.Checked;
                    }
                    break;
                case nameof(rbDamperCount):
                    {
                        tbDamperCount.Enabled = rbDamperCount.Checked;
                        tbDamperTime.Enabled = !rbDamperCount.Checked;
                    }
                    break;
            }
        }

        private void btnFatigueRun_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }

            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnCylRun):
                    {
                        var stress = new StressTestSetData();
                        stress.set_type = rbCylCount.Checked ? STRESS_TEST_END_TYPE.COUNT : STRESS_TEST_END_TYPE.TIME;
                        UInt32.TryParse(tbCylCount.Text, out stress.set_cnt);
                        UInt32.TryParse(tbCylTime.Text, out stress.set_min);
                        UInt32.TryParse(tbCylDelay.Text, out stress.set_delay_milli);
                        UInt32.TryParse(tbCylTimeout.Text, out stress.set_timeout_sec);
                        stress.state = STRESS_TEST_STATE.START;
                        GlobalClass.Chamber[sel].SetStressTestAlignData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_ALIGN);
                        lbCylType.Text = rbCylCount.Checked ? $"Count({tbCylCount.Text})" : $"Time({tbCylTime.Text}min)";

                        btnCylRun.BackColor = Color.LimeGreen;
                        btnCylStop.BackColor = Color.White;
                        btnCylPause.BackColor = Color.White;
                        btnCylContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnCaliRun):
                    {
                        var stress = new StressTestSetData();
                        stress.set_type = rbCaliCount.Checked ? STRESS_TEST_END_TYPE.COUNT : STRESS_TEST_END_TYPE.TIME;
                        UInt32.TryParse(tbCaliCount.Text, out stress.set_cnt);
                        UInt32.TryParse(tbCaliTime.Text, out stress.set_min);
                        UInt32.TryParse(tbCaliDelay.Text, out stress.set_delay_milli);
                        UInt32.TryParse(tbCaliTimeout.Text, out stress.set_timeout_sec);
                        stress.state = STRESS_TEST_STATE.START;
                        GlobalClass.Chamber[sel].SetStressTestCalData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_CAL);
                        lbCaliType.Text = rbCaliCount.Checked ? $"Count({tbCaliCount.Text})" : $"Time({tbCaliTime.Text}min)";

                        btnCaliRun.BackColor = Color.LimeGreen;
                        btnCaliStop.BackColor = Color.White;
                        btnCaliPause.BackColor = Color.White;
                        btnCaliContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnTrayRun):
                    {
                        var stress = new StressTestSetData();
                        stress.set_type = rbTrayCount.Checked ? STRESS_TEST_END_TYPE.COUNT : STRESS_TEST_END_TYPE.TIME;
                        UInt32.TryParse(tbTrayCount.Text, out stress.set_cnt);
                        UInt32.TryParse(tbTrayTime.Text, out stress.set_min);
                        UInt32.TryParse(tbTrayDelay.Text, out stress.set_delay_milli);
                        UInt32.TryParse(tbTrayTimeout.Text, out stress.set_timeout_sec);
                        stress.state = STRESS_TEST_STATE.START;
                        GlobalClass.Chamber[sel].SetStressTestLiftData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_LIFT);
                        lbTrayType.Text = rbTrayCount.Checked ? $"Count({tbTrayCount.Text})" : $"Time({tbTrayTime.Text}min)";

                        btnTrayRun.BackColor = Color.LimeGreen;
                        btnTrayStop.BackColor = Color.White;
                        btnTrayPause.BackColor = Color.White;
                        btnTrayContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnShutterRun):
                    {
                        var stress = new StressTestSetData();
                        stress.set_type = rbShutterCount.Checked ? STRESS_TEST_END_TYPE.COUNT : STRESS_TEST_END_TYPE.TIME;
                        UInt32.TryParse(tbShutterCount.Text, out stress.set_cnt);
                        UInt32.TryParse(tbShutterTime.Text, out stress.set_min);
                        UInt32.TryParse(tbShutterDelay.Text, out stress.set_delay_milli);
                        UInt32.TryParse(tbShutterTimeout.Text, out stress.set_timeout_sec);
                        stress.state = STRESS_TEST_STATE.START;
                        GlobalClass.Chamber[sel].SetStressTestShutterData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_SHUTTER);
                        lbShutterType.Text = rbShutterCount.Checked ? $"Count({tbShutterCount.Text})" : $"Time({tbShutterTime.Text}min)";

                        btnShutterRun.BackColor = Color.LimeGreen;
                        btnShutterStop.BackColor = Color.White;
                        btnShutterPause.BackColor = Color.White;
                        btnShutterContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnDamperRun):
                    {
                        var stress = new StressTestSetData();
                        stress.set_type = rbDamperCount.Checked ? STRESS_TEST_END_TYPE.COUNT : STRESS_TEST_END_TYPE.TIME;
                        UInt32.TryParse(tbDamperCount.Text, out stress.set_cnt);
                        UInt32.TryParse(tbDamperTime.Text, out stress.set_min);
                        UInt32.TryParse(tbDamperDelay.Text, out stress.set_delay_milli);
                        UInt32.TryParse(tbDamperTimeout.Text, out stress.set_timeout_sec);
                        stress.state = STRESS_TEST_STATE.START;
                        GlobalClass.Chamber[sel].SetStressTestDamperData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_DEMPER);
                        lbDamperType.Text = rbDamperCount.Checked ? $"Count({tbDamperCount.Text})" : $"Time({tbDamperTime.Text}min)";

                        btnDamperRun.BackColor = Color.LimeGreen;
                        btnDamperStop.BackColor = Color.White;
                        btnDamperPause.BackColor = Color.White;
                        btnDamperContinue.BackColor = Color.White;
                    }
                    break;
            }
        }

        private void btnFatigueStop_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }

            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnCylStop):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.STOP;
                        GlobalClass.Chamber[sel].SetStressTestAlignData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_ALIGN);

                        btnCylRun.BackColor = Color.White;
                        btnCylStop.BackColor = Color.LimeGreen;
                        btnCylPause.BackColor = Color.White;
                        btnCylContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnCaliStop):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.STOP;
                        GlobalClass.Chamber[sel].SetStressTestCalData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_CAL);

                        btnCaliRun.BackColor = Color.White;
                        btnCaliStop.BackColor = Color.LimeGreen;
                        btnCaliPause.BackColor = Color.White;
                        btnCaliContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnTrayStop):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.STOP;
                        GlobalClass.Chamber[sel].SetStressTestLiftData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_LIFT);

                        btnTrayRun.BackColor = Color.White;
                        btnTrayStop.BackColor = Color.LimeGreen;
                        btnTrayPause.BackColor = Color.White;
                        btnTrayContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnShutterStop):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.STOP;
                        GlobalClass.Chamber[sel].SetStressTestShutterData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_SHUTTER);

                        btnShutterRun.BackColor = Color.White;
                        btnShutterStop.BackColor = Color.LimeGreen;
                        btnShutterPause.BackColor = Color.White;
                        btnShutterContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnDamperStop):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.STOP;
                        GlobalClass.Chamber[sel].SetStressTestDamperData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_DEMPER);

                        btnDamperRun.BackColor = Color.White;
                        btnDamperStop.BackColor = Color.LimeGreen;
                        btnDamperPause.BackColor = Color.White;
                        btnDamperContinue.BackColor = Color.White;
                    }
                    break;
            }
        }

        private void btnFatiguePause_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }

            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnCylPause):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE;
                        GlobalClass.Chamber[sel].SetStressTestAlignData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_ALIGN);

                        btnCylRun.BackColor = Color.White;
                        btnCylStop.BackColor = Color.White;
                        btnCylPause.BackColor = Color.LimeGreen;
                        btnCylContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnCaliPause):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE;
                        GlobalClass.Chamber[sel].SetStressTestCalData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_CAL);

                        btnCaliRun.BackColor = Color.White;
                        btnCaliStop.BackColor = Color.White;
                        btnCaliPause.BackColor = Color.LimeGreen;
                        btnCaliContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnTrayPause):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE;
                        GlobalClass.Chamber[sel].SetStressTestLiftData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_LIFT);

                        btnTrayRun.BackColor = Color.White;
                        btnTrayStop.BackColor = Color.White;
                        btnTrayPause.BackColor = Color.LimeGreen;
                        btnTrayContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnShutterPause):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE;
                        GlobalClass.Chamber[sel].SetStressTestShutterData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_SHUTTER);

                        btnShutterRun.BackColor = Color.White;
                        btnShutterStop.BackColor = Color.White;
                        btnShutterPause.BackColor = Color.LimeGreen;
                        btnShutterContinue.BackColor = Color.White;
                    }
                    break;
                case nameof(btnDamperPause):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE;
                        GlobalClass.Chamber[sel].SetStressTestDamperData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_DEMPER);

                        btnDamperRun.BackColor = Color.White;
                        btnDamperStop.BackColor = Color.White;
                        btnDamperPause.BackColor = Color.LimeGreen;
                        btnDamperContinue.BackColor = Color.White;
                    }
                    break;
            }
        }

        private void btnFatigueContinue_Click(object sender, EventArgs e)
        {
            int sel = chamber_index;
            if (sel < 0)
            {
                GlobalFunctionClass.PopupError("Please select a chamber");
                return;
            }

            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnCylContinue):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE_TO_START;
                        GlobalClass.Chamber[sel].SetStressTestAlignData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_ALIGN);

                        btnCylRun.BackColor = Color.White;
                        btnCylStop.BackColor = Color.White;
                        btnCylPause.BackColor = Color.White;
                        btnCylContinue.BackColor = Color.LimeGreen;
                    }
                    break;
                case nameof(btnCaliContinue):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE_TO_START;
                        GlobalClass.Chamber[sel].SetStressTestCalData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_CAL);

                        btnCaliRun.BackColor = Color.White;
                        btnCaliStop.BackColor = Color.White;
                        btnCaliPause.BackColor = Color.White;
                        btnCaliContinue.BackColor = Color.LimeGreen;
                    }
                    break;
                case nameof(btnTrayContinue):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE_TO_START;
                        GlobalClass.Chamber[sel].SetStressTestLiftData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_LIFT);

                        btnTrayRun.BackColor = Color.White;
                        btnTrayStop.BackColor = Color.White;
                        btnTrayPause.BackColor = Color.White;
                        btnTrayContinue.BackColor = Color.LimeGreen;
                    }
                    break;
                case nameof(btnShutterContinue):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE_TO_START;
                        GlobalClass.Chamber[sel].SetStressTestShutterData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_SHUTTER);

                        btnShutterRun.BackColor = Color.White;
                        btnShutterStop.BackColor = Color.White;
                        btnShutterPause.BackColor = Color.White;
                        btnShutterContinue.BackColor = Color.LimeGreen;
                    }
                    break;
                case nameof(btnDamperContinue):
                    {
                        var stress = new StressTestSetData();
                        stress.state = STRESS_TEST_STATE.PAUSE_TO_START;
                        GlobalClass.Chamber[sel].SetStressTestDamperData(stress);
                        GlobalClass.Chamber[sel].OperCommand(OPERATION_COMMAND.STRESS_TEST_DEMPER);

                        btnDamperRun.BackColor = Color.White;
                        btnDamperStop.BackColor = Color.White;
                        btnDamperPause.BackColor = Color.White;
                        btnDamperContinue.BackColor = Color.LimeGreen;
                    }
                    break;
            }
        }
#endregion

#region DryRun

        struct DryRunSetting
        {
            public int chamber_index;
            public float pos_up;
            public float pos_down;
            public int time_up_holding;
            public int time_down_holding;
            public int count_repeat;
            public int time_repeat;
            public float speed_move;
            public int time_out;
            public bool count_or_time;
            public int align_cnt;
            public int align_check_cnt;
            public int shutter_check_cnt;
            public int dry_process_cnt;
            public int seq_delay;
        }
        Queue<DryRunSetting> RunMsg = new Queue<DryRunSetting>();
        Queue<bool> DryrunStopMsg = new Queue<bool>();


        private void btnIdleRun_Click(object sender, EventArgs e)
        {
            float fdat = 0f;
            int index = chamber_index;

            DryRunSetting drun = new DryRunSetting();
            drun.chamber_index = index;
            drun.pos_up=float.Parse(tbIdleRunUpPosition.Text);
            drun.pos_down = float.Parse(tbIdleRunDwPosition.Text);
            drun.time_up_holding = int.Parse(tbIdleRunUpTime.Text);
            drun.time_down_holding = int.Parse(tbIdleRunDwTime.Text);
            drun.count_repeat = int.Parse(tbIdleRunCount.Text);
            drun.time_repeat = int.Parse(tbIdleRunTime.Text);
            drun.speed_move = float.Parse(tbIdleRunSpd.Text);
            drun.time_out = int.Parse(tbIdleRunTimeout.Text);
            drun.seq_delay = int.Parse(tbSeqDelay.Text);
            
            Dryrun_oper_seq = OPERATION_SEQUENCE.NONE;
            drun.align_cnt = 0;
            drun.align_check_cnt = 0;
            drun.dry_process_cnt = 0;
            drun.shutter_check_cnt = 0;
            
            if (rbIdleRunCount.Checked)
            {
                drun.count_or_time = true;

                if (drun.count_repeat == 0)
                {
                    frmMessage fm = new frmMessage("Dry Run Count 0");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.Show();
                    btnIdleRun.BackColor = Color.FromArgb(78, 78, 78);
                }
                else
                {
                    RunMsg.Enqueue(drun);
                    btnIdleRun.BackColor = Color.Lime;
                    timerDryRun.Start();
                    Dryrun_Time.Restart();
                }
            }
            else 
            {
                drun.count_or_time = false;

                if (drun.time_repeat == 0)
                {
                    frmMessage fm = new frmMessage("Dry Run Time 0");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.Show();
                    btnIdleRun.BackColor = Color.FromArgb(78, 78, 78);
                }
                else
                {
                    RunMsg.Enqueue(drun);
                    btnIdleRun.BackColor = Color.Lime;
                    timerDryRun.Start();
                    Dryrun_Time.Restart();
                }
            }
            if (float.TryParse(tbIdleRunUpPosition.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunUpPosition", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (float.TryParse(tbIdleRunUpTime.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunUpTime", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (float.TryParse(tbIdleRunDwPosition.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunDwPosition", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (float.TryParse(tbIdleRunDwTime.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunDwTime", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (float.TryParse(tbIdleRunCount.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunCount", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (float.TryParse(tbIdleRunTime.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunTime", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (float.TryParse(tbIdleRunSpd.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunSpd", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (float.TryParse(tbIdleRunTimeout.Text, out fdat))
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "IdleRunTimeout", fdat.ToString(), SettingInfoClass.IniPath);
            }
            if (rbIdleRunCount.Checked)
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "CheckCountOrTime", "Count", SettingInfoClass.IniPath);
            }
            else if(rbIdleRunTime.Checked)
            {
                IniClass.SetIniValue("CHAMBER" + (index + 1).ToString(), "CheckCountOrTime", "Time", SettingInfoClass.IniPath);
            }
        }

        private void btnIdleStop_Click(object sender, EventArgs e)
        {
            DryrunStopMsg.Enqueue(true);
            Dryrun_Time.Stop();
            btnIdleRun.BackColor = Color.FromArgb(78, 78, 78);
        }

        OPERATION_SEQUENCE Dryrun_oper_seq = OPERATION_SEQUENCE.NONE;
        Stopwatch Dryrun_oper_timeout = new Stopwatch();
        Stopwatch Dryrun_Time = new Stopwatch();
        Stopwatch swSeqDelay = new Stopwatch();
        DryRunSetting dryRun = new DryRunSetting();

        private void timerDryRun_Tick(object sender, EventArgs e)
        {
            timerDryRun.Enabled = false;
            bool bstop = false;
            if (RunMsg.Count>0) dryRun = RunMsg.Dequeue();
            var setting = dryRun;
            var chamber = GlobalClass.Chamber[setting.chamber_index];
            int floor = chamber.floor;
            string fail_msg = string.Empty;
            bool complete = false;
            
            switch (Dryrun_oper_seq)
            {
                case OPERATION_SEQUENCE.NONE:
                    chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl, false);
                    Dryrun_oper_seq = OPERATION_SEQUENCE.SHUTTER_CLOSE_CHECK;
                    Dryrun_oper_timeout.Restart();
                    break;

                case OPERATION_SEQUENCE.SHUTTER_CLOSE_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_out * 1000))
                    {
                        if (chamber.Plc.PLC_Input.pre.ShutterDown)
                        {
                            Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_SIDE_FW;
                            swSeqDelay.Restart();
                            dryRun.shutter_check_cnt++;
                        }
                    }
                    else 
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        Dryrun_oper_timeout.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_FW:
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, true);
                        Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_SIDE_FW_CHECK;
                        Dryrun_oper_timeout.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_FW_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_out * 1000))
                    {
                        if (chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Inlet1 && chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Inlet2 && chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Outlet)
                        {
                            if (dryRun.align_cnt == 1)
                                Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_CENTER_FW;
                            else Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_SIDE_BW;
                            dryRun.align_check_cnt += 1;
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        swSeqDelay.Stop();
                        Dryrun_oper_timeout.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_BW:
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, false);
                        Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK;
                        Dryrun_oper_timeout.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_SIDE_BW_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_out * 1000))
                    {
                        if (chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Outlet)
                        {
                            Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_CENTER_FW;
                            dryRun.align_check_cnt += 1;
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        swSeqDelay.Stop();
                        Dryrun_oper_timeout.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_FW:
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, true);
                        Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_CENTER_FW_CHECK;
                        Dryrun_oper_timeout.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_FW_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_out * 1000))
                    {
                        if (chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Center1 && chamber.Plc.PLC_Input.pre.TrayAlignCylFwd_Center2)
                        {
                            if(dryRun.align_cnt ==1) Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_ALL_FW;
                            else Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_CENTER_BW;

                            dryRun.align_check_cnt += 1;

                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        swSeqDelay.Stop();
                        Dryrun_oper_timeout.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_BW:
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, false);
                        Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK;
                        Dryrun_oper_timeout.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_CENTER_BW_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_out * 1000))
                    {
                        if (chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Center1 && chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Center2)
                        {
                            Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_ALL_FW;
                            dryRun.align_check_cnt += 1;
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        swSeqDelay.Stop();
                        Dryrun_oper_timeout.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_ALL_FW: //Align Complete
                    dryRun.align_cnt += 1;
                    if (dryRun.align_cnt <= 1) Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_SIDE_FW;
                    else Dryrun_oper_seq = OPERATION_SEQUENCE.TRAY_UP;
                    swSeqDelay.Restart();
                    break;

                case OPERATION_SEQUENCE.TRAY_UP:
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MoveSpeed, setting.speed_move);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_Position_2, setting.pos_up);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 2);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                        Dryrun_oper_seq = OPERATION_SEQUENCE.TRAY_UP_CHECK;
                        Dryrun_oper_timeout.Restart();
                        swSeqDelay.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.TRAY_UP_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_up_holding * 1000))
                    {
                        if (((Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) >= chamber.Plc.PLC_Motor_Drive_Value.Position_2 - 1)&&
                            (Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) <= chamber.Plc.PLC_Motor_Drive_Value.Position_2 + 1) )
                            && chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            Dryrun_oper_seq = OPERATION_SEQUENCE.TRAY_DOWN;
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        Dryrun_oper_timeout.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.TRAY_DOWN:
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MoveSpeed, setting.speed_move);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_Position_1, setting.pos_down);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)PLC_WRITE_ADDRESS.DW_MovePosIndex, 1);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOff, false);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_MoveOn, true);
                        Dryrun_oper_seq = OPERATION_SEQUENCE.TRAY_DOWN_CHECK;
                        Dryrun_oper_timeout.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE.TRAY_DOWN_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_down_holding * 1000))
                    {
                        if (((Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) >= (chamber.Plc.PLC_Motor_Drive_Value.Position_1-1))&&
                            (Math.Truncate(chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition) <= (chamber.Plc.PLC_Motor_Drive_Value.Position_1+1))) 
                            && chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                        {
                            Dryrun_oper_seq = OPERATION_SEQUENCE.ALIGN_ALL_BW;
                            Dryrun_oper_timeout.Stop();
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        Dryrun_oper_timeout.Stop();
                        swSeqDelay.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.ALIGN_ALL_BW: //사이드, 센터 후진
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignSideCtrl, false);
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_AlignFrontCtrl, false);
                        dryRun.align_check_cnt += 1;
                        swSeqDelay.Restart();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.SHUTTER_OPEN;
                    }
                    break;

                case OPERATION_SEQUENCE.SHUTTER_OPEN:
                    if (swSeqDelay.ElapsedMilliseconds >= dryRun.seq_delay)
                    {
                        swSeqDelay.Stop();
                        chamber.plc_client.WriteRegistersAdd(floor, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)PLC_WRITE_ADDRESS.C_ShutterCtrl, true);
                        Dryrun_oper_seq = OPERATION_SEQUENCE.SHUTTER_OPEN_CHECK;
                        Dryrun_oper_timeout.Restart();
                    }
                    break;

                case OPERATION_SEQUENCE.SHUTTER_OPEN_CHECK:
                    if (Dryrun_oper_timeout.ElapsedMilliseconds <= (setting.time_out * 1000))
                    {
                        if (chamber.Plc.PLC_Input.pre.ShutterUp)
                        {
                            Dryrun_oper_seq = OPERATION_SEQUENCE.DONE;
                            swSeqDelay.Restart();
                            dryRun.shutter_check_cnt++;
                        }
                    }
                    else
                    {
                        fail_msg = Dryrun_oper_seq.ToString();
                        Dryrun_oper_seq = OPERATION_SEQUENCE.FAIL;
                        Dryrun_oper_timeout.Stop();
                    }
                    break;

                case OPERATION_SEQUENCE.DONE:
                    dryRun.dry_process_cnt += 1;
                    if (setting.count_or_time)
                    {
                        if (dryRun.dry_process_cnt >= setting.count_repeat)
                            complete = true;
                    }
                    else
                    {
                        if ((Dryrun_Time.Elapsed.TotalHours >= (setting.time_repeat))) //시간단위
                            complete = true;
                    }
                    if (complete)
                    {
                        frmMessage fm = new frmMessage("Dry Run Complete");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.Show();
                        bstop = true;
                        Dryrun_Time.Stop();
                        btnIdleRun.BackColor = Color.FromArgb(78, 78, 78);
                    }
                    else
                    {
                        dryRun.align_cnt = 0;
                        Dryrun_oper_seq = OPERATION_SEQUENCE.NONE;
                    }
                    break;

                case OPERATION_SEQUENCE.FAIL:
                    break;
            }
            if (Dryrun_oper_seq == OPERATION_SEQUENCE.FAIL)
            {
                frmMessage fm = new frmMessage("Dry Run Fail\r\n" + fail_msg);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.Show();
                bstop = true;
            }

            lbIdleRunType.Text = dryRun.count_repeat.ToString();
            lbIdleRunTime.Text = Dryrun_Time.Elapsed.ToString(@"d\.h\:mm\:ss");
            lbIdleRunActPos.Text = chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition.ToString("F1");
            lbIdleRunTrayCount.Text = dryRun.dry_process_cnt.ToString(); ;
            lbIdleRunCylinderCount.Text = dryRun.align_check_cnt.ToString();
            lbIdleRunShutterCount.Text = dryRun.shutter_check_cnt.ToString();
            if(DryrunStopMsg.Count>0)
            {
                DryrunStopMsg.Dequeue();
                btnIdleRun.BackColor = Color.FromArgb(78, 78, 78);
            }
            else if (bstop)
            {
                btnIdleRun.BackColor = Color.FromArgb(78, 78, 78);
            }
            else timerDryRun.Enabled = true;
        }
#endregion
#endregion
    }
}
