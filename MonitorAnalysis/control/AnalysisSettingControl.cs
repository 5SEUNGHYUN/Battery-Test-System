using MonitorAnalysis.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonitorAnalysis.control
{
    public partial class AnalysisSettingControl : UserControl
    {
        public AnalysisSettingControl()
        {
            InitializeComponent();
        }

        private void AnalysisSettingControl_Load(object sender, EventArgs e)
        {
            tbLocalChartPath.Text = AnalysisSettingInfo.ChartPath;
            cbChartDBUse.Checked = AnalysisSettingInfo.DataBaseUse;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AnalysisSettingInfo.ChartPath=tbLocalChartPath.Text;
            Monitor.userclass.IniClass.SetIniValue("PATH", "CHART", AnalysisSettingInfo.ChartPath, AnalysisSettingInfo.IniPath);
            AnalysisSettingInfo.DataBaseUse = cbChartDBUse.Checked;
            Monitor.userclass.IniClass.SetIniValue("INFO", "DATABASE_ENABLE", (AnalysisSettingInfo.DataBaseUse) ? "USE" : "UNUSE", AnalysisSettingInfo.IniPath);
        }

        private void btnLocalChartPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.SelectedPath = AnalysisSettingInfo.ChartPath;
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                tbLocalChartPath.Text = fbd.SelectedPath + "\\";
            }
        }
    }
}
