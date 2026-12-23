using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.form.CalibrationSubform
{
    public partial class frmSetErrorRange : Form
    {
        private float unitVolt = 10.0f;
        private float unitCurr = 10.0f;

        private int[] Volt_Before_RangeDA = new int[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
        private int[] Volt_Before_RangeAD = new int[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
        private int[] Volt_Before_RangeFB = new int[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];

        private int[] Volt_RangeDA = new int[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
        private int[] Volt_RangeAD = new int[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
        private int[] Volt_RangeFB = new int[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];

        private int[] Curr_Before_RangeDA = new int[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
        private int[] Curr_Before_RangeAD = new int[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
        private int[] Curr_Before_RangeFB = new int[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];

        private int[] Curr_RangeDA = new int[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
        private int[] Curr_RangeAD = new int[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
        private int[] Curr_RangeFB = new int[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];


        public frmSetErrorRange()
        {
            InitializeComponent();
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

        private void frmSetErrorRange_Load(object sender, EventArgs e)
        {
            // 24.05.13 range buffer 생성, 저장 시 buffer -> Program.calSetting으로 복사(프로그램을 끄지 않는 이상 text 수정 시 바로 저장이 되어버림)
            for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_RANGE_COUNT; i++)
            {
                Volt_Before_RangeDA[i] = Program.calSetting.rangeVolt_Before[i].rangeDA;
                Volt_Before_RangeAD[i] = Program.calSetting.rangeVolt_Before[i].rangeAD;
                Volt_Before_RangeFB[i] = Program.calSetting.rangeVolt_Before[i].rangeFB;

                Volt_RangeDA[i] = Program.calSetting.rangeVolt[i].rangeDA;
                Volt_RangeAD[i] = Program.calSetting.rangeVolt[i].rangeAD;
                Volt_RangeFB[i] = Program.calSetting.rangeVolt[i].rangeFB;
            }

            for (int i = 0; i < GlobalClass.MAX_CAL_CURR_RANGE_COUNT; i++)
            {
                Curr_Before_RangeDA[i] = Program.calSetting.rangeCurr_Before[i].rangeDA;
                Curr_Before_RangeAD[i] = Program.calSetting.rangeCurr_Before[i].rangeAD;
                Curr_Before_RangeFB[i] = Program.calSetting.rangeCurr_Before[i].rangeFB;

                Curr_RangeDA[i] = Program.calSetting.rangeCurr[i].rangeDA;
                Curr_RangeAD[i] = Program.calSetting.rangeCurr[i].rangeAD;
                Curr_RangeFB[i] = Program.calSetting.rangeCurr[i].rangeFB;
            }

            SetUnit();

            cbVoltRange.Items.Clear();
            for (int i = 0; i < Program.calSetting.rangeVolt.Count; i++) cbVoltRange.Items.Add($"Range #{(i + 1)}");
            if (cbVoltRange.Items.Count > 0) cbVoltRange.SelectedIndex = 0;

            cbCurrRange.Items.Clear();
            for (int i = 0; i < Program.calSetting.rangeCurr.Count; i++) cbCurrRange.Items.Add($"Range #{(i + 1)}");
            if (cbCurrRange.Items.Count > 0) cbCurrRange.SelectedIndex = 0;

            // before은 추 후 UI에서 error 판단 시 사용(24.03.12 기준), After는 SBC로 전송 및 UI error 판단 시 사용
            cbVoltRangeBefore.Items.Clear();
            for (int i = 0; i < Program.calSetting.rangeVolt_Before.Count; i++) cbVoltRangeBefore.Items.Add($"Range #{(i + 1)}");
            if (cbVoltRangeBefore.Items.Count > 0) cbVoltRangeBefore.SelectedIndex = 0;

            cbCurrRangeBefore.Items.Clear();
            for (int i = 0; i < Program.calSetting.rangeCurr_Before.Count; i++) cbCurrRangeBefore.Items.Add($"Range #{(i + 1)}");
            if (cbCurrRangeBefore.Items.Count > 0) cbCurrRangeBefore.SelectedIndex = 0;
        }

        private void SetUnit()
        {
            /*
            string unitVolt_str = string.Empty, unitCurr_str = string.Empty;
            if (SettingInfoClass.UnitVolt == PROGRAM_UNIT.mV) unitVolt_str = "(±mV)";
            else unitVolt_str = "(±V)";

            if (SettingInfoClass.UnitCurr == PROGRAM_UNIT.mV) unitCurr_str = "(±mA)";
            else unitCurr_str = "(±A)";

            label5.Text = "Range" + unitVolt_str;
            label4.Text = "Range" + unitVolt_str;

            label12.Text = "Range" + unitCurr_str;
            label13.Text = "Range" + unitCurr_str;

            unitVolt = GlobalFunctionClass.UnitValSet(SettingInfoClass.UnitVolt);
            unitCurr = GlobalFunctionClass.UnitValSet(SettingInfoClass.UnitCurr);*/
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // load
            CalibrationConfig readData = new CalibrationConfig();
            readData.shunt = new double[GlobalClass.MAX_CAL_SHUNT_POINT];
            readData.shuntActual = new double[GlobalClass.MAX_CAL_SHUNT_POINT];
            readData.serialNum = new int[GlobalClass.MAX_CAL_SHUNT_POINT];
            readData.rangeVolt = new CaliVoltageRange[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
            readData.rangeCurr = new CaliCurrentRange[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
            readData.rangeVoltBefore = new CaliBeforeRange[GlobalClass.MAX_CAL_VOLT_RANGE_COUNT];
            readData.rangeCurrBefore = new CaliBeforeRange[GlobalClass.MAX_CAL_CURR_RANGE_COUNT];
            for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_RANGE_COUNT; i++)
            {
                readData.rangeVolt[i].calCPoint = new double[GlobalClass.MAX_CAL_VOLT_CALI_POINT];
                readData.rangeVolt[i].checkCPoint = new double[GlobalClass.MAX_CAL_VOLT_CHECK_POINT];
            }
            for (int i = 0; i < GlobalClass.MAX_CAL_CURR_RANGE_COUNT; i++)
            {
                readData.rangeCurr[i].calCPoint = new double[GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT];
                readData.rangeCurr[i].checkCPoint = new double[GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT];
                readData.rangeCurr[i].calDcPoint = new double[GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT];
                readData.rangeCurr[i].checkDcPoint = new double[GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT];
            }
            try
            {
                // load
                using (FileStream fileStream = new FileStream(SettingInfoClass.CaliConfigPath, FileMode.Open))
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter();
                    readData = (CalibrationConfig)binaryFormatter.Deserialize(fileStream);
                }
                // save
                // before
                for (int i = 0; i < Program.calSetting.rangeVolt_Before.Count; i++)
                {
                    readData.rangeVoltBefore[i].rangeDA = Program.calSetting.rangeVolt_Before[i].rangeDA = Volt_Before_RangeDA[i];
                    readData.rangeVoltBefore[i].rangeAD = Program.calSetting.rangeVolt_Before[i].rangeAD = Volt_Before_RangeAD[i];
                    readData.rangeVoltBefore[i].rangeFB = Program.calSetting.rangeVolt_Before[i].rangeFB = Volt_Before_RangeFB[i];
                }
                for (int i = 0; i < Program.calSetting.rangeCurr_Before.Count; i++)
                {
                    readData.rangeCurrBefore[i].rangeDA = Program.calSetting.rangeCurr_Before[i].rangeDA = Curr_Before_RangeDA[i];
                    readData.rangeCurrBefore[i].rangeAD = Program.calSetting.rangeCurr_Before[i].rangeAD = Curr_Before_RangeAD[i];
                    readData.rangeCurrBefore[i].rangeFB = Program.calSetting.rangeCurr_Before[i].rangeFB = Curr_Before_RangeFB[i];
                }
                // after
                for (int i = 0; i < Program.calSetting.rangeVolt.Count; i++)
                {
                    readData.rangeVolt[i].rangeDA = Program.calSetting.rangeVolt[i].rangeDA = Volt_RangeDA[i];
                    readData.rangeVolt[i].rangeAD = Program.calSetting.rangeVolt[i].rangeAD = Volt_RangeAD[i];
                    readData.rangeVolt[i].rangeFB = Program.calSetting.rangeVolt[i].rangeFB = Volt_RangeFB[i];
                }
                for (int i = 0; i < Program.calSetting.rangeCurr.Count; i++)
                {
                    readData.rangeCurr[i].rangeDA = Program.calSetting.rangeCurr[i].rangeDA = Curr_RangeDA[i];
                    readData.rangeCurr[i].rangeAD = Program.calSetting.rangeCurr[i].rangeAD = Curr_RangeAD[i];
                    readData.rangeCurr[i].rangeFB = Program.calSetting.rangeCurr[i].rangeFB = Curr_RangeFB[i];
                }
                try
                {
                    using (FileStream fileStream = new FileStream(SettingInfoClass.CaliConfigPath, FileMode.Create))
                    {
                        BinaryFormatter binaryFormatter = new BinaryFormatter();
                        binaryFormatter.Serialize(fileStream, readData);
                    }
                    frmMessage fm = new frmMessage("Save OK");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
                catch (Exception ex)
                {
                    frmMessage fm = new frmMessage($"Save Fail\nException:{ex.Message}");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
            catch (FileNotFoundException)
            {
                try
                {
                    using (FileStream fileStream = new FileStream(SettingInfoClass.CaliConfigPath, FileMode.Create))
                    {
                        BinaryFormatter binaryFormatter = new BinaryFormatter();
                        binaryFormatter.Serialize(fileStream, readData);
                    }
                    Trace.WriteLine($"데이터가 성공적으로 저장되었습니다. 경로: {SettingInfoClass.CaliConfigPath}");
                }
                catch (Exception ex)
                {
                    frmMessage fm = new frmMessage($"Save Fail\nException:{ex.Message}");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
        }

        private void tbRange_TextChanged(object sender, EventArgs e)
        {
            TextBox t = sender as TextBox;
            int selRange = 0;
            switch (t.Name)
            {
                // before
                case nameof(tbVoltRangeDABefore):
                    {
                        selRange = cbVoltRangeBefore.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Volt_Before_RangeDA[selRange] = (int)(range * unitVolt);
                    }
                    break;
                case nameof(tbVoltRangeADBefore):
                    {
                        selRange = cbVoltRangeBefore.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Volt_Before_RangeAD[selRange] = (int)(range * unitVolt);
                    }
                    break;
                case nameof(tbCurrRangeDABefore):
                    {
                        selRange = cbCurrRangeBefore.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Curr_Before_RangeDA[selRange] = (int)(range * unitCurr);
                    }
                    break;
                case nameof(tbCurrRangeADBefore):
                    {
                        selRange = cbCurrRangeBefore.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Curr_Before_RangeAD[selRange] = (int)(range * unitCurr);
                    }
                    break;
                case nameof(tbVoltRangeFBBefore):
                    {
                        selRange = cbVoltRangeBefore.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Volt_Before_RangeFB[selRange] = (int)(range * unitVolt);
                    }
                    break;
                case nameof(tbCurrRangeFBBefore):
                    {
                        selRange = cbCurrRangeBefore.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Curr_Before_RangeFB[selRange] = (int)(range * unitCurr);
                    }
                    break;
                // after
                case nameof(tbVoltRangeDA):
                    {
                        selRange = cbVoltRange.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Volt_RangeDA[selRange] = (int)(range * unitVolt);
                    }
                    break;
                case nameof(tbVoltRangeAD):
                    {
                        selRange = cbVoltRange.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Volt_RangeAD[selRange] = (int)(range * unitVolt);
                    }
                    break;
                case nameof(tbCurrRangeDA):
                    {
                        selRange = cbCurrRange.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Curr_RangeDA[selRange] = (int)(range * unitCurr);
                    }
                    break;
                case nameof(tbCurrRangeAD):
                    {
                        selRange = cbCurrRange.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Curr_RangeAD[selRange] = (int)(range * unitCurr);
                    }
                    break;
                case nameof(tbVoltRangeFB):
                    {
                        selRange = cbVoltRange.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Volt_RangeFB[selRange] = (int)(range * unitVolt);
                    }
                    break;
                case nameof(tbCurrRangeFB):
                    {
                        selRange = cbCurrRange.SelectedIndex;
                        if (double.TryParse(t.Text, out double range)) Curr_RangeFB[selRange] = (int)(range * unitCurr);
                    }
                    break;
            }
        }

        private void cbRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            int selRange = cb.SelectedIndex;
            switch (cb.Name)
            {
                // before
                case nameof(cbVoltRangeBefore):
                    {
                        tbVoltRangeDABefore.Text = (Volt_Before_RangeDA[selRange] / unitVolt).ToString();
                        tbVoltRangeADBefore.Text = (Volt_Before_RangeAD[selRange] / unitVolt).ToString();
                        tbVoltRangeFBBefore.Text = (Volt_Before_RangeFB[selRange] / unitVolt).ToString();
                    }
                    break;
                case nameof(cbCurrRangeBefore):
                    {
                        tbCurrRangeDABefore.Text = (Curr_Before_RangeDA[selRange] / unitCurr).ToString();
                        tbCurrRangeADBefore.Text = (Curr_Before_RangeAD[selRange] / unitCurr).ToString();
                        tbCurrRangeFBBefore.Text = (Curr_Before_RangeFB[selRange] / unitCurr).ToString();
                    }
                    break;
                // after
                case nameof(cbVoltRange):
                    {
                        tbVoltRangeDA.Text = (Volt_RangeDA[selRange] / unitVolt).ToString();
                        tbVoltRangeAD.Text = (Volt_RangeAD[selRange] / unitVolt).ToString();
                        tbVoltRangeFB.Text = (Volt_RangeFB[selRange] / unitVolt).ToString();
                    }
                    break;
                case nameof(cbCurrRange):
                    {
                        tbCurrRangeDA.Text = (Curr_RangeDA[selRange] / unitCurr).ToString();
                        tbCurrRangeAD.Text = (Curr_RangeAD[selRange] / unitCurr).ToString();
                        tbCurrRangeFB.Text = (Curr_RangeFB[selRange] / unitCurr).ToString();
                    }
                    break;
            }
        }
    }
}
