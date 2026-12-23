using Monitor.form;
using Monitor.userclass;
using Monitor.UserControls.SearchData.SubControl;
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
using static Monitor.userclass.EnumClass;

namespace Monitor.UserControls.SearchData
{
    public partial class DataViewControl_New : UserControl
    {
        DataViewControl_Result _resultdata;
        DataViewControl_Contact _contactdata;
        public DataViewControl_New()
        {
            InitializeComponent();

            _resultdata = new DataViewControl_Result();
            _resultdata.Visible = false;
            _resultdata.Dock = DockStyle.Fill;
            tableLayoutPanelAll.Controls.Add(_resultdata, 0, 1);

            _contactdata = new DataViewControl_Contact();
            _contactdata.Visible = false;
            _contactdata.Dock = DockStyle.Fill;
            tableLayoutPanelAll.Controls.Add(_contactdata, 0, 1);
        }

        private void DataViewControl_New_Load(object sender, EventArgs e)
        {
            timerCheck_btnSearchData_Pressed.Enabled = true;
            timerCheck_btnFileLoad_Pressed.Enabled = true;
            btnResultData_Click(null, null);

            _resultdata.cbResultDataCol.SelectedIndex = 0;
            _resultdata.cbResultDataRow.SelectedIndex = 0;

            _contactdata.cbContactDataCol.SelectedIndex = 0;
            _contactdata.cbContactDataRow.SelectedIndex = 0;
            /*
            #region chartview Control Load
            for (int i = 0; i < val_data.Length; i++)
            {
                val_data[i] = new List<double>();
                //val_data[i].Capacity = 432000;//12시간 100ms 기준 - 23.08.28 삭제 Sampling 전 기준 - 미리 할당해두면 메모리 너무 잡아먹음
            }
            for (int i = 0; i < val_data_temp.Length; i++)
            {
                val_data_temp[i] = new List<double>();
            }
            ChartList.Capacity = GlobalClass.MAX_CHANNEL * 4;
            */
            this.DoubleBuffered = true;


            _resultdata.dtpDateTime.Value = _contactdata.dtpCDateTime.Value = DateTime.Today.AddDays(-1);
            _resultdata.dtpDateTimeA.Value = _contactdata.dtpCDateTimeA.Value = DateTime.Today;
        }

        private void btnResultData_Click(object sender, EventArgs e)
        {
            _resultdata.SuspendLayout();
            _contactdata.SuspendLayout();

            btnResultData.BackColor = Color.White;
            btnResultData.ForeColor = GlobalClass.COLOR_BANNER;
            btnContactData.BackColor = Color.White;
            btnContactData.ForeColor = GlobalClass.COLOR_BANNER;

            btnResultData.BackColor = Color.White;
            btnResultData.ForeColor = Color.LightSeaGreen;
            btnContactData.BackColor = Color.White;
            btnContactData.ForeColor = Color.Black;

            _contactdata.Visible = false;
            _resultdata.Visible = true;

            _resultdata.ResumeLayout();
            _contactdata.ResumeLayout();
        }

        private void btnContactData_Click(object sender, EventArgs e)
        {
            _resultdata.SuspendLayout();
            _contactdata.SuspendLayout();

            btnContactData.BackColor = Color.White;
            btnContactData.ForeColor = GlobalClass.COLOR_BANNER;
            btnResultData.BackColor = Color.White;
            btnResultData.ForeColor = GlobalClass.COLOR_BANNER;

            btnContactData.BackColor = Color.White;
            btnContactData.ForeColor = Color.LightSeaGreen;
            btnResultData.BackColor = Color.White;
            btnResultData.ForeColor = Color.Black;

            _resultdata.Visible = false;
            _contactdata.Visible = true;

            _resultdata.ResumeLayout();
            _contactdata.ResumeLayout();
        }
        public class FileData
        {
            public DateTime Date { get; set; }
            //public int Number { get; set; }
            public string FileName { get; set; }
            //public string FilePath { get; set; }
            public int Bay { get; set; }
            public int Floor { get; set; }
            public string TrayId { get; set; }
            public string[] CellId { get; set; }
        }
        private int ChamberSearch(int bay, int floor)
        {
            int ret_index = -1;
            for (int i = 0; i < GlobalClass.MAX_BOX_CNT; i++)
            {
                if (GlobalClass.Chamber[i].enable && GlobalClass.Chamber[i].sbc_connected)
                {
                    if ((GlobalClass.Chamber[i].floor == floor) && (GlobalClass.Chamber[i].bay == bay)) ret_index = i;

                }
            }
            return ret_index;
        }
        public void btnDataSearch_Click(object sender, EventArgs e)
        {
            // dgvFileList
            Button b = sender as Button;
            List<FileData> fileList = new List<FileData>();
            switch (b.Name)
            {
                case nameof(_resultdata.btnDataSearch):
                    {
                        bool exist = false;
                        int bay = -1;
                        int floor = -1;
                        int select = ChamberSearch(_resultdata.cbResultDataCol.SelectedIndex + 1, _resultdata.cbResultDataRow.SelectedIndex + 1);
                        if (select < 0)
                        {
                            GlobalFunctionClass.PopupWarning("Chamber not connected!");
                            return;
                        }
                        bay = _resultdata.cbResultDataCol.SelectedIndex + 1;
                        floor = _resultdata.cbResultDataRow.SelectedIndex + 1;

                        // test위해 주석
                        //if (!exist)
                        //{
                        //    MessageBox.Show("The chamber does not exist.");
                        //    return;
                        //}
                        //else
                        {
                            _contactdata.cbContactDataRow.SelectedIndex = _resultdata.cbResultDataRow.SelectedIndex;
                            _contactdata.cbContactDataCol.SelectedIndex = _resultdata.cbResultDataCol.SelectedIndex;
                        }

                        DateTime startDate = _resultdata.dtpDateTime.Value;
                        DateTime endDate = _resultdata.dtpDateTimeA.Value.AddDays(1);

                        string starttime_str = (int.Parse(_resultdata.mtbStartTime.Text.Split(':')[0]) > 23) ? "23:59:59" : _resultdata.mtbStartTime.Text;
                        string endtIme_str = (int.Parse(_resultdata.mtbEndTime.Text.Split(':')[0]) > 23) ? "23:59:59" : _resultdata.mtbEndTime.Text;
                        DateTime startTime = DateTime.ParseExact(starttime_str, "HH:mm:ss", null);
                        DateTime endTime = DateTime.ParseExact(endtIme_str, "HH:mm:ss", null);
                        bool timeCheck = _resultdata.cbTime.Checked;

                        //string stageNum = ((cbContactDataRow.SelectedIndex + 1) + (cbContactDataCol.SelectedIndex) * 5).ToString("D3");

                        //string path = SettingInfoClass.ResultPath + "Stage" + stageNum + "\\";
                        #region XML (FTP 쓰기 전 코드)
#if false
                        if (_resultdata.cbResultDataSource.SelectedItem.ToString().CompareTo("Local Folder") == 0)
                        {
                            string path = SettingInfoClass.ResultPath + "Stage" + bay + '_' + floor + "\\";

                            // 폴더 있는지 검사 필요
                            if (!File.Exists(path))
                            {
                                GlobalFunctionClass.FolderCreate(path);
                            }
                            string[] folderList = Directory.GetDirectories(path);
                            if (folderList.Length > 0)
                            {
                                var reversedFolderList = new List<string>(folderList);
                                reversedFolderList.Reverse();

                                foreach (var item in reversedFolderList)
                                {
                                    string[] parhParts = item.Split('\\');
                                    if (DateTime.TryParseExact(parhParts[parhParts.Length - 1], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                    {
                                        if (fileDate >= startDate && fileDate <= endDate)
                                        {
                                            string[] filelist = Directory.GetFiles(item + "\\").Reverse().ToArray();
                                            foreach (string file in filelist)
                                            {
                                                string fileName = Path.GetFileName(file);
                                                if (fileName.Contains(".xml"))
                                                {
                                                    if (timeCheck)
                                                    {
                                                        string trans = fileName.Split('.')[0];
                                                        DateTime targetTime = DateTime.ParseExact(trans, "HHmmss", null);
                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                        {
                                                            //fileList.Add(new FileData { Date = fileDate, Number = int.Parse(stageNum), FileName = fileName });
                                                            fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileName });
                                                        }
                                                    }
                                                    else
                                                    {
                                                        fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileName });
                                                        //fileList.Add(new FileData { Date = fileDate, Number = int.Parse(stageNum), FileName = fileName });
                                                    }
                                                }

                                            }

                                        }
                                    }
                                    parhParts = null;
                                }
                            }

                            _resultdata.dgvFileList.Rows.Clear();
                            // Populate the DataGridView with the sorted data
                            foreach (var fileData in fileList)
                            {
                                // string formattedNumber = fileData.Number.ToString("D3"); // Format Number column with leading zeros
                                string formattedBay = fileData.Bay.ToString("D1");
                                string formattedFloor = fileData.Floor.ToString("D1");
                                string formattedDate = fileData.Date.ToString("yyyy-MM-dd"); // Format Date column as needed
                                _resultdata.dgvFileList.Rows.Add(formattedDate, formattedBay, formattedFloor, fileData.FileName);
                            }

                            if (fileList.Count < 1)
                            {
                                frmMessage fm = new frmMessage("Result data file does not exist.");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                                return;
                            }
                        }
#endif
                        #endregion
                        //else if (_resultdata.cbResultDataSource.SelectedItem.ToString().CompareTo("Ftp Server") == 0)
                        {
                            string url = @"ftp://" + GlobalClass.Chamber[select].ip_sbc + @"/run/media/mmcblk0p2/app/result/";
                            string sel_url = string.Empty;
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
                                                    if (DateTime.TryParseExact(item, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                                    {
                                                        if (fileDate >= startDate && fileDate <= endDate)
                                                        {
                                                            sel_url = url + "/" + item + "/";
                                                            FtpWebRequest requestfile = (FtpWebRequest)WebRequest.Create(sel_url);
                                                            requestfile.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                                                            requestfile.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                                                            using (FtpWebResponse responsefile = (FtpWebResponse)requestfile.GetResponse())
                                                            {
                                                                using (Stream responseStreamfile = responsefile.GetResponseStream())
                                                                {
                                                                    using (StreamReader readerfile = new StreamReader(responseStreamfile))
                                                                    {
                                                                        string responseStringfile = readerfile.ReadToEnd();

                                                                        string[] filename = responseStringfile.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                                                                        string[] filename_rev = filename.Reverse().ToArray(); // 역순
                                                                        foreach (string file in filename_rev)
                                                                        {
                                                                            string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                                            if ((!fileDetailes[0].Contains("d")) && (!fileDetailes[0].Contains("total")))
                                                                            {
                                                                                if (fileDetailes.Length > 9) // 250721 Tray 01 이런식으로 트레이아이디에 공백 들어있으면 여기로 들어옴
                                                                                {
                                                                                    Console.WriteLine("");
                                                                                }
                                                                                else
                                                                                {
                                                                                    if (fileDetailes[8].Contains(".dat"))
                                                                                    {
                                                                                        if (timeCheck)
                                                                                        {
                                                                                            string trans = fileDetailes[8].Split('.')[0];
                                                                                            string[] splitTrans = trans.Split('_');
                                                                                            if (trans.Contains("last"))
                                                                                            {
                                                                                                if (splitTrans.Length < 3) // 25.07.21 기준 트레이 아이디 추가 전 기존 파일
                                                                                                {
                                                                                                    trans = splitTrans[1];
                                                                                                    if (DateTime.TryParseExact(trans, "HHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime targetTime))
                                                                                                    {
                                                                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                                                                        {
                                                                                                            fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileDetailes[8].Split('_')[1] });  // ex) last_123456.dat 처럼 last_붙은 형식의 파일만 추가, 123456.dat으로 데이터그리드뷰에 표시 후 파일 로드할때는 last_붙여서 로드
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                                else // 트레이 아이디 추가된 파일(유팀장님 - 트레이아이디 없어도 last_123456_.dat 이런식으로 저장된다함)
                                                                                                {
                                                                                                    trans = splitTrans[1];
                                                                                                    if (DateTime.TryParseExact(trans, "HHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime targetTime))
                                                                                                    {
                                                                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                                                                        {
                                                                                                            fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = splitTrans[1] + '_' + splitTrans[2], TrayId = splitTrans[2] });  // ex) last_123456.dat 처럼 last_붙은 형식의 파일만 추가, 123456.dat으로 데이터그리드뷰에 표시 후 파일 로드할때는 last_붙여서 로드
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                            //else
                                                                                            //{
                                                                                            //    if (DateTime.TryParseExact(trans, "HHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime targetTime))
                                                                                            //    {
                                                                                            //        if (targetTime >= startTime && targetTime <= endTime)
                                                                                            //        {
                                                                                            //            fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileDetailes[8] });
                                                                                            //        }
                                                                                            //    }
                                                                                            //}
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            string trans = fileDetailes[8].Split('.')[0];
                                                                                            string[] splitTrans = trans.Split('_');
                                                                                            if (trans.Contains("last"))
                                                                                            {
                                                                                                if (splitTrans.Length < 3) // 25.07.21 기준 트레이 아이디 추가 전 기존 파일
                                                                                                {
                                                                                                    trans = splitTrans[1];
                                                                                                    if (DateTime.TryParseExact(trans, "HHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime targetTime))
                                                                                                    {
                                                                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                                                                        {
                                                                                                            fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileDetailes[8].Split('_')[1] });  // ex) last_123456.dat 처럼 last_붙은 형식의 파일만 추가, 123456.dat으로 데이터그리드뷰에 표시 후 파일 로드할때는 last_붙여서 로드
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                                else // 트레이 아이디 추가된 파일(유팀장님 - 트레이아이디 없어도 last_123456_.dat 이런식으로 저장된다함)
                                                                                                {
                                                                                                    trans = splitTrans[1];
                                                                                                    if (DateTime.TryParseExact(trans, "HHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime targetTime))
                                                                                                    {
                                                                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                                                                        {
                                                                                                            fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = splitTrans[1] + '_' + splitTrans[2], TrayId = splitTrans[2] });  // ex) last_123456.dat 처럼 last_붙은 형식의 파일만 추가, 123456.dat으로 데이터그리드뷰에 표시 후 파일 로드할때는 last_붙여서 로드
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }

                                                                        }
                                                                        filename = null;
                                                                        filename_rev = null;
                                                                    }
                                                                }
                                                            }

                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                frmMessage fm = new frmMessage("Result data list does not exist");
                                                fm.StartPosition = FormStartPosition.CenterScreen;
                                                fm.ShowDialog();
                                                fm.Dispose();
                                                fm = null;
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                            catch (WebException ex)
                            {
                                frmMessage fm = new frmMessage(ex.Message);
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                                return;
                            }
                            request = null;
                            // Clear the existing DataGridView
                            _resultdata.dgvFileList.Rows.Clear();

                            // Populate the DataGridView with the sorted data
                            foreach (var fileData in fileList)
                            {
                                // string formattedNumber = fileData.Number.ToString("D3"); // Format Number column with leading zeros
                                string formattedBay = fileData.Bay.ToString("D1");
                                string formattedFloor = fileData.Floor.ToString("D1");
                                string formattedDate = fileData.Date.ToString("yyyy-MM-dd"); // Format Date column as needed
                                string JasTechStartDate = fileData.Date.ToString("yyyyMMdd");
                                string JasTechStartTime = fileData.FileName.Split('.')[0].Split('_')[0]; // 25.07.21 StartTime + Tray Id
                                string JasTechTrayId = fileData.TrayId;

                                if (string.IsNullOrEmpty(fileData.TrayId))
                                {
                                    _resultdata.dgvFileList.Rows.Add(formattedDate, formattedBay, formattedFloor, "Equip5_1_" + JasTechStartDate.Substring(2) + "_" + JasTechStartTime + "_" + "STEP");
                                }
                                else // tray id 존재하면
                                {
                                    _resultdata.dgvFileList.Rows.Add(formattedDate, formattedBay, formattedFloor, "Equip5_1_" + JasTechStartDate.Substring(2) + "_" + JasTechStartTime + "_" + JasTechTrayId + "_" + "STEP");
                                }

                            }

                            if (fileList.Count < 1)
                            {
                                frmMessage fm = new frmMessage("Result data file does not exist.");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                                return;
                            }
                        }





#if false
                        string[] filelist = Directory.GetFiles(path);

                        string responseString = reader.ReadToEnd();
                        string[] folderList = responseString.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                        if (folderList.Length > 0)
                        {
                            var reversedFolderList = new List<string>(folderList);
                            reversedFolderList.Reverse();

                            foreach (var item in reversedFolderList)
                            {
                                if (DateTime.TryParseExact(item, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                {
                                    if (fileDate >= startDate && fileDate <= endDate)
                                    {
                                        sel_url = url + "/" + item + "/";
                                        FtpWebRequest requestfile = (FtpWebRequest)WebRequest.Create(sel_url);
                                        requestfile.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                                        requestfile.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                                        using (FtpWebResponse responsefile = (FtpWebResponse)requestfile.GetResponse())
                                        {
                                            using (Stream responseStreamfile = responsefile.GetResponseStream())
                                            {
                                                using (StreamReader readerfile = new StreamReader(responseStreamfile))
                                                {
                                                    string responseStringfile = readerfile.ReadToEnd();

                                                    string[] filename = responseStringfile.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                                                    string[] filename_rev = filename.Reverse().ToArray(); // 역순
                                                    foreach (string file in filename_rev)
                                                    {
                                                        string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                        if ((!fileDetailes[0].Contains("d")) && (!fileDetailes[0].Contains("total")))
                                                        {
                                                            if (fileDetailes.Length > 9)
                                                            {

                                                            }
                                                            else
                                                            {
                                                                if (fileDetailes[8].Contains(".dat"))
                                                                {
                                                                    if (timeCheck)
                                                                    {
                                                                        string trans = fileDetailes[8].Split('.')[0];
                                                                        DateTime targetTime = DateTime.ParseExact(trans, "HHmmss", null);
                                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                                        {
                                                                            fileList.Add(new FileData { Date = fileDate, Number = box_index, FileName = fileDetailes[8] });
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        fileList.Add(new FileData { Date = fileDate, Number = box_index, FileName = fileDetailes[8] });
                                                                    }
                                                                }
                                                            }
                                                        }

                                                    }
                                                    filename = null;
                                                    filename_rev = null;
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                        }








                        foreach (string file in filelist)
                        {
                            string fileName = Path.GetFileNameWithoutExtension(file);
                            //if (fileName.Length >= 17 && fileName.Contains("_"))
                            if (fileName.Length >= 10 && fileName.Contains("xml"))
                            {
                                //string dateString = fileName.Substring(fileName.IndexOf('_') + 1, 14);
                                string dateString = fileName.Substring(fileName.IndexOf('_') + 1, 14);
                                if (DateTime.TryParseExact(dateString, "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                {
                                    if (fileDate >= startDate && fileDate <= endDate)
                                    {
                                        int num = int.Parse(fileName.Substring(0, fileName.IndexOf('_')));
                                        if (timeCheck)
                                        {
                                            string trans = fileDate.ToString("HH:mm:ss");
                                            DateTime targetTime = DateTime.ParseExact(trans, "HH:mm:ss", null);
                                            if (targetTime >= startTime && targetTime <= endTime)
                                            {
                                                fileList.Add(new FileData { Date = fileDate, Number = num, FileName = fileName });
                                            }
                                        }
                                        else
                                        {
                                            fileList.Add(new FileData { Date = fileDate, Number = num, FileName = fileName });
                                        }
                                    }
                                }
                            }
                        }

                        // Sort the fileList based on Date, Number, and FileName
                        fileList = fileList.OrderByDescending(f => f.Date).ThenByDescending(f => f.Number).ThenByDescending(f => f.FileName).ToList();
                        int box_index = ((cbResultDataRow.SelectedIndex + 1) + (5 * ((cbResultDataCol.SelectedIndex + 1) - 1)));
                        // Clear the existing DataGridView
                        dgvFileList.Rows.Clear();

                        // Populate the DataGridView with the sorted data
                        foreach (var fileData in fileList)
                        {
                            if (fileData.Number == box_index)
                            {
                                string formattedNumber = fileData.Number.ToString("D3"); // Format Number column with leading zeros
                                string formattedDate = fileData.Date.ToString("yyyy-MM-dd"); // Format Date column as needed
                                dgvFileList.Rows.Add(formattedDate, formattedNumber, fileData.FileName);
                            }
                        }
#endif
                    }
                    break;
                case nameof(_contactdata.btnCDataSearch):
                    {
                        //DateList format
                        //yyyyMMdd
                        //FileList format
                        //hhmmss.dat->확장자명도 확인 필요..

                        #region Box Set
                        bool exist = false;

                        int bay = -1;
                        int floor = -1;
                        int select = ChamberSearch(_contactdata.cbContactDataCol.SelectedIndex + 1, _contactdata.cbContactDataRow.SelectedIndex + 1);
                        if (select < 0)
                        {
                            GlobalFunctionClass.PopupWarning("Chamber not connected!");
                            return;
                        }
                        bay = _contactdata.cbContactDataCol.SelectedIndex + 1;
                        floor = _contactdata.cbContactDataRow.SelectedIndex + 1;
                        /*
                        int box_index = ((cbContactDataRow.SelectedIndex + 1) + (5 * ((cbContactDataCol.SelectedIndex + 1) - 1)));
                        int box_temp = box_index - 1;
                        for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                        {
                            if (GlobalClass.Chamber[i].sbc_client != null)
                            {
                                int box_index_t = ((GlobalClass.Chamber[i].floor) + (5 * (GlobalClass.Chamber[i].bay - 1)));
                                if (box_index_t == box_index)
                                {
                                    exist = true;
                                    break;
                                }
                            }
                        }
                        */
                        //if (!exist)
                        //{
                        //    MessageBox.Show("The chamber does not exist.");
                        //    return;
                        //}
                        //else
                        {
                            _contactdata.cbContactDataRow.SelectedIndex = _resultdata.cbResultDataRow.SelectedIndex;
                            _contactdata.cbContactDataCol.SelectedIndex = _resultdata.cbResultDataCol.SelectedIndex;
                        }
                        #endregion

                        DateTime startDate = _contactdata.dtpCDateTime.Value;
                        DateTime endDate = _contactdata.dtpCDateTimeA.Value.AddDays(1);

                        string starttime_str = (int.Parse(_contactdata.mtbCStartTime.Text.Split(':')[0]) > 23) ? "23:59:59" : _contactdata.mtbCStartTime.Text;
                        string endtIme_str = (int.Parse(_contactdata.mtbCEndTime.Text.Split(':')[0]) > 23) ? "23:59:59" : _contactdata.mtbCEndTime.Text;
                        DateTime startTime = DateTime.ParseExact(starttime_str, "HH:mm:ss", null);
                        DateTime endTime = DateTime.ParseExact(endtIme_str, "HH:mm:ss", null);
                        bool timeCheck = _contactdata.cbCTime.Checked;

                        ///*
                        string url = @"ftp://" + GlobalClass.Chamber[select].ip_sbc + @"/run/media/mmcblk0p2/app/contact_result/";
                        string sel_url = string.Empty;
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
                                                if (DateTime.TryParseExact(item, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                                {
                                                    if (fileDate >= startDate && fileDate <= endDate)
                                                    {
                                                        sel_url = url + "/" + item + "/";
                                                        FtpWebRequest requestfile = (FtpWebRequest)WebRequest.Create(sel_url);
                                                        requestfile.Credentials = new NetworkCredential("admin", "admin1234!@#$");
                                                        requestfile.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                                                        using (FtpWebResponse responsefile = (FtpWebResponse)requestfile.GetResponse())
                                                        {
                                                            using (Stream responseStreamfile = responsefile.GetResponseStream())
                                                            {
                                                                using (StreamReader readerfile = new StreamReader(responseStreamfile))
                                                                {
                                                                    string responseStringfile = readerfile.ReadToEnd();

                                                                    string[] filename = responseStringfile.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                                                                    string[] filename_rev = filename.Reverse().ToArray(); // 역순
                                                                    foreach (string file in filename_rev)
                                                                    {
                                                                        string[] fileDetailes = file.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                                                                        if ((!fileDetailes[0].Contains("d")) && (!fileDetailes[0].Contains("total")))
                                                                        {
                                                                            if (fileDetailes.Length > 9)
                                                                            {

                                                                            }
                                                                            else
                                                                            {
                                                                                if (fileDetailes[8].Contains(".dat"))
                                                                                {
                                                                                    if (timeCheck)
                                                                                    {
                                                                                        string trans = fileDetailes[8].Split('.')[0];
                                                                                        DateTime targetTime = DateTime.ParseExact(trans, "HHmmss", null);
                                                                                        if (targetTime >= startTime && targetTime <= endTime)
                                                                                        {
                                                                                            fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileDetailes[8] });    // filedetailes 다시봐야함 2024-06-27
                                                                                            //fileList.Add(new FileData { Date = fileDate, Number = box_index, FileName = fileDetailes[8] });
                                                                                        }
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        fileList.Add(new FileData { Date = fileDate, Bay = bay, Floor = floor, FileName = fileDetailes[8] }); // filedetailes 다시봐야함 2024-06-27
                                                                                        //fileList.Add(new FileData { Date = fileDate, Number = box_index, FileName = fileDetailes[8] });
                                                                                    }
                                                                                }
                                                                            }
                                                                        }

                                                                    }
                                                                    filename = null;
                                                                    filename_rev = null;
                                                                }
                                                            }
                                                        }

                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            frmMessage fm = new frmMessage("Contact data list does not exist");
                                            fm.StartPosition = FormStartPosition.CenterScreen;
                                            fm.ShowDialog();
                                            fm.Dispose();
                                            fm = null;
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                        catch (WebException ex)
                        {
                            frmMessage fm = new frmMessage(ex.Message);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            return;
                        }
                        request = null;
                        // Clear the existing DataGridView
                        _contactdata.dgvCFileList.Rows.Clear();

                        // Populate the DataGridView with the sorted data
                        foreach (var fileData in fileList)
                        {
                            // string formattedNumber = fileData.Number.ToString("D3"); // Format Number column with leading zeros
                            string formattedBay = fileData.Bay.ToString("D1");
                            string formattedFloor = fileData.Floor.ToString("D1");
                            string formattedDate = fileData.Date.ToString("yyyy-MM-dd"); // Format Date column as needed
                            _contactdata.dgvCFileList.Rows.Add(formattedDate, formattedBay, formattedFloor, fileData.FileName);
                        }
                        if (fileList.Count < 1)
                        {
                            frmMessage fm = new frmMessage("Contact data file does not exist.");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                            return;
                        }
                    }
                    break;
            }

            fileList = null;
        }

        public bool FtpFileFolderExists(string ftpPath, string username, string password)
        {
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpPath);
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(username, password);

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string line = null;
                    if ((line = reader.ReadLine()) != null)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (WebException ex)
            {
                FtpWebResponse response = (FtpWebResponse)ex.Response;
                if (response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    response.Close();
                    return false;
                }
                else
                {
                    throw;
                }
            }
        }


        public void BoxSel_Function(int col, int row, int page, bool dataview, DateTime viewdate, string viewfilename)
        {
#if tru
            _resultdata.cbResultDataCol.SelectedIndex = _contactdata.cbContactDataCol.SelectedIndex = col;
            _resultdata.cbResultDataRow.SelectedIndex = _contactdata.cbContactDataRow.SelectedIndex = row;
            //tabDataView.SelectedIndex = page;

            if (dataview)
            {
                _resultdata.dtpDateTime.Value = viewdate;
                _resultdata.dtpDateTimeA.Value = viewdate;
                btnDataSearch_Click(_resultdata.btnDataSearch, null);

                if (dgvFileList.Rows.Count > 0)
                {
                    bool search_pass = false;
                    for (int i = 0; i < dgvFileList.Rows.Count; i++)
                    {
                        if (dgvFileList.Rows[i].Cells[2].Value != null && dgvFileList.Rows[i].Cells[2].Value.ToString() == viewfilename)
                        {
                            search_pass = true;
                            dgvFileList.Rows[i].Selected = true;
                            break;
                        }
                    }

                    if (search_pass)
                    {
                        btnFileLoad_Click(btnFileLoad, null);
                    }
                }

            }
#endif
        }

        private void timerCheck_btnSearchData_Pressed_Tick(object sender, EventArgs e)
        {
            if (QueueClass.btnDataSearch_Pressed_Queue.Count > 0)
            {
                timerCheck_btnSearchData_Pressed.Enabled = false;
                var DataType = QueueClass.btnDataSearch_Pressed_Queue.Dequeue();
                if (DataType == SEARCH_DATA_TYPE.RESULT) btnDataSearch_Click(_resultdata.btnDataSearch, null);
                else if (DataType == SEARCH_DATA_TYPE.CONTACT) btnDataSearch_Click(_contactdata.btnCDataSearch, null);

                QueueClass.btnDataSearch_Pressed_Queue.Clear();
                timerCheck_btnSearchData_Pressed.Enabled = true;
            }
        }

        private void LoadData_Click(object sender, EventArgs e)
        {
#if true
            Button b = sender as Button;

            switch (b.Name)
            {
                case nameof(_resultdata.btnLoadContact):
                    {
                        if (_resultdata.dgvFileList.SelectedRows.Count > 0)
                        {
                            int selectedIndex = _resultdata.dgvFileList.SelectedRows[0].Index;
                            string viewfilename = _resultdata.dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString().Split('.')[0] + ".dat";
                            _contactdata.dtpCDateTime.Value = _resultdata.dtpDateTime.Value;
                            _contactdata.dtpCDateTimeA.Value = _resultdata.dtpDateTimeA.Value;
                            btnDataSearch_Click(_contactdata.btnCDataSearch, null);
                            if (_contactdata.dgvCFileList.Rows.Count > 0)
                            {
                                bool search_pass = false;
                                int match_index = -1;
                                for (int i = 0; i < _contactdata.dgvCFileList.Rows.Count; i++)
                                {
                                    if (_contactdata.dgvCFileList.Rows[i].Cells[3].Value != null && /*dgvCFileList.Rows[i].Cells[2].Value.ToString() == viewfilename*/ _contactdata.dgvCFileList.Rows[i].Cells[3].Value.ToString().Contains(viewfilename))
                                    {
                                        match_index = i;
                                        search_pass = true;
                                        break;
                                    }
                                }
                                if (search_pass)
                                {
                                    btnContactData_Click(null, null);
                                    if (match_index != 0)
                                    {
                                        _contactdata.dgvCFileList.Rows[0].Selected = false;
                                        _contactdata.dgvCFileList.Rows[match_index].Selected = true;
                                    }
                                    _contactdata.btnFileLoad_Click(_contactdata.btnCFileLoad, null);
                                    //tabDataView.SelectedIndex = 1;
                                    frmMessage fm = new frmMessage("Contact Data Load Success");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                                else // 24.09.09 fail message 추가 - yth
                                {
                                    frmMessage fm = new frmMessage("Contact Data file does not exist");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                            }
                        }
                        else
                        {
                            frmMessage fm = new frmMessage("Please select a file");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                    }
                    break;
                case nameof(_contactdata.btnLoadResult):
                    {
                        if (_contactdata.dgvCFileList.SelectedRows.Count > 0)
                        {
                            int selectedIndex = _contactdata.dgvCFileList.SelectedRows[0].Index;
                            string viewfilename = _contactdata.dgvCFileList.Rows[selectedIndex].Cells[3].Value.ToString().Split('.')[0] + ".dat";
                            _resultdata.dtpDateTime.Value = _contactdata.dtpCDateTime.Value;
                            _resultdata.dtpDateTimeA.Value = _contactdata.dtpCDateTimeA.Value;
                            btnDataSearch_Click(_resultdata.btnDataSearch, null);
                            if (_resultdata.dgvFileList.Rows.Count > 0)
                            {
                                bool search_pass = false;
                                int match_index = -1;
                                for (int i = 0; i < _resultdata.dgvFileList.Rows.Count; i++)
                                {
                                    if (_resultdata.dgvFileList.Rows[i].Cells[3].Value != null && _resultdata.dgvFileList.Rows[i].Cells[3].Value.ToString() == viewfilename)
                                    {
                                        match_index = i;
                                        search_pass = true;
                                        break;
                                    }
                                }

                                if (search_pass)
                                {
                                    btnResultData_Click(null, null);
                                    if (match_index != 0)
                                    {
                                        _resultdata.dgvFileList.Rows[0].Selected = false;
                                        _resultdata.dgvFileList.Rows[match_index].Selected = true;
                                    }
                                    _resultdata.btnFileLoad_Click(_resultdata.btnFileLoad, null);
                                    //tabDataView.SelectedIndex = 0;
                                    frmMessage fm = new frmMessage("Result Data Load Success");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                                else
                                {
                                    frmMessage fm = new frmMessage("Result Data file does not exist");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                            }
                        }
                        else
                        {
                            frmMessage fm = new frmMessage("Please select a file");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                    }
                    break;
            }
#endif
        }

        private void timerCheck_btnLoadData_Pressed_Tick(object sender, EventArgs e)
        {
            if (QueueClass.btnLoadData_Pressed_Queue.Count > 0)
            {
                timerCheck_btnFileLoad_Pressed.Enabled = false;
                var DataType = QueueClass.btnLoadData_Pressed_Queue.Dequeue();
                if (DataType == SEARCH_DATA_TYPE.RESULT) LoadData_Click(_resultdata.btnLoadContact, null);
                else if (DataType == SEARCH_DATA_TYPE.CONTACT) LoadData_Click(_contactdata.btnLoadResult, null);

                QueueClass.btnLoadData_Pressed_Queue.Clear();
                timerCheck_btnFileLoad_Pressed.Enabled = true;
            }
        }
    }
}
