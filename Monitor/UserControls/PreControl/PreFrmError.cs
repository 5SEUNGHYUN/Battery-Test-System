using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Monitor.userclass;

namespace EnsisFormation.Controls
{
    public partial class frmError : Form
    {
        public frmError()
        {
            InitializeComponent();
            timer1.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (lblError.BackColor == Color.Red)
            {
                lblError.BackColor = Color.LightGray;
            }
            else
            {
                lblError.BackColor = Color.Red;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            DateTime clearTime = DateTime.Now;
            int EMSindex = 0;

            switch (lblError.Text)
            {
                case "" :
                    break;
                case "[EMO S/W] Emergency Stopped!" :
                    EMSindex = 160;
                    break;
                case "[C-Box Temp 40°C] Emergency Stopped!" :
                    EMSindex = 161;
                    break;
                case "[C-Box Smoke Detect] Emergency Stopped!" :
                    EMSindex = 162;
                    break;
                case "[Local Temp 40°C] Emergency Stopped!" :
                    EMSindex = 163;
                    break;
                case "[Local Smoke Detect] Emergency Stopped!" :
                    EMSindex = 164;
                    break;
                case "[Doorlock Contact] Emergency Stopped!":
                    EMSindex = 165;
                    break;
                case "[FAN On Error] Please turn on the fan!":
                    EMSindex = 166;
                    break;
                case "[Air Press Error] Emergency Stopped!" :
                    EMSindex = 167;
                    break;
                case "[Z-Axis FLS Detect] Emergency Stopped!" :
                    EMSindex = 168;
                    break;
                case "[Z-Axis EOCR Overload] Motor Stopped!" :
                    EMSindex = 169;
                    break;
                case "[Warning] Z_Axis_Up, Down On" :
                    EMSindex = 170;
                    break;
                case "TRAY_DIRECTION_CHECK DETECTED!" :
                    EMSindex = 171;
                    break;
                case "Z-AXIS RLS DETECTED!" :
                    EMSindex = 172;
                    break;
                case "Tray In Detection Error" :
                    EMSindex = 173;
                    break;
                case "Tray Check TimeOut" :
                    EMSindex = 174;
                    break;
                case "Tray Align Side Guide FWD TimeOut" :
                    EMSindex = 175;
                    break;
                case "Tray Align Side Guide BWD TimeOut" :
                    EMSindex = 176;
                    break;
                case "Tray Align Guide Up TimeOut" :
                    EMSindex = 177;
                    break;
                case "Tray Align Guide Down TimeOut" :
                    EMSindex = 178;
                    break;
                case "Tray Align Push FWD TimeOut" :
                    EMSindex = 179;
                    break;
                case "Tray Align Push BWD TimeOut" :
                    EMSindex = 180;
                    break;
                case "Tray Align Release TimeOut" :
                    EMSindex = 181;
                    break;
                case "Tray Up TimeOut" :
                    EMSindex = 182;
                    break;
                case "Tray Down TimeOut" :
                    EMSindex = 183;
                    break;
                case "Tray Reset TimeOut" :
                    EMSindex = 184;
                    break;
                case "Emergency Stop" :
                    EMSindex = 185;
                    break;
                case "HV On TimeOut" :
                    EMSindex = 186;
                    break;
                case "HV Off TimeOut" :
                    EMSindex = 187;
                    break;
                case "Charge Module MC Error" :
                    EMSindex = 188;
                    break;
                case "Charge Discharge Error" :
                    EMSindex = 189;
                    break;
            }

            GlobalClass.PCSAlarmsRemove((EnumClass.ALARM_CODE)EMSindex, clearTime); //이건 안해도 클리어타임이 적용되는데 안써도 되나?
            GlobalClass.Chamber[0].RemoveAlarm((EnumClass.ALARM_CODE)EMSindex, 0, clearTime);
            this.Close();
        }
    }
}
