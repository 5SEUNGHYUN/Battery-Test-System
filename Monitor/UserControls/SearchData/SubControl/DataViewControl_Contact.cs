using Monitor.form;
using Monitor.userclass;
using Monitor.UserControls.SearchData.SubControl;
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

namespace Monitor.UserControls.SearchData.SubControl
{
    public partial class DataViewControl_Contact : UserControl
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

        private string save_file_name = string.Empty;

        private string contactSelBay = "0";
        private string contactSelFloor = "0";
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

        private SpecialColumnHeader Contact4Column1 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact4Column2 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact4Column3 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        private SpecialColumnHeader Contact4Column4 = new SpecialColumnHeader
            (GlobalClass.ContactComboList, GlobalClass.contactDgvWidth);
        #endregion

        public DataViewControl_Contact()
        {
            InitializeComponent();

            //this.frm = frm;

            GlobalFunctionClass.DoubleBuffered(dgvCFileList, true);
            GlobalFunctionClass.DoubleBuffered(dgvContactDataCh1, true);
            GlobalFunctionClass.DoubleBuffered(dgvContactDataCh2, true);
            GlobalFunctionClass.DoubleBuffered(dgvContactDataCh3, true);
            GlobalFunctionClass.DoubleBuffered(dgvContactDataCh4, true);
            for (int i = 0; i < View_check_enable.Length; i++)
            {
                View_check_enable[i] = new Dictionary<int, bool>();
            }
        }

        private void cbCTime_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCTime.Checked)
            {
                mtbCStartTime.Enabled = true;
                mtbCEndTime.Enabled = true;
            }
            else
            {
                mtbCStartTime.Enabled = false;
                mtbCEndTime.Enabled = false;
            }
        }

        private void mtbCStartTime_Validated(object sender, EventArgs e)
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
        public class FileData
        {
            public DateTime Date { get; set; }
            //public int Number { get; set; }
            public string FileName { get; set; }
            //public string FilePath { get; set; }
            public int Bay { get; set; }
            public int Floor { get; set; }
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
        private void btnCDataSearch_Click(object sender, EventArgs e)
        {
            QueueClass.btnDataSearch_Pressed_Queue.Enqueue(SEARCH_DATA_TYPE.CONTACT);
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
        private void SetCellForeColor(DataGridViewCell cell, Color backgroundColor)
        {
            // 배경색에 따라 글자색 동적으로 설정
            int luminance = (int)(0.299 * backgroundColor.R + 0.587 * backgroundColor.G + 0.114 * backgroundColor.B);
            cell.Style.ForeColor = luminance > 128 ? Color.Black : Color.White;
            cell.Style.SelectionForeColor = luminance > 128 ? Color.Black : Color.White;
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
                    else if (fault < 96) ret = "RS" + (fault - 80).ToString();
                    else if (fault < GlobalClass.SafetyMaxIndex) ret = "SS" + (fault - 95).ToString();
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
        private void btnProcessInfo_Click(object sender, EventArgs e)
        {
            int select = ChamberSearch(cbContactDataCol.SelectedIndex + 1, cbContactDataRow.SelectedIndex + 1);
            if (select < 0)
            {
                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                return;
            }
            int bay = cbContactDataCol.SelectedIndex + 1;
            int floor = cbContactDataRow.SelectedIndex + 1;

            int ChamberNum = (6 * (bay - 1)) + (floor);
            frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[ChamberNum - 1].Box.recipe);
            frc.StartPosition = FormStartPosition.CenterScreen;
            frc.ShowDialog();
            frc.Dispose();
            frc = null;
        }
        private void btnFolderOpen_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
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

        private void LoadData_Click(object sender, EventArgs e)
        {
            QueueClass.btnLoadData_Pressed_Queue.Enqueue(SEARCH_DATA_TYPE.CONTACT);
        }
        private void btnCsvSave_Click(object sender, EventArgs e)   // 2024.06.28 xml 수정
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnConCsvSave):
                    {
#if true
                        if (dgvCFileList.SelectedRows.Count > 0)
                        {
                            int select = ChamberSearch(cbContactDataCol.SelectedIndex + 1, cbContactDataRow.SelectedIndex + 1);
                            if (select < 0)
                            {
                                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                                return;
                            }

                            // data load
                            bool pass = false;
                            int selectedIndex = dgvCFileList.SelectedRows[0].Index;
                            string fileName = dgvCFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                            save_file_name = fileName.Split('.')[0];
                            string date = string.Empty;
                            if (DateTime.TryParse(dgvCFileList.Rows[selectedIndex].Cells[0].Value.ToString(), out DateTime parsedDate))
                            {
                                date = parsedDate.ToString("yyyyMMdd");
                            }
                            contactSelBay = dgvCFileList.Rows[selectedIndex].Cells[1].Value.ToString();
                            contactSelFloor = dgvCFileList.Rows[selectedIndex].Cells[2].Value.ToString();
                            string targetChamberFolderPath = SettingInfoClass.CResultPath + "Stage" + contactSelBay + '_' + contactSelFloor + "\\";
                            string targetFolderPath = targetChamberFolderPath + date + "\\";
                            string addr = string.Empty;
                            if (GlobalClass.Chamber[select].sbc_client != null) addr = GlobalClass.Chamber[select].sbc_client.Address;

                            string url = @"ftp://" + addr + @"/run/media/mmcblk0p2/app/contact_result/" + date + "/" + fileName;

                            DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                            di = null;

                            di = new DirectoryInfo(targetFolderPath);
                            if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                            di = null;

                            contactData.Clear_Contact();
                            int Contact_Load_From_FTP_ret = contactData.Contact_Load_From_FTP(url, "admin", "admin1234!@#$");
                            if (Contact_Load_From_FTP_ret > -1)
                            {
                                if (contactData.Cdatacount > 0)
                                {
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
                            }
                            else
                            {
                                frmMessage fm = new frmMessage("CSV File Save Fail!(No data was loaded)");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                        }
#endif
                    }
                    break;
            }
        }
        private void btnColorChange_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnConColorChange):
                    {
                        frmColorChange fcc = new frmColorChange((int)ColorChangeIndex.Contact);
                        fcc.StartPosition = FormStartPosition.CenterScreen;
                        fcc.Show();
                    }
                    break;
            }
        }
        private void btnRsCodeList_Click(object sender, EventArgs e)
        {
            frmErrorPack fer = new frmErrorPack();
            fer.StartPosition = FormStartPosition.CenterScreen;
            fer.Show();
        }
        public void btnFileLoad_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnCFileLoad):
                    {
                        if (dgvCFileList.SelectedRows.Count > 0)
                        {
                            contactData.Clear_Contact();
                            // label clear
                            lbCStageName.Text = "-";
                            lbCStartTime.Text = "-";
                            lbCEndTime.Text = "-";
                            
                            int selectedIndex = dgvCFileList.SelectedRows[0].Index;
                            string fileName = dgvCFileList.Rows[selectedIndex].Cells[3].Value.ToString();


                            if (DateTime.TryParse(dgvCFileList.Rows[selectedIndex].Cells[0].Value.ToString(), out DateTime parsedDate))
                            {
                                saveC_date = parsedDate.ToString("yyyyMMdd");
                            }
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
#if false   // 20250103 ftp 파일 다운로드 삭제 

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
#endif
                            DateTime lastModifiedDate = new DateTime();
                            FtpWebRequest request_date = (FtpWebRequest)WebRequest.Create(url); // 20241230 일단 EndTime ftp 서버 파일 마지막 수정일자로 가져옴
                            request_date.Method = WebRequestMethods.Ftp.GetDateTimestamp;
                            request_date.Credentials = new NetworkCredential("root", "root");
                            try
                            {
                                using (FtpWebResponse response = (FtpWebResponse)request_date.GetResponse())
                                {
                                    lastModifiedDate = response.LastModified;
                                }
                            }
                            catch { }
                            request_date.Abort();
                            request_date = null;

                            // contact data review
                            Cdataindex = contactData.Contact_Load_From_FTP(url, "admin", "admin1234!@#$");
                            if (Cdataindex > -1 && contactData.Cdatacount > 0)
                            {
                                lbCStageName.Text = ($"{bay}_{floor}");
                                lbCStartTime.Text = ($"{parsedDate.ToString("yyyy-MM-dd ")}{fileName.Substring(0, 2)}:{fileName.Substring(2, 2)}:{fileName.Substring(4, 2)}");
                                lbCEndTime.Text = ($"{lastModifiedDate.ToString("yyyy-MM-dd ")}{contactData.cinfo.writeCdata[contactData.Cdatacount - 1].insertedtime.hour:D2}:{contactData.cinfo.writeCdata[contactData.Cdatacount - 1].insertedtime.minute:D2}:{contactData.cinfo.writeCdata[contactData.Cdatacount - 1].insertedtime.second:D2}");

                                dgvContactDataCh1.SuspendLayout();
                                dgvContactDataCh2.SuspendLayout();
                                dgvContactDataCh3.SuspendLayout();
                                dgvContactDataCh4.SuspendLayout();

                                DataGridView dgv = null;
                                dgvContactDataCh1.Rows.Clear();
                                dgvContactDataCh2.Rows.Clear();
                                dgvContactDataCh3.Rows.Clear();
                                dgvContactDataCh4.Rows.Clear();

                                //int channelCount = Result_data.Keys.Count;
                                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                                {
                                    string[] addtemp = new string[5];
                                    addtemp[0] = (i + 1).ToString();
                                    if (i < 24) dgv = dgvContactDataCh1;
                                    else if (i < 48) dgv = dgvContactDataCh2;
                                    else if (i < 72) dgv = dgvContactDataCh3;
                                    else dgv = dgvContactDataCh4;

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
                                    else if (i < 72)
                                    {
                                        dgv = dgvContactDataCh3;
                                        rowIndex = i - 48;
                                    }
                                    else
                                    {
                                        dgv = dgvContactDataCh4;
                                        rowIndex = i - 72;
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
                                dgvContactDataCh4.ResumeLayout();
                            }
                            else
                            {
                                frmMessage fm = new frmMessage("Empty data.");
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
        private void btnDefaultSet_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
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

                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.Volt, dgvContactDataCh4);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.DeltaVolt, dgvContactDataCh4);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Curr, dgvContactDataCh4);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Capa, dgvContactDataCh4);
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

                    ChangeComboBoxIndexForColumn(1, (int)CResultViewIndex.BatTemp, dgvContactDataCh4);
                    ChangeComboBoxIndexForColumn(2, (int)CResultViewIndex.BdTemp, dgvContactDataCh4);
                    ChangeComboBoxIndexForColumn(3, (int)CResultViewIndex.Fault, dgvContactDataCh4);
                    ChangeComboBoxIndexForColumn(4, (int)CResultViewIndex.Time, dgvContactDataCh4);
                    break;
            }
        }
        private void SpecialColumn1Contact_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            int startindex = 0;
            int endindex = GlobalClass.MAX_CHANNEL / 4;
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
            int startindex = GlobalClass.MAX_CHANNEL / 4;
            int endindex = GlobalClass.MAX_CHANNEL / 4 * 2;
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
            int startindex = GlobalClass.MAX_CHANNEL / 4 * 2;
            int endindex = GlobalClass.MAX_CHANNEL / 4 * 3;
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

        private void SpecialColumn4Contact_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            int startindex = GlobalClass.MAX_CHANNEL / 4 * 3;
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

        private void DgvLoad()
        {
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

            dgvContactDataCh4.Columns.Add(Contact4Column1);
            dgvContactDataCh4.Columns.Add(Contact4Column2);
            dgvContactDataCh4.Columns.Add(Contact4Column3);
            dgvContactDataCh4.Columns.Add(Contact4Column4);
            dgvContactDataCh4.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh4.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh4.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvContactDataCh4.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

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
            foreach (DataGridViewColumn column in dgvContactDataCh4.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn4Contact_ComboBoxIndexChanged;
            }
        }

        private void DataViewControl_Contact_Load(object sender, EventArgs e)
        {
            DgvLoad();
        }

        private void btnConProcessInfo_Click(object sender, EventArgs e)
        {
            int select = ChamberSearch(cbContactDataCol.SelectedIndex + 1, cbContactDataRow.SelectedIndex + 1);
            if (select < 0)
            {
                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                return;
            }
            int bay = cbContactDataCol.SelectedIndex + 1;
            int floor = cbContactDataRow.SelectedIndex + 1;

            int ChamberNum = (6 * (bay - 1)) + (floor);
            frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[ChamberNum - 1].Box.recipe);
            frc.StartPosition = FormStartPosition.CenterScreen;
            frc.ShowDialog();
            frc.Dispose();
            frc = null;
        }
    }
}
