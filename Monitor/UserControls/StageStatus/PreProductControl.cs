using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.AutoMotion;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.EquipmentClass;
using Monitor;
using static Monitor.userclass.GlobalClass;
using Monitor.form;
using System.IO;
using System.Net;

namespace EnsisFormation.Controls
{
    public partial class PreProductControl : UserControl
    {
        Thread AutoSequenceThread = null;
        Label[] lbSequence = new Label[(int)SequenceList.ALIGN_RELEASE + 1];
        int m_iAxis = 0; // PlcControl.cs에서 가져옴

        public PreProductControl()
        {
            InitializeComponent();
            Label_Init();

            AutoSequenceThread = new Thread(new ThreadStart(this.AutoSequenceThreadProc));
            AutoSequenceThread.IsBackground = true;
            AutoSequenceThread.Start();

            if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
            {
                timerErrorCheck.Enabled = true;
                timerEMSCheck.Enabled = true;
            }

            RecipeListUpdate(cbRecipe);
            if (cbRecipe.Items.Count > 0) cbRecipe.SelectedIndex = 0;



            //기존 행 기준 dgv생성
            //dgvChSelect.Rows.Add(8);
            //int row_index = 0;
            //foreach (DataGridViewRow row in dgvChSelect.Rows)
            //{
            //    for (int i = 0; i < row.Cells.Count; i++)
            //    {
            //        row.Cells[i].Value = (row_index * dgvChSelect.ColumnCount + i + 1);
            //        row.Cells[i].Selected = true; // 23.10.24 Default select full channel
            //    }
            //    row_index++;
            //}

            //신규 열 기준 dgv생성
            dgvChSelect.Rows.Add(24);
            int value = 1;
            for (int col = 0; col < dgvChSelect.ColumnCount; col++)
            {
                for (int row = 0; row < dgvChSelect.RowCount; row++)
                {
                    // 마지막 빈 행 제외 (AllowUserToAddRows=true일 경우)
                    if (!dgvChSelect.Rows[row].IsNewRow)
                    {
                        dgvChSelect.Rows[row].Cells[col].Value = value++;
                        dgvChSelect.Rows[row].Cells[col].Selected = true; // Default select full channel
                    }
                }
            }
            //dgvChSelect.Rows[0].Cells[0].Selected = true;
            dgvChSelect_MouseUp(null, null);
        }

        private void RecipeListUpdate(ComboBox cb)
        {
            if (SettingInfoClass.RecipePath.Length > 0)
            {
                List<string> name = new List<string>();
                DirectoryInfo dir = new DirectoryInfo(SettingInfoClass.RecipePath);
                foreach (FileInfo f in dir.GetFiles("*" + DefineClass.RECIPE_EXTENSION))
                {
                    name.Add(f.Name.Replace(f.Extension, ""));
                }
                string[] ss = name.ToArray();
                cb.Items.Clear();
                cb.Items.AddRange(ss);
                name = null;
            }
        }

        bool IsEnqueuedTrayHome = false; // ProcessStopState에서 Home 큐를 1번만 쐈는지

        private void ProcessStopState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            if (swEMSDelay.ElapsedMilliseconds >= 500)
            {
                if (!IsEnqueuedTrayHome)
                {
                    QueueClass.TrayUpDownQueue.Clear();
                    QueueClass.TrayUpDownQueue.Enqueue(MOTOR_STATE.HOME);
                    GlobalClass.Chamber[0].sbc_client.HVControl(false);
                    IsEnqueuedTrayHome = true;
                }
                else
                {
                    if (!Motion.stsIn[(int)INPUT.IN_Z_AXIS_RLS_B].on)
                    {
                        IN_Z_AXIS_RLS_B_check = true;
                    }

                    if (Motion.stsIn[(int)INPUT.IN_Z_AXIS_HOME].on && IN_Z_AXIS_RLS_B_check)
                    {
                        Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 0);
                        Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 1);

                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on)
                        {
                            Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_FWD, 0);
                            Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_BWD, 1);

                            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                            {
                                Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_UP, 0);
                                Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_DOWN, 1);
                                trayAutoSeq = TrayAutoSeq.NONE;
                                IN_Z_AXIS_RLS_B_check = false;
                                IsEnqueuedTrayHome = false;
                                swEMSDelay.Stop();
                                GlobalClass.autoSeqErrorCheck = false;

                                if (ec == ERROR_CODE.EMERGENCY_STOP/* || ec == ERROR_CODE.NONE*/)
                                {
                                    Motion.SetDO(OUTPUT.OUT_CHARGE_MODULE_MC_ON, 0);
                                    ec = ERROR_CODE.NONE;
                                }
                            }

                            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_DOWN].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                            {
                                trayAutoSeq = TrayAutoSeq.NONE;
                                IN_Z_AXIS_RLS_B_check = false;
                                IsEnqueuedTrayHome = false;
                                swEMSDelay.Stop();
                                GlobalClass.autoSeqErrorCheck = false;

                                if (ec == ERROR_CODE.EMERGENCY_STOP/* || ec == ERROR_CODE.NONE*/)
                                {
                                    Motion.SetDO(OUTPUT.OUT_CHARGE_MODULE_MC_ON, 0);
                                    ec = ERROR_CODE.NONE;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void ProcessTrayInCheckState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            if (checkTime.ElapsedMilliseconds < 3000)
            {
                if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DETECT_CHECK].on && !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DIRECTION_CHECK].on)
                {
                    if (swSeqDelay.ElapsedMilliseconds >= 1000)
                    {
                        trayAutoSeq = TrayAutoSeq.ALIGN;
                        alignSeq = ALIGN_SEQ.GUIDE_UP;
                        checkTime.Restart();
                        swSeqDelay.Restart();
                    }
                }
            }
            else
            {
                trayAutoSeq = TrayAutoSeq.ERROR;
                ec = ERROR_CODE.TRAY_CHECK_TIMEOUT;
                checkTime.Stop();
                swSeqDelay.Stop();
            }
        }

        private void ProcessAlignState(ref TrayAutoSeq trayAutoSeq, ref ALIGN_SEQ alignSeq, ref bool alignCheck, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            switch (alignSeq)
            {
                case ALIGN_SEQ.GUIDE_UP:
                    if (checkTime.ElapsedMilliseconds <= 5000)
                    {
                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_DOWN].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                        {
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_GUIDE_DOWN, 0);
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_GUIDE_UP, 1);
                        }

                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on &&
                        swSeqDelay.ElapsedMilliseconds >= 2000)
                        {
                            alignSeq = ALIGN_SEQ.SIDE_FW;
                            alignCheck = false;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.TRAY_ALIGN_GUIDE_UP_TIMEOUT;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
                case ALIGN_SEQ.SIDE_FW:
                    if (checkTime.ElapsedMilliseconds <= 5000)
                    {
                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                        {
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 0);
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 1);
                        }

                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on &&
                        swSeqDelay.ElapsedMilliseconds >= 2000)
                        {
                            alignSeq = ALIGN_SEQ.SIDE_BW;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.TRAY_ALIGN_SIDE_GUIDE_FWD_TIMEOUT;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
                case ALIGN_SEQ.SIDE_BW:
                    if (checkTime.ElapsedMilliseconds <= 5000)
                    {
                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                        {
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 0);
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 1);
                        }

                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on &&
                        swSeqDelay.ElapsedMilliseconds >= 2000)
                        {
                            alignSeq = ALIGN_SEQ.PUSH_FW;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.TRAY_ALIGN_SIDE_GUIDE_BWD_TIMEOUT;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
                case ALIGN_SEQ.PUSH_FW:
                    if (checkTime.ElapsedMilliseconds <= 5000)
                    {
                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                        {
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_PUSH_BWD, 0);
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_PUSH_FWD, 1);
                        }

                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on &&
                        swSeqDelay.ElapsedMilliseconds >= 2000)
                        {
                            alignSeq = ALIGN_SEQ.SIDE_FW2;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.TRAY_PUSH_FWD_TIMEOUT;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
                case ALIGN_SEQ.SIDE_FW2:
                    if (checkTime.ElapsedMilliseconds <= 5000)
                    {
                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on)
                        {
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 0);
                            Motion.SetDO((int)OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 1);
                        }

                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on &&
                        swSeqDelay.ElapsedMilliseconds >= 2000)
                        {
                            if (cbSkipTrayUpDownCheck.Checked)
                            {
                                trayAutoSeq = TrayAutoSeq.HV_OFF;
                            }
                            else
                            {
                                trayAutoSeq = TrayAutoSeq.TRAY_RESET; //트레이 홈(리셋)
                            }

                            alignSeq = ALIGN_SEQ.NONE;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.TRAY_ALIGN_SIDE_GUIDE_FWD_TIMEOUT;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
            }
        }

        private void ProcessTrayUpState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime)
        {
            if (!Motion.stsIn2[(int)INPUT2.INOUT1_Z_AXIS_EOCR_OVERLOAD].on &&
                !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DIRECTION_CHECK].on &&
                Motion.stsIn[(int)INPUT.IN_Z_AXIS_FLS_B].on/*임시센서 상한->컨택*/)
            {
                QueueClass.TrayUpDownQueue.Clear();
                QueueClass.TrayUpDownQueue.Enqueue(MOTOR_STATE.UP);
                trayAutoSeq = TrayAutoSeq.TRAY_UP_CHECK;
                checkTime.Restart();
                swSeqDelay.Restart();
            }
        }

        private void ProcessTrayUpCheckState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            if (checkTime.ElapsedMilliseconds <= 80000) // 홈에서 시작하니까 80초
            {
                if ((!Motion.stsIn2[(int)INPUT2.INOUT1_Z_AXIS_EOCR_OVERLOAD].on &&
                    !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DIRECTION_CHECK].on &&
                    !Motion.stsIn[(int)INPUT.IN_Z_AXIS_FLS_B].on)/*임시센서 상한->컨택*/
                    || GlobalClass.m_bContactSensorCheck) // 25.09.26 Tick 제어 방식에서 컨택 센서 체크로 변경
                    //|| GlobalClass.m_bTickUpLimitCountOk)
                {
                    if (cbSkipChargeCheck.Checked) //충방전 시퀀스 생략
                    {
                        trayAutoSeq = TrayAutoSeq.HV_OFF;
                        checkTime.Restart();
                        swSeqDelay.Restart();
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.CHARGE_DISCHARGE;
                        checkTime.Restart();
                        swSeqDelay.Restart();
                    }
                }
            }
            else
            {
                trayAutoSeq = TrayAutoSeq.ERROR;
                ec = ERROR_CODE.TRAY_UP_TIMEOUT;
                checkTime.Stop();
                swSeqDelay.Stop();
            }
        }

        private void ProcessTrayDownState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD].on &&
            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD].on &&
            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on)
            {
                QueueClass.TrayUpDownQueue.Clear();
                QueueClass.TrayUpDownQueue.Enqueue(MOTOR_STATE.HOME);
                trayAutoSeq = TrayAutoSeq.TRAY_DOWN_CHECK;
                IN_Z_AXIS_RLS_B_check = false;
                checkTime.Restart();
                swSeqDelay.Restart();
            }
        }

        bool IN_Z_AXIS_RLS_B_check = false; //트레이 하한 찍고왔는지 체크

        private void ProcessTrayDownCheckState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            if (checkTime.ElapsedMilliseconds <= 100000) // 100초
            {
                if (!Motion.stsIn[(int)INPUT.IN_Z_AXIS_RLS_B].on)
                {
                    IN_Z_AXIS_RLS_B_check = true;
                }

                if (Motion.stsIn[(int)INPUT.IN_Z_AXIS_HOME].on && IN_Z_AXIS_RLS_B_check)
                {
                    trayAutoSeq = TrayAutoSeq.ALIGN_RELEASE;
                    IN_Z_AXIS_RLS_B_check = false;
                    checkTime.Restart();
                    swSeqDelay.Restart();
                }
            }
            else
            {
                trayAutoSeq = TrayAutoSeq.ERROR;
                ec = ERROR_CODE.TRAY_DOWN_TIMEOUT;
                checkTime.Stop();
                swSeqDelay.Stop();
            }
        }

        private void ProcessTrayResetState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD].on &&
            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD].on &&
            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on)
            {
                QueueClass.TrayUpDownQueue.Clear();
                QueueClass.TrayUpDownQueue.Enqueue(MOTOR_STATE.HOME);
                trayAutoSeq = TrayAutoSeq.TRAY_RESET_CHECK;
                IN_Z_AXIS_RLS_B_check = false;
                checkTime.Restart();
                swSeqDelay.Restart();
            }
        }

        private void ProcessTrayResetCheckState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            if (checkTime.ElapsedMilliseconds <= 100000) // 100초
            {
                if (!Motion.stsIn[(int)INPUT.IN_Z_AXIS_RLS_B].on)
                {
                    IN_Z_AXIS_RLS_B_check = true;
                }

                if (Motion.stsIn[(int)INPUT.IN_Z_AXIS_HOME].on && IN_Z_AXIS_RLS_B_check)
                {
                    trayAutoSeq = TrayAutoSeq.TRAY_UP;
                    IN_Z_AXIS_RLS_B_check = false;
                    checkTime.Restart();
                    swSeqDelay.Restart();
                }
            }
            else
            {
                trayAutoSeq = TrayAutoSeq.ERROR;
                ec = ERROR_CODE.TRAY_RESET_TIMEOUT;
                checkTime.Stop();
                swSeqDelay.Stop();
            }
        }

        private void ProcessAlignReleaseState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_FWD].on &&
                Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_FWD].on &&
                Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on &&
                swSeqDelay.ElapsedMilliseconds >= 2000)
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 0);
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 1);
                swSeqDelay.Restart();
            }
            else if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                    Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                    Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                    Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on &&
                    swSeqDelay.ElapsedMilliseconds >= 2000)
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_FWD, 0);
                Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_BWD, 1);
                trayAutoSeq = TrayAutoSeq.ALIGN_RELEASE_CHECK;
                checkTime.Restart();
                swSeqDelay.Restart();
            }
        }

        private void ProcessAlignReleaseCheckState(ref TrayAutoSeq trayAutoSeq, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            if (checkTime.ElapsedMilliseconds <= 5000)
            {
                if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on &&
                    Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                    Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                    Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on &&
                    swSeqDelay.ElapsedMilliseconds >= 2000)
                {
                    Motion.SetDO((int)OUTPUT.OUT_TRAY_GUIDE_UP, 0);
                    Motion.SetDO((int)OUTPUT.OUT_TRAY_GUIDE_DOWN, 1);
                    trayAutoSeq = TrayAutoSeq.NONE;
                }
            }
            else
            {
                trayAutoSeq = TrayAutoSeq.ERROR;
                ec = ERROR_CODE.TRAY_ALIGN_RELEASE_TIMEOUT;
            }
        }

        private void ProcessErrorConditions(ref TrayAutoSeq trayAutoSeq, ref ERROR_CODE ec)
        {
            if (!Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_DETECT_CHECK].on)
            {
                ec = ERROR_CODE.TRAY_IN_DETECTION_ERROR;
                trayAutoSeq = TrayAutoSeq.ERROR;
            }
        }

        private static bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];
        int HVonCnt = 0;

        private void ProcessSequence(ref TrayAutoSeq trayAutoSeq, ref ALIGN_SEQ alignSeq, ref bool alignCheck, Stopwatch checkTime, ref ERROR_CODE ec)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];

            switch (trayAutoSeq)
            {
                case TrayAutoSeq.NONE:
                    swSeqDelay.Stop();
                    checkTime.Stop();
                    break;
                case TrayAutoSeq.STOP:
                    ProcessStopState(ref trayAutoSeq, checkTime, ref ec);
                    break;
                case TrayAutoSeq.TRAY_IN_CHECK:
                    ProcessTrayInCheckState(ref trayAutoSeq, checkTime, ref ec);
                    break;
                case TrayAutoSeq.ALIGN:
                    ProcessAlignState(ref trayAutoSeq, ref alignSeq, ref alignCheck, checkTime, ref ec);
                    break;
                case TrayAutoSeq.TRAY_RESET:
                    ProcessTrayResetState(ref trayAutoSeq, checkTime);
                    break;
                case TrayAutoSeq.TRAY_RESET_CHECK:
                    ProcessTrayResetCheckState(ref trayAutoSeq, checkTime, ref ec);
                    break;
                case TrayAutoSeq.TRAY_UP:
                    ProcessTrayUpState(ref trayAutoSeq, checkTime);
                    break;
                case TrayAutoSeq.TRAY_UP_CHECK:
                    ProcessTrayUpCheckState(ref trayAutoSeq, checkTime, ref ec);
                    break;
                case TrayAutoSeq.HV_ON:
                    if (Motion.stsIn2[(int)INPUT2.INOUT1_CHARGE_MODULE_MC_ON].on)
                    {
                        //if (checkTime.ElapsedMilliseconds <= 3000)
                        {
                            chamber.sbc_client.HVControl(true);
                            trayAutoSeq = TrayAutoSeq.HV_ON_CHECK;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                            HVonCnt++;
                        }
                        //else
                        //{
                        //    trayAutoSeq = TrayAutoSeq.ERROR;
                        //    ec = ERROR_CODE.HV_ON_TIMEOUT;
                        //    checkTime.Stop();
                        //    swSeqDelay.Stop();
                        //    swEMSDelay.Restart();
                        //}
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.CHARGE_MODULE_MC_ERROR;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
                case TrayAutoSeq.HV_ON_CHECK:
                    bool hv_ready = true;

                    if (Motion.stsIn2[(int)INPUT2.INOUT1_CHARGE_MODULE_MC_ON].on)
                    {
                        if (checkTime.ElapsedMilliseconds <= 10000)
                        {
                            //기존 dgv
                            //for (int i = 0; i < dgvChSelect.RowCount; i++)
                            //{
                            //    for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                            //    {
                            //        cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                            //    }
                            //}

                            //변경 dgv
                            for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                            {
                                for (int i = 0; i < dgvChSelect.RowCount; i++)
                                {
                                    cell_sel[(j * dgvChSelect.RowCount) + i] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                                }
                            }

                            for (int i = 0; i < chamber.Box.mnt.hv_status.Length; i++)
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
                                    if (chamber.Box.mnt.hv_status[i].status != (byte)HV_STATUS_INDEX.Run) hv_ready = false;
                                }
                            }

                            if (hv_ready)
                            {
                                //if (cbSkipChargeCheck.Checked) //충방전 시퀀스 생략
                                //{
                                //    trayAutoSeq = TrayAutoSeq.HV_OFF;
                                //    checkTime.Restart();
                                //    swSeqDelay.Restart();
                                //}
                                //else
                                //{
                                //    trayAutoSeq = TrayAutoSeq.CHARGE_DISCHARGE;
                                //    checkTime.Stop();
                                //    swSeqDelay.Stop();
                                //}

                                trayAutoSeq = TrayAutoSeq.TRAY_IN_CHECK;  //HV on 제일 먼저로 시퀀스 수정 250624
                                checkTime.Restart();
                                swSeqDelay.Restart();
                                HVonCnt = 0;
                            }
                        }
                        else if ((checkTime.ElapsedMilliseconds > 10000) && (checkTime.ElapsedMilliseconds <= 15000))
                        {
                            chamber.sbc_client.HVControl(false);
                        }
                        else
                        {
                            if (HVonCnt < 3)
                            {
                                trayAutoSeq = TrayAutoSeq.HV_ON;
                                checkTime.Restart();
                                swSeqDelay.Restart();
                            }
                            else
                            {
                                trayAutoSeq = TrayAutoSeq.ERROR;
                                ec = ERROR_CODE.HV_ON_TIMEOUT;
                                checkTime.Stop();
                                swSeqDelay.Stop();
                            }
                        }
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.CHARGE_MODULE_MC_ERROR;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
                case TrayAutoSeq.CHARGE_DISCHARGE: //레시피 설정하는 부분을 넣어줘야하나?
                                                   //기존 - 임시 주석처리 수정필요 250602
                                                   //var select_channel = GlobalClass.Chamber[0].GetCellSelect();
                                                   //string cellsel = string.Empty;
                                                   //for (int i = 0; i < select_channel.Length; i++)
                                                   //{
                                                   //    if (select_channel[i])
                                                   //    {
                                                   //        if (cellsel.Length > 0) cellsel = "," + (i + 1).ToString();
                                                   //        else cellsel = (i + 1).ToString();
                                                   //    }
                                                   //}
#if true
                    string[] cell_id = new string[GlobalClass.MAX_CHANNEL];
                    string ch_enable = string.Empty;

                    if (chamber.MainCtlRunCheck && chamber.isCellIdSet) // 저장된 Cell Id로 선택 채널 판단
                    {
                        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                        {
                            cell_sel[i] = string.IsNullOrEmpty(chamber.cell_id[i]) ? false : true; // null이나 Empty이면 false, Cell Id 존재하면 true
                        }
                        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                        {
                            if (cell_sel[i])
                            {
                                if (ch_enable.Length > 0)
                                    ch_enable += "," + (i + 1).ToString();
                                else ch_enable += (i + 1).ToString();
                            }
                        }

                        if (GlobalClass.Chamber[boxsel].sbc_client.Run(ch_enable, chamber.cell_id).CompareTo("SUCCESS") == 0) // 충전 시작 피드백
                        {
                            trayAutoSeq = TrayAutoSeq.CHARGE_DISCHARGE_CHECK;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                        else
                        {
                            trayAutoSeq = TrayAutoSeq.ERROR;
                            ec = ERROR_CODE.CHARGE_DISCHARGE_ERROR;
                            checkTime.Stop();
                            swSeqDelay.Stop();
                        }
                    }
                    else // dgv 이용 선택 채널 가져옴
                    {
                        //기존 dgv
                        //for (int i = 0; i < dgvChSelect.RowCount; i++)
                        //{
                        //    for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                        //    {
                        //        cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                        //    }
                        //}

                        //변경 dgv
                        for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                        {
                            for (int i = 0; i < dgvChSelect.RowCount; i++)
                            {
                                cell_sel[(j * dgvChSelect.RowCount) + i] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                            }
                        }

                        for (int i = 0; i < cell_sel.Length; i++)
                        {
                            if (cell_sel[i])
                            {
                                if (ch_enable.Length > 0)
                                    ch_enable += "," + (i + 1).ToString();
                                else ch_enable += (i + 1).ToString();
                            }
                            cell_id[i] = "empty" + i.ToString();
                        }

                        string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                        GlobalClass.Chamber[boxsel].Box.recipe.Load(rcp_path);
                        GlobalClass.Chamber[boxsel].sbc_client.RecipeWrite(GlobalClass.Chamber[boxsel].Box.recipe.rcpinfo, ch_enable);

                        if (GlobalClass.Chamber[boxsel].sbc_client.Run(ch_enable, cell_id/*GlobalClass.Chamber[0].CellID*/).CompareTo("SUCCESS") == 0) // 충전 시작 피드백
                        {
                            trayAutoSeq = TrayAutoSeq.CHARGE_DISCHARGE_CHECK;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                        else
                        {
                            trayAutoSeq = TrayAutoSeq.ERROR;
                            ec = ERROR_CODE.CHARGE_DISCHARGE_ERROR;
                            checkTime.Stop();
                            swSeqDelay.Stop();
                        }
                    }
                    break;
#else
                    string[] cell_id = new string[GlobalClass.MAX_CHANNEL];
                    for (int i = 0; i < dgvChSelect.RowCount; i++)
                    {
                        for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                        {
                            cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                        }
                    }
                    string ch_enable = string.Empty;
                    for (int i = 0; i < cell_sel.Length; i++)
                    {
                        if (cell_sel[i])
                        {
                            if (ch_enable.Length > 0)
                                ch_enable += "," + (i + 1).ToString();
                            else ch_enable += (i + 1).ToString();
                        }
                        cell_id[i] = "test" + i.ToString();
                    }

                    string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                    GlobalClass.Chamber[boxsel].Box.recipe.Load(rcp_path);
                    GlobalClass.Chamber[boxsel].sbc_client.RecipeWrite(GlobalClass.Chamber[boxsel].Box.recipe.rcpinfo, ch_enable);

                    if (GlobalClass.Chamber[boxsel].sbc_client.Run(ch_enable, cell_id/*GlobalClass.Chamber[0].mes_info.CellID*/).CompareTo("SUCCESS") == 0) // 충전 시작 피드백
                    {
                        trayAutoSeq = TrayAutoSeq.CHARGE_DISCHARGE_CHECK;
                        checkTime.Restart();
                        swSeqDelay.Restart();
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.CHARGE_DISCHARGE_ERROR;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                        swEMSDelay.Restart();
                    }
                    break;
#endif

                case TrayAutoSeq.CHARGE_DISCHARGE_CHECK:
                    if (swSeqDelay.ElapsedMilliseconds >= 1000)
                    {
                        if (GlobalClass.Chamber[0].Box.mnt.state == (byte)CURRENT_STATE.EXECUTE)
                        {
                            trayAutoSeq = TrayAutoSeq.CHARGE_DISCHARGE_EXEC;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                        else if (GlobalClass.Chamber[0].Box.mnt.state == (byte)CURRENT_STATE.HELD)
                        {
                            trayAutoSeq = TrayAutoSeq.ERROR;
                            ec = ERROR_CODE.CHARGE_DISCHARGE_ERROR;
                            checkTime.Stop();
                            swSeqDelay.Stop();
                        }
                    }
                    break;
                case TrayAutoSeq.CHARGE_DISCHARGE_EXEC:
                    if (GlobalClass.Chamber[0].Box.mnt.state == (byte)CURRENT_STATE.HELD)
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.CHARGE_DISCHARGE_ERROR;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    if (GlobalClass.Chamber[0].Box.mnt.state == (byte)CURRENT_STATE.COMPLETE)
                    {
                        AutoCsvSave(); // 25.08.05 제이스텍 서버에만 자동 저장
                        trayAutoSeq = TrayAutoSeq.HV_OFF;
                        checkTime.Restart();
                        swSeqDelay.Restart();
                    }
                    break;
                case TrayAutoSeq.HV_OFF:
                    if (checkTime.ElapsedMilliseconds <= 10000)
                    {
                        if (swSeqDelay.ElapsedMilliseconds >= 3000)
                        {
                            chamber.sbc_client.HVControl(false);
                            trayAutoSeq = TrayAutoSeq.TRAY_DOWN;
                            checkTime.Restart();
                            swSeqDelay.Restart();
                        }
                    }
                    else
                    {
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        ec = ERROR_CODE.HV_OFF_TIMEOUT;
                        checkTime.Stop();
                        swSeqDelay.Stop();
                    }
                    break;
                case TrayAutoSeq.TRAY_DOWN:
                    ProcessTrayDownState(ref trayAutoSeq, checkTime);
                    break;
                case TrayAutoSeq.TRAY_DOWN_CHECK:
                    ProcessTrayDownCheckState(ref trayAutoSeq, checkTime, ref ec);
                    break;
                case TrayAutoSeq.ALIGN_RELEASE:
                    ProcessAlignReleaseState(ref trayAutoSeq, checkTime);
                    break;
                case TrayAutoSeq.ALIGN_RELEASE_CHECK:
                    ProcessAlignReleaseCheckState(ref trayAutoSeq, checkTime, ref ec);
                    break;
                case TrayAutoSeq.ERROR:
                    if (GlobalClass.Chamber[0].sbc_client.Stop()) GlobalFunctionClass.PopupSuccess("SBC stop success!");
                    else GlobalFunctionClass.PopupWarning("SBC stop fail!");
                    //여기 이외에 모든 sbc stop주석처리, stop버튼과 시퀀스 에러 상태 일때만 살려놓음 250602

                    GlobalClass.autoSeqErrorCheck = true;
                    trayAutoSeq = TrayAutoSeq.STOP;
                    if (ec != ERROR_CODE.NONE) GlobalClass.ErrorExecute(ec);
                    IsEnqueuedTrayHome = false;
                    IN_Z_AXIS_RLS_B_check = false;
                    swEMSDelay.Restart();
                    break;
            }
            if ((trayAutoSeq != TrayAutoSeq.ERROR) && (trayAutoSeq != TrayAutoSeq.STOP) && (trayAutoSeq != TrayAutoSeq.NONE)) ProcessErrorConditions(ref trayAutoSeq, ref ec);
        }

        public class FileData
        {
            public DateTime Date { get; set; }
            //public int Number { get; set; }
            public string FileName { get; set; }
            //public string FilePath { get; set; }
            public int Bay { get; set; }
            public int Floor { get; set; }
            public string TrayId { get; set; }
            public string[] CellId { get; set; }
        }

        ALIGN_SEQ alignSeq = ALIGN_SEQ.NONE;
        TrayAutoSeq trayAutoSeq = TrayAutoSeq.NONE;
        TrayAutoSeq oldtrayAutoSeq = TrayAutoSeq.NONE;
        ERROR_CODE errorCode = ERROR_CODE.NONE;
        Stopwatch swSeqDelay = new Stopwatch();
        Stopwatch swEMSDelay = new Stopwatch();

        private void AutoSequenceThreadProc()
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) boxsel = 0; //return하면 스레드 종료됨, 선행기용 0 으로 강제 입력
            var chamber = GlobalClass.Chamber[boxsel];

            Stopwatch checkTime = new Stopwatch();
            bool alignCheck = false;
            
            while (true)
            {
                try
                {
                    ProcessSequence(ref trayAutoSeq, ref alignSeq, ref alignCheck, checkTime, ref errorCode);
                    if (QueueClass.AutoSeqStop.Count > 0)
                    {
                        if (QueueClass.AutoSeqStop.Dequeue())
                        {
                            QueueClass.AutoSeqStop.Clear();
                            trayAutoSeq = TrayAutoSeq.STOP; //리셋
                            IsEnqueuedTrayHome = false;
                            IN_Z_AXIS_RLS_B_check = false;
                            swEMSDelay.Restart();
                            GlobalClass.autoSeqErrorCheck = false;
                        }
                    }
                    if (QueueClass.AutoSeqStart.Count > 0)
                    {
                        if (QueueClass.AutoSeqStart.Dequeue())
                        {
                            QueueClass.AutoSeqStart.Clear();
                            //trayAutoSeq = TrayAutoSeq.TRAY_IN_CHECK; //시퀀스시작
                            trayAutoSeq = TrayAutoSeq.HV_ON; //HV on 제일 먼저로 시퀀스 수정 250624
                            swSeqDelay.Restart();
                            checkTime.Restart();
                            swEMSDelay.Stop();
                            HVonCnt = 0;
                            GlobalClass.autoSeqErrorCheck = false;
                        }
                    }
                    if (QueueClass.EmergencyStop.Count > 0)
                    {
                        if (QueueClass.EmergencyStop.Dequeue())
                        {
                            Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 1);
                            Motion.SetDO(OUTPUT.OUT_BUZZER1, 1);
                            QueueClass.AutoSeqStart.Clear();
                            trayAutoSeq = TrayAutoSeq.ERROR;
                            alignSeq = ALIGN_SEQ.NONE;
                            errorCode = ERROR_CODE.EMERGENCY_STOP;
                            Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                            Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                            QueueClass.AutoSeqStop.Clear();
                            swEMSDelay.Restart();
                        }
                    }
                    if (QueueClass.PreAlarmQueue.Count > 0)
                    {
                        Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 1);
                        Motion.SetDO(OUTPUT.OUT_BUZZER1, 1);
                        QueueClass.AutoSeqStart.Clear();
                        trayAutoSeq = TrayAutoSeq.ERROR;
                        alignSeq = ALIGN_SEQ.NONE;
                        errorCode = ERROR_CODE.NONE;
                        Motion.SetDO(OUTPUT.OUT_Z_AXIS_DOWN_MC_ON, 0);
                        Motion.SetDO(OUTPUT.OUT_Z_AXIS_UP_MC_ON, 0);
                        QueueClass.AutoSeqStop.Clear();
                        swEMSDelay.Restart();

                        int EMScnt = QueueClass.PreAlarmQueue.Count;

                        for (int i = 0; i < EMScnt; i++)
                        {
                            var alarmState = QueueClass.PreAlarmQueue.Dequeue();
                            frmError FrmError = new frmError();

                            switch (alarmState)
                            {
                                case ALARM_CODE.NONE:
                                    break;
                                case ALARM_CODE.EMS_DETECTION:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.EMS_DETECTION, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[EMO S/W] Emergency Stopped!";
                                    break;
                                case ALARM_CODE.C_BOX_TEMP_40:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.C_BOX_TEMP_40, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[C-Box Temp 40°C] Emergency Stopped!";
                                    break;
                                case ALARM_CODE.C_BOX_SMOKE_DETECTION:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.C_BOX_SMOKE_DETECTION, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[C-Box Smoke Detect] Emergency Stopped!";
                                    break;
                                case ALARM_CODE.LOCAL_TEMP_40:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.LOCAL_TEMP_40, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[Local Temp 40°C] Emergency Stopped!";
                                    break;
                                case ALARM_CODE.LOCAL_SMOKE_DETECTION:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.LOCAL_SMOKE_DETECTION, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[Local Smoke Detect] Emergency Stopped!";
                                    break;
                                case ALARM_CODE.DOOR_OPEN:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.DOOR_OPEN, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[Doorlock Contact] Emergency Stopped!";
                                    break;
                                //case ALARM_CODE.FAN_ON_ERROR:
                                //    chamber.JasTechAlarmAdd(ALARM_CODE.FAN_ON_ERROR, 0, DateTime.Now);
                                //    FrmError.lblError.Text = "[FAN On Error] Emergency Stopped!";
                                //    break; //fan은 ems상황안만들고 알람만 띄우도록
                                case ALARM_CODE.AIR_PRESS_ERROR:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.AIR_PRESS_ERROR, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[Air Press Error] Emergency Stopped!";
                                    break;
                                case ALARM_CODE.Z_AXIS_FLS_DETECT:
                                    chamber.JasTechAlarmAdd(ALARM_CODE.Z_AXIS_FLS_DETECT, 0, DateTime.Now);
                                    FrmError.lblError.Text = "[Z-Axis FLS Detect] Emergency Stopped!";
                                    break;
                            }

                            FrmError.TopMost = true;
                            FrmError.Show();
                        }
                    }
                    if (oldtrayAutoSeq != trayAutoSeq)
                    {
                        QueueClass.AutoSeqChange.Enqueue(trayAutoSeq);
                        oldtrayAutoSeq = trayAutoSeq;
                    }

                }
                catch
                {
                    LogClass.LogAdd("AutoSequenceThreadProc error", HISTORY_LEVEL.LOW);
                }
                Application.DoEvents(); // Consider the impact of this in your loop
                Thread.Sleep(1);
            }
        }

        private void btnAutoRun_Click(object sender, EventArgs e)
        {
            QueueClass.AutoSeqStop.Clear();
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;

            var chamber = GlobalClass.Chamber[boxsel];
            chamber.MainCtlRunCheck = false; // 25.06.19 MainCtl에서 돌렸을 때, PreProduct에서 돌렸을 때 선택 채널 불러오기 구분용
            string[] _sbcTrayID = new string[97];

            _sbcTrayID[0] = "None";
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                _sbcTrayID[i + 1] = string.Empty;
            }
            string result_str = chamber.sbc_client.JasTechTrayID_Set(_sbcTrayID);
            chamber.isCellIdSet = false;

            if (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on) //auto mode
            {
                if (boxsel >= 0 && cbRecipe.SelectedIndex >= 0)
                {
                    if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on && Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                        Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_DOWN].on && Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                    {
                        string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                        GlobalClass.Chamber[boxsel].Box.recipe.Load(rcp_path);

                        bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];

                        //기존 dgv
                        //for (int i = 0; i < dgvChSelect.RowCount; i++)
                        //{
                        //    for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                        //    {
                        //        cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                        //    }
                        //}

                        //변경 dgv
                        for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                        {
                            for (int i = 0; i < dgvChSelect.RowCount; i++)
                            {
                                cell_sel[(j * dgvChSelect.RowCount) + i] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                            }
                        }

                        GlobalClass.Chamber[0].CellSelect(cell_sel);
                        //string[] cell_id = new string[GlobalClass.MAX_CHANNEL];
                        //for (int i = 0; i < cell_sel.Length; i++)
                        //{
                        //    cell_id[i] = "test" + i.ToString();
                        //}

                        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                        {
                            string cid = GlobalClass.Chamber[0].cell_id[i];
                            GlobalClass.Chamber[0].mes_info.CellID[i] = string.IsNullOrEmpty(cid) ? string.Empty : cid; //여긴 추후에 사용가능성 있음 250625
                        }

                        QueueClass.AutoSeqStart.Enqueue(true);
                        GlobalClass.MainCtl_allChStop = false;
                        GlobalFunctionClass.PopupSuccess("Auto Run success!");
                    }
                    else
                    {
                        //frmError FrmError = new frmError();
                        //FrmError.lblError.Text = "[Auto Run Fail] Please waiting Align Release";
                        //FrmError.TopMost = true;
                        //FrmError.Show();

                        frmMessage fm = new frmMessage("[Auto Run Fail] Please waiting Align Release");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                else if (cbRecipe.SelectedIndex < 0)
                {
                    GlobalClass.MainCtl_allChStop = true;

                    //frmError FrmError = new frmError();
                    //FrmError.lblError.Text = "[Auto Run Fail] Please select recipe";
                    //FrmError.TopMost = true;
                    //FrmError.Show();

                    frmMessage fm = new frmMessage("[Auto Run Fail] Please select recipe");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
                else
                {
                    GlobalClass.MainCtl_allChStop = true;

                    //frmError FrmError = new frmError();
                    //FrmError.lblError.Text = "[Power Box] Not Found!";
                    //FrmError.TopMost = true;
                    //FrmError.Show();

                    frmMessage fm = new frmMessage("[Power Box] Not Found!");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
            else //manual mode 또는 none
            {
                bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];
                string[] cell_id = new string[GlobalClass.MAX_CHANNEL];

                //기존 dgv
                //for (int i = 0; i < dgvChSelect.RowCount; i++)
                //{
                //    for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                //    {
                //        cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                //    }
                //}

                //변경 dgv
                for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                {
                    for (int i = 0; i < dgvChSelect.RowCount; i++)
                    {
                        cell_sel[(j * dgvChSelect.RowCount) + i] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                    }
                }

                string ch_enable = string.Empty;
                for (int i = 0; i < cell_sel.Length; i++)
                {
                    if (cell_sel[i])
                    {
                        if (ch_enable.Length > 0)
                            ch_enable += "," + (i + 1).ToString();
                        else ch_enable += (i + 1).ToString();
                    }
                    cell_id[i] = "test" + i.ToString();
                }
                string rcp_path = string.Empty;
                if (cbRecipe.SelectedIndex < 0)
                {
                    //frmError FrmError = new frmError();
                    //FrmError.lblError.Text = "[Auto Run Fail] Please select recipe";
                    //FrmError.TopMost = true;
                    //FrmError.Show();
                    //return;

                    MessageBox.Show("Please select a recipe!");
                    return;
                }
                else rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                GlobalClass.Chamber[0].Box.recipe.Load(rcp_path);
                GlobalClass.Chamber[0].sbc_client.RecipeWrite(GlobalClass.Chamber[0].Box.recipe.rcpinfo, ch_enable);

                if (GlobalClass.Chamber[0].sbc_client.Run(ch_enable, cell_id).CompareTo("SUCCESS") == 0)
                {
                    GlobalFunctionClass.PopupSuccess("SBC run success!");
                    GlobalClass.MainCtl_allChStop = false;
                }
                else
                {
                    GlobalFunctionClass.PopupWarning("SBC run fail!");
                    GlobalClass.MainCtl_allChStop = true;
                }
            }
        }

        private void btnAutoStop_Click(object sender, EventArgs e)
        {
            //if (cbRecipe.SelectedIndex >= 0)
            {
                if (GlobalClass.Chamber[0].sbc_client.Stop())
                {
                    GlobalFunctionClass.PopupSuccess("SBC stop success!");
                    GlobalClass.MainCtl_allChStop = true;
                }
                else
                {
                    GlobalFunctionClass.PopupWarning("SBC stop fail!");
                    GlobalClass.MainCtl_allChStop = false;
                }
            }

            QueueClass.AutoSeqStart.Clear();

            if (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on) //auto mode
            {
                QueueClass.AutoSeqStop.Enqueue(true);
                GlobalClass.Chamber[0].sbc_client.HVControl(false);
            }
            else //manual mode
            {
                //GlobalClass.Chamber[0].sbc_client.HVControl(false); //매뉴얼모드일때는 일단제거 250617
            }
        }
        private void Label_Init()
        {/*
            for (int i = 0; i < ((int)SequenceList.Error + 1); i++)
            {
                lbSequence[i] = new Label();
            }*/
            lbSequence[0] = lbSeq0;
            lbSequence[1] = lbSeq1;
            lbSequence[2] = lbSeq2;
            lbSequence[3] = lbSeq3;
            lbSequence[4] = lbSeq4;
            lbSequence[5] = lbSeq5;
            lbSequence[6] = lbSeq6;
        }
        private void CurrentSequence(SequenceList sel)
        {
            for (int i = 0; i < ((int)SequenceList.ALIGN_RELEASE + 1); i++)
            {
                if (i != (int)sel)
                {
                    lbSequence[i].BackColor = Color.White;
                    lbSequence[i].ForeColor = Color.Black;
                }
                else
                {
                    lbSequence[i].BackColor = Color.Green;
                    lbSequence[i].ForeColor = Color.White;
                    lblCurrentSeq.Text = sel.ToString();
                }
            }
        }

        private void timerErrorCheck_Tick(object sender, EventArgs e)
        {
            if (QueueClass.AutoSeqChange.Count > 0)
            {
                TrayAutoSeq AutoSeq = QueueClass.AutoSeqChange.Dequeue();
                switch (AutoSeq)
                {
                    case TrayAutoSeq.STOP:
                    case TrayAutoSeq.NONE:
                    case TrayAutoSeq.ERROR:
                        CurrentSequence(SequenceList.STOP);
                        break;
                    case TrayAutoSeq.TRAY_IN_CHECK:
                    case TrayAutoSeq.HV_ON:
                    case TrayAutoSeq.HV_ON_CHECK:
                        CurrentSequence(SequenceList.TRAY_IN_CHECK);
                        break;
                    case TrayAutoSeq.ALIGN:
                    case TrayAutoSeq.ALIGN_CHECK:
                        CurrentSequence(SequenceList.ALIGN);
                        break;
                    case TrayAutoSeq.TRAY_UP:
                    case TrayAutoSeq.TRAY_UP_CHECK:
                        CurrentSequence(SequenceList.TRAY_UP);
                        break;
                    case TrayAutoSeq.CHARGE_DISCHARGE:
                        CurrentSequence(SequenceList.CHARGE_DISCHARGE);
                        break;
                    case TrayAutoSeq.TRAY_RESET:
                    case TrayAutoSeq.TRAY_RESET_CHECK:
                    case TrayAutoSeq.TRAY_DOWN:
                    case TrayAutoSeq.TRAY_DOWN_CHECK:
                        CurrentSequence(SequenceList.TRAY_DOWN);
                        break;
                    case TrayAutoSeq.ALIGN_RELEASE:
                    case TrayAutoSeq.ALIGN_RELEASE_CHECK:
                        CurrentSequence(SequenceList.ALIGN_RELEASE);
                        break;
                }
            }
        }

        private void btnEmgStopTest_Click(object sender, EventArgs e)
        {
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

        bool activateFormExist = false;

        private void activateForm(Form activateForm)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];

            if (activateFormExist == false)
            {
                Motion.SetDO(OUTPUT.OUT_TOWERLAMP_RED, 1);
                //Motion.SetDO(OUTPUT.OUT_BUZZER1, 1); //부저 임시제거, 현재 수시로 팬 작업중 250707
                chamber.JasTechAlarmAdd(ALARM_CODE.FAN_ON_ERROR, 0, DateTime.Now);

                activateFormExist = true;
                activateForm.TopMost = true; // 해당 폼을 맨 위로
                activateForm.FormClosing += formClosingEvent;
                activateForm.Show();
            }
        }
        private void formClosingEvent(object sender, EventArgs e)
        {
            activateFormExist = false;
        }

        private void btnProcessInfo_Click(object sender, EventArgs e)
        {
            if (cbRecipe.SelectedIndex > -1)
            {
                string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                GlobalClass.Chamber[0].Box.recipe.Load(rcp_path);
                frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[0].Box.recipe);
                frc.StartPosition = FormStartPosition.CenterScreen;
                frc.ShowDialog();
                frc.Dispose();
                frc = null;
            }
            else
            {
                frmMessage fm = new frmMessage("레시피를 선택해 주세요.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void dgvChSelect_MouseUp(object sender, MouseEventArgs e)
        {
            foreach (DataGridViewRow row in dgvChSelect.Rows)
            {
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    if (row.Cells[i].Selected) row.Cells[i].Style.BackColor = Color.Lime;
                    else row.Cells[i].Style.BackColor = Color.White;
                }
            }
        }

        private void cbRecipe_DropDown(object sender, EventArgs e)
        {
            RecipeListUpdate(cbRecipe);
        }

        bool IOalarmCheck = false;
        bool old_sbc_connected = false;

        private void timerEMSCheck_Tick(object sender, EventArgs e)
        {
            timerEMSCheck.Enabled = false;
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) boxsel = 0; //선행기용 -> 0 강제입력
            var chamber = GlobalClass.Chamber[boxsel];

            if (IOalarmCheck && !old_sbc_connected && chamber.sbc_connected) //sbc가 끊어졌다가 다시 연결됬을때 + IO보드 알람이 발생 후
            {
                IOalarmCheck = false;
                Motion.ConnectIOMoter(4, 0); //재연결할때 ems타이머들 다 꺼야함
            }
            else if (chamber.sbc_connected)
            {
                old_sbc_connected = chamber.sbc_connected;
            }
            else if (old_sbc_connected && !chamber.sbc_connected) //sbc가 연결되었다가 끊어졌을때
            {
                old_sbc_connected = chamber.sbc_connected;
                chamber.AlarmAdd(ALARM_CODE.IO_BOARD_CONNET_ERROR, 0, DateTime.Now); //챔버프로세스클래스에서 띄울시 sbc해제알람 먼저 뜨고 리프레시 해야 이 알람이 떠서 위치변경
                IOalarmCheck = true; //io 알람띄웠는지 확인용
            }
            
            if (!Motion.m_bConnectIO)
            {
                timerEMSCheck.Enabled = true;
                return;
            }
            
            if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_RED].on)
            {
                btnAlarmReset.BackColor = Color.Red;
            }
            else
            {
                btnAlarmReset.BackColor = Color.Silver;
            }

            if ((trayAutoSeq != TrayAutoSeq.NONE) && (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on))
            {//오토모드 런상태
                btnAutoRun.BackColor = Color.LimeGreen;
            }
            else 
            {//오토모드 대기상태
                btnAutoRun.BackColor = Color.LightSeaGreen;
            }

            if (Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) //teach
            {
                GlobalFunctionClass.BlinkLampList.Remove(LAMPCOLOR.GREEN);
                Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);
                Motion.SetDO(OUTPUT.OUT_TOWERLAMP_YELLOW, 1);
            }
            else if (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on) //auto
            {
                Motion.SetDO(OUTPUT.OUT_TOWERLAMP_YELLOW, 0);

                if (trayAutoSeq != TrayAutoSeq.NONE)
                {//런상태
                    GlobalFunctionClass.BlinkLampList.Remove(LAMPCOLOR.GREEN);

                    if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_RED].on) //오토 모드 런 상태일때 레드가 켜져있을때 다른 램프 off
                    {
                        Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);
                    }
                    else
                    {
                        Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 1);
                    }
                }
                else
                {//대기상태
                    if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_GREEN].on)
                    {
                        //Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);
                        GlobalFunctionClass.StopLampBlink(LAMPCOLOR.GREEN);
                    }
                    else
                    {
                        if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_RED].on) //오토 모드 대기 상태일때 레드가 켜져있을때 다른 램프 off
                        {
                            GlobalFunctionClass.BlinkLampList.Remove(LAMPCOLOR.GREEN);
                            Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);
                        }
                        else
                        {
                            GlobalFunctionClass.StartLampBlink(LAMPCOLOR.GREEN);
                        }
                    }
                }
            }

            bool AllFanCheck = false;

            if (chamber.sbc_connected)
            {
                if (!Motion.stsIn[(int)INPUT.IN_C_BOX_TEMP_40_ALARM_B].on) //B접
                {
                    if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.C_BOX_TEMP_40)) //알람이 1번만 발생했는지 확인용
                    {
                        chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.C_BOX_TEMP_40);
                        QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.C_BOX_TEMP_40);
                    }
                }
                else
                {
                    chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.C_BOX_TEMP_40);
                }

                if (!Motion.stsIn2[(int)INPUT2.INOUT1_LOCAL_TEMP_40_ALARM_B].on) //B접
                {
                    if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.LOCAL_TEMP_40))
                    {
                        chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.LOCAL_TEMP_40);
                        QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.LOCAL_TEMP_40);
                    }
                }
                else
                {
                    chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.LOCAL_TEMP_40);
                }

                if (!Motion.stsIn[(int)INPUT.IN_C_BOX_SMOKE_DET_ERROR_B].on) //B접
                {
                    if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.C_BOX_SMOKE_DETECTION))
                    {
                        chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.C_BOX_SMOKE_DETECTION);
                        QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.C_BOX_SMOKE_DETECTION);
                    }
                }
                else
                {
                    chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.C_BOX_SMOKE_DETECTION);
                }

                if (!Motion.stsIn2[(int)INPUT2.INOUT1_LOCAL_SMOKE_DET_ERROR_B].on) //B접
                {
                    if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.LOCAL_SMOKE_DETECTION))
                    {
                        chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.LOCAL_SMOKE_DETECTION);
                        QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.LOCAL_SMOKE_DETECTION);
                    }
                }
                else
                {
                    chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.LOCAL_SMOKE_DETECTION);
                }

                if (!Motion.stsIn[(int)INPUT.IN_EMS_CONTACT1].on) //B접
                {
                    if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.EMS_DETECTION))
                    {
                        chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.EMS_DETECTION);
                        QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.EMS_DETECTION);
                    }
                }
                else
                {
                    chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.EMS_DETECTION);
                }

                if (!cbSkipFanCheck.Checked)
                {
                    if (Motion.stsIn[(int)INPUT.IN_FAN1_LEFT].on &&
                        Motion.stsIn[(int)INPUT.IN_FAN2_LEFT].on &&
                        Motion.stsIn[(int)INPUT.IN_FAN3_LEFT].on &&
                        Motion.stsIn[(int)INPUT.IN_FAN4_LEFT].on &&
                        Motion.stsIn[(int)INPUT.IN_FAN5_LEFT].on &&
                        Motion.stsIn[(int)INPUT.IN_FAN6_LEFT].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN7_RIGHT].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN8_RIGHT].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN9_RIGHT].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN10_RIGHT].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN11_RIGHT].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN12_RIGHT].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN13_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN14_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN15_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN16_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN17_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN18_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN19_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN20_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN21_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN22_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN23_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN24_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN25_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN26_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN27_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN28_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN29_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN30_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN31_MIDDLE].on &&
                        Motion.stsIn_Fan[(int)INPUT_FAN.INOUT2_FAN32_MIDDLE].on)
                    {
                        AllFanCheck = true;
                    }
                    else
                    {
                        AllFanCheck = false;
                    }

                    if (!AllFanCheck)
                    {
                        if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.FAN_ON_ERROR))
                        {
                            chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.FAN_ON_ERROR);
                            //QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.FAN_ON_ERROR); //팬은 알람만 띄우기로 우리끼리 지정함
                        }
                        frmError FrmError = new frmError();
                        FrmError.lblError.Text = "[FAN On Error] Please turn on the fan!";
                        activateForm(FrmError);
                    }
                    else
                    {
                        chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.FAN_ON_ERROR);
                    }
                }

                if (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on)
                {
                    if (!cbSkipDoorContactCheck.Checked)
                    {
                        if (!Motion.stsIn[(int)INPUT.IN_DOORLOCK1_CONTACT1].on ||
                            !Motion.stsIn[(int)INPUT.IN_DOORLOCK1_CONTACT2].on ||
                            !Motion.stsIn[(int)INPUT.IN_DOORLOCK2_CONTACT1].on ||
                            !Motion.stsIn[(int)INPUT.IN_DOORLOCK2_CONTACT2].on)
                        {
                            if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.DOOR_OPEN))
                            {
                                chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.DOOR_OPEN);
                                QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.DOOR_OPEN);
                            }
                        }
                        else
                        {
                            chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.DOOR_OPEN);
                        }
                    }
                }

                if (!Motion.stsIn[(int)INPUT.IN_AIR_PRESSURE_CHECK].on)
                {
                    if (!chamber.PreEmsAlarmHashSet.Contains(ALARM_CODE.AIR_PRESS_ERROR))
                    {
                        chamber.PreEmsAlarmHashSet.Add(ALARM_CODE.AIR_PRESS_ERROR);
                        QueueClass.PreAlarmQueue.Enqueue(ALARM_CODE.AIR_PRESS_ERROR);
                    }
                }
                else
                {
                    chamber.PreEmsAlarmHashSet.Remove(ALARM_CODE.AIR_PRESS_ERROR);
                }
            }

            timerEMSCheck.Enabled = true;
        }
        private void AutoCsvSave()

        {
            ChartDataClass resultData = new ChartDataClass();
            List<FileData> fileList = new List<FileData>();
            //csv 생성할것 ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
            {
                bool exist = false;
                int bay = -1;
                int floor = -1;
                int select = GlobalClass.GetChamberIndex();
                if (select < 0)
                {
                    GlobalFunctionClass.PopupWarning("Chamber not connected!");
                    return;
                }
                //bay = _resultdata.cbResultDataCol.SelectedIndex + 1;
                //floor = _resultdata.cbResultDataRow.SelectedIndex + 1;
                bay = 1;
                floor = 1;

                DateTime startDate = DateTime.Today.AddDays(-1);
                DateTime endDate = startDate.AddDays(1);


                {
                    string url = @"ftp://" + GlobalClass.Chamber[select].ip_sbc + @"/run/media/mmcblk0p2/app/result";
                    string sel_url = string.Empty;
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                    request.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                    request.Method = WebRequestMethods.Ftp.ListDirectory;
                    try
                    {
                        using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                        {
                            using (Stream responseStream = response.GetResponseStream())
                            {
                                using (StreamReader reader = new StreamReader(responseStream))
                                {
                                    string responseString = reader.ReadToEnd();
                                    string[] folderList = responseString.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                                    if (folderList.Length > 0)
                                    {
                                        var reversedFolderList = new List<string>(folderList);
                                        reversedFolderList.Reverse();

                                        var item = reversedFolderList[0];
                                        {
                                            if (DateTime.TryParseExact(item, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                            {
                                                if (fileDate >= startDate && fileDate <= endDate)
                                                {
                                                    sel_url = url + "/" + item + "/";
                                                    FtpWebRequest requestfile = (FtpWebRequest)WebRequest.Create(sel_url);
                                                    requestfile.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                                                    requestfile.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                                                    using (FtpWebResponse responsefile = (FtpWebResponse)requestfile.GetResponse())
                                                    {
                                                        using (Stream responseStreamfile = responsefile.GetResponseStream())
                                                        {
                                                            using (StreamReader readerfile = new StreamReader(responseStreamfile))
                                                            {
                                                                string responseStringfile = readerfile.ReadToEnd();

                                                                string[] filename = responseStringfile.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                                                                string[] filename_rev = filename.Reverse().ToArray(); // 역순
                                                                string file = filename_rev[0]; // 가장 첫번째 파일
                                                                {
                                                                    string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                                    if ((!fileDetailes[0].Contains("d")) && (!fileDetailes[0].Contains("total")))
                                                                    {
                                                                        if (fileDetailes.Length > 9) // 250721 Tray 01 이런식으로 트레이아이디에 공백 들어있으면 여기로 들어옴
                                                                        {
                                                                            Console.WriteLine("file name was wrong ( except empty and _ )");
                                                                        }
                                                                        else
                                                                        {
                                                                            if (fileDetailes[8].Contains(".dat"))
                                                                            {
                                                                                fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileDetailes[8] });
                                                                                string trans = fileDetailes[8].Split('.')[0];
                                                                                if (trans.Contains("last"))
                                                                                {
                                                                                    string csvUrl = sel_url + fileDetailes[8];
                                                                                    string targetChamberFolderPath = SettingInfoClass.ResultPath + "Stage" + bay + '_' + floor + "\\";
                                                                                    string save_date = DateTime.Today.ToString("yyyyMMdd");
                                                                                    string targetFolderPath = targetChamberFolderPath + save_date + "\\";
                                                                                    DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                                                                                    //if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                                                                                    //di = null;
                                                                                    //
                                                                                    //di = new DirectoryInfo(targetFolderPath);
                                                                                    //if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                                                                                    //di = null;
                                                                                    DateTime lastModifiedDate = new DateTime();
                                                                                    FtpWebRequest request_date = (FtpWebRequest)WebRequest.Create(csvUrl); // 20241230 일단 EndTime ftp 서버 파일 마지막 수정일자로 가져옴
                                                                                    request_date.Method = WebRequestMethods.Ftp.GetDateTimestamp;
                                                                                    request_date.Credentials = new NetworkCredential("root", "root");
                                                                                    try
                                                                                    {
                                                                                        using (FtpWebResponse responseLMD = (FtpWebResponse)request_date.GetResponse())
                                                                                        {
                                                                                            lastModifiedDate = responseLMD.LastModified;
                                                                                        }
                                                                                    }
                                                                                    catch { }
                                                                                    request_date.Abort();
                                                                                    request_date = null;

                                                                                    bool ret = resultData.Result_Load_From_FTP(csvUrl, "admin", "admin1234!@#$");
                                                                                    if (ret)
                                                                                    {
                                                                                        if (resultData.datacount > 0)
                                                                                        {
                                                                                            string fileName = fileDetailes[8].Split('.')[0].Replace("last_", string.Empty);
                                                                                            string StartTime = ($"{DateTime.Today.ToString("yyyy-MM-dd ")}{fileName.Substring(0, 2)}:{fileName.Substring(2, 2)}:{fileName.Substring(4, 2)}");
                                                                                            string EndTime = ($"{lastModifiedDate.ToString("yyyy-MM-dd ")}{resultData.winfo.writedata[resultData.datacount - 1].insertedtime.hour:D2}:{resultData.winfo.writedata[resultData.datacount - 1].insertedtime.minute:D2}:{resultData.winfo.writedata[resultData.datacount - 1].insertedtime.second:D2}");
                                                                                            //di = new DirectoryInfo(targetChamberFolderPath);
                                                                                            //if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                                                                                            //di = null;
                                                                                            //
                                                                                            //di = new DirectoryInfo(targetFolderPath);
                                                                                            //if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                                                                                            //di = null;

                                                                                            string path = string.Empty;

                                                                                            path = targetFolderPath + "\\" + fileDetailes[8].Split('.')[0] + ".csv";


                                                                                            ret = false;
                                                                                            bool msg = false;
                                                                                            string exception = string.Empty;
                                                                                            string csvpath = path;

                                                                                            //FileStream fs = null;
                                                                                            //StreamWriter sw = null;
                                                                                            //Encoding ec = null;
                                                                                            try
                                                                                            {
                                                                                                #region 제이스텍 결과데이터 저장
                                                                                                string JasTechFullfileName = fileDetailes[8].Replace("last_", string.Empty).Replace(".dat", string.Empty);
                                                                                                string JasTechfileName = fileDetailes[8].Replace("last_", string.Empty);

                                                                                                string JasTechtargetFolderPath = SettingInfoClass.ChartPath + DateTime.Today.ToString("yyyyMMdd") + "\\";
                                                                                                DirectoryInfo JasTechdi = new DirectoryInfo(JasTechtargetFolderPath);
                                                                                                if (!JasTechdi.Exists) GlobalFunctionClass.FolderCreate(JasTechtargetFolderPath);
                                                                                                di = null;
                                                                                                string JasTechDpath = Path.Combine(JasTechtargetFolderPath, JasTechfileName);

                                                                                                string year = DateTime.Now.Year.ToString();
                                                                                                string month = DateTime.Now.Month.ToString("D2");
                                                                                                string day = DateTime.Now.Day.ToString("D2");
                                                                                                string hour = DateTime.Now.Hour.ToString("D2");
                                                                                                string minute = DateTime.Now.Minute.ToString("D2");
                                                                                                string second = DateTime.Now.Second.ToString("D2");
                                                                                                string Jastech_result_path = SettingInfoClass.JasTech_Result_Path + year + "/" + month + "/" + day;
                                                                                                DirectoryInfo Jastech_di = new DirectoryInfo(Jastech_result_path);
                                                                                                if (!Jastech_di.Exists) GlobalFunctionClass.FolderCreate(Jastech_result_path);
                                                                                                Jastech_di = null;
                                                                                                string JasTechPath = string.Empty;

                                                                                                JasTechPath = Jastech_result_path + "//" + "Equip5_1_" + DateTime.Today.ToString("yyyyMMdd") + "_" + JasTechFullfileName + "_" + "STEP" + ".csv";
                                                                                                
                                                                                                if (File.Exists(JasTechPath)) File.Delete(JasTechPath);

                                                                                                using (var JasTechfs = new FileStream(JasTechPath, FileMode.OpenOrCreate, FileAccess.Write))
                                                                                                using (var JasTechsw = new StreamWriter(JasTechfs, new UTF8Encoding(true)))
                                                                                                {
                                                                                                    string JasTechHeader = "스텝,설비코드,공정코드,모드,채널,트레이ID,셀ID,종지전압,종지전류,종지용량,종지시간,종지온도,5분후전류,CC시간,셀코드,검사시작 시간,검사종료 시간";
                                                                                                    JasTechsw.WriteLine(JasTechHeader);
                                                                                                    JasTechfs.Seek(0, SeekOrigin.End);

                                                                                                    for (int j = 0; j < resultData.datacount; j++)
                                                                                                    {
                                                                                                        string writeData = string.Empty;
                                                                                                        bool end_complete_check = false;
                                                                                                        bool nextStep_check = false;
                                                                                                        string ch_data = string.Empty;

                                                                                                        for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                                                                                        {
                                                                                                            //if ((JasTechResultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                                                                            //{
                                                                                                            //    if ((JasTechResultData.winfo.writedata[j].data[ch].complete > (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_ING) &&
                                                                                                            //        (JasTechResultData.winfo.writedata[j].data[ch].complete < (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_END))
                                                                                                            //    {
                                                                                                            //        end_complete_check = true;
                                                                                                            //    }

                                                                                                            //    //if (j > 0 && JasTechResultData.winfo.writedata[j - 1].data[ch].step_num < JasTechResultData.winfo.writedata[j].data[ch].step_num)
                                                                                                            //    //{
                                                                                                            //    //    nextStep_check = true;
                                                                                                            //    //}
                                                                                                            //}

                                                                                                            ch_data = string.Empty;

                                                                                                            //if ((JasTechResultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                                                                            //{
                                                                                                            //    //if ((end_complete_check)/* || nextStep_check*/)
                                                                                                            //    {
                                                                                                            //        writeData = JasTechResultData.winfo.writedata[j - 1].data[ch].step_num.ToString();
                                                                                                            //        ch_data += "," + GlobalClass.JasTechEquipCode;
                                                                                                            //        ch_data += "," + GlobalClass.JasTechCycleCode;
                                                                                                            //        ch_data += "," + GlobalClass.OpModeList[JasTechResultData.winfo.writedata[j].data[ch].operation_mode];
                                                                                                            //        ch_data += "," + (ch + 1);
                                                                                                            //        ch_data += "," + GlobalClass.JasTechTrayID;
                                                                                                            //        //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                                                                            //        string cid = GlobalClass.Chamber[select].cell_id[ch];
                                                                                                            //        ch_data += "," + (string.IsNullOrEmpty(cid) ? string.Empty : cid);
                                                                                                            //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].voltage / 10.0).ToString();
                                                                                                            //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].current / 10.0).ToString();
                                                                                                            //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].capacity / 10.0).ToString();
                                                                                                            //        ch_data += "," + $"T{JasTechResultData.winfo.writedata[j - 1].insertedtime.hour:D2}:{JasTechResultData.winfo.writedata[j - 1].insertedtime.minute:D2}:" +
                                                                                                            //            $"{JasTechResultData.winfo.writedata[j - 1].insertedtime.second:D2}.{JasTechResultData.winfo.writedata[j - 1].insertedtime.millisecond:D3}";
                                                                                                            //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].battery_temperature / 10.0).ToString();
                                                                                                            //        ch_data += ",-";
                                                                                                            //        ch_data += ",-";
                                                                                                            //        ch_data += ",-";

                                                                                                            //        //writeData = JasTechResultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                                                                            //        //ch_data += "," + GlobalClass.JasTechEquipCode;
                                                                                                            //        //ch_data += "," + GlobalClass.JasTechCycleCode;
                                                                                                            //        //ch_data += "," + GlobalClass.OpModeList[JasTechResultData.winfo.writedata[j].data[ch].operation_mode];
                                                                                                            //        //ch_data += "," + (ch + 1);
                                                                                                            //        //ch_data += "," + GlobalClass.JasTechTrayID;
                                                                                                            //        //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                                                                            //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                                                                                            //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                                                                            //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                                                                            //        //ch_data += "," + $"T{JasTechResultData.winfo.writedata[j].insertedtime.hour:D2}:{JasTechResultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                                                                                            //        //    $"{JasTechResultData.winfo.writedata[j].insertedtime.second:D2}.{JasTechResultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                                                                                            //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                                                                            //        //ch_data += ",-";
                                                                                                            //        //ch_data += ",-";
                                                                                                            //        //ch_data += ",-";
                                                                                                            //        if (lbStartTime.Text != string.Empty)
                                                                                                            //        {
                                                                                                            //            ch_data += "," + lbStartTime.Text;
                                                                                                            //        }
                                                                                                            //        else
                                                                                                            //        {
                                                                                                            //            ch_data += "," + "0";
                                                                                                            //        }
                                                                                                            //        if (lbEndTime.Text != string.Empty)
                                                                                                            //        {
                                                                                                            //            ch_data += "," + lbEndTime.Text;
                                                                                                            //        }
                                                                                                            //        else
                                                                                                            //        {
                                                                                                            //            ch_data += "," + "0";
                                                                                                            //        }
                                                                                                            //        writeData += ch_data;
                                                                                                            //        JasTechsw.WriteLine(writeData);
                                                                                                            //    }
                                                                                                            //}
                                                                                                            //end_complete_check = false;
                                                                                                            //nextStep_check = false;

                                                                                                            if ((resultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                                                                            {
                                                                                                                //if ((end_complete_check)/* || nextStep_check*/)
                                                                                                                {
                                                                                                                    writeData = resultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                                                                                    ch_data += "," + GlobalClass.JasTechEquipCode;
                                                                                                                    ch_data += "," + GlobalClass.JasTechCycleCode;
                                                                                                                    ch_data += "," + GlobalClass.OpModeList[resultData.winfo.writedata[j].data[ch].operation_mode];
                                                                                                                    ch_data += "," + (ch + 1);
                                                                                                                    //ch_data += "," + GlobalClass.JasTechTrayID;
                                                                                                                    ch_data += "," + resultData.winfo.trayiddata.trayId;
                                                                                                                    //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                                                                                    //string cid = GlobalClass.Chamber[select].cell_id[ch];
                                                                                                                    //ch_data += "," + (string.IsNullOrEmpty(cid) ? string.Empty : cid);
                                                                                                                    ch_data += "," + resultData.winfo.trayiddata.cellId[ch];
                                                                                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                                                                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                                                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                                                                                    ch_data += "," + $"T{resultData.winfo.writedata[j].insertedtime.hour:D2}:{resultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                                                                                                        $"{resultData.winfo.writedata[j].insertedtime.second:D2}.{resultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                                                                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                                                                                    ch_data += ",-";
                                                                                                                    ch_data += ",-";
                                                                                                                    ch_data += ",-";

                                                                                                                    //writeData = JasTechResultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                                                                                    //ch_data += "," + GlobalClass.JasTechEquipCode;
                                                                                                                    //ch_data += "," + GlobalClass.JasTechCycleCode;
                                                                                                                    //ch_data += "," + GlobalClass.OpModeList[JasTechResultData.winfo.writedata[j].data[ch].operation_mode];
                                                                                                                    //ch_data += "," + (ch + 1);
                                                                                                                    //ch_data += "," + GlobalClass.JasTechTrayID;
                                                                                                                    //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                                                                                    //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                                                                                                    //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                                                                                    //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                                                                                    //ch_data += "," + $"T{JasTechResultData.winfo.writedata[j].insertedtime.hour:D2}:{JasTechResultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                                                                                                    //    $"{JasTechResultData.winfo.writedata[j].insertedtime.second:D2}.{JasTechResultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                                                                                                    //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                                                                                    //ch_data += ",-";
                                                                                                                    //ch_data += ",-";
                                                                                                                    //ch_data += ",-";
                                                                                                                    if (StartTime != string.Empty)
                                                                                                                    {
                                                                                                                        ch_data += "," + StartTime;
                                                                                                                    }
                                                                                                                    else
                                                                                                                    {
                                                                                                                        ch_data += "," + "0";
                                                                                                                    }
                                                                                                                    if (EndTime != string.Empty)
                                                                                                                    {
                                                                                                                        ch_data += "," + EndTime;
                                                                                                                    }
                                                                                                                    else
                                                                                                                    {
                                                                                                                        ch_data += "," + "0";
                                                                                                                    }
                                                                                                                    writeData += ch_data;
                                                                                                                    JasTechsw.WriteLine(writeData);
                                                                                                                }
                                                                                                            }
                                                                                                            end_complete_check = false;
                                                                                                            nextStep_check = false;
                                                                                                        }

                                                                                                        JasTechfs.Seek(0, SeekOrigin.End);
                                                                                                    }
                                                                                                    JasTechsw.Flush();
                                                                                                }
                                                                                                #endregion

                                                                                                ret = true;
                                                                                            }
                                                                                            catch (IOException)
                                                                                            {
                                                                                                ret = false;
                                                                                                msg = true;
                                                                                            }
                                                                                            catch (Exception ex)
                                                                                            {
                                                                                                exception = ex.Message;
                                                                                                Console.WriteLine("frmChartOptionView CSV_Create() Exception ex : " + ex.ToString());
                                                                                            }
                                                                                            finally
                                                                                            {
                                                                                                //if (fs != null)
                                                                                                //{
                                                                                                //    sw.Close();
                                                                                                //    sw.Dispose();
                                                                                                //}
                                                                                                //if (sw != null)
                                                                                                //{
                                                                                                //    fs.Close();
                                                                                                //    fs.Dispose();
                                                                                                //}
                                                                                                resultData.Clear();
                                                                                            }

                                                                                            if (!ret)
                                                                                            {
                                                                                                if (msg)
                                                                                                {
                                                                                                    frmMessage fm = new frmMessage("Failed to save CSV file(Please close the open file)");
                                                                                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                                                                                    fm.Show();
                                                                                                    fm.Dispose();
                                                                                                    fm = null;
                                                                                                    return;
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    frmMessage fm = new frmMessage($"Failed to save CSV file({exception})");
                                                                                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                                                                                    fm.Show();
                                                                                                    fm.Dispose();
                                                                                                    fm = null;
                                                                                                    return;
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            frmMessage fm = new frmMessage("Failed to save CSV file(Empty data)");
                                                                                            fm.StartPosition = FormStartPosition.CenterScreen;
                                                                                            fm.Show();
                                                                                            fm.Dispose();
                                                                                            fm = null;
                                                                                            return;
                                                                                        }
                                                                                        frmMessage fms = new frmMessage("Successfully saved CSV file");
                                                                                        fms.StartPosition = FormStartPosition.CenterScreen;
                                                                                        fms.Show();
                                                                                        fms.Dispose();
                                                                                        fms = null;
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        frmMessage fm = new frmMessage("Failed to save CSV file(Ftp data load fail)");
                                                                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                                                                        fm.Show();
                                                                                        fm.Dispose();
                                                                                        fm = null;
                                                                                    }

                                                                                }
                                                                            }
                                                                        }
                                                                    }

                                                                }
                                                                filename = null;
                                                                filename_rev = null;
                                                            }
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        frmMessage fm = new frmMessage("Result data list does not exist");
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.Show();
                                        fm.Dispose();
                                        fm = null;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    catch (WebException ex)
                    {
                        frmMessage fm = new frmMessage(ex.Message);
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.Show();
                        fm.Dispose();
                        fm = null;
                        return;
                    }
                    request = null;

                    if (fileList.Count < 1)
                    {
                        frmMessage fm = new frmMessage("Result data file does not exist.");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.Show();
                        fm.Dispose();
                        fm = null;
                        return;
                    }
                }





#if false
                        string[] filelist = Directory.GetFiles(path);

                        string responseString = reader.ReadToEnd();
                        string[] folderList = responseString.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                        if (folderList.Length > 0)
                        {
                            var reversedFolderList = new List<string>(folderList);
                            reversedFolderList.Reverse();

                            foreach (var item in reversedFolderList)
                            {
                                if (DateTime.TryParseExact(item, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                {
                                    if (fileDate >= startDate && fileDate <= endDate)
                                    {
                                        sel_url = url + "/" + item + "/";
                                        FtpWebRequest requestfile = (FtpWebRequest)WebRequest.Create(sel_url);
                                        requestfile.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                                        requestfile.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                                        using (FtpWebResponse responsefile = (FtpWebResponse)requestfile.GetResponse())
                                        {
                                            using (Stream responseStreamfile = responsefile.GetResponseStream())
                                            {
                                                using (StreamReader readerfile = new StreamReader(responseStreamfile))
                                                {
                                                    string responseStringfile = readerfile.ReadToEnd();

                                                    string[] filename = responseStringfile.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                                                    string[] filename_rev = filename.Reverse().ToArray(); // 역순
                                                    foreach (string file in filename_rev)
                                                    {
                                                        string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        if ((!fileDetailes[0].Contains("d")) && (!fileDetailes[0].Contains("total")))
                                                        {
                                                            if (fileDetailes.Length > 9)
                                                            {

                                                            }
                                                            else
                                                            {
                                                                if (fileDetailes[8].Contains(".dat"))
                                                                {
                                                                    if (timeCheck)
                                                                    {
                                                                        string trans = fileDetailes[8].Split('.')[0];
                                                                        DateTime targetTime = DateTime.ParseExact(trans, "HHmmss", null);
                                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                                        {
                                                                            fileList.Add(new FileData { Date = fileDate, Number = box_index, FileName = fileDetailes[8] });
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        fileList.Add(new FileData { Date = fileDate, Number = box_index, FileName = fileDetailes[8] });
                                                                    }
                                                                }
                                                            }
                                                        }

                                                    }
                                                    filename = null;
                                                    filename_rev = null;
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                        }








                        foreach (string file in filelist)
                        {
                            string fileName = Path.GetFileNameWithoutExtension(file);
                            //if (fileName.Length >= 17 && fileName.Contains("_"))
                            if (fileName.Length >= 10 && fileName.Contains("xml"))
                            {
                                //string dateString = fileName.Substring(fileName.IndexOf('_') + 1, 14);
                                string dateString = fileName.Substring(fileName.IndexOf('_') + 1, 14);
                                if (DateTime.TryParseExact(dateString, "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                {
                                    if (fileDate >= startDate && fileDate <= endDate)
                                    {
                                        int num = int.Parse(fileName.Substring(0, fileName.IndexOf('_')));
                                        if (timeCheck)
                                        {
                                            string trans = fileDate.ToString("HH:mm:ss");
                                            DateTime targetTime = DateTime.ParseExact(trans, "HH:mm:ss", null);
                                            if (targetTime >= startTime && targetTime <= endTime)
                                            {
                                                fileList.Add(new FileData { Date = fileDate, Number = num, FileName = fileName });
                                            }
                                        }
                                        else
                                        {
                                            fileList.Add(new FileData { Date = fileDate, Number = num, FileName = fileName });
                                        }
                                    }
                                }
                            }
                        }

                        // Sort the fileList based on Date, Number, and FileName
                        fileList = fileList.OrderByDescending(f => f.Date).ThenByDescending(f => f.Number).ThenByDescending(f => f.FileName).ToList();
                        int box_index = ((cbResultDataRow.SelectedIndex + 1) + (5 * ((cbResultDataCol.SelectedIndex + 1) - 1)));
                        // Clear the existing DataGridView
                        dgvFileList.Rows.Clear();

                        // Populate the DataGridView with the sorted data
                        foreach (var fileData in fileList)
                        {
                            if (fileData.Number == box_index)
                            {
                                string formattedNumber = fileData.Number.ToString("D3"); // Format Number column with leading zeros
                                string formattedDate = fileData.Date.ToString("yyyy-MM-dd"); // Format Date column as needed
                                dgvFileList.Rows.Add(formattedDate, formattedNumber, fileData.FileName);
                            }
                        }
#endif
            }
            //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) boxsel = 0;
            var chamber = GlobalClass.Chamber[boxsel];
            if (!chamber.sbc_connected) return;
            chamber.sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE);
        }

        private void btnPauseToStart_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) boxsel = 0;
            var chamber = GlobalClass.Chamber[boxsel];
            if (!chamber.sbc_connected) return;
            chamber.sbc_client.StartControl((int)SBC_CONTROL_CMD.PAUSE_TO_START);
        }

        private void btnNextStep_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) boxsel = 0;
            var chamber = GlobalClass.Chamber[boxsel];
            if (!chamber.sbc_connected) return;
            chamber.sbc_client.StartControl((int)SBC_CONTROL_CMD.NEXT);
        }
    }
}
