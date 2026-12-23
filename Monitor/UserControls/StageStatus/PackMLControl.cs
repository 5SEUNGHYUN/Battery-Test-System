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
using static BCCustomControls.BCControls.BCPackMLControl;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.EquipmentClass;

// test code
#if false // 23.11.09 PLC OPCUA
#else //23.11.09 PLC Modbus
#endif

namespace Monitor.UserControls.StageStatus
{
    public partial class PackMLControl : UserControl
    {
        public PackMLControl()
        {
            InitializeComponent();
            timerRealData.Enabled = true;
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            int sel_chamber =GlobalClass.GetChamberIndex();
            if(sel_chamber>=0)
            {
                var status = GlobalClass.Chamber[sel_chamber].Status;
                packMLControl1.SuspendLayout();
                packMLControl1.CurrentStatus = (eSTATUS)status.current_state;
                packMLControl1.ProductMode = (eMODE)status.unit_mode;
                packMLControl1.ResumeLayout();
            }
            timerRealData.Enabled = true;
        }
    }
}