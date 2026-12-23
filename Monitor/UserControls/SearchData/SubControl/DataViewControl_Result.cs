using Monitor.form;
using Monitor.userclass;
using Monitor.UserControls.SearchData.SubControl;
using MySql.Data.MySqlClient;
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
using static Monitor.userclass.EquipmentClass;

namespace Monitor.UserControls.SearchData.SubControl
{
    public partial class DataViewControl_Result : UserControl
    {
        frmMain frm;
        private frmProgressbar progressForm;
        public event EventHandler btnResultSearchEvent;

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

        private ChartDataClass resultData = new ChartDataClass();
        private ChartDataClass JasTechResultData = new ChartDataClass();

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
        private Dictionary<string, Dictionary<string, string>> Result_data = new Dictionary<string, Dictionary<string, string>>();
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

        private SpecialColumnHeader Result4Column1 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column2 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column3 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column4 = new SpecialColumnHeader
            (GlobalClass.ResultComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column5 = new SpecialColumnHeader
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

        public DataViewControl_Result()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvFileList, true);
            GlobalFunctionClass.DoubleBuffered(dgvResultDataCh1, true);
            GlobalFunctionClass.DoubleBuffered(dgvResultDataCh2, true);
            GlobalFunctionClass.DoubleBuffered(dgvResultDataCh3, true);
            GlobalFunctionClass.DoubleBuffered(dgvResultDataCh4, true);

            for (int i = 0; i < View_check_enable.Length; i++)
            {
                View_check_enable[i] = new Dictionary<int, bool>();
            }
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
        private void btnDefaultSet_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnRDefaultSet1):
                    if (!dgvResultDataCh1.Columns[2].Visible)
                    {
                        //dgvRealTimeCh1.Columns[1].Visible = true;
                        dgvResultDataCh1.Columns[2].Visible = true;
                        dgvResultDataCh1.Columns[3].Visible = true;
                        dgvResultDataCh1.Columns[4].Visible = true;
                        dgvResultDataCh1.Columns[5].Visible = true;

                        //dgvRealTimeCh2.Columns[1].Visible = true;
                        dgvResultDataCh2.Columns[2].Visible = true;
                        dgvResultDataCh2.Columns[3].Visible = true;
                        dgvResultDataCh2.Columns[4].Visible = true;
                        dgvResultDataCh2.Columns[5].Visible = true;

                        //dgvRealTimeCh3.Columns[1].Visible = true;
                        dgvResultDataCh3.Columns[2].Visible = true;
                        dgvResultDataCh3.Columns[3].Visible = true;
                        dgvResultDataCh3.Columns[4].Visible = true;
                        dgvResultDataCh3.Columns[5].Visible = true;

                        //dgvRealTimeCh4.Columns[1].Visible = true;
                        dgvResultDataCh4.Columns[2].Visible = true;
                        dgvResultDataCh4.Columns[3].Visible = true;
                        dgvResultDataCh4.Columns[4].Visible = true;
                        dgvResultDataCh4.Columns[5].Visible = true;
                    }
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

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Volt, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.PreVolt, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.Curr, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.Capa, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Time, dgvResultDataCh4);
                    break;
                case nameof(btnRDefaultSet2):
                    if (!dgvResultDataCh1.Columns[2].Visible)
                    {
                        //dgvRealTimeCh1.Columns[1].Visible = true;
                        dgvResultDataCh1.Columns[2].Visible = true;
                        dgvResultDataCh1.Columns[3].Visible = true;
                        dgvResultDataCh1.Columns[4].Visible = true;
                        dgvResultDataCh1.Columns[5].Visible = true;

                        //dgvRealTimeCh2.Columns[1].Visible = true;
                        dgvResultDataCh2.Columns[2].Visible = true;
                        dgvResultDataCh2.Columns[3].Visible = true;
                        dgvResultDataCh2.Columns[4].Visible = true;
                        dgvResultDataCh2.Columns[5].Visible = true;

                        //dgvRealTimeCh3.Columns[1].Visible = true;
                        dgvResultDataCh3.Columns[2].Visible = true;
                        dgvResultDataCh3.Columns[3].Visible = true;
                        dgvResultDataCh3.Columns[4].Visible = true;
                        dgvResultDataCh3.Columns[5].Visible = true;

                        //dgvRealTimeCh4.Columns[1].Visible = true;
                        dgvResultDataCh4.Columns[2].Visible = true;
                        dgvResultDataCh4.Columns[3].Visible = true;
                        dgvResultDataCh4.Columns[4].Visible = true;
                        dgvResultDataCh4.Columns[5].Visible = true;
                    }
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

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.OpMode, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(2, (int)ResultViewIndex.BatTemp, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(3, (int)ResultViewIndex.BdTemp, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(4, (int)ResultViewIndex.StopCon, dgvResultDataCh4);
                    ChangeComboBoxIndexForColumn(5, (int)ResultViewIndex.Fault, dgvResultDataCh4);
                    break;
                case nameof(btnRDefaultSet3):
                    if (dgvResultDataCh4.Columns[2].Visible)
                    {
                        //dgvRealTimeCh1.Columns[1].Visible = false;
                        dgvResultDataCh1.Columns[2].Visible = false;
                        dgvResultDataCh1.Columns[3].Visible = false;
                        dgvResultDataCh1.Columns[4].Visible = false;
                        dgvResultDataCh1.Columns[5].Visible = false;

                        //dgvRealTimeCh2.Columns[1].Visible = false;
                        dgvResultDataCh2.Columns[2].Visible = false;
                        dgvResultDataCh2.Columns[3].Visible = false;
                        dgvResultDataCh2.Columns[4].Visible = false;
                        dgvResultDataCh2.Columns[5].Visible = false;

                        //dgvRealTimeCh3.Columns[1].Visible = false;
                        dgvResultDataCh3.Columns[2].Visible = false;
                        dgvResultDataCh3.Columns[3].Visible = false;
                        dgvResultDataCh3.Columns[4].Visible = false;
                        dgvResultDataCh3.Columns[5].Visible = false;

                        //dgvRealTimeCh4.Columns[1].Visible = false;
                        dgvResultDataCh4.Columns[2].Visible = false;
                        dgvResultDataCh4.Columns[3].Visible = false;
                        dgvResultDataCh4.Columns[4].Visible = false;
                        dgvResultDataCh4.Columns[5].Visible = false;
                    }

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Cell_ID, dgvResultDataCh1);

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Cell_ID, dgvResultDataCh2);

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Cell_ID, dgvResultDataCh3);

                    ChangeComboBoxIndexForColumn(1, (int)ResultViewIndex.Cell_ID, dgvResultDataCh4);
                    break;
            }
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

        public void btnFileLoad_Click(object sender, EventArgs e)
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
                            //lbBatchNo.Text = "-";
                            //lbTray1.Text = "-";
                            //lbTray2.Text = "-";
                            //lbRecipeName.Text = "-";
                            lbStartTime.Text = "-";
                            lbEndTime.Text = "-";
                            lbTrayId.Text = "-";

                            int selectedIndex = dgvFileList.SelectedRows[0].Index;
                            string fileNames = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                            string[] splitFileNames = fileNames.Split('_');
                            string fileName = string.Empty;
                            if (splitFileNames.Length > 5) // Tray id 있을때
                            {
                                fileName = splitFileNames[3] + "_" + splitFileNames[4] + ".dat";
                            }
                            else
                            {
                                fileName = splitFileNames[3] + ".dat";
                            }

                            resultSelStageBay = dgvFileList.Rows[selectedIndex].Cells[1].Value.ToString();
                            resultSelStageFloor = dgvFileList.Rows[selectedIndex].Cells[2].Value.ToString();

                            string targetChamberFolderPath = SettingInfoClass.ResultPath + "Stage" + resultSelStageBay + '_' + resultSelStageFloor + "\\";

                            if (DateTime.TryParse(dgvFileList.Rows[selectedIndex].Cells[0].Value.ToString(), out DateTime parsedDate))
                            {
                                save_date = parsedDate.ToString("yyyyMMdd");
                            }
                            #region XML (FTP 쓰기 전 코드) 
#if false
                            if (dgvFileList.SelectedRows[0].Cells[3].Value.ToString().Contains(".xml"))
                            {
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

                                        //if (Prcpid != string.Empty) lbRecipeName.Text = Prcpid;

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
#endif
                            #endregion
                            //else if (dgvFileList.SelectedRows[0].Cells[3].Value.ToString().Contains(".dat"))
                            {
                                int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
                                int bay = -1;
                                int floor = -1;
                                if (select < 0)
                                {
                                    GlobalFunctionClass.PopupWarning("Chamber not connected!");
                                    return;
                                }

                                bay = cbResultDataCol.SelectedIndex + 1;
                                floor = cbResultDataRow.SelectedIndex + 1;
                                string path = SettingInfoClass.ResultPath + "Stage" + bay + '_' + floor + "\\" + save_date + "\\";
                                string lastFileName = "last_" + fileName;
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                string url = @"ftp://" + GlobalClass.Chamber[select].ip_sbc + @"/run/media/mmcblk0p2/app/result/" + save_date + "/" + lastFileName;
                                string filePath = path + lastFileName;

                                long filelength = 0;
                                DateTime lastModifiedDate = new DateTime();
                                FtpWebRequest request_len = (FtpWebRequest)WebRequest.Create(url);
                                request_len.Method = WebRequestMethods.Ftp.GetFileSize;
                                request_len.Credentials = new NetworkCredential("root", "root");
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


                                //resultData.Result_Load(filePath);
                                bool ret = resultData.Result_Load_From_FTP(url, "admin", "admin1234!@#$");
                                cbStepList.Items.Clear();
                                if (ret)
                                {
                                    if (resultData.datacount > 0)
                                    {
                                        lbStageName.Text = ($"{bay}_{floor}");
                                        lbStartTime.Text = ($"{parsedDate.ToString("yyyy-MM-dd ")}{fileName.Substring(0, 2)}:{fileName.Substring(2, 2)}:{fileName.Substring(4, 2)}");
                                        lbEndTime.Text = ($"{lastModifiedDate.ToString("yyyy-MM-dd ")}{resultData.winfo.writedata[resultData.datacount - 1].insertedtime.hour:D2}:{resultData.winfo.writedata[resultData.datacount - 1].insertedtime.minute:D2}:{resultData.winfo.writedata[resultData.datacount - 1].insertedtime.second:D2}");
                                        lbTrayId.Text = $"{resultData.winfo.trayiddata.trayId}";
                                        string ch = string.Empty;
                                        string step = string.Empty;
                                        string data = string.Empty;
                                        for (int i = 0; i < resultData.datacount; i++)
                                        {
                                            bool datacntcheck = false;
                                            for (int ChannelIndex = 0; ChannelIndex < GlobalClass.MAX_CHANNEL; ChannelIndex++)
                                            {
                                                var datalist = resultData.winfo.writedata[i].data[ChannelIndex];
                                                var insertedData = resultData.winfo.writedata[i].insertedtime;

                                                if (/*ChannelIndex == 0*/datalist.operation_mode > 0 && !datacntcheck)
                                                {
                                                    cbStepList.Items.Add($"{i + 1}.{GlobalClass.OpModeList[int.Parse(datalist.operation_mode.ToString())]}");


                                                    ch = (ChannelIndex + 1).ToString();
                                                    step = resultData.winfo.writedata[i].data[ChannelIndex].step_num.ToString();
                                                    data = ($"T{insertedData.hour:D2}:{insertedData.minute:D2}:{insertedData.second:D2}:{insertedData.millisecond:D3},{datalist.step_num},{datalist.operation_mode},{datalist.stop_condition},{datalist.error_code},{datalist.voltage / 10.0:F1},{datalist.current / 10.0:F1},{datalist.capacity / 10.0:F1},{datalist.prevoltage / 10.0:F1},{datalist.board_temperature / 10.0:F1},{datalist.battery_temperature / 10.0:F1},{resultData.winfo.trayiddata.cellId[ChannelIndex]}");

                                                    AddDataToResultData(ch, step, data);
                                                    datacntcheck = true;
                                                }
                                                else
                                                {
                                                    ch = (ChannelIndex + 1).ToString();
                                                    step = resultData.winfo.writedata[i].data[ChannelIndex].step_num.ToString();
                                                    data = ($"T{insertedData.hour:D2}:{insertedData.minute:D2}:{insertedData.second:D2}:{insertedData.millisecond:D3},{datalist.step_num},{datalist.operation_mode},{datalist.stop_condition},{datalist.error_code},{datalist.voltage / 10.0:F1},{datalist.current / 10.0:F1},{datalist.capacity / 10.0:F1},{datalist.prevoltage / 10.0:F1},{datalist.board_temperature / 10.0:F1},{datalist.battery_temperature / 10.0:F1},{resultData.winfo.trayiddata.cellId[ChannelIndex]}");

                                                    AddDataToResultData(ch, step, data);
                                                }
                                            }
                                            cbStepList.SelectedIndex = 0;
                                        }

                                    }
                                    else
                                    {
                                        frmMessage fm = new frmMessage("Empty Data.");
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                }
                                else
                                {
                                    frmMessage fm = new frmMessage("FTP Download Failed.");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                                resultData.Clear();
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
            dgvResultDataCh4.SuspendLayout();

            //string selectedChannel = cbStepList.SelectedItem.ToString().Substring(0, 1);
            string selectedChannel = cbStepList.SelectedItem.ToString().Split('.')[0];
            DataGridView dgv = null;
            dgvResultDataCh1.Rows.Clear();
            dgvResultDataCh2.Rows.Clear();
            dgvResultDataCh3.Rows.Clear();
            dgvResultDataCh4.Rows.Clear();

            //int channelCount = Result_data.Keys.Count;
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                string[] addtemp = new string[7];
                addtemp[0] = (i + 1).ToString();
                if (i < 24) dgv = dgvResultDataCh1;
                else if (i < 48) dgv = dgvResultDataCh2;
                else if (i < 72) dgv = dgvResultDataCh3;
                else dgv = dgvResultDataCh4;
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
                else if (i < 72)
                {
                    dgv = dgvResultDataCh3;
                    rowIndex = i - 48;
                }
                else
                {
                    dgv = dgvResultDataCh4;
                    rowIndex = i - 72;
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
            dgvResultDataCh4.ResumeLayout();

        }

        private void btnProcessInfo_Click(object sender, EventArgs e)
        {
            int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
            if (select < 0)
            {
                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                return;
            }
            //int bay = cbResultDataCol.SelectedIndex + 1;
            //int floor = cbResultDataRow.SelectedIndex + 1;
            //int ChamberNum = (6 * (bay - 1)) + (floor);

            int index = GlobalClass.GetChamberIndex();

            frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[index].Box.recipe);
            frc.StartPosition = FormStartPosition.CenterScreen;
            frc.ShowDialog();
            frc.Dispose();
            frc = null;
        }

        private void btnRsFolderOpen_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            string year = DateTime.Now.Year.ToString();
            string month = DateTime.Now.Month.ToString("D2");
            string day = DateTime.Now.Day.ToString("D2");
            string Jastech_result_path = SettingInfoClass.JasTech_Result_Path/* + year + "/" + month + "/" + day*/;
            string monitor_result_path = SettingInfoClass.ResultPath;
            switch (b.Name)
            {
                case nameof(btnRsFolderOpen):
                    {
                        //string folderPath = SettingInfoClass.ResultPath;
                        if (Motion.m_bConnectIO) // 25.08.25 제이스텍 네트워크 서버 연결 시 체크용
                        {
                            if (System.IO.Directory.Exists(Jastech_result_path))
                            {
                                Process.Start("explorer.exe", Jastech_result_path);
                            }
                            else
                            {
                                Process.Start("explorer.exe", monitor_result_path);
                            }
                        }
                        else
                        {
                            if (System.IO.Directory.Exists(monitor_result_path))
                            {
                                Process.Start("explorer.exe", monitor_result_path);
                            }
                        }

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
        private void btnViewChart_Click(object sender, EventArgs e)
        {
#if false // 기존 - 일반실행 실패시 관리자 권한으로 실행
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
                ps.StartInfo.Verb = "runas";
                try
                {
                    if (!ps.Start()) // 실패시
                    {
                        frmMessage fm = new frmMessage("Analysis module error! There is no excution module to run!");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                }
                catch
                {
                    LogClass.LogAdd("Failed to run Analysis.exe as admin!", HISTORY_LEVEL.LOW);
                }
                ps.Dispose();
            }
#else // 신규 - 관리자 권한으로 1번 실행 후 일반실행
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string companyAppPath = Path.Combine(appDataPath, "LadyBug");
            string flagFilePath = Path.Combine(companyAppPath, "admin_run2.flag");

            Directory.CreateDirectory(companyAppPath);
            Process ps = new Process();

            try
            {
                ps.StartInfo.FileName = SettingInfoClass.LocalPath + @"\MonitorAnalysis.exe";

                if (!File.Exists(flagFilePath))
                {
                    ps.StartInfo.Verb = "runas";
                    ps.Start();
                    ps.WaitForExit(1000);
                    File.Create(flagFilePath).Dispose();
                }
                else
                {
                    ps.Start();
                    ps.WaitForExit(1000);
                }
            }
            catch (Exception ex)
            {
                LogClass.LogAdd($"Analysis module error! {ex.Message}", HISTORY_LEVEL.LOW);
            }
            finally
            {
                ps.Dispose();
            }
#endif
        }
        private void btnColorChange_Click(object sender, EventArgs e)
        {
            frmColorChange fcc = new frmColorChange((int)ColorChangeIndex.Result);
            fcc.StartPosition = FormStartPosition.CenterScreen;
            fcc.Show();
        }
        private void LoadData_Click(object sender, EventArgs e)
        {
            QueueClass.btnLoadData_Pressed_Queue.Enqueue(SEARCH_DATA_TYPE.RESULT);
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
                            //string dgvFileName = dgvFileList.Rows[dgvFileList.SelectedRows[0].Index].Cells[3].Value.ToString();
#region XML (FTP 데이터만 사용 전)
#if false
                            if (dgvFileName.Substring(dgvFileName.Length - 3, 3).CompareTo("xml") == 0)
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
#endif
#endregion
                            //else if (dgvFileName.Substring(dgvFileName.Length - 3, 3).CompareTo("dat") == 0) // Ftp .dat File Csv Save ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                            {
                                int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
                                if (select < 0)
                                {
                                    GlobalFunctionClass.PopupWarning("Chamber not connected!");
                                    return;
                                }

                                // data load
                                bool pass = false;
                                int selectedIndex = dgvFileList.SelectedRows[0].Index;

                                string fileNames = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                                string[] splitFileNames = fileNames.Split('_');
                                string fileName = string.Empty;
                                if (splitFileNames.Length > 5) // Tray id 있을때
                                {
                                    fileName = "last_" + splitFileNames[3] + "_" + splitFileNames[4] + ".dat";
                                }
                                else
                                {
                                    fileName = "last_" + splitFileNames[3] + ".dat";
                                }
                                string fileNameRemoveLast = fileNames.Split('_')[3] + ".dat";

                                string date = string.Empty;
                                if (DateTime.TryParse(dgvFileList.Rows[selectedIndex].Cells[0].Value.ToString(), out DateTime parsedDate))
                                {
                                    date = parsedDate.ToString("yyyyMMdd");
                                }
                                resultSelStageBay = dgvFileList.Rows[selectedIndex].Cells[1].Value.ToString();
                                resultSelStageFloor = dgvFileList.Rows[selectedIndex].Cells[2].Value.ToString();
                                string targetChamberFolderPath = SettingInfoClass.ResultPath + "Stage" + resultSelStageBay + '_' + resultSelStageFloor + "\\";
                                string targetFolderPath = targetChamberFolderPath + save_date + "\\";
                                string addr = string.Empty;
                                if (GlobalClass.Chamber[select].sbc_client != null) addr = GlobalClass.Chamber[select].sbc_client.Address;

                                string url = @"ftp://" + addr + @"/run/media/mmcblk0p2/app/result/" + date + "/" + fileName;

                                DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                                if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                                di = null;

                                di = new DirectoryInfo(targetFolderPath);
                                if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                                di = null;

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


                                JasTechResultData.Clear();
                                resultData.Clear();

                                bool ret = resultData.Result_Load_From_FTP(url, "admin", "admin1234!@#$");
                                if (ret)
                                {
                                    if (resultData.datacount > 0)
                                    {
                                        di = new DirectoryInfo(targetChamberFolderPath);
                                        if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                                        di = null;

                                        di = new DirectoryInfo(targetFolderPath);
                                        if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                                        di = null;

                                        string path = string.Empty;
                                        if (string.IsNullOrEmpty(resultData.winfo.trayiddata.trayId))
                                        {
                                            path = targetFolderPath + "\\" + fileNameRemoveLast.Split('.')[0] + ".csv";
                                        }
                                        else // Tray id 존재할 때
                                        {
                                            path = targetFolderPath + "\\" + fileNameRemoveLast.Split('.')[0] + "_" + resultData.winfo.trayiddata.trayId.Trim() + ".csv";
                                        }

                                        ret = false;
                                        bool msg = false;
                                        string exception = string.Empty;
                                        string csvpath = path;

                                        FileStream fs = null;
                                        StreamWriter sw = null;
                                        Encoding ec = null;
                                        try
                                        {
#region 제이스텍 결과데이터 추가저장
                                            string JasTechFullfileName = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                                            string JasTechfileName = JasTechFullfileName.Split('_')[3] + ".dat";

                                            string JasTechtargetFolderPath = SettingInfoClass.ChartPath + date + "\\";
                                            DirectoryInfo JasTechdi = new DirectoryInfo(JasTechtargetFolderPath);
                                            if (!JasTechdi.Exists) GlobalFunctionClass.FolderCreate(JasTechtargetFolderPath);
                                            di = null;
                                            string JasTechDpath = Path.Combine(JasTechtargetFolderPath, JasTechfileName);

                                            //if (GlobalClass.Chamber[select].sbc_client != null)
                                            //{
                                            //    if (selectedIndex >= 0)
                                            //    {
                                            //        DownloadData dd = new DownloadData();
                                            //        dd.chamber = GlobalClass.Chamber[select];
                                            //        dd.filename = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                                            //        dd.date = dgvFileList.Rows[selectedIndex].Cells[0].Value.ToString();
                                            //        completeMessageCheck = false;
                                            //        SBCRawDownload.Enqueue(dd);
                                            //    }
                                            //}
                                            //JasTechResultData.JasTechDecompressLoad(JasTechDpath);

                                            string year = DateTime.Now.Year.ToString();
                                            string month = DateTime.Now.Month.ToString("D2");
                                            string day = DateTime.Now.Day.ToString("D2");
                                            string hour = DateTime.Now.Hour.ToString("D2");
                                            string minute = DateTime.Now.Minute.ToString("D2");
                                            string second = DateTime.Now.Second.ToString("D2");
                                            string Jastech_result_path = SettingInfoClass.JasTech_Result_Path + year + "/" + month + "/" + day;

                                            DirectoryInfo Jastech_di = new DirectoryInfo(Jastech_result_path);
                                            if (!Jastech_di.Exists) GlobalFunctionClass.FolderCreate(Jastech_result_path);
                                            Jastech_di = null;
                                            string JasTechPath = string.Empty;

                                            if (string.IsNullOrEmpty(resultData.winfo.trayiddata.trayId))
                                            {
                                                JasTechPath = Jastech_result_path + "//" + "Equip5_1_" + JasTechFullfileName.Split('_')[2] + "_" + JasTechFullfileName.Split('_')[3] + "_" + "STEP" + ".csv";
                                            }
                                            else
                                            {
                                                JasTechPath = Jastech_result_path + "//" + "Equip5_1_" + JasTechFullfileName.Split('_')[2] + "_" + JasTechFullfileName.Split('_')[3] + "_" + resultData.winfo.trayiddata.trayId.Trim() + "_" + "STEP" + ".csv";
                                            }

                                            if (File.Exists(JasTechPath)) File.Delete(JasTechPath);

                                            using (var JasTechfs = new FileStream(JasTechPath, FileMode.OpenOrCreate, FileAccess.Write))
                                            using (var JasTechsw = new StreamWriter(JasTechfs, new UTF8Encoding(true)))
                                            {
                                                string JasTechHeader = "스텝,설비코드,공정코드,모드,채널,트레이ID,셀ID,종지전압,종지전류,종지용량,종지시간,종지온도,5분후전류,CC시간,셀코드,검사시작 시간,검사종료 시간";
                                                JasTechsw.WriteLine(JasTechHeader);
                                                JasTechfs.Seek(0, SeekOrigin.End);

                                                for (int j = 0; j < resultData.datacount; j++)
                                                {
                                                    string writeData = string.Empty;
                                                    bool end_complete_check = false;
                                                    bool nextStep_check = false;
                                                    string ch_data = string.Empty;

                                                    for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                                    {
                                                        //if ((JasTechResultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                        //{
                                                        //    if ((JasTechResultData.winfo.writedata[j].data[ch].complete > (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_ING) &&
                                                        //        (JasTechResultData.winfo.writedata[j].data[ch].complete < (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_END))
                                                        //    {
                                                        //        end_complete_check = true;
                                                        //    }

                                                        //    //if (j > 0 && JasTechResultData.winfo.writedata[j - 1].data[ch].step_num < JasTechResultData.winfo.writedata[j].data[ch].step_num)
                                                        //    //{
                                                        //    //    nextStep_check = true;
                                                        //    //}
                                                        //}

                                                        ch_data = string.Empty;

                                                        //if ((JasTechResultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                        //{
                                                        //    //if ((end_complete_check)/* || nextStep_check*/)
                                                        //    {
                                                        //        writeData = JasTechResultData.winfo.writedata[j - 1].data[ch].step_num.ToString();
                                                        //        ch_data += "," + GlobalClass.JasTechEquipCode;
                                                        //        ch_data += "," + GlobalClass.JasTechCycleCode;
                                                        //        ch_data += "," + GlobalClass.OpModeList[JasTechResultData.winfo.writedata[j].data[ch].operation_mode];
                                                        //        ch_data += "," + (ch + 1);
                                                        //        ch_data += "," + GlobalClass.JasTechTrayID;
                                                        //        //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                        //        string cid = GlobalClass.Chamber[select].cell_id[ch];
                                                        //        ch_data += "," + (string.IsNullOrEmpty(cid) ? string.Empty : cid);
                                                        //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].voltage / 10.0).ToString();
                                                        //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].current / 10.0).ToString();
                                                        //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].capacity / 10.0).ToString();
                                                        //        ch_data += "," + $"T{JasTechResultData.winfo.writedata[j - 1].insertedtime.hour:D2}:{JasTechResultData.winfo.writedata[j - 1].insertedtime.minute:D2}:" +
                                                        //            $"{JasTechResultData.winfo.writedata[j - 1].insertedtime.second:D2}.{JasTechResultData.winfo.writedata[j - 1].insertedtime.millisecond:D3}";
                                                        //        ch_data += "," + (JasTechResultData.winfo.writedata[j - 1].data[ch].battery_temperature / 10.0).ToString();
                                                        //        ch_data += ",-";
                                                        //        ch_data += ",-";
                                                        //        ch_data += ",-";

                                                        //        //writeData = JasTechResultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                        //        //ch_data += "," + GlobalClass.JasTechEquipCode;
                                                        //        //ch_data += "," + GlobalClass.JasTechCycleCode;
                                                        //        //ch_data += "," + GlobalClass.OpModeList[JasTechResultData.winfo.writedata[j].data[ch].operation_mode];
                                                        //        //ch_data += "," + (ch + 1);
                                                        //        //ch_data += "," + GlobalClass.JasTechTrayID;
                                                        //        //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                        //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                                        //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                        //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                        //        //ch_data += "," + $"T{JasTechResultData.winfo.writedata[j].insertedtime.hour:D2}:{JasTechResultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                                        //        //    $"{JasTechResultData.winfo.writedata[j].insertedtime.second:D2}.{JasTechResultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                                        //        //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                        //        //ch_data += ",-";
                                                        //        //ch_data += ",-";
                                                        //        //ch_data += ",-";
                                                        //        if (lbStartTime.Text != string.Empty)
                                                        //        {
                                                        //            ch_data += "," + lbStartTime.Text;
                                                        //        }
                                                        //        else
                                                        //        {
                                                        //            ch_data += "," + "0";
                                                        //        }
                                                        //        if (lbEndTime.Text != string.Empty)
                                                        //        {
                                                        //            ch_data += "," + lbEndTime.Text;
                                                        //        }
                                                        //        else
                                                        //        {
                                                        //            ch_data += "," + "0";
                                                        //        }
                                                        //        writeData += ch_data;
                                                        //        JasTechsw.WriteLine(writeData);
                                                        //    }
                                                        //}
                                                        //end_complete_check = false;
                                                        //nextStep_check = false;

                                                        if ((resultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                        {
                                                            //if ((end_complete_check)/* || nextStep_check*/)
                                                            {
                                                                writeData = resultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                                ch_data += "," + GlobalClass.JasTechEquipCode;
                                                                ch_data += "," + GlobalClass.JasTechCycleCode;
                                                                ch_data += "," + GlobalClass.OpModeList[resultData.winfo.writedata[j].data[ch].operation_mode];
                                                                ch_data += "," + (ch + 1);
                                                                //ch_data += "," + GlobalClass.JasTechTrayID;
                                                                ch_data += "," + resultData.winfo.trayiddata.trayId;
                                                                //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                                //string cid = GlobalClass.Chamber[select].cell_id[ch];
                                                                //ch_data += "," + (string.IsNullOrEmpty(cid) ? string.Empty : cid);
                                                                ch_data += "," + resultData.winfo.trayiddata.cellId[ch];
                                                                ch_data += "," + (resultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                                                ch_data += "," + (resultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                                ch_data += "," + (resultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                                ch_data += "," + $"T{resultData.winfo.writedata[j].insertedtime.hour:D2}:{resultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                                                    $"{resultData.winfo.writedata[j].insertedtime.second:D2}.{resultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                                                ch_data += "," + (resultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                                ch_data += ",-";
                                                                ch_data += ",-";
                                                                ch_data += ",-";

                                                                //writeData = JasTechResultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                                //ch_data += "," + GlobalClass.JasTechEquipCode;
                                                                //ch_data += "," + GlobalClass.JasTechCycleCode;
                                                                //ch_data += "," + GlobalClass.OpModeList[JasTechResultData.winfo.writedata[j].data[ch].operation_mode];
                                                                //ch_data += "," + (ch + 1);
                                                                //ch_data += "," + GlobalClass.JasTechTrayID;
                                                                //ch_data += "," + GlobalClass.JastTechCellIds[ch];
                                                                //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                                                //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                                //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                                //ch_data += "," + $"T{JasTechResultData.winfo.writedata[j].insertedtime.hour:D2}:{JasTechResultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                                                //    $"{JasTechResultData.winfo.writedata[j].insertedtime.second:D2}.{JasTechResultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                                                //ch_data += "," + (JasTechResultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                                //ch_data += ",-";
                                                                //ch_data += ",-";
                                                                //ch_data += ",-";
                                                                if (lbStartTime.Text != string.Empty)
                                                                {
                                                                    ch_data += "," + lbStartTime.Text;
                                                                }
                                                                else
                                                                {
                                                                    ch_data += "," + "0";
                                                                }
                                                                if (lbEndTime.Text != string.Empty)
                                                                {
                                                                    ch_data += "," + lbEndTime.Text;
                                                                }
                                                                else
                                                                {
                                                                    ch_data += "," + "0";
                                                                }
                                                                writeData += ch_data;
                                                                JasTechsw.WriteLine(writeData);
                                                            }
                                                        }
                                                        end_complete_check = false;
                                                        nextStep_check = false;
                                                    }

                                                    JasTechfs.Seek(0, SeekOrigin.End);
                                                }
                                                JasTechsw.Flush();
                                            }
#endregion

                                            if (File.Exists(path)) File.Delete(path);

                                            fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                                            ec = new UTF8Encoding(false);
                                            sw = new StreamWriter(fs, ec);

                                            string header = "Result Data";
                                            sw.WriteLine(header);
                                            fs.Seek(0, SeekOrigin.End);

                                            string wrireColumn = string.Empty;
                                            wrireColumn = "InsertedDate";

                                            for (int j = 0; j < GlobalClass.MAX_CHANNEL_BIT; j++)
                                            {
                                                uint value = resultData.winfo.writehead.channel_bit[j];

                                                for (int bit = 0; bit < 32; bit++)
                                                {
                                                    if ((value & (1u << bit)) != 0)
                                                    {
                                                        int ch = 0;
                                                        if (j == 0) ch = (bit + 1);
                                                        else if (j == 1) ch = (bit + 1 + 32);
                                                        else ch = (bit + 1 + 64);

                                                        wrireColumn += ",Ch" + ch.ToString() + "_StepNo";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_OpMode";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_Stop_Condition";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_Error_code";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_Voltage";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_Current";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_Capacity";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_PM_Voltage";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_Board_Temperature";
                                                        wrireColumn += ",Ch" + ch.ToString() + "_Battery_Temperature";
                                                        if (!string.IsNullOrEmpty(resultData.winfo.trayiddata.trayId)) wrireColumn += ",Ch" + ch.ToString() + "_" + resultData.winfo.trayiddata.cellId[ch - 1]; // 25.07.29 제이스텍 Cell ID 추가 (Tray Id는 파일명에)
                                                    }
                                                }
                                            }

                                            sw.WriteLine(wrireColumn);
                                            fs.Seek(0, SeekOrigin.End);

                                            for (int j = 0; j < resultData.datacount; j++)
                                            {
                                                string formattedTime = $"T{resultData.winfo.writedata[j].insertedtime.hour:D2}:{resultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                                $"{resultData.winfo.writedata[j].insertedtime.second:D2}.{resultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                                string writeData = string.Empty;

                                                writeData = formattedTime;

                                                string ch_data = string.Empty;
                                                for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                                {
                                                    ch_data = string.Empty;
                                                    if ((resultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                    {
                                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].operation_mode.ToString();
                                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].stop_condition.ToString();
                                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].error_code.ToString();
                                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();

                                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();

                                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                        if (!string.IsNullOrEmpty(resultData.winfo.trayiddata.trayId)) ch_data += ",";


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
                                            resultData.Clear();
                                        }

                                        if (!ret)
                                        {
                                            if (msg)
                                            {
                                                frmMessage fm = new frmMessage("Failed to save CSV file(Please close the open file)");
                                                fm.StartPosition = FormStartPosition.CenterScreen;
                                                fm.ShowDialog();
                                                fm.Dispose();
                                                fm = null;
                                                return;
                                            }
                                            else
                                            {
                                                frmMessage fm = new frmMessage($"Failed to save CSV file({exception})");
                                                fm.StartPosition = FormStartPosition.CenterScreen;
                                                fm.ShowDialog();
                                                fm.Dispose();
                                                fm = null;
                                                return;
                                            }
                                        }
                                        frmMessage fms = new frmMessage("Successfully saved CSV file");
                                        fms.StartPosition = FormStartPosition.CenterScreen;
                                        fms.ShowDialog();
                                        fms.Dispose();
                                        fms = null;
                                    }
                                    else
                                    {
                                        frmMessage fm = new frmMessage("Failed to save CSV file(Empty data)");
                                        fm.StartPosition = FormStartPosition.CenterScreen;
                                        fm.ShowDialog();
                                        fm.Dispose();
                                        fm = null;
                                    }
                                }
                                else
                                {
                                    frmMessage fm = new frmMessage("Failed to save CSV file(Ftp data load fail)");
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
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

        bool completeMessageCheck = false;

        private void PerformFileTransfer()
        {
            bool ret = false;

            if (dgvFileList.SelectedRows.Count > 0)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    string msg = string.Empty;
                    // pc - dgv date/ stagename/ fileName ex) 2024-04-03/001/173547_TEST-Precharge-2.xml
                    // sbc - 20240214/173547.dat
                    // 매칭되는 날짜 파일 찾기
                    if (SBCRawDownload.Count > 0)
                    {
                        var dd = SBCRawDownload.Dequeue();
                        // 해당 폴더가 있는지 확인, 폴더가 있으면 파일이 있는지 확인, 파일이 있다면 불러오기
                        //string fileName = dd.filename.ToString().Split('.')[0].Split('_')[0] + ".dat"; // 173547_TEST-Precharge-2.xml
                        string fileName = dd.filename.ToString();
                        string date = string.Empty;
                        //string stageNum = dgvFileList.Rows[selectedIndex].Cells[1].Value.ToString();   // 2024.06.27 stageNum 삭제 , bay floor만 씀 
                        //string targetChamberFolderPath = SettingInfoClass.ChartPath + "Stage" + stageNum + "\\";
                        string targetChamberFolderPath = SettingInfoClass.ChartPath + "\\";
                        if (DateTime.TryParse(dd.date, out DateTime parsedDate)) // 1. 2024-04-03 -> 20240403 으로 변경
                        {
                            date = parsedDate.ToString("yyyyMMdd");
                        }
                        //string targetFolderPath = targetChamberFolderPath + date + "\\";
                        string targetFolderPath = SettingInfoClass.ChartPath + date + "\\";

                        if (!dd.chamber.sbc_connected)
                        {
                            GlobalFunctionClass.PopupWarning("Chamber not connected!");
                            return;
                        }
                        string url = @"ftp://" + dd.chamber.ip_sbc + @"/run/media/mmcblk0p2/app/result/" + date + "/" + fileName;
                        //DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                        //if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath); 
                        //di = null;

                        DirectoryInfo di = new DirectoryInfo(targetFolderPath);
                        if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                        di = null;
                        string Dpath = Path.Combine(targetFolderPath, fileName);

                        bool isMagicNum = false;
                        bool fileExists = FtpFileExists(url, "root", "root");
                        if (fileExists)
                        {
                            if (SettingInfoClass.DataBaseUse)
                            {
                                //progressForm.progressBar1.Style = ProgressBarStyle.Marquee;
                                WriteTail tailInfo = new WriteTail();
                                string step_info = string.Empty;
                                byte[] fileBuffer = default;

                                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                                request.Method = WebRequestMethods.Ftp.DownloadFile;
                                request.Credentials = new NetworkCredential("root", "root");
                                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                                {
                                    using (Stream ftpStream = response.GetResponseStream())
                                    using (MemoryStream ms = new MemoryStream())
                                    {
                                        ftpStream.CopyTo(ms);
                                        ms.Position = 0;

                                        ms.Seek((GlobalClass.MAX_TAIL_LENGTH * -1), SeekOrigin.End);
                                        byte[] tailBuffer = new byte[GlobalClass.MAX_TAIL_LENGTH];
                                        int bytesRead = ms.Read(tailBuffer, 0, tailBuffer.Length);
                                        tailInfo = (WriteTail)GlobalFunctionClass.ByteToStructure(tailBuffer, typeof(WriteTail));

                                        string magic_num = new string(tailInfo.magic_number);
                                        if (magic_num.CompareTo("TAIL") == 0)
                                        {
                                            for (int i = 0; i < tailInfo.total_step; i++)
                                            {
                                                Trace.WriteLine((i + 1) + "Step : " + GlobalClass.OpModeList[tailInfo.step[i].opmode]);
                                                step_info += tailInfo.step[i].opmode + ",";
                                            }

                                            Trace.WriteLine("starttime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.st_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.st_time.millitm.ToString("D3"));
                                            Trace.WriteLine("endtime : " + GlobalFunctionClass.time_t2DateTime(tailInfo.end_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.end_time.millitm.ToString("D3"));

                                            ms.Seek(0, SeekOrigin.Begin);

                                            fileBuffer = new byte[ms.Length - GlobalClass.MAX_TAIL_LENGTH];
                                            bytesRead = ms.Read(fileBuffer, 0, fileBuffer.Length);
                                            isMagicNum = true;
                                        }
                                        else
                                        {
                                            msg = "Magic Number Matching Fail(Magic Number : " + magic_num + ")";
                                        }

                                    }
                                }

                                if (isMagicNum)
                                {
                                    if (step_info.Length > 0) step_info = step_info.Remove(step_info.Length - 1);
                                    string connectString = string.Format("Server={0};Database={1};Uid ={2};Pwd={3};", "127.0.0.1", "total_result", "root", "root");

                                    bool isExist = false;
                                    // 같은 파일인지 검사 필요 step_count, step_info, start_time, end_time 검사해서 같으면 빠져나가기
                                    using (var connection = new MySqlConnection(connectString))
                                    {
                                        connection.Open();
                                        string query = @"
                                                        SELECT COUNT(*) as record_count
                                                        FROM timeline
                                                        WHERE step_count = @step_count AND step_info = @step_info AND start_time = @start_time";

                                        using (var command = new MySqlCommand(query, connection))
                                        {
                                            command.Parameters.AddWithValue("@step_count", tailInfo.total_step);
                                            command.Parameters.AddWithValue("@step_info", step_info);
                                            command.Parameters.AddWithValue("@start_time", GlobalFunctionClass.time_t2DateTime(tailInfo.st_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.st_time.millitm.ToString("D3"));
                                            command.Parameters.AddWithValue("@end_time", GlobalFunctionClass.time_t2DateTime(tailInfo.end_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.end_time.millitm.ToString("D3"));

                                            int recordCount = Convert.ToInt32(command.ExecuteScalar());
                                            // Check the count
                                            if (recordCount > 0)
                                            {
                                                Console.WriteLine($"Found {recordCount} matching records.");
                                                isExist = true;
                                            }
                                            else
                                            {
                                                Console.WriteLine("Less than 3 matching records found.");
                                            }
                                        }
                                    }
                                    //
                                    if (!isExist)
                                    {
                                        Console.WriteLine("Data inserted.(" + DateTime.Now.ToString("HH:mm:ss.fff") + ")");

                                        using (MySqlConnection connection = new MySqlConnection(connectString))
                                        {
                                            try
                                            {
                                                connection.Open();

                                                string maxSetQuery = "SET GLOBAL max_allowed_packet=3*1024*1024*1024;";
                                                MySqlCommand maxset = new MySqlCommand(maxSetQuery, connection);
                                                maxset.ExecuteNonQuery();
                                            }
                                            catch (Exception ex)
                                            {
                                                msg = "An error occurred: " + ex.Message;
                                            }
                                        }
                                        using (MySqlConnection connection = new MySqlConnection(connectString))
                                        {
                                            try
                                            {
                                                connection.Open();
                                                string dataQuery = $"INSERT INTO data (bay_info, floor_info, step_count, step_info, start_time, end_time, data) " +
                                                           $"VALUES (@bay_info, @floor_info, @step_count, @step_info, @start_time, @end_time, @data);";
                                                MySqlCommand data = new MySqlCommand(dataQuery, connection);

                                                data.Parameters.AddWithValue("@bay_info", dd.chamber.bay);
                                                data.Parameters.AddWithValue("@floor_info", dd.chamber.floor);
                                                data.Parameters.AddWithValue("@step_count", tailInfo.total_step);
                                                data.Parameters.AddWithValue("@step_info", step_info);
                                                data.Parameters.AddWithValue("@start_time", GlobalFunctionClass.time_t2DateTime(tailInfo.st_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.st_time.millitm.ToString("D3"));
                                                data.Parameters.AddWithValue("@end_time", GlobalFunctionClass.time_t2DateTime(tailInfo.end_time.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + tailInfo.end_time.millitm.ToString("D3"));
                                                data.Parameters.AddWithValue("@data", fileBuffer);
                                                data.ExecuteNonQuery();
                                                Console.WriteLine("Data inserted successfully.(" + DateTime.Now.ToString("HH:mm:ss.fff") + ")");
                                                ret = true;
                                            }
                                            catch (Exception ex)
                                            {
                                                msg = "An error occurred: " + ex.Message;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        msg = "It already exists in DataBase.";
                                    }

                                }
                            }
                            else
                            {
                                long filelength = 0;
                                FtpWebRequest request_len = (FtpWebRequest)WebRequest.Create(url);
                                request_len.Method = WebRequestMethods.Ftp.GetFileSize;
                                request_len.Credentials = new NetworkCredential("root", "root");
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
                                    request.Credentials = new NetworkCredential("root", "root");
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
                                        msg = ex.Message;
                                    }
                                    request.Abort();
                                    request = null;
                                }
                                ret = true;
                            }
                        }
                        else
                        {
                            msg = "Raw data file does not exist";
                        }


                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        if (ret && completeMessageCheck)
                        {
                            frmMessage fm = new frmMessage("Raw data download complete");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                        else if (ret && !completeMessageCheck)
                        {

                        }
                        else
                        {
                            frmMessage fm = new frmMessage(msg);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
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
        private void ShowProgressForm()
        {
            progressForm = new frmProgressbar(false);
            progressForm.StartPosition = FormStartPosition.CenterScreen;
            // Start the progress bar animation
            progressForm.StartProgressBar();

            if (SettingInfoClass.DataBaseUse) progressForm.progressBar1.Style = ProgressBarStyle.Marquee;
            else progressForm.progressBar1.Style = ProgressBarStyle.Blocks;

            Thread transferThread = new Thread(PerformFileTransfer);
            transferThread.Start();

            // Display the progress form
            Application.Run(progressForm);
        }

        public struct DownloadData
        {
            public string filename;
            public string date;
            public ChamberClass chamber;
        }
        Queue<DownloadData> SBCRawDownload = new Queue<DownloadData>();
        private void btnRawDown_Click(object sender, EventArgs e)
        {
            ////기존
            //frmRawDataDown frc = new frmRawDataDown(frm, boxsel);
            //frc.StartPosition = FormStartPosition.CenterScreen;
            //frc.Show();
            int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
            if (select < 0)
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
                        int selectedIndex = dgvFileList.SelectedRows[0].Index;
                        if (selectedIndex >= 0)
                        {
                            DownloadData dd = new DownloadData();
                            dd.chamber = GlobalClass.Chamber[select];

                            string fileNames = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                            string[] splitFileNames = fileNames.Split('_');
                            string fileName = string.Empty;
                            if (splitFileNames.Length > 5) // Tray id 있을때
                            {
                                fileName = splitFileNames[3] + "_" + splitFileNames[4] + ".dat";
                            }
                            else
                            {
                                fileName = splitFileNames[3] + ".dat";
                            }

                            dd.filename = fileName;
                            dd.date = dgvFileList.Rows[selectedIndex].Cells[0].Value.ToString();
                            completeMessageCheck = true;
                            SBCRawDownload.Enqueue(dd);
                            Thread ProgressThread = new Thread(ShowProgressForm);
                            ProgressThread.Start();
                        }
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
        private void SpecialColumn1_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            //System.Diagnostics.Debug.WriteLine("Cb Selection Changed");
            DataGridView dgv = dgvResultDataCh1;
            int startindex = 0;
            int endindex = GlobalClass.MAX_CHANNEL / 4;
            string selectedStep;
            dgv.SuspendLayout();
            if (cbStepList.SelectedItem != null)
            {
                selectedStep = cbStepList.SelectedItem.ToString().Substring(0, 1);
            }
            else return;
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
            int startindex = GlobalClass.MAX_CHANNEL / 4;
            int endindex = GlobalClass.MAX_CHANNEL / 4 * 2;
            string selectedStep;
            dgv.SuspendLayout();
            if (cbStepList.SelectedItem != null)
            {
                selectedStep = cbStepList.SelectedItem.ToString().Substring(0, 1);
            }
            else return;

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
            int startindex = GlobalClass.MAX_CHANNEL / 4 * 2;
            int endindex = GlobalClass.MAX_CHANNEL / 4 * 3;
            string selectedStep;
            dgv.SuspendLayout();
            if (cbStepList.SelectedItem != null)
            {
                selectedStep = cbStepList.SelectedItem.ToString().Substring(0, 1);
            }
            else return;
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

        private void SpecialColumn4_ComboBoxIndexChanged(object sender, EventArgs e)
        {
            DataGridView dgv = dgvResultDataCh4;
            int startindex = GlobalClass.MAX_CHANNEL / 4 * 3;
            int endindex = GlobalClass.MAX_CHANNEL;
            string selectedStep;
            dgv.SuspendLayout();
            if (cbStepList.SelectedItem != null)
            {
                selectedStep = cbStepList.SelectedItem.ToString().Substring(0, 1);
            }
            else return;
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

            dgvResultDataCh4.Columns.Add(Result4Column1);
            dgvResultDataCh4.Columns.Add(Result4Column2);
            dgvResultDataCh4.Columns.Add(Result4Column3);
            dgvResultDataCh4.Columns.Add(Result4Column4);
            dgvResultDataCh4.Columns.Add(Result4Column5);
            dgvResultDataCh4.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh4.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh4.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh4.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultDataCh4.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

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
            foreach (DataGridViewColumn column in dgvResultDataCh4.Columns)
            {
                if (column is SpecialColumnHeader specialColumn)
                    specialColumn.ComboBoxIndexChanged += SpecialColumn4_ComboBoxIndexChanged;
            }
        }
        private void DataViewControl_Result_Load(object sender, EventArgs e)
        {
            DgvLoad();
        }

        private void btnDataSearch_Click(object sender, EventArgs e)
        {
            QueueClass.btnDataSearch_Pressed_Queue.Enqueue(SEARCH_DATA_TYPE.RESULT);
        }


        private void btnDataRecovery_Click(object sender, EventArgs e)
        {

            // PNE : SBC 공정 중 연결이 끊긴 경우 TrayID 이용해서 SBC 검색해서 찾아오는 방식
            int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
            if (select < 0)
            {
                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                return;
            }

#if true
            bool ret = false;
            if (dgvFileList.SelectedRows.Count > 0)
            {
                int selectedIndex = dgvFileList.SelectedRows[0].Index;

                string fileNames = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString();
                string fileName = "last_" + fileNames.Split('_')[3] + ".dat";
                //string fileName = "last_" + dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString().Split('.')[0].Split('_')[0] + ".dat";

                string date = string.Empty;
                //string stageNum = dgvFileList.Rows[selectedIndex].Cells[1].Value.ToString();
                string bay = dgvFileList.Rows[selectedIndex].Cells[1].Value.ToString();
                string floor = dgvFileList.Rows[selectedIndex].Cells[2].Value.ToString();
                string targetChamberFolderPath = SettingInfoClass.ResultPath + "Stage" + bay + "_" + floor + "\\"; // Stage1_1 (bay_floor)
                if (DateTime.TryParse(dgvFileList.Rows[selectedIndex].Cells[0].Value.ToString(), out DateTime parsedDate))
                {
                    date = parsedDate.ToString("yyyyMMdd");
                }
                string targetFolderPath = targetChamberFolderPath + date + "\\";

                string addr = string.Empty;
                if (GlobalClass.Chamber[select].sbc_client != null) addr = GlobalClass.Chamber[select].sbc_client.Address;
                string url = @"ftp://" + addr + @"/run/media/mmcblk0p2/app/result/" + date + "/" + fileName;

                DirectoryInfo di = new DirectoryInfo(targetChamberFolderPath);
                if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                di = null;

                di = new DirectoryInfo(targetFolderPath);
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
                            ret = true;
                        }
                        catch (WebException ex)
                        {
                            frmMessage fm = new frmMessage(ex.Message);
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                        request.Abort();
                        request = null;
                    }
                    else ret = true;
                }
                else
                {
                    frmMessage fm = new frmMessage("Recovery file does not exist");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }

                if (ret)
                {
                    // recovery
                    resultData.Result_Load(Dpath);
                    if (resultData.datacount > 0)
                    {
                        di = new DirectoryInfo(targetChamberFolderPath);
                        if (!di.Exists) GlobalFunctionClass.FolderCreate(targetChamberFolderPath);
                        di = null;

                        di = new DirectoryInfo(targetFolderPath);
                        if (!di.Exists) GlobalFunctionClass.FolderCreate(targetFolderPath);
                        di = null;

                        string fileNameRemoveLast = fileNames.Split('_')[3];

                        string path = targetFolderPath + "\\" + fileNameRemoveLast + ".csv";

                        ret = false;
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

                            string header = "Result Data";
                            sw.WriteLine(header);
                            fs.Seek(0, SeekOrigin.End);

                            string wrireColumn = string.Empty;
                            wrireColumn = "InsertedDate";

                            for (int j = 0; j < GlobalClass.MAX_CHANNEL_BIT; j++)
                            {
                                uint value = resultData.winfo.writehead.channel_bit[j];

                                for (int bit = 0; bit < 32; bit++)
                                {
                                    if ((value & (1u << bit)) != 0)
                                    {
                                        int ch = 0;
                                        if (j == 0) ch = (bit + 1);
                                        else if (j == 1) ch = (bit + 1 + 32);
                                        else ch = (bit + 1 + 64);

                                        wrireColumn += ",Ch" + ch.ToString() + "_StepNo";
                                        wrireColumn += ",Ch" + ch.ToString() + "_OpMode";
                                        wrireColumn += ",Ch" + ch.ToString() + "_Stop_Condition";
                                        wrireColumn += ",Ch" + ch.ToString() + "_Error_code";
                                        wrireColumn += ",Ch" + ch.ToString() + "_Voltage";
                                        wrireColumn += ",Ch" + ch.ToString() + "_Current";
                                        wrireColumn += ",Ch" + ch.ToString() + "_Capacity";
                                        wrireColumn += ",Ch" + ch.ToString() + "_PM_Voltage";
                                        wrireColumn += ",Ch" + ch.ToString() + "_Board_Temperature";
                                        wrireColumn += ",Ch" + ch.ToString() + "_Battery_Temperature";

                                    }
                                }
                            }

                            sw.WriteLine(wrireColumn);
                            fs.Seek(0, SeekOrigin.End);

                            for (int j = 0; j < resultData.datacount; j++)
                            {
                                string formattedTime = $"T{resultData.winfo.writedata[j].insertedtime.hour:D2}:{resultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                $"{resultData.winfo.writedata[j].insertedtime.second:D2}.{resultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                string writeData = string.Empty;

                                writeData = formattedTime;

                                string ch_data = string.Empty;
                                for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                {
                                    ch_data = string.Empty;
                                    if ((resultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                    {
                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].step_num.ToString();
                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].operation_mode.ToString();
                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].stop_condition.ToString();
                                        ch_data += "," + resultData.winfo.writedata[j].data[ch].error_code.ToString();
                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();

                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();

                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                                        ch_data += "," + (resultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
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
                                frmMessage fm = new frmMessage("Failed to save CSV file(Please close the open file)");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                            else
                            {
                                frmMessage fm = new frmMessage($"Failed to save CSV file({exception})");
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                        }
                        else
                        {
                            // recovery 진행 - 아래 데이터 사용
                            //resultData.winfo.writedata[j].data[ch].step_num.ToString();
                            //resultData.winfo.writedata[j].data[ch].operation_mode.ToString();
                            //resultData.winfo.writedata[j].data[ch].stop_condition.ToString();
                            //resultData.winfo.writedata[j].data[ch].error_code.ToString();
                            //(resultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                            //
                            //(resultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                            //(resultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                            //(resultData.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();
                            //
                            //(resultData.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                            //(resultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();

                            // 기존 파일에서 type, number, TrayID, RcpID, StartTime, EndTime 빼오기 + step
                            // xml read
                            string xmlfileName = fileNames.Split('_')[3] + ".dat";
                            //string xmlfileName = dgvFileList.Rows[selectedIndex].Cells[3].Value.ToString(); // Assuming the file name is in the third column
                            string xmlpath = Path.Combine(targetFolderPath, xmlfileName);

                            string Ptype = string.Empty, Pnumber = string.Empty, startTime = string.Empty, endTime = string.Empty, trayID = string.Empty, rcpID = string.Empty, ResStep = string.Empty;
                            try
                            {
                                if (File.Exists(xmlpath))
                                {
                                    XmlTextReader xmlReadData = new XmlTextReader(xmlpath);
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
                                                    startTime = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "EndTime":
                                                    endTime = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "TrayID":
                                                    trayID = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "RcpID":
                                                    rcpID = xmlReadData.ReadString().Trim();
                                                    break;
                                                case "Step":
                                                    ResStep = xmlReadData.ReadString().Trim();
                                                    break;
                                            }
                                        }
                                    }
                                    xmlReadData.Close();
                                    xmlReadData.Dispose();
                                    xmlReadData = null;

                                    // 24.04.29 파일 삭제 후 재생성
                                    File.Delete(xmlpath);
                                    XmlWriterSettings xml = new XmlWriterSettings();
                                    XmlWriter xmlwriter = XmlWriter.Create(xmlpath);
                                    try
                                    {
                                        xml.Indent = true;
                                        xml.NewLineOnAttributes = true;
                                        xmlwriter.WriteStartDocument();
                                        xmlwriter.WriteStartElement("RcpInfo");
                                        xmlwriter.WriteElementString("Type", Ptype);
                                        xmlwriter.WriteElementString("Number", Pnumber);
                                        xmlwriter.WriteElementString("TrayID", trayID);
                                        xmlwriter.WriteElementString("RcpID", rcpID);
                                        xmlwriter.WriteElementString("StartTime", startTime);
                                        xmlwriter.WriteElementString("EndTime", endTime);
                                        xmlwriter.WriteElementString("Step", ResStep);
                                        xmlwriter.WriteElementString("ChannelData", "Time,StepNo,OpMode,Stop_Condition,Error_code,Voltage,Current,Capacity,PM_Voltage,Board_Temperature,Battery_Temperature");

                                        for (int j = 0; j < resultData.datacount; j++)
                                        {
                                            string formattedTime = $"T{resultData.winfo.writedata[j].insertedtime.hour:D2}:{resultData.winfo.writedata[j].insertedtime.minute:D2}:" +
                                            $"{resultData.winfo.writedata[j].insertedtime.second:D2}.{resultData.winfo.writedata[j].insertedtime.millisecond:D3}";
                                            string writeData = string.Empty;

                                            string ch_data = string.Empty;
                                            for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                            {
                                                writeData = formattedTime;
                                                ch_data = string.Empty;
                                                if ((resultData.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                                {
                                                    ch_data += "," + resultData.winfo.writedata[j].data[ch].step_num.ToString();
                                                    ch_data += "," + resultData.winfo.writedata[j].data[ch].operation_mode.ToString();
                                                    ch_data += "," + resultData.winfo.writedata[j].data[ch].stop_condition.ToString();
                                                    ch_data += "," + resultData.winfo.writedata[j].data[ch].error_code.ToString();
                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();
                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                                                    ch_data += "," + (resultData.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                                    writeData += ch_data;
                                                    xmlwriter.WriteElementString("Ch" + (ch + 1), writeData);
                                                }
                                            }
                                        }

                                        xmlwriter.WriteEndDocument();
                                        xmlwriter.Flush();
                                        xmlwriter.Close();
                                        Trace.WriteLine("xml save success");
                                    }
                                    catch (Exception ex)
                                    {
                                        Trace.WriteLine("xml save fail : " + ex.Message);
                                    }
                                    xml = null;
                                    xmlwriter.Dispose();
                                    xmlwriter = null;

                                    btnFileLoad_Click(btnFileLoad, null); // 다시 불러오기
                                }
                            }
                            catch (Exception ex)
                            {
                                Trace.WriteLine("xml read fail : " + ex.Message);
                            }
                        }
                        frmMessage fms = new frmMessage("Successfully saved CSV file");
                        fms.StartPosition = FormStartPosition.CenterScreen;
                        fms.ShowDialog();
                        fms.Dispose();
                        fms = null;
                    }
                }
                else
                {
                    frmMessage fm = new frmMessage("Failed to save CSV file(No data was loaded)");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
            else
            {
                form.frmMessage fm = new form.frmMessage("Please select a file");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
#endif
        }

        private void btnChamberOpenFloder_Click(object sender, EventArgs e)
        {
            int select = ChamberSearch(cbResultDataCol.SelectedIndex + 1, cbResultDataRow.SelectedIndex + 1);
            if (select < 0)
            {
                GlobalFunctionClass.PopupWarning("Chamber not connected!");
                return;
            }
            string addr = string.Empty;
            if (GlobalClass.Chamber[select].sbc_client != null) addr = GlobalClass.Chamber[select].sbc_client.Address;
            string ftpUrl = @"ftp://ensis:ensis@" + addr + @"/run/media/mmcblk0p2/app/result/"; // FTP 주소

            try
            {
                // Windows 탐색기에서 FTP 주소 열기
                Process.Start("explorer.exe", ftpUrl);
            }
            catch (Exception ex)
            {
                GlobalFunctionClass.PopupWarning("FTP open address error: " + ex.Message);
            }
        }
    }
}