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
using static Monitor.userclass.Chamber.ChamberProcessClass;
using static Monitor.userclass.EquipmentClass;
using Monitor.userclass.Chamber;
using Monitor.UserControls.StageStatus;
using Monitor.UserControls.SearchData.SubControl;
using System.IO;
using Monitor.UserControls.Cell_ID_JasTech;
using EnsisFormation.Controls;
using Monitor.form;
using System.Diagnostics;

namespace Monitor.UserControls.StageStatus
{
    public partial class MainControl : UserControl
    {
        string[] CellIds = new string[GlobalClass.MAX_CHANNEL];

        public MainControl()
        {
            InitializeComponent();
            timerRealData.Enabled = true;
            RecipeListUpdate(cbRecipe);
            if (cbRecipe.Items.Count > 0) cbRecipe.SelectedIndex = 0;
            btnRun.Enabled = false;
            btnStop.Enabled = false;

            for (int i = 0; i < CellIds.Length; i++)
            {
                CellIds[i] = string.Empty;
            }
        }

        bool allChAlarmCheck = false;

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            this.SuspendLayout();

            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel >= 0)
            {
                var chamber = GlobalClass.Chamber[boxsel];
                var list = GlobalClass.Chamber[0].CurrentAlarmsList();

                if (chamber.sbc_connected)
                {
                    lbConnectStatus.Text = "CONNECT";
                    lbConnectStatus.BackColor = Color.White;
                    btnRun.Enabled = true;
                    btnStop.Enabled = true;

                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {
                        string labelName = "lbCh" + (i + 1);
                        Label lbl = this.Controls.Find(labelName, true).FirstOrDefault() as Label;

                        if (GlobalClass.Chamber[boxsel].isCellIdSet) // Cell Id 받아왔을 때
                        {
                            if (string.IsNullOrEmpty(CellIds[i])) // null이나 비어있으면 Empty 처리
                                lbl.BackColor = Color.White;
                            //else // 사용하는 셀이면 idle 색깔로 변경. Cell Id 변경을 idle에서만 가능하도록 해야하나?
                            //  lbl.BackColor = Color.MistyRose;

                            tbTrayID.Text = GlobalClass.JasTechTrayID;
                        }

                        byte step = chamber.Box.mnt.ch[i].step_num;
                        byte comp = chamber.Box.mnt.ch[i].complete;
                        byte op_mode = chamber.Box.mnt.ch[i].operation_mode;
                        byte alive = chamber.Box.mnt.ch_ver[i / 4];
                        byte err = chamber.Box.mnt.ch[i].error_code;
                        string stropmode = string.Empty;
                        STEP_STATE ss = STEP_STATE.NONE;

                        if (((0 <= comp && comp < 3) && step > 0 && alive > 0))
                        {
                            ss = STEP_STATE.RUNNING;
                        }
                        else if ((!GlobalClass.MainCtl_allChStop && Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on))
                        {
                            ss = STEP_STATE.READY;
                        }
                        else
                        {
                            ss = STEP_STATE.END;
                        }
                        
                        if (/*(list.Count > 0) || */GlobalClass.autoSeqErrorCheck) //여기서 list를 보면, 채널알람일 경우에도 전체알람이 떠서 제거함 250811
                        {
                            //ss = STEP_STATE.ERROR;
                            allChAlarmCheck = true; //전채널 알람 true, 전채널 논알람 false
                        }

                        if (err > 0)
                        {
                            if ((err == 94) || (err == 103) || (err == 104) || ((err >= 162) && (err <= 164)) || ((err >= 167) && (err <= 178)) || (err == 183)) //시스템 에러코드에 따른 장비 운영 상세 내역 문서 기준으로 수정 250908
                            {
                                //all channel stop
                                allChAlarmCheck = true;
                            }
                            else
                            {
                                //channel stop
                                ss = STEP_STATE.ERROR;
                            }
                        }

                        if (GlobalClass.MainCtl_allChStop)
                        {
                            ss = STEP_STATE.END;
                        }

                        //if (!GlobalClass.IsCellIdSet) // Cell Id 적용 X 일 때 ㅡㅡㅡㅡㅡㅡㅡㅡ 내부 테스트용
                        //{
                        //    switch (ss) // 평소처럼 전체 라벨 색상 변화
                        //    {
                        //        case STEP_STATE.NONE:
                        //        case STEP_STATE.END: //idle
                        //            lbl.BackColor = Color.MistyRose;
                        //            break;
                        //        case STEP_STATE.RUNNING:
                        //        case STEP_STATE.READY: //run
                        //            lbl.BackColor = Color.Green;
                        //            break;
                        //        case STEP_STATE.ERROR: //error
                        //            lbl.BackColor = Color.Red;
                        //            break;
                        //    }
                        //}
                        //else // Cell Id 적용되었을 때
                        {
                            if (!string.IsNullOrEmpty(CellIds[i])) // 사용하는 셀일때만 색상 변화
                            {
                                switch (ss)
                                {
                                    case STEP_STATE.NONE:
                                    case STEP_STATE.END: //idle
                                        lbl.BackColor = Color.MistyRose;
                                        break;
                                    case STEP_STATE.RUNNING:
                                    case STEP_STATE.READY: //run
                                        lbl.BackColor = Color.Green;
                                        break;
                                    case STEP_STATE.ERROR: //error
                                        lbl.BackColor = Color.Red;
                                        break;
                                }

                                if (allChAlarmCheck)
                                {
                                    allChAlarmCheck = false;
                                    lbl.BackColor = Color.Red;
                                }
                            }
                        }

                        if (op_mode >= 0 && step > 0)
                        {
                            stropmode = GlobalClass.OpModeList[op_mode];
                            lbInfoStatus.Text = stropmode;
                            lbInfoStep.Text = step.ToString();
                        }

                        if (comp == 3 || GlobalClass.MainCtl_allChStop || (step <= 0 && alive <= 0))
                        {
                            lbInfoStatus.Text = "-";
                            lbInfoStep.Text = "-";
                        }

                        #region Door Contact State UI Renew
                        if (Motion.stsIn[(int)INPUT.IN_DOORLOCK1_CONTACT1].on)
                        {
                            lblPmDoor1.Text = "Closed";
                            lblPmDoor1.BackColor = Color.Green;
                        }
                        else
                        {
                            lblPmDoor1.Text = "Opened";
                            lblPmDoor1.BackColor = Color.Orange;
                        }

                        if (Motion.stsIn[(int)INPUT.IN_DOORLOCK1_CONTACT2].on)
                        {
                            lblPmDoor2.Text = "Closed";
                            lblPmDoor2.BackColor = Color.Green;
                        }
                        else
                        {
                            lblPmDoor2.Text = "Opened";
                            lblPmDoor2.BackColor = Color.Orange;
                        }

                        if (Motion.stsIn[(int)INPUT.IN_DOORLOCK2_CONTACT1].on)
                        {
                            lblJigDoor1.Text = "Closed";
                            lblJigDoor1.BackColor = Color.Green;
                        }
                        else
                        {
                            lblJigDoor1.Text = "Opened";
                            lblJigDoor1.BackColor = Color.Orange;
                        }

                        if (Motion.stsIn[(int)INPUT.IN_DOORLOCK2_CONTACT2].on)
                        {
                            lblJigDoor2.Text = "Closed";
                            lblJigDoor2.BackColor = Color.Green;
                        }
                        else
                        {
                            lblJigDoor2.Text = "Opened";
                            lblJigDoor2.BackColor = Color.Orange;
                        }
                        #endregion

                        if (Motion.stsOut[(int)OUTPUT.OUT_TOWERLAMP_RED].on)
                        {
                            btnReset.BackColor = Color.Red;
                        }
                        else
                        {
                            btnReset.BackColor = Color.Silver;
                        }
                    }
                }
                else
                {
                    lbConnectStatus.Text = "DISCONNECT";
                    lbConnectStatus.BackColor = Color.Gray;
                    lbInfoStatus.Text = string.Empty;
                    lbInfoStep.Text = string.Empty;
                    btnRun.Enabled = false;
                    btnStop.Enabled = false;
                }
            }
            else
            {
                lbConnectStatus.Text = "DISCONNECT";
                lbConnectStatus.BackColor = Color.Gray;
                lbInfoStatus.Text = string.Empty;
                lbInfoStep.Text = string.Empty;
            }

            this.ResumeLayout();
            timerRealData.Enabled = true;
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
#if true
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];
            
            if (chamber.isCellIdSet) // 25.06.13 Cell Id 적용 필수
            {
                chamber.MainCtlRunCheck = true;
                QueueClass.AutoSeqStop.Clear();
                
                if (Motion.stsIn2[(int)INPUT2.INOUT1_AUTO_MODE_SW].on) //auto mode
                {
                    if (boxsel >= 0 && cbRecipe.SelectedIndex >= 0)
                    {
                        if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE1_BWD].on && Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_SIDE_GUIDE2_BWD].on &&
                            Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_DOWN].on && Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on)
                        {
                            lbReservedRcp.Text = cbRecipe.Text;
                            string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                            chamber.Box.recipe.Load(rcp_path);
                            bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];

                            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                            {
                                cell_sel[i] = string.IsNullOrEmpty(CellIds[i]) ? false : true; // null이나 Empty이면 false, Cell Id 존재하면 true
                            }
                            string ch_enable = string.Empty;
                            for (int i = 0; i < GlobalClass.MAX_CHANNEL/*cell_sel.Length*/; i++)
                            {
                                if (cell_sel[i])
                                {
                                    if (ch_enable.Length > 0)
                                        ch_enable += "," + (i + 1).ToString();
                                    else ch_enable += (i + 1).ToString();
                                }
                            }
                            //chamber.CellSelect(cell_sel);
                            int LoopCnt = (int)nudRecipeLoop.Value;
                            chamber.sbc_client.RecipeWrite(chamber.Box.recipe.rcpinfo, ch_enable, LoopCnt);


                            string[] cell_id = new string[GlobalClass.MAX_CHANNEL];
                            for (int i = 0; i < cell_sel.Length; i++)
                            {
                                cell_id[i] = CellIds[i];
                            }
                            chamber.mes_info.CellID = cell_id;

                            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                            {
                                string cid = GlobalClass.Chamber[0].cell_id[i];
                                chamber.mes_info.CellID[i] = string.IsNullOrEmpty(cid) ? string.Empty : cid;
                            }

                            QueueClass.AutoSeqStart.Enqueue(true);
                            GlobalClass.MainCtl_allChStop = false;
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
                else //manual mode
                {

                    //if (stopCheck) //무조건 안들어오게 임시설정, 모드로 확인이 가능하면 인풋 센서 보고 들어가게끔 수정필요
                    //{

                    //    int boxsel = GlobalClass.GetChamberIndex();
                    //    if (boxsel >= 0 && cbRecipe.SelectedIndex >= 0)
                    //    {
                    //        string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                    //        GlobalClass.Chamber[boxsel].Box.recipe.Load(rcp_path);

                    //        bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];
                    //        for (int i = 0; i < dgvChSelect.RowCount; i++)
                    //        {
                    //            for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                    //            {
                    //                cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                    //            }
                    //        }
                    //        GlobalClass.Chamber[0].CellSelect(cell_sel);
                    //        string[] cell_id = new string[GlobalClass.MAX_CHANNEL];
                    //        for (int i = 0; i < cell_sel.Length; i++)
                    //        {
                    //            cell_id[i] = "test" + i.ToString();
                    //        }
                    //        GlobalClass.Chamber[0].mes_info.CellID = cell_id;

                    //        QueueClass.AutoSeqStart.Enqueue(true);
                    //        Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 1);                         // Product, Maint 모드일 때 Auto Sequence 작동 중 WHITE LAMP 점등
                    //    }
                    //    else if (cbRecipe.SelectedIndex < 0)
                    //    {
                    //        frmError FrmError = new frmError();
                    //        FrmError.lblError.Text = "[Auto Run Fail] Please select recipe";
                    //        activateForm(FrmError);
                    //    }
                    //    else
                    //    {
                    //        frmError FrmError = new frmError();
                    //        FrmError.lblError.Text = "[Power Box] Not Found!";
                    //        activateForm(FrmError);
                    //    }

                    //}
                    //else
                    {

                        bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];

                        for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                        {
                            cell_sel[i] = string.IsNullOrEmpty(CellIds[i]) ? false : true; // null이나 Empty이면 false, Cell Id 존재하면 true
                        }
                        string ch_enable = string.Empty;
                        for (int i = 0; i < GlobalClass.MAX_CHANNEL/*cell_sel.Length*/; i++)
                        {
                            if (cell_sel[i])
                            {
                                if (ch_enable.Length > 0)
                                    ch_enable += "," + (i + 1).ToString();
                                else ch_enable += (i + 1).ToString();
                            }
                        }

                        if (cbRecipe.SelectedItem != null)
                        {
                            lbReservedRcp.Text = cbRecipe.Text;
                            string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                            chamber.Box.recipe.Load(rcp_path);
                            int LoopCnt = (int)nudRecipeLoop.Value;
                            chamber.sbc_client.RecipeWrite(chamber.Box.recipe.rcpinfo, ch_enable, LoopCnt);

                            /*
                            //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                            // Empty 아닌 채널만 sbc run 적용 25.05.21
                            int index = GlobalClass.GetChamberIndex();
                            bool[] select_channel = new bool[GlobalClass.MAX_CHANNEL];
                            if (index < 0) return;

                            //if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
                            //else
                            {
                                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                                {
                                    string labelName = "lbCh" + (i + 1);
                                    Label lbl = this.Controls.Find(labelName, true).FirstOrDefault() as Label;
                                    lbl.BackColor = Color.MistyRose;
                                    select_channel[i] = (lbl.BackColor == Color.White ? false : true); // Empty면 false
                                }
                                //if (cbRecipe.SelectedIndex >= 0)
                                {
                                    GlobalClass.Chamber[index].Box.recipe.Load(rcp_path);
                                    GlobalClass.Chamber[index].CellSelect(select_channel);
                                    GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.START);
                                }
                            }
                            //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                            */
                            if (chamber.sbc_client.Run(ch_enable, CellIds).CompareTo("SUCCESS") == 0)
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
                        else
                        {
                            MessageBox.Show("Please select a recipe!");
                            return;
                        }
                    }
                }
            }
            else
            {
                frmMessage fm = new frmMessage("Cell ID has not been set! Please set the Cell ID.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
#else
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];

            if (chamber.isCellIdSet) // 25.06.13 Cell Id 적용 필수
            {
                int chamber_index = GlobalClass.GetChamberIndex();
                if (chamber_index >= 0)
                {
                    if (Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) //manual mode
                    {
                        QueueClass.AutoSeqStop.Clear();

                        //if (stopCheck) //무조건 안들어오게 임시설정, 모드로 확인이 가능하면 인풋 센서 보고 들어가게끔 수정필요
                        //{

                        //    int boxsel = GlobalClass.GetChamberIndex();
                        //    if (boxsel >= 0 && cbRecipe.SelectedIndex >= 0)
                        //    {
                        //        string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                        //        GlobalClass.Chamber[boxsel].Box.recipe.Load(rcp_path);

                        //        bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];
                        //        for (int i = 0; i < dgvChSelect.RowCount; i++)
                        //        {
                        //            for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                        //            {
                        //                cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                        //            }
                        //        }
                        //        GlobalClass.Chamber[0].CellSelect(cell_sel);
                        //        string[] cell_id = new string[GlobalClass.MAX_CHANNEL];
                        //        for (int i = 0; i < cell_sel.Length; i++)
                        //        {
                        //            cell_id[i] = "test" + i.ToString();
                        //        }
                        //        GlobalClass.Chamber[0].mes_info.CellID = cell_id;

                        //        QueueClass.AutoSeqStart.Enqueue(true);
                        //        Motion.SetDO(OUTPUT.OUT_TOWERLAMP_GREEN, 1);                         // Product, Maint 모드일 때 Auto Sequence 작동 중 WHITE LAMP 점등
                        //    }
                        //    else if (cbRecipe.SelectedIndex < 0)
                        //    {
                        //        frmError FrmError = new frmError();
                        //        FrmError.lblError.Text = "[Auto Run Fail] Please select recipe";
                        //        activateForm(FrmError);
                        //    }
                        //    else
                        //    {
                        //        frmError FrmError = new frmError();
                        //        FrmError.lblError.Text = "[Power Box] Not Found!";
                        //        activateForm(FrmError);
                        //    }

                        //}
                        //else
                        {

                            bool[] cell_sel = new bool[GlobalClass.MAX_CHANNEL];
                            //string[] cell_id = new string[GlobalClass.MAX_CHANNEL];
                            //for (int i = 0; i < dgvChSelect.RowCount; i++)
                            //{
                            //    for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                            //    {
                            //        cell_sel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                            //    }
                            //}

                            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                            {
                                cell_sel[i] = string.IsNullOrEmpty(CellIds[i]) ? false : true; // null이나 Empty이면 false, Cell Id 존재하면 true
                            }
                            string ch_enable = string.Empty;
                            for (int i = 0; i < GlobalClass.MAX_CHANNEL/*cell_sel.Length*/; i++)
                            {
                                if (cell_sel[i])
                                {
                                    if (ch_enable.Length > 0)
                                        ch_enable += "," + (i + 1).ToString();
                                    else ch_enable += (i + 1).ToString();
                                }

                                //cell_id[i] = "test" + i.ToString();
                            }
                            if (cbRecipe.SelectedItem != null)
                            {
                                lbReservedRcp.Text = cbRecipe.Text;
                                string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                                GlobalClass.Chamber[0].Box.recipe.Load(rcp_path);
                                GlobalClass.Chamber[0].sbc_client.RecipeWrite(GlobalClass.Chamber[0].Box.recipe.rcpinfo, ch_enable);

                                /*
                                //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                                // Empty 아닌 채널만 sbc run 적용 25.05.21
                                int index = GlobalClass.GetChamberIndex();
                                bool[] select_channel = new bool[GlobalClass.MAX_CHANNEL];
                                if (index < 0) return;

                                //if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
                                //else
                                {
                                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                                    {
                                        string labelName = "lbCh" + (i + 1);
                                        Label lbl = this.Controls.Find(labelName, true).FirstOrDefault() as Label;
                                        lbl.BackColor = Color.MistyRose;
                                        select_channel[i] = (lbl.BackColor == Color.White ? false : true); // Empty면 false
                                    }
                                    //if (cbRecipe.SelectedIndex >= 0)
                                    {
                                        GlobalClass.Chamber[index].Box.recipe.Load(rcp_path);
                                        GlobalClass.Chamber[index].CellSelect(select_channel);
                                        GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.START);
                                    }
                                }
                                //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                                */
                                if (GlobalClass.Chamber[0].sbc_client.Run(ch_enable, CellIds).CompareTo("SUCCESS") == 0)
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
                            else
                            {
                                MessageBox.Show("Please select a recipe!");
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please change to Teach Mode!");
                        return;
                    }
                }
            }
            else
            {
                MessageBox.Show("Cell ID has not been set! Please set the Cell ID.");
            }
#endif
        }

        private void cbRecipe_DropDown(object sender, EventArgs e)
        {
            RecipeListUpdate(cbRecipe);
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

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (cbRecipe.SelectedIndex >= 0)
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

        private void label11_Click(object sender, EventArgs e)
        {
            //GlobalClass.Chamber[0].AlarmAdd(ALARM_CODE.SBC_FAIL + 92, 0, DateTime.Now); //배포용 알람제거
            //GlobalClass.Chamber[0].Box.mnt.ch[1].error_code = 163;
        }

        private void btnEmgStop_Click(object sender, EventArgs e)
        {
            QueueClass.EmergencyStop.Enqueue(true);
            GlobalClass.MainCtl_allChStop = true;
        }

        List<AlarmPack> alarmlist = new List<AlarmPack>();

        private void btnReset_Click(object sender, EventArgs e)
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

        private void tbCode_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnInsertCellID_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if(boxsel < 0)
            {
                frmMessage fm = new frmMessage("Please Check the Chamber State. (Not Connected)");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;

                return;
            }
            
            if (!GlobalClass.Chamber[boxsel].isCellIdSet) // 셀 아이디 적용 전
            {
                CellIDEditControl cellIdControl = new CellIDEditControl(); // 초기값으로 실행
                if (cellIdControl.ShowDialog() == DialogResult.OK)
                {
                    CellIds = cellIdControl.CellIds;
                    //GlobalClass.IsCellIdSet = true;
                    //GlobalClass.JastTechCellIds = cellIdControl.CellIds;
                    GlobalClass.Chamber[boxsel].cell_id = cellIdControl.CellIds;
                    GlobalClass.Chamber[boxsel].isCellIdSet = true;
                    // Empty인 셀 여기서 처리
                }
            }
            else // 셀 아이디 적용 후
            {
                CellIDEditControl cellIdControl = new CellIDEditControl(CellIds); // 적용되었던 배열 넘김
                if (cellIdControl.ShowDialog() == DialogResult.OK)
                {
                    CellIds = cellIdControl.CellIds;
                    //GlobalClass.IsCellIdSet = true;
                    //GlobalClass.JastTechCellIds = cellIdControl.CellIds;
                    GlobalClass.Chamber[boxsel].cell_id = cellIdControl.CellIds;
                    GlobalClass.Chamber[boxsel].isCellIdSet = true;
                    // Empty인 셀 여기서 처리
                }
            }
        }

        private void btnTrayUp_Click(object sender, EventArgs e)
        {
            if(Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on)
            {
                QueueClass.TrayUpDownQueue.Enqueue(MOTOR_STATE.UP);
            }
        }

        private void btnTrayDown_Click(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on)
            {
                QueueClass.TrayUpDownQueue.Enqueue(MOTOR_STATE.HOME);
            }
        }

        private void btnBuzzerStop_Click(object sender, EventArgs e)
        {
            if (cbRecipe.SelectedItem == null)
            {
                frmMessage fm = new frmMessage("레시피를 선택해 주세요.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            else
            {
                string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                GlobalClass.Chamber[0].Box.recipe.Load(rcp_path);
                frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[0].Box.recipe);
                frc.StartPosition = FormStartPosition.CenterScreen;
                frc.ShowDialog();
                frc.Dispose();
                frc = null;
            }
        }

        private void btnSideGuideBWD_Click(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on)
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 0);
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 1);
            }
        }

        private void btnSideGuideFWD_Click(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on)
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_BWD, 0);
                Motion.SetDO(OUTPUT.OUT_TRAY_SIDE_GUIDE1_2_FWD, 1);
            }
        }

        private void btnGuideDown_Click(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on &&
                !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on &&
                Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) // Push BWD 상태에서만 Guide 상승 가능
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_DOWN, 1);
                Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_UP, 0);
            }
            else
            {
                MessageBox.Show("Tray Push must be < BWD > state.");
            }
        }

        private void btnGuideUp_Click(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_BWD].on &&
                !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_PUSH_FWD].on &&
                Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) // Push BWD 상태에서만 Guide 상승 가능
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_DOWN, 0);
                Motion.SetDO(OUTPUT.OUT_TRAY_GUIDE_UP, 1);
            }
            else
            {
                MessageBox.Show("Tray Push must be < BWD > state.");
            }
        }

        private void btnPushBWD_Click(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_DOWN].on &&
                Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) // 상승 상태에서만 조작 가능, 하강 상태에서 Push 조작 불가
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_BWD, 1);
                Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_FWD, 0);
            }
            else
            {
                MessageBox.Show("Tray Guide must be < UP > state.");
            }
        }

        private void btnPushFWD_Click(object sender, EventArgs e)
        {
            if (Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_UP].on &&
                !Motion.stsIn2[(int)INPUT2.INOUT1_TRAY_GUIDE_DOWN].on &&
                Motion.stsIn2[(int)INPUT2.INOUT1_TEACH_MODE_SW].on) // 상승 상태에서만 조작 가능, 하강 상태에서 Push 조작 불가
            {
                Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_BWD, 0);
                Motion.SetDO(OUTPUT.OUT_TRAY_PUSH_FWD, 1);
            }
            else
            {
                MessageBox.Show("Tray Guide must be < UP > state.");
            }
        }

        private void tbCycleCode_TextChanged(object sender, EventArgs e)
        {
            GlobalClass.JasTechCycleCode = tbCycleCode.Text;
        }

        private void tbEquipCode_TextChanged(object sender, EventArgs e)
        {
            GlobalClass.JasTechEquipCode = tbEquipCode.Text;
        }

        private void tbTrayID_TextChanged(object sender, EventArgs e)
        {
            GlobalClass.JasTechTrayID = tbTrayID.Text;
        }

        private void MainControl_Load(object sender, EventArgs e)
        {
            GlobalClass.JasTechCycleCode = tbCycleCode.Text;
            GlobalClass.JasTechEquipCode = tbEquipCode.Text;
            GlobalClass.JasTechTrayID = tbTrayID.Text;
        }
    }
}
