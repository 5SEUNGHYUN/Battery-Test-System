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
//using Monitor.userclass;
using MonitorAnalysis.control;
using MonitorAnalysis.userclass;

namespace MonitorAnalysis
{
    public partial class MainForm : Form
    {
        AnalysisDataViewControl DataViewControl=new AnalysisDataViewControl();
        AnalysisSettingControl SettingControl=new AnalysisSettingControl();
        public MainForm()
        {
            InitializeComponent();

            //AnalysisSettingInfo.LocalPath = Monitor.userclass.GlobalFunctionClass.GetApplicationDir();
            string tempPath = Monitor.userclass.GlobalFunctionClass.GetApplicationDir();
            //DirectoryInfo parentDirectory = Directory.GetParent(tempPath);
            //DirectoryInfo parentDirectory2 = Directory.GetParent(parentDirectory.FullName);
            AnalysisSettingInfo.LocalPath = tempPath + "\\";
            AnalysisSettingInfo.IniPath = AnalysisSettingInfo.LocalPath + "config.ini";

            string read = Monitor.userclass.IniClass.GetIniValue("PATH", "CHART", AnalysisSettingInfo.IniPath);
            if (read.Length > 0) AnalysisSettingInfo.ChartPath = read;
            else
            {
                AnalysisSettingInfo.ChartPath = AnalysisSettingInfo.LocalPath + "LocalChart\\";
                Monitor.userclass.GlobalFunctionClass.FolderCreate(AnalysisSettingInfo.ChartPath);
                Monitor.userclass.IniClass.SetIniValue("PATH", "CHART", AnalysisSettingInfo.ChartPath, AnalysisSettingInfo.IniPath);
            }

            read = Monitor.userclass.IniClass.GetIniValue("INFO", "DATABASE_ENABLE", AnalysisSettingInfo.IniPath);
            if (read.Length > 0) AnalysisSettingInfo.DataBaseUse = (read.CompareTo("USE") == 0 ? true : false);
            else
            {
                Monitor.userclass.IniClass.SetIniValue("INFO", "DATABASE_ENABLE", (AnalysisSettingInfo.DataBaseUse) ? "USE" : "UNUSE", AnalysisSettingInfo.IniPath);
            }

            DataViewControl.SuspendLayout();
            DataViewControl.Visible = false;
            DataViewControl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(DataViewControl, 1, 0);

            SettingControl.SuspendLayout();
            SettingControl.Visible = false;
            SettingControl.Dock = DockStyle.Fill;
            tableLayoutPanel1.Controls.Add(SettingControl, 1, 0);

            SettingControl.ResumeLayout();
            DataViewControl.ResumeLayout();
            btnChart_Click(btnChart, null);
        }

        private void btnChart_Click(object sender, EventArgs e)
        {
            BCCustomControls.BCControls.BCButton btn = sender as BCCustomControls.BCControls.BCButton;
            switch(btn.Name)
            {
                case "btnChart":
                    DataViewControl.Visible = true;
                    SettingControl.Visible = false;
                    break;
                case "btnSetting":
                    DataViewControl.Visible = false;
                    SettingControl.Visible = true;
                    break;
            }
        }
    }
}
