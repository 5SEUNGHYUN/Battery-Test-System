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
    public partial class FanControl_New : UserControl
    {
        WaterCoolingControl_New WaterCollingCtl;
        BatteryAmbientFanControl_New batteryAmbientFanControl_New;
        FAN_GROUP_DATA[] fan_grp_data = new FAN_GROUP_DATA[GlobalClass.MAX_FAN_GROUP];
        
        public FanControl_New()
        {
            InitializeComponent();
            WaterCollingCtl = new WaterCoolingControl_New();
            this.DoubleBuffered = true;

            batteryAmbientFanControl_New = new BatteryAmbientFanControl_New();
            batteryAmbientFanControl_New.SuspendLayout();
            batteryAmbientFanControl_New.Dock = DockStyle.Fill;
            tableLayoutPanel8.Controls.Add(batteryAmbientFanControl_New, 0, 8);
            tableLayoutPanel8.SetColumnSpan(batteryAmbientFanControl_New, 4);
            batteryAmbientFanControl_New.ResumeLayout();
        }

        private void FanControl_New_Load(object sender, EventArgs e)
        {
            btbFanGroupEnable.Checked = false;
            btbFanAutoEnable.Checked = false;
            FanControl_Clear();
            FAN_Setting_Read();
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
                    fan_grp_data[0].SensorNumHigh = (fancontrol.BatteryGroupData1.SensorNumHigh == 0 ? 24 : fancontrol.BatteryGroupData1.SensorNumHigh);
                    fan_grp_data[0].Condition = (fancontrol.BatteryGroupData1.Condition > 2 ? 0 : fancontrol.BatteryGroupData1.Condition);
                    fan_grp_data[1].SensorNumLow = (fancontrol.BatteryGroupData2.SensorNumLow == 0 ? 25 : fancontrol.BatteryGroupData2.SensorNumLow);
                    fan_grp_data[1].SensorNumHigh = (fancontrol.BatteryGroupData2.SensorNumHigh == 0 ? 48 : fancontrol.BatteryGroupData2.SensorNumHigh);
                    fan_grp_data[1].Condition = (fancontrol.BatteryGroupData2.Condition > 2 ? 0 : fancontrol.BatteryGroupData2.Condition);
                    fan_grp_data[2].SensorNumLow = (fancontrol.BatteryGroupData3.SensorNumLow == 0 ? 49 : fancontrol.BatteryGroupData3.SensorNumLow);
                    fan_grp_data[2].SensorNumHigh = (fancontrol.BatteryGroupData3.SensorNumHigh == 0 ? 72 : fancontrol.BatteryGroupData3.SensorNumHigh);
                    fan_grp_data[2].Condition = (fancontrol.BatteryGroupData3.Condition > 2 ? 0 : fancontrol.BatteryGroupData3.Condition);
                    fan_grp_data[3].SensorNumLow = (fancontrol.AmbientGroupData1.SensorNumLow == 0 ? 1 : fancontrol.AmbientGroupData1.SensorNumLow);
                    fan_grp_data[3].SensorNumHigh = (fancontrol.AmbientGroupData1.SensorNumHigh == 0 ? 3 : fancontrol.AmbientGroupData1.SensorNumHigh);
                    fan_grp_data[3].Condition = (fancontrol.AmbientGroupData1.Condition > 2 ? 0 : fancontrol.AmbientGroupData1.Condition);
                    fan_grp_data[4].SensorNumLow = (fancontrol.AmbientGroupData2.SensorNumLow == 0 ? 4 : fancontrol.AmbientGroupData2.SensorNumLow);
                    fan_grp_data[4].SensorNumHigh = (fancontrol.AmbientGroupData2.SensorNumHigh == 0 ? 6 : fancontrol.AmbientGroupData2.SensorNumHigh);
                    fan_grp_data[4].Condition = (fancontrol.AmbientGroupData2.Condition > 2 ? 0 : fancontrol.AmbientGroupData2.Condition);
                    cbFanCtrlGrp.SelectedIndex = 0;

                    batteryAmbientFanControl_New.BatteryFanControl_ComboBoxChange(fancontrol.ControlListCnt > 0 ? (fancontrol.ControlListCnt - 1) : 0);
                    batteryAmbientFanControl_New.AmbientFanControl_ComboBoxChange(fancontrol.AControlListCnt > 0 ? (fancontrol.AControlListCnt - 1) : 0);
                    WaterCollingCtl.cbWCAControlList.SelectedIndex = wccontrol.ControlListCnt > 0 ? (wccontrol.ControlListCnt - 1) : 0;

                    for (int i = 0; i < GlobalClass.MAX_FAN_CONTROL_LIST; i++)
                    {
                        if (fancontrol.ControlListCnt == 9)
                        {
                            float.TryParse(fancontrol.ControlList[i].Split(',')[0], out float value);
                            batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_1_Change(i, (value / 10).ToString("F1"));
                        }
                        else batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_1_Change(i, fancontrol.ControlList[i].Split(',')[0]);
                        

                        if (fancontrol.AControlListCnt == 9)
                        {
                            if (fancontrol.AControlList[i] != null)
                            {
                                float.TryParse(fancontrol.AControlList[i].Split(',')[0], out float Avalue);
                                batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_1_Change(i, (Avalue / 10).ToString("F1"));
                            }
                        }
                        else
                        {
                            if (fancontrol.AControlList[i] != null) batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_1_Change(i, fancontrol.AControlList[i].Split(',')[0]);
                        }

                        if (fancontrol.ControlList[i].Split(',').Length > 1)
                        {
                            float.TryParse(fancontrol.ControlList[i].Split(',')[1], out float value);
                            batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_2_Change(i, (value / 10).ToString("F1"));
                        }

                        if (fancontrol.AControlList[i] != null)
                        {
                            if (fancontrol.AControlList[i].Split(',').Length > 1)
                            {
                                float.TryParse(fancontrol.AControlList[i].Split(',')[1], out float Avalue);
                                batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_2_Change(i, (Avalue / 10).ToString("F1"));
                            }
                        }
                    }

                    for (int i = 0; i < GlobalClass.MAX_WATERCOOLING_CONTROL_LIST; i++)
                    {
                        if (wccontrol.ControlList[i] != null)
                        {
                            WaterCollingCtl.dgvWCControl.Rows[i].Cells[0].Value = wccontrol.ControlList[i].Split(',')[0];

                            if (wccontrol.ControlList[i].Split(',').Length > 1)
                            {
                                float.TryParse(wccontrol.ControlList[i].Split(',')[1], out float value);
                                WaterCollingCtl.dgvWCControl.Rows[i].Cells[1].Value = (value / 10).ToString("F1");
                            }
                        }


                    }
                    Trace.Write("Fan Set Read SUCCESS");
                }
                else Trace.Write($"Fan Set Read Fail({result})");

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
            batteryAmbientFanControl_New.BatteryFanControl_ComboBoxChange(7);
            batteryAmbientFanControl_New.AmbientFanControl_ComboBoxChange(7);
            WaterCollingCtl.cbWCAControlList.SelectedIndex = 7;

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
            fancontrol.ControlListCnt = batteryAmbientFanControl_New.BatteryFanControl_ComboBoxIndexReturn() + 1;
            fancontrol.AControlListCnt = batteryAmbientFanControl_New.AmbientFanControl_ComboBoxIndexReturn() + 1;

            bool min_check = false;
            bool Amin_check = false;
            if (batteryAmbientFanControl_New.BatteryFanControl_ColumnHeaderTextReturn("dgvFanColumn1").Contains("Min")) min_check = true;
            if (batteryAmbientFanControl_New.AmbientFanControl_ColumnHeaderTextReturn("dgvAFanColumn1").Contains("Min")) Amin_check = true;

            // 24.09.13 sorting 추가 - yth
            float[] resultArr = new float[GlobalClass.MAX_FAN_CONTROL_LIST];
            bool[] checkVal = new bool[GlobalClass.MAX_FAN_CONTROL_LIST];
            for (int i = 0; i < batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_Count_Return(); i++)
            {
                int result = 0;
                float result_f = 0;
                if (Amin_check)
                {
                    float.TryParse((batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_1_Return(i) == null ? "0" : batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_1_Return(i)), out result_f);
                    float.TryParse((batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_2_Return(i) == null ? "40" : batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_2_Return(i)), out float uppertemp);
                    fancontrol.AControlList[i] = (result_f * 10).ToString("F0") + "," + (uppertemp * 10).ToString("F0");
                }
                else
                {
                    // data save(buffer)
                    float.TryParse((batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_2_Return(i) == null ? "40" : batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_2_Return(i)), out float uppertemp);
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
                    for (int j = 0; j < batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_Count_Return(); j++)
                    {
                        float.TryParse((batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_2_Return(j) == null ? "40" : batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_2_Return(j)), out float uppertemp);
                        if (uppertemp == resultArr[i])
                        {
                            if (!checkVal[j])
                            {
                                if (batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_1_Return(j) != null)
                                {
                                    double doubleValue = Convert.ToDouble(batteryAmbientFanControl_New.AmbientFanControl_DGV_Row_i_Cells_1_Return(j));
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
            for(int i = 0; i < batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_Count_Return(); i++)
            {
                //int result = 0;
                float result_f = 0;
                if (min_check)
                {
                    float.TryParse((batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_1_Return(i) == null ? "0" : batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_1_Return(i)), out result_f);
                    float.TryParse((batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_2_Return(i) == null ? "40" : batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_2_Return(i)), out float uppertemp);
                    fancontrol.ControlList[i] = (result_f * 10).ToString("F0") + "," + (uppertemp * 10).ToString("F0");
                }
                else
                {
                    // data save(buffer)
                    float.TryParse((batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_2_Return(i) == null ? "40" : batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_2_Return(i)), out float uppertemp);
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
                    for (int j = 0; j < batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_Count_Return(); j++)
                    {
                        float.TryParse((batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_2_Return(j) == null ? "40" : batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_2_Return(j)), out float uppertemp);
                        if (uppertemp == resultArr[i])
                        {
                            if (!checkVal[j])
                            {
                                if (batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_1_Return(j) != null)
                                {
                                    double doubleValue = Convert.ToDouble(batteryAmbientFanControl_New.BatteryFanControl_DGV_Row_i_Cells_1_Return(j));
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
    }
}
