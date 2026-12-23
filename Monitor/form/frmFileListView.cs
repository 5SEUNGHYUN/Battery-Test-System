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
using Monitor.userclass;

namespace Monitor.form
{
    public partial class frmFileListView : Form
    {
#if false // old
        //public string[] FileName { get; set; }
        public List<string> FileName { get; set; } = new List<string>();

        private string[] folderList;
        private string url = string.Empty;
        private string sel_url = string.Empty;

        public frmFileListView(string[] fList, string furl)
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvFilelist, true);

            this.folderList = fList;
            this.url = furl;
        }

        private void frmFileListView_Load(object sender, EventArgs e)
        {
            var reversedFolderList = new List<string>(folderList);
            reversedFolderList.Reverse();
            foreach (var item in reversedFolderList)
            {
                lbFolder.Items.Add(item);
            }

            lbFolder.SelectedIndex = 0;
        }

        private void lbFolder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbFolder.SelectedItem == null) return;

            dgvFilelist.Rows.Clear();
            sel_url = url + "/" + lbFolder.SelectedItem.ToString() + "/";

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

                        foreach (string file in filename)
                        {
                            string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                            
                            if ((!fileDetailes[0].Contains("d"))&& (!fileDetailes[0].Contains("total")))
                            {
                                object[] item = new object[3];
                                if (fileDetailes.Length > 9)
                                {
                                    item[0] = fileDetailes[8] + " " + fileDetailes[9];//name
                                    item[1] = fileDetailes[5] + " " + fileDetailes[6] + " " + fileDetailes[7];//date
                                    item[2] = fileDetailes[4];//size
                                    dgvFilelist.Rows.Add(item);
                                }
                                else
                                {
                                    item[0] = fileDetailes[8];//name
                                    item[1] = fileDetailes[5] + " " + fileDetailes[6] + " " + fileDetailes[7];//date
                                    item[2] = fileDetailes[4];//size
                                    dgvFilelist.Rows.Add(item);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            FileName.Clear();
            if (dgvFilelist.SelectedRows.Count > 0)
            {
                // local copy
                foreach (DataGridViewRow row in dgvFilelist.SelectedRows)
                {
                    string name = row.Cells[0].Value.ToString();
                    string path = sel_url + name;
                    string Dpath = SettingInfoClass.ChartPath + name;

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
                                        ftpStream.CopyTo(fileStream);
                                    }
                                    catch
                                    {
                                        System.Diagnostics.Trace.WriteLine("exception");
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

                    // FileName List return (path 포함)
                    FileName.Add(Dpath);
                }
                bool temp = false;
                bool volt = false;
                foreach (var list in FileName)
                {
                    if (list.Contains("Temp")) temp = true;

                    if (list.Contains("VolCur")) volt = true;
                }

                if (temp && volt)
                {
                    MessageBox.Show("Temperature and voltage files cannot be opened simultaneously");
                    return;
                }

                this.DialogResult = DialogResult.OK;
            }
            else this.DialogResult = DialogResult.Cancel;
            
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;

            switch (b.Name)
            {
                case "btnFolderDelete":
                    if (lbFolder.SelectedIndex >= 0)
                    {
                        string name = lbFolder.SelectedItem.ToString();
                        string path = url + "/" + name;
                        // 해당 폴더 내에 파일이 있으면 폴더 삭제가 안 됨, 파일 삭제 후 폴더 삭제 필요
                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(path);
                        request.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                        request.Method = WebRequestMethods.Ftp.ListDirectory;
                        try
                        {
                            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                            {
                                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                                {
                                    string line = reader.ReadLine();
                                    while (line != null)
                                    {
                                        if (line != "." && line != "..")
                                        {
                                            DeleteFtpFile(path + "/" + line, "admin", "admin1234!@#$");
                                            System.Diagnostics.Trace.WriteLine("File delete:" + path + "/" + line);
                                        }
                                        line = reader.ReadLine();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            return;
                        }

                        FtpWebRequest request2 = (FtpWebRequest)WebRequest.Create(path);
                        request2.Method = WebRequestMethods.Ftp.RemoveDirectory;
                        request2.Credentials = new NetworkCredential("admin", "admin1234!@#$");

                        try
                        {
                            FtpWebResponse response = (FtpWebResponse)request2.GetResponse();
                            response.Close();

                            lbFolder.Items.Remove(lbFolder.SelectedItem);
                            dgvFilelist.Rows.Clear();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            return;
                        }
                    }
                    break;
                case "btnFileDelete":
                    if (dgvFilelist.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dgvFilelist.SelectedRows)
                        {
                            string name = row.Cells[0].Value.ToString();
                            string path = sel_url + name;

                            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(path);
                            request.Method = WebRequestMethods.Ftp.DeleteFile;
                            request.Credentials = new NetworkCredential("admin", "admin1234!@#$");

                            try
                            {
                                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                                response.Close();
                            }
                            catch (WebException ex)
                            {
                                MessageBox.Show(ex.Message);
                                break;
                            }
                        }

                        lbFolder_SelectedIndexChanged(null, null);
                    }
                    break;
            }
        }

        public static void DeleteFtpFile(string url, string username, string password)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            request.Method = WebRequestMethods.Ftp.DeleteFile;
            request.Credentials = new NetworkCredential(username, password);

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine("File deleted: " + response.StatusDescription);
            }
        }
        // local로 복사하는거 까지 해야함
        // file name 반환은 FileName 사용
#endif
        public List<string> FileName { get; set; } = new List<string>();

        private string[] folderList;
        private string url = string.Empty;
        private string sel_url = string.Empty;

        public frmFileListView(string[] fList, string furl)
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvFilelist, true);

            this.folderList = fList;
            this.url = furl;
        }

        private void frmFileListView_Load(object sender, EventArgs e)
        {
            var reversedFolderList = new List<string>(folderList);
            reversedFolderList.Reverse();
            foreach (var item in reversedFolderList)
            {
                lbFolder.Items.Add(item);
            }

            lbFolder.SelectedIndex = 0;
        }

        private void lbFolder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbFolder.SelectedItem == null) return;

            dgvFilelist.Rows.Clear();
            sel_url = url + "/" + lbFolder.SelectedItem.ToString() + "/";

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

                        foreach (string file in filename)
                        {
                            string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);

                            if ((!fileDetailes[0].Contains("d")) && (!fileDetailes[0].Contains("total")))
                            {
                                object[] item = new object[3];
                                if (fileDetailes.Length > 9)
                                {
                                    item[0] = fileDetailes[8] + " " + fileDetailes[9];//name
                                    item[1] = fileDetailes[5] + " " + fileDetailes[6] + " " + fileDetailes[7];//date
                                    item[2] = fileDetailes[4];//size
                                    dgvFilelist.Rows.Add(item);
                                }
                                else
                                {
                                    item[0] = fileDetailes[8];//name
                                    item[1] = fileDetailes[5] + " " + fileDetailes[6] + " " + fileDetailes[7];//date
                                    item[2] = fileDetailes[4];//size
                                    dgvFilelist.Rows.Add(item);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            FileName.Clear();
            if (dgvFilelist.SelectedRows.Count > 0)
            {
                // local copy
                foreach (DataGridViewRow row in dgvFilelist.SelectedRows)
                {
                    string name = row.Cells[0].Value.ToString();
                    string path = sel_url + name;
                    string folderpath = SettingInfoClass.ChartPath + lbFolder.SelectedItem.ToString() + "\\";


                    DirectoryInfo di = new DirectoryInfo(folderpath);
                    if (!di.Exists) GlobalFunctionClass.FolderCreate(folderpath);
                    di = null;

                    string Dpath = folderpath + name;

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
                                        ftpStream.CopyTo(fileStream);
                                    }
                                    catch
                                    {
                                        System.Diagnostics.Trace.WriteLine("exception");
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

                    // FileName List return (path 포함)
                    FileName.Add(Dpath);
                }
                bool temp = false;
                bool volt = false;
                foreach (var list in FileName)
                {
                    if (list.Contains("Temp")) temp = true;

                    if (list.Contains("VolCur")) volt = true;
                }

                if (temp && volt)
                {
                    MessageBox.Show("Temperature and voltage files cannot be opened simultaneously");
                    return;
                }
                this.DialogResult = DialogResult.OK;
            }
            else this.DialogResult = DialogResult.Cancel;

            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;

            switch (b.Name)
            {
                case nameof(btnFolderDelete):
                    if (lbFolder.SelectedIndex >= 0)
                    {
                        string name = lbFolder.SelectedItem.ToString();
                        string path = url + "/" + name;
                        // 해당 폴더 내에 파일이 있으면 폴더 삭제가 안 됨, 파일 삭제 후 폴더 삭제 필요
                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(path);
                        request.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                        request.Method = WebRequestMethods.Ftp.ListDirectory;
                        try
                        {
                            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                            {
                                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                                {
                                    string line = reader.ReadLine();
                                    while (line != null)
                                    {
                                        if (line != "." && line != "..")
                                        {
                                            DeleteFtpFile(path + "/" + line, "admin", "admin1234!@#$");
                                            System.Diagnostics.Trace.WriteLine("File delete:" + path + "/" + line);
                                        }
                                        line = reader.ReadLine();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            return;
                        }

                        FtpWebRequest request2 = (FtpWebRequest)WebRequest.Create(path);
                        request2.Method = WebRequestMethods.Ftp.RemoveDirectory;
                        request2.Credentials = new NetworkCredential("admin", "admin1234!@#$");

                        try
                        {
                            FtpWebResponse response = (FtpWebResponse)request2.GetResponse();
                            response.Close();

                            lbFolder.Items.Remove(lbFolder.SelectedItem);
                            dgvFilelist.Rows.Clear();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            return;
                        }
                    }
                    break;
                case nameof(btnFileDelete):
                    if (dgvFilelist.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dgvFilelist.SelectedRows)
                        {
                            string name = row.Cells[0].Value.ToString();
                            string path = sel_url + name;

                            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(path);
                            request.Method = WebRequestMethods.Ftp.DeleteFile;
                            request.Credentials = new NetworkCredential("admin", "admin1234!@#$");

                            try
                            {
                                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                                response.Close();
                            }
                            catch (WebException ex)
                            {
                                MessageBox.Show(ex.Message);
                                break;
                            }
                        }

                        lbFolder_SelectedIndexChanged(null, null);
                    }
                    break;
            }
        }

        public static void DeleteFtpFile(string url, string username, string password)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            request.Method = WebRequestMethods.Ftp.DeleteFile;
            request.Credentials = new NetworkCredential(username, password);

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine("File deleted: " + response.StatusDescription);
            }
        }
        // local로 복사하는거 까지 해야함
        // file name 반환은 FileName 사용
    }
}
