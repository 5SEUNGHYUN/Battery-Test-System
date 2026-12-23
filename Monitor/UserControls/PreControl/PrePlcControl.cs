// icons by icon8

using BCCustomControls.BCControls;
using EnsisFormation;
using EnsisFormation.Controls;
using Monitor.Core.DataResults;
using Monitor.form;
using Monitor.userclass;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.EquipmentClass;

namespace IPC_PC.Controls
{
    public partial class PrePlcControl : UserControl
    {

        int m_iAxis = 0;

        bool m_bJog = false;
        bool m_bLimit = false;
        bool m_bOverLoad = false;
        bool m_bHome = false;
        bool m_bRls_while_Home_Seq = false;
        bool m_bTickUpLimitCountOk = false;
        bool m_bUp_After_Rls_Check = false;
        private bool m_prevPulseCheck1 = false;  // 펄스체크 1 이전 상태 저장
        private bool m_currentPulseCheck1 = false; // // 펄스체크 1 현재 상태
        private int m_current_tick = 0; // tick 변수
        private static System.Timers.Timer m_PulseCheck1Timer;

        MOTOR_STATE m_motor_state = MOTOR_STATE.NONE;
        HOME_SEQ_STATE m_home_seq_state = HOME_SEQ_STATE.NONE;

        List<string> modeList = Enum.GetNames(typeof(UNIT_MODE)).ToList();
        // Enumerator
        public enum ePRODUCTMODE : int
        {
            MANUAL,
            MAINTENANCE,
            PRODUCTION
        };

        public PrePlcControl()
        {
            InitializeComponent();

            togSideGuide.OnBackColor = togSideGuide.FbOffColor;
            togSideGuide.OffBackColor = togSideGuide.FbOffColor;
            togPush.OnBackColor = togPush.FbOffColor;
            togPush.OffBackColor = togPush.FbOffColor;
            togGuideUpDown.OnBackColor = togGuideUpDown.FbOffColor;
            togGuideUpDown.OffBackColor = togGuideUpDown.FbOffColor;
            btnJogHome.BackgroundColor = btnJogHome.FbOffColor;

            togDoorlock1.OnBackColor = togDoorlock1.FbOffColor;
            togDoorlock1.OffBackColor = togDoorlock1.FbOffColor;
            if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
            {
                timerInputView.Enabled = true;
                //StartCheckPulseCheck1Tick();
            }

            //cbModeList.Items.Clear();
            //cbModeList.Items.AddRange(modeList.Skip(1).ToArray());
            //cbModeList.SelectedIndex = 2;
        }

        private void togJogEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (togJogEnable.Checked == true)
            {
                m_bJog = true;
                m_motor_state = MOTOR_STATE.STOP;
                btnTrayUp.ImageIndex = imgPlcControl.Images.IndexOfKey("up.png"); //9;
                btnTrayDown.ImageIndex = imgPlcControl.Images.IndexOfKey("down.png"); //2;
            }
            else
            {
                m_bJog = false;
                m_motor_state = MOTOR_STATE.STOP;
                btnTrayUp.ImageIndex = imgPlcControl.Images.IndexOfKey("upload.png");//11;
                btnTrayDown.ImageIndex = imgPlcControl.Images.IndexOfKey("download.png");  //3;
            }

            // connected 보고, home 하기? 아니면 사용자가 직접 홈 치고 보도록? 일단 home 센서 on 되면 tick 0으로 세팅
        }

        private void togChargeModuleMcOn_CheckedChanged(object sender, EventArgs e)
        {
            BCToggleButton bt = sender as BCToggleButton;
            if (bt.Checked)
                Motion.SetDO(OUTPUT.OUT_CHARGE_MODULE_MC_ON, 1);
            else
                Motion.SetDO(OUTPUT.OUT_CHARGE_MODULE_MC_ON, 0);

            //Motion.ServoOn(m_iAxis, bt.Checked);
        }

        private void btnJogHome_Click(object sender, EventArgs e)
        {
            //if (Motion.stsIn[(int)INPUT.IN_CALIBRATION_CYLINDER_FW].on) Motion.Home(m_iAxis);
            //else MessageBox.Show("Please Check the Calibration Cylinder On State");
            m_motor_state = MOTOR_STATE.HOME;
            timerMotorOperate.Enabled = true;
        }

        private void btnTrayUp_MouseUp(object sender, MouseEventArgs e)
        {
            //if (m_bJog)
            //{
            //    if (Motion.stsIn[(int)INPUT.IN_CALIBRATION_CYLINDER_FW].on) Motion.Stop(m_iAxis);
            //    else MessageBox.Show("Please Check the Calibration Cylinder On State");
            //}
            if (m_bJog)
            {
                m_motor_state = MOTOR_STATE.STOP;
                timerMotorOperate.Enabled = true;
            }
        }

        private void btnTrayUp_MouseDown(object sender, MouseEventArgs e)
        {
            //if (m_bJog)
            //{
            //    if (Motion.stsIn[(int)INPUT.IN_CALIBRATION_CYLINDER_FW].on) Motion.JogMove(m_iAxis, JOG_DIR.JOG_UP, AutoMotion.TrayJogSpeed);
            //    else MessageBox.Show("Please Check the Calibration Cylinder On State");
            //}
            if(m_bJog)
            {
                m_motor_state = MOTOR_STATE.UP;
                timerMotorOperate.Enabled = true;
            }
        }


        private void btnTrayUp_Click(object sender, EventArgs e)
        {
            //if(Motion.stsIn[(int)INPUT.IN_CALIBRATION_CYLINDER_FW].on) Motion.AbsMove(m_iAxis, AutoMotion.TrayMaxUp);
            //else MessageBox.Show("Please Check the Calibration Cylinder On State");
            m_motor_state = MOTOR_STATE.UP;
            timerMotorOperate.Enabled = true;
        }

        private void btnTrayDown_Click(object sender, EventArgs e)
        {
            //if (Motion.stsIn[(int)INPUT.IN_CALIBRATION_CYLINDER_FW].on) Motion.AbsMove(m_iAxis, AutoMotion.TrayMaxDown);
            //else MessageBox.Show("Please Check the Calibration Cylinder On State");

            m_motor_state = MOTOR_STATE.HOME; //down -> home 으로 변경 (down이면 모터가 하한까지 내려가고 알람띄우고 정지됨)
            timerMotorOperate.Enabled = true;
        }

        private void btnJigSet_Click(object sender, EventArgs e)
        {
            int _upTickCount = 0;
            if (!int.TryParse(txtTrayUpTick.Texts, out _upTickCount)) _upTickCount = 400; // 임시 400
            Motion.Tray_Up_Tick_Limit_Count = _upTickCount;

            //AutoMotion.TrayMaxUp = int.Parse(txtTrayUpPos.Texts);
            //AutoMotion.TrayMaxDown = int.Parse(txtTrayDownPos.Texts);
            //AutoMotion.TrayJogSpeed = double.Parse(txtTrayJogSpeed.Texts);

            timerTickPositionCheck.Interval = (int.TryParse(txtTickCheckInterval.Texts, out int _interval) ? _interval : 8);
            m_PulseCheck1Timer.Interval = (int.TryParse(txtTickCheckInterval.Texts, out _interval) ? _interval : 8);
            string strSection = "TRAY";
            IniClass.SetIniValue(SettingInfoClass.IniPath, strSection, "Tray_Up_Tick_Limit_Count", Motion.Tray_Up_Tick_Limit_Count);
            //IniClass.SetIniValue(SettingInfoClass.IniPath, strSection, "TrayMaxUp", AutoMotion.TrayMaxUp);
            //IniClass.SetIniValue(SettingInfoClass.IniPath, strSection, "TrayMaxDown", AutoMotion.TrayMaxDown);
            //IniClass.SetIniValue(SettingInfoClass.IniPath, strSection, "TrayJogSpeed", AutoMotion.TrayJogSpeed);

            frmMessage fms = new frmMessage("Successfully saved Tray Up Tick Limit Count");
            fms.StartPosition = FormStartPosition.CenterScreen;
            fms.ShowDialog();
            fms.Dispose();
            fms = null;
        }

        private void PlcControl_Load(object sender, EventArgs e)
        {
            txtTrayUpTick.Texts = Motion.Tray_Up_Tick_Limit_Count.ToString();
            //txtTrayDownTick.Texts = Motion.Tray_Up_Tick_Limit_Count.ToString();
            //txtTrayJogSpeed.Texts = AutoMotion.TrayJogSpeed.ToString("F3");

            if(Motion.m_bConnectIO) //IO보드의 연결상태 확인
            {
                togChargeModuleMcOn.Checked = Motion.stsIn2[(int)INPUT2.INOUT1_CHARGE_MODULE_MC_ON].on;
                togSideGuide.Checked = (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD].on && Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD].on);
                togGuideUpDown.Checked = Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on;
                togPush.Checked = Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on;
                togJogEnable.Checked = m_bJog;
            }
        }

        private void btnTrayDown_MouseUp(object sender, MouseEventArgs e)
        {
            //if (m_bJog)
            //{
            //    if (Motion.stsIn[(int)INPUT.IN_CALIBRATION_CYLINDER_FW].on) Motion.Stop(m_iAxis);
            //    else MessageBox.Show("Please Check the Calibration Cylinder On State");
            //}
            if (m_bJog)
            {
                m_motor_state = MOTOR_STATE.STOP;
                timerMotorOperate.Enabled = true;
            }
        }

        private void btnEmergency_Click(object sender, EventArgs e)
        {
            timerMotorOperate.Enabled = false;
            m_motor_state = MOTOR_STATE.NONE;
            m_home_seq_state = HOME_SEQ_STATE.NONE;
            QueueClass.EmergencyStop.Enqueue(true);
        }

        List<AlarmPack> alarmlist = new List<AlarmPack>();

        private void btnAlarmReset_Click(object sender, EventArgs e)
        {
            Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 0);
            Motion.SetDO(OUTPUT.OUT_BUZZER1, 0);
            Motion.SetDO(OUTPUT.OUT_BUZZER4, 0);

            alarmlist.Clear();

            {
                var list = GlobalClass.PCSAlarmsList();
                alarmlist.AddRange(list);
            }

            //for (int i = 0; i < GlobalClass.Chamber.Length; i++) //여러 챔버용
            //{
            //    if (GlobalClass.Chamber[i].enable)
            //    {
            //        var list = GlobalClass.Chamber[i].CurrentAlarmsList();
            //        alarmlist.AddRange(list);
            //    }
            //}

            if (GlobalClass.Chamber[0].enable) //선행기용
            {
                var list = GlobalClass.Chamber[0].CurrentAlarmsList();
                alarmlist.AddRange(list);
            }

            for (int i = 0; i < alarmlist.Count; i++)
            {
                GlobalClass.PCSAlarmsRemove((EnumClass.ALARM_CODE)alarmlist[i].index, DateTime.Now);// index 안맞음, PCSAlarmList 받고나서 CurrentAlarmsList 받으니까 alarmList는 정렬이 안되어있음
                GlobalClass.Chamber[0].RemoveAlarm((EnumClass.ALARM_CODE)alarmlist[i].index, alarmlist[i].channel, DateTime.Now);
            }
        }

        private void togGuideUpDown_CheckedChanged(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on && !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on) // Push BWD 상태에서만 Guide 상승 가능
            {
                if (togGuideUpDown.Checked)
                {
                    Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_DOWN, 0);
                    Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_UP, 1);
                }
                else
                {
                    Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_DOWN, 1);
                    Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_UP, 0);
                }
            }
            else
            {
                MessageBox.Show("Tray Push must be < BWD > state.");
            }
        }

        private void togPush_CheckedChanged(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on && !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_DOWN].on) // 상승 상태에서만 조작 가능, 하강 상태에서 Push 조작 불가
            {
                if (togPush.Checked)
                {
                    Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_BWD, 0);
                    Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_FWD, 1);
                }
                else
                {
                    Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_BWD, 1);
                    Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_FWD, 0);
                }
            }
            else
            {
                MessageBox.Show("Tray Guide must be < UP > state.");
            }
        }

        private void togSideGuide_CheckedChanged(object sender, EventArgs e)
        {
            if (togSideGuide.Checked) // 1, 2 전진
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 0);
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 1);
            }
            else // 1, 2 후진
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 1);
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 0);
            }
        }

        private void togDoorlock2_CheckedChanged(object sender, EventArgs e)
        {
            //if (togDoorlock1.Checked)
            //    Motion.SetDO(OUTPUT.OUT_DOORLOCK2_UNLOCK, 1);

            //else
            //    Motion.SetDO(OUTPUT.OUT_DOORLOCK2_UNLOCK, 0);
        }

        private void togDoorlock1_CheckedChanged(object sender, EventArgs e)
        {
            //if (togDoorlock1.Checked)
            //    Motion.SetDO(OUTPUT.OUT_DOORLOCK1_UNLOCK, 1); //도어락은 io리스트에 인풋만 있네?

            //else
            //    Motion.SetDO(OUTPUT.OUT_DOORLOCK1_UNLOCK, 0);
        }

        private void togFan_CheckedChanged(object sender, EventArgs e)
        {
            if (togFan.Checked)
            {
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN1_LEFT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN2_LEFT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN3_LEFT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN4_LEFT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN5_LEFT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN6_LEFT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN7_MIDDLE, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN8_MIDDLE, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN9_MIDDLE, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN10_MIDDLE, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN11_MIDDLE, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN12_MIDDLE, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN13_RIGHT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN14_RIGHT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN15_RIGHT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN16_RIGHT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN17_RIGHT, 1);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN18_RIGHT, 1);
            }
            else
            {
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN1_LEFT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN2_LEFT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN3_LEFT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN4_LEFT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN5_LEFT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN6_LEFT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN7_MIDDLE, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN8_MIDDLE, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN9_MIDDLE, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN10_MIDDLE, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN11_MIDDLE, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN12_MIDDLE, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN13_RIGHT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN14_RIGHT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN15_RIGHT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN16_RIGHT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN17_RIGHT, 0);
                //Motion.SetDO3(INOUTPUT2.INOUT2_FAN18_RIGHT, 0);
            }
        }

        private void ButtonColorChangeInput1(BCToggleButton btb, int io_num)
        {
            btb.OnBackColor = Motion.stsIn[io_num].on ? btb.FbOnColor : btb.FbOffColor;
        }

        private void TrayHomeCheck(BCButton btb, int io_num) //트레이가 홈인지 체크용
        {
            btb.BackColor = (Motion.stsIn[io_num].on && (m_motor_state == MOTOR_STATE.NONE || m_motor_state == MOTOR_STATE.STOP)) ? btb.FbOnColor : btb.FbOffColor;
        }

        private void ButtonColorChangeInput2(BCToggleButton btb, int io_num)
        {
            btb.OnBackColor = Motion.stsIn2[io_num].on ? btb.FbOnColor : btb.FbOffColor;
        }

        private void ButtonColorChangeInput1(BCToggleButton btb, int io_num1, int io_num2)
        {
            btb.OnBackColor = (Motion.stsIn[io_num1].on && Motion.stsIn[io_num2].on) ? btb.FbOnColor : btb.FbOffColor;
        }

        private void ButtonColorChangeInput2(BCToggleButton btb, int io_num1, int io_num2)
        {
            btb.OnBackColor = (Motion.stsIn2[io_num1].on && Motion.stsIn2[io_num2].on) ? btb.FbOnColor : btb.FbOffColor;
        }

        private void ButtonColorChangeInput1(BCToggleButton btb, int io_num1, int io_num2, int io_num3)
        {
            btb.OnBackColor = (Motion.stsIn[io_num1].on && Motion.stsIn[io_num2].on && Motion.stsIn[io_num3].on) ? btb.FbOnColor : btb.FbOffColor;
        }

        private void ButtonColorChangeInput2(BCToggleButton btb, int io_num1, int io_num2, int io_num3)
        {
            btb.OnBackColor = (Motion.stsIn2[io_num1].on && Motion.stsIn2[io_num2].on && Motion.stsIn2[io_num3].on) ? btb.FbOnColor : btb.FbOffColor;
        }

        private void timerInputView_Tick(object sender, EventArgs e)
        {
            int len = Motion.stsIn.Length;
            if (len > 0)
            {
                //btnEmergency.BackColor = !Motion.stsIn[(int)INPUT.IN_EMS_CONTACT1].on ? Color.Red : SystemColors.Control;
                //if (!Motion.stsIn[(int)INPUT.IN_EMS_CONTACT1].on) // EMS 시 SSR 2개 죽임, ems 임시 막아놓음 b접a접 결정안됨 250604
                //{
                //    Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                //    Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                //}
                ButtonColorChangeInput2(togSideGuide, (int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD, (int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD);
                ButtonColorChangeInput2(togPush, (int)INPUT2.INOUT1_TRAY_PUSH_FWD);
                ButtonColorChangeInput2(togGuideUpDown, (int)INPUT2.INOUT1_TRAY_GUIDE_UP);
                ButtonColorChangeInput1(togDoorlock1, (int)INPUT.IN_DOORLOCK1_CONTACT1, (int)INPUT.IN_DOORLOCK1_CONTACT2);
                ButtonColorChangeInput1(togDoorlock2, (int)INPUT.IN_DOORLOCK2_CONTACT1, (int)INPUT.IN_DOORLOCK2_CONTACT2);
                TrayHomeCheck(btnJogHome, (int)INPUT.IN_Z_AXIS_HOME);

                if (Motion.stsIn2[(int)INPUT2.INOUT1_RESET_SW].on)
                {
                    Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 0);
                    Motion.SetDO(OUTPUT.OUT_BUZZER1, 0);
                    Motion.SetDO(OUTPUT.OUT_BUZZER4, 0);
                }
            }
            if (Motion.stsMotion.Length > 0)
            {
                labelCmdmm.Text = (Motion.stsMotion[0].dCmdPositon / Motion.m_uppValue).ToString("F1");
                //labelActualmm.Text = (Motion.stsMotion[0].dActualPos / Motion.m_uppValue).ToString("F1");
                labelCmdPos.Text = Motion.stsMotion[0].dCmdPositon.ToString("F1");
                labelActualPos.Text = Motion.stsMotion[0].dActualPos.ToString("F1");
                /*
                if (AutoMotion.EmptyLimitSensor)
                {
                    if (Motion.stsMotion[0].dActualPos >= AutoMotion.LimitMax) 
                        Motion.Stop(m_iAxis);
                    
                    if (Motion.stsMotion[0].dActualPos <= AutoMotion.LimitMin) 
                        Motion.Stop(m_iAxis);
                }*/
                if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_RED].on)
                {
                    btnAlarmReset.BackColor = Color.Red;
                }
                else
                {
                    btnAlarmReset.BackColor = Color.Silver;
                }
            }
        }

        private void btnTrayDown_MouseDown(object sender, MouseEventArgs e)
        {
            //if (m_bJog)
            //{
            //    if (Motion.stsIn[(int)INPUT.IN_CALIBRATION_CYLINDER_FW].on) Motion.JogMove(m_iAxis, JOG_DIR.JOG_DOWN, AutoMotion.TrayJogSpeed);
            //    else MessageBox.Show("Please Check the Calibration Cylinder On State");
            //}
            if (m_bJog)
            {
                m_motor_state = MOTOR_STATE.DOWN;
                timerMotorOperate.Enabled = true;
            }
        }

        //private void togZUpMCOn_CheckedChanged(object sender, EventArgs e)
        //{
        //    BCToggleButton bt = sender as BCToggleButton;
        //    if (bt.Checked) Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_SSR_ON, 1);
        //    else Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_SSR_ON, 0);
        //}
        //
        //private void togZDownMCOn_CheckedChanged(object sender, EventArgs e)
        //{
        //    //BCToggleButton bt = sender as BCToggleButton;
        //    //if (bt.Checked) Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_SSR_ON, 1);
        //    //else Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_SSR_ON, 0);
        //}

        //private void btnModeSet_Click(object sender, EventArgs e)
        //{
        //    int index = GlobalClass.GetChamberIndex();
        //    if ((index >= 0) && (index < GlobalClass.Chamber.Length))
        //    {
        //        var chamber = GlobalClass.Chamber[index];
        //
        //        int modeIndex = cbModeList.SelectedIndex + 1;
        //        string mode = ((UNIT_MODE)modeIndex).ToString();
        //
        //        switch (mode)
        //        {
        //            case "PRODUCT":
        //                chamber.UnitModeChange(UNIT_MODE.PRODUCT);
        //                break;
        //            case "MANUAL":
        //                chamber.UnitModeChange(UNIT_MODE.MANUAL);
        //                break;
        //            case "MAINT":
        //                chamber.UnitModeChange(UNIT_MODE.MAINT);
        //                break;
        //        }
        //    }
        //}

        private void btnShowAlarm_Click(object sender, EventArgs e)
        {
            Form fc = Application.OpenForms["frmAlarm"];
            if (fc != null)
            {
                fc.Focus();
            }
            else
            {
                Monitor.form.frmAlarm AlarmMessageViewer = new Monitor.form.frmAlarm();
                AlarmMessageViewer.StartPosition = FormStartPosition.CenterScreen;
                AlarmMessageViewer.Show();
            }
        }

        private void togHvPower_CheckedChanged(object sender, EventArgs e)
        {
            BCToggleButton bt = sender as BCToggleButton;

            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];

            if (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on || Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on)
            {
                bool hv_ready = true;
                for (int i = 0; i < chamber.Box.mnt.hv_status.Length; i++)
                {
                    if (chamber.Box.mnt.hv_status[i].status != (byte)HV_STATUS_INDEX.Ready) hv_ready = false;
                }

                if (hv_ready)
                {
                    if (bt.Checked) chamber.sbc_client.HVControl(true);
                    else chamber.sbc_client.HVControl(false);
                }
                else
                {
                    if (!bt.Checked) chamber.sbc_client.HVControl(false);
                    else MessageBox.Show("Please try again later.");
                }
            }
            else
            {
                if (bt.Checked) chamber.sbc_client.HVControl(true);
                else chamber.sbc_client.HVControl(false);
            }
        }

        private void timerMotorOperate_Tick(object sender, EventArgs e) // 50ms마다 tick, 현장 가서 해보면서 조정하기, 250926 10ms로 변경
        {
            ReadContactSensor();
            //ReadPulseCheck1(); // 25.09.26 timerMotorOperate 하나에서 모두 관리, 우선 10ms로 변경

            //for (int i = 0; i < GlobalClass.Chamber.Length; i++)
            //{
            //if (GlobalClass.Chamber[i].enable)
            {
                int i = GlobalClass.GetChamberIndex();
                if (i < 0) return;
                var chamber = GlobalClass.Chamber[i];
                //if (GlobalClass.Chamber[i].enable) 

                if(GlobalClass.m_bContactSensorCheck && m_motor_state == MOTOR_STATE.UP) // 250929 I/O 리스트 받으면 확인해야함. (컨택 센서 도달 시 정지)
                {
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);

                    m_motor_state = MOTOR_STATE.NONE;
                    m_home_seq_state = HOME_SEQ_STATE.NONE;
                    timerMotorOperate.Enabled = false;
                }
                else if (Motion.stsIn2[(int)INPUT2.INOUT1_Z_AXIS_EOCR_OVERLOAD].on) // 모터 무리갔을 때
                {
                    m_bOverLoad = true;
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);        // 모터 무리 => SSR 둘다 끔, 에러팝업 띄우기
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);

                    m_motor_state = MOTOR_STATE.NONE;
                    m_home_seq_state = HOME_SEQ_STATE.NONE;
                    timerMotorOperate.Enabled = false;

                    chamber.JasTechAlarmAdd(ALARM_CODE.Z_AXIS_EOCR_OVERLOAD, 0, DateTime.Now);
                    frmError FrmError = new frmError();
                    FrmError.lblError.Text = "[Z-Axis EOCR Overload] Motor Stopped!";
                    FrmError.TopMost = true;
                    FrmError.Show();
                }
                else if (Motion.stsIn2[(int)INPUT2.INOUT1_Z_AXIS_UP_MC_ON].on && Motion.stsIn2[(int)INPUT2.INOUT1_Z_AXIS_DOWN_MC_ON].on/* || Motion.stsIn2[(int)INPUT2.INOUT1_CHARGE_MODULE_MC_TRIP].on*/) //차지모듈 확인필요
                {
                    //현재는 문서에 트립으로 되어있으나, 확인결과 구동시 on 되므로 임시로 두개다 on됬을때 알람 처리해놓음 -> 트립이 아닌걸로 io리스트 수정필요 -> 25.05.28 김동구 프로 전달완료
                    // 25.05.28 오후에 문서 및 코드 IO LIST 수정 완료. Trip --> On
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);

                    m_motor_state = MOTOR_STATE.NONE;
                    m_home_seq_state = HOME_SEQ_STATE.NONE;
                    timerMotorOperate.Enabled = false;

                    chamber.JasTechAlarmAdd(ALARM_CODE.Z_AXIS_UP_DOWN_ON, 0, DateTime.Now);
                    frmError FrmError = new frmError();
                    FrmError.lblError.Text = "[Warning] Z_Axis_Up, Down On"; // 25.05.28 현재 시퀀스 상 모터 동시조작은 안들어가 있음(인터락 확인함). 만약 들어온다면 센서 오류 가능성 높음
                    FrmError.TopMost = true;
                    FrmError.Show();
                }
                else if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DIRECTION_CHECK].on) // 25.06.05 Tray Tilt Check 추가
                {
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);

                    m_motor_state = MOTOR_STATE.NONE;
                    m_home_seq_state = HOME_SEQ_STATE.NONE;
                    timerMotorOperate.Enabled = false;

                    chamber.JasTechAlarmAdd(ALARM_CODE.TRAY_DIRECTION_DETECT, 0, DateTime.Now);
                    frmError FrmError = new frmError();
                    FrmError.lblError.Text = "TRAY_DIRECTION_CHECK DETECTED!";
                    FrmError.TopMost = true;
                    FrmError.Show();
                }
                else if (!Motion.stsIn[(int)INPUT.IN_Z_AXIS_FLS_B].on || !Motion.stsIn[(int)INPUT.IN_Z_AXIS_RLS_B].on) // 모터 정상상태, 상단 혹은 하단 리밋 센서 감지 시
                {
                    m_bLimit = true;
                    //Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_SSR_ON, 0);        // 도착했으니 SSR 둘다 끔, 정상종료
                    //Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_SSR_ON, 0);
                    //timerMotorOperate.Enabled = false;
                    if (!Motion.stsIn[(int)INPUT.IN_Z_AXIS_FLS_B].on)
                    {
                        // 상한 센서일 때 모터상태 DOWN이면, 계속 진행하도록. UP이면 타이머 끄기
                        if(m_motor_state == MOTOR_STATE.DOWN)
                        {
                            m_bOverLoad = false;
                            MotorOperate(m_motor_state); // Down
                            //timerMotorOperate.Enabled = true; // keep going
                        }
                        else if(m_motor_state != MOTOR_STATE.HOME) // (UP일때, NONE, STOP 일때도 모두 멈춤)
                        {
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                            m_motor_state = MOTOR_STATE.NONE;
                            timerMotorOperate.Enabled = false;
                            QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.Z_AXIS_FLS_DETECT);
                        }
                        else if (m_motor_state == MOTOR_STATE.HOME) // 25.06.02 상한 센서를 컨택 센서로 사용
                        {
                            m_bRls_while_Home_Seq = false;
                            MotorOperate(m_motor_state); // Down
                        }
                    }
                    else if (!Motion.stsIn[(int)INPUT.IN_Z_AXIS_RLS_B].on)
                    {
                        // 하한 센서일 때 모터상태 UP이면, 계속 진행하도록. UP이면 타이머 끄기
                        if (m_motor_state == MOTOR_STATE.UP)
                        {
                            m_bOverLoad = false;
                            MotorOperate(m_motor_state); // Up
                            //timerMotorOperate.Enabled = true; // keep going
                        }
                        else if(m_motor_state == MOTOR_STATE.HOME)
                        {
                            m_bRls_while_Home_Seq = true;
                            MotorOperate(m_motor_state); // 다운센서 걸린 후 홈은 m_bRls 이용해서 Home까지만 UP
                        }
                        else // (DOWN일때, NONE, STOP 일때도 모두 멈춤)
                        {
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                            m_motor_state = MOTOR_STATE.NONE;
                            m_home_seq_state = HOME_SEQ_STATE.NONE;
                            timerMotorOperate.Enabled = false;

                            chamber.JasTechAlarmAdd(ALARM_CODE.Z_AXIS_RLS_DETECT, 0, DateTime.Now);
                            frmError FrmError = new frmError();
                            FrmError.lblError.Text = "Z-AXIS RLS DETECTED!";
                            FrmError.TopMost = true;
                            FrmError.Show();
                        }
                    }
                }
                else // 오버로드 x, 리밋센서 x 이긴한데 inputview 타이머에서 봐야하나? 일단 여기서 처리
                {   // 정상작동일 때 (25.05.28 오버로드, 트립 2개 동시발생, 리밋센서 아닌 경우)
                    if (Motion.stsIn[(int)INPUT.IN_Z_AXIS_HOME].on)
                    {
                        m_bHome = true;
                    }
                    else
                    {
                        m_bHome = false;
                    }
                    //if (m_current_tick >= Motion.Tray_Up_Tick_Limit_Count) GlobalClass.m_bTickUpLimitCountOk = true;
                    //else GlobalClass.m_bTickUpLimitCountOk = false;
                    m_bOverLoad = false;
                    m_bLimit = false;
                    MotorOperate(m_motor_state);
                }
            }
        }

        private bool MotorOperate(MOTOR_STATE ms)
        {
            switch (ms)
            {
                case MOTOR_STATE.UP:
                    if(m_bJog)
                    {
                        //if(cbTickControlEnable.Checked)
                        //{
                        //    if (GlobalClass.m_bTickUpLimitCountOk)
                        //    {
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        //        m_motor_state = MOTOR_STATE.NONE;
                        //        m_home_seq_state = HOME_SEQ_STATE.NONE;
                        //        m_bRls_while_Home_Seq = false;
                        //        m_bUp_After_Rls_Check = false;
                        //        timerMotorOperate.Enabled = false;  // 멈추고, 모터타이머 종료
                        //    }
                        //    else // Tick 아직이니 계속 UP
                        //    {
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 1);
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        //    }
                        //}
                        //else // tick 제어 안하는 Jog 일 때
                        {
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 1);
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        }
                    }
                    else // jog 아닐 때. tick 비례 상승할 때 25.05.30
                    { // 25.06.02 일단 tick 제어 삭제, 상한 센서를 컨택 센서로 사용
                        //if (cbTickControlEnable.Checked)
                        //{
                        //    if (GlobalClass.m_bTickUpLimitCountOk)
                        //    {
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        //        m_motor_state = MOTOR_STATE.NONE;
                        //        m_home_seq_state = HOME_SEQ_STATE.NONE;
                        //        m_bRls_while_Home_Seq = false;
                        //        m_bUp_After_Rls_Check = false;
                        //        timerMotorOperate.Enabled = false;  // 멈추고, 모터타이머 종료
                        //    }
                        //    else // Tick 아직이니 계속 UP
                        //    {
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 1);
                        //        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        //    }
                        //}
                        //else // tick 제어 안하는 Not_Jog 일 때
                        {
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 1);
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        }
                    }
                    break;
                case MOTOR_STATE.DOWN:
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 1);
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                    break;
                case MOTOR_STATE.HOME:
                    if (m_bRls_while_Home_Seq && !m_bHome) // 홈버튼 누른 후 내려가던 도중 RLS를 찍었고, 현재 위치가 Home이 아닐 때
                    {
                        if (!m_bUp_After_Rls_Check) // 처음 하한 센서 찍고 올라갈 때
                        {
                            m_home_seq_state = HOME_SEQ_STATE.STOP;
                            m_bUp_After_Rls_Check = true;
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0); // 우선 정지
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                            Thread.Sleep(1000); // 다운하다가 바로 업하면 역회전 무리 갈 것 같아서 1초 딜레이
                        }
                        else if (m_bUp_After_Rls_Check) // 이미 하한 센서 찍었고 올라갈 때
                        {
                            m_home_seq_state = HOME_SEQ_STATE.UP;
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 1); // 홈센서까지 UP
                            Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        }
                    }
                    else if(m_bRls_while_Home_Seq && m_bHome) // 홈버튼 누른 후 내려가던 도중 RLS를 찍었고, 현재 위치가 Home 일때
                    {
                        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                        Thread.Sleep(1000); // 1초간 대기
                        timerMotorOperate.Enabled = false;  // 멈추고, 모터타이머 종료
                        m_bRls_while_Home_Seq = false;
                        m_bUp_After_Rls_Check = false;
                        m_motor_state = MOTOR_STATE.NONE; // 끝
                        m_home_seq_state = HOME_SEQ_STATE.NONE;
                        m_current_tick = 0; // 25.07.08 홈 도달했을 경우 0으로 초기화
                    }
                    else if (!m_bRls_while_Home_Seq && m_bHome) // 홈버튼 누른 후 내려가던 도중 RLS 안걸리고 바로 Home 갔을 경우
                    {   //25.06.02 센서 위치 감지(위에서,아래에서) 차이 때문에 홈버튼 무조건 하한 찍고 홈센서로 가도록 수정 
                        //Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        //Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                        //m_bRls_while_Home_Seq = false;
                        //timerMotorOperate.Enabled = false;  // 멈추고, 모터타이머 종료
                        // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                        m_home_seq_state = HOME_SEQ_STATE.DOWN;
                        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 1); // 계속 Down
                        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                    }
                    else if(!m_bRls_while_Home_Seq && !m_bHome) // 홈버튼 누른 후 내려가던 도중 RLS 안걸리고 Home도 아닐 경우
                    {
                        m_home_seq_state = HOME_SEQ_STATE.DOWN;
                        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 1); // 계속 Down
                        Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                    }
                    break;
                case MOTOR_STATE.STOP:
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                    Motion.SetDO((int)OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                    timerMotorOperate.Enabled = false;
                    m_bRls_while_Home_Seq = false;
                    m_bUp_After_Rls_Check = false;
                    m_motor_state = MOTOR_STATE.NONE;
                    m_home_seq_state = HOME_SEQ_STATE.NONE;
                    break;
                    //case MOTOR_STATE.OVERLOAD:
                    //    break;
            }

            return true;
        }

        // 25.06.11 Motor State Home, 홈센서 동시에 들어왔을 때만 처리 ( 홈버튼 누르고, 말발굽센서 아래에서 홈 감지되었을 때 초기화 )
        // 25.07.08 홈 시퀀스 중에도 틱 표시 도중, 홈에 도달 시 Tick Count 2로 표시되어서 None일때도 초기화 하도록 수정
        // 티치모드에서 조그로 홈센서 안에서 왔다갔다하면 초기화, 오토모드때는 조그 없이 한방에 올라가기 때문에 초기화 X.
        private void timerTickPositionCheck_Tick(object sender, EventArgs e)
        { 
            if(m_motor_state == MOTOR_STATE.HOME && Motion.stsIn[(int)INPUT.IN_Z_AXIS_HOME].on) // Home 센서일 때 tick 값 0으로 초기화
            { 
                m_current_tick = 0;
            }
            else if (m_motor_state == MOTOR_STATE.NONE && Motion.stsIn[(int)INPUT.IN_Z_AXIS_HOME].on)
            {
                m_current_tick = 0;
            }
        }
    

        private void timerTickUIRenew_Tick(object sender, EventArgs e)
        {
            labelCurrentTickCount.Text = m_current_tick.ToString();
            labelActualmm.Text = (m_current_tick * 0.33333).ToString("F2");
        }

        private bool ReadPulseCheck1()
        {
            if (!Motion.m_bConnectIO)
                return false;

            uint iVal = 0;
            int iModule = 0;
            uint nRet = CAXD.AxdiReadInportDword(iModule, 0, ref iVal);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                return false;

            int i = (int)INPUT.IN_Z_AXIS_CONTACT;
            {
                if (((iVal >> i) & 0x01) > 0)
                {
                    m_currentPulseCheck1 = true;
                }

                else m_currentPulseCheck1 = false;
            }

            if (m_prevPulseCheck1 == false && m_currentPulseCheck1 == true && m_motor_state == MOTOR_STATE.UP) // 이전 값이 OFF였다가 ON된 순간 (Rising Edge)
            {
                m_current_tick++; // UP 중에는 TICK COUNT 증가. 현재 UP 중에 모터 힘 부족해서 컨택위치까지 안올라가는데, 틱과 관련 있을듯
            }
            else if(m_prevPulseCheck1 == false && m_currentPulseCheck1 == true && m_motor_state == MOTOR_STATE.HOME && m_home_seq_state == HOME_SEQ_STATE.UP)
            {
                m_current_tick++; // 25.07.07 홈 시퀀스 도중 Up일 때 ++
            }

            else if (m_prevPulseCheck1 == false && m_currentPulseCheck1 == true && m_motor_state == MOTOR_STATE.DOWN) // 이전 값이 OFF였다가 ON된 순간 (Rising Edge)
            {
                m_current_tick--; // DOWN 중에는 TICK COUNT 감소. UP중에 힘 부족한거 보니 트레이 올라갔을 때, 아닐 때, 셀 꽉채웠을 때 등 tick count가 트레이 무게 등 때문에 속도 다를 것 같음
            }
            else if (m_prevPulseCheck1 == false && m_currentPulseCheck1 == true && m_motor_state == MOTOR_STATE.HOME && m_home_seq_state == HOME_SEQ_STATE.DOWN)
            {
                m_current_tick--; // 25.07.07 홈 시퀀스 도중 Down일 때 --
            }
            m_prevPulseCheck1 = m_currentPulseCheck1; // 이전값 갱신

            return true;
        }

        private bool ReadContactSensor()
        {
            if (!Motion.m_bConnectIO)
                return false;

            uint iVal = 0;
            int iModule = 0;
            uint nRet = CAXD.AxdiReadInportDword(iModule, 0, ref iVal);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                return false;

            int i = (int)INPUT.IN_Z_AXIS_CONTACT; // 250929 월요일에 센서 단다고 했고, 250926기준 아직 I/O List 받지 못해 스페어로 일단 처리
            {// 250930 조우제프로 - 기존의 틱 감지 센서를 컨택 센서로 변경했다함
                if (((iVal >> i) & 0x01) > 0)
                {
                    GlobalClass.m_bContactSensorCheck = true;
                }
                else GlobalClass.m_bContactSensorCheck = false;
            }
            return true;
        }

        public bool StartCheckPulseCheck1Tick()
        {
            m_PulseCheck1Timer = new System.Timers.Timer();
            m_PulseCheck1Timer.Interval = 8;
            m_PulseCheck1Timer.Elapsed += Timer_PulseCheck1;
            m_PulseCheck1Timer.Start();
            return true;
        }

        private void Timer_PulseCheck1(object sender, ElapsedEventArgs e)
        {
            ReadPulseCheck1();
        }

        private void bcLabelCurrentTickCount_DoubleClick(object sender, EventArgs e)
        {
            if (labelTestTickCount.Visible)
            {
                labelTestTickCount.Visible = false;
            }
            else
            {
                labelTestTickCount.Visible = true;
            }
        }

        MOTOR_STATE ms = MOTOR_STATE.NONE;

        private void timerAutoSeqQueue_Tick(object sender, EventArgs e)
        {
            if(Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on) // AUTO Mode
            {
                m_bJog = false;

                if (togJogEnable.CheckState == CheckState.Checked)
                {
                    togJogEnable.CheckState = CheckState.Unchecked;
                }
                togJogEnable.Enabled = false;
                btnTrayUp.Enabled = false;
                btnTrayDown.Enabled = false;
                btnJogHome.Enabled = false;
                togHvPower.Enabled = false;
                togSideGuide.Enabled = false;
                togGuideUpDown.Enabled = false;
                togPush.Enabled = false;
            }
            else if(Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) // TEACH Mode
            {
                togJogEnable.Enabled = true;
                btnTrayUp.Enabled = true;
                btnTrayDown.Enabled = true;
                btnJogHome.Enabled = true;
                togHvPower.Enabled = true;
                togSideGuide.Enabled = true;
                togGuideUpDown.Enabled = true;
                togPush.Enabled = true;
            }

            if (QueueClass.TrayUpDownQueue.Count > 0)
            {
                ms = QueueClass.TrayUpDownQueue.Dequeue();
                QueueClass.TrayUpDownQueue.Clear();
                
                switch (ms)
                {
                    case MOTOR_STATE.UP:
                        m_motor_state = MOTOR_STATE.UP;
                        timerMotorOperate.Enabled = true;
                        break;
                    case MOTOR_STATE.HOME:
                        m_motor_state = MOTOR_STATE.HOME;
                        m_bRls_while_Home_Seq = false;
                        m_bUp_After_Rls_Check = false;
                        timerMotorOperate.Enabled = true;
                        break;
                    case MOTOR_STATE.STOP:
                        Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0); // EMS => SSR 2개 전부 죽임
                        Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                        m_motor_state = MOTOR_STATE.STOP;
                        m_bRls_while_Home_Seq = false;
                        m_bUp_After_Rls_Check = false;
                        timerMotorOperate.Enabled = false;
                        m_motor_state = MOTOR_STATE.NONE;
                        break;
                }
            }
        }

        private void cbTickControlEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (cbTickControlEnable.Checked)
            {
                lblTickUpLimit.Visible = true;
                txtTrayUpTick.Visible = true;
                btnJigSet.Visible = true;
            }
            else
            {
                lblTickUpLimit.Visible = false;
                txtTrayUpTick.Visible = false;
                btnJigSet.Visible = false;
            }
        }

        private void label1_DoubleClick(object sender, EventArgs e)
        {
            tableLayoutPanel7.Visible = !tableLayoutPanel7.Visible;
        }
    }
}
