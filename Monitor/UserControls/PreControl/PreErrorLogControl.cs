using Monitor.form;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Monitor.userclass;
using static Monitor.userclass.SettingInfoClass;

namespace EnsisFormation.Controls
{
    public partial class PreErrorLogControl : UserControl
    {
        public PreErrorLogControl()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvLog, true);   
        }

        private void btnAlarmCodeList_Click(object sender, EventArgs e)
        {
            frmAlarmCode frm = new frmAlarmCode();
            frm.TopMost = true;
            frm.Show();
        }

        private void ErrorLogControl_Load(object sender, EventArgs e)
        {
            string str = @"log\sys\syslog_" + $"{DateTime.Now.ToString("yyyyMMdd")}" + ".txt";
            string Path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, str);
            if (File.Exists(Path))
            {
                using (var sr = new StreamReader(Path, Encoding.UTF8))
                {
                    while (!sr.EndOfStream)
                    {
                        object[] temp = new object[6];
                        string[] line = sr.ReadLine().Split(']');    // [DateTime]AlarmName 형식
                        line[0] = line[0].Replace("[", string.Empty);       // DateTime 괄호 삭제
                        temp[0] = line[0];        // DateTime
                        temp[4] = line[1];              // Name
                        foreach (var alarm in GlobalClass.PreAlarmCodeList)
                        {
                            if (alarm.Contains(temp[4]))
                            {
                                temp[1] = alarm[0];     // Code
                                temp[2] = alarm[1];     // Category
                                temp[3] = alarm[2];     // Level
                                temp[5] = alarm[4];     // Description
                            }
                        }
                        dgvLog.Rows.Add(temp);
                        temp = null;
                    }
                    this.dgvLog.Sort(this.dgvLog.Columns[0], ListSortDirection.Descending);
                }
            }
        }

        /*
        private void timerCheckError_Tick(object sender, EventArgs e)
        {
            if (dtpDateTime.Value.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd"))
            {
                if (QueueClass.AlarmQueue.Count > 0)
                {

                    object[] temp = new object[6];
                    string[] Alarm = QueueClass.AlarmQueue.Dequeue().Split(']');    // [DateTime]AlarmName 형식
                    Alarm[0] = Alarm[0].Replace("[", string.Empty);       // DateTime 괄호 삭제
                    temp[0] = Alarm[0];        // DateTime
                    temp[4] = Alarm[1];              // Name
                    foreach (var alarm in GlobalClass.PreAlarmCodeList)
                    {
                        if (alarm.Contains(temp[4]))
                        {
                            temp[1] = alarm[0];     // Code
                            temp[2] = alarm[1];     // Category
                            temp[3] = alarm[2];     // Level 
                            temp[5] = alarm[4];     // Description
                        }
                    }
                    dgvLog.Rows.Add(temp);
                    temp = null;
                }
            }
        }
        */

        private void btnLogOpen_Click(object sender, EventArgs e)
        {
            string str = @"log\sys\syslog_" + $"{dtpDateTime.Value.ToString("yyyyMMdd")}" + ".csv";
            string Path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, str);
            if (!cbTime.Checked)    // 시간 검색 x, 그냥 날짜 검색
            {
                if (File.Exists(Path))
                {
                    dgvLog.Rows.Clear();
                    using (var sr = new StreamReader(Path, Encoding.UTF8))
                    {
                        while (!sr.EndOfStream)
                        {
                            object[] temp = new object[6];
                            string[] line = sr.ReadLine().Split(']');    // [DateTime]AlarmName 형식
                            line[0] = line[0].Replace("[", string.Empty);       // DateTime 괄호 삭제
                            temp[0] = line[0];        // DateTime
                            temp[4] = line[1];              // Name
                            foreach (var alarm in GlobalClass.PreAlarmCodeList)
                            {
                                if (alarm.Contains(temp[4]))
                                {
                                    temp[1] = alarm[0];     // Code
                                    temp[2] = alarm[1];     // Category
                                    temp[3] = alarm[2];     // Level
                                    temp[5] = alarm[4];     // Description
                                }
                            }
                            dgvLog.Rows.Add(temp);
                            temp = null;
                        }
                    }
                    this.dgvLog.Sort(this.dgvLog.Columns[0], ListSortDirection.Descending);
                }
            }
            else                // 시간 검색
            {
                if (File.Exists(Path))
                {
                    dgvLog.Rows.Clear();
                    using (var sr = new StreamReader(Path, Encoding.UTF8))
                    {
                        while (!sr.EndOfStream)
                        {
                            int datetime = 0;
                            int starttime = 0;
                            int endtime = 0;

                            object[] temp = new object[6];
                            string[] line = sr.ReadLine().Split(']');    // [DateTime]AlarmName 형식
                            line[0] = line[0].Replace("[", string.Empty);       // DateTime 괄호 삭제
                            string[] splitDatetime = line[0].Split(':');
                            string[] sec = splitDatetime[2].Split('.');  // 초까지만 쓰기
                            string time = splitDatetime[0] + splitDatetime[1] + sec[0];
                            int.TryParse(time, out datetime);

                            string[] splitStarttime = mtbStartTime.Text.Split(':');
                            string[] splitEndtime = mtbEndTime.Text.Split(':');

                            string s_time = splitStarttime[0] + splitStarttime[1] + splitStarttime[2];
                            string e_time = splitEndtime[0] + splitEndtime[1] + splitEndtime[2];

                            int.TryParse(s_time, out starttime);
                            int.TryParse(e_time, out endtime);


                            if (datetime >= starttime && datetime <= endtime)
                            {
                                temp[0] = line[0];        // DateTime
                                temp[4] = line[1];              // Name
                                foreach (var alarm in GlobalClass.PreAlarmCodeList)
                                {
                                    if (alarm.Contains(temp[4]))
                                    {
                                        temp[1] = alarm[0];     // Code
                                        temp[2] = alarm[1];     // Category
                                        temp[3] = alarm[2];     // Level
                                        temp[5] = alarm[4];     // Description
                                    }
                                }
                                dgvLog.Rows.Add(temp);
                                temp = null;
                            }
                        }
                    }
                    this.dgvLog.Sort(this.dgvLog.Columns[0], ListSortDirection.Descending);
                }
            }
        }
    }
}
