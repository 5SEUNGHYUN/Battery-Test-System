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

namespace Monitor.form
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            if (SettingInfoClass.SiteSelect == SITE_SELECT.PRE_FA3)
                pictureBox1.Image = Properties.Resources.Jastech_logo;

            UpdateControlTexts(this.Controls, SettingInfoClass.LANG);
        }

        private void UpdateControlTexts(Control.ControlCollection controls, string culture)
        {
            foreach (Control control in controls)
            {
                if (control is Button || control is Label || control is CheckBox || control is RadioButton || control is BCCustomControls.BCControls.BCToggleButton)
                {
                    if (control is BCCustomControls.BCControls.BCToggleButton)
                    {
                        string key1 = control.Name + "On";
                        string key2 = control.Name + "Off";
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text1 = ResourceManagerHelper.GetString(key1, culture);
                        string text2 = ResourceManagerHelper.GetString(key2, culture);
                        if (text1 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OnText = text1;
                        if (text2 != null) ((BCCustomControls.BCControls.BCToggleButton)control).OffText = text2;
                    }
                    else
                    {
                        string key = control.Name;
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text = ResourceManagerHelper.GetString(key, culture);
                        if (text != null) control.Text = text;
                    }
                }

                if (control.Controls.Count > 0)
                {
                    UpdateControlTexts(control.Controls, culture);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userId = txtUser.Text;
            string password = txtPassword.Text;

            if (userId == null || userId.Length == 0)
            {
                frmMessage fm = new frmMessage("Warning(accountInputEmptyError)");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
                return;
            }

            if (password == null || password.Length == 0)
            {
                frmMessage fm = new frmMessage("Warning(passwordInputEmptyError)");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
                return;
            }

            // ID와 Password를 검색하여 사용자를 찾음
            UserAccountData user = GlobalClass.UserAccountInfo.Find(u => u.ID == userId && u.Password == password);

            if (!user.Equals(default(UserAccountData)))
            {
                SettingInfoClass.User_ID = user.ID;
                SettingInfoClass.User_PASSWORD = user.Password;
                SettingInfoClass.User_Grade = user.Grade;
                LogClass.LogAdd("Login Success ID : " + SettingInfoClass.User_ID + ", Grade : " + SettingInfoClass.User_Grade, HISTORY_LEVEL.HIGH);
                this.DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                frmMessage fm = new frmMessage("Invalid ID or Password");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.LineFeed)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.LineFeed)
            {
                btnLogin_Click(null, null);
            }
        }
    }
}
