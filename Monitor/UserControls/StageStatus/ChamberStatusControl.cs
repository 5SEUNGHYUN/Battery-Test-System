using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.GlobalClass;
using static Monitor.userclass.EquipmentClass;

namespace Monitor.UserControls.StageStatus
{
    public partial class ChamberStatusControl : UserControl
    {
        SubControl.ChamberInfoControl chamberInfoControl1;
        RecipePackData OldRecipe;

        public ChamberStatusControl()
        {
            InitializeComponent();
            OldRecipe.recipe = new RecipeData[GlobalClass.MAX_RECIPE_STEP_CNT];
            for(int i=0;i< OldRecipe.recipe.Length;i++)
            {
                OldRecipe.recipe[i] = new RecipeData();
                OldRecipe.recipe[i].data = new string[151];
            }
            GlobalFunctionClass.DoubleBuffered(dgvStepInfo, true);
            timerRealData.Enabled = true;

            chamberInfoControl1 = new SubControl.ChamberInfoControl();
            chamberInfoControl1.SuspendLayout();
            chamberInfoControl1.Dock = DockStyle.Fill;
            chamberInfoControl1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            chamberInfoControl1.Location = new Point(880, 0);
            chamberInfoControl1.Size = new Size(293, 116);
            chamberInfoControl1.TabIndex = 52;
            tableLayoutPanel5.Controls.Add(chamberInfoControl1, 12, 0);
            tableLayoutPanel5.SetColumnSpan(chamberInfoControl1, 2);
            tableLayoutPanel5.SetRowSpan(chamberInfoControl1, 4);
            chamberInfoControl1.ResumeLayout();
        }

        public Color DgvStepForeColorSet(int type, string ColorString) // type 0: step, 1: state
        {
            Color ret = Color.White;
            switch (type)
            {
                case 0: // step
                    {
                        //OpModeList = { "-", "Rest", "CC Charge", "CCCV Charge", "CC Discharge", "CCCV Discharge", "OCV" };
                        if (ColorString.Contains("Charge")) ret = Color.Blue; // cc charge, cccv charge
                        else if (ColorString.Contains("Discharge")) ret = Color.Brown; // cc discharge, cccv discharge
                        else ret = Color.Green; // rest, ocv
                    }
                    break;
                case 1: // state
                    {
                        if (ColorString.Contains("RUN")) ret = Color.Blue;
                        else if (ColorString.Contains("Ready")) ret = Color.Brown;
                        else ret = Color.Gray; // END
                    }
                    break;
            }
            return ret;
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            //if (_refreshScreen)
            {
                string data_s = string.Empty;
                //dgvRealTimeCh1.SuspendLayout();
                //dgvRealTimeCh2.SuspendLayout();
                //dgvRealTimeCh3.SuspendLayout();
                int chamber_index = GlobalClass.GetChamberIndex();
                if (chamber_index >= 0)
                {
                    var chamber = GlobalClass.Chamber[chamber_index];

                    //if (chamber.Status.key_mode == KEY_MODE.LOCAL)
                    //{
                    //    lbOperationMode.Text = KEY_MODE.LOCAL.ToString();
                    //    lbOperationMode.BackColor = GlobalClass.Current_Mode_Color_List[(int)KEY_MODE.LOCAL];
                    //}
                    //else if (chamber.Status.key_mode == KEY_MODE.REMOTE)
                    //{
                    //    lbOperationMode.Text = chamber.Status.unit_mode.ToString();
                    //    if (chamber.Status.unit_mode != UNIT_MODE.NONE)
                    //    {
                    //        lbOperationMode.BackColor = GlobalClass.Current_Mode_Color_List[(int)chamber.Status.unit_mode];
                    //    }

                    //}

                    if (Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) //teach
                    {
                        lbOperationMode.Text = "TEACH";
                        lbOperationMode.BackColor = GlobalClass.Current_Mode_Color_List[1];

                        ////타워램프 프리프로덕트컨트롤로 이동250707
                        //GlobalFunctionClass.BlinkLampList.Remove(LAMPCOLOR.GREEN);
                        //Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);
                        //Motion.SetDO(OUTPUT.OUT_TOWERLAMP_YELLOW, 1);
                    }
                    else if (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on) //auto
                    {
                        lbOperationMode.Text = "AUTO";
                        lbOperationMode.BackColor = GlobalClass.Current_Mode_Color_List[2];
                        //Motion.SetDO(OUTPUT.OUT_TOWERLAMP_YELLOW, 0);

                        //if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on)
                        //{//런상태
                        //    GlobalFunctionClass.BlinkLampList.Remove(LAMPCOLOR.GREEN);

                        //    if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_RED].on) //오토 모드 런 상태일때 레드가 켜져있을때 다른 램프 off
                        //    {
                        //        Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);
                        //    }
                        //    else
                        //    {
                        //        Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 1);
                        //    }
                        //}
                        //else
                        //{//대기상태
                        //    //Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 0);

                        //    if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_RED].on) //오토 모드 대기 상태일때 레드가 켜져있을때 다른 램프 off
                        //    {
                        //        GlobalFunctionClass.BlinkLampList.Remove(LAMPCOLOR.GREEN);
                        //    }
                        //    else
                        //    {
                        //        GlobalFunctionClass.StartLampBlink(LAMPCOLOR.GREEN);
                        //    }
                        //}
                    }
                    else //none
                    {
                        lbOperationMode.Text = "NONE";
                        lbOperationMode.BackColor = GlobalClass.Current_Mode_Color_List[0];
                    }

                    //if (chamber.Status.unit_mode == UNIT_MODE.MANUAL) lbOperationStatus.Text = CURRENT_STATE.STOPPED.ToString();
                    //else lbOperationStatus.Text = chamber.Status.current_state.ToString();
                    if (chamber.sbc_connected)
                    {
                        lbOperationStatus.Text = "CONNECT";
                        lbOperationStatus.BackColor = GlobalClass.Current_State_Color_List[(int)CURRENT_STATE.IDLE];
                    }
                    else
                    {
                        lbOperationStatus.Text = "DISCONNECT";
                        //lbOperationStatus.BackColor = GlobalClass.Current_State_Color_List[(int)CURRENT_STATE.UNDEFINED];
                        lbOperationStatus.BackColor = Color.Gray;
                        lbOperationMode.Text = "NONE";
                        lbOperationMode.BackColor = Color.Gray;
                    }
                    bool disconnect_check = false;
                    string connect_str = string.Empty;

                    //if (!chamber.sbc_connected)
                    //{
                    //    connect_str += "SBC";
                    //    disconnect_check = true;
                    //}
                    //if (!chamber.plc_connected)
                    //{
                    //    if(connect_str.Length>0) connect_str += "|PLC";
                    //    else connect_str += "PLC";
                    //    disconnect_check = true;
                    //}
                    //if(disconnect_check) lbOperationStatus.Text += "(D:"+connect_str+ ")";
                    //if (chamber.Status.unit_mode == UNIT_MODE.MANUAL) lbOperationStatus.BackColor = GlobalClass.Current_State_Color_List[(int)CURRENT_STATE.STOPPED];
                    //else lbOperationStatus.BackColor = GlobalClass.Current_State_Color_List[(int)chamber.Status.current_state];
                    byte tstep = 0;
                    byte tcomp = 0;
                    byte tcop_mode = 0;
                    byte talive = 0;
                    DateTime sdt = GlobalFunctionClass.time_t2DateTime(chamber.Box.mnt.st.time);
                    DateTime cdt = GlobalFunctionClass.time_t2DateTime(chamber.Box.mnt.cur.time);
                    double svr = chamber.Plc.PLC_Servo_Valve_Value.ServoValveKpa;
                    int sms = chamber.Box.mnt.st.millitm;
                    int cms = chamber.Box.mnt.cur.millitm;
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {
                        byte alive = chamber.Box.mnt.ch_ver[i / 4];
                        byte step = chamber.Box.mnt.ch[i].step_num;
                        byte comp = chamber.Box.mnt.ch[i].complete;
                        byte err = chamber.Box.mnt.ch[i].error_code;
                        byte op_mode = chamber.Box.mnt.ch[i].operation_mode;

                        /*
                        byte stop_cond = chamber.Box.mnt.ch[i].stop_condition;
                        byte cop_mode = chamber.Box.mnt.ch[i].cur_operation_mode;
                        
                        double volt = chamber.Box.mnt.ch[i].voltage / 10.0;
                        double curr = chamber.Box.mnt.ch[i].current / 10.0;
                        double capa = chamber.Box.mnt.ch[i].capacity / 10.0;
                        double pvolt = chamber.Box.mnt.ch[i].prevoltage / 10.0;
                        double bdtemp = chamber.Box.mnt.ch[i].temperature / 10.0;
                        double res = chamber.Box.mnt.ch[i].interfacial_resistance / 10.0;
                        double btemp = chamber.Box.mnt.batttemperature[i];
                        double eff = ((pvolt / volt) * 100);*/

                        if ((step > 0) && (err == 0) && (alive > 0))
                        {
                            if(tstep <= step) tstep = step;
                            tcomp = comp;
                            tcop_mode = op_mode;
                            talive = alive;
                        }
                    }

                    lblStep.Text = tstep.ToString();
                    //lblState.Text = GlobalClass.CompleteList[tcomp];
                    if (chamber.Box.mnt.state == (byte)CURRENT_STATE.EXECUTE)
                        lblState.Text = "RUN";
                    else
                        lblState.Text = "STOP";

                    if (talive > 0) lblOpMode.Text = GlobalClass.OpModeList[tcop_mode];

                    if (labelStatus1.Text.CompareTo("Tray")==0)
                    {
                        //labelVal1.Text = chamber.tray_id;
                        //labelVal2.Text = "Disengage";
                        labelVal3.Text = chamber.Plc.PLC_Input.pre.ShutterUp ? "Open" : "Close";
                        //labelVal4.Text = chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition.ToString("F1");
                    }
                    else
                    {
                        labelVal3.Text = sdt.ToString("yyyy-MM-ddTHH:mm:ss") + "." + sms.ToString("D3");
                        //labelVal4.Text = chamber.tray_id;
                        TimeSpan dateDiff = cdt - sdt;
                        int msDiff = (cms - sms);
                        if (msDiff < 0) msDiff = (msDiff + 1000) % 1000;
                        labelVal7.Text = ((int)dateDiff.TotalHours).ToString() + ":" + dateDiff.ToString(@"mm\:ss") + "." + msDiff.ToString("D3");
                    }

                    if (!Motion.stsIn[(int)INPUT.IN_DOORLOCK1_CONTACT1].on ||
                        !Motion.stsIn[(int)INPUT.IN_DOORLOCK1_CONTACT2].on ||
                        !Motion.stsIn[(int)INPUT.IN_DOORLOCK2_CONTACT1].on ||
                        !Motion.stsIn[(int)INPUT.IN_DOORLOCK2_CONTACT2].on)
                        lblDoorState.Text = "Open";
                    else lblDoorState.Text = "Close";
                    if (chamber.isCellIdSet)
                    {
                        if (string.IsNullOrEmpty(chamber.jastech_tray_id[0]))
                        {
                            lblTrayId.Text = GlobalClass.JasTechTrayID;
                        }
                        else
                        {
                            lblTrayId.Text = chamber.jastech_tray_id[0];
                        }
                    }
                    else
                    {
                        lblTrayId.Text = "-";
                    }

                    if (svr <= -65000) labelVal6.Text = "Error";
                    else labelVal6.Text = svr.ToString("F2");


                    dgvStepInfo.SuspendLayout();

                    if ((!OldRecipe.recipe.SequenceEqual(chamber.Box.recipe.rcpinfo.recipe))|| (OldRecipe.recipe_cnt != chamber.Box.recipe.rcpinfo.recipe_cnt))
                    {
                        
                        OldRecipe.recipe_cnt = chamber.Box.recipe.rcpinfo.recipe_cnt;
                        Array.Copy(chamber.Box.recipe.rcpinfo.recipe, OldRecipe.recipe, chamber.Box.recipe.rcpinfo.recipe.Length);
                        dgvStepInfo.Rows.Clear();
                        int opmode_index = (int)RecipeIndex.MODE_COMMAND;
                        for (int i=0;i< OldRecipe.recipe_cnt;i++)
                        {
                            if (OldRecipe.recipe[i].data[opmode_index].CompareTo("NONE") != 0)
                            {
                                dgvStepInfo.Rows.Add(new object[] { (i + 1).ToString(), OldRecipe.recipe[i].data[opmode_index], "Ready" });

                                int len = dgvStepInfo.Rows.Count;
                                dgvStepInfo.Rows[len - 1].Cells[1].Style.ForeColor = DgvStepForeColorSet(0, OldRecipe.recipe[i].data[opmode_index]);
                                dgvStepInfo.Rows[len - 1].Cells[2].Style.ForeColor = Color.Green;
                            }
                        }
                    }
                    if (tstep > 0 && (dgvStepInfo.Rows.Count >= tstep))
                    {
                        for (int i = 0; i < dgvStepInfo.Rows.Count; i++)
                        {
                            STEP_STATE ss = STEP_STATE.NONE;
                            int sel = i + 1;
                            if (sel < tstep) ss = STEP_STATE.END;
                            else if (sel == tstep) ss = STEP_STATE.RUNNING;
                            else ss = STEP_STATE.READY;

                            if(chamber.Box.mnt.state != (byte)CURRENT_STATE.EXECUTE) ss = STEP_STATE.END;
                            switch (ss)
                            {
                                case STEP_STATE.NONE:
                                    dgvStepInfo.Rows[i].Cells[2].Value = string.Empty;
                                    dgvStepInfo.Rows[i].Cells[2].Style.ForeColor = Color.White;
                                    break;
                                case STEP_STATE.READY:
                                    dgvStepInfo.Rows[i].Cells[2].Value = "Ready";
                                    dgvStepInfo.Rows[i].Cells[2].Style.ForeColor = Color.Brown;
                                    break;
                                case STEP_STATE.RUNNING:
                                    dgvStepInfo.Rows[i].Cells[2].Value = "Run";
                                    dgvStepInfo.Rows[i].Cells[2].Style.ForeColor = Color.Green;
                                    break;
                                case STEP_STATE.END:
                                    dgvStepInfo.Rows[i].Cells[2].Value = "End";
                                    dgvStepInfo.Rows[i].Cells[2].Style.ForeColor = Color.Gray;
                                    break;
                            }
                        }
                    }
                    dgvStepInfo.ResumeLayout();
                }
                timerRealData.Enabled = true;
            }
        }

        public void SetStage(SENSOR_STATUS ss)
        {
            switch(ss)
            {
                case SENSOR_STATUS.REALTIME_CHANNEL:
                    tableLayoutPanel5.ColumnCount = 14;
                    dgvStepInfo.Visible = false; //250701 임시제거
                    chamberInfoControl1.Visible = true;
                    labelStatus1.Text = "Step";
                    labelStatus2.Text = "State";
                    labelStatus3.Text = "Started Time";
                    labelStatus4.Text = "Tray ID";
                    labelStatus5.Text = "Door";
                    labelStatus6.Text = "SVR";
                    labelStatus7.Text = "Current Time";
                    lbOperationMode2.Text = "Mode / Status";
                    tableLayoutPanel5.SetColumnSpan(labelStatus4, 2);
                    tableLayoutPanel5.SetColumnSpan(lblTrayId, 2);
                    labelStatus1.Visible = true;
                    labelStatus2.Visible = true;
                    labelStatus3.Visible = true;
                    labelStatus4.Visible = true;
                    labelStatus5.Visible = true;
                    labelStatus6.Visible = false;
                    labelStatus7.Visible = true;
                    lblStep.Visible = true;
                    lblState.Visible = true;
                    lblOpMode.Visible = true;
                    labelVal3.Visible = true;
                    lblTrayId.Visible = true;
                    lblDoorState.Visible = true;
                    labelVal6.Visible = false;
                    labelVal7.Visible = true;
                    tableLayoutPanel5.RowStyles[0].SizeType = SizeType.Percent;
                    tableLayoutPanel5.RowStyles[1].SizeType = SizeType.Percent;
                    tableLayoutPanel5.RowStyles[2].SizeType = SizeType.Percent;
                    tableLayoutPanel5.RowStyles[0].Height = 50;
                    tableLayoutPanel5.RowStyles[1].Height = 50;
                    tableLayoutPanel5.RowStyles[2].Height = 50;

                    tableLayoutPanel5.ColumnStyles[0].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[1].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[0].Width = 10;
                    tableLayoutPanel5.ColumnStyles[1].Width = 10;
                    break;
                case SENSOR_STATUS.MAINTENANCE:
                    tableLayoutPanel5.ColumnCount = 2;
                    dgvStepInfo.Visible = false;
                    chamberInfoControl1.Visible = false;
                    labelStatus1.Visible = false;
                    labelStatus2.Visible = false;
                    labelStatus3.Visible = false;
                    labelStatus4.Visible = false;
                    labelStatus5.Visible = false;
                    labelStatus6.Visible = false;
                    labelStatus7.Visible = false;
                    lblStep.Visible = false;
                    lblState.Visible = false;
                    lblOpMode.Visible = false;
                    labelVal3.Visible = false;
                    lblTrayId.Visible = false;
                    lblDoorState.Visible = false;
                    labelVal6.Visible = false;
                    labelVal7.Visible = false;
                    tableLayoutPanel5.RowStyles[0].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[1].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[2].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[0].Height = 35;
                    tableLayoutPanel5.RowStyles[1].Height = 35;
                    tableLayoutPanel5.RowStyles[2].Height = 35;

                    tableLayoutPanel5.ColumnStyles[0].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[1].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[0].Width = 10;
                    tableLayoutPanel5.ColumnStyles[1].Width = 10;
                    break;
                case SENSOR_STATUS.OPERATE_EQUIPMENT:
                    float ColW = (float)(lbOperationMode.Width / 2) + lbOperationMode.Margin.Left;// + lbOperationMode.Margin.Right;
                    tableLayoutPanel5.ColumnCount = 8;
                    dgvStepInfo.Visible = false;
                    chamberInfoControl1.Visible = false;
                    labelStatus1.Text = "Tray";
                    labelStatus2.Text = "Tray Engage";
                    labelStatus5.Text = "Jig";
                    labelStatus4.Text = "Jig Position";
                    tableLayoutPanel5.SetColumnSpan(labelStatus4, 1);
                    tableLayoutPanel5.SetColumnSpan(lblTrayId, 1);
                    labelStatus1.Visible = true;
                    labelStatus2.Visible = true;
                    labelStatus3.Visible = false;
                    labelStatus4.Visible = true;
                    labelStatus5.Visible = true;
                    labelStatus6.Visible = false;
                    labelStatus7.Visible = false;
                    lblStep.Visible = true;
                    lblState.Visible = true;
                    lblOpMode.Visible = true;
                    lblDoorState.Visible = true;
                    lblTrayId.Visible = true;
                    labelVal3.Visible = false;
                    labelVal6.Visible = false;
                    labelVal7.Visible = false;
                    tableLayoutPanel5.RowStyles[0].SizeType = SizeType.Percent;
                    tableLayoutPanel5.RowStyles[1].SizeType = SizeType.Percent;
                    tableLayoutPanel5.RowStyles[2].SizeType = SizeType.Percent;
                    tableLayoutPanel5.RowStyles[0].Height = 50;
                    tableLayoutPanel5.RowStyles[1].Height = 50;
                    tableLayoutPanel5.RowStyles[2].Height = 50;

                    tableLayoutPanel5.ColumnStyles[0].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.ColumnStyles[1].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.ColumnStyles[0].Width = ColW;
                    tableLayoutPanel5.ColumnStyles[1].Width = ColW;
                    break;
                case SENSOR_STATUS.PACKML:
                    tableLayoutPanel5.ColumnCount = 2;
                    dgvStepInfo.Visible = false;
                    chamberInfoControl1.Visible = false;
                    labelStatus1.Visible = false;
                    labelStatus2.Visible = false;
                    labelStatus3.Visible = false;
                    labelStatus4.Visible = false;
                    labelStatus5.Visible = false;
                    labelStatus6.Visible = false;
                    labelStatus7.Visible = false;
                    lblStep.Visible = false;
                    lblState.Visible = false;
                    lblOpMode.Visible = false;
                    labelVal3.Visible = false;
                    lblTrayId.Visible = false;
                    lblDoorState.Visible = false;
                    labelVal6.Visible = false;
                    labelVal7.Visible = false;
                    tableLayoutPanel5.RowStyles[0].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[1].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[2].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[0].Height = 35;
                    tableLayoutPanel5.RowStyles[1].Height = 35;
                    tableLayoutPanel5.RowStyles[2].Height = 35;

                    tableLayoutPanel5.ColumnStyles[0].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[1].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[0].Width = 10;
                    tableLayoutPanel5.ColumnStyles[1].Width = 10;
                    break;
                case SENSOR_STATUS.DMC:
                    tableLayoutPanel5.ColumnCount = 2;
                    dgvStepInfo.Visible = false;
                    chamberInfoControl1.Visible = false;
                    labelStatus1.Visible = false;
                    labelStatus2.Visible = false;
                    labelStatus3.Visible = false;
                    labelStatus4.Visible = false;
                    labelStatus5.Visible = false;
                    labelStatus6.Visible = false;
                    labelStatus7.Visible = false;
                    lblStep.Visible = false;
                    lblState.Visible = false;
                    lblOpMode.Visible = false;
                    labelVal3.Visible = false;
                    lblTrayId.Visible = false;
                    lblDoorState.Visible = false;
                    labelVal6.Visible = false;
                    labelVal7.Visible = false;
                    tableLayoutPanel5.RowStyles[0].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[1].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[2].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[0].Height = 35;
                    tableLayoutPanel5.RowStyles[1].Height = 35;
                    tableLayoutPanel5.RowStyles[2].Height = 35;

                    tableLayoutPanel5.ColumnStyles[0].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[1].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[0].Width = 10;
                    tableLayoutPanel5.ColumnStyles[1].Width = 10;
                    break;
                case SENSOR_STATUS.MANUAL_PORT:
                    tableLayoutPanel5.ColumnCount = 2;
                    dgvStepInfo.Visible = false;
                    chamberInfoControl1.Visible = false;
                    labelStatus1.Visible = false;
                    labelStatus2.Visible = false;
                    labelStatus3.Visible = false;
                    labelStatus4.Visible = false;
                    labelStatus5.Visible = false;
                    labelStatus6.Visible = false;
                    labelStatus7.Visible = false;
                    lblStep.Visible = false;
                    lblState.Visible = false;
                    lblOpMode.Visible = false;
                    labelVal3.Visible = false;
                    lblTrayId.Visible = false;
                    lblDoorState.Visible = false;
                    labelVal6.Visible = false;
                    labelVal7.Visible = false;
                    tableLayoutPanel5.RowStyles[0].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[1].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[2].SizeType = SizeType.Absolute;
                    tableLayoutPanel5.RowStyles[0].Height = 35;
                    tableLayoutPanel5.RowStyles[1].Height = 35;
                    tableLayoutPanel5.RowStyles[2].Height = 35;

                    tableLayoutPanel5.ColumnStyles[0].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[1].SizeType = SizeType.Percent;
                    tableLayoutPanel5.ColumnStyles[0].Width = 10;
                    tableLayoutPanel5.ColumnStyles[1].Width = 10;
                    break;
            }
        }
    }
}
