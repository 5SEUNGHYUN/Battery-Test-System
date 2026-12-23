using Monitor.form;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static Monitor.userclass.EnumClass;

namespace Monitor.UserControls
{
    public partial class DataViewControl : UserControl
    {
        frmMain frm;
        private frmProgressbar progressForm;

        #region chartview 멤버변수
        private int Cdataindex = -1;
        private List<Color> channel_color = new List<Color>();
        private int[,] ChartListNum = new int[6, GlobalClass.MAX_CHANNEL];
        private bool title_use = false;
        private List<double> time_data = new List<double>();
        private List<double> time_sampling_data = new List<double>();
        private List<double>[] val_data = new List<double>[GlobalClass.MAX_CHANNEL * 6 + 3 + GlobalClass.MAX_SYSTEM_TEMP_CNT];
        private List<double>[] val_data_temp = new List<double>[GlobalClass.MAX_CHANNEL * 6 + 3 + GlobalClass.MAX_SYSTEM_TEMP_CNT];
        private List<string> ChartList = new List<string>();
        private List<int> ChList = new List<int>();
        private Dictionary<int, bool>[] View_check_enable = new Dictionary<int, bool>[7];
        private bool m_bEntrance = true;

        private bool CoordinateEnable = false;
        private int y1axis_index = -1;  // 3 1 2 4 순서 (curr, volt, temp, vacc)
        private int y2axis_index = -1;
        private int y3axis_index = -1;
        private int y4axis_index = -1;
        private int time_interval_index = 0;

        private ChartDataClass contactData = new ChartDataClass();

        private string saveC_date = string.Empty;
        private string save_date = string.Empty;

        private string save_file_name = string.Empty;

        private string contactSelBay = "0";
        private string contactSelFloor = "0";

        private string resultSelStageBay = "0";
        private string resultSelStageFloor = "0";
        private string contactProcessType = "1";
        private string contactProcessNum = "1";
        private string resultProcessType = "1";
        private string resultProcessNum = "1";
        #endregion

        #region SpecialColumnHeader
        private SpecialColumnHeader Result1Column1 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column2 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column3 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column4 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column5 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);

        private SpecialColumnHeader Result2Column1 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column2 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column3 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column4 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column5 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);

        private SpecialColumnHeader Result3Column1 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column2 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column3 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column4 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column5 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);


        private SpecialColumnHeader Contact1Column1 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact1Column2 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact1Column3 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact1Column4 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);

        private SpecialColumnHeader Contact2Column1 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact2Column2 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact2Column3 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact2Column4 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);

        private SpecialColumnHeader Contact3Column1 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);

        private SpecialColumnHeader Contact3Column2 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact3Column3 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact3Column4 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        #endregion
        public DataViewControl(frmMain frm)
        {
            InitializeComponent();

            this.frm = frm;

            GlobalFunctionClass.DoubleBuffered(dgvFileList, true);
            GlobalFunctionClass.DoubleBuffered(dgvResultDataCh1, true);
            GlobalFunctionClass.DoubleBuffered(dgvResultDataCh2, true);
            GlobalFunctionClass.DoubleBuffered(dgvResultDataCh3, true);
            GlobalFunctionClass.DoubleBuffered(dgvContactDataCh1, true);
            GlobalFunctionClass.DoubleBuffered(dgvContactDataCh2, true);
            GlobalFunctionClass.DoubleBuffered(dgvContactDataCh3, true);
            for (int i = 0; i < View_check_enable.Length; i++)
            {
                View_check_enable[i] = new Dictionary<int, bool>();
            }
        }

        public void AccountEnable(int sel, bool enable)
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                {
                    switch (sel)
                    {
                        case (int)ACCOUNT_GRADE_OBJECT.RESULT_DATA:
                            tableLayoutPanel9.Enabled = enable;
                            break;
                        case (int)ACCOUNT_GRADE_OBJECT.CONTACT_DATA:
                            tableLayoutPanel4.Enabled = enable;
                            break;
                    }
                });
            }
            catch (Exception ex)
            {
                Trace.WriteLine("FacilityManagementControl AccountEnable Exception : " + ex.Message);
            }
        }

        public void BoxSel_Function(int col, int row, int page, bool dataview, DateTime viewdate, string viewfilename)
        {
            cbResultDataCol.SelectedIndex = cbContactDataCol.SelectedIndex = col;
            cbResultDataRow.SelectedIndex = cbContactDataRow.SelectedIndex = row;
            tabDataView.SelectedIndex = page;

            if (dataview)
            {
                dtpDateTime.Value = viewdate;
                dtpDateTimeA.Value = viewdate;
                btnDataSearch_Click(btnDataSearch, null);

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
        }

        private void DgvLoad()
        {
            dgvResultDataCh1.Columns.Add(Result1Column1);
            dgvResultDataCh1.Columns.Add(Result1Column2);
            dgvResultDataCh1.Columns.Add(Result1Column3);
            dgvResultDataCh1.Columns.Add(Result1Column4);
            dgvResultDataCh1.Columns.Add(Result1Column5);
            dgvResultDataCh1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh1.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvResultDataCh2.Columns.Add(Result2Column1);
            dgvResultDataCh2.Columns.Add(Result2Column2);
            dgvResultDataCh2.Columns.Add(Result2Column3);
            dgvResultDataCh2.Columns.Add(Result2Column4);
            dgvResultDataCh2.Columns.Add(Result2Column5);
            dgvResultDataCh2.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh2.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh2.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh2.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh2.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvResultDataCh3.Columns.Add(Result3Column1);
            dgvResultDataCh3.Columns.Add(Result3Column2);
            dgvResultDataCh3.Columns.Add(Result3Column3);
            dgvResultDataCh3.Columns.Add(Result3Column4);
            dgvResultDataCh3.Columns.Add(Result3Column5);
            dgvResultDataCh3.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh3.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh3.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh3.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh3.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvContactDataCh1.Columns.Add(Contact1Column1);
            dgvContactDataCh1.Columns.Add(Contact1Column2);
            dgvContactDataCh1.Columns.Add(Contact1Column3);
            dgvContactDataCh1.Columns.Add(Contact1Column4);
            dgvContactDataCh1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvContactDataCh2.Columns.Add(Contact2Column1);
            dgvContactDataCh2.Columns.Add(Contact2Column2);
            dgvContactDataCh2.Columns.Add(Contact2Column3);
            dgvContactDataCh2.Columns.Add(Contact2Column4);
            dgvContactDataCh2.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh2.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh2.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh2.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvContactDataCh3.Columns.Add(Contact3Column1);
            dgvContactDataCh3.Columns.Add(Contact3Column2);
            dgvContactDataCh3.Columns.Add(Contact3Column3);
            dgvContactDataCh3.Columns.Add(Contact3Column4);
            dgvContactDataCh3.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh3.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh3.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh3.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // SpecialColumn Cb Index Changed Event
            foreach (DataGridViewColumn column in dgvResultDataCh1.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn1_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvResultDataCh2.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn2_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvResultDataCh3.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn3_ComboBoxIndexChanged;
            }

            foreach (DataGridViewColumn column in dgvContactDataCh1.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn1Contact_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvContactDataCh2.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn2Contact_ComboBoxIndexChanged;
            }
            foreach (DataGridViewColumn column in dgvContactDataCh3.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn3Contact_ComboBoxIndexChanged;
            }
        }

        private void DataViewControl_Load(object sender, EventArgs e)
        {
            DgvLoad();

            cbResultDataCol.SelectedIndex = 0;
            cbResultDataRow.SelectedIndex = 0;

            cbContactDataCol.SelectedIndex = 0;
            cbContactDataRow.SelectedIndex = 0;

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
            this.DoubleBuffered = true;


            #endregion


            dtpDateTime.Value = dtpCDateTime.Value = DateTime.Today.AddDays(-1);
            dtpDateTimeA.Value = dtpCDateTimeA.Value = DateTime.Today;
        }

        public CurveDirection GetCurveDirection(double[] data)
        {
            double slope = 0;

            for (int i = 1; i < data.Length; i++)
            {
                slope += data[i] - data[i - 1];
            }

            if (slope > 0)
            {
                return CurveDirection.Upward;
            }
            else
            {
                return CurveDirection.Downward;
            }
        }

        public bool IsCsvFileOpen(string filePath)
        {
            try
            {
                using (FileStream fileStream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }
        }

        public class FileData
        {
            public DateTime Date { get; set; }
            //public int Number { get; set; }
            public string FileName { get; set; }
            //public string FilePath { get; set; }
            public int Bay { get; set; }
            public int Floor { get; set; }
        }

        private void btnDataSearch_Click(object sender, EventArgs e)
        {
            // dgvFileList
            Button b = sender as Button;
            List<FileData> fileList = new List<FileData>();
            switch (b.Name)
            {
                case nameof(btnDataSearch):
                    {
                        bool exist = false;
                        int bay = -1;
                        int floor = -1;
                        int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
                        if (select < 0)
                        {
                            GlobalFunctionClass.PopupWarning("Chamber not connected!");
                            return; 
                        }
                        bay = cbResultDataCol.SelectedIndex + 1;
                        floor = cbResultDataRow.SelectedIndex + 1;

                        // test위해 주석
                        //if (!exist)
                        //{
                        //    MessageBox.Show("The chamber does not exist.");
                        //    return;
                        //}
                        //else
                        {
                            cbContactDataRow.SelectedIndex = cbResultDataRow.SelectedIndex;
                            cbContactDataCol.SelectedIndex = cbResultDataCol.SelectedIndex;
                        }

                        DateTime startDate = dtpDateTime.Value;
                        DateTime endDate = dtpDateTimeA.Value.AddDays(1);

                        string starttime_str = (int.Parse(mtbStartTime.Text.Split(':')[0]) > 23) ? "23:59:59" : mtbStartTime.Text;
                        string endtIme_str = (int.Parse(mtbEndTime.Text.Split(':')[0]) > 23) ? "23:59:59" : mtbEndTime.Text;
                        DateTime startTime = DateTime.ParseExact(starttime_str, "HH:mm:ss", null);
                        DateTime endTime = DateTime.ParseExact(endtIme_str, "HH:mm:ss", null);
                        bool timeCheck = cbTime.Checked;

                        //string stageNum = ((cbContactDataRow.SelectedIndex + 1) + (cbContactDataCol.SelectedIndex) * 5).ToString("D3");

                        //string path = SettingInfoClass.ResultPath + "Stage" + stageNum + "\\";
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

                        dgvFileList.Rows.Clear();
                        // Populate the DataGridView with the sorted data
                        foreach (var fileData in fileList)
                        {
                            // string formattedNumber = fileData.Number.ToString("D3"); // Format Number column with leading zeros
                            string formattedBay = fileData.Bay.ToString("D1");
                            string formattedFloor = fileData.Floor.ToString("D1");
                            string formattedDate = fileData.Date.ToString("yyyy-MM-dd"); // Format Date column as needed
                            dgvFileList.Rows.Add(formattedDate, formattedBay, formattedFloor, fileData.FileName);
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
                case nameof(btnCDataSearch):
                    {
                        //DateList format
                        //yyyyMMdd
                        //FileList format
                        //hhmmss.dat->확장자명도 확인 필요..

                        #region Box Set
                        bool exist = false;

                        int bay = -1;
                        int floor = -1;
                        int select = ChamberSearch(cbContactDataCol.SelectedIndex + 1, cbContactDataRow.SelectedIndex + 1);
                        if (select < 0)
                        {
                            GlobalFunctionClass.PopupWarning("Chamber not connected!");
                            return;
                        }
                        bay = cbContactDataCol.SelectedIndex + 1;
                        floor = cbContactDataRow.SelectedIndex + 1;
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
                            cbContactDataRow.SelectedIndex = cbResultDataRow.SelectedIndex;
                            cbContactDataCol.SelectedIndex = cbResultDataCol.SelectedIndex;
                        }
                        #endregion

                        DateTime startDate = dtpCDateTime.Value;
                        DateTime endDate = dtpCDateTimeA.Value.AddDays(1);

                        string starttime_str = (int.Parse(mtbCStartTime.Text.Split(':')[0]) > 23) ? "23:59:59" : mtbCStartTime.Text;
                        string endtIme_str = (int.Parse(mtbCEndTime.Text.Split(':')[0]) > 23) ? "23:59:59" : mtbCEndTime.Text;
                        DateTime startTime = DateTime.ParseExact(starttime_str, "HH:mm:ss", null);
                        DateTime endTime = DateTime.ParseExact(endtIme_str, "HH:mm:ss", null);
                        bool timeCheck = cbCTime.Checked;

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
                        dgvCFileList.Rows.Clear();

                        // Populate the DataGridView with the sorted data
                        foreach (var fileData in fileList)
                        {
                            // string formattedNumber = fileData.Number.ToString("D3"); // Format Number column with leading zeros
                            string formattedBay = fileData.Bay.ToString("D1");
                            string formattedFloor = fileData.Floor.ToString("D1");
                            string formattedDate = fileData.Date.ToString("yyyy-MM-dd"); // Format Date column as needed
                            dgvCFileList.Rows.Add(formattedDate, formattedBay, formattedFloor, fileData.FileName);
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

        private Dictionary<string, Dictionary<string, string>> Result_data = new Dictionary<string, Dictionary<string, string>>();
        // ch별 data, ch내부 step별 data
        private void btnFileLoad_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnFileLoad):
                    {
                        if (dgvFileList.SelectedRows.Count > 0)
                        {
                            Result_data.Clear();
                            cbStepList.Items.Clear();
                            // label clear
                            lbStageName.Text = "-";
                            lbBatchNo.Text = "-";
                            lbTray1.Text = "-";
                            lbTray2.Text = "-";
                            lbTypeNo.Text = "-";
                            lbStartTime.Text = "-";
                            lbEndTime.Text = "-";

                            int selectedIndex = dgvFileList.SelectedRows[0].Index;
                            string fileName = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString(); // Assuming the file name is in the third column

                            resultSelStageBay = dgvFileList.Rows[selectedIndex].Cells[1].Value.ToString();
                            resultSelStageFloor = dgvFileList.Rows[selectedIndex].Cells[2].Value.ToString();

                            string targetChamberFolderPath = SettingInfoClass.ResultPath + "Stage" + resultSelStageBay + '_' + resultSelStageFloor + "\\";
                            if (DateTime.TryParse(dgvFileList.Rows[selectedIndex].Cells[0].Value.ToString(), out DateTime parsedDate))
                            {
                                save_date = parsedDate.ToString("yyyyMMdd");
                            }
                            //if (DateTime.TryParseExact(fileName.Substring(4, 14), "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime fileDateR))
                            //{
                            //    save_date = fileDateR.ToString("yyyyMMdd");
                            //}
                            string targetFolderPath = targetChamberFolderPath + save_date + "\\";

                            DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                            di = null;

                            di = new DirectoryInfo(targetFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                            di = null;


                            string path = Path.Combine(targetFolderPath, fileName);
                            string Ptype = string.Empty;
                            string Pnumber = string.Empty;
                            string PstartTime = string.Empty;
                            string Pendtime = string.Empty;
                            string Ptrayid = string.Empty;
                            string Prcpid = string.Empty;
                            string ResStep = string.Empty;

                            // xml read
                            try
                            {
                                if (File.Exists(path))
                                {
                                    XmlTextReader xmlReadData = new XmlTextReader(path);
                                    while (xmlReadData.Read())
                                    {
                                        if (xmlReadData.NodeType == XmlNodeType.Element)
                                        {
                                            switch (xmlReadData.Name.Trim())
                                            {
                                                case "Type":
                                                    Ptype = xmlReadData.ReadString().Trim();
                                                    resultProcessType = Ptype;
                                                    Debug.WriteLine("xml read type : " + Ptype);
                                                    break;
                                                case "Number":
                                                    Pnumber = xmlReadData.ReadString().Trim();
                                                    resultProcessNum = Pnumber;
                                                    Debug.WriteLine("xml read number : " + Pnumber);
                                                    break;
                                                case "StartTime":
                                                    PstartTime = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "EndTime":
                                                    Pendtime = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "TrayID":
                                                    Ptrayid = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "RcpID":
                                                    Prcpid = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "Step":
                                                    ResStep = xmlReadData.ReadString().Trim();
                                                    break;
                                            }
                                            if (xmlReadData.Name.Trim().Contains("Ch"))
                                            {
                                                string ch = xmlReadData.Name.Substring(2, (xmlReadData.Name.Length - 2));
                                                string data = xmlReadData.ReadString().Trim();
                                                string step = data.Split(',')[1];

                                                AddDataToResultData(ch, step, data);
                                            }
                                        }
                                    }
                                    xmlReadData.Close();
                                    xmlReadData.Dispose();
                                    xmlReadData = null;

                                    lbStageName.Text = resultSelStageBay + "_" + resultSelStageFloor;

                                    if ((Ptype != string.Empty) && (Pnumber != string.Empty)) lbTypeNo.Text = Ptype + "-" + Pnumber;
                                    else lbTypeNo.Text = "-";

                                    //if (DateTime.TryParseExact(save_date + fileName.Split('.')[0], "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                                    //{
                                    //    lbStartTime.Text = fileDate.ToString("yyyy-MM-dd HH:mm:ss");
                                    //}
                                    //lbEndTime.Text = File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm:ss"); // EndTime은 일단 파일 마지막 수정 시간으로 불러오기
                                    lbStartTime.Text = PstartTime;

                                    if (Pendtime != string.Empty) lbEndTime.Text = Pendtime;

                                    // rcp 정보 불러와서 스텝정보 받아오기 - Local인 경우에만 가능, MES 레시피인 경우 결과 데이터에서 불러오기
                                    if (ResStep.Split(',').Length > 0)
                                    {
                                        for (int i = 0; i < ResStep.Split(',').Length; i++)
                                        {
                                            cbStepList.Items.Add(ResStep.Split(',')[i]);
                                        }
                                    }

                                    if (cbStepList.Items.Count > 0) cbStepList.SelectedIndex = 0;
                                }
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine("xml read fail : " + ex.Message);
                            }
                        }
                        else
                        {
                            frmMessage fm = new frmMessage("No file selected.");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                    }
                    break;
                case nameof(btnCFileLoad):
                    {
                        if (dgvCFileList.SelectedRows.Count > 0)
                        {
                            int select = ChamberSearch(cbContactDataCol.SelectedIndex + 1, cbContactDataRow.SelectedIndex + 1);
                            if (select < 0)
                            {
                                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                                return;
                            }
                            // ftp sbc->local
                            ///*
                            int selectedIndex = dgvCFileList.SelectedRows[0].Index;
                            saveC_date = dgvCFileList.Rows[selectedIndex].Cells[0].Value.ToString().Replace("-", ""); // format : 2024-01-21
                                                                                                                      //int StateNum = int.Parse(dgvCFileList.Rows[selectedIndex].Cells[1].Value.ToString()); // format : 2024-01-21

                            // index로 변경 필요..
                            //int boxsel = -1;
                            //bool exist = false;
                            //for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                            //{
                            //    if (GlobalClass.Chamber[i].sbc_client != null)
                            //    {
                            //        int box_index_t = ((GlobalClass.Chamber[i].floor) + (5 * (GlobalClass.Chamber[i].bay) - 1));
                            //        if (box_index_t == StateNum)
                            //        {
                            //            exist = true;
                            //            boxsel = i;
                            //            break;
                            //        }
                            //    }
                            //}
                            //if (boxsel < 0 || !exist)
                            //{
                            //    MessageBox.Show("The chamber does not exist.");
                            //    return;
                            //}

                            string fileName = dgvCFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                            save_file_name = fileName.Split('.')[0];
                            string url = @"ftp://" + GlobalClass.Chamber[select].ip_sbc + @"/run/media/mmcblk0p2/app/contact_result/" + saveC_date + "/" + fileName;
                            contactSelBay = dgvCFileList.Rows[selectedIndex].Cells[1].Value.ToString();
                            contactSelFloor = dgvCFileList.Rows[selectedIndex].Cells[2].Value.ToString();
                            string targetChamberFolderPath = SettingInfoClass.CResultPath + "Stage" + contactSelBay + '_' + contactSelFloor + "\\";// + save_date + "\\";
                            string targetFolderPath = targetChamberFolderPath + saveC_date + "\\";

                            DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                            di = null;

                            di = new DirectoryInfo(targetFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                            di = null;

                            long filelength = 0;
                            string Dpath = targetFolderPath + save_file_name + ".cdat";
                            FtpWebRequest request_len = (FtpWebRequest)WebRequest.Create(url);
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

                            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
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
                                                Trace.WriteLine("DataViewControl Contact Data Load exception");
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
                            request.Abort();
                            request = null;
                            //*/

                            //string Dpath = SettingInfoClass.CResultPath + "143533.dat";

                            // contact data review
                            Cdataindex = contactData.Contact_Load(Dpath);
                            if (Cdataindex > -1)
                            {
                                dgvContactDataCh1.SuspendLayout();
                                dgvContactDataCh2.SuspendLayout();
                                dgvContactDataCh3.SuspendLayout();

                                DataGridView dgv = null;
                                dgvContactDataCh1.Rows.Clear();
                                dgvContactDataCh2.Rows.Clear();
                                dgvContactDataCh3.Rows.Clear();

                                //int channelCount = Result_data.Keys.Count;
                                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                                {
                                    string[] addtemp = new string[5];
                                    addtemp[0] = (i + 1).ToString();
                                    if (i < 24) dgv = dgvContactDataCh1;
                                    else if (i < 48) dgv = dgvContactDataCh2;
                                    else dgv = dgvContactDataCh3;
                                    addtemp[1] = "-";
                                    addtemp[2] = "-";
                                    addtemp[3] = "-";
                                    addtemp[4] = "-";
                                    //addtemp[5] = "-";
                                    //addtemp[6] = "-";

                                    string insertedTime = $"T{contactData.cinfo.writeCdata[Cdataindex].insertedtime.hour:D2}:{contactData.cinfo.writeCdata[Cdataindex].insertedtime.minute:D2}:" +
                                                $"{contactData.cinfo.writeCdata[Cdataindex].insertedtime.second:D2}.{contactData.cinfo.writeCdata[Cdataindex].insertedtime.millisecond:D3}";

                                    addtemp[1] = Contact_Data_Return(GetComboBoxIndexForColumn(1, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                                    addtemp[2] = Contact_Data_Return(GetComboBoxIndexForColumn(2, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                                    addtemp[3] = Contact_Data_Return(GetComboBoxIndexForColumn(3, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                                    addtemp[4] = Contact_Data_Return(GetComboBoxIndexForColumn(4, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                                    //addtemp[5] = Contact_Data_Return(GetComboBoxIndexForColumn(5, dgv), insertedTime, contactData.cinfo.writeCdata[0].data[i]);
                                    //addtemp[6] = Contact_Data_Return(GetComboBoxIndexForColumn(6, dgv), insertedTime, contactData.cinfo.writeCdata[0].data[i]);

                                    dgv.Rows.Add(addtemp);
                                    addtemp = null;
                                }
                                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                                {
                                    int rowIndex = 0;
                                    if (i < 24)
                                    {
                                        dgv = dgvContactDataCh1;
                                        rowIndex = i;
                                    }
                                    else if (i < 48)
                                    {
                                        dgv = dgvContactDataCh2;
                                        rowIndex = i - 24;
                                    }
                                    else
                                    {
                                        dgv = dgvContactDataCh3;
                                        rowIndex = i - 48;
                                    }
                                    string insertedTime = $"T{contactData.cinfo.writeCdata[Cdataindex].insertedtime.hour:D2}:{contactData.cinfo.writeCdata[Cdataindex].insertedtime.minute:D2}:" +
                                                $"{contactData.cinfo.writeCdata[Cdataindex].insertedtime.second:D2}.{contactData.cinfo.writeCdata[Cdataindex].insertedtime.millisecond:D3}";
                                    dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                                    dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                                    dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                                    dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                                    for (int columnIndex = 1; columnIndex <= 4; columnIndex++)
                                    {
                                        int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                                        if (SettingInfoClass.Color_cVolt_Use && (columnItem == (int)CResultViewIndex.Volt || columnItem == (int)CResultViewIndex.DeltaVolt))
                                        {
                                            double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltStart_Col);
                                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltMid_Col);
                                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltEnd_Col);
                                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cVoltMin_Val, SettingInfoClass.Color_cVoltMid_Val, SettingInfoClass.Color_cVoltMax_Val, value, startCol, midCol, endCol, 0);
                                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                                        }
                                        else if (SettingInfoClass.Color_cCurr_Use && columnItem == (int)CResultViewIndex.Curr)
                                        {
                                            double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrStart_Col);
                                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrMid_Col);
                                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrEnd_Col);
                                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cCurrMin_Val, SettingInfoClass.Color_cCurrMid_Val, SettingInfoClass.Color_cCurrMax_Val, value, startCol, midCol, endCol, 0);
                                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                                        }
                                        else if (SettingInfoClass.Color_cTemp_Use && (columnItem == (int)CResultViewIndex.BatTemp || columnItem == (int)CResultViewIndex.BdTemp))
                                        {
                                            double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempStart_Col);
                                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempMid_Col);
                                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempEnd_Col);
                                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cTempMin_Val, SettingInfoClass.Color_cTempMid_Val, SettingInfoClass.Color_cTempMax_Val, value, startCol, midCol, endCol, 0);
                                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                                        }
                                    }
                                }
                                dgvContactDataCh1.ResumeLayout();
                                dgvContactDataCh2.ResumeLayout();
                                dgvContactDataCh3.ResumeLayout();
                            }
                            else
                            {
                                frmMessage fm = new frmMessage("No data.");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                        }
                        else
                        {
                            frmMessage fm = new frmMessage("No file selected.");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                    }
                    break;
            }
        }

        private void SetCellForeColor(DataGridViewCell cell, Color backgroundColor)
        {
            // 배경색에 따라 글자색 동적으로 설정
            int luminance = (int)(0.299 * backgroundColor.R + 0.587 * backgroundColor.G + 0.114 * backgroundColor.B);
            cell.Style.ForeColor = luminance > 128 ? Color.Black : Color.White;
            cell.Style.SelectionForeColor = luminance > 128 ? Color.Black : Color.White;
        }

        private void cbStepList_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvResultDataCh1.SuspendLayout();
            dgvResultDataCh2.SuspendLayout();
            dgvResultDataCh3.SuspendLayout();

            //string selectedChannel = cbStepList.SelectedItem.ToString().Substring(0, 1);
            string selectedChannel = cbStepList.SelectedItem.ToString().Split('.')[0];
            DataGridView dgv = null;
            dgvResultDataCh1.Rows.Clear();
            dgvResultDataCh2.Rows.Clear();
            dgvResultDataCh3.Rows.Clear();

            //int channelCount = Result_data.Keys.Count;
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                string[] addtemp = new string[7];
                addtemp[0] = (i + 1).ToString();
                if (i < 24) dgv = dgvResultDataCh1;
                else if (i < 48) dgv = dgvResultDataCh2;
                else dgv = dgvResultDataCh3;
                addtemp[1] = "-";
                addtemp[2] = "-";
                addtemp[3] = "-";
                addtemp[4] = "-";
                addtemp[5] = "-";
                addtemp[6] = "-";
                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedChannel))
                {
                    string step1Data = Result_data[channelName][selectedChannel];
                    string[] values = step1Data.Split(',');
                    addtemp[1] = Real_Data_Return(GetComboBoxIndexForColumn(1, dgv), i, values);
                    addtemp[2] = Real_Data_Return(GetComboBoxIndexForColumn(2, dgv), i, values);
                    addtemp[3] = Real_Data_Return(GetComboBoxIndexForColumn(3, dgv), i, values);
                    addtemp[4] = Real_Data_Return(GetComboBoxIndexForColumn(4, dgv), i, values);
                    addtemp[5] = Real_Data_Return(GetComboBoxIndexForColumn(5, dgv), i, values);
                    addtemp[6] = Real_Data_Return(GetComboBoxIndexForColumn(6, dgv), i, values);
                }
                dgv.Rows.Add(addtemp);
                addtemp = null;
            }

            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                int rowIndex = 0;
                if (i < 24)
                {
                    dgv = dgvResultDataCh1;
                    rowIndex = i;
                }
                else if (i < 48)
                {
                    dgv = dgvResultDataCh2;
                    rowIndex = i - 24;
                }
                else
                {
                    dgv = dgvResultDataCh3;
                    rowIndex = i - 48;
                }
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedChannel))
                {
                    string step1Data = Result_data[channelName][selectedChannel];
                    string[] values = step1Data.Split(',');
                    for (int columnIndex = 1; columnIndex <= 5; columnIndex++)
                    {
                        int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                        if (SettingInfoClass.Color_rVolt_Use && (columnItem == (int)ResultViewIndex.Volt || columnItem == (int)ResultViewIndex.PreVolt))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rVoltMin_Val, SettingInfoClass.Color_rVoltMid_Val, SettingInfoClass.Color_rVoltMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rCurr_Use && columnItem == (int)ResultViewIndex.Curr)
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rCurrMin_Val, SettingInfoClass.Color_rCurrMid_Val, SettingInfoClass.Color_rCurrMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rTemp_Use && (columnItem == (int)ResultViewIndex.BatTemp || columnItem == (int)ResultViewIndex.BdTemp))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rTempMin_Val, SettingInfoClass.Color_rTempMid_Val, SettingInfoClass.Color_rTempMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                    }
                }
            }
            dgvResultDataCh1.ResumeLayout();
            dgvResultDataCh2.ResumeLayout();
            dgvResultDataCh3.ResumeLayout();
        }

        private string Contact_Data_Return(int index, string insertedTime, ContactResultChannelData contactdata)
        {
            // / 10.0 필요
            string ret = string.Empty;
            switch (index)
            {
                case (int)CResultViewIndex.Volt:
                    ret = (contactdata.voltage / 10.0).ToString();
                    break;
                case (int)CResultViewIndex.DeltaVolt:
                    ret = (contactdata.deltavoltage / 10.0).ToString();
                    break;
                case (int)CResultViewIndex.Curr:
                    ret = (contactdata.current / 10.0).ToString();
                    break;
                case (int)CResultViewIndex.Capa:
                    ret = (contactdata.capacity / 10.0).ToString();
                    break;
                case (int)CResultViewIndex.Fault:
                    int fault = contactdata.error_code;
                    if (fault < GlobalClass.FaultList.Length) ret = GlobalClass.FaultList[fault];
                    else if (fault < 96) ret = "GP" + (fault - 80).ToString();
                    else if (fault < GlobalClass.SafetyMaxIndex) ret = "OP" + (fault - 95).ToString();
                    break;
                case (int)CResultViewIndex.BatTemp:
                    ret = (contactdata.battery_temperature / 10.0).ToString();
                    break;
                case (int)CResultViewIndex.BdTemp:
                    ret = (contactdata.board_temperature / 10.0).ToString();
                    break;
                case (int)CResultViewIndex.Time:
                    ret = insertedTime;
                    break;
                default:
                    ret = "Undefined";
                    break;
            }
            return ret;
        }

        private string Real_Data_Return(int index, int ch, string[] realdata)
        {
            // realdata index
            // stepno
            // opmode
            // stopc
            // fault
            // inserteddate
            // volt
            // curr
            // capa
            // prevolt
            // bdtemp
            // battemp
            string ret = string.Empty;
            switch (index)
            {
                //case (int)MeasureIndex.OpStatus:
                //  ret = GlobalClass.CompleteList[int.Parse(realdata[(int)ResultIndex.].ChComplete)];
                //break;
                case (int)ResultViewIndex.Volt:
                    ret = realdata[(int)ResultIndex.Volt];
                    break;
                case (int)ResultViewIndex.PreVolt:
                    ret = realdata[(int)ResultIndex.Prevolt];
                    break;
                case (int)ResultViewIndex.Curr:
                    ret = realdata[(int)ResultIndex.Curr];
                    break;
                case (int)ResultViewIndex.Capa:
                    ret = realdata[(int)ResultIndex.Capa];
                    break;
                case (int)ResultViewIndex.Fault:
                    int fault = int.Parse(realdata[(int)ResultIndex.Fault]);
                    if (fault < GlobalClass.FaultList.Length) ret = GlobalClass.FaultList[fault];
                    else if (fault < 96) ret = "RS" + (fault - 80).ToString();
                    else if (fault < GlobalClass.SafetyMaxIndex) ret = "SS" + (fault - 95).ToString();
                    break;
                case (int)ResultViewIndex.OpMode:
                    //int alive = 0;
                    //bool alive_flag = int.TryParse(realdata[ch].Alive, out alive);
                    //if (alive_flag && (alive > 0))
                    {
                        ret = GlobalClass.OpModeList[int.Parse(realdata[(int)ResultIndex.Opmode])];
                        //if (realdata[ch].InsertedDate == null) ret = "ver " + (alive / 100.0).ToString("F2");
                    }
                    //else ret = "Empty";
                    break;
                case (int)ResultViewIndex.BatTemp:
                    ret = realdata[(int)ResultIndex.Battemp];
                    break;
                case (int)ResultViewIndex.BdTemp:
                    ret = realdata[(int)ResultIndex.Bdtemp];
                    break;
                case (int)ResultViewIndex.Time:
                    ret = realdata[(int)ResultIndex.Inserteddate];
                    break;
                case (int)ResultViewIndex.StopCon:
                    ret = GlobalClass.StopToOpModeList[int.Parse(realdata[(int)ResultIndex.Stopc])];
                    //int sel_stoptoopmode = int.Parse(realdata[ch].ChStopC);
                    //if (sel_stoptoopmode == 0 || realdata[ch].ChOpMode != "0")
                    //ret = GlobalClass.StopToOpModeList[int.Parse(realdata[ch].CurChOpMode)];
                    //else
                    //ret = GlobalClass.StopList[sel_stoptoopmode]; // 검은색
                    break;
                case (int)ResultViewIndex.Cell_ID:
                    ret = realdata[(int)ResultIndex.Cell_ID];
                    break;
                default:
                    ret = "Undefined";
                    break;
            }
            return ret;
        }

        private int GetComboBoxIndexForColumn(int columnIndex, DataGridView dgv)
        {
            if (columnIndex >= 0 && columnIndex < dgv.Columns.Count)
            {
                DataGridViewColumn column = dgv.Columns[columnIndex];
                if (column is SpecialColumnHeader specialColumn)
                {
                    return specialColumn.ComboBoxIndex;
                }
            }
            return -1; // Indicate column not found or not of the expected type
        }

        private void AddDataToResultData(string channel, string step, string data)
        {
            if (Result_data.ContainsKey(channel))
            {
                // 이미 해당 채널의 데이터가 있는 경우
                // channelData는 Result_data 내부의 내부 Dictionary에 대한 참조, channelData Add 시 Result_data의 이미 저장된 Dictionary를 Add하는 것과 동일
                // channelData에 대한 모든 변경 사항은 메모리에 있는 동일한 Dictionary 개체를 참조, Result_data Dictionry에 반영 됨
                Dictionary<string, string> channelData = Result_data[channel];
                if (!channelData.ContainsKey(step))
                {
                    channelData.Add(step, data);
                }
            }
            else
            {
                // 해당 채널의 데이터가 없는 경우
                Dictionary<string, string> channelData = new Dictionary<string, string>();
                channelData.Add(step, data);
                Result_data.Add(channel, channelData);
            }
        }

        private void btnDefaultSet_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnDefaultSet1):
                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Volt, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.PreVolt, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.Curr, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.Capa, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Time, dgvResultDataCh1);

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Volt, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.PreVolt, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.Curr, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.Capa, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Time, dgvResultDataCh2);

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Volt, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.PreVolt, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.Curr, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.Capa, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Time, dgvResultDataCh3);
                    break;
                case nameof(btnDefaultSet2):
                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.OpMode, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.BatTemp, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.BdTemp, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.StopCon, dgvResultDataCh1);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Fault, dgvResultDataCh1);

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.OpMode, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.BatTemp, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.BdTemp, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.StopCon, dgvResultDataCh2);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Fault, dgvResultDataCh2);

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.OpMode, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.BatTemp, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.BdTemp, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.StopCon, dgvResultDataCh3);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Fault, dgvResultDataCh3);
                    break;
                case nameof(btnCDefaultSet1):
                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.Volt, dgvContactDataCh1);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.DeltaVolt, dgvContactDataCh1);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Curr, dgvContactDataCh1);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Capa, dgvContactDataCh1);

                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.Volt, dgvContactDataCh2);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.DeltaVolt, dgvContactDataCh2);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Curr, dgvContactDataCh2);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Capa, dgvContactDataCh2);

                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.Volt, dgvContactDataCh3);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.DeltaVolt, dgvContactDataCh3);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Curr, dgvContactDataCh3);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Capa, dgvContactDataCh3);
                    break;
                case nameof(btnCDefaultSet2):
                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.BatTemp, dgvContactDataCh1);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.BdTemp, dgvContactDataCh1);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Fault, dgvContactDataCh1);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Time, dgvContactDataCh1);

                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.BatTemp, dgvContactDataCh2);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.BdTemp, dgvContactDataCh2);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Fault, dgvContactDataCh2);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Time, dgvContactDataCh2);

                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.BatTemp, dgvContactDataCh3);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.BdTemp, dgvContactDataCh3);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Fault, dgvContactDataCh3);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Time, dgvContactDataCh3);
                    break;
            }
        }

        private void btnFolderOpen_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnRsFolderOpen):
                    {
                        string folderPath = SettingInfoClass.ResultPath;
                        if (System.IO.Directory.Exists(folderPath))
                        {
                            Process.Start("explorer.exe", folderPath);
                        }
                    }
                    break;
                case nameof(btnConFolderOpen):
                    {
                        string folderPath = SettingInfoClass.CResultPath;
                        if (System.IO.Directory.Exists(folderPath))
                        {
                            Process.Start("explorer.exe", folderPath);
                        }
                    }
                    break;
            }
        }

        private void btnCsvSave_Click(object sender, EventArgs e)   // 2024.06.28 xml 수정
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnRsCsvSave):
                    {
                        // dgvFileList 선택된 file이 있는 경우에 실행
                        if (dgvFileList.SelectedRows.Count > 0)
                        {
                            // data load
                            bool pass = false;
                            int selectedIndex = dgvFileList.SelectedRows[0].Index;
                            string fileName = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString();

                            string targetChamberFolderPath = SettingInfoClass.ResultPath + "Stage" + resultSelStageBay + '_' + resultSelStageFloor + "\\";
                            string targetFolderPath = targetChamberFolderPath + save_date + "\\";

                            DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                            di = null;

                            di = new DirectoryInfo(targetFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                            di = null;

                            string path = Path.Combine(targetFolderPath, fileName);
                            Dictionary<string, Dictionary<string, string>> load_data = new Dictionary<string, Dictionary<string, string>>();
                            string Ptype = string.Empty;
                            string Pnumber = string.Empty;
                            string PstartTime = string.Empty;
                            string Pendtime = string.Empty;
                            string Ptrayid = string.Empty;
                            string Prcpid = string.Empty;
                            string Pstepinfo = string.Empty;
                            List<string> stepinfo = new List<string>();
                            List<string> chList = new List<string>();

                            try
                            {
                                if (File.Exists(path))
                                {
                                    XmlTextReader xmlReadData = new XmlTextReader(path);
                                    while (xmlReadData.Read())
                                    {
                                        if (xmlReadData.NodeType == XmlNodeType.Element)
                                        {
                                            switch (xmlReadData.Name.Trim())
                                            {
                                                case "Type":
                                                    Ptype = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "Number":
                                                    Pnumber = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "StartTime":
                                                    PstartTime = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "EndTime":
                                                    Pendtime = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "TrayID":
                                                    Ptrayid = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "RcpID":
                                                    Prcpid = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "Step":
                                                    Pstepinfo = xmlReadData.ReadString().Trim();
                                                    if (Pstepinfo.Split(',').Length > 0)
                                                    {
                                                        for (int i = 0; i < Pstepinfo.Split(',').Length; i++)
                                                        {
                                                            stepinfo.Add(Pstepinfo.Split(',')[i]);
                                                        }
                                                    }
                                                    break;
                                            }

                                            if (xmlReadData.Name.Trim().StartsWith("Ch") && xmlReadData.Name.Trim().Length <= 4)  // Ch1~Ch72 이외 다른 Node가 포함되어서 조건 추가함
                                            {
                                                string ch = xmlReadData.Name.Substring(2, (xmlReadData.Name.Length - 2));
                                                string data = xmlReadData.ReadString().Trim();
                                                string step = data.Split(',')[1];

                                                if (load_data.ContainsKey(ch))
                                                {
                                                    Dictionary<string, string> channelData = load_data[ch];
                                                    if (!channelData.ContainsKey(step))
                                                    {
                                                        channelData.Add(step, data);
                                                        chList.Add(ch);
                                                    }
                                                }
                                                else
                                                {
                                                    // 해당 채널의 데이터가 없는 경우
                                                    Dictionary<string, string> channelData = new Dictionary<string, string>();
                                                    channelData.Add(step, data);
                                                    load_data.Add(ch, channelData);
                                                }
                                            }
                                        }
                                    }
                                    xmlReadData.Close();
                                    xmlReadData.Dispose();
                                    xmlReadData = null;
                                }
                                pass = true;
                            }
                            catch (Exception ex)
                            {
                                pass = false;
                                System.Diagnostics.Debug.WriteLine("Csv Save fail(xml read fail) : " + ex.Message);
                            }
                            // data csv save
                            // xml file format
                            // stepno, opmode, stopc, fault, inserteddate, volt, curr, capa, prevolt, bdtemp, battemp
                            // inserteddate, stepno, opmode, stopc, fault, volt, curr, capa, prevolt, bdtemp, battemp
                            targetChamberFolderPath = SettingInfoClass.ResultPath + "Stage" + resultSelStageBay + '_' + resultSelStageFloor + "\\";
                            targetFolderPath = targetChamberFolderPath + save_date + "\\";

                            string destpath = Path.Combine(targetFolderPath, fileName.Split('.')[0] + ".csv");
                            FileStream fs = null;
                            StreamWriter sw = null;
                            Encoding ec = null;
                            try
                            {
                                if (File.Exists(destpath)) File.Delete(destpath);

                                fs = new FileStream(destpath, FileMode.OpenOrCreate, FileAccess.Write);
                                ec = new UTF8Encoding(false);
                                sw = new StreamWriter(fs, ec);

                                string writeinfo = string.Empty;
                                writeinfo = "Result Data";
                                sw.WriteLine(writeinfo);
                                fs.Seek(0, SeekOrigin.End);
                                writeinfo = "ProcessType,ProcessNumber,TrayID,RcpID,StartTime,EndTime";
                                for (int i = 0; i < stepinfo.Count; i++)
                                {
                                    writeinfo += ",Step" + (i + 1).ToString();
                                }
                                sw.WriteLine(writeinfo);
                                fs.Seek(0, SeekOrigin.End);
                                writeinfo = Ptype + "," + Pnumber + "," + Ptrayid + "," + Prcpid + "," + (Convert.ToDateTime(PstartTime)).ToString("yyyy-MM-ddTHH:mm:ss") + "," + (Convert.ToDateTime(Pendtime)).ToString("yyyy-MM-ddTHH:mm:ss");
                                for (int i = 0; i < stepinfo.Count; i++)
                                {
                                    writeinfo += "," + stepinfo[i];
                                }
                                sw.WriteLine(writeinfo);
                                fs.Seek(0, SeekOrigin.End);

                                string writeColumn = "InsertedDate";
                                for (int i = 0; i < load_data.Count; i++) // 8ch만 하는경우 j+1로 넣으면 안 됨 - ??
                                {
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Step_num";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Operation_mode";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Stop_condition";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Error_code";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Voltage";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Current";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Capacity";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_PM_Voltage";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Board_Temperature";
                                    writeColumn += ",Ch" + chList[i].ToString() + "_Battery_Temperature";
                                }


                                sw.WriteLine(writeColumn);
                                fs.Seek(0, SeekOrigin.End);

                                int maxCnt = load_data.Values.Max(innerDict => innerDict.Count);
                                writeColumn = string.Empty;
                                string ch = string.Empty, step = string.Empty;

                                for (int i = 0; i < maxCnt; i++)
                                {
                                    bool isCheckedTimeDataFirst = false;
                                    step = (i + 1).ToString();
                                    for (int j = 0; j < load_data.Count; j++)
                                    {
                                        ch = (j + 1).ToString();
                                        if (load_data[ch][step].Split(',')[0].Length >= 2 && !isCheckedTimeDataFirst) // time data 저장
                                        {
                                            string TimeData = load_data[ch][step].Split(',')[0];
                                            writeColumn = writeColumn.Insert(0, TimeData);

                                            isCheckedTimeDataFirst = true;

                                            // LINQ(string.Join, Take 및 Skip) 사용 Time부분만 제외 후 합치기
                                            writeColumn += "," + string.Join(",", load_data[ch][step].Split(',').Take(0).Concat(load_data[ch][step].Split(',').Skip(1)));
                                        }
                                        else
                                        {
                                            // LINQ(string.Join, Take 및 Skip) 사용 Time부분만 제외 후 합치기
                                            writeColumn += "," + string.Join(",", load_data[ch][step].Split(',').Take(0).Concat(load_data[ch][step].Split(',').Skip(1)));
                                        }
                                    }
                                    sw.WriteLine(writeColumn);
                                    writeColumn = string.Empty;
                                }
                                sw.Flush();
                                pass = true;
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine("Csv Save fail : " + ex.Message);
                                pass = false;
                            }
                            finally
                            {
                                if (fs != null)
                                {
                                    sw.Close();
                                    sw.Dispose();
                                }
                                if (sw != null)
                                {
                                    fs.Close();
                                    fs.Dispose();
                                }
                            }
                            stepinfo = null;
                            load_data = null;
                            chList = null;

                            if (pass)
                            {
                                frmMessage fm = new frmMessage("Csv file save success.");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                            else
                            {
                                frmMessage fm = new frmMessage("Csv file save Failed.");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                        }
                        else
                        {
                            frmMessage fm = new frmMessage("No file selected.");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                    }
                    break;
                case nameof(btnConCsvSave):
                    {
#if true // 추가 필요
                        // data load 시에만
                        if (contactData.Cdatacount > 0)
                        {
                            string targetChamberFolderPath = SettingInfoClass.CResultPath + "Stage" + contactSelBay + '_' + contactSelFloor + "\\";// + save_date + "\\";
                            string targetFolderPath = targetChamberFolderPath + saveC_date + "\\";

                            DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                            di = null;

                            di = new DirectoryInfo(targetFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                            di = null;

                            string path = targetFolderPath + "\\" + save_file_name + ".csv";

                            bool ret = false;
                            bool msg = false;
                            string exception = string.Empty;
                            string csvpath = path;

                            FileStream fs = null;
                            StreamWriter sw = null;
                            Encoding ec = null;
                            try
                            {
                                if (File.Exists(path)) File.Delete(path);

                                fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                                ec = new UTF8Encoding(false);
                                sw = new StreamWriter(fs, ec);

                                string header = "Contact Data";
                                sw.WriteLine(header);
                                fs.Seek(0, SeekOrigin.End);

                                string wrireColumn = string.Empty;
                                wrireColumn = "InsertedDate";

                                for (int j = 0; j < GlobalClass.MAX_CHANNEL_BIT; j++)
                                {
                                    uint value = contactData.cinfo.writeChead.channel_bit[j]; // binary data

                                    for (int bit = 0; bit < 32; bit++)
                                    {
                                        if ((value & (1u << bit)) != 0) // ch bit true 시 if문 진입
                                        {
                                            int ch = 0;
                                            if (j == 0) ch = (bit + 1);
                                            else if (j == 1) ch = (bit + 1 + 32);
                                            else ch = (bit + 1 + 64);

                                            wrireColumn += ",Ch" + ch.ToString() + "_Error_code";
                                            wrireColumn += ",Ch" + ch.ToString() + "_Voltage";
                                            wrireColumn += ",Ch" + ch.ToString() + "_Delta_Voltage";
                                            wrireColumn += ",Ch" + ch.ToString() + "_Current";
                                            wrireColumn += ",Ch" + ch.ToString() + "_Capacity";
                                            wrireColumn += ",Ch" + ch.ToString() + "_Board_Temperature";
                                            wrireColumn += ",Ch" + ch.ToString() + "_Battery_Temperature";
                                        }
                                    }
                                }


                                sw.WriteLine(wrireColumn);
                                fs.Seek(0, SeekOrigin.End);

                                List<string>[] interval_data = new List<string>[GlobalClass.MAX_CHANNEL];
                                int[] interval_end_check = new int[GlobalClass.MAX_CHANNEL];

                                for (int j = 0; j < GlobalClass.MAX_CHANNEL; j++)
                                {
                                    interval_data[j] = new List<string>();
                                    interval_data[j].Capacity = 30;
                                    interval_data[j].Clear();
                                    interval_end_check[j] = 0;
                                }

                                UInt16[] stop_cond = new UInt16[GlobalClass.MAX_CHANNEL];
                                Array.Clear(stop_cond, 0, GlobalClass.MAX_CHANNEL);
                                for (int j = 0; j < contactData.Cdatacount; j++)
                                {
                                    string formattedTime = $"T{contactData.cinfo.writeCdata[j].insertedtime.hour:D2}:{contactData.cinfo.writeCdata[j].insertedtime.minute:D2}:" +
                                    $"{contactData.cinfo.writeCdata[j].insertedtime.second:D2}.{contactData.cinfo.writeCdata[j].insertedtime.millisecond:D3}";
                                    string writeData = string.Empty;

                                    writeData = formattedTime;

                                    string ch_data = string.Empty;
                                    for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                    {
                                        ch_data = string.Empty;
                                        if ((contactData.cinfo.writeChead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0) // ch bit true 시 if문 진입
                                        {
                                            ch_data += "," + contactData.cinfo.writeCdata[j].data[ch].error_code.ToString();
                                            ch_data += "," + (contactData.cinfo.writeCdata[j].data[ch].voltage / 10.0).ToString();
                                            ch_data += "," + (contactData.cinfo.writeCdata[j].data[ch].deltavoltage / 10.0).ToString();
                                            ch_data += "," + (contactData.cinfo.writeCdata[j].data[ch].current / 10.0).ToString();
                                            ch_data += "," + (contactData.cinfo.writeCdata[j].data[ch].capacity / 10.0).ToString();
                                            ch_data += "," + (contactData.cinfo.writeCdata[j].data[ch].board_temperature / 10.0).ToString();
                                            ch_data += "," + (contactData.cinfo.writeCdata[j].data[ch].battery_temperature / 10.0).ToString();
                                            interval_data[ch].Add(ch_data);
                                            writeData += ch_data;
                                        }
                                    }
                                    sw.WriteLine(writeData);
                                    fs.Seek(0, SeekOrigin.End);
                                }
                                sw.Flush();
                                ret = true;
                            }
                            catch (IOException)
                            {
                                ret = false;
                                msg = true;
                            }
                            catch (Exception ex)
                            {
                                exception = ex.Message;
                                Console.WriteLine("frmChartOptionView CSV_Create() Exception ex : " + ex.ToString());
                            }
                            finally
                            {
                                if (fs != null)
                                {
                                    sw.Close();
                                    sw.Dispose();
                                }
                                if (sw != null)
                                {
                                    fs.Close();
                                    fs.Dispose();
                                }
                            }

                            if (!ret)
                            {
                                if (msg)
                                {
                                    frmMessage fm = new frmMessage("CSV File Save Fail!(Close open files)");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                                else
                                {
                                    frmMessage fm = new frmMessage("CSV File Save Fail!(" + exception + ")");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                            }
                            else
                            {
                                frmMessage fm = new frmMessage("CSV File Save Successful");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                        }
                        else
                        {
                            frmMessage fm = new frmMessage("CSV File Save Fail!(No data was loaded)");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
#endif
                    }
                    break;
            }
        }
        
        private void btnProcessInfo_Click(object sender, EventArgs e)
        {
            int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
            if (select < 0)
            {
                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                return;
            }
            int bay = cbResultDataCol.SelectedIndex + 1;
            int floor = cbResultDataRow.SelectedIndex + 1;

            int ChamberNum = (6 * (bay - 1)) + (floor);
            frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[ChamberNum - 1].Box.recipe);
            frc.StartPosition = FormStartPosition.CenterScreen;
            frc.ShowDialog();
            frc.Dispose();
            frc = null;
        }

        private void cbTime_CheckedChanged(object sender, EventArgs e)
        {
            if (cbTime.Checked)
            {
                mtbStartTime.Enabled = true;
                mtbEndTime.Enabled = true;
            }
            else
            {
                mtbStartTime.Enabled = false;
                mtbEndTime.Enabled = false;
            }
        }

        private void mtbStartTime_Validated(object sender, EventArgs e)
        {
            MaskedTextBox mtb = sender as MaskedTextBox;
            if (!mtb.MaskCompleted)
            {
                // 사용자가 빈칸을 입력한 경우
                int underscoreIndex = mtb.Text.IndexOf(' ');
                int temp = mtb.Text.Length;
                while (underscoreIndex != -1)
                {
                    // 빈칸을 "0"으로 채워줍니다.
                    mtb.Text = mtb.Text.Remove(underscoreIndex, 1).Insert(underscoreIndex, "0");

                    // 다음 빈칸을 찾습니다.
                    underscoreIndex = mtb.Text.IndexOf(' ');
                    Application.DoEvents();
                    Thread.Sleep(1);
                }
            }
        }

        private void ChangeComboBoxIndexForColumn(int columnIndex, int newComboBoxIndex, DataGridView dgv)
        {
            if (columnIndex >= 0 && columnIndex < dgv.Columns.Count)
            {
                DataGridViewColumn column = dgv.Columns[columnIndex];
                if (column is SpecialColumnHeader specialColumn)
                {
                    specialColumn.ComboBoxIndex = newComboBoxIndex;
                }
            }
        }

        private void SpecialColumn1_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            //System.Diagnostics.Debug.WriteLine("Cb Selection Changed");
            DataGridView dgv = dgvResultDataCh1;
            int startindex = 0;
            int endindex = GlobalClass.MAX_CHANNEL / 3;
            dgv.SuspendLayout();
            string selectedStep = cbStepList.SelectedItem.ToString().Substring(0, 1);
            dgv.Rows.Clear();
            for (int i = startindex; i < endindex; i++)
            {
                string[] addtemp = new string[7];
                addtemp[0] = (i + 1).ToString();
                addtemp[1] = "-";
                addtemp[2] = "-";
                addtemp[3] = "-";
                addtemp[4] = "-";
                addtemp[5] = "-";
                addtemp[6] = "-";
                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedStep))
                {
                    string step1Data = Result_data[channelName][selectedStep];
                    string[] values = step1Data.Split(',');
                    addtemp[1] = Real_Data_Return(GetComboBoxIndexForColumn(1, dgv), i, values);
                    addtemp[2] = Real_Data_Return(GetComboBoxIndexForColumn(2, dgv), i, values);
                    addtemp[3] = Real_Data_Return(GetComboBoxIndexForColumn(3, dgv), i, values);
                    addtemp[4] = Real_Data_Return(GetComboBoxIndexForColumn(4, dgv), i, values);
                    addtemp[5] = Real_Data_Return(GetComboBoxIndexForColumn(5, dgv), i, values);
                    addtemp[6] = Real_Data_Return(GetComboBoxIndexForColumn(6, dgv), i, values);
                }
                dgv.Rows.Add(addtemp);
                addtemp = null;
            }

            string selectedChannel = cbStepList.SelectedItem.ToString().Split('.')[0];
            for (int i = startindex; i < endindex; i++)
            {
                int rowIndex = 0;
                rowIndex = i - startindex;
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedChannel))
                {
                    string step1Data = Result_data[channelName][selectedChannel];
                    string[] values = step1Data.Split(',');
                    for (int columnIndex = 1; columnIndex <= 5; columnIndex++)
                    {
                        int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                        if (SettingInfoClass.Color_rVolt_Use && (columnItem == (int)ResultViewIndex.Volt || columnItem == (int)ResultViewIndex.PreVolt))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rVoltMin_Val, SettingInfoClass.Color_rVoltMid_Val, SettingInfoClass.Color_rVoltMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rCurr_Use && columnItem == (int)ResultViewIndex.Curr)
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rCurrMin_Val, SettingInfoClass.Color_rCurrMid_Val, SettingInfoClass.Color_rCurrMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rTemp_Use && (columnItem == (int)ResultViewIndex.BatTemp || columnItem == (int)ResultViewIndex.BdTemp))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rTempMin_Val, SettingInfoClass.Color_rTempMid_Val, SettingInfoClass.Color_rTempMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                    }
                }
            }
            dgv.ResumeLayout();
        }

        private void SpecialColumn2_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            DataGridView dgv = dgvResultDataCh2;
            int startindex = GlobalClass.MAX_CHANNEL / 3;
            int endindex = GlobalClass.MAX_CHANNEL / 3 * 2;
            dgv.SuspendLayout();
            string selectedStep = cbStepList.SelectedItem.ToString().Substring(0, 1);
            dgv.Rows.Clear();
            for (int i = startindex; i < endindex; i++)
            {
                string[] addtemp = new string[7];
                addtemp[0] = (i + 1).ToString();
                addtemp[1] = "-";
                addtemp[2] = "-";
                addtemp[3] = "-";
                addtemp[4] = "-";
                addtemp[5] = "-";
                addtemp[6] = "-";
                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedStep))
                {
                    string step1Data = Result_data[channelName][selectedStep];
                    string[] values = step1Data.Split(',');
                    addtemp[1] = Real_Data_Return(GetComboBoxIndexForColumn(1, dgv), i, values);
                    addtemp[2] = Real_Data_Return(GetComboBoxIndexForColumn(2, dgv), i, values);
                    addtemp[3] = Real_Data_Return(GetComboBoxIndexForColumn(3, dgv), i, values);
                    addtemp[4] = Real_Data_Return(GetComboBoxIndexForColumn(4, dgv), i, values);
                    addtemp[5] = Real_Data_Return(GetComboBoxIndexForColumn(5, dgv), i, values);
                    addtemp[6] = Real_Data_Return(GetComboBoxIndexForColumn(6, dgv), i, values);
                }
                dgv.Rows.Add(addtemp);
                addtemp = null;
            }
            string selectedChannel = cbStepList.SelectedItem.ToString().Split('.')[0];
            for (int i = startindex; i < endindex; i++)
            {
                int rowIndex = 0;
                rowIndex = i - startindex;
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedChannel))
                {
                    string step1Data = Result_data[channelName][selectedChannel];
                    string[] values = step1Data.Split(',');
                    for (int columnIndex = 1; columnIndex <= 5; columnIndex++)
                    {
                        int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                        if (SettingInfoClass.Color_rVolt_Use && (columnItem == (int)ResultViewIndex.Volt || columnItem == (int)ResultViewIndex.PreVolt))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rVoltMin_Val, SettingInfoClass.Color_rVoltMid_Val, SettingInfoClass.Color_rVoltMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rCurr_Use && columnItem == (int)ResultViewIndex.Curr)
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rCurrMin_Val, SettingInfoClass.Color_rCurrMid_Val, SettingInfoClass.Color_rCurrMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rTemp_Use && (columnItem == (int)ResultViewIndex.BatTemp || columnItem == (int)ResultViewIndex.BdTemp))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rTempMin_Val, SettingInfoClass.Color_rTempMid_Val, SettingInfoClass.Color_rTempMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                    }
                }
            }
            dgv.ResumeLayout();
        }

        private void SpecialColumn3_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            DataGridView dgv = dgvResultDataCh3;
            int startindex = GlobalClass.MAX_CHANNEL / 3 * 2;
            int endindex = GlobalClass.MAX_CHANNEL;
            dgv.SuspendLayout();
            string selectedStep = cbStepList.SelectedItem.ToString().Substring(0, 1);
            dgv.Rows.Clear();
            for (int i = startindex; i < endindex; i++)
            {
                string[] addtemp = new string[7];
                addtemp[0] = (i + 1).ToString();
                addtemp[1] = "-";
                addtemp[2] = "-";
                addtemp[3] = "-";
                addtemp[4] = "-";
                addtemp[5] = "-";
                addtemp[6] = "-";
                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedStep))
                {
                    string step1Data = Result_data[channelName][selectedStep];
                    string[] values = step1Data.Split(',');
                    addtemp[1] = Real_Data_Return(GetComboBoxIndexForColumn(1, dgv), i, values);
                    addtemp[2] = Real_Data_Return(GetComboBoxIndexForColumn(2, dgv), i, values);
                    addtemp[3] = Real_Data_Return(GetComboBoxIndexForColumn(3, dgv), i, values);
                    addtemp[4] = Real_Data_Return(GetComboBoxIndexForColumn(4, dgv), i, values);
                    addtemp[5] = Real_Data_Return(GetComboBoxIndexForColumn(5, dgv), i, values);
                    addtemp[6] = Real_Data_Return(GetComboBoxIndexForColumn(6, dgv), i, values);
                }
                dgv.Rows.Add(addtemp);
                addtemp = null;
            }
            string selectedChannel = cbStepList.SelectedItem.ToString().Split('.')[0];
            for (int i = startindex; i < endindex; i++)
            {
                int rowIndex = 0;
                rowIndex = i - startindex;
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                string channelName = (i + 1).ToString();
                if (Result_data.ContainsKey(channelName) && Result_data[channelName].ContainsKey(selectedChannel))
                {
                    string step1Data = Result_data[channelName][selectedChannel];
                    string[] values = step1Data.Split(',');
                    for (int columnIndex = 1; columnIndex <= 5; columnIndex++)
                    {
                        int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                        if (SettingInfoClass.Color_rVolt_Use && (columnItem == (int)ResultViewIndex.Volt || columnItem == (int)ResultViewIndex.PreVolt))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rVoltEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rVoltMin_Val, SettingInfoClass.Color_rVoltMid_Val, SettingInfoClass.Color_rVoltMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rCurr_Use && columnItem == (int)ResultViewIndex.Curr)
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rCurrEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rCurrMin_Val, SettingInfoClass.Color_rCurrMid_Val, SettingInfoClass.Color_rCurrMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                        else if (SettingInfoClass.Color_rTemp_Use && (columnItem == (int)ResultViewIndex.BatTemp || columnItem == (int)ResultViewIndex.BdTemp))
                        {
                            double.TryParse(Real_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), i, values), out double value);
                            Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempStart_Col);
                            Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempMid_Col);
                            Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_rTempEnd_Col);
                            Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_rTempMin_Val, SettingInfoClass.Color_rTempMid_Val, SettingInfoClass.Color_rTempMax_Val, value, startCol, midCol, endCol, 0);
                            dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                            SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                        }
                    }
                }
            }
            dgv.ResumeLayout();
        }

        private void SpecialColumn1Contact_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            int startindex = 0;
            int endindex = GlobalClass.MAX_CHANNEL / 3;
            DataGridView dgv = dgvContactDataCh1;
            dgv.SuspendLayout();
            try
            {
                if (contactData.cinfo.writeCdata.Count > 0 && Cdataindex > -1)
                {
                    for (int i = startindex; i < endindex; i++)
                    {
                        string[] addtemp = new string[5];
                        addtemp[0] = (i + 1).ToString();
                        addtemp[1] = "-";
                        addtemp[2] = "-";
                        addtemp[3] = "-";
                        addtemp[4] = "-";

                        string insertedTime = $"T{contactData.cinfo.writeCdata[Cdataindex].insertedtime.hour:D2}:{contactData.cinfo.writeCdata[Cdataindex].insertedtime.minute:D2}:" +
                                    $"{contactData.cinfo.writeCdata[Cdataindex].insertedtime.second:D2}.{contactData.cinfo.writeCdata[Cdataindex].insertedtime.millisecond:D3}";

                        addtemp[1] = Contact_Data_Return(GetComboBoxIndexForColumn(1, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[2] = Contact_Data_Return(GetComboBoxIndexForColumn(2, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[3] = Contact_Data_Return(GetComboBoxIndexForColumn(3, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[4] = Contact_Data_Return(GetComboBoxIndexForColumn(4, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        
                        dgv.Rows[i].SetValues(addtemp);
                        addtemp = null;


                        int rowIndex = 0;
                        rowIndex = i;
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                        for (int columnIndex = 1; columnIndex <= 4; columnIndex++)
                        {
                            int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                            if (SettingInfoClass.Color_cVolt_Use && (columnItem == (int)CResultViewIndex.Volt || columnItem == (int)CResultViewIndex.DeltaVolt))
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cVoltMin_Val, SettingInfoClass.Color_cVoltMid_Val, SettingInfoClass.Color_cVoltMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                            else if (SettingInfoClass.Color_cCurr_Use && columnItem == (int)CResultViewIndex.Curr)
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cCurrMin_Val, SettingInfoClass.Color_cCurrMid_Val, SettingInfoClass.Color_cCurrMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                            else if (SettingInfoClass.Color_cTemp_Use && (columnItem == (int)CResultViewIndex.BatTemp || columnItem == (int)CResultViewIndex.BdTemp))
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cTempMin_Val, SettingInfoClass.Color_cTempMid_Val, SettingInfoClass.Color_cTempMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Dataview timerRealData Exception Throw (ex:{ex.ToString()})");
            }
            dgv.ResumeLayout();
        }

        private void SpecialColumn2Contact_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            int startindex = GlobalClass.MAX_CHANNEL / 3;
            int endindex = GlobalClass.MAX_CHANNEL / 3 * 2;
            DataGridView dgv = dgvContactDataCh2;
            dgv.SuspendLayout();
            try
            {
                if (contactData.cinfo.writeCdata.Count > 0 && Cdataindex > -1)
                {
                    for (int i = startindex; i < endindex; i++)
                    {
                        string[] addtemp = new string[5];
                        addtemp[0] = (i + 1).ToString();
                        addtemp[1] = "-";
                        addtemp[2] = "-";
                        addtemp[3] = "-";
                        addtemp[4] = "-";

                        string insertedTime = $"T{contactData.cinfo.writeCdata[Cdataindex].insertedtime.hour:D2}:{contactData.cinfo.writeCdata[Cdataindex].insertedtime.minute:D2}:" +
                                    $"{contactData.cinfo.writeCdata[Cdataindex].insertedtime.second:D2}.{contactData.cinfo.writeCdata[Cdataindex].insertedtime.millisecond:D3}";

                        addtemp[1] = Contact_Data_Return(GetComboBoxIndexForColumn(1, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[2] = Contact_Data_Return(GetComboBoxIndexForColumn(2, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[3] = Contact_Data_Return(GetComboBoxIndexForColumn(3, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[4] = Contact_Data_Return(GetComboBoxIndexForColumn(4, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);

                        dgv.Rows[i - startindex].SetValues(addtemp);
                        addtemp = null;


                        int rowIndex = 0;
                        rowIndex = i - 24;
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                        for (int columnIndex = 1; columnIndex <= 4; columnIndex++)
                        {
                            int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                            if (SettingInfoClass.Color_cVolt_Use && (columnItem == (int)CResultViewIndex.Volt || columnItem == (int)CResultViewIndex.DeltaVolt))
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cVoltMin_Val, SettingInfoClass.Color_cVoltMid_Val, SettingInfoClass.Color_cVoltMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                            else if (SettingInfoClass.Color_cCurr_Use && columnItem == (int)CResultViewIndex.Curr)
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cCurrMin_Val, SettingInfoClass.Color_cCurrMid_Val, SettingInfoClass.Color_cCurrMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                            else if (SettingInfoClass.Color_cTemp_Use && (columnItem == (int)CResultViewIndex.BatTemp || columnItem == (int)CResultViewIndex.BdTemp))
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cTempMin_Val, SettingInfoClass.Color_cTempMid_Val, SettingInfoClass.Color_cTempMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Dataview timerRealData Exception Throw (ex:{ex.ToString()})");
            }
            dgv.ResumeLayout();
        }

        private void SpecialColumn3Contact_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            int startindex = GlobalClass.MAX_CHANNEL / 3 * 2;
            int endindex = GlobalClass.MAX_CHANNEL;
            DataGridView dgv = dgvContactDataCh3;
            dgv.SuspendLayout();
            try
            {
                if (contactData.cinfo.writeCdata.Count > 0 && Cdataindex > -1)
                {
                    for (int i = startindex; i < endindex; i++)
                    {
                        string[] addtemp = new string[5];
                        addtemp[0] = (i + 1).ToString();
                        addtemp[1] = "-";
                        addtemp[2] = "-";
                        addtemp[3] = "-";
                        addtemp[4] = "-";

                        string insertedTime = $"T{contactData.cinfo.writeCdata[Cdataindex].insertedtime.hour:D2}:{contactData.cinfo.writeCdata[Cdataindex].insertedtime.minute:D2}:" +
                                    $"{contactData.cinfo.writeCdata[Cdataindex].insertedtime.second:D2}.{contactData.cinfo.writeCdata[Cdataindex].insertedtime.millisecond:D3}";

                        addtemp[1] = Contact_Data_Return(GetComboBoxIndexForColumn(1, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[2] = Contact_Data_Return(GetComboBoxIndexForColumn(2, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[3] = Contact_Data_Return(GetComboBoxIndexForColumn(3, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);
                        addtemp[4] = Contact_Data_Return(GetComboBoxIndexForColumn(4, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]);

                        dgv.Rows[i - startindex].SetValues(addtemp);
                        addtemp = null;

                        int rowIndex = 0;
                        rowIndex = i - 48;
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                        dgv.Rows[rowIndex].Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                        for (int columnIndex = 1; columnIndex <= 4; columnIndex++)
                        {
                            int columnItem = GetComboBoxIndexForColumn(columnIndex, dgv);
                            if (SettingInfoClass.Color_cVolt_Use && (columnItem == (int)CResultViewIndex.Volt || columnItem == (int)CResultViewIndex.DeltaVolt))
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cVoltEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cVoltMin_Val, SettingInfoClass.Color_cVoltMid_Val, SettingInfoClass.Color_cVoltMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                            else if (SettingInfoClass.Color_cCurr_Use && columnItem == (int)CResultViewIndex.Curr)
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cCurrEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cCurrMin_Val, SettingInfoClass.Color_cCurrMid_Val, SettingInfoClass.Color_cCurrMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                            else if (SettingInfoClass.Color_cTemp_Use && (columnItem == (int)CResultViewIndex.BatTemp || columnItem == (int)CResultViewIndex.BdTemp))
                            {
                                double.TryParse(Contact_Data_Return(GetComboBoxIndexForColumn(columnIndex, dgv), insertedTime, contactData.cinfo.writeCdata[Cdataindex].data[i]), out double value);
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_cTempEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_cTempMin_Val, SettingInfoClass.Color_cTempMid_Val, SettingInfoClass.Color_cTempMax_Val, value, startCol, midCol, endCol, 0);
                                dgv.Rows[rowIndex].Cells[columnIndex].Style.BackColor = dgv.Rows[rowIndex].Cells[columnIndex].Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgv.Rows[rowIndex].Cells[columnIndex], ChangeC);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Dataview timerRealData Exception Throw (ex:{ex.ToString()})");
            }
            dgv.ResumeLayout();
        }

        private void btnViewChart_Click(object sender, EventArgs e)
        {
            bool fail = false;
            Process ps = new Process();
            ps.StartInfo.FileName = SettingInfoClass.LocalPath + @"\MonitorAnalysis.exe";
            //GraphPath
            try
            {
                ps.Start();
                ps.WaitForExit(1000);
            }
            catch
            {
                LogClass.LogAdd("Analysis module error! There is no excution module to run!", HISTORY_LEVEL.LOW);
                fail = true;
            }
            ps.Dispose();

            if (fail)
            {
                frmMessage fm = new frmMessage("Analysis module error! There is no excution module to run!");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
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

        private void btnRawDown_Click(object sender, EventArgs e)
        {
            ////기존
            //frmRawDataDown frc = new frmRawDataDown(frm, boxsel);
            //frc.StartPosition = FormStartPosition.CenterScreen;
            //frc.Show();
            int select=ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
            if(select<0)
            {
                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                return;
            }

            // 24.05.30 raw data download - result 파일과 매칭되는 raw data를 자동으로 download, frmRawDataDown 삭제
            if (dgvFileList.SelectedRows.Count > 0)
            {
                try
                {
                    if (GlobalClass.Chamber[select].sbc_client != null)
                    {
                        Thread ProgressThread = new Thread(ShowProgressForm);
                        ProgressThread.Start();
                    }
                    else
                    {
                        frmMessage fm = new frmMessage("Chamber is not connected");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                catch (Exception ex)
                {
                    GlobalFunctionClass.PopupWarning("Download Raw Data Fail(Exception:" + ex.Message + ")");
                }
            }
            else
            {
                frmMessage fm = new frmMessage("File Not Selected");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void ShowProgressForm()
        {
            progressForm = new frmProgressbar(false);
            progressForm.StartPosition = FormStartPosition.CenterScreen;
            // Start the progress bar animation
            progressForm.StartProgressBar();

            progressForm.progressBar1.Style = ProgressBarStyle.Blocks;
            Thread transferThread = new Thread(PerformFileTransfer);
            transferThread.Start();

            // Display the progress form
            Application.Run(progressForm);
        }

        private void PerformFileTransfer()
        {
            bool ret = false;

            if (dgvFileList.SelectedRows.Count > 0)
            {
                this.Invoke((MethodInvoker)delegate
                {
                // pc - dgv date/ stagename/ fileName ex) 2024-04-03/001/173547_TEST-Precharge-2.xml
                // sbc - 20240214/173547.dat
                // 매칭되는 날짜 파일 찾기

                // 해당 폴더가 있는지 확인, 폴더가 있으면 파일이 있는지 확인, 파일이 있다면 불러오기
                int selectedIndex = dgvFileList.SelectedRows[0].Index;
                    string fileName = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString().Split('.')[0].Split('_')[0] + ".dat"; // 173547_TEST-Precharge-2.xml
                string date = string.Empty;
                //string stageNum = dgvFileList.Rows[selectedIndex].Cells[1].Value.ToString();   // 2024.06.27 stageNum 삭제 , bay floor만 씀 
                //string targetChamberFolderPath = SettingInfoClass.ChartPath + "Stage" + stageNum + "\\";
                string targetChamberFolderPath = SettingInfoClass.ChartPath + "\\";
                    if (DateTime.TryParse(dgvFileList.Rows[selectedIndex].Cells[0].Value.ToString(), out DateTime parsedDate)) // 1. 2024-04-03 -> 20240403 으로 변경
                {
                        date = parsedDate.ToString("yyyyMMdd");
                    }
                //string targetFolderPath = targetChamberFolderPath + date + "\\";
                string targetFolderPath = SettingInfoClass.ChartPath + date + "\\";
                    int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
                    if (select < 0)
                    {
                        GlobalFunctionClass.PopupWarning("Chamber not connected!");
                        return;
                    }
                    string url = @"ftp://" + GlobalClass.Chamber[select].ip_sbc + @"/run/media/mmcblk0p2/app/result/" + date + "/" + fileName;

                //DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                //if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath); 
                //di = null;

                DirectoryInfo di = new DirectoryInfo(targetFolderPath);
                    if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                    di = null;
                    string Dpath = Path.Combine(targetFolderPath, fileName);

                    bool fileExists = FtpFileExists(url, "admin", "admin1234!@#$");
                    if (fileExists)
                    {
                        long filelength = 0;
                        FtpWebRequest request_len = (FtpWebRequest)WebRequest.Create(url);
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
                            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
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
                                                Trace.WriteLine("frmChartOptionView exception");
                                            }
                                        }
                                    }
                                }
                            }
                            catch (WebException ex)
                            {
                                progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                                frmMessage fm = new frmMessage(ex.Message);
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                            request.Abort();
                            request = null;
                        }
                        ret = true;
                    }
                    else
                    {
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        frmMessage fm = new frmMessage("Raw data file does not exist");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                    if (ret)
                    {
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        frmMessage fm = new frmMessage("Raw data download complete");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                });
            }
            else
            {
                frmMessage fm = new frmMessage("FileNot Selected");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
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

        private bool FtpFileExists(string ftpPath, string username, string password)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpPath);
            request.Method = WebRequestMethods.Ftp.GetFileSize;
            request.Credentials = new NetworkCredential(username, password);

            try
            {
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                response.Close();
                return true;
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

        private void btnRsCodeList_Click(object sender, EventArgs e)
        {
            frmErrorPack fer = new frmErrorPack();
            fer.StartPosition = FormStartPosition.CenterScreen;
            fer.Show();
        }

        private void LoadData_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;

            switch (b.Name)
            {
                case nameof(btnLoadContact):
                    {
                        if (dgvFileList.SelectedRows.Count > 0)
                        {
                            int selectedIndex = dgvFileList.SelectedRows[0].Index;
                            string viewfilename = dgvFileList.Rows[selectedIndex].Cells[2].Value.ToString().Split('.')[0];// + ".dat";
                            dtpCDateTime.Value = dtpDateTime.Value;
                            dtpCDateTimeA.Value = dtpDateTimeA.Value;
                            btnDataSearch_Click(btnCDataSearch, null);
                            if (dgvCFileList.Rows.Count > 0)
                            {
                                bool search_pass = false;
                                for (int i = 0; i < dgvCFileList.Rows.Count; i++)
                                {
                                    if (dgvCFileList.Rows[i].Cells[2].Value != null && /*dgvCFileList.Rows[i].Cells[2].Value.ToString() == viewfilename*/ dgvCFileList.Rows[i].Cells[2].Value.ToString().Contains(viewfilename))
                                    {
                                        search_pass = true;
                                        dgvCFileList.Rows[i].Selected = true;
                                        break;
                                    }
                                }
                                if (search_pass)
                                {
                                    btnFileLoad_Click(btnCFileLoad, null);
                                    tabDataView.SelectedIndex = 1;
                                    frmMessage fm = new frmMessage("Contact Data Load Success");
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
                case nameof(btnLoadResult):
                    {
                        if (dgvCFileList.SelectedRows.Count > 0)
                        {
                            int selectedIndex = dgvCFileList.SelectedRows[0].Index;
                            string viewfilename = dgvCFileList.Rows[selectedIndex].Cells[3].Value.ToString().Split('.')[0] + ".xml";
                            dtpDateTime.Value = dtpCDateTime.Value;
                            dtpDateTimeA.Value = dtpCDateTimeA.Value;
                            btnDataSearch_Click(btnDataSearch, null);
                            if (dgvFileList.Rows.Count > 0)
                            {
                                bool search_pass = false;
                                for (int i = 0; i < dgvFileList.Rows.Count; i++)
                                {
                                    if (dgvFileList.Rows[i].Cells[3].Value != null && dgvFileList.Rows[i].Cells[3].Value.ToString() == viewfilename)
                                    {
                                        search_pass = true;
                                        dgvFileList.Rows[i].Selected = true;
                                        break;
                                    }
                                }

                                if (search_pass)
                                {
                                    btnFileLoad_Click(btnFileLoad, null);
                                    tabDataView.SelectedIndex = 0;
                                    frmMessage fm = new frmMessage("Result Data Load Success");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                                else
                                {
                                    //MessageBox.Show("Fail to Load Result Data");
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
        }

        private void btnColorChange_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch(b.Name)
            {
                case nameof(btnColorChange):
                    {
                        frmColorChange fcc = new frmColorChange((int)ColorChangeIndex.Result);
                        fcc.StartPosition = FormStartPosition.CenterScreen;
                        fcc.Show();
                    }
                    break;
                case nameof(btnConColorChange):
                    {
                        frmColorChange fcc = new frmColorChange((int)ColorChangeIndex.Contact);
                        fcc.StartPosition = FormStartPosition.CenterScreen;
                        fcc.Show();
                    }
                    break;
            }
        }

        private void btnDataRecovery_Click(object sender, EventArgs e)
        {

        }
    }
}
