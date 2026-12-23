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
using Monitor.userclass;
using MonitorAnalysis.userclass;

namespace MonitorAnalysis.form
{
    public partial class frmChartOptionView : Form
    {
        MainForm frm;
        //private ChartDataClass chartdata = new ChartDataClass();// = new ChartDataClass();
        private Monitor.userclass.ChartDataClass chartdata = new Monitor.userclass.ChartDataClass();
        //커밋테스트
        HashSet<string> InsertedTimeHashSet = new HashSet<string>(); // j - 1 데이터 입력 시 중복 방지용 해쉬셋

        public Monitor.userclass.ChartDataClass GetInstance()
        {
            return chartdata;
        }

        private string FileName { get; set; }

        //private string[] filepath;
        // 이부분 지우기
        private string filepath = string.Empty;
        //private string[] fullpath;
        private string fullpath = string.Empty;
        private int Filecnt = 0;
        public int filecnt()
        {
            return Filecnt;
        }

        private bool Vacuum = false;
        public bool vacuum(){
            return Vacuum;
        }

        private bool Volt = false;
        public bool volt()
        {
            return Volt;
        }
        private bool Curr = false;
        public bool curr()
        {
            return Curr;
        }
        private bool Capa = false;
        public bool capa()
        {
            return Capa;
        }
        private bool Prevolt = false;
        public bool prevolt()
        {
            return Prevolt;
        }
        private bool BdTemp = false;
        public bool bdTemp()
        {
            return BdTemp;
        }
        private bool BatTemp = false;
        public bool batTemp()
        {
            return BatTemp;
        }
        private bool AmbientTemp = false;
        public bool ambientTemp()
        {
            return AmbientTemp;
        }
        private bool Cell_ID = false;
        public bool cell_ID()
        {
            return Cell_ID;
        }

        private int timeinterval = 0;
        public int GetTimeInterval(){
            return timeinterval;
        }

        private string csvpath = string.Empty;
        public string GetCsvPath(){
            return csvpath;
        }

        private List<int> Channel = new List<int>();
        public List<int> GetChList()
        {
            return Channel;
        }

        private uint[] selChBit = new uint[3];
        public uint[] GetSelChBit()
        {
            return selChBit;
        }

        private string FileDate = string.Empty;
        public string GetFileDate()
        {
            return FileDate;
        }

        private byte mFromStep = 0;
        public byte fromstep()
        {
            return mFromStep;
        }
        private byte mToStep = 0;
        public byte tostep()
        {
            return mToStep;
        }
        private bool mStepCheck = false;
        public bool stepcheck()
        {
            return mStepCheck;
        }
        private bool mCharge = false;
        public bool chargeUse()
        {
            return mCharge;
        }
        private bool mDischarge = false;
        public bool dischargeUse()
        {
            return mDischarge;
        }
        private bool mOCV = false;
        public bool ocvUse()
        {
            return mOCV;
        }
        private bool mRest = false;
        public bool restUse()
        {
            return mRest;
        }

        bool localuse = false;
        int boxsel = 0;
        public frmChartOptionView(MainForm frm, bool _localuse, int boxsel)
        {
            InitializeComponent();
            this.frm = frm;
            this.boxsel = boxsel;
            this.localuse = _localuse;
            chartdata.change += new Monitor.userclass.checkChange(OpmodeChange);
        }

        private void frmChartOptionView_Load(object sender, EventArgs e)
        {
            cbTimeInterval.SelectedIndex = 0;
            Data_Option_Enable(false);
            if (localuse)
            {
                url = AnalysisSettingInfo.ChartPath;
                DateLoad(localuse);
            }
            else
            {
                url = @"ftp://" + "192.168.1.99" + @"/run/media/mmcblk0p2/app/result/";
                DateLoad(localuse);
            }
        }

        private void Data_Option_Enable(bool enable)
        {
            tableLayoutPanel9.Enabled = enable;
            tableLayoutPanel11.Enabled = enable;
            tableLayoutPanel4.Enabled = enable;
            tableLayoutPanel7.Enabled = enable;
            tableLayoutPanel8.Enabled = enable;
            tableLayoutPanel10.Enabled = enable;
        }

        private void DateLoad(bool localuse)
        {
            if (localuse)
            {
                try
                {
                    string[] folders = Directory.GetDirectories(url);
                    if (folders.Length > 0)
                    {
                        foreach (string folder in folders.Reverse())
                        {
                            cbDateList.Items.Add(new DirectoryInfo(folder).Name);
                        }
                        cbDateList.SelectedIndex = 0;
                    }
                    else
                    {
                        MessageBox.Show("Local folder list does not exist");
                        cbDateList.Items.Clear();
                        cbDateList.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }
            else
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
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            int cnt = tvChlist.Nodes.Count;
            if (cnt < 1)
            {
                MessageBox.Show("Please data select");
                return;
            }

            Vacuum = (cbVacuum.Checked ? true : false);
            Volt = (cbVolt.Checked ? true : false);
            Curr = (cbCurr.Checked ? true : false);
            Capa = (cbCapa.Checked ? true : false);
            Prevolt = (cbPrevolt.Checked ? true : false);
            BdTemp = (cbBdTemp.Checked ? true : false);
            BatTemp = (cbBatTemp.Checked ? true : false);
            AmbientTemp = (cbAmbientTemp.Checked ? true : false);

            mStepCheck = cbStepEnable.Checked;
            if (mStepCheck)
            {
                mFromStep = byte.Parse(tbStepFrom.Text);
                mToStep = byte.Parse(tbStepTo.Text);
            }

            mCharge = cbCharge.Checked;
            mDischarge = cbDischarge.Checked;
            mOCV = cbOCV.Checked;
            mRest = cbRest.Checked;

            uint[] sel_chbit = GetBitChannelValue();
            Array.Copy(sel_chbit, selChBit, sel_chbit.Length);
            Channel.Clear();
            for (int j = 0; j < Monitor.userclass.GlobalClass.MAX_CHANNEL_BIT; j++)
            {
                uint value = chartdata.winfo.writehead.channel_bit[j]; // binary data
                uint sel_val = sel_chbit[j];// 사용자 선택 channel

                for (int bit = 0; bit < 32; bit++)
                {
                    //if ((value & (1u << bit)) != 0) // ch bit true 시 if문 진입
                    if (((value & (1u << bit)) != 0) && ((sel_val & (1u << bit)) != 0)) // ch bit true 시 if문 진입
                    {
                        int ch = bit + 1 + (j*32);
                        Channel.Add((ch));
                    }
                }
            }
            // timeinterval index
            //0:10sec
            //1:5sec
            //2:3sec
            //3:1sec
            //4:500ms(Only Csv Save)
            //5:100ms(Only Csv Save)
            //if (cbTimeInterval.SelectedIndex > 3) timeinterval = 3;
            //else  timeinterval = cbTimeInterval.SelectedIndex;
            timeinterval = cbTimeInterval.SelectedIndex;
            csvpath = filepath + "\\" + chartdata.filename + ".csv";
            this.DialogResult = DialogResult.OK;
            Close();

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

                        if (nodeValue >= 0 && nodeValue < Monitor.userclass.GlobalClass.MAX_CHANNEL)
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

        private int GetNodeValue(string nodeText)
        {
            int ret = 0;
            string numStr = nodeText.Length > 3 ? nodeText.Substring(0, 2) : nodeText.Substring(0, 1); // 두자리수(10ch), 한자리수(1ch)
            ret = int.Parse(numStr);
            return ret;
        }

        private bool CSV_Create()
        {
            bool ret = false;
            bool msg = false;
            string path = string.Empty;
            InsertedTimeHashSet.Clear();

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


            //for (int i = 0; i < Filecnt; i++)
            {
                path = filepath + "\\" + chartdata.filename + ".csv";
                csvpath = path;
                // 시작시간 만들기
                /*
                string date = Path.GetFileName(Path.GetDirectoryName(fullpath[i]));
                string time = chartdata[i].filename;
                DateTime starttime = FormatDateTime(date, time);
                */

                Vacuum = (cbVacuum.Checked ? true : false);
                Volt = (cbVolt.Checked ? true : false);
                Curr = (cbCurr.Checked ? true : false);
                Capa = (cbCapa.Checked ? true : false);
                Prevolt = (cbPrevolt.Checked ? true : false);
                BdTemp = (cbBdTemp.Checked ? true : false);
                BatTemp = (cbBatTemp.Checked ? true : false);
                AmbientTemp = (cbAmbientTemp.Checked ? true : false);
                Cell_ID = (cbCellID.Checked ? true : false);

                FileStream fs = null;
                StreamWriter sw = null;
                Encoding ec = null;
                try
                {
                    if (File.Exists(path)) File.Delete(path);

                    string writeColumn = string.Empty;
                    Channel.Clear();
                    writeColumn = "InsertedDate";
                    if (cbVacuum.Checked) writeColumn += ",Vacuum1,Vacuum2,Vacuum3";
                    if (cbAmbientTemp.Checked)
                    {
                        for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                        {
                            writeColumn += ",Ambient_Temperature" + (i + 1).ToString();
                        }
                    }

                    // 사용 채널 판단 필요
                    for (int j = 0; j < Monitor.userclass.GlobalClass.MAX_CHANNEL_BIT; j++)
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

                                if (cbStep.Checked) writeColumn += ",Ch" + ch.ToString() + "_Step_num"; //
                                if (cbOpmode.Checked) writeColumn += ",Ch" + ch.ToString() + "_Operation_mode";
                                if (cbStopCon.Checked) writeColumn += ",Ch" + ch.ToString() + "_Stop_condition";
                                //if (cbFault.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Fault_state"; //
                                //if (cbSafety.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Safety_code"; //
                                if (cbError.Checked) writeColumn += ",Ch" + ch.ToString() + "_Error_code";
                                if (cbComplete.Checked) writeColumn += ",Ch" + ch.ToString() + "_Complete";
                                if (cbCurOpmode.Checked) writeColumn += ",Ch" + ch.ToString() + "_Cur_operation_mode";
                                if (cbVolt.Checked) writeColumn += ",Ch" + ch.ToString() + "_Voltage";
                                if (cbCurr.Checked) writeColumn += ",Ch" + ch.ToString() + "_Current";
                                if (cbCapa.Checked) writeColumn += ",Ch" + ch.ToString() + "_Capacity";
                                if (cbPrevolt.Checked) writeColumn += ",Ch" + ch.ToString() + "_PM_Voltage";
                                if (cbBdTemp.Checked) writeColumn += ",Ch" + ch.ToString() + "_Board_Temperature";
                                if (cbBatTemp.Checked) writeColumn += ",Ch" + ch.ToString() + "_Battery_Temperature";
                                if (cbCellID.Checked) writeColumn += ",Ch" + ch.ToString() + "_" + (chartdata.winfo.trayiddata.cellId[ch - 1]);
                                Channel.Add((ch));
                            }
                        }
                    }

                    fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                    ec = new UTF8Encoding(false);
                    sw = new StreamWriter(fs, ec);
                    sw.WriteLine(writeColumn);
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
                            //case 0: time_interval = 30; break;
                            //case 1: time_interval = 10; break;
                            //case 2: time_interval = 5; break;
                            //case 3: time_interval = 1; break;
                    }
                    List<string>[] interval_data = new List<string>[Monitor.userclass.GlobalClass.MAX_CHANNEL];
                    int[] interval_end_check = new int[Monitor.userclass.GlobalClass.MAX_CHANNEL];

                    for (int j = 0; j < Monitor.userclass.GlobalClass.MAX_CHANNEL; j++)
                    {
                        interval_data[j] = new List<string>();
                        interval_data[j].Capacity = 30;
                        interval_data[j].Clear();
                        interval_end_check[j] = 0;
                    }
                    UInt32 time_count = 0;

                    UInt16[] complete_cond = new UInt16[Monitor.userclass.GlobalClass.MAX_CHANNEL];
                    Array.Clear(complete_cond, 0, Monitor.userclass.GlobalClass.MAX_CHANNEL);

                    for (int j = 0; j < chartdata.datacount; j++)
                    {
                        string writeData = string.Empty; // 'j' (현재) 데이터의 타임스탬프 및 공통 데이터
#if TEST
                        // 스텝 변경/완료를 모든 채널 루프 밖에서 감지하기 위한 '전역' 플래그
                        bool global_nextStep_check = false;
                        bool global_firstStep_check = false;
                        bool global_end_complete_check = false;
#else
                bool end_complete_check = false; // Non-TEST용 완료 플래그
#endif

                        // 'j' (현재) 데이터의 공통 부분(타임스탬프, Vacuum, Temp)을 'writeData'에 미리 저장
                        string formattedTime = $"T{chartdata.winfo.writedata[j].insertedtime.hour:D2}:{chartdata.winfo.writedata[j].insertedtime.minute:D2}:" +
                        $"{chartdata.winfo.writedata[j].insertedtime.second:D2}.{chartdata.winfo.writedata[j].insertedtime.millisecond:D3}";
                        // millisecond 부분 . 표기하면 csv 파일 읽어들일때 자동 변환 됨..

                        InsertedTimeHashSet.Add(formattedTime); // CSV 시간 중복 제거용


                        writeData = formattedTime;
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

                        // Non-TEST용 end_complete_check 플래그 초기화
#if !TEST
                end_complete_check = false;
#endif

#if TEST
                        bool nextStep_check = false; // 채널 루프 내에서 사용할 로컬 플래그
                        bool firstStep_check = false; // 채널 루프 내에서 사용할 로컬 플래그
#endif
                        bool end_complete_check = false; // 채널 루프 내에서 사용할 로컬 플래그


                        for (int ch = 0; ch < Monitor.userclass.GlobalClass.MAX_CHANNEL; ch++)
                        {
                            ch_data = string.Empty;
                            if ((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0) // ch bit true 시 if문 진입
                            {
                                if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) < 1) continue;

                                // select step 분류 // cbStepEnable tbStepFrom tbStepTo
                                if (step_check)
                                {
                                    byte step = chartdata.winfo.writedata[j].data[ch].step_num;
                                    if ((step >= from_step && step <= to_step) && (step != 0)) data_pass = true;
                                }
                                else data_pass = true;

                                if (((cbCharge.Checked &&
                                        ((chartdata.winfo.writedata[j].data[ch].operation_mode == 2) ||
                                        (chartdata.winfo.writedata[j].data[ch].operation_mode == 3))) ||
                                        (cbDischarge.Checked &&
                                        ((chartdata.winfo.writedata[j].data[ch].operation_mode == 4) ||
                                        (chartdata.winfo.writedata[j].data[ch].operation_mode == 5))) ||
                                        (cbOCV.Checked &&
                                        (chartdata.winfo.writedata[j].data[ch].operation_mode == 6)) ||
                                        (cbRest.Checked &&
                                        ((chartdata.winfo.writedata[j].data[ch].operation_mode == 1)))) &&
                                        (data_pass))
                                {
                                    if ((complete_cond[ch] == 0) && (chartdata.winfo.writedata[j].data[ch].complete > (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_ING))
                                    {
                                        complete_cond[ch] = 1;
                                        end_complete_check = true; // 로컬 플래그
#if TEST
                                        global_end_complete_check = true; // 전역 플래그
#endif
                                    }
                                    else if ((complete_cond[ch] > 0) && (chartdata.winfo.writedata[j].data[ch].complete < (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_DONE))
                                        complete_cond[ch] = 0;

#if !TEST
                            // Non-TEST일 경우, end_complete_check를 밖에서도 사용해야 함
                            if(end_complete_check) global_end_complete_check = true;
#endif

#if TEST
                                    if (j > 0 && chartdata.winfo.writedata[j - 1].data[ch].step_num < chartdata.winfo.writedata[j].data[ch].step_num)
                                    {
                                        nextStep_check = true; // 로컬 플래그
                                        global_nextStep_check = true; // 전역 플래그
                                    }
                                    else if (j == 0)
                                    {
                                        firstStep_check = true; // 로컬 플래그
                                        global_firstStep_check = true; // 전역 플래그
                                    }
#endif
                                    // --- [끝] 스텝 변경 및 완료 감지 ---

                                    oper_check = true;

                                    // 'j-1' 데이터를 처리하던 if-else 블록을 제거
                                    // 항상 'j' (현재) 데이터를 차트 로직과 동일하게 처리

                                    if (cbStep.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].step_num.ToString();
                                    if (cbOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].operation_mode.ToString();
                                    if (cbStopCon.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].stop_condition.ToString();
                                    if (cbError.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].error_code.ToString();
                                    if (cbComplete.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].complete.ToString();
                                    if (cbCurOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].cur_operation_mode.ToString();

                                    byte operation_mode = chartdata.winfo.writedata[j].data[ch].operation_mode;

                                    // 차트와 동일한 0.0 처리 로직
#if TEST
                                    bool zero_data_flag = (firstStep_check || nextStep_check) && (operation_mode != 1) && (operation_mode != 6);
#else
                            // TEST가 아닐 땐 0.0 처리 안 함
                            bool zero_data_flag = false; 
#endif
                                    // 25.11.11 유영섭 팀장님 요청 - volt는 제외하고 curr capa만 0으로 표시
                                    if (cbVolt.Checked)
                                        ch_data += "," + (chartdata.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                    if (cbCurr.Checked)
                                        ch_data += "," + (zero_data_flag ? "0.0" : (chartdata.winfo.writedata[j].data[ch].current / 10.0).ToString());
                                    if (cbCapa.Checked)
                                        ch_data += "," + (zero_data_flag ? "0.0" : (chartdata.winfo.writedata[j].data[ch].capacity / 10.0).ToString());

                                    if (cbPrevolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();
                                    if (cbBdTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                                    if (cbBatTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();
                                    if (cbCellID.Checked) ch_data += ",";


                                    if ((j > 0) && (interval_end_check[ch] == 0) && ((chartdata.winfo.writedata[j - 1].data[ch].complete == (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_DONE) ||
                                        (chartdata.winfo.writedata[j - 1].data[ch].error_code > 0)))
                                    {
                                        interval_data[ch].Add(ch_data);
                                        interval_end_check[ch] = 1;
                                    }
                                    else if ((interval_end_check[ch] == 2) &&
                                        ((chartdata.winfo.writedata[j].data[ch].complete == (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_IDLE) ||
                                        (chartdata.winfo.writedata[j].data[ch].complete == (byte)Monitor.userclass.ChannelComplete.CHANNEL_COMPLETE_ING)) &&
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
                                    if (cbCellID.Checked) ch_data += ",";
                                    interval_data[ch].Add(ch_data);
                                }
                            }
                        } // --- [끝] 채널 루프 (for ch) ---

                        // 'j-1' (이전) 데이터 쓰기 블록
                        // 스텝이 방금 변경되었거나 (global_nextStep_check)
                        // 또는 완료되었을 때 (global_end_complete_check) 'j-1' (이전) 데이터를 쓴다.
#if TEST
                        if (global_nextStep_check || (global_end_complete_check && time_interval > 1))
#else
                // Non-TEST는 nextStep_check가 없으므로 end_complete만 확인
                if (global_end_complete_check && time_interval > 1)
#endif
                        {
                            var itime = chartdata.winfo.writedata[j - 1].insertedtime;


                            // 'j-1' 데이터 라인을 조립
                            var writeDataBuilder_prev = new StringBuilder();

                            // 1. 'j-1'의 타임스탬프 및 공통 데이터
                            string formattedTime_prev = $"T{chartdata.winfo.writedata[j - 1].insertedtime.hour:D2}:{chartdata.winfo.writedata[j - 1].insertedtime.minute:D2}:" +
                                $"{chartdata.winfo.writedata[j - 1].insertedtime.second:D2}.{chartdata.winfo.writedata[j - 1].insertedtime.millisecond:D3}";
                            if (!InsertedTimeHashSet.Contains(formattedTime_prev)) // 중복 시간 입력 방지용
                            {
                                InsertedTimeHashSet.Add(formattedTime_prev);

                                writeDataBuilder_prev.Append(formattedTime_prev);

                                if (cbVacuum.Checked)
                                {
                                    for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_CHANNEL_BIT; i++)
                                        writeDataBuilder_prev.Append("," + chartdata.winfo.writedata[j - 1].smc_Vacuum[i].ToString());
                                }
                                if (cbAmbientTemp.Checked)
                                {
                                    for (int i = 0; i < Monitor.userclass.GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                                        writeDataBuilder_prev.Append("," + (chartdata.winfo.writedata[j - 1].system_temp[i]).ToString("F1"));
                                }

                                // 2. 'j-1'의 채널별 데이터 (모든 채널을 다시 반복)
                                for (int ch = 0; ch < Monitor.userclass.GlobalClass.MAX_CHANNEL; ch++)
                                {
                                    var chartBit = chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32);
                                    var selBit = sel_chbit[ch / 32] & (0x00000001 << ch % 32);

                                    if (chartBit > 0 && selBit > 0)
                                    {
                                        // 'j-1' 데이터는 '0.0' 처리가 아닌 실제 값을 사용
                                        if (cbStep.Checked) writeDataBuilder_prev.Append("," + chartdata.winfo.writedata[j - 1].data[ch].step_num.ToString());
                                        if (cbOpmode.Checked) writeDataBuilder_prev.Append("," + chartdata.winfo.writedata[j - 1].data[ch].operation_mode.ToString());
                                        if (cbStopCon.Checked) writeDataBuilder_prev.Append("," + chartdata.winfo.writedata[j - 1].data[ch].stop_condition.ToString());
                                        if (cbError.Checked) writeDataBuilder_prev.Append("," + chartdata.winfo.writedata[j - 1].data[ch].error_code.ToString());
                                        if (cbComplete.Checked) writeDataBuilder_prev.Append("," + chartdata.winfo.writedata[j - 1].data[ch].complete.ToString());
                                        if (cbCurOpmode.Checked) writeDataBuilder_prev.Append("," + chartdata.winfo.writedata[j - 1].data[ch].cur_operation_mode.ToString());
                                        if (cbVolt.Checked) writeDataBuilder_prev.Append("," + (chartdata.winfo.writedata[j - 1].data[ch].voltage / 10.0).ToString());
                                        if (cbCurr.Checked) writeDataBuilder_prev.Append("," + (chartdata.winfo.writedata[j - 1].data[ch].current / 10.0).ToString());
                                        if (cbCapa.Checked) writeDataBuilder_prev.Append("," + (chartdata.winfo.writedata[j - 1].data[ch].capacity / 10.0).ToString());
                                        if (cbPrevolt.Checked) writeDataBuilder_prev.Append("," + (chartdata.winfo.writedata[j - 1].data[ch].prevoltage / 10.0).ToString());
                                        if (cbBdTemp.Checked) writeDataBuilder_prev.Append("," + (chartdata.winfo.writedata[j - 1].data[ch].board_temperature / 10.0).ToString());
                                        if (cbBatTemp.Checked) writeDataBuilder_prev.Append("," + (chartdata.winfo.writedata[j - 1].data[ch].battery_temperature / 10.0).ToString());
                                        if (cbCellID.Checked) writeDataBuilder_prev.Append(",");
                                    }
                                }

                                // 3. [CSV 쓰기 - 1/2] 'j-1' (이전 스텝 마지막) 라인을 쓴다.
                                sw.WriteLine(writeDataBuilder_prev.ToString());
                                writeDataBuilder_prev.Clear();
                                writeDataBuilder_prev = null;
                            }
                            else
                            {
                                Trace.WriteLine(formattedTime_prev);
                            }
                        }
                        // --- [끝] 'j-1' (이전) 데이터 쓰기 블록 ---


                        // --- [시작] 기존 'j' (현재) 데이터 쓰기 블록 (수정) ---
                        // 'j' (현재) 데이터를 쓰는 조건
#if TEST
                        if (((time_count % time_interval) == 0) || ((chartdata.datacount - 1) == j) || global_end_complete_check || global_nextStep_check || global_firstStep_check)
#else
                if (((time_count % time_interval) == 0) || ((chartdata.datacount - 1) == j) || global_end_complete_check)
#endif
                        {
                            var writeDataBuilder = new StringBuilder();
                            // 'j' 데이터의 공통 부분 (타임스탬프 등) 추가
                            writeDataBuilder.Append(writeData);

                            for (int ch = 0; ch < Monitor.userclass.GlobalClass.MAX_CHANNEL; ch++)
                            {
                                var chartBit = chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32);
                                var selBit = sel_chbit[ch / 32] & (0x00000001 << ch % 32);

                                if (chartBit > 0 && selBit > 0)
                                {
                                    if (interval_data[ch].Count > 0)
                                    {
                                        // interval_data에는 'j' 데이터 (0.0 처리된)가 들어있음
                                        writeDataBuilder.Append(interval_data[ch][interval_data[ch].Count - 1]);
                                    }
                                }

                                if (interval_end_check[ch] == 1)
                                {
                                    interval_end_check[ch] = 2;
                                }

                                interval_data[ch].Clear();
                            }

                            if (oper_check)
                            {
                                // [CSV 쓰기 - 2/2] 'j' (새 스텝 첫) 라인을 쓴다.
                                sw.WriteLine(writeDataBuilder.ToString());
                            }
                            writeDataBuilder.Clear();
                            writeDataBuilder = null;
                        }
                        // --- [끝] 기존 'j' (현재) 데이터 쓰기 블록 ---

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
                    //MessageBox.Show("File Open Fail!(Close open files)");
                }
                catch (Exception ex)
                {
                    ret = false;
                    Console.WriteLine("frmChartOptionView CSV_Create() Exception ex : " + ex.ToString());
                }
                finally
                {
                    ///*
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
                    //*/
                }
            }

            if (!ret)
            {
                if (msg) MessageBox.Show("File Open Fail!(Close open files)");
            }
            return ret;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int cnt = tvChlist.Nodes.Count;
            if (cnt < 1)
            {
                MessageBox.Show("Please data select");
                return;
            }
            Trace.WriteLine("start : " + DateTime.Now.ToString("HH:mm:ss.fff"));
            if (CSV_Create())
            {
                Trace.WriteLine("end : " + DateTime.Now.ToString("HH:mm:ss.fff"));
                MessageBox.Show("CSV File Save Successful");
            }
            else MessageBox.Show("CSV File Save Fail");
        }

        private string sel_url = string.Empty;
        private string url = string.Empty;
        private void btnLoad_Click(object sender, EventArgs e)
        {
            if ((cbFileList.SelectedIndex < 0) || (cbDateList.SelectedIndex < 0))
            {
                MessageBox.Show("Date or File List Select");
                return;
            }

            if (localuse)
            {
                try
                {
                    // local copy
                    string name = cbFileList.SelectedItem.ToString().Split(' ')[0];
                    string folderpath = AnalysisSettingInfo.ChartPath + cbDateList.SelectedItem.ToString() + "\\";
                    string Dpath = folderpath + name;
                    // FileName List return (path 포함)
                    FileName =Dpath;
                    Filecnt = 1;
                    FileDate = cbDateList.SelectedItem.ToString().Split(' ')[0] + '_' + name;

                    // 24.10.22 파일 압축 해제 함수 추가
                    //chartdata.FileDecompress(FileName);


                    Chartlist_change();
                }
                catch { }
            }
            else
            {
                Thread ProgressThread = new Thread(ShowProgressForm);
                ProgressThread.Start();
            }

            Data_Option_Enable(true);
        }

        private void Chartlist_change()
        {
            // 24.10.22 파일 압축 해제 함수 추가
            //chartdata.Load(FileName);
            chartdata.DecompressLoad(FileName);
            chartdata.List(tvChlist);
            filepath = Path.GetDirectoryName(FileName);
            fullpath = FileName;

            tvChlist.Nodes[0].Checked = true;
            tvChlist.Nodes[0].Expand();
        }


        private Monitor.form.frmProgressbar progressForm;
        private void ShowProgressForm()
        {
            progressForm = new Monitor.form.frmProgressbar(false);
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
                    Filecnt = 0;
                    // local copy
                    string name = cbFileList.SelectedItem.ToString().Split(' ')[0];
                    string path = sel_url + name;
                    string folderpath = AnalysisSettingInfo.ChartPath + cbDateList.SelectedItem.ToString() + "\\";

                    DirectoryInfo di = new DirectoryInfo(folderpath);
                    if (!di.Exists) Monitor.userclass.GlobalFunctionClass.FolderCreate(folderpath);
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
                    if(download_file)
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
                                            byte[] buffer = new byte[4096];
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
                                            //ftpStream.CopyTo(fileStream);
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
                    // FileName List return (path 포함)
                    FileName = Dpath;
                    Filecnt = 1;
                    Chartlist_change();
                }
            });
            progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
        }

        private void OpmodeChange(bool charge, bool discharge, bool ocv, bool rest)
        {
            //cbCharge, cbDischarge, cbOCV, cbRest
            cbCharge.Checked = charge;
            cbCharge.Enabled = charge;

            cbDischarge.Checked = discharge;
            cbDischarge.Enabled = discharge;

            cbOCV.Checked = ocv;
            cbOCV.Enabled = ocv;

            cbRest.Checked = rest;
            cbRest.Enabled = rest;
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

        private void cbDateList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDateList.SelectedItem == null) return;

            cbFileList.Items.Clear();
            if (localuse)
            {
                sel_url = url + "\\" + cbDateList.SelectedItem.ToString() + "\\";
                try
                {
                    string[] files = Directory.GetFiles(sel_url);

                    foreach (string file in files.Reverse())
                    {
                        string fileName = Path.GetFileName(file);
                        if (fileName.Contains(".dat"))
                        {
                            long size = GetFileSize(file);
                            cbFileList.Items.Add(fileName + " " + (size / 1000000.0).ToString("F2") + "MB");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }
            else
            {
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
                                            long size = 0;
                                            if(long.TryParse(fileDetailes[4],out size))
                                            {
                                                cbFileList.Items.Add(item+" "+(size/1000000.0).ToString("F2")+"MB");
                                            }
                                            else cbFileList.Items.Add(item);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
                
            if (cbFileList.Items.Count > 0) cbFileList.SelectedIndex = 0;
        }

        private bool m_bEntrance = true;
        private void tvFilelist_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (m_bEntrance)
            {
                m_bEntrance = false;
                ChildTreeNodeCheck(e.Node, e.Node.Checked);
                ParentTreeNodeCheck(e.Node, e.Node.Checked);
                m_bEntrance = true;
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

        private void cbStepEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (cbStepEnable.Checked)
            {
                tbStepFrom.Enabled = true;
                tbStepTo.Enabled = true;
            }
            else
            {
                tbStepFrom.Text = "0";
                tbStepFrom.Enabled = false;
                tbStepTo.Text = "0";
                tbStepTo.Enabled = false;
            }
        }

        private void frmChartOptionView_FormClosed(object sender, FormClosedEventArgs e)
        {
            /*
            if (chartdata != null)
            {
                chartdata.Dispose();
                chartdata = null;
            }
            */
        }

        private void btnFolderOpen_Click(object sender, EventArgs e)
        {
            string folderPath = AnalysisSettingInfo.ChartPath;
            if (cbDateList.SelectedIndex >= 0)
            {
                folderPath += cbDateList.SelectedItem.ToString() + "\\";
            }
            if (Directory.Exists(folderPath))
            {
                Process.Start("explorer.exe", folderPath);
            }
        }
    }
}
