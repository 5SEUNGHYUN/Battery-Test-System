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
    public partial class frmSetPoint : Form
    {
        private bool autoPair = false;
        private CalibrationConfig readData = new CalibrationConfig();
        private bool changeCheck = false;

        private float unitVolt = 1.0f;
        private float unitCurr = 1.0f;
        private float unitRes = 1.0f;

        public bool ChangeCheck()
        {
            return changeCheck;
        }

        public frmSetPoint()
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

        private void frmSetPoint_Load(object sender, EventArgs e)
        {
            // initial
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


            SetUnit();

            // load 필요
            DataLoad(SettingInfoClass.CaliConfigPath);

            dgvSetOhmT.Rows.Add(GlobalClass.MAX_CAL_SHUNT_POINT);
            dgvSetOhmA.Rows.Add(GlobalClass.MAX_CAL_SHUNT_POINT);
            dgvSetSerial.Rows.Add(GlobalClass.MAX_CAL_SHUNT_POINT);

            cbSetVoltCalPnt.Items.Clear();
            cbSetVoltChkPnt.Items.Clear();
            cbSetCurrCalPnt.Items.Clear();
            cbSetCurrChkPnt.Items.Clear();

            for (int i = 0; i < Program.calSetting.rangeVolt.Count; i++)
            {
                cbSetVoltCalPnt.Items.Add($"Range #{(i + 1)}");
                cbSetVoltChkPnt.Items.Add($"Range #{(i + 1)}");
            }
            if (cbSetVoltCalPnt.Items.Count > 0) cbSetVoltCalPnt.SelectedIndex = 0;
            if (cbSetVoltChkPnt.Items.Count > 0) cbSetVoltChkPnt.SelectedIndex = 0;

            for (int i = 0; i < Program.calSetting.rangeCurr.Count; i++)
            {
                cbSetCurrCalPnt.Items.Add($"Range #{(i + 1)}");
                cbSetCurrChkPnt.Items.Add($"Range #{(i + 1)}");
            }
            // 24.04.18 range 반대로 - 마지막 index로 세팅
            if (cbSetCurrCalPnt.Items.Count > 0) cbSetCurrCalPnt.SelectedIndex = 2;
            if (cbSetCurrChkPnt.Items.Count > 0) cbSetCurrChkPnt.SelectedIndex = 2;

            for (int i = 0; i < dgvSetOhmT.Rows.Count; i++)
            {
                dgvSetOhmT.Rows[i].HeaderCell.Value = (i + 1).ToString();
                dgvSetOhmA.Rows[i].HeaderCell.Value = (i + 1).ToString();
                dgvSetSerial.Rows[i].HeaderCell.Value = (i + 1).ToString();

                dgvSetOhmT.Rows[i].Cells[0].Value = (Program.calSetting.theoreticalOhm[i] / unitRes).ToString("F1");
                dgvSetOhmA.Rows[i].Cells[0].Value = (Program.calSetting.actualOhm[i] / unitRes).ToString("F1");
                dgvSetSerial.Rows[i].Cells[0].Value = Program.calSetting.serialNum[i].ToString();
            }
        }

        public void SetUnit()
        {
            /*
            string unitVolt_str = string.Empty, unitCurr_str = string.Empty, unitRes_str;
            if (SettingInfoClass.UnitVolt == PROGRAM_UNIT.mV) unitVolt_str = " (mV)";
            else unitVolt_str = " (V)";

            if (SettingInfoClass.UnitCurr == PROGRAM_UNIT.mV) unitCurr_str = " (mA)";
            else unitCurr_str = " (A)";

            if (SettingInfoClass.UnitRes == PROGRAM_UNIT.mV) unitRes_str = " (mΩ)";
            else unitRes_str = " (Ω)";

            label1.Text = "Cali Point" + unitVolt_str;
            label2.Text = "Check Point" + unitVolt_str;

            label3.Text = "Cali Point" + unitCurr_str;
            label4.Text = "Check Point" + unitCurr_str;

            label5.Text = "Theory value" + unitRes_str;
            label6.Text = "Real Value" + unitRes_str;

            unitVolt = GlobalFunctionClass.UnitFileSet(SettingInfoClass.UnitVolt);
            unitCurr = GlobalFunctionClass.UnitFileSet(SettingInfoClass.UnitCurr);
            unitRes = GlobalFunctionClass.UnitFileSet(SettingInfoClass.UnitRes);
            */
        }

        private void frmSetPoint_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 저장했던 데이터 최신화 시키기
            DataLoad(SettingInfoClass.CaliConfigPath);
        }

        public bool DataSave(string path)
        {
            bool ret = false;

            for (int i = 0; i < Program.calSetting.rangeVolt.Count; i++)
            {
                // 24.08.27 count 초기화 삭제, current range3 point : 0 값도 사용으로 인해 count는 실제로 변경이 있을때 처리 - YTH
                for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                {
                    readData.rangeVolt[i].calCPoint[j] = Math.Round(Program.calSetting.rangeVolt[i].calCPoint[j], 1);
                }
                for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CHECK_POINT; j++)
                {
                    readData.rangeVolt[i].checkCPoint[j] = Math.Round(Program.calSetting.rangeVolt[i].checkCPoint[j], 1);
                }
                readData.rangeVolt[i].calCPointCnt = Program.calSetting.rangeVolt[i].calCPointCnt;
                readData.rangeVolt[i].checkCPointCnt = Program.calSetting.rangeVolt[i].checkCPointCnt;
            }

            for (int i = 0; i < Program.calSetting.rangeCurr.Count; i++)
            {
                for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; j++)
                {
                    readData.rangeCurr[i].calCPoint[j] = Math.Round(Program.calSetting.rangeCurr[i].calCPoint[j], 1);
                }
                for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; j++)
                {
                    readData.rangeCurr[i].calDcPoint[j] = Math.Round(Program.calSetting.rangeCurr[i].calDcPoint[j], 1);
                }
                for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; j++)
                {
                    readData.rangeCurr[i].checkCPoint[j] = Math.Round(Program.calSetting.rangeCurr[i].checkCPoint[j], 1);
                }
                for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; j++)
                {
                    readData.rangeCurr[i].checkDcPoint[j] = Math.Round(Program.calSetting.rangeCurr[i].checkDcPoint[j], 1);
                }

                readData.rangeCurr[i].calCPointCnt = Program.calSetting.rangeCurr[i].calCPointCnt;
                readData.rangeCurr[i].checkCPointCnt = Program.calSetting.rangeCurr[i].checkCPointCnt;

                readData.rangeCurr[i].calDcPointCnt = Program.calSetting.rangeCurr[i].calDcPointCnt;
                readData.rangeCurr[i].checkDcPointCnt = Program.calSetting.rangeCurr[i].checkDcPointCnt;
            }
            for (int i = 0; i < GlobalClass.MAX_CAL_SHUNT_POINT; i++)
            {
                readData.shunt[i] = Math.Round(Program.calSetting.theoreticalOhm[i], 1);
                readData.shuntActual[i] = Math.Round(Program.calSetting.actualOhm[i], 1);
                readData.serialNum[i] = Program.calSetting.serialNum[i];
            }

            try
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Create))
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter();
                    binaryFormatter.Serialize(fileStream, readData);
                }
                Trace.WriteLine($"데이터가 성공적으로 저장되었습니다. 경로: {path}");
                ret = true;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"데이터 저장 중 오류 발생: {ex.Message}");
                ret = false;
            }
            return ret;
        }

        public bool DataLoad(string path)
        {
            bool ret = false;
            try
            {
                // load
                using (FileStream fileStream = new FileStream(path, FileMode.Open))
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter();
                    readData = (CalibrationConfig)binaryFormatter.Deserialize(fileStream);
                }
                for (int i = 0; i < Program.calSetting.rangeVolt.Count; i++)
                {
                    for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CALI_POINT; j++)
                    {
                        Program.calSetting.rangeVolt[i].calCPoint[j] = readData.rangeVolt[i].calCPoint[j];
                    }
                    for (int j = 0; j < GlobalClass.MAX_CAL_VOLT_CHECK_POINT; j++)
                    {
                        Program.calSetting.rangeVolt[i].checkCPoint[j] = readData.rangeVolt[i].checkCPoint[j];
                    }
                    Program.calSetting.rangeVolt[i].calCPointCnt = readData.rangeVolt[i].calCPointCnt;
                    Program.calSetting.rangeVolt[i].checkCPointCnt = readData.rangeVolt[i].checkCPointCnt;
                }

                for (int i = 0; i < Program.calSetting.rangeCurr.Count; i++)
                {
                    for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; j++)
                        Program.calSetting.rangeCurr[i].calCPoint[j] = readData.rangeCurr[i].calCPoint[j];
                    for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; j++)
                        Program.calSetting.rangeCurr[i].calDcPoint[j] = readData.rangeCurr[i].calDcPoint[j];
                    for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; j++)
                        Program.calSetting.rangeCurr[i].checkCPoint[j] = readData.rangeCurr[i].checkCPoint[j];
                    for (int j = 0; j < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; j++)
                        Program.calSetting.rangeCurr[i].checkDcPoint[j] = readData.rangeCurr[i].checkDcPoint[j];

                    Program.calSetting.rangeCurr[i].calCPointCnt = readData.rangeCurr[i].calCPointCnt;
                    Program.calSetting.rangeCurr[i].checkCPointCnt = readData.rangeCurr[i].checkCPointCnt;

                    Program.calSetting.rangeCurr[i].calDcPointCnt = readData.rangeCurr[i].calDcPointCnt;
                    Program.calSetting.rangeCurr[i].checkDcPointCnt = readData.rangeCurr[i].checkDcPointCnt;
                }
                for (int i = 0; i < GlobalClass.MAX_CAL_SHUNT_POINT; i++)
                {
                    Program.calSetting.theoreticalOhm[i] = readData.shunt[i];
                    Program.calSetting.actualOhm[i] = readData.shuntActual[i];
                    Program.calSetting.serialNum[i] = readData.serialNum[i];
                }

                Trace.WriteLine($"데이터가 성공적으로 로드되었습니다. 경로: {path}");
                ret = true;
            }
            catch (FileNotFoundException)
            {
                ret = false;
                Trace.WriteLine($"데이터 로드 중 오류 발생 - 파일 없음");
            }
            catch (Exception ex)
            {
                ret = false;
                Trace.WriteLine($"데이터 로드 중 오류 발생: {ex.Message}");
            }
            return ret;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbSetPoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox c = sender as ComboBox;
            int sel = c.SelectedIndex;
            switch (c.Name)
            {
                case nameof(cbSetVoltCalPnt):
                    {
                        if (Program.calSetting.rangeVolt[sel].calCPointCnt == GlobalClass.MAX_CAL_VOLT_CALI_POINT) dgvSetVoltCalPnt.AllowUserToAddRows = false;
                        else dgvSetVoltCalPnt.AllowUserToAddRows = true;
                        dgvSetVoltCalPnt.SuspendLayout();
                        if (Program.calSetting.rangeVolt[sel].calCPointCnt > 0)
                        {
                            int Cnt = Program.calSetting.rangeVolt[sel].calCPointCnt;
                            dgvSetVoltCalPnt.Rows.Clear();
                            dgvSetVoltCalPnt.Rows.Add(Cnt);
                            for (int i = 0; i < dgvSetVoltCalPnt.Rows.Count; i++)
                            {
                                dgvSetVoltCalPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                if (i < Cnt) dgvSetVoltCalPnt.Rows[i].Cells[0].Value = (Program.calSetting.rangeVolt[sel].calCPoint[i] / unitVolt).ToString();
                                else dgvSetVoltCalPnt.Rows[i].Cells[0].Value = "";
                            }
                        }
                        else
                        {
                            for (int i = 0; i < Program.calSetting.rangeVolt[sel].calCPointCnt; i++)
                            {
                                dgvSetVoltCalPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetVoltCalPnt.Rows[i].Cells[0].Value = "";
                            }
                        }
                        dgvSetVoltCalPnt.ResumeLayout();
                    }
                    break;
                case nameof(cbSetVoltChkPnt):
                    {
                        if (Program.calSetting.rangeVolt[sel].checkCPointCnt == GlobalClass.MAX_CAL_VOLT_CHECK_POINT) dgvSetVoltChkPnt.AllowUserToAddRows = false;
                        else dgvSetVoltChkPnt.AllowUserToAddRows = true;
                        dgvSetVoltChkPnt.SuspendLayout();
                        if (Program.calSetting.rangeVolt[sel].checkCPointCnt > 0)
                        {
                            int Cnt = Program.calSetting.rangeVolt[sel].checkCPointCnt;
                            dgvSetVoltChkPnt.Rows.Clear();
                            dgvSetVoltChkPnt.Rows.Add(Cnt);
                            for (int i = 0; i < dgvSetVoltChkPnt.Rows.Count; i++)
                            {
                                dgvSetVoltChkPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                if (i < Cnt) dgvSetVoltChkPnt.Rows[i].Cells[0].Value = (Program.calSetting.rangeVolt[sel].checkCPoint[i] / unitVolt).ToString();
                                else dgvSetVoltChkPnt.Rows[i].Cells[0].Value = "";
                            }
                        }
                        else
                        {
                            for (int i = 0; i < Program.calSetting.rangeVolt[sel].checkCPointCnt; i++)
                            {
                                dgvSetVoltChkPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetVoltChkPnt.Rows[i].Cells[0].Value = "";
                            }
                        }
                        dgvSetVoltChkPnt.ResumeLayout();
                    }
                    break;
                case nameof(cbSetCurrCalPnt):
                    {
                        dgvSetCurrCalPnt.SuspendLayout();
                        dgvSetCurrCalPnt.Rows.Clear();
                        int cCnt = Program.calSetting.rangeCurr[sel].calCPointCnt;
                        int dcCnt = Program.calSetting.rangeCurr[sel].calDcPointCnt;
                        if (cCnt + dcCnt == GlobalClass.MAX_CAL_CURRENT_TOTAL_CALI_POINT) dgvSetCurrCalPnt.AllowUserToAddRows = false;
                        else dgvSetCurrCalPnt.AllowUserToAddRows = true;
                        if (cCnt + dcCnt > 0)
                        {
                            int cnt = cCnt + dcCnt;
                            dgvSetCurrCalPnt.Rows.Add(cnt);
                            for (int i = 0; i < dgvSetCurrCalPnt.Rows.Count; i++)
                            {
                                dgvSetCurrCalPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetCurrCalPnt.Rows[i].Cells[0].Value = "";
                            }
                            for (int i = 0; i < dcCnt; i++)
                            {
                                dgvSetCurrCalPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetCurrCalPnt.Rows[i].Cells[0].Value = (Program.calSetting.rangeCurr[sel].calDcPoint[i] / unitCurr).ToString();
                            }
                            for (int i = 0; i < cCnt; i++)
                            {
                                dgvSetCurrCalPnt.Rows[i + dcCnt].HeaderCell.Value = (i + dcCnt + 1).ToString();
                                dgvSetCurrCalPnt.Rows[i + dcCnt].Cells[0].Value = (Program.calSetting.rangeCurr[sel].calCPoint[i] / unitCurr).ToString();
                            }
                        }
                        else
                        {
                            int cnt = cCnt + dcCnt;
                            for (int i = 0; i < cnt; i++)
                            {
                                dgvSetCurrCalPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetCurrCalPnt.Rows[i].Cells[0].Value = "";
                            }
                        }
                        dgvSetCurrCalPnt.ResumeLayout();
                    }
                    break;
                case nameof(cbSetCurrChkPnt):
                    {
                        dgvSetCurrChkPnt.SuspendLayout();
                        dgvSetCurrChkPnt.Rows.Clear();
                        int cCnt = Program.calSetting.rangeCurr[sel].checkCPointCnt;
                        int dcCnt = Program.calSetting.rangeCurr[sel].checkDcPointCnt;
                        if (cCnt + dcCnt == GlobalClass.MAX_CAL_CURRENT_TOTAL_CHECK_POINT) dgvSetCurrChkPnt.AllowUserToAddRows = false;
                        else dgvSetCurrChkPnt.AllowUserToAddRows = true;
                        if (cCnt + dcCnt > 0)
                        {
                            dgvSetCurrChkPnt.Rows.Add(cCnt + dcCnt);
                            for (int i = 0; i < dgvSetCurrChkPnt.Rows.Count; i++)
                            {
                                dgvSetCurrChkPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetCurrChkPnt.Rows[i].Cells[0].Value = "";
                            }
                            for (int i = 0; i < dcCnt; i++)
                            {
                                dgvSetCurrChkPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetCurrChkPnt.Rows[i].Cells[0].Value = (Program.calSetting.rangeCurr[sel].checkDcPoint[i] / unitCurr).ToString();
                            }
                            for (int i = 0; i < cCnt; i++)
                            {
                                dgvSetCurrChkPnt.Rows[i + dcCnt].HeaderCell.Value = (i + dcCnt + 1).ToString();
                                dgvSetCurrChkPnt.Rows[i + dcCnt].Cells[0].Value = (Program.calSetting.rangeCurr[sel].checkCPoint[i] / unitCurr).ToString();
                            }
                        }
                        else
                        {
                            for (int i = 0; i < dgvSetCurrChkPnt.Rows.Count; i++)
                            {
                                dgvSetCurrChkPnt.Rows[i].HeaderCell.Value = (i + 1).ToString();
                                dgvSetCurrChkPnt.Rows[i].Cells[0].Value = "";
                            }
                        }
                        dgvSetCurrChkPnt.ResumeLayout();
                    }
                    break;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("Save Start " + DateTime.Now.ToString("HH:mm:ss.fff"));
            try
            {

                #region save
                bool ret = DataSave(SettingInfoClass.CaliConfigPath);
                #endregion
                if (ret)
                {
                    frmMessage fm = new frmMessage("Save OK");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
                else
                {
                    frmMessage fm = new frmMessage($"Save Fail");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage($"Save Fail\nException:{ex.Message}");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            Trace.WriteLine("Save End" + DateTime.Now.ToString("HH:mm:ss.fff"));
            changeCheck = true;
        }

        private void dgvSet_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if ((e.ColumnIndex >= 0) && (e.RowIndex >= 0))
            {
                switch (dgv.Name)
                {
                    // max 설정 필요
                    // 24.04.17 PNE 표준화 - 행 생성, 정렬, autopair 추가
                    case nameof(dgvSetOhmT):
                        {
                            if (dgvSetOhmT[e.ColumnIndex, e.RowIndex].Value != null && double.TryParse(dgvSetOhmT[e.ColumnIndex, e.RowIndex].Value.ToString(), out double point))
                                Program.calSetting.theoreticalOhm[e.RowIndex] = point * unitRes;
                            else Program.calSetting.theoreticalOhm[e.RowIndex] = 0;
                        }
                        break;
                    case nameof(dgvSetOhmA):
                        {
                            if (dgvSetOhmA[e.ColumnIndex, e.RowIndex].Value != null && double.TryParse(dgvSetOhmA[e.ColumnIndex, e.RowIndex].Value.ToString(), out double point))
                                Program.calSetting.actualOhm[e.RowIndex] = point * unitRes;
                            else Program.calSetting.actualOhm[e.RowIndex] = 0;
                        }
                        break;
                    case nameof(dgvSetSerial):
                        {
                            if (dgvSetSerial[e.ColumnIndex, e.RowIndex].Value != null && int.TryParse(dgvSetSerial[e.ColumnIndex, e.RowIndex].Value.ToString(), out int point))
                                Program.calSetting.serialNum[e.RowIndex] = point;
                            else Program.calSetting.serialNum[e.RowIndex] = 0;
                        }
                        break;
                }
            }
        }

        private object originalValue;
        private void dgvSetCurrCalPnt_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            int sel_range = 0;
            if ((e.ColumnIndex >= 0) && (e.RowIndex >= 0))
            {
                switch (dgv.Name)
                {
                    // max 설정 필요
                    case nameof(dgvSetCurrCalPnt):
                        {

                            cbSetCurrCalPnt.Enabled = false;
                            originalValue = dgv[e.ColumnIndex, e.RowIndex].Value;
                        }
                        break;
                    case nameof(dgvSetCurrChkPnt):
                        {
                            cbSetCurrChkPnt.Enabled = false;
                            originalValue = dgv[e.ColumnIndex, e.RowIndex].Value;
                        }
                        break;
                }
            }
        }

        private void SortRowsByColumn(DataGridView dgv, int columnIndex)
        {
            
            List<double> cellValues = new List<double>();
            foreach (DataGridViewRow row in dgv.Rows)
            {
                object cellValue = row.Cells[columnIndex].Value;

                if (cellValue != null && double.TryParse(cellValue.ToString(), out double value))
                {
                    cellValues.Add(value);
                }
            }
            // 0은 맨뒤로 람다식
            // 24.08.27 0 처리 추가 - YTH
            cellValues.Sort((x, y) =>
            {
                //if (x == 0 && y != 0)
                //{
                //    return 1;
                //}
                //else if (x != 0 && y == 0)
                //{
                //    return -1;
                //}
                //else
                {
                    return x.CompareTo(y);
                }
            });
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                dgv.Rows[i].HeaderCell.Value = (i + 1).ToString();
                if (i < cellValues.Count)
                    dgv.Rows[i].Cells[columnIndex].Value = cellValues[i];
                else
                    dgv.Rows[i].Cells[columnIndex].Value = "";
            }
        }

        enum LimitResult
        {
            PASS = 0,
            LOWLIMIT,
            HIGHLIMIT
        }

        private LimitResult LimitCheck(DataGridView dgv, int col, int row, int range, bool curr, bool cali, ref string msg)
        {
            LimitResult ret = LimitResult.PASS;
            if (curr)
            {
                if (dgv[col, row].Value != null && double.TryParse(dgv[col, row].Value.ToString(), out double value))
                {
                    double lowLimit = 0;
                    double highLimit = 0;

                    switch (range)
                    {
                        case 0: // range 1
                            {
                                if (cali) // cali point
                                {
                                    if (value >= 0) // charge
                                    {
                                        lowLimit = GlobalClass.CURR_CALI_RANGE1_LOW_LIMIT / unitCurr;
                                        highLimit = GlobalClass.CURR_CALI_RANGE1_HIGH_LIMIT / unitCurr;
                                    }
                                    else // discharge
                                    {
                                        lowLimit = GlobalClass.CURR_CALI_RANGE1_HIGH_LIMIT / unitCurr * -1;
                                        highLimit = GlobalClass.CURR_CALI_RANGE1_LOW_LIMIT / unitCurr * -1;
                                    }
                                }
                                else // check point
                                {
                                    if (value >= 0)
                                    {
                                        lowLimit = GlobalClass.CURR_CHECK_RANGE1_LOW_LIMIT / unitCurr;
                                        highLimit = GlobalClass.CURR_CHECK_RANGE1_HIGH_LIMIT / unitCurr;
                                    }
                                    else
                                    {
                                        lowLimit = GlobalClass.CURR_CHECK_RANGE1_HIGH_LIMIT / unitCurr * -1;
                                        highLimit = GlobalClass.CURR_CHECK_RANGE1_LOW_LIMIT / unitCurr * -1;
                                    }
                                }
                            }
                            break;
                        case 1: // range 2
                            {
                                if (cali)
                                {
                                    if (value >= 0)
                                    {
                                        lowLimit = GlobalClass.CURR_CALI_RANGE2_LOW_LIMIT / unitCurr;
                                        highLimit = GlobalClass.CURR_CALI_RANGE2_HIGH_LIMIT / unitCurr;
                                    }
                                    else
                                    {
                                        lowLimit = GlobalClass.CURR_CALI_RANGE2_HIGH_LIMIT / unitCurr * -1;
                                        highLimit = GlobalClass.CURR_CALI_RANGE2_LOW_LIMIT / unitCurr * -1;
                                    }
                                }
                                else
                                {
                                    if (value >= 0)
                                    {
                                        lowLimit = GlobalClass.CURR_CHECK_RANGE2_LOW_LIMIT / unitCurr;
                                        highLimit = GlobalClass.CURR_CHECK_RANGE2_HIGH_LIMIT / unitCurr;
                                    }
                                    else
                                    {
                                        lowLimit = GlobalClass.CURR_CHECK_RANGE2_HIGH_LIMIT / unitCurr * -1;
                                        highLimit = GlobalClass.CURR_CHECK_RANGE2_LOW_LIMIT / unitCurr * -1;
                                    }
                                }
                            }
                            break;
                        case 2: // range 3
                            {
                                if (cali)
                                {
                                    if (value >= 0)
                                    {
                                        lowLimit = GlobalClass.CURR_CALI_RANGE3_LOW_LIMIT / unitCurr;
                                        highLimit = GlobalClass.CURR_CALI_RANGE3_HIGH_LIMIT / unitCurr;
                                    }
                                    else
                                    {
                                        lowLimit = GlobalClass.CURR_CALI_RANGE3_HIGH_LIMIT / unitCurr * -1;
                                        highLimit = GlobalClass.CURR_CALI_RANGE3_LOW_LIMIT / unitCurr * -1;
                                    }
                                }
                                else
                                {
                                    if (value >= 0)
                                    {
                                        lowLimit = GlobalClass.CURR_CHECK_RANGE3_LOW_LIMIT / unitCurr;
                                        highLimit = GlobalClass.CURR_CHECK_RANGE3_HIGH_LIMIT / unitCurr;
                                    }
                                    else
                                    {
                                        lowLimit = GlobalClass.CURR_CHECK_RANGE3_HIGH_LIMIT / unitCurr * -1;
                                        highLimit = GlobalClass.CURR_CHECK_RANGE3_LOW_LIMIT / unitCurr * -1;
                                    }
                                }
                            }
                            break;
                    }
                    if (value < lowLimit)
                    {
                        ret = LimitResult.LOWLIMIT;
                        dgv[col, row].Value = lowLimit.ToString();
                        if (cali) msg = "Current Calibrtion Point value must be lower than " + lowLimit.ToString();
                        else msg = "Current Check Point value must be lower than " + lowLimit.ToString();
                    }
                    else if (value > highLimit)
                    {
                        ret = LimitResult.HIGHLIMIT;
                        dgv[col, row].Value = highLimit.ToString();
                        if (cali) msg = "Current Calibration Point value must be higher than " + highLimit.ToString();
                        else msg = "Current Check Point value must be higher than " + highLimit.ToString();
                    }
                }
            }
            else
            {
                if (dgv[col, row].Value != null && double.TryParse(dgv[col, row].Value.ToString(), out double value) && value != 0)
                {
                    if (value < GlobalClass.VOLT_RANGE1_LOW_LIMIT / unitVolt)
                    {
                        ret = LimitResult.LOWLIMIT;
                        dgv[col, row].Value = (GlobalClass.VOLT_RANGE1_LOW_LIMIT / unitVolt).ToString();
                        if (cali) msg = "Voltage Calibration Point value must be lower than " + (GlobalClass.VOLT_RANGE1_LOW_LIMIT / unitVolt).ToString();
                        else msg = "Voltage Check Point value must be lower than " + (GlobalClass.VOLT_RANGE1_LOW_LIMIT / unitVolt).ToString();
                    }
                    else if (value > GlobalClass.VOLT_RANGE1_HIGH_LIMIT / unitVolt)
                    {
                        ret = LimitResult.HIGHLIMIT;
                        dgv[col, row].Value = (GlobalClass.VOLT_RANGE1_HIGH_LIMIT / unitVolt).ToString();
                        if (cali) msg = "Voltage Calibration Point value must be higher than " + (GlobalClass.VOLT_RANGE1_HIGH_LIMIT / unitVolt).ToString();
                        else msg = "Voltage Check Point value must be higher than " + (GlobalClass.VOLT_RANGE1_HIGH_LIMIT / unitVolt).ToString();
                    }
                }
            }

            return ret;
        }

        private void dgvSetCurrCalPnt_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // limit 판단 volt, curr
            DataGridView dgv = sender as DataGridView;
            string msg = string.Empty;
            LimitResult ret = 0;
            if ((e.ColumnIndex >= 0) && (e.RowIndex >= 0))
            {
                switch (dgv.Name)
                {
                    case nameof(dgvSetVoltCalPnt):
                        {
                            int index = 0;
                            int sel_range = cbSetVoltCalPnt.SelectedIndex;

                            ret = LimitCheck(dgv, e.ColumnIndex, e.RowIndex, sel_range, false, true, ref msg);

                            SortRowsByColumn(dgv, 0); // manual sort

                            for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++) // 초기화
                                Program.calSetting.rangeVolt[sel_range].calCPoint[i] = 0;

                            for (int i = 0; i < dgv.Rows.Count; i++)
                            {
                                if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                                {
                                    if (point != 0)
                                    {
                                        Program.calSetting.rangeVolt[sel_range].calCPoint[index] = point * unitVolt;
                                        index++;
                                    }
                                }
                            }
                            Program.calSetting.rangeVolt[sel_range].calCPointCnt = index;
                            if (ret != LimitResult.PASS)
                            {
                                frmMessage fm = new frmMessage(msg);
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                        }
                        break;
                    case nameof(dgvSetVoltChkPnt):
                        {
                            int index = 0;
                            int sel_range = cbSetVoltChkPnt.SelectedIndex;

                            ret = LimitCheck(dgv, e.ColumnIndex, e.RowIndex, sel_range, false, false, ref msg);

                            SortRowsByColumn(dgv, 0);

                            for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CHECK_POINT; i++)
                                Program.calSetting.rangeVolt[sel_range].checkCPoint[i] = 0;

                            for (int i = 0; i < dgv.Rows.Count; i++)
                            {
                                if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                                {
                                    Program.calSetting.rangeVolt[sel_range].checkCPoint[index] = point * unitVolt;
                                    index++;
                                }
                            }
                            Program.calSetting.rangeVolt[sel_range].checkCPointCnt = index;
                            if (ret != LimitResult.PASS)
                            {
                                frmMessage fm = new frmMessage(msg);
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                        }
                        break;
                    case nameof(dgvSetCurrCalPnt):
                        {
                            bool temp = dgvSetCurrCalPnt.AllowUserToAddRows;
                            int indexDc = 0;
                            int indexC = 0;



                            int sel_range = cbSetCurrCalPnt.SelectedIndex;

                            for (int i = 0; i < dgv.Rows.Count; i++)
                            {
                                if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                                {
                                    if (point < 0)
                                    {
                                        indexDc++;
                                    }
                                    else
                                    {
                                        indexC++;
                                    }
                                }
                            }
                            int indexDc_t = indexDc;
                            int indexC_t = indexC;

                            if (GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT >= indexDc && GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT >= indexC)
                            {

                                indexDc = 0;
                                indexC = 0;

                                ret = LimitCheck(dgv, e.ColumnIndex, e.RowIndex, sel_range, true, true, ref msg);

                                if (dgv[e.ColumnIndex, e.RowIndex].Value != null && autoPair)
                                {
                                    // 입력 확인
                                    double.TryParse(dgv[e.ColumnIndex, e.RowIndex].Value.ToString(), out double point);

                                    // 페어 생성
                                    if (point > 0 || point < 0)
                                    {
                                        string pair = (point * -1).ToString();

                                        bool countcheck = false;

                                        if (point > 0)
                                        {
                                            if (GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT == indexDc_t) countcheck = true;
                                        }
                                        else
                                        {
                                            if (GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT == indexC_t) countcheck = true;
                                        }

                                        if (!countcheck) // 24.07.15 60번째 칸인경우 Pair 생성x
                                        {
                                            if (e.RowIndex == dgv.Rows.Count - 1) // 마지막 칸 - 새로운 칸에서 시도한 경우 무조건 Auto pair 생성
                                            {
                                                dgv[e.ColumnIndex, e.RowIndex + 1].Value = pair;
                                                dgv.Rows.Add(1);
                                            }
                                            else // 기존 칸 - Pair가 없는 경우에만 생성
                                            {
                                                bool exist = false;
                                                for (int i = 0; i < dgv.Rows.Count; i++) // pair가 없는 경우에만 생성
                                                {
                                                    if (dgv[0, i].Value != null)
                                                    {
                                                        if (dgv[0, i].Value.ToString().CompareTo(pair) == 0)
                                                        {
                                                            exist = true;
                                                            break;
                                                        }
                                                    }
                                                }
                                                if (!exist)
                                                {
                                                    dgv[e.ColumnIndex, e.RowIndex + 1].Value = pair;
                                                    dgv.Rows.Add(1);
                                                }
                                            }
                                        }
                                    }
                                }


                                SortRowsByColumn(dgv, 0);

                                Program.calSetting.rangeCurr[sel_range].calDcPointCnt = 0;
                                Program.calSetting.rangeCurr[sel_range].calCPointCnt = 0;

                                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                                    Program.calSetting.rangeCurr[sel_range].calDcPoint[i] = 0;
                                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                                    Program.calSetting.rangeCurr[sel_range].calCPoint[i] = 0;

                                for (int i = 0; i < dgv.Rows.Count; i++)
                                {
                                    if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                                    {
                                        if (point < 0)
                                        {
                                            if (Program.calSetting.rangeCurr[sel_range].calDcPoint.Count > indexDc) // 24.07.15 조건 추가
                                            {
                                                Program.calSetting.rangeCurr[sel_range].calDcPoint[indexDc] = point * unitCurr;
                                                indexDc++;
                                            }
                                            else
                                            {
                                                ret = LimitResult.HIGHLIMIT;
                                                msg = "Current Calibration Discharge Point value must be higher than";
                                            }
                                        }
                                        else
                                        {
                                            if (Program.calSetting.rangeCurr[sel_range].calCPoint.Count > indexC)
                                            {
                                                Program.calSetting.rangeCurr[sel_range].calCPoint[indexC] = point * unitCurr;
                                                indexC++;
                                            }
                                            else
                                            {
                                                ret = LimitResult.HIGHLIMIT;
                                                msg = "Current Calibration Point value must be higher than";
                                            }
                                        }
                                    }
                                }
                                Program.calSetting.rangeCurr[sel_range].calDcPointCnt = indexDc;
                                Program.calSetting.rangeCurr[sel_range].calCPointCnt = indexC;
                                cbSetCurrCalPnt.Enabled = true;
                                if (ret != LimitResult.PASS)
                                {
                                    frmMessage fm = new frmMessage(msg);
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }

                            }
                            else
                            {
                                dgv[e.ColumnIndex, e.RowIndex].Value = originalValue;
                                frmMessage fm = new frmMessage("The number of Current Calibration Points(±) cannot exceed " + GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT);
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                            cbSetCurrCalPnt.Enabled = true;
                        }
                        break;
                    case nameof(dgvSetCurrChkPnt):
                        {
                            int indexDc = 0;
                            int indexC = 0;
                            int sel_range = cbSetCurrChkPnt.SelectedIndex;

                            for (int i = 0; i < dgv.Rows.Count; i++)
                            {
                                if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                                {
                                    if (point < 0)
                                    {
                                        indexDc++;
                                    }
                                    else
                                    {
                                        indexC++;
                                    }
                                }
                            }

                            int indexDc_t = indexDc;
                            int indexC_t = indexC;

                            if (GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT >= indexDc && GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT >= indexC)
                            {
                                indexDc = 0;
                                indexC = 0;

                                ret = LimitCheck(dgv, e.ColumnIndex, e.RowIndex, sel_range, true, false, ref msg);

                                if (dgv[e.ColumnIndex, e.RowIndex].Value != null && autoPair)
                                {
                                    double.TryParse(dgv[e.ColumnIndex, e.RowIndex].Value.ToString(), out double point);

                                    if (point > 0 || point < 0)
                                    {
                                        bool countcheck = false;
                                        if (point > 0)
                                        {
                                            if (GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT == indexDc_t) countcheck = true;
                                        }
                                        else
                                        {
                                            if (GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT == indexC_t) countcheck = true;
                                        }

                                        if (!countcheck) // 24.07.15 60번째 칸인경우 Pair 생성x
                                        {
                                            string pair = (point * -1).ToString();
                                            if (e.RowIndex == dgv.Rows.Count - 1)
                                            {
                                                dgv[e.ColumnIndex, e.RowIndex + 1].Value = pair;
                                                dgv.Rows.Add(1);
                                            }
                                            else
                                            {
                                                bool exist = false;
                                                for (int i = 0; i < dgv.Rows.Count; i++)
                                                {
                                                    if (dgv[0, i].Value != null)
                                                    {
                                                        if (dgv[0, i].Value.ToString().CompareTo(pair) == 0)
                                                        {
                                                            exist = true;
                                                            break;
                                                        }
                                                    }
                                                }
                                                if (!exist)
                                                {
                                                    dgv[e.ColumnIndex, e.RowIndex + 1].Value = pair;
                                                    dgv.Rows.Add(1);
                                                }
                                            }
                                        }
                                    }
                                }

                                SortRowsByColumn(dgv, 0);

                                Program.calSetting.rangeCurr[sel_range].checkDcPointCnt = 0;
                                Program.calSetting.rangeCurr[sel_range].checkCPointCnt = 0;

                                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                                    Program.calSetting.rangeCurr[sel_range].checkDcPoint[i] = 0;
                                for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                                    Program.calSetting.rangeCurr[sel_range].checkCPoint[i] = 0;

                                for (int i = 0; i < dgv.Rows.Count; i++)
                                {
                                    if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                                    {
                                        if (point < 0)
                                        {
                                            if (Program.calSetting.rangeCurr[sel_range].checkDcPoint.Count > indexDc) // 24.07.15 조건 추가
                                            {
                                                Program.calSetting.rangeCurr[sel_range].checkDcPoint[indexDc] = point * unitCurr;
                                                indexDc++;
                                            }
                                            else
                                            {
                                                ret = LimitResult.HIGHLIMIT;
                                                msg = "Current Check Discharge Point value must be higher than";
                                            }
                                        }
                                        else
                                        {
                                            if (Program.calSetting.rangeCurr[sel_range].checkCPoint.Count > indexC)
                                            {
                                                Program.calSetting.rangeCurr[sel_range].checkCPoint[indexC] = point * unitCurr;
                                                indexC++;
                                            }
                                            else
                                            {
                                                ret = LimitResult.HIGHLIMIT;
                                                msg = "Current Check Point value must be higher than";
                                            }
                                        }
                                    }
                                }
                                Program.calSetting.rangeCurr[sel_range].checkDcPointCnt = indexDc;
                                Program.calSetting.rangeCurr[sel_range].checkCPointCnt = indexC;
                                cbSetCurrChkPnt.Enabled = true;
                                if (ret != LimitResult.PASS)
                                {
                                    frmMessage fm = new frmMessage(msg);
                                    fm.StartPosition = FormStartPosition.CenterScreen;
                                    fm.ShowDialog();
                                    fm.Dispose();
                                    fm = null;
                                }
                            }
                            else
                            {
                                dgv[e.ColumnIndex, e.RowIndex].Value = originalValue;
                                frmMessage fm = new frmMessage("The number of Current Check Points(±) cannot exceed " + GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT);
                                fm.StartPosition = FormStartPosition.CenterScreen;
                                fm.ShowDialog();
                                fm.Dispose();
                                fm = null;
                            }
                            cbSetCurrChkPnt.Enabled = true;
                        }
                        break;
                }
            }
        }

        private void btnLoadLastSet_Click(object sender, EventArgs e)
        {
            /*
            bool ret = DataLoad(SettingInfoClass.CaliConfigOldPath);
            if (ret)
            {
                // update datagirdview
                cbSetPoint_SelectedIndexChanged(cbSetVoltCalPnt, null);
                cbSetPoint_SelectedIndexChanged(cbSetVoltChkPnt, null);
                cbSetPoint_SelectedIndexChanged(cbSetCurrCalPnt, null);
                cbSetPoint_SelectedIndexChanged(cbSetCurrChkPnt, null);
                frmMessage fm = new frmMessage("Last setting data load successful");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            else
            {
                frmMessage fm = new frmMessage("Last setting data does not exist");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }*/
        }

        private void cbAutoPair_CheckedChanged(object sender, EventArgs e)
        {
            autoPair = cbAutoPair.Checked;
        }

        private void dgvSetCurrCalPnt_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            // 최초 로드시 추가, load에서dgvSetCurrCalPnt 한번더 call됨
            DataGridView dgv = sender as DataGridView;
            //Trace.WriteLine("add");
            switch (dgv.Name)
            {
                case nameof(dgvSetVoltCalPnt):
                    {
                        if (e.RowIndex > 0 && e.RowIndex < GlobalClass.MAX_CAL_VOLT_CALI_POINT)
                        {
                            dgv.Rows[e.RowIndex].HeaderCell.Value = (e.RowIndex + 1).ToString();
                            dgv.Rows[e.RowIndex].Cells[0].Value = "";
                        }
                    }
                    break;
                case nameof(dgvSetVoltChkPnt):
                    {
                        if (e.RowIndex > 0 && e.RowIndex < GlobalClass.MAX_CAL_VOLT_CHECK_POINT)
                        {
                            dgv.Rows[e.RowIndex].HeaderCell.Value = (e.RowIndex + 1).ToString();
                            dgv.Rows[e.RowIndex].Cells[0].Value = "";
                        }
                    }
                    break;
                case nameof(dgvSetCurrCalPnt):
                    {
                        if (e.RowIndex > 0 && e.RowIndex < GlobalClass.MAX_CAL_CURRENT_TOTAL_CALI_POINT)
                        {
                            dgv.Rows[e.RowIndex].HeaderCell.Value = (e.RowIndex + 1).ToString();
                            dgv.Rows[e.RowIndex].Cells[0].Value = "";
                        }
                    }
                    break;
                case nameof(dgvSetCurrChkPnt):
                    {
                        if (e.RowIndex > 0 && e.RowIndex < GlobalClass.MAX_CAL_CURRENT_TOTAL_CHECK_POINT)
                        {
                            dgv.Rows[e.RowIndex].HeaderCell.Value = (e.RowIndex + 1).ToString();
                            dgv.Rows[e.RowIndex].Cells[0].Value = "";
                        }
                    }
                    break;
            }
        }

        private void dgvSetVoltCalPnt_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            switch (dgv.Name)
            {
                case nameof(dgvSetVoltCalPnt):
                    {
                        if (dgv.Rows.Count > GlobalClass.MAX_CAL_VOLT_CALI_POINT - 1)
                            dgv.AllowUserToAddRows = false;

                    }
                    break;
                case nameof(dgvSetVoltChkPnt):
                    {
                        if (dgv.Rows.Count > GlobalClass.MAX_CAL_VOLT_CHECK_POINT)
                            dgv.AllowUserToAddRows = false;
                    }
                    break;
                case nameof(dgvSetCurrCalPnt):
                    {
                        if (dgv.Rows.Count > GlobalClass.MAX_CAL_CURRENT_TOTAL_CALI_POINT)
                            dgv.AllowUserToAddRows = false;
                    }
                    break;
                case nameof(dgvSetCurrChkPnt):
                    {
                        if (dgv.Rows.Count > GlobalClass.MAX_CAL_CURRENT_TOTAL_CHECK_POINT)
                            dgv.AllowUserToAddRows = false;
                    }
                    break;
            }
        }

        private void dgvSetVoltCalPnt_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            int sel_range = 0;
            DataGridView dgv = sender as DataGridView;
            switch (dgv.Name)
            {
                case nameof(dgvSetVoltCalPnt):
                    {
                        int index = 0;
                        sel_range = cbSetVoltCalPnt.SelectedIndex;

                        // 정렬 다시
                        SortRowsByColumn(dgv, 0);

                        for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CALI_POINT; i++)
                            Program.calSetting.rangeVolt[sel_range].calCPoint[i] = 0;

                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                            {
                                Program.calSetting.rangeVolt[sel_range].calCPoint[index] = point * unitVolt;
                                index++;
                            }
                        }

                        if (dgv.Rows.Count < GlobalClass.MAX_CAL_VOLT_CALI_POINT)
                            dgv.AllowUserToAddRows = true;
                    }
                    break;
                case nameof(dgvSetVoltChkPnt):
                    {
                        int index = 0;
                        sel_range = cbSetVoltChkPnt.SelectedIndex;

                        SortRowsByColumn(dgv, 0);

                        for (int i = 0; i < GlobalClass.MAX_CAL_VOLT_CHECK_POINT; i++)
                            Program.calSetting.rangeVolt[sel_range].checkCPoint[i] = 0;

                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                            {
                                Program.calSetting.rangeVolt[sel_range].checkCPoint[index] = point * unitVolt;
                                index++;
                            }
                        }

                        if (dgv.Rows.Count < GlobalClass.MAX_CAL_VOLT_CHECK_POINT)
                            dgv.AllowUserToAddRows = true;
                    }
                    break;
                case nameof(dgvSetCurrCalPnt):
                    {
                        int indexDc = 0;
                        int indexC = 0;
                        sel_range = cbSetCurrCalPnt.SelectedIndex;

                        SortRowsByColumn(dgv, 0);

                        Program.calSetting.rangeCurr[sel_range].calDcPointCnt = 0;
                        Program.calSetting.rangeCurr[sel_range].calCPointCnt = 0;

                        for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CALI_POINT; i++)
                            Program.calSetting.rangeCurr[sel_range].calDcPoint[i] = 0;
                        for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CALI_POINT; i++)
                            Program.calSetting.rangeCurr[sel_range].calCPoint[i] = 0;

                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                            {
                                if (point < 0)
                                {
                                    Program.calSetting.rangeCurr[sel_range].calDcPoint[indexDc] = point * unitCurr;
                                    indexDc++;
                                }
                                else
                                {
                                    Program.calSetting.rangeCurr[sel_range].calCPoint[indexC] = point * unitCurr;
                                    indexC++;
                                }
                            }
                        }
                        Program.calSetting.rangeCurr[sel_range].calDcPointCnt = indexDc;
                        Program.calSetting.rangeCurr[sel_range].calCPointCnt = indexC;

                        if (dgv.Rows.Count < GlobalClass.MAX_CAL_CURRENT_TOTAL_CALI_POINT)
                            dgv.AllowUserToAddRows = true;
                    }
                    break;
                case nameof(dgvSetCurrChkPnt):
                    {
                        int indexDc = 0;
                        int indexC = 0;
                        sel_range = cbSetCurrChkPnt.SelectedIndex;

                        SortRowsByColumn(dgv, 0);

                        Program.calSetting.rangeCurr[sel_range].checkDcPointCnt = 0;
                        Program.calSetting.rangeCurr[sel_range].checkCPointCnt = 0;

                        for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_DISCHARGE_CHECK_POINT; i++)
                            Program.calSetting.rangeCurr[sel_range].checkDcPoint[i] = 0;
                        for (int i = 0; i < GlobalClass.MAX_CAL_CURRENT_CHARGE_CHECK_POINT; i++)
                            Program.calSetting.rangeCurr[sel_range].checkCPoint[i] = 0;

                        for (int i = 0; i < dgv.Rows.Count; i++)
                        {
                            if (dgv[0, i].Value != null && double.TryParse(dgv[0, i].Value.ToString(), out double point))
                            {
                                if (point < 0)
                                {
                                    Program.calSetting.rangeCurr[sel_range].checkDcPoint[indexDc] = point * unitCurr;
                                    indexDc++;
                                }
                                else
                                {
                                    Program.calSetting.rangeCurr[sel_range].checkCPoint[indexC] = point * unitCurr;
                                    indexC++;
                                }
                            }
                        }
                        Program.calSetting.rangeCurr[sel_range].checkDcPointCnt = indexDc;
                        Program.calSetting.rangeCurr[sel_range].checkCPointCnt = indexC;

                        if (dgv.Rows.Count < GlobalClass.MAX_CAL_CURRENT_TOTAL_CHECK_POINT)
                            dgv.AllowUserToAddRows = true;
                    }
                    break;
            }
        }
    }
}
