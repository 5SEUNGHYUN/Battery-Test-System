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

namespace EnsisFormation.Controls
{
    public partial class frmAlarmCode : Form
    {
        public frmAlarmCode()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvAlarmList, true);
            GlobalFunctionClass.DoubleBuffered(dgv, true);
        }

        private void frmAlarmCode_Load(object sender, EventArgs e)
        {

            int cnt1 = 0;

            dgvAlarmList.Rows.Clear();
            dgv.Rows.Clear();

            dgv.Rows.Add(GlobalClass.PreAlarm_List.Count);

            foreach (var alarm in GlobalClass.PreAlarm_List)
            {
                int code = alarm.Key;
                object[] temp = new object[2];
                temp[0] = alarm.Key;        // code
                temp[1] = alarm.Value;      // description
                dgv.Rows[cnt1++].SetValues(temp);
                temp = null;
            }
            
            foreach (var alarm in GlobalClass.PreAlarmCodeList)
            {
                {
                    object[] temp = new object[5];
                    temp[0] = alarm[0];     // Code
                    temp[1] = alarm[1];     // Category
                    temp[2] = alarm[2];     // Level
                    temp[3] = alarm[3];     // Name
                    temp[4] = alarm[4];     // Description
                    dgvAlarmList.Rows.Add(temp);
                    temp = null;
                }
            }
        }
    }
}
