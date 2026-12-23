using Monitor.form;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.UserControls
{
    public partial class ErrorLogControl : UserControl
    {
        frmMain frm;
        private int boxsel = 0;

        public ErrorLogControl(frmMain frm)
        {
            InitializeComponent();
            this.frm = frm;
            GlobalFunctionClass.DoubleBuffered(dgvLog, true);

            cbErrorRow.SelectedIndex = 0;
            cbErrorCol.SelectedIndex = 0;

            data = new object[dgvLog.RowCount, dgvLog.ColumnCount];
            Dgv_Virtual_Mode_On();


            monthCalendar.Visible = false;
            //DateTime selectedDate = monthCalendar.SelectionRange.Start;
            DateTime currentTime = DateTime.Now;
            lbCalendarDate.Text = currentTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private object[,] data;
        public void Dgv_Virtual_Mode_On()
        {
            dgvLog.VirtualMode = true;
        }
        public void Dgv_Virtual_Mode_Off()
        {
            dgvLog.VirtualMode = false;
        }

        private void btnLogOpen_Click(object sender, EventArgs e)
        {
            dgvLog.VirtualMode = false;
            //string str = @"log\alarm\alarmlog_" + $"{dtpDateTime.Value.ToString("yyyyMMdd")}" + ".csv";
            DateTime Date = DateTime.Parse(lbCalendarDate.Text);
            string str = @"log\alarm\alarmlog_" + $"{Date.ToString("yyyyMMdd")}" + ".csv";

            string Path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, str);

            //string starttime_str = dtpDateTime.Value.ToString("yyyy-MM-dd ") + ((int.Parse(mtbStartTime.Text.Split(':')[0]) > 23) ? "23:59:59.000" : mtbStartTime.Text + ".000");
            string starttime_str = Date.ToString("yyyy-MM-dd ") + ((int.Parse(mtbStartTime.Text.Split(':')[0]) > 23) ? "23:59:59.000" : mtbStartTime.Text + ".000");
            //string endtime_str = dtpDateTime.Value.ToString("yyyy-MM-dd ") + ((int.Parse(mtbEndTime.Text.Split(':')[0]) > 23) ? "23:59:59.000" : mtbEndTime.Text + ".000");
            string endtime_str = Date.ToString("yyyy-MM-dd ") + ((int.Parse(mtbEndTime.Text.Split(':')[0]) > 23) ? "23:59:59.000" : mtbEndTime.Text + ".000");
            DateTime startTime = DateTime.ParseExact(starttime_str, "yyyy-MM-dd HH:mm:ss.fff", null);
            DateTime endTime = DateTime.ParseExact(endtime_str, "yyyy-MM-dd HH:mm:ss.fff", null);
            int rowCnt = 0;
            List<object[]> dataBuffer = new List<object[]>();
            dgvLog.Rows.Clear();
            //Trace.WriteLine("TimeA : " + DateTime.Now.ToString("HH:mm:ss.fff"));
            {
                var alarms = GlobalClass.PCSAlarmsList();
                if (alarms.Count > 0)
                {
                    foreach (AlarmPack ap in alarms)
                    {
                        object[] temp = new object[dgvLog.ColumnCount];
                        temp[0] = "알람 클리어 필요"; //"9999-99-99 00:00:00"; //ap.clear_time.ToString("HH:mm:ss");
                        temp[1] = ap.occur_time.ToString("yyyy-MM-dd HH:mm:ss");
                        temp[2] = ap.bay.ToString() + "-" + ap.floor.ToString();
                        temp[3] = ap.source.ToString();
                        temp[4] = ap.fbs;
                        temp[5] = ap.id;
                        temp[6] = ap.value;
                        temp[7] = ap.category;
                        temp[8] = ap.description;
                        //dgvLog.Rows.Add(temp);
                        dataBuffer.Add(temp);
                        rowCnt++;
                        temp = null;
                    }
                }
            }
            //Trace.WriteLine("TimeB : " + DateTime.Now.ToString("HH:mm:ss.fff"));
            for (int i = 0; i < GlobalClass.Chamber.Length; i++)
            {
                var chamber = GlobalClass.Chamber[i];
                if (chamber.enable)
                {
                    var alarms = chamber.CurrentAlarmsList();
                    if (alarms.Count >0)
                    {
                        foreach (AlarmPack ap in alarms)
                        {
                            object[] temp = new object[dgvLog.ColumnCount];
                            temp[0] = "알람 클리어 필요"; //"9999-99-99 00:00:00"; //ap.clear_time.ToString("HH:mm:ss");
                            temp[1] = ap.occur_time.ToString("yyyy-MM-dd HH:mm:ss");
                            temp[2] = ap.bay.ToString() + "-" + ap.floor.ToString();
                            temp[3] = ap.source.ToString();
                            temp[4] = ap.fbs;
                            temp[5] = ap.id;
                            temp[6] = ap.value;
                            temp[7] = ap.category;
                            if(ap.channel>0) temp[8] = "(ch" + ap.channel.ToString("D2")+ ")" + ap.description;
                            else temp[8] = ap.description;
                            //dgvLog.Rows.Add(temp);
                            dataBuffer.Add(temp);
                            rowCnt++;
                            temp = null;
                        }
                    }
                }
            }
            //Trace.WriteLine("TimeC : " + DateTime.Now.ToString("HH:mm:ss.fff"));
            if (File.Exists(Path))
            {
                
                using (var sr = new StreamReader(Path, Encoding.UTF8))
                {
                    while (!sr.EndOfStream)
                    {
                        object[] temp = new object[dgvLog.ColumnCount];
                        string[] line = sr.ReadLine().Split(',');
                        if(line.Length < dgvLog.ColumnCount)
                        {
                            temp[0] = line[0];
                            temp[1] = line[1];
                            temp[2] = line[2];
                            temp[3] = line[3];
                            temp[4] = "F1.F3";//FBS
                            temp[5] = line[4];
                            temp[6] = line[5];
                            temp[7] = line[6];
                            temp[8] = line[7];
                        }
                        else
                        {
                            temp[0] = line[0];
                            temp[1] = line[1];
                            temp[2] = line[2];
                            temp[3] = line[3];
                            temp[4] = line[4];//FBS
                            temp[5] = line[5];
                            temp[6] = line[6];
                            temp[7] = line[7];
                            temp[8] = line[8];
                        }
                        // 23.12.13 시간 검색 추가
                        if (line[0] != string.Empty)
                        {
                            if (line[0] != "알람 클리어 필요")
                            {
                                if (cbTime.Checked)
                                {

                                    DateTime.TryParseExact(line[0].Trim().Replace("\0", ""), "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime targetTime);
                                    if (targetTime >= startTime && targetTime <= endTime)
                                    {
                                        //dgvLog.Rows.Add(temp);
                                        dataBuffer.Add(temp);
                                        rowCnt++;
                                    }
                                }
                                else
                                {
                                    //dgvLog.Rows.Add(temp);
                                    dataBuffer.Add(temp);
                                    rowCnt++;
                                }
                            }
                            else
                            {
                                if (cbTime.Checked)
                                {
                                    DateTime.TryParseExact(line[0].Trim().Replace("\0", ""), "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime targetTime);
                                    if (targetTime >= startTime && targetTime <= endTime)
                                    {
                                        //dgvLog.Rows.Add(temp);
                                        dataBuffer.Add(temp);
                                        rowCnt++;
                                    }
                                }
                                else
                                {
                                    //dgvLog.Rows.Add(temp);
                                    dataBuffer.Add(temp);
                                    rowCnt++;
                                }
                            }
                        }
                        temp = null;
                    }
                }
            }
            //Trace.WriteLine("TimeD : " + DateTime.Now.ToString("HH:mm:ss.fff"));
            if (rowCnt > 0)
            {
                dgvLog.Rows.Add(rowCnt);
                data = new object[dgvLog.RowCount, dgvLog.ColumnCount];
                for (int i = 0; i < dataBuffer.Count; i++)
                {
                    object[] temp = dataBuffer[i];
                    for (int j = 0; j < temp.Length; j++)
                    {
                        data[i, j] = temp[j];
                    }
                    temp = null;
                }
                // sorting 안 됨, data 배열 sorting 필요
                //dgvLog.Sort(dgvLog.Columns[0], ListSortDirection.Descending);
                SortDataByTime();
            }
            dgvLog.VirtualMode = true;
            //Trace.WriteLine("TimeE : " + DateTime.Now.ToString("HH:mm:ss.fff"));
            dataBuffer = null;
        }

        private void SortDataByTime()
        {
            // 첫 번째 열이 시간 문자열이므로 DateTime으로 변환 후 정렬
            var rows = new List<object[]>();

            for (int i = 0; i < data.GetLength(0); i++)
            {
                object[] row = new object[data.GetLength(1)];
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    row[j] = data[i, j];
                }
                rows.Add(row);
            }

            // 첫 번째 열이 시간 문자열이므로 DateTime으로 변환하여 정렬
            rows.Sort((x, y) =>
            {
                DateTime dateX1, dateY1;
                DateTime dateX2, dateY2;

                // x[0]과 y[0]을 DateTime으로 변환 시도
                bool isDateX = DateTime.TryParse(x[0].ToString(), out dateX1);
                bool isDateY = DateTime.TryParse(y[0].ToString(), out dateY1);

                // 변환이 실패한 경우 처리 
                if (!isDateX) dateX1 = DateTime.MaxValue; // 변환이 실패한 경우 가장 큰 값으로 설정
                if (!isDateY) dateY1 = DateTime.MaxValue;


                // 먼저 첫 번째 열(시간) 기준으로 비교
                int result = dateY1.CompareTo(dateX1);

                // 첫 번째 열이 같다면 두 번째 열도 DateTime으로 비교
                if (result == 0)
                {
                    bool isDateX2 = DateTime.TryParse(x[1].ToString(), out dateX2);
                    bool isDateY2 = DateTime.TryParse(y[1].ToString(), out dateY2);

                    if (!isDateX2) dateX2 = DateTime.MaxValue;
                    if (!isDateY2) dateY2 = DateTime.MaxValue;

                    // 두 번째 열(시간) 기준으로 비교
                    result = dateY2.CompareTo(dateX2);
                }

                return result;
            });

            // 정렬된 데이터를 다시 data 배열에 저장
            for (int i = 0; i < rows.Count; i++)
            {
                for (int j = 0; j < rows[i].Length; j++)
                {
                    data[i, j] = rows[i][j];
                }
            }
        }

        private void btnErrorPack_Click(object sender, EventArgs e)
        {
            frmErrorPack fer = new frmErrorPack();
            fer.StartPosition = FormStartPosition.CenterScreen;
            fer.Show();
        }

        private void btnErrorBoxSet_Click(object sender, EventArgs e)
        {
            boxsel = -1;
            int row = 1;
            int col = 1;
            row = cbErrorRow.SelectedIndex + 1;
            col = cbErrorCol.SelectedIndex + 1;
            var chambers = GlobalClass.Chamber;
            for (int i = 0; i < SettingInfoClass.BoxCount; i++)
            {
                if ((chambers[i].enable) && (chambers[i].bay == col) && (chambers[i].floor == row))
                {
                    boxsel = i;
                    break;
                }
            }
            if (boxsel < 0)
            {
                frmMessage fm = new frmMessage("The chamber does not exist.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
                return;
            }
            lbErrorBoxName.Text = boxsel.ToString("D3") + ":" + col.ToString() + "-" + row.ToString();
        }

        private void dgvLog_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
        {
            if (e.Column.Index == 2 || e.Column.Index == 3)
            {
                int value1 = 0, value2 = 0;
                int.TryParse(e.CellValue1.ToString(), out value1);
                int.TryParse(e.CellValue2.ToString(), out value2);
                e.SortResult = value1.CompareTo(value2);
                e.Handled = true;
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

        private void ErrorLogControl_Load(object sender, EventArgs e)
        {
            btnLogOpen_Click(null,null);
        }

        private void btnErrorList_Click(object sender, EventArgs e)
        {
            frmErrorPack fer = new frmErrorPack();
            fer.StartPosition = FormStartPosition.CenterScreen;
            fer.Show();
        }

        private void dgvLog_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            e.Value = data[e.RowIndex, e.ColumnIndex];
        }

        private void monthCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime selectedDate = monthCalendar.SelectionRange.Start;
            DateTime currentTime = DateTime.Now;
            DateTime selectedDateWithCurrentTime = selectedDate.Date.Add(currentTime.TimeOfDay);
            lbCalendarDate.Text = selectedDateWithCurrentTime.ToString("yyyy-MM-dd HH:mm:ss");
            if (monthCalendar.Visible) monthCalendar.Visible = false;
            btnLogOpen_Click(null, null);
        }

        private void btnDateSelect_Click(object sender, EventArgs e)
        {
            if (monthCalendar.Visible)
            {
                monthCalendar.Visible = false;
            }
            else
            {
                monthCalendar.Visible = true;

                string filePath = AppDomain.CurrentDomain.BaseDirectory + @"log\alarm";
                string[] fileNames = Directory.GetFiles(filePath, "alarmlog_*.csv");

                foreach (var file in fileNames)
                {
                    string fileName = Path.GetFileName(file);
                    string strDate = fileName.Substring(9, 8);

                    DateTime Date = DateTime.ParseExact(strDate, "yyyyMMdd", null);

                    monthCalendar.AddBoldedDate(Date);
                }
            }
        }
    }
}

