using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.CommunicationDefineClass;

namespace Monitor.form
{
    public partial class frmHVMonitoring : Form
    {
        int sel = 0;
        public frmHVMonitoring( int sel)
        {
            InitializeComponent();
            this.sel = sel;
            GlobalFunctionClass.DoubleBuffered(dgvHVStatus, true);
            GlobalFunctionClass.DoubleBuffered(dgvHVFault, true);

            timerRealData.Enabled = true;
        }

        private void frmHVMonitoring_Load(object sender, EventArgs e)
        {
            dgvHVStatus.Rows.Clear();
            dgvHVStatus.Rows.Add(GlobalClass.MAX_HV_CNT);
            dgvHVFault.Rows.Clear();
            dgvHVFault.Rows.Add(GlobalClass.MAX_HV_CNT);
            dgvHVFault.CurrentCell = null;
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            try
            {
                dgvHVStatus.SuspendLayout();
                dgvHVFault.SuspendLayout();

                int cnt = (int)GlobalClass.Chamber[sel].Box.mnt.hv_status.LongLength;

                // status
                for (int i = 0; i < cnt; i++)
                {
                    HVStatus stat = GlobalClass.Chamber[sel].Box.mnt.hv_status[i];
                    HVCal cal = GlobalClass.Chamber[sel].Box.mnt.hv_cal[i];
                    { 
                        object[] temp = new object[15];
                        temp[0] = (i + 1); // hv num
                        temp[1] = GlobalClass.HV_Status[stat.status];
                        temp[2] = (stat.rs_voltage / 10f).ToString("F1");
                        temp[3] = (stat.st_voltage / 10f).ToString("F1");
                        temp[4] = (stat.rt_voltage / 10f).ToString("F1");
                        temp[5] = (stat.r_current / 10f).ToString("F1");
                        temp[6] = (stat.s_current / 10f).ToString("F1");
                        temp[7] = (stat.t_current / 10f).ToString("F1");
                        temp[8] = (stat.freq / 10f).ToString("F1");
                        temp[9] = cal.factor.ToString("F1");
                        temp[10] = cal.power.ToString("F1");
                        temp[11] = cal.eff.ToString("F1");
                        temp[12] = cal.energy.ToString("F1");
                        temp[13] = (stat.dc_link / 10f).ToString("F1");
                        temp[14] = (stat.dcdc_output / 10f).ToString("F1");
                        dgvHVStatus.Rows[i].SetValues(temp);
                        temp = null;
                    }

                    {
                        int value = stat.acdc_fault;
                        int value2 =stat.dcdc_fault;

                        object[] temp = new object[22];
                        temp[0] = (i + 1); // hv num
                        for (int bit = 0; bit < 15; bit++)
                        {
                            dgvHVFault.Rows[i].Cells[bit + 1].Style.BackColor = Color.LightGray;
                            temp[bit + 1] = "";
                            int digit = (value >> bit) & 1;
                            if (digit == 1)
                            {
                                //temp[bit + 1] = "1";
                                dgvHVFault.Rows[i].Cells[bit + 1].Style.BackColor = Color.OrangeRed;
                            }
                        }
                        for (int bit = 0; bit < 6; bit++)
                        {
                            int sbit = bit;
                            if (bit == 5) // last bit - 7, 5/6-dummy
                            {
                                sbit = 7;
                            }
                            dgvHVFault.Rows[i].Cells[bit + 16].Style.BackColor = Color.LightGray;
                            temp[bit + 16] = "";
                            int digit = (value2 >> sbit) & 1;
                            if (digit == 1)
                            {
                                //temp[bit + 16] = "1";
                                dgvHVFault.Rows[i].Cells[bit + 16].Style.BackColor = Color.OrangeRed;
                            }
                        }
                        dgvHVFault.Rows[i].SetValues(temp);
                        temp = null;
                    }
                }
                dgvHVStatus.ResumeLayout();
                dgvHVFault.ResumeLayout();
            }
            catch
            {
                System.Diagnostics.Trace.WriteLine("HV timerRealData Exception Throw");
            }
            timerRealData.Enabled = true;
        }
    }
}
