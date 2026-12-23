using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Monitor.form;
using Monitor.form.CalibrationSubform;
using Monitor.userclass;
using static Monitor.userclass.GlobalClass;
using static Monitor.userclass.Chamber.ChamberProcessClass;
using static Monitor.userclass.Chamber.PLCInfoClass;
using static Monitor.userclass.EnumClass;

namespace Monitor.UserControls
{
    public partial class CalibrationInfoControl : UserControl
    {
        private object[,] data;
        frmMain frm;
        private bool set = true;
        private bool reset = false;
        public int row = 0;
        public int col = 0;
        public bool boxviewCall = false;
        public bool boxsel_flag = false;
        subcontrol.BoxSelectControl bscRealTimeBoxSet;

        private bool _refreshScreen = false;
        public bool RefreshScreen
        {
            get { return _refreshScreen; }
            set { _refreshScreen = value; }
        }

        DateTime CalStartTime;
        DateTime CalEndTime;

        bool isEndTimeChecked = false;

        DateTime first_end_cal_time = DateTime.Parse("9999-12-31");
        bool _isFirstEndCalTime_Checked = false;
        public bool isFirstEndCalTime_Checked
        {
            get { return _isFirstEndCalTime_Checked; }
            set { _isFirstEndCalTime_Checked = value; }
        }

        private DataGridViewColumn CaliDataColumnAdd(string headerText)
        {
            var column = new DataGridViewTextBoxColumn();
            column.HeaderText = headerText;
            column.CellTemplate = new DataGridViewTextBoxCell(); // 셀 템플릿 설정
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            return column;
        }

        private DataColumn CaliDataColumnAdd(string caption, int colcnt)
        {
            var column = new DataColumn();
            column.Caption = caption;
            column.ColumnName = colcnt.ToString();
            return column;
        }

        public CalibrationInfoControl(frmMain frm)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.frm = frm;
            GlobalFunctionClass.DoubleBuffered(dgvCaliData, true);
            dgvCaliData.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;

            DgvColumnCreate(0, false);

            bscRealTimeBoxSet = new subcontrol.BoxSelectControl();
            bscRealTimeBoxSet.SuspendLayout();
            bscRealTimeBoxSet.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            bscRealTimeBoxSet.Location = new Point(5, 2);
            bscRealTimeBoxSet.Margin = new Padding(5, 2, 5, 5);
            bscRealTimeBoxSet.Size = new Size(260, 99);
            bscRealTimeBoxSet.TabIndex = 0;
            tableLayoutPanel1.Controls.Add(bscRealTimeBoxSet, 0, 0);
            bscRealTimeBoxSet.ResumeLayout();

            bscRealTimeBoxSet.ControlClick += boxSetCaliCtrl_Click;

            //cbChargeIndex.SelectedIndex = 0;
            for (int i = 0; i < MinMaxAvgStdev.Length; i++)
            {
                MinMaxAvgStdev[i].success = new byte[GlobalClass.MAX_CHANNEL];
            }
        }

        //DataTable table = new DataTable();
        private void DgvColumnCreate(int dataSelIndex, bool before)
        {
            dgvCaliData.VirtualMode = false;
            //dgvCaliData.SuspendLayout();
            dgvCaliData.Rows.Clear();
            dgvCaliData.Columns.Clear();
            int cnt = 0;
            dgvCaliData.Rows.Clear();
            dgvCaliData.Columns.Clear();
            dgvCaliData.Columns.Add(CaliDataColumnAdd("Channel"));
            dgvCaliData.Columns.Add(CaliDataColumnAdd("Board-Ch.(H/W)"));
            int rangeCnt = 0;
            int max = GlobalClass.MAX_CAL_VOLT_CALI_POINT;
            int columnCnt = 2;

            ComboBox cb = cbCaliDataSel;

            string unit = string.Empty;
            string unitCurr = "(mA)";
            string unitVolt = "(mV)";
            if (dataSelIndex == 1) // Current - charge
            {
                rangeCnt = GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT;
                for (int i = 0; i < rangeCnt; i++)
                {
                    for (int j = 0; j < max; j++)
                    {
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("Setting#" + (i + 1).ToString() + "-" + (j + 1).ToString()));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("AD(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("DA(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("AD Diff.(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("DA Diff.(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("FB Diff.(mA)"));
                        columnCnt += 6;
                    }
                }
                unit = unitCurr;
            }
            else if (dataSelIndex == 2) // Current - discharge
            {
                rangeCnt = GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT;
                for (int i = 0; i < rangeCnt; i++)
                {
                    for (int j = 0; j < max; j++)
                    {
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("Setting#" + (i + 1).ToString() + "-" + (j + 1).ToString()));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("AD(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("DA(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("AD Diff.(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("DA Diff.(mA)"));
                        dgvCaliData.Columns.Add(CaliDataColumnAdd("FB Diff.(mA)"));
                        columnCnt += 6;
                    }
                }
                unit = unitCurr;
            }
            else //VOLT
            {
                rangeCnt = GlobalClass.MAX_CAL_VOLTAGE_RANGE_COUNT;
                for (int i = 0; i < max; i++)
                {
                    dgvCaliData.Columns.Add(CaliDataColumnAdd("Setting#1-" + (i + 1).ToString()));
                    dgvCaliData.Columns.Add(CaliDataColumnAdd("AD(mV)"));
                    dgvCaliData.Columns.Add(CaliDataColumnAdd("DA(mV)"));
                    dgvCaliData.Columns.Add(CaliDataColumnAdd("AD Diff.(mV)"));
                    dgvCaliData.Columns.Add(CaliDataColumnAdd("DA Diff.(mV)"));
                    dgvCaliData.Columns.Add(CaliDataColumnAdd("FB Diff.(mV)"));
                    columnCnt += 6;
                }
                unit = unitVolt;
            }

            int col_cnt = dgvCaliData.Columns.Count;

            object[] obj;
            obj = new object[col_cnt];
            for (int i = 0; i < obj.Length; i++) obj[i] = "0";
            for (int i = 0; i < GlobalClass.MAX_CHANNEL + 4; i++)
            {
                dgvCaliData.Rows.Add(obj);
            }
            obj = null;

            dgvCaliData.Columns[0].HeaderText = "Channel";
            dgvCaliData.Columns[1].HeaderText = "Board-Ch.(H/W)";
            int colIndex = 0;
            for (int i = 0; i < rangeCnt; i++)
            {

                for (int j = 0; j < max; j++)
                {
                    dgvCaliData.Columns[2 + (colIndex) + (j * 6)].HeaderText = "Setting#" + (i + 1).ToString() + "-" + (j + 1).ToString();
                    dgvCaliData.Columns[2 + (colIndex) + (j * 6) + 1].HeaderText = "AD" + unit;
                    dgvCaliData.Columns[2 + (colIndex) + (j * 6) + 2].HeaderText = "DA" + unit;
                    dgvCaliData.Columns[2 + (colIndex) + (j * 6) + 3].HeaderText = "AD Diff." + unit;
                    dgvCaliData.Columns[2 + (colIndex) + (j * 6) + 4].HeaderText = "DA Diff." + unit;
                    dgvCaliData.Columns[2 + (colIndex) + (j * 6) + 5].HeaderText = "FB Diff." + unit;
                }
                colIndex += max * 6;
            }

            dgvCaliData.VirtualMode = true;
            data = new object[dgvCaliData.RowCount, dgvCaliData.ColumnCount];

            data[0, 0] = "Min.";
            data[1, 0] = "Max.";
            data[2, 0] = "Avg.";
            data[3, 0] = "Stdev.";
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                data[4 + i, 0] = (i + 1).ToString();
                data[4 + i, 1] = ((i / 8) + 1).ToString("D2") + "_" + ((i % 8) + 1).ToString("D2");
            }

            //dgvCaliData.ResumeLayout();
        }


        private void CalibrationInfoControl_Load(object sender, EventArgs e)
        {
            cbCaliDataSel.SelectedIndex = 0;
            cbCaliState.SelectedIndex = 1;
            timerRealData.Enabled = true;
        }

        public void BoxSel_Function(int col, int row, bool boxviewcontrolCall, int page)
        {
            //bscRealTimeBoxSet.cbLevel.SelectedIndex = row;
            //bscRealTimeBoxSet.cbTower.SelectedIndex = col;

            this.col = col;
            this.row = row;
            boxsel_flag = true;
            this.boxviewCall = boxviewcontrolCall;
            boxSetCaliCtrl_Click(null, null);
        }

        private void boxSetCaliCtrl_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            togManualOpen.Checked = GlobalClass.Chamber[boxsel].MaintCaliManual;
            this.col = GlobalClass.Chamber[boxsel].bay;
            this.row = GlobalClass.Chamber[boxsel].floor;
            bscRealTimeBoxSet.cbLevel.SelectedIndex = this.row -1;
            bscRealTimeBoxSet.cbTower.SelectedIndex = this.col -1;
            cbCaliDataSel_SelectedIndexChanged(null, null); // 24.09.19 calibration 진행 box들 중 다른 box 변경 시 이전 box 데이터 남는 현상 수정, test 필요 - yth 
        }

        
        struct cali_front_info
        {
            public double setting_min;
            public double AD_min;
            public double DA_min;
            public double ADDiff_min;
            public double DADiff_min;
            public double FBDiff_min;

            public double setting_max;
            public double AD_max;
            public double DA_max;
            public double ADDiff_max;
            public double DADiff_max;
            public double FBDiff_max;

            public double setting_sum;
            public double AD_sum;
            public double DA_sum;
            public double ADDiff_sum;
            public double DADiff_sum;
            public double FBDiff_sum;
            public int avg_count;
            public int channelWidth;

            public double sumOfSquares_ad;
            public double sumOfSquares_da;
            public double sumOfSquares_diff_ad;
            public double sumOfSquares_diff_da;
            public double sumOfSquares_diff_fb;
        }

        private void CalculateMinMaxAvgStdev(CALRet[] calret, bool[] cell_select)
        {

            int select = cbCaliDataSel.SelectedIndex;
            int select_state = cbCaliState.SelectedIndex; // 0:before, 1: after

            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel >= 0)
            {
                var chamber = GlobalClass.Chamber[boxsel];
                CALRet[] cal_before_ret = chamber.Box.cal_before_ret;
                CALRet[] cal_after_ret = chamber.Box.cal_after_ret;
            }


            //CALResultHead caliHead = frm.MasterCaliHeadData(boxsel);
            string decVolt = "F2";
            string dec = "F2";
            string unit = "(mA)";
            int index = 0;
            int row_cnt = dgvCaliData.Rows.Count;
            //dgvCaliData.VirtualMode = true;
            
            var front_info = new cali_front_info[3 * GlobalClass.MAX_CAL_VOLT_CALI_POINT];  // 캘 포인트 최대 = 30, Range = 전압 1개, 전류 기준 최대 3개이므로 30 * 3 = 90 (24.08.05)

            for(int ad_index=0; ad_index < front_info.Length; ad_index++)
            {
                front_info[ad_index].setting_min = 999999;
                front_info[ad_index].AD_min = 999999;
                front_info[ad_index].DA_min = 999999;
                front_info[ad_index].ADDiff_min = 999999;
                front_info[ad_index].DADiff_min = 999999;
                front_info[ad_index].FBDiff_min = 999999;

                front_info[ad_index].setting_max = 0;
                front_info[ad_index].AD_max = 0;
                front_info[ad_index].DA_max = 0;
                front_info[ad_index].ADDiff_max = 0;
                front_info[ad_index].DADiff_max = 0;
                front_info[ad_index].FBDiff_max = 0;

                front_info[ad_index].setting_sum = 0;
                front_info[ad_index].AD_sum = 0;
                front_info[ad_index].DA_sum = 0;
                front_info[ad_index].ADDiff_sum = 0;
                front_info[ad_index].DADiff_sum = 0;
                front_info[ad_index].FBDiff_sum = 0;
                front_info[ad_index].avg_count = 0;


                front_info[ad_index].sumOfSquares_ad=0;
                front_info[ad_index].sumOfSquares_da = 0;
                front_info[ad_index].sumOfSquares_diff_ad = 0;
                front_info[ad_index].sumOfSquares_diff_da = 0;
                front_info[ad_index].sumOfSquares_diff_fb = 0;
                front_info[ad_index].channelWidth = 1;
                if (select == 1 && select_state == 0) front_info[ad_index].channelWidth = GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT * 6;
                else if (select == 1 && select_state == 1) front_info[ad_index].channelWidth = GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT * 6;
                else if (select == 2 && select_state == 0) front_info[ad_index].channelWidth = GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT * 6;
                else if (select == 2 && select_state == 1) front_info[ad_index].channelWidth = GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT * 6;
            }
            
            if (calret != null)
            {
                //else if (select == 0 && select_state == 0) channelWidth = GlobalClass.MAX_CAL_VOLT_CALI_POINT * 6;
                //else if (select == 0 && select_state == 1) channelWidth = GlobalClass.MAX_CAL_VOLT_CHECK_POINT * 6;

                CALCheck[] cal_check = null;

                for (int i = 0; i < calret.Length; i++)
                {
                    if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.NONE) continue;

                    if (select == 0) // Current - charge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                    {
                        cal_check = new CALCheck[1];
                        cal_check[0] = calret[i].volt;
                    }
                    else if (select == 1) // Current - charge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                    {
                        cal_check = calret[i].current_charge;
                    }
                    else // Current - discharge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                    {
                        cal_check = calret[i].current_discharge;       // discharge로 바꿔야함
                    }
                    #region min max avg stdev
                    int ad_index = 0;

                    for (int j = 0; j < cal_check.Length; j++)
                    {
                        for (int k = 0; k < cal_check[j].ad_cnt; k++)
                        {
                            if (k < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT)
                            {
                                int cindex;
                                if (j == 0) cindex = 2 + (k * 6);
                                else if (j == 1) cindex = front_info[ad_index].channelWidth + (2 + (k * 6));
                                else cindex = (2 * front_info[ad_index].channelWidth) + (2 + (k * 6));

                                /*
                                setting_min = 999999;
                                AD_min = 999999;
                                DA_min = 999999;
                                ADDiff_min = 999999;
                                DADiff_min = 999999;
                                FBDiff_min = 999999;

                                setting_max = 0;
                                AD_max = 0;
                                DA_max = 0;
                                ADDiff_max = 0;
                                DADiff_max = 0;
                                FBDiff_max = 0;

                                setting_sum = 0;
                                AD_sum = 0;
                                DA_sum = 0;
                                ADDiff_sum = 0;
                                DADiff_sum = 0;
                                FBDiff_sum = 0;
                                avg_count = 1;
                                */

                                if (cell_select[i])
                                {   // Min
                                    front_info[ad_index].setting_min = Math.Min(front_info[ad_index].setting_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex].Value));
                                    front_info[ad_index].AD_min = Math.Min(front_info[ad_index].AD_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 1].Value));
                                    front_info[ad_index].DA_min = Math.Min(front_info[ad_index].DA_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 2].Value));
                                    front_info[ad_index].DA_min = Math.Min(front_info[ad_index].DA_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 2].Value));
                                    front_info[ad_index].ADDiff_min = Math.Min(front_info[ad_index].ADDiff_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 3].Value));
                                    front_info[ad_index].DADiff_min = Math.Min(front_info[ad_index].DADiff_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 4].Value));
                                    front_info[ad_index].DADiff_min = Math.Min(front_info[ad_index].DADiff_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 4].Value));
                                    front_info[ad_index].FBDiff_min = Math.Min(front_info[ad_index].FBDiff_min, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 5].Value));
                                    // Max
                                    front_info[ad_index].setting_max = Math.Max(front_info[ad_index].setting_max, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex].Value));
                                    front_info[ad_index].AD_max = Math.Max(front_info[ad_index].AD_max, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 1].Value));
                                    front_info[ad_index].DA_max = Math.Max(front_info[ad_index].DA_max, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 2].Value));
                                    front_info[ad_index].ADDiff_max = Math.Max(front_info[ad_index].ADDiff_max, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 3].Value));
                                    front_info[ad_index].DADiff_max = Math.Max(front_info[ad_index].DADiff_max, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 4].Value));
                                    front_info[ad_index].FBDiff_max = Math.Max(front_info[ad_index].FBDiff_max, Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 5].Value));
                                    // Avg
                                    front_info[ad_index].setting_sum += Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex].Value);
                                    front_info[ad_index].AD_sum += Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 1].Value);
                                    front_info[ad_index].DA_sum += Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 2].Value);
                                    front_info[ad_index].ADDiff_sum += Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 3].Value);
                                    front_info[ad_index].DADiff_sum += Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 4].Value);
                                    front_info[ad_index].FBDiff_sum += Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 5].Value);
                                    // Stdev

                                    front_info[ad_index].avg_count++;
                                    double setting_avg = front_info[ad_index].setting_sum / front_info[ad_index].avg_count;
                                    double AD_avg = front_info[ad_index].AD_sum / front_info[ad_index].avg_count;
                                    double DA_avg = front_info[ad_index].DA_sum / front_info[ad_index].avg_count;
                                    double ADDiff_avg = front_info[ad_index].ADDiff_sum / front_info[ad_index].avg_count;
                                    double DADiff_avg = front_info[ad_index].DADiff_sum / front_info[ad_index].avg_count;
                                    double FBDiff_avg = front_info[ad_index].FBDiff_sum / front_info[ad_index].avg_count;
                                    front_info[ad_index].sumOfSquares_ad += (float)Math.Pow(Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 1].Value) - AD_avg, 2);
                                    front_info[ad_index].sumOfSquares_da += (float)Math.Pow(Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 2].Value) - DA_avg, 2);
                                    front_info[ad_index].sumOfSquares_diff_ad += (float)Math.Pow(Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 3].Value) - ADDiff_avg, 2);
                                    front_info[ad_index].sumOfSquares_diff_da += (float)Math.Pow(Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 4].Value) - DADiff_avg, 2);
                                    front_info[ad_index].sumOfSquares_diff_fb += (float)Math.Pow(Convert.ToDouble(dgvCaliData.Rows[4 + i].Cells[cindex + 5].Value) - FBDiff_avg, 2);
                                    


                                    ad_index++;
                                }
                            }
                        }
                    }
                }

                if (select == 0) // Current - charge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                {
                    cal_check = new CALCheck[1];
                    cal_check[0] = calret[0].volt;
                }
                else if (select == 1) // Current - charge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                {
                    cal_check = calret[0].current_charge;
                }
                else // Current - discharge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                {
                    cal_check = calret[0].current_discharge;       // discharge로 바꿔야함
                }

                int ad_show_index = 0;
                for (int j = 0; j < cal_check.Length; j++)
                {
                    for (int k = 0; k < cal_check[j].ad_cnt; k++)
                    {
                        if (k < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT)
                        {
                            int cindex;
                            if (j == 0) cindex = 2 + (k * 6);
                            else if (j == 1) cindex = front_info[ad_show_index].channelWidth + (2 + (k * 6));
                            else cindex = (2 * front_info[ad_show_index].channelWidth) + (2 + (k * 6));

                            //if (cell_select[i])
                            {
                                //data[0, cindex] = (calret[int] [StartChannel].volt.set[j] / 10.0).ToString("F2"); // 세팅값 가져와서 바로 넣어야함 24.08.02
                                //data[0, cindex] = front_info[ad_show_index].setting_min.ToString(decCurr);
                                data[0, cindex] = cal_check[j].set[k].ToString(dec);
                                data[0, cindex + 1] = front_info[ad_show_index].AD_min.ToString(dec);
                                data[0, cindex + 2] = front_info[ad_show_index].DA_min.ToString(dec);
                                data[0, cindex + 3] = front_info[ad_show_index].ADDiff_min.ToString(dec);
                                data[0, cindex + 4] = front_info[ad_show_index].DADiff_min.ToString(dec);
                                data[0, cindex + 5] = front_info[ad_show_index].FBDiff_min.ToString(dec);

                                data[1, cindex] = cal_check[j].set[k].ToString(dec);
                                data[1, cindex + 1] = front_info[ad_show_index].AD_max.ToString(dec);
                                data[1, cindex + 2] = front_info[ad_show_index].DA_max.ToString(dec);
                                data[1, cindex + 3] = front_info[ad_show_index].ADDiff_max.ToString(dec);
                                data[1, cindex + 4] = front_info[ad_show_index].DADiff_max.ToString(dec);
                                data[1, cindex + 5] = front_info[ad_show_index].FBDiff_max.ToString(dec);

                                double variance_ad = front_info[ad_show_index].sumOfSquares_ad / front_info[ad_show_index].avg_count;
                                double variance_da = front_info[ad_show_index].sumOfSquares_da / front_info[ad_show_index].avg_count;
                                double variance_diff_ad = front_info[ad_show_index].sumOfSquares_diff_ad / front_info[ad_show_index].avg_count;
                                double variance_diff_da = front_info[ad_show_index].sumOfSquares_diff_da / front_info[ad_show_index].avg_count;
                                double variance_diff_fb = front_info[ad_show_index].sumOfSquares_diff_fb / front_info[ad_show_index].avg_count;

                                double setting_avg = front_info[ad_show_index].setting_sum / front_info[ad_show_index].avg_count;
                                double AD_avg = front_info[ad_show_index].AD_sum / front_info[ad_show_index].avg_count;
                                double DA_avg = front_info[ad_show_index].DA_sum / front_info[ad_show_index].avg_count;
                                double ADDiff_avg = front_info[ad_show_index].ADDiff_sum / front_info[ad_show_index].avg_count;
                                double DADiff_avg = front_info[ad_show_index].DADiff_sum / front_info[ad_show_index].avg_count;
                                double FBDiff_avg = front_info[ad_show_index].FBDiff_sum / front_info[ad_show_index].avg_count;

                                data[2, cindex] = cal_check[j].set[k].ToString(dec);
                                data[2, cindex + 1] = AD_avg.ToString(dec);
                                data[2, cindex + 2] = DA_avg.ToString(dec);
                                data[2, cindex + 3] = ADDiff_avg.ToString(dec);
                                data[2, cindex + 4] = DADiff_avg.ToString(dec);
                                data[2, cindex + 5] = FBDiff_avg.ToString(dec);

                                data[3, cindex + 1] = Math.Sqrt(Math.Abs(variance_ad)).ToString(dec);
                                data[3, cindex + 2] = Math.Sqrt(Math.Abs(variance_da)).ToString(dec);
                                data[3, cindex + 3] = Math.Sqrt(Math.Abs(variance_diff_ad)).ToString(dec);
                                data[3, cindex + 4] = Math.Sqrt(Math.Abs(variance_diff_da)).ToString(dec);
                                data[3, cindex + 5] = Math.Sqrt(Math.Abs(variance_diff_fb)).ToString(dec);
                                ad_show_index++;
                            }
                        }
                    }
                }
            }
            #endregion
        }

        int cal_old_channel = 0;
        int select_old = 0;
        CALDatas[] MinMaxAvgStdev = new CALDatas[GlobalClass.MAX_CHANNEL];
        bool isInitOk = false;
        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            
            if (lbCaliProcess.Text == "Running") btnClear.Enabled = false;
            else btnClear.Enabled = true;

            {
#if true
                #region cali data

                //lbOperationJig
                //lbOperationTray

                int select = cbCaliDataSel.SelectedIndex;
                int select_state = cbCaliState.SelectedIndex; // 0:before, 1: after
                dgvCaliData.SuspendLayout();

                
                string decVolt = "F2";
                string decCurr = "F2";
                string unit = "(mA)";
                int index = 0;
                int row_cnt = dgvCaliData.Rows.Count;

                int boxsel = GlobalClass.GetChamberIndex();
                if (boxsel < 0) return;
                //dgvCaliData.VirtualMode = true;
                var chamber = GlobalClass.Chamber[boxsel];
                bool runningCh = chamber.MaintCaliRunScreen;

                //timeb calitime = chamber.Box.mnt.cal_time; 

                if (boxsel >= 0)
                {

                    //lbCaliMode.Text = GlobalClass.Current_Mode_List[(int)chamber.Status.unit_mode];
                    //object _currentstate = (CURRENT_STATE)Enum.ToObject(typeof(CURRENT_STATE), chamber.Box.mnt.state);  // 24.07.30 SBC STATE로 변경
                    //lbCaliMode.Text = _currentstate.ToString();

                    // 24.09.19 mode color 추가 - yth
                    if (chamber.Status.key_mode == KEY_MODE.LOCAL)
                    {
                        lbCaliMode.Text = KEY_MODE.LOCAL.ToString();
                        lbCaliMode.BackColor = GlobalClass.Current_Mode_Color_List[(int)KEY_MODE.LOCAL];
                        lbCaliMode2.BackColor = GlobalClass.Current_Mode_Color_List[(int)KEY_MODE.LOCAL];
                    }
                    else
                    {
                        lbCaliMode.Text = chamber.Status.unit_mode.ToString();
                        lbCaliMode.BackColor = GlobalClass.Current_Mode_Color_List[(int)chamber.Status.unit_mode];
                        lbCaliMode2.BackColor = GlobalClass.Current_Mode_Color_List[(int)chamber.Status.unit_mode];
                    }

                    if (chamber.Status.unit_mode==EnumClass.UNIT_MODE.MANUAL)
                    {
                        //if (chamber.sbc_connected) lbCaliStatus.Text = Enum.ToObject(typeof(CURRENT_STATE), chamber.Box.mnt.state).ToString();
                        if (chamber.sbc_connected) lbCaliStatus.Text = CURRENT_STATE.STOPPED.ToString();
                        else lbCaliStatus.Text = "Disconnect";
                    }
                    else
                    {
                        if (chamber.sbc_connected) lbCaliStatus.Text = Enum.ToObject(typeof(CURRENT_STATE), chamber.Status.current_state).ToString();
                        else lbCaliStatus.Text = "Disconnect";
                    }

                    switch (chamber.Status.current_state)
                    {
                        case GlobalClass.CURRENT_STATE.COMPLETE:
                        case GlobalClass.CURRENT_STATE.STOPPED:
                        case GlobalClass.CURRENT_STATE.IDLE:
                            lbCaliStatus.BackColor = GlobalClass.COLOR_PACKML_BLUE;
                            lbCaliStatus2.BackColor = GlobalClass.COLOR_PACKML_BLUE;
                            break;
                        case GlobalClass.CURRENT_STATE.HELD:
                        case GlobalClass.CURRENT_STATE.ABORTED:
                            lbCaliStatus.BackColor = GlobalClass.COLOR_PACKML_RED;
                            lbCaliStatus2.BackColor = GlobalClass.COLOR_PACKML_RED;
                            break;
                        case GlobalClass.CURRENT_STATE.EXECUTE:
                            lbCaliStatus.BackColor = GlobalClass.COLOR_PACKML_GREEN;
                            lbCaliStatus2.BackColor = GlobalClass.COLOR_PACKML_GREEN;
                            break;
                        case GlobalClass.CURRENT_STATE.SUSPENDED:
                            lbCaliStatus.BackColor = GlobalClass.COLOR_PACKML_ORANGE;
                            lbCaliStatus2.BackColor = GlobalClass.COLOR_PACKML_ORANGE;
                            break;
                        default:
                            lbCaliStatus.BackColor = GlobalClass.COLOR_EMPTY;
                            lbCaliStatus2.BackColor = GlobalClass.COLOR_EMPTY;
                            break;
                    }
                    if (chamber.Status.unit_mode == EnumClass.UNIT_MODE.MANUAL)
                    {
                        if (chamber.sbc_connected)
                        {
                            lbCaliStatus.BackColor = GlobalClass.COLOR_PACKML_BLUE;
                            lbCaliStatus2.BackColor = GlobalClass.COLOR_PACKML_BLUE;
                        }
                        else 
                        {
                            lbCaliStatus.BackColor = GlobalClass.COLOR_EMPTY;
                            lbCaliStatus2.BackColor = GlobalClass.COLOR_EMPTY;
                        }
                    }

                        if (chamber.Plc.PLC_Input.pre.TrayDetectIn && chamber.Plc.PLC_Input.pre.TrayDetectOut) lbOperationTray.Text = "Empty";
                    else lbOperationTray.Text = "Tray In";

                    if (chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Center1 && chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Center2
                        && chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Inlet1 && chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Inlet2 && chamber.Plc.PLC_Input.pre.TrayAlignCylBwd_Outlet) lbOperationJig.Text = "Open";
                    else lbOperationJig.Text = "Close";


                }
                if (!apply_enable) btnApplyCali.Enabled = btnNotApplyCali.Enabled = chamber.CaliEnd;
                else btnApplyCali.Enabled = true;
                if (boxsel >= 0)
                {

                    CALRet[] calret = null;
                    if (select_state == 0) //before
                        calret = chamber.Box.cal_before_ret;
                    else if (select_state == 1)//after
                        calret = chamber.Box.cal_after_ret;

                    bool[] cell_select = chamber.GetCellSelect();

                    int ch = GlobalClass.Chamber[boxsel].Box.cal_head.ch;
                    if (cal_old_channel != ch)
                    {
                        if (cal_old_channel >= 0) dgvCaliData.Rows[4 + cal_old_channel].Cells[0].Style.BackColor = Color.White;
                        cal_old_channel = ch;

                        // 24.09.19 Screen to running Channel 추가, On : 현재 진행중인 Cali channel focus - yth
                        if (runningCh)
                        {
                            // focus move
                            dgvCaliData.CurrentCell = dgvCaliData.Rows[ch + 4].Cells[0];
                            // Optionally, you can also scroll to the desired row
                            dgvCaliData.FirstDisplayedScrollingRowIndex = ch + 4;
                        }
                    }

                    if (select_old != select)
                    {
                        if (select_old == 0 && select == 1)
                        {
                            DgvColumnCreate(1, false);
                            select_old = 1;
                        }
                        else if (select_old == 0 && select == 2)
                        {
                            DgvColumnCreate(2, false);
                            select_old = 2;
                        }
                    }

                    dgvCaliData.Rows[4 + ch].Cells[0].Style.BackColor = Color.LightBlue;

                    if (calret != null)
                    {

                        double setting_min = 999999;
                        double AD_min = 999999;
                        double DA_min = 999999;
                        double ADDiff_min = 999999;
                        double DADiff_min = 999999;
                        double FBDiff_min = 999999;

                        double setting_max = 0;
                        double AD_max = 0;
                        double DA_max = 0;
                        double ADDiff_max = 0;
                        double DADiff_max = 0;
                        double FBDiff_max = 0;

                        double setting_sum = 0;
                        double AD_sum = 0;
                        double DA_sum = 0;
                        double ADDiff_sum = 0;
                        double DADiff_sum = 0;
                        double FBDiff_sum = 0;
                        int avg_count = 1;

                        double sumOfSquares_ad = 0, sumOfSquares_da = 0;
                        double sumOfSquares_diff_ad = 0, sumOfSquares_diff_da = 0, sumOfSquares_diff_fb = 0;

                        CALCheck[] cal_check = null;
                        for (int i = 0; i < calret.Length; i++)
                        {
                            if (select == 1) // Current - charge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                            {
                                int channelWidth = GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT * 6;
                                cal_check = calret[i].current_charge;
                                // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                                for (int j = 0; j < cal_check.Length; j++)
                                {
                                    for (int k = 0; k < cal_check[j].ad_cnt; k++)
                                    {
                                        if (k < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT)
                                        {
                                            int checkRangeIndex;
                                            int cindex;
                                            if (j == 0)
                                            {
                                                cindex = 2 + (k * 6);
                                                checkRangeIndex = 0;
                                            }
                                            else if (j == 1)
                                            {
                                                cindex = channelWidth + (2 + (k * 6));
                                                checkRangeIndex = 1;
                                            }
                                            else
                                            {
                                                cindex = (2 * channelWidth) + (2 + (k * 6));
                                                checkRangeIndex = 2;
                                            }
                                            double AD_DIFF = (int)(cal_check[j].ad[k] / 10.0) - (int)(cal_check[j].set[k] / 10.0);
                                            double DA_DIFF = (int)(cal_check[j].da[k] / 10.0) - (int)(cal_check[j].set[k] / 10.0);
                                            double FB_DIFF = Math.Abs((int)cal_check[j].da[k] - (int)cal_check[j].ad[k]) / 10.0;

                                            data[4 + i, cindex] = ((int)cal_check[j].set[k] / 10.0).ToString(decCurr);
                                            data[4 + i, cindex + 1] = ((int)cal_check[j].ad[k] / 10.0).ToString(decCurr);
                                            data[4 + i, cindex + 2] = ((int)cal_check[j].da[k] / 10.0).ToString(decCurr);
                                            data[4 + i, cindex + 3] = AD_DIFF.ToString(decCurr);
                                            data[4 + i, cindex + 4] = DA_DIFF.ToString(decCurr);
                                            data[4 + i, cindex + 5] = FB_DIFF.ToString(decCurr);
                                            //Trace.WriteLine($"data row:{4 + i},col:{cindex}, value :{(cal_check[j].set[k] / 10.0)}");
                                            if (Math.Abs(AD_DIFF) > Program.calSetting.rangeCurr[checkRangeIndex].rangeAD / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 3].Style.BackColor = Color.Red;   // 24.08.09 김상규 선임님 요청 - SBC에서 차이값 소수점 떼고 보내서 UI에서 오차가 발생하는 문제로 에러 표시 조건을 DIFF값 초과에서 이상>=으로 변경
                                            else dgvCaliData.Rows[4 + i].Cells[cindex + 3].Style.BackColor = Color.White;

                                            if (Math.Abs(DA_DIFF) > Program.calSetting.rangeCurr[checkRangeIndex].rangeDA / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 4].Style.BackColor = Color.Red;
                                            else dgvCaliData.Rows[4 + i].Cells[cindex + 4].Style.BackColor = Color.White;

                                            if (FB_DIFF > Program.calSetting.rangeCurr[checkRangeIndex].rangeFB / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 5].Style.BackColor = Color.Red;
                                            else dgvCaliData.Rows[4 + i].Cells[cindex + 5].Style.BackColor = Color.White;


                                            if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.SUCCESS)
                                            {
                                                for (int n = cindex; n <= cindex + 5; n++)
                                                {
                                                    if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.Lime;
                                                    //dgvCaliData.Columns[n].Visible = true;
                                                }
                                            }
                                            else if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.FAIL)
                                            {
                                                for (int q = cindex; q <= cindex + 5; q++)
                                                {
                                                    if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.Red;
                                                    //dgvCaliData.Columns[q].Visible = true;
                                                }
                                            }
                                            else if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.NONE)
                                            {
                                                for (int q = cindex; q <= cindex + 5; q++)
                                                {
                                                    if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.White;
                                                    //dgvCaliData.Columns[q].Visible = true;
                                                }
                                            }

                                        }
                                    }
                                }

                                for (int j = 0; j < cal_check.Length; j++)
                                {
                                    if (cal_check[j].ad_cnt > 0)
                                    {
                                        int disableWidth = channelWidth - cal_check[j].ad_cnt * 6;
                                        int Disable_index;
                                        if (j == 0) Disable_index = 2 + (cal_check[j].ad_cnt * 6);
                                        else if (j == 1) Disable_index = channelWidth + (2 + (cal_check[j].ad_cnt * 6));
                                        else Disable_index = (2 * channelWidth) + (2 + (cal_check[j].ad_cnt * 6));

                                        for (int m = Disable_index; m < (channelWidth * (j + 1)) + 2; m++)
                                        {
                                            //if (m < 2 + GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT * GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT)   // 인덱스 오류 방지
                                            dgvCaliData.Columns[m].Visible = false;
                                        }
                                    }
                                }
                            }

                            else if (select == 2) // Current - discharge ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                            {
                                int channelWidth = GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT * 6;
                                cal_check = calret[i].current_discharge;

                                for (int j = 0; j < cal_check.Length; j++)
                                {
                                    for (int k = 0; k < cal_check[j].ad_cnt; k++)
                                    {
                                        if (k < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT)
                                        {
                                            int cindex;
                                            int checkRangeIndex;

                                            if (j == 0)
                                            {
                                                cindex = 2 + (k * 6);
                                                checkRangeIndex = 0;
                                            }
                                            else if (j == 1)
                                            {
                                                cindex = channelWidth + (2 + (k * 6));
                                                checkRangeIndex = 1;
                                            }
                                            else
                                            {
                                                cindex = (2 * channelWidth) + (2 + (k * 6));
                                                checkRangeIndex = 2;
                                            }
                                            double AD_DIFF = ((int)cal_check[j].ad[k] / 10.0) - ((int)cal_check[j].set[k] / 10.0);
                                            double DA_DIFF = ((int)cal_check[j].da[k] / 10.0) - ((int)cal_check[j].set[k] / 10.0);
                                            double FB_DIFF = Math.Abs((int)cal_check[j].da[k] - (int)cal_check[j].ad[k]) / 10.0;

                                            data[4 + i, cindex] = ((int)cal_check[j].set[k] / 10.0).ToString(decCurr);
                                            data[4 + i, cindex + 1] = ((int)cal_check[j].ad[k] / 10.0).ToString(decCurr);
                                            data[4 + i, cindex + 2] = ((int)cal_check[j].da[k] / 10.0).ToString(decCurr);
                                            data[4 + i, cindex + 3] = AD_DIFF.ToString(decCurr);
                                            data[4 + i, cindex + 4] = DA_DIFF.ToString(decCurr);
                                            data[4 + i, cindex + 5] = FB_DIFF.ToString(decCurr);

                                            if (Math.Abs(AD_DIFF) > Program.calSetting.rangeCurr[checkRangeIndex].rangeAD / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 3].Style.BackColor = Color.Red;
                                            else dgvCaliData.Rows[4 + i].Cells[cindex + 3].Style.BackColor = Color.White;

                                            if (Math.Abs(DA_DIFF) > Program.calSetting.rangeCurr[checkRangeIndex].rangeDA / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 4].Style.BackColor = Color.Red;
                                            else dgvCaliData.Rows[4 + i].Cells[cindex + 4].Style.BackColor = Color.White;

                                            if (FB_DIFF > Program.calSetting.rangeCurr[checkRangeIndex].rangeFB / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 5].Style.BackColor = Color.Red;
                                            else dgvCaliData.Rows[4 + i].Cells[cindex + 5].Style.BackColor = Color.White;

                                            if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.SUCCESS)
                                            {
                                                for (int n = cindex; n <= cindex + 5; n++)
                                                {
                                                    if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.Lime;
                                                    //dgvCaliData.Columns[n].Visible = true;
                                                }
                                            }
                                            else if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.FAIL)
                                            {
                                                for (int q = cindex; q <= cindex + 5; q++)
                                                {
                                                    if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.Red;
                                                    //dgvCaliData.Columns[q].Visible = true;
                                                }
                                            }
                                            else if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.NONE)
                                            {
                                                for (int q = cindex; q <= cindex + 5; q++)
                                                {
                                                    if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.White;
                                                    //dgvCaliData.Columns[q].Visible = true;
                                                }
                                            }
                                        }
                                    }
                                }
                                for (int j = 0; j < cal_check.Length; j++)
                                {
                                    if (cal_check[j].ad_cnt > 0)
                                    {
                                        int disableWidth = channelWidth - cal_check[j].ad_cnt * 6;
                                        int Disable_index;
                                        if (j == 0) Disable_index = 2 + (cal_check[j].ad_cnt * 6);
                                        else if (j == 1) Disable_index = channelWidth + (2 + (cal_check[j].ad_cnt * 6));
                                        else Disable_index = (2 * channelWidth) + (2 + (cal_check[j].ad_cnt * 6));

                                        for (int m = Disable_index; m < (channelWidth * (j + 1)) + 2; m++)
                                        {
                                            dgvCaliData.Columns[m].Visible = false;
                                        }
                                    }
                                }
                            }

                            else    // Volt ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ
                            {
                                select_old = 0;
                                cal_check = new CALCheck[1];
                                cal_check[0] = calret[i].volt;


                                for (int j = 0; j < cal_check.Length; j++)
                                {

                                    //cal_check[j].ad_cnt = 1;
                                    for (int k = 0; k < cal_check[j].ad_cnt; k++)
                                    {
                                        int cindex = 2 + (k * 6);
                                        int checkRangeIndex = 0;

                                        double AD_DIFF = ((int)cal_check[j].ad[k] / 10.0) - ((int)cal_check[j].set[k] / 10.0);
                                        double DA_DIFF = ((int)cal_check[j].da[k] / 10.0) - ((int)cal_check[j].set[k] / 10.0);
                                        double FB_DIFF = Math.Abs((int)cal_check[j].da[k] - (int)cal_check[j].ad[k]) / 10.0;

                                        data[4 + i, cindex] = ((int)cal_check[j].set[k] / 10.0).ToString(decCurr);
                                        data[4 + i, cindex + 1] = ((int)cal_check[j].ad[k] / 10.0).ToString(decCurr);
                                        data[4 + i, cindex + 2] = ((int)cal_check[j].da[k] / 10.0).ToString(decCurr);
                                        data[4 + i, cindex + 3] = AD_DIFF.ToString(decCurr);
                                        data[4 + i, cindex + 4] = DA_DIFF.ToString(decCurr);
                                        data[4 + i, cindex + 5] = FB_DIFF.ToString(decCurr);

                                        if (Math.Abs(AD_DIFF) > Program.calSetting.rangeVolt[checkRangeIndex].rangeAD / 10.0)
                                            dgvCaliData.Rows[4 + i].Cells[cindex + 3].Style.BackColor = Color.Red;
                                        else dgvCaliData.Rows[4 + i].Cells[cindex + 3].Style.BackColor = Color.White;

                                        if (Math.Abs(DA_DIFF) > Program.calSetting.rangeVolt[checkRangeIndex].rangeDA / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 4].Style.BackColor = Color.Red;
                                        else dgvCaliData.Rows[4 + i].Cells[cindex + 4].Style.BackColor = Color.White;

                                        if (FB_DIFF > Program.calSetting.rangeVolt[checkRangeIndex].rangeFB / 10.0) dgvCaliData.Rows[4 + i].Cells[cindex + 5].Style.BackColor = Color.Red;
                                        else dgvCaliData.Rows[4 + i].Cells[cindex + 5].Style.BackColor = Color.White;

                                        if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.SUCCESS)
                                        {
                                            for (int n = cindex; n <= cindex + 5; n++)
                                            {
                                                if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.Lime;
                                            }
                                        }
                                        else if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.FAIL)
                                        {
                                            for (int q = cindex; q <= cindex + 5; q++)
                                            {
                                                if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.Red;
                                            }
                                        }
                                        else if (calret[i].success == (byte)EnumClass.CALI_CHANNEL_STATE.NONE)
                                        {
                                            for (int q = cindex; q <= cindex + 5; q++)
                                            {
                                                if (i != ch) dgvCaliData.Rows[4 + i].Cells[0].Style.BackColor = Color.White;
                                            }
                                        }
                                    }

                                }
                                for (int j = 0; j < cal_check.Length; j++)
                                {
                                    if (cal_check[j].ad_cnt > 0)
                                    {
                                        int max = GlobalClass.MAX_CAL_VOLT_CHECK_POINT;
                                        for (int p = cal_check[j].ad_cnt; p < max; p++)
                                        {
                                            int Disable_index = 2 + (p * 6);
                                            for (int m = Disable_index; m <= Disable_index + 5; m++)
                                            {
                                                if (dgvCaliData.Columns[m] != null) dgvCaliData.Columns[m].Visible = false;
                                            }

                                        }
                                    }
                                }
                            }
                        }
                        CalculateMinMaxAvgStdev(calret, cell_select);
                        if (Program.calSetting.ch != "-1")  // 1. 마지막 채널 X, PACKML 컴플리트로 봐야함   2. check after cali 때만 enable 하게 추가하기. 20240723
                        {
                            string[] _lastchannel = Program.calSetting.ch.Split(',');
                            int LastChannel = Convert.ToInt32(_lastchannel.GetValue(_lastchannel.Length - 2));
                            //if (calret[LastChannel - 1].success == 1 && calret[LastChannel - 1].volt.ad != null && chamber.Box.mnt.state == (byte)CURRENT_STATE.HELD)
                            //if (chamber.CaliCtrlOption == (int)ControlOption.CaliStart_Cal_Check && chamber.Box.mnt.state == (byte)CURRENT_STATE.COMPLETE && Program.calSetting.controlOption == (int)ControlOption.CaliStart_Cal_Check)  // 20240724 Check After Cali, 챔버 상태 Comolete 일때만 caliend true로 설정
                            if (chamber.Box.mnt.state == (byte)CURRENT_STATE.COMPLETE && chamber.CaliCtrlOption == (int)ControlOption.CaliStart_Cal_Check)  // 20240724 Check After Cali, 챔버 상태 Comolete 일때만 caliend true로 설정
                            {
                                chamber.CaliEnd = true;
                                chamber.CaliRunning = false;
                                lbCaliProcess.Text = "End";
                            }

                            if(chamber.CaliEnd && !chamber.CaliRunning && lbCaliProcess.Text == "End") // 끝났을 때
                            {
                                if (calret[LastChannel - 1].success == (byte)EnumClass.CALI_CHANNEL_STATE.SUCCESS) dgvCaliData.Rows[4 + ch].Cells[0].Style.BackColor = Color.Lime;  //24.08.09 sbc에서 complete 주면 무조건 마지막채널 초록색으로 표시하던 버그 수정, success에 따라 색 변경하게 수정
                                else if (calret[LastChannel - 1].success == (byte)EnumClass.CALI_CHANNEL_STATE.FAIL) dgvCaliData.Rows[4 + ch].Cells[0].Style.BackColor = Color.Red;
                                else dgvCaliData.Rows[4 + ch].Cells[0].Style.BackColor = Color.Yellow; // sbc에서 complete 줬는데도 마지막 채널 success값 None일 때(들어올 일 없음)
                            }
                        }
                        if (!chamber.CaliRunning && chamber.CaliEnd)
                            lbCaliProcess.Text = "End";
                        else if (chamber.CaliRunning && !chamber.CaliEnd) lbCaliProcess.Text = "Running";
                        else lbCaliProcess.Text = "-";


                        lbCaliProcessCh.Text = (ch + 1).ToString();
                        cal_check = null;


                    }


                    #endregion
#endif
                }
                //dgvCaliData.VirtualMode = false;
                dgvCaliData.ResumeLayout();
                dgvCaliData.Invalidate();

            }
            timerRealData.Enabled = true;
        }

        private void btnSetErrorRange_Click(object sender, EventArgs e)
        {
            frmSetErrorRange ser = new frmSetErrorRange();
            ser.StartPosition = FormStartPosition.CenterScreen;
            ser.ShowDialog();
            ser.Dispose();
            ser = null;
        }

        private void btnSetPoint_Click(object sender, EventArgs e)
        {
            _refreshScreen = false;
            frmSetPoint spt = new frmSetPoint();
            spt.StartPosition = FormStartPosition.CenterScreen;
            spt.ShowDialog();
            bool changeCheck = spt.ChangeCheck();
            spt.Dispose();
            spt = null;

            // setting point 변경
            if (changeCheck)
            {
                try
                {
                    cbCaliDataSel_SelectedIndexChanged(cbCaliDataSel, null);
                }
                finally
                {
                    _refreshScreen = true;
                }
            }
            else _refreshScreen = true;
        }

        private void btnOperate_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel < 0) return;
            var chamber = GlobalClass.Chamber[boxsel];
            int ch = chamber.Box.cal_head.ch;
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnStart):
                    {
                        if (boxsel >= 0) // error 메세지 추가, frm boxsel 지워야함 2024.06.03 
                        {
                            CalStartTime = DateTime.Now;
                            frmCalibrationStart cs = new frmCalibrationStart( boxsel, chamber.tray_id);
                            cs.StartPosition = FormStartPosition.CenterScreen;

                            DialogResult result = cs.ShowDialog();
                            if (result == DialogResult.OK)
                            {
                                if (Program.calSetting.controlOption == 4) GlobalClass.Chamber[boxsel].OperCommand(EnumClass.OPERATION_COMMAND.CAL_START_CALPCHECK);
                                else if (Program.calSetting.controlOption == 5) GlobalClass.Chamber[boxsel].OperCommand(EnumClass.OPERATION_COMMAND.CAL_START_CAL);
                                else if (Program.calSetting.controlOption == 6) GlobalClass.Chamber[boxsel].OperCommand(EnumClass.OPERATION_COMMAND.CAL_START_CHECK);
                                GlobalClass.Chamber[boxsel].CaliEnd = false;
                                GlobalClass.Chamber[boxsel].CaliRunning = true;
                                if (cbCaliState.SelectedIndex == 0) cbCaliState.SelectedIndex = 1;
                                else cbCaliDataSel_SelectedIndexChanged(cbCaliDataSel, null); // start, 정보 바뀐경우 최신화
                            }
                            cs.Dispose();
                            cs = null;
                            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                                dgvCaliData.Rows[i].Cells[0].Style.BackColor = Color.White;
                            cal_old_channel = -1;
                        }
                    }
                    break;
                case nameof(btnStop):
                    {
                        if (chamber.enable)
                        {
                            //if (chamber.sbc_client.Stop())
                            //{
                            //    GlobalFunctionClass.PopupSuccess("Calibration Stop Success");

                            //    GlobalClass.Chamber[boxsel].CaliEnd = true;
                            //    GlobalClass.Chamber[boxsel].CaliRunning = false;
                            //}
                            //else GlobalFunctionClass.PopupWarning("Calibration Stop Fail");
                        }
                        else GlobalFunctionClass.PopupWarning("Calibration Stop Fail");
                    }
                    break;
                case nameof(btnPlcCaliOn):
                case nameof(btnPlcCaliOff):
                    {
                    }
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            //Thread.Sleep(1000);
            //dgvCaliData.Rows.Clear();
            switch (cbCaliDataSel.SelectedIndex)
            {
                case 0:
                    DgvColumnCreate(0, false);
                    break;

                case 1:
                    DgvColumnCreate(1, false);
                    break;

                case 2:
                    DgvColumnCreate(2, false);
                    break;

            }
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel >= 0)
            {
                var chamber = GlobalClass.Chamber[boxsel];
#if true
                /*
                UInt32[] ad = new UInt32[30];
                Array.Clear(ad, 0, ad.Length);
                CALCheck[] Init = new CALCheck[3];
                Init = {
                    { 0, 0, 0, 0, 0 }, { 0, 0, 0, 0, 0 }, { 0, 0, 0, 0, 0 }
                };
                */

                if (cbCaliState.SelectedIndex == 0) // Before (Cali)
                {
                    Array.Clear(chamber.Box.cal_before_ret, 0, chamber.Box.cal_before_ret.Length);
                    chamber.Box.cal_before_ret = new CALRet[MAX_CAL_VOLT_CALI_POINT];
                    if (cbCaliDataSel.SelectedIndex == 0) // Volt
                    {
                        for (int i = 0; i < chamber.Box.cal_before_ret.Length; i++)
                        {
                            chamber.Box.cal_before_ret[i].success = 0;
                            for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                            {
                                chamber.Box.cal_before_ret[i].volt.ad[j] = 0;
                                chamber.Box.cal_before_ret[i].volt.ad_cnt = 0;
                                chamber.Box.cal_before_ret[i].volt.da[j] = 0;
                                chamber.Box.cal_before_ret[i].volt.da_cnt = 0;
                            }
                        }
                    }
                    else if (cbCaliDataSel.SelectedIndex == 1) // Curr Charge
                    {
                        for (int i = 0; i < chamber.Box.cal_before_ret.Length; i++)
                        {
                            chamber.Box.cal_before_ret[i].success = 0;
                            for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; j++)
                            {
                                for (int k = 0; k < 3; k++)
                                {
                                    chamber.Box.cal_before_ret[i].current_charge[k].ad[j] = 0;
                                    chamber.Box.cal_before_ret[i].current_charge[k].ad_cnt = 0;
                                    chamber.Box.cal_before_ret[i].current_charge[k].da[j] = 0;
                                    chamber.Box.cal_before_ret[i].current_charge[k].da_cnt = 0;
                                }
                            }
                        }
                    }
                    else if (cbCaliDataSel.SelectedIndex == 2) // Curr DisCharge
                    {
                        for (int i = 0; i < chamber.Box.cal_before_ret.Length; i++)
                        {
                            chamber.Box.cal_before_ret[i].success = 0;
                            for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                            {
                                for (int k = 0; k < 3; k++)
                                {
                                    chamber.Box.cal_before_ret[i].current_discharge[k].ad[j] = 0;
                                    chamber.Box.cal_before_ret[i].current_discharge[k].ad_cnt = 0;
                                    chamber.Box.cal_before_ret[i].current_discharge[k].da[j] = 0;
                                    chamber.Box.cal_before_ret[i].current_discharge[k].da_cnt = 0;
                                }
                            }
                        }
                    }
                }

                else if (cbCaliState.SelectedIndex == 1) // After (Check)
                {
                    //Array.Clear(chamber.Box.cal_after_ret, 0, chamber.Box.cal_after_ret.Length);
                    chamber.Box.cal_after_ret = new CALRet[MAX_CAL_VOLT_CALI_POINT];
                    if (cbCaliDataSel.SelectedIndex == 0) // Volt
                    {
                        for (int i = 0; i < chamber.Box.cal_after_ret.Length; i++)
                        {
                            chamber.Box.cal_after_ret[i].success = 0;
                            chamber.Box.cal_after_ret[i].current_charge = new CALCheck[3];
                            chamber.Box.cal_after_ret[i].current_discharge = new CALCheck[3];

                            for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                            {
                                chamber.Box.cal_after_ret[i].volt.ad[j] = 0;
                                chamber.Box.cal_after_ret[i].volt.ad_cnt = 1;
                                chamber.Box.cal_after_ret[i].volt.da[j] = 0;
                                chamber.Box.cal_after_ret[i].volt.da_cnt = 0;
                            }
                        }
                    }
                    else if (cbCaliDataSel.SelectedIndex == 1) // Curr Charge
                    {
                        for (int i = 0; i < chamber.Box.cal_after_ret.Length; i++)
                        {
                            chamber.Box.cal_after_ret[i].success = 0;
                            for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; j++)
                            {
                                for (int k = 0; k < 3; k++)
                                {
                                    chamber.Box.cal_after_ret[i].current_charge[k].ad[j] = 0;
                                    chamber.Box.cal_after_ret[i].current_charge[k].ad_cnt = 0;
                                    chamber.Box.cal_after_ret[i].current_charge[k].da[j] = 0;
                                    chamber.Box.cal_after_ret[i].current_charge[k].da_cnt = 0;
                                }
                            }
                        }
                    }
                    else if (cbCaliDataSel.SelectedIndex == 2) // Curr DisCharge
                    {
                        for (int i = 0; i < chamber.Box.cal_after_ret.Length; i++)
                        {
                            chamber.Box.cal_after_ret[i].success = 0;
                            for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                            {
                                for (int k = 0; k < 3; k++)
                                {
                                    chamber.Box.cal_after_ret[i].current_discharge[k].ad[j] = 0;
                                    chamber.Box.cal_after_ret[i].current_discharge[k].ad_cnt = 0;
                                    chamber.Box.cal_after_ret[i].current_discharge[k].da[j] = 0;
                                    chamber.Box.cal_after_ret[i].current_discharge[k].da_cnt = 0;
                                }
                            }
                        }
                    }
                }
            }
#endif
            timerRealData.Enabled = true;
        }

        private void btnCaliCsvSave_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            Button b = sender as Button;

            switch (b.Name)
            {
                case nameof(btnCaliCsvSave): // 다른이름 저장 탐색기 호출 후 - 파일 선택 시 해당 파일 경로에 저장
                    {
                        string path = string.Empty;
                        bool select = false;
                        bool ret = false;
                        bool msg = false;
                        string exception = string.Empty;
                        using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                        {
                            saveFileDialog.InitialDirectory = SettingInfoClass.LocalPath;
                            saveFileDialog.Filter = "CSV file (*.csv)|*.csv";
                            DialogResult result = saveFileDialog.ShowDialog();

                            if (result == DialogResult.OK)
                            {
                                select = true;
                                path = Path.Combine(Path.GetDirectoryName(saveFileDialog.FileName), saveFileDialog.FileName);
                                Console.WriteLine("선택한 파일 경로: " + path);
                            }
                        }

                        if (select) // save
                        {
                            if (boxsel >= 0)
                            {
                                ret = csvSave(boxsel, path, ref exception, ref msg);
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
                    break;
                case nameof(btnCaliCsvAllSave): // 폴더 선택시 연결된 box cali data 전부 저장
                    {
                        string selectedFilePath = SelectFolder();
                        if (!string.IsNullOrEmpty(selectedFilePath))
                        {
                            bool ret = false;
                            bool msg = false;
                            string exception = string.Empty;
                            string path = string.Empty;

                            for (int i = 0; i < SettingInfoClass.BoxCount; i++)
                            {
                                var chamber = GlobalClass.Chamber[i];
                                if (chamber.sbc_connected && chamber.enable && (chamber.sbc_client != null))
                                {
                                    path = selectedFilePath + "\\Stage" + chamber.bay.ToString("D1") + "_" + chamber.floor.ToString("D1") + ".csv";
                                    ret = csvSave(i, path, ref exception, ref msg);
                                }
                                else
                                {
                                    ret = true;
                                }

                                if (!ret) break;
                            }

                            if (ret) GlobalFunctionClass.PopupSuccess("All Stage CSV File Save Successful");
                            else GlobalFunctionClass.PopupWarning("All Stage CSV File Save!(" + exception + ")");
                        }
                        else
                        {
                            frmMessage fm = new frmMessage("CSV File Save Fail(No folder selected)");
                            fm.StartPosition = FormStartPosition.CenterScreen;
                            fm.ShowDialog();
                            fm.Dispose();
                            fm = null;
                        }
                    }
                    break;
            }
        }

        private string SelectFolder()
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                DialogResult result = folderDialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(folderDialog.SelectedPath))
                {
                    return folderDialog.SelectedPath;
                }
                return null;
            }
        }

        private bool csvSave(int boxindex, string path, ref string exception, ref bool msg)
        {
            string[] Cali_Channel = Program.calSetting.ch.Split(',');
            uint StartChannel = Convert.ToUInt32(Cali_Channel[0]);

            uint LastChannel;
            LastChannel = Convert.ToUInt32(Cali_Channel[Cali_Channel.Length - 2]);


            bool ret = false;
            bool afterDelCheck = false;
#if true
            var chamber = GlobalClass.Chamber[boxindex];
            CALRet[] cal_before_ret = chamber.Box.cal_before_ret;
            CALRet[] cal_after_ret = chamber.Box.cal_after_ret;
            #region before save
            // 24.04.23 cali data는 before cali로 저장, before check - x
            if (cal_before_ret[StartChannel].volt.ad != null)
            {
                FileStream fs = null;
                StreamWriter sw = null;
                Encoding ec = null;
                //try
                {
                    if (afterDelCheck && File.Exists(path)) File.Delete(path);

                    fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                    ec = new UTF8Encoding(false);
                    sw = new StreamWriter(fs, ec);
                    string writeColumn = string.Empty;
                    writeColumn = "before Calibration Data";
                    sw.WriteLine(writeColumn);
                    fs.Seek(0, SeekOrigin.End);

                    bool result = true;
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {
                        for (int t = 0; t < GlobalClass.MAX_CAL_CURR_RANGE_COUNT; t++)
                        {
                            if (cal_before_ret[t].success == 0) result &= false;   // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 다시 보기 2024.06.13
                        }
                    }

                    writeColumn = "ChamberFBS," + chamber.fbs + ",Result," + (result ? "Pass," : "Fail,")
                         + "StartTime," + CalStartTime.ToString("yyyy-MM-dd-HH:mm:ss") + ",EndTime," + chamber.Box.end_cal_time.ToString("yyyy-MM-dd-HH:mm:ss"); ;    // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 다시 보기 2024.06.13
                    sw.WriteLine(writeColumn);
                    fs.Seek(0, SeekOrigin.End);

                    writeColumn = string.Empty;
                    writeColumn = "Channel";
                    writeColumn += ",Result";
                    for (int i = 0; i < cal_before_ret[StartChannel].volt.ad_cnt; i++)
                    {
                        writeColumn += ",Volt_Setting#1-" + (i + 1).ToString();
                        writeColumn += ",Volt_AD(mV)";
                        writeColumn += ",Volt_DA(mV)";
                        writeColumn += ",Volt_AD Diff.(mV)";
                        writeColumn += ",Volt_DA Diff.(mV)";
                        writeColumn += ",Volt_FB Diff.(mV)";
                    }
                    for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; i++)
                    {
                        for (int j = 0; j < cal_before_ret[StartChannel].current_charge[i].ad_cnt; j++) // 인덱스 수정해야함 2024.06.14
                        {
                            writeColumn += ",Charge_Curr_Setting#" + (i + 1).ToString() + "-" + (j + 1).ToString();
                            writeColumn += ",Charge_Curr_AD(mA)";
                            writeColumn += ",Charge_Curr_DA(mA)";
                            writeColumn += ",Charge_Curr_AD Diff.(mA)";
                            writeColumn += ",Charge_Curr_DA Diff.(mA)";
                            writeColumn += ",Charge_Curr_FB Diff.(mA)";
                        }
                    }
                    for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; i++)
                    {
                        for (int j = 0; j < cal_before_ret[StartChannel].current_discharge[i].ad_cnt; j++)
                        {
                            writeColumn += ",DisCharge_Curr_Setting#" + (i + 1).ToString() + "-" + (j + 1).ToString();
                            writeColumn += ",DisCharge_Curr_AD(mA)";
                            writeColumn += ",DisCharge_Curr_DA(mA)";
                            writeColumn += ",DisCharge_Curr_AD Diff.(mA)";
                            writeColumn += ",DisCharge_Curr_DA Diff.(mA)";
                            writeColumn += ",DisCharge_Curr_FB Diff.(mA)";
                        }
                    }
                    sw.WriteLine(writeColumn);
                    fs.Seek(0, SeekOrigin.End);
                    string writeData = string.Empty;
                    int index = 0;
#if true


                    // 2024.06.18 (2차원배열 3(volt,charge,discharge) , 3 * 30 (3 : GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT), (30 : GlobalClass.MAX_CAL_VOLT_CALI_POINT), 30은 volt, charge, discharge cali point가 모두 똑같다는 가정 하에 썼음(여쭤보기)
                    Cal_Ad_Da_Diff[,] before_diff = new Cal_Ad_Da_Diff[3, GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT * GlobalClass.MAX_CAL_VOLT_CALI_POINT]; // 1차원 0 : volt, 1 : curr_charge, 2 : curr_discharge   |||  2차원 
                    Array.Clear(before_diff, 0, before_diff.Length);
                    double min = 10000000, max = 0, avg_cnt = 0, sum_ad = 0, sum_da = 0, stdev = 0;     // 비교용 디폴트 값
                    int type_index;

                    // volt min max avg stdev 계산
                    for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                    {
                        for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                        {
                            var volt = cal_before_ret[k].volt;

                            type_index = 0;
                            if (volt.ad_cnt > 0)
                            {
                                if (min > volt.ad[j]) before_diff[type_index, j].min_ad = volt.ad[j];
                                if (min > volt.da[j]) before_diff[type_index, j].min_da = volt.da[j];
                                if (max < volt.ad[j]) before_diff[type_index, j].max_ad = volt.ad[j];
                                if (max < volt.da[j]) before_diff[type_index, j].max_da = volt.da[j];

                                before_diff[type_index, j].sum_ad += volt.ad[j];
                                before_diff[type_index, j].sum_da += volt.da[j];
                                before_diff[type_index, j].avg_cnt++;
                                before_diff[type_index, j].avg_ad = before_diff[type_index, j].sum_ad / before_diff[type_index, j].avg_cnt;
                                before_diff[type_index, j].avg_da = before_diff[type_index, j].sum_da / before_diff[type_index, j].avg_cnt;
                            }
                            for (int m = 0; m < 3; m++)
                            {
                                type_index = 1;
                                var charge = cal_before_ret[k].current_charge[m];
                                if (charge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    if (min > charge.ad[j]) before_diff[type_index, sub_index].min_ad = charge.ad[j];
                                    if (min > charge.da[j]) before_diff[type_index, sub_index].min_da = charge.da[j];
                                    if (max < charge.ad[j]) before_diff[type_index, sub_index].max_ad = charge.ad[j];
                                    if (max < charge.da[j]) before_diff[type_index, sub_index].max_da = charge.da[j];
                                    before_diff[type_index, sub_index].sum_ad += charge.ad[j];
                                    before_diff[type_index, sub_index].sum_da += charge.da[j];
                                    before_diff[type_index, sub_index].avg_cnt++;
                                    before_diff[type_index, sub_index].avg_ad = before_diff[type_index, sub_index].sum_ad / before_diff[type_index, sub_index].avg_cnt;
                                    before_diff[type_index, sub_index].avg_da = before_diff[type_index, sub_index].sum_da / before_diff[type_index, sub_index].avg_cnt;
                                }

                                type_index = 2;
                                var discharge = cal_before_ret[k].current_discharge[m];
                                if (discharge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    if (min > discharge.ad[j]) before_diff[type_index, sub_index].min_ad = discharge.ad[j];
                                    if (min > discharge.da[j]) before_diff[type_index, sub_index].min_da = discharge.da[j];
                                    if (max < discharge.ad[j]) before_diff[type_index, sub_index].max_ad = discharge.ad[j];
                                    if (max < discharge.da[j]) before_diff[type_index, sub_index].max_da = discharge.da[j];
                                    before_diff[type_index, sub_index].sum_ad += discharge.ad[j];
                                    before_diff[type_index, sub_index].sum_da += discharge.da[j];
                                    before_diff[type_index, sub_index].avg_cnt++;
                                    before_diff[type_index, sub_index].avg_ad = before_diff[type_index, sub_index].sum_ad / before_diff[type_index, sub_index].avg_cnt;
                                    before_diff[type_index, sub_index].avg_da = before_diff[type_index, sub_index].sum_da / before_diff[type_index, sub_index].avg_cnt;
                                }
                            }
                        }


                        // 표준편차 계산 시작
                        for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                        {
                            type_index = 0;
                            var volt = cal_before_ret[k].volt;
                            if (volt.ad_cnt > 0)
                            {
                                before_diff[type_index, j].deviation_ad += Math.Pow(volt.ad[j] - before_diff[type_index, j].avg_ad, 2);   // ad편차
                                before_diff[type_index, j].deviation_da += Math.Pow(volt.da[j] - before_diff[type_index, j].avg_da, 2);   // da편차
                            }
                            for (int m = 0; m < 3; m++)
                            {
                                type_index = 1;
                                var charge = cal_before_ret[k].current_charge[m];
                                if (charge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    before_diff[type_index, sub_index].deviation_ad += Math.Pow(charge.ad[j] - before_diff[type_index, sub_index].avg_ad, 2);   // ad편차
                                    before_diff[type_index, sub_index].deviation_da += Math.Pow(charge.da[j] - before_diff[type_index, sub_index].avg_da, 2);   // da편차
                                }
                                type_index = 2;
                                var discharge = cal_before_ret[k].current_discharge[m];
                                if (discharge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    before_diff[type_index, sub_index].deviation_ad += Math.Pow(discharge.ad[j] - before_diff[type_index, sub_index].avg_ad, 2);   // ad편차
                                    before_diff[type_index, sub_index].deviation_da += Math.Pow(discharge.da[j] - before_diff[type_index, sub_index].avg_da, 2);   // da편차
                                }
                            }
                        }
                        if (before_diff[0, j].deviation_ad > 0)
                            before_diff[0, j].stdev_ad = before_diff[0, j].deviation_ad / before_diff[0, j].avg_cnt;
                        if (before_diff[0, j].deviation_da > 0)
                            before_diff[0, j].stdev_da = before_diff[0, j].deviation_da / before_diff[0, j].avg_cnt;

                        for (int m = 0; m < 3; m++)
                        {
                            int sub_index = j + (m * 30);
                            if (before_diff[1, sub_index].deviation_ad > 0)
                                before_diff[1, sub_index].stdev_ad = before_diff[1, sub_index].deviation_ad / before_diff[1, sub_index].avg_cnt;
                            if (before_diff[1, sub_index].deviation_da > 0)
                                before_diff[1, sub_index].stdev_da = before_diff[1, sub_index].deviation_da / before_diff[1, sub_index].avg_cnt;
                            if (before_diff[2, sub_index].deviation_ad > 0)
                                before_diff[2, sub_index].stdev_ad = before_diff[2, sub_index].deviation_ad / before_diff[2, sub_index].avg_cnt;
                            if (before_diff[2, sub_index].deviation_da > 0)
                                before_diff[2, sub_index].stdev_da = before_diff[2, sub_index].deviation_da / before_diff[2, sub_index].avg_cnt;
                        }
                    }

                    for (int j = 0; j < cal_before_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Min.";
                        writeData += "," + (cal_before_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].min_ad / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].min_da / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].min_ad - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].min_da - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((before_diff[0, j].min_da - before_diff[0, j].min_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_before_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString("F2");
                            writeData += "," + (before_diff[1, sub_index].min_ad / 10.0).ToString("F2");
                            writeData += "," + (before_diff[1, sub_index].min_da / 10.0).ToString("F2");
                            writeData += "," + ((before_diff[1, sub_index].min_ad - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + ((before_diff[1, sub_index].min_da - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + Math.Abs((before_diff[1, sub_index].min_da - before_diff[1, sub_index].min_ad) / 10.0).ToString("F2");
                        }

                        for (int j = 0; j < cal_before_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString("F2");
                            writeData += "," + (before_diff[2, sub_index].min_ad / 10.0).ToString("F2");
                            writeData += "," + (before_diff[2, sub_index].min_da / 10.0).ToString("F2");
                            writeData += "," + ((before_diff[2, sub_index].min_ad - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + ((before_diff[2, sub_index].min_da - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + Math.Abs((before_diff[2, sub_index].min_da - before_diff[2, sub_index].min_ad) / 10.0).ToString("F2");
                        }
                    }

                    sw.WriteLine(writeData);

                    // max
                    for (int j = 0; j < cal_before_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Max.";
                        writeData += "," + (cal_before_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].max_ad / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].max_da / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].max_ad - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].max_da - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((before_diff[0, j].max_da - before_diff[0, j].max_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_before_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString();
                            writeData += "," + (before_diff[1, sub_index].max_ad / 10.0).ToString();
                            writeData += "," + (before_diff[1, sub_index].max_da / 10.0).ToString();
                            writeData += "," + ((before_diff[1, sub_index].max_ad - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((before_diff[1, sub_index].max_da - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((before_diff[1, sub_index].max_da - before_diff[1, sub_index].max_ad) / 10.0).ToString();
                        }

                        for (int j = 0; j < cal_before_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString();
                            writeData += "," + (before_diff[2, sub_index].max_ad / 10.0).ToString();
                            writeData += "," + (before_diff[2, sub_index].max_da / 10.0).ToString();
                            writeData += "," + ((before_diff[2, sub_index].max_ad - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((before_diff[2, sub_index].max_da - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((before_diff[2, sub_index].max_da - before_diff[2, sub_index].max_ad) / 10.0).ToString();
                        }
                    }

                    sw.WriteLine(writeData);

                    // avg
                    for (int j = 0; j < cal_before_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Avg.";
                        writeData += "," + (cal_before_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].avg_ad / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].avg_da / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].avg_ad - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].avg_da - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((before_diff[0, j].avg_da - before_diff[0, j].avg_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_before_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString();
                            writeData += "," + (before_diff[1, sub_index].avg_ad / 10.0).ToString();
                            writeData += "," + (before_diff[1, sub_index].avg_da / 10.0).ToString();
                            writeData += "," + ((before_diff[1, sub_index].avg_ad - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((before_diff[1, sub_index].avg_da - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((before_diff[1, sub_index].avg_da - before_diff[1, sub_index].avg_ad) / 10.0).ToString();
                        }

                        for (int j = 0; j < cal_before_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString();
                            writeData += "," + (before_diff[2, sub_index].avg_ad / 10.0).ToString();
                            writeData += "," + (before_diff[2, sub_index].avg_da / 10.0).ToString();
                            writeData += "," + ((before_diff[2, sub_index].avg_ad - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((before_diff[2, sub_index].avg_da - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((before_diff[2, sub_index].avg_da - before_diff[2, sub_index].avg_ad) / 10.0).ToString();
                        }
                    }

                    sw.WriteLine(writeData);

                    // stdev
                    for (int j = 0; j < cal_before_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Stdev";
                        writeData += "," + (cal_before_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].stdev_ad / 10.0).ToString("F2");
                        writeData += "," + (before_diff[0, j].stdev_da / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].stdev_ad - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((before_diff[0, j].stdev_da - cal_before_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((before_diff[0, j].stdev_da - before_diff[0, j].stdev_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_before_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString();
                            writeData += "," + (before_diff[1, sub_index].stdev_ad / 10.0).ToString();
                            writeData += "," + (before_diff[1, sub_index].stdev_da / 10.0).ToString();
                            writeData += "," + ((before_diff[1, sub_index].stdev_ad - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((before_diff[1, sub_index].stdev_da - cal_before_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((before_diff[1, sub_index].stdev_da - before_diff[1, sub_index].stdev_ad) / 10.0).ToString();
                        }

                        for (int j = 0; j < cal_before_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_before_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString();
                            writeData += "," + (before_diff[2, sub_index].stdev_ad / 10.0).ToString();
                            writeData += "," + (before_diff[2, sub_index].stdev_da / 10.0).ToString();
                            writeData += "," + ((before_diff[2, sub_index].stdev_ad - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((before_diff[2, sub_index].stdev_da - cal_before_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((before_diff[2, sub_index].stdev_da - before_diff[2, sub_index].stdev_ad) / 10.0).ToString();
                        }
                    }

                    // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ cal csv 처리 min max avg stdev
#endif
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)   // 72채널 값 표시 before
                    {
                        int q = GlobalClass.MAX_CAL_VOLT_CHECK_POINT;
                        for (int j = 0; j < cal_before_ret[i].volt.ad_cnt; j++)
                        {
                            if (j == 0)
                            {
                                sw.WriteLine(writeData);
                                writeData = (i + 1).ToString();
                                writeData += "," + cal_before_ret[i].success.ToString();
                            }
                            writeData += "," + ((int)cal_before_ret[i].volt.set[j] / 10.0).ToString();
                            writeData += "," + ((int)cal_before_ret[i].volt.ad[j] / 10.0).ToString();
                            writeData += "," + ((int)cal_before_ret[i].volt.da[j] / 10.0).ToString();
                            writeData += "," + ((int)(cal_before_ret[i].volt.ad[j] - (int)cal_before_ret[i].volt.set[j]) / 10.0).ToString();
                            writeData += "," + ((int)(cal_before_ret[i].volt.da[j] - (int)cal_before_ret[i].volt.set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs(((int)cal_before_ret[i].volt.da[j] - (int)cal_before_ret[i].volt.ad[j]) / 10.0).ToString();

                        }

                        for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; j++)   // ad_cnt로 바꿔야 할 듯? 2024.06.13
                        {
                            //if (j == 0) index = 0;
                            //else if (j > 0) index += cal_before_ret[i].current_charge[j].ad_cnt;

                            for (int k = 0; k < cal_before_ret[i].current_charge[j].ad_cnt; k++)
                            {
                                //int sel = index + k;
                                writeData += "," + ((int)cal_before_ret[i].current_charge[j].set[k] / 10.0).ToString();
                                writeData += "," + ((int)cal_before_ret[i].current_charge[j].ad[k] / 10.0).ToString();
                                writeData += "," + ((int)cal_before_ret[i].current_charge[j].da[k] / 10.0).ToString();
                                writeData += "," + ((int)(cal_before_ret[i].current_charge[j].ad[k] - (int)cal_before_ret[i].current_charge[j].set[k]) / 10.0).ToString();
                                writeData += "," + ((int)(cal_before_ret[i].current_charge[j].da[k] - (int)cal_before_ret[i].current_charge[j].set[k]) / 10.0).ToString();
                                writeData += "," + Math.Abs(((int)cal_before_ret[i].current_charge[j].da[k] - (int)cal_before_ret[i].current_charge[j].ad[k]) / 10.0).ToString();
                            }
                        }

                        for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; j++)
                        {
                            if (j == 0) index = 0;
                            else if (j > 0) index += cal_before_ret[i].current_discharge[j].ad_cnt;

                            for (int k = 0; k < cal_before_ret[i].current_discharge[j].ad_cnt; k++)
                            {
                                int sel = index + k;
                                writeData += "," + ((int)cal_before_ret[i].current_discharge[j].set[k] / 10.0).ToString();
                                writeData += "," + ((int)cal_before_ret[i].current_discharge[j].ad[k] / 10.0).ToString();
                                writeData += "," + ((int)cal_before_ret[i].current_discharge[j].da[k] / 10.0).ToString();
                                writeData += "," + (((int)cal_before_ret[i].current_discharge[j].ad[k] - (int)cal_before_ret[i].current_discharge[j].set[k]) / 10.0).ToString();
                                writeData += "," + (((int)cal_before_ret[i].current_discharge[j].da[k] - (int)cal_before_ret[i].current_discharge[j].set[k]) / 10.0).ToString();
                                writeData += "," + Math.Abs(((int)cal_before_ret[i].current_discharge[j].da[k] - (int)cal_before_ret[i].current_discharge[j].ad[k]) / 10.0).ToString();
                            }
                        }
                    }
                    sw.WriteLine(writeData);
                    fs.Seek(0, SeekOrigin.End);
                    sw.Flush();
                    ret = true;
                }
                /*
                catch (IOException)
                {
                    ret = false;
                    msg = true;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                    Console.WriteLine("CalibrationInfoControl CSV_Create() Exception ex : " + ex.ToString());
                }
                finally*/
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
            else
            {
                ret &= false;
                exception = "No data";
            }
            #endregion

#if true
            #region After save
            // 24.04.23 cali data는 after cali로 저장, after check - x
            if (cal_after_ret[StartChannel].volt.ad != null)
            {
                FileStream fs = null;
                StreamWriter sw = null;
                Encoding ec = null;
                //try
                {
                    if (afterDelCheck && File.Exists(path)) File.Delete(path);

                    fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                    ec = new UTF8Encoding(false);
                    sw = new StreamWriter(fs, ec);
                    string writeColumn = string.Empty;
                    writeColumn = "After Calibration Data";
                    sw.WriteLine(writeColumn);
                    fs.Seek(0, SeekOrigin.End);

                    bool result = true;
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {
                        for (int t = 0; t < GlobalClass.MAX_CAL_CURR_RANGE_COUNT; t++)
                        {
                            if (cal_after_ret[t].success == 0) result &= false;   // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 다시 보기 2024.06.13
                        }
                    }

                    /*
                    if (!isFirstEndCalTime_Checked) // 24.08.01 CSV에 저장되는 ENDTIME은 중요하지 않고 REALTIME말고 로그? 쪽에서 뜨는 ENDTIME이 1초씩 다름. 첫번째 채널 ENDTIME으로 전부 똑같이 표시하도록 바꾸기로 협의 (김상규 선임님 요청)
                    {
                        first_end_cal_time = chamber.Box.end_cal_time;
                        isFirstEndCalTime_Checked = true;
                        writeColumn = "ChamberFBS," + chamber.fbs + ",Result," + (result ? "Pass," : "Fail,")
                                        + "StartTime," + CalStartTime.ToString("yyyy-MM-dd-HH:mm:ss") + ",EndTime," + chamber.Box.end_cal_time.ToString("yyyy-MM-dd-HH:mm:ss");
                    }
                    else // 첫번째 endtime 들어온 이후 나머지 채널들
                    {
                        writeColumn = "ChamberFBS," + chamber.fbs + ",Result," + (result ? "Pass," : "Fail,")
                                        + "StartTime," + CalStartTime.ToString("yyyy-MM-dd-HH:mm:ss") + ",EndTime," + first_end_cal_time.ToString("yyyy-MM-dd-HH:mm:ss");
                    }
                    */

                    writeColumn = "ChamberFBS," + chamber.fbs + ",Result," + (result ? "Pass," : "Fail,")
                                        + "StartTime," + CalStartTime.ToString("yyyy-MM-dd-HH:mm:ss") + ",EndTime," + chamber.Box.end_cal_time.ToString("yyyy-MM-dd-HH:mm:ss");

                    fs.Seek(0, SeekOrigin.End);

                    writeColumn = string.Empty;
                    writeColumn = "Channel";
                    writeColumn += ",Result";
                    for (int i = 0; i < cal_after_ret[StartChannel].volt.ad_cnt; i++)
                    {
                        writeColumn += ",Volt_Setting#1-" + (i + 1).ToString();
                        writeColumn += ",Volt_AD(mV)";
                        writeColumn += ",Volt_DA(mV)";
                        writeColumn += ",Volt_AD Diff.(mV)";
                        writeColumn += ",Volt_DA Diff.(mV)";
                        writeColumn += ",Volt_FB Diff.(mV)";
                    }
                    for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; i++)
                    {
                        for (int j = 0; j < cal_after_ret[StartChannel].current_charge[i].ad_cnt; j++) // 인덱스 수정해야함 2024.06.14
                        {
                            writeColumn += ",Charge_Curr_Setting#" + (i + 1).ToString() + "-" + (j + 1).ToString();
                            writeColumn += ",Charge_Curr_AD(mA)";
                            writeColumn += ",Charge_Curr_DA(mA)";
                            writeColumn += ",Charge_Curr_AD Diff.(mA)";
                            writeColumn += ",Charge_Curr_DA Diff.(mA)";
                            writeColumn += ",Charge_Curr_FB Diff.(mA)";
                        }
                    }
                    for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; i++)
                    {
                        for (int j = 0; j < cal_after_ret[StartChannel].current_discharge[i].ad_cnt; j++)
                        {
                            writeColumn += ",DisCharge_Curr_Setting#" + (i + 1).ToString() + "-" + (j + 1).ToString();
                            writeColumn += ",DisCharge_Curr_AD(mA)";
                            writeColumn += ",DisCharge_Curr_DA(mA)";
                            writeColumn += ",DisCharge_Curr_AD Diff.(mA)";
                            writeColumn += ",DisCharge_Curr_DA Diff.(mA)";
                            writeColumn += ",DisCharge_Curr_FB Diff.(mA)";
                        }
                    }
                    sw.WriteLine(writeColumn);
                    fs.Seek(0, SeekOrigin.End);
                    string writeData = string.Empty;
                    int index = 0;
#if true


                    // 2024.06.18 (2차원배열 3(volt,charge,discharge) , 3 * 30 (3 : GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT), (30 : GlobalClass.MAX_CAL_VOLT_CALI_POINT), 30은 volt, charge, discharge cali point가 모두 똑같다는 가정 하에 썼음(여쭤보기)
                    Cal_Ad_Da_Diff[,] after_diff = new Cal_Ad_Da_Diff[3, GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT * GlobalClass.MAX_CAL_VOLT_CALI_POINT]; // 1차원 0 : volt, 1 : curr_charge, 2 : curr_discharge   |||  2차원 
                    Array.Clear(after_diff, 0, after_diff.Length);
                    double min = 10000000, max = 0, avg_cnt = 0, sum_ad = 0, sum_da = 0, stdev = 0;     // 비교용 디폴트 값
                    int type_index;

                    // volt min max avg stdev 계산
                    for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                    {
                        for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                        {
                            var volt = cal_after_ret[k].volt;

                            type_index = 0;
                            if (volt.ad_cnt > 0)
                            {
                                if (min > volt.ad[j]) after_diff[type_index, j].min_ad = volt.ad[j];
                                if (min > volt.da[j]) after_diff[type_index, j].min_da = volt.da[j];
                                if (max < volt.da[j]) after_diff[type_index, j].max_ad = volt.ad[j];
                                if (max < volt.da[j]) after_diff[type_index, j].max_da = volt.da[j];

                                after_diff[type_index, j].sum_ad += volt.ad[j];
                                after_diff[type_index, j].sum_da += volt.da[j];
                                after_diff[type_index, j].avg_cnt++;
                                after_diff[type_index, j].avg_ad = after_diff[type_index, j].sum_ad / after_diff[type_index, j].avg_cnt;
                                after_diff[type_index, j].avg_da = after_diff[type_index, j].sum_da / after_diff[type_index, j].avg_cnt;
                            }
                            for (int m = 0; m < 3; m++)
                            {
                                type_index = 1;
                                var charge = cal_after_ret[k].current_charge[m];
                                if (charge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    if (min > charge.ad[j]) after_diff[type_index, sub_index].min_ad = charge.ad[j];
                                    if (min > charge.da[j]) after_diff[type_index, sub_index].min_da = charge.da[j];
                                    if (max < charge.ad[j]) after_diff[type_index, sub_index].max_ad = charge.ad[j];
                                    if (max < charge.da[j]) after_diff[type_index, sub_index].max_da = charge.da[j];
                                    after_diff[type_index, sub_index].sum_ad += charge.ad[j];
                                    after_diff[type_index, sub_index].sum_da += charge.da[j];
                                    after_diff[type_index, sub_index].avg_cnt++;
                                    after_diff[type_index, sub_index].avg_ad = after_diff[type_index, sub_index].sum_ad / after_diff[type_index, sub_index].avg_cnt;
                                    after_diff[type_index, sub_index].avg_da = after_diff[type_index, sub_index].sum_da / after_diff[type_index, sub_index].avg_cnt;
                                }

                                type_index = 2;
                                var discharge = cal_after_ret[k].current_discharge[m];
                                if (discharge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    if (min > discharge.ad[j]) after_diff[type_index, sub_index].min_ad = discharge.ad[j];
                                    if (min > discharge.da[j]) after_diff[type_index, sub_index].min_da = discharge.da[j];
                                    if (max < discharge.ad[j]) after_diff[type_index, sub_index].max_ad = discharge.ad[j];
                                    if (max < discharge.da[j]) after_diff[type_index, sub_index].max_da = discharge.da[j];
                                    after_diff[type_index, sub_index].sum_ad += discharge.ad[j];
                                    after_diff[type_index, sub_index].sum_da += discharge.da[j];
                                    after_diff[type_index, sub_index].avg_cnt++;
                                    after_diff[type_index, sub_index].avg_ad = after_diff[type_index, sub_index].sum_ad / after_diff[type_index, sub_index].avg_cnt;
                                    after_diff[type_index, sub_index].avg_da = after_diff[type_index, sub_index].sum_da / after_diff[type_index, sub_index].avg_cnt;
                                }
                            }
                        }


                        // 표준편차 계산 시작
                        for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                        {
                            type_index = 0;
                            var volt = cal_after_ret[k].volt;
                            if (volt.ad_cnt > 0)
                            {
                                after_diff[type_index, j].deviation_ad += Math.Pow(volt.ad[j] - after_diff[type_index, j].avg_ad, 2);   // ad편차
                                after_diff[type_index, j].deviation_da += Math.Pow(volt.da[j] - after_diff[type_index, j].avg_da, 2);   // da편차
                            }
                            for (int m = 0; m < 3; m++)
                            {
                                type_index = 1;
                                var charge = cal_after_ret[k].current_charge[m];
                                if (charge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    after_diff[type_index, sub_index].deviation_ad += Math.Pow(charge.ad[j] - after_diff[type_index, sub_index].avg_ad, 2);   // ad편차
                                    after_diff[type_index, sub_index].deviation_da += Math.Pow(charge.da[j] - after_diff[type_index, sub_index].avg_da, 2);   // da편차
                                }
                                type_index = 2;
                                var discharge = cal_after_ret[k].current_discharge[m];
                                if (discharge.ad_cnt > 0)
                                {
                                    int sub_index = j + (m * 30);
                                    after_diff[type_index, sub_index].deviation_ad += Math.Pow(discharge.ad[j] - after_diff[type_index, sub_index].avg_ad, 2);   // ad편차
                                    after_diff[type_index, sub_index].deviation_da += Math.Pow(discharge.da[j] - after_diff[type_index, sub_index].avg_da, 2);   // da편차
                                }
                            }
                        }
                        if (after_diff[0, j].deviation_ad > 0)
                            after_diff[0, j].stdev_ad = after_diff[0, j].deviation_ad / after_diff[0, j].avg_cnt;
                        if (after_diff[0, j].deviation_da > 0)
                            after_diff[0, j].stdev_da = after_diff[0, j].deviation_da / after_diff[0, j].avg_cnt;

                        for (int m = 0; m < 3; m++)
                        {
                            int sub_index = j + (m * 30);
                            if (after_diff[1, sub_index].deviation_ad > 0)
                                after_diff[1, sub_index].stdev_ad = after_diff[1, sub_index].deviation_ad / after_diff[1, sub_index].avg_cnt;
                            if (after_diff[1, sub_index].deviation_da > 0)
                                after_diff[1, sub_index].stdev_da = after_diff[1, sub_index].deviation_da / after_diff[1, sub_index].avg_cnt;
                            if (after_diff[2, sub_index].deviation_ad > 0)
                                after_diff[2, sub_index].stdev_ad = after_diff[2, sub_index].deviation_ad / after_diff[2, sub_index].avg_cnt;
                            if (after_diff[2, sub_index].deviation_da > 0)
                                after_diff[2, sub_index].stdev_da = after_diff[2, sub_index].deviation_da / after_diff[2, sub_index].avg_cnt;
                        }
                    }

                    for (int j = 0; j < cal_after_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Min.";
                        writeData += "," + (cal_after_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].min_ad / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].min_da / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].min_ad - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].min_da - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((after_diff[0, j].min_da - after_diff[0, j].min_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_after_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString("F2");
                            writeData += "," + (after_diff[1, sub_index].min_ad / 10.0).ToString("F2");
                            writeData += "," + (after_diff[1, sub_index].min_da / 10.0).ToString("F2");
                            writeData += "," + ((after_diff[1, sub_index].min_ad - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + ((after_diff[1, sub_index].min_da - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + Math.Abs((after_diff[1, sub_index].min_da - after_diff[1, sub_index].min_ad) / 10.0).ToString("F2");
                        }

                        for (int j = 0; j < cal_after_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString("F2");
                            writeData += "," + (after_diff[2, sub_index].min_ad / 10.0).ToString("F2");
                            writeData += "," + (after_diff[2, sub_index].min_da / 10.0).ToString("F2");
                            writeData += "," + ((after_diff[2, sub_index].min_ad - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + ((after_diff[2, sub_index].min_da - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString("F2");
                            writeData += "," + Math.Abs((after_diff[2, sub_index].min_da - after_diff[2, sub_index].min_ad) / 10.0).ToString("F2");
                        }
                    }

                    sw.WriteLine(writeData);

                    // max
                    for (int j = 0; j < cal_after_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Max.";
                        writeData += "," + (cal_after_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].max_ad / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].max_da / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].max_ad - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].max_da - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((after_diff[0, j].max_da - after_diff[0, j].max_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_after_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString();
                            writeData += "," + (after_diff[1, sub_index].max_ad / 10.0).ToString();
                            writeData += "," + (after_diff[1, sub_index].max_da / 10.0).ToString();
                            writeData += "," + ((after_diff[1, sub_index].max_ad - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((after_diff[1, sub_index].max_da - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((after_diff[1, sub_index].max_da - after_diff[1, sub_index].max_ad) / 10.0).ToString();
                        }

                        for (int j = 0; j < cal_after_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString();
                            writeData += "," + (after_diff[2, sub_index].max_ad / 10.0).ToString();
                            writeData += "," + (after_diff[2, sub_index].max_da / 10.0).ToString();
                            writeData += "," + ((after_diff[2, sub_index].max_ad - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((after_diff[2, sub_index].max_da - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((after_diff[2, sub_index].max_da - after_diff[2, sub_index].max_ad) / 10.0).ToString();
                        }
                    }

                    sw.WriteLine(writeData);

                    // avg
                    for (int j = 0; j < cal_after_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Avg.";
                        writeData += "," + (cal_after_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].avg_ad / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].avg_da / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].avg_ad - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].avg_da - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((after_diff[0, j].avg_da - after_diff[0, j].avg_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_after_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString();
                            writeData += "," + (after_diff[1, sub_index].avg_ad / 10.0).ToString();
                            writeData += "," + (after_diff[1, sub_index].avg_da / 10.0).ToString();
                            writeData += "," + ((after_diff[1, sub_index].avg_ad - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((after_diff[1, sub_index].avg_da - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((after_diff[1, sub_index].avg_da - after_diff[1, sub_index].avg_ad) / 10.0).ToString();
                        }

                        for (int j = 0; j < cal_after_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString();
                            writeData += "," + (after_diff[2, sub_index].avg_ad / 10.0).ToString();
                            writeData += "," + (after_diff[2, sub_index].avg_da / 10.0).ToString();
                            writeData += "," + ((after_diff[2, sub_index].avg_ad - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((after_diff[2, sub_index].avg_da - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((after_diff[2, sub_index].avg_da - after_diff[2, sub_index].avg_ad) / 10.0).ToString();
                        }
                    }

                    sw.WriteLine(writeData);

                    // stdev
                    for (int j = 0; j < cal_after_ret[StartChannel].volt.ad_cnt; j++) // ch 0번 써도 되는지는 잘 모르겠음 2024.06.18 선택된 채널 첫번쨰를 쓰는게 좀 더 합리적일듯?. j는 ad_cnt 0 초과인 것만 하도록 해야함 2024.06.18
                    {
                        // volt
                        if (j == 0) writeData = ",Stdev";
                        writeData += "," + (cal_after_ret[StartChannel].volt.set[j] / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].stdev_ad / 10.0).ToString("F2");
                        writeData += "," + (after_diff[0, j].stdev_da / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].stdev_ad - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + ((after_diff[0, j].stdev_da - cal_after_ret[StartChannel].volt.set[j]) / 10.0).ToString("F2");
                        writeData += "," + Math.Abs((after_diff[0, j].stdev_da - after_diff[0, j].stdev_ad) / 10.0).ToString("F2"); // 다시 봐야함 fbdiff
                    }

                    for (int m = 0; m < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; m++)
                    {
                        for (int j = 0; j < cal_after_ret[StartChannel].current_charge[m].ad_cnt; j++)
                        {
                            // curr_charge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_charge[m].set[j] / 10.0).ToString();
                            writeData += "," + (after_diff[1, sub_index].stdev_ad / 10.0).ToString();
                            writeData += "," + (after_diff[1, sub_index].stdev_da / 10.0).ToString();
                            writeData += "," + ((after_diff[1, sub_index].stdev_ad - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((after_diff[1, sub_index].stdev_da - cal_after_ret[StartChannel].current_charge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((after_diff[1, sub_index].stdev_da - after_diff[1, sub_index].stdev_ad) / 10.0).ToString();
                        }

                        for (int j = 0; j < cal_after_ret[StartChannel].current_discharge[m].ad_cnt; j++)
                        {
                            // curr_discharge
                            int sub_index = j + (m * 30);
                            writeData += "," + (cal_after_ret[StartChannel].current_discharge[m].set[j] / 10.0).ToString();
                            writeData += "," + (after_diff[2, sub_index].stdev_ad / 10.0).ToString();
                            writeData += "," + (after_diff[2, sub_index].stdev_da / 10.0).ToString();
                            writeData += "," + ((after_diff[2, sub_index].stdev_ad - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + ((after_diff[2, sub_index].stdev_da - cal_after_ret[StartChannel].current_discharge[m].set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((after_diff[2, sub_index].stdev_da - after_diff[2, sub_index].stdev_ad) / 10.0).ToString();
                        }
                    }

                    // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ cal csv 처리 min max avg stdev
#endif
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)   // 72채널 값 표시 After
                    {
                        int q = GlobalClass.MAX_CAL_VOLT_CHECK_POINT;
                        for (int j = 0; j < cal_after_ret[i].volt.ad_cnt; j++)
                        {
                            if (j == 0)
                            {
                                sw.WriteLine(writeData);
                                writeData = (i + 1).ToString();
                                writeData += "," + cal_after_ret[i].success.ToString();
                            }
                            writeData += "," + (cal_after_ret[i].volt.set[j] / 10.0).ToString();
                            writeData += "," + (cal_after_ret[i].volt.ad[j] / 10.0).ToString();
                            writeData += "," + (cal_after_ret[i].volt.da[j] / 10.0).ToString();
                            writeData += "," + ((cal_after_ret[i].volt.ad[j] - cal_after_ret[i].volt.set[j]) / 10.0).ToString();
                            writeData += "," + ((cal_after_ret[i].volt.da[j] - cal_after_ret[i].volt.set[j]) / 10.0).ToString();
                            writeData += "," + Math.Abs((cal_after_ret[i].volt.da[j] - cal_after_ret[i].volt.ad[j]) / 10.0).ToString();

                        }

                        for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; j++)   // ad_cnt로 바꿔야 할 듯? 2024.06.13
                        {
                            for (int k = 0; k < cal_after_ret[i].current_charge[j].ad_cnt; k++)
                            {
                                //int sel = index + k;
                                writeData += "," + (cal_after_ret[i].current_charge[j].set[k] / 10.0).ToString();
                                writeData += "," + (cal_after_ret[i].current_charge[j].ad[k] / 10.0).ToString();
                                writeData += "," + (cal_after_ret[i].current_charge[j].da[k] / 10.0).ToString();
                                writeData += "," + ((cal_after_ret[i].current_charge[j].ad[k] - cal_after_ret[i].current_charge[j].set[k]) / 10.0).ToString();
                                writeData += "," + ((cal_after_ret[i].current_charge[j].da[k] - cal_after_ret[i].current_charge[j].set[k]) / 10.0).ToString();
                                writeData += "," + Math.Abs((cal_after_ret[i].current_charge[j].da[k] - cal_after_ret[i].current_charge[j].ad[k]) / 10.0).ToString();
                            }
                        }

                        for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_RANGE_COUNT; j++)
                        {
                            if (j == 0) index = 0;
                            else if (j > 0) index += cal_after_ret[i].current_discharge[j].ad_cnt;

                            for (int k = 0; k < cal_after_ret[i].current_discharge[j].ad_cnt; k++)
                            {
                                int sel = index + k;
                                writeData += "," + (cal_after_ret[i].current_discharge[j].set[k] / 10.0).ToString();
                                writeData += "," + (cal_after_ret[i].current_discharge[j].ad[k] / 10.0).ToString();
                                writeData += "," + (cal_after_ret[i].current_discharge[j].da[k] / 10.0).ToString();
                                writeData += "," + ((cal_after_ret[i].current_discharge[j].ad[k] - cal_after_ret[i].current_discharge[j].set[k]) / 10.0).ToString();
                                writeData += "," + ((cal_after_ret[i].current_discharge[j].da[k] - cal_after_ret[i].current_discharge[j].set[k]) / 10.0).ToString();
                                writeData += "," + Math.Abs((cal_after_ret[i].current_discharge[j].da[k] - cal_after_ret[i].current_discharge[j].ad[k]) / 10.0).ToString();
                            }
                        }
                    }
                    sw.WriteLine(writeData);
                    fs.Seek(0, SeekOrigin.End);
                    sw.Flush();
                    ret = true;
                }
                /*
                catch (IOException)
                {
                    ret = false;
                    msg = true;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                    Console.WriteLine("CalibrationInfoControl CSV_Create() Exception ex : " + ex.ToString());
                }
                finally*/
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
            else
            {
                ret &= false;
                exception = "No data";
            }
            #endregion
#endif
#endif
            return ret;
        }
        
        private void btnCaliApply_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            var chamber = GlobalClass.Chamber[boxsel];
            Button b = sender as Button;
            switch (b.Name)
            {
                case nameof(btnApplyCali):
                    {
                        if (boxsel >= 0)
                        {
                            if (chamber.sbc_connected)
                            {
                                string result_str = chamber.sbc_client.calibrationApply((int)CaliApply.Apply);
                                if (result_str.CompareTo("SUCCESS") == 0)
                                {
                                    // 24.04.16 apply 시점 csv save 추가
                                    string path = SettingInfoClass.CaliPath + "Stage" + chamber.bay.ToString("D1") + "_" + chamber.floor.ToString("D1") + "\\";
                                    if (!File.Exists(path)) GlobalFunctionClass.FolderCreate(path); // stage folder check - create
                                    path += DateTime.Now.ToString("yyyyMMdd") + "\\";
                                    if (!File.Exists(path)) GlobalFunctionClass.FolderCreate(path); // date folder check - create
                                    path += "ApplyCaliData_" + DateTime.Now.ToString("HHmmss") + ".csv";
                                    string exception_str = string.Empty;
                                    bool msg = false;
                                    //csvSave(boxsel, path, ref exception_str, ref msg);

                                    GlobalFunctionClass.PopupSuccess("Calibration Apply Success");
                                }
                                else GlobalFunctionClass.PopupWarning("Calibration Apply Fail(" + result_str + ")");
                            }
                        }
                        else GlobalFunctionClass.PopupWarning("Calibration Apply Fail");

                    }
                    break;
                case nameof(btnNotApplyCali):
                    {
                        if (boxsel >= 0)
                        {
                            if (GlobalClass.Chamber[boxsel].sbc_connected)
                            {
                                string result_str = GlobalClass.Chamber[boxsel].sbc_client.calibrationApply((int)CaliApply.NotApply);
                                if (result_str.CompareTo("SUCCESS") == 0) GlobalFunctionClass.PopupSuccess("Calibration Delete Success");
                                else GlobalFunctionClass.PopupWarning("Calibration Delete Fail(" + result_str + ")");
                            }
                        }
                        else GlobalFunctionClass.PopupWarning("Calibration Delete Fail");
                    }
                    break;
            }
        }

        private void cbCaliDataSel_SelectedIndexChanged(object sender, EventArgs e)
        {
            DgvColumnCreate(cbCaliDataSel.SelectedIndex, cbCaliState.SelectedIndex == 0 ? true : false);
            if (cbCaliDataSel.SelectedIndex == 0)
            {
                for (int q = 2; q < (2 + 6 * GlobalClass.MAX_CAL_VOLT_CALI_POINT) - 1; q++)
                {
                    dgvCaliData.Columns[q].Visible = true;
                }
            }
            else
            {
                for (int p = 2; p < (2 + 6 * GlobalClass.MAX_CAL_VOLT_CALI_POINT * 3) - 1; p++)
                {
                    dgvCaliData.Columns[p].Visible = true;
                }
            }
        }

        private void dgvCaliData_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
#if true
            //dgvCaliData.SuspendLayout();
            if (e.RowIndex == 4)
            {
                e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
            }

            if (e.RowIndex < 4 && e.ColumnIndex == 0)
            {
                e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            }
            else if (e.RowIndex < 4 && e.ColumnIndex == 1)
            {
                e.AdvancedBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
            }
            else if (e.ColumnIndex == 2)
            {
                e.AdvancedBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
            }

            if ((e.ColumnIndex > 2) && ((e.ColumnIndex - 2) % 6 == 0))
            {
                e.AdvancedBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
            }
            //dgvCaliData.ResumeLayout();
#endif
        }

        private void dgvCaliData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 4 && e.ColumnIndex == 1)
            {
                e.Value = "";
                e.FormattingApplied = true;
            }
        }

        private void btnJigOpen_Click(object sender, EventArgs e)
        {
            //Tray Down
            // 24.09.19 Jig Open 추가, Stopping 동일 동작 - yth
            // 24.09.19 기능 비활성화, PackML 사양과 맞지 않는 부분 존재
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;

            if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.STOP);
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            int boxsel = GlobalClass.GetChamberIndex();
            var chamber = GlobalClass.Chamber[boxsel];
            string folderPath = SettingInfoClass.CaliPath + "Stage" + chamber.bay.ToString("D1") + "_" + chamber.floor.ToString("D1") + "\\";
            if (Directory.Exists(folderPath))
            {
                Process.Start("explorer.exe", folderPath);
            }
            else
            {
                frmMessage fm = new frmMessage("Folder path does not exist.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            
        }

        private void dgvCaliData_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            // 24.07.22 Virtual mode 사용 - event 처리 부분
            e.Value = data[e.RowIndex, e.ColumnIndex];
        }

        private void togManualOpen_CheckedChanged(object sender, EventArgs e)
        {
            // 24.09.19 기능 비활성화, PackML 사양과 맞지 않는 부분 존재
            int boxsel = GlobalClass.GetChamberIndex();
            if(boxsel>=0)
            {
                GlobalClass.Chamber[boxsel].MaintCaliManual=togManualOpen.Checked;
            }
        }

        private void togRunCh_CheckedChanged(object sender, EventArgs e)
        {
            // 24.09.19 Screen to running Channel 추가, On : 현재 진행중인 Cali channel focus - yth
            int boxsel = GlobalClass.GetChamberIndex();
            if (boxsel >= 0)
            {
                GlobalClass.Chamber[boxsel].MaintCaliRunScreen = togRunCh.Checked;
            }
        }
        bool apply_enable = false;
        private void label13_Click(object sender, EventArgs e)
        {
            if (apply_enable) apply_enable = false;
            else apply_enable = true;
        }
    }
}
