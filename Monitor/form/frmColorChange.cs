using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.form
{
    public partial class frmColorChange : Form
    {
        private int dataType = 0;
        public frmColorChange(int index) // 0:realtime, 1:resultdata, 2:contactdata
        {
            InitializeComponent();
            dataType = index;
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

        private void frmColorChange_Load(object sender, EventArgs e)
        {
            if (dataType == (int)ColorChangeIndex.RealTime)
            {
                cbVolt.Checked = SettingInfoClass.Color_Volt_Use;
                cbCurr.Checked = SettingInfoClass.Color_Curr_Use;
                cbTemp.Checked = SettingInfoClass.Color_Temp_Use;

                Color color = ColorTranslator.FromHtml(SettingInfoClass.Color_VoltStart_Col);
                lbVoltMin.BackColor = color;
                tbVoltMin.Text = SettingInfoClass.Color_VoltMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_VoltMid_Col);
                lbVoltMid.BackColor = color;
                tbVoltMid.Text = SettingInfoClass.Color_VoltMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_VoltEnd_Col);
                lbVoltMax.BackColor = color;
                tbVoltMax.Text = SettingInfoClass.Color_VoltMax_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_CurrStart_Col);
                lbCurrMin.BackColor = color;
                tbCurrMin.Text = SettingInfoClass.Color_CurrMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_CurrMid_Col);
                lbCurrMid.BackColor = color;
                tbCurrMid.Text = SettingInfoClass.Color_CurrMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_CurrEnd_Col);
                lbCurrMax.BackColor = color;
                tbCurrMax.Text = SettingInfoClass.Color_CurrMax_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_TempStart_Col);
                lbTempMin.BackColor = color;
                tbTempMin.Text = SettingInfoClass.Color_TempMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_TempMid_Col);
                lbTempMid.BackColor = color;
                tbTempMid.Text = SettingInfoClass.Color_TempMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_TempEnd_Col);
                lbTempMax.BackColor = color;
                tbTempMax.Text = SettingInfoClass.Color_TempMax_Val.ToString("F1");
            }
            else if (dataType == (int)ColorChangeIndex.Result)
            {
                cbVolt.Checked = SettingInfoClass.Color_rVolt_Use;
                cbCurr.Checked = SettingInfoClass.Color_rCurr_Use;
                cbTemp.Checked = SettingInfoClass.Color_rTemp_Use;

                Color color = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltStart_Col);
                lbVoltMin.BackColor = color;
                tbVoltMin.Text = SettingInfoClass.Color_rVoltMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltMid_Col);
                lbVoltMid.BackColor = color;
                tbVoltMid.Text = SettingInfoClass.Color_rVoltMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltEnd_Col);
                lbVoltMax.BackColor = color;
                tbVoltMax.Text = SettingInfoClass.Color_rVoltMax_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrStart_Col);
                lbCurrMin.BackColor = color;
                tbCurrMin.Text = SettingInfoClass.Color_rCurrMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrMid_Col);
                lbCurrMid.BackColor = color;
                tbCurrMid.Text = SettingInfoClass.Color_rCurrMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrEnd_Col);
                lbCurrMax.BackColor = color;
                tbCurrMax.Text = SettingInfoClass.Color_rCurrMax_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempStart_Col);
                lbTempMin.BackColor = color;
                tbTempMin.Text = SettingInfoClass.Color_rTempMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempMid_Col);
                lbTempMid.BackColor = color;
                tbTempMid.Text = SettingInfoClass.Color_rTempMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempEnd_Col);
                lbTempMax.BackColor = color;
                tbTempMax.Text = SettingInfoClass.Color_rTempMax_Val.ToString("F1");
            }
            else
            {
                cbVolt.Checked = SettingInfoClass.Color_cVolt_Use;
                cbCurr.Checked = SettingInfoClass.Color_cCurr_Use;
                cbTemp.Checked = SettingInfoClass.Color_cTemp_Use;

                Color color = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltStart_Col);
                lbVoltMin.BackColor = color;
                tbVoltMin.Text = SettingInfoClass.Color_cVoltMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltMid_Col);
                lbVoltMid.BackColor = color;
                tbVoltMid.Text = SettingInfoClass.Color_cVoltMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltEnd_Col);
                lbVoltMax.BackColor = color;
                tbVoltMax.Text = SettingInfoClass.Color_cVoltMax_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrStart_Col);
                lbCurrMin.BackColor = color;
                tbCurrMin.Text = SettingInfoClass.Color_cCurrMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrMid_Col);
                lbCurrMid.BackColor = color;
                tbCurrMid.Text = SettingInfoClass.Color_cCurrMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrEnd_Col);
                lbCurrMax.BackColor = color;
                tbCurrMax.Text = SettingInfoClass.Color_cCurrMax_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempStart_Col);
                lbTempMin.BackColor = color;
                tbTempMin.Text = SettingInfoClass.Color_cTempMin_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempMid_Col);
                lbTempMid.BackColor = color;
                tbTempMid.Text = SettingInfoClass.Color_cTempMid_Val.ToString("F1");

                color = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempEnd_Col);
                lbTempMax.BackColor = color;
                tbTempMax.Text = SettingInfoClass.Color_cTempMax_Val.ToString("F1");
            }
            tableLayoutPanel5.Invalidate();
            tableLayoutPanel6.Invalidate();
            tableLayoutPanel7.Invalidate();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool IsValidHexColor(string hexColor)
        {
            // Hex 색상 형식 검사
            Regex regex = new Regex("^#(?:[0-9a-fA-F]{3}){1,2}$");
            return regex.IsMatch(hexColor);
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (dataType == (int)ColorChangeIndex.RealTime)
            {
                SettingInfoClass.Color_Volt_Use = cbVolt.Checked;
                SettingInfoClass.Color_Curr_Use = cbCurr.Checked;
                SettingInfoClass.Color_Temp_Use = cbTemp.Checked;

                double.TryParse(tbVoltMin.Text, out SettingInfoClass.Color_VoltMin_Val);
                double.TryParse(tbVoltMid.Text, out SettingInfoClass.Color_VoltMid_Val);
                double.TryParse(tbVoltMax.Text, out SettingInfoClass.Color_VoltMax_Val);

                double.TryParse(tbCurrMin.Text, out SettingInfoClass.Color_CurrMin_Val);
                double.TryParse(tbCurrMid.Text, out SettingInfoClass.Color_CurrMid_Val);
                double.TryParse(tbCurrMax.Text, out SettingInfoClass.Color_CurrMax_Val);

                double.TryParse(tbTempMin.Text, out SettingInfoClass.Color_TempMin_Val);
                double.TryParse(tbTempMid.Text, out SettingInfoClass.Color_TempMid_Val);
                double.TryParse(tbTempMax.Text, out SettingInfoClass.Color_TempMax_Val);

                IniClass.SetIniValue("MONITOR_COLOR", "VOLT_MIN_VAL", SettingInfoClass.Color_VoltMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "VOLT_MID_VAL", SettingInfoClass.Color_VoltMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "VOLT_MAX_VAL", SettingInfoClass.Color_VoltMax_Val.ToString("F1"), SettingInfoClass.IniPath);

                IniClass.SetIniValue("MONITOR_COLOR", "CURR_MIN_VAL", SettingInfoClass.Color_CurrMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "CURR_MID_VAL", SettingInfoClass.Color_CurrMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "CURR_MAX_VAL", SettingInfoClass.Color_CurrMax_Val.ToString("F1"), SettingInfoClass.IniPath);

                IniClass.SetIniValue("MONITOR_COLOR", "TEMP_MIN_VAL", SettingInfoClass.Color_TempMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "TEMP_MID_VAL", SettingInfoClass.Color_TempMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "TEMP_MAX_VAL", SettingInfoClass.Color_TempMax_Val.ToString("F1"), SettingInfoClass.IniPath);

                IniClass.SetIniValue("MONITOR_COLOR", "VOLT_START_COL", SettingInfoClass.Color_VoltStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "VOLT_MID_COL", SettingInfoClass.Color_VoltMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "VOLT_END_COL", SettingInfoClass.Color_VoltEnd_Col, SettingInfoClass.IniPath);

                IniClass.SetIniValue("MONITOR_COLOR", "CURR_START_COL", SettingInfoClass.Color_CurrStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "CURR_MID_COL", SettingInfoClass.Color_CurrMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "CURR_END_COL", SettingInfoClass.Color_CurrEnd_Col, SettingInfoClass.IniPath);

                IniClass.SetIniValue("MONITOR_COLOR", "TEMP_START_COL", SettingInfoClass.Color_TempStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "TEMP_MID_COL", SettingInfoClass.Color_TempMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "TEMP_END_COL", SettingInfoClass.Color_TempEnd_Col, SettingInfoClass.IniPath);

                IniClass.SetIniValue("MONITOR_COLOR", "VOLT_ENABLE", SettingInfoClass.Color_Volt_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "CURR_ENABLE", SettingInfoClass.Color_Curr_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
                IniClass.SetIniValue("MONITOR_COLOR", "TEMP_ENABLE", SettingInfoClass.Color_Temp_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }
            else if (dataType == (int)ColorChangeIndex.Result)
            {
                SettingInfoClass.Color_rVolt_Use = cbVolt.Checked;
                SettingInfoClass.Color_rCurr_Use = cbCurr.Checked;
                SettingInfoClass.Color_rTemp_Use = cbTemp.Checked;

                double.TryParse(tbVoltMin.Text, out SettingInfoClass.Color_rVoltMin_Val);
                double.TryParse(tbVoltMid.Text, out SettingInfoClass.Color_rVoltMid_Val);
                double.TryParse(tbVoltMax.Text, out SettingInfoClass.Color_rVoltMax_Val);

                double.TryParse(tbCurrMin.Text, out SettingInfoClass.Color_rCurrMin_Val);
                double.TryParse(tbCurrMid.Text, out SettingInfoClass.Color_rCurrMid_Val);
                double.TryParse(tbCurrMax.Text, out SettingInfoClass.Color_rCurrMax_Val);

                double.TryParse(tbTempMin.Text, out SettingInfoClass.Color_rTempMin_Val);
                double.TryParse(tbTempMid.Text, out SettingInfoClass.Color_rTempMid_Val);
                double.TryParse(tbTempMax.Text, out SettingInfoClass.Color_rTempMax_Val);

                IniClass.SetIniValue("RESULT_COLOR", "VOLT_MIN_VAL", SettingInfoClass.Color_rVoltMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "VOLT_MID_VAL", SettingInfoClass.Color_rVoltMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "VOLT_MAX_VAL", SettingInfoClass.Color_rVoltMax_Val.ToString("F1"), SettingInfoClass.IniPath);

                IniClass.SetIniValue("RESULT_COLOR", "CURR_MIN_VAL", SettingInfoClass.Color_rCurrMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "CURR_MID_VAL", SettingInfoClass.Color_rCurrMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "CURR_MAX_VAL", SettingInfoClass.Color_rCurrMax_Val.ToString("F1"), SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("RESULT_COLOR", "TEMP_MIN_VAL", SettingInfoClass.Color_rTempMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "TEMP_MID_VAL", SettingInfoClass.Color_rTempMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "TEMP_MAX_VAL", SettingInfoClass.Color_rTempMax_Val.ToString("F1"), SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("RESULT_COLOR", "VOLT_START_COL", SettingInfoClass.Color_rVoltStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "VOLT_MID_COL", SettingInfoClass.Color_rVoltMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "VOLT_END_COL", SettingInfoClass.Color_rVoltEnd_Col, SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("RESULT_COLOR", "CURR_START_COL", SettingInfoClass.Color_rCurrStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "CURR_MID_COL", SettingInfoClass.Color_rCurrMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "CURR_END_COL", SettingInfoClass.Color_rCurrEnd_Col, SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("RESULT_COLOR", "TEMP_START_COL", SettingInfoClass.Color_rTempStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "TEMP_MID_COL", SettingInfoClass.Color_rTempMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "TEMP_END_COL", SettingInfoClass.Color_rTempEnd_Col, SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("RESULT_COLOR", "VOLT_ENABLE", SettingInfoClass.Color_rVolt_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "CURR_ENABLE", SettingInfoClass.Color_rCurr_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
                IniClass.SetIniValue("RESULT_COLOR", "TEMP_ENABLE", SettingInfoClass.Color_rTemp_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }
            else
            {
                SettingInfoClass.Color_cVolt_Use = cbVolt.Checked;
                SettingInfoClass.Color_cCurr_Use = cbCurr.Checked;
                SettingInfoClass.Color_cTemp_Use = cbTemp.Checked;

                double.TryParse(tbVoltMin.Text, out SettingInfoClass.Color_cVoltMin_Val);
                double.TryParse(tbVoltMid.Text, out SettingInfoClass.Color_cVoltMid_Val);
                double.TryParse(tbVoltMax.Text, out SettingInfoClass.Color_cVoltMax_Val);

                double.TryParse(tbCurrMin.Text, out SettingInfoClass.Color_cCurrMin_Val);
                double.TryParse(tbCurrMid.Text, out SettingInfoClass.Color_cCurrMid_Val);
                double.TryParse(tbCurrMax.Text, out SettingInfoClass.Color_cCurrMax_Val);

                double.TryParse(tbTempMin.Text, out SettingInfoClass.Color_cTempMin_Val);
                double.TryParse(tbTempMid.Text, out SettingInfoClass.Color_cTempMid_Val);
                double.TryParse(tbTempMax.Text, out SettingInfoClass.Color_cTempMax_Val);

                IniClass.SetIniValue("CONTACT_COLOR", "VOLT_MIN_VAL", SettingInfoClass.Color_cVoltMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "VOLT_MID_VAL", SettingInfoClass.Color_cVoltMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "VOLT_MAX_VAL", SettingInfoClass.Color_cVoltMax_Val.ToString("F1"), SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("CONTACT_COLOR", "CURR_MIN_VAL", SettingInfoClass.Color_cCurrMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "CURR_MID_VAL", SettingInfoClass.Color_cCurrMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "CURR_MAX_VAL", SettingInfoClass.Color_cCurrMax_Val.ToString("F1"), SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("CONTACT_COLOR", "TEMP_MIN_VAL", SettingInfoClass.Color_cTempMin_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "TEMP_MID_VAL", SettingInfoClass.Color_cTempMid_Val.ToString("F1"), SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "TEMP_MAX_VAL", SettingInfoClass.Color_cTempMax_Val.ToString("F1"), SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("CONTACT_COLOR", "VOLT_START_COL", SettingInfoClass.Color_cVoltStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "VOLT_MID_COL", SettingInfoClass.Color_cVoltMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "VOLT_END_COL", SettingInfoClass.Color_cVoltEnd_Col, SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("CONTACT_COLOR", "CURR_START_COL", SettingInfoClass.Color_cCurrStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "CURR_MID_COL", SettingInfoClass.Color_cCurrMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "CURR_END_COL", SettingInfoClass.Color_cCurrEnd_Col, SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("CONTACT_COLOR", "TEMP_START_COL", SettingInfoClass.Color_cTempStart_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "TEMP_MID_COL", SettingInfoClass.Color_cTempMid_Col, SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "TEMP_END_COL", SettingInfoClass.Color_cTempEnd_Col, SettingInfoClass.IniPath);
                                      
                IniClass.SetIniValue("CONTACT_COLOR", "VOLT_ENABLE", SettingInfoClass.Color_cVolt_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "CURR_ENABLE", SettingInfoClass.Color_cCurr_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
                IniClass.SetIniValue("CONTACT_COLOR", "TEMP_ENABLE", SettingInfoClass.Color_cTemp_Use ? "USE" : "UNUSE", SettingInfoClass.IniPath);
            }
            frmMessage fm = new frmMessage("Successfully applied.");
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.ShowDialog();
            fm.Dispose();
            fm = null;
        }

        private void btnDefaultSet_Click(object sender, EventArgs e)
        {
            if (dataType == (int)ColorChangeIndex.RealTime)
            {
                cbVolt.Checked = SettingInfoClass.Color_Volt_Use;
                cbCurr.Checked = SettingInfoClass.Color_Curr_Use;
                cbTemp.Checked = SettingInfoClass.Color_Temp_Use;

                Color color = ColorTranslator.FromHtml(GlobalClass.Color_VoltStart_Col);
                lbVoltMin.BackColor = color;
                tbVoltMin.Text = GlobalClass.Color_VoltMin_Val.ToString("F1");
                SettingInfoClass.Color_VoltStart_Col = GlobalClass.Color_VoltStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_VoltMid_Col);
                lbVoltMid.BackColor = color;
                tbVoltMid.Text = GlobalClass.Color_VoltMid_Val.ToString("F1");
                SettingInfoClass.Color_VoltMid_Col = GlobalClass.Color_VoltMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_VoltEnd_Col);
                lbVoltMax.BackColor = color;
                tbVoltMax.Text = GlobalClass.Color_VoltMax_Val.ToString("F1");
                SettingInfoClass.Color_VoltEnd_Col = GlobalClass.Color_VoltEnd_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrStart_Col);
                lbCurrMin.BackColor = color;
                tbCurrMin.Text = GlobalClass.Color_CurrMin_Val.ToString("F1");
                SettingInfoClass.Color_CurrStart_Col = GlobalClass.Color_CurrStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrMid_Col);
                lbCurrMid.BackColor = color;
                tbCurrMid.Text = GlobalClass.Color_CurrMid_Val.ToString("F1");
                SettingInfoClass.Color_CurrMid_Col = GlobalClass.Color_CurrMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrEnd_Col);
                lbCurrMax.BackColor = color;
                tbCurrMax.Text = GlobalClass.Color_CurrMax_Val.ToString("F1");
                SettingInfoClass.Color_CurrEnd_Col = GlobalClass.Color_CurrEnd_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempStart_Col);
                lbTempMin.BackColor = color;
                tbTempMin.Text = GlobalClass.Color_TempMin_Val.ToString("F1");
                SettingInfoClass.Color_TempStart_Col = GlobalClass.Color_TempStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempMid_Col);
                lbTempMid.BackColor = color;
                tbTempMid.Text = GlobalClass.Color_TempMid_Val.ToString("F1");
                SettingInfoClass.Color_TempMid_Col = GlobalClass.Color_TempMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempEnd_Col);
                lbTempMax.BackColor = color;
                tbTempMax.Text = GlobalClass.Color_TempMax_Val.ToString("F1");
                SettingInfoClass.Color_TempEnd_Col = GlobalClass.Color_TempEnd_Col;
            }
            else if (dataType == (int)ColorChangeIndex.Result)
            {
                cbVolt.Checked = SettingInfoClass.Color_rVolt_Use;
                cbCurr.Checked = SettingInfoClass.Color_rCurr_Use;
                cbTemp.Checked = SettingInfoClass.Color_rTemp_Use;

                Color color = ColorTranslator.FromHtml(GlobalClass.Color_VoltStart_Col);
                lbVoltMin.BackColor = color;
                tbVoltMin.Text = GlobalClass.Color_VoltMin_Val.ToString("F1");
                SettingInfoClass.Color_rVoltStart_Col = GlobalClass.Color_VoltStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_VoltMid_Col);
                lbVoltMid.BackColor = color;
                tbVoltMid.Text = GlobalClass.Color_VoltMid_Val.ToString("F1");
                SettingInfoClass.Color_rVoltMid_Col = GlobalClass.Color_VoltMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_VoltEnd_Col);
                lbVoltMax.BackColor = color;
                tbVoltMax.Text = GlobalClass.Color_VoltMax_Val.ToString("F1");
                SettingInfoClass.Color_rVoltEnd_Col = GlobalClass.Color_VoltEnd_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrStart_Col);
                lbCurrMin.BackColor = color;
                tbCurrMin.Text = GlobalClass.Color_CurrMin_Val.ToString("F1");
                SettingInfoClass.Color_rCurrStart_Col = GlobalClass.Color_CurrStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrMid_Col);
                lbCurrMid.BackColor = color;
                tbCurrMid.Text = GlobalClass.Color_CurrMid_Val.ToString("F1");
                SettingInfoClass.Color_rCurrMid_Col = GlobalClass.Color_CurrMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrEnd_Col);
                lbCurrMax.BackColor = color;
                tbCurrMax.Text = GlobalClass.Color_CurrMax_Val.ToString("F1");
                SettingInfoClass.Color_rCurrEnd_Col = GlobalClass.Color_CurrEnd_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempStart_Col);
                lbTempMin.BackColor = color;
                tbTempMin.Text = GlobalClass.Color_TempMin_Val.ToString("F1");
                SettingInfoClass.Color_rTempStart_Col = GlobalClass.Color_TempStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempMid_Col);
                lbTempMid.BackColor = color;
                tbTempMid.Text = GlobalClass.Color_TempMid_Val.ToString("F1");
                SettingInfoClass.Color_rTempMid_Col = GlobalClass.Color_TempMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempEnd_Col);
                lbTempMax.BackColor = color;
                tbTempMax.Text = GlobalClass.Color_TempMax_Val.ToString("F1");
                SettingInfoClass.Color_rTempEnd_Col = GlobalClass.Color_TempEnd_Col;
            }
            else
            {
                cbVolt.Checked = SettingInfoClass.Color_cVolt_Use;
                cbCurr.Checked = SettingInfoClass.Color_cCurr_Use;
                cbTemp.Checked = SettingInfoClass.Color_cTemp_Use;

                Color color = ColorTranslator.FromHtml(GlobalClass.Color_VoltStart_Col);
                lbVoltMin.BackColor = color;
                tbVoltMin.Text = GlobalClass.Color_VoltMin_Val.ToString("F1");
                SettingInfoClass.Color_cVoltStart_Col = GlobalClass.Color_VoltStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_VoltMid_Col);
                lbVoltMid.BackColor = color;
                tbVoltMid.Text = GlobalClass.Color_VoltMid_Val.ToString("F1");
                SettingInfoClass.Color_cVoltMid_Col = GlobalClass.Color_VoltMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_VoltEnd_Col);
                lbVoltMax.BackColor = color;
                tbVoltMax.Text = GlobalClass.Color_VoltMax_Val.ToString("F1");
                SettingInfoClass.Color_cVoltEnd_Col = GlobalClass.Color_VoltEnd_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrStart_Col);
                lbCurrMin.BackColor = color;
                tbCurrMin.Text = GlobalClass.Color_CurrMin_Val.ToString("F1");
                SettingInfoClass.Color_cCurrStart_Col = GlobalClass.Color_CurrStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrMid_Col);
                lbCurrMid.BackColor = color;
                tbCurrMid.Text = GlobalClass.Color_CurrMid_Val.ToString("F1");
                SettingInfoClass.Color_cCurrMid_Col = GlobalClass.Color_CurrMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_CurrEnd_Col);
                lbCurrMax.BackColor = color;
                tbCurrMax.Text = GlobalClass.Color_CurrMax_Val.ToString("F1");
                SettingInfoClass.Color_cCurrEnd_Col = GlobalClass.Color_CurrEnd_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempStart_Col);
                lbTempMin.BackColor = color;
                tbTempMin.Text = GlobalClass.Color_TempMin_Val.ToString("F1");
                SettingInfoClass.Color_cTempStart_Col = GlobalClass.Color_TempStart_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempMid_Col);
                lbTempMid.BackColor = color;
                tbTempMid.Text = GlobalClass.Color_TempMid_Val.ToString("F1");
                SettingInfoClass.Color_cTempMid_Col = GlobalClass.Color_TempMid_Col;

                color = ColorTranslator.FromHtml(GlobalClass.Color_TempEnd_Col);
                lbTempMax.BackColor = color;
                tbTempMax.Text = GlobalClass.Color_TempMax_Val.ToString("F1");
                SettingInfoClass.Color_cTempEnd_Col = GlobalClass.Color_TempEnd_Col;
            }
            tableLayoutPanel5.Invalidate();
            tableLayoutPanel6.Invalidate();
            tableLayoutPanel7.Invalidate();
        }

        public string ColorToHexString(Color color)
        {
            return "#" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = tableLayoutPanel5.ClientRectangle;
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, 0f))
            {
                string startCol_stt = string.Empty;
                string midCol_stt = string.Empty;
                string endCol_stt = string.Empty;
                if (dataType == (int)ColorChangeIndex.RealTime)
                {
                    startCol_stt = SettingInfoClass.Color_VoltStart_Col;
                    midCol_stt = SettingInfoClass.Color_VoltMid_Col;
                    endCol_stt = SettingInfoClass.Color_VoltEnd_Col;
                }
                else if (dataType == (int)ColorChangeIndex.Result)
                {
                    startCol_stt = SettingInfoClass.Color_rVoltStart_Col;
                    midCol_stt = SettingInfoClass.Color_rVoltMid_Col;
                    endCol_stt = SettingInfoClass.Color_rVoltEnd_Col;
                }
                else
                {
                    startCol_stt = SettingInfoClass.Color_cVoltStart_Col;
                    midCol_stt = SettingInfoClass.Color_cVoltMid_Col;
                    endCol_stt = SettingInfoClass.Color_cVoltEnd_Col;
                }
                
                if (IsValidHexColor(startCol_stt) && IsValidHexColor(midCol_stt) && IsValidHexColor(endCol_stt))
                {
                    Color startCol = ColorTranslator.FromHtml(startCol_stt);
                    Color midCol = ColorTranslator.FromHtml(midCol_stt);
                    Color endCol = ColorTranslator.FromHtml(endCol_stt);

                    Color c1 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0);
                    Color c2 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.14);
                    Color c3 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.28);
                    Color c4 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.42);
                    Color c5 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.48);
                    Color c6 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.6);
                    Color c7 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.73);
                    Color c8 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.85);
                    Color c9 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 1);

                    ColorBlend cb = new ColorBlend();
                    cb.Positions = new[] { 0, 0.14f, 0.28f, 0.42f, 0.48f, 0.60f, 0.73f, 0.85f, 1 };
                    cb.Colors = new[] { c1, c2, c3, c4, c5, c6, c7, c8, c9 };

                    brush.InterpolationColors = cb;
                    e.Graphics.FillRectangle(brush, rect);

                    // 경계를 그리기 위한 펜 생성
                    using (Pen pen = new Pen(Color.Black))
                    {
                        e.Graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                    }
                }
            }
        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = tableLayoutPanel6.ClientRectangle;
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, 0f))
            {
                string startCol_stt = string.Empty;
                string midCol_stt = string.Empty;
                string endCol_stt = string.Empty;
                if (dataType == (int)ColorChangeIndex.RealTime)
                {
                    startCol_stt = SettingInfoClass.Color_CurrStart_Col;
                    midCol_stt = SettingInfoClass.Color_CurrMid_Col;
                    endCol_stt = SettingInfoClass.Color_CurrEnd_Col;
                }
                else if (dataType == (int)ColorChangeIndex.Result)
                {
                    startCol_stt = SettingInfoClass.Color_rCurrStart_Col;
                    midCol_stt = SettingInfoClass.Color_rCurrMid_Col;
                    endCol_stt = SettingInfoClass.Color_rCurrEnd_Col;
                }
                else
                {
                    startCol_stt = SettingInfoClass.Color_cCurrStart_Col;
                    midCol_stt = SettingInfoClass.Color_cCurrMid_Col;
                    endCol_stt = SettingInfoClass.Color_cCurrEnd_Col;
                }

                if (IsValidHexColor(startCol_stt) && IsValidHexColor(midCol_stt) && IsValidHexColor(endCol_stt))
                {
                    Color startCol = ColorTranslator.FromHtml(startCol_stt);
                    Color midCol = ColorTranslator.FromHtml(midCol_stt);
                    Color endCol = ColorTranslator.FromHtml(endCol_stt);

                    Color c1 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0);
                    Color c2 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.14);
                    Color c3 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.28);
                    Color c4 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.42);
                    Color c5 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.48);
                    Color c6 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.6);
                    Color c7 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.73);
                    Color c8 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.85);
                    Color c9 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 1);

                    ColorBlend cb = new ColorBlend();
                    cb.Positions = new[] { 0, 0.14f, 0.28f, 0.42f, 0.48f, 0.60f, 0.73f, 0.85f, 1 };
                    cb.Colors = new[] { c1, c2, c3, c4, c5, c6, c7, c8, c9 };

                    brush.InterpolationColors = cb;
                    e.Graphics.FillRectangle(brush, rect);

                    // 경계를 그리기 위한 펜 생성
                    using (Pen pen = new Pen(Color.Black))
                    {
                        e.Graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                    }
                }
            }
        }

        private void tableLayoutPanel7_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = tableLayoutPanel7.ClientRectangle;
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, 0f))
            {
                string startCol_stt = string.Empty;
                string midCol_stt = string.Empty;
                string endCol_stt = string.Empty;
                if (dataType == (int)ColorChangeIndex.RealTime)
                {
                    startCol_stt = SettingInfoClass.Color_TempStart_Col;
                    midCol_stt = SettingInfoClass.Color_TempMid_Col;
                    endCol_stt = SettingInfoClass.Color_TempEnd_Col;
                }
                else if (dataType == (int)ColorChangeIndex.Result)
                {
                    startCol_stt = SettingInfoClass.Color_rTempStart_Col;
                    midCol_stt = SettingInfoClass.Color_rTempMid_Col;
                    endCol_stt = SettingInfoClass.Color_rTempEnd_Col;
                }
                else
                {
                    startCol_stt = SettingInfoClass.Color_cTempStart_Col;
                    midCol_stt = SettingInfoClass.Color_cTempMid_Col;
                    endCol_stt = SettingInfoClass.Color_cTempEnd_Col;
                }

                if (IsValidHexColor(startCol_stt) && IsValidHexColor(midCol_stt) && IsValidHexColor(endCol_stt))
                {
                    Color startCol = ColorTranslator.FromHtml(startCol_stt);
                    Color midCol = ColorTranslator.FromHtml(midCol_stt);
                    Color endCol = ColorTranslator.FromHtml(endCol_stt);

                    Color c1 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0);
                    Color c2 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.14);
                    Color c3 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.28);
                    Color c4 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.42);
                    Color c5 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.48);
                    Color c6 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.6);
                    Color c7 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.73);
                    Color c8 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 0.85);
                    Color c9 = GlobalFunctionClass.InterpolateBetweenThreeColors(false, 0, 0, 0, 0, startCol, midCol, endCol, 1);

                    ColorBlend cb = new ColorBlend();
                    cb.Positions = new[] { 0, 0.14f, 0.28f, 0.42f, 0.48f, 0.60f, 0.73f, 0.85f, 1 };
                    cb.Colors = new[] { c1, c2, c3, c4, c5, c6, c7, c8, c9 };

                    brush.InterpolationColors = cb;
                    e.Graphics.FillRectangle(brush, rect);

                    // 경계를 그리기 위한 펜 생성
                    using (Pen pen = new Pen(Color.Black))
                    {
                        e.Graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                    }
                }
            }
        }

        private void ColorSet_Click(object sender, EventArgs e)
        {
            Label lb = sender as Label;

            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                Color ret = cd.Color;
                lb.BackColor = cd.Color;

                switch (lb.Name)
                {
                    case nameof(lbVoltMin):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_VoltStart_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rVoltStart_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cVoltStart_Col = ColorToHexString(ret);
                        tableLayoutPanel5.Invalidate();
                        break;
                    case nameof(lbVoltMid):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_VoltMid_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rVoltMid_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cVoltMid_Col = ColorToHexString(ret);
                        tableLayoutPanel5.Invalidate();
                        break;
                    case nameof(lbVoltMax):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_VoltEnd_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rVoltEnd_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cVoltEnd_Col = ColorToHexString(ret);
                        tableLayoutPanel5.Invalidate();
                        break;
                    case nameof(lbCurrMin):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_CurrStart_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rCurrStart_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cCurrStart_Col = ColorToHexString(ret);
                        tableLayoutPanel6.Invalidate();
                        break;
                    case nameof(lbCurrMid):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_CurrMid_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rCurrMid_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cCurrMid_Col = ColorToHexString(ret);
                        tableLayoutPanel6.Invalidate();
                        break;
                    case nameof(lbCurrMax):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_CurrEnd_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rCurrEnd_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cCurrEnd_Col = ColorToHexString(ret);
                        tableLayoutPanel6.Invalidate();
                        break;
                    case nameof(lbTempMin):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_TempStart_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rTempStart_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cTempStart_Col = ColorToHexString(ret);
                        tableLayoutPanel7.Invalidate();
                        break;
                    case nameof(lbTempMid):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_TempMid_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rTempMid_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cTempMid_Col = ColorToHexString(ret);
                        tableLayoutPanel7.Invalidate();
                        break;
                    case nameof(lbTempMax):
                        if (dataType == (int)ColorChangeIndex.RealTime) SettingInfoClass.Color_TempEnd_Col = ColorToHexString(ret);
                        else if (dataType == (int)ColorChangeIndex.Result) SettingInfoClass.Color_rTempEnd_Col = ColorToHexString(ret);
                        else SettingInfoClass.Color_cTempEnd_Col = ColorToHexString(ret);
                        tableLayoutPanel7.Invalidate();
                        break;
                }
            }
        }
    }
}
