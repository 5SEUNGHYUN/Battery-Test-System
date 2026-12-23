
namespace Monitor.UserControls.StageStatus
{
    partial class RealTimeChannelControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.btnDefaultSet3 = new System.Windows.Forms.Button();
            this.dgvRealTimeCh1 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRealTimeCh3 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRealTimeCh2 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel15 = new System.Windows.Forms.TableLayoutPanel();
            this.btnDefaultSet2 = new System.Windows.Forms.Button();
            this.btnDefaultSet1 = new System.Windows.Forms.Button();
            this.dgvRealTimeCh4 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel27 = new System.Windows.Forms.TableLayoutPanel();
            this.bcLabel2 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel1 = new BCCustomControls.BCControls.BCLabel();
            this.label6 = new System.Windows.Forms.Label();
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox10.SuspendLayout();
            this.tableLayoutPanel12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh2)).BeginInit();
            this.tableLayoutPanel15.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh4)).BeginInit();
            this.tableLayoutPanel27.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.tableLayoutPanel12);
            this.groupBox10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox10.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox10.Location = new System.Drawing.Point(0, 0);
            this.groupBox10.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.groupBox10.Size = new System.Drawing.Size(1400, 640);
            this.groupBox10.TabIndex = 1;
            this.groupBox10.TabStop = false;
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 4;
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel12.Controls.Add(this.btnDefaultSet3, 2, 0);
            this.tableLayoutPanel12.Controls.Add(this.dgvRealTimeCh1, 0, 1);
            this.tableLayoutPanel12.Controls.Add(this.dgvRealTimeCh3, 2, 1);
            this.tableLayoutPanel12.Controls.Add(this.dgvRealTimeCh2, 1, 1);
            this.tableLayoutPanel12.Controls.Add(this.tableLayoutPanel15, 0, 0);
            this.tableLayoutPanel12.Controls.Add(this.dgvRealTimeCh4, 3, 1);
            this.tableLayoutPanel12.Controls.Add(this.tableLayoutPanel27, 3, 0);
            this.tableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel12.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel12.Location = new System.Drawing.Point(3, 19);
            this.tableLayoutPanel12.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.RowCount = 2;
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.Size = new System.Drawing.Size(1394, 618);
            this.tableLayoutPanel12.TabIndex = 0;
            // 
            // btnDefaultSet3
            // 
            this.btnDefaultSet3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnDefaultSet3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDefaultSet3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDefaultSet3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDefaultSet3.ForeColor = System.Drawing.Color.White;
            this.btnDefaultSet3.Location = new System.Drawing.Point(698, 2);
            this.btnDefaultSet3.Margin = new System.Windows.Forms.Padding(2);
            this.btnDefaultSet3.Name = "btnDefaultSet3";
            this.btnDefaultSet3.Size = new System.Drawing.Size(344, 27);
            this.btnDefaultSet3.TabIndex = 3;
            this.btnDefaultSet3.Text = "Cell ID";
            this.btnDefaultSet3.UseVisualStyleBackColor = false;
            this.btnDefaultSet3.Click += new System.EventHandler(this.btnDefaultSet_Click);
            // 
            // dgvRealTimeCh1
            // 
            this.dgvRealTimeCh1.AllowUserToAddRows = false;
            this.dgvRealTimeCh1.AllowUserToDeleteRows = false;
            this.dgvRealTimeCh1.AllowUserToResizeColumns = false;
            this.dgvRealTimeCh1.AllowUserToResizeRows = false;
            this.dgvRealTimeCh1.BackgroundColor = System.Drawing.Color.White;
            this.dgvRealTimeCh1.ColumnHeadersHeight = 22;
            this.dgvRealTimeCh1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRealTimeCh1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRealTimeCh1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRealTimeCh1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRealTimeCh1.Location = new System.Drawing.Point(2, 33);
            this.dgvRealTimeCh1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 1);
            this.dgvRealTimeCh1.Name = "dgvRealTimeCh1";
            this.dgvRealTimeCh1.ReadOnly = true;
            this.dgvRealTimeCh1.RowHeadersVisible = false;
            this.dgvRealTimeCh1.RowHeadersWidth = 51;
            this.dgvRealTimeCh1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvRealTimeCh1.RowTemplate.Height = 25;
            this.dgvRealTimeCh1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRealTimeCh1.Size = new System.Drawing.Size(344, 584);
            this.dgvRealTimeCh1.TabIndex = 8;
            this.dgvRealTimeCh1.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(this.dgvRealTimeCh1_CellToolTipTextNeeded);
            this.dgvRealTimeCh1.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dgvRealTimeCh1_CellValueNeeded);
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn5.HeaderText = "Ch";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 28;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn5.Width = 28;
            // 
            // dgvRealTimeCh3
            // 
            this.dgvRealTimeCh3.AllowUserToAddRows = false;
            this.dgvRealTimeCh3.AllowUserToDeleteRows = false;
            this.dgvRealTimeCh3.AllowUserToResizeColumns = false;
            this.dgvRealTimeCh3.AllowUserToResizeRows = false;
            this.dgvRealTimeCh3.BackgroundColor = System.Drawing.Color.White;
            this.dgvRealTimeCh3.ColumnHeadersHeight = 22;
            this.dgvRealTimeCh3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRealTimeCh3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRealTimeCh3.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRealTimeCh3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRealTimeCh3.Location = new System.Drawing.Point(698, 33);
            this.dgvRealTimeCh3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 1);
            this.dgvRealTimeCh3.Name = "dgvRealTimeCh3";
            this.dgvRealTimeCh3.ReadOnly = true;
            this.dgvRealTimeCh3.RowHeadersVisible = false;
            this.dgvRealTimeCh3.RowHeadersWidth = 51;
            this.dgvRealTimeCh3.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvRealTimeCh3.RowTemplate.Height = 25;
            this.dgvRealTimeCh3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRealTimeCh3.Size = new System.Drawing.Size(344, 584);
            this.dgvRealTimeCh3.TabIndex = 6;
            this.dgvRealTimeCh3.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(this.dgvRealTimeCh3_CellToolTipTextNeeded);
            this.dgvRealTimeCh3.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dgvRealTimeCh3_CellValueNeeded);
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn4.HeaderText = "Ch";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 28;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn4.Width = 28;
            // 
            // dgvRealTimeCh2
            // 
            this.dgvRealTimeCh2.AllowUserToAddRows = false;
            this.dgvRealTimeCh2.AllowUserToDeleteRows = false;
            this.dgvRealTimeCh2.AllowUserToResizeColumns = false;
            this.dgvRealTimeCh2.AllowUserToResizeRows = false;
            this.dgvRealTimeCh2.BackgroundColor = System.Drawing.Color.White;
            this.dgvRealTimeCh2.ColumnHeadersHeight = 22;
            this.dgvRealTimeCh2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRealTimeCh2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRealTimeCh2.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRealTimeCh2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRealTimeCh2.Location = new System.Drawing.Point(350, 33);
            this.dgvRealTimeCh2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 1);
            this.dgvRealTimeCh2.Name = "dgvRealTimeCh2";
            this.dgvRealTimeCh2.ReadOnly = true;
            this.dgvRealTimeCh2.RowHeadersVisible = false;
            this.dgvRealTimeCh2.RowHeadersWidth = 51;
            this.dgvRealTimeCh2.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvRealTimeCh2.RowTemplate.Height = 25;
            this.dgvRealTimeCh2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRealTimeCh2.Size = new System.Drawing.Size(344, 584);
            this.dgvRealTimeCh2.TabIndex = 5;
            this.dgvRealTimeCh2.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(this.dgvRealTimeCh2_CellToolTipTextNeeded);
            this.dgvRealTimeCh2.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dgvRealTimeCh2_CellValueNeeded);
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn3.HeaderText = "Ch";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 28;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn3.Width = 28;
            // 
            // tableLayoutPanel15
            // 
            this.tableLayoutPanel15.ColumnCount = 2;
            this.tableLayoutPanel12.SetColumnSpan(this.tableLayoutPanel15, 2);
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel15.Controls.Add(this.btnDefaultSet2, 1, 0);
            this.tableLayoutPanel15.Controls.Add(this.btnDefaultSet1, 0, 0);
            this.tableLayoutPanel15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel15.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel15.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel15.Name = "tableLayoutPanel15";
            this.tableLayoutPanel15.RowCount = 1;
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel15.Size = new System.Drawing.Size(696, 31);
            this.tableLayoutPanel15.TabIndex = 7;
            // 
            // btnDefaultSet2
            // 
            this.btnDefaultSet2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnDefaultSet2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDefaultSet2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDefaultSet2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDefaultSet2.ForeColor = System.Drawing.Color.White;
            this.btnDefaultSet2.Location = new System.Drawing.Point(350, 2);
            this.btnDefaultSet2.Margin = new System.Windows.Forms.Padding(2);
            this.btnDefaultSet2.Name = "btnDefaultSet2";
            this.btnDefaultSet2.Size = new System.Drawing.Size(344, 27);
            this.btnDefaultSet2.TabIndex = 3;
            this.btnDefaultSet2.Text = "Status, OpMode, Time, StopCondition, BdTemp, Fault Status";
            this.btnDefaultSet2.UseVisualStyleBackColor = false;
            this.btnDefaultSet2.Click += new System.EventHandler(this.btnDefaultSet_Click);
            // 
            // btnDefaultSet1
            // 
            this.btnDefaultSet1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnDefaultSet1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDefaultSet1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDefaultSet1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDefaultSet1.ForeColor = System.Drawing.Color.White;
            this.btnDefaultSet1.Location = new System.Drawing.Point(2, 2);
            this.btnDefaultSet1.Margin = new System.Windows.Forms.Padding(2);
            this.btnDefaultSet1.Name = "btnDefaultSet1";
            this.btnDefaultSet1.Size = new System.Drawing.Size(344, 27);
            this.btnDefaultSet1.TabIndex = 3;
            this.btnDefaultSet1.Text = "Status, Voltage, PM Voltage, Current, Capacity, BatTemp";
            this.btnDefaultSet1.UseVisualStyleBackColor = false;
            this.btnDefaultSet1.Click += new System.EventHandler(this.btnDefaultSet_Click);
            // 
            // dgvRealTimeCh4
            // 
            this.dgvRealTimeCh4.AllowUserToAddRows = false;
            this.dgvRealTimeCh4.AllowUserToDeleteRows = false;
            this.dgvRealTimeCh4.AllowUserToResizeColumns = false;
            this.dgvRealTimeCh4.AllowUserToResizeRows = false;
            this.dgvRealTimeCh4.BackgroundColor = System.Drawing.Color.White;
            this.dgvRealTimeCh4.ColumnHeadersHeight = 22;
            this.dgvRealTimeCh4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRealTimeCh4.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn6});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRealTimeCh4.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvRealTimeCh4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRealTimeCh4.Location = new System.Drawing.Point(1046, 33);
            this.dgvRealTimeCh4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 1);
            this.dgvRealTimeCh4.Name = "dgvRealTimeCh4";
            this.dgvRealTimeCh4.ReadOnly = true;
            this.dgvRealTimeCh4.RowHeadersVisible = false;
            this.dgvRealTimeCh4.RowHeadersWidth = 51;
            this.dgvRealTimeCh4.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvRealTimeCh4.RowTemplate.Height = 25;
            this.dgvRealTimeCh4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRealTimeCh4.Size = new System.Drawing.Size(346, 584);
            this.dgvRealTimeCh4.TabIndex = 6;
            this.dgvRealTimeCh4.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(this.dgvRealTimeCh4_CellToolTipTextNeeded);
            this.dgvRealTimeCh4.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dgvRealTimeCh4_CellValueNeeded);
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn6.HeaderText = "Ch";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 28;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn6.Width = 28;
            // 
            // tableLayoutPanel27
            // 
            this.tableLayoutPanel27.ColumnCount = 3;
            this.tableLayoutPanel27.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.27273F));
            this.tableLayoutPanel27.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.36364F));
            this.tableLayoutPanel27.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.36364F));
            this.tableLayoutPanel27.Controls.Add(this.bcLabel2, 2, 0);
            this.tableLayoutPanel27.Controls.Add(this.bcLabel1, 1, 0);
            this.tableLayoutPanel27.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel27.Dock = System.Windows.Forms.DockStyle.Right;
            this.tableLayoutPanel27.Location = new System.Drawing.Point(1049, 3);
            this.tableLayoutPanel27.Name = "tableLayoutPanel27";
            this.tableLayoutPanel27.RowCount = 1;
            this.tableLayoutPanel27.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel27.Size = new System.Drawing.Size(342, 25);
            this.tableLayoutPanel27.TabIndex = 9;
            // 
            // bcLabel2
            // 
            this.bcLabel2.AutoSize = true;
            this.bcLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.bcLabel2.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.bcLabel2.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel2.BorderRadius = 0;
            this.bcLabel2.BorderSize = 0;
            this.bcLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel2.ForeColor = System.Drawing.Color.White;
            this.bcLabel2.Location = new System.Drawing.Point(220, 3);
            this.bcLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel2.Name = "bcLabel2";
            this.bcLabel2.Size = new System.Drawing.Size(119, 19);
            this.bcLabel2.TabIndex = 55;
            this.bcLabel2.Text = "Ch Stop";
            this.bcLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bcLabel2.TextColor = System.Drawing.Color.White;
            // 
            // bcLabel1
            // 
            this.bcLabel1.AutoSize = true;
            this.bcLabel1.BackColor = System.Drawing.Color.OrangeRed;
            this.bcLabel1.BackgroundColor = System.Drawing.Color.OrangeRed;
            this.bcLabel1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel1.BorderRadius = 0;
            this.bcLabel1.BorderSize = 0;
            this.bcLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel1.ForeColor = System.Drawing.Color.White;
            this.bcLabel1.Location = new System.Drawing.Point(96, 3);
            this.bcLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel1.Name = "bcLabel1";
            this.bcLabel1.Size = new System.Drawing.Size(118, 19);
            this.bcLabel1.TabIndex = 54;
            this.bcLabel1.Text = "All Stop";
            this.bcLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bcLabel1.TextColor = System.Drawing.Color.White;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 3);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 19);
            this.label6.TabIndex = 53;
            this.label6.Text = "Row Color : ";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerRealData
            // 
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            this.dataGridViewTextBoxColumn1.HeaderText = "Ch";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            this.dataGridViewTextBoxColumn2.HeaderText = "Ch";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // RealTimeChannelControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox10);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "RealTimeChannelControl";
            this.Size = new System.Drawing.Size(1400, 640);
            this.groupBox10.ResumeLayout(false);
            this.tableLayoutPanel12.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh2)).EndInit();
            this.tableLayoutPanel15.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeCh4)).EndInit();
            this.tableLayoutPanel27.ResumeLayout(false);
            this.tableLayoutPanel27.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel12;
        private System.Windows.Forms.DataGridView dgvRealTimeCh1;
        private System.Windows.Forms.DataGridView dgvRealTimeCh3;
        private System.Windows.Forms.DataGridView dgvRealTimeCh2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel15;
        private System.Windows.Forms.Button btnDefaultSet2;
        private System.Windows.Forms.Button btnDefaultSet1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel27;
        private BCCustomControls.BCControls.BCLabel bcLabel2;
        private BCCustomControls.BCControls.BCLabel bcLabel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Timer timerRealData;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridView dgvRealTimeCh4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.Button btnDefaultSet3;
    }
}
