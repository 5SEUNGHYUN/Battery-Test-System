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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.form
{
    public partial class frmRawDataDown : Form
    {
        private frmMain frm;
        private int boxsel = 0;
        private string url = string.Empty;
        private string sel_url = string.Empty;
        private frmProgressbar progressForm;

        public frmRawDataDown(frmMain frm, int boxsel)
        {
            InitializeComponent();

            this.frm = frm;
            this.boxsel = boxsel;
        }

        private void frmRawDataDown_Load(object sender, EventArgs e)
        {
            if (GlobalClass.Chamber[this.boxsel].sbc_connected)
            {
                url = @"ftp://" + GlobalClass.Chamber[this.boxsel].ip_sbc+ @"/run/media/mmcblk0p2/app/result/";
                DateLoad();
            }
            else
            {
                MessageBox.Show("Raw Data Load Fail(Chamber is disconnected)");
                Close();
            }
        }

        private void DateLoad()
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            request.Credentials = new NetworkCredential("admin", "admin1234!@#$");
            request.Method = WebRequestMethods.Ftp.ListDirectory;
            try
            {
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(responseStream))
                        {
                            string responseString = reader.ReadToEnd();
                            string[] folderList = responseString.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                            if (folderList.Length > 0)
                            {
                                var reversedFolderList = new List<string>(folderList);
                                reversedFolderList.Reverse();
                                foreach (var item in reversedFolderList)
                                {
                                    cbDateList.Items.Add(item);
                                }
                                cbDateList.SelectedIndex = 0;
                            }
                            else
                            {
                                MessageBox.Show("SBC folder list does not exist");
                                cbDateList.Items.Clear();
                                cbDateList.SelectedIndex = -1;
                            }
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if ((cbFileList.SelectedIndex < 0) || (cbDateList.SelectedIndex < 0))
            {
                MessageBox.Show("Date or File List Select");
                return;
            }

            Thread ProgressThread = new Thread(ShowProgressForm);
            ProgressThread.Start();

        }

        
        private void ShowProgressForm()
        {
            progressForm = new frmProgressbar(false);
            progressForm.StartPosition = FormStartPosition.CenterScreen;
            // Start the progress bar animation
            progressForm.StartProgressBar();

            progressForm.progressBar1.Style = ProgressBarStyle.Blocks;
            // Run the file transfer operation on a background thread
            Thread transferThread = new Thread(PerformFileTransfer);
            transferThread.Start();

            // Display the progress form
            Application.Run(progressForm);
        }

        private void PerformFileTransfer()
        {
            this.Invoke((MethodInvoker)delegate
            {
                if (cbDateList.SelectedIndex >= 0)
                {
                    // local copy
                    string name = cbFileList.SelectedItem.ToString().Split(' ')[0];
                    string path = sel_url + name;
                    string folderpath = SettingInfoClass.ChartPath + cbDateList.SelectedItem.ToString() + "\\";

                    DirectoryInfo di = new DirectoryInfo(folderpath);
                    if (!di.Exists) GlobalFunctionClass.FolderCreate(folderpath);
                    di = null;

                    long filelength = 0;
                    string Dpath = folderpath + name;
                    FtpWebRequest request_len = (FtpWebRequest)WebRequest.Create(path);
                    request_len.Method = WebRequestMethods.Ftp.GetFileSize;
                    request_len.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                    try
                    {
                        using (FtpWebResponse response = (FtpWebResponse)request_len.GetResponse())
                        {
                            filelength = response.ContentLength;
                        }
                    }
                    catch { }
                    request_len.Abort();
                    request_len = null;
                    progressForm.progressBar1.Maximum = 100;
                    progressForm.progressBar1.Value = 0;
                    bool download_file = false;
                    FileInfo fi = new FileInfo(Dpath);
                    if (fi.Exists)
                    {
                        if (filelength != GetFileSize(Dpath))
                        {
                            download_file = true;
                        }
                    }
                    else
                    {
                        download_file = true;
                    }
                    if (download_file)
                    {
                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(path);
                        request.Method = WebRequestMethods.Ftp.DownloadFile;
                        request.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                        try
                        {
                            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                            {
                                using (Stream ftpStream = response.GetResponseStream())
                                {
                                    using (FileStream fileStream = new FileStream(Dpath, FileMode.Create))
                                    {
                                        try
                                        {
                                            byte[] buffer = new byte[SettingInfoClass.DataChunkSize]; // chunk size 대역폭 제한 시 4096 -> 2048 or 1024 변경
                                            int bytesRead;
                                            long totalBytesRead = 0;
                                            while ((bytesRead = ftpStream.Read(buffer, 0, buffer.Length)) > 0)
                                            {
                                                totalBytesRead += bytesRead;
                                                int progressPercentage = (int)((totalBytesRead * 100) / filelength);

                                                // progressForm의 ProgressBar 업데이트
                                                progressForm.Invoke((MethodInvoker)(() =>
                                                {
                                                    progressForm.UpdateProgress(progressPercentage);
                                                    progressForm.UpdateProgressText(totalBytesRead, filelength);
                                                }));
                                                fileStream.Write(buffer, 0, bytesRead);
                                            }
                                            buffer = null;
                                        }
                                        catch
                                        {
                                            System.Diagnostics.Trace.WriteLine("frmChartOptionView exception");
                                        }
                                    }
                                }
                            }
                        }
                        catch (WebException ex)
                        {
                            progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                            MessageBox.Show(ex.Message);
                            return;
                        }
                        request.Abort();
                        request = null;
                    }
                }
            });
            progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
        }

        private long GetFileSize(string filePath)
        {
            long fileSize = 0;
            if (File.Exists(filePath))
            {
                FileInfo info = new FileInfo(filePath);
                fileSize = info.Length;
            }
            return fileSize;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbDateList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDateList.SelectedItem == null) return;

            cbFileList.Items.Clear();

            sel_url = url + "/" + cbDateList.SelectedItem.ToString() + "/";

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(sel_url);
            request.Credentials = new NetworkCredential("admin", "admin1234!@#$");
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                using (Stream responseStream = response.GetResponseStream())
                {
                    using (StreamReader reader = new StreamReader(responseStream))
                    {
                        string responseString = reader.ReadToEnd();

                        string[] filename = responseString.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                        string[] filename_rev = filename.Reverse().ToArray(); // 역순
                        foreach (string file in filename_rev)
                        {
                            string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);

                            if ((!fileDetailes[0].Contains("d")) && (!fileDetailes[0].Contains("total")))
                            {
                                if (fileDetailes.Length > 9)
                                {
                                    object item = fileDetailes[8] + " " + fileDetailes[9];
                                    cbFileList.Items.Add(item);
                                }
                                else
                                {
                                    if (fileDetailes[8].Contains(".dat"))
                                    {
                                        object item = fileDetailes[8];
                                        //long size = GetFileSize(sel_url + fileDetailes[8]);
                                        //cbFileList.Items.Add(item + " " + (size / 1000000.0).ToString("F2") + "MB");
                                        long size = 0;
                                        if (long.TryParse(fileDetailes[4], out size))
                                        {
                                            cbFileList.Items.Add(item + " " + (size / 1000000.0).ToString("F2") + "MB");
                                        }
                                        else cbFileList.Items.Add(item);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (cbFileList.Items.Count > 0) cbFileList.SelectedIndex = 0;
        }
    }
}
