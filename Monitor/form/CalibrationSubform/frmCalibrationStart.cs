using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;

namespace Monitor.form.CalibrationSubform
{
    public partial class frmCalibrationStart : Form
    {
        #region Private Fields
        private int boxsel = 0;
        private bool set = true;
        private bool reset = false;
        #endregion

        #region Public member method
        #endregion
        public frmCalibrationStart(int boxsel, string trayID)
        {
            InitializeComponent();
            this.boxsel = boxsel;
            GlobalFunctionClass.DoubleBuffered(dgvChSelect, true);

            //lbStageNo.Text = stageNum.ToString("D3");
            tbTrayID.Text = trayID;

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

        private void frmCalibrationStart_Load(object sender, EventArgs e)
        {
            cbVoltRange.Items.Clear();
            cbVoltRange.Items.Add("All Range");
            for (int i = 0; i < Program.calSetting.rangeVolt.Count; i++) cbVoltRange.Items.Add($"Range #{(i + 1)}");
            cbCurrRange.Items.Clear();
            cbCurrRange.Items.Add("All Range");
            for (int i = 0; i < Program.calSetting.rangeCurr.Count; i++) cbCurrRange.Items.Add($"Range #{(i + 1)}");


            dgvChSelect.Rows.Add(6);
            int row_index = 0;
            foreach (DataGridViewRow row in dgvChSelect.Rows)
            {
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    row.Cells[i].Value = (row_index * dgvChSelect.ColumnCount + i + 1);
                    row.Cells[i].Selected = true;
                }
                row_index++;
            }
            dgvChSelect_MouseUp(null, null);
            cbCaliControlOption.SelectedIndex = cbChargeIndex.SelectedIndex = cbVoltRange.SelectedIndex = cbCurrRange.SelectedIndex = 0;
        }

        private (bool result, bool fault) HV_Status_Check(int boxsel, int checkstate)
        {
            bool ret = false;
            bool fault = false;

            var hvdata = GlobalClass.Chamber[boxsel].Box.mnt.hv_status;
            for (int i = 0; i < GlobalClass.MAX_HV_CNT; i++)
            {
                if (hvdata[i].status != (int)HV_STATUS_INDEX.None && hvdata[i].status != checkstate)
                {
                    if (hvdata[i].status == (int)HV_STATUS_INDEX.Fault)
                    {
                        fault = true;
                        break;
                    }
                    else // stop, (ready or run) case
                    {
                        ret = false;
                        break;
                    }
                }
                else ret = true; // none, (ready or run) case
            }
            return (ret, fault);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            
            switch (b.Name)
            {
                case nameof(btnStart):
                    // save
                    int CurrentCh = GlobalClass.Chamber[boxsel].Box.cal_head.ch;
                    string ch = string.Empty;
                    int row_index = 0;
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                    {
                        GlobalClass.Chamber[boxsel].Box.cal_after_ret[i].success = (byte)EnumClass.CALI_CHANNEL_STATE.NONE;    // before data는 건드리면 안된다 하심 2024.06.03
                    }
                    //Array.Clear(GlobalClass.Chamber[boxsel].Box.cal_after_ret, 0, GlobalClass.Chamber[boxsel].Box.cal_after_ret.Length);
                    //Array.Clear(GlobalClass.Chamber[boxsel].Box.cal_before_ret, 0, GlobalClass.Chamber[boxsel].Box.cal_before_ret.Length);

                    bool[] cell_select = new bool[GlobalClass.MAX_CHANNEL];
                    foreach (DataGridViewRow row in dgvChSelect.Rows)
                    {
                        for (int i = 0; i < row.Cells.Count; i++)
                        {
                            if (row.Cells[i].Style.BackColor == Color.Lime)
                            {
                                ch += (row_index * dgvChSelect.ColumnCount + i + 1).ToString() + ",";
                                cell_select[row_index * dgvChSelect.ColumnCount + i] = true;
                            }
                            else cell_select[row_index * dgvChSelect.ColumnCount + i] = false;
                        }
                        row_index++;
                    }
                    int remesureCnt = 0;
                    int.TryParse(tbReCount.Text, out remesureCnt);

                    GlobalClass.Chamber[boxsel].CellSelect(cell_select);
                    GlobalClass.Chamber[boxsel].CaliCtrlOption = cbCaliControlOption.SelectedIndex + 4; // Apply 버튼 enable 할 때 Program.calSetting.controlOption 써도 되는지 잘 모르겠어서 일단 이거에 저장 20240724
                    Program.calSetting.controlOption = cbCaliControlOption.SelectedIndex + 4; // 4,5,6 use 4:cal+check,5:cal,6:check - cal+check 인 경우 real에 check만 올라옴, cal만 있는 경우 real에 cal만 올라옴
                    Program.calSetting.chargeIndex = cbChargeIndex.SelectedIndex;
                    Program.calSetting.useVoltRange = cbVoltRange.SelectedIndex;
                    Program.calSetting.useCurrRange = cbCurrRange.SelectedIndex;
                    Program.calSetting.ch = ch;
                    Program.calSetting.remesureCnt = remesureCnt;
                    Program.calSetting.multiMode = togMultMode.Checked;
                    this.DialogResult = DialogResult.OK;
                    Close();
                    break;
                case nameof(btnCancel):
                    Close();
                    break;
            }
        }

        private void dgvChSelect_MouseUp(object sender, MouseEventArgs e)
        {
            foreach (DataGridViewRow row in dgvChSelect.Rows)
            {
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    if (row.Cells[i].Selected) row.Cells[i].Style.BackColor = Color.Lime;
                    else row.Cells[i].Style.BackColor = Color.White;
                }
            }
        }
    }
}
