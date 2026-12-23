using BCCustomControls.BCControls;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using Monitor.UserControls.ManageEquipment;
using Monitor.UserControls.StageStatus.SubControl;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    public partial class BatteryFanControl_New : UserControl
    {
        public BatteryFanControl_New()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            GlobalFunctionClass.DoubleBuffered(dgvFanControl, true);

            dgvFanControl.SuspendLayout();
            dgvFanControl.Rows.Add(GlobalClass.MAX_FAN_CONTROL_LIST);
            for (int i = 0; i < GlobalClass.MAX_FAN_CONTROL_LIST; i++)
            {
                dgvFanControl.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgvFanControl.Rows[i].Cells[1].Value = (100 - (i * 12)).ToString();
                dgvFanControl.Rows[i].Cells[2].Value = (36 - (i * 3)).ToString();
            }
            dgvFanControl.ResumeLayout();
        }

        public void ComboBoxChange(int selectedIndex)
        {
            cbFanControlList.SelectedIndex = selectedIndex;
        }

        public int ComboBoxIndexReturn()
        {
            int ComboBoxIndexReturn = cbFanControlList.SelectedIndex;
            return ComboBoxIndexReturn;
        }

        public void DGV_Row_i_Cells_1_Change(int i, string value)
        {
            dgvFanControl.Rows[i].Cells[1].Value = value;
        }

        public void DGV_Row_i_Cells_2_Change(int i, string value)
        {
            dgvFanControl.Rows[i].Cells[2].Value = value;
        }

        public string DGV_ColumnHeaderTextReturn(string Column)
        {
            string headertext = dgvFanControl.Columns[Column].HeaderText;
            return headertext;
        }

        public int DGV_RowCountReturn()
        {
            int RowCountReturn = dgvFanControl.Rows.Count;
            return RowCountReturn;
        }

        public string DGV_Row_i_Cells_1_Return(int i)
        {
            string Row_i_Cells_1_Return = dgvFanControl.Rows[i].Cells[1].Value.ToString();
            return Row_i_Cells_1_Return;
        }

        public string DGV_Row_i_Cells_2_Return(int i)
        {
            string Row_i_Cells_2_Return = dgvFanControl.Rows[i].Cells[2].Value.ToString();
            return Row_i_Cells_2_Return;
        }

        public void cbFanControlList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            DataGridView dgv = dgvFanControl;
            string col1 = string.Empty;
            string col2 = string.Empty;
            switch (cb.Name)
            {
                case nameof(cbFanControlList):
                    dgv = dgvFanControl;
                    col1 = "dgvFanColumn1";
                    col2 = "dgvFanColumn2";
                    break;
            }

            int index = cb.SelectedIndex;
            dgv.SuspendLayout();
            if (index < 8)
            {
                dgv.Columns[col1].HeaderText = "Fan Speed(%)";
                dgv.Columns[col2].HeaderText = "Upper Temperature(℃)";
                int rowCnt = dgv.Rows.Count;
                for (int i = 0; i < rowCnt; i++)
                {
                    if (i < (index + 1))
                    {
                        dgv.Rows[i].ReadOnly = false;
                        dgv.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        dgv.Rows[i].ReadOnly = true;
                        dgv.Rows[i].DefaultCellStyle.BackColor = GlobalClass.COLOR_EMPTY;
                    }
                }
            }
            else // Smart temperature control - min max
            {
                // 24.03.26 마리아 요청 - unit 추가
                dgv.Columns[col1].HeaderText = "Min(℃)";
                dgv.Columns[col2].HeaderText = "Max(℃)";

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (i == 0)
                    {
                        dgv.Rows[i].ReadOnly = false;
                        dgv.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                    else
                    {
                        dgv.Rows[i].ReadOnly = true;
                        dgv.Rows[i].DefaultCellStyle.BackColor = GlobalClass.COLOR_EMPTY;
                    }
                }
            }
            dgv.ResumeLayout();
        }
    }
}
