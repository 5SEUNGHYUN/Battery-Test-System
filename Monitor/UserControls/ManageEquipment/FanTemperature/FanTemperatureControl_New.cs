using BCCustomControls.BCControls;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using Monitor.UserControls.ManageEquipment;
using Monitor.UserControls.StageStatus.SubControl;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    public partial class FanTemperatureControl_New : UserControl
    {
        BatInfo[] bat = new BatInfo[GlobalClass.MAX_CHANNEL];
        FanInfo[] fan = new FanInfo[GlobalClass.MAX_FAN];
        private int minch = 0;
        private int maxch = 0;
        subcontrol.BoxSelectControl boxSelectControl;
        FanSettingControl_New fanSettingControl_New;

        public FanTemperatureControl_New()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            //fanTempControl = new FanTempControl();
            //fanTempControl.SuspendLayout();
            //fanTempControl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            //fanTempControl.TabIndex = 6;
            //fanTempControl.Dock = DockStyle.Fill;
            //tableLayoutPanel14.Controls.Add(fanTempControl, 1, 0);
            //fanTempControl.ResumeLayout();

            //ambientFanTempControl = new AmbientFanTempControl();
            //ambientFanTempControl.SuspendLayout();
            //ambientFanTempControl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            //ambientFanTempControl.TabIndex = 5;
            //ambientFanTempControl.Dock = DockStyle.Fill;
            //tableLayoutPanel14.Controls.Add(ambientFanTempControl, 2, 0);
            //ambientFanTempControl.ResumeLayout();

            boxSelectControl = new subcontrol.BoxSelectControl();
            boxSelectControl.SuspendLayout();
            boxSelectControl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            boxSelectControl.TabIndex = 46;
            tableLayoutPanel14.Controls.Add(this.boxSelectControl, 0, 0);
            boxSelectControl.ResumeLayout();

            fanSettingControl_New = new FanSettingControl_New();
            fanSettingControl_New.SuspendLayout();
            fanSettingControl_New.TabIndex = 48;
            fanSettingControl_New.Dock = DockStyle.Fill;
            fanSettingControl_New.Location = new Point(3, 193);
            fanSettingControl_New.Size = new Size(378, 301);
            tableLayoutPanel15.Controls.Add(fanSettingControl_New, 0, 1);
            fanSettingControl_New.ResumeLayout();
        }

        private void FanTemperatureControl_New_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < bat.Length; i++)
            {
                bat[i].temp = "none";
                if (i < GlobalClass.MAX_SYSTEM_BATTEMP) bat[i].system_temp = "none";
            }
            for (int i = 0; i < fan.Length; i++) fan[i].step = "none";

            boxSelectControl.Search_Click();

            timerRealData.Enabled = true;

            FAN_Setting_Read();
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            //if (_refreshScreen)
            {
#if true
                #region Temperature
                //fanTempControl.SuspendLayout();
                //ambientFanTempControl.SuspendLayout();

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
                        //fanTempControl.Temp_Min = min.ToString("F1") + "℃ (" + minch.ToString() + ")";
                        //fanTempControl.Temp_Max = max.ToString("F1") + "℃ (" + maxch.ToString() + ")";

                        //if (avg > 0)
                        //{
                        //    fanTempControl.Temp_Avg = (avg / avg_cnt).ToString("F1") + "℃";
                        //}
                        //else
                        //{
                        //    fanTempControl.Temp_Avg = "0℃";
                        //}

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
                        //ambientFanTempControl.Temp_Min = min.ToString("F1") + "℃ (" + minch.ToString() + ")";
                        //ambientFanTempControl.Temp_Max = max.ToString("F1") + "℃ (" + maxch.ToString() + ")";

                        //if (bic.mnt.batttemperature.Length > 6)
                        //{
                        //    ambientFanTempControl.Temp_Water_In = bic.mnt.system_temperature[6].ToString("F1") + "℃";
                        //    ambientFanTempControl.Temp_Water_Out = bic.mnt.system_temperature[7].ToString("F1") + "℃";
                        //}
                        //else
                        //{
                        //    ambientFanTempControl.Temp_Water_In = "none";
                        //    ambientFanTempControl.Temp_Water_Out = "none";
                        //}

                        //if (avg > 0)
                        //{
                        //    ambientFanTempControl.Temp_Avg = (avg / avg_cnt).ToString("F1") + "℃";
                        //}
                        //else
                        //{
                        //    ambientFanTempControl.Temp_Avg = "0℃";
                        //}


                        int ambient_fan_cnt = 0;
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
                        //fanTempControl.Temp_Min = "none";
                        //fanTempControl.Temp_Max = "none";
                        //fanTempControl.Temp_Avg = "none";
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
                    //fanTempControl.TempValue = batTemp;
                    //fanTempControl.FanValue = batFan;
                    //ambientFanTempControl.TempValue = ambientTemp;
                    //ambientFanTempControl.FanValue = ambientFan;

                    //ambientFanTempControl.AmbientPLCFanValue = chamber.Plc.PLC_Input.pre.ChamberAmbientFanState; // 24.09.19 PLC 제어 ambient fan status 추가 - yth
                }
                #endregion
#endif
                //fanTempControl.ResumeLayout();
                //ambientFanTempControl.ResumeLayout();
            }
            timerRealData.Enabled = true;
        }

        private void FAN_Setting_Read()
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];

            if (chamber.sbc_client != null)
            {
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
                Trace.Write($"Fan Set Read Fail");
            }
        }

        private void btnFanStatusOn_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            string result_str = chamber.sbc_client.Fan_IndexControl((int)FAN_CONTROL_INDEX.ON, 0);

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
    }
}
