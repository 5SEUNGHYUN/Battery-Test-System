using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.form
{
    public partial class frmCellInfomation : Form
    {
        /*
        private List<CurMasterRealTimeData> realdata = new List<CurMasterRealTimeData>();
        public List<CurMasterRealTimeData> Realdata
        {
            set
            {
                realdata = value;
                Invalidate();
            }
        }
        */
        CurMasterRealTimeData[] realdata = new CurMasterRealTimeData[GlobalClass.MAX_CHANNEL];
        public CurMasterRealTimeData[] Realdata
        {
            set
            {
                realdata = value;
                Invalidate();
            }
        }

        public frmCellInfomation()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dataGridView1, true);
            GlobalFunctionClass.DoubleBuffered(dataGridView2, true);
            dataGridView1.Rows.Add(GlobalClass.MAX_CHANNEL / 2);
            dataGridView2.Rows.Add(GlobalClass.MAX_CHANNEL / 2);
        }

        private void frmCellInfomation_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].Height = dataGridView1.Font.Height;
                if (realdata[i] != null)
                {
                    object[] temp = new object[8];
                    temp[0] = (i + 1).ToString();
                    temp[1] = realdata[i].ChStepNo;
                    int fault = int.Parse(realdata[i].ChFault);
                    if (fault < 18) temp[2] = GlobalClass.FaultList[fault];
                    else if (fault < 111) temp[2] = "Safe" + (fault - 80).ToString();
                    temp[3] = realdata[i].Voltage.ToString("F1");
                    temp[4] = realdata[i].Current.ToString("F1");
                    temp[5] = realdata[i].Capacity.ToString("F1");
                    temp[6] = realdata[i].BatTemp.ToString("F1");
                    if (realdata[i].InsertedDate != null && realdata[i].InsertedDate != string.Empty && realdata[i].ChOpMode != "0")
                    {
                        // 24.01.03 24시간 넘어가는경우 시간 계산이 -로 나와서 시간이 줄어드는 것처럼 보임, starttime이 날짜까지 받아오니까 날짜넣어서 계산하기
                        //DateTime starttime = DateTime.ParseExact(realdata[i].StartTime.Remove(0, 11), "HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        //DateTime inserttime = DateTime.ParseExact(realdata[i].InsertedDate, "HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        DateTime starttime = DateTime.ParseExact(realdata[i].StartTime, "yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
                        DateTime inserttime = DateTime.ParseExact(DateTime.Now.ToString("yyyy-MM-ddT") + realdata[i].InsertedDate, "yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
                        TimeSpan diff = inserttime - starttime;
                        temp[12] = diff.ToString("hh\\:mm\\:ss\\.fff");
                    }
                    else temp[7] = "-";
                    dataGridView1.Rows[i].SetValues(temp);
                    
                    dataGridView1.Rows[i].Cells[0].Value = (i + 1).ToString();
                    /*
                    dataGridView1.Rows[i].Cells[1].Value = realdata[i].ChStepNo;
                    int fault = int.Parse(realdata[i].ChFault);
                    dataGridView1.Rows[i].Cells[2].Value = fault < 18 ? GlobalClass.FaultList[fault] : ;
                    dataGridView1.Rows[i].Cells[3].Value = realdata[i].Voltage;
                    dataGridView1.Rows[i].Cells[4].Value = realdata[i].Current;
                    dataGridView1.Rows[i].Cells[5].Value = realdata[i].Capacity;
                    dataGridView1.Rows[i].Cells[6].Value = realdata[i].BatTemp;
                    dataGridView1.Rows[i].Cells[7].Value = realdata[i].InsertedDate;
                    */
                    
                }
                
            }
            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                dataGridView2.Rows[i].Height = dataGridView2.Font.Height;
                dataGridView2.Rows[i].Cells[0].Value = (i + 1 + (GlobalClass.MAX_CHANNEL / 2)).ToString();
            }
            timerRealData.Enabled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            dataGridView1.SuspendLayout();
            dataGridView2.SuspendLayout();
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (realdata[i] != null)
                {
                    object[] temp = new object[10];
                    temp[0] = (i + 1).ToString();
                    temp[1] = realdata[i].ChStepNo;
                    int fault = int.Parse(realdata[i].ChFault);
                    if (fault < 18) temp[2] = GlobalClass.FaultList[fault];
                    else if (fault < 111) temp[2] = "Safe" + (fault - 80).ToString();
                    temp[3] = realdata[i].Voltage.ToString("F1");
                    temp[4] = realdata[i].Current.ToString("F1");
                    temp[5] = realdata[i].Capacity.ToString("F1");
                    temp[6] = realdata[i].Prevoltage.ToString("F1");
                    temp[7] = realdata[i].BatTemp.ToString("F1");
                    temp[8] = realdata[i].BoardTemp.ToString("F1");
                    if (realdata[i].InsertedDate != null && realdata[i].InsertedDate != string.Empty && realdata[i].ChOpMode != "0")
                    {
                        // 24.01.03 24시간 넘어가는경우 시간 계산이 -로 나와서 시간이 줄어드는 것처럼 보임, starttime이 날짜까지 받아오니까 날짜넣어서 계산하기
                        //DateTime starttime = DateTime.ParseExact(realdata[i].StartTime.Remove(0, 11), "HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        //DateTime inserttime = DateTime.ParseExact(realdata[i].InsertedDate, "HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        DateTime starttime = DateTime.ParseExact(realdata[i].StartTime, "yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
                        DateTime inserttime = DateTime.ParseExact(DateTime.Now.ToString("yyyy-MM-ddT") + realdata[i].InsertedDate, "yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
                        TimeSpan diff = inserttime - starttime;
                        temp[9] = diff.ToString("hh\\:mm\\:ss\\.fff");
                    }
                    else temp[9] = "-";
                    dataGridView1.Rows[i].SetValues(temp);
                    temp = null;
                }

            }
            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                int index = i + (GlobalClass.MAX_CHANNEL / 2);
                if (realdata[index] != null)
                {
                    object[] temp = new object[10];

                    temp[0] = (index + 1).ToString();
                    temp[1] = realdata[index].ChStepNo;
                    int fault = int.Parse(realdata[index].ChFault);
                    if (fault < 18) temp[2] = GlobalClass.FaultList[fault];
                    else if (fault < 111) temp[2] = "Safe" + (fault - 80).ToString();
                    temp[3] = realdata[index].Voltage.ToString("F1");
                    temp[4] = realdata[index].Current.ToString("F1");
                    temp[5] = realdata[index].Capacity.ToString("F1");
                    temp[6] = realdata[index].Prevoltage.ToString("F1");
                    temp[7] = realdata[index].BatTemp.ToString("F1");
                    temp[8] = realdata[index].BoardTemp.ToString("F1");
                    if (realdata[index].InsertedDate != null && realdata[index].InsertedDate != string.Empty && realdata[index].ChOpMode != "0")
                    {
                        DateTime starttime = DateTime.ParseExact(realdata[index].StartTime.Remove(0, 11), "HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        DateTime inserttime = DateTime.ParseExact(realdata[index].InsertedDate, "HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        TimeSpan diff = inserttime - starttime;
                        temp[9] = diff.ToString("hh\\:mm\\:ss\\.fff");
                    }
                    else temp[9] = "-";
                    dataGridView2.Rows[i].SetValues(temp);
                    temp = null;
                }
            }
            dataGridView1.ResumeLayout();
            dataGridView2.ResumeLayout();
            timerRealData.Enabled = true;
        }
    }
}
