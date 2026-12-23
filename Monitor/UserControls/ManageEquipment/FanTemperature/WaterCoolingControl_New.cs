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
    public partial class WaterCoolingControl_New : UserControl
    {
        public WaterCoolingControl_New()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            GlobalFunctionClass.DoubleBuffered(dgvWCControl, true);

            dgvWCControl.SuspendLayout();
            dgvWCControl.Rows.Add(GlobalClass.MAX_WATERCOOLING_CONTROL_LIST);
            for (int i = 0; i < GlobalClass.MAX_WATERCOOLING_CONTROL_LIST; i++)
            {
                dgvWCControl.Rows[i].Cells[0].Value = (100 - (i * 12)).ToString();
                dgvWCControl.Rows[i].Cells[1].Value = (36 - (i * 3)).ToString();
            }
            dgvWCControl.ResumeLayout();
        }

        private void cbWCAControlList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            DataGridView dgv = dgvWCControl;
            string col1 = string.Empty;
            string col2 = string.Empty;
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
            wccontrol.ControlListCnt = cbWCAControlList.SelectedIndex + 1;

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

        private void WaterCoolingControl_New_Load(object sender, EventArgs e)
        {
            cbWCAControlList.SelectedIndex = 7;
        }
    }
}
