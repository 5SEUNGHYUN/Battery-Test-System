using Monitor.form;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static Monitor.userclass.CommunicationDefineClass;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.Chamber.ChamberProcessClass;


// test code
#if false // 23.11.09 PLC OPCUA
#else //23.11.09 PLC Modbus
#endif

namespace Monitor.UserControls.StageStatus
{
    public partial class EquipmentOperationControl : UserControl
    {
        private Label[] SeqList = new Label[System.Enum.GetValues(typeof(SEQ_STATE)).Length];
        SEQ_STATE seq_current_index = SEQ_STATE.Stopped;

        public EquipmentOperationControl()
        {
            InitializeComponent();
            GlobalFunctionClass.DoubleBuffered(dgvChSelect, true);
            Array data = Enum.GetValues(typeof(SEQ_STATE));
            for (int i = 0; i < SeqList.Length; i++)
            {
                SeqList[i] = new Label();
                SeqList[i].Font = this.Font;
                SeqList[i].Text = GlobalFunctionClass.AddSpacesBetweenCapitalLetters(data.GetValue(i).ToString());
                tlpSeqState.Controls.Add(SeqList[i], 0, i + 2);
                tlpSeqState.SetColumnSpan(SeqList[i], 2);
                SeqList[i].BorderStyle = BorderStyle.FixedSingle;
                SeqList[i].Margin = new Padding(3);
                SeqList[i].TextAlign = ContentAlignment.MiddleCenter;
                SeqList[i].Dock = DockStyle.Fill;
            }
            SeqIndexSet(seq_current_index);
            timerRealData.Enabled = true;
        }

        private void SeqIndexSet(SEQ_STATE index)
        {
            SeqList[(int)seq_current_index].ForeColor = Color.Black;
            SeqList[(int)seq_current_index].BackColor = Color.White;
            seq_current_index = index;
            SeqList[(int)seq_current_index].ForeColor = Color.White;
            SeqList[(int)seq_current_index].BackColor = Color.Green;
            //labelSeqType.Text = "";
            labelCurrentSeq.Text = SeqList[(int)seq_current_index].Text;
        }

        private void btnProcessInfo_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;
            string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
            GlobalClass.Chamber[index].Box.recipe.Load(rcp_path);
            frmRecipeInfo frc = new frmRecipeInfo(GlobalClass.Chamber[index].Box.recipe);
            frc.StartPosition = FormStartPosition.CenterScreen;
            frc.ShowDialog();
            frc.Dispose();
            frc = null;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //  Force the PackML state to initialize to Idle - from PNE Manual
            // to Stopped
#if false
            GlobalClass.chamber[boxsel].packML_info.Set(GlobalClass.CURRENT_STATE.STOPPED);
            GlobalClass.chamber[boxsel].mes_info.Status = (int)GlobalClass.CURRENT_STATUS_FMS.Stop;
#endif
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

        private void EquipmentOperationControl_Load(object sender, EventArgs e)
        {
            RecipeListUpdate(cbRecipe);
            if (cbRecipe.Items.Count > 0) cbRecipe.SelectedIndex = 0;

            dgvChSelect.Rows.Add(6);
            int row_index = 0;
            foreach (DataGridViewRow row in dgvChSelect.Rows)
            {
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    row.Cells[i].Value = (row_index * dgvChSelect.ColumnCount + i + 1);
                    row.Cells[i].Selected = true; // 23.10.24 Default select full channel
                }
                row_index++;
            }
            dgvChSelect_MouseUp(null, null);
        }

        private void RecipeListUpdate(ComboBox cb)
        {
            if (SettingInfoClass.RecipePath.Length > 0)
            {
                List<string> name = new List<string>();
                DirectoryInfo dir = new DirectoryInfo(SettingInfoClass.RecipePath);
                foreach (FileInfo f in dir.GetFiles("*" + DefineClass.RECIPE_EXTENSION))
                {
                    name.Add(f.Name.Replace(f.Extension, ""));
                }
                string[] ss = name.ToArray();
                cb.Items.Clear();
                cb.Items.AddRange(ss);
                name = null;
            }
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;

            int chamber_index = GlobalClass.GetChamberIndex();
            if (chamber_index >= 0)
            {
                if (GlobalClass.Chamber[chamber_index].enable)
                {
                    SeqIndexSet(GlobalClass.Chamber[chamber_index].ProcessState);
                }
            }
            timerRealData.Enabled = true;
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            bool[] select_channel = new bool[GlobalClass.MAX_CHANNEL];
            if (index < 0) return;

            if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else
            {
                for (int i = 0; i < dgvChSelect.RowCount; i++)
                {
                    for (int j = 0; j < dgvChSelect.ColumnCount; j++)
                    {
                        select_channel[(i * dgvChSelect.ColumnCount) + j] = dgvChSelect.Rows[i].Cells[j].Style.BackColor == Color.Lime ? true : false;
                    }
                }
                
                if (cbRecipe.SelectedIndex >= 0)
                {
                    string rcp_path = SettingInfoClass.RecipePath + cbRecipe.SelectedItem.ToString() + DefineClass.RECIPE_EXTENSION;
                    GlobalClass.Chamber[index].Box.recipe.Load(rcp_path);
                    GlobalClass.Chamber[index].CellSelect(select_channel);
                    GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.START);

                }
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;

            if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.HOLD);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;

            if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.NEXT);
        }

        private void btnUnhold_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;

            if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.UNHOLD);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;

            if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.RESET);
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;

            // 24.09.19 Production mode Stop Sequence 필요에 의한 주석 처리 - yth
            /*if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else */GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.STOP);
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            int index = GlobalClass.GetChamberIndex();
            if (index < 0) return;

            if (GlobalClass.Chamber[index].FA3_Process_Interlock(GlobalClass.Chamber[index].Status, FA3_INTERLOCK_CASE.Product_Equipment_Operation)) return;
            else GlobalClass.Chamber[index].OperCommand(OPERATION_COMMAND.COMPLETE);
        }

        private void cbRecipe_DropDown(object sender, EventArgs e)
        {
            RecipeListUpdate(cbRecipe);
        }
    }
}
