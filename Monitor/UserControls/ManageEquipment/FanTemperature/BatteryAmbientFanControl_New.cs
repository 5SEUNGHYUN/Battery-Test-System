using BCCustomControls.BCControls;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using Monitor.UserControls.ManageEquipment;
using Monitor.UserControls.StageStatus.SubControl;
using Monitor.UserControls.ManageEquipment.FanTemperature;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;

namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    public partial class BatteryAmbientFanControl_New : UserControl
    {
        BatteryFanControl_New BatteryFanCtl;
        AmbientFanControl_New AmbientFanCtl;

        private FACILITY_MANAGEMENT ViewStatus = FACILITY_MANAGEMENT.BATTERY_FAN_CONTROL;

        public BatteryAmbientFanControl_New()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            BatteryFanCtl = new BatteryFanControl_New();
            BatteryFanCtl.SuspendLayout();
            BatteryFanCtl.Visible = false;
            BatteryFanCtl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(BatteryFanCtl, 0, 1);
            BatteryFanCtl.ResumeLayout();

            AmbientFanCtl = new AmbientFanControl_New();
            AmbientFanCtl.SuspendLayout();
            AmbientFanCtl.Visible = false;
            AmbientFanCtl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(AmbientFanCtl, 0, 1);
            AmbientFanCtl.ResumeLayout();
        }

        public void BatteryFanControl_ComboBoxChange(int selectedIndex)
        {
            BatteryFanCtl.ComboBoxChange(selectedIndex);
        }

        public int BatteryFanControl_ComboBoxIndexReturn()
        {
            return BatteryFanCtl.ComboBoxIndexReturn();
        }

        public void BatteryFanControl_DGV_Row_i_Cells_1_Change(int i, string value)
        {
            BatteryFanCtl.DGV_Row_i_Cells_1_Change(i, value);
        }

        public void BatteryFanControl_DGV_Row_i_Cells_2_Change(int i, string value)
        {
            BatteryFanCtl.DGV_Row_i_Cells_2_Change(i, value);
        }

        public string BatteryFanControl_ColumnHeaderTextReturn(string column)
        {
            return BatteryFanCtl.DGV_ColumnHeaderTextReturn(column);
        }

        public int BatteryFanControl_DGV_Row_Count_Return()
        {
            return BatteryFanCtl.DGV_RowCountReturn();
        }

        public string BatteryFanControl_DGV_Row_i_Cells_1_Return(int i)
        {
            return BatteryFanCtl.DGV_Row_i_Cells_1_Return(i);
        }

        public string BatteryFanControl_DGV_Row_i_Cells_2_Return(int i)
        {
            return BatteryFanCtl.DGV_Row_i_Cells_2_Return(i);
        }

        public void AmbientFanControl_ComboBoxChange(int selectedIndex)
        {
            AmbientFanCtl.ComboBoxChange(selectedIndex);
        }

        public int AmbientFanControl_ComboBoxIndexReturn()
        {
            return AmbientFanCtl.ComboBoxIndexReturn();
        }

        public void AmbientFanControl_DGV_Row_i_Cells_1_Change(int i, string value)
        {
            AmbientFanCtl.DGV_Row_i_Cells_1_Change(i, value);
        }

        public void AmbientFanControl_DGV_Row_i_Cells_2_Change(int i, string value)
        {
            AmbientFanCtl.DGV_Row_i_Cells_2_Change(i, value);
        }

        public string AmbientFanControl_ColumnHeaderTextReturn(string column)
        {
            return AmbientFanCtl.DGV_ColumnHeaderTextReturn(column);
        }

        public int AmbientFanControl_DGV_Row_Count_Return()
        {
            return AmbientFanCtl.DGV_RowCountReturn();
        }

        public string AmbientFanControl_DGV_Row_i_Cells_1_Return(int i)
        {
            return AmbientFanCtl.DGV_Row_i_Cells_1_Return(i);
        }

        public string AmbientFanControl_DGV_Row_i_Cells_2_Return(int i)
        {
            return AmbientFanCtl.DGV_Row_i_Cells_2_Return(i);
        }

        public void Select(FACILITY_MANAGEMENT fm)
        {
            this.SuspendLayout();
            ViewStatus = fm;
            switch (fm)
            {
                case FACILITY_MANAGEMENT.BATTERY_FAN_CONTROL:
                    BatteryFanCtl.Visible = true;
                    AmbientFanCtl.Visible = false;
                    btnBatteryFanCtl.ForeColor = Color.LightSeaGreen;
                    btnAmbientFanCtl.ForeColor = Color.Black;
                    break;

                case FACILITY_MANAGEMENT.AMBIENT_FAN_CONTROL:
                    BatteryFanCtl.Visible = false;
                    AmbientFanCtl.Visible = true;
                    btnBatteryFanCtl.ForeColor = Color.Black;
                    btnAmbientFanCtl.ForeColor = Color.LightSeaGreen;
                    break;
            }
            this.ResumeLayout();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            var b = sender as Label;
            switch (b.Name)
            {
                case "btnBatteryFanCtl":
                    Select(FACILITY_MANAGEMENT.BATTERY_FAN_CONTROL);
                    break;
                case "btnAmbientFanCtl":
                    Select(FACILITY_MANAGEMENT.AMBIENT_FAN_CONTROL);
                    break;
            }
        }

        private void BatteryAmbientFanControl_New_Load(object sender, EventArgs e)
        {
            Select(FACILITY_MANAGEMENT.BATTERY_FAN_CONTROL);
        }
    }
}
