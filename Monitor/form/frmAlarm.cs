using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Monitor.form
{
    public partial class frmAlarm : Form
    {
        List<AlarmPack> oldAlarmList = new List<AlarmPack>();
        List<AlarmPack> alarmlist = new List<AlarmPack>();

        public frmAlarm()
        {
            InitializeComponent();
            GlobalFunctionClass.DoubleBuffered(dgvRealTimeAlarm, true);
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

        private void frmAlarm_Load(object sender, EventArgs e)
        {
            AlarmLoad();
            dgvRealTimeAlarm.CurrentCell = null;
            timerRealData.Enabled = true;

            this.TopMost = cbAlarmPopup.Checked = SettingInfoClass.RealTimefrmFocus;
        }
        
        private void AlarmLoad()
        {
            alarmlist.Clear();
            {
                var list = GlobalClass.PCSAlarmsList();
                alarmlist.AddRange(list);
            }

            for (int i=0;i<GlobalClass.Chamber.Length;i++)
            {
                if(GlobalClass.Chamber[i].enable)
                {
                    var list =GlobalClass.Chamber[i].CurrentAlarmsList();
                    alarmlist.AddRange(list);
                }
            }
            if(!Enumerable.SequenceEqual(oldAlarmList, alarmlist))
            {
                dgvRealTimeAlarm.SuspendLayout();
                dgvRealTimeAlarm.Rows.Clear();

                int cnt = alarmlist.Count;
                for (int j = 0; j < cnt; j++)
                {
                    AlarmPack alarmPack = alarmlist[j];
                    object[] obj = new object[7];
                    obj[0] = alarmPack.occur_time.ToString("yyyy-MM-dd HH:mm:ss");
                    obj[1] = alarmPack.bay.ToString() + "-" + alarmPack.floor.ToString();

                    if (alarmPack.channel > 0)
                        obj[2] = alarmPack.source.ToString() + "(CH" + alarmPack.channel.ToString("D2") + ")";
                    else obj[2] = alarmPack.source.ToString();
                    obj[3] = alarmPack.id.ToString();
                    obj[4] = alarmPack.value.ToString();
                    obj[5] = alarmPack.category.ToString();
                    obj[6] = alarmPack.description;
                    dgvRealTimeAlarm.Rows.Add(obj);
                }

                dgvRealTimeAlarm.Sort(dgvRealTimeAlarm.Columns[0], ListSortDirection.Descending);
                dgvRealTimeAlarm.ResumeLayout();

                // 24.09.23 List 정렬 필요 occur time 기준
                alarmlist.Sort((x, y) => y.occur_time.CompareTo(x.occur_time)); // 내림차순 정렬
                oldAlarmList = alarmlist.ToList();

                this.WindowState = FormWindowState.Normal;
                this.BringToFront();
                this.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            int cnt = this.dgvRealTimeAlarm.SelectedRows.Count;
            DateTime clearTime = DateTime.Now;
            List<DataGridViewRow> remove_rows= new List<DataGridViewRow>();
            for (int i=0;i< cnt; i++)
            {
                int sel = dgvRealTimeAlarm.SelectedRows[i].Index;
                remove_rows.Add(dgvRealTimeAlarm.Rows[sel]);
                string val=dgvRealTimeAlarm.SelectedRows[i].Cells[2].Value.ToString().Split('(')[0];
                switch (val)
                {
                    case "PCS":
                        GlobalClass.PCSAlarmsRemove((EnumClass.ALARM_CODE)alarmlist[sel].index, clearTime);// index 안맞음, PCSAlarmList 받고나서 CurrentAlarmsList 받으니까 alarmList는 정렬이 안되어있음
                        GlobalClass.Chamber[0].RemoveAlarm((EnumClass.ALARM_CODE)alarmlist[sel].index, alarmlist[sel].channel, DateTime.Now); //기존 소스가 CHAMBER였을땐 없었으나, PCS로 수정하고 추가함 250808
                        break;
                    default:
                        for (int j = 0; j < GlobalClass.Chamber.Length; j++)
                        {
                            if (GlobalClass.Chamber[j].enable)
                            {
                                if ((alarmlist[sel].bay == GlobalClass.Chamber[j].bay) && (alarmlist[sel].floor == GlobalClass.Chamber[j].floor))
                                {
                                    GlobalClass.Chamber[j].RemoveAlarm((EnumClass.ALARM_CODE)alarmlist[sel].index, alarmlist[sel].channel, clearTime);
                                    GlobalClass.PCSAlarmsRemove((EnumClass.ALARM_CODE)alarmlist[sel].index, clearTime); //기존 소스가 CHAMBER였을땐 없었으나, PCS로 수정하고 추가함 250808
                                }
                            }
                        }
                        break;
                }
            }

            foreach(DataGridViewRow row in remove_rows) dgvRealTimeAlarm.Rows.Remove(row);
        }

        private void cbAlarmPopup_CheckedChanged(object sender, EventArgs e)
        {
            if (cbAlarmPopup.Checked)
            {
                this.TopMost = true;
                if (!SettingInfoClass.RealTimefrmFocus)
                {
                    SettingInfoClass.RealTimefrmFocus = true;
                    IniClass.SetIniValue("INFO", "REALTIME_ALARM_FOCUS", SettingInfoClass.RealTimefrmFocus ? "USE" : "UNUSE", SettingInfoClass.MESIniPath);
                }
            }
            else
            {
                this.TopMost = false;
                if (SettingInfoClass.RealTimefrmFocus)
                {
                    SettingInfoClass.RealTimefrmFocus = false;
                    IniClass.SetIniValue("INFO", "REALTIME_ALARM_FOCUS", SettingInfoClass.RealTimefrmFocus ? "USE" : "UNUSE", SettingInfoClass.MESIniPath);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            AlarmLoad();
        }
    }
}
