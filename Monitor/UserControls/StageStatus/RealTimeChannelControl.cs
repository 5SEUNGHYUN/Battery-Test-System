using Monitor.form;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;

// test code
#if false // 23.11.09 PLC OPCUA
#else //23.11.09 PLC Modbus
#endif

namespace Monitor.UserControls.StageStatus
{
    public partial class RealTimeChannelControl : UserControl
    {

        private object[,] _real_time_data_ch1;
        private object[,] _real_time_data_ch2;
        private object[,] _real_time_data_ch3;
        private object[,] _real_time_data_ch4;
        public int row = 0;
        public int col = 0;
        private bool _refreshScreen = false;

        public bool RefreshScreen
        {
            get { return _refreshScreen; }
            set { _refreshScreen = value; }
        }

        Label[] lbSeqeunce = new Label[(int)GlobalClass.Sequence_Index.waitingTrayout + 1];
        #region SpecialColumnHeader
        private SpecialColumnHeader Result1Column1 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column2 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column3 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column4 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column5 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result1Column6 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);

        private SpecialColumnHeader Result2Column1 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column2 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column3 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column4 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column5 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result2Column6 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);

        private SpecialColumnHeader Result3Column1 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column2 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column3 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column4 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column5 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result3Column6 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);

        private SpecialColumnHeader Result4Column1 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column2 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column3 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column4 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column5 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        private SpecialColumnHeader Result4Column6 = new SpecialColumnHeader
            (GlobalClass.RealComboList, GlobalClass.resultDgvWidth);
        #endregion

        public RealTimeChannelControl()
        {
            InitializeComponent();
            GlobalFunctionClass.DoubleBuffered(dgvRealTimeCh1, true);
            GlobalFunctionClass.DoubleBuffered(dgvRealTimeCh2, true);
            GlobalFunctionClass.DoubleBuffered(dgvRealTimeCh3, true);
            GlobalFunctionClass.DoubleBuffered(dgvRealTimeCh4, true);
            GlobalFunctionClass.DoubleBuffered(tableLayoutPanel12, true);
            GlobalFunctionClass.DoubleBuffered(groupBox10, true);
            dgvRealTimeCh1.Rows.Clear();
            dgvRealTimeCh2.Rows.Clear();
            dgvRealTimeCh3.Rows.Clear();
            dgvRealTimeCh4.Rows.Clear();
            dgvRealTimeCh1.Rows.Add(GlobalClass.MAX_CHANNEL / 4);
            dgvRealTimeCh2.Rows.Add(GlobalClass.MAX_CHANNEL / 4);
            dgvRealTimeCh3.Rows.Add(GlobalClass.MAX_CHANNEL / 4);
            dgvRealTimeCh4.Rows.Add(GlobalClass.MAX_CHANNEL / 4);

            timerRealData.Enabled = true;

            dgvRealTimeCh1.Columns.Add(Result1Column1);
            dgvRealTimeCh1.Columns.Add(Result1Column2);
            dgvRealTimeCh1.Columns.Add(Result1Column3);
            dgvRealTimeCh1.Columns.Add(Result1Column4);
            dgvRealTimeCh1.Columns.Add(Result1Column5);
            dgvRealTimeCh1.Columns.Add(Result1Column6);
            dgvRealTimeCh1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh1.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvRealTimeCh2.Columns.Add(Result2Column1);
            dgvRealTimeCh2.Columns.Add(Result2Column2);
            dgvRealTimeCh2.Columns.Add(Result2Column3);
            dgvRealTimeCh2.Columns.Add(Result2Column4);
            dgvRealTimeCh2.Columns.Add(Result2Column5);
            dgvRealTimeCh2.Columns.Add(Result2Column6);
            dgvRealTimeCh2.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh2.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh2.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh2.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh2.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh2.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvRealTimeCh3.Columns.Add(Result3Column1);
            dgvRealTimeCh3.Columns.Add(Result3Column2);
            dgvRealTimeCh3.Columns.Add(Result3Column3);
            dgvRealTimeCh3.Columns.Add(Result3Column4);
            dgvRealTimeCh3.Columns.Add(Result3Column5);
            dgvRealTimeCh3.Columns.Add(Result3Column6);
            dgvRealTimeCh3.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh3.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh3.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh3.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh3.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh3.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvRealTimeCh4.Columns.Add(Result4Column1);
            dgvRealTimeCh4.Columns.Add(Result4Column2);
            dgvRealTimeCh4.Columns.Add(Result4Column3);
            dgvRealTimeCh4.Columns.Add(Result4Column4);
            dgvRealTimeCh4.Columns.Add(Result4Column5);
            dgvRealTimeCh4.Columns.Add(Result4Column6);
            dgvRealTimeCh4.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh4.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh4.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh4.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh4.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvRealTimeCh4.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvRealTimeCh1.VirtualMode = true;
            _real_time_data_ch1 = new object[dgvRealTimeCh1.RowCount, dgvRealTimeCh1.ColumnCount];
            dgvRealTimeCh2.VirtualMode = true;
            _real_time_data_ch2 = new object[dgvRealTimeCh2.RowCount, dgvRealTimeCh2.ColumnCount];
            dgvRealTimeCh3.VirtualMode = true;
            _real_time_data_ch3 = new object[dgvRealTimeCh3.RowCount, dgvRealTimeCh3.ColumnCount];
            dgvRealTimeCh4.VirtualMode = true;
            _real_time_data_ch4 = new object[dgvRealTimeCh4.RowCount, dgvRealTimeCh4.ColumnCount];
        }


        private void ChangeComboBoxIndexForColumn(int columnIndex, int newComboBoxIndex, DataGridView dgv)
        {
            if ((columnIndex >= 0) && (columnIndex < dgv.Columns.Count))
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
                case nameof(btnDefaultSet1):
                    if (!dgvRealTimeCh1.Columns[2].Visible)
                    {
                        //dgvRealTimeCh1.Columns[1].Visible = true;
                        dgvRealTimeCh1.Columns[2].Visible = true;
                        dgvRealTimeCh1.Columns[3].Visible = true;
                        dgvRealTimeCh1.Columns[4].Visible = true;
                        dgvRealTimeCh1.Columns[5].Visible = true;
                        dgvRealTimeCh1.Columns[6].Visible = true;

                        //dgvRealTimeCh2.Columns[1].Visible = true;
                        dgvRealTimeCh2.Columns[2].Visible = true;
                        dgvRealTimeCh2.Columns[3].Visible = true;
                        dgvRealTimeCh2.Columns[4].Visible = true;
                        dgvRealTimeCh2.Columns[5].Visible = true;
                        dgvRealTimeCh2.Columns[6].Visible = true;

                        //dgvRealTimeCh3.Columns[1].Visible = true;
                        dgvRealTimeCh3.Columns[2].Visible = true;
                        dgvRealTimeCh3.Columns[3].Visible = true;
                        dgvRealTimeCh3.Columns[4].Visible = true;
                        dgvRealTimeCh3.Columns[5].Visible = true;
                        dgvRealTimeCh3.Columns[6].Visible = true;

                        //dgvRealTimeCh4.Columns[1].Visible = true;
                        dgvRealTimeCh4.Columns[2].Visible = true;
                        dgvRealTimeCh4.Columns[3].Visible = true;
                        dgvRealTimeCh4.Columns[4].Visible = true;
                        dgvRealTimeCh4.Columns[5].Visible = true;
                        dgvRealTimeCh4.Columns[6].Visible = true;
                    }

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.Volt, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.PreVolt, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.Curr, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.Capa, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.BatTemp, dgvRealTimeCh1);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.Volt, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.PreVolt, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.Curr, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.Capa, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.BatTemp, dgvRealTimeCh2);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.Volt, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.PreVolt, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.Curr, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.Capa, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.BatTemp, dgvRealTimeCh3);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.Volt, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.PreVolt, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.Curr, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.Capa, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.BatTemp, dgvRealTimeCh4);
                    break;
                case nameof(btnDefaultSet2):
                    if (!dgvRealTimeCh1.Columns[2].Visible)
                    {
                        //dgvRealTimeCh1.Columns[1].Visible = true;
                        dgvRealTimeCh1.Columns[2].Visible = true;
                        dgvRealTimeCh1.Columns[3].Visible = true;
                        dgvRealTimeCh1.Columns[4].Visible = true;
                        dgvRealTimeCh1.Columns[5].Visible = true;
                        dgvRealTimeCh1.Columns[6].Visible = true;

                        //dgvRealTimeCh2.Columns[1].Visible = true;
                        dgvRealTimeCh2.Columns[2].Visible = true;
                        dgvRealTimeCh2.Columns[3].Visible = true;
                        dgvRealTimeCh2.Columns[4].Visible = true;
                        dgvRealTimeCh2.Columns[5].Visible = true;
                        dgvRealTimeCh2.Columns[6].Visible = true;

                        //dgvRealTimeCh3.Columns[1].Visible = true;
                        dgvRealTimeCh3.Columns[2].Visible = true;
                        dgvRealTimeCh3.Columns[3].Visible = true;
                        dgvRealTimeCh3.Columns[4].Visible = true;
                        dgvRealTimeCh3.Columns[5].Visible = true;
                        dgvRealTimeCh3.Columns[6].Visible = true;

                        //dgvRealTimeCh4.Columns[1].Visible = true;
                        dgvRealTimeCh4.Columns[2].Visible = true;
                        dgvRealTimeCh4.Columns[3].Visible = true;
                        dgvRealTimeCh4.Columns[4].Visible = true;
                        dgvRealTimeCh4.Columns[5].Visible = true;
                        dgvRealTimeCh4.Columns[6].Visible = true;
                    }

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.OpMode, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.Time, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.StopCon, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.BdTemp, dgvRealTimeCh1);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.Fault, dgvRealTimeCh1);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.OpMode, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.Time, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.StopCon, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.BdTemp, dgvRealTimeCh2);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.Fault, dgvRealTimeCh2);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.OpMode, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.Time, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.StopCon, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.BdTemp, dgvRealTimeCh3);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.Fault, dgvRealTimeCh3);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.OpStatus, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(2, (int)MeasureIndex.OpMode, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(3, (int)MeasureIndex.Time, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(4, (int)MeasureIndex.StopCon, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(5, (int)MeasureIndex.BdTemp, dgvRealTimeCh4);
                    ChangeComboBoxIndexForColumn(6, (int)MeasureIndex.Fault, dgvRealTimeCh4);
                    break;
                case nameof(btnDefaultSet3):
                    if (dgvRealTimeCh4.Columns[2].Visible)
                    {
                        //dgvRealTimeCh1.Columns[1].Visible = false;
                        dgvRealTimeCh1.Columns[2].Visible = false;
                        dgvRealTimeCh1.Columns[3].Visible = false;
                        dgvRealTimeCh1.Columns[4].Visible = false;
                        dgvRealTimeCh1.Columns[5].Visible = false;
                        dgvRealTimeCh1.Columns[6].Visible = false;

                        //dgvRealTimeCh2.Columns[1].Visible = false;
                        dgvRealTimeCh2.Columns[2].Visible = false;
                        dgvRealTimeCh2.Columns[3].Visible = false;
                        dgvRealTimeCh2.Columns[4].Visible = false;
                        dgvRealTimeCh2.Columns[5].Visible = false;
                        dgvRealTimeCh2.Columns[6].Visible = false;

                        //dgvRealTimeCh3.Columns[1].Visible = false;
                        dgvRealTimeCh3.Columns[2].Visible = false;
                        dgvRealTimeCh3.Columns[3].Visible = false;
                        dgvRealTimeCh3.Columns[4].Visible = false;
                        dgvRealTimeCh3.Columns[5].Visible = false;
                        dgvRealTimeCh3.Columns[6].Visible = false;

                        //dgvRealTimeCh4.Columns[1].Visible = false;
                        dgvRealTimeCh4.Columns[2].Visible = false;
                        dgvRealTimeCh4.Columns[3].Visible = false;
                        dgvRealTimeCh4.Columns[4].Visible = false;
                        dgvRealTimeCh4.Columns[5].Visible = false;
                        dgvRealTimeCh4.Columns[6].Visible = false;
                    }

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.Cell_ID, dgvRealTimeCh1);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.Cell_ID, dgvRealTimeCh2);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.Cell_ID, dgvRealTimeCh3);

                    ChangeComboBoxIndexForColumn(1, (int)MeasureIndex.Cell_ID, dgvRealTimeCh4);
                    break;
            }
        }

        private int GetComboBoxIndexForColumn(int columnIndex, DataGridView dgv)
        {
            if ((columnIndex >= 0) && (columnIndex < dgv.Columns.Count))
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

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            //if (_refreshScreen)
            {
                string data_s = string.Empty;
                dgvRealTimeCh1.SuspendLayout();
                dgvRealTimeCh2.SuspendLayout();
                dgvRealTimeCh3.SuspendLayout();
                dgvRealTimeCh4.SuspendLayout();


                int chamber_index = GlobalClass.GetChamberIndex();
                if (chamber_index >= 0)
                {
                    var chamber = GlobalClass.Chamber[chamber_index];
                    bool all_ch_stop = false;
                    byte tstep = 0;
                    byte tcomp = 0;
                    byte tcop_mode = 0;
                    byte talive = 0;
                    DateTime sdt = GlobalFunctionClass.time_t2DateTime(chamber.Box.mnt.st.time);
                    DateTime cdt = GlobalFunctionClass.time_t2DateTime(chamber.Box.mnt.cur.time);
                    double svr = chamber.Box.mnt.svr_value / -100.0;
                    int sms = chamber.Box.mnt.st.millitm;
                    int cms = chamber.Box.mnt.cur.millitm;
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {

                        double smc = 0;
                        DataGridView dgvt;
                        DataGridViewRow row_item;
                        int dgv_sel = 0;
                        int dgv_cnt = dgvRealTimeCh1.RowCount;
                        if (i < dgvRealTimeCh1.RowCount)
                        {
                            dgvt = dgvRealTimeCh1;
                            smc = chamber.Box.mnt.smc_value[0];
                            row_item = dgvt.Rows[i];
                            _real_time_data_ch1[i, 0] = (i + 1).ToString();
                            dgv_sel = 1;
                        }
                        else if (i < (dgvRealTimeCh1.RowCount + dgvRealTimeCh2.RowCount))
                        {
                            dgvt = dgvRealTimeCh2;
                            smc = chamber.Box.mnt.smc_value[1];
                            row_item = dgvt.Rows[i - dgvRealTimeCh1.RowCount];
                            _real_time_data_ch2[i - dgv_cnt, 0] = (i + 1).ToString();
                            dgv_sel = 2;
                        }
                        else if (i < (dgvRealTimeCh1.RowCount + dgvRealTimeCh2.RowCount + dgvRealTimeCh3.RowCount))
                        {
                            dgvt = dgvRealTimeCh3;
                            smc = chamber.Box.mnt.smc_value[2];
                            row_item = dgvt.Rows[i - (dgvRealTimeCh1.RowCount + dgvRealTimeCh1.RowCount)];
                            _real_time_data_ch3[i - (dgv_cnt + dgv_cnt), 0] = (i + 1).ToString();
                            dgv_sel = 3;
                        }
                        else
                        {
                            dgvt = dgvRealTimeCh4;
                            smc = chamber.Box.mnt.smc_value[2];//sbc쪽에서 안늘린거같음
                            row_item = dgvt.Rows[i - (dgvRealTimeCh1.RowCount + dgvRealTimeCh1.RowCount + dgvRealTimeCh1.RowCount)];
                            _real_time_data_ch4[i - (dgv_cnt + dgv_cnt + dgv_cnt), 0] = (i + 1).ToString();
                            dgv_sel = 4;
                        }
                        /*else    //기존 코드
                        {
                            dgvt = dgvRealTimeCh3;
                            smc = chamber.Box.mnt.smc_value[2];
                            row_item = dgvt.Rows[i - (dgvRealTimeCh1.RowCount + dgvRealTimeCh1.RowCount)];
                            _real_time_data_ch3[i - (dgv_cnt + dgv_cnt), 0] = (i + 1).ToString();
                            dgv_sel = 3;
                        }*/

                        byte alive = chamber.Box.mnt.ch_ver[i / 4];
                        byte step = chamber.Box.mnt.ch[i].step_num;
                        byte op_mode = chamber.Box.mnt.ch[i].operation_mode;
                        byte stop_cond = chamber.Box.mnt.ch[i].stop_condition;
                        byte err = chamber.Box.mnt.ch[i].error_code;
                        byte comp = chamber.Box.mnt.ch[i].complete;
                        byte cop_mode = chamber.Box.mnt.ch[i].cur_operation_mode;

                        double volt = chamber.Box.mnt.ch[i].voltage / 10.0;
                        double curr = chamber.Box.mnt.ch[i].current / 10.0;
                        double capa = chamber.Box.mnt.ch[i].capacity / 10.0;
                        double pvolt = chamber.Box.mnt.ch[i].prevoltage / 10.0;
                        double bdtemp = chamber.Box.mnt.ch[i].temperature / 10.0;
                        double res = chamber.Box.mnt.ch[i].interfacial_resistance / 10.0;
                        double btemp = chamber.Box.mnt.batttemperature[i];
                        double eff = ((pvolt / volt) * 100);

                        bool compError = false;
                        bool opModeError = false;
                        bool stopCondError = false;
                        bool copModeError = false;

                        if (comp >= GlobalClass.CompleteList.Count()) compError = true;  // 25.09.25 LV 쓰레기값 배열 인덱스 예외처리 (에러 채널 건너뛰고 다음 채널부터 갱신)
                        if (op_mode >= GlobalClass.OpModeList.Count()) opModeError = true;
                        if (stop_cond >= GlobalClass.StopList.Count()) stopCondError = true;
                        if (cop_mode >= GlobalClass.StopToOpModeList.Count()) compError = copModeError;

                        for (int sel_column = 1; sel_column < dgvt.ColumnCount; sel_column++)
                        {
                            int index = GetComboBoxIndexForColumn(sel_column, dgvt);
                            string str = string.Empty;
                            DataGridViewCell dgvc = row_item.Cells[sel_column];

                            switch (index)
                            {
                                case (int)MeasureIndex.OpStatus:
                                    if (err > 0) str = "Stopped";
                                    else if (compError) str = $"complete Index Error : {comp}";
                                    else str = GlobalClass.CompleteList[comp];
                                    break;
                                case (int)MeasureIndex.Volt:
                                    str = volt.ToString("F1");
                                    break;
                                case (int)MeasureIndex.Curr:
                                    str = curr.ToString("F1");
                                    break;
                                case (int)MeasureIndex.Capa:
                                    str = capa.ToString("F1");
                                    break;
                                case (int)MeasureIndex.PreVolt:
                                    str = pvolt.ToString("F1");
                                    break;
                                case (int)MeasureIndex.Fault:
                                    if ((err >= 80) && (err < 96)) str = "RS" + (err - 80).ToString();
                                    else if ((err >= 96) && (err < GlobalClass.SafetyMaxIndex)) str = "SS" + (err - 95).ToString();
                                    else if (err >= GlobalClass.SafetyMaxIndex) str = GlobalClass.FaultList[err - 160];
                                    else str = "-";
                                    break;
                                case (int)MeasureIndex.OpMode:
                                    if (compError) str = $"op_mode Index Error : {op_mode}";
                                    else str = GlobalClass.OpModeList[op_mode];
                                    break;
                                case (int)MeasureIndex.BatTemp:
                                    str = btemp.ToString("F1");
                                    break;
                                case (int)MeasureIndex.BdTemp:
                                    str = bdtemp.ToString("F1");
                                    break;
                                case (int)MeasureIndex.Time:
                                    // 24.09.09 시간 최신화 조건 삭제 - yth
                                    TimeSpan dateDiff = cdt - sdt;
                                    int msDiff = (cms - sms);
                                    if (msDiff < 0) msDiff = (msDiff + 1000) % 1000;
                                    str = ((int)dateDiff.TotalHours).ToString() + ":" + dateDiff.ToString(@"mm\:ss") + "." + msDiff.ToString("D3");
                                    //dateDiff.ToString("hh':'mm':'ss") + "." + msDiff.ToString("D3");
                                    break;
                                case (int)MeasureIndex.StopCon:
                                    if (stop_cond != 0 && !stopCondError) str = GlobalClass.StopList[stop_cond]; // 검은색
                                    else if (stopCondError) str = $"stop_cond Index Error : {stop_cond}";
                                    else if (copModeError) str = $"cop_mode Index Error : {cop_mode}";
                                    else str = GlobalClass.StopToOpModeList[cop_mode];
                                    break;
                                case (int)MeasureIndex.Pv:
                                    str = res.ToString("F1"); // 검은색
                                    break;
                                case (int)MeasureIndex.CellEffiency:
                                    str = eff.ToString("F1");
                                    break;
                                case (int)MeasureIndex.Vacuum:
                                    str = smc.ToString("F1");
                                    break;
                                case (int)MeasureIndex.Cell_ID:
                                    if (string.IsNullOrEmpty(chamber.jastech_tray_id[0]))
                                    {
                                        string cid = chamber.cell_id[i];
                                        str = cid;
                                    }
                                    else
                                    {
                                        str = chamber.jastech_tray_id[i + 1];
                                    }
                                    break;
                                default:
                                    str = "Undefined";
                                    break;
                            }

                            if (SettingInfoClass.Color_Volt_Use && (index == (int)MeasureIndex.Volt || index == (int)MeasureIndex.PreVolt))
                            {
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_VoltStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_VoltMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_VoltEnd_Col);
                                Color ChangeC;
                                if (index == (int)MeasureIndex.Volt)
                                    ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_VoltMin_Val, SettingInfoClass.Color_VoltMid_Val, SettingInfoClass.Color_VoltMax_Val, volt, startCol, midCol, endCol, 0);
                                else
                                    ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_VoltMin_Val, SettingInfoClass.Color_VoltMid_Val, SettingInfoClass.Color_VoltMax_Val, pvolt, startCol, midCol, endCol, 0);
                                dgvc.Style.BackColor = dgvc.Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgvc, ChangeC);
                            }
                            else if (SettingInfoClass.Color_Curr_Use && (index == (int)MeasureIndex.Curr))
                            {
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_CurrStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_CurrMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_CurrEnd_Col);
                                Color ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_CurrMin_Val, SettingInfoClass.Color_CurrMid_Val, SettingInfoClass.Color_CurrMax_Val, curr, startCol, midCol, endCol, 0);
                                dgvc.Style.BackColor = dgvc.Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgvc, ChangeC);
                            }
                            else if (SettingInfoClass.Color_Temp_Use && (index == (int)MeasureIndex.BatTemp || index == (int)MeasureIndex.BdTemp))
                            {
                                Color startCol = ColorTranslator.FromHtml(SettingInfoClass.Color_TempStart_Col);
                                Color midCol = ColorTranslator.FromHtml(SettingInfoClass.Color_TempMid_Col);
                                Color endCol = ColorTranslator.FromHtml(SettingInfoClass.Color_TempEnd_Col);
                                Color ChangeC;
                                if (index == (int)MeasureIndex.BatTemp)
                                    ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_TempMin_Val, SettingInfoClass.Color_TempMid_Val, SettingInfoClass.Color_TempMax_Val, btemp, startCol, midCol, endCol, 0);
                                else ChangeC = GlobalFunctionClass.InterpolateBetweenThreeColors(true, SettingInfoClass.Color_TempMin_Val, SettingInfoClass.Color_TempMid_Val, SettingInfoClass.Color_TempMax_Val, bdtemp, startCol, midCol, endCol, 0);
                                dgvc.Style.BackColor = dgvc.Style.SelectionBackColor = ChangeC;
                                SetCellForeColor(dgvc, ChangeC);
                            }

                            switch (dgv_sel)
                            {
                                case 1: _real_time_data_ch1[i, sel_column] = str; break;
                                case 2: _real_time_data_ch2[i - dgv_cnt, sel_column] = str; break;
                                case 3: _real_time_data_ch3[i - (dgv_cnt + dgv_cnt), sel_column] = str; break;
                                case 4: _real_time_data_ch4[i - (dgv_cnt + dgv_cnt + dgv_cnt), sel_column] = str; break;
                            }
                            dgvc.Value = str;
                        }

                        if (err > 0)
                        {
                            if ((err == 94) || (err == 103) || (err == 104) || ((err >= 162) && (err <= 164)) || ((err >= 167) && (err <= 178)) || (err == 183)) //시스템 에러코드에 따른 장비 운영 상세 내역 문서 기준으로 수정 250908
                            {
                                //all channel stop
                                row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.OrangeRed);
                                row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = Color.OrangeRed);
                            }
                            else
                            {
                                //channel stop
                                row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.FromArgb(255, 193, 7));
                                row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = Color.FromArgb(255, 193, 7));
                            }
                        }
                        else
                        {
                            row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.BackColor = Color.White);
                            row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionBackColor = SystemColors.Highlight);
                            row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                            row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);
                        }

                        //온도 색상 변화에 따른 글자색 변경
                        row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.ForeColor = Color.Black);
                        row_item.Cells.Cast<DataGridViewCell>().ToList().ForEach(cell => cell.Style.SelectionForeColor = Color.White);

                        if ((step > 0) && (err == 0) && (alive > 0))
                        {
                            tstep = step;
                            tcomp = comp;
                            tcop_mode = cop_mode;
                            talive = alive;
                        }

                        dgvt = null;
                    }
                }

                dgvRealTimeCh1.ResumeLayout();
                dgvRealTimeCh2.ResumeLayout();
                dgvRealTimeCh3.ResumeLayout();
                dgvRealTimeCh4.ResumeLayout();

                dgvRealTimeCh1.Invalidate();
                dgvRealTimeCh2.Invalidate();
                dgvRealTimeCh3.Invalidate();
                dgvRealTimeCh4.Invalidate();
            }
            timerRealData.Enabled = true;
        }

        private void dgvRealTimeCh1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            e.Value = _real_time_data_ch1[e.RowIndex,e.ColumnIndex];
        }

        private void dgvRealTimeCh2_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            e.Value = _real_time_data_ch2[e.RowIndex, e.ColumnIndex];
        }

        private void dgvRealTimeCh3_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            e.Value = _real_time_data_ch3[e.RowIndex, e.ColumnIndex];
        }

        private void dgvRealTimeCh4_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            e.Value = _real_time_data_ch4[e.RowIndex, e.ColumnIndex];
        }

        private void dgvRealTimeCh1_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cell = dgvRealTimeCh1[e.ColumnIndex, e.RowIndex];
                if (cell != null && cell.Value != null)
                {
                    e.ToolTipText = cell.Value.ToString();
                }
            }
        }

        private void dgvRealTimeCh2_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cell = dgvRealTimeCh2[e.ColumnIndex, e.RowIndex];
                if (cell != null && cell.Value != null)
                {
                    e.ToolTipText = cell.Value.ToString();
                }
            }
        }

        private void dgvRealTimeCh3_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cell = dgvRealTimeCh3[e.ColumnIndex, e.RowIndex];
                if (cell != null && cell.Value != null)
                {
                    e.ToolTipText = cell.Value.ToString();
                }
            }
        }

        private void dgvRealTimeCh4_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cell = dgvRealTimeCh4[e.ColumnIndex, e.RowIndex];
                if (cell != null && cell.Value != null)
                {
                    e.ToolTipText = cell.Value.ToString();
                }
            }
        }
    }
}
