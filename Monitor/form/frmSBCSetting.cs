using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.form
{
    public partial class frmSBCSetting : Form
    {
        string ip = string.Empty;
        public frmSBCSetting(string ip)
        {
            InitializeComponent();
            this.ip = ip;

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

        private void LoadUserConfig(string address)
        {

            try
            {
                // local copy
                string srcurl = @"ftp://" + address + @"/run/media/mmcblk0p2/app/bin/UserConfig.txt";
                string destpath = SettingInfoClass.BinPath + "UserConfig.txt";

                FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(srcurl);
                ftpRequest.Credentials = new NetworkCredential("ensis", "ensis");
                ftpRequest.Method = WebRequestMethods.Ftp.DownloadFile;

                using (Stream ftpStream = ftpRequest.GetResponse().GetResponseStream())
                {
                    using (Stream fileStream = File.Create(destpath))
                    {
                        byte[] buffer = new byte[10240];
                        int bytesRead;
                        while ((bytesRead = ftpStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fileStream.Write(buffer, 0, bytesRead);
                        }
                    }
                }

                // file 검사
                if (!File.Exists(destpath)) throw new Exception("File not found");

                using (StreamReader reader = new StreamReader(destpath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parsedResult = line.Split(':');
                        if (parsedResult.Length > 1)
                        {
                            int ret = 0;

                            var data = parsedResult[1].Trim();
                            switch (parsedResult[0].Trim())
                            {
                                case "device_tcpclient_used":
                                    if (int.TryParse(data, out ret))
                                        cbPLC.Checked = (ret > 0 ? true : false);
                                    break;
                                case "device_tcpserver_used":
                                    if (int.TryParse(data, out ret))
                                        cbMonitor.Checked = (ret > 0 ? true : false);
                                    break;
                                case "device_serial_used":
                                    break;
                                case "device_opcuaserver_used":
                                    if (int.TryParse(data, out ret))
                                        cbMESOpcua.Checked = (ret > 0 ? true : false);
                                    break;
                                case "device_hv_auto_reset_used":
                                    if (int.TryParse(data, out ret))
                                        cbHVAutoReset.Checked = (ret > 0 ? true : false);
                                    break;
                                case "device_svr_used":
                                    if (int.TryParse(data, out ret))
                                        cbServoValve.Checked = (ret > 0 ? true : false);
                                    break;
                                case "device_mnt_mqtt_used":
                                    if (int.TryParse(data, out ret))
                                        cbMonitor.Checked = (ret > 0 ? true : false);
                                    break;
                                case "device_mes_mqtt_used":
                                    if (int.TryParse(data, out ret))
                                        cbMESMqtt.Checked = (ret > 0 ? true : false);
                                    break;
                                case "port_mqtt_broker_mnt":
                                    tbMonitorPortReal.Text = data;
                                    break;
                                case "port_mqtt_broker_mes":
                                    tbMESMqttPort.Text = data;
                                    break;
                                case "ip_mqtt_broker_mnt":
                                    tbMonitorIP.Text = data;
                                    break;
                                case "ip_mqtt_broker_mes":
                                    tbMESMqttIp.Text = data;
                                    break;
                                case "bay_id":
                                    tbBay.Text = data;
                                    break;
                                case "floor_id":
                                    tbFloor.Text = data;
                                    break;
                                case "app_key":
                                    tbFBS.Text = data;
                                    break;
                                case "device_tcpclient":
                                    tbPLCIp.Text = data;
                                    break;
                                case "port_tcpserver":
                                    tbMonitorPortCommand.Text = data;
                                    break;
                                case "opcua_server_port":
                                    tbMESOpcuaPort.Text = data;
                                    break;
                                case "opcua_nodeset":
                                    tbNodeSet.Text = data;
                                    break;
                                case "timezone":
                                    cbTimezone.SelectedItem = data;
                                    break;
                                case "dhcp0":
                                    if(int.TryParse(data, out ret))
                                        cbEth0Dhcp.Checked = (ret > 0 ? true : false);
                                    break;
                                case "mac0":
                                    {
                                        string mac = string.Empty;
                                        for (int i = 1; i < parsedResult.Length; i++)
                                            mac += parsedResult[i].Trim() + ":";
                                        tbEth0MAC.Text = mac.Remove(mac.Length - 1, 1);
                                    }
                                    break;
                                case "ip0":
                                    tbEth0Ip.Text = data;
                                    break;
                                case "netmask0":
                                    tbEth0Netmask.Text = data;
                                    break;
                                case "gw0":
                                    tbEth0Gateway.Text = data;
                                    break;
                                case "dhcp1":
                                    if (int.TryParse(data, out ret))
                                        cbEth1Dhcp.Checked = (ret > 0 ? true : false);
                                    break;
                                case "mac1":
                                    {
                                        string mac = string.Empty;
                                        for (int i = 1; i < parsedResult.Length; i++)
                                            mac += parsedResult[i].Trim() + ":";
                                        tbEth1MAC.Text = mac.Remove(mac.Length - 1, 1);
                                    }
                                    break;
                                case "ip1":
                                    tbEth1Ip.Text = data;
                                    break;
                                case "netmask1":
                                    tbEth1Netmask.Text = data;
                                    break;
                                case "gw1":
                                    tbEth1Gateway.Text = data;
                                    break;
                                case "status_reporting_time_interval":
                                    tbReportingTimeInterval.Text= parsedResult[1].Trim();
                                    break;
                                case "status_mes_reporting_time_interval":
                                    tbMESReportingTimeInterval.Text = parsedResult[1].Trim();
                                    break;
                                case "device_lv_reverse_used":
                                    if (int.TryParse(data, out ret))
                                    {
                                        if(ret == 3) cbLVResverse.SelectedIndex = 2;
                                        else if(ret == 4) cbLVResverse.SelectedIndex = 3;
                                        else cbLVResverse.SelectedIndex = ret;
                                    }
                                    break;
                                    
                            }
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                frmMessage fm = new frmMessage("Connection Check Please.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage(ex.Message);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void frmSBCSetting_Load(object sender, EventArgs e)
        {
            LoadUserConfig(this.ip);
        }

        private void btnFactoryInit_Click(object sender, EventArgs e)
        {

        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            bool ret = false;
            string srcpath = SettingInfoClass.BinPath + "UserConfig.txt";
            string destpath = @"ftp://" + this.ip + @"/run/media/mmcblk0p2/app/bin/UserConfig.txt";
            // local bin folder save
            try
            {
                string content = string.Empty;
                content += "device_tcpclient_used" + " : " + (cbPLC.Checked ? "1" : "0") + "\r\n";
                content += "device_tcpserver_used" + " : " + (cbMonitor.Checked ? "1" : "0") + "\r\n";
                content += "device_opcuaserver_used" + " : " + (cbMESOpcua.Checked ? "1" : "0") + "\r\n";
                content += "device_hv_auto_reset_used" + " : " + (cbHVAutoReset.Checked ? "1" : "0") + "\r\n";
                content += "device_svr_used" + " : " + (cbServoValve.Checked ? "1" : "0") + "\r\n";
                content += "device_mnt_mqtt_used" + " : " + (cbMonitor.Checked ? "1" : "0") + "\r\n";
                content += "device_mes_mqtt_used" + " : " + (cbMESMqtt.Checked ? "1" : "0") + "\r\n";

                content += "port_mqtt_broker_mnt" + " : " + tbMonitorPortReal.Text + "\r\n";
                content += "port_mqtt_broker_mes" + " : " + tbMESMqttPort.Text + "\r\n";
                content += "ip_mqtt_broker_mnt" + " : " + tbMonitorIP.Text + "\r\n";
                content += "ip_mqtt_broker_mes" + " : " + tbMESMqttIp.Text + "\r\n";
                content += "bay_id" + " : " + tbBay.Text + "\r\n";
                content += "floor_id" + " : " + tbFloor.Text + "\r\n";
                content += "app_key" + " : " + tbFBS.Text + "\r\n";
                content += "device_tcpclient" + " : " + tbPLCIp.Text + "\r\n";
                content += "port_tcpserver" + " : " + tbMonitorPortCommand.Text + "\r\n";
                content += "opcua_server_port" + " : " + tbMESOpcuaPort.Text + "\r\n";
                content += "opcua_nodeset" + " : " + tbNodeSet.Text + "\r\n";
                content += "timezone" + " : " + cbTimezone.SelectedItem.ToString() + "\r\n";
                content += "dhcp0" + " : " + (cbEth0Dhcp.Checked ? "1" : "0") + "\r\n";
                content += "mac0" + " : " + tbEth0MAC.Text + "\r\n";
                content += "ip0" + " : " + tbEth0Ip.Text + "\r\n";
                content += "netmask0" + " : " + tbEth0Netmask.Text + "\r\n";
                content += "gw0" + " : " + tbEth0Gateway.Text + "\r\n";
                content += "dhcp1" + " : " + (cbEth1Dhcp.Checked ? "1" : "0") + "\r\n";
                content += "mac1" + " : " + tbEth1MAC.Text + "\r\n";
                content += "ip1" + " : " + tbEth1Ip.Text + "\r\n";
                content += "netmask1" + " : " + tbEth1Netmask.Text + "\r\n";
                content += "gw1" + " : " + tbEth1Gateway.Text + "\r\n";
                content += "status_reporting_time_interval" + " : " + tbReportingTimeInterval.Text + "\r\n";
                content += "status_mes_reporting_time_interval" + " : " + tbMESReportingTimeInterval.Text + "\r\n";
                if(cbLVResverse.SelectedIndex == 2) content += "device_lv_reverse_used" + " : " + "3" + "\r\n";
                else if(cbLVResverse.SelectedIndex == 3) content += "device_lv_reverse_used" + " : " + "4" + "\r\n";
                else content += "device_lv_reverse_used" + " : " + cbLVResverse.SelectedIndex.ToString() + "\r\n";

                content += "device_sdwrite_used" + " : " + "1" + "\r\n";
                content += "device_tcpserverai_used" + " : " + "0" + "\r\n";
                content += "port_mqtt_broker_ai" + " : " + "" + "\r\n";
                content += "ip_mqtt_broker_ai" + " : " + "" + "\r\n";
                content += "device_opcuaclient_used" + " : " + "0" + "\r\n";
                content += "opcua_client_plc_ip" + " : " + "" + "\r\n";
                content += "opcua_client_plc_port" + " : " + "" + "\r\n";
                content += "device_ai_mqtt_used" + " : " + "0" + "\r\n";

                content += "app_id" + " : " + "\r\n";
                content += "device_serial_used" + " : " + "1" + "\r\n";
                content += "device_serial" + " : " + "/dev/ttyUL41" + "\r\n";
                content += "baudrate" + " : " + "115200" + "\r\n";
                File.WriteAllText(srcpath, content);
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage(ex.Message);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            try
            {
                // ftp upload
                FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(destpath);
                ftpRequest.Credentials = new NetworkCredential("ensis", "ensis");
                ftpRequest.Method = WebRequestMethods.Ftp.UploadFile;
                using (Stream localStream = File.OpenRead(srcpath))
                {
                    using (Stream ftpStream = ftpRequest.GetRequestStream())
                    {
                        localStream.CopyTo(ftpStream);
                    }
                }
                FtpWebResponse ftpResponse = (FtpWebResponse)ftpRequest.GetResponse();
                ftpResponse.Close();
                ret = true;
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage(ex.Message);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            if (ret)
            {
                frmMessage fm = new frmMessage("UserConfig Upload OK");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
