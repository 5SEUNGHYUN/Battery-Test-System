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
using System.Xml;
using DeepL;
using Monitor.userclass;

namespace Monitor.form
{
    public partial class frmRecipeInfo : Form
    {
        TextBox[] tbContactCMD = new TextBox[GlobalClass.MAX_CONTACT_LIST];
        RecipeInfoClass rcpclass;
        TextBox[] tbGlobalSetpoints = new TextBox[GlobalClass.GlobalSetpointItem.Length];
        private int stageno = 0;
        public frmRecipeInfo(RecipeInfoClass rcp)
        {
            InitializeComponent();
            rcpclass = rcp;

            GlobalFunctionClass.DoubleBuffered(dgvRecipeSetting, true);
            dgvRecipeSetting.Rows.Add(GlobalClass.MAX_RECIPE_STEP_CNT);
            for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            {
                dgvRecipeSetting.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgvRecipeSetting.Rows[i].Cells[1].Value = "NONE";
            }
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
                        //control.Text = ResourceManagerHelper.GetString(key, culture);
                        string text = ResourceManagerHelper.GetString(key, culture);
                        if (text != null) control.Text = text;
                        else if ((key.CompareTo("lblName") != 0) &&
                            (key.CompareTo("lblLastModified") != 0) &&
                            (key.CompareTo("lblNote") != 0) &&
                            (key.CompareTo("lblRS1") != 0) &&
                            (key.CompareTo("lblRS1") != 0) &&
                            (key.CompareTo("lblRS2") != 0) &&
                            (key.CompareTo("lblRS3") != 0) &&
                            (key.CompareTo("lblRS4") != 0) &&
                            (key.CompareTo("lblRS5") != 0) &&
                            (key.CompareTo("lblRS6") != 0) &&
                            (key.CompareTo("lblRS7") != 0) &&
                            (key.CompareTo("lblRS8") != 0) &&
                            (key.CompareTo("lblRS9") != 0) &&
                            (key.CompareTo("lblRS10") != 0) &&
                            (key.CompareTo("lblRS11") != 0) &&
                            (key.CompareTo("lblRS12") != 0) &&
                            (key.CompareTo("lbOperationStatus") != 0) && 
                            (key.CompareTo("lbOperationMode") != 0) &&
                            (key.CompareTo("labelLoginIDName") != 0) &&
                            (key.CompareTo("lbMasBdFWVersion") != 0) &&
                            (key.CompareTo("lbTempBdFWVersion") != 0) &&
                            (key.CompareTo("lbFanBdFWVersion") != 0) &&
                            (key.CompareTo("lblBoxNo") != 0) &&
                            (key.CompareTo("labelLoginID") != 0)

                            )
                        {
                            if (control.Text.Length > 0)
                            {
                                //AI 번역
                                string control_text = control.Text;
                                string eng = string.Empty;
                                string kor = string.Empty;
                                string swe = string.Empty;


                                if (GlobalFunctionClass.GetEntryByName(filePath, control_text, ref eng, ref kor, ref swe))
                                {
                                    if (culture.CompareTo(LanguageCode.Korean) == 0) control.Text = kor;
                                    else if (culture.CompareTo(LanguageCode.Swedish) == 0) control.Text = swe;
                                    else if (culture.CompareTo(LanguageCode.English) == 0) control.Text = eng;
                                }
                                else
                                {
                                    // 24.11.04 AI 번역 UI 업데이트 시 사용, 평소엔 전처리기 처리
#if false
                                    var task = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Korean));
                                    task.Wait();  // 기다림. 이거 없으면 코드 계속 실행

                                    var task1 = Task.Run(async () => await runTranslator(control_text, LanguageCode.English, LanguageCode.Swedish));
                                    task1.Wait();  // 기다림. 이거 없으면 코드 계속 실행
                                    if (task.Result != null)
                                    {
                                        GlobalFunctionClass.AddEntryToXml(filePath, key, control_text, task.Result, task1.Result);
                                        if (culture.CompareTo(LanguageCode.Korean) == 0) control.Text = task.Result;
                                        else if (culture.CompareTo(LanguageCode.Swedish) == 0) control.Text = task1.Result;
                                    }
#endif
                                }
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
        private void frmRecipeInfo_Load(object sender, EventArgs e)
        {
            Tb_Load();
            Recipe_Load();
            UpdateControlTexts(this.Controls, SettingInfoClass.LANG);
        }


        private void Tb_Load()
        {
            tbContactCMD[0] = tbContactSetPoint; // dummy
            tbContactCMD[1] = tbContactSetPoint; // dummy
            tbContactCMD[2] = tbContactSetPoint;
            tbContactCMD[3] = tbContactCurrUpLimit;
            tbContactCMD[4] = tbContactCurrLowLimit;
            tbContactCMD[5] = tbContactStartVolt;
            tbContactCMD[6] = tbContactDeltaVolt;
            tbContactCMD[7] = tbContactVoltUpLimit;
            tbContactCMD[8] = tbContactVoltLowLimit;

            tbGlobalSetpoints[0] = tbGSP1;
            tbGlobalSetpoints[1] = tbGSP2;
            tbGlobalSetpoints[2] = tbGSP3;
            tbGlobalSetpoints[3] = tbGSP4;
            tbGlobalSetpoints[4] = tbGSP5;
            tbGlobalSetpoints[5] = tbGSP6;
            tbGlobalSetpoints[6] = tbGSP7;
            tbGlobalSetpoints[7] = tbGSP8;
            tbGlobalSetpoints[8] = tbGSP9;
            tbGlobalSetpoints[9] = tbGSP10;
            tbGlobalSetpoints[10] = tbGSP11;
            tbGlobalSetpoints[11] = tbGSP12;
            tbGlobalSetpoints[12] = tbGSP13;
            tbGlobalSetpoints[13] = tbGSP14;
            tbGlobalSetpoints[14] = tbGSP15;
        }

        private void Recipe_Load()
        {
            try
            {
                RecipLocalLoad();
            }
            catch (Exception ex)
            {
                GlobalFunctionClass.PopupWarning("Recipe Info Load Fail(Exception:" + ex.Message + ")");
            }
        }

        private void RecipLocalLoad()
        {
            //if (rcpclass.rcpinfo.recipe_cnt > 0)
            {
                if (rcpclass.rcpname != string.Empty)
                {
                    // recipe
                    for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvRecipeSetting.ColumnCount; j++)
                        {
                            if (j == 1)
                            {
                                Mode_Shading(rcpclass.rcpinfo.recipe[i].data[j], i);
                                dgvRecipeSetting.Rows[i].Cells[j].Value = rcpclass.rcpinfo.recipe[i].data[j];
                            }
                            else if (j == 6)
                            {
                                int timeSec = 0;
                                int.TryParse(rcpclass.rcpinfo.recipe[i].data[j], out timeSec);
                                int hour = timeSec / 3600;
                                int min = (timeSec % 3600) / 60;
                                int sec = timeSec % 60;
                                dgvRecipeSetting.Rows[i].Cells[j].Value = $"{hour.ToString("D2")}:{min.ToString("D2")}:{sec.ToString("D2")}";
                            }
                            else if (j == 8)
                            {
                                if ((double.TryParse(rcpclass.rcpinfo.recipe[i].data[j], out double capaValue) && (capaValue > 1)) || string.IsNullOrWhiteSpace(rcpclass.rcpinfo.recipe[i].data[8]))
                                {
                                    dgvRecipeSetting.Rows[i].Cells[j].Value = rcpclass.rcpinfo.recipe[i].data[j];
                                }
                                else //기존 레시피 불러오기
                                {
                                    dgvRecipeSetting.Rows[i].Cells[j].Value = null;
                                }
                            }
                            else if (j == 9) dgvRecipeSetting.Rows[i].Cells[j].Value = "Set";
                            else
                            {
                                dgvRecipeSetting.Rows[i].Cells[j].Value = rcpclass.rcpinfo.recipe[i].data[j];
                            }
                        }
                    }
                    // contact
                    for (int j = 0; j < tbContactCMD.Length; j++)
                    {
                        if (rcpclass.rcpinfo.contact.data[j] != null)
                        {
                            if (j == 0) // enable
                            {
                                btbContactCheck.Checked = (rcpclass.rcpinfo.contact.data[j].CompareTo("1") == 0 ? true : false);
                            }
                            else if (j == 1) // time
                            {
                                int timeSec = 0;
                                int.TryParse(rcpclass.rcpinfo.contact.data[j], out timeSec);
                                int hour = timeSec / 3600;
                                int min = (timeSec % 3600) / 60;
                                int sec = timeSec % 60;
                                mtbContactTime.Text = $"{hour.ToString("D2")}:{min.ToString("D2")}:{sec.ToString("D2")}";
                            }
                            else
                                tbContactCMD[j].Text = rcpclass.rcpinfo.contact.data[j];
                        }

                        else tbContactCMD[j].Text = "";
                    }
                    // protection
                    for (int j = 0; j < tbGlobalSetpoints.Length; j++)
                    {
                        tbGlobalSetpoints[j].Text = rcpclass.rcpinfo.protection.data[j];
                    }

                    lbModified.Text = rcpclass.modifytime;
                    tbNote.Text = rcpclass.contents;
                    string fullName = rcpclass.rcpname.Substring(rcpclass.rcpname.LastIndexOf('\\') + 1);
                    string name = fullName.Substring(0, fullName.LastIndexOf('.'));
                    lbProcessName.Text = name;  // 20250108 레시피 TypeNo 삭제, 레시피 이름으로 저장하도록 변경
                    //string[] typenno = name.Split('-');
                    //lbProcessType.Text = typenno[0];
                    //lbProcessNo.Text = typenno[1];
                    //typenno = null;
                }
                else
                {
                    frmMessage fm = new frmMessage("Recipe name was empty Or recipe was not selected.");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
            }
        }

        private void Mode_Shading(string modeStr, int rowindex)
        {
            int[] col = null;
            switch (modeStr)
            {
                case "NONE":
                    break;
                case "CCCV Charge":
                    col = new int[] { 5 };
                    break;
                case "CC Charge":
                    col = new int[] { 3, 4 };
                    break;
                case "CC Discharge":
                    col = new int[] { 3, 4 };
                    break;
                case "CCCV Discharge":
                    col = new int[] { 5 };
                    break;
                case "OCV":
                    col = new int[] { 2, 3, 4, 5, 8 };
                    break;
                case "Rest":
                    col = new int[] { 2, 3, 4, 5, 8 };
                    break;
            }
            GlobalFunctionClass.DGV_Shading(rowindex, col, dgvRecipeSetting);
            col = null;
        }

        public bool Recipe_Clear()
        {
            bool ret = false;
            try
            {
                // recipe
                for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvRecipeSetting.ColumnCount; j++)
                    {
                        if (j == 0) dgvRecipeSetting.Rows[i].Cells[j].Value = (i + 1).ToString();
                        else if (j == 1) dgvRecipeSetting.Rows[i].Cells[j].Value = "NONE";
                        else if (j == 7) dgvRecipeSetting.Rows[i].Cells[j].Value = "00:00:00";
                        else dgvRecipeSetting.Rows[i].Cells[j].Value = null;
                        Application.DoEvents();
                    }
                }
                // contact
                for (int j = 0; j < tbContactCMD.Length; j++)
                {
                    tbContactCMD[j].Text = string.Empty;
                }
                // modified
                lbModified.Text = "-";
                // note
                tbNote.Text = "";
                ret = true;
            }
            catch (Exception ex)
            {
                ret = false;
                throw new Exception(ex.Message);
            }
            return ret;
        }

        private void dgvRecipeSetting_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGird = (DataGridView)sender;

            if (senderGird.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                int step = e.RowIndex + 1;
                int step_index = e.RowIndex;
                string modeStr = dgvRecipeSetting.Rows[e.RowIndex].Cells[1].Value.ToString();
                int mode = 0;
                switch (modeStr)
                {
                    case "NONE":
                        mode = 0;
                        break;
                    case "CCCV Charge":
                        mode = 1;
                        break;
                    case "CC Charge":
                        mode = 2;
                        break;
                    case "CC Discharge":
                        mode = 3;
                        break;
                    case "CCCV Discharge":
                        mode = 4;
                        break;
                    case "OCV":
                        mode = 5;
                        break;
                    case "Rest":
                        mode = 6;
                        break;
                }
                frmSafetyConditionSetting set = new frmSafetyConditionSetting(mode, step, rcpclass.rcpinfo.recipe[step_index].data, true,
                    0, 0, 0, 0, 0, 0);
                set.ShowDialog();
                Array.Copy(set.GetInstance(), rcpclass.rcpinfo.recipe[step_index].data, rcpclass.rcpinfo.recipe[step_index].data.Length);
                set.Dispose();
                set = null;
            }
        }

        private void timerSS_State_Tick(object sender, EventArgs e)
        {
            for (int step_index = 0; step_index < dgvRecipeSetting.RowCount; step_index++)
            {
                //string ModeStr = dgvRecipeSetting.Rows[step_index].Cells[1].Value.ToString();
                //if (ModeStr.CompareTo("None") != 1)
                {
                    for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
                    {
                        //if (rcpclass.rcpinfo.recipe[step_index].data[(5 * i) + 9].CompareTo("1") == 0)
                        //{
                        //    DataGridViewButtonColumn buttonColumn = (DataGridViewButtonColumn)dgvRecipeSetting.Columns[9];
                        //    buttonColumn.FlatStyle = FlatStyle.Flat;
                        //    dgvRecipeSetting.Rows[step_index].Cells[9].Style.BackColor = Color.Lime;
                        //    break;
                        //}


                        if ((double.TryParse(rcpclass.rcpinfo.recipe[step_index].data[8], out double capaValue) && (capaValue > 1)) || string.IsNullOrWhiteSpace(rcpclass.rcpinfo.recipe[step_index].data[8]))
                        {
                            if (rcpclass.rcpinfo.recipe[step_index].data[(5 * i) + 9].CompareTo("1") == 0)
                            {
                                DataGridViewButtonColumn buttonColumn = (DataGridViewButtonColumn)dgvRecipeSetting.Columns[9];
                                buttonColumn.FlatStyle = FlatStyle.Flat;
                                dgvRecipeSetting.Rows[step_index].Cells[9].Style.BackColor = Color.Lime;
                                break;
                            }
                        }
                        else //기존 레시피 불러오기
                        {
                            if (rcpclass.rcpinfo.recipe[step_index].data[(5 * i) + 8].CompareTo("1") == 0)
                            {
                                DataGridViewButtonColumn buttonColumn = (DataGridViewButtonColumn)dgvRecipeSetting.Columns[9];
                                buttonColumn.FlatStyle = FlatStyle.Flat;
                                dgvRecipeSetting.Rows[step_index].Cells[9].Style.BackColor = Color.Lime;
                                break;
                            }
                        }
                    }
                }
            }
        }
    }
}
