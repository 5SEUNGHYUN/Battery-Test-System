using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.form
{
    public partial class frmVersionLog : Form
    {
        private string path = string.Empty;
        public frmVersionLog(string path)
        {
            InitializeComponent();
            this.path = path;
        }

        private void frmVersionLog_Load(object sender, EventArgs e)
        {
            try
            {
                string fileContent = File.ReadAllText(path);
                rtbVersionLog.Text = fileContent;
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage("Exception ex : " + ex.Message);
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }
    }
}
