using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.form
{
    public partial class frmProgressbar : Form
    {
        public frmProgressbar(bool fwupdate)
        {
            InitializeComponent();
            if (fwupdate) timerClose.Enabled = true;
            else this.Text = "Loading...";
        }

        private void timerClose_Tick(object sender, EventArgs e)
        {
            if (QueueClass.FWUpdateEndQueue.Count > 0)
            {
                timerClose.Enabled = false;
                QueueClass.FWUpdateEndQueue.Dequeue();
                Close();
            }
        }

        public void StartProgressBar()
        {
            // Initialize the ProgressBar
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
        }

        public void UpdateProgress(int value)
        {
            progressBar1.Value = value;
            Invalidate();
        }
        public void UpdateProgressText(long value1, long value2)
        {
            this.Text = "Loading..."+(value1 / 1000000.0).ToString("F2") + "/" + (value2/1000000.0).ToString("F2")+"MB";
            Invalidate();
        }
        public void UpdateProgressText1(long value1, long value2)
        {
            this.Text = "Loading..." + value1.ToString() + "/" + value2.ToString();
            Invalidate();
        }

        public void CloseForm()
        {
            Close();
        }
    }
}
