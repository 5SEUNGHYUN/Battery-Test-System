using BCCustomControls.BCControls;
using Monitor.userclass;
using Monitor.userclass.Chamber;
using Monitor.UserControls.ManageEquipment;
using Monitor.UserControls.StageStatus.SubControl;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Monitor.form;

namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    public partial class TemperatureOffsetControl_New : UserControl
    {
        private string[] tempoffset = new string[GlobalClass.MAX_TEMP_CNT];

        public TemperatureOffsetControl_New()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            GlobalFunctionClass.DoubleBuffered(dgvTempOffsetSet, true);
        }

        private void TemperatureOffsetControl_New_Load(object sender, EventArgs e)
        {
            dgvTempOffsetSet.SuspendLayout();
            Array.Clear(tempoffset, 0, tempoffset.Length);
            for (int i = 0; i < GlobalClass.MAX_TEMP_CNT; i++) tempoffset[i] = "0.0";
            for (int i = 0; i < GlobalClass.MAX_TEMP_CNT; i++)
            {
                if (i < GlobalClass.MAX_CHANNEL)
                    dgvTempOffsetSet.Rows.Add("Bat Ch" + (i + 1).ToString("D2"), "0");
                //else
                //    dgvTempOffsetSet.Rows.Add("Ambeint Ch" + (i + 1 - 96).ToString("D2"), "0");
            }
            dgvTempOffsetSet.ResumeLayout();
        }

        private void btnReadSet_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            Button b = sender as Button;

            string result_str = chamber.sbc_client.TempOffsetRead(ref tempoffset);
            if (result_str.CompareTo("SUCCESS") == 0)
            {
                int temp_offset = 0;
                for (int i = 0; i < dgvTempOffsetSet.Rows.Count; i++)
                {
                    bool temp_flag = int.TryParse(tempoffset[i], out temp_offset);
                    if (temp_flag) dgvTempOffsetSet.Rows[i].Cells[1].Value = (temp_offset / 10.0).ToString("F1");
                }
            }
            else GlobalFunctionClass.PopupWarning("Temperature Offset Read Fail(" + result_str + ")");
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            int select = GlobalClass.GetChamberIndex();
            if (select < 0) return;
            var chamber = GlobalClass.Chamber[select];
            Button b = sender as Button;

            double temp_offset = 0;
            int temp = 0;
            for (int i = 0; i < dgvTempOffsetSet.Rows.Count; i++)
            {
                bool temp_flag = double.TryParse(dgvTempOffsetSet.Rows[i].Cells[1].Value.ToString(), out temp_offset);
                temp = (int)(temp_offset * 10.0);
                if (temp_flag) tempoffset[i] = temp.ToString();
            }
            string result_str = chamber.sbc_client.TempOffsetWrite(tempoffset);
            if (result_str.CompareTo("SUCCESS") == 0) GlobalFunctionClass.PopupSuccess("Temperature Offset Set Success");
            else GlobalFunctionClass.PopupWarning("Temperature Offset Set Fail(" + result_str + ")");
        }

        private void btnSSTest_Click(object sender, EventArgs e)
        {
            frmRepeatIO fm = new frmRepeatIO(GlobalClass.GetChamberIndex());
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.Show();
        }
    }
}
