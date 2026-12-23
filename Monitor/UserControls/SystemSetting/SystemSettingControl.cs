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
using static Monitor.userclass.EnumClass;

namespace Monitor.UserControls
{
    public partial class SystemSettingControl : UserControl
    {
        frmMain frm;
        SettingControl _systemsetting;
        UserAccountSettingControl _useraccount;
        EnsisFormation.Controls.SettingControl _PreSettingControl;
        EnsisFormation.Controls.SettingControl settingControl1;

        private bool _refreshScreen = false;
        public bool RefreshScreen
        {
            get { return _systemsetting.RefreshScreen; }
            set { _systemsetting.RefreshScreen = value; }
        }

        public void AccountEnable(int sel, bool enable)
        {
            _useraccount.AccountEnable(sel, enable);
        }

        public SystemSettingControl(frmMain frm)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.frm = frm;

            //tabSetting.TabPages.Remove(this.tpPreSettingControl);
            tabSetting.TabPages.Remove(this.tpUser);
            tabSetting.TabPages.Remove(this.tpPreSettingControl);

            _systemsetting = new SettingControl(frm);
            _systemsetting.SuspendLayout();
            _systemsetting.Visible = true;
            _systemsetting.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_systemsetting, 0, 0);

            _useraccount = new UserAccountSettingControl(frm);
            _useraccount.SuspendLayout();
            _useraccount.Visible = true;
            _useraccount.Dock = DockStyle.Fill;
            tableLayoutPanel2.Controls.Add(_useraccount, 0, 0);
            
            /*
            _PreSettingControl = new EnsisFormation.Controls.SettingControl();
            _PreSettingControl.SuspendLayout();
            _PreSettingControl.Visible = true;
            _PreSettingControl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(_PreSettingControl, 0, 0);
            */

            _systemsetting.ResumeLayout();
            _useraccount.ResumeLayout();
            //_PreSettingControl.ResumeLayout();

            settingControl1 = new EnsisFormation.Controls.SettingControl();
            settingControl1.SuspendLayout();
            settingControl1.Dock = DockStyle.Fill;
            settingControl1.Location = new Point(3, 3);
            settingControl1.Size = new Size(1491, 454);
            settingControl1.TabIndex = 1;
            tpPreSettingControl.Controls.Add(settingControl1);
            settingControl1.ResumeLayout();

            
        }

        private void SystemSettingControl_Load(object sender, EventArgs e)
        {
            tabSetting.SelectedIndex = 0;
        }
    }
}
