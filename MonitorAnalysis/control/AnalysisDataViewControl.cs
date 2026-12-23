
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Color = System.Drawing.Color;
//using Monitor.userclass;
using MonitorAnalysis.form;
using MonitorAnalysis.userclass;
using System.Text.RegularExpressions;
using ScottPlot.Plottables;
using System.Reflection;
using Monitor.userclass;
using MySql.Data.MySqlClient;

namespace MonitorAnalysis.control
{
    public partial class AnalysisDataViewControl : UserControl
    {
        MainForm frm;
        #region chartview 멤버변수

        private ScottPlot.WinForms.FormsPlotGL plotGraph = new ScottPlot.WinForms.FormsPlotGL();
        private List<float>[,] val_data = new List<float>[Monitor.userclass.GlobalClass.MAX_CHANNEL, 6];
        private List<float>[] data_list = new List<float>[6];

        private List<float>[] Vacuum_data = new List<float>[Monitor.userclass.GlobalClass.MAX_SMC_COUNT];
        private List<float>[] sys_temp_data = new List<float>[Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT];
        private HashSet<InsertedTimeData> InsertedTimeDataHashSet = new HashSet<InsertedTimeData>();
        private List<InsertedTimeData> InsertedTimeDataList = new List<InsertedTimeData>();


        private List<string> ChartList = new List<string>();
        private List<string> ChartDataList = new List<string>();
        private List<int> ChList = new List<int>();
        private Dictionary<int, bool>[] View_check_enable = new Dictionary<int, bool>[7];
        private bool m_bEntrance = true;

        private bool CoordinateEnable = false;
        private List<Bracket> SectionList = new List<Bracket>();
        private bool SectionEnable = false;
        private bool DataAnalysisEnable = false;
        private ScottPlot.AxisPanels.LeftAxis yLeftAxis2;
        private ScottPlot.AxisPanels.RightAxis yRightAxis2;

        private string save_date = string.Empty;
        private string save_file_name = string.Empty;
        int time_interval = 1;
        int local_time_interval = 1;
        DATA_TYPE dataType = DATA_TYPE.NONE;
        #endregion

        public AnalysisDataViewControl()
        {
            InitializeComponent();

            for (int i = 0; i < View_check_enable.Length; i++)
            {
                View_check_enable[i] = new Dictionary<int, bool>();
            }
        }
        public void SetForm(MainForm frm)
        {
            this.frm = frm;
        }

        enum ChartColorSumIndex : Int32
        {
            VACUUM = 0,
            AMTEMPERATURE,
            VOLTAGE,
            CURRENT,
            CAPACITY,
            PMVOLTAGE,
            BDTEMPERATURE,
            BATTEMPERATURE
        }

        enum DATA_TYPE
        {
            Volt = 0,
            Curr,
            Capa,
            pVolt,
            BdTemp,
            BatTemp,

            NONE = 999
        }
        private void DataViewControl_Load(object sender, EventArgs e)
        {
            Type dgvType = dgvAnalysis.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(dgvAnalysis, true, null);

            foreach (DataGridViewColumn item in dgvAnalysis.Columns)
            {
                item.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dgvAnalysis.Columns[4].DefaultCellStyle.BackColor = Color.GreenYellow;

            #region chartview Control Load
            plotGraph.Dock = DockStyle.Fill;
            plotGraph.MouseDown += PlotGraph_MouseDown;
            tableLayoutPanelDgv.Visible = false;
            tableLayoutPanelPlotGraph.SetRowSpan(this.plotGraph, 2);

            tableLayoutPanelPlotGraph.Controls.Add(this.plotGraph, 0, 0);

            for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_CHANNEL; i++)
            {
                for (int j = 0; j < 6; j++)
                    val_data[i, j] = new List<float>();
                //val_data[i].Capacity = 432000;//12시간 100ms 기준 - 23.08.28 삭제 Sampling 전 기준 - 미리 할당해두면 메모리 너무 잡아먹음
            }

            for (int i = 0; i < Vacuum_data.Length; i++)
            {
                Vacuum_data[i] = new List<float>();
            }
            for (int i = 0; i < sys_temp_data.Length; i++)
            {
                sys_temp_data[i] = new List<float>();
            }
            ChartList.Capacity = Monitor.userclass.GlobalClass.MAX_CHANNEL * 4;
            this.DoubleBuffered = true;



            #endregion

            #region scottplot control initial
            ScottPlotReset();
            #endregion

        }


        VerticalLine axLineX;

        HorizontalLine axLineY; // 맨 앞 검은색 칠해주는 역할
        HorizontalLine axLine1;
        HorizontalLine axLine2;
        HorizontalLine axLine3;
        HorizontalLine axLine4;

        VerticalLine xLine;   // DgvAnalysis - 클릭한 x 지점 표시용
        HorizontalLine yLine; // DgvAnalysis - 클릭한 x 지점 데이터 y값 표시용

        //ScottPlot.Plottables.Crosshair CrossH;
        private void ScottPlotReset()
        {
            ContextMenu cmm = plotGraph.ContextMenu;
            plotGraph.Reset();
            Type dgvType = plotGraph.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(plotGraph, true, null);

            btnCustom_Click(null, null);
            plotGraph.Plot.XLabel("Time(mm:ss)");
            plotGraph.BackColor = Color.White;

            axLineX = plotGraph.Plot.Add.VerticalLine(0, 2, ScottPlot.Color.FromColor(Color.Black));

            axLine1 = plotGraph.Plot.Add.HorizontalLine(0, 2, ScottPlot.Color.FromColor(Color.Blue));
            axLine1.Label.Rotation = 0; // text angle setting
            axLine2 = plotGraph.Plot.Add.HorizontalLine(0, 2, ScottPlot.Color.FromColor(Color.Red));
            axLine2.Label.Rotation = 0;
            axLine3 = plotGraph.Plot.Add.HorizontalLine(0, 2, ScottPlot.Color.FromColor(Color.Green));
            axLine3.Label.Rotation = 0;
            axLine4 = plotGraph.Plot.Add.HorizontalLine(0, 2, ScottPlot.Color.FromColor(Color.Transparent));
            axLine4.Label.Rotation = 0;
            axLine4.TextColor = ScottPlot.Color.FromColor(Color.Black);

            xLine = plotGraph.Plot.Add.VerticalLine(0, 2, ScottPlot.Color.FromColor(Color.GreenYellow));
            xLine.Label.Rotation = 0;
            xLine.TextColor = ScottPlot.Color.FromColor(Color.Black);

            yLine = plotGraph.Plot.Add.HorizontalLine(0, 2, ScottPlot.Color.FromColor(Color.GreenYellow));
            yLine.Label.Rotation = 0;
            yLine.TextColor = ScottPlot.Color.FromColor(Color.Black);

            axLineY = plotGraph.Plot.Add.HorizontalLine(0, 2, ScottPlot.Color.FromColor(Color.Black));
            //plotGraph.Plot.Add.HorizontalLine()
            axLineX.IsVisible = CoordinateEnable;
            axLine1.IsVisible = CoordinateEnable;
            axLine2.IsVisible = (bdTemp || batTemp || ambientTemp) ? CoordinateEnable : false;
            //axLine3.IsVisible = (curr || capa) ? CoordinateEnable : false;
            axLine3.IsVisible = (volt || prevolt) ? CoordinateEnable : false;
            axLine4.IsVisible = (Vacuum) ? CoordinateEnable : false;

            axLineY.IsVisible = CoordinateEnable;

            xLine.IsVisible = DataAnalysisEnable;
            yLine.IsVisible = DataAnalysisEnable;
        }

        private void btnCustom_Click(object sender, EventArgs e)
        {
            // clear existing menu items
            plotGraph.Menu.Clear();

            // add menu items with custom actions
            plotGraph.Menu.Add("Reset", (formsplot1) =>
            {
                formsplot1.Plot.Axes.AutoScale();
                formsplot1.Refresh();
            });
            // 25.02.24 기능 삭제, dataAnalysisEnable 기능으로 사용
            /*plotGraph.Menu.Add("Coordinate Enable", (formsplot1) =>
            {
                //if(CrossH!=null)
                {
                    CoordinateEnable = !CoordinateEnable;
                    //if (CoordinateEnable) CrossH.IsVisible = true;
                    //else CrossH.IsVisible = false;
                    axLineX.IsVisible = CoordinateEnable;
                    axLine1.IsVisible = CoordinateEnable;
                    axLine2.IsVisible = (bdTemp || batTemp || ambientTemp) ? CoordinateEnable : false;
                    //axLine3.IsVisible = (curr || capa) ? CoordinateEnable : false;
                    axLine3.IsVisible = (volt || prevolt) ? CoordinateEnable : false;
                    axLine4.IsVisible = (Vacuum) ? CoordinateEnable : false;

                    axLineY.IsVisible = CoordinateEnable;
                    formsplot1.Refresh();
                }
            });*/
            plotGraph.Menu.Add("Section Enable", (formsplot1) =>
            {
                SectionEnable = !SectionEnable;

                for (int i = 0; i < SectionList.Count; i++)
                {
                    SectionList[i].IsVisible = SectionEnable;
                }//test

                formsplot1.Refresh();
            });
            plotGraph.Menu.Add("DataAnalysisEnable", (formsplot1) =>
            {
                DataAnalysisEnable = !DataAnalysisEnable;

                if (DataAnalysisEnable)
                {
                    tableLayoutPanelDgv.Visible = true;
                    tableLayoutPanelPlotGraph.SetRowSpan(this.plotGraph, 1);
                }
                else
                {
                    tableLayoutPanelDgv.Visible = false;
                    tableLayoutPanelPlotGraph.SetRowSpan(this.plotGraph, 2);
                }
                xLine.IsVisible = DataAnalysisEnable;
                yLine.IsVisible = DataAnalysisEnable;
            });
            plotGraph.Menu.Add("Clear", (formsplot1) =>
            {
                formsplot1.Plot.Clear();
                formsplot1.Plot.Axes.AutoScale();
                formsplot1.Refresh();
            });
            plotGraph.Refresh();
        }


        #region chartview funciton


        private DateTime ParseDateTime(string input)
        {
            if (!DateTime.TryParseExact(input.Replace("T", "1900-02-01 "), "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
            {
                DateTime.TryParseExact(input, "yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
            }
            return dateTime;
        }

        void SetChannelDataDefaults(Monitor.userclass.WriteChannelData data)
        {
            data.step_num = 0;
            data.operation_mode = 1;
            data.stop_condition = 0;
        }

        int boxsel = 0;
        bool Vacuum = false, volt = false, curr = false, capa = false, prevolt = false, bdTemp = false, batTemp = false, ambientTemp = false;
        string FileDate = string.Empty;

        private Monitor.form.frmProgressbar progressForm;

        Monitor.userclass.ChartDataClass chartdata = new Monitor.userclass.ChartDataClass();


        public List<TimeLineData> SelectDBList()
        {
            List<TimeLineData> ret = new List<TimeLineData>();

            // 이벤트 call 추가 - 주기적으로 db row 삭제
            string connectString = string.Format("Server={0};Database={1};Uid ={2};Pwd={3};", "127.0.0.1", "total_result", "root", "root");
            string sql = "SET GLOBAL event_scheduler=ON; SELECT * FROM timeline"; // 데이터 조회
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectString))
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    MySqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read() == true)
                    {
                        TimeLineData data = new TimeLineData();
                        data.id = (int)dr["index_id"];
                        data.bay = (int)dr["bay_info"];
                        data.floor = (int)dr["floor_info"];
                        data.step_count = (int)dr["step_count"];
                        data.step_info = (string)dr["step_info"];
                        data.start_time = ((DateTime)dr["start_time"]);
                        data.end_time = ((DateTime)dr["end_time"]);
                        ret.Add(data);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                ret = null;
                return ret;
            }

            Trace.WriteLine("clear");
            return ret;
        }

        public List<TimeLineData> GetSortedDBList()
        {
            // SelectDBList()로 데이터를 가져옵니다.
            List<TimeLineData> dataList = SelectDBList();
            if (dataList == null) return null;

            // LINQ를 사용하여 정렬합니다.
            List<TimeLineData> sortedList = dataList
                .OrderBy(data => data.bay)       // 먼저 bay로 정렬
                .ThenBy(data => data.floor)     // 그 다음 floor로 정렬
                .ToList();                      // 결과를 List로 변환

            return sortedList;
        }

        private void DataInitial()
        {
            treeView1.AfterCheck -= treeView1_AfterCheck;
            chartdata.Clear();
            ChartList.Clear();
            ChList.Clear();
            SectionList.Clear();
            Vacuum = false; volt = false; curr = false; capa = false; prevolt = false; bdTemp = false; batTemp = false; ambientTemp = false;
        }

        private void DgvAnalysis_Clear()
        {
            dgvAnalysis.Rows.Clear();
            dgvAnalysis.Rows.Add(6);
            dgvAnalysis.Rows[0].HeaderCell.Value = "Volt";
            dgvAnalysis.Rows[1].HeaderCell.Value = "Curr";
            dgvAnalysis.Rows[2].HeaderCell.Value = "Capa";
            dgvAnalysis.Rows[3].HeaderCell.Value = "pVolt";
            dgvAnalysis.Rows[4].HeaderCell.Value = "BdTemp";
            dgvAnalysis.Rows[5].HeaderCell.Value = "BatTemp";

            dgvAnalysis.Rows[0].Visible = false;
            dgvAnalysis.Rows[1].Visible = false;
            dgvAnalysis.Rows[2].Visible = false;
            dgvAnalysis.Rows[3].Visible = false;
            dgvAnalysis.Rows[4].Visible = false;
            dgvAnalysis.Rows[5].Visible = false;

            dgvAnalysis.Refresh();
        }

        private void btnDataFileLoad_Click(object sender, EventArgs e)
        {
            string names = string.Empty;

            byte fromstep = 0, tostep = 0;
            bool stepcheck = false;
            uint[] sel_chbit = new uint[3];
            bool useCharge = false, useDischarge = false, useOCV = false, useRest = false;
            bool OperIgnore = false;
            long lineNumber = 0; // 몇 번째 행인지 감지
            string stepInfo = string.Empty;
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (cbNetworkDriveEnable.Checked)
            {
                frmChartOptionView fco = new frmChartOptionView(frm, false, boxsel);

                if (fco.ShowDialog() == DialogResult.OK)
                {
                    DataInitial();

                    progressForm = new Monitor.form.frmProgressbar(false);
                    progressForm.StartPosition = FormStartPosition.CenterScreen;
                    // Start the progress bar animation
                    progressForm.StartProgressBar();

                    progressForm.progressBar1.Style = ProgressBarStyle.Blocks;
                    progressForm.Show();
                    chartdata = fco.GetInstance();
                    names = fco.GetCsvPath();
                    ChList = fco.GetChList();
                    stepcheck = fco.stepcheck();
                    fromstep = fco.fromstep();
                    tostep = fco.tostep();
                    sel_chbit = fco.GetSelChBit();
                    time_interval = fco.GetTimeInterval();
                    useCharge = fco.chargeUse();
                    useDischarge = fco.dischargeUse();
                    useOCV = fco.ocvUse();
                    useRest = fco.restUse();
                    Vacuum = fco.vacuum();
                    volt = fco.volt();
                    curr = fco.curr();
                    capa = fco.capa();
                    prevolt = fco.prevolt();
                    bdTemp = fco.bdTemp();
                    batTemp = fco.batTemp();
                    ambientTemp = fco.ambientTemp();
                    FileDate = fco.GetFileDate();
                    fco.Close();
                    fco.Dispose();
                    fco = null;
                }
                else
                {
                    fco.Dispose();
                    fco = null;
                    return;
                }

            }
            else if (cbLocalBinUse.Checked)
            {
                // 24.11.27 DB 추가 - yth
                if (AnalysisSettingInfo.DataBaseUse)
                {
                    List<TimeLineData> sortedData = GetSortedDBList();
                    if (sortedData == null)
                    {
                        MessageBox.Show("DB Not Connected!");
                        return;
                    }

                    frmGanttChartOptionView fco = new frmGanttChartOptionView(sortedData);
                    if (fco.ShowDialog() == DialogResult.OK)
                    {
                        DataInitial();

                        progressForm = new Monitor.form.frmProgressbar(false);
                        progressForm.StartPosition = FormStartPosition.CenterScreen;
                        // Start the progress bar animation
                        progressForm.StartProgressBar();

                        progressForm.progressBar1.Style = ProgressBarStyle.Blocks;
                        progressForm.Show();
                        chartdata = fco.GetInstance();
                        stepInfo = fco.GetStepInfo();
                        names = fco.GetCsvPath();
                        sel_chbit = fco.GetSelChBit();
                        ChList = fco.GetChList();
                        stepcheck = fco.stepcheck();
                        fromstep = fco.fromstep();
                        tostep = fco.tostep();
                        useCharge = fco.chargeUse();
                        useDischarge = fco.dischargeUse();
                        useOCV = fco.ocvUse();
                        useRest = fco.restUse();
                        time_interval = fco.GetTimeInterval();
                        Vacuum = fco.vacuum();
                        volt = fco.volt();
                        curr = fco.curr();
                        capa = fco.capa();
                        prevolt = fco.prevolt();
                        bdTemp = fco.bdTemp();
                        batTemp = fco.batTemp();
                        ambientTemp = fco.ambientTemp();
                        FileDate = fco.GetFileDate();
                        fco.Close();
                        fco.Dispose();
                        fco = null;

                        DgvAnalysis_Clear();
                    }
                    else
                    {
                        fco.Dispose();
                        fco = null;
                        return;
                    }
                }
                else
                {
                    frmChartOptionView fco = new frmChartOptionView(frm, true, boxsel);
                    if (fco.ShowDialog() == DialogResult.OK)
                    {
                        DataInitial();

                        progressForm = new Monitor.form.frmProgressbar(false);
                        progressForm.StartPosition = FormStartPosition.CenterScreen;
                        // Start the progress bar animation
                        progressForm.StartProgressBar();

                        progressForm.progressBar1.Style = ProgressBarStyle.Blocks;
                        progressForm.Show();
                        chartdata = fco.GetInstance();
                        names = fco.GetCsvPath();
                        sel_chbit = fco.GetSelChBit();
                        ChList = fco.GetChList();
                        stepcheck = fco.stepcheck();
                        fromstep = fco.fromstep();
                        tostep = fco.tostep();
                        useCharge = fco.chargeUse();
                        useDischarge = fco.dischargeUse();
                        useOCV = fco.ocvUse();
                        useRest = fco.restUse();
                        time_interval = fco.GetTimeInterval();
                        Vacuum = fco.vacuum();
                        volt = fco.volt();
                        curr = fco.curr();
                        capa = fco.capa();
                        prevolt = fco.prevolt();
                        bdTemp = fco.bdTemp();
                        batTemp = fco.batTemp();
                        ambientTemp = fco.ambientTemp();
                        FileDate = fco.GetFileDate();
                        fco.Close();
                        fco.Dispose();
                        fco = null;

                        DgvAnalysis_Clear();
                    }
                    else
                    {
                        fco.Dispose();
                        fco = null;
                        return;
                    }
                }
            }
            else if (cbLocalCsvUse.Checked)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter += "CSV(*.csv)|*.csv;";
                ofd.InitialDirectory = @"c:\";
                ofd.RestoreDirectory = true;
                //ofd.Multiselect = true;                      // 여러개 파일 선택 - 삭제
                ofd.CheckFileExists = true;                  // 파일 존재하지 않을 경우 메시지 표시 여부
                ofd.ValidateNames = true;                    // 파일명의 유효성 검증
                ofd.SupportMultiDottedExtensions = true;     // 여러개의 확장자를 표시하는지 여부(저장시 또한)

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    DataInitial();

                    progressForm = new Monitor.form.frmProgressbar(false);
                    progressForm.StartPosition = FormStartPosition.CenterScreen;
                    // Start the progress bar animation
                    progressForm.StartProgressBar();

                    progressForm.progressBar1.Style = ProgressBarStyle.Blocks;
                    progressForm.Show();
                    ChList.Clear();
                    //name = ofd.FileName; // foreach - delete
                    //names.AddRange(ofd.FileNames);
                    names = ofd.FileName;
                    if (IsCsvFileOpen(ofd.FileName))
                    {
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        MessageBox.Show("File Open Fail!(Close open files)");
                        return;
                    }

                    if (Path.GetFileName(ofd.FileName.Trim()).Contains("Measure"))
                    {
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        MessageBox.Show("File Open Fail!(Csv File is an older version, Use version 0.0.1.4 or lower");
                        return;
                    }
                    ofd.Dispose();
                    ofd = null;
                    // 23.07.07 파일 두번열면 false 초기화 안돼서 count 증가 안 됨
                    Vacuum = false; volt = false; curr = false; capa = false; prevolt = false; bdTemp = false; batTemp = false; ambientTemp = false;


                    FileStream fs = new FileStream(names, FileMode.Open);
                    StreamReader sr = new StreamReader(fs, System.Text.Encoding.Default);

                    sr.BaseStream.Seek(0, SeekOrigin.Begin);

                    bool first_line = false;
                    string strtemp = string.Empty;

                    DateTime st_time = new DateTime();
                    DateTime next_time = new DateTime();
                    sel_chbit[0] = 0;
                    sel_chbit[1] = 0;
                    sel_chbit[2] = 0;

                    while (sr.Peek() > -1)
                    {
                        lineNumber++;
                        //Text 한줄씩 읽어오기
                        strtemp = sr.ReadLine().Replace("\"", string.Empty);
                        string[] str = strtemp.Split(',');
                        if ((!first_line) && (str[0].CompareTo("InsertedDate") == 0))
                        {
                            ChartList.AddRange(str.Skip(1).ToArray());
                            // 23.06.20 Local Csv File Use(new format)
                            HashSet<int> ch_cnt = new HashSet<int>();
                            foreach (string st in str)
                            {
                                if (st.StartsWith("Ch"))
                                {
                                    int ch_num = 0;
                                    if (int.TryParse(st.Split('_')[0].Substring(2), out ch_num)) // 이렇게하면 Ch10 -> 1만 들어감
                                    {
                                        ch_cnt.Add(ch_num);
                                        sel_chbit[(ch_num - 1) / 32] |= (UInt32)(0x00000001 << ((ch_num - 1) % 32));
                                    }
                                }
                            }

                            chartdata.winfo.writehead.channel_bit[0] = sel_chbit[0];
                            chartdata.winfo.writehead.channel_bit[1] = sel_chbit[1];
                            chartdata.winfo.writehead.channel_bit[2] = sel_chbit[2];
                            ChList = ch_cnt.ToList();
                            ch_cnt = null;
                            for (int i = 0; i < ChartList.Count; i++)
                            {
                                if (ChartList[i].Contains("Vacuum"))
                                {
                                    if (!Vacuum) Vacuum = true;

                                }
                                else if (ChartList[i].Contains("Ambient"))
                                {
                                    if (!ambientTemp) ambientTemp = true;
                                }
                                else if (ChartList[i].Contains("PM_Voltage"))
                                {
                                    if (!prevolt)
                                    {
                                        prevolt = true;
                                    }
                                }
                                else if (ChartList[i].Contains("Voltage"))
                                {
                                    if (!volt)
                                    {
                                        volt = true;
                                    }
                                }
                                else if (ChartList[i].Contains("Current"))
                                {
                                    if (!curr)
                                    {
                                        curr = true;
                                    }
                                }
                                else if (ChartList[i].Contains("Capacity"))
                                {
                                    if (!capa)
                                    {
                                        capa = true;
                                    }
                                }
                                else if (ChartList[i].Contains("Board_Temperature"))
                                {
                                    if (!bdTemp)
                                    {
                                        bdTemp = true;
                                    }
                                }
                                else if (ChartList[i].Contains("Battery_Temperature"))
                                {
                                    if (!batTemp)
                                    {
                                        batTemp = true;
                                    }
                                }
                            }
                            first_line = true;
                        }
                        else
                        {
                            Monitor.userclass.WriteData w_data = new Monitor.userclass.WriteData
                            {
                                smc_Vacuum = new float[Monitor.userclass.GlobalClass.MAX_SMC_COUNT],
                                system_temp = new float[Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT],
                                data = new Monitor.userclass.WriteChannelData[Monitor.userclass.GlobalClass.MAX_CHANNEL]
                            };

                            if (lineNumber == 2)
                            {
                                st_time = ParseDateTime(str[0]);

                                w_data.insertedtime.hour = (byte)st_time.Hour;
                                w_data.insertedtime.minute = (byte)st_time.Minute;
                                w_data.insertedtime.second = (byte)st_time.Second;
                                w_data.insertedtime.millisecond = (ushort)st_time.Millisecond;
                            }
                            else if (lineNumber == 3)
                            {
                                next_time = ParseDateTime(str[0]);
                                TimeSpan dateDiff = next_time - st_time;
                                if (dateDiff.TotalSeconds > 9) local_time_interval = 0;
                                else if (dateDiff.TotalSeconds > 4) local_time_interval = 1;
                                else if (dateDiff.TotalSeconds > 2) local_time_interval = 2;
                                else if (dateDiff.TotalMilliseconds > 900) local_time_interval = 3;
                                else if (dateDiff.TotalMilliseconds > 400) local_time_interval = 4;
                                else local_time_interval = 5;
                            }
                            next_time = ParseDateTime(str[0]);
                            w_data.insertedtime.hour = (byte)next_time.Hour;
                            w_data.insertedtime.minute = (byte)next_time.Minute;
                            w_data.insertedtime.second = (byte)next_time.Second;
                            w_data.insertedtime.millisecond = (ushort)next_time.Millisecond;
                            for (int i = 1; i < str.Length; i++)
                            {
                                if (ChartList[i - 1].Contains("Vacuum"))
                                {
                                    int sel_index = Int32.Parse(ChartList[i - 1].Substring("Vacuum".Length, 1)) - 1;
                                    w_data.smc_Vacuum[sel_index] = float.Parse(str[i]);
                                }
                                else if (ChartList[i - 1].Contains("PM_Voltage"))
                                {
                                    int sel_index = int.Parse(ChartList[i - 1].Split('_')[0].Replace("Ch", "")) - 1;
                                    w_data.data[sel_index].prevoltage = (Int32)(double.Parse(str[i]) * 10.0);
                                    SetChannelDataDefaults(w_data.data[sel_index]);
                                }
                                else if (ChartList[i - 1].Contains("Voltage"))
                                {
                                    int sel_index = int.Parse(ChartList[i - 1].Split('_')[0].Replace("Ch", "")) - 1;
                                    w_data.data[sel_index].voltage = (Int32)(double.Parse(str[i]) * 10.0);
                                    SetChannelDataDefaults(w_data.data[sel_index]);
                                }
                                else if (ChartList[i - 1].Contains("Current"))
                                {
                                    int sel_index = int.Parse(ChartList[i - 1].Split('_')[0].Replace("Ch", "")) - 1;
                                    w_data.data[sel_index].current = (Int32)(double.Parse(str[i]) * 10.0);
                                    SetChannelDataDefaults(w_data.data[sel_index]);
                                }
                                else if (ChartList[i - 1].Contains("Capacity"))
                                {
                                    int sel_index = int.Parse(ChartList[i - 1].Split('_')[0].Replace("Ch", "")) - 1;
                                    w_data.data[sel_index].capacity = (Int32)(double.Parse(str[i]) * 10.0);
                                    SetChannelDataDefaults(w_data.data[sel_index]);
                                }
                                else if (ChartList[i - 1].Contains("Board_Temperature"))
                                {
                                    int sel_index = int.Parse(ChartList[i - 1].Split('_')[0].Replace("Ch", "")) - 1;
                                    w_data.data[sel_index].board_temperature = (Int16)(double.Parse(str[i]) * 10.0);
                                    SetChannelDataDefaults(w_data.data[sel_index]);
                                }
                                else if (ChartList[i - 1].Contains("Battery_Temperature"))
                                {
                                    int sel_index = int.Parse(ChartList[i - 1].Split('_')[0].Replace("Ch", "")) - 1;
                                    w_data.data[sel_index].battery_temperature = (Int16)(double.Parse(str[i]) * 10.0);
                                    SetChannelDataDefaults(w_data.data[sel_index]);
                                }
                                else if (ChartList[i - 1].Contains("Ambient"))
                                {
                                    int sel_index = int.Parse(ChartList[i - 1].Substring("Ambient_Temperature".Length, 2)) - 1;
                                    w_data.system_temp[sel_index] = float.Parse(str[i]);
                                }
                            }
                            chartdata.winfo.writedata.Add(w_data);
                        }
                        chartdata.datacount = chartdata.winfo.writedata.Count;
                        OperIgnore = true;
                        stepcheck = false;
                        str = null;
                        if (sw.ElapsedMilliseconds % 500 == 0)
                        {
                            progressForm.progressBar1.Value = (int)(((sr.BaseStream.Position * 50.0) / sr.BaseStream.Length));
                            Application.DoEvents();
                        }
                    }
                    //System.Diagnostics.Trace.WriteLine("file load=" + sw.ElapsedMilliseconds.ToString());

                    sr.Close();
                    sr.Dispose();
                    fs.Close();
                    fs.Dispose();
                }
                else
                {
                    ofd.Dispose();
                    ofd = null;
                    return;
                }
            }

            //lbCoordinateData.Text = "Cursor Value";

            //if (!net_drive) SetTreeViewData(true, true, true, true, true, true, true, true, false);
            int sum_progress = 0;
            if (progressForm.progressBar1.Value > 0) sum_progress = progressForm.progressBar1.Value;
            ChartList.Clear();

            plotGraph.Plot.Clear();

            ScottPlotReset();
            for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_CHANNEL; i++)
            {
                val_data[i, 0].Clear();
                val_data[i, 1].Clear();
                val_data[i, 2].Clear();
                val_data[i, 3].Clear();
                val_data[i, 4].Clear();
                val_data[i, 5].Clear();
            }
            for (int i = 0; i < Vacuum_data.Length; i++) Vacuum_data[i].Clear();
            for (int i = 0; i < sys_temp_data.Length; i++) sys_temp_data[i].Clear();

            GC.Collect();

            int interval = 1;
            if (cbLocalCsvUse.Checked)
            {
                time_interval = 1;
                switch (local_time_interval)
                {
                    // 10, 5 sec 추가
                    case 0: local_time_interval = 100; break;
                    case 1: local_time_interval = 50; break;
                    case 2: local_time_interval = 30; break;
                    case 3: local_time_interval = 10; break;
                    case 4: local_time_interval = 5; break;
                    case 5: local_time_interval = 1; break;
                }
                interval = local_time_interval;
            }
            else
            {
                switch (time_interval)
                {
                    // 10, 5 sec 추가
                    case 0: time_interval = 100; break;
                    case 1: time_interval = 50; break;
                    case 2: time_interval = 30; break;
                    case 3: time_interval = 10; break;
                    case 4: time_interval = 5; break;
                    case 5: time_interval = 1; break;
                }
                interval = time_interval;
            }

            switch (interval)
            {
                case 100:
                    dgvAnalysis.Columns[0].HeaderText = "-40sec";
                    dgvAnalysis.Columns[1].HeaderText = "-30sec";
                    dgvAnalysis.Columns[2].HeaderText = "-20sec";
                    dgvAnalysis.Columns[3].HeaderText = "-10sec";
                    dgvAnalysis.Columns[5].HeaderText = "+10sec";
                    dgvAnalysis.Columns[6].HeaderText = "+20sec";
                    dgvAnalysis.Columns[7].HeaderText = "+30sec";
                    dgvAnalysis.Columns[8].HeaderText = "+40sec";
                    lblTimeInterval.Text = "Move(10sec)";
                    break;

                case 50:
                    dgvAnalysis.Columns[0].HeaderText = "-20sec";
                    dgvAnalysis.Columns[1].HeaderText = "-15sec";
                    dgvAnalysis.Columns[2].HeaderText = "-10sec";
                    dgvAnalysis.Columns[3].HeaderText = "-5sec";
                    dgvAnalysis.Columns[5].HeaderText = "+5sec";
                    dgvAnalysis.Columns[6].HeaderText = "+10sec";
                    dgvAnalysis.Columns[7].HeaderText = "+15sec";
                    dgvAnalysis.Columns[8].HeaderText = "+20sec";
                    lblTimeInterval.Text = "Move(5sec)";
                    break;

                case 30:
                    dgvAnalysis.Columns[0].HeaderText = "-12sec";
                    dgvAnalysis.Columns[1].HeaderText = "-9sec";
                    dgvAnalysis.Columns[2].HeaderText = "-6sec";
                    dgvAnalysis.Columns[3].HeaderText = "-3sec";
                    dgvAnalysis.Columns[5].HeaderText = "+3sec";
                    dgvAnalysis.Columns[6].HeaderText = "+6sec";
                    dgvAnalysis.Columns[7].HeaderText = "+9sec";
                    dgvAnalysis.Columns[8].HeaderText = "+12sec";
                    lblTimeInterval.Text = "Move(3sec)";
                    break;

                case 10:
                    dgvAnalysis.Columns[0].HeaderText = "-4sec";
                    dgvAnalysis.Columns[1].HeaderText = "-3sec";
                    dgvAnalysis.Columns[2].HeaderText = "-2sec";
                    dgvAnalysis.Columns[3].HeaderText = "-1sec";
                    dgvAnalysis.Columns[5].HeaderText = "+1sec";
                    dgvAnalysis.Columns[6].HeaderText = "+2sec";
                    dgvAnalysis.Columns[7].HeaderText = "+3sec";
                    dgvAnalysis.Columns[8].HeaderText = "+4sec";
                    lblTimeInterval.Text = "Move(1sec)";
                    break;

                case 5:
                    dgvAnalysis.Columns[0].HeaderText = "-2sec";
                    dgvAnalysis.Columns[1].HeaderText = "-1.5sec";
                    dgvAnalysis.Columns[2].HeaderText = "-1sec";
                    dgvAnalysis.Columns[3].HeaderText = "-500ms";
                    dgvAnalysis.Columns[5].HeaderText = "+500ms";
                    dgvAnalysis.Columns[6].HeaderText = "+1sec";
                    dgvAnalysis.Columns[7].HeaderText = "+1.5sec";
                    dgvAnalysis.Columns[8].HeaderText = "+2sec";
                    lblTimeInterval.Text = "Move(500ms)";
                    break;

                case 1:
                    dgvAnalysis.Columns[0].HeaderText = "-400ms";
                    dgvAnalysis.Columns[1].HeaderText = "-300ms";
                    dgvAnalysis.Columns[2].HeaderText = "-200ms";
                    dgvAnalysis.Columns[3].HeaderText = "-100ms";
                    dgvAnalysis.Columns[5].HeaderText = "+100ms";
                    dgvAnalysis.Columns[6].HeaderText = "+200ms";
                    dgvAnalysis.Columns[7].HeaderText = "+300ms";
                    dgvAnalysis.Columns[8].HeaderText = "+400ms";
                    lblTimeInterval.Text = "Move(100ms)";
                    break;
            }


            {
                int loop_cnt = 0;
                string select_filename = string.Empty;

                loop_cnt++;
                select_filename += Path.GetFileName(names.Trim()) + " ,";


                if (Vacuum)
                {
                    ChartList.Add("Vacuum1");
                    ChartList.Add("Vacuum2");
                    ChartList.Add("Vacuum3");
                }
                if (ambientTemp)
                {
                    for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT; i++) ChartList.Add("Ambient_Temperature" + (i + 1).ToString());
                }
                for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_CHANNEL_BIT; i++)
                {
                    //uint value = chartdata.winfo.writehead.channel_bit[i];
                    uint value = sel_chbit[i];
                    for (int bit = 0; bit < 32; bit++)
                    {
                        if ((value & (1u << bit)) != 0)
                        {
                            int ch = bit + 1 + (i * 32);
                            if (volt) ChartList.Add($"Ch{ch}_Voltage");
                            if (curr) ChartList.Add($"Ch{ch}_Current");
                            if (capa) ChartList.Add($"Ch{ch}_Capacity");
                            if (prevolt) ChartList.Add($"Ch{ch}_PM_Voltage");
                            if (bdTemp) ChartList.Add($"Ch{ch}_Board_Temperature");
                            if (batTemp) ChartList.Add($"Ch{ch}_Battery_Temperature");
                        }
                    }
                }
                byte[] complete_cond = new byte[Monitor.userclass.GlobalClass.MAX_CHANNEL]; // null 처리 필요
                Array.Clear(complete_cond, 0, Monitor.userclass.GlobalClass.MAX_CHANNEL);
                bool data_input = false;
                long interval_data_count = 0;
                int refresh_count = 1000 / (time_interval > 0 ? time_interval : 1);
                List<long> change_step = new List<long>();
                change_step.Clear();
                int oldstep = 0;

                InsertedTimeDataHashSet.Clear();
                InsertedTimeDataList.Clear();

                for (int i = 0; i < chartdata.datacount; i++)
                {
                    data_input = false;

#if TEST    // TEST빌드 : 25.02.13 노승환 수석 요청 - Cutoff Check 추가 및 마지막 step check 추가 - 임시배포
                    bool nextStep_check = false;
                    bool firstStep_check = false; // 25.10.31 유영섭 팀장님 요청 - 스텝마다 첫번째 데이터의 curr,volt,capa 0으로 표시(rest, ocv 제외)
#endif
                    bool end_complete_check = false;
                    bool data_pass = false; // step check true -> data_pass true 시에만 저장

                    for (int j = 0; j < 6; j++)
                    {
                        data_list[j] = new List<float>();
                    }

                    for (int ch = 0; ch < Monitor.userclass.GlobalClass.MAX_CHANNEL; ch++)
                    {
                        //sel_chbit
                        if ((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                        {
                            if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) < 1) continue;

                            if (stepcheck)
                            {
                                byte step = chartdata.winfo.writedata[i].data[ch].step_num;
                                if ((step >= fromstep && step <= tostep) && (step != 0)) data_pass = true;
                            }
                            else data_pass = true;

                            if ((((useCharge &&
                                ((chartdata.winfo.writedata[i].data[ch].operation_mode == 2) ||
                                (chartdata.winfo.writedata[i].data[ch].operation_mode == 3))) ||
                                (useDischarge &&
                                ((chartdata.winfo.writedata[i].data[ch].operation_mode == 4) ||
                                (chartdata.winfo.writedata[i].data[ch].operation_mode == 5))) ||
                                (useOCV &&
                                (chartdata.winfo.writedata[i].data[ch].operation_mode == 6)) ||
                                (useRest &&
                                ((chartdata.winfo.writedata[i].data[ch].operation_mode == 1)))) &&
                                (data_pass)) || OperIgnore)
                            {


#if TEST
                                if (i < chartdata.datacount - 1)
                                {
                                    if ((complete_cond[ch] == 0) && (chartdata.winfo.writedata[i + 1].data[ch].complete > chartdata.winfo.writedata[i].data[ch].complete))
                                    {
                                        complete_cond[ch] = 1;
                                        end_complete_check = true;
                                    }
                                    else if ((complete_cond[ch] > 0) && (chartdata.winfo.writedata[i].data[ch].complete < (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_DONE))
                                        complete_cond[ch] = 0;

                                    if (i > 0 && chartdata.winfo.writedata[i - 1].data[ch].step_num < chartdata.winfo.writedata[i].data[ch].step_num)
                                    {
                                        nextStep_check = true;
                                    }
                                    else if(i == 0)
                                    {
                                        firstStep_check = true;
                                    }
                                }
#else
                                if ((complete_cond[ch] == 0) && (chartdata.winfo.writedata[i].data[ch].complete > (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_ING))
                                {
                                    complete_cond[ch] = 1;
                                    end_complete_check = true;
                                }
                                else if ((complete_cond[ch] > 0) && (chartdata.winfo.writedata[i].data[ch].complete < (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_DONE))
                                    complete_cond[ch] = 0;
#endif

#if TEST
                                //데이터 수집
                                if ((firstStep_check || nextStep_check) && (chartdata.winfo.writedata[i].data[ch].operation_mode != 1 && chartdata.winfo.writedata[i].data[ch].operation_mode != 6))
                                {// 25.10.31 유영섭 팀장님 요청 - 스텝마다 첫번째 데이터의 curr,volt,capa 0으로 표시(rest, ocv 제외)
                                 // 25.11.11 유영섭 팀장님 요청 - volt는 제외하고 curr capa만 0으로 표시
                                    if(volt) data_list[(int)DATA_TYPE.Volt].Add((float)(chartdata.winfo.writedata[i].data[ch].voltage / 10.0));
                                    if (curr) data_list[(int)DATA_TYPE.Curr].Add(0.0f);
                                    if (capa) data_list[(int)DATA_TYPE.Capa].Add(0.0f);
                                    if (prevolt) data_list[(int)DATA_TYPE.pVolt].Add((float)(chartdata.winfo.writedata[i].data[ch].prevoltage / 10.0));
                                    if (bdTemp) data_list[(int)DATA_TYPE.BdTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].board_temperature / 10.0));
                                    if (batTemp) data_list[(int)DATA_TYPE.BatTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].battery_temperature / 10.0));
                                }
                                else
                                {
                                    if (volt) data_list[(int)DATA_TYPE.Volt].Add((float)(chartdata.winfo.writedata[i].data[ch].voltage / 10.0));
                                    if (curr) data_list[(int)DATA_TYPE.Curr].Add((float)(chartdata.winfo.writedata[i].data[ch].current / 10.0));
                                    if (capa) data_list[(int)DATA_TYPE.Capa].Add((float)(chartdata.winfo.writedata[i].data[ch].capacity / 10.0));
                                    if (prevolt) data_list[(int)DATA_TYPE.pVolt].Add((float)(chartdata.winfo.writedata[i].data[ch].prevoltage / 10.0));
                                    if (bdTemp) data_list[(int)DATA_TYPE.BdTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].board_temperature / 10.0));
                                    if (batTemp) data_list[(int)DATA_TYPE.BatTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].battery_temperature / 10.0));
                                }

                                if (((i % time_interval) == 0) || ((chartdata.datacount - 1) == i) || end_complete_check || nextStep_check || firstStep_check)
                                {
                                    InsertedTimeDataHashSet.Add(chartdata.winfo.writedata[i].insertedtime);

                                    data_input = true;

                                    if (oldstep != chartdata.winfo.writedata[i].data[ch].step_num)
                                    {
                                        if (!change_step.Contains(interval_data_count)) change_step.Add(interval_data_count);
                                        oldstep = chartdata.winfo.writedata[i].data[ch].step_num;
                                    }
                                }
#else
                                if (volt) data_list[(int)DATA_TYPE.Volt].Add((float)(chartdata.winfo.writedata[i].data[ch].voltage / 10.0));
                                if (curr) data_list[(int)DATA_TYPE.Curr].Add((float)(chartdata.winfo.writedata[i].data[ch].current / 10.0));
                                if (capa) data_list[(int)DATA_TYPE.Capa].Add((float)(chartdata.winfo.writedata[i].data[ch].capacity / 10.0));
                                if (prevolt) data_list[(int)DATA_TYPE.pVolt].Add((float)(chartdata.winfo.writedata[i].data[ch].prevoltage / 10.0));
                                if (bdTemp) data_list[(int)DATA_TYPE.BdTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].board_temperature / 10.0));
                                if (batTemp) data_list[(int)DATA_TYPE.BatTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].battery_temperature / 10.0));

                                if (((i % time_interval) == 0) || ((chartdata.datacount - 1) == i) || end_complete_check)
                                {
                                    InsertedTimeDataHashSet.Add(chartdata.winfo.writedata[i].insertedtime);

                                    data_input = true;

                                    if (oldstep != chartdata.winfo.writedata[i].data[ch].step_num)
                                    {
                                        if (!change_step.Contains(interval_data_count)) change_step.Add(interval_data_count);
                                        oldstep = chartdata.winfo.writedata[i].data[ch].step_num;
                                    }
                                }
#endif
                            }
                        }
                        else
                        {
                            // 25.03.10 전채널 선택 안되는 경우 선택안된 채널 추가 필요 
                            if (volt) data_list[(int)DATA_TYPE.Volt].Add((float)(chartdata.winfo.writedata[i].data[ch].voltage / 10.0));
                            if (curr) data_list[(int)DATA_TYPE.Curr].Add((float)(chartdata.winfo.writedata[i].data[ch].current / 10.0));
                            if (capa) data_list[(int)DATA_TYPE.Capa].Add((float)(chartdata.winfo.writedata[i].data[ch].capacity / 10.0));
                            if (prevolt) data_list[(int)DATA_TYPE.pVolt].Add((float)(chartdata.winfo.writedata[i].data[ch].prevoltage / 10.0));
                            if (bdTemp) data_list[(int)DATA_TYPE.BdTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].board_temperature / 10.0));
                            if (batTemp) data_list[(int)DATA_TYPE.BatTemp].Add((float)(chartdata.winfo.writedata[i].data[ch].battery_temperature / 10.0));
                        }
                    }
                    
                    if (data_input)
                    {
                        for (int j = 0; j < 6; j++)
                        {
                            val_data = data_list[j].Select((value, index) =>
                            {
                                var list = val_data[index, j];
                                list.Add(value); // 값 추가
                                return new { index, list };
                            }).ToDictionary(x => x.index, x => x.list)
                                  .Aggregate(val_data, (arr, item) =>
                                  {
                                      arr[item.Key, j] = item.Value;
                                      return arr;
                                  });
                        }

                        if (Vacuum)
                        {
                            Vacuum_data[0].Add(chartdata.winfo.writedata[i].smc_Vacuum[0]);
                            Vacuum_data[1].Add(chartdata.winfo.writedata[i].smc_Vacuum[1]);
                            Vacuum_data[2].Add(chartdata.winfo.writedata[i].smc_Vacuum[2]);
                        }

                        if (ambientTemp)
                        {
                            for (int ambient = 0; ambient < Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT; ambient++)
                            {
                                sys_temp_data[ambient].Add(chartdata.winfo.writedata[i].system_temp[ambient]);
                            }
                        }

                        interval_data_count++;
                        if (interval_data_count % refresh_count == 0)
                        {
                            if (sum_progress > 0)
                                progressForm.progressBar1.Value = (int)(((float)i / (float)chartdata.datacount) * 50.0) + sum_progress;
                            else progressForm.progressBar1.Value = (int)(((float)i / (float)chartdata.datacount) * 100.0);
                            progressForm.UpdateProgressText1(i, chartdata.datacount);
                            Application.DoEvents();
                        }
                    }
                }

                if (InsertedTimeDataHashSet.Count > 0) InsertedTimeDataList = new List<InsertedTimeData>(InsertedTimeDataHashSet);

                change_step.Add(interval_data_count);

                treeView1.CheckBoxes = true;
                treeView1.Nodes.Clear();
                treeView1.Nodes.Add("ALL");
                cbDataType.Items.Clear();
                cbChannel.Items.Clear();
                DgvAnalysis_Clear();

                //Treeview 설정
                {
                    if (Vacuum)
                    {
                        treeView1.Nodes[0].Nodes.Add("Vacuum");
                        for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_SMC_COUNT; i++)
                        {
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("smc" + (i + 1).ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[i + (int)ChartColorSumIndex.VACUUM];
                        }
                    }
                    if (ambientTemp)
                    {
                        treeView1.Nodes[0].Nodes.Add("Ambient_Temperature");
                        for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                        {
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("temp" + (i + 1).ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[i + (int)ChartColorSumIndex.AMTEMPERATURE];
                        }
                    }
                    if (volt)
                    {
                        treeView1.Nodes[0].Nodes.Add("Voltage");
                        cbDataType.Items.Add("Volt");
                        dgvAnalysis.Rows[0].Visible = true;
                        for (int i = 0; i < ChList.Count; i++)
                        {
                            int ch_index = ChList[i] - 1;
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("ch" + ChList[i].ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[(ch_index + (int)ChartColorSumIndex.VOLTAGE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)];
                        }
                    }
                    if (curr)
                    {
                        treeView1.Nodes[0].Nodes.Add("Current");
                        cbDataType.Items.Add("Curr");
                        dgvAnalysis.Rows[1].Visible = true;
                        for (int i = 0; i < ChList.Count; i++)
                        {
                            int ch_index = ChList[i] - 1;
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("ch" + ChList[i].ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[(ch_index + (int)ChartColorSumIndex.CURRENT) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)];
                        }
                    }
                    if (capa)
                    {
                        treeView1.Nodes[0].Nodes.Add("Capacity");
                        cbDataType.Items.Add("Capa");
                        dgvAnalysis.Rows[2].Visible = true;
                        for (int i = 0; i < ChList.Count; i++)
                        {
                            int ch_index = ChList[i] - 1;
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("ch" + ChList[i].ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[(ch_index + (int)ChartColorSumIndex.CAPACITY) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)];
                        }
                    }
                    if (prevolt)
                    {
                        treeView1.Nodes[0].Nodes.Add("PM_Voltage");
                        cbDataType.Items.Add("pVolt");
                        dgvAnalysis.Rows[3].Visible = true;
                        for (int i = 0; i < ChList.Count; i++)
                        {
                            int ch_index = ChList[i] - 1;
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("ch" + ChList[i].ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[(ch_index + (int)ChartColorSumIndex.PMVOLTAGE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)];
                        }
                    }
                    if (bdTemp)
                    {
                        treeView1.Nodes[0].Nodes.Add("Board_Temperature");
                        cbDataType.Items.Add("BdTemp");
                        dgvAnalysis.Rows[4].Visible = true;
                        for (int i = 0; i < ChList.Count; i++)
                        {
                            int ch_index = ChList[i] - 1;
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("ch" + ChList[i].ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[(ch_index + (int)ChartColorSumIndex.BDTEMPERATURE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)];
                        }
                    }
                    if (batTemp)
                    {
                        treeView1.Nodes[0].Nodes.Add("Battery_Temperature");
                        cbDataType.Items.Add("BatTemp");
                        dgvAnalysis.Rows[5].Visible = true;
                        for (int i = 0; i < ChList.Count; i++)
                        {
                            int ch_index = ChList[i] - 1;
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes.Add("ch" + ChList[i].ToString());
                            treeView1.Nodes[0].Nodes[treeView1.Nodes[0].Nodes.Count - 1].Nodes[i].ForeColor = Monitor.userclass.GlobalClass.CHART_COLOR[(ch_index + (int)ChartColorSumIndex.BATTEMPERATURE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)];
                        }
                    }
                    for (int i = 0; i < ChList.Count; i++)
                    {
                        int ch_index = ChList[i];
                        cbChannel.Items.Add(ch_index);
                    }
                    if (cbChannel.Items.Count > 0 && cbDataType.Items.Count > 0)
                    {
                        cbChannel.SelectedIndex = 0;
                        cbDataType.SelectedIndex = 0;
                        Coordinates init = new Coordinates(0, 0);
                        Data_Analysis(init);
                    }
                }


                //축 그리기
                yLeftAxis2 = plotGraph.Plot.Axes.AddLeftAxis();
                yRightAxis2 = plotGraph.Plot.Axes.AddRightAxis();

                if (Vacuum)
                {
                    yRightAxis2.Label.Text = "Vacuum(Kpa)";
                    yRightAxis2.Label.ForeColor = ScottPlot.Colors.Gray;
                    yRightAxis2.Color(ScottPlot.Colors.Gray);
                    //yRightAxis2.Label.AntiAlias = false;
                    //yRightAxis2.Label.AntiAlias = false;
                }
                //if (volt || prevolt)
                if (curr || capa)
                {
                    //plotGraph.Plot.Axes.Left.Label.Text = "Voltage(mV)";
                    plotGraph.Plot.Axes.Left.Label.Text = "Current(mA)";
                    plotGraph.Plot.Axes.Left.Label.ForeColor = ScottPlot.Colors.Blue;
                    plotGraph.Plot.Axes.Left.TickLabelStyle.ForeColor = ScottPlot.Colors.Blue;
                    //plotGraph.Plot.Axes.Left.FrameLineStyle.AntiAlias = false;
                    //plotGraph.Plot.Axes.Left.Label.AntiAlias = false;
                }
                //if (curr || capa)
                if (volt || prevolt)
                {
                    //yLeftAxis2.Label.Text = "Current(mA)";
                    yLeftAxis2.Label.Text = "Voltage(mV)";
                    yLeftAxis2.Label.ForeColor = ScottPlot.Colors.Green;
                    yLeftAxis2.Color(ScottPlot.Colors.Green);
                    //yLeftAxis2.FrameLineStyle.AntiAlias = false;
                    //yLeftAxis2.Label.AntiAlias = false;
                }
                if (bdTemp || batTemp || ambientTemp)
                {
                    plotGraph.Plot.Font.Set("Microsoft YaHei");
                    plotGraph.Plot.Axes.Right.Label.Text = "Temperature(℃)";
                    plotGraph.Plot.Axes.Right.Label.ForeColor = ScottPlot.Colors.Red;
                    plotGraph.Plot.Axes.Right.TickLabelStyle.ForeColor = ScottPlot.Colors.Red;
                    //plotGraph.Plot.Axes.Right.FrameLineStyle.AntiAlias = false;
                    //plotGraph.Plot.Axes.Right.Label.AntiAlias = false;
                }

                ScottPlot.TickGenerators.NumericAutomatic myTickGenerator = new ScottPlot.TickGenerators.NumericAutomatic();
                myTickGenerator.LabelFormatter = axisX_Text;
                plotGraph.Plot.Axes.Bottom.TickGenerator = myTickGenerator;

                // 25.02.24 소수점 표기 추가
                ScottPlot.TickGenerators.NumericAutomatic myTickGeneratorY = new ScottPlot.TickGenerators.NumericAutomatic();
                myTickGeneratorY.LabelFormatter = axisY_Text;
                plotGraph.Plot.Axes.Left.TickGenerator = myTickGeneratorY;

                ScottPlot.TickGenerators.NumericAutomatic myTickGeneratorY2 = new ScottPlot.TickGenerators.NumericAutomatic();
                myTickGeneratorY2.LabelFormatter = axisY_Text;

                //double sampleRate = (60 * (10.0 / time_interval))/10.0;
                double sampleRate = 1;
                int ch_num = 0;
                int ambient_num = 0;
                int vacu_num = 0;
                try
                {
                    for (int i = 0; i < ChartList.Count; i++)
                    {
                        if (ChartList[i].Contains("Current"))
                        {
                            ch_num = Int32.Parse(ChartList[i].Substring(2, ChartList[i].IndexOf("_") - 2)) - 1;
                            var sig = plotGraph.Plot.Add.Signal(val_data[ch_num, (int)Monitor.userclass.ChartLoadDataIndex.Curr].ToArray());
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(ch_num + (int)ChartColorSumIndex.CURRENT) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            //sig.LineStyle.AntiAlias = false;
                            //sig.Axes.YAxis = yLeftAxis2;
                            sig.Axes.YAxis = plotGraph.Plot.Axes.Left;
                            sig.Label = ChartList[i];
                        }
                        if (ChartList[i].Contains("Capacity"))
                        {
                            ch_num = Int32.Parse(ChartList[i].Substring(2, ChartList[i].IndexOf("_") - 2)) - 1;
                            var sig = plotGraph.Plot.Add.Signal(val_data[ch_num, (int)Monitor.userclass.ChartLoadDataIndex.Capa].ToArray());
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(ch_num + (int)ChartColorSumIndex.CAPACITY) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            //sig.LineStyle.AntiAlias = false;
                            //sig.Axes.YAxis = yLeftAxis2;
                            sig.Axes.YAxis = plotGraph.Plot.Axes.Left;
                            sig.Label = ChartList[i];
                        }
                        else if (ChartList[i].Contains("Board_Temperature"))
                        {
                            ch_num = Int32.Parse(ChartList[i].Substring(2, ChartList[i].IndexOf("_") - 2)) - 1;
                            var sig = plotGraph.Plot.Add.Signal(val_data[ch_num, (int)Monitor.userclass.ChartLoadDataIndex.BdTemp].ToArray());
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(ch_num + (int)ChartColorSumIndex.BDTEMPERATURE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            sig.Axes.YAxis = plotGraph.Plot.Axes.Right;
                            //sig.LineStyle.AntiAlias = false;
                            sig.Label = ChartList[i];
                        }
                        else if (ChartList[i].Contains("Battery_Temperature"))
                        {
                            ch_num = Int32.Parse(ChartList[i].Substring(2, ChartList[i].IndexOf("_") - 2)) - 1;
                            var sig = plotGraph.Plot.Add.Signal(val_data[ch_num, (int)Monitor.userclass.ChartLoadDataIndex.BatTemp].ToArray());
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(ch_num + (int)ChartColorSumIndex.BATTEMPERATURE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            sig.Axes.YAxis = plotGraph.Plot.Axes.Right;
                            //sig.LineStyle.AntiAlias = false;
                            sig.Label = ChartList[i];
                        }
                        else if (ChartList[i].Contains("PM_Voltage"))
                        {
                            ch_num = Int32.Parse(ChartList[i].Substring(2, ChartList[i].IndexOf("_") - 2)) - 1;
                            var sig = plotGraph.Plot.Add.Signal(val_data[ch_num, (int)Monitor.userclass.ChartLoadDataIndex.PVolt].ToArray());
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(ch_num + (int)ChartColorSumIndex.PMVOLTAGE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            //sig.Axes.YAxis = plotGraph.Plot.Axes.Left;
                            sig.Axes.YAxis = yLeftAxis2;
                            //sig.LineStyle.AntiAlias = false;
                            sig.Label = ChartList[i];

                            // 소수점 표기 추가
                            sig.Axes.YAxis.TickGenerator = myTickGeneratorY2;
                        }
                        else if (ChartList[i].Contains("Voltage"))
                        {
                            ch_num = Int32.Parse(ChartList[i].Substring(2, ChartList[i].IndexOf("_") - 2)) - 1;
                            var sig = plotGraph.Plot.Add.Signal(val_data[ch_num, (int)Monitor.userclass.ChartLoadDataIndex.Volt].ToArray());
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(ch_num + (int)ChartColorSumIndex.VOLTAGE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            //sig.Axes.YAxis = plotGraph.Plot.Axes.Left;
                            sig.Axes.YAxis = yLeftAxis2;
                            //sig.LineStyle.AntiAlias = false;
                            sig.Label = ChartList[i];

                            // 소수점 표기 추가
                            sig.Axes.YAxis.TickGenerator = myTickGeneratorY2;
                        }
                        else if (ChartList[i].Contains("Ambient_Temperature"))
                        {
                            int sel_index = int.Parse(ChartList[i].Substring("Ambient_Temperature".Length, 1));
                            var sig = plotGraph.Plot.Add.Signal(sys_temp_data[sel_index - 1].ToArray());
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(ambient_num++ + (int)ChartColorSumIndex.AMTEMPERATURE) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            sig.Axes.YAxis = plotGraph.Plot.Axes.Right;
                            //sig.LineStyle.AntiAlias = false;
                            sig.Label = ChartList[i];
                        }
                        else if (ChartList[i].Contains("Vacuum"))
                        {
                            int sel_index = int.Parse(ChartList[i].Substring("Vacuum".Length, 1));
                            var sig = plotGraph.Plot.Add.Signal(Vacuum_data[sel_index - 1].ToArray());
                            sig.Data.Period = sampleRate;
                            sig.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[(vacu_num++ + (int)ChartColorSumIndex.VACUUM) % (Monitor.userclass.GlobalClass.CHART_COLOR.Length - 1)].ToArgb());
                            sig.Axes.XAxis = plotGraph.Plot.Axes.Bottom;
                            sig.Axes.YAxis = yRightAxis2;
                            //sig.LineStyle.AntiAlias = false;
                            sig.Label = ChartList[i];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

                if (stepInfo != string.Empty)
                {
                    string[] stepInfoSplit = stepInfo.Split(',');
                    if (stepInfoSplit.Length > 0)
                    {
                        for (int i = 1; i < change_step.Count; i++)
                        {
                            if (int.TryParse(stepInfoSplit[i - 1], out int opmode))
                            {
                                var bracket = plotGraph.Plot.Add.Bracket(change_step[i - 1], -1, change_step[i], -1, GlobalClass.OpModeShortList[opmode]);
                                bracket.LabelStyle.ForeColor = ScottPlot.Color.FromColor(GlobalClass.OpModeColorList[opmode]);
                                bracket.LineStyle.Color = ScottPlot.Color.FromColor(GlobalClass.OpModeColorList[opmode]);
                                bracket.IsVisible = SectionEnable;
                                SectionList.Add(bracket);
                            }
                            else
                            {
                                var bracket = plotGraph.Plot.Add.Bracket(change_step[i - 1], -1, change_step[i], -1, "step" + i.ToString());
                                bracket.IsVisible = SectionEnable;
                                SectionList.Add(bracket);
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 1; i < change_step.Count; i++)
                    {
                        var bracket = plotGraph.Plot.Add.Bracket(change_step[i - 1], -1, change_step[i], -1, "step" + i.ToString());
                        bracket.IsVisible = SectionEnable;
                        SectionList.Add(bracket);
                    }
                }

                treeView1.AfterCheck += treeView1_AfterCheck;

                plotGraph.Plot.Axes.SetLimits(0, interval_data_count * sampleRate);
                //plotGraph.Plot.Axes.AutoScaleY();
                plotGraph.Plot.Axes.AutoScale();

                // Min 값 설정 방법 - 참고용
                //plotGraph.Plot.Axes.Left.Range.Min = 0;
                //plotGraph.Plot.Axes.Right.Range.Min = 0;
                //yLeftAxis2.Range.Min = 0;

                double maxVolt = 0, minVolt = 0, maxCurr = 0, minCurr = 0, maxCapa = 0, minCapa = 0, maxPVolt = 0, minPVolt = 0, maxBdTemp = 0, minBdTemp = 0, maxBatTemp = 0, minBatTemp = 0;
                double maxChVolt = 0, minChVolt = 0, maxChCurr = 0, minChCurr = 0, maxChCapa = 0, minChCapa = 0, maxChPVolt = 0, minChPVolt = 0, maxChBdTemp = 0, minChBdTemp = 0, maxChBatTemp = 0, minChBatTemp = 0;
                bool isExistVoltValue = false, isExistCurrValue = false, isExistCapaValue = false, isExistPVoltValue = false, isExistBdTempValue = false, isExistBatTempValue = false;
                bool isFirstVol = true, isFirstCur = true, isFirstCap = true, isFirstPvol = true, isFirstBdT = true, isFirstBatT = true;
                for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                {
                    if ((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                    {
                        if (val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Volt].Count > 0)
                        {
                            maxChVolt = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Volt].Max();
                            minChVolt = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Volt].Min();
                            // 25.03.18 Limit check 변경, 전 채널 선택 아닌경우 limit check 안 됨
                            if (isFirstVol)
                            {
                                isFirstVol = false;
                                maxVolt = maxChVolt;
                                minVolt = minChVolt;
                            }
                            else
                            {
                                if (maxVolt < maxChVolt) maxVolt = maxChVolt;
                                if (minVolt > minChVolt) minVolt = minChVolt;
                            }
                            isExistVoltValue = true;
                        }

                        if (val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Curr].Count > 0)
                        {
                            maxChCurr = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Curr].Max();
                            minChCurr = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Curr].Min();
                            if (isFirstCur)
                            {
                                isFirstCur = false;
                                maxCurr = maxChCurr;
                                minCurr = minChCurr;
                            }
                            else
                            {
                                if (maxCurr < maxChCurr) maxCurr = maxChCurr;
                                if (minCurr > minChCurr) minCurr = minChCurr;
                            }
                            isExistCurrValue = true;
                        }

                        if (val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Capa].Count > 0)
                        {
                            maxChCapa = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Capa].Max();
                            minChCapa = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.Capa].Min();
                            if (isFirstCap)
                            {
                                isFirstCap = false;
                                maxCapa = maxChCapa;
                                minCapa = minChCapa;
                            }   
                            else
                            {
                                if (maxCapa < maxChCapa) maxCapa = maxChCapa;
                                if (minCapa > minChCapa) minCapa = minChCapa;
                            }
                            isExistCapaValue = true;
                        }

                        if (val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.PVolt].Count > 0)
                        {
                            maxChPVolt = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.PVolt].Max();
                            minChPVolt = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.PVolt].Min();
                            if (isFirstPvol)
                            {
                                isFirstPvol = false;
                                maxPVolt = maxChPVolt;
                                minPVolt = minChPVolt;
                            }
                            else
                            {
                                if (maxPVolt < maxChPVolt) maxPVolt = maxChPVolt;
                                if (minPVolt > minChPVolt) minPVolt = minChPVolt;
                            }
                            isExistPVoltValue = true;
                        }

                        if (val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.BdTemp].Count > 0)
                        {
                            maxChBdTemp = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.BdTemp].Max();
                            minChBdTemp = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.BdTemp].Min();
                            if (isFirstBdT)
                            {
                                isFirstBdT = false;
                                maxBdTemp = maxChBdTemp;
                                minBdTemp = minChBdTemp;
                            }
                            else
                            {
                                if (maxBdTemp < maxChBdTemp) maxBdTemp = maxChBdTemp;
                                if (minBdTemp > minChBdTemp) minBdTemp = minChBdTemp;
                            }
                            isExistBdTempValue = true;
                        }

                        if (val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.BatTemp].Count > 0)
                        {
                            maxChBatTemp = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.BatTemp].Max();
                            minChBatTemp = val_data[ch, (int)Monitor.userclass.ChartLoadDataIndex.BatTemp].Min();
                            if (isFirstBatT)
                            {
                                isFirstBatT = false;
                                maxBatTemp = maxChBatTemp;
                                minBatTemp = minChBatTemp;
                            }
                            else
                            {
                                if (maxBatTemp < maxChBatTemp) maxBatTemp = maxChBatTemp;
                                if (minBatTemp > minChBatTemp) minBatTemp = minChBatTemp;
                            }
                            isExistBatTempValue = true;
                        }
                    }
                }

                if (isExistPVoltValue && prevolt) plotGraph.Plot.Axes.SetLimitsY(minPVolt - (maxPVolt - minPVolt) / 100 * 10, maxPVolt + (maxPVolt - minPVolt) / 100 * 10, yLeftAxis2);
                if (isExistVoltValue && volt) plotGraph.Plot.Axes.SetLimitsY(minVolt - (maxVolt - minVolt) / 100 * 10, maxVolt + (maxVolt - minVolt) / 100 * 10, yLeftAxis2);
                if ((isExistVoltValue && volt) && (isExistPVoltValue && prevolt)) // 축 공유때문에 두개 다 표시해야 할 경우 최대~최소 폭이 더 큰 쪽에 맞춰 그래프 축 범위 수정
                {
                    if ((maxVolt - minVolt) < (maxPVolt - minPVolt)) plotGraph.Plot.Axes.SetLimitsY(minPVolt - (maxPVolt - minPVolt) / 100 * 10, maxPVolt + (maxPVolt - minPVolt) / 100 * 10, yLeftAxis2);
                    else plotGraph.Plot.Axes.SetLimitsY(minVolt - (maxVolt - minVolt) / 100 * 10, maxVolt + (maxVolt - minVolt) / 100 * 10, yLeftAxis2);
                }
                if (isExistCurrValue && curr) plotGraph.Plot.Axes.SetLimitsY(minCurr - (maxCurr - minCurr) / 100 * 10, maxCurr + (maxCurr - minCurr) / 100 * 10, plotGraph.Plot.Axes.Left);
                if (isExistCapaValue && capa) plotGraph.Plot.Axes.SetLimitsY(minCapa - (maxCapa - minCapa) / 100 * 10, maxCapa + (maxCapa - minCapa) / 100 * 10, plotGraph.Plot.Axes.Left);
                if ((isExistCurrValue && curr) && (isExistCapaValue && capa)) // 축 공유때문에 두개 다 표시해야 할 경우 최대~최소 폭이 더 큰 쪽에 맞춰 그래프 축 범위 수정
                {
                    if ((maxCurr - minCurr) < (maxCapa - minCapa)) plotGraph.Plot.Axes.SetLimitsY(minCapa - (maxCapa - minCapa) / 100 * 10, maxCapa + (maxCapa - minCapa) / 100 * 10, plotGraph.Plot.Axes.Left);
                    else plotGraph.Plot.Axes.SetLimitsY(minCurr - (maxCurr - minCurr) / 100 * 10, maxCurr + (maxCurr - minCurr) / 100 * 10, plotGraph.Plot.Axes.Left);
                }
                if (isExistBdTempValue && bdTemp) plotGraph.Plot.Axes.SetLimitsY(minBdTemp - (maxBdTemp - minBdTemp) / 100 * 10, maxBdTemp + (maxBdTemp - minBdTemp) / 100 * 10, plotGraph.Plot.Axes.Right);
                if (isExistBatTempValue && batTemp) plotGraph.Plot.Axes.SetLimitsY(minBatTemp - (maxBatTemp - minBatTemp) / 100 * 10, maxBatTemp + (maxBatTemp - minBatTemp) / 100 * 10, plotGraph.Plot.Axes.Right);
                if ((isExistBdTempValue && bdTemp) && (isExistBatTempValue && batTemp)) // 축 공유때문에 두개 다 표시해야 할 경우 최대~최소 폭이 더 큰 쪽에 맞춰 그래프 축 범위 수정
                {
                    if ((maxBdTemp - minBdTemp) < (maxBatTemp - minBatTemp)) plotGraph.Plot.Axes.SetLimitsY(minBatTemp - (maxBatTemp - minBatTemp) / 100 * 10, maxBatTemp + (maxBatTemp - minBatTemp) / 100 * 10, plotGraph.Plot.Axes.Right);
                    else plotGraph.Plot.Axes.SetLimitsY(minBdTemp - (maxBdTemp - minBdTemp) / 100 * 10, maxBdTemp + (maxBdTemp - minBdTemp) / 100 * 10, plotGraph.Plot.Axes.Right);
                }

                progressForm.progressBar1.Value = 100;
                progressForm.progressBar1.Text = select_filename.TrimEnd(',', ' ');
                treeView1.Nodes[0].Checked = true;
                treeView1.Nodes[0].Expand();
                plotGraph.Plot.Legend.IsVisible = false;
                plotGraph.Refresh();

            }


            if (sw != null)
            {
                System.Diagnostics.Trace.WriteLine("end=" + sw.ElapsedMilliseconds.ToString());
                sw.Stop();
                sw = null;
            }
            names = null;

            for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_CHANNEL; i++)
            {
                //for (int j = 0; j < 6; j++)
                //val_data[i, j].Clear();           //20241204 test
            }

            for (int i = 0; i < Vacuum_data.Length; i++) Vacuum_data[i].Clear();
            for (int i = 0; i < sys_temp_data.Length; i++) sys_temp_data[i].Clear();
            GC.Collect();

            progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
        }

        private string axisX_Text(double position)
        {
            if (position == 0)
                return "0";
            else
            {
                string ret = string.Empty;
                if (cbLocalCsvUse.Checked)
                {
                    if (position > 0 && InsertedTimeDataList.Count() > 0 && InsertedTimeDataList.Count() >= position)
                    {
                        int index = (int)(position - 1);
                        DateTime t1 = new DateTime(1990, 08, 20, InsertedTimeDataList[0].hour, InsertedTimeDataList[0].minute, InsertedTimeDataList[0].second);
                        DateTime t2 = new DateTime(1990, 08, 20, InsertedTimeDataList[index].hour, InsertedTimeDataList[index].minute, InsertedTimeDataList[index].second);
                        TimeSpan ts = t2 - t1;
                        // 만약 공정 진행 중 다음날로 넘어가서 t2가 t1보다 이전 시간이라면, t2를 다음날로 넘기고 계산
                        if (t2 < t1)
                        {
                            ts = t2.AddDays(1) - t1;
                        }
                        ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                    }
                    else if (InsertedTimeDataList.Count() > 0 && InsertedTimeDataList.Count() < position) // 25.03.18 예외처리 추가
                    {
                        int max_cnt = InsertedTimeDataList.Count() - 1;
                        DateTime t1 = new DateTime(1990, 08, 20, InsertedTimeDataList[0].hour, InsertedTimeDataList[0].minute, InsertedTimeDataList[0].second);
                        DateTime t2 = new DateTime(1990, 08, 20, InsertedTimeDataList[max_cnt].hour, InsertedTimeDataList[max_cnt].minute, InsertedTimeDataList[max_cnt].second);
                        TimeSpan ts = t2 - t1;
                        // 만약 공정 진행 중 다음날로 넘어가서 t2가 t1보다 이전 시간이라면, t2를 다음날로 넘기고 계산
                        if (t2 < t1)
                        {
                            ts = t2.AddDays(1) - t1;
                        }
                        int over_cnt = (int)(position - InsertedTimeDataList.Count());

                        switch (local_time_interval)
                        {
                            // 10, 5 sec 추가
                            case 100:
                                over_cnt *= 10;
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 50:
                                over_cnt *= 5;
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 30:
                                over_cnt *= 3;
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 10:
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 5:
                                over_cnt *= 500;
                                ts = ts.Add(TimeSpan.FromMilliseconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 1:
                                over_cnt *= 100;
                                ts = ts.Add(TimeSpan.FromMilliseconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                        }
                        // 기존 코드
                        //ret = string.Format("{0:D}:{1:D2}", (Int32)(((position * local_time_interval * (time_interval * 100.0)) / 1000.0) / 60.0), (Int32)(((position * (time_interval * 100.0)) / 1000.0) % 60));
                    }
                }
                else
                {
                    if (position > 0 && InsertedTimeDataList.Count() > 0 && InsertedTimeDataList.Count() >= position)
                    {
                        int index = (int)(position - 1);
                        DateTime t1 = new DateTime(1990, 08, 20, InsertedTimeDataList[0].hour, InsertedTimeDataList[0].minute, InsertedTimeDataList[0].second);
                        DateTime t2 = new DateTime(1990, 08, 20, InsertedTimeDataList[index].hour, InsertedTimeDataList[index].minute, InsertedTimeDataList[index].second);
                        TimeSpan ts = t2 - t1;
                        // 만약 공정 진행 중 다음날로 넘어가서 t2가 t1보다 이전 시간이라면, t2를 다음날로 넘기고 계산
                        if (t2 < t1)
                        {
                            ts = t2.AddDays(1) - t1;
                        }
                        ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                    }
                    else if (InsertedTimeDataList.Count() > 0 && InsertedTimeDataList.Count() < position)
                    {
                        int max_cnt = InsertedTimeDataList.Count() - 1;
                        DateTime t1 = new DateTime(1990, 08, 20, InsertedTimeDataList[0].hour, InsertedTimeDataList[0].minute, InsertedTimeDataList[0].second);
                        DateTime t2 = new DateTime(1990, 08, 20, InsertedTimeDataList[max_cnt].hour, InsertedTimeDataList[max_cnt].minute, InsertedTimeDataList[max_cnt].second);
                        TimeSpan ts = t2 - t1;
                        // 만약 공정 진행 중 다음날로 넘어가서 t2가 t1보다 이전 시간이라면, t2를 다음날로 넘기고 계산
                        if (t2 < t1)
                        {
                            ts = t2.AddDays(1) - t1;
                        }
                        int over_cnt = (int)(position - InsertedTimeDataList.Count());

                        switch (time_interval)
                        {
                            // 10, 5 sec 추가
                            case 100:
                                over_cnt *= 10;
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 50:
                                over_cnt *= 5;
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 30:
                                over_cnt *= 3;
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 10:
                                ts = ts.Add(TimeSpan.FromSeconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 5:
                                over_cnt *= 500;
                                ts = ts.Add(TimeSpan.FromMilliseconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                            case 1:
                                over_cnt *= 100;
                                ts = ts.Add(TimeSpan.FromMilliseconds(over_cnt));
                                ret = string.Format("{0:D}:{1:D2}", (Int32)(ts.Hours * 60 + ts.Minutes), (Int32)(ts.Seconds));
                                break;
                        }
                        // 기존 코드
                        //Trace.WriteLine("position : " + position);
                        //ret = string.Format("{0:D}:{1:D2}", (Int32)(((position * (time_interval * 100.0)) / 1000.0) / 60.0), (Int32)(((position * (time_interval * 100.0)) / 1000.0) % 60));
                    }
                }
                return ret;
            }
        }

        private string axisY_Text(double position)
        {
            if (position == 0)
                return "0.0";
            else
            {
                string ret = string.Empty;
                ret = string.Format("{0:F1}", position);
                return ret;
            }
        }

        private void PlotGraph_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            Pixel mousePixel = new Pixel(e.X, e.Y);
            Coordinates mouseCoordinates1 = plotGraph.Plot.GetCoordinates(mousePixel);
            if (CoordinateEnable)
            {
                Coordinates mouseCoordinates2 = plotGraph.Plot.GetCoordinates(mousePixel, plotGraph.Plot.Axes.Bottom, plotGraph.Plot.Axes.Right);
                Coordinates mouseCoordinates3 = plotGraph.Plot.GetCoordinates(mousePixel, plotGraph.Plot.Axes.Bottom, yLeftAxis2);
                Coordinates mouseCoordinates4 = plotGraph.Plot.GetCoordinates(mousePixel, plotGraph.Plot.Axes.Bottom, yRightAxis2);
                axLineX.X = mouseCoordinates1.X;
                if (chartdata.datacount > (int)mouseCoordinates1.X)
                {
                    if (chartdata.winfo.writedata.Count > 0) // 예외처리 추가
                    {
                        // 24.08.09 시간축 표시 변경
                        axLineX.Text = axisX_Text(mouseCoordinates1.X);
                    }
                }

                // volt는 항상 축 존재
                axLine1.Y = mouseCoordinates1.Y;
                axLine1.Text = mouseCoordinates1.Y.ToString("F1");

                if (bdTemp || batTemp || ambientTemp)
                {
                    axLine2.Axes.YAxis = plotGraph.Plot.Axes.Right;
                    axLine2.Y = mouseCoordinates2.Y;
                    axLine2.Text = mouseCoordinates2.Y.ToString("F1");
                    axLine2.LabelOppositeAxis = true;
                }

                //if (curr || capa)
                if (volt || prevolt)
                {
                    axLine3.Axes.YAxis = yLeftAxis2;
                    axLine3.Y = mouseCoordinates3.Y;
                    axLine3.Text = mouseCoordinates3.Y.ToString("F1");
                }

                if (Vacuum)
                {
                    axLine4.Axes.YAxis = yRightAxis2; // 24.08.09 Right 2번째축에 표시 안 됨 -> 배경 투명 후 앞에 Offset 넣어서 해결...
                    axLine4.Y = mouseCoordinates4.Y;
                    axLine4.Text = "                                   " + mouseCoordinates4.Y.ToString("F1");
                    axLine4.LabelOppositeAxis = true;
                }

                axLineY.Y = mouseCoordinates1.Y;
                plotGraph.Refresh();
            }

            if (DataAnalysisEnable)
            {
                Data_Analysis(mouseCoordinates1);
            }

        }

        private void SelectDataToShow(int ch, DATA_TYPE dt)
        {
            if (dt == DATA_TYPE.NONE)
            {
                if (cbDataType.Items.Count <= 0)
                    return;
                dataType = (DATA_TYPE)Enum.Parse(typeof(DATA_TYPE), cbDataType.SelectedItem.ToString(), true);
                dt = dataType;
            }

            var DataList = val_data[ch, (int)dt];

            if (DataList.Count > 0)
            {
                int X = (int)Math.Round(xLine.X);
                dgvAnalysis.Columns[4].HeaderText = ($"T{InsertedTimeDataList[X].hour:D2}:{InsertedTimeDataList[X].minute:D2}:{InsertedTimeDataList[X].second:D2}:{InsertedTimeDataList[X].millisecond:D3} ({axisX_Text(xLine.X)}) ");

                lblFileDate.Text = FileDate;

                xLine.Text = axisX_Text(xLine.X);

                switch (dt)
                {
                    case DATA_TYPE.Volt:
                        yLine.Axes.YAxis = yLeftAxis2;
                        break;

                    case DATA_TYPE.Curr:
                        yLine.Axes.YAxis = plotGraph.Plot.Axes.Left;
                        break;

                    case DATA_TYPE.Capa:
                        yLine.Axes.YAxis = plotGraph.Plot.Axes.Left;
                        break;

                    case DATA_TYPE.pVolt:
                        yLine.Axes.YAxis = yLeftAxis2;
                        break;

                    case DATA_TYPE.BdTemp:
                        yLine.Axes.YAxis = plotGraph.Plot.Axes.Right;
                        break;

                    case DATA_TYPE.BatTemp:
                        yLine.Axes.YAxis = plotGraph.Plot.Axes.Right;
                        break;

                    case DATA_TYPE.NONE:
                        dataType = (DATA_TYPE)Enum.Parse(typeof(DATA_TYPE), cbDataType.SelectedItem.ToString(), true);
                        break;

                }
                if (xLine.X >= 0 && xLine.X < DataList.Count)
                {
                    yLine.Y = DataList[X];
                    yLine.Text = DataList[X].ToString();
                    yLine.LabelOppositeAxis = true;
                }

                plotGraph.Refresh();
            }
        }

        private void buttonLeft_Click(object sender, EventArgs e)
        {
            if (cbChannel.Items.Count > 0)
            {
                int ch = (int)cbChannel.SelectedItem - 1;

                DATA_TYPE dt = (DATA_TYPE)Enum.Parse(typeof(DATA_TYPE), cbDataType.SelectedItem.ToString());
                var DataList = val_data[ch, (int)dt];
                if (DataList.Count > 0 && xLine.X - 1 >= 0)
                {
                    xLine.X -= 1;
                    xLine.Text = axisX_Text(xLine.X);

                    SelectDataToShow(ch, dataType);

                    plotGraph.Refresh();
                }

                var VoltList = val_data[ch, 0];
                var CurrList = val_data[ch, 1];
                var CapaList = val_data[ch, 2];
                var pVoltList = val_data[ch, 3];
                var BdTempList = val_data[ch, 4];
                var BatTempList = val_data[ch, 5];

                Check_Data_Time_Limit(VoltList, (int)Math.Round(xLine.X), 0);
                Check_Data_Time_Limit(CurrList, (int)Math.Round(xLine.X), 1);
                Check_Data_Time_Limit(CapaList, (int)Math.Round(xLine.X), 2);
                Check_Data_Time_Limit(pVoltList, (int)Math.Round(xLine.X), 3);
                Check_Data_Time_Limit(BdTempList, (int)Math.Round(xLine.X), 4);
                Check_Data_Time_Limit(BatTempList, (int)Math.Round(xLine.X), 5);
            }
        }

        private void buttonRight_Click(object sender, EventArgs e)
        {
            if (cbChannel.Items.Count > 0)
            {
                int ch = (int)cbChannel.SelectedItem - 1;

                DATA_TYPE dt = (DATA_TYPE)Enum.Parse(typeof(DATA_TYPE), cbDataType.SelectedItem.ToString());
                var DataList = val_data[ch, (int)dt];
                if (DataList.Count > 0 && (int)Math.Round(xLine.X + 1) < DataList.Count)
                {
                    xLine.X += 1;
                    xLine.Text = axisX_Text(xLine.X);

                    SelectDataToShow(ch, dataType);

                    plotGraph.Refresh();
                }

                var VoltList = val_data[ch, 0];
                var CurrList = val_data[ch, 1];
                var CapaList = val_data[ch, 2];
                var pVoltList = val_data[ch, 3];
                var BdTempList = val_data[ch, 4];
                var BatTempList = val_data[ch, 5];

                Check_Data_Time_Limit(VoltList, (int)Math.Round(xLine.X), 0);
                Check_Data_Time_Limit(CurrList, (int)Math.Round(xLine.X), 1);
                Check_Data_Time_Limit(CapaList, (int)Math.Round(xLine.X), 2);
                Check_Data_Time_Limit(pVoltList, (int)Math.Round(xLine.X), 3);
                Check_Data_Time_Limit(BdTempList, (int)Math.Round(xLine.X), 4);
                Check_Data_Time_Limit(BatTempList, (int)Math.Round(xLine.X), 5);
            }
        }

        private void btnChannelSet_Click(object sender, EventArgs e)
        {
            if (cbChannel.Items.Count > 0)
            {
                int ch = (int)cbChannel.SelectedItem - 1;
                if (cbDataType.Items.Count > 0) dataType = (DATA_TYPE)Enum.Parse(typeof(DATA_TYPE), cbDataType.SelectedItem.ToString(), true);
                SelectDataToShow(ch, dataType);

                int x = (int)Math.Round(xLine.X);

                var VoltList = val_data[ch, 0];
                var CurrList = val_data[ch, 1];
                var CapaList = val_data[ch, 2];
                var pVoltList = val_data[ch, 3];
                var BdTempList = val_data[ch, 4];
                var BatTempList = val_data[ch, 5];

                Check_Data_Time_Limit(VoltList, x, 0);
                Check_Data_Time_Limit(CurrList, x, 1);
                Check_Data_Time_Limit(CapaList, x, 2);
                Check_Data_Time_Limit(pVoltList, x, 3);
                Check_Data_Time_Limit(BdTempList, x, 4);
                Check_Data_Time_Limit(BatTempList, x, 5);
            }
        }

        private void Data_Analysis(Coordinates mouseCoordinates)
        {
            if (cbDataType.Items.Count > 0)
            {
                dataType = (DATA_TYPE)Enum.Parse(typeof(DATA_TYPE), cbDataType.SelectedItem.ToString(), true);
            }
            else
            {
                return;
            }

            int x = (int)Math.Round(mouseCoordinates.X);
            int ch = (int)cbChannel.SelectedItem - 1;

            var VoltList = val_data[ch, 0];
            var CurrList = val_data[ch, 1];
            var CapaList = val_data[ch, 2];
            var pVoltList = val_data[ch, 3];
            var BdTempList = val_data[ch, 4];
            var BatTempList = val_data[ch, 5];

            Check_Data_Time_Limit(VoltList, x, 0);
            Check_Data_Time_Limit(CurrList, x, 1);
            Check_Data_Time_Limit(CapaList, x, 2);
            Check_Data_Time_Limit(pVoltList, x, 3);
            Check_Data_Time_Limit(BdTempList, x, 4);
            Check_Data_Time_Limit(BatTempList, x, 5);

            if (VoltList.Count > 0 || CurrList.Count > 0 || CapaList.Count > 0 || pVoltList.Count > 0 || BdTempList.Count > 0 || BatTempList.Count > 0)
            {
                if (x >= 0 && x < val_data[ch, (int)dataType].Count)
                    xLine.X = mouseCoordinates.X;
                xLine.Text = axisX_Text(mouseCoordinates.X);

                SelectDataToShow(ch, dataType); // X축 값 정해진 후에 써야함
            }


            dgvAnalysis.Refresh();
            plotGraph.Refresh();
        }

        private void Check_Data_Time_Limit(List<float> DataList, int x, int row)
        {
            if (DataList.Count > 0 && x >= 0 && x < DataList.Count)
            {
                dgvAnalysis.Rows[row].Cells[4].Value = DataList[x];
                if (x - 4 >= 0)
                {
                    dgvAnalysis.Rows[row].Cells[0].Value = DataList[x - 4];
                    dgvAnalysis.Rows[row].Cells[1].Value = DataList[x - 3];
                    dgvAnalysis.Rows[row].Cells[2].Value = DataList[x - 2];
                    dgvAnalysis.Rows[row].Cells[3].Value = DataList[x - 1];
                }
                else if (x - 3 >= 0)
                {
                    dgvAnalysis.Rows[row].Cells[0].Value = "-";
                    dgvAnalysis.Rows[row].Cells[1].Value = DataList[x - 3];
                    dgvAnalysis.Rows[row].Cells[2].Value = DataList[x - 2];
                    dgvAnalysis.Rows[row].Cells[3].Value = DataList[x - 1];
                }

                else if (x - 2 >= 0)
                {
                    dgvAnalysis.Rows[row].Cells[0].Value = "-";
                    dgvAnalysis.Rows[row].Cells[1].Value = "-";
                    dgvAnalysis.Rows[row].Cells[2].Value = DataList[x - 2];
                    dgvAnalysis.Rows[row].Cells[3].Value = DataList[x - 1];
                }

                else if (x - 1 >= 0)
                {
                    dgvAnalysis.Rows[row].Cells[0].Value = "-";
                    dgvAnalysis.Rows[row].Cells[1].Value = "-";
                    dgvAnalysis.Rows[row].Cells[2].Value = "-";
                    dgvAnalysis.Rows[row].Cells[3].Value = DataList[x - 1];
                }

                else
                {
                    dgvAnalysis.Rows[row].Cells[0].Value = "-";
                    dgvAnalysis.Rows[row].Cells[1].Value = "-";
                    dgvAnalysis.Rows[row].Cells[2].Value = "-";
                    dgvAnalysis.Rows[row].Cells[3].Value = "-";
                }

                if (x + 4 < DataList.Count)
                {
                    dgvAnalysis.Rows[row].Cells[5].Value = DataList[x + 1];
                    dgvAnalysis.Rows[row].Cells[6].Value = DataList[x + 2];
                    dgvAnalysis.Rows[row].Cells[7].Value = DataList[x + 3];
                    dgvAnalysis.Rows[row].Cells[8].Value = DataList[x + 4];
                }

                else if (x + 3 < DataList.Count)
                {
                    dgvAnalysis.Rows[row].Cells[5].Value = DataList[x + 1];
                    dgvAnalysis.Rows[row].Cells[6].Value = DataList[x + 2];
                    dgvAnalysis.Rows[row].Cells[7].Value = DataList[x + 3];
                    dgvAnalysis.Rows[row].Cells[8].Value = "-";
                }

                else if (x + 2 < DataList.Count)
                {
                    dgvAnalysis.Rows[row].Cells[5].Value = DataList[x + 1];
                    dgvAnalysis.Rows[row].Cells[6].Value = DataList[x + 2];
                    dgvAnalysis.Rows[row].Cells[7].Value = "-";
                    dgvAnalysis.Rows[row].Cells[8].Value = "-";
                }

                else if (x + 1 < DataList.Count)
                {
                    dgvAnalysis.Rows[row].Cells[5].Value = DataList[x + 1];
                    dgvAnalysis.Rows[row].Cells[6].Value = "-";
                    dgvAnalysis.Rows[row].Cells[7].Value = "-";
                    dgvAnalysis.Rows[row].Cells[8].Value = "-";
                }

                else
                {
                    dgvAnalysis.Rows[row].Cells[5].Value = "-";
                    dgvAnalysis.Rows[row].Cells[6].Value = "-";
                    dgvAnalysis.Rows[row].Cells[7].Value = "-";
                    dgvAnalysis.Rows[row].Cells[8].Value = "-";
                }
                dgvAnalysis.Refresh();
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


        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (m_bEntrance)
                {
                    m_bEntrance = false;
                    ChildTreeNodeCheck(e.Node, e.Node.Checked);
                    ParentTreeNodeCheck(e.Node, e.Node.Checked);
                    Check_Update();
                    plotGraph.Refresh();
                    m_bEntrance = true;
                }
            }
            catch (Exception ex)
            {
                m_bEntrance = true;
                System.Diagnostics.Trace.WriteLine("treeView1_AfterCheck Exception(" + ex.Message + ")");
            }
        }

        private void Check_Update()
        {
            int cnt = plotGraph.Plot.GetPlottables().Count();
            if (treeView1.Nodes.Count > 0)
            {
                for (int i = 0; i < treeView1.Nodes[0].Nodes.Count; i++)
                {
                    for (int j = 0; j < cnt; j++)
                    {
                        if (plotGraph.Plot.GetPlottables().ElementAt(j).ToString().Contains("Signal"))
                        {
                            var sig = (Signal)plotGraph.Plot.GetPlottables().ElementAt(j);
                            if (((treeView1.Nodes[0].Nodes[i].Text.CompareTo("Voltage") == 0) && (!sig.Label.Contains("PM_Voltage"))) || (treeView1.Nodes[0].Nodes[i].Text.CompareTo("Voltage") != 0))
                            {
                                if (sig.Label.Contains(treeView1.Nodes[0].Nodes[i].Text))
                                {
                                    int node_cnt = treeView1.Nodes[0].Nodes[i].Nodes.Count;
                                    for (int k = 0; k < node_cnt; k++)
                                    {
                                        if (sig.Label.Contains(Regex.Replace(treeView1.Nodes[0].Nodes[i].Nodes[k].Text, @"[^0-9]", "")))
                                        {
                                            sig.IsVisible = treeView1.Nodes[0].Nodes[i].Nodes[k].Checked;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

        }

        private void ChildTreeNodeCheck(TreeNode node, bool Checked)
        {
            foreach (TreeNode childNode in node.Nodes)
            {
                ChildTreeNodeCheck(childNode, Checked);
            }
            node.Checked = Checked;
        }

        private void ParentTreeNodeCheck(TreeNode node, bool Checked)
        {
            if (node.Parent == null) return;
            bool bNodesAllCheck = true;

            foreach (TreeNode childNode in node.Parent.Nodes)
            {
                if (childNode.Checked == false)
                {
                    bNodesAllCheck = false;
                    break;
                }
            }
            node.Parent.Checked = bNodesAllCheck;
            ParentTreeNodeCheck(node.Parent, bNodesAllCheck);
        }


#endregion


    }
}
