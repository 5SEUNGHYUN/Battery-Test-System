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
    public partial class FanSettingControl_New : UserControl
    {
        FanControl_New FanCtl;
        FanManualControl_New FanManualCtl;
        TemperatureOffsetControl_New TempOffsetCtl;
        WaterCoolingControl_New WaterCoolingCtl;

        private FACILITY_MANAGEMENT ViewStatus = FACILITY_MANAGEMENT.FAN_CONTROL;

        public FanSettingControl_New()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            FanCtl = new FanControl_New();
            FanCtl.SuspendLayout();
            FanCtl.Visible = false;
            FanCtl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(FanCtl, 0, 1);
            FanCtl.ResumeLayout();

            FanManualCtl = new FanManualControl_New();
            FanManualCtl.SuspendLayout();
            FanManualCtl.Visible = false;
            FanManualCtl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(FanManualCtl, 0, 1);
            FanManualCtl.ResumeLayout();

            TempOffsetCtl = new TemperatureOffsetControl_New();
            TempOffsetCtl.SuspendLayout();
            TempOffsetCtl.Visible = false;
            TempOffsetCtl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(TempOffsetCtl, 0, 1);
            TempOffsetCtl.ResumeLayout();

            WaterCoolingCtl = new WaterCoolingControl_New();
            WaterCoolingCtl.SuspendLayout();
            WaterCoolingCtl.Visible = false;
            WaterCoolingCtl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(WaterCoolingCtl, 0, 1);
            WaterCoolingCtl.ResumeLayout();
        }

        public void Select(FACILITY_MANAGEMENT fm)
        {
            this.SuspendLayout();
            ViewStatus = fm;
            switch (fm)
            {
                case FACILITY_MANAGEMENT.FAN_CONTROL:
                    FanCtl.Visible = true;
                    FanManualCtl.Visible = false;
                    TempOffsetCtl.Visible = false;
                    WaterCoolingCtl.Visible = false;
                    btnFanCtl.ForeColor = Color.LightSeaGreen;
                    btnFanManualCtl.ForeColor = Color.Black;
                    btnTempOffset.ForeColor = Color.Black;
                    btnWaterCoolingCtl.ForeColor = Color.Black;
                    break;

                case FACILITY_MANAGEMENT.FAN_MANUAL_CONTROL:
                    FanCtl.Visible = false;
                    FanManualCtl.Visible = true;
                    TempOffsetCtl.Visible = false;
                    WaterCoolingCtl.Visible = false;
                    btnFanCtl.ForeColor = Color.Black;
                    btnFanManualCtl.ForeColor = Color.LightSeaGreen;
                    btnTempOffset.ForeColor = Color.Black;
                    btnWaterCoolingCtl.ForeColor = Color.Black;
                    break;

                case FACILITY_MANAGEMENT.TEMPERATURE_OFFSET:
                    FanCtl.Visible = false;
                    FanManualCtl.Visible = false;
                    TempOffsetCtl.Visible = true;
                    WaterCoolingCtl.Visible = false;
                    btnFanCtl.ForeColor = Color.Black;
                    btnFanManualCtl.ForeColor = Color.Black;
                    btnTempOffset.ForeColor = Color.LightSeaGreen;
                    btnWaterCoolingCtl.ForeColor = Color.Black;
                    break;

                case FACILITY_MANAGEMENT.WATERCOOLING_CONTROL:
                    FanCtl.Visible = false;
                    FanManualCtl.Visible = false;
                    TempOffsetCtl.Visible = false;
                    WaterCoolingCtl.Visible = true;
                    btnFanCtl.ForeColor = Color.Black;
                    btnFanManualCtl.ForeColor = Color.Black;
                    btnTempOffset.ForeColor = Color.Black;
                    btnWaterCoolingCtl.ForeColor = Color.LightSeaGreen;
                    break;
            }
            this.ResumeLayout();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            var b = sender as Label;
            switch (b.Name)
            {
                case "btnFanCtl":
                    Select(FACILITY_MANAGEMENT.FAN_CONTROL);
                    break;
                case "btnFanManualCtl":
                    Select(FACILITY_MANAGEMENT.FAN_MANUAL_CONTROL);
                    break;
                case "btnTempOffset":
                    Select(FACILITY_MANAGEMENT.TEMPERATURE_OFFSET);
                    break;
                case "btnWaterCoolingCtl":
                    Select(FACILITY_MANAGEMENT.WATERCOOLING_CONTROL);
                    break;
            }
        }

        private void FanSettingControl_New_Load(object sender, EventArgs e)
        {
            Select(FACILITY_MANAGEMENT.TEMPERATURE_OFFSET);
        }
    }
}
