using Monitor.form;
using Monitor.userclass;
using PacketLib.Utility;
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

namespace Monitor.control
{
    public partial class FacilityManagementControl : UserControl
    {
        BoxInfo[] box = new BoxInfo[GlobalClass.MAX_BOX_CNT];
        frmMain frm;
        private int row = 0;
        private int col = 0;
        private int boxsel = 0;
        public FacilityManagementControl(frmMain frm)
        {
            InitializeComponent();
            this.frm = frm;
            GlobalFunctionClass.DoubleBuffered(dgvRecipeSetting, true);
            tabControl1.DrawItem += TabControl1_DrawItem;
            tabControl2.DrawItem += TabControl2_DrawItem;
            tabControl3.DrawItem += TabControl3_DrawItem;
            for (int i = 0; i < box.Length; i++)
            {
                box[i].name = "0-0";
                box[i].status1 = 0;
                box[i].connectstate = "Disconnected";
                box[i].info = "-";
                box[i].bay = 0;
                box[i].floor = 0;
                box[i].battemp = 0;
            }
        }

        private void FacilityManagementControl_Load(object sender, EventArgs e)
        {
            dgvRecipeSetting.SuspendLayout();
            cbSafetyTestItem.SuspendLayout();
            cbChannel.SuspendLayout();

            dgvRecipeSetting.Rows.Clear();
            dgvRecipeSetting.Rows.Add(GlobalClass.SafetyTestItem.Length); // network link down 삭제
            for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            {
                dgvRecipeSetting.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgvRecipeSetting.Rows[i].Cells[1].Value = false;
                if (i == 32) dgvRecipeSetting.Rows[i].Cells[2].Value = "22℃,30%,10sec";
                else dgvRecipeSetting.Rows[i].Cells[2].Value = GlobalClass.SafetyTestDefaultValue[i] + GlobalClass.SafetyTestDefaultUnit[i];
                dgvRecipeSetting.Rows[i].Cells[3].Value = GlobalClass.SafetyTestDefaultValue[i];
                dgvRecipeSetting.Rows[i].Cells[4].Value = GlobalClass.SafetyTestItem[i].Split('.')[1];
            }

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

            dgvRecipeSetting.ResumeLayout();
            cbSafetyTestItem.ResumeLayout();
            cbChannel.ResumeLayout();
            BoxChangeCount(1);

            timerRealData.Enabled = true;

            boxViewControl1.menuchage += new subcontrol.BoxViewControl.MenuChange(MenuChage);

            cbSafetyCol.SelectedIndex = col;
            cbSafetyRow.SelectedIndex = row;
            btnSafetyBoxSet_Click(null, null);

            cbFatItem.SelectedIndex = 0;
            cbMesTestItem.SelectedIndex = 0;
            cbFmsTestItem.SelectedIndex = 0;

            groupBox3.Visible = SettingInfoClass.SafetyLocalTest;
        }

        private void MenuChage(bool index, int col, int row, bool boxviewcontrolCall)
        {
            frmCalibrationInfo fci = new frmCalibrationInfo(frm, col, row);
            fci.StartPosition = FormStartPosition.CenterScreen;
            fci.Show();
        }

        private void TabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            Brush BackBrush = new SolidBrush(GlobalClass.COLOR_SUBBANNER); //Set background color
            Brush ForeBrush = new SolidBrush(Color.White);//Set foreground color

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;

            Rectangle r = e.Bounds;
            r = new Rectangle(r.X, r.Y + 3, r.Width, r.Height - 3);
            //Dispose objects
            if (e.Index == this.tabControl1.SelectedIndex)
            {
                e.Graphics.FillRectangle(ForeBrush, e.Bounds);
                e.Graphics.DrawString(this.tabControl1.TabPages[e.Index].Text, e.Font, BackBrush, r, sf);
                BackBrush.Dispose();
            }
            else
            {
                e.Graphics.FillRectangle(BackBrush, e.Bounds);
                e.Graphics.DrawString(this.tabControl1.TabPages[e.Index].Text, e.Font, ForeBrush, r, sf);
                ForeBrush.Dispose();
            }
            sf.Dispose();

            SolidBrush fillbrush = new SolidBrush(Color.White);

            Rectangle lasttabrect = tabControl1.GetTabRect(tabControl1.TabPages.Count - 1);
            Rectangle background = new Rectangle();
            background.Location = new Point(lasttabrect.Right, 0);

            //pad the rectangle to cover the 1 pixel line between the top of the tabpage and the start of the tabs
            background.Size = new Size(tabControl1.Right - background.Left, lasttabrect.Height + 1);
            e.Graphics.FillRectangle(fillbrush, background);

        }

        private void TabControl2_DrawItem(object sender, DrawItemEventArgs e)
        {
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;

            Rectangle r = e.Bounds;
            r = new Rectangle(r.X, r.Y + 3, r.Width, r.Height - 3);
            //Dispose objects - tab button
            if (e.Index == this.tabControl2.SelectedIndex)
            {
                Brush BackBrush = new SolidBrush(System.Drawing.ColorTranslator.FromHtml("#3eabbf")); //Set background color - Pelorous Color
                Brush ForeBrush = new SolidBrush(Color.White);//Set foreground color

                e.Graphics.FillRectangle(ForeBrush, e.Bounds);
                e.Graphics.DrawString(this.tabControl2.TabPages[e.Index].Text, e.Font, BackBrush, r, sf);
                ForeBrush.Dispose();
                BackBrush.Dispose();
            }
            else
            {
                Brush BackBrush = new SolidBrush(GlobalClass.COLOR_SUBBANNER); //Set background color
                Brush ForeBrush = new SolidBrush(Color.White);//Set foreground color

                e.Graphics.FillRectangle(ForeBrush, e.Bounds);
                e.Graphics.DrawString(this.tabControl2.TabPages[e.Index].Text, e.Font, BackBrush, r, sf);
                ForeBrush.Dispose();
                BackBrush.Dispose();
            }
            sf.Dispose();

            // background
            SolidBrush fillbrush = new SolidBrush(Color.White);

            Rectangle lasttabrect = tabControl2.GetTabRect(tabControl2.TabPages.Count - 1);
            Rectangle background = new Rectangle();
            background.Location = new Point(lasttabrect.Right, 0);

            //pad the rectangle to cover the 1 pixel line between the top of the tabpage and the start of the tabs
            background.Size = new Size(tabControl2.Right - background.Left, lasttabrect.Height + 1);
            e.Graphics.FillRectangle(fillbrush, background);

        }

        private void TabControl3_DrawItem(object sender, DrawItemEventArgs e)
        {
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;

            Rectangle r = e.Bounds;
            r = new Rectangle(r.X, r.Y + 3, r.Width, r.Height - 3);
            //Dispose objects - tab button
            if (e.Index == this.tabControl3.SelectedIndex)
            {
                Brush BackBrush = new SolidBrush(System.Drawing.ColorTranslator.FromHtml("#3eabbf")); //Set background color - Pelorous Color
                Brush ForeBrush = new SolidBrush(Color.White);//Set foreground color

                e.Graphics.FillRectangle(ForeBrush, e.Bounds);
                e.Graphics.DrawString(this.tabControl3.TabPages[e.Index].Text, e.Font, BackBrush, r, sf);
                ForeBrush.Dispose();
                BackBrush.Dispose();
            }
            else
            {
                Brush BackBrush = new SolidBrush(GlobalClass.COLOR_SUBBANNER); //Set background color
                Brush ForeBrush = new SolidBrush(Color.White);//Set foreground color

                e.Graphics.FillRectangle(ForeBrush, e.Bounds);
                e.Graphics.DrawString(this.tabControl3.TabPages[e.Index].Text, e.Font, BackBrush, r, sf);
                ForeBrush.Dispose();
                BackBrush.Dispose();
            }
            sf.Dispose();

            // background
            SolidBrush fillbrush = new SolidBrush(Color.White);

            Rectangle lasttabrect = tabControl3.GetTabRect(tabControl3.TabPages.Count - 1);
            Rectangle background = new Rectangle();
            background.Location = new Point(lasttabrect.Right, 0);

            //pad the rectangle to cover the 1 pixel line between the top of the tabpage and the start of the tabs
            background.Size = new Size(tabControl3.Right - background.Left, lasttabrect.Height + 1);
            e.Graphics.FillRectangle(fillbrush, background);

        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            boxViewControl1.SuspendLayout();

            for (int i = 0; i < SettingInfoClass.IPCCount; i++)
            {
                MasterCurInfoData curinfo = frm.SBC_Data_View_Master(i);
                CurMasterRealTimeData[] realinfo = frm.SBC_Data_View(i);

                // 23.10.23 connect 판단기준 추가(wcc)
                if (curinfo != null && frm.SBC_Connect_Check(i))
                {
                    box[i].name = curinfo.MasterName;
                    // 23.11.19 PC에서 state 관리 추가
                    //box[i].status1 = curinfo.CurrentState;
                    box[i].status1 = frm.MQTT_Current_State_Get(i);
                    // connect check 필요
                    box[i].connectstate = curinfo.ConnectState;
                    // index 필요 -> index 말고 CurMasterRealTimeData를 받아야함
                    box[i].realinfo = realinfo;
                    // 23.08.07 info 추가(사용자 선택 - 온도, TrayID)
                    double avg = 0;
                    for (int j = 0; j < realinfo.Length; j++)
                    {
                        avg += realinfo[j].BatTemp;
                    }

                    box[i].battemp = (avg / realinfo.Length);
                    if (sel_content == (int)CALIBRATION_VIEW.DATE) box[i].info = "DATE";
                    else if (sel_content == (int)CALIBRATION_VIEW.TIME) box[i].info = "TIME";
                    else box[i].info = "VERSION";

                    if (frm.WebCommClient_Sel(i) != null)
                    {
                        int.TryParse(frm.WebCommClient_Sel(i).BayId, out box[i].bay);
                        int.TryParse(frm.WebCommClient_Sel(i).FloorId, out box[i].floor);
                    }
                }
                else
                {
                    box[i].name = "0-0";
                    box[i].status1 = 0;
                    box[i].connectstate = "Disconnected";
                    box[i].info = "-";
                    box[i].bay = 0;
                    box[i].floor = 0;
                    box[i].battemp = 0;
                }
            }

            boxViewControl1.Box = box;

            boxViewControl1.ResumeLayout();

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
                lbFatShutterTime.Text = String.Format("{0:00}:{1:00}:{2:00}", swShutter.Elapsed.Hours, swShutter.Elapsed.Minutes, swShutter.Elapsed.Seconds);

            lbFatDamperCount.Text = stateDamperCnt.ToString();
            if (swDamper.IsRunning)
                lbFatDamperTime.Text = String.Format("{0:00}:{1:00}:{2:00}", swDamper.Elapsed.Hours, swDamper.Elapsed.Minutes, swDamper.Elapsed.Seconds);

            ltbCleanFatCount.Text = stateCleanTrayCnt.ToString();
            if (swCleanTray.IsRunning)
            {
                lbFatCleanTrayTime.Text = String.Format("{0:00}:{1:00}:{2:00}", swCleanTray.Elapsed.Hours, swCleanTray.Elapsed.Minutes, swCleanTray.Elapsed.Seconds);
                object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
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

            #endregion

            timerRealData.Enabled = true;
        }

        public void BoxChangeCount(int ipcsel)
        {
            string name = string.Empty;
            cbBox.SuspendLayout();
            cbBox.Items.Clear();
            //cbBox.Items.Add(SettingInfoClass.BoxCount);
            for (int i = 0; i < SettingInfoClass.IPCCount; i++)
            {
                //name = ((i / SettingInfoClass.IPCBoxCount) + 1).ToString() + "-" + ((i % SettingInfoClass.IPCBoxCount) + 1).ToString();
                name = ipcsel.ToString() + "-" + (i + 1).ToString();
                cbBox.Items.Add(name);
            }
            if (cbBox.Items.Count > 0) cbBox.SelectedIndex = 0;
            cbBox.ResumeLayout();
        }

        private void btnDefaultValueSet_Click(object sender, EventArgs e)
        {
            dgvRecipeSetting.SuspendLayout();
            for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            {
                dgvRecipeSetting.Rows[i].Cells[3].Value = GlobalClass.SafetyTestDefaultValue[i];
            }
            dgvRecipeSetting.ResumeLayout();
        }

        private void btnSafetyRecipeSet_Click(object sender, EventArgs e)
        {
            if (boxsel >= 0)
            {
                List<bool> safety_enable = new List<bool>();
                safety_enable.Clear();
                // 23.02.20 set apply
                List<string> safety_value = new List<string>();
                safety_value.Clear();

                for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
                {
                    safety_enable.Add((bool)dgvRecipeSetting.Rows[i].Cells[1].Value);
                    if (i == 30)
                    {
                        // 23.11.29 safety 31번 항목 x10000 해서 내리기
                        if (dgvRecipeSetting.Rows[i].Cells[3].Value != null)
                            safety_value.Add((Convert.ToDouble(dgvRecipeSetting.Rows[i].Cells[3].Value) * 10000).ToString());
                        else safety_value.Add("0");
                    }
                    else if (i == 32)
                    {
                        if (dgvRecipeSetting.Rows[i].Cells[3].Value != null)
                        {
                            string[] srcParse = dgvRecipeSetting.Rows[i].Cells[3].Value.ToString().Split(',');
                            if (srcParse.Length > 2)
                            {
                                double temp = 0; 
                                double.TryParse(srcParse[0], out temp);
                                double range = 0;
                                double.TryParse(srcParse[1], out range);

                                string val = ((int)(temp * 10)).ToString() + "," + ((int)(range * 10)).ToString() + "," + srcParse[2];
                                safety_value.Add(val);
                            }
                            else
                            {
                                safety_value.Add("220,300,10");
                            }
                        }
                        else
                        {
                            safety_value.Add("220,300,10");
                        }
                    }
                    else
                    {
                        if (dgvRecipeSetting.Rows[i].Cells[3].Value != null)
                            safety_value.Add((Convert.ToDouble(dgvRecipeSetting.Rows[i].Cells[3].Value) * 10).ToString());
                        else safety_value.Add("0");
                    }
                }

                if (frm.WebCommClient_Sel(boxsel).SafetyRecipeWrite(safety_enable, safety_value))
                {
                    GlobalFunctionClass.PopupSuccess("Safety Set Success");
                }
                else
                {
                    GlobalFunctionClass.PopupWarning("Safety Set Fail");
                }
                safety_enable.Clear();
                safety_enable = null;
                safety_value.Clear();
                safety_enable = null;
            }
        }

        private void dgvRecipeSetting_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex == -1)
            {
                e.PaintBackground(e.ClipBounds, false);

                Point pt = e.CellBounds.Location;  // where you want the bitmap in the cell

                int nChkBoxWidth = 15;
                int nChkBoxHeight = 15;
                int offsetx = (e.CellBounds.Width - nChkBoxWidth) / 2;
                int offsety = (e.CellBounds.Height - nChkBoxHeight) / 2;

                pt.X += offsetx;
                pt.Y += offsety;

                CheckBox safety_cb = new CheckBox();
                safety_cb.Size = new Size(nChkBoxWidth, nChkBoxHeight);
                safety_cb.Location = pt;
                safety_cb.CheckedChanged += new EventHandler(dgvRecipeSettingCheckBox_CheckedChanged);

                ((DataGridView)sender).Controls.Add(safety_cb);

                e.Handled = true;
            }
        }

        private void dgvRecipeSettingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in dgvRecipeSetting.Rows)
            {
                r.Cells[1].Value = ((CheckBox)sender).Checked;
            }
        }

        private void dgvRecipeSetting_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvRecipeSetting.CurrentCell.ColumnIndex == 3)
            {
                DataGridViewTextBoxEditingControl tb = (DataGridViewTextBoxEditingControl)e.Control;
                tb.KeyPress -= new KeyPressEventHandler(tb_KeyPress);
                tb.KeyPress += new KeyPressEventHandler(tb_KeyPress);
            }
        }

        private void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnSafetyRun_Click(object sender, EventArgs e)
        {
            if (boxsel >= 0)
            {
                if (frm.WebCommClient_Sel(boxsel).SafetyRun((cbSafetyTestItem.SelectedIndex + 1).ToString(), cbBox.SelectedItem.ToString(), (cbChannel.SelectedIndex + 1).ToString()))
                {
                    GlobalFunctionClass.PopupSuccess("Safety Run Success");
                }
                else
                {
                    GlobalFunctionClass.PopupWarning("Safety Run Fail");
                }
            }
        }

        private int sel_content = 0;
        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage selTab = tabControl2.SelectedTab;
            if (selTab == tpDate) sel_content = (int)CALIBRATION_VIEW.DATE;
            else if (selTab == tpTime) sel_content = (int)CALIBRATION_VIEW.TIME;
            else sel_content = (int)CALIBRATION_VIEW.VERSION; // tpVersion      
        }

        private void btnSafetyBoxSet_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            int temp_row = 0;
            int temp_col = 0;
            bool exist = false;
            //row = cbSafetyRow.SelectedIndex;
            //col = cbSafetyCol.SelectedIndex;
            temp_row = cbSafetyRow.SelectedIndex;
            temp_col = cbSafetyCol.SelectedIndex;

            int box_index = ((temp_row + 1) + (5 * ((temp_col + 1) - 1)));
            //boxsel = box_index - 1;

            for (int i = 0; i < SettingInfoClass.IPCCount; i++)
            {
                int box_index_t = ((int.Parse(frm.WebCommClient_Sel(i).FloorId)) + (5 * (int.Parse(frm.WebCommClient_Sel(i).BayId) - 1)));
                if (box_index_t == box_index)
                {
                    boxsel = i;
                    exist = true;
                }
            }
            if (!exist && (b != null))
            {
                MessageBox.Show("The chamber does not exist.");
                return;
            }

            row = cbSafetyRow.SelectedIndex;
            col = cbSafetyCol.SelectedIndex;
            lbSafetyBoxName.Text = box_index.ToString("D3") + ":" + (col + 1).ToString() + "-" + (row + 1).ToString();
        }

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
        private void btnFatControl_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnFatRun):
                    {
                        if (cbFatItem.SelectedIndex == (int)FatigueItem.Shutter)
                        {
                            if (stateShutter == (int)FatigueSate.Run) MessageBox.Show("The shutter is already on test run");
                            else 
                            {
                                if (rbFatCount.Checked)
                                {
                                    if (!int.TryParse(tbFatCount.Text, out stateShutterTarget))
                                    {
                                        MessageBox.Show("Failed to enter the Count!");
                                        break;
                                    }
                                    timerShutterstop = false;
                                    stateShutterType = (int)FatigueType.Count;
                                    stateShutterCnt = 0;
                                    
                                    lbFatShutterType.Text = $"Count ({stateShutterTarget})";
                                    stateShutter = (int)FatigueSate.Run;
                                    timerFatigueShutter.Enabled = true;
                                    swShutter.Restart();
                                }
                                else // time
                                {
                                    if (!int.TryParse(tbFatTime.Text, out stateShutterTarget))
                                    {
                                        MessageBox.Show("Failed to enter the Time!");
                                        break;
                                    }
                                    timerShutterstop = false;
                                    stateShutterType = (int)FatigueType.Time;
                                    stateShutterCnt = 0;

                                    lbFatShutterType.Text = $"Time ({stateShutterTarget})";
                                    stateShutter = (int)FatigueSate.Run;
                                    timerFatigueShutter.Enabled = true;
                                    swShutter.Restart();
                                }
                            }
                        }
                        else // Damper
                        {
                            if (stateDamper == (int)FatigueSate.Run) MessageBox.Show("The damper is already on test run");
                            else
                            {
                                if (rbFatCount.Checked)
                                {
                                    if (!int.TryParse(tbFatCount.Text, out stateDamperTarget))
                                    {
                                        MessageBox.Show("Failed to enter the Count!");
                                        break;
                                    }
                                    timerDamperstop = false;
                                    stateDamperType = (int)FatigueType.Count;
                                    stateDamperCnt = 0;

                                    lbFatDamperType.Text = $"Count ({stateDamperTarget})";
                                    stateDamper = (int)FatigueSate.Run;
                                    timerFatigueDamper.Enabled = true;
                                    swDamper.Restart();
                                }
                                else // time
                                {
                                    if (!int.TryParse(tbFatTime.Text, out stateDamperTarget))
                                    {
                                        MessageBox.Show("Failed to enter the Time!");
                                        break;
                                    }
                                    timerDamperstop = false;
                                    stateDamperType = (int)FatigueType.Time;
                                    stateDamperCnt = 0;

                                    lbFatDamperType.Text = $"Time ({stateDamperTarget})";
                                    stateDamper = (int)FatigueSate.Run;
                                    timerFatigueDamper.Enabled = true;
                                    swDamper.Restart();
                                }
                            }
                        }
                    }
                    break;
                case nameof(btnFatStop):
                    {
                        if (cbFatItem.SelectedIndex == (int)FatigueItem.Shutter)
                        {
                            timerShutterstop = true;
                            timerFatigueShutter.Stop();
                            stateShutter = (int)FatigueSate.Stop;
                            swShutter.Stop();
                        }
                        else // Damper
                        {
                            timerDamperstop = true;
                            timerFatigueDamper.Stop();
                            stateDamper = (int)FatigueSate.Stop;
                            swDamper.Stop();
                        }
                    }
                    break;
            }
        }

        private void rbFatCount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFatCount.Checked)
            {
                tbFatCount.Enabled = true;
                tbFatTime.Enabled = false;
            }
            else
            {
                tbFatCount.Enabled = false;
                tbFatTime.Enabled = true;
            }
        }

        private void timerFatigueShutter_Tick(object sender, EventArgs e)
        {
            timerFatigueShutter.Enabled = false;
            if (timerShutterstop) return;
            bool endcheck = false;
            // shutter 동작 완료 후 count 늘려야함

            // 조건 만족? - timer 종료 - complete
            //stateShutterTarget
            if (stateShutterType == (int)FatigueType.Count)
            {
                if (stateShutterCnt >= stateShutterTarget)
                {
                    endcheck = true;
                    stateShutter = (int)FatigueSate.Complete;
                    swShutter.Stop();
                }
            }
            else // time
            {
                if (swShutter.Elapsed.TotalHours >= stateShutterTarget)
                {
                    endcheck = true;
                    stateShutter = (int)FatigueSate.Complete;
                    swShutter.Stop();
                }
            }

            if (!endcheck)
            {
                // 불만족? - shutter 동작 후 count 늘리기
                {
                    bool ret = false;
                    string msg = string.Empty;
                    Stopwatch sw = new Stopwatch();
                    // shutter 동작 부분 - open(열림) -> close_닫힘)
                    // 애매한 부분 - 셔터가 끝까지 닫혔는지 어떻게 알지?
                    // IO Card08 - Tray Loading Shutter Close (Up), Tray Loading Shutter Open(Down) -설명 :근접 센서(스태커 도어 열림/닫힘) 으로 되어있는데 일단 이거로 체크
                    // Write 후 저 IO가 true로 바뀌는지 체크 후 Count++, timeout이면 로그남기고 Held
                    ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_ShutterOpen_PB, set, ref msg);
                    //Thread.Sleep(GlobalClass.PLC_DELAY);
                    GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                    ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_ShutterOpen_PB, reset, ref msg);
                    sw.Restart();
                    if (ret)
                    {
                        while (true)
                        {
                            object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                            ushort io_card = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.Dummy_Card_08]);
                            if ((readdata != null) && (readdata.Length > 0))
                            {
                                if ((io_card & 0x20) > 0)
                                {
                                    readdata = null;
                                    break;
                                }
                                if (sw.ElapsedMilliseconds >= timeout)
                                {
                                    readdata = null;
                                    endcheck = true;
                                    stateShutter = (int)FatigueSate.Held;
                                    swShutter.Stop();
                                    LogClass.LogAdd("Shutter Fatigue Test1 Fail(PLC Read Timeout)");
                                    break;
                                }
                            }
                            else
                            {
                                endcheck = true;
                                stateShutter = (int)FatigueSate.Held;
                                swShutter.Stop();
                                LogClass.LogAdd("Shutter Fatigue Test1 Fail(PLC Read Fail)");
                                break;
                            }
                            readdata = null;
                            Application.DoEvents();
                        }
                    }
                    else
                    {
                        endcheck = true;
                        stateShutter = (int)FatigueSate.Held;
                        swShutter.Stop();
                        LogClass.LogAdd("Shutter Fatigue Test1 Fail(PLC Write Fail)");
                    }
                    sw.Stop();
                    ret = false;
                    ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_ShutterClose_PB, set, ref msg);
                    //Thread.Sleep(GlobalClass.PLC_DELAY);
                    GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                    ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_ShutterClose_PB, reset, ref msg);
                    sw.Restart();
                    if (ret)
                    {
                        while (true)
                        {
                            object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                            ushort io_card = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.Dummy_Card_08]);
                            if ((readdata != null) && (readdata.Length > 0))
                            {
                                if ((io_card & 0x10) > 0)
                                {
                                    readdata = null;
                                    stateShutterCnt++;
                                    break;
                                }
                                if (sw.ElapsedMilliseconds >= timeout)
                                {
                                    readdata = null;
                                    endcheck = true;
                                    stateShutter = (int)FatigueSate.Held;
                                    swShutter.Stop();
                                    LogClass.LogAdd("Shutter Fatigue Test2 Fail(PLC Read Timeout)");
                                    break;
                                }
                            }
                            else
                            {
                                endcheck = true;
                                stateShutter = (int)FatigueSate.Held;
                                swShutter.Stop();
                                LogClass.LogAdd("Shutter Fatigue Test2 Fail(PLC Read Timeout)");
                                break;
                            } 
                            Application.DoEvents();
                        }
                    }
                    else
                    {
                        endcheck = true;
                        stateShutter = (int)FatigueSate.Held;
                        swShutter.Stop();
                        LogClass.LogAdd("Shutter Fatigue Test2 Fail(PLC Write Fail)");
                    }
                    sw.Stop();
                    sw = null;
                }
                if (!endcheck) timerFatigueShutter.Enabled = true;
            }
        }

        private void btnCylinder_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            bool ret = false;
            string msg = string.Empty;
            int delay = 3000;
            int.TryParse(tbCylinderDelay.Text, out delay);

            switch (b.Name)
            {
                case nameof(btnCylinderAuto):
                    {
                        // side f b - center f b - side f - center f (23-side,14-center)
                        // center fwd
                        ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14FWD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14FWD_PB, reset, ref msg);
                        GlobalFunctionClass.Delay(delay);
                        // center bwd
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14WD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14WD_PB, reset, ref msg);
                        GlobalFunctionClass.Delay(delay);
                        // side fwd
                        ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23FWD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23FWD_PB, reset, ref msg);
                        GlobalFunctionClass.Delay(delay);
                        // side bwd
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23WD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23WD_PB, reset, ref msg);
                        GlobalFunctionClass.Delay(delay);
                        // center fwd
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14FWD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14FWD_PB, reset, ref msg);
                        GlobalFunctionClass.Delay(delay);
                        // side fwd
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23FWD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23FWD_PB, reset, ref msg);
                    }
                    break;
                case nameof(btnCylinderStop):
                    {
                        // side bwd
                        ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14WD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign14WD_PB, reset, ref msg);
                        GlobalFunctionClass.Delay(delay);
                        // center bwd
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23WD_PB, set, ref msg);
                        Thread.Sleep(GlobalClass.PLC_DELAY);
                        ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_CylinderTrayAlign23WD_PB, reset, ref msg);
                        Thread.Sleep(delay);
                    }
                    break;
            }
        }

        

        private void timerFatigueDamper_Tick(object sender, EventArgs e)
        {
            timerFatigueDamper.Enabled = false;
            if (timerDamperstop) return;
            bool endcheck = false;

            // 조건 만족? - timer 종료 - complete
            if (stateDamperType == (int)FatigueType.Count)
            {
                if (stateDamperCnt >= stateDamperTarget)
                {
                    endcheck = true;
                    stateDamper = (int)FatigueSate.Complete;
                    swDamper.Stop();
                }
            }
            else // time
            {
                if (swDamper.Elapsed.TotalHours >= stateDamperTarget)
                {
                    endcheck = true;
                    stateDamper = (int)FatigueSate.Complete;
                    swDamper.Stop();
                }
            }

            if (!endcheck)
            {
                // 불만족? - Damper 동작 후 count 늘리기
                {
                    bool ret = false;
                    string msg = string.Empty;
                    Stopwatch sw = new Stopwatch();
                    // Damper 동작 부분 - open(열림) -> close_닫힘)
                    ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_AirDamperOpen_PB, set, ref msg); // Close가 열린거임(??)
                    //Thread.Sleep(GlobalClass.PLC_DELAY);
                    GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                    ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_AirDamperOpen_PB, reset, ref msg);
                    sw.Restart();
                    if (ret)
                    {
                        while (true)
                        {
                            object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                            ushort io_card = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.Dummy_Card_08]);
                            if ((readdata != null) && (readdata.Length > 0))
                            {
                                if ((io_card & 0x04) < 1)
                                {
                                    readdata = null;
                                    break;
                                }
                                if (sw.ElapsedMilliseconds >= timeout)
                                {
                                    readdata = null;
                                    endcheck = true;
                                    stateDamper = (int)FatigueSate.Held;
                                    swDamper.Stop();
                                    LogClass.LogAdd("Damper Fatigue Test1 Fail(PLC Read Timeout)");
                                    break;
                                }
                            }
                            else
                            {
                                endcheck = true;
                                stateDamper = (int)FatigueSate.Held;
                                swDamper.Stop();
                                LogClass.LogAdd("Damper Fatigue Test1 Fail(PLC Read Fail)");
                                break;
                            }
                            Application.DoEvents();
                        }
                    }
                    else
                    {
                        endcheck = true;
                        stateDamper = (int)FatigueSate.Held;
                        swDamper.Stop();
                        LogClass.LogAdd("Damper Fatigue Test1 Fail(PLC Write Fail)");
                    }
                    sw.Stop();
                    //Thread.Sleep(3000); // 실제 열리는데 1.94초걸림
                    GlobalFunctionClass.Delay(2500);
                    ret = false;
                    ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_AirDamperClose_PB, set, ref msg); // Open이 닫힌거임(??)
                    //Thread.Sleep(GlobalClass.PLC_DELAY);
                    GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                    ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_AirDamperClose_PB, reset, ref msg);
                    sw.Restart();
                    if (ret)
                    {
                        while (true)
                        {
                            object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                            ushort io_card = Convert.ToUInt16(readdata[(int)GlobalClass.PLC_Read_Index.Dummy_Card_08]);
                            if ((readdata != null) && (readdata.Length > 0))
                            {
                                if ((io_card & 0x04) > 0)
                                {
                                    readdata = null;
                                    stateDamperCnt++;
                                    break;
                                }
                                if (sw.ElapsedMilliseconds >= timeout)
                                {
                                    readdata = null;
                                    endcheck = true;
                                    stateDamper = (int)FatigueSate.Held;
                                    swDamper.Stop();
                                    LogClass.LogAdd("Damper Fatigue Test2 Fail(PLC Read Timeout)");
                                    break;
                                }
                            }
                            else
                            {
                                endcheck = true;
                                stateDamper = (int)FatigueSate.Held;
                                swDamper.Stop();
                                LogClass.LogAdd("Damper Fatigue Test2 Fail(PLC Read Fail)");
                                break;
                            }
                            
                            Application.DoEvents();
                        }
                    }
                    else
                    {
                        endcheck = true;
                        stateDamper = (int)FatigueSate.Held;
                        swDamper.Stop();
                        LogClass.LogAdd("Damper Fatigue Test2 Fail(PLC Write Fail)");
                    }
                    sw.Stop();
                    sw = null;
                }
                if (!endcheck) timerFatigueDamper.Enabled = true;
            }
        }

        private bool Drive_Init(float posmax, float posmin, short manspd)
        {
            bool ret = false;
            string msg = string.Empty;
            //alarm reset
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_SWManMode, set, ref msg);
            GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_SWManMode, reset, ref msg);
            frm.MQTT_Current_Mode_Set(boxsel, (int)GlobalClass.CURRENT_MODE.MANUAL);
            //manual mode
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_SWReset, set, ref msg);
            GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_SWReset, reset, ref msg);
            //drive pos max set
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)GlobalClass.PLC_Write_Index.DW_DrivePosMax, posmax, ref msg);
            //drive pos min set
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)GlobalClass.PLC_Write_Index.DW_DrivePosMin, posmin, ref msg);
            //drive man speed
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeWord, (ushort)GlobalClass.PLC_Write_Index.W_DriveManSpdPer, manspd, ref msg);
            //drive on
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveUse, set, ref msg);
            //drive use
            ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveUse, set, ref msg);
            return ret;
        }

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

        
        private void btnCleaningTrayControl_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnCleanRun):
                    {
                        //if (MessageBox.Show("선택하신 정보가 저장됩니다", "YesOrNo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        //{
                        //    MessageBox.Show("예 클릭");
                        //}
                        //else
                        //{
                        //    MessageBox.Show("아니요 클릭");
                        //}

                        if (!int.TryParse(tbCleanCount.Text, out stateCleanTrayTarget))
                        {
                            MessageBox.Show("Failed to enter the Count!");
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
                        Drive_Init(targetCleanUpPosition, targetCleanDwPosition, speed);

                        lbFatCleanTrayType.Text = $"Count ({stateCleanTrayTarget})";
                        stateCleanTray = (int)FatigueSate.Run;
                        timerFatigueCleanTray.Enabled = true;
                        swCleanTray.Restart();
                    }
                    break;
                case nameof(btnCleanStop):
                    {
                        timerCleanTraystop = true;
                        timerFatigueCleanTray.Stop();
                        swCleanTray.Stop();
                        stateCleanTray = (int)FatigueSate.Stop;
                    }
                    break;
            }
        }

        private void btnMesTest_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnMesTest):
                    {
                        if (frm.MES_Connect_Check())
                        {
                            int sel = cbMesTestItem.SelectedIndex;
                            if (sel > -1)
                            {
                                if (sel == (int)MES_REQUEST_INDEX.HOLDER_AUTHORIZATION)
                                {
                                    MESInfoClass.Holder_UUID = Guid.NewGuid().ToString();
                                    MESInfoClass.Holder_Attemp = 0;
                                }
                                else if (sel == (int)MES_REQUEST_INDEX.RECIPE_INFORMATION)
                                {
                                    MESInfoClass.Recipe_UUID = Guid.NewGuid().ToString();
                                    MESInfoClass.Recipe_Attemp = 0;
                                }
                                else if (sel == (int)MES_REQUEST_INDEX.TRACEABILITY)
                                {
                                    MESInfoClass.Traceability_UUID = Guid.NewGuid().ToString();
                                    MESInfoClass.Traceability_Attemp = 0;
                                }
                                else if (sel == (int)MES_REQUEST_INDEX.HOLDER_AND_RECIPE)
                                {
                                    MESInfoClass.Holder_UUID = Guid.NewGuid().ToString();
                                    MESInfoClass.Holder_Attemp = 0;
                                }
                                frm.MES_Request(boxsel, sel, null);
                            }
                        }
                        else MessageBox.Show("MES disconnected");
                    }
                    break;
                case nameof(btnFmsTest):
                    {
                        if (frm.FMS_Connect_Check())
                        {
                            int sel = cbFmsTestItem.SelectedIndex;
                            if (sel > -1)
                            {
                                frm.FMS_Request(boxsel, sel);
                            }
                        }
                        else MessageBox.Show("MES disconnected");
                    }
                    break;
            }
        }

        private void btnMESManualRun_Click(object sender, EventArgs e)
        {
            MESInfoClass.runCellCnt = 0;
            Array.Clear(MESInfoClass.useCh, 0, GlobalClass.MAX_CHANNEL);
            MESInfoClass.recipeOkRes = false;

            MESInfoClass.manualRun = true;
            MESInfoClass.Holder_UUID = Guid.NewGuid().ToString();
            MESInfoClass.Holder_Attemp = 0;
            frm.MES_Request(boxsel, (int)MES_REQUEST_INDEX.HOLDER_AND_RECIPE, null);
        }

        private void timerFatigueCleanTray_Tick(object sender, EventArgs e)
        {
            timerFatigueCleanTray.Enabled = false;
            if (timerCleanTraystop) return;
            bool endcheck = false;

            if (stateCleanTrayCnt >= stateCleanTrayTarget)
            {
                // 23.12.07 Cleaning Tray End Sequence 추가 10mm 다운, 30초 대기, 전체 다운
                if (cbCleaningTrayFlow.Checked)
                {
                    string msg = string.Empty;                    
                    float posmin = targetCleanUpPosition - 10;
                    //drive pos min set
                    frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)GlobalClass.PLC_Write_Index.DW_DrivePosMin, posmin, ref msg);
                    // down
                    frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveDw_PB, set, ref msg);
                    GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                    frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveDw_PB, reset, ref msg);
                    Stopwatch sw = new Stopwatch();
                    sw.Restart();
                    bool pass = false;
                    while (true)
                    {
                        object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                        double height = Convert.ToDouble(readdata[(int)GlobalClass.PLC_Read_Index.DW_DriveActPos]);
                        if ((readdata != null) && (readdata.Length > 0))
                        {
                            if (height <= (posmin + 2))
                            {
                                pass = true;
                                readdata = null;
                                break;
                            }
                            if (sw.ElapsedMilliseconds >= timeoutClean)
                            {
                                stateCleanTray = (int)FatigueSate.Held;
                                swCleanTray.Stop();
                                LogClass.LogAdd("Cleaning Tray Fatigue Test3 Fail(PLC Read Timeout)");
                                break;
                            }
                        }
                        else
                        {
                            endcheck = true;
                            stateCleanTray = (int)FatigueSate.Held;
                            swCleanTray.Stop();
                            LogClass.LogAdd("Cleaning Tray Fatigue Test3 Fail(PLC Read Fail)");
                            break;
                        }
                        Application.DoEvents();
                        Thread.Sleep(1);
                    }
                    if (pass)
                    {
                        posmin = 0;
                        //drive pos min set
                        frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeDword, (ushort)GlobalClass.PLC_Write_Index.DW_DrivePosMin, posmin, ref msg);
                        GlobalFunctionClass.Delay(cleanUpHoldingTime);
                        // down
                        frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveDw_PB, set, ref msg);
                        GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                        frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveDw_PB, reset, ref msg);
                    }
                    
                }
                endcheck = true;
                stateCleanTray = (int)FatigueSate.Complete;
                swCleanTray.Stop();
            }

            if (!endcheck)
            {
                bool ret = false;
                string msg = string.Empty;
                Stopwatch sw = new Stopwatch();
                ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveUp_PB, set, ref msg);
                GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveUp_PB, reset, ref msg);
                sw.Restart();
                if (ret)
                {
                    while (true)
                    {
                        object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                        float height = float.Parse(readdata[(int)GlobalClass.PLC_Read_Index.DW_DriveActPos].ToString());
                        if ((readdata != null) && (readdata.Length > 0))
                        {
                            if ((height) >= (targetCleanUpPosition - 2))
                            {
                                readdata = null;
                                break;
                            }
                            if (sw.ElapsedMilliseconds >= timeoutClean)
                            {
                                readdata = null;
                                endcheck = true;
                                stateCleanTray = (int)FatigueSate.Held;
                                swCleanTray.Stop();
                                LogClass.LogAdd("Cleaning Tray Fatigue Test1 Fail(PLC Read Timeout)");
                                break;
                            }
                        }
                        else
                        {
                            endcheck = true;
                            stateCleanTray = (int)FatigueSate.Held;
                            swCleanTray.Stop();
                            LogClass.LogAdd("Cleaning Tray Fatigue Test1 Fail(PLC Read Fail)");
                            break;
                        }
                        Application.DoEvents();
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    endcheck = true;
                    stateCleanTray = (int)FatigueSate.Held;
                    swCleanTray.Stop();
                    LogClass.LogAdd("Cleaning Tray Fatigue Test1 Fail(PLC Write Fail)");
                }
                sw.Stop();
                GlobalFunctionClass.Delay(cleanUpHoldingTime);
                ret = false;
                ret = frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveDw_PB, set, ref msg);
                GlobalFunctionClass.Delay(GlobalClass.PLC_DELAY);
                ret |= frm.PLC_Data_Write(boxsel, (int)MODBUS_FUNCTION_INDEX.writeCoil, (ushort)GlobalClass.PLC_Write_Index.C_DriveDw_PB, reset, ref msg);
                sw.Restart();
                if (ret)
                {
                    while (true)
                    {
                        object[] readdata = frm.PLC_Read_Data_View(boxsel, row);
                        double height = Convert.ToDouble(readdata[(int)GlobalClass.PLC_Read_Index.DW_DriveActPos]);
                        if ((readdata != null) && (readdata.Length > 0))
                        {
                            if (height <= (targetCleanDwPosition + 2))
                            {
                                readdata = null;
                                break;
                            }
                            if (sw.ElapsedMilliseconds >= timeoutClean)
                            {
                                readdata = null;
                                endcheck = true;
                                stateCleanTray = (int)FatigueSate.Held;
                                swCleanTray.Stop();
                                LogClass.LogAdd("Cleaning Tray Fatigue Test2 Fail(PLC Read Timeout)");
                                break;
                            }
                        }
                        else
                        {
                            endcheck = true;
                            stateCleanTray = (int)FatigueSate.Held;
                            swCleanTray.Stop();
                            LogClass.LogAdd("Cleaning Tray Fatigue Test2 Fail(PLC Read Fail)");
                            break;
                        }
                        Application.DoEvents();
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    endcheck = true;
                    stateCleanTray = (int)FatigueSate.Held;
                    swCleanTray.Stop();
                    LogClass.LogAdd("Cleaning Tray Fatigue Test2 Fail(PLC Write Fail)");
                }
                sw.Stop();
                sw = null;
                GlobalFunctionClass.Delay(cleanDwHoldingTime);
            }
            if (!endcheck)
            {
                stateCleanTrayCnt++;
                timerFatigueCleanTray.Enabled = true;
            }

        }
    }
}