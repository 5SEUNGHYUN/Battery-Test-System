using BCCustomControls.BCControls;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using Monitor.UserControls.ManageEquipment;
using Monitor.UserControls.StageStatus.SubControl;
using Monitor.UserControls.ManageEquipment.FanTemperature;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;


namespace Monitor.UserControls.ManageEquipment
{
    public partial class FacilityManagementControl_New : UserControl
    {
        CalibrationInfoControl_New CaliCtl;
        WireCheckControl_New WireChk;
        FanTemperatureControl_New FanTemp;
        BoxViewControl BoxStatusControl1;
        subcontrol.BoxSelectControl boxSelectControl1;
        FanTempControl FanTempControl;
        frmMain frm;

        private FACILITY_MANAGEMENT ViewStatus = FACILITY_MANAGEMENT.CALIBRATION;
        private bool page_change = false;
        private int current_button = 0;
        private bool toggle = false;
        private bool _refreshScreen = false;
        BatInfo[] bat = new BatInfo[GlobalClass.MAX_CHANNEL];
        FanInfo[] fan = new FanInfo[GlobalClass.MAX_FAN];
        private int minch = 0;
        private int maxch = 0;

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
                            if (BoxStatusControl1 != null)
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

        public FacilityManagementControl_New(frmMain frm)
        {
            InitializeComponent();
            this.frm = frm;
            this.DoubleBuffered = true;

            BoxStatusControl1 = new BoxViewControl(null);
            BoxStatusControl1.Font = this.Font;
            BoxStatusControl1.Dock = DockStyle.Fill;
            BoxStatusControl1.cal_menuchage += new BoxViewControl.CalMenuChange(MenuChage);
            BoxStatusControl1.Visible = false;
            tableLayoutPanel1.Controls.Add(BoxStatusControl1, 0, 1);
            tableLayoutPanel1.SetColumnSpan(BoxStatusControl1, 2);
            tableLayoutPanel1.SetRowSpan(BoxStatusControl1, 2);

            CaliCtl = new CalibrationInfoControl_New(frm);
            CaliCtl.SuspendLayout();
            CaliCtl.Visible = false;
            CaliCtl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(CaliCtl, 0, 1);
            tableLayoutPanel1.SetColumnSpan(CaliCtl, 2);
            tableLayoutPanel1.SetRowSpan(CaliCtl, 2);
            CaliCtl.ResumeLayout();

            WireChk = new WireCheckControl_New();
            WireChk.SuspendLayout();
            WireChk.Visible = false;
            WireChk.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(WireChk, 0, 1);
            tableLayoutPanel1.SetRowSpan(WireChk, 2);
            tableLayoutPanel1.SetColumnSpan(WireChk, 2);
            WireChk.ResumeLayout();

            FanTemp = new FanTemperatureControl_New();
            FanTemp.SuspendLayout();
            FanTemp.Visible = false;
            FanTemp.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(FanTemp, 0, 1);
            tableLayoutPanel1.SetColumnSpan(FanTemp, 2);
            tableLayoutPanel1.SetRowSpan(FanTemp, 2);
            FanTemp.ResumeLayout();

            FanTempControl = new FanTempControl();
            FanTempControl.SuspendLayout();
            FanTempControl.Visible = false;
            FanTempControl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(FanTempControl, 1, 1);
            tableLayoutPanel1.SetRowSpan(FanTempControl, 2);
            FanTempControl.ResumeLayout();

            boxSelectControl1 = new subcontrol.BoxSelectControl();
            boxSelectControl1.SuspendLayout();
            boxSelectControl1.Visible = false;
            boxSelectControl1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(boxSelectControl1, 0, 1);
            boxSelectControl1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            boxSelectControl1.Location = new Point(4, 35);
            boxSelectControl1.Margin = new Padding(4, 6, 4, 6);
            boxSelectControl1.TabIndex = 3;
            boxSelectControl1.ResumeLayout();
        }

        private int old_tabIndex = 0;

        public void Select(FACILITY_MANAGEMENT fm)
        {
            this.SuspendLayout();
            ViewStatus = fm;

            switch (fm)
            {
                case FACILITY_MANAGEMENT.CALIBRATION:
                    boxSelectControl1.Visible = false;
                    WireChk.Visible = false;
                    FanTemp.Visible = false;
                    FanTempControl.Visible = false;
                    btnCalibration.ForeColor = Color.LightSeaGreen;
                    btnWireCheck.ForeColor = Color.Black;
                    btnFanSetting.ForeColor = Color.Black;
                    btnFanTemp.ForeColor = Color.Black;

                    if (page_change)
                    {
                        page_change = false;
                        BoxStatusControl1.Visible = false;
                        CaliCtl.RefreshScreen = true;
                        CaliCtl.Visible = true;
                        toggle = true;
                    }
                    else
                    {
                        //if (toggle)
                        {
                            BoxStatusControl1.Visible = false;
                            CaliCtl.RefreshScreen = true;
                            CaliCtl.Visible = true;
                        }
                        //else
                        //{
                        //    CaliCtl.RefreshScreen = false;
                        //    CaliCtl.Visible = false;
                        //    BoxStatusControl1.Visible = true;
                        //}
                    }
                    current_button = 0;
                    break;

                case FACILITY_MANAGEMENT.WIRE_CHECK:
                    boxSelectControl1.Visible = false;
                    CaliCtl.Visible = false;
                    WireChk.Visible = true;
                    FanTemp.Visible = false;
                    FanTempControl.Visible = false;
                    btnCalibration.ForeColor = Color.Black;
                    btnWireCheck.ForeColor = Color.LightSeaGreen;
                    btnFanSetting.ForeColor = Color.Black;
                    btnFanTemp.ForeColor = Color.Black;

                    BoxStatusControl1.Visible = false;
                    current_button = 1;
                    break;

                case FACILITY_MANAGEMENT.FAN_TEMPERATURE:
                    boxSelectControl1.Visible = true;
                    CaliCtl.Visible = false;
                    WireChk.Visible = false;
                    FanTemp.Visible = false;
                    FanTempControl.Visible = true;
                    btnCalibration.ForeColor = Color.Black;
                    btnWireCheck.ForeColor = Color.Black;
                    btnFanSetting.ForeColor = Color.Black;
                    btnFanTemp.ForeColor = Color.LightSeaGreen;

                    BoxStatusControl1.Visible = false;
                    current_button = 1;
                    break;

                case FACILITY_MANAGEMENT.FAN_TEMPERATURE_SETTING:
                    boxSelectControl1.Visible = false;
                    CaliCtl.Visible = false;
                    WireChk.Visible = false;
                    FanTemp.Visible = true;
                    FanTempControl.Visible = false;
                    btnCalibration.ForeColor = Color.Black;
                    btnWireCheck.ForeColor = Color.Black;
                    btnFanSetting.ForeColor = Color.LightSeaGreen;
                    btnFanTemp.ForeColor = Color.Black;

                    BoxStatusControl1.Visible = false;
                    current_button = 1;
                    break;
            }
            this.ResumeLayout();
            old_tabIndex = (int)fm;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            var b = sender as Label;
            switch (b.Name)
            {
                case "btnCalibration":
                    Select(FACILITY_MANAGEMENT.CALIBRATION);
                    timerRealData.Enabled = false;
                    break;
                case "btnWireCheck":
                    Select(FACILITY_MANAGEMENT.WIRE_CHECK);
                    timerRealData.Enabled = false;
                    break;
                case "btnFanTemp":
                    Select(FACILITY_MANAGEMENT.FAN_TEMPERATURE);

                    for (int i = 0; i < bat.Length; i++)
                    {
                        bat[i].temp = "none";
                        if (i < GlobalClass.MAX_SYSTEM_BATTEMP) bat[i].system_temp = "none";
                    }

                    for (int i = 0; i < fan.Length; i++) fan[i].step = "none";

                    timerRealData.Enabled = true;
                    break;
                case "btnFanSetting":
                    Select(FACILITY_MANAGEMENT.FAN_TEMPERATURE_SETTING);
                    timerRealData.Enabled = false;
                    break;
            }
        }

        public void MenuChage(bool index, int col, int row, bool boxviewcontrolCall, int page, int subpage, bool dataview, DateTime viewdate, string viewfilename)
        {
            if (current_button == 0)
            {
                page_change = index;
                if (!page_change) toggle = page_change;
            }

            Select(ViewStatus);

            if (index)
            {
                CaliCtl.BoxSel_Function(col, row, boxviewcontrolCall, subpage);
            }
        }

        private void FacilityManagementControl_New_Load(object sender, EventArgs e)
        {
            Select(FACILITY_MANAGEMENT.WIRE_CHECK);
            boxSelectControl1.Search_Click();
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;

            FanTempControl.SuspendLayout();

            //string[] batTemp = new string[GlobalClass.MAX_CHANNEL];
            string[] batTemp = new string[96];

            string[] batFan = new string[GlobalClass.MAX_BATTERY_FAN];
            Array.Clear(batTemp, 0, batTemp.Length);
            Array.Clear(batFan, 0, batFan.Length);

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
                            if (temp > 200)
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
                    FanTempControl.Temp_Min = min.ToString("F1") + "℃ (" + minch.ToString() + ")";
                    FanTempControl.Temp_Max = max.ToString("F1") + "℃ (" + maxch.ToString() + ")";

                    if (avg > 0)
                    {
                        FanTempControl.Temp_Avg = (avg / avg_cnt).ToString("F1") + "℃";
                    }
                    else
                    {
                        FanTempControl.Temp_Avg = "0℃";
                    }

                    min = 0;
                    max = 0;
                    avg = 0;
                    avg_cnt = 0;


                    int bat_fan_cnt = 0;
                    for (int i = 0; i < GlobalClass.MAX_FAN; i++)
                    {
                        if (i < bic.mnt.fan_fault.Length)
                        {
                            int step = bic.mnt.fan_step[i];
                            int fault = bic.mnt.fan_fault[i];
                            if (i < GlobalClass.MAX_BATTERY_FAN)
                            {
                                if (fault >= 101)
                                    batFan[bat_fan_cnt] = "Fault";
                                else
                                    batFan[bat_fan_cnt] = step.ToString("D");
                                bat_fan_cnt++;
                            }
                        }
                    }
                }
                else
                {
                    FanTempControl.Temp_Min = "none";
                    FanTempControl.Temp_Max = "none";
                    FanTempControl.Temp_Avg = "none";
                    //batTempControl1.Time = string.Empty;

                    for (int i = 0; i < bat.Length; i++)
                    {
                        batTemp[i] = "none";
                    }

                    for (int i = 0; i < batFan.Length; i++)
                    {
                        batFan[i] = "none";
                    }

                    //batTempControl1.Bat = bat;
                    //batTempControl1.Fan = fan;
                }
                FanTempControl.TempValue = batTemp;
                FanTempControl.FanValue = batFan;
            }
            FanTempControl.ResumeLayout();
            timerRealData.Enabled = true;
        }
    }
}
