using Monitor.userclass;
using MonitorAnalysis.control;
using MonitorAnalysis.userclass;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonitorAnalysis.form
{
    public partial class frmGanttChartOptionView : Form
    {
        #region private field
        private ChartDataClass chartdata = new ChartDataClass();
        private GanttChart gc = new GanttChart();
        private List<TimeLineData> dataList = new List<TimeLineData>();
        private int selectID = -1;
        private string filepath = string.Empty;
        private string fullpath = string.Empty;
        private bool m_bEntrance = true;
        private bool Vacuum = false;
        private bool Volt = false;
        private bool Curr = false;
        private bool Capa = false;
        private bool Prevolt = false;
        private bool BdTemp = false;
        private bool mOCV = false;
        private bool BatTemp = false;
        private bool AmbientTemp = false;
        private int timeinterval = 0;
        private string csvpath = string.Empty;
        private List<int> Channel = new List<int>();
        private uint[] selChBit = new uint[3];
        private byte mFromStep = 0;
        private byte mToStep = 0;
        private bool mStepCheck = false;
        private bool mCharge = false;
        private bool mDischarge = false;
        private bool mRest = false;
        private string mStepInfo = string.Empty;
        private string FileDate = string.Empty;
        #endregion

        #region public field
        public ChartDataClass GetInstance()
        {
            return chartdata;
        }

        public string GetStepInfo()
        {
            return mStepInfo;
        }

        public bool vacuum()
        {
            return Vacuum;
        }

        public bool volt()
        {
            return Volt;
        }
        
        public bool curr()
        {
            return Curr;
        }
        
        public bool capa()
        {
            return Capa;
        }
        
        public bool prevolt()
        {
            return Prevolt;
        }
        
        public bool bdTemp()
        {
            return BdTemp;
        }
        
        public bool batTemp()
        {
            return BatTemp;
        }
        
        public bool ambientTemp()
        {
            return AmbientTemp;
        }
        
        public int GetTimeInterval()
        {
            return timeinterval;
        }
        
        public string GetCsvPath()
        {
            return csvpath;
        }
        
        public List<int> GetChList()
        {
            return Channel;
        }

        public uint[] GetSelChBit()
        {
            return selChBit;
        }
        
        public byte fromstep()
        {
            return mFromStep;
        }
        
        public byte tostep()
        {
            return mToStep;
        }
        
        public bool stepcheck()
        {
            return mStepCheck;
        }
        
        public bool chargeUse()
        {
            return mCharge;
        }
        
        public bool dischargeUse()
        {
            return mDischarge;
        }
        
        public bool ocvUse()
        {
            return mOCV;
        }
        
        public bool restUse()
        {
            return mRest;
        }

        public string GetFileDate()
        {
            return FileDate;
        }
        #endregion

        public frmGanttChartOptionView(List<TimeLineData> dbList)
        {
            InitializeComponent();

            dataList = dbList.ToList();
        }

        private void frmGanttChartOptionView_Load(object sender, EventArgs e)
        {
            cbTimeInterval.SelectedIndex = 0;

            gc.Dock = DockStyle.Fill;

            if (dataList.Count > 0)
            {
                var minStartTime = dataList.Min(data => data.start_time);
                var maxEndTime = dataList.Max(data => data.end_time);

                gc.FromDate = new DateTime(minStartTime.Year, minStartTime.Month, minStartTime.Day, minStartTime.Hour - 1, 0, 0);
                gc.ToDate = new DateTime(maxEndTime.Year, maxEndTime.Month, maxEndTime.Day, maxEndTime.Hour + 1, 0, 0);
                gc.Margin = new Padding(10, 10, 3, 3);

                gc.MouseMove += new MouseEventHandler(gc.GanttChart_MouseMove);
                gc.MouseClick += new MouseEventHandler(GanttChart_MouseClick);
                gc.MouseDragged += new MouseEventHandler(gc.GanttChart_MouseDragged);

                gc.MouseWheel += Gc_MouseWheel;
            }
            tableLayoutPanel6.Controls.Add(gc, 0, 0);
            //groupBox4.Controls.Add(gc);
            //tableLayoutPanel1.Controls.Add(gc, 1, 0);
            //tableLayoutPanel1.SetRowSpan(gc, 2);



            int index = 0;
            int bay = 0, floor = 0;
            for (int i = 0; i < dataList.Count; i++)
            {
                if (i != 0 && (bay != dataList[i].bay || floor != dataList[i].floor)) index++;


                // color select
                Color backColor = Color.LightGreen;
                if (dataList[i].step_info.Contains("STOP"))
                {
                    backColor = Color.Orange;
                }
                else if (dataList[i].step_info.Contains("HELD"))
                {
                    backColor = Color.Red;
                }

                //BarInformation bar = new BarInformation("Chamber#" + dataList[i].bay + "-" + dataList[i].floor, dataList[i].start_time, dataList[i].end_time, GlobalClass.CHAMBER_COLOR[index], Color.Black, index, i);
                BarInformation bar = new BarInformation("Chamber#" + dataList[i].bay + "-" + dataList[i].floor, dataList[i].start_time, dataList[i].end_time, backColor, Color.Black, index, i); // Error 시 색상 변경(Red) 고려
                gc.AddChartBar(bar.RowText, bar, bar.FromTime, bar.ToTime, bar.Color, bar.HoverColor, bar.Index);
                bay = dataList[i].bay;
                floor = dataList[i].floor;
                bar = null;
                // list 관리 필요할지? - 사용자 클릭시 정보 받아오는 부분 List에서 하는지?
                //lst.Add(new BarInformation("Chamber#" + dataList[i].chamber_name, dataList[i].start_time, dataList[i].end_time, Color.Black, Color.Black, i));
            }

            SetTreeView();
        }

        #region user function
        private void Gc_MouseWheel(object sender, MouseEventArgs e)
        {
            if (!gc.IsEmptyScrollCheck)
            {
                int currentPosition = gc.ScrollMaxTemp;
                if (e.Delta > 0)
                {
                    if (currentPosition > 300)
                        //gc.LocationY = currentPosition - 70;
                        gc.LocationY = currentPosition - 90;
                    else //gc.LocationY = currentPosition - 55;
                        gc.LocationY = currentPosition - 75;
                }
                else
                {
                    gc.LocationY = currentPosition + 1;
                }
                gc.GanttChart_MouseDragged(sender, null);
            }
        }

        private void SetTreeView()
        {
            tvChlist.Nodes.Clear();
            tvChlist.Nodes.Add("Channel");
            try
            {
                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++) 
                {
                    tvChlist.Nodes[0].Nodes.Add((i + 1).ToString() + "ch");
                }
            }
            catch
            {
            }
            tvChlist.Nodes[0].Checked = true;
            tvChlist.Nodes[0].Expand();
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

        private int GetNodeValue(string nodeText)
        {
            int ret = 0;
            string numStr = nodeText.Length > 3 ? nodeText.Substring(0, 2) : nodeText.Substring(0, 1); // 두자리수(10ch), 한자리수(1ch)
            ret = int.Parse(numStr);
            return ret;
        }

        private uint[] GetBitChannelValue()
        {
            uint[] ret = new uint[3];

            if (tvChlist.Nodes.Count > 0)
            {
                for (int i = 0; i < tvChlist.Nodes[0].Nodes.Count; i++)
                {
                    if (tvChlist.Nodes[0].Nodes[i].Checked)
                    {
                        int nodeValue = GetNodeValue(tvChlist.Nodes[0].Nodes[i].Text) - 1;

                        if (nodeValue >= 0 && nodeValue < GlobalClass.MAX_CHANNEL)
                        {
                            int index = nodeValue / 32;
                            int bitPosition = nodeValue % 32;

                            ret[index] |= (uint)(1 << bitPosition);
                        }
                    }
                }
            }
            return ret;
        }

        private bool CSV_Create(string filepath)
        {
            bool ret = false;
            bool msg = false;
            string path = string.Empty;

            // data, opmode, step에 따라 csv 파일 분류 해서 저장 필요
            // channel
            // info 
            // cbStep cbOpmode cbStopCon cbFault cbSafety cbError cbComplete cbCurOpmode
            // 23.07.07 info 변경
            // cbStep cbOpmode cbStopCon cbError cbComplete cbCurOpmode
            // data
            // cbVacuum cbVolt cbCurr cbCapa cbPrevolt cbBdTemp cbBatTemp
            // opmode
            // cbCharge cbDischarge cbOCV cbRest
            // select step
            // cbStepEnable tbStepFrom tbStepTo

            // tvChlist 역산해서 bit화 시키기
            uint[] sel_chbit = GetBitChannelValue();

            path = filepath;
            csvpath = path;

            Vacuum = (cbVacuum.Checked ? true : false);
            Volt = (cbVolt.Checked ? true : false);
            Curr = (cbCurr.Checked ? true : false);
            Capa = (cbCapa.Checked ? true : false);
            Prevolt = (cbPrevolt.Checked ? true : false);
            BdTemp = (cbBdTemp.Checked ? true : false);
            BatTemp = (cbBatTemp.Checked ? true : false);
            AmbientTemp = (cbAmbientTemp.Checked ? true : false);

            FileStream fs = null;
            StreamWriter sw = null;
            Encoding ec = null;
            try
            {
                if (File.Exists(path)) File.Delete(path);

                string wrireColumn = string.Empty;
                wrireColumn = "InsertedDate";
                if (cbVacuum.Checked) wrireColumn += ",Vacuum1,Vacuum2,Vacuum3";
                if (cbAmbientTemp.Checked)
                {
                    for (int i = 0; i < GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                    {
                        wrireColumn += ",Ambient_Temperature" + (i + 1).ToString();
                    }
                }

                // 사용 채널 판단 필요
                for (int j = 0; j < GlobalClass.MAX_CHANNEL_BIT; j++)
                {
                    uint value = chartdata.winfo.writehead.channel_bit[j]; // binary data
                    uint sel_val = sel_chbit[j];// 사용자 선택 channel

                    for (int bit = 0; bit < 32; bit++)
                    {
                        //if ((value & (1u << bit)) != 0) // ch bit true 시 if문 진입
                        if (((value & (1u << bit)) != 0) && ((sel_val & (1u << bit)) != 0)) // ch bit true 시 if문 진입
                        {
                            int ch = 0;
                            if (j == 0) ch = (bit + 1);
                            else if (j == 1) ch = (bit + 1 + 32);
                            else ch = (bit + 1 + 64);

                            if (cbStep.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Step_num";
                            if (cbOpmode.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Operation_mode";
                            if (cbStopCon.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Stop_condition";
                            if (cbError.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Error_code";
                            if (cbComplete.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Complete";
                            if (cbCurOpmode.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Cur_operation_mode";
                            if (cbVolt.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Voltage";
                            if (cbCurr.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Current";
                            if (cbCapa.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Capacity";
                            if (cbPrevolt.Checked) wrireColumn += ",Ch" + ch.ToString() + "_PM_Voltage";
                            if (cbBdTemp.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Board_Temperature";
                            if (cbBatTemp.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Battery_Temperature";                            
                        }
                    }
                }

                fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                ec = new UTF8Encoding(false);
                sw = new StreamWriter(fs, ec);
                sw.WriteLine(wrireColumn);
                fs.Seek(0, SeekOrigin.End);

                int time_interval = cbTimeInterval.SelectedIndex;
                switch (time_interval)
                {
                    case 0: time_interval = 100; break;
                    case 1: time_interval = 50; break;
                    case 2: time_interval = 30; break;
                    case 3: time_interval = 10; break;
                    case 4: time_interval = 5; break;
                    case 5: time_interval = 1; break;
                }
                List<string>[] interval_data = new List<string>[GlobalClass.MAX_CHANNEL];
                int[] interval_end_check = new int[GlobalClass.MAX_CHANNEL];

                for (int j = 0; j < GlobalClass.MAX_CHANNEL; j++)
                {
                    interval_data[j] = new List<string>();
                    interval_data[j].Capacity = 30;
                    interval_data[j].Clear();
                    interval_end_check[j] = 0;
                }
                UInt32 time_count = 0;

                UInt16[] complete_cond = new UInt16[GlobalClass.MAX_CHANNEL];
                Array.Clear(complete_cond, 0, GlobalClass.MAX_CHANNEL);
                for (int j = 0; j < chartdata.datacount; j++)
                {
                    string writeData = string.Empty;
#if TEST
#else
                    string formattedTime = $"T{chartdata.winfo.writedata[j].insertedtime.hour:D2}:{chartdata.winfo.writedata[j].insertedtime.minute:D2}:" +
                                       $"{chartdata.winfo.writedata[j].insertedtime.second:D2}.{chartdata.winfo.writedata[j].insertedtime.millisecond:D3}";
                    
                    writeData = formattedTime;
                    if (cbVacuum.Checked)
                    {
                        for (int i = 0; i < GlobalClass.MAX_CHANNEL_BIT; i++)
                            writeData += "," + chartdata.winfo.writedata[j].smc_Vacuum[i].ToString();
                    }

                    if (cbAmbientTemp.Checked)
                    {
                        for (int i = 0; i < GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                            writeData += "," + (chartdata.winfo.writedata[j].system_temp[i]).ToString("F1");
                    }

#endif
                    string ch_data = string.Empty;
                    bool data_pass = false;
                    bool step_check = cbStepEnable.Checked;
                    byte from_step = 0, to_step = 0;
                    if (step_check)
                    {
                        from_step = byte.Parse(tbStepFrom.Text);
                        to_step = byte.Parse(tbStepTo.Text);
                    }
                    bool oper_check = false;
                    bool end_complete_check = false;
#if TEST
                    bool nextStep_check = false;
#endif

                    for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                    {
                        ch_data = string.Empty;
                        if ((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                        {
                            // 사용자 선택 채널 추가
                            if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) < 1) continue;

                            if (step_check)
                            {
                                byte step = chartdata.winfo.writedata[j].data[ch].step_num;
                                if ((step >= from_step && step <= to_step) && (step != 0)) data_pass = true;
                            }
                            else data_pass = true;

                            if (/*((cbCharge.Checked &&
                                ((chartdata.winfo.writedata[j].data[ch].operation_mode == 2) ||
                                (chartdata.winfo.writedata[j].data[ch].operation_mode == 3))) ||
                                (cbDischarge.Checked &&
                                ((chartdata.winfo.writedata[j].data[ch].operation_mode == 4) ||
                                (chartdata.winfo.writedata[j].data[ch].operation_mode == 5))) ||
                                (cbOCV.Checked &&
                                (chartdata.winfo.writedata[j].data[ch].operation_mode == 6)) ||
                                (cbRest.Checked &&
                                ((chartdata.winfo.writedata[j].data[ch].operation_mode == 1)))) &&*/
                                (data_pass))
                            {
                                if ((complete_cond[ch] == 0) && (chartdata.winfo.writedata[j].data[ch].stop_condition > (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_ING))
                                {
                                    complete_cond[ch] = 1;
                                    end_complete_check = true;
                                }
                                else if ((complete_cond[ch] > 0) && (chartdata.winfo.writedata[j].data[ch].stop_condition < (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_DONE))
                                    complete_cond[ch] = 0;
#if TEST
                                if(j > 0 && chartdata.winfo.writedata[j - 1].data[ch].step_num < chartdata.winfo.writedata[j].data[ch].step_num)
                                {
                                    nextStep_check = true;
                                }
#endif

                                oper_check = true;
#if TEST

                                if ((end_complete_check && (time_interval > 1)) || nextStep_check)
                                {
                                    writeData = $"T{chartdata.winfo.writedata[j - 1].insertedtime.hour:D2}:{chartdata.winfo.writedata[j - 1].insertedtime.minute:D2}:" +
                                        $"{chartdata.winfo.writedata[j - 1].insertedtime.second:D2}.{chartdata.winfo.writedata[j - 1].insertedtime.millisecond:D3}";

                                    if (cbVacuum.Checked)
                                    {
                                        for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_CHANNEL_BIT; i++)
                                            writeData += "," + chartdata.winfo.writedata[j - 1].smc_Vacuum[i].ToString();
                                    }

                                    if (cbAmbientTemp.Checked)
                                    {
                                        for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                                            writeData += "," + (chartdata.winfo.writedata[j - 1].system_temp[i]).ToString("F1");
                                    }

                                    if (cbStep.Checked) ch_data += "," + chartdata.winfo.writedata[j - 1].data[ch].step_num.ToString();
                                    if (cbOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j - 1].data[ch].operation_mode.ToString();
                                    if (cbStopCon.Checked) ch_data += "," + chartdata.winfo.writedata[j - 1].data[ch].stop_condition.ToString();
                                    if (cbError.Checked) ch_data += "," + chartdata.winfo.writedata[j - 1].data[ch].error_code.ToString();
                                    if (cbComplete.Checked) ch_data += "," + chartdata.winfo.writedata[j - 1].data[ch].complete.ToString();
                                    if (cbCurOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j - 1].data[ch].cur_operation_mode.ToString();
                                    if (cbVolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j - 1].data[ch].voltage / 10.0).ToString();
                                    if (cbCurr.Checked) ch_data += "," + (chartdata.winfo.writedata[j - 1].data[ch].current / 10.0).ToString();
                                    if (cbCapa.Checked) ch_data += "," + (chartdata.winfo.writedata[j - 1].data[ch].capacity / 10.0).ToString();
                                    if (cbPrevolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j - 1].data[ch].prevoltage / 10.0).ToString();
                                    if (cbBdTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j - 1].data[ch].board_temperature / 10.0).ToString();
                                    if (cbBatTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j - 1].data[ch].battery_temperature / 10.0).ToString();
                                }
                                else
#endif
                                {
#if TEST
                                    writeData = $"T{chartdata.winfo.writedata[j].insertedtime.hour:D2}:{chartdata.winfo.writedata[j].insertedtime.minute:D2}:" +
                                            $"{chartdata.winfo.writedata[j].insertedtime.second:D2}.{chartdata.winfo.writedata[j].insertedtime.millisecond:D3}";
                                    // millisecond 부분 . 표기하면 csv 파일 읽어들일때 자동 변환 됨..

                                    if (cbVacuum.Checked)
                                    {
                                        for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_CHANNEL_BIT; i++)
                                            writeData += "," + chartdata.winfo.writedata[j].smc_Vacuum[i].ToString();
                                    }

                                    if (cbAmbientTemp.Checked)
                                    {
                                        for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                                            // 24.01.10 system temp는 float 영역이라 그대로 올라옴 /10 안해도됨
                                            writeData += "," + (chartdata.winfo.writedata[j].system_temp[i]).ToString("F1");
                                    }
#endif
                                    if (cbStep.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].step_num.ToString();
                                    if (cbOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].operation_mode.ToString();
                                    if (cbStopCon.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].stop_condition.ToString();
                                    if (cbError.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].error_code.ToString();
                                    if (cbComplete.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].complete.ToString();
                                    if (cbCurOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].cur_operation_mode.ToString();
                                    if (cbVolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                    if (cbCurr.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                    if (cbCapa.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                    if (cbPrevolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();
                                    if (cbBdTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                                    if (cbBatTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                }

                                if ((j > 0) && (interval_end_check[ch] == 0) && ((chartdata.winfo.writedata[j - 1].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_DONE) ||
                                    (chartdata.winfo.writedata[j - 1].data[ch].error_code > 0)))
                                {
                                    interval_data[ch].Add(ch_data);
                                    interval_end_check[ch] = 1;
                                }
                                else if ((interval_end_check[ch] == 2) &&
                                    ((chartdata.winfo.writedata[j].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_IDLE) ||
                                    (chartdata.winfo.writedata[j].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_ING)) &&
                                    (chartdata.winfo.writedata[j].data[ch].error_code == 0))
                                {
                                    interval_end_check[ch] = 0;
                                    interval_data[ch].Add(ch_data);
                                }
                                else if (interval_end_check[ch] != 1)
                                {
                                    interval_data[ch].Add(ch_data);
                                }
                            }
                            else
                            {
                                if (cbStep.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].step_num.ToString();
                                if (cbOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].operation_mode.ToString();
                                if (cbStopCon.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].stop_condition.ToString();
                                if (cbError.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].error_code.ToString();
                                if (cbComplete.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].complete.ToString();
                                if (cbCurOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].cur_operation_mode.ToString();
                                if (cbVolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                if (cbCurr.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                if (cbCapa.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                if (cbPrevolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();
                                if (cbBdTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                                if (cbBatTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                interval_data[ch].Add(ch_data);

                                end_complete_check = false;
#if TEST
                                nextStep_check = false;
#endif
                            }
                        }
                    }
#if TEST
                    if (((time_count % time_interval) == 0) || ((chartdata.datacount - 1) == j) || end_complete_check || nextStep_check)
#else
                    if (((time_count % time_interval) == 0) || ((chartdata.datacount - 1) == j) || end_complete_check)
#endif
                    {
                        var writeDataBuilder = new StringBuilder();
                        writeDataBuilder.Append(writeData);
                        for (int ch = 0; ch < Monitor.userclass.GlobalClass.MAX_CHANNEL; ch++)
                        {
                            var chartBit = chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32);
                            var selBit = sel_chbit[ch / 32] & (0x00000001 << ch % 32);

                            if (chartBit > 0 && selBit > 0)
                            {
                                if (interval_data[ch].Count > 0)
                                {
                                    writeDataBuilder.Append(interval_data[ch][interval_data[ch].Count - 1]);
                                }
                            }

                            if (interval_end_check[ch] == 1)
                            {
                                interval_end_check[ch] = 2;
                            }

                            interval_data[ch].Clear();
                        }

                        if (oper_check) sw.WriteLine(writeDataBuilder);

                        writeDataBuilder.Clear();
                        writeDataBuilder = null;
                    }
                    time_count++;
                    if (j != (chartdata.datacount - 1)) fs.Seek(0, SeekOrigin.End);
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
                ret = false;
                Console.WriteLine("frmGanttChartOptionView CSV_Create() Exception ex : " + ex.ToString());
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
                if (msg) MessageBox.Show("File Open Fail!(Close open files)");
            }
            return ret;
        }

        private bool CSV_Save()
        {
            bool ret = false;
            string connectString = string.Format("Server={0};Database={1};Uid ={2};Pwd={3};", "127.0.0.1", "total_result", "root", "root");
            using (MySqlConnection connection = new MySqlConnection(connectString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT id, bay_info, floor_info, step_count, step_info, start_time, end_time, data FROM data WHERE id = @id";
                    //string query = "SELECT data FROM data WHERE id = @id";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@id", selectID);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                //var column1Value = reader["bay_info"];
                                //var column2Value = reader["floor_info"];
                                //var column3Value = reader["step_count"];
                                //var column4Value = reader["step_info"];
                                DateTime starttime = (DateTime)reader["start_time"];
                                //var column6Value = reader["end_time"];
                                
                                //byte[] byteArr = (byte[])reader["data"];
                                
                                //Console.WriteLine($"Column1: {column1Value}");
                                //Console.WriteLine($"Column2: {column2Value}");
                                //Console.WriteLine($"Column3: {column3Value}");
                                //Console.WriteLine($"Column4: {column4Value}");
                                //Console.WriteLine($"Column5: {starttime}");
                                //Console.WriteLine($"Column6: {column6Value}");

                                string folderPath = AnalysisSettingInfo.ChartPath + starttime.ToString("yyyyMMdd") + "\\";
                                DirectoryInfo di = new DirectoryInfo(folderPath);
                                if (!di.Exists) GlobalFunctionClass.FolderCreate(folderPath);
                                di = null;

                                string filepath = folderPath + starttime.ToString("HHmmss") + ".csv";

                                if (chartdata.DecompressLoad((byte[])reader["data"]))
                                {
                                    ret = CSV_Create(filepath);
                                    Console.WriteLine("Complete");
                                }
                                else Console.WriteLine("Data Load Fail");
                            }
                            else
                            {
                                Console.WriteLine("No row found with the specified ID.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            return ret;
        }

        private bool Data_Open()
        {
            bool ret = false;
            string connectString = string.Format("Server={0};Database={1};Uid ={2};Pwd={3};", "127.0.0.1", "total_result", "root", "root");
            using (MySqlConnection connection = new MySqlConnection(connectString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT id, bay_info, floor_info, step_count, step_info, start_time, end_time, data FROM data WHERE id = @id";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@id", selectID);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var column1Value = reader["bay_info"];
                                var column2Value = reader["floor_info"];
                                var column3Value = reader["step_count"];
                                var stepInfo = reader["step_info"];
                                DateTime starttime = (DateTime)reader["start_time"];
                                var column6Value = reader["end_time"];

                                byte[] byteArr = (byte[])reader["data"];

                                Console.WriteLine($"Column1: {column1Value}");
                                Console.WriteLine($"Column2: {column2Value}");
                                Console.WriteLine($"Column3: {column3Value}");
                                Console.WriteLine($"Column4: {stepInfo}");
                                Console.WriteLine($"Column5: {starttime}");
                                Console.WriteLine($"Column6: {column6Value}");

                                string folderPath = AnalysisSettingInfo.ChartPath + starttime.ToString("yyyyMMdd") + "\\";
                                DirectoryInfo di = new DirectoryInfo(folderPath);
                                if (!di.Exists) GlobalFunctionClass.FolderCreate(folderPath);
                                di = null;

                                string filepath = folderPath + starttime.ToString("HHmmss") + ".csv";
                                if (chartdata.DecompressLoad(byteArr))
                                {
                                    Vacuum = (cbVacuum.Checked ? true : false);
                                    Volt = (cbVolt.Checked ? true : false);
                                    Curr = (cbCurr.Checked ? true : false);
                                    Capa = (cbCapa.Checked ? true : false);
                                    Prevolt = (cbPrevolt.Checked ? true : false);
                                    BdTemp = (cbBdTemp.Checked ? true : false);
                                    BatTemp = (cbBatTemp.Checked ? true : false);
                                    AmbientTemp = (cbAmbientTemp.Checked ? true : false);

                                    mStepInfo = (string)stepInfo;

                                    mStepCheck = cbStepEnable.Checked;
                                    if (mStepCheck)
                                    {
                                        mFromStep = byte.Parse(tbStepFrom.Text);
                                        mToStep = byte.Parse(tbStepTo.Text);
                                    }

                                    mCharge = true;
                                    mDischarge = true;
                                    mOCV = true;
                                    mRest = true;

                                    uint[] sel_chbit = GetBitChannelValue();
                                    Array.Copy(sel_chbit, selChBit, sel_chbit.Length);
                                    Channel.Clear();
                                    for (int j = 0; j < GlobalClass.MAX_CHANNEL_BIT; j++)
                                    {
                                        uint value = chartdata.winfo.writehead.channel_bit[j]; // binary data
                                        uint sel_val = sel_chbit[j];// 사용자 선택 channel

                                        for (int bit = 0; bit < 32; bit++)
                                        {
                                            if (((value & (1u << bit)) != 0) && ((sel_val & (1u << bit)) != 0)) // ch bit true 시 if문 진입
                                            {
                                                int ch = bit + 1 + (j * 32);
                                                Channel.Add((ch));
                                            }
                                        }
                                    }
                                    timeinterval = cbTimeInterval.SelectedIndex;
                                    csvpath = filepath;
                                    ret = true;
                                }
                                else Console.WriteLine("Data Load Fail");
                            }
                            else
                            {
                                Console.WriteLine("No row found with the specified ID.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            return ret;
        }
#endregion

#region event function
        private void GanttChart_MouseClick(object sender, MouseEventArgs e)
        {
            if (gc.MouseOverRowText != null && gc.MouseOverRowText != "" && gc.MouseOverRowValue != null)
            {
                object obj = gc.MouseOverRowValue;
                string typ = obj.GetType().ToString();
                if (typ.ToLower().Contains("barinformation"))
                {
                    BarInformation val = (BarInformation)gc.MouseOverRowValue;
                    int index = val.TimeLineIndex;

                    TimeLineData dt = dataList[index];
                    
                    lbChamber.Text = "Chamber#" + dt.bay + "-" + dt.floor;
                    lbStartTime.Text = dt.start_time.ToString("yyyy-MM-dd HH:mm:ss");
                    lbEndTime.Text = dt.end_time.ToString("yyyy-MM-dd HH:mm:ss");
                    lbStepCount.Text = dt.step_count.ToString();

                    cbStepInfo.Items.Clear();
                    string[] stepInfoSplit = dt.step_info.Split(',');
                    if (stepInfoSplit.Length > 0)
                    {
                        for (int i = 0; i < stepInfoSplit.Length; i++)
                        {
                            if (int.TryParse(stepInfoSplit[i], out int opmode))
                            {
                                cbStepInfo.Items.Add((i + 1) + "." + GlobalClass.OpModeList[opmode]);
                            }
                        }
                        if (dt.step_info != string.Empty) cbStepInfo.SelectedIndex = 0;
                    }
                    else
                    {
                        cbStepInfo.SelectedIndex = -1;
                    }
                    selectID = dt.id;
                }
            }
            else
            {
                lbChamber.Text = "Chamber";
                lbStartTime.Text = "-";
                lbEndTime.Text = "-";
                lbStepCount.Text = "-";
                cbStepInfo.Items.Clear();
                cbStepInfo.SelectedIndex = -1;
                selectID = -1;
            }
        }

        private void btnDataOption_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnFolderOpen):
                    {
                        string folderPath = AnalysisSettingInfo.ChartPath;
                        if (selectID > -1)
                        {
                            DateTime.TryParse(lbStartTime.Text, out DateTime dt);
                            folderPath += dt.ToString("yyyyMMdd") + "\\";
                        }
                        
                        if (Directory.Exists(folderPath))
                        {
                            Process.Start("explorer.exe", folderPath);
                        }
                    }
                    break;
                case nameof(btnSave):
                    {
                        if (selectID > -1)
                        {
                            try
                            {
                                if (CSV_Save())
                                {
                                    MessageBox.Show("Saved successfully");
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Saved fail(Error:" + ex.Message + ")");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Select data");
                        }
                    }
                    break;
                case nameof(btnOpen):
                    {
                        if (selectID > -1)
                        {
                            try
                            {
                                if (Data_Open())
                                {
                                    FileDate = lbStartTime.Text;
                                    this.DialogResult = DialogResult.OK;
                                    Close();
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Open fail(Error:" + ex.Message + ")");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Select data");
                        }
                    }
                    break;
                case nameof(btnClose):
                    {
                        Close();
                    }
                    break;
            }
        }

        private void tvChlist_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (m_bEntrance)
            {
                m_bEntrance = false;
                ChildTreeNodeCheck(e.Node, e.Node.Checked);
                ParentTreeNodeCheck(e.Node, e.Node.Checked);
                m_bEntrance = true;
            }
        }
#endregion
    }
}
