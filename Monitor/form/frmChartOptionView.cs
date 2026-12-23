using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using static Monitor.userclass.EnumClass;

namespace Monitor.form
{
    public partial class frmChartOptionView : Form
    {
        frmMain frm;
        //private ChartDataClass chartdata = new ChartDataClass();// = new ChartDataClass();
        public ChartDataClass chartdata { get; set; } = new ChartDataClass();

        public ChartDataClass GetInstance()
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

        private bool Vaccum = false;
        public bool vaccum(){
            return Vaccum;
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
        public frmChartOptionView(frmMain frm, bool _localuse, int boxsel)
        {
            InitializeComponent();
            this.frm = frm;
            this.boxsel = boxsel;
            this.localuse = _localuse;
            chartdata.change += new checkChange(OpmodeChange);
        }

        private void frmChartOptionView_Load(object sender, EventArgs e)
        {
            cbTimeInterval.SelectedIndex = 0;
            Data_Option_Enable(false);
            if (localuse)
            {
                url = SettingInfoClass.ChartPath;
                DateLoad(localuse);
            }
            else
            {
                url = @"ftp://" + GlobalClass.Chamber[boxsel].ip_sbc+ @"/run/media/mmcblk0p2/app/result/";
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

            Vaccum = (cbVaccum.Checked ? true : false);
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

            // csv 변환 후 Dialog OK해서 chartview쪽에서 그리기
            // chartdata 전달 x -> csv 생성 함수 호출 후 전달
            // 제외여부는 나중에 추가하기 - 이 부분에
            //Thread ProgressThread = new Thread(ShowProgressFormOpen);
            //ProgressThread.Start();
            /*
            if (CSV_Create())
            {
                LogClass.LogAdd("CSV File Save Successful");
                this.DialogResult = DialogResult.OK;
                Close();
            }
            else LogClass.LogAdd("CSV File Save Fail");
            */
        }

        private void ShowProgressFormOpen()
        {
            progressForm = new frmProgressbar(false);
            progressForm.StartPosition = FormStartPosition.CenterScreen;
            // Start the progress bar animation
            progressForm.StartProgressBar();

            // Run the file transfer operation on a background thread
            Thread transferThread = new Thread(PerformFileTransferOpen);
            transferThread.Start();

            // Display the progress form
            Application.Run(progressForm);
        }

        private void PerformFileTransferOpen()
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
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
                    // cbVaccum cbVolt cbCurr cbCapa cbPrevolt cbBdTemp cbBatTemp  + ambientTemp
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

                        Vaccum = (cbVaccum.Checked ? true : false);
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
                            Channel.Clear();
                            wrireColumn = "InsertedDate";
                            if (cbVaccum.Checked) wrireColumn += ",Vacuum1,Vacuum2,Vacuum3";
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

                                        if (cbStep.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Step_num"; //
                                        if (cbOpmode.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Operation_mode";
                                        if (cbStopCon.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Stop_condition";
                                        //if (cbFault.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Fault_state"; //
                                        //if (cbSafety.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Safety_code"; //
                                        if (cbError.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Error_code";
                                        if (cbComplete.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Complete";
                                        if (cbCurOpmode.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Cur_operation_mode";
                                        if (cbVolt.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Voltage";
                                        if (cbCurr.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Current";
                                        if (cbCapa.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Capacity";
                                        if (cbPrevolt.Checked) wrireColumn += ",Ch" + ch.ToString() + "_PM_Voltage";
                                        if (cbBdTemp.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Board_Temperature";
                                        if (cbBatTemp.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Battery_Temperature";
                                        Channel.Add((ch));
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
                                // 10, 5 sec 추가
                                case 0: time_interval = 100; break;
                                case 1: time_interval = 50; break;
                                case 2: time_interval = 30; break;
                                    // 24.01.20 chart view interval 100, 500 삭제
                                case 3:
                                case 4:
                                case 5:
                                    time_interval = 10; break;
                                //case 4: time_interval = 5; break;
                                //case 5: time_interval = 1; break;
                                    //case 0: time_interval = 30; break;
                                    //case 1: time_interval = 10; break;
                                    //case 2: time_interval = 5; break;
                                    //case 3: time_interval = 1; break;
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

                            UInt16[] stop_cond = new UInt16[GlobalClass.MAX_CHANNEL];
                            Array.Clear(stop_cond, 0, GlobalClass.MAX_CHANNEL);
                            byte from_step = 0, to_step = 0;
                            bool step_check = cbStepEnable.Checked;
                            if (step_check)
                            {
                                from_step = byte.Parse(tbStepFrom.Text);
                                to_step = byte.Parse(tbStepTo.Text);
                            }
                            for (int j = 0; j < chartdata.datacount; j++)
                            {
                                string formattedTime = $"T{chartdata.winfo.writedata[j].insertedtime.hour:D2}:{chartdata.winfo.writedata[j].insertedtime.minute:D2}:" +
                                $"{chartdata.winfo.writedata[j].insertedtime.second:D2}.{chartdata.winfo.writedata[j].insertedtime.millisecond:D3}";
                                // millisecond 부분 . 표기하면 csv 파일 읽어들일때 자동 변환 됨..
                                string writeData = string.Empty;

                                writeData = formattedTime;
                                if (cbVaccum.Checked)
                                {
                                    for (int i = 0; i < GlobalClass.MAX_CHANNEL_BIT; i++)
                                        writeData += "," + chartdata.winfo.writedata[j].smc_vaccum[i].ToString();
                                }

                                if (cbAmbientTemp.Checked)
                                {
                                    for (int i = 0; i < GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                                        // 24.01.10 system temp는 float 영역이라 그대로 올라옴 /10 안해도됨
                                        writeData += "," + (chartdata.winfo.writedata[j].system_temp[i]).ToString("F1");
                                }

                                string ch_data = string.Empty;
                                bool data_pass = false;
                                //bool ch_skip = false; // 24.01.20 이거 필요한지?
                                bool oper_check = false;
                                bool stop_cond_check = false;
                                for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                {
                                    ch_data = string.Empty;
                                    if ((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0) // ch bit true 시 if문 진입
                                    {
                                        // 사용자 선택 채널 추가
                                        //if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) < 1) break;
                                        if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) < 1) continue;
                                        //else ch_skip = false;

                                        // select step 분류 // cbStepEnable tbStepFrom tbStepTo
                                        if (step_check)
                                        {
                                            byte step = chartdata.winfo.writedata[j].data[ch].step_num;
                                            if ((step >= from_step && step <= to_step) && (step != 0)) data_pass = true;
                                        }
                                        else data_pass = true;
                                        // 이거 하냐 안하냐에 따라서 - Sampling Time 3Sec, OpCmd만 체크, Charge 체크 해제 시
                                        //if(!data_skip) 주석처리시  15:28:54:694	0	0	0	2	35000	0	0	0	200
                                        // 살려뒀을 때                15:28:54:694	0	0	0	0	0	0	0	0	0   0
                                        // 차이남 -> 수정 필요
                                        //if (!data_skip) 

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
                                            if ((stop_cond[ch] == 0) && (chartdata.winfo.writedata[j].data[ch].stop_condition > 0))
                                            {
                                                stop_cond[ch] = 1;
                                                stop_cond_check = true;
                                            }
                                            else if ((stop_cond[ch] > 0) && (chartdata.winfo.writedata[j].data[ch].stop_condition == 0))
                                                stop_cond[ch] = 0;

                                            oper_check = true;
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

                                            // 여기 때문에 sampling시 데이터 Add가 안돼서 맨처음, 맨끝 데이터가 이전 데이터로 들어감
                                            if ((j > 0) && (interval_end_check[ch] == 0) && ((chartdata.winfo.writedata[j - 1].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_DONE) ||
                                                (chartdata.winfo.writedata[j - 1].data[ch].error_code > 0)))
                                            {
                                                interval_data[ch].Add(ch_data);
                                                interval_end_check[ch] = 1;
                                            }
                                            // 23.07.12 버그 수정 interval_end_check[i] -> interval_end_check[ch]로 변경
                                            else if ((interval_end_check[ch] == 2) &&
                                                ((chartdata.winfo.writedata[j].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_IDLE) ||
                                                (chartdata.winfo.writedata[j].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_ING)) &&
                                                (chartdata.winfo.writedata[j].data[ch].error_code == 0))
                                            {
                                                interval_end_check[ch] = 0;
                                                // 23.07.12 노승환수석님 보내준 134112.dat 파일 100ms csv 저장 시 18556 data 짤림 현상 밑에 주석풀면 됨..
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
                                        }
                                    }
                                }

                                if (((time_count % time_interval) == 0) || ((chartdata.datacount - 1) == j) || (stop_cond_check))
                                {
                                    for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                                    {
                                        if (((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                            && ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) > 0))
                                        {
                                            if (interval_data[ch].Count > 0)
                                                writeData += interval_data[ch][interval_data[ch].Count - 1];
                                        }
                                        if (interval_end_check[ch] == 1) interval_end_check[ch] = 2;
                                        interval_data[ch].Clear();
                                    }

                                    if (oper_check) sw.WriteLine(writeData);
                                }
                                time_count++;
                                //if (j != (chartdata.datacount - 1)) fs.Seek(0, SeekOrigin.End);
                            }
                            sw.Flush();
                            ret = true;

                            for (int j = 0; j < GlobalClass.MAX_CHANNEL; j++)
                            {
                                interval_data[j].Clear();
                                interval_data[j] = null;
                            }
                            interval_data = null;
                            interval_end_check = null;
                        }
                        catch (IOException)
                        {
                            ret = false;
                            msg = true;
                        }
                        catch (Exception ex)
                        {
                            ret = false;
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
                    }
                    if (!ret)
                    {
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        if (msg) MessageBox.Show("File Open Fail!(Close open files)");
                        LogClass.LogAdd("CSV File Save Fail", HISTORY_LEVEL.HIGH);
                    }
                    else
                    {
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        LogClass.LogAdd("CSV File Save Successful", HISTORY_LEVEL.MIDDLE);
                        this.DialogResult = DialogResult.OK;
                        Close();
                    }
                    sel_chbit = null;
                });
            }
            catch { }
        }

        private DateTime FormatDateTime(string date, string time) // 2023-06-15T15:39:41:00 형식으로 바꿔주는 함수 //input date : 20230615, time :153941
        {
            string year = date.Substring(0, 4);
            string month = date.Substring(4, 2);
            string day = date.Substring(6, 2);

            string hour = time.Substring(0, 2);
            string minute = time.Substring(2, 2);
            string second = time.Substring(4, 2);

            DateTime formattedDateTime = DateTime.ParseExact($"{year}-{month}-{day}T{hour}:{minute}:{second}:000", "yyyy-MM-dd'T'HH:mm:ss:fff", null);
            return formattedDateTime;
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

            // data, opmode, step에 따라 csv 파일 분류 해서 저장 필요
            // channel
            // info 
            // cbStep cbOpmode cbStopCon cbFault cbSafety cbError cbComplete cbCurOpmode
            // 23.07.07 info 변경
            // cbStep cbOpmode cbStopCon cbError cbComplete cbCurOpmode
            // data
            // cbVaccum cbVolt cbCurr cbCapa cbPrevolt cbBdTemp cbBatTemp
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

                Vaccum = (cbVaccum.Checked ? true : false);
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
                    Channel.Clear();
                    wrireColumn = "InsertedDate";
                    if (cbVaccum.Checked) wrireColumn += ",Vacuum1,Vacuum2,Vacuum3";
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

                                if (cbStep.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Step_num"; //
                                if (cbOpmode.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Operation_mode";
                                if (cbStopCon.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Stop_condition";
                                //if (cbFault.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Fault_state"; //
                                //if (cbSafety.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Safety_code"; //
                                if (cbError.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Error_code";
                                if (cbComplete.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Complete";
                                if (cbCurOpmode.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Cur_operation_mode";
                                if (cbVolt.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Voltage";
                                if (cbCurr.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Current";
                                if (cbCapa.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Capacity";
                                if (cbPrevolt.Checked) wrireColumn += ",Ch" + ch.ToString() + "_PM_Voltage";
                                if (cbBdTemp.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Board_Temperature";
                                if (cbBatTemp.Checked) wrireColumn += ",Ch" + ch.ToString() + "_Battery_Temperature";
                                Channel.Add((ch));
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
                            //case 0: time_interval = 30; break;
                            //case 1: time_interval = 10; break;
                            //case 2: time_interval = 5; break;
                            //case 3: time_interval = 1; break;
                    }
                    List<string>[] interval_data = new List<string>[GlobalClass.MAX_CHANNEL];
                    int[] interval_end_check=new int[GlobalClass.MAX_CHANNEL];
                    
                    for (int j = 0; j < GlobalClass.MAX_CHANNEL; j++)
                    {
                        interval_data[j] = new List<string>();
                        interval_data[j].Capacity = 30;
                        interval_data[j].Clear();
                        interval_end_check[j] = 0;
                    }
                    UInt32 time_count = 0;
                    // data insert
                    byte test_old_step = 0;

                    UInt16[] stop_cond = new UInt16[GlobalClass.MAX_CHANNEL];
                    Array.Clear(stop_cond, 0, GlobalClass.MAX_CHANNEL);
                    for (int j = 0; j < chartdata.datacount; j++)
                    {
                        //DateTime time = new DateTime(1, 1, 1, chartdata[i].winfo.writedata[j].insertedtime.hour, chartdata[i].winfo.writedata[j].insertedtime.minute,
                        //chartdata[i].winfo.writedata[j].insertedtime.second, chartdata[i].winfo.writedata[j].insertedtime.millisecond);
                        //string formattedTime = time.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        string formattedTime = $"T{chartdata.winfo.writedata[j].insertedtime.hour:D2}:{chartdata.winfo.writedata[j].insertedtime.minute:D2}:" +
                        //$"{chartdata[i].winfo.writedata[j].insertedtime.second:D2}.{chartdata[i].winfo.writedata[j].insertedtime.millisecond:D3}";
                        $"{chartdata.winfo.writedata[j].insertedtime.second:D2}.{chartdata.winfo.writedata[j].insertedtime.millisecond:D3}";
                        // millisecond 부분 . 표기하면 csv 파일 읽어들일때 자동 변환 됨..
                        string writeData = string.Empty;

                        writeData = formattedTime;
                        if (cbVaccum.Checked)
                        {
                            for (int i = 0; i < GlobalClass.MAX_CHANNEL_BIT; i++)
                                writeData += "," + chartdata.winfo.writedata[j].smc_vaccum[i].ToString();
                        }

                        if (cbAmbientTemp.Checked)
                        {
                            for (int i = 0; i < GlobalClass.MAX_SYSTEM_TEMP_CNT; i++)
                                // 24.01.10 system temp는 float 영역이라 그대로 올라옴 /10 안해도됨
                                writeData += "," + (chartdata.winfo.writedata[j].system_temp[i]).ToString("F1");
                        }
                        
                        string ch_data = string.Empty;
                        bool data_pass = false;
                        bool ch_skip = false;
                        /*
                        byte sel_opmode = 0;
                        if (!cbCharge.Checked) sel_opmode = 2; // 2,3                        
                        else if (!cbDischarge.Checked) sel_opmode = 4; // 4,5
                        else if (!cbOCV.Checked) sel_opmode = 6;
                        else if (!cbRest.Checked) sel_opmode = 1;
                        */
                        bool step_check = cbStepEnable.Checked;
                        byte from_step = 0, to_step = 0;
                        if (step_check)
                        {
                            from_step = byte.Parse(tbStepFrom.Text);
                            to_step = byte.Parse(tbStepTo.Text);
                        }
                        bool oper_check = false;
                        bool stop_cond_check = false;
                        for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                        {
                            ch_data = string.Empty;
                            if ((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0) // ch bit true 시 if문 진입
                            {
                                // 사용자 선택 채널 추가
                                //if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) < 1) break;
                                if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) < 1) continue;
                                else ch_skip = false;

                                // select step 분류 // cbStepEnable tbStepFrom tbStepTo
                                if (step_check)
                                {
                                    byte step = chartdata.winfo.writedata[j].data[ch].step_num;
                                    if ((step >= from_step && step <= to_step) && (step != 0)) data_pass = true;
                                }
                                else data_pass = true;
                                // operation mode 분류 // cbCharge cbDischarge cbOCV cbRest
                                /*
                                if (sel_opmode > 0)
                                {
                                    byte opmode = chartdata[i].winfo.writedata[j].data[ch].operation_mode;
                                    if (sel_opmode == 2 || sel_opmode == 4) // 2 case
                                    {
                                        if (opmode == sel_opmode || opmode == (sel_opmode + 1)) data_skip = true;
                                    }
                                    else // 1 case
                                    {
                                        if (opmode == sel_opmode) data_skip = true;
                                    }
                                }
                                */
                                // 이거 하냐 안하냐에 따라서 - Sampling Time 3Sec, OpCmd만 체크, Charge 체크 해제 시
                                //if(!data_skip) 주석처리시  15:28:54:694	0	0	0	2	35000	0	0	0	200
                                // 살려뒀을 때                15:28:54:694	0	0	0	0	0	0	0	0	0   0
                                // 차이남 -> 수정 필요
                                //if (!data_skip) 

                                if (((cbCharge.Checked &&
                                    ((chartdata.winfo.writedata[j].data[ch].operation_mode == 2) ||
                                    (chartdata.winfo.writedata[j].data[ch].operation_mode == 3))) ||
                                    (cbDischarge.Checked &&
                                    ((chartdata.winfo.writedata[j].data[ch].operation_mode == 4) ||
                                    (chartdata.winfo.writedata[j].data[ch].operation_mode == 5))) ||
                                    (cbOCV.Checked &&
                                    (chartdata.winfo.writedata[j].data[ch].operation_mode == 6)) ||
                                    (cbRest.Checked &&
                                    ((chartdata.winfo.writedata[j].data[ch].operation_mode == 1))))&&
                                    (data_pass))
                                    //((chartdata[i].winfo.writedata[j].data[ch].step_num >= from_step) && (chartdata[i].winfo.writedata[j].data[ch].step_num <= to_step)))
                                {
                                    if ((stop_cond[ch] == 0) && (chartdata.winfo.writedata[j].data[ch].stop_condition > 0))
                                    {
                                        stop_cond[ch] = 1;
                                        stop_cond_check = true;
                                    }
                                    else if ((stop_cond[ch] > 0) && (chartdata.winfo.writedata[j].data[ch].stop_condition == 0))
                                        stop_cond[ch] = 0;
                                  
                                    oper_check = true;
                                    if (cbStep.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].step_num.ToString();
                                    if (cbOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].operation_mode.ToString();
                                    if (cbStopCon.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].stop_condition.ToString();
                                    //if (cbFault.Checked) ch_data += "," + chartdata[i].winfo.writedata[j].data[ch].fault_state.ToString();
                                    //if (cbSafety.Checked) ch_data += "," + chartdata[i].winfo.writedata[j].data[ch].safety_code.ToString();
                                    if (cbError.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].error_code.ToString();
                                    if (cbComplete.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].complete.ToString();
                                    if (cbCurOpmode.Checked) ch_data += "," + chartdata.winfo.writedata[j].data[ch].cur_operation_mode.ToString();
                                    if (cbVolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].voltage / 10.0).ToString();
                                    if (cbCurr.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].current / 10.0).ToString();
                                    if (cbCapa.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].capacity / 10.0).ToString();
                                    if (cbPrevolt.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].prevoltage / 10.0).ToString();
                                    if (cbBdTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].board_temperature / 10.0).ToString();
                                    if (cbBatTemp.Checked) ch_data += "," + (chartdata.winfo.writedata[j].data[ch].battery_temperature / 10.0).ToString();

                                    // 여기 때문에 sampling시 데이터 Add가 안돼서 맨처음, 맨끝 데이터가 이전 데이터로 들어감
                                    if ((j > 0) && (interval_end_check[ch] == 0) && ((chartdata.winfo.writedata[j - 1].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_DONE) ||
                                        (chartdata.winfo.writedata[j - 1].data[ch].error_code > 0)))
                                    //(chartdata[i].winfo.writedata[j - 1].data[ch].fault_state > 0) ||
                                    //(chartdata[i].winfo.writedata[j - 1].data[ch].safety_code > 0)))
                                    {
                                        interval_data[ch].Add(ch_data);
                                        interval_end_check[ch] = 1;
                                    }
                                    // 23.07.12 버그 수정 interval_end_check[i] -> interval_end_check[ch]로 변경
                                    else if ((interval_end_check[ch] == 2) &&
                                        ((chartdata.winfo.writedata[j].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_IDLE) ||
                                        (chartdata.winfo.writedata[j].data[ch].complete == (byte)ChannelComplete.CHANNEL_COMPLETE_ING)) &&
                                        (chartdata.winfo.writedata[j].data[ch].error_code == 0))
                                    //(chartdata[i].winfo.writedata[j].data[ch].fault_state == 0) ||
                                    //(chartdata[i].winfo.writedata[j].data[ch].safety_code == 0)))
                                    {
                                        interval_end_check[ch] = 0;
                                        // 23.07.12 노승환수석님 보내준 134112.dat 파일 100ms csv 저장 시 18556 data 짤림 현상 밑에 주석풀면 됨..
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
                                    //if (cbFault.Checked) ch_data += "," + chartdata[i].winfo.writedata[j].data[ch].fault_state.ToString();
                                    //if (cbSafety.Checked) ch_data += "," + chartdata[i].winfo.writedata[j].data[ch].safety_code.ToString();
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
                                }
                            }
                        }

                        if (((time_count % time_interval) == 0)|| ((chartdata.datacount-1)==j)||(stop_cond_check))
                        {
                            for (int ch = 0; ch < GlobalClass.MAX_CHANNEL; ch++)
                            {
                                //if ((chartdata[i].winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                if (((chartdata.winfo.writehead.channel_bit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                    && ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) > 0))
                                {
                                    //if ((sel_chbit[ch / 32] & (0x00000001 << ch % 32)) > 0)
                                        if(interval_data[ch].Count>0)
                                            writeData += interval_data[ch][interval_data[ch].Count - 1];
                                }
                                if (interval_end_check[ch] == 1) interval_end_check[ch] = 2;
                                interval_data[ch].Clear();
                            }

                            if (oper_check) sw.WriteLine(writeData);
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
            if (CSV_Create())
            {
                MessageBox.Show("CSV File Save Successful");
            }
            else LogClass.LogAdd("CSV File Save Fail", HISTORY_LEVEL.HIGH);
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
                    string name = cbFileList.SelectedItem.ToString();
                    string folderpath = SettingInfoClass.ChartPath + cbDateList.SelectedItem.ToString() + "\\";
                    string Dpath = folderpath + name;
                    // FileName List return (path 포함)
                    FileName =Dpath;
                    Filecnt = 1;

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
            chartdata.Load(FileName);
            chartdata.List(tvChlist);
            filepath = Path.GetDirectoryName(FileName);
            fullpath = FileName;

            tvChlist.Nodes[0].Checked = true;
            tvChlist.Nodes[0].Expand();
        }


        private frmProgressbar progressForm;
        private void ShowProgressForm()
        {
            progressForm = new frmProgressbar(false);
            progressForm.StartPosition = FormStartPosition.CenterScreen;
            // Start the progress bar animation
            progressForm.StartProgressBar();

            // Run the file transfer operation on a background thread
            Thread transferThread = new Thread(PerformFileTransfer);
            transferThread.Start();

            // Display the progress form
            Application.Run(progressForm);
        }

        private void PerformFileTransfer()
        {
            ///*
            try
            {
                this.Invoke((MethodInvoker)delegate
                {
                    if (cbDateList.SelectedIndex >= 0)
                    {
                        Filecnt = 0;
                        // local copy
                        string name = cbFileList.SelectedItem.ToString();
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
                                            /*
                                            byte[] buffer = new byte[1024];
                                            int bytesRead;
                                            long totalBytesRead = 0;
                                            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                                            {
                                                totalBytesRead += bytesRead;
                                                int progressPercentage = (int)((totalBytesRead * 100) / filelength);

                                                // progressForm의 ProgressBar 업데이트
                                                progressForm.Invoke((MethodInvoker)(() =>
                                                {
                                                    progressForm.UpdateProgress(progressPercentage);
                                                }));

                                                fileStream.Write(buffer, 0, bytesRead);
                                            }
                                            */
                                            ftpStream.CopyTo(fileStream);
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
                        // FileName List return (path 포함)
                        FileName = Dpath;
                        Filecnt = 1;
                        Chartlist_change();
                    }
                });

                progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
            }
            catch { }
            //*/

            /*
            try
            {
                this.Invoke((MethodInvoker)delegate
                {

                    string name = cbFileList.SelectedItem.ToString();
                    string path = sel_url + name;
                    string folderpath = SettingInfoClass.ChartPath + cbDateList.SelectedItem.ToString() + "\\";
                    string Dpath = folderpath + name;

                    string ftpUsername = "admin";
                    string ftpPassword = "admin1234!@#$";
                    string remoteFilePath = sel_url + name;
                    string localFilePath = folderpath + name;

                    // Create an FtpWebRequest object to download the file
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(remoteFilePath);
                    request.Method = WebRequestMethods.Ftp.DownloadFile;
                    request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);

                    try
                    {
                        // Get the size of the remote file for progress tracking
                        using (WebResponse response = request.GetResponse())
                        {
                            long fileSize = response.ContentLength;

                            using (Stream responseStream = response.GetResponseStream())
                            using (FileStream localFileStream = File.Create(localFilePath))
                            {
                                byte[] buffer = new byte[1024];
                                int bytesRead;
                                long totalBytesRead = 0;

                                while ((bytesRead = responseStream.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    localFileStream.Write(buffer, 0, bytesRead);
                                    totalBytesRead += bytesRead;

                                    // Update the progress bar
                                    //int progressPercentage = (int)((totalBytesRead * 100) / fileSize);
                                    //.UpdateProgress(progressPercentage);
                                    Application.DoEvents(); // Allow the UI to refresh
                                }
                            }
                        }
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                        MessageBox.Show("File downloaded successfully!");
                        FileName.Add(Dpath);
                        Filecnt = 1;
                        Chartlist_change();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}");
                        progressForm.Invoke((MethodInvoker)(() => progressForm.CloseForm()));
                    }
                });
            }
            catch
            { }
            */
        }

        private void OpmodeChange(bool charge, bool discharge, bool ocv, bool rest, bool ambientTemp)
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

            cbAmbientTemp.Enabled = ambientTemp;
            if (!ambientTemp) cbAmbientTemp.Checked = false;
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
                            cbFileList.Items.Add(fileName);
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
                                            cbFileList.Items.Add(item);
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
    }
}
