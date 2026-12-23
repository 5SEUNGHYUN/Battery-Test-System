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

namespace Monitor.UserControls.ManageEquipment
{
    public partial class WireCheckControl : UserControl
    {
        private bool _refreshScreen = false;
        public int row = 0;
        public int col = 0;
        public bool boxviewCall = false;
        public bool boxsel_flag = false;
        subcontrol.BoxSelectControl bscWireCheckBoxSet;

        public bool RefreshScreen
        {
            get { return _refreshScreen; }
            set { _refreshScreen = value; }
        }

        public WireCheckControl()
        {
            InitializeComponent();

            GlobalFunctionClass.DoubleBuffered(dgvWireData, true);

            bscWireCheckBoxSet = new subcontrol.BoxSelectControl();
            bscWireCheckBoxSet.SuspendLayout();
            bscWireCheckBoxSet.Dock = DockStyle.Fill;
            bscWireCheckBoxSet.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            bscWireCheckBoxSet.Location = new Point(5, 2);
            bscWireCheckBoxSet.Margin = new Padding(5, 2, 5, 5);
            bscWireCheckBoxSet.Size = new Size(309, 123);
            bscWireCheckBoxSet.TabIndex = 0;
            tableLayoutPanel2.Controls.Add(bscWireCheckBoxSet, 0, 0);
            bscWireCheckBoxSet.ResumeLayout();
        }

        private void WireCheckControl_Load(object sender, EventArgs e)
        {
            dgvWireData.Rows.Add(GlobalClass.MAX_CHANNEL * 2);

            for (int i = 0; i < GlobalClass.MAX_CHANNEL * 2; i++)
            {
                // bd
                if (i % 16 == 0) dgvWireData.Rows[i].Cells[0].Value = ((i / 16) + 1).ToString("D2");
                // ch b,t - devision
                if (i % 2 == 0)
                {
                    dgvWireData.Rows[i].Cells[1].Value = ((i / 2) + 1).ToString("D2");
                    dgvWireData.Rows[i].Cells[2].Value = ((i / 2) + 1).ToString("D2");
                    dgvWireData.Rows[i].Cells[3].Value = "+";

                    dgvWireData.Rows[i].Cells[4].Value = GlobalClass.WirePlusRange[(i / 2) % 8] - GlobalClass.WireErrorValue; // miss lower - plus
                    dgvWireData.Rows[i].Cells[6].Value = GlobalClass.WirePlusRange[(i / 2) % 8] + GlobalClass.WireErrorValue; // miss upper - plus
                }
                else
                {
                    dgvWireData.Rows[i].Cells[3].Value = "-";

                    dgvWireData.Rows[i].Cells[4].Value = GlobalClass.WireMinusRange[(i / 2) % 8] - GlobalClass.WireErrorValue; // miss lower - minus
                    dgvWireData.Rows[i].Cells[6].Value = GlobalClass.WireMinusRange[(i / 2) % 8] + GlobalClass.WireErrorValue; // miss upper - minus
                }
                // data

                dgvWireData.Rows[i].Cells[5].Value = "0";
                dgvWireData.Rows[i].Cells[7].Value = GlobalClass.WireOpenValue;
            }
            timerRealData.Enabled = true;
        }

        private void dgvWireData_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            dgvWireData.SuspendLayout();

            e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            if (e.RowIndex % 16 == 0)
                e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.OutsetDouble;
            else e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;

            dgvWireData.ResumeLayout();
        }

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            dgvWireData.SuspendLayout();
            int sel = GlobalClass.GetChamberIndex();
            if(sel>=0)
            {
                var wireData = GlobalClass.Chamber[sel].Box.wire;
                if (wireData.ch != null)
                {
                    for (int i = 0; i < GlobalClass.MAX_CHANNEL * 2; i++)
                    {
                        dgvWireData.Rows[i].Cells[4].Style.BackColor = Color.White;
                        dgvWireData.Rows[i].Cells[5].Style.BackColor = Color.White;
                        dgvWireData.Rows[i].Cells[6].Style.BackColor = Color.White;
                        dgvWireData.Rows[i].Cells[7].Style.BackColor = Color.White;
                        if (i % 2 == 0)
                        {
                            double plusValue = wireData.ch[i / 2].plus / 10.0;
                            dgvWireData.Rows[i].Cells[5].Value = plusValue;
                            // miss, open 판단
                            if (plusValue > GlobalClass.WireOpenValue)
                            {
                                dgvWireData.Rows[i].Cells[5].Style.BackColor = Color.Red;
                                dgvWireData.Rows[i].Cells[7].Style.BackColor = Color.Red;
                            }
                            else if (plusValue < (GlobalClass.WirePlusRange[(i / 2) % 8] - GlobalClass.WireErrorValue))
                            {
                                dgvWireData.Rows[i].Cells[5].Style.BackColor = Color.Red;
                                dgvWireData.Rows[i].Cells[4].Style.BackColor = Color.Red;
                            }
                            else if (plusValue > (GlobalClass.WirePlusRange[(i / 2) % 8] + GlobalClass.WireErrorValue))
                            {
                                dgvWireData.Rows[i].Cells[5].Style.BackColor = Color.Red;
                                dgvWireData.Rows[i].Cells[6].Style.BackColor = Color.Red;
                            }
                        }
                        else
                        {
                            double minusValue = wireData.ch[i / 2].minus / 10.0;
                            dgvWireData.Rows[i].Cells[5].Value = minusValue;
                            // miss, open 판단
                            if (minusValue > GlobalClass.WireOpenValue)
                            {
                                dgvWireData.Rows[i].Cells[5].Style.BackColor = Color.Red;
                                dgvWireData.Rows[i].Cells[7].Style.BackColor = Color.Red;
                            }
                            else if (minusValue < (GlobalClass.WireMinusRange[(i / 2) % 8] - GlobalClass.WireErrorValue))
                            {
                                dgvWireData.Rows[i].Cells[5].Style.BackColor = Color.Red;
                                dgvWireData.Rows[i].Cells[4].Style.BackColor = Color.Red;
                            }
                            else if (minusValue > (GlobalClass.WireMinusRange[(i / 2) % 8] + GlobalClass.WireErrorValue))
                            {
                                dgvWireData.Rows[i].Cells[5].Style.BackColor = Color.Red;
                                dgvWireData.Rows[i].Cells[6].Style.BackColor = Color.Red;
                            }
                        }
                    }
                }
            }
            dgvWireData.ResumeLayout();
            timerRealData.Enabled = true;
        }
    }
}
