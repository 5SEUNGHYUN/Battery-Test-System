using DeepL;
using Monitor.userclass;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace Monitor.form
{
    public partial class frmSafetyConditionSetting : Form
    {
        private int step = 0;
        private bool readOnly = false;
        private int mode = 0;

        private float gsp5 = 0;
        private float gsp6 = 0;

        private float setcurr = 0;
        private float setvolt = 0;
        private float cutoffvolt = 0;
        private int operationTime = 0;
        public string[] GetInstance()
        {
            return rcpdata;
        }
        string[] rcpdata = new string[GlobalClass.MAX_RECIPE_LIST];

        public frmSafetyConditionSetting(int mode, int step, string[] Rev_rcpdata, bool readOnly,
            int operationTime, float setcurr, float setvolt, float cutoffvolt, float gsp5, float gsp6) // 24.01.11 gsp7 추가 사용자 설정 온도 값
        {
            InitializeComponent();

            this.step = step;
            this.mode = mode;
            Array.Copy(Rev_rcpdata, rcpdata, rcpdata.Length);
            GlobalFunctionClass.DoubleBuffered(dgvRecipeSetting, true);

            this.readOnly = readOnly;

            this.gsp5 = gsp5;
            this.gsp6 = gsp6;
            this.operationTime = operationTime;
            this.setcurr = setcurr;
            this.setvolt = setvolt;
            this.cutoffvolt = cutoffvolt;

            //UpdateControlTexts(this.Controls, SettingInfoClass.LANG);
        }
        private void InitializeXmlFile(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
            {
                XmlDocument doc = new XmlDocument();
                XmlElement rootElement = doc.CreateElement("Entries");
                doc.AppendChild(rootElement);
                doc.Save(filePath);
            }
        }

        private void UpdateControlTexts(Control.ControlCollection controls, string culture)
        {
            var filePath = @"AITranslator.xml";

            InitializeXmlFile(filePath);

            foreach (Control control in controls)
            {
                if (control is Button || control is Label || control is CheckBox || control is RadioButton || control is BCCustomControls.BCControls.BCToggleButton || control is DataGridView)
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
                        if (!(control is DataGridView))
                        {
                            //control.Text = ResourceManagerHelper.GetString(key, culture);
                            string text = ResourceManagerHelper.GetString(key, culture);
                            if (text != null) control.Text = text;
                        }
                    }
                }

                // DataGridView 컬럼 헤더 및 셀 내용 번역 로직
                if (control is DataGridView dgv)
                {
                    // DataGridView 'Description' 컬럼 셀 내용 번역
                    System.Windows.Forms.DataGridViewColumn descColumn = null;
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        if (dgv.Columns[i].HeaderText.Contains("Description"))
                        {
                            descColumn = dgv.Columns[i];
                            break;
                        }
                    }
                    if (descColumn != null)
                    {
                        int columnIndex = descColumn.Index;

                        foreach (System.Windows.Forms.DataGridViewRow row in dgv.Rows)
                        {
                            if (row.IsNewRow || row.Cells[columnIndex].Value == null) continue;

                            string cellValue = row.Cells[columnIndex].Value.ToString();

                            if (cellValue.Length == 0) continue;

                            string keyForCell = cellValue; // 셀 내용 자체를 키로 사용
                            string control_text = cellValue;

                            string eng = string.Empty;
                            string kor = string.Empty;
                            string swe = string.Empty;

                            // XML 파일에서 원본 텍스트(셀 내용)를 찾습니다.
                            if (GlobalFunctionClass.GetEntryByName(filePath, control_text, ref eng, ref kor, ref swe))
                            {
                                if (culture.CompareTo(LanguageCode.Korean) == 0) row.Cells[columnIndex].Value = kor;
                                else if (culture.CompareTo(LanguageCode.Swedish) == 0) row.Cells[columnIndex].Value = swe;
                                else if (culture.CompareTo(LanguageCode.English) == 0) row.Cells[columnIndex].Value = eng;
                            }
                            else
                            {
                                // DeepL 번역 로직 (현재 비활성화됨)
#if false
                        var task = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Korean));
                        task.Wait();  

                        var task1 = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Swedish));
                        task1.Wait();  
                        
                        if (task.Result != null)
                        {
                            // XML 파일에 새로운 항목 추가
                            GlobalFunctionClass.AddEntryToXml(filePath, keyForCell, control_text, task.Result, task1.Result);
                            
                            if (culture.CompareTo(LanguageCode.Korean) == 0) row.Cells[columnIndex].Value = task.Result;
                            else if (culture.CompareTo(LanguageCode.Swedish) == 0) row.Cells[columnIndex].Value = task1.Result;
                        }
#endif
                            }
                        }
                    }

                }

                if (control.Controls.Count > 0)
                {
                    UpdateControlTexts(control.Controls, culture);
                }
            }
        }

        private void frmSafetyConditionSetting_Load(object sender, EventArgs e)
        {
            dgvRecipeSetting.SuspendLayout();
            dgvRecipeSetting.Rows.Clear();
            // 모드에 따라 리스트 다르게 입력
            int count = 0;
            for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
            {
                if (GlobalClass.SafetyEnable[i].Contains(mode.ToString()))
                {
                    count++;
                    dgvRecipeSetting.Rows.Add(1);
                }
            }
            //dgvRecipeSetting.Rows.Add(GlobalClass.SafetyTestItem.Length);

            if (!RecipLocalLoad(step))
            {
                Recipe_Clear();
            }

            dgvRecipeSetting.ResumeLayout();

            if (readOnly)
            {
                btnDefaultSet.Visible = false;
                dgvRecipeSetting.ReadOnly = true;
            }

            UpdateControlTexts(this.Controls, SettingInfoClass.LANG);
        }

        private bool RecipLocalLoad(int step)
        {
            bool ret = false;
            try
            {
                int index = 0;
                //for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
                for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
                {
                    if (GlobalClass.SafetyEnable[i].Contains(mode.ToString()))
                    {
                        if ((double.TryParse(rcpdata[8], out double capaValue) && (capaValue > 1)) || string.IsNullOrWhiteSpace(rcpdata[8])) //capa가 있는 레시피
                        {
                            //0~7 원래 데이터, 8부터 5개씩 사용 -> 251020부터 0~8 원래데이터 (stop capa 추가)
                            dgvRecipeSetting.Rows[index].Cells[0].Value = GlobalClass.SafetyTestItem[i].Split('.')[0];// 기존코드 "SS" + (i + 1).ToString(); / OSP index로 설정
                            dgvRecipeSetting.Rows[index].Cells[1].Value = (rcpdata[(i * 5) + 9] == "1") ? true : false;
                            dgvRecipeSetting.Rows[index].Cells[2].Value = GlobalClass.SafetyTestItem[i].Split('.')[1];
                            dgvRecipeSetting.Rows[index].Cells[3].Value = GlobalClass.SafetyTestDefaultUnit[i];
                            //  min(9) max(10) time(11) count(12) -> max(10) count(12) min(9) time(11) 변경
                            dgvRecipeSetting.Rows[index].Cells[4].Value = rcpdata[(i * 5) + 10]; // +9:min -> value(max)
                            dgvRecipeSetting.Rows[index].Cells[5].Value = rcpdata[(i * 5) + 11]; // +10:max(value) -> count(count)
                            dgvRecipeSetting.Rows[index].Cells[6].Value = rcpdata[(i * 5) + 12]; // +11:time -> value1(min)
                            dgvRecipeSetting.Rows[index].Cells[7].Value = rcpdata[(i * 5) + 13]; // +12:count -> value2(time)
                            GlobalFunctionClass.DGV_Shading(index, GlobalClass.SafetyItemEnable[i], dgvRecipeSetting);
                        }
                        else //capa가 없는 기존레시피
                        {
                            //0~7 원래 데이터, 8부터 5개씩 사용
                            dgvRecipeSetting.Rows[index].Cells[0].Value = GlobalClass.SafetyTestItem[i].Split('.')[0];// 기존코드 "SS" + (i + 1).ToString(); / OSP index로 설정
                            dgvRecipeSetting.Rows[index].Cells[1].Value = (rcpdata[(i * 5) + 8] == "1") ? true : false;
                            dgvRecipeSetting.Rows[index].Cells[2].Value = GlobalClass.SafetyTestItem[i].Split('.')[1];
                            dgvRecipeSetting.Rows[index].Cells[3].Value = GlobalClass.SafetyTestDefaultUnit[i];
                            //  min(9) max(10) time(11) count(12) -> max(10) count(12) min(9) time(11) 변경
                            dgvRecipeSetting.Rows[index].Cells[4].Value = rcpdata[(i * 5) + 9]; // +9:min -> value(max)
                            dgvRecipeSetting.Rows[index].Cells[5].Value = rcpdata[(i * 5) + 10]; // +10:max(value) -> count(count)
                            dgvRecipeSetting.Rows[index].Cells[6].Value = rcpdata[(i * 5) + 11]; // +11:time -> value1(min)
                            dgvRecipeSetting.Rows[index].Cells[7].Value = rcpdata[(i * 5) + 12]; // +12:count -> value2(time)
                            GlobalFunctionClass.DGV_Shading(index, GlobalClass.SafetyItemEnable[i], dgvRecipeSetting);
                        }
                        index++;
                    }
                }
                ret = true;
            }
            catch
            {

            }

            return ret;
        }

        public bool Recipe_Clear()
        {
            bool ret = false;
            try
            {
                int index = 0;
                //for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
                for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
                {
                    if (GlobalClass.SafetyEnable[i].Contains(mode.ToString()))
                    {
                        dgvRecipeSetting.Rows[index].Cells[0].Value = GlobalClass.SafetyTestItem[i].Split('.')[0];// 기존코드 "SS" + (i + 1).ToString(); / 이부분 index어떻게할지?
                        dgvRecipeSetting.Rows[index].Cells[1].Value = false;
                        dgvRecipeSetting.Rows[index].Cells[2].Value = GlobalClass.SafetyTestItem[i].Split('.')[1];
                        dgvRecipeSetting.Rows[index].Cells[3].Value = GlobalClass.SafetyTestDefaultUnit[i];
                        dgvRecipeSetting.Rows[index].Cells[4].Value = GlobalClass.SafetyTestDefaultValue[i]; // value
                        dgvRecipeSetting.Rows[index].Cells[5].Value = "0"; // count
                        dgvRecipeSetting.Rows[index].Cells[6].Value = "1"; // min
                        dgvRecipeSetting.Rows[index].Cells[7].Value = "1"; // time
                        index++;
                    }
                }
                ret = true;
            }
            catch (Exception ex)
            {
                ret = false;
                throw new Exception(ex.Message);
            }

            return ret;
        }

        private void btnDefaultSet_Click(object sender, EventArgs e)
        {
            int index = 0;
            //for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
            {
                if (GlobalClass.SafetyEnable[i].Contains(mode.ToString()))
                {
                    dgvRecipeSetting.Rows[index].Cells[4].Value = GlobalClass.SafetyTestDefaultValue[i];
                    dgvRecipeSetting.Rows[index].Cells[5].Value = "0";
                    dgvRecipeSetting.Rows[index].Cells[6].Value = "1";
                    dgvRecipeSetting.Rows[index].Cells[7].Value = "1";
                    index++;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // 빈칸 있는지 확인 후 빈칸 있으면 알람 후 못끄게
            int index = 0;
            int column = 0;
            bool text_check = false;
            //for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
            {
                if (GlobalClass.SafetyEnable[i].Contains(mode.ToString()))
                {
                    if (dgvRecipeSetting.Rows[index].Cells[4].Value == null || dgvRecipeSetting.Rows[index].Cells[4].Value.ToString() == string.Empty || !double.TryParse(dgvRecipeSetting.Rows[index].Cells[4].Value.ToString(), out double var1))
                    {
                        text_check |= true;
                        column = 4;
                        break;
                    }
                    if (dgvRecipeSetting.Rows[index].Cells[5].Value == null || dgvRecipeSetting.Rows[index].Cells[5].Value.ToString() == string.Empty || !double.TryParse(dgvRecipeSetting.Rows[index].Cells[5].Value.ToString(), out double var2))
                    {
                        text_check |= true;
                        column = 5;
                        break;
                    }
                    if (dgvRecipeSetting.Rows[index].Cells[6].Value == null || dgvRecipeSetting.Rows[index].Cells[6].Value.ToString() == string.Empty || !double.TryParse(dgvRecipeSetting.Rows[index].Cells[6].Value.ToString(), out double var3))
                    {
                        text_check |= true;
                        column = 6;
                        break;
                    }
                    if (dgvRecipeSetting.Rows[index].Cells[7].Value == null || dgvRecipeSetting.Rows[index].Cells[7].Value.ToString() == string.Empty || !double.TryParse(dgvRecipeSetting.Rows[index].Cells[7].Value.ToString(), out double var4))
                    {
                        text_check |= true;
                        column = 7;
                        break;
                    }
                    index++;
                }
            }
            if (text_check)
            {
                frmMessage fm = new frmMessage("Check the recipe for typos (Check row:" + (index + 1) + ", column:" + (column + 1) + ")");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            else
            {
                Close();
            }
        }

        private void dgvRecipeSetting_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex == -1)
            {
                e.PaintBackground(e.ClipBounds, false);

                Point pt = e.CellBounds.Location;  // where you want the bitmap in the cell

                int nChkBoxWidth = 15;
                int nChkBoxHeight = 15;
                int offsetx = (e.CellBounds.Width - nChkBoxWidth) / 2;
                int offsety = (e.CellBounds.Height - nChkBoxHeight) / 2;

                pt.X += offsetx;
                pt.Y += offsety;

                CheckBox safety_cb = new CheckBox();
                safety_cb.Size = new Size(nChkBoxWidth, nChkBoxHeight);
                safety_cb.Location = pt;
                safety_cb.CheckedChanged += new EventHandler(dgvRecipeSettingCheckBox_CheckedChanged);

                ((DataGridView)sender).Controls.Add(safety_cb);

                e.Handled = true;
            }
        }
        private void dgvRecipeSettingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in dgvRecipeSetting.Rows)
            {
                r.Cells[1].Value = ((CheckBox)sender).Checked;
            }
        }

        private void frmSafetyConditionSetting_FormClosed(object sender, FormClosedEventArgs e)
        {
            int index = 0;
            //for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
            {
                if (GlobalClass.SafetyEnable[i].Contains(mode.ToString()))
                {
                    if ((double.TryParse(rcpdata[8], out double capaValue) && (capaValue > 1)) || string.IsNullOrWhiteSpace(rcpdata[8])) //capa가 있는 레시피
                    {
                        rcpdata[(i * 5) + 9] = (dgvRecipeSetting.Rows[index].Cells[1].Value != null) ? ((bool)dgvRecipeSetting.Rows[index].Cells[1].Value ? "1" : "0") : "0";
                        rcpdata[(i * 5) + 10] = (dgvRecipeSetting.Rows[index].Cells[4].Value != null && dgvRecipeSetting.Rows[index].Cells[4].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[4].Value.ToString(), out double var1)) ? dgvRecipeSetting.Rows[index].Cells[4].Value.ToString() : "1";  // Value
                        rcpdata[(i * 5) + 11] = (dgvRecipeSetting.Rows[index].Cells[5].Value != null && dgvRecipeSetting.Rows[index].Cells[5].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[5].Value.ToString(), out double var2)) ? dgvRecipeSetting.Rows[index].Cells[5].Value.ToString() : "0";  // Count
                        rcpdata[(i * 5) + 12] = (dgvRecipeSetting.Rows[index].Cells[6].Value != null && dgvRecipeSetting.Rows[index].Cells[6].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[6].Value.ToString(), out double var3)) ? dgvRecipeSetting.Rows[index].Cells[6].Value.ToString() : "1";  // Min
                        rcpdata[(i * 5) + 13] = (dgvRecipeSetting.Rows[index].Cells[7].Value != null && dgvRecipeSetting.Rows[index].Cells[7].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[7].Value.ToString(), out double var4)) ? dgvRecipeSetting.Rows[index].Cells[7].Value.ToString() : "1";  // Max
                    }
                    else //capa가 없는 기존레시피
                    {
                        rcpdata[(i * 5) + 8] = (dgvRecipeSetting.Rows[index].Cells[1].Value != null) ? ((bool)dgvRecipeSetting.Rows[index].Cells[1].Value ? "1" : "0") : "0";
                        // min(9) max(10) time(11) count(12) -> max(10) count(12) time(11) min(9) 변경
                        //  min(9) max(10) time(11) count(12) -> max(10) count(12) min(9) time(11) 변경
                        rcpdata[(i * 5) + 9] = (dgvRecipeSetting.Rows[index].Cells[4].Value != null && dgvRecipeSetting.Rows[index].Cells[4].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[4].Value.ToString(), out double var1)) ? dgvRecipeSetting.Rows[index].Cells[4].Value.ToString() : "1";  // Value
                        rcpdata[(i * 5) + 10] = (dgvRecipeSetting.Rows[index].Cells[5].Value != null && dgvRecipeSetting.Rows[index].Cells[5].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[5].Value.ToString(), out double var2)) ? dgvRecipeSetting.Rows[index].Cells[5].Value.ToString() : "0";  // Count
                        rcpdata[(i * 5) + 11] = (dgvRecipeSetting.Rows[index].Cells[6].Value != null && dgvRecipeSetting.Rows[index].Cells[6].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[6].Value.ToString(), out double var3)) ? dgvRecipeSetting.Rows[index].Cells[6].Value.ToString() : "1";  // Min
                        rcpdata[(i * 5) + 12] = (dgvRecipeSetting.Rows[index].Cells[7].Value != null && dgvRecipeSetting.Rows[index].Cells[7].Value.ToString() != string.Empty && double.TryParse(dgvRecipeSetting.Rows[index].Cells[7].Value.ToString(), out double var4)) ? dgvRecipeSetting.Rows[index].Cells[7].Value.ToString() : "1";  // Max
                    }
                    index++;
                }
            }
        }

        private void dgvRecipeSetting_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dg = sender as DataGridView;
            if (dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null) return;

            if (e.ColumnIndex == 4) // value
            {
                string OSP = dg.Rows[e.RowIndex].Cells[0].Value.ToString();
                // OSP 1,2,4,5,6,7,8,22,24 - max 5000
                // OSP 3,14,15,20,21 미정
                // OSP 9 ? set current? -> 레시피 전류값 기준
                // OSP 10 recipe set current -> 레시피 전류값 기준
                // OSP 11,25 rated current of module? -> 레시피 전류값 기준
                // OSP 13,14 레시피 용량 ?(없음) -> GSP 설정 값 기준
                // OSP 23 레시피 set/cutoff volt
                float max = 1;
                float min = 0;
                // 5000만 일단 하기 - 나머진 내일 물어보기
                switch (OSP)
                {
                    //case "OP1": // 5000
                    //case "OP2":
                    //case "OP4":
                    //case "OP5":
                    //case "OP6":
                    //case "OP7":
                    //case "OP8":
                    //case "OP22":
                    //case "OP24":
                    //    {
                    //        max = GlobalClass.MAX_CONTACT_VOLT;
                    //        if (!float.TryParse(dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString(), out float value) || value > max || value < min)
                    //            dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                    //    }
                    //    break;
                    //case "OP18": // vacuum
                    //case "OP19":
                    //    {
                    //        max = 0;
                    //        min = GlobalClass.MIN_RECIPE_VACUUM;
                    //        if (!float.TryParse(dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString(), out float value) || value > max || value < min)
                    //            dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                    //    }
                    //    break;
                }
            }
            else if (e.ColumnIndex == 6 || e.ColumnIndex == 7) // 6,7 -> value1, value2
            {
                string cellValue = dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                // 마이너스 기호만 입력되어 있는 경우, 0으로 값을 바꿉니다.
                if (cellValue == "-" || cellValue == ".")
                {
                    dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0";
                }
                else if (cellValue.EndsWith("."))
                {
                    dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = cellValue + "0";
                }
                else if (cellValue.StartsWith("."))
                {
                    dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "0" + cellValue;
                }
                // max 값은 60이 아닌 레시피 설정에 따름 ex) OSP8 voltage change rate wuth in a specified time의 경우 레시피의 operation time이 max 값임
                // 항목들 Protection_Bettercell_20240111.xlsx 문서 참고
                // OSP8,22,23 max:operation time, OSP17 max:사용자 설정 온도 값(?)-따로 없으니 일단 GSP 기준으로 설정
                string OSP = dg.Rows[e.RowIndex].Cells[0].Value.ToString();
                int max = 1;
                switch (OSP)
                {
                    //case "OP8": // operation time
                    //case "OP17":
                    //case "OP22":
                    //case "OP23":
                    //    max = operationTime;
                    //    if (!int.TryParse(cellValue, out int value) || value > max || value < 0)
                    //        dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 1;
                    //    break;
                }

            }
        }

        private void dgvRecipeSetting_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 24.02.17 마티어스 요청 value1, value2 셀 클릭시 해당 OP별 변경
            DataGridView dg = sender as DataGridView;
            int index = e.RowIndex;
            if (index > -1)
            {
                string OP = dg.Rows[e.RowIndex].Cells[0].Value.ToString();
                switch (OP)
                {
                    /*case "OP1":
                    case "OP2":
                    case "OP3":
                    case "OP4":
                    case "OP6":
                    case "OP7":
                    case "OP9":                    
                    case "OP10":
                    case "OP12":
                    case "OP13":
                    case "OP14":
                    case "OP15":
                    case "OP16":
                    case "OP18":                    
                    case "OP19":
                    case "OP20":
                    case "OP21":
                    case "OP26":
                    case "OP27":
                        dgvRecipeSetting.Columns[6].HeaderText = "Value1"; //V,A,Ah,온도,kpa,
                        dgvRecipeSetting.Columns[7].HeaderText = "Value2";
                        break;
                    case "OP5":
                    case "OP11":
                    case "OP24":
                    case "OP25":
                        dgvRecipeSetting.Columns[6].HeaderText = "Start Capacity(mAh)";
                        dgvRecipeSetting.Columns[7].HeaderText = "End Capacity(mAh)";
                        break;                
                    case "OP8":
                        dgvRecipeSetting.Columns[6].HeaderText = "Start Time(sec)";
                        dgvRecipeSetting.Columns[7].HeaderText = "End Time(sec)";
                        break;
                    case "OP17":
                    case "OP22":
                    case "OP23":
                        dgvRecipeSetting.Columns[6].HeaderText = "Time(sec)";
                        dgvRecipeSetting.Columns[7].HeaderText = "Value2";
                        break;*/

                    case "SS1":
                    case "SS2":
                    case "SS3":
                    case "SS4":
                    case "SS9":
                    case "SS10":
                    case "SS12":
                    case "SS13":
                    case "SS14":
                    case "SS15":
                    case "SS16":
                    case "SS18":
                    case "SS19":
                    case "SS20":
                    case "SS21":
                    case "SS26":
                    case "SS27":
                    case "SS28":
                    case "SS29":
                    case "SS30":
                    case "SS32":
                        dgvRecipeSetting.Columns[5].HeaderText = "Count";
                        dgvRecipeSetting.Columns[6].HeaderText = "Min";
                        dgvRecipeSetting.Columns[7].HeaderText = "Max";
                        break;

                    case "SS17":
                    case "SS22":
                    case "SS23":
                    case "SS33":
                        dgvRecipeSetting.Columns[5].HeaderText = "Count (s)";
                        dgvRecipeSetting.Columns[6].HeaderText = "Min";
                        dgvRecipeSetting.Columns[7].HeaderText = "Max";
                        break;

                    case "SS6":
                    case "SS7":
                    case "SS31":
                        dgvRecipeSetting.Columns[5].HeaderText = "Count (pcs)";
                        dgvRecipeSetting.Columns[6].HeaderText = "Min";
                        dgvRecipeSetting.Columns[7].HeaderText = "Max";
                        break;

                    case "SS5":
                    case "SS11":
                        dgvRecipeSetting.Columns[5].HeaderText = "Count";
                        dgvRecipeSetting.Columns[6].HeaderText = "Min (mAh)";
                        dgvRecipeSetting.Columns[7].HeaderText = "Max (mAh)";
                        break;

                    case "SS24":
                    case "SS25":
                        dgvRecipeSetting.Columns[5].HeaderText = "Count (pcs)";
                        dgvRecipeSetting.Columns[6].HeaderText = "Min (mAh)";
                        dgvRecipeSetting.Columns[7].HeaderText = "Max (mAh)";
                        break;

                    case "SS8":
                        dgvRecipeSetting.Columns[5].HeaderText = "Count";
                        dgvRecipeSetting.Columns[6].HeaderText = "Min (s)";
                        dgvRecipeSetting.Columns[7].HeaderText = "Max (s)";
                        break;
                }
            }
        }
    }
}
