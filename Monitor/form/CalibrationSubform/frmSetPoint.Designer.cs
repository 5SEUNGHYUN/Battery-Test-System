
namespace Monitor.form.CalibrationSubform
{
    partial class frmSetPoint
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnLoadLastSet = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvSetVoltChkPnt = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbSetVoltCalPnt = new System.Windows.Forms.ComboBox();
            this.cbSetVoltChkPnt = new System.Windows.Forms.ComboBox();
            this.dgvSetVoltCalPnt = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvSetCurrCalPnt = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSetCurrChkPnt = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbSetCurrCalPnt = new System.Windows.Forms.ComboBox();
            this.cbSetCurrChkPnt = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvSetSerial = new System.Windows.Forms.DataGridView();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSetOhmT = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSetOhmA = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbAutoPair = new System.Windows.Forms.CheckBox();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetVoltChkPnt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetVoltCalPnt)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetCurrCalPnt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetCurrChkPnt)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetSerial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetOhmT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetOhmA)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.btnLoadLastSet, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.btnSave, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.cbAutoPair, 3, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(784, 761);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnLoadLastSet
            // 
            this.btnLoadLastSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnLoadLastSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoadLastSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadLastSet.ForeColor = System.Drawing.Color.White;
            this.btnLoadLastSet.Location = new System.Drawing.Point(590, 3);
            this.btnLoadLastSet.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnLoadLastSet.Name = "btnLoadLastSet";
            this.btnLoadLastSet.Size = new System.Drawing.Size(192, 30);
            this.btnLoadLastSet.TabIndex = 29;
            this.btnLoadLastSet.Text = "Load last setting";
            this.btnLoadLastSet.UseVisualStyleBackColor = false;
            this.btnLoadLastSet.Click += new System.EventHandler(this.btnLoadLastSet_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(590, 723);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(192, 35);
            this.btnCancel.TabIndex = 28;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(394, 723);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(192, 35);
            this.btnSave.TabIndex = 27;
            this.btnSave.Text = "OK";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox1
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.groupBox1, 2);
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 71);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(386, 320);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Voltage Point";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.dgvSetVoltChkPnt, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label2, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.cbSetVoltCalPnt, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.cbSetVoltChkPnt, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.dgvSetVoltCalPnt, 0, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(380, 294);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // dgvSetVoltChkPnt
            // 
            this.dgvSetVoltChkPnt.AllowUserToResizeRows = false;
            this.dgvSetVoltChkPnt.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSetVoltChkPnt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSetVoltChkPnt.ColumnHeadersHeight = 27;
            this.dgvSetVoltChkPnt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSetVoltChkPnt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1});
            this.dgvSetVoltChkPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetVoltChkPnt.Location = new System.Drawing.Point(193, 67);
            this.dgvSetVoltChkPnt.Name = "dgvSetVoltChkPnt";
            this.dgvSetVoltChkPnt.RowHeadersWidth = 55;
            this.dgvSetVoltChkPnt.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSetVoltChkPnt.RowTemplate.Height = 23;
            this.dgvSetVoltChkPnt.ShowCellErrors = false;
            this.dgvSetVoltChkPnt.ShowCellToolTips = false;
            this.dgvSetVoltChkPnt.ShowEditingIcon = false;
            this.dgvSetVoltChkPnt.ShowRowErrors = false;
            this.dgvSetVoltChkPnt.Size = new System.Drawing.Size(184, 224);
            this.dgvSetVoltChkPnt.TabIndex = 5;
            this.dgvSetVoltChkPnt.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetCurrCalPnt_CellEndEdit);
            this.dgvSetVoltChkPnt.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvSetCurrCalPnt_RowsAdded);
            this.dgvSetVoltChkPnt.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserAddedRow);
            this.dgvSetVoltChkPnt.UserDeletedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserDeletedRow);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn1.HeaderText = "Voltage";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cali Point (mV)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(193, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(184, 26);
            this.label2.TabIndex = 1;
            this.label2.Text = "Check Point (mV)";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbSetVoltCalPnt
            // 
            this.cbSetVoltCalPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSetVoltCalPnt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSetVoltCalPnt.FormattingEnabled = true;
            this.cbSetVoltCalPnt.Location = new System.Drawing.Point(3, 35);
            this.cbSetVoltCalPnt.Name = "cbSetVoltCalPnt";
            this.cbSetVoltCalPnt.Size = new System.Drawing.Size(184, 27);
            this.cbSetVoltCalPnt.TabIndex = 2;
            this.cbSetVoltCalPnt.SelectedIndexChanged += new System.EventHandler(this.cbSetPoint_SelectedIndexChanged);
            // 
            // cbSetVoltChkPnt
            // 
            this.cbSetVoltChkPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSetVoltChkPnt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSetVoltChkPnt.FormattingEnabled = true;
            this.cbSetVoltChkPnt.Location = new System.Drawing.Point(193, 35);
            this.cbSetVoltChkPnt.Name = "cbSetVoltChkPnt";
            this.cbSetVoltChkPnt.Size = new System.Drawing.Size(184, 27);
            this.cbSetVoltChkPnt.TabIndex = 3;
            this.cbSetVoltChkPnt.SelectedIndexChanged += new System.EventHandler(this.cbSetPoint_SelectedIndexChanged);
            // 
            // dgvSetVoltCalPnt
            // 
            this.dgvSetVoltCalPnt.AllowUserToResizeRows = false;
            this.dgvSetVoltCalPnt.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSetVoltCalPnt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSetVoltCalPnt.ColumnHeadersHeight = 27;
            this.dgvSetVoltCalPnt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSetVoltCalPnt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            this.dgvSetVoltCalPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetVoltCalPnt.Location = new System.Drawing.Point(3, 67);
            this.dgvSetVoltCalPnt.Name = "dgvSetVoltCalPnt";
            this.dgvSetVoltCalPnt.RowHeadersWidth = 55;
            this.dgvSetVoltCalPnt.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSetVoltCalPnt.RowTemplate.Height = 23;
            this.dgvSetVoltCalPnt.ShowCellErrors = false;
            this.dgvSetVoltCalPnt.ShowCellToolTips = false;
            this.dgvSetVoltCalPnt.ShowEditingIcon = false;
            this.dgvSetVoltCalPnt.ShowRowErrors = false;
            this.dgvSetVoltCalPnt.Size = new System.Drawing.Size(184, 224);
            this.dgvSetVoltCalPnt.TabIndex = 4;
            this.dgvSetVoltCalPnt.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetCurrCalPnt_CellEndEdit);
            this.dgvSetVoltCalPnt.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvSetCurrCalPnt_RowsAdded);
            this.dgvSetVoltCalPnt.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserAddedRow);
            this.dgvSetVoltCalPnt.UserDeletedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserDeletedRow);
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "Voltage";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // groupBox2
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.groupBox2, 2);
            this.groupBox2.Controls.Add(this.tableLayoutPanel3);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(395, 71);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(386, 320);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Current Point";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.dgvSetCurrCalPnt, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.dgvSetCurrChkPnt, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label4, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.cbSetCurrCalPnt, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.cbSetCurrChkPnt, 1, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(380, 294);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // dgvSetCurrCalPnt
            // 
            this.dgvSetCurrCalPnt.AllowUserToResizeRows = false;
            this.dgvSetCurrCalPnt.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSetCurrCalPnt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSetCurrCalPnt.ColumnHeadersHeight = 27;
            this.dgvSetCurrCalPnt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSetCurrCalPnt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3});
            this.dgvSetCurrCalPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetCurrCalPnt.Location = new System.Drawing.Point(3, 67);
            this.dgvSetCurrCalPnt.Name = "dgvSetCurrCalPnt";
            this.dgvSetCurrCalPnt.RowHeadersWidth = 55;
            this.dgvSetCurrCalPnt.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSetCurrCalPnt.RowTemplate.Height = 23;
            this.dgvSetCurrCalPnt.ShowCellErrors = false;
            this.dgvSetCurrCalPnt.ShowCellToolTips = false;
            this.dgvSetCurrCalPnt.ShowEditingIcon = false;
            this.dgvSetCurrCalPnt.ShowRowErrors = false;
            this.dgvSetCurrCalPnt.Size = new System.Drawing.Size(184, 224);
            this.dgvSetCurrCalPnt.TabIndex = 7;
            this.dgvSetCurrCalPnt.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetCurrCalPnt_CellBeginEdit);
            this.dgvSetCurrCalPnt.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetCurrCalPnt_CellEndEdit);
            this.dgvSetCurrCalPnt.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvSetCurrCalPnt_RowsAdded);
            this.dgvSetCurrCalPnt.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserAddedRow);
            this.dgvSetCurrCalPnt.UserDeletedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserDeletedRow);
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.HeaderText = "Current";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvSetCurrChkPnt
            // 
            this.dgvSetCurrChkPnt.AllowUserToResizeRows = false;
            this.dgvSetCurrChkPnt.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSetCurrChkPnt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvSetCurrChkPnt.ColumnHeadersHeight = 27;
            this.dgvSetCurrChkPnt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSetCurrChkPnt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn2});
            this.dgvSetCurrChkPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetCurrChkPnt.Location = new System.Drawing.Point(193, 67);
            this.dgvSetCurrChkPnt.Name = "dgvSetCurrChkPnt";
            this.dgvSetCurrChkPnt.RowHeadersWidth = 55;
            this.dgvSetCurrChkPnt.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSetCurrChkPnt.RowTemplate.Height = 23;
            this.dgvSetCurrChkPnt.ShowCellErrors = false;
            this.dgvSetCurrChkPnt.ShowCellToolTips = false;
            this.dgvSetCurrChkPnt.ShowEditingIcon = false;
            this.dgvSetCurrChkPnt.ShowRowErrors = false;
            this.dgvSetCurrChkPnt.Size = new System.Drawing.Size(184, 224);
            this.dgvSetCurrChkPnt.TabIndex = 6;
            this.dgvSetCurrChkPnt.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetCurrCalPnt_CellBeginEdit);
            this.dgvSetCurrChkPnt.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetCurrCalPnt_CellEndEdit);
            this.dgvSetCurrChkPnt.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvSetCurrCalPnt_RowsAdded);
            this.dgvSetCurrChkPnt.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserAddedRow);
            this.dgvSetCurrChkPnt.UserDeletedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.dgvSetVoltCalPnt_UserDeletedRow);
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "Current";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 3);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 26);
            this.label3.TabIndex = 0;
            this.label3.Text = "Cali Point (mA)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(193, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(184, 26);
            this.label4.TabIndex = 1;
            this.label4.Text = "Check Point (mA)";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbSetCurrCalPnt
            // 
            this.cbSetCurrCalPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSetCurrCalPnt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSetCurrCalPnt.FormattingEnabled = true;
            this.cbSetCurrCalPnt.Location = new System.Drawing.Point(3, 35);
            this.cbSetCurrCalPnt.Name = "cbSetCurrCalPnt";
            this.cbSetCurrCalPnt.Size = new System.Drawing.Size(184, 27);
            this.cbSetCurrCalPnt.TabIndex = 2;
            this.cbSetCurrCalPnt.SelectedIndexChanged += new System.EventHandler(this.cbSetPoint_SelectedIndexChanged);
            // 
            // cbSetCurrChkPnt
            // 
            this.cbSetCurrChkPnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSetCurrChkPnt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSetCurrChkPnt.FormattingEnabled = true;
            this.cbSetCurrChkPnt.Location = new System.Drawing.Point(193, 35);
            this.cbSetCurrChkPnt.Name = "cbSetCurrChkPnt";
            this.cbSetCurrChkPnt.Size = new System.Drawing.Size(184, 27);
            this.cbSetCurrChkPnt.TabIndex = 3;
            this.cbSetCurrChkPnt.SelectedIndexChanged += new System.EventHandler(this.cbSetPoint_SelectedIndexChanged);
            // 
            // groupBox3
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.groupBox3, 3);
            this.groupBox3.Controls.Add(this.tableLayoutPanel4);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 397);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(582, 320);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Set Board Shunt";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel4.Controls.Add(this.label7, 2, 0);
            this.tableLayoutPanel4.Controls.Add(this.dgvSetSerial, 2, 1);
            this.tableLayoutPanel4.Controls.Add(this.dgvSetOhmT, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.dgvSetOhmA, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label6, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(576, 294);
            this.tableLayoutPanel4.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(386, 3);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(187, 26);
            this.label7.TabIndex = 11;
            this.label7.Text = "Serial Number";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label7.Visible = false;
            // 
            // dgvSetSerial
            // 
            this.dgvSetSerial.AllowUserToAddRows = false;
            this.dgvSetSerial.AllowUserToDeleteRows = false;
            this.dgvSetSerial.AllowUserToResizeRows = false;
            this.dgvSetSerial.BackgroundColor = System.Drawing.Color.White;
            this.dgvSetSerial.ColumnHeadersHeight = 27;
            this.dgvSetSerial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSetSerial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column2});
            this.dgvSetSerial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetSerial.Location = new System.Drawing.Point(386, 35);
            this.dgvSetSerial.Name = "dgvSetSerial";
            this.dgvSetSerial.RowHeadersWidth = 55;
            this.dgvSetSerial.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSetSerial.RowTemplate.Height = 23;
            this.dgvSetSerial.ShowCellErrors = false;
            this.dgvSetSerial.ShowCellToolTips = false;
            this.dgvSetSerial.ShowEditingIcon = false;
            this.dgvSetSerial.ShowRowErrors = false;
            this.dgvSetSerial.Size = new System.Drawing.Size(187, 256);
            this.dgvSetSerial.TabIndex = 10;
            this.dgvSetSerial.Visible = false;
            this.dgvSetSerial.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSet_CellValueChanged);
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Serial";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.Width = 150;
            // 
            // dgvSetOhmT
            // 
            this.dgvSetOhmT.AllowUserToAddRows = false;
            this.dgvSetOhmT.AllowUserToDeleteRows = false;
            this.dgvSetOhmT.AllowUserToResizeRows = false;
            this.dgvSetOhmT.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSetOhmT.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvSetOhmT.ColumnHeadersHeight = 27;
            this.dgvSetOhmT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSetOhmT.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5});
            this.dgvSetOhmT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetOhmT.Location = new System.Drawing.Point(3, 35);
            this.dgvSetOhmT.Name = "dgvSetOhmT";
            this.dgvSetOhmT.RowHeadersWidth = 55;
            this.dgvSetOhmT.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSetOhmT.RowTemplate.Height = 23;
            this.dgvSetOhmT.ShowCellErrors = false;
            this.dgvSetOhmT.ShowCellToolTips = false;
            this.dgvSetOhmT.ShowEditingIcon = false;
            this.dgvSetOhmT.ShowRowErrors = false;
            this.dgvSetOhmT.Size = new System.Drawing.Size(185, 256);
            this.dgvSetOhmT.TabIndex = 9;
            this.dgvSetOhmT.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSet_CellValueChanged);
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.HeaderText = "Impedance";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvSetOhmA
            // 
            this.dgvSetOhmA.AllowUserToAddRows = false;
            this.dgvSetOhmA.AllowUserToDeleteRows = false;
            this.dgvSetOhmA.AllowUserToResizeRows = false;
            this.dgvSetOhmA.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSetOhmA.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvSetOhmA.ColumnHeadersHeight = 27;
            this.dgvSetOhmA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSetOhmA.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4});
            this.dgvSetOhmA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetOhmA.Location = new System.Drawing.Point(194, 35);
            this.dgvSetOhmA.Name = "dgvSetOhmA";
            this.dgvSetOhmA.RowHeadersWidth = 55;
            this.dgvSetOhmA.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvSetOhmA.RowTemplate.Height = 23;
            this.dgvSetOhmA.ShowCellErrors = false;
            this.dgvSetOhmA.ShowCellToolTips = false;
            this.dgvSetOhmA.ShowEditingIcon = false;
            this.dgvSetOhmA.ShowRowErrors = false;
            this.dgvSetOhmA.Size = new System.Drawing.Size(186, 256);
            this.dgvSetOhmA.TabIndex = 8;
            this.dgvSetOhmA.Visible = false;
            this.dgvSetOhmA.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSet_CellValueChanged);
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.HeaderText = "Impedance";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 3);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(185, 26);
            this.label5.TabIndex = 0;
            this.label5.Text = "Theory value (mΩ)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(194, 3);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(186, 26);
            this.label6.TabIndex = 1;
            this.label6.Text = "Real Value (mΩ)";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label6.Visible = false;
            // 
            // cbAutoPair
            // 
            this.cbAutoPair.AutoSize = true;
            this.cbAutoPair.Dock = System.Windows.Forms.DockStyle.Right;
            this.cbAutoPair.Location = new System.Drawing.Point(688, 39);
            this.cbAutoPair.Name = "cbAutoPair";
            this.cbAutoPair.Size = new System.Drawing.Size(93, 26);
            this.cbAutoPair.TabIndex = 30;
            this.cbAutoPair.Text = "Auto Pair";
            this.cbAutoPair.UseVisualStyleBackColor = true;
            this.cbAutoPair.CheckedChanged += new System.EventHandler(this.cbAutoPair_CheckedChanged);
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn6.HeaderText = "Serial";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn7.HeaderText = "Impedance";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // frmSetPoint
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 761);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "frmSetPoint";
            this.ShowIcon = false;
            this.Text = "Set Point";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSetPoint_FormClosing);
            this.Load += new System.EventHandler(this.frmSetPoint_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetVoltChkPnt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetVoltCalPnt)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetCurrCalPnt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetCurrChkPnt)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetSerial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetOhmT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetOhmA)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbSetVoltCalPnt;
        private System.Windows.Forms.ComboBox cbSetVoltChkPnt;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dgvSetVoltCalPnt;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbSetCurrCalPnt;
        private System.Windows.Forms.ComboBox cbSetCurrChkPnt;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridView dgvSetVoltChkPnt;
        private System.Windows.Forms.DataGridView dgvSetCurrCalPnt;
        private System.Windows.Forms.DataGridView dgvSetCurrChkPnt;
        private System.Windows.Forms.DataGridView dgvSetOhmT;
        private System.Windows.Forms.DataGridView dgvSetOhmA;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvSetSerial;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.Button btnLoadLastSet;
        private System.Windows.Forms.CheckBox cbAutoPair;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    }
}