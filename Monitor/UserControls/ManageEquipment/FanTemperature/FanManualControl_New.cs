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
    public partial class FanManualControl_New : UserControl
    {
        FanControl_New FanCtl;

        public FanManualControl_New()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            GlobalFunctionClass.DoubleBuffered(dgvFanEdit, true);

            FanCtl = new FanControl_New();
        }

        private void FanManualControl_New_Load(object sender, EventArgs e)
        {
            dgvFanEdit.SuspendLayout();
            dgvFanEdit.Rows.Add(GlobalClass.MAX_FAN);

            int buf = 0;
            // 24.09.09 Ambient Fan 제어 순서 변경 Bat18, Ambient6 - yth            
            for (int i = 0; i < GlobalClass.MAX_BATTERY_FAN; i++)
            {
                dgvFanEdit.Rows[buf].Cells[0].Value = "Battery Fan#" + (i + 1).ToString("D2");
                dgvFanEdit.Rows[buf].Cells[1].Value = "0";
                buf++;
            }

            for (int i = 0; i < GlobalClass.MAX_AMBIENT_FAN; i++)
            {
                // 24.09.19 ambient fan index 변경 1,2,3,4,5,6 -> 1,2,3,5,6,7 - yth
                if (i < 3) dgvFanEdit.Rows[buf].Cells[0].Value = "Ambient Fan#" + (i + 1).ToString();
                else dgvFanEdit.Rows[buf].Cells[0].Value = "Ambient Fan#" + (i + 2).ToString();
                dgvFanEdit.Rows[buf].Cells[1].Value = "0";
                buf++;
            }

            dgvFanEdit.ResumeLayout();
        }

        private void btnFanSet_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];

            var fancontrol = chamber.Box.fan_info;

            if (chamber.sbc_client != null)
            {
                if (fancontrol.BatteryAutoEnable > 0 && fancontrol.AmbientAutoEnable > 0)
                {
                    //MessageBox.Show("Manual control failed - Battery and Ambient Fan Auto mode is activated");
                    //return;
                    // 24.09.09 Manual 동작시 Auto 상태일 때 알람 처리 삭제, 자동 Manual 변경 - yth
                    fancontrol.BatteryAutoEnable = 0;
                    fancontrol.AmbientAutoEnable = 0;
                }

                if (fancontrol.ControlList[0] == null)
                {
                    chamber.sbc_client.Fan_Read(ref fancontrol);
                }
            }

            fancontrol.Manualvalue = new int[GlobalClass.MAX_FAN];
            for (int i = 0; i < GlobalClass.MAX_FAN; i++)
            {
                int.TryParse(dgvFanEdit.Rows[i].Cells[1].Value.ToString(), out int fanstep);
                fancontrol.Manualvalue[i] = fanstep;
            }

            string result_str = chamber.sbc_client.Fan_Control(fancontrol, true);

            if (result_str.CompareTo("SUCCESS") == 0)
            {
                chamber.Box.fan_info = fancontrol;
                GlobalFunctionClass.PopupSuccess("Fan Set Success");

                FanCtl.btbFanAutoEnable.Checked = false;
                FanCtl.btbAmbientFanAutoEnable.Checked = false;
            }
            else GlobalFunctionClass.PopupWarning("Fan Set Fail(" + result_str + ")");
        }

        private void dgvFanEdit_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            int convt_int = 0;
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == 1)
            {
                if (dgvFanEdit[e.ColumnIndex, e.RowIndex].Value == null) dgvFanEdit[e.ColumnIndex, e.RowIndex].Value = 0;
                if (int.TryParse(dgvFanEdit[e.ColumnIndex, e.RowIndex].Value.ToString(), out convt_int))
                {
                    if (convt_int < 0)
                    {
                        dgvFanEdit[e.ColumnIndex, e.RowIndex].Value = 0;
                        convt_int = 0;
                    }
                    else if (convt_int > 100)
                    {
                        dgvFanEdit[e.ColumnIndex, e.RowIndex].Value = 100;
                        convt_int = 100;
                    }
                }
                else convt_int = 0;

                foreach (DataGridViewCell cell in dgvFanEdit.SelectedCells)
                {
                    if (cell.ColumnIndex == 1) cell.Value = convt_int;
                }
            }
        }

        private void btnRemoteOff_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            string result_str = chamber.sbc_client.Fan_Stop();

            if (result_str.CompareTo("SUCCESS") == 0) GlobalFunctionClass.PopupSuccess("Fan Stop Success");
            else GlobalFunctionClass.PopupWarning("Fan Stop Fail(" + result_str + ")");
        }
    }
}
