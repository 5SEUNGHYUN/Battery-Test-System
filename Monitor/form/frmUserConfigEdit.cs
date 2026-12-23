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
    public partial class frmUserConfigEdit : Form
    {
        string ip = string.Empty;
        public frmUserConfigEdit( string ip)
        {
            InitializeComponent();
            this.ip= ip;
            GlobalFunctionClass.DoubleBuffered(dgvUsedSet, true);
            GlobalFunctionClass.DoubleBuffered(dgvConfigSet, true);
        }

        private void frmUserConfigEdit_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < GlobalClass.UserConfigList.Length; i++)
            {
                if (GlobalClass.UserConfigList[i].Contains("reverse_used")) dgvConfigSet.Rows.Add(GlobalClass.UserConfigList_UI[i], "");
                else if (GlobalClass.UserConfigList[i].Contains("used")) dgvUsedSet.Rows.Add(GlobalClass.UserConfigList_UI[i], false);
                else dgvConfigSet.Rows.Add(GlobalClass.UserConfigList_UI[i], "");
            }
            btnReadSet_Click(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            bool ret = false;
            string srcpath = SettingInfoClass.BinPath + "UserConfig.txt";
            string destpath = @"ftp://" + this.ip+ @"/run/media/mmcblk0p2/app/bin/UserConfig.txt";
            // local bin folder save
            try
            {
                string content = string.Empty;
                for (int i = 0; i < GlobalClass.UserConfigList.Length; i++)
                {
                    // 23.07.04 MQTT 변경
                    if (i < GlobalClass.MAX_USERCONFIG_ENABLE_MAX) content += GlobalClass.UserConfigList[i] + " : " + ((bool)dgvUsedSet.Rows[i].Cells[1].Value ? "1" : "0") + "\r\n";
                    else content += GlobalClass.UserConfigList[i] + " : " + dgvConfigSet.Rows[i - GlobalClass.MAX_USERCONFIG_ENABLE_MAX].Cells[1].Value.ToString() + "\r\n";
                }
                //// 24.02.21 서수석님 요청 cali용 설비 reverse 기능
                //if (device_lv_reverse_check)
                //{
                //    content += device_lv_reverse_name + " : " + device_lv_reverse_buffer + "\r\n";
                //}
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

        private void btnReadSet_Click(object sender, EventArgs e)
        {
            
            try
            {
                // local copy
                string srcurl = @"ftp://" + this.ip + @"/run/media/mmcblk0p2/app/bin/UserConfig.txt";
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
                            for (int i = 0; i < GlobalClass.UserConfigList.Length; i++)
                            {
                                if (GlobalClass.UserConfigList[i] == parsedResult[0].Trim(' '))
                                {
                                    if (parsedResult[0].Contains("reverse_used"))
                                    {
                                        if (parsedResult.Length > 6)
                                        {
                                            string temp = string.Empty;
                                            for (int j = 1; j < parsedResult.Length; j++)
                                            {
                                                temp += parsedResult[j].Trim(' ') + ":";
                                            }
                                            // 23.07.04 MQTT 변경
                                            //dgvConfigSet.Rows[i - 9].Cells[1].Value = temp.TrimEnd(':');
                                            dgvConfigSet.Rows[i - GlobalClass.MAX_USERCONFIG_ENABLE_MAX].Cells[1].Value = temp.TrimEnd(':');
                                        }
                                        //else dgvConfigSet.Rows[i - 9].Cells[1].Value = parsedResult[1].Trim(' ');
                                        else dgvConfigSet.Rows[i - GlobalClass.MAX_USERCONFIG_ENABLE_MAX].Cells[1].Value = parsedResult[1].Trim(' ');
                                    }
                                    else if (parsedResult[0].Contains("used")) // check box
                                    {
                                        //// 24.02.21 서수석님 요청 cali용 설비 reverse 기능
                                        //if (parsedResult[0].Trim(' ') == "device_lv_reverse_used")
                                        //{
                                        //    device_lv_reverse_check = true;
                                        //    device_lv_reverse_buffer = parsedResult[1].Trim(' ');
                                        //}
                                        //else
                                        {
                                            dgvUsedSet.Rows[i].Cells[1].Value = (parsedResult[1].Trim(' ') == "1" ? true : false);
                                        }
                                    }
                                    else
                                    {
                                        if (parsedResult.Length > 6)
                                        {
                                            string temp = string.Empty;
                                            for (int j = 1; j < parsedResult.Length; j++)
                                            {
                                                temp += parsedResult[j].Trim(' ') + ":";
                                            }
                                            // 23.07.04 MQTT 변경
                                            //dgvConfigSet.Rows[i - 9].Cells[1].Value = temp.TrimEnd(':');
                                            dgvConfigSet.Rows[i - GlobalClass.MAX_USERCONFIG_ENABLE_MAX].Cells[1].Value = temp.TrimEnd(':');
                                        }
                                        //else dgvConfigSet.Rows[i - 9].Cells[1].Value = parsedResult[1].Trim(' ');
                                        else dgvConfigSet.Rows[i - GlobalClass.MAX_USERCONFIG_ENABLE_MAX].Cells[1].Value = parsedResult[1].Trim(' ');
                                    }
                                    break;
                                }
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
        //private string device_lv_reverse_name = "device_lv_reverse_used";
        //private string device_lv_reverse_buffer = string.Empty;
        //private bool device_lv_reverse_check = false;
    }
}
