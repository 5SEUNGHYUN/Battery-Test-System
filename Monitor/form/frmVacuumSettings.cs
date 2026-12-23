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

namespace Monitor.form
{
    public partial class frmVacuumSettings : Form
    {
        private int sel = 0;

        public frmVacuumSettings(int sel)
        {
            InitializeComponent();

            this.sel = sel;

            UpdateControlTexts(this.Controls, SettingInfoClass.LANG);
        }

        private void UpdateControlTexts(Control.ControlCollection controls, string culture)
        {
            foreach (Control control in controls)
            {
                if (control is Button || control is Label || control is CheckBox || control is RadioButton || control is BCCustomControls.BCControls.BCToggleButton)
                {
                    if (control is BCCustomControls.BCControls.BCToggleButton)
                    {
                        string key1 = control.Name + "On";
                        string key2 = control.Name + "Off";
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text1 = ResourceManagerHelper.GetString(key1, culture);
                        string text2 = ResourceManagerHelper.GetString(key2, culture);
                        if (text1 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OnText = text1;
                        if (text2 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OffText = text2;
                    }
                    else
                    {
                        string key = control.Name;
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text = ResourceManagerHelper.GetString(key, culture);
                        if (text != null) control.Text = text;
                    }
                }

                if (control.Controls.Count > 0)
                {
                    UpdateControlTexts(control.Controls, culture);
                }
            }
        }

        private void frmVacuumSettings_Load(object sender, EventArgs e)
        {
            cbBlockage.Checked = SettingInfoClass.Blockage_Use;
            tbBlockVacuValue.Text = SettingInfoClass.BlockageSetValue.ToString();
            tbBlockVacuUpper.Text = SettingInfoClass.BlockageUpperLimit.ToString();
            tbBlockVacuLower.Text = SettingInfoClass.BlockageLowerLimit.ToString();
            tbBlockCheckTime.Text = SettingInfoClass.BlockageCheckTime.ToString();

            cbLeakage.Checked = SettingInfoClass.Leakage_Use;
            tbLeakVacuValue.Text = SettingInfoClass.LeakageSetValue.ToString();
            tbLeakageRangeSMC.Text = SettingInfoClass.LeakageCheckRange_SMC.ToString();
            tbLeakageCheckTimeSMC.Text = SettingInfoClass.LeakageCheckTimeout_SMC.ToString();

            tbLeakageTimeoutSVR.Text = SettingInfoClass.LeakageCheckTimeout_SVR.ToString();
            tbLeakageRangeSVR.Text = SettingInfoClass.LeakageCheckRange_SVR.ToString();

            if (GlobalClass.Chamber[sel].enable)
            {
                SVRSettingRead();
            }

            if (cbLeakage.Checked)
            {
                tbLeakVacuValue.Enabled = true;
                tbLeakageRangeSMC.Enabled = true;
                tbLeakageCheckTimeSMC.Enabled = true;
                tbLeakageTimeoutSVR.Enabled = true;
                tbLeakageRangeSVR.Enabled = true;
            }
            else
            {
                tbLeakVacuValue.Enabled = false;
                tbLeakageRangeSMC.Enabled = false;
                tbLeakageCheckTimeSMC.Enabled = false;
                tbLeakageTimeoutSVR.Enabled = false;
                tbLeakageRangeSVR.Enabled = false;
            }

            if (cbBlockage.Checked)
            {
                tbBlockVacuValue.Enabled = true;
                tbBlockVacuUpper.Enabled = true;
                tbBlockVacuLower.Enabled = true;
                tbBlockCheckTime.Enabled = true;
            }
            else
            {
                tbBlockVacuValue.Enabled = false;
                tbBlockVacuUpper.Enabled = false;
                tbBlockVacuLower.Enabled = false;
                tbBlockCheckTime.Enabled = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SettingInfoClass.Leakage_Use = cbLeakage.Checked;
            SettingInfoClass.Blockage_Use = cbBlockage.Checked;

            if (double.TryParse(tbBlockVacuValue.Text, out SettingInfoClass.BlockageSetValue) && SettingInfoClass.Blockage_Use)
            {
                if (!(-10 >= SettingInfoClass.BlockageSetValue && SettingInfoClass.BlockageSetValue >= -100))
                {
                    frmMessage fm = new frmMessage("Please enter the Blockage Check value from -10 to -100.\n(Set Vacuum Value)");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                    return;
                }
            }
            double.TryParse(tbBlockVacuUpper.Text, out SettingInfoClass.BlockageUpperLimit);
            double.TryParse(tbBlockVacuLower.Text, out SettingInfoClass.BlockageLowerLimit);
            int.TryParse(tbBlockCheckTime.Text, out SettingInfoClass.BlockageCheckTime);

            double.TryParse(tbLeakVacuValue.Text, out SettingInfoClass.LeakageSetValue);
            double.TryParse(tbLeakageRangeSMC.Text, out SettingInfoClass.LeakageCheckRange_SMC);
            int.TryParse(tbLeakageCheckTimeSMC.Text, out SettingInfoClass.LeakageCheckTimeout_SMC);

            int.TryParse(tbLeakageTimeoutSVR.Text, out SettingInfoClass.LeakageCheckTimeout_SVR);
            double.TryParse(tbLeakageRangeSVR.Text, out SettingInfoClass.LeakageCheckRange_SVR);

            IniClass.SetIniValue("VACUUM", "BLOCKAGE_ENABLE", SettingInfoClass.Blockage_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "BLOCKAGE_SET_VALUE", SettingInfoClass.BlockageSetValue.ToString("F1"), SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "BLOCKAGE_UPPER_LIMIT", SettingInfoClass.BlockageUpperLimit.ToString("F1"), SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "BLOCKAGE_LOWER_LIMIT", SettingInfoClass.BlockageLowerLimit.ToString("F1"), SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "BLOCKAGE_CHECK_TIME", SettingInfoClass.BlockageCheckTime.ToString(), SettingInfoClass.IniPath);

            IniClass.SetIniValue("VACUUM", "LEAKAGE_ENABLE", SettingInfoClass.Leakage_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "LEAKAGE_SET_VALUE", SettingInfoClass.LeakageSetValue.ToString("F1"), SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "LEAKAGE_RANGE", SettingInfoClass.LeakageCheckRange_SMC.ToString("F1"), SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "LEAKAGE_CHECK_TIME", SettingInfoClass.LeakageCheckTimeout_SMC.ToString(), SettingInfoClass.IniPath);

            IniClass.SetIniValue("VACUUM", "LEAKAGE_CHECK_TIMEOUT", SettingInfoClass.LeakageCheckTimeout_SVR.ToString(), SettingInfoClass.IniPath);
            IniClass.SetIniValue("VACUUM", "LEAKAGE_CHECK_RANGE", SettingInfoClass.LeakageCheckRange_SVR.ToString(), SettingInfoClass.IniPath);

            string write_step = nbSvrStep.Value.ToString(), write_time = nbSvrTime.Value.ToString()
                            , write_range = tbSvrRange.Text, wrtie_timeout = nbSvrTimeout.Value.ToString();

            string result_str = GlobalClass.Chamber[this.sel].sbc_client.ServoValveSettingWrite(write_step, write_time, write_range, wrtie_timeout);
            //if (result_str.CompareTo("SUCCESS") == 0) GlobalFunctionClass.PopupSuccess("ServoValve Setting Write Success");
            //else GlobalFunctionClass.PopupWarning("ServoValve Setting Write Fail(" + result_str + ")");
        }

        private void SVRSettingRead()
        {
            string read_step = string.Empty, read_time = string.Empty, read_range = string.Empty, read_timeout = string.Empty;
            string result_str = GlobalClass.Chamber[this.sel].sbc_client.ServoValveSettingRead(ref read_step, ref read_time, ref read_range, ref read_timeout);
            bool value_check = false;
            if (result_str.CompareTo("SUCCESS") == 0)
            {
                int step_val = 1, time_val = 1, timeout_val = 100;
                float range_val = 1;
                if (int.TryParse(read_step, out step_val) && (step_val <= 10 && step_val >= 1)) nbSvrStep.Value = step_val;
                else value_check = true;

                if (int.TryParse(read_time, out time_val) && (time_val <= 1000 && time_val >= 1)) nbSvrTime.Value = time_val;
                else value_check = true;

                if (float.TryParse(read_range, out range_val) && (range_val <= 100 && range_val >= 0)) tbSvrRange.Text = range_val.ToString("F2");
                else value_check = true;

                if (int.TryParse(read_timeout, out timeout_val) && (timeout_val <= 100000 && timeout_val >= 100)) nbSvrTimeout.Value = timeout_val;
                else value_check = true;

                if (value_check) GlobalFunctionClass.PopupWarning("ServoValve Setting Read Fail(Invalid read value)");
                else GlobalFunctionClass.PopupSuccess("ServoValve Setting Read Success");
            }
            else GlobalFunctionClass.PopupWarning("ServoValve Setting Read Fail(" + result_str + ")");
        }

        private void tbSvrRange_Validated(object sender, EventArgs e)
        {
            TextBox t = sender as TextBox;
            if (!float.TryParse(t.Text, out float value) || value > 100 || value < 0)
                t.Text = "1";
        }

        private void cbLeakage_CheckedChanged(object sender, EventArgs e)
        {
            if (cbLeakage.Checked)
            {
                tbLeakVacuValue.Enabled = true;
                tbLeakageRangeSMC.Enabled = true;
                tbLeakageCheckTimeSMC.Enabled = true;
                tbLeakageTimeoutSVR.Enabled = true;
                tbLeakageRangeSVR.Enabled = true;
            }
            else
            {
                tbLeakVacuValue.Enabled = false;
                tbLeakageRangeSMC.Enabled = false;
                tbLeakageCheckTimeSMC.Enabled = false;
                tbLeakageTimeoutSVR.Enabled = false;
                tbLeakageRangeSVR.Enabled = false;
            }
        }

        private void cbBlockage_CheckedChanged(object sender, EventArgs e)
        {
            if (cbBlockage.Checked)
            {
                tbBlockVacuValue.Enabled = true;
                tbBlockVacuUpper.Enabled = true;
                tbBlockVacuLower.Enabled = true;
                tbBlockCheckTime.Enabled = true;
            }
            else
            {
                tbBlockVacuValue.Enabled = false;
                tbBlockVacuUpper.Enabled = false;
                tbBlockVacuLower.Enabled = false;
                tbBlockCheckTime.Enabled = false;
            }
        }
    }
}
