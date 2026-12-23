using BCCustomControls.BCControls;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using Monitor.UserControls.ManageEquipment;
using Monitor.UserControls.StageStatus.SubControl;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Monitor.UserControls
{
    public partial class FacilityManagementControl : UserControl
    {
        CalibrationInfoControl _caliinfo;
        WireCheckControl _wirecheck;

        frmMain frm;
        BatInfo[] bat = new BatInfo[GlobalClass.MAX_CHANNEL];
        FanInfo[] fan = new FanInfo[GlobalClass.MAX_FAN];
        private int minch = 0;
        private int maxch = 0;
        private bool page_change = false;
        private int current_button = 0;
        private bool toggle = false;

        private int row = 0;
        private int col = 0;
        FAN_GROUP_DATA[] fan_grp_data = new FAN_GROUP_DATA[GlobalClass.MAX_FAN_GROUP];
        private string[] tempoffset = new string[GlobalClass.MAX_TEMP_CNT];
        BoxViewControl BoxStatusControl1;
        subcontrol.BoxSelectControl boxSelectControl2;
        ManageEquipment.FanTemperature.AmbientFanTempControl ambientFanTempControl1;
        ManageEquipment.FanTemperature.FanTempControl fanTempControl1;

        private bool _refreshScreen = false;
        public bool RefreshScreen
        {
            get { return _refreshScreen; }
            set { _refreshScreen = value; }
        }

        public void AccountEnable(int sel, bool enable)
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                {
                    switch (sel)
                    {
                        case (int)ACCOUNT_GRADE_OBJECT.CALIBRATION: // calibration
                            if(BoxStatusControl1!=null)
                            BoxStatusControl1.Visible = true;
                            break;
                        case (int)ACCOUNT_GRADE_OBJECT.FAN_CONTROL: // fan & temp
                            //tableLayoutPanel14.Enabled = enable;
                            break;
                    }
                });
            }
            catch (Exception ex)
            {
                Trace.WriteLine("FacilityManagementControl AccountEnable Exception : " + ex.Message);
            }
        }

        public FacilityManagementControl(frmMain frm)
        {
            InitializeComponent();
            this.frm = frm;
            this.DoubleBuffered = true;
            GlobalFunctionClass.DoubleBuffered(tbCalibration, true);
            GlobalFunctionClass.DoubleBuffered(tbFanControl, true);
            GlobalFunctionClass.DoubleBuffered(dgvFanEdit, true);
            GlobalFunctionClass.DoubleBuffered(dgvFanControl, true);
            GlobalFunctionClass.DoubleBuffered(dgvAFanControl, true);
            GlobalFunctionClass.DoubleBuffered(dgvTempOffsetSet, true);
            GlobalFunctionClass.DoubleBuffered(dgvWCControl, true);

            BoxStatusControl1 = new BoxViewControl(null);
            BoxStatusControl1.Font = this.Font;
            BoxStatusControl1.Dock = DockStyle.Fill;
            BoxStatusControl1.cal_menuchage += new BoxViewControl.CalMenuChange(MenuChage);
            BoxStatusControl1.Visible = true;
            tbCalibration.Controls.Add(BoxStatusControl1);

            _caliinfo = new CalibrationInfoControl(frm);
            _caliinfo.SuspendLayout();
            _caliinfo.Visible = false;
            _caliinfo.Dock = DockStyle.Fill;
            tbCalibration.Controls.Add(_caliinfo);

            _wirecheck = new WireCheckControl();
            _wirecheck.SuspendLayout();
            _wirecheck.Dock = DockStyle.Fill;
            tableLayoutPanel3.Controls.Add(_wirecheck, 0, 0);
            _wirecheck.ResumeLayout();

            boxSelectControl2 = new subcontrol.BoxSelectControl();
            boxSelectControl2.SuspendLayout();
            boxSelectControl2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            boxSelectControl2.TabIndex = 46;
            boxSelectControl2.Size = new Size(226, 94);
            tableLayoutPanel15.Controls.Add(boxSelectControl2, 0, 0);
            boxSelectControl2.ResumeLayout();

            fanTempControl1 = new ManageEquipment.FanTemperature.FanTempControl();
            fanTempControl1.SuspendLayout();
            fanTempControl1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            fanTempControl1.TabIndex = 6;
            fanTempControl1.Dock = DockStyle.Fill;
            tableLayoutPanel36.Controls.Add(fanTempControl1, 0, 0);
            fanTempControl1.ResumeLayout();

            ambientFanTempControl1 = new ManageEquipment.FanTemperature.AmbientFanTempControl();
            ambientFanTempControl1.SuspendLayout();
            ambientFanTempControl1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            ambientFanTempControl1.TabIndex = 5;
            ambientFanTempControl1.Dock = DockStyle.Fill;
            tableLayoutPanel36.Controls.Add(ambientFanTempControl1, 1, 0);
            ambientFanTempControl1.ResumeLayout();
        }

        private void FacilityManagementControl_Load(object sender, EventArgs e)
        {
            bcTabControl1.SuspendLayout();
            tbCalibration.SuspendLayout();
            
            for (int i = 0; i < bat.Length; i++)
            {
                bat[i].temp = "none";
                if (i < GlobalClass.MAX_SYSTEM_BATTEMP) bat[i].system_temp = "none";
            }
            for (int i = 0; i < fan.Length; i++) fan[i].step = "none";

            dgvFanEdit.SuspendLayout();
            dgvFanEdit.Rows.Add(GlobalClass.MAX_FAN);

            int buf = 0;
            // 24.09.09 Ambient Fan 제어 순서 변경 Bat18, Ambient6 - yth            
            for (int i = 0; i < GlobalClass.MAX_BATTERY_FAN; i++)
            {
                dgvFanEdit.Rows[buf].Cells[0].Value = "Battery Fan#" + (i+1).ToString("D2");
                dgvFanEdit.Rows[buf].Cells[1].Value = "0";
                buf++;
            }

            for (int i = 0; i < GlobalClass.MAX_AMBIENT_FAN; i++)
            {
                // 24.09.19 ambient fan index 변경 1,2,3,4,5,6 -> 1,2,3,5,6,7 - yth
                if (i < 3) dgvFanEdit.Rows[buf].Cells[0].Value = "Ambient Fan#" + (i + 1).ToString();
                else dgvFanEdit.Rows[buf].Cells[0].Value = "Ambient Fan#" + (i + 2).ToString();
                dgvFanEdit.Rows[buf].Cells[1].Value = "0";
                buf++;
            }

            /*
            for (int i = 0; i < GlobalClass.FAN_GROUP_CNT; i++)
            {
                for (int j = 0; j < GlobalClass.FAN_GROUP_INSERT_CNT; j++)
                {
                    if (i == 0)
                    {
                        dgvFanEdit.Rows[buf].Cells[0].Value = string.Format("{0}-{1}", i + 1, ++sub_buf);
                        dgvFanEdit.Rows[buf].Cells[1].Value = "0";
                        buf++;
                    }
                    if(i == 4 )
                    if (j % 2 == 0)
                    {
                        dgvFanEdit.Rows[buf].Cells[0].Value = string.Format("{0}-{1}", i + 1, ++sub_buf);
                        dgvFanEdit.Rows[buf].Cells[1].Value = "0";
                        buf++;
                    }
                    else
                    {
                        dgvFanEdit.Rows[buf].Cells[0].Value = string.Format("{0}-{1}", i + 1, j + 1);
                        dgvFanEdit.Rows[buf].Cells[1].Value = "0";
                        buf++;
                        sub_buf = 0;
                    }
                }
            }
            */
            dgvFanEdit.ResumeLayout();
            dgvTempOffsetSet.SuspendLayout();
            Array.Clear(tempoffset, 0, tempoffset.Length);
            for (int i = 0; i < GlobalClass.MAX_TEMP_CNT; i++) tempoffset[i] = "0.0";
            for (int i = 0; i < GlobalClass.MAX_TEMP_CNT; i++)
            {
                if (i < GlobalClass.MAX_CHANNEL)
                    dgvTempOffsetSet.Rows.Add("Bat Ch" + (i + 1).ToString("D2"), "0");
                else
                    dgvTempOffsetSet.Rows.Add("Ambeint Ch" + (i + 1 - 72).ToString("D2"), "0");
            }
            dgvTempOffsetSet.ResumeLayout();
            btbFanGroupEnable.Checked = false;
            btbFanAutoEnable.Checked = false;
            bcTabControl1.ResumeLayout();
            _caliinfo.ResumeLayout();
            tbCalibration.ResumeLayout();
            timerRealData.Enabled = true;

            
            dgvFanControl.Rows.Add(GlobalClass.MAX_FAN_CONTROL_LIST);
            dgvAFanControl.Rows.Add(GlobalClass.MAX_FAN_CONTROL_LIST);
            dgvWCControl.Rows.Add(GlobalClass.MAX_WATERCOOLING_CONTROL_LIST);

            FanControl_Clear();
            FAN_Setting_Read();
            boxSelectControl2.ControlClick += BoxSelectControl2_ControlClick;
        }

        private void BoxSelectControl2_ControlClick(object sender, EventArgs e)
        {

        }

        public void MenuChage(bool index, int col, int row, bool boxviewcontrolCall, int page, int subpage, bool dataview, DateTime viewdate, string viewfilename)
        {
            //frmCalibrationInfo fci = new frmCalibrationInfo(frm, col, row);
            //fci.StartPosition = FormStartPosition.CenterScreen;
            //fci.Show();
            if (current_button == 0)
            {
                page_change = index;
                if (!page_change) toggle = page_change;
            }
            //bcTabControl1.SelectedIndex = 0;
            bcTabControl1_SelectedIndexChanged(null, null);
            if (index)
            {
                _caliinfo.BoxSel_Function(col, row, boxviewcontrolCall, subpage);
            }
        }

        private int old_tabIndex = 0;
        private void bcTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = bcTabControl1.SelectedIndex;
            bcTabControl1.SuspendLayout();
            switch (index)
            {
                case 0: // cali
                    if (page_change)
                    {
                        page_change = false;
                        BoxStatusControl1.Visible = false;
                        _caliinfo.RefreshScreen = true;
                        _caliinfo.Visible = true;
                        toggle = true;
                    }
                    else
                    {
                        if (toggle)
                        {
                            BoxStatusControl1.Visible = false;
                            _caliinfo.RefreshScreen = true;
                            _caliinfo.Visible = true;
                        }
                        else
                        {
                            _caliinfo.RefreshScreen = false;
                            _caliinfo.Visible = false;
                            BoxStatusControl1.Visible = true;
                        }
                    }
                    current_button = 0;
                    break;
                case 1: // fan & temp
                    current_button = 1;
                    break;
            }
            bcTabControl1.ResumeLayout();
            old_tabIndex = index;
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            //if (_refreshScreen)
            {
#if true
                #region Temperature
                fanTempControl1.SuspendLayout();
                ambientFanTempControl1.SuspendLayout();

                string[] batTemp = new string[GlobalClass.MAX_CHANNEL];
                string[] ambientTemp = new string[GlobalClass.MAX_AMBIENT_TEMP];
                string[] batFan = new string[GlobalClass.MAX_BATTERY_FAN];
                string[] ambientFan = new string[GlobalClass.MAX_AMBIENT_FAN + 2];

                Array.Clear(batTemp, 0, batTemp.Length);
                Array.Clear(ambientTemp, 0, ambientTemp.Length);
                Array.Clear(batFan, 0, batFan.Length);
                Array.Clear(ambientFan, 0, ambientFan.Length);

                int index = GlobalClass.GetChamberIndex();
                if (index >= 0)
                {
                    var chamber = GlobalClass.Chamber[index];
                    bool enable = chamber.enable;
                    BoxInfoClass bic = chamber.Box;
                    if (enable)
                    {

                        double min = 0;
                        double max = 0;
                        double avg = 0;
                        double avg_cnt = 0;
                        for (int i = 0; i < bic.mnt.batttemperature.Length; i++)
                        {
                            if (i < bic.mnt.batttemperature.Length)
                            {
                                double temp = bic.mnt.batttemperature[i];
                                if (SettingInfoClass.Celsius_Fahrenheit != (int)TempType.Celsius) temp = bic.mnt.batttemperature[i] * 1.8 + 32;
                                else temp = bic.mnt.batttemperature[i];
                                if(temp>200)
                                {

                                    batTemp[i] = "not connected";
                                }
                                else
                                {
                                    avg_cnt++;
                                    batTemp[i] = temp.ToString("F1");
                                    if (i == 0)
                                    {
                                        //batTempControl1.Time = GlobalFunctionClass.time_t2DateTime(bic.mnt.cur.time).ToString("yyyy-MM-ddTHH:mm:ss") + "." + bic.mnt.cur.millitm;
                                        max = min = temp;
                                        minch = i + 1;
                                        maxch = i + 1;
                                    }
                                    if (min > temp)
                                    {
                                        min = temp;
                                        minch = i + 1;
                                    }
                                    if (max < temp)
                                    {
                                        max = temp;
                                        maxch = i + 1;
                                    }

                                    avg += temp;
                                }
                            }
                        }
                        fanTempControl1.Temp_Min = min.ToString("F1") + "℃ (" + minch.ToString() + ")";
                        fanTempControl1.Temp_Max = max.ToString("F1") + "℃ (" + maxch.ToString() + ")";
                        if (avg > 0)
                        {
                            fanTempControl1.Temp_Avg = (avg / avg_cnt).ToString("F1")+ "℃";
                        }
                        else
                        {
                            fanTempControl1.Temp_Avg = "0℃";
                        }

                        min = 0;
                        max = 0;
                        avg = 0;
                        avg_cnt = 0;
                        for (int i = 0; i < bic.mnt.system_temperature.Length; i++)
                        {
                            double temp = bic.mnt.system_temperature[i];
                            if (SettingInfoClass.Celsius_Fahrenheit != (int)TempType.Celsius) temp = bic.mnt.system_temperature[i] * 1.8 + 32;
                            else temp = bic.mnt.system_temperature[i];
                            if (temp > 200)
                            {
                                ambientTemp[i] = "not connected";
                            }
                            else
                            {
                                avg_cnt++;
                                ambientTemp[i] = temp.ToString("F1");
                                if (i == 0)
                                {
                                    max = min = temp;
                                    minch = i + 1;
                                    maxch = i + 1;
                                }
                                if (min > temp)
                                {
                                    min = temp;
                                    minch = i + 1;
                                }
                                if (max < temp)
                                {
                                    max = temp;
                                    maxch = i + 1;
                                }

                                avg += temp;
                            }
                        }
                        ambientFanTempControl1.Temp_Min = min.ToString("F1") + "℃ (" + minch.ToString() + ")";
                        ambientFanTempControl1.Temp_Max = max.ToString("F1") + "℃ (" + maxch.ToString() + ")";
                        if (avg > 0)
                        {
                            ambientFanTempControl1.Temp_Avg = (avg / avg_cnt).ToString("F1")+ "℃";
                        }
                        else
                        {
                            ambientFanTempControl1.Temp_Avg = "0℃";
                        }


                        int ambient_fan_cnt = 0;
                        int bat_fan_cnt = 0;
                        for (int i = 0; i < GlobalClass.MAX_FAN; i++)
                        {
                            if (i < bic.mnt.fan_fault.Length)
                            {
                                int step = bic.mnt.fan_step[i];
                                int fault = bic.mnt.fan_fault[i];
                                if(i < GlobalClass.MAX_BATTERY_FAN)
                                {
                                    if (fault >= 101)
                                        batFan[bat_fan_cnt] = "Fault";
                                    else
                                        batFan[bat_fan_cnt] = step.ToString("D");
                                    bat_fan_cnt++;
                                }
                                else
                                {
                                    if (fault >= 101) ambientFan[ambient_fan_cnt] = "Fault";
                                    else ambientFan[ambient_fan_cnt] = step.ToString("D");
                                    ambient_fan_cnt++;
                                }
                            }
                        }
                    }
                    else
                    {
                        fanTempControl1.Temp_Min = "none";
                        fanTempControl1.Temp_Max = "none";
                        fanTempControl1.Temp_Avg = "none";
                        //batTempControl1.Time = string.Empty;
                        for (int i = 0; i < bat.Length; i++)
                        {
                            batTemp[i] = "none";
                            if (i < GlobalClass.MAX_SYSTEM_BATTEMP) ambientTemp[i] = "none";
                        }

                        for (int i = 0; i < batFan.Length; i++)
                        {
                            batFan[i] = "none";
                        }

                        //batTempControl1.Bat = bat;
                        //batTempControl1.Fan = fan;
                    }
                    fanTempControl1.TempValue = batTemp;
                    fanTempControl1.FanValue = batFan;
                    ambientFanTempControl1.TempValue = ambientTemp;
                    ambientFanTempControl1.FanValue = ambientFan;
                    ambientFanTempControl1.AmbientPLCFanValue = chamber.Plc.PLC_Input.pre.ChamberAmbientFanState; // 24.09.19 PLC 제어 ambient fan status 추가 - yth
                }
                #endregion
#endif
                fanTempControl1.ResumeLayout();
                ambientFanTempControl1.ResumeLayout();
            }
            timerRealData.Enabled = true;
        }


        private void FAN_Setting_Read()
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            FAN_CONTROL fancontrol = new FAN_CONTROL();
            fancontrol.ControlList = new string[GlobalClass.MAX_FAN_CONTROL_LIST];
            fancontrol.AControlList = new string[GlobalClass.MAX_FAN_CONTROL_LIST];
            fancontrol.BatteryGroupData1 = new FAN_GROUP_DATA();
            fancontrol.BatteryGroupData2 = new FAN_GROUP_DATA();
            fancontrol.BatteryGroupData3 = new FAN_GROUP_DATA();
            fancontrol.AmbientGroupData1 = new FAN_GROUP_DATA();
            fancontrol.AmbientGroupData2 = new FAN_GROUP_DATA();

            WATERCOOLING_CONTROL wccontrol = new WATERCOOLING_CONTROL();
            wccontrol.ControlList = new string[GlobalClass.MAX_WATERCOOLING_CONTROL_LIST];

            if (chamber.sbc_client != null)
            {
                string result = chamber.sbc_client.Fan_Read(ref fancontrol);
                if (result.CompareTo("SUCCESS") == 0)
                {
                    chamber.Box.fan_info = fancontrol;

                    btbFanGroupEnable.Checked = fancontrol.GroupEnable == 1 ? true : false;
                    btbFanAutoEnable.Checked = fancontrol.BatteryAutoEnable == 1 ? true : false;
                    btbAmbientFanAutoEnable.Checked = fancontrol.AmbientAutoEnable == 1 ? true : false;
                    fan_grp_data[0].SensorNumLow = (fancontrol.BatteryGroupData1.SensorNumLow == 0 ? 1 : fancontrol.BatteryGroupData1.SensorNumLow);
                    fan_grp_data[0].SensorNumHigh = (fancontrol.BatteryGroupData1.SensorNumHigh == 0 ? 24: fancontrol.BatteryGroupData1.SensorNumHigh);
                    fan_grp_data[0].Condition = (fancontrol.BatteryGroupData1.Condition > 2 ? 0 : fancontrol.BatteryGroupData1.Condition);
                    fan_grp_data[1].SensorNumLow = (fancontrol.BatteryGroupData2.SensorNumLow == 0 ? 25: fancontrol.BatteryGroupData2.SensorNumLow);
                    fan_grp_data[1].SensorNumHigh = (fancontrol.BatteryGroupData2.SensorNumHigh == 0 ? 48: fancontrol.BatteryGroupData2.SensorNumHigh);
                    fan_grp_data[1].Condition = (fancontrol.BatteryGroupData2.Condition > 2 ? 0 : fancontrol.BatteryGroupData2.Condition);
                    fan_grp_data[2].SensorNumLow = (fancontrol.BatteryGroupData3.SensorNumLow == 0 ? 49: fancontrol.BatteryGroupData3.SensorNumLow);
                    fan_grp_data[2].SensorNumHigh = (fancontrol.BatteryGroupData3.SensorNumHigh == 0 ? 72: fancontrol.BatteryGroupData3.SensorNumHigh);
                    fan_grp_data[2].Condition = (fancontrol.BatteryGroupData3.Condition > 2 ? 0 : fancontrol.BatteryGroupData3.Condition);
                    fan_grp_data[3].SensorNumLow = (fancontrol.AmbientGroupData1.SensorNumLow == 0 ? 1: fancontrol.AmbientGroupData1.SensorNumLow);
                    fan_grp_data[3].SensorNumHigh = (fancontrol.AmbientGroupData1.SensorNumHigh == 0 ? 3: fancontrol.AmbientGroupData1.SensorNumHigh);
                    fan_grp_data[3].Condition = (fancontrol.AmbientGroupData1.Condition > 2 ? 0 : fancontrol.AmbientGroupData1.Condition);
                    fan_grp_data[4].SensorNumLow = (fancontrol.AmbientGroupData2.SensorNumLow == 0 ? 4: fancontrol.AmbientGroupData2.SensorNumLow);
                    fan_grp_data[4].SensorNumHigh = (fancontrol.AmbientGroupData2.SensorNumHigh == 0 ? 6 : fancontrol.AmbientGroupData2.SensorNumHigh);
                    fan_grp_data[4].Condition = (fancontrol.AmbientGroupData2.Condition > 2 ? 0 : fancontrol.AmbientGroupData2.Condition);
                    cbFanCtrlGrp.SelectedIndex = 0;

                    cbFanControlList.SelectedIndex = fancontrol.ControlListCnt > 0 ? (fancontrol.ControlListCnt - 1) : 0;
                    cbAFanControlList.SelectedIndex = fancontrol.AControlListCnt > 0 ? (fancontrol.AControlListCnt - 1) : 0;
                    cbWCAControlList.SelectedIndex = wccontrol.ControlListCnt > 0 ? (wccontrol.ControlListCnt - 1) : 0;

                    for (int i = 0; i < GlobalClass.MAX_FAN_CONTROL_LIST; i++)
                    {
                        if (fancontrol.ControlListCnt == 9)
                        {
                            float.TryParse(fancontrol.ControlList[i].Split(',')[0], out float value);
                            dgvFanControl.Rows[i].Cells[1].Value = (value / 10).ToString("F1");
                        }
                        else dgvFanControl.Rows[i].Cells[1].Value = fancontrol.ControlList[i].Split(',')[0];


                        if (fancontrol.AControlListCnt == 9)
                        {
                            if (fancontrol.AControlList[i] != null)
                            {
                                float.TryParse(fancontrol.AControlList[i].Split(',')[0], out float Avalue);
                                dgvAFanControl.Rows[i].Cells[1].Value = (Avalue / 10).ToString("F1");
                            }
                        }
                        else
                        {
                            if (fancontrol.AControlList[i] != null) dgvAFanControl.Rows[i].Cells[1].Value = fancontrol.AControlList[i].Split(',')[0];
                        }
                        
                        if (fancontrol.ControlList[i].Split(',').Length > 1)
                        {
                            float.TryParse(fancontrol.ControlList[i].Split(',')[1], out float value);
                            dgvFanControl.Rows[i].Cells[2].Value = (value / 10).ToString("F1");
                        }

                        if (fancontrol.AControlList[i] != null)
                        {
                            if (fancontrol.AControlList[i].Split(',').Length > 1)
                            {
                                float.TryParse(fancontrol.AControlList[i].Split(',')[1], out float Avalue);
                                dgvAFanControl.Rows[i].Cells[2].Value = (Avalue / 10).ToString("F1");
                            }
                        }
                    }

                    for (int i = 0; i < GlobalClass.MAX_WATERCOOLING_CONTROL_LIST; i++)
                    {
                        if (wccontrol.ControlList[i] != null)
                        {
                            dgvWCControl.Rows[i].Cells[0].Value = wccontrol.ControlList[i].Split(',')[0];

                            if (wccontrol.ControlList[i].Split(',').Length > 1)
                            {
                                float.TryParse(wccontrol.ControlList[i].Split(',')[1], out float value);
                                dgvWCControl.Rows[i].Cells[1].Value = (value / 10).ToString("F1");
                            }
                        }

                        
                    }
                    Trace.Write("Fan Set Read SUCCESS");
                }
                else Trace.Write($"Fan Set Read Fail({result})");
                
                string read_index = string.Empty;
                chamber.sbc_client.Fan_IndexRead(ref read_index);
                if (read_index == "1")
                {
                    btnFanStatusOn.BackColor = Color.LimeGreen;
                    btnFanStatusOff.BackColor = Color.FromArgb(78, 78, 78);
                    btnFanStatusDefault.BackColor = Color.FromArgb(78, 78, 78);
                }
                else if (read_index == "2")
                {
                    btnFanStatusOn.BackColor = Color.FromArgb(78, 78, 78);
                    btnFanStatusOff.BackColor = Color.FromArgb(78, 78, 78);
                    btnFanStatusDefault.BackColor = Color.LimeGreen;
                }
                else
                {
                    btnFanStatusOn.BackColor = Color.FromArgb(78, 78, 78);
                    btnFanStatusOff.BackColor = Color.LimeGreen;
                    btnFanStatusDefault.BackColor = Color.FromArgb(78, 78, 78);
                }
            }
            else
            {
                FanControl_Clear();
                Trace.Write($"Fan Set Read Fail");
            }
        }

        private void FanControl_Clear()
        {
            btbFanGroupEnable.Checked = false;
            btbFanAutoEnable.Checked = false;
            btbAmbientFanAutoEnable.Checked = false;
            cbFanCtrlGrp.SelectedIndex = 0;
            mtbFanTempSensorNum.Text = "01-24";
            cbFanTempCondition.SelectedIndex = 0;
            cbFanControlList.SelectedIndex = 7;
            cbAFanControlList.SelectedIndex = 7;
            cbWCAControlList.SelectedIndex = 7;

            fan_grp_data[0].SensorNumLow = 1;
            fan_grp_data[0].SensorNumHigh = 24;
            fan_grp_data[0].Condition = 0;
            fan_grp_data[1].SensorNumLow = 25;
            fan_grp_data[1].SensorNumHigh = 48;
            fan_grp_data[1].Condition = 0;
            fan_grp_data[2].SensorNumLow = 49;
            fan_grp_data[2].SensorNumHigh = 72;
            fan_grp_data[2].Condition = 0;
            fan_grp_data[3].SensorNumLow = 1;
            fan_grp_data[3].SensorNumHigh = 3;
            fan_grp_data[3].Condition = 0;
            fan_grp_data[4].SensorNumLow = 4;
            fan_grp_data[4].SensorNumHigh = 6;
            fan_grp_data[4].Condition = 0;

            dgvFanControl.SuspendLayout();
            dgvAFanControl.SuspendLayout();
            dgvWCControl.SuspendLayout();
            for (int i = 0; i < GlobalClass.MAX_FAN_CONTROL_LIST; i++)
            {
                dgvFanControl.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgvFanControl.Rows[i].Cells[1].Value = (100 - (i * 12)).ToString();
                dgvFanControl.Rows[i].Cells[2].Value = (36 - (i * 3)).ToString();

                dgvAFanControl.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgvAFanControl.Rows[i].Cells[1].Value = (100 - (i * 12)).ToString();
                dgvAFanControl.Rows[i].Cells[2].Value = (36 - (i * 3)).ToString();
            }
            for (int i = 0; i < GlobalClass.MAX_WATERCOOLING_CONTROL_LIST; i++)
            {
                dgvWCControl.Rows[i].Cells[0].Value = (100 - (i * 12)).ToString();
                dgvWCControl.Rows[i].Cells[1].Value = (36 - (i * 3)).ToString();
            }
            dgvFanControl.ResumeLayout();
            dgvAFanControl.ResumeLayout();
            dgvWCControl.ResumeLayout();
        }

        private void TextBox_DecimalKeyPress(object sender, KeyPressEventArgs e)
        {
            // 소수점 첫째 자리까지만 입력되도록 제한하는 코드
            TextBox textBox = (TextBox)sender;

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && textBox.Text.Contains(".") && e.KeyChar != 8) // 8: backspace
            {
                e.Handled = true;
            }

            //if (Regex.IsMatch(textBox.Text, @"\.\d") && !char.IsControl(e.KeyChar) && e.KeyChar != 8)
            //{
            //    e.Handled = true;
            //}
        }

      

        private void btnFanStatusOn_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            string result_str = chamber.sbc_client.Fan_IndexControl((int)FAN_CONTROL_INDEX.ON,0);

            if (result_str.CompareTo("SUCCESS") == 0)
            {
                GlobalFunctionClass.PopupSuccess("Fan on success");
                btnFanStatusOn.BackColor = Color.LimeGreen;
                btnFanStatusOff.BackColor = Color.FromArgb(78, 78, 78);
                btnFanStatusDefault.BackColor = Color.FromArgb(78, 78, 78);
            }
            else GlobalFunctionClass.PopupWarning("Fan on Fail(" + result_str + ")");
        }

        private void btnFanStatusOff_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            string result_str = chamber.sbc_client.Fan_IndexControl((int)FAN_CONTROL_INDEX.OFF, 0);

            if (result_str.CompareTo("SUCCESS") == 0)
            {
                GlobalFunctionClass.PopupSuccess("Fan off Success");
                btnFanStatusOn.BackColor = Color.FromArgb(78, 78, 78);
                    btnFanStatusOff.BackColor = Color.LimeGreen;
                    btnFanStatusDefault.BackColor = Color.FromArgb(78, 78, 78);
            }
            else GlobalFunctionClass.PopupWarning("Fan off Fail(" + result_str + ")");
        }

        private void btnFanStatusDefault_Click(object sender, EventArgs e)
        {

            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            string result_str = chamber.sbc_client.Fan_IndexControl((int)FAN_CONTROL_INDEX.DEFAULT, 80);

            if (result_str.CompareTo("SUCCESS") == 0)
            {
                GlobalFunctionClass.PopupSuccess("Fan on success");
                btnFanStatusOn.BackColor = Color.FromArgb(78, 78, 78);
                btnFanStatusOff.BackColor = Color.FromArgb(78, 78, 78);
                btnFanStatusDefault.BackColor = Color.LimeGreen;
            }
            else GlobalFunctionClass.PopupWarning("Fan on Fail(" + result_str + ")");
        }

        private void btnFanSet_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];

            var fancontrol = chamber.Box.fan_info;

            if (chamber.sbc_client != null)
            {
                if (fancontrol.BatteryAutoEnable > 0 && fancontrol.AmbientAutoEnable > 0)
                {
                    //MessageBox.Show("Manual control failed - Battery and Ambient Fan Auto mode is activated");
                    //return;
                    // 24.09.09 Manual 동작시 Auto 상태일 때 알람 처리 삭제, 자동 Manual 변경 - yth
                    fancontrol.BatteryAutoEnable = 0;
                    fancontrol.AmbientAutoEnable = 0;
                }

                if (fancontrol.ControlList[0] == null)
                {
                    chamber.sbc_client.Fan_Read(ref fancontrol);
                }
            }

            fancontrol.Manualvalue = new int[GlobalClass.MAX_FAN];
            for (int i = 0; i < GlobalClass.MAX_FAN; i++)
            {
                int.TryParse(dgvFanEdit.Rows[i].Cells[1].Value.ToString(), out int fanstep);
                fancontrol.Manualvalue[i] = fanstep;
            }

            string result_str = chamber.sbc_client.Fan_Control(fancontrol, true);

            if (result_str.CompareTo("SUCCESS") == 0)
            {
                chamber.Box.fan_info = fancontrol;
                GlobalFunctionClass.PopupSuccess("Fan Set Success");

                btbFanAutoEnable.Checked = false;
                btbAmbientFanAutoEnable.Checked = false;
            }
            else GlobalFunctionClass.PopupWarning("Fan Set Fail(" + result_str + ")");
        }

        private void btnRemoteOff_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            string result_str = chamber.sbc_client.Fan_Stop();

            if (result_str.CompareTo("SUCCESS") == 0) GlobalFunctionClass.PopupSuccess("Fan Stop Success");
            else GlobalFunctionClass.PopupWarning("Fan Stop Fail(" + result_str + ")");
        }

        private void btnReadSet_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            Button b = sender as Button;

            string result_str = chamber.sbc_client.TempOffsetRead(ref tempoffset);
            if (result_str.CompareTo("SUCCESS") == 0)
            {
                int temp_offset = 0;
                for (int i = 0; i < dgvTempOffsetSet.Rows.Count; i++)
                {
                    bool temp_flag = int.TryParse(tempoffset[i], out temp_offset);
                    if (temp_flag) dgvTempOffsetSet.Rows[i].Cells[1].Value = (temp_offset / 10.0).ToString("F1");
                }
            }
            else GlobalFunctionClass.PopupWarning("Temperature Offset Read Fail(" + result_str + ")");
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            Button b = sender as Button;

            double temp_offset = 0;
            int temp = 0;
            for (int i = 0; i < dgvTempOffsetSet.Rows.Count; i++)
            {
                bool temp_flag = double.TryParse(dgvTempOffsetSet.Rows[i].Cells[1].Value.ToString(), out temp_offset);
                temp = (int)(temp_offset * 10.0);
                if (temp_flag) tempoffset[i] = temp.ToString();
            }
            string result_str = chamber.sbc_client.TempOffsetWrite(tempoffset);
            if (result_str.CompareTo("SUCCESS") == 0) GlobalFunctionClass.PopupSuccess("Temperature Offset Set Success");
            else GlobalFunctionClass.PopupWarning("Temperature Offset Set Fail(" + result_str + ")");

        }

        private void btnFanApply_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            BCButton b = sender as BCButton;
            FAN_CONTROL fancontrol = new FAN_CONTROL();
            fancontrol.ControlList = new string[GlobalClass.MAX_FAN_CONTROL_LIST];
            fancontrol.AControlList = new string[GlobalClass.MAX_FAN_CONTROL_LIST];
            fancontrol.BatteryGroupData1 = new FAN_GROUP_DATA();
            fancontrol.BatteryGroupData2 = new FAN_GROUP_DATA();
            fancontrol.BatteryGroupData3 = new FAN_GROUP_DATA();
            fancontrol.AmbientGroupData1 = new FAN_GROUP_DATA();
            fancontrol.AmbientGroupData2 = new FAN_GROUP_DATA();

            fancontrol.GroupEnable = (btbFanGroupEnable.Checked ? 1 : 0);
            fancontrol.BatteryAutoEnable = (btbFanAutoEnable.Checked ? 1 : 0);
            fancontrol.AmbientAutoEnable = (btbAmbientFanAutoEnable.Checked ? 1 : 0);

            fancontrol.BatteryGroupData1 = fan_grp_data[0];
            fancontrol.BatteryGroupData2 = fan_grp_data[1];
            fancontrol.BatteryGroupData3 = fan_grp_data[2];
            fancontrol.AmbientGroupData1 = fan_grp_data[3];
            fancontrol.AmbientGroupData2 = fan_grp_data[4];
            fancontrol.ControlListCnt = cbFanControlList.SelectedIndex + 1;
            fancontrol.AControlListCnt = cbAFanControlList.SelectedIndex + 1;

            bool min_check = false;
            bool Amin_check = false;
            if (dgvFanControl.Columns["dgvFanColumn1"].HeaderText.CompareTo("Min") == 0) min_check = true;
            if (dgvAFanControl.Columns["dgvAFanColumn1"].HeaderText.CompareTo("Min") == 0) Amin_check = true;

            // 24.09.13 sorting 추가 - yth
            float[] resultArr = new float[GlobalClass.MAX_FAN_CONTROL_LIST];
            bool[] checkVal = new bool[GlobalClass.MAX_FAN_CONTROL_LIST];
            for (int i = 0; i < dgvAFanControl.Rows.Count; i++)
            {
                int result = 0;
                float result_f = 0;
                if (Amin_check)
                {
                    float.TryParse((dgvAFanControl.Rows[i].Cells[1].Value == null ? "0" : dgvAFanControl.Rows[i].Cells[1].Value.ToString()), out result_f);
                    float.TryParse((dgvAFanControl.Rows[i].Cells[2].Value == null ? "40" : dgvAFanControl.Rows[i].Cells[2].Value.ToString()), out float uppertemp);
                    fancontrol.AControlList[i] = (result_f * 10).ToString("F0") + "," + (uppertemp * 10).ToString("F0");
                }
                else
                {
                    // data save(buffer)
                    float.TryParse((dgvAFanControl.Rows[i].Cells[2].Value == null ? "40" : dgvAFanControl.Rows[i].Cells[2].Value.ToString()), out float uppertemp);
                    resultArr[i] = uppertemp;
                }
            }
            Array.Sort(resultArr);
            Array.Reverse(resultArr);
            if (!min_check)
            {
                int result = 0;
                for (int i = 0; i < resultArr.Length; i++)
                {
                    for (int j = 0; j < dgvAFanControl.Rows.Count; j++)
                    {
                        float.TryParse((dgvAFanControl.Rows[j].Cells[2].Value == null ? "40" : dgvAFanControl.Rows[j].Cells[2].Value.ToString()), out float uppertemp);
                        if (uppertemp == resultArr[i])
                        {
                            if (!checkVal[j])
                            {
                                if (dgvAFanControl.Rows[j].Cells[1].Value != null)
                                {
                                    double doubleValue = Convert.ToDouble(dgvAFanControl.Rows[j].Cells[1].Value.ToString());
                                    result = (int)doubleValue; // 소수 이하 버림
                                }
                                else result = 0;
                                fancontrol.AControlList[i] = result.ToString("F0") + "," + (uppertemp * 10).ToString("F0");
                                checkVal[j] = true;
                                break;
                            }
                            else continue;
                        }
                    }
                }
            }


            Array.Clear(resultArr, 0, resultArr.Length);
            Array.Clear(checkVal, 0, checkVal.Length);
            for (int i = 0; i < dgvFanControl.Rows.Count; i++)
            {
                //int result = 0;
                float result_f = 0;
                if (min_check)
                {
                    float.TryParse((dgvFanControl.Rows[i].Cells[1].Value == null ? "0" : dgvFanControl.Rows[i].Cells[1].Value.ToString()), out result_f);
                    float.TryParse((dgvFanControl.Rows[i].Cells[2].Value == null ? "40" : dgvFanControl.Rows[i].Cells[2].Value.ToString()), out float uppertemp);
                    fancontrol.ControlList[i] = (result_f * 10).ToString("F0") + "," + (uppertemp * 10).ToString("F0");
                }
                else
                {
                    // data save(buffer)
                    float.TryParse((dgvFanControl.Rows[i].Cells[2].Value == null ? "40" : dgvFanControl.Rows[i].Cells[2].Value.ToString()), out float uppertemp);
                    resultArr[i] = uppertemp;
                }
            }
            Array.Sort(resultArr);
            Array.Reverse(resultArr);
            if (!min_check)
            {
                int result = 0;
                for (int i = 0; i < resultArr.Length; i++)
                {
                    for (int j = 0; j < dgvFanControl.Rows.Count; j++)
                    {
                        float.TryParse((dgvFanControl.Rows[j].Cells[2].Value == null ? "40" : dgvFanControl.Rows[j].Cells[2].Value.ToString()), out float uppertemp);
                        if (uppertemp == resultArr[i])
                        {
                            if (!checkVal[j])
                            {
                                if (dgvFanControl.Rows[j].Cells[1].Value != null)
                                {
                                    double doubleValue = Convert.ToDouble(dgvFanControl.Rows[j].Cells[1].Value.ToString());
                                    result = (int)doubleValue; // 소수 이하 버림
                                }
                                else result = 0;
                                fancontrol.ControlList[i] = result.ToString("F0") + "," + (uppertemp * 10).ToString("F0");
                                checkVal[j] = true;
                                break;
                            }
                            else continue;
                        }
                    }
                }
            }
            resultArr = null;
            checkVal = null;

            fancontrol.Manualvalue = new int[GlobalClass.MAX_FAN];
            for (int i = 0; i < GlobalClass.MAX_FAN; i++)
            {
                fancontrol.Manualvalue[i] = 0;
            }

            switch (b.Name)
            {
                case nameof(btnFanApply):
                    {
                        if (chamber.sbc_connected && chamber.enable && (chamber.sbc_client != null))
                        {
                            string result = chamber.sbc_client.Fan_Control(fancontrol, false);
                            if (result.CompareTo("SUCCESS") == 0)
                            {
                                chamber.Box.fan_info = fancontrol;
                                GlobalFunctionClass.PopupSuccess("FAN SETTING APPLY SUCCESS");
                            }
                            else GlobalFunctionClass.PopupWarning("FAN SETTING APPLY FAIL(" + result + ")");
                        }
                        else GlobalFunctionClass.PopupWarning("FAN SETTING APPLY FAIL");
                    }
                    break;
                case nameof(btnFanAllApply):
                    {
                        bool ret = false;
                        for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                        {
                            if (chamber.sbc_connected && chamber.enable && (chamber.sbc_client != null))
                            {
                                string result = chamber.sbc_client.Fan_Control(fancontrol, false);
                                if (result.CompareTo("SUCCESS") == 0)
                                {
                                    ret = true;
                                }
                                else ret = false;
                            }
                        }
                        if (ret)
                        {
                            chamber.Box.fan_info = fancontrol;
                            GlobalFunctionClass.PopupSuccess("FAN SETTING APPLY SUCCESS");
                        }
                        else GlobalFunctionClass.PopupWarning("FAN SETTING APPLY FAIL");
                    }
                    break;
            }
        }

        private void cbFanControlList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            DataGridView dgv = dgvFanControl;
            string col1 = string.Empty;
            string col2 = string.Empty;
            switch (cb.Name)
            {
                case nameof(cbFanControlList):
                    dgv = dgvFanControl;
                    col1 = "dgvFanColumn1";
                    col2 = "dgvFanColumn2";
                    break;
                case nameof(cbAFanControlList):
                    dgv = dgvAFanControl;
                    col1 = "dgvAFanColumn1";
                    col2 = "dgvAFanColumn2";
                    break;
            }

            int index = cb.SelectedIndex;
            dgv.SuspendLayout();
            if (index < 8)
            {
                dgv.Columns[col1].HeaderText = "Fan Speed(%)";
                dgv.Columns[col2].HeaderText = "Upper Temperature(℃)";
                int rowCnt = dgv.Rows.Count;
                for (int i = 0; i < rowCnt; i++)
                {
                    if (i < (index + 1))
                    {
                        dgv.Rows[i].ReadOnly = false;
                        dgv.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        dgv.Rows[i].ReadOnly = true;
                        dgv.Rows[i].DefaultCellStyle.BackColor = GlobalClass.COLOR_EMPTY;
                    }
                }
            }
            else // Smart temperature control - min max
            {
                // 24.03.26 마리아 요청 - unit 추가
                dgv.Columns[col1].HeaderText = "Min(℃)";
                dgv.Columns[col2].HeaderText = "Max(℃)";

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (i == 0)
                    {
                        dgv.Rows[i].ReadOnly = false;
                        dgv.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        dgv.Rows[i].ReadOnly = true;
                        dgv.Rows[i].DefaultCellStyle.BackColor = GlobalClass.COLOR_EMPTY;
                    }
                }
            }
            dgv.ResumeLayout();
        }

        private void cbAFanControlList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            DataGridView dgv = dgvFanControl;
            string col1 = string.Empty;
            string col2 = string.Empty;
            switch (cb.Name)
            {
                case nameof(cbFanControlList):
                    dgv = dgvFanControl;
                    col1 = "dgvFanColumn1";
                    col2 = "dgvFanColumn2";
                    break;
                case nameof(cbAFanControlList):
                    dgv = dgvAFanControl;
                    col1 = "dgvAFanColumn1";
                    col2 = "dgvAFanColumn2";
                    break;
            }

            int index = cb.SelectedIndex;
            dgv.SuspendLayout();
            if (index < 8)
            {
                dgv.Columns[col1].HeaderText = "Fan Speed(%)";
                dgv.Columns[col2].HeaderText = "Upper Temperature(℃)";
                int rowCnt = dgv.Rows.Count;
                for (int i = 0; i < rowCnt; i++)
                {
                    if (i < (index + 1))
                    {
                        dgv.Rows[i].ReadOnly = false;
                        dgv.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        dgv.Rows[i].ReadOnly = true;
                        dgv.Rows[i].DefaultCellStyle.BackColor = GlobalClass.COLOR_EMPTY;
                    }
                }
            }
            else // Smart temperature control - min max
            {
                // 24.03.26 마리아 요청 - unit 추가
                dgv.Columns[col1].HeaderText = "Min(℃)";
                dgv.Columns[col2].HeaderText = "Max(℃)";

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (i == 0)
                    {
                        dgv.Rows[i].ReadOnly = false;
                        dgv.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        dgv.Rows[i].ReadOnly = true;
                        dgv.Rows[i].DefaultCellStyle.BackColor = GlobalClass.COLOR_EMPTY;
                    }
                }
            }
            dgv.ResumeLayout();
        }

        private void Fan_Control_CheckChanged(object sender, EventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            switch (cb.Name)
            {
                case nameof(btbFanGroupEnable):
                    cbFanCtrlGrp.Enabled = mtbFanTempSensorNum.Enabled = cbFanTempCondition.Enabled = btbFanGroupEnable.Checked;
                    break;
                case nameof(btbFanAutoEnable):
                    //cbFanControlList.Enabled = dgvFanControl.Enabled = btbFanAutoEnable.Checked;
                    break;
            }
        }

        private void dgvFanEdit_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            int convt_int = 0;
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == 1)
            {
                if (int.TryParse(dgvFanEdit[e.ColumnIndex, e.RowIndex].Value.ToString(), out convt_int))
                {
                    if (convt_int < 0)
                    {
                        dgvFanEdit[e.ColumnIndex, e.RowIndex].Value = 0;
                        convt_int = 0;
                    }
                    else if (convt_int > 100)
                    {
                        dgvFanEdit[e.ColumnIndex, e.RowIndex].Value = 100;
                        convt_int = 100;
                    }
                }
                else convt_int = 0;

                foreach (DataGridViewCell cell in dgvFanEdit.SelectedCells)
                {
                    if (cell.ColumnIndex == 1) cell.Value = convt_int;
                }
            }
        }
        private void btnFanStatus_Click(object sender, EventArgs e)
        {
#if false
            // production mode return
            if (ProcessInterlock((int)INTERLOCK_CASE.PRODUCTION_MODE))
            {
                GlobalFunctionClass.PopupWarning("Failed to apply fan status setting(Production mode)");
            }
            else
            {
                int index = 0;
                int step = 0;
                Button b = sender as Button;
                switch (b.Name)
                {
                    case nameof(btnFanStatusOn):
                        {
                            index = (int)FAN_CONTROL_INDEX.ON;
                        }
                        break;
                    case nameof(btnFanStatusOff):
                        {
                            index = (int)FAN_CONTROL_INDEX.OFF;
                        }
                        break;
                    case nameof(btnFanStatusDefault):
                        {
                            index = (int)FAN_CONTROL_INDEX.DEFAULT;
                            step = 80;
                        }
                        break;
                }
                if (frm.WebCommClient_Sel(boxsel) != null)
                {
                    string result = frm.WebCommClient_Sel(boxsel).Fan_IndexControl(index, step);
                    if (result.CompareTo("SUCCESS") == 0)
                    {
                        if (index == (int)FAN_CONTROL_INDEX.ON)
                        {
                            btnFanStatusOn.BackColor = Color.LimeGreen;
                            btnFanStatusOff.BackColor = Color.FromArgb(78, 78, 78);
                            btnFanStatusDefault.BackColor = Color.FromArgb(78, 78, 78);
                        }
                        else if (index == (int)FAN_CONTROL_INDEX.DEFAULT)
                        {
                            btnFanStatusOn.BackColor = Color.FromArgb(78, 78, 78);
                            btnFanStatusOff.BackColor = Color.FromArgb(78, 78, 78);
                            btnFanStatusDefault.BackColor = Color.LimeGreen;
                        }
                        else
                        {
                            btnFanStatusOn.BackColor = Color.FromArgb(78, 78, 78);
                            btnFanStatusOff.BackColor = Color.LimeGreen;
                            btnFanStatusDefault.BackColor = Color.FromArgb(78, 78, 78);
                        }
                    }
                }
                else GlobalFunctionClass.PopupWarning("Failed to apply fan status setting(Disconnected)");
            }
#endif
        }

        private void cbWCAControlList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            DataGridView dgv = dgvWCControl;
            string col1 = string.Empty;
            string col2 = string.Empty;
            dgv = dgvWCControl;
            col1 = "dgvWCAControl0";
            col2 = "dgvWCAControl1";
            int index = cb.SelectedIndex;
            dgv.SuspendLayout();

            dgv.Columns[col1].HeaderText = "Valve(%)";
            dgv.Columns[col2].HeaderText = "Upper Temperature(℃)";
            int rowCnt = dgv.Rows.Count;
            for (int i = 0; i < rowCnt; i++)
            {
                if (i < (index + 1))
                {
                    dgv.Rows[i].ReadOnly = false;
                    dgv.Rows[i].DefaultCellStyle.BackColor = Color.White;
                }
                else
                {
                    dgv.Rows[i].ReadOnly = true;
                    dgv.Rows[i].DefaultCellStyle.BackColor = GlobalClass.COLOR_EMPTY;
                }
            }
            dgv.ResumeLayout();
        }

        // 24.09.13 Water Cooling Control 추가 - yth
        #region Water Cooling Control 
        private void btnWcManualSet_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];

            var wccontrol = chamber.Box.wc_info;

            if (chamber.sbc_client != null)
            {
                if (wccontrol.AutoEnable > 0)
                {
                    wccontrol.AutoEnable = 0;
                }

                if (wccontrol.ControlList[0] == null)
                {
                    chamber.sbc_client.WaterCooling_Read(ref wccontrol);
                }
            }

            wccontrol.Manualvalue = 0;
            int.TryParse(tbWcManualSet.Text, out wccontrol.Manualvalue);

            string result_str = chamber.sbc_client.WaterCooling_Control(wccontrol);

            if (result_str.CompareTo("SUCCESS") == 0)
            {
                chamber.Box.wc_info = wccontrol;
                GlobalFunctionClass.PopupSuccess("WaterCooling Set Success");
            }
            else GlobalFunctionClass.PopupWarning("WaterCooling Set Fail(" + result_str + ")");
        }

        private void btnWaterCoolingApply_Click(object sender, EventArgs e)
        {
            //int select = GlobalClass.GetChamberIndex();
            //if (select < 0) return;
            int select = 0;
            var chamber = GlobalClass.Chamber[select];
            BCButton b = sender as BCButton;
            WATERCOOLING_CONTROL wccontrol = new WATERCOOLING_CONTROL();
            wccontrol.ControlList = new string[GlobalClass.MAX_WATERCOOLING_CONTROL_LIST];
            wccontrol.ControlListCnt = cbFanControlList.SelectedIndex + 1;

            wccontrol.AutoEnable = btbWcAutoEnable.Checked ? 1 : 0;

            // 24.09.13 sorting 추가 - yth
            float[] resultArr = new float[GlobalClass.MAX_WATERCOOLING_CONTROL_LIST];
            bool[] checkVal = new bool[GlobalClass.MAX_WATERCOOLING_CONTROL_LIST];
            for (int i = 0; i < dgvWCControl.Rows.Count; i++)
            {
                // data save(buffer)
                float.TryParse((dgvWCControl.Rows[i].Cells[1].Value == null ? "40" : dgvWCControl.Rows[i].Cells[1].Value.ToString()), out float uppertemp);
                resultArr[i] = uppertemp;
            }
            Array.Sort(resultArr);
            Array.Reverse(resultArr);
            for (int i = 0; i < resultArr.Length; i++)
            {
                int result = 0;
                for (int j = 0; j < dgvWCControl.Rows.Count; j++)
                {
                    float.TryParse((dgvWCControl.Rows[j].Cells[1].Value == null ? "40" : dgvWCControl.Rows[j].Cells[1].Value.ToString()), out float uppertemp);
                    if (uppertemp == resultArr[i])
                    {
                        if (!checkVal[j])
                        {
                            if (dgvWCControl.Rows[j].Cells[0].Value != null)
                            {
                                double doubleValue = Convert.ToDouble(dgvWCControl.Rows[j].Cells[0].Value.ToString());
                                result = (int)doubleValue; // 소수 이하 버림
                            }
                            else result = 0;
                            wccontrol.ControlList[i] = result.ToString("F0") + "," + (uppertemp * 10).ToString("F0");
                            checkVal[j] = true;
                            break;
                        }
                        else continue;
                    }
                }
            }
            resultArr = null;
            checkVal = null;

            wccontrol.Manualvalue = 0;
            int.TryParse(tbWcManualSet.Text, out wccontrol.Manualvalue);

            switch (b.Name)
            {
                case nameof(btnWaterCoolingApply):
                    {
                        if (chamber.sbc_connected && chamber.enable && (chamber.sbc_client != null))
                        {
                            string result = chamber.sbc_client.WaterCooling_Control(wccontrol);
                            if (result.CompareTo("SUCCESS") == 0)
                            {
                                chamber.Box.wc_info = wccontrol;
                                GlobalFunctionClass.PopupSuccess("WaterCooling SETTING APPLY SUCCESS");
                            }
                            else GlobalFunctionClass.PopupWarning("WaterCooling SETTING APPLY FAIL(" + result + ")");
                        }
                        else GlobalFunctionClass.PopupWarning("WaterCooling SETTING APPLY FAIL");
                    }
                    break;
                case nameof(btnWaterCoolingAllApply):
                    {
                        bool ret = false;
                        for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                        {
                            if (chamber.sbc_connected && chamber.enable && (chamber.sbc_client != null))
                            {
                                string result = chamber.sbc_client.WaterCooling_Control(wccontrol);
                                if (result.CompareTo("SUCCESS") == 0)
                                {
                                    ret = true;
                                }
                                else ret = false;
                            }
                        }
                        if (ret)
                        {
                            chamber.Box.wc_info = wccontrol;
                            GlobalFunctionClass.PopupSuccess("WaterCooling SETTING APPLY SUCCESS");
                        }
                        else GlobalFunctionClass.PopupWarning("WaterCooling SETTING APPLY FAIL");
                    }
                    break;
            }
        }
        #endregion

#if false
        {
            bool ret = false;
            for (int i = 0; i < SettingInfoClass.BoxCount; i++)
            {
                if (frm.WebCommClient_Sel(i) != null)
                {
                    string result = frm.WebCommClient_Sel(i).Fan_Control(fancontrol, false);
                    if (result.CompareTo("SUCCESS") == 0)
                    {
                        ret = true;
                    }
                    else ret = false;
                }
            }
            if (ret)
            {
                frm.SBC_FAN_INFO_SET(boxsel, fancontrol);
                GlobalFunctionClass.PopupSuccess("FAN SETTING APPLY SUCCESS");
            }
            else GlobalFunctionClass.PopupWarning("FAN SETTING APPLY FAIL");
        }
#endif
    }
}