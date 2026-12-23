using Monitor.form;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Monitor.UserControls
{
    public partial class RecipeControl : UserControl
    {
        frmMain frm;
        TextBox[] tbContactCMD = new TextBox[GlobalClass.MAX_CONTACT_LIST];
        TextBox[] tbGlobalSetpoints = new TextBox[GlobalClass.GlobalSetpointItem.Length];
        RecipeInfoClass rcpclass;
        private string cbTextBuffer = string.Empty;
        private ListBox lbRecipeList = new ListBox();
        private AutoCompleteStringCollection acscRecipe = new AutoCompleteStringCollection();

        public RecipeControl(frmMain frm)
        {
            InitializeComponent();
            GlobalFunctionClass.DoubleBuffered(dgvRecipeSetting, true);
            dgvRecipeSetting.Rows.Add(GlobalClass.MAX_RECIPE_STEP_CNT);
            for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            {
                dgvRecipeSetting.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgvRecipeSetting.Rows[i].Cells[1].Value = "NONE";
            }
            this.frm = frm;
            rcpclass = new RecipeInfoClass();

            cbRecipe.AutoCompleteCustomSource = acscRecipe;
            cbRecipe.AutoCompleteMode = AutoCompleteMode.None;
            cbRecipe.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void RecipeControl_Load(object sender, EventArgs e)
        {
            Tb_Load();
            dgvRecipeSetting.EditingControlShowing += Dgv_EditingControlShowing; // dgv 콤보박스 changed 이벤트 등록용

            // file load - reicpe folder - 확장자명 제외
            //for (int i = 0; i < GlobalClass.MAX_PROCESS_TYPE_CNT; i++) cbProcessType.Items.Add(i + 1);

            rcpclass.List(cbRecipe);
            if (cbRecipe.Items.Count > 0)
            {
                cbRecipe.SelectedIndex = 0;
            }
            else // 25.10.28 Release로 처음 열 때 로컬 레시피 하나도 없으면 로드 실패, 예외 처리
            {
                Recipe_Clear();
                rcpclass.Clear();
            }

            rcpclass.List(acscRecipe);
            hideResults(lbRecipeList);
            lbRecipeList.Click += initListBox_Click;
            lbRecipeList.Name = "lbRecipeList";
            Application.AddMessageFilter(new MouseClickMessageFilter(lbRecipeList));

            copiedRows = new List<string[]>();
            copiedRows.Clear();
        }

        private void Dgv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is ComboBox combo)
            {
                // 중복 이벤트 방지
                combo.SelectedIndexChanged -= Combo_SelectedIndexChanged;
                combo.SelectedIndexChanged += Combo_SelectedIndexChanged;
            }
        }

        private void Combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox combo)
            {
                int step_index = dgvRecipeSetting.CurrentCell.RowIndex;

                for (int i = (int)RecipeIndex.OP1_Enable; i < (int)RecipeIndex.OP33_Enable; i += 5)
                {
                    rcpclass.rcpinfo.recipe[step_index].data[i] = "0";
                }
            }
        }
        private void Tb_Load()
        {
            tbContactCMD[0] = tbContactSetPoint; // dummy enable
            tbContactCMD[1] = tbContactSetPoint; // dummy time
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

        private void ShowValidationError(string message)
        {
            using (frmMessage fm = new frmMessage(message))
            {
                fm.BackColor = Color.Orange;
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                return;
            }
        }

        private void btnRecipeSave_Click(object sender, EventArgs e)
        {
            dgvRecipeSetting.SuspendLayout();
            try
            {

                btnRecipeSave.Enabled = false;
                if (string.IsNullOrEmpty(cbRecipe.Text))
                {
                    ShowValidationError($"Please enter the Recipe Name.");
                    return;
                }
                string rcp_path = SettingInfoClass.RecipePath + cbRecipe.Text + DefineClass.RECIPE_EXTENSION;
                
                string recipe_data = string.Empty;
                // recipe
                for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
                {
                    recipe_data = string.Empty;
                    for (int j = 0; j < dgvRecipeSetting.ColumnCount - 1; j++)
                    {
                        string cell1Value = dgvRecipeSetting.Rows[i].Cells[1].Value?.ToString();

                        if (j == 1 || j == 2 || j == 4) // curr
                        {
                            if (string.Equals(cell1Value?.Trim(), "NONE", StringComparison.OrdinalIgnoreCase)) //mode가 none인지 확인 (대소문자 무시, 공백 제거)
                            {
                                rcpclass.rcpinfo.recipe[i].data[j] = dgvRecipeSetting.Rows[i].Cells[j].Value?.ToString(); //mode가 none일 경우 null이 아닌 값만 저장
                            }
                            else //mode가 none이 아닐 경우
                            {
                                if (dgvRecipeSetting.Rows[i].Cells[j].Style.BackColor != Color.Black)
                                {
                                    string cellJValue = dgvRecipeSetting.Rows[i].Cells[j].Value?.ToString();
                                    bool isZero = double.TryParse(cellJValue, out double cellValue) && cellValue == 0;
                                    bool isNullOrEmpty = string.IsNullOrWhiteSpace(cellJValue);

                                    if (isNullOrEmpty || isZero)
                                    {
                                        ShowValidationError($"Please enter the Current value.(Check No.{i + 1} step)");
                                        return;
                                    }
                                    else
                                    {
                                        rcpclass.rcpinfo.recipe[i].data[j] = cellJValue;
                                    }
                                }
                            }
                        }
                        else if (j == 3 || j == 5) // volt
                        {
                            if (string.Equals(cell1Value?.Trim(), "NONE", StringComparison.OrdinalIgnoreCase))
                            {
                                rcpclass.rcpinfo.recipe[i].data[j] = dgvRecipeSetting.Rows[i].Cells[j].Value?.ToString();
                            }
                            else
                            {
                                if (dgvRecipeSetting.Rows[i].Cells[j].Style.BackColor != Color.Black)
                                {
                                    string cellJValue = dgvRecipeSetting.Rows[i].Cells[j].Value?.ToString();
                                    bool isZero = double.TryParse(cellJValue, out double cellValue) && cellValue == 0;
                                    bool isNullOrEmpty = string.IsNullOrWhiteSpace(cellJValue);

                                    if (isNullOrEmpty || isZero)
                                    {
                                        ShowValidationError($"Please enter the Voltage value.(Check No.{i + 1} step)");
                                        return;
                                    }
                                    else
                                    {
                                        rcpclass.rcpinfo.recipe[i].data[j] = cellJValue;
                                    }
                                }
                            }
                        }
                        else if (j == 6) // 23.11.28 레시피 초 단위 변경
                        {
                            // 23.11.28 레시피 초 단위 변경
                            if (dgvRecipeSetting.Rows[i].Cells[j].Value != null)
                            {
                                int set_time = 0;
                                string[] time = dgvRecipeSetting.Rows[i].Cells[j].Value.ToString().Split(':');
                                int hour = 0, min = 0, sec = 0;
                                int.TryParse(time[0], out hour);
                                int.TryParse(time[1], out min);
                                int.TryParse(time[2], out sec);
                                set_time = (hour * 3600) + (min * 60) + (sec);
                                time = null;
                                recipe_data += set_time + ",";
                                rcpclass.rcpinfo.recipe[i].data[j] = set_time.ToString();
                                //rcpclass.rcpinfo.recipe[i].data[j] = dgvRecipeSetting.Rows[i].Cells[j].Value.ToString();
                            }
                        }
                        else if (j == 8) // capa
                        {
                            if (string.Equals(cell1Value?.Trim(), "NONE", StringComparison.OrdinalIgnoreCase))
                            {
                                rcpclass.rcpinfo.recipe[i].data[j] = dgvRecipeSetting.Rows[i].Cells[j].Value?.ToString();
                            }
                            else
                            {
                                if (dgvRecipeSetting.Rows[i].Cells[j].Style.BackColor != Color.Black)
                                {
                                    string cellJValue = dgvRecipeSetting.Rows[i].Cells[j].Value?.ToString();
                                    bool isOneOrLess = double.TryParse(cellJValue, out double cellValue) && (cellValue <= 1);
                                    bool isNullOrEmpty = string.IsNullOrWhiteSpace(cellJValue);

                                    if (isNullOrEmpty || isOneOrLess)
                                    {
                                        ShowValidationError($"Please enter the Capacity value.(Check No.{i + 1} step)");
                                        return;
                                    }
                                    else
                                    {
                                        rcpclass.rcpinfo.recipe[i].data[j] = cellJValue;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (dgvRecipeSetting.Rows[i].Cells[j].Value != null) rcpclass.rcpinfo.recipe[i].data[j] = dgvRecipeSetting.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                }
                // contact
                for (int j = 0; j < tbContactCMD.Length; j++)
                {
                    if (j == 0) // enable
                    {
                        rcpclass.rcpinfo.contact.data[j] = (btbContactCheck.Checked ? "1" : "0");
                    }
                    else if (j == 1) // time
                    {
                        int set_time = 0;
                        string[] time = mtbContactTime.Text.Split(':');
                        int hour = 0, min = 0, sec = 0;
                        int.TryParse(time[0], out hour);
                        int.TryParse(time[1], out min);
                        int.TryParse(time[2], out sec);
                        set_time = (hour * 3600) + (min * 60) + (sec);
                        time = null;
                        rcpclass.rcpinfo.contact.data[j] = set_time.ToString();
                    }
                    else
                    {
                        if (j == 2 || j == 3 || j == 4) // current
                        {
                            rcpclass.rcpinfo.contact.data[j] = tbContactCMD[j].Text;
                        }
                        else if (j == 5)
                        {
                            rcpclass.rcpinfo.contact.data[j] = "5000";
                        }
                        else // voltage
                        {
                            rcpclass.rcpinfo.contact.data[j] = tbContactCMD[j].Text;
                        }
                    }

                }
                // protection
                for (int i = 0; i < tbGlobalSetpoints.Length; i++)
                {
                    if (i == 0 || i == 1 || i == 9)// volt : 0,1,9,10,11
                    {
                        rcpclass.rcpinfo.protection.data[i] = tbGlobalSetpoints[i].Text;
                    }
                    else if (i == 2 || i == 3)// curr : 2,3
                    {
                        rcpclass.rcpinfo.protection.data[i] = tbGlobalSetpoints[i].Text;
                    }
                    else if (i == 4 || i == 5 || i == 12)// capa : 4,5,12
                    {
                        rcpclass.rcpinfo.protection.data[i] = tbGlobalSetpoints[i].Text;
                    }
                    else if (i == 8)// res : 8
                    {
                        rcpclass.rcpinfo.protection.data[i] = tbGlobalSetpoints[i].Text;
                    }
                    else if (i == 6 || i == 7 || i == 13 || i == 14)// temp : 6,7,13,14
                    {
                        rcpclass.rcpinfo.protection.data[i] = tbGlobalSetpoints[i].Text;
                    }
                    else if (i == 10)
                    {
                        rcpclass.rcpinfo.protection.data[i] = "0";  // 25.07.07 GP 11,12 비상 정지 상한, 하한 전압 삭제, 디폴트값으로 0, 4900 주는걸로 회의
                    }
                    else if (i == 11)
                    {
                        rcpclass.rcpinfo.protection.data[i] = "4900"; // 25.07.07 GP 11,12 비상 정지 상한, 하한 전압 삭제, 디폴트값으로 0, 4900 주는걸로 회의
                    }
                    else rcpclass.rcpinfo.protection.data[i] = tbGlobalSetpoints[i].Text;
                }
                // 25.10.16 Step Safety SS 10번 Default 설정 (80mA)
                {
                    for (int step_index = 0; step_index < dgvRecipeSetting.RowCount; step_index++)
                    {
                        string modeStr = dgvRecipeSetting.Rows[step_index].Cells[1].Value.ToString();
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

                        if (mode == 1 || mode == 2 || mode == 3 || mode == 4)
                        {
                            if(rcpclass.rcpinfo.recipe[step_index].data[5 * 9 + 9].CompareTo("0") == 0) // 251024 SS 10번 체크 안되어있을 때만 기본값 설정. 체크되어있으면 값은 안바꿈
                            {
                                rcpclass.rcpinfo.recipe[step_index].data[5 * 9 + 9] = "1"; // SS 1개당 5칸, SS 10번의 index (9), 스텝 기본 정보 8개 제외 시작
                                rcpclass.rcpinfo.recipe[step_index].data[5 * 9 + 10] = "80";
                            }
                        }
                    }
                }

                // 23.12.11 rcp class 추가
                if (!rcpclass.Save(rcp_path))
                {

                    frmMessage fm = new frmMessage("Failed to save the recipe.");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
                else
                {
                    // note
                    IniClass.SetIniValue("NOTE", "CONTENTS", tbNote.Text, rcp_path);

                    frmMessage fm = new frmMessage("Successfully saved the recipe.");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }

                rcpclass.List(cbRecipe);
                rcpclass.List(acscRecipe);
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage("Failed to save the recipe.");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
            finally
            {
                btnRecipeSave.Enabled = true;
                dgvRecipeSetting.ResumeLayout();
            }
        }

        private void btnRecipeClear_Click(object sender, EventArgs e)
        {
            frmMessage fms = new frmMessage("Do you want to reset the recipe?");
            fms.StartPosition = FormStartPosition.CenterScreen;
            if (fms.ShowDialog() == DialogResult.OK)
            {
                dgvRecipeSetting.SuspendLayout();
                try
                {
                    groupBox6.Enabled = false;  // 24.09.09 group box enable로 변경 - yth
                    Recipe_Clear();
                    rcpclass.Clear();
                }
                catch (Exception ex)
                {
                    frmMessage fm = new frmMessage("Failed to reset the recipe.");
                    fm.StartPosition = FormStartPosition.CenterScreen;
                    fm.ShowDialog();
                    fm.Dispose();
                    fm = null;
                }
                finally
                {
                    groupBox6.Enabled = true;
                    dgvRecipeSetting.ResumeLayout();
                }
            }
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
                        else if (j == 1)
                        {
                            Mode_Shading("NONE", i);
                            dgvRecipeSetting.Rows[i].Cells[j].Value = "NONE";
                        }
                        else if (j == 6) dgvRecipeSetting.Rows[i].Cells[j].Value = "00:00:00";
                        else if (j == 9) // set button
                            dgvRecipeSetting.Rows[i].Cells[j].Value = "Set";
                        else dgvRecipeSetting.Rows[i].Cells[j].Value = null;
                        Application.DoEvents();
                    }
                }
                // contact
                for (int j = 0; j < tbContactCMD.Length; j++)
                {
                    if (j == 0) continue;
                    else if (j == 1)
                    {
                        mtbContactTime.Text = "00:00:04"; // 25.10.15 컨택 최소 시간 4초라
                        continue;
                    }
                    else
                        tbContactCMD[j].Text = GlobalClass.ContactDefaultValue[j - 1];
                }
                // protection
                // default 없는 항목 2,4,6(discharge종류) 11,12,13,14
                for (int j = 0; j < tbGlobalSetpoints.Length; j++)
                {
                    tbGlobalSetpoints[j].Text = GlobalClass.GlobalSetpointDefaultValue[j];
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

        private static DialogResult InputBox(string title, string content)
        {
            Form form = new Form();

            Label label = new Label();
            Button buttonOk = new Button();
            Button buttonCancel = new Button();

            form.ClientSize = new Size(330, 100);
            //form.Controls.AddRange(new Control[] { label, textBox, label2, textBox2, buttonOk });
            form.Controls.AddRange(new System.Windows.Forms.Control[] { label, buttonOk, buttonCancel });
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.AcceptButton = buttonOk;
            form.ControlBox = false;
            form.CancelButton = buttonCancel;
            form.BackColor = Color.White;
            form.Font = new Font("Calibri", 9);

            form.Text = title;
            label.Text = content;
            buttonOk.Text = "Yes";
            buttonCancel.Text = "No";

            buttonOk.DialogResult = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;

            // x y x-width, y-width
            label.SetBounds(10, 19, 300, 40);
            buttonOk.SetBounds(160, 70, 70, 20);
            buttonCancel.SetBounds(240, 70, 70, 20);

            DialogResult dialogResult = form.ShowDialog();
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Dispose();
            form = null;

            return dialogResult;
        }

        private static DialogResult InputOKBox(string title, string content)
        {
            Form form = new Form();

            Label label = new Label();
            Button buttonOk = new Button();

            form.ClientSize = new Size(330, 100);
            form.Controls.AddRange(new System.Windows.Forms.Control[] { label, buttonOk });
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.AcceptButton = buttonOk;
            form.ControlBox = false;
            form.BackColor = Color.White;
            form.Font = new Font("Calibri", 9);

            form.Text = title;
            label.Text = content;
            buttonOk.Text = "OK";

            buttonOk.DialogResult = DialogResult.OK;

            // x y x-width, y-width
            label.SetBounds(10, 10, 300, 50);
            buttonOk.SetBounds(240, 70, 70, 20);

            DialogResult dialogResult = form.ShowDialog();
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Dispose();
            form = null;

            return dialogResult;
        }

        private void btnRecipeDelete_Click(object sender, EventArgs e)
        {
            if (InputBox("Recipe Delete", "Are you sure you want to delete the recipe?") == DialogResult.OK)
            {
                //if (cbRecipe.SelectedIndex >= 0)
                {
                    dgvRecipeSetting.SuspendLayout();
                    try
                    {
                        groupBox6.Enabled = false; // 24.09.09 group box enable로 변경 - yth
                        string file_name = SettingInfoClass.RecipePath + cbRecipe.Text + DefineClass.RECIPE_EXTENSION;
                        // file 검사
                        if (!File.Exists(file_name)) throw new Exception("File not found");

                        File.Delete(file_name);

                        Recipe_Clear();
                        rcpclass.Clear();

                        rcpclass.List(cbRecipe);
                        rcpclass.List(acscRecipe);
                        if (cbRecipe.Items.Count > 0) cbRecipe.SelectedIndex = 0;
                        else cbRecipe.SelectedIndex = -1;
                    }
                    catch (Exception ex)
                    {
                        frmMessage fm = new frmMessage("Recipe Delete Fail(Exception:" + ex.Message + ")");
                        fm.StartPosition = FormStartPosition.CenterScreen;
                        fm.ShowDialog();
                        fm.Dispose();
                        fm = null;
                    }
                    finally
                    {
                        groupBox6.Enabled = true;
                        dgvRecipeSetting.ResumeLayout();
                    }
                }
            }
        }

        private void dgvRecipeSetting_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            DataGridView dg = sender as DataGridView;
            int index = -1;
            int ex_col_1 = 0, ex_col_2 = 0;
            switch (dg.Name)
            {
                case nameof(dgvRecipeSetting):
                    index = 1;
                    ex_col_1 = 15; // Stop Time - 
                    ex_col_2 = 7; // Set Servo Valve
                    break;
            }
            if (dg.CurrentCell.ColumnIndex > index)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    if (dg.CurrentCell.ColumnIndex == ex_col_1)
                    {
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_KeyPress);
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_Time_KeyPress);
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_SVR_KeyPress);
                        tb.KeyPress += new KeyPressEventHandler(dgvRecipeSetting_Time_KeyPress);
                    }
                    else if (dg.CurrentCell.ColumnIndex == ex_col_2)
                    {
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_KeyPress);
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_Time_KeyPress);
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_SVR_KeyPress);
                        tb.KeyPress += new KeyPressEventHandler(dgvRecipeSetting_SVR_KeyPress);
                    }
                    else
                    {
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_KeyPress);
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_Time_KeyPress);
                        tb.KeyPress -= new KeyPressEventHandler(dgvRecipeSetting_SVR_KeyPress);
                        tb.KeyPress += new KeyPressEventHandler(dgvRecipeSetting_KeyPress);
                    }
                }
            }

            if ((e.Control is ComboBox comboBox) && (dgvRecipeSetting.CurrentCell.ColumnIndex == 1)) // mode column
            {
                // ComboBox의 SelectedIndexChanged 이벤트에 이벤트 핸들러 등록
                comboBox.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
                comboBox.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
            }
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                // 선택된 인덱스 변경 시 처리할 로직을 여기에 추가
                int selectedIndex = comboBox.SelectedIndex;
                switch (selectedIndex)
                {
                    case (int)RECIPE_INDEX.NONE:
                        {
                            int row_index = dgvRecipeSetting.CurrentCell.RowIndex;
                            GlobalFunctionClass.DGV_Shading(row_index, null, dgvRecipeSetting);
                            for (int j = 2; j < (dgvRecipeSetting.Rows[row_index].Cells.Count - 1); j++)
                            {
                                if (j == 6) dgvRecipeSetting.Rows[row_index].Cells[j].Value = "00:00:00";
                                else dgvRecipeSetting.Rows[row_index].Cells[j].Value = string.Empty;
                            }
                        }
                        break;
                    case (int)RECIPE_INDEX.CCCV_Charge:
                        {
                            GlobalFunctionClass.DGV_Shading(dgvRecipeSetting.CurrentCell.RowIndex, new int[] { 5 }, dgvRecipeSetting);
                        }
                        break;
                    case (int)RECIPE_INDEX.CC_Charge:
                        {
                            GlobalFunctionClass.DGV_Shading(dgvRecipeSetting.CurrentCell.RowIndex, new int[] { 3, 4 }, dgvRecipeSetting);
                        }
                        break;
                    case (int)RECIPE_INDEX.CC_Discharge:
                        {
                            GlobalFunctionClass.DGV_Shading(dgvRecipeSetting.CurrentCell.RowIndex, new int[] { 3, 4 }, dgvRecipeSetting);
                        }
                        break;
                    case (int)RECIPE_INDEX.CCCV_Discharge:
                        {
                            GlobalFunctionClass.DGV_Shading(dgvRecipeSetting.CurrentCell.RowIndex, new int[] { 5 }, dgvRecipeSetting);
                        }
                        break;
                    case (int)RECIPE_INDEX.OCV:
                        {
                            GlobalFunctionClass.DGV_Shading(dgvRecipeSetting.CurrentCell.RowIndex, new int[] { 2, 3, 4, 5, 8 }, dgvRecipeSetting);
                        }
                        break;
                    case (int)RECIPE_INDEX.Rest:
                        {
                            GlobalFunctionClass.DGV_Shading(dgvRecipeSetting.CurrentCell.RowIndex, new int[] { 2, 3, 4, 5, 8 }, dgvRecipeSetting);
                        }
                        break;
                }
            }
        }

        private void dgvRecipeSetting_SVR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void dgvRecipeSetting_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            string currentText = textBox.Text;
            int selectionStart = textBox.SelectionStart;
            int selectionLength = textBox.SelectionLength;

            if (e.KeyChar == '-')
            {
                // 마이너스 기호가 이미 입력되어 있거나, 첫 번째 글자가 아니면
                if (currentText.Contains("-") || selectionStart != 0)
                {
                    e.Handled = true;
                }
            }
            else if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            else if (e.KeyChar == '.' && (currentText.Contains(".") || selectionLength > 0))
            {
                e.Handled = true;
            }
        }

        private void dgvRecipeSetting_Time_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cbProcessType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string rcp_path = SettingInfoClass.RecipePath + cbRecipe.Text + DefineClass.RECIPE_EXTENSION;
                string read_data = string.Empty;
                if (File.Exists(rcp_path))
                {
                    // 23.12.11 rcp class 추가
                    rcpclass.Load(rcp_path);

                    read_data = IniClass.GetIniValue("RECIPE", "RECIPECELL1", rcp_path);
                    if (read_data != string.Empty)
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
                        // protection
                        for (int j = 0; j < tbGlobalSetpoints.Length; j++)
                        {
                            tbGlobalSetpoints[j].Text = rcpclass.rcpinfo.protection.data[j];
                        }

                        // modified
                        lbModified.Text = File.GetLastWriteTime(rcp_path).ToString("yyyy-MM-dd HH:mm:ss");
                        // note
                        read_data = IniClass.GetIniValue("NOTE", "CONTENTS", rcp_path);
                        if (read_data == string.Empty) tbNote.Text = string.Empty;
                        else tbNote.Text = read_data;

                    }
                    else
                    {
                        Recipe_Clear();
                        // 23.12.11 rcp class 추가
                        rcpclass.Clear();
                    }
                }
                else
                {
                    Recipe_Clear();
                    // 23.12.11 rcp class 추가
                    rcpclass.Clear();
                }

                if (lbRecipeList.Visible) cbRecipe.Focus();
            }
            catch (Exception ex)
            {
                frmMessage fm = new frmMessage("Recipe Load Fail(Exception:" + ex.Message + ")");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int selIndex = -1;
            string read_data = string.Empty;
            string search_note = tbSearchNote.Text;
            if (search_note.CompareTo(string.Empty) == 0) return;

            for (int i = 0; i < cbRecipe.Items.Count; i++)
            {
                string rcp_path = SettingInfoClass.RecipePath + cbRecipe.Items[i].ToString() + DefineClass.RECIPE_EXTENSION;
                if (File.Exists(rcp_path))
                {
                    read_data = IniClass.GetIniValue("NOTE", "CONTENTS", rcp_path);
                    if (read_data == string.Empty) continue;
                    else
                    {
                        if (read_data.Contains(search_note))
                        {
                            selIndex = i;
                            break;
                        }
                        else continue;
                    }
                }
            }

            if (selIndex > -1)
            {
                cbRecipe.SelectedIndex = selIndex;
            }
            else
            {
                frmMessage fm = new frmMessage("Notes not found");
                fm.StartPosition = FormStartPosition.CenterScreen;
                fm.ShowDialog();
                fm.Dispose();
                fm = null;
            }
        }

        private void tbContact_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void mtbContactTime_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MaskedTextBox t = sender as MaskedTextBox;
            switch (t.Name)
            {
                case nameof(mtbContactTime):
                    {
                        // 0 채우기
                        {
                            string[] time = t.Text.Split(':');
                            int hour = 0, min = 0, sec = 0;
                            int.TryParse(time[0].Replace("_", "0"), out hour);
                            int.TryParse(time[1].Replace("_", "0"), out min);
                            int.TryParse(time[2].Replace("_", "0"), out sec);
                            t.Text = $"{hour.ToString("D2")}:{min.ToString("D2")}:{sec.ToString("D2")}";
                            time = null;

                        }
                        // limit check
                        {
                            int set_time = 0;
                            string[] time = t.Text.Split(':');
                            int hour = 0, min = 0, sec = 0;
                            int.TryParse(time[0], out hour);
                            int.TryParse(time[1], out min);
                            int.TryParse(time[2], out sec);
                            set_time = (hour * 3600) + (min * 60) + (sec);
                            time = null;
                            if (set_time > GlobalClass.MAX_CONTACT_TIME || set_time < 0)
                                t.Text = "00:00:00";
                        }

                        if (btbContactCheck.Checked)
                        {
                            string timeText = mtbContactTime.Text;

                            if (TimeSpan.TryParse(timeText, out TimeSpan inputTime))
                            {
                                if (inputTime.TotalSeconds < 4)
                                {
                                    MessageBox.Show("컨택 체크 시간을 4초 이상 입력해주세요.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    e.Cancel = true; // 포커스 이동 방지
                                }
                            }
                            else
                            {
                                MessageBox.Show("올바른 시간 형식을 입력해주세요.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                e.Cancel = true;
                            }
                        }
                    }
                    break;
            }
        }

        private void tbContact_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox t = sender as TextBox;
            switch (t.Name)
            {
                case "tbOpCurr":
                    {
                        if (!int.TryParse(t.Text, out int value) || value > 1000 || value < 0)
                            t.Text = "0";
                    }
                    break;
                case "tbPassVolt":
                case "tbReVolt":
                    {
                        if (!int.TryParse(t.Text, out int value) || value > 4300 || value < 0)
                            t.Text = "0";
                    }
                    break;
                // 24.01.17 recipe contact 변경
                case nameof(tbContactSetPoint):
                case nameof(tbContactCurrLowLimit):
                case nameof(tbContactCurrUpLimit):
                    {
                        if (!float.TryParse(t.Text, out float value) || value > GlobalClass.MAX_CONTACT_CURR || value < 0)
                            t.Text = "0";
                    }
                    break;
                case nameof(tbContactDeltaVolt):
                case nameof(tbContactStartVolt):
                case nameof(tbContactVoltLowLimit):
                case nameof(tbContactVoltUpLimit):
                    {
                        if (!float.TryParse(t.Text, out float value) || value > GlobalClass.MAX_CONTACT_VOLT || value < 0)
                            t.Text = "0";
                    }
                    break;
            }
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
                // 24.01.11 operation time 전달
                int set_time = 0;
                string[] time = dgvRecipeSetting.Rows[step_index].Cells[6].Value.ToString().Split(':');
                int hour = 0, min = 0, sec = 0;
                int.TryParse(time[0], out hour);
                int.TryParse(time[1], out min);
                int.TryParse(time[2], out sec);
                set_time = (hour * 3600) + (min * 60) + (sec);


                float gsp5 = 10000;
                float.TryParse(tbGlobalSetpoints[4].Text, out gsp5);
                //gsp5 *= 1000; // 단위 변환 Ah -> mAh
                float gsp6 = 10000;
                float.TryParse(tbGlobalSetpoints[5].Text, out gsp6);
                //gsp6 *= 1000;
                float gsp7 = 100;
                float.TryParse(tbGlobalSetpoints[6].Text, out gsp7);
                //위에는 왜 사용하는거지??

                //2:set curr
                //3:set volt
                //5:cutoff volt
                float setvolt = 4300;
                float cutoffvolt = 4300;
                float setcurr = 80000;
                if (dgvRecipeSetting.Rows[e.RowIndex].Cells[2].Value != null) float.TryParse(dgvRecipeSetting.Rows[e.RowIndex].Cells[2].Value.ToString(), out setcurr);
                if (dgvRecipeSetting.Rows[e.RowIndex].Cells[3].Value != null) float.TryParse(dgvRecipeSetting.Rows[e.RowIndex].Cells[3].Value.ToString(), out setvolt);
                if (dgvRecipeSetting.Rows[e.RowIndex].Cells[4].Value != null) float.TryParse(dgvRecipeSetting.Rows[e.RowIndex].Cells[4].Value.ToString(), out cutoffvolt);

                // mode NONE일땐 호출 안되게? -> 미리설정 불가능
                frmSafetyConditionSetting set = new frmSafetyConditionSetting(mode, step, rcpclass.rcpinfo.recipe[step_index].data, false,
                    set_time, setcurr, setvolt, cutoffvolt, gsp5, gsp6);
                set.ShowDialog();
                Array.Copy(set.GetInstance(), rcpclass.rcpinfo.recipe[step_index].data, rcpclass.rcpinfo.recipe[step_index].data.Length);
                set.Dispose();
                set = null;
            }
        }

        private string copyRecipe = string.Empty;
        private string destRecipe = string.Empty;
        private void btnRecipeSet_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;

            switch (b.Name)
            {
                case nameof(btnCopy):
                    {
                        // 데이터 복사
                        rcpclass.Copy();
                    }
                    break;
                case nameof(btnPaste):
                    {
                        rcpclass.Paste();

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
                        // protection
                        for (int j = 0; j < tbGlobalSetpoints.Length; j++)
                        {
                            tbGlobalSetpoints[j].Text = rcpclass.rcpinfo.protection.data[j];
                        }
                    }
                    break;
            }
        }

        private bool cellselect = false;
        private List<string[]> copiedRows;
        // 23.12.19 추가 필요 사항
        private void dgvRecipeSetting_KeyDown(object sender, KeyEventArgs e)
        {
            //GlobalFunctionClass.DgvRcpCopyFunc(e, dgvRecipeSetting);
            // copy
            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.C)
            {
                CopySelectedRows();
            }
            // paste
            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.V)
            {
                PasteRows();
            }
            // clear
            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.X)
            {
                DeleteSelectedRows();
            }
            // 속성 변경 fullrowselect <> cellselect
            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.B)
            {
                if (!cellselect)
                {
                    // cell
                    cellselect = true;
                    dgvRecipeSetting.SelectionMode = DataGridViewSelectionMode.CellSelect;
                }
                else
                {
                    // row
                    cellselect = false;
                    dgvRecipeSetting.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
            }
        }

        private bool IsDesiredColumnSelected()
        {
            // 여기에서 특정 열이 선택되었는지 여부를 확인
            // 예를 들어, 특정 열의 인덱스가 2라고 가정
            int desiredColumnIndex = 6;

            //if (dgvRecipeSetting.CurrentCell != null && dgvRecipeSetting.CurrentCell.ColumnIndex == desiredColumnIndex)
            if (dgvRecipeSetting.CurrentCell.ColumnIndex == desiredColumnIndex)
            {
                return true;
            }
            return false;
        }

        private void DeleteSelectedRows()
        {
            foreach (DataGridViewRow selectedRow in dgvRecipeSetting.SelectedRows)
            {
                for (int i = 1; i < selectedRow.Cells.Count - 1; i++)
                {
                    if (i == 1)
                    {
                        Mode_Shading("NONE", selectedRow.Index);
                        selectedRow.Cells[i].Value = "NONE";
                    }
                    else if (i == 6) selectedRow.Cells[i].Value = "00:00:00";
                    else selectedRow.Cells[i].Value = string.Empty;
                }
                for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
                {
                    rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 9] = "0";
                    rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 10] = "0";
                    rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 11] = "0";
                    rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 12] = "1";
                    rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 13] = "1";
                }
            }
            //rcpclass.Clear();
        }

        private void CopySelectedRows()
        {
            copiedRows.Clear();
            foreach (DataGridViewRow selectedRow in dgvRecipeSetting.SelectedRows)
            {
                // 선택한 행의 데이터를 배열로 복사
                /*
                string[] rowData = new string[selectedRow.Cells.Count - 2];
                for (int i = 1; i < selectedRow.Cells.Count - 1; i++)
                {
                    rowData[i - 1] = Convert.ToString(selectedRow.Cells[i].Value);
                }
                */
                string[] rowData = new string[GlobalClass.MAX_RECIPE_LIST - 1]; // number 제외
                Array.Clear(rowData, 0, rowData.Length);
                for (int i = 1; i < selectedRow.Cells.Count - 1; i++)
                {
                    rowData[i - 1] = Convert.ToString(selectedRow.Cells[i].Value);
                }
                for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
                {
                    rowData[(i * 5) + 8] = rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 9];
                    rowData[(i * 5) + 9] = rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 10];
                    rowData[(i * 5) + 10] = rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 11];
                    rowData[(i * 5) + 11] = rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 12];
                    rowData[(i * 5) + 12] = rcpclass.rcpinfo.recipe[selectedRow.Index].data[(i * 5) + 13];
                }
                copiedRows.Add(rowData);
                rowData = null;
            }
            copiedRows.Reverse();
        }

        private void PasteRows()
        {
            if (copiedRows.Count == 0 || dgvRecipeSetting.SelectedCells.Count == 0)
            {
                return;
            }
            if (dgvRecipeSetting.SelectedRows.Count == 1)
            {
                DataGridViewCell startCell = dgvRecipeSetting.SelectedCells[0];
                int rowIndex = startCell.RowIndex;
                foreach (string[] rowData in copiedRows)
                {
                    if (rowIndex < dgvRecipeSetting.Rows.Count)
                    {
                        /*
                        for (int i = 1; i < rowData.Length + 1; i++)
                        {
                            if (i == 1) Mode_Shading(rowData[i - 1], rowIndex);
                            dgvRecipeSetting[i, rowIndex].Value = rowData[i - 1];
                        }
                        */
                        for (int i = 1; i < dgvRecipeSetting.SelectedRows[0].Cells.Count - 1; i++)
                        {
                            if (i == 1) Mode_Shading(rowData[i - 1], rowIndex);
                            dgvRecipeSetting[i, rowIndex].Value = rowData[i - 1];
                        }
                        for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
                        {
                            rcpclass.rcpinfo.recipe[rowIndex].data[(i * 5) + 9] = rowData[(i * 5) + 8];
                            rcpclass.rcpinfo.recipe[rowIndex].data[(i * 5) + 10] = rowData[(i * 5) + 9];
                            rcpclass.rcpinfo.recipe[rowIndex].data[(i * 5) + 11] = rowData[(i * 5) + 10];
                            rcpclass.rcpinfo.recipe[rowIndex].data[(i * 5) + 12] = rowData[(i * 5) + 11];
                            rcpclass.rcpinfo.recipe[rowIndex].data[(i * 5) + 13] = rowData[(i * 5) + 12];
                        }
                        rowIndex++;
                    }
                    else
                    {
                        break; // DataGridView의 행 개수를 초과하면 중지
                    }
                }
            }
            else // multi select
            {
                if (copiedRows.Count == 1)
                {
                    for (int i = dgvRecipeSetting.SelectedRows.Count - 1; i >= 0; i--)
                    {
                        for (int j = 1; j < dgvRecipeSetting.SelectedRows[0].Cells.Count - 1; j++)
                        {
                            if (j == 1) Mode_Shading(copiedRows[0][j - 1], dgvRecipeSetting.SelectedRows[i].Index);
                            dgvRecipeSetting[j, dgvRecipeSetting.SelectedRows[i].Index].Value = copiedRows[0][j - 1];
                        }
                        for (int j = 0; j < GlobalClass.SafetyTestItem.Length; j++)
                        {
                            rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 9] = copiedRows[0][(j * 5) + 8];
                            rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 10] = copiedRows[0][(j * 5) + 9];
                            rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 11] = copiedRows[0][(j * 5) + 10];
                            rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 12] = copiedRows[0][(j * 5) + 11];
                            rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 13] = copiedRows[0][(j * 5) + 12];
                        }
                    }
                }
                else
                {
                    int copiedIndex = 0;
                    for (int i = dgvRecipeSetting.SelectedRows.Count - 1; i >= 0; i--)
                    {
                        if (copiedIndex < copiedRows.Count)
                        {
                            for (int j = 1; j < dgvRecipeSetting.SelectedRows[0].Cells.Count - 1; j++)
                            {
                                if (j == 1) Mode_Shading(copiedRows[copiedIndex][j - 1], dgvRecipeSetting.SelectedRows[i].Index);
                                dgvRecipeSetting[j, dgvRecipeSetting.SelectedRows[i].Index].Value = copiedRows[copiedIndex][j - 1];
                            }
                            for (int j = 0; j < GlobalClass.SafetyTestItem.Length; j++)
                            {
                                rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 9] = copiedRows[copiedIndex][(j * 5) + 8];
                                rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 10] = copiedRows[copiedIndex][(j * 5) + 9];
                                rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 11] = copiedRows[copiedIndex][(j * 5) + 10];
                                rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 12] = copiedRows[copiedIndex][(j * 5) + 11];
                                rcpclass.rcpinfo.recipe[dgvRecipeSetting.SelectedRows[i].Index].data[(j * 5) + 13] = copiedRows[copiedIndex][(j * 5) + 12];
                            }
                            copiedIndex++;
                        }
                        else break;
                    }
                }
            }

        }

        private void tbGSP_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox t = sender as TextBox;
            float max = 1;
            switch (t.Name)
            {
                case nameof(tbGSP1):
                    max = GlobalClass.MAX_GSP1;
                    break;
                case nameof(tbGSP2):
                    max = GlobalClass.MAX_GSP2;
                    break;
                case nameof(tbGSP3):
                    max = GlobalClass.MAX_GSP3;
                    break;
                case nameof(tbGSP4):
                    max = GlobalClass.MAX_GSP4;
                    break;
                case nameof(tbGSP5):
                    max = GlobalClass.MAX_GSP5;
                    break;
                case nameof(tbGSP6):
                    max = GlobalClass.MAX_GSP6;
                    break;
                case nameof(tbGSP7):
                    max = GlobalClass.MAX_GSP7;
                    break;
                case nameof(tbGSP8):
                    max = GlobalClass.MAX_GSP8;
                    break;
                case nameof(tbGSP10):
                    max = GlobalClass.MAX_GSP10;
                    break;
                case nameof(tbGSP11):
                    max = GlobalClass.MAX_GSP11;
                    break;
                case nameof(tbGSP12):
                    max = GlobalClass.MAX_GSP12;
                    break;
                case nameof(tbGSP13):
                    max = GlobalClass.MAX_GSP13;
                    break;
                case nameof(tbGSP14):
                    max = GlobalClass.MAX_GSP14;
                    break;
                case nameof(tbGSP15):
                    max = GlobalClass.MAX_GSP15;
                    break;
            }
            if (!float.TryParse(t.Text, out float value) || value > max || value < 0)
                t.Text = "0";
        }

        private void btnBatchApply_Click(object sender, EventArgs e)
        {
            // 선택된 행의 mode 알아오기
            if (dgvRecipeSetting.SelectedRows.Count > 0)
            {
                int index = dgvRecipeSetting.SelectedCells[0].RowIndex;
                string modeStr = dgvRecipeSetting.Rows[index].Cells[1].Value.ToString();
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


                Button b = sender as Button;
                switch (b.Name)
                {
                    case nameof(btnOSPbatchSame): // 동일한 단계 유형에 모두 안전 적용 - 동일한 모드에만 적용
                        {
                            frmMessage fms = new frmMessage("Do you want to change operation set point settings?");
                            fms.StartPosition = FormStartPosition.CenterScreen;
                            if (fms.ShowDialog() == DialogResult.OK)
                            {
                                for (int i = 0; i < rcpclass.rcpinfo.recipe.Length; i++)
                                {
                                    if (i != index)
                                    {
                                        if (dgvRecipeSetting.Rows[i].Cells[1].Value.ToString().CompareTo("NONE") == 0) continue;
                                        else
                                        {
                                            if (modeStr.CompareTo(dgvRecipeSetting.Rows[i].Cells[1].Value.ToString()) == 0) // 같은 모드인 경우 적용
                                            {
                                                for (int j = 0; j < GlobalClass.SafetyTestItem.Length - GlobalClass.SafetyRemove; j++)
                                                {
                                                    rcpclass.rcpinfo.recipe[i].data[(j * 5) + 9] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 9];
                                                    rcpclass.rcpinfo.recipe[i].data[(j * 5) + 10] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 10];
                                                    rcpclass.rcpinfo.recipe[i].data[(j * 5) + 11] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 11];
                                                    rcpclass.rcpinfo.recipe[i].data[(j * 5) + 12] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 12];
                                                    rcpclass.rcpinfo.recipe[i].data[(j * 5) + 13] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 13];
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            fms.Dispose();
                            fms = null;
                        }
                        break;
                    case nameof(btnOSPbatchAll): // 모든 단계 유형에 모두 안전 적용 - 모든 스텝에 적용
                        {
                            frmMessage fms = new frmMessage("Do you want to change operation set point settings?");
                            fms.StartPosition = FormStartPosition.CenterScreen;
                            if (fms.ShowDialog() == DialogResult.OK)
                            {
                                for (int i = 0; i < rcpclass.rcpinfo.recipe.Length; i++)
                                {
                                    if (i != index)
                                    {
                                        if (dgvRecipeSetting.Rows[i].Cells[1].Value.ToString().CompareTo("NONE") == 0) continue;
                                        else
                                        {
                                            for (int j = 0; j < GlobalClass.SafetyTestItem.Length - GlobalClass.SafetyRemove; j++)
                                            {
                                                rcpclass.rcpinfo.recipe[i].data[(j * 5) + 9] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 9];
                                                rcpclass.rcpinfo.recipe[i].data[(j * 5) + 10] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 10];
                                                rcpclass.rcpinfo.recipe[i].data[(j * 5) + 11] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 11];
                                                rcpclass.rcpinfo.recipe[i].data[(j * 5) + 12] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 12];
                                                rcpclass.rcpinfo.recipe[i].data[(j * 5) + 13] = rcpclass.rcpinfo.recipe[index].data[(j * 5) + 13];
                                            }
                                        }
                                    }
                                }
                            }
                            fms.Dispose();
                            fms = null;
                        }
                        break;
                }
            }
        }

        private void btnRcpWrite_Click(object sender, EventArgs e)
        {
            RecipePackData rcp = new RecipePackData();
            rcp.recipe = new RecipeData[GlobalClass.MAX_RECIPE_STEP_CNT];
            //rcp.recipe_cnt = 100;
            rcp.recipe_cnt = 1;
            rcp.contact.data = new string[GlobalClass.MAX_CONTACT_LIST];
            rcp.protection.data = new string[GlobalClass.MAX_PROTECTION_LIST];
            string ch = string.Empty;
            for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
            {
                ch += (i + 1).ToString() + ",";
            }

            string read_master = string.Empty, read_kernel = string.Empty, read_temp = string.Empty, read_fan = string.Empty;

            // recipe
            for (int i = 0; i < dgvRecipeSetting.Rows.Count; i++)
            {
                rcp.recipe[i].data = new string[GlobalClass.MAX_RECIPE_LIST];
                for (int j = 0; j < dgvRecipeSetting.ColumnCount - 1; j++)
                {
                    if (j == 1)
                    {
                        switch (rcpclass.rcpinfo.recipe[i].data[j])
                        {
                            case "NONE": rcp.recipe[i].data[j] = "0"; break;
                            case "Rest": rcp.recipe[i].data[j] = "1"; break;
                            case "CC Charge": rcp.recipe[i].data[j] = "2"; break;
                            case "CCCV Charge": rcp.recipe[i].data[j] = "3"; break;
                            case "CC Discharge": rcp.recipe[i].data[j] = "4"; break;
                            case "CCCV Discharge": rcp.recipe[i].data[j] = "5"; break;
                            case "OCV": rcp.recipe[i].data[j] = "6"; break;
                        }
                    }
                    else if (j == 6) // 23.11.28 레시피 초 단위 변경
                    {
                        // 23.11.28 레시피 초 단위 변경
                        int set_time = 0;
                        string[] time = dgvRecipeSetting.Rows[i].Cells[j].Value.ToString().Split(':');
                        int hour = 0, min = 0, sec = 0;
                        int.TryParse(time[0], out hour);
                        int.TryParse(time[1], out min);
                        int.TryParse(time[2], out sec);
                        set_time = (hour * 3600) + (min * 60) + (sec);
                        time = null;
                        rcp.recipe[i].data[j] = set_time.ToString();
                    }
                    else
                    {
                        if (dgvRecipeSetting.Rows[i].Cells[j].Value != null) rcp.recipe[i].data[j] = dgvRecipeSetting.Rows[i].Cells[j].Value.ToString();
                    }

                }
            }
            // contact
            for (int j = 0; j < tbContactCMD.Length; j++)
            {
                if (j == 0) // enable
                {
                    rcp.contact.data[j] = btbContactCheck.Checked ? "1" : "0";
                }
                else if (j == 1)  // time
                {
                    int set_time = 0;
                    string[] time = mtbContactTime.Text.Split(':');
                    int hour = 0, min = 0, sec = 0;
                    int.TryParse(time[0], out hour);
                    int.TryParse(time[1], out min);
                    int.TryParse(time[2], out sec);
                    set_time = (hour * 3600) + (min * 60) + (sec);
                    time = null;
                    rcp.contact.data[j] = set_time.ToString();
                }
                else
                    rcp.contact.data[j] = tbContactCMD[j].Text;
            }
            // protection
            for (int i = 0; i < tbGlobalSetpoints.Length; i++)
            {
                rcp.protection.data[i] = tbGlobalSetpoints[i].Text;
            }
            int select = GlobalClass.GetChamberIndex();
            if (select >= 0)
            {
                var chamber = GlobalClass.Chamber[select];
                string result_str = chamber.sbc_client.RecipeWrite(rcp, ch.Remove(ch.Length - 1));
                if (result_str.CompareTo("SUCCESS") == 0) GlobalFunctionClass.PopupSuccess("Success");
                else GlobalFunctionClass.PopupWarning("Fail(" + result_str + ")");
            }
            else GlobalFunctionClass.PopupWarning("Chamber is not selected.");
        }

        private void dgvRecipeSetting_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dg = sender as DataGridView;
            if (dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null) return;
            string cellValue = dg.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
            // 24.01.31 mode - none 아닐 때만
            switch (dg.Name)
            {
                case nameof(dgvRecipeSetting):
                    if (e.ColumnIndex == 2 || e.ColumnIndex == 4) // current
                    {
                        if (cellValue != null && cellValue != string.Empty && dgvRecipeSetting.Rows[e.RowIndex].Cells[1].Value.ToString().CompareTo("NONE") != 0)
                        {
                            // 25.03.10 gp3, 4 구분 charge, discharge
                            float max = 0;
                            string modeStr = dgvRecipeSetting.Rows[e.RowIndex].Cells[1].Value.ToString();
                            switch (modeStr)
                            {
                                case "CC Discharge":
                                case "CCCV Discharge":
                                    float.TryParse(tbGSP4.Text, out max);
                                    break;
                                default:
                                    float.TryParse(tbGSP3.Text, out max);
                                    break;
                            }

                            if (float.TryParse(cellValue, out float value))
                            {
                                if (value < 0) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                                else if (value > max) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = max;
                            }

                            //// gsp 기준 limit 설정
                            //float.TryParse(tbGSP3.Text, out float max);
                            //if (float.TryParse(cellValue, out float value))
                            //{
                            //    if (value < 0) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                            //    else if (value > max) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = max;
                            //}
                        }
                    }
                    else if (e.ColumnIndex == 3 || e.ColumnIndex == 5) // voltage
                    {
                        if (cellValue != null && cellValue != string.Empty && dgvRecipeSetting.Rows[e.RowIndex].Cells[1].Value.ToString().CompareTo("NONE") != 0)
                        {
                            float.TryParse(tbGSP2.Text, out float min);
                            float.TryParse(tbGSP1.Text, out float max);
                            if (float.TryParse(cellValue, out float value))
                            {
                                if (value > max) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = max;
                                else if (value < min) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = min;
                            }
                        }
                    }
                    else if (e.ColumnIndex == 6) // time format setting // 23.11.28 레시피 초 단위 변경
                    {
                        // 0 채우기 추가
                        {
                            string[] time = dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString().Split(':');
                            int hour = 0, min = 0, sec = 0;
                            int.TryParse(time[0].Replace("_", "0"), out hour);
                            int.TryParse(time[1].Replace("_", "0"), out min);
                            int.TryParse(time[2].Replace("_", "0"), out sec);
                            dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = $"{hour.ToString("D2")}:{min.ToString("D2")}:{sec.ToString("D2")}";
                            time = null;
                        }
                    }
                    else if (e.ColumnIndex == 7) // vacuum
                    {
                        if (cellValue != null && cellValue != string.Empty && dgvRecipeSetting.Rows[e.RowIndex].Cells[1].Value.ToString().CompareTo("NONE") != 0)
                        {
                            if (!float.TryParse(cellValue, out float value) || value < -100 || value > 0)
                                dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                        }
                    }
                    else if (e.ColumnIndex == 8) // capacity
                    {
                        if (cellValue != null && cellValue != string.Empty && dgvRecipeSetting.Rows[e.RowIndex].Cells[1].Value.ToString().CompareTo("NONE") != 0)
                        {
                            float.TryParse(tbGSP6.Text, out float min);
                            float.TryParse(tbGSP5.Text, out float max);
                            if (float.TryParse(cellValue, out float value))
                            {
                                if (value > max) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = max;
                                else if (value < 0) dgvRecipeSetting.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                            }
                        }
                    }
                    break;
            }
        }

        private void tbSearchNote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.LineFeed)
            {
                btnSearch_Click(null, null);
            }
        }

        private void cbRecipe_KeyDown(object sender, KeyEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            ListBox lb = new ListBox();
            switch (cb.Name)
            {
                case nameof(cbRecipe):
                    lb = lbRecipeList;
                    break;
            }

            if (lb.Visible && (lb.Items.Count > 0))
            {
                int sel = lb.SelectedIndex;
                if (e.KeyCode == Keys.Down)
                {
                    if (sel == -1) lb.SelectedIndex = 0;

                    if (lb.Items.Count > (sel + 1))
                    {
                        lb.SelectedIndex = ++sel;
                        cb.Text = lb.Items[lb.SelectedIndex].ToString();
                    }
                    else
                    {
                        lb.SelectedIndex = -1;
                        cb.Text = cbTextBuffer;
                    }
                    e.Handled = true;
                    MoveCursorToEnd(cb);
                }
                else if (e.KeyCode == Keys.Up)
                {
                    if (sel > 0)
                    {
                        lb.SelectedIndex = --sel;
                        if (sel > -1) cb.Text = lb.Items[lb.SelectedIndex].ToString();
                    }
                    else
                    {
                        if (sel == -1)
                        {
                            lb.SelectedIndex = lb.Items.Count - 1;
                            cb.Text = lb.Items[lb.SelectedIndex].ToString();
                        }
                        else
                        {
                            lb.SelectedIndex = -1;
                            cb.Text = cbTextBuffer;
                        }
                    }
                    MoveCursorToEnd(cb);
                    e.Handled = true;
                }
            }
        }

        private void cbRecipe_KeyUp(object sender, KeyEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            ListBox lb = new ListBox();
            switch (cb.Name)
            {
                case nameof(cbRecipe):
                    lb = lbRecipeList;
                    break;
            }

            if (e.KeyCode != Keys.Down && e.KeyCode != Keys.Up && e.KeyCode != Keys.Enter)
            {
                lb.Items.Clear();
                if (cb.Text.Length == 0)
                {
                    hideResults(lb);
                    return;
                }

                foreach (String s in cb.AutoCompleteCustomSource)
                {
                    if (s.ToUpper().Contains(cb.Text.ToUpper()))
                    {
                        lb.Items.Add(s);
                        lb.Visible = true;
                    }
                }

                if (lb.Items.Count > 0)
                {
                    PositionListBoxBelowComboBox(cb, lb); // 콤보박스 위치에 따라 ListBox의 위치와 너비를 설정
                }
                else
                {
                    hideResults(lb);
                }
                cbTextBuffer = cb.Text; // buffer save
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (lb.SelectedIndex > -1)
                {
                    cb.Text = lb.Items[lb.SelectedIndex].ToString();
                }
                hideResults(lb);
            }
        }

        private void MoveCursorToEnd(ComboBox cb)
        {
            cb.SelectionStart = cb.Text.Length; // Set the cursor to the end
            cb.SelectionLength = 0; // Ensure no text is selected
        }

        private void hideResults(ListBox lb)
        {
            lb.Visible = false;
        }

        private void PositionListBoxBelowComboBox(ComboBox cb, ListBox lb)
        {
            // ComboBox의 절대 위치를 가져옴
            Point comboBoxLocation = tableLayoutPanel1.PointToClient(cb.Parent.PointToScreen(cb.Location));

            // Form에서 ListBox를 직접 배치
            lb.Left = comboBoxLocation.X;
            lb.Top = comboBoxLocation.Y + cb.Height; // ComboBox 바로 아래에 ListBox 배치
            lb.Width = cb.Width;
            lb.Height = 340; // 20 개 기준

            // ListBox의 Parent를 폼으로 설정해 TableLayout과 분리
            lb.Parent = this;
            lb.BringToFront(); // ListBox를 최상단에 위치시킴
        }

        private void initListBox_Click(object sender, EventArgs e)
        {
            ListBox lb = sender as ListBox;
            ComboBox cb = new ComboBox();
            switch (lb.Name)
            {
                case nameof(lbRecipeList):
                    cb = cbRecipe;
                    break;
            }

            if (lb.SelectedIndex > -1)
            {
                cb.Text = lb.Items[lb.SelectedIndex].ToString();
                hideResults(lb);
            }
        }

        public class MouseClickMessageFilter : IMessageFilter
        {
            private ListBox _listBox;
            public MouseClickMessageFilter(ListBox listBox)
            {
                _listBox = listBox;
            }

            public bool PreFilterMessage(ref Message m)
            {
                const int WM_LBUTTONDOWN = 0x0201; // Windows message for mouse left button down

                if (m.Msg == WM_LBUTTONDOWN && _listBox.Visible)
                {
                    // Get mouse position relative to the screen
                    Point mousePos = Control.MousePosition;

                    // Convert ListBox's screen position to client position
                    Point listBoxScreenPos = _listBox.PointToScreen(Point.Empty);
                    int tempx = listBoxScreenPos.X - _listBox.Bounds.X; // form - control
                    int tempy = listBoxScreenPos.Y - _listBox.Bounds.Y;
                    // Calculate relative mouse position inside the ListBox
                    Point relativeMousePos = new Point(mousePos.X - tempx, mousePos.Y - tempy);


                    // Check if the click is outside the ListBox bounds
                    if (!_listBox.Bounds.Contains(relativeMousePos))
                    {
                        int x = _listBox.Location.X;
                        _listBox.Visible = false; // Hide ListBox if clicked outside
                    }
                }
                return false;
            }
        }

        private void timerSS_State_Tick(object sender, EventArgs e)
        {
            for (int step_index = 0; step_index < dgvRecipeSetting.RowCount; step_index++)
            {
                bool is_SS_Set = false;
                //string ModeStr = dgvRecipeSetting.Rows[step_index].Cells[1].Value.ToString();
                //if (ModeStr.CompareTo("None") != 1)
                {
                    for (int i = 0; i < GlobalClass.SafetyTestItem.Length; i++)
                    {
                        if ((double.TryParse(rcpclass.rcpinfo.recipe[step_index].data[8], out double capaValue) && (capaValue > 1)) || string.IsNullOrWhiteSpace(rcpclass.rcpinfo.recipe[step_index].data[8]))
                        {
                            if (rcpclass.rcpinfo.recipe[step_index].data[(5 * i) + 9].CompareTo("1") == 0)
                            {
                                is_SS_Set = true;
                                break;
                            }
                        }
                        else //기존 레시피 불러오기
                        {
                            if (rcpclass.rcpinfo.recipe[step_index].data[(5 * i) + 8].CompareTo("1") == 0)
                            {
                                is_SS_Set = true;
                                break;
                            }
                        }
                    }
                    if(is_SS_Set)
                    {
                        //DataGridViewButtonColumn buttonColumn = (DataGridViewButtonColumn)dgvRecipeSetting.Columns[8];
                        //buttonColumn.FlatStyle = FlatStyle.Flat;
                        dgvRecipeSetting.Rows[step_index].Cells[9].Style.BackColor = Color.Lime;
                    }
                    else dgvRecipeSetting.Rows[step_index].Cells[9].Style.BackColor = Color.White;
                    
                }
            }
        }
    }
}
