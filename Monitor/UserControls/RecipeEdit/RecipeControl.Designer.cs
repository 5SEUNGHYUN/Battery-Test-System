
using System;
using System.Windows.Forms;

namespace Monitor.UserControls
{
    partial class RecipeControl
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvRecipeSetting = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new JThomas.Controls.DataGridViewMaskedTextColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.tbGSP1 = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.tbGSP2 = new System.Windows.Forms.TextBox();
            this.tbGSP3 = new System.Windows.Forms.TextBox();
            this.tbGSP4 = new System.Windows.Forms.TextBox();
            this.tbGSP5 = new System.Windows.Forms.TextBox();
            this.tbGSP6 = new System.Windows.Forms.TextBox();
            this.tbGSP7 = new System.Windows.Forms.TextBox();
            this.tbGSP8 = new System.Windows.Forms.TextBox();
            this.tbGSP9 = new System.Windows.Forms.TextBox();
            this.tbGSP10 = new System.Windows.Forms.TextBox();
            this.tbGSP11 = new System.Windows.Forms.TextBox();
            this.tbGSP12 = new System.Windows.Forms.TextBox();
            this.tbGSP13 = new System.Windows.Forms.TextBox();
            this.tbGSP14 = new System.Windows.Forms.TextBox();
            this.tbGSP15 = new System.Windows.Forms.TextBox();
            this.btnRcpWrite = new BCCustomControls.BCControls.BCButton();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbModified = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbRecipe = new System.Windows.Forms.ComboBox();
            this.label86 = new System.Windows.Forms.Label();
            this.tbNote = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tbSearchNote = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.btnOSPbatchAll = new System.Windows.Forms.Button();
            this.btnOSPbatchSame = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.btnPaste = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnRecipeDelete = new System.Windows.Forms.Button();
            this.btnRecipeClear = new System.Windows.Forms.Button();
            this.btnRecipeSave = new System.Windows.Forms.Button();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.tbContactVoltLowLimit = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.tbContactSetPoint = new System.Windows.Forms.TextBox();
            this.tbContactCurrUpLimit = new System.Windows.Forms.TextBox();
            this.tbContactCurrLowLimit = new System.Windows.Forms.TextBox();
            this.tbContactVoltUpLimit = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.tbContactDeltaVolt = new System.Windows.Forms.TextBox();
            this.tbContactStartVolt = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.mtbContactTime = new System.Windows.Forms.MaskedTextBox();
            this.btbContactCheck = new BCCustomControls.BCControls.BCToggleButton();
            this.timerSS_State = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipeSetting)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 371F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 259F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel7, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 278F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1505, 493);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.groupBox2, 2);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.dgvRecipeSetting);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 281);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1240, 209);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Operation Setpoints Settings(Input:click, Apply:Enter, Ctrl+X:RowCut ,Ctrl+C:RowC" +
    "opy, Ctrl+V:RowPaste, Ctrl+B:CellSelectChange)";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1042, -1);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 17);
            this.label6.TabIndex = 3;
            this.label6.Text = "Step Safety  :";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Lime;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Location = new System.Drawing.Point(1133, -1);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 19);
            this.label5.TabIndex = 2;
            this.label5.Text = "Set Ok";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(1187, -1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 19);
            this.label4.TabIndex = 1;
            this.label4.Text = "None";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvRecipeSetting
            // 
            this.dgvRecipeSetting.AllowUserToAddRows = false;
            this.dgvRecipeSetting.AllowUserToDeleteRows = false;
            this.dgvRecipeSetting.AllowUserToResizeColumns = false;
            this.dgvRecipeSetting.AllowUserToResizeRows = false;
            this.dgvRecipeSetting.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecipeSetting.ColumnHeadersHeight = 60;
            this.dgvRecipeSetting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecipeSetting.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn11,
            this.Column2,
            this.Column1});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecipeSetting.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecipeSetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecipeSetting.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvRecipeSetting.Location = new System.Drawing.Point(3, 21);
            this.dgvRecipeSetting.Name = "dgvRecipeSetting";
            this.dgvRecipeSetting.RowHeadersVisible = false;
            this.dgvRecipeSetting.RowHeadersWidth = 51;
            this.dgvRecipeSetting.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvRecipeSetting.RowTemplate.Height = 27;
            this.dgvRecipeSetting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecipeSetting.Size = new System.Drawing.Size(1234, 185);
            this.dgvRecipeSetting.TabIndex = 0;
            this.dgvRecipeSetting.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecipeSetting_CellContentClick);
            this.dgvRecipeSetting.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecipeSetting_CellEndEdit);
            this.dgvRecipeSetting.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvRecipeSetting_EditingControlShowing);
            this.dgvRecipeSetting.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvRecipeSetting_KeyDown);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn1.HeaderText = "NO";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 34;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dataGridViewTextBoxColumn2.FillWeight = 91.15646F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Mode Command";
            this.dataGridViewTextBoxColumn2.Items.AddRange(new object[] {
            "NONE",
            "CCCV Charge",
            "CC Charge",
            "CC Discharge",
            "CCCV Discharge",
            "OCV",
            "Rest"});
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.FillWeight = 91.15646F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Set Current (mA)";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.FillWeight = 91.15646F;
            this.dataGridViewTextBoxColumn4.HeaderText = "Set Voltage (mV)";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn6.FillWeight = 91.15646F;
            this.dataGridViewTextBoxColumn6.HeaderText = "Stop Current (mA)";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn7.FillWeight = 91.15646F;
            this.dataGridViewTextBoxColumn7.HeaderText = "Stop Voltage (mV)";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn8.FillWeight = 91.15646F;
            this.dataGridViewTextBoxColumn8.HeaderText = "Stop Time (HH:mm:ss)";
            this.dataGridViewTextBoxColumn8.Mask = "00:00:00";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn11.HeaderText = "Set Servo Valve (kPa)";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn11.Visible = false;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.FillWeight = 91.15646F;
            this.Column2.HeaderText = "Stop Capacity (mAh)";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.FillWeight = 91.15646F;
            this.Column1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Column1.HeaderText = "Step Safety";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.Text = "Set";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.panel1);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(374, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(869, 272);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Recipe Safety";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.tableLayoutPanel6);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 21);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(863, 248);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.AutoScroll = true;
            this.tableLayoutPanel6.AutoSize = true;
            this.tableLayoutPanel6.ColumnCount = 4;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 400F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Controls.Add(this.label12, 0, 1);
            this.tableLayoutPanel6.Controls.Add(this.label11, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.label16, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.label14, 0, 3);
            this.tableLayoutPanel6.Controls.Add(this.label15, 0, 5);
            this.tableLayoutPanel6.Controls.Add(this.label13, 2, 0);
            this.tableLayoutPanel6.Controls.Add(this.label17, 2, 1);
            this.tableLayoutPanel6.Controls.Add(this.label18, 2, 2);
            this.tableLayoutPanel6.Controls.Add(this.label19, 2, 3);
            this.tableLayoutPanel6.Controls.Add(this.label20, 0, 6);
            this.tableLayoutPanel6.Controls.Add(this.label21, 0, 7);
            this.tableLayoutPanel6.Controls.Add(this.label22, 2, 4);
            this.tableLayoutPanel6.Controls.Add(this.label23, 2, 5);
            this.tableLayoutPanel6.Controls.Add(this.label24, 2, 6);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP1, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.label25, 0, 4);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP2, 1, 1);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP3, 1, 2);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP4, 1, 3);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP5, 1, 4);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP6, 1, 5);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP7, 3, 0);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP8, 3, 1);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP9, 3, 2);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP10, 3, 3);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP11, 1, 6);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP12, 1, 7);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP13, 3, 4);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP14, 3, 5);
            this.tableLayoutPanel6.Controls.Add(this.tbGSP15, 3, 6);
            this.tableLayoutPanel6.Controls.Add(this.btnRcpWrite, 2, 7);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 9;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(863, 248);
            this.tableLayoutPanel6.TabIndex = 0;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(4, 34);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(292, 26);
            this.label12.TabIndex = 2;
            this.label12.Text = "RS2 : Over Discharge Voltage (mV)";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(4, 4);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(292, 26);
            this.label11.TabIndex = 1;
            this.label11.Text = "RS1 : Over Charge Voltage (mV)";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Location = new System.Drawing.Point(4, 64);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(292, 26);
            this.label16.TabIndex = 6;
            this.label16.Text = "RS3 : Over Charge Current (mA)";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(4, 94);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(292, 26);
            this.label14.TabIndex = 4;
            this.label14.Text = "RS4 : Over Discharge Current (mA)";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(4, 154);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(292, 26);
            this.label15.TabIndex = 5;
            this.label15.Text = "RS6 : Over Discharge Capacity (mAh)";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(385, 4);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(392, 26);
            this.label13.TabIndex = 3;
            this.label13.Text = "RS7 : Upper Battery Temperature (℃)";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Location = new System.Drawing.Point(385, 34);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(392, 26);
            this.label17.TabIndex = 7;
            this.label17.Text = "RS8 : Lower Battery Temperature (℃)";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Location = new System.Drawing.Point(385, 64);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(392, 26);
            this.label18.TabIndex = 8;
            this.label18.Text = "RS9 : Contact Resistance (mΩ)";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label19.Location = new System.Drawing.Point(385, 94);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(392, 26);
            this.label19.TabIndex = 9;
            this.label19.Text = "RS10 : Poor Contact Voltage (mV)";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label20.Location = new System.Drawing.Point(4, 184);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(292, 26);
            this.label20.TabIndex = 10;
            this.label20.Text = "(Not Use)RS11 : Emergency Stop Lower Limit Voltage (mV)";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label20.Visible = false;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label21.Location = new System.Drawing.Point(4, 214);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(292, 26);
            this.label21.TabIndex = 11;
            this.label21.Text = "(Not Use)RS12 : Emergency Stop Upper Limit Voltage (mV)";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label21.Visible = false;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label22.Location = new System.Drawing.Point(385, 124);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(392, 26);
            this.label22.TabIndex = 12;
            this.label22.Text = "RS11 : Total Charge and Discharge Capacity Upper Limit (mAh)";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label23.Location = new System.Drawing.Point(385, 154);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(392, 26);
            this.label23.TabIndex = 13;
            this.label23.Text = "RS12 : Temperature Deviation Between Batteries (℃)";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label24.Location = new System.Drawing.Point(385, 184);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(392, 26);
            this.label24.TabIndex = 14;
            this.label24.Text = "(Not Use)RS15 : Ambient Temperature Deviation (℃)";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label24.Visible = false;
            // 
            // tbGSP1
            // 
            this.tbGSP1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP1.Location = new System.Drawing.Point(304, 4);
            this.tbGSP1.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP1.Name = "tbGSP1";
            this.tbGSP1.Size = new System.Drawing.Size(73, 25);
            this.tbGSP1.TabIndex = 16;
            this.tbGSP1.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label25.Location = new System.Drawing.Point(4, 124);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(292, 26);
            this.label25.TabIndex = 15;
            this.label25.Text = "RS5 : Over Charge Capacity (mAh)";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbGSP2
            // 
            this.tbGSP2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP2.Location = new System.Drawing.Point(304, 34);
            this.tbGSP2.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP2.Name = "tbGSP2";
            this.tbGSP2.Size = new System.Drawing.Size(73, 25);
            this.tbGSP2.TabIndex = 17;
            this.tbGSP2.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP3
            // 
            this.tbGSP3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP3.Location = new System.Drawing.Point(304, 64);
            this.tbGSP3.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP3.Name = "tbGSP3";
            this.tbGSP3.Size = new System.Drawing.Size(73, 25);
            this.tbGSP3.TabIndex = 18;
            this.tbGSP3.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP4
            // 
            this.tbGSP4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP4.Location = new System.Drawing.Point(304, 94);
            this.tbGSP4.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP4.Name = "tbGSP4";
            this.tbGSP4.Size = new System.Drawing.Size(73, 25);
            this.tbGSP4.TabIndex = 19;
            this.tbGSP4.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP5
            // 
            this.tbGSP5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP5.Location = new System.Drawing.Point(304, 124);
            this.tbGSP5.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP5.Name = "tbGSP5";
            this.tbGSP5.Size = new System.Drawing.Size(73, 25);
            this.tbGSP5.TabIndex = 20;
            this.tbGSP5.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP6
            // 
            this.tbGSP6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP6.Location = new System.Drawing.Point(304, 154);
            this.tbGSP6.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP6.Name = "tbGSP6";
            this.tbGSP6.Size = new System.Drawing.Size(73, 25);
            this.tbGSP6.TabIndex = 21;
            this.tbGSP6.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP7
            // 
            this.tbGSP7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP7.Location = new System.Drawing.Point(785, 4);
            this.tbGSP7.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP7.Name = "tbGSP7";
            this.tbGSP7.Size = new System.Drawing.Size(74, 25);
            this.tbGSP7.TabIndex = 22;
            this.tbGSP7.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP8
            // 
            this.tbGSP8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP8.Location = new System.Drawing.Point(785, 34);
            this.tbGSP8.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP8.Name = "tbGSP8";
            this.tbGSP8.Size = new System.Drawing.Size(74, 25);
            this.tbGSP8.TabIndex = 23;
            this.tbGSP8.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP9
            // 
            this.tbGSP9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP9.Location = new System.Drawing.Point(785, 64);
            this.tbGSP9.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP9.Name = "tbGSP9";
            this.tbGSP9.Size = new System.Drawing.Size(74, 25);
            this.tbGSP9.TabIndex = 24;
            // 
            // tbGSP10
            // 
            this.tbGSP10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP10.Location = new System.Drawing.Point(785, 94);
            this.tbGSP10.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP10.Name = "tbGSP10";
            this.tbGSP10.Size = new System.Drawing.Size(74, 25);
            this.tbGSP10.TabIndex = 25;
            this.tbGSP10.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP11
            // 
            this.tbGSP11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP11.Location = new System.Drawing.Point(304, 184);
            this.tbGSP11.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP11.Name = "tbGSP11";
            this.tbGSP11.Size = new System.Drawing.Size(73, 25);
            this.tbGSP11.TabIndex = 26;
            this.tbGSP11.Visible = false;
            this.tbGSP11.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP12
            // 
            this.tbGSP12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP12.Location = new System.Drawing.Point(304, 214);
            this.tbGSP12.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP12.Name = "tbGSP12";
            this.tbGSP12.Size = new System.Drawing.Size(73, 25);
            this.tbGSP12.TabIndex = 27;
            this.tbGSP12.Visible = false;
            this.tbGSP12.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP13
            // 
            this.tbGSP13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP13.Location = new System.Drawing.Point(785, 124);
            this.tbGSP13.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP13.Name = "tbGSP13";
            this.tbGSP13.Size = new System.Drawing.Size(74, 25);
            this.tbGSP13.TabIndex = 28;
            this.tbGSP13.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP14
            // 
            this.tbGSP14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP14.Location = new System.Drawing.Point(785, 154);
            this.tbGSP14.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP14.Name = "tbGSP14";
            this.tbGSP14.Size = new System.Drawing.Size(74, 25);
            this.tbGSP14.TabIndex = 29;
            this.tbGSP14.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // tbGSP15
            // 
            this.tbGSP15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGSP15.Location = new System.Drawing.Point(785, 184);
            this.tbGSP15.Margin = new System.Windows.Forms.Padding(4);
            this.tbGSP15.Name = "tbGSP15";
            this.tbGSP15.Size = new System.Drawing.Size(74, 25);
            this.tbGSP15.TabIndex = 30;
            this.tbGSP15.Visible = false;
            this.tbGSP15.Validating += new System.ComponentModel.CancelEventHandler(this.tbGSP_Validating);
            // 
            // btnRcpWrite
            // 
            this.btnRcpWrite.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnRcpWrite.BackgroundColor = System.Drawing.Color.MediumTurquoise;
            this.btnRcpWrite.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnRcpWrite.BorderRadius = 25;
            this.btnRcpWrite.BorderSize = 0;
            this.btnRcpWrite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRcpWrite.FbOffColor = System.Drawing.Color.Silver;
            this.btnRcpWrite.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnRcpWrite.FlatAppearance.BorderSize = 0;
            this.btnRcpWrite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRcpWrite.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnRcpWrite.ForeColor = System.Drawing.Color.White;
            this.btnRcpWrite.Location = new System.Drawing.Point(385, 214);
            this.btnRcpWrite.Margin = new System.Windows.Forms.Padding(4);
            this.btnRcpWrite.Name = "btnRcpWrite";
            this.btnRcpWrite.Size = new System.Drawing.Size(193, 22);
            this.btnRcpWrite.TabIndex = 31;
            this.btnRcpWrite.Text = "Write(Test)";
            this.btnRcpWrite.TextColor = System.Drawing.Color.White;
            this.btnRcpWrite.UseVisualStyleBackColor = false;
            this.btnRcpWrite.Visible = false;
            this.btnRcpWrite.Click += new System.EventHandler(this.btnRcpWrite_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lbModified, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.cbRecipe, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label86, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tbNote, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 5);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(4, 4);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 7;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(363, 270);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(4, 174);
            this.label3.Margin = new System.Windows.Forms.Padding(4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 22);
            this.label3.TabIndex = 29;
            this.label3.Text = "Search Note";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(4, 64);
            this.label2.Margin = new System.Windows.Forms.Padding(4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 22);
            this.label2.TabIndex = 27;
            this.label2.Text = "Note";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbModified
            // 
            this.lbModified.AutoSize = true;
            this.lbModified.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbModified.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbModified.Location = new System.Drawing.Point(185, 34);
            this.lbModified.Margin = new System.Windows.Forms.Padding(4);
            this.lbModified.Name = "lbModified";
            this.lbModified.Size = new System.Drawing.Size(174, 22);
            this.lbModified.TabIndex = 26;
            this.lbModified.Text = "-";
            this.lbModified.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(4, 34);
            this.label1.Margin = new System.Windows.Forms.Padding(4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 22);
            this.label1.TabIndex = 25;
            this.label1.Text = "Last modified : ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbRecipe
            // 
            this.cbRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbRecipe.FormattingEnabled = true;
            this.cbRecipe.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.cbRecipe.Location = new System.Drawing.Point(185, 4);
            this.cbRecipe.Margin = new System.Windows.Forms.Padding(4);
            this.cbRecipe.Name = "cbRecipe";
            this.cbRecipe.Size = new System.Drawing.Size(174, 25);
            this.cbRecipe.TabIndex = 23;
            this.cbRecipe.SelectedIndexChanged += new System.EventHandler(this.cbProcessType_SelectedIndexChanged);
            this.cbRecipe.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbRecipe_KeyDown);
            this.cbRecipe.KeyUp += new System.Windows.Forms.KeyEventHandler(this.cbRecipe_KeyUp);
            // 
            // label86
            // 
            this.label86.AutoSize = true;
            this.label86.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label86.Location = new System.Drawing.Point(4, 4);
            this.label86.Margin = new System.Windows.Forms.Padding(4);
            this.label86.Name = "label86";
            this.label86.Size = new System.Drawing.Size(173, 22);
            this.label86.TabIndex = 7;
            this.label86.Text = "Recipe Name : ";
            this.label86.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbNote
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.tbNote, 2);
            this.tbNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbNote.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.tbNote.Location = new System.Drawing.Point(4, 94);
            this.tbNote.Margin = new System.Windows.Forms.Padding(4);
            this.tbNote.Multiline = true;
            this.tbNote.Name = "tbNote";
            this.tbNote.Size = new System.Drawing.Size(355, 72);
            this.tbNote.TabIndex = 28;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel3, 2);
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.Controls.Add(this.tbSearchNote, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnSearch, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 200);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(363, 30);
            this.tableLayoutPanel3.TabIndex = 30;
            // 
            // tbSearchNote
            // 
            this.tbSearchNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbSearchNote.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.tbSearchNote.Location = new System.Drawing.Point(4, 4);
            this.tbSearchNote.Margin = new System.Windows.Forms.Padding(4);
            this.tbSearchNote.Name = "tbSearchNote";
            this.tbSearchNote.Size = new System.Drawing.Size(264, 25);
            this.tbSearchNote.TabIndex = 29;
            this.tbSearchNote.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbSearchNote_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(276, 4);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(83, 22);
            this.btnSearch.TabIndex = 30;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 1;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.Controls.Add(this.groupBox5, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.groupBox6, 0, 1);
            this.tableLayoutPanel7.Controls.Add(this.groupBox7, 0, 2);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(1246, 0);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 3;
            this.tableLayoutPanel1.SetRowSpan(this.tableLayoutPanel7, 2);
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 98F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(259, 493);
            this.tableLayoutPanel7.TabIndex = 6;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.tableLayoutPanel9);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox5.Location = new System.Drawing.Point(3, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(253, 92);
            this.groupBox5.TabIndex = 5;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Safety Set";
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.ColumnCount = 1;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel9.Controls.Add(this.btnOSPbatchAll, 0, 1);
            this.tableLayoutPanel9.Controls.Add(this.btnOSPbatchSame, 0, 0);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 2;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(247, 68);
            this.tableLayoutPanel9.TabIndex = 0;
            // 
            // btnOSPbatchAll
            // 
            this.btnOSPbatchAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnOSPbatchAll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOSPbatchAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOSPbatchAll.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOSPbatchAll.ForeColor = System.Drawing.Color.White;
            this.btnOSPbatchAll.Location = new System.Drawing.Point(3, 37);
            this.btnOSPbatchAll.Name = "btnOSPbatchAll";
            this.btnOSPbatchAll.Size = new System.Drawing.Size(241, 28);
            this.btnOSPbatchAll.TabIndex = 3;
            this.btnOSPbatchAll.Text = "Applies to all steps";
            this.btnOSPbatchAll.UseVisualStyleBackColor = false;
            this.btnOSPbatchAll.Click += new System.EventHandler(this.btnBatchApply_Click);
            // 
            // btnOSPbatchSame
            // 
            this.btnOSPbatchSame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnOSPbatchSame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOSPbatchSame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOSPbatchSame.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOSPbatchSame.ForeColor = System.Drawing.Color.White;
            this.btnOSPbatchSame.Location = new System.Drawing.Point(3, 3);
            this.btnOSPbatchSame.Name = "btnOSPbatchSame";
            this.btnOSPbatchSame.Size = new System.Drawing.Size(241, 28);
            this.btnOSPbatchSame.TabIndex = 2;
            this.btnOSPbatchSame.Text = "Applies to the same mode";
            this.btnOSPbatchSame.UseVisualStyleBackColor = false;
            this.btnOSPbatchSame.Click += new System.EventHandler(this.btnBatchApply_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.tableLayoutPanel5);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox6.Location = new System.Drawing.Point(3, 101);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(253, 174);
            this.groupBox6.TabIndex = 4;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Recipe Set";
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.btnPaste, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.btnCopy, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.btnRecipeDelete, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnRecipeClear, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnRecipeSave, 0, 2);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 3;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(247, 150);
            this.tableLayoutPanel5.TabIndex = 0;
            // 
            // btnPaste
            // 
            this.btnPaste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnPaste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPaste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaste.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaste.ForeColor = System.Drawing.Color.White;
            this.btnPaste.Location = new System.Drawing.Point(126, 3);
            this.btnPaste.Name = "btnPaste";
            this.btnPaste.Size = new System.Drawing.Size(118, 44);
            this.btnPaste.TabIndex = 5;
            this.btnPaste.Text = "Paste";
            this.btnPaste.UseVisualStyleBackColor = false;
            this.btnPaste.Click += new System.EventHandler(this.btnRecipeSet_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnCopy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopy.ForeColor = System.Drawing.Color.White;
            this.btnCopy.Location = new System.Drawing.Point(3, 3);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(117, 44);
            this.btnCopy.TabIndex = 4;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnRecipeSet_Click);
            // 
            // btnRecipeDelete
            // 
            this.btnRecipeDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnRecipeDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRecipeDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecipeDelete.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecipeDelete.ForeColor = System.Drawing.Color.White;
            this.btnRecipeDelete.Location = new System.Drawing.Point(126, 53);
            this.btnRecipeDelete.Name = "btnRecipeDelete";
            this.btnRecipeDelete.Size = new System.Drawing.Size(118, 44);
            this.btnRecipeDelete.TabIndex = 3;
            this.btnRecipeDelete.Text = "Delete";
            this.btnRecipeDelete.UseVisualStyleBackColor = false;
            this.btnRecipeDelete.Click += new System.EventHandler(this.btnRecipeDelete_Click);
            // 
            // btnRecipeClear
            // 
            this.btnRecipeClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnRecipeClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRecipeClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecipeClear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecipeClear.ForeColor = System.Drawing.Color.White;
            this.btnRecipeClear.Location = new System.Drawing.Point(3, 53);
            this.btnRecipeClear.Name = "btnRecipeClear";
            this.btnRecipeClear.Size = new System.Drawing.Size(117, 44);
            this.btnRecipeClear.TabIndex = 1;
            this.btnRecipeClear.Text = "Reset";
            this.btnRecipeClear.UseVisualStyleBackColor = false;
            this.btnRecipeClear.Click += new System.EventHandler(this.btnRecipeClear_Click);
            // 
            // btnRecipeSave
            // 
            this.btnRecipeSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.tableLayoutPanel5.SetColumnSpan(this.btnRecipeSave, 2);
            this.btnRecipeSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRecipeSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecipeSave.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecipeSave.ForeColor = System.Drawing.Color.White;
            this.btnRecipeSave.Location = new System.Drawing.Point(3, 103);
            this.btnRecipeSave.Name = "btnRecipeSave";
            this.btnRecipeSave.Size = new System.Drawing.Size(241, 44);
            this.btnRecipeSave.TabIndex = 2;
            this.btnRecipeSave.Text = "Save";
            this.btnRecipeSave.UseVisualStyleBackColor = false;
            this.btnRecipeSave.Click += new System.EventHandler(this.btnRecipeSave_Click);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.panel2);
            this.groupBox7.Controls.Add(this.btbContactCheck);
            this.groupBox7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox7.Location = new System.Drawing.Point(3, 281);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(253, 209);
            this.groupBox7.TabIndex = 6;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Contact Check";
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel2.Controls.Add(this.tableLayoutPanel10);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 21);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(247, 185);
            this.panel2.TabIndex = 19;
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.ColumnCount = 1;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Controls.Add(this.tbContactVoltLowLimit, 0, 13);
            this.tableLayoutPanel10.Controls.Add(this.label27, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.tbContactSetPoint, 0, 3);
            this.tableLayoutPanel10.Controls.Add(this.tbContactCurrUpLimit, 0, 5);
            this.tableLayoutPanel10.Controls.Add(this.tbContactCurrLowLimit, 0, 7);
            this.tableLayoutPanel10.Controls.Add(this.tbContactVoltUpLimit, 0, 11);
            this.tableLayoutPanel10.Controls.Add(this.label37, 0, 2);
            this.tableLayoutPanel10.Controls.Add(this.tbContactDeltaVolt, 0, 9);
            this.tableLayoutPanel10.Controls.Add(this.tbContactStartVolt, 0, 15);
            this.tableLayoutPanel10.Controls.Add(this.label32, 0, 4);
            this.tableLayoutPanel10.Controls.Add(this.label33, 0, 6);
            this.tableLayoutPanel10.Controls.Add(this.label38, 0, 14);
            this.tableLayoutPanel10.Controls.Add(this.label35, 0, 12);
            this.tableLayoutPanel10.Controls.Add(this.label36, 0, 8);
            this.tableLayoutPanel10.Controls.Add(this.label34, 0, 10);
            this.tableLayoutPanel10.Controls.Add(this.mtbContactTime, 0, 1);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel10.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel10.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 17;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(230, 447);
            this.tableLayoutPanel10.TabIndex = 0;
            // 
            // tbContactVoltLowLimit
            // 
            this.tbContactVoltLowLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbContactVoltLowLimit.Location = new System.Drawing.Point(4, 359);
            this.tbContactVoltLowLimit.Margin = new System.Windows.Forms.Padding(4);
            this.tbContactVoltLowLimit.Name = "tbContactVoltLowLimit";
            this.tbContactVoltLowLimit.Size = new System.Drawing.Size(222, 25);
            this.tbContactVoltLowLimit.TabIndex = 16;
            this.tbContactVoltLowLimit.Text = "0";
            this.tbContactVoltLowLimit.Validating += new System.ComponentModel.CancelEventHandler(this.tbContact_Validating);
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label27.Location = new System.Drawing.Point(4, 4);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(222, 21);
            this.label27.TabIndex = 0;
            this.label27.Text = "Time(sec)";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbContactSetPoint
            // 
            this.tbContactSetPoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbContactSetPoint.Location = new System.Drawing.Point(4, 84);
            this.tbContactSetPoint.Margin = new System.Windows.Forms.Padding(4);
            this.tbContactSetPoint.Name = "tbContactSetPoint";
            this.tbContactSetPoint.Size = new System.Drawing.Size(222, 25);
            this.tbContactSetPoint.TabIndex = 8;
            this.tbContactSetPoint.Text = "0";
            this.tbContactSetPoint.Validating += new System.ComponentModel.CancelEventHandler(this.tbContact_Validating);
            // 
            // tbContactCurrUpLimit
            // 
            this.tbContactCurrUpLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbContactCurrUpLimit.Location = new System.Drawing.Point(4, 139);
            this.tbContactCurrUpLimit.Margin = new System.Windows.Forms.Padding(4);
            this.tbContactCurrUpLimit.Name = "tbContactCurrUpLimit";
            this.tbContactCurrUpLimit.Size = new System.Drawing.Size(222, 25);
            this.tbContactCurrUpLimit.TabIndex = 9;
            this.tbContactCurrUpLimit.Text = "0";
            this.tbContactCurrUpLimit.Validating += new System.ComponentModel.CancelEventHandler(this.tbContact_Validating);
            // 
            // tbContactCurrLowLimit
            // 
            this.tbContactCurrLowLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbContactCurrLowLimit.Location = new System.Drawing.Point(4, 194);
            this.tbContactCurrLowLimit.Margin = new System.Windows.Forms.Padding(4);
            this.tbContactCurrLowLimit.Name = "tbContactCurrLowLimit";
            this.tbContactCurrLowLimit.Size = new System.Drawing.Size(222, 25);
            this.tbContactCurrLowLimit.TabIndex = 10;
            this.tbContactCurrLowLimit.Text = "0";
            this.tbContactCurrLowLimit.Validating += new System.ComponentModel.CancelEventHandler(this.tbContact_Validating);
            // 
            // tbContactVoltUpLimit
            // 
            this.tbContactVoltUpLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbContactVoltUpLimit.Location = new System.Drawing.Point(4, 304);
            this.tbContactVoltUpLimit.Margin = new System.Windows.Forms.Padding(4);
            this.tbContactVoltUpLimit.Name = "tbContactVoltUpLimit";
            this.tbContactVoltUpLimit.Size = new System.Drawing.Size(222, 25);
            this.tbContactVoltUpLimit.TabIndex = 13;
            this.tbContactVoltUpLimit.Text = "0";
            this.tbContactVoltUpLimit.Validating += new System.ComponentModel.CancelEventHandler(this.tbContact_Validating);
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label37.Location = new System.Drawing.Point(4, 59);
            this.label37.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(222, 21);
            this.label37.TabIndex = 6;
            this.label37.Text = "Current Set Point(mA)";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbContactDeltaVolt
            // 
            this.tbContactDeltaVolt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbContactDeltaVolt.Location = new System.Drawing.Point(4, 249);
            this.tbContactDeltaVolt.Margin = new System.Windows.Forms.Padding(4);
            this.tbContactDeltaVolt.Name = "tbContactDeltaVolt";
            this.tbContactDeltaVolt.Size = new System.Drawing.Size(222, 25);
            this.tbContactDeltaVolt.TabIndex = 12;
            this.tbContactDeltaVolt.Text = "0";
            this.tbContactDeltaVolt.Validating += new System.ComponentModel.CancelEventHandler(this.tbContact_Validating);
            // 
            // tbContactStartVolt
            // 
            this.tbContactStartVolt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbContactStartVolt.Location = new System.Drawing.Point(4, 414);
            this.tbContactStartVolt.Margin = new System.Windows.Forms.Padding(4);
            this.tbContactStartVolt.Name = "tbContactStartVolt";
            this.tbContactStartVolt.Size = new System.Drawing.Size(222, 25);
            this.tbContactStartVolt.TabIndex = 11;
            this.tbContactStartVolt.Text = "0";
            this.tbContactStartVolt.Visible = false;
            this.tbContactStartVolt.Validating += new System.ComponentModel.CancelEventHandler(this.tbContact_Validating);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label32.Location = new System.Drawing.Point(4, 114);
            this.label32.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(222, 21);
            this.label32.TabIndex = 1;
            this.label32.Text = "Current Upper Limit(mA)";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label33.Location = new System.Drawing.Point(4, 169);
            this.label33.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(222, 21);
            this.label33.TabIndex = 2;
            this.label33.Text = "Current Lower Limit(mA)";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label38.Location = new System.Drawing.Point(4, 389);
            this.label38.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(222, 21);
            this.label38.TabIndex = 14;
            this.label38.Text = "Start Voltage(mV)";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label38.Visible = false;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label35.Location = new System.Drawing.Point(4, 334);
            this.label35.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(222, 21);
            this.label35.TabIndex = 4;
            this.label35.Text = "Voltage Lower Limit(mV)";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label36.Location = new System.Drawing.Point(4, 224);
            this.label36.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(222, 21);
            this.label36.TabIndex = 5;
            this.label36.Text = "Delta Voltage(mV)";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label34.Location = new System.Drawing.Point(4, 279);
            this.label34.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(222, 21);
            this.label34.TabIndex = 3;
            this.label34.Text = "Voltage Upper Limit(mV)";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mtbContactTime
            // 
            this.mtbContactTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mtbContactTime.Location = new System.Drawing.Point(4, 29);
            this.mtbContactTime.Margin = new System.Windows.Forms.Padding(4);
            this.mtbContactTime.Mask = "00:00:00";
            this.mtbContactTime.Name = "mtbContactTime";
            this.mtbContactTime.Size = new System.Drawing.Size(222, 25);
            this.mtbContactTime.TabIndex = 17;
            this.mtbContactTime.Text = "000000";
            this.mtbContactTime.Validating += new System.ComponentModel.CancelEventHandler(this.mtbContactTime_Validating);
            // 
            // btbContactCheck
            // 
            this.btbContactCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btbContactCheck.Checked = true;
            this.btbContactCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.btbContactCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btbContactCheck.FbOffColor = System.Drawing.Color.Silver;
            this.btbContactCheck.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btbContactCheck.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbContactCheck.Location = new System.Drawing.Point(178, 0);
            this.btbContactCheck.Margin = new System.Windows.Forms.Padding(4);
            this.btbContactCheck.MinimumSize = new System.Drawing.Size(50, 20);
            this.btbContactCheck.Name = "btbContactCheck";
            this.btbContactCheck.OffBackColor = System.Drawing.Color.Gray;
            this.btbContactCheck.OffText = "Off";
            this.btbContactCheck.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.btbContactCheck.OnBackColor = System.Drawing.Color.MediumTurquoise;
            this.btbContactCheck.OnText = "On";
            this.btbContactCheck.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.btbContactCheck.Size = new System.Drawing.Size(50, 20);
            this.btbContactCheck.TabIndex = 18;
            this.btbContactCheck.ThinButton = false;
            this.btbContactCheck.UseRound = true;
            this.btbContactCheck.UseText = false;
            this.btbContactCheck.UseVisualStyleBackColor = true;
            // 
            // timerSS_State
            // 
            this.timerSS_State.Enabled = true;
            this.timerSS_State.Tick += new System.EventHandler(this.timerSS_State_Tick);
            // 
            // RecipeControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "RecipeControl";
            this.Size = new System.Drawing.Size(1505, 493);
            this.Load += new System.EventHandler(this.RecipeControl_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipeSetting)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel10.ResumeLayout(false);
            this.tableLayoutPanel10.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Button btnRecipeClear;
        private System.Windows.Forms.Button btnRecipeSave;
        private System.Windows.Forms.Button btnRecipeDelete;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label86;
        private System.Windows.Forms.ComboBox cbRecipe;
        private System.Windows.Forms.Label lbModified;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbNote;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TextBox tbSearchNote;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox tbGSP1;
        private System.Windows.Forms.TextBox tbGSP2;
        private System.Windows.Forms.TextBox tbGSP3;
        private System.Windows.Forms.TextBox tbGSP4;
        private System.Windows.Forms.TextBox tbGSP5;
        private System.Windows.Forms.TextBox tbGSP6;
        private System.Windows.Forms.TextBox tbGSP7;
        private System.Windows.Forms.TextBox tbGSP8;
        private System.Windows.Forms.TextBox tbGSP9;
        private System.Windows.Forms.TextBox tbGSP10;
        private System.Windows.Forms.TextBox tbGSP11;
        private System.Windows.Forms.TextBox tbGSP12;
        private System.Windows.Forms.TextBox tbGSP13;
        private System.Windows.Forms.TextBox tbGSP14;
        private System.Windows.Forms.TextBox tbGSP15;
        private System.Windows.Forms.Button btnPaste;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.Button btnOSPbatchSame;
        private System.Windows.Forms.Button btnOSPbatchAll;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel10;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.TextBox tbContactSetPoint;
        private System.Windows.Forms.TextBox tbContactCurrUpLimit;
        private System.Windows.Forms.TextBox tbContactCurrLowLimit;
        private System.Windows.Forms.TextBox tbContactStartVolt;
        private System.Windows.Forms.TextBox tbContactDeltaVolt;
        private System.Windows.Forms.TextBox tbContactVoltUpLimit;
        private System.Windows.Forms.TextBox tbContactVoltLowLimit;
        private System.Windows.Forms.Label label38;
        private BCCustomControls.BCControls.BCToggleButton btbContactCheck;
        private System.Windows.Forms.MaskedTextBox mtbContactTime;
        private BCCustomControls.BCControls.BCButton btnRcpWrite;
        private Panel panel2;
        private Timer timerSS_State;
        private DataGridView dgvRecipeSetting;
        private Label label5;
        private Label label4;
        private Label label6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewComboBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private JThomas.Controls.DataGridViewMaskedTextColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewButtonColumn Column1;
    }
}
