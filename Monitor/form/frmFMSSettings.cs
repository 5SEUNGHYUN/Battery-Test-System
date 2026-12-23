using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Monitor.form;
using Monitor.userclass;

namespace Monitor
{
    // 보통 서버는 로컬 , client를 해당 target ip로 설정
    public partial class frmFMSSettings : Form
    {
        private bool change = false;
        public bool Change()
        {
            return change;
        }

        public frmFMSSettings()
        {
            InitializeComponent();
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

        private void frmFMSSettings_Load(object sender, EventArgs e)
        {
            if (cbSendInterval.Items.Contains(SettingInfoClass.FMS_SEND_INTERVAL))
                cbSendInterval.SelectedIndex = cbSendInterval.Items.IndexOf(SettingInfoClass.FMS_SEND_INTERVAL);
            else cbSendInterval.SelectedIndex = 0;

            //tbFMSServerUrl.Text = SettingInfoClass.FMS_SERVER_URL;
            tbFMSServerPort.Text = SettingInfoClass.FMS_SERVER_PORT;

            tbFMSClientUrl.Text = SettingInfoClass.FMS_CLIENT_URL;
            tbFMSClientPort.Text = SettingInfoClass.FMS_CLIENT_PORT;

            //tbMESServerUrl.Text = SettingInfoClass.MES_SERVER_URL;
            tbMESServerPort.Text = SettingInfoClass.MES_SERVER_PORT;

            tbMESClientUrl.Text = SettingInfoClass.MES_CLIENT_URL;
            tbMESClientPort.Text = SettingInfoClass.MES_CLIENT_PORT;

            cbFMSEnable.Checked = SettingInfoClass.FMS_ENABLE;
            cbMESEnable.Checked = SettingInfoClass.MES_ENABLE;

            tbFMSPingInterval.Text = SettingInfoClass.FMS_Ping_Interval.ToString();

            tbMESHealthInterval.Text = SettingInfoClass.MES_Health_Interval.ToString();
            tbMESPingInterval.Text = SettingInfoClass.MES_Ping_Interval.ToString();
            tbMESSendFBS.Text = SettingInfoClass.MES_Sender_FBS;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //SettingInfoClass.FMS_SERVER_URL = tbFMSServerUrl.Text;
            SettingInfoClass.FMS_SERVER_PORT = tbFMSServerPort.Text;

            SettingInfoClass.FMS_CLIENT_URL = tbFMSClientUrl.Text;
            SettingInfoClass.FMS_CLIENT_PORT = tbFMSClientPort.Text;

            //SettingInfoClass.MES_SERVER_URL = tbMESServerUrl.Text;
            SettingInfoClass.MES_SERVER_PORT = tbMESServerPort.Text;

            SettingInfoClass.MES_CLIENT_URL = tbMESClientUrl.Text;
            SettingInfoClass.MES_CLIENT_PORT = tbMESClientPort.Text;

            SettingInfoClass.FMS_SEND_INTERVAL = int.Parse(cbSendInterval.SelectedItem.ToString());

            SettingInfoClass.FMS_ENABLE = cbFMSEnable.Checked;
            SettingInfoClass.MES_ENABLE = cbMESEnable.Checked;

            bool ret = false;
            SettingInfoClass.MES_Sender_FBS = tbMESSendFBS.Text;
            ret |= int.TryParse(tbMESHealthInterval.Text, out SettingInfoClass.MES_Health_Interval);
            ret |= int.TryParse(tbMESPingInterval.Text, out SettingInfoClass.MES_Ping_Interval);
            ret |= int.TryParse(tbFMSPingInterval.Text, out SettingInfoClass.FMS_Ping_Interval);
            ret |= int.TryParse(tbFMSTrayStarvationInterval.Text, out SettingInfoClass.FMS_Tray_Starvation_Interval);
            ret |= int.TryParse(tbFMSTrayBlockedInterval.Text, out SettingInfoClass.FMS_Tray_Blocked_Interval);

            IniClass.SetIniValue("INFO", "FMS_ENABLE", SettingInfoClass.FMS_ENABLE ? "USE" : "UNUSE", SettingInfoClass.MESIniPath);
            //IniClass.SetIniValue("INFO", "FMS_SERVER_URL", SettingInfoClass.FMS_SERVER_URL, SettingInfoClass.MESIniPath);
            IniClass.SetIniValue("INFO", "FMS_SERVER_PORT", SettingInfoClass.FMS_SERVER_PORT, SettingInfoClass.MESIniPath);

            IniClass.SetIniValue("INFO", "FMS_CLIENT_URL", SettingInfoClass.FMS_CLIENT_URL, SettingInfoClass.MESIniPath);
            IniClass.SetIniValue("INFO", "FMS_CLIENT_PORT", SettingInfoClass.FMS_CLIENT_PORT, SettingInfoClass.MESIniPath);

            IniClass.SetIniValue("INFO", "FMS_SEND_INTERVAL", SettingInfoClass.FMS_SEND_INTERVAL.ToString(), SettingInfoClass.MESIniPath);
            IniClass.SetIniValue("INFO", "FMS_PING_INTERVAL", SettingInfoClass.FMS_Ping_Interval.ToString(), SettingInfoClass.MESIniPath);

            IniClass.SetIniValue("INFO", "MES_ENABLE", SettingInfoClass.MES_ENABLE ? "USE" : "UNUSE", SettingInfoClass.MESIniPath);
            //IniClass.SetIniValue("INFO", "MES_SERVER_URL", SettingInfoClass.MES_SERVER_URL, SettingInfoClass.MESIniPath);
            IniClass.SetIniValue("INFO", "MES_SERVER_PORT", SettingInfoClass.MES_SERVER_PORT, SettingInfoClass.MESIniPath);

            IniClass.SetIniValue("INFO", "MES_CLIENT_URL", SettingInfoClass.MES_CLIENT_URL, SettingInfoClass.MESIniPath);
            IniClass.SetIniValue("INFO", "MES_CLIENT_PORT", SettingInfoClass.MES_CLIENT_PORT, SettingInfoClass.MESIniPath);

            // 23.12.10 MES timeout 관련 세팅 추가
            IniClass.SetIniValue("INFO", "MES_HEALTH_INTERVAL", SettingInfoClass.MES_Health_Interval.ToString(), SettingInfoClass.MESIniPath);
            IniClass.SetIniValue("INFO", "MES_PING_INTERVAL", SettingInfoClass.MES_Ping_Interval.ToString(), SettingInfoClass.MESIniPath);
            IniClass.SetIniValue("INFO", "MES_SENDER_FBS", SettingInfoClass.MES_Sender_FBS, SettingInfoClass.MESIniPath);

            if (!ret)
            {
                frmMessage fm = new frmMessage("Failed to set the MES time. Please enter a number in the input field.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }

            // FMS 재접속 필요, 사양서 참고 - 연결 끊지 않고 변경?
            change = true;
        }
    }
}
